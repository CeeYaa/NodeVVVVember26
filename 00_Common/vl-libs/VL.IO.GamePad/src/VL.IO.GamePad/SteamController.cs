// Steam Controller (2026, Valve codename "Triton") read directly over HID, without Steam running.
// Without Steam the controller stays in "lizard mode" (mouse + keyboard), so neither XInput (XInput) nor
// HID (winmm) sees it. This node opens the vendor HID collection, switches lizard mode off and parses the
// state reports. It yields the same GamePadConnection as XInput/HID, so GamePad and Calibrator work unchanged.
// Protocol after SDL3 (zlib): src/joystick/hidapi/SDL_hidapi_steam_triton.c + steam/controller_structs.h.
// Only hid.dll, setupapi.dll and kernel32.dll from Windows: no package, no native DLL to ship.
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace VL.IO.GamePad;

/// <summary>Raw button bits of the Steam Controller (2026), as the controller sends them (TritonButtons in SDL).</summary>
[Flags]
public enum SteamControllerButtons : uint
{
    None = 0,
    A = 0x00000001,
    B = 0x00000002,
    X = 0x00000004,
    Y = 0x00000008,
    QuickAccess = 0x00000010,
    R3 = 0x00000020,
    View = 0x00000040,
    R4 = 0x00000080,
    R5 = 0x00000100,
    R = 0x00000200,
    DPadDown = 0x00000400,
    DPadRight = 0x00000800,
    DPadLeft = 0x00001000,
    DPadUp = 0x00002000,
    Menu = 0x00004000,
    L3 = 0x00008000,
    Steam = 0x00010000,
    L4 = 0x00020000,
    L5 = 0x00040000,
    L = 0x00080000,
    RightStickTouch = 0x00100000,
    RightPadTouch = 0x00200000,
    RightPadClick = 0x00400000,
    RightTriggerClick = 0x00800000,
    LeftStickTouch = 0x01000000,
    LeftPadTouch = 0x02000000,
    LeftPadClick = 0x04000000,
    LeftTriggerClick = 0x08000000,
    RightGripTouch = 0x10000000,
    LeftGripTouch = 0x20000000,
}

/// <summary>Reads a Steam Controller (2026) over the USB puck, Bluetooth or cable and hands it out as a GamePadConnection.
/// Switched off by default. While it runs, the controller no longer moves the mouse (lizard mode off); a few seconds
/// after the node is gone the controller's watchdog turns lizard mode back on.</summary>
[ProcessNode]
public sealed class SteamController : IDisposable
{
    private const double ScanInterval = 2.0;
    private const double LizardInterval = 2.5;   // SDL resends every 3 s; the watchdog is a bit longer
    private const double RumbleInterval = 0.04;  // hardware safety timeout ~50 ms

    private readonly List<SteamPadReader> _readers = new();
    private long _nextScan;
    private long _nextLizard;
    private long _nextRumble;
    private bool _rumbling;
    private bool _wasConnected;
    private SteamPadReader? _active;

    /// <param name="connection">Same type as XInput.Connection; feed it into GamePad and Calibrator.
    /// Slot is -1; the Rumble node recognises it by name and forwards to this node (one frame later).</param>
    /// <param name="connected">True while a Steam Controller sends state.</param>
    /// <param name="deviceName">"Steam Controller (Puck 2)" etc.</param>
    /// <param name="controllerIndex">Puck slot 0..3 (USB interface 2..5), 0 for cable/Bluetooth, -1 when none.</param>
    /// <param name="rawButtons">All button bits incl. paddles L4/L5/R4/R5, Steam, Quick Access, pads, grips (SteamControllerButtons).</param>
    /// <param name="leftPad">Left touchpad -1..1 (y up), zero when not touched.</param>
    /// <param name="rightPad">Right touchpad -1..1 (y up), zero when not touched.</param>
    /// <param name="battery">Battery 0..100, -1 unknown.</param>
    /// <param name="onConnect">True in the frame a controller appears.</param>
    /// <param name="onDisconnect">True in the frame it is gone.</param>
    /// <param name="status">What the node sees: interfaces found, errors.</param>
    /// <param name="enabled">Off by default: nothing is opened and the connection stays disconnected.</param>
    /// <param name="index">Puck slot 0..3; -1 takes the first controller that sends state.</param>
    /// <param name="rumbleLeft">Left motor 0..1 (optional; normally the Rumble node drives it).</param>
    /// <param name="rumbleRight">Right motor 0..1 (optional; normally the Rumble node drives it).</param>
    public void Update(
        out GamePadConnection connection,
        out bool connected,
        out string deviceName,
        out int controllerIndex,
        out int rawButtons,
        out Vector2 leftPad,
        out Vector2 rightPad,
        out int battery,
        out bool onConnect,
        out bool onDisconnect,
        out string status,
        bool enabled = false,
        int index = -1,
        float rumbleLeft = 0f,
        float rumbleRight = 0f)
    {
        long now = Environment.TickCount64;

        // On SteamOS (Proton) Steam owns the controller and hands it to the game as an XInput pad (XInput).
        // Opening the HID device there as well would fight Steam over lizard mode and settings.
        if (!enabled || !OperatingSystem.IsWindows() || Platform.IsSteamOS)
        {
            CloseAll();
            status = !enabled ? "disabled" : Platform.IsSteamOS ? "SteamOS: Steam Input via XInput" : "Windows only";
        }
        else
        {
            _readers.RemoveAll(r =>
            {
                if (r.Alive) return false;
                r.Dispose();
                return true;
            });

            if (now >= _nextScan)
            {
                _nextScan = now + (long)(ScanInterval * 1000);
                Scan();
            }

            status = _readers.Count == 0
                ? "no Steam Controller interface (VID 28DE, PID 1302-1305)"
                : string.Join(", ", _readers.Select(r => r.Describe()));
        }

        // Pick the controller: a fixed slot, or the first that has sent state recently.
        _active = _readers
            .Where(r => r.HasFreshState && (index < 0 || r.Slot == index))
            .OrderBy(r => r.Slot)
            .FirstOrDefault();

        bool ok = _active is not null;

        if (ok && now >= _nextLizard)
        {
            _nextLizard = now + (long)(LizardInterval * 1000);
            foreach (var r in _readers.Where(r => r.HasFreshState))
                r.LizardOff();
        }
        if (!ok)
            _nextLizard = 0; // send at once when a controller (re)appears

        // Rumble: own pins or the Rumble node (SteamRumble); resend while on, one zero packet when it stops.
        var (reqL, reqR) = SteamRumble.Current(now);
        rumbleLeft = Math.Max(rumbleLeft, reqL);
        rumbleRight = Math.Max(rumbleRight, reqR);
        bool wantRumble = ok && (rumbleLeft > 0f || rumbleRight > 0f);
        if (wantRumble && now >= _nextRumble)
        {
            _nextRumble = now + (long)(RumbleInterval * 1000);
            _active!.Rumble(rumbleLeft, rumbleRight);
            _rumbling = true;
        }
        else if (!wantRumble && _rumbling)
        {
            _active?.Rumble(0f, 0f);
            _rumbling = false;
            _nextRumble = 0;
        }

        var snap = ok ? _active!.Snapshot() : default;
        string name = ok ? _active!.Name : "";
        var raw = ok ? ToRaw(snap, name) : GamePadRaw.Disconnected(0);

        onConnect = ok && !_wasConnected;
        onDisconnect = !ok && _wasConnected;
        _wasConnected = ok;

        connection = new GamePadConnection(-1, ok, raw);
        connected = ok;
        deviceName = name;
        controllerIndex = ok ? _active!.Slot : -1;
        rawButtons = ok ? unchecked((int)snap.Buttons) : 0;
        leftPad = ok && (snap.Buttons & (uint)SteamControllerButtons.LeftPadTouch) != 0 ? new Vector2(S(snap.LeftPadX), S(snap.LeftPadY)) : Vector2.Zero;
        rightPad = ok && (snap.Buttons & (uint)SteamControllerButtons.RightPadTouch) != 0 ? new Vector2(S(snap.RightPadX), S(snap.RightPadY)) : Vector2.Zero;
        battery = ok ? snap.Battery : -1;
    }

    private void Scan()
    {
        foreach (var info in SteamHid.Enumerate())
        {
            if (_readers.Any(r => string.Equals(r.Path, info.Path, StringComparison.OrdinalIgnoreCase)))
                continue;
            var reader = SteamPadReader.TryOpen(info);
            if (reader is not null)
                _readers.Add(reader);
        }
    }

    private static GamePadRaw ToRaw(SteamPadState s, string name)
    {
        var t = (SteamControllerButtons)s.Buttons;
        var b = GamePadButtons.None;
        if (t.HasFlag(SteamControllerButtons.A)) b |= GamePadButtons.A;
        if (t.HasFlag(SteamControllerButtons.B)) b |= GamePadButtons.B;
        if (t.HasFlag(SteamControllerButtons.X)) b |= GamePadButtons.X;
        if (t.HasFlag(SteamControllerButtons.Y)) b |= GamePadButtons.Y;
        if (t.HasFlag(SteamControllerButtons.L)) b |= GamePadButtons.LeftShoulder;
        if (t.HasFlag(SteamControllerButtons.R)) b |= GamePadButtons.RightShoulder;
        // SDL maps Menu -> Back and View -> Start for this controller; follow it.
        if (t.HasFlag(SteamControllerButtons.Menu)) b |= GamePadButtons.Back;
        if (t.HasFlag(SteamControllerButtons.View)) b |= GamePadButtons.Start;
        if (t.HasFlag(SteamControllerButtons.L3)) b |= GamePadButtons.LeftThumb;
        if (t.HasFlag(SteamControllerButtons.R3)) b |= GamePadButtons.RightThumb;
        if (t.HasFlag(SteamControllerButtons.DPadUp)) b |= GamePadButtons.DPadUp;
        if (t.HasFlag(SteamControllerButtons.DPadDown)) b |= GamePadButtons.DPadDown;
        if (t.HasFlag(SteamControllerButtons.DPadLeft)) b |= GamePadButtons.DPadLeft;
        if (t.HasFlag(SteamControllerButtons.DPadRight)) b |= GamePadButtons.DPadRight;

        // Sticks are signed 16 bit with y up (SDL negates y for its y-down convention), GamePadRaw wants y up.
        var left = new Vector2(S(s.LeftX), S(s.LeftY));
        var right = new Vector2(S(s.RightX), S(s.RightY));
        // Triggers 0..32767 (SDL: value * 2 - 32768).
        float lt = Math.Clamp(s.TriggerLeft / 32767f, 0f, 1f);
        float rt = Math.Clamp(s.TriggerRight / 32767f, 0f, 1f);
        return new GamePadRaw(0, true, s.Packet, b, left, right, lt, rt, name);
    }

    private static float S(short v) => Math.Clamp(v / 32767f, -1f, 1f);

    private void CloseAll()
    {
        foreach (var r in _readers)
            r.Dispose();
        _readers.Clear();
        _active = null;
        _rumbling = false;
        _nextScan = 0;
    }

    public void Dispose() => CloseAll();
}

/// <summary>Rumble requests from the Rumble node for a Steam Controller connection. Kept as a side channel so the patch
/// needs no link back into SteamController (that would close a cycle through GamePad and the day).</summary>
internal static class SteamRumble
{
    private const long HoldMs = 200; // a request counts this long; the Rumble node sends every frame
    private static float _left, _right;
    private static long _stamp = long.MinValue / 2;

    public static void Request(float left, float right)
    {
        _left = left;
        _right = right;
        _stamp = Environment.TickCount64;
    }

    public static (float Left, float Right) Current(long now) =>
        now - _stamp < HoldMs ? (_left, _right) : (0f, 0f);
}

internal struct SteamPadState
{
    public uint Packet;
    public uint Buttons;
    public short TriggerLeft, TriggerRight, LeftX, LeftY, RightX, RightY;
    public short LeftPadX, LeftPadY, RightPadX, RightPadY;
    public int Battery;
}

/// <summary>One HID collection of a Steam Controller: a reader thread on its own handle, writes on a second handle
/// (a synchronous handle would block feature/output reports behind the pending read).</summary>
internal sealed class SteamPadReader : IDisposable
{
    private const int ReportState = 0x42;
    private const int ReportBattery = 0x43;
    private const int ReportStateBle = 0x45;
    private const int ReportWirelessX = 0x46;
    private const int ReportStateTimestamp = 0x47;
    private const int ReportWireless = 0x79;
    private const long FreshMs = 1500; // the controller streams ~250 Hz; quiet this long = gone

    private readonly SafeFileHandle _read;
    private readonly SafeFileHandle _write;
    private readonly SteamHidInfo _info;
    private readonly Thread _thread;
    private readonly object _lock = new();
    private SteamPadState _state = new() { Battery = -1 };
    private long _lastStateTicks = -FreshMs * 10;
    private volatile bool _alive = true;
    private volatile bool _disposed;
    private int _lizardErrors;
    private string _error = "";

    public string Path => _info.Path;
    public int Slot => _info.Slot;
    public string Name { get; }
    public bool Alive => _alive;
    public bool HasFreshState
    {
        get { lock (_lock) return Environment.TickCount64 - _lastStateTicks < FreshMs; }
    }

    private SteamPadReader(SteamHidInfo info, SafeFileHandle read, SafeFileHandle write)
    {
        _info = info;
        _read = read;
        _write = write;
        Name = info.Pid switch
        {
            0x1304 or 0x1305 => $"Steam Controller (Puck {info.Slot})",
            0x1303 => "Steam Controller (Bluetooth)",
            _ => "Steam Controller",
        };
        _thread = new Thread(ReadLoop) { IsBackground = true, Name = "SteamController " + info.Slot };
        _thread.Start();
    }

    public static SteamPadReader? TryOpen(SteamHidInfo info)
    {
        var read = SteamHid.Open(info.Path, true);
        if (read.IsInvalid)
            return null;
        var write = SteamHid.Open(info.Path, true);
        if (write.IsInvalid)
        {
            read.Dispose();
            return null;
        }
        return new SteamPadReader(info, read, write);
    }

    public string Describe()
    {
        string state = HasFreshState ? "live" : "idle";
        return string.Format(CultureInfo.InvariantCulture, "if{0} {1}{2}", _info.Interface, state,
            _error.Length > 0 ? " (" + _error + ")" : "");
    }

    public SteamPadState Snapshot()
    {
        lock (_lock) return _state;
    }

    /// <summary>Feature report 1: SET_SETTINGS_VALUES (0x87), one setting: LIZARD_MODE (9) = OFF (0).</summary>
    public void LizardOff()
    {
        var buf = new byte[Math.Max(_info.FeatureLength, 64)];
        buf[0] = 1;      // report id
        buf[1] = 0x87;   // ID_SET_SETTINGS_VALUES
        buf[2] = 3;      // one ControllerSetting = 3 bytes
        buf[3] = 9;      // SETTING_LIZARD_MODE
        buf[4] = 0;      // LIZARD_MODE_OFF (ushort LE)
        buf[5] = 0;
        if (!SteamHid.SetFeature(_write, buf, _info.FeatureLength > 0 ? _info.FeatureLength : 64))
        {
            _lizardErrors++;
            _error = "lizard off failed, err " + Marshal.GetLastWin32Error();
        }
        else if (_error.StartsWith("lizard", StringComparison.Ordinal))
            _error = "";
    }

    /// <summary>Output report 0x80 (haptic rumble): type, intensity, left {speed, gain}, right {speed, gain}.</summary>
    public void Rumble(float left, float right)
    {
        int len = _info.OutputLength > 0 ? _info.OutputLength : 10;
        var buf = new byte[Math.Max(len, 10)];
        ushort l = (ushort)(Math.Clamp(left, 0f, 1f) * 65535f);
        ushort r = (ushort)(Math.Clamp(right, 0f, 1f) * 65535f);
        buf[0] = 0x80;
        buf[1] = 0;                  // type
        buf[2] = 0; buf[3] = 0;      // intensity
        buf[4] = (byte)l; buf[5] = (byte)(l >> 8); buf[6] = 0;
        buf[7] = (byte)r; buf[8] = (byte)(r >> 8); buf[9] = 0;
        SteamHid.Write(_write, buf, len);
    }

    private void ReadLoop()
    {
        int len = _info.InputLength > 0 ? _info.InputLength : 64;
        var buf = new byte[Math.Max(len, 64)];
        uint packet = 0;
        try
        {
            while (!_disposed)
            {
                if (!SteamHid.Read(_read, buf, len, out int n))
                {
                    if (!_disposed)
                        _error = "read err " + Marshal.GetLastWin32Error();
                    break;
                }
                if (n < 2)
                    continue;

                switch (buf[0])
                {
                    case ReportState:
                    case ReportStateBle:
                    case ReportStateTimestamp:
                        if (n < 18)
                            break;
                        lock (_lock)
                        {
                            _state.Packet = ++packet;
                            _state.Buttons = BitConverter.ToUInt32(buf, 2);
                            _state.TriggerLeft = BitConverter.ToInt16(buf, 6);
                            _state.TriggerRight = BitConverter.ToInt16(buf, 8);
                            _state.LeftX = BitConverter.ToInt16(buf, 10);
                            _state.LeftY = BitConverter.ToInt16(buf, 12);
                            _state.RightX = BitConverter.ToInt16(buf, 14);
                            _state.RightY = BitConverter.ToInt16(buf, 16);
                            // 0x47 has a 16-bit trackpad timestamp before the pads.
                            int p = buf[0] == ReportStateTimestamp ? 20 : 18;
                            if (n >= p + 10)
                            {
                                _state.LeftPadX = BitConverter.ToInt16(buf, p);
                                _state.LeftPadY = BitConverter.ToInt16(buf, p + 2);
                                _state.RightPadX = BitConverter.ToInt16(buf, p + 6);
                                _state.RightPadY = BitConverter.ToInt16(buf, p + 8);
                            }
                            _lastStateTicks = Environment.TickCount64;
                        }
                        break;
                    case ReportBattery:
                        if (n >= 3)
                            lock (_lock) _state.Battery = buf[2];
                        break;
                    case ReportWireless:
                    case ReportWirelessX:
                        if (buf[1] == 1) // disconnect
                            lock (_lock) _lastStateTicks = -FreshMs * 10;
                        break;
                }
            }
        }
        catch (Exception e)
        {
            _error = e.GetType().Name;
        }
        _alive = false;
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        SteamHid.Cancel(_read);
        _read.Dispose();
        _write.Dispose();
    }
}

internal readonly record struct SteamHidInfo(string Path, int Pid, int Interface, int Slot,
    int InputLength, int OutputLength, int FeatureLength, int UsagePage);

/// <summary>Minimal Windows HID access: enumerate, open, read, write, feature reports.</summary>
internal static class SteamHid
{
    private const int Vid = 0x28DE;
    private static readonly int[] Pids = { 0x1302, 0x1303, 0x1304, 0x1305 }; // wired, BLE, Proteus puck, Nereid puck

    public static List<SteamHidInfo> Enumerate()
    {
        var list = new List<SteamHidInfo>();
        if (!OperatingSystem.IsWindows())
            return list;

        NativeMethods.HidD_GetHidGuid(out var guid);
        var set = NativeMethods.SetupDiGetClassDevsW(ref guid, IntPtr.Zero, IntPtr.Zero, 0x12); // PRESENT | DEVICEINTERFACE
        if (set == IntPtr.Zero || set == new IntPtr(-1))
            return list;
        try
        {
            var data = new SpDeviceInterfaceData { Size = Marshal.SizeOf<SpDeviceInterfaceData>() };
            for (uint i = 0; NativeMethods.SetupDiEnumDeviceInterfaces(set, IntPtr.Zero, ref guid, i, ref data); i++)
            {
                string? path = DetailPath(set, ref data);
                if (path is null)
                    continue;
                var info = Parse(path);
                if (info is not null)
                    list.Add(info.Value);
            }
        }
        finally
        {
            NativeMethods.SetupDiDestroyDeviceInfoList(set);
        }
        return list;
    }

    private static SteamHidInfo? Parse(string path)
    {
        string p = path.ToLowerInvariant();
        if (!p.Contains("vid_28de"))
            return null;
        int pid = Hex(p, "pid_");
        if (Array.IndexOf(Pids, pid) < 0)
            return null;
        int mi = Hex(p, "mi_");
        bool puck = pid is 0x1304 or 0x1305;
        if (puck && (mi < 2 || mi > 5)) // controller interfaces of the puck (SDL)
            return null;

        using var h = Open(path, false);
        if (h.IsInvalid)
            return null;
        if (!NativeMethods.HidD_GetPreparsedData(h, out var pre))
            return null;
        try
        {
            if (NativeMethods.HidP_GetCaps(pre, out var caps) != 0x00110000) // HIDP_STATUS_SUCCESS
                return null;
            if (caps.UsagePage < 0xFF00) // only the vendor collection; mouse/keyboard belong to Windows
                return null;
            return new SteamHidInfo(path, pid, mi, puck ? mi - 2 : 0,
                caps.InputReportByteLength, caps.OutputReportByteLength, caps.FeatureReportByteLength, caps.UsagePage);
        }
        finally
        {
            NativeMethods.HidD_FreePreparsedData(pre);
        }
    }

    private static int Hex(string s, string key)
    {
        int i = s.IndexOf(key, StringComparison.Ordinal);
        if (i < 0)
            return -1;
        i += key.Length;
        int end = i;
        while (end < s.Length && Uri.IsHexDigit(s[end])) end++;
        return int.TryParse(s.AsSpan(i, end - i), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int v) ? v : -1;
    }

    private static string? DetailPath(IntPtr set, ref SpDeviceInterfaceData data)
    {
        NativeMethods.SetupDiGetDeviceInterfaceDetailW(set, ref data, IntPtr.Zero, 0, out uint size, IntPtr.Zero);
        if (size == 0)
            return null;
        var mem = Marshal.AllocHGlobal((int)size);
        try
        {
            Marshal.WriteInt32(mem, IntPtr.Size == 8 ? 8 : 6); // cbSize of SP_DEVICE_INTERFACE_DETAIL_DATA_W
            if (!NativeMethods.SetupDiGetDeviceInterfaceDetailW(set, ref data, mem, size, out _, IntPtr.Zero))
                return null;
            return Marshal.PtrToStringUni(mem + 4);
        }
        finally
        {
            Marshal.FreeHGlobal(mem);
        }
    }

    public static SafeFileHandle Open(string path, bool readWrite) =>
        NativeMethods.CreateFileW(path, readWrite ? 0xC0000000 : 0u, 3u /* share read|write */, IntPtr.Zero, 3u /* OPEN_EXISTING */, 0u, IntPtr.Zero);

    public static unsafe bool Read(SafeFileHandle h, byte[] buf, int len, out int read)
    {
        fixed (byte* p = buf)
        {
            bool ok = NativeMethods.ReadFile(h, p, (uint)len, out uint n, IntPtr.Zero);
            read = (int)n;
            return ok;
        }
    }

    public static unsafe bool Write(SafeFileHandle h, byte[] buf, int len)
    {
        fixed (byte* p = buf)
            return NativeMethods.WriteFile(h, p, (uint)len, out _, IntPtr.Zero);
    }

    public static unsafe bool SetFeature(SafeFileHandle h, byte[] buf, int len)
    {
        fixed (byte* p = buf)
            return NativeMethods.HidD_SetFeature(h, p, (uint)len);
    }

    public static void Cancel(SafeFileHandle h)
    {
        if (!h.IsInvalid && !h.IsClosed)
            NativeMethods.CancelIoEx(h, IntPtr.Zero);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SpDeviceInterfaceData
    {
        public int Size;
        public Guid InterfaceClassGuid;
        public int Flags;
        public IntPtr Reserved;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct HidpCaps
    {
        public ushort Usage, UsagePage, InputReportByteLength, OutputReportByteLength, FeatureReportByteLength;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)] public ushort[] Reserved;
        public ushort NumberLinkCollectionNodes, NumberInputButtonCaps, NumberInputValueCaps, NumberInputDataIndices,
            NumberOutputButtonCaps, NumberOutputValueCaps, NumberOutputDataIndices,
            NumberFeatureButtonCaps, NumberFeatureValueCaps, NumberFeatureDataIndices;
    }

    private static unsafe class NativeMethods
    {
        [DllImport("hid.dll")] public static extern void HidD_GetHidGuid(out Guid guid);
        [DllImport("hid.dll", SetLastError = true)] public static extern bool HidD_GetPreparsedData(SafeFileHandle h, out IntPtr data);
        [DllImport("hid.dll")] public static extern bool HidD_FreePreparsedData(IntPtr data);
        [DllImport("hid.dll")] public static extern int HidP_GetCaps(IntPtr data, out HidpCaps caps);
        [DllImport("hid.dll", SetLastError = true)] public static extern bool HidD_SetFeature(SafeFileHandle h, byte* buf, uint len);

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr SetupDiGetClassDevsW(ref Guid guid, IntPtr enumerator, IntPtr parent, uint flags);
        [DllImport("setupapi.dll", SetLastError = true)]
        public static extern bool SetupDiEnumDeviceInterfaces(IntPtr set, IntPtr devInfo, ref Guid guid, uint index, ref SpDeviceInterfaceData data);
        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool SetupDiGetDeviceInterfaceDetailW(IntPtr set, ref SpDeviceInterfaceData data, IntPtr detail, uint size, out uint required, IntPtr devInfo);
        [DllImport("setupapi.dll")] public static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern SafeFileHandle CreateFileW(string name, uint access, uint share, IntPtr security, uint creation, uint flags, IntPtr template);
        [DllImport("kernel32.dll", SetLastError = true)] public static extern bool ReadFile(SafeFileHandle h, byte* buf, uint len, out uint read, IntPtr overlapped);
        [DllImport("kernel32.dll", SetLastError = true)] public static extern bool WriteFile(SafeFileHandle h, byte* buf, uint len, out uint written, IntPtr overlapped);
        [DllImport("kernel32.dll")] public static extern bool CancelIoEx(SafeFileHandle h, IntPtr overlapped);
    }
}

