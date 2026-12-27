// XInput without any package: the DLL is loaded at runtime, so the same code runs on Windows
// (xinput1_4 from the OS) and under Proton (Wine's builtin xinput, fed by Steam Input's virtual pad).
using System.Runtime.InteropServices;

namespace VL.IO.GamePad;

[Flags]
public enum GamePadButtons : ushort
{
    None = 0,
    DPadUp = 0x0001,
    DPadDown = 0x0002,
    DPadLeft = 0x0004,
    DPadRight = 0x0008,
    Start = 0x0010,
    Back = 0x0020,
    LeftThumb = 0x0040,
    RightThumb = 0x0080,
    LeftShoulder = 0x0100,
    RightShoulder = 0x0200,
    A = 0x1000,
    B = 0x2000,
    X = 0x4000,
    Y = 0x8000,
}

/// <summary>Unprocessed state of one XInput slot: sticks -1..1 (y up), triggers 0..1, no dead zones.</summary>
public readonly record struct GamePadRaw(
    int Slot,
    bool Connected,
    uint Packet,
    GamePadButtons Buttons,
    Vector2 LeftStick,
    Vector2 RightStick,
    float LeftTrigger,
    float RightTrigger,
    string DeviceName)
{
    public static GamePadRaw Disconnected(int slot) => new(slot, false, 0, GamePadButtons.None,
        Vector2.Zero, Vector2.Zero, 0f, 0f, "");

    public bool IsDown(GamePadButtons button) => button != GamePadButtons.None && (Buttons & button) == button;
}

[StructLayout(LayoutKind.Sequential)]
internal struct XInputGamepad
{
    public ushort Buttons;
    public byte LeftTrigger;
    public byte RightTrigger;
    public short ThumbLX;
    public short ThumbLY;
    public short ThumbRX;
    public short ThumbRY;
}

[StructLayout(LayoutKind.Sequential)]
internal struct XInputState
{
    public uint PacketNumber;
    public XInputGamepad GamePad;
}

[StructLayout(LayoutKind.Sequential)]
internal struct XInputVibration
{
    public ushort LeftMotor;
    public ushort RightMotor;
}

[StructLayout(LayoutKind.Sequential)]
internal struct XInputCapabilities
{
    public byte Type;
    public byte SubType;
    public ushort Flags;
    public XInputGamepad GamePad;
    public XInputVibration Vibration;
}

internal static unsafe class XInputNative
{
    public const int SlotCount = 4;
    private const uint ErrorSuccess = 0;

    private static readonly delegate* unmanaged[Stdcall]<uint, XInputState*, uint> GetStateFn;
    private static readonly delegate* unmanaged[Stdcall]<uint, XInputVibration*, uint> SetStateFn;
    private static readonly delegate* unmanaged[Stdcall]<uint, uint, XInputCapabilities*, uint> GetCapabilitiesFn;

    /// <summary>Name of the DLL that answered, or empty when no XInput is available.</summary>
    public static readonly string LibraryName = "";

    static XInputNative()
    {
        foreach (var name in new[] { "xinput1_4.dll", "xinput1_3.dll", "xinput9_1_0.dll" })
        {
            if (!NativeLibrary.TryLoad(name, out var handle))
                continue;
            if (!NativeLibrary.TryGetExport(handle, "XInputGetState", out var getState))
                continue;
            GetStateFn = (delegate* unmanaged[Stdcall]<uint, XInputState*, uint>)getState;
            if (NativeLibrary.TryGetExport(handle, "XInputSetState", out var setState))
                SetStateFn = (delegate* unmanaged[Stdcall]<uint, XInputVibration*, uint>)setState;
            if (NativeLibrary.TryGetExport(handle, "XInputGetCapabilities", out var caps))
                GetCapabilitiesFn = (delegate* unmanaged[Stdcall]<uint, uint, XInputCapabilities*, uint>)caps;
            LibraryName = name;
            return;
        }
    }

    public static bool Available => GetStateFn != null;

    public static bool TryGetState(int slot, out XInputState state)
    {
        state = default;
        if (GetStateFn == null)
            return false;
        XInputState s;
        uint result = GetStateFn((uint)slot, &s);
        state = s;
        return result == ErrorSuccess;
    }

    public static byte GetSubType(int slot)
    {
        if (GetCapabilitiesFn == null)
            return 0;
        XInputCapabilities caps;
        return GetCapabilitiesFn((uint)slot, 0, &caps) == ErrorSuccess ? caps.SubType : (byte)0;
    }

    public static void SetVibration(int slot, float left, float right)
    {
        if (SetStateFn == null || slot < 0 || slot >= SlotCount)
            return;
        var vibration = new XInputVibration
        {
            LeftMotor = (ushort)(Math.Clamp(left, 0f, 1f) * 65535f),
            RightMotor = (ushort)(Math.Clamp(right, 0f, 1f) * 65535f),
        };
        SetStateFn((uint)slot, &vibration);
    }

    public static string SubTypeName(byte subType) => subType switch
    {
        1 => "GamePad",
        2 => "Wheel",
        3 => "Arcade Stick",
        4 => "Flight Stick",
        5 => "Dance Pad",
        6 => "Guitar",
        8 => "Drum Kit",
        0x13 => "Arcade Pad",
        _ => $"Subtype {subType}",
    };

    public static GamePadRaw ToRaw(int slot, in XInputState state, string deviceName)
    {
        var g = state.GamePad;
        return new GamePadRaw(slot, true, state.PacketNumber, (GamePadButtons)g.Buttons,
            new Vector2(Axis(g.ThumbLX), Axis(g.ThumbLY)),
            new Vector2(Axis(g.ThumbRX), Axis(g.ThumbRY)),
            g.LeftTrigger / 255f, g.RightTrigger / 255f,
            deviceName);
    }

    private static float Axis(short value) => Math.Max(value / 32767f, -1f);
}

/// <summary>Polls the four XInput slots. Empty slots are polled only twice a second, because XInputGetState
/// on an empty slot is slow on Windows and would cost frame time every frame.</summary>
internal sealed class XInputPoller
{
    private const double EmptySlotInterval = 0.5;
    private readonly GamePadRaw[] _pads = new GamePadRaw[XInputNative.SlotCount];
    private readonly double[] _nextProbe = new double[XInputNative.SlotCount];
    private readonly string[] _names = new string[XInputNative.SlotCount];
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();

    public XInputPoller()
    {
        for (int i = 0; i < _pads.Length; i++)
        {
            _pads[i] = GamePadRaw.Disconnected(i);
            _names[i] = "";
        }
    }

    public IReadOnlyList<GamePadRaw> Pads => _pads;

    public void Poll()
    {
        double now = _clock.Elapsed.TotalSeconds;
        for (int slot = 0; slot < XInputNative.SlotCount; slot++)
        {
            bool wasConnected = _pads[slot].Connected;
            if (!wasConnected && now < _nextProbe[slot])
                continue;
            if (XInputNative.TryGetState(slot, out var state))
            {
                if (!wasConnected)
                    _names[slot] = XInputNative.SubTypeName(XInputNative.GetSubType(slot));
                _pads[slot] = XInputNative.ToRaw(slot, state, _names[slot]);
            }
            else
            {
                _pads[slot] = GamePadRaw.Disconnected(slot);
                _nextProbe[slot] = now + EmptySlotInterval;
            }
        }
    }

    /// <summary>First connected slot, or -1.</summary>
    public int FirstConnected()
    {
        for (int i = 0; i < _pads.Length; i++)
            if (_pads[i].Connected)
                return i;
        return -1;
    }
}
