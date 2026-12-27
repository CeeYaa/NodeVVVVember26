// Test alternative to XInput for controllers that do not speak XInput (Switch Pro over Bluetooth, generic HID pads).
// Uses winmm joyGetPosEx: part of Windows, no package, no native DLL to ship. It yields the same GamePadConnection,
// so GamePad and Calibrator work unchanged. Meant for the editor; the shipped build keeps using XInput + Steam Input.
using System.Globalization;
using System.Runtime.InteropServices;

namespace VL.IO.GamePad;

/// <summary>How the buttons of a HID pad are laid out.</summary>
public enum HidLayout
{
    /// <summary>Picks SwitchPro for Nintendo (VID 057E), otherwise Generic.</summary>
    Auto,
    /// <summary>Switch Pro as Windows shows it: B A Y X L R ZL ZR - + LS RS Home Capture. A/B/X/Y are mapped by
    /// position (Switch B = bottom = XInput A), like Steam Input and SDL do.</summary>
    SwitchPro,
    /// <summary>Button 0..9 = A B X Y LB RB Back Start LS RS (Xbox order).</summary>
    Generic,
}

/// <summary>Reads a DirectInput/HID game controller and hands it out as a GamePadConnection. Switched off by default.</summary>
[ProcessNode]
public sealed class HID
{
    private const uint ErrUnplugged = 167;
    private const int MaxDevices = 16;
    private const double ProbeInterval = 1.0;

    private int _id = -1;
    private long _nextProbeTicks;
    private bool _wasConnected;
    private uint _packet;
    private uint _lastButtons = uint.MaxValue;
    private uint _lastAxesHash;
    private string _name = "";
    private HidLayout _resolved = HidLayout.Generic;
    private bool _hasZ;

    /// <param name="connection">Same type as XInput.Connection; feed it into GamePad and Calibrator.
    /// Slot is -1, so Rumble does nothing (HID has no rumble here).</param>
    /// <param name="connected">True while a HID controller answers.</param>
    /// <param name="deviceName">Friendly name, or the VID:PID.</param>
    /// <param name="joystickId">winmm joystick id 0..15, -1 when none.</param>
    /// <param name="rawButtons">Button bitmask as Windows reports it, bit 0 = button 1. Use it to check the layout.</param>
    /// <param name="axes">X, Y, Z, R, U, V as 0..1 (0.5 = centre).</param>
    /// <param name="pov">Hat in degrees (0 = up, clockwise), -1 when centred.</param>
    /// <param name="onConnect">True in the frame a controller appears.</param>
    /// <param name="onDisconnect">True in the frame it is gone.</param>
    /// <param name="enabled">Off by default: nothing is polled and the connection stays disconnected.</param>
    /// <param name="id">winmm joystick id 0..15; -1 takes the first one found (Nintendo preferred).</param>
    /// <param name="layout">Button layout; Auto decides by VID.</param>
    public void Update(
        out GamePadConnection connection,
        out bool connected,
        out string deviceName,
        out int joystickId,
        out int rawButtons,
        out Spread<float> axes,
        out int pov,
        out bool onConnect,
        out bool onDisconnect,
        bool enabled = false,
        int id = -1,
        HidLayout layout = HidLayout.Auto)
    {
        var state = default(JoyInfoEx);
        bool ok = enabled && OperatingSystem.IsWindows() && TryRead(id, out state);

        if (!ok)
        {
            _id = -1;
            _lastButtons = uint.MaxValue;
        }

        var raw = ok ? ToRaw(state, layout) : GamePadRaw.Disconnected(0);
        onConnect = ok && !_wasConnected;
        onDisconnect = !ok && _wasConnected;
        _wasConnected = ok;

        connection = new GamePadConnection(-1, ok, raw);
        connected = ok;
        deviceName = ok ? _name : "";
        joystickId = ok ? _id : -1;
        rawButtons = ok ? unchecked((int)state.Buttons) : 0;
        axes = ok
            ? new[] { Unit(state.X), Unit(state.Y), Unit(state.Z), Unit(state.R), Unit(state.U), Unit(state.V) }.ToSpread()
            : Spread<float>.Empty;
        pov = ok && (state.Pov & 0xFFFF) != 0xFFFF ? (int)(state.Pov / 100) : -1;
    }

    private bool TryRead(int wanted, out JoyInfoEx state)
    {
        // Keep the current device while it answers.
        if (_id >= 0 && (wanted < 0 || wanted == _id) && Read(_id, out state))
            return true;

        // Look for a device, but not every frame: probing empty ids is not free.
        long now = Environment.TickCount64;
        if (now < _nextProbeTicks)
        {
            state = default;
            return false;
        }
        _nextProbeTicks = now + (long)(ProbeInterval * 1000);

        int found = -1;
        for (int i = wanted >= 0 ? wanted : 0; i < (wanted >= 0 ? wanted + 1 : MaxDevices) && i < MaxDevices; i++)
        {
            if (!Read(i, out _))
                continue;
            if (found < 0)
                found = i;
            if (wanted < 0 && Describe(i).Vid == 0x057E)
            {
                found = i;
                break;
            }
        }

        if (found < 0)
        {
            state = default;
            return false;
        }

        _id = found;
        _lastButtons = uint.MaxValue;
        var (vid, pid, name) = Describe(found);
        _name = name;
        _hasZ = NativeMethods.joyGetDevCapsW((UIntPtr)found, out var caps, (uint)Marshal.SizeOf<JoyCaps>()) == 0 && (caps.Caps & 0x1) != 0; // JOYCAPS_HASZ
        _resolved = vid == 0x057E ? HidLayout.SwitchPro : HidLayout.Generic;
        return Read(found, out state);
    }

    private static bool Read(int id, out JoyInfoEx state)
    {
        state = new JoyInfoEx { Size = (uint)Marshal.SizeOf<JoyInfoEx>(), Flags = 0xFF }; // JOY_RETURNALL
        return NativeMethods.joyGetPosEx((uint)id, ref state) == 0;
    }

    private static (int Vid, int Pid, string Name) Describe(int id)
    {
        if (NativeMethods.joyGetDevCapsW((UIntPtr)id, out var caps, (uint)Marshal.SizeOf<JoyCaps>()) != 0)
            return (0, 0, $"Joystick {id}");
        string name = (caps.Mid, caps.Pid) switch
        {
            (0x057E, 0x2009) => "Switch Pro Controller",
            (0x057E, 0x2006) => "Joy-Con (L)",
            (0x057E, 0x2007) => "Joy-Con (R)",
            _ => string.Format(CultureInfo.InvariantCulture, "HID {0:X4}:{1:X4}", caps.Mid, caps.Pid),
        };
        return (caps.Mid, caps.Pid, name);
    }

    private GamePadRaw ToRaw(JoyInfoEx s, HidLayout layout)
    {
        var effective = layout == HidLayout.Auto ? _resolved : layout;
        var b = GamePadButtons.None;
        float lt = 0f, rt = 0f;

        bool Btn(int index) => (s.Buttons & (1u << index)) != 0;

        if (effective == HidLayout.SwitchPro)
        {
            if (Btn(0)) b |= GamePadButtons.A;            // Switch B (bottom)
            if (Btn(1)) b |= GamePadButtons.B;            // Switch A (right)
            if (Btn(2)) b |= GamePadButtons.X;            // Switch Y (left)
            if (Btn(3)) b |= GamePadButtons.Y;            // Switch X (top)
            if (Btn(4)) b |= GamePadButtons.LeftShoulder;
            if (Btn(5)) b |= GamePadButtons.RightShoulder;
            if (Btn(6)) lt = 1f;                      // ZL is digital
            if (Btn(7)) rt = 1f;                      // ZR is digital
            if (Btn(8)) b |= GamePadButtons.Back;         // Minus
            if (Btn(9)) b |= GamePadButtons.Start;        // Plus
            if (Btn(10)) b |= GamePadButtons.LeftThumb;
            if (Btn(11)) b |= GamePadButtons.RightThumb;
        }
        else
        {
            if (Btn(0)) b |= GamePadButtons.A;
            if (Btn(1)) b |= GamePadButtons.B;
            if (Btn(2)) b |= GamePadButtons.X;
            if (Btn(3)) b |= GamePadButtons.Y;
            if (Btn(4)) b |= GamePadButtons.LeftShoulder;
            if (Btn(5)) b |= GamePadButtons.RightShoulder;
            if (Btn(6)) b |= GamePadButtons.Back;
            if (Btn(7)) b |= GamePadButtons.Start;
            if (Btn(8)) b |= GamePadButtons.LeftThumb;
            if (Btn(9)) b |= GamePadButtons.RightThumb;
        }

        if ((s.Pov & 0xFFFF) != 0xFFFF)
        {
            uint deg = s.Pov / 100;
            if (deg >= 315 || deg <= 45) b |= GamePadButtons.DPadUp;
            if (deg >= 45 && deg <= 135) b |= GamePadButtons.DPadRight;
            if (deg >= 135 && deg <= 225) b |= GamePadButtons.DPadDown;
            if (deg >= 225 && deg <= 315) b |= GamePadButtons.DPadLeft;
        }

        // Sticks: winmm gives 0..65535, centre 32767.5; HID y grows downwards, GamePadRaw wants y up.
        var left = new Vector2(Signed(s.X), -Signed(s.Y));
        // Switch Pro reports four axes (X Y R U, no Z): the right stick is R/U. Pads with a Z axis use Z/R.
        var right = _hasZ ? new Vector2(Signed(s.Z), -Signed(s.R)) : new Vector2(Signed(s.R), -Signed(s.U));

        uint hash = s.X * 31u ^ s.Y * 37u ^ s.Z * 41u ^ s.R * 43u ^ s.Pov;
        if (s.Buttons != _lastButtons || hash != _lastAxesHash)
            _packet++;
        _lastButtons = s.Buttons;
        _lastAxesHash = hash;

        return new GamePadRaw(0, true, _packet, b, left, right, lt, rt, _name);
    }

    private static float Unit(uint v) => Math.Clamp(v / 65535f, 0f, 1f);
    private static float Signed(uint v) => Math.Clamp((v - 32767.5f) / 32767.5f, -1f, 1f);

    [StructLayout(LayoutKind.Sequential)]
    private struct JoyInfoEx
    {
        public uint Size, Flags, X, Y, Z, R, U, V, Buttons, ButtonNumber, Pov, Reserved1, Reserved2;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct JoyCaps
    {
        public ushort Mid, Pid;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Pname;
        public uint Xmin, Xmax, Ymin, Ymax, Zmin, Zmax, NumButtons, PeriodMin, PeriodMax,
            Rmin, Rmax, Umin, Umax, Vmin, Vmax, Caps, MaxAxes, NumAxes, MaxButtons;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string RegKey;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string OemVxD;
    }

    private static class NativeMethods
    {
        [DllImport("winmm.dll")]
        public static extern uint joyGetPosEx(uint joyId, ref JoyInfoEx info);

        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        public static extern uint joyGetDevCapsW(UIntPtr joyId, out JoyCaps caps, uint size);
    }
}
