// One node for every controller: polls XInput, the Steam Controller and HID pads side by side and hands out
// the connection of the one that was used last. A mouse-driven pad (DummyPad, Skia package) can be fed in.
namespace VL.IO.GamePad;

/// <summary>Which source GamePadDevice hands on.</summary>
public enum GamePadMode
{
    /// <summary>The controller that was used last.</summary>
    Auto,
    /// <summary>XInput only (Xbox pads, and every pad under Steam Input).</summary>
    XInput,
    /// <summary>Steam Controller (2026) read directly, without Steam.</summary>
    SteamController,
    /// <summary>HID pad: Switch Pro, Joy-Con or generic.</summary>
    HID,
    /// <summary>The connection on the Dummy input.</summary>
    Dummy,
}

/// <summary>Connects to whatever game controller is there. Connection goes into GamePad, Calibrator and Rumble.</summary>
[ProcessNode]
public sealed class GamePadDevice : IDisposable
{
    // Priority when several are connected and none has been used yet, and for ties: XInput first, because under
    // Steam Input the same physical pad can show up as XInput and as HID at once.
    private const int None = -1, XInputIndex = 0, SteamIndex = 1, HidIndex = 2, DummyIndex = 3, Count = 4;
    private static readonly string[] Names = { "XInput", "SteamController", "HID", "Dummy" };

    private readonly XInput _xinput = new();
    private readonly SteamController _steam = new();
    private readonly HID _hid = new();
    private readonly GamePadConnection[] _current = new GamePadConnection[Count];
    private readonly GamePadRaw[] _previous = Enumerable.Range(0, Count).Select(GamePadRaw.Disconnected).ToArray();
    private static readonly GamePadConnection Nothing = new(-1, false, GamePadRaw.Disconnected(0));
    private int _active = None;
    private bool _wasConnected;

    /// <param name="connection">The chosen controller; into GamePad, Calibrator and Rumble.</param>
    /// <param name="connected">True while the chosen controller is there.</param>
    /// <param name="source">XInput, SteamController, HID, Dummy or none.</param>
    /// <param name="deviceName">Name of the chosen controller.</param>
    /// <param name="onConnect">True in the frame a controller appears after there was none.</param>
    /// <param name="onDisconnect">True in the frame the last one is gone.</param>
    /// <param name="status">What each source sees, for diagnosis.</param>
    /// <param name="mode">Auto follows the controller used last; the others force one source.</param>
    /// <param name="useSteamController">Read the Steam Controller directly. While on, it no longer moves the mouse.</param>
    /// <param name="dummy">Optional connection from DummyPad.</param>
    /// <param name="dummyActive">From DummyPad.Active; in Auto the dummy takes over while it is used.</param>
    public void Update(
        out GamePadConnection connection,
        out bool connected,
        out string source,
        out string deviceName,
        out bool onConnect,
        out bool onDisconnect,
        out string status,
        GamePadMode mode = GamePadMode.Auto,
        bool useSteamController = true,
        GamePadConnection? dummy = null,
        bool dummyActive = false)
    {
        bool auto = mode == GamePadMode.Auto;

        _xinput.Update(out var xi, out _, out _, out _, out _, out _, out _, out _);

        bool steamOn = mode == GamePadMode.SteamController || (auto && useSteamController);
        _steam.Update(out var sc, out _, out _, out _, out _, out _, out _, out _, out _, out _, out var steamStatus,
            enabled: steamOn);

        // Under Proton, Steam Input already delivers every pad as XInput; a HID duplicate would only compete.
        bool hidOn = mode == GamePadMode.HID || (auto && !Platform.IsSteamOS);
        _hid.Update(out var hid, out _, out var hidName, out _, out _, out _, out _, out _, out _, enabled: hidOn);

        _current[XInputIndex] = xi;
        _current[SteamIndex] = sc;
        _current[HidIndex] = hid;
        _current[DummyIndex] = dummy ?? Nothing;

        int chosen = mode switch
        {
            GamePadMode.XInput => XInputIndex,
            GamePadMode.SteamController => SteamIndex,
            GamePadMode.HID => HidIndex,
            GamePadMode.Dummy => DummyIndex,
            _ => FollowLastUsed(dummyActive),
        };

        for (int i = 0; i < Count; i++)
            _previous[i] = _current[i].Raw;

        connection = chosen == None ? Nothing : _current[chosen];
        connected = connection.Connected;
        source = connected ? Names[chosen] : "none";
        deviceName = !connected ? "" : chosen == HidIndex ? hidName : connection.DeviceName;
        onConnect = connected && !_wasConnected;
        onDisconnect = !connected && _wasConnected;
        _wasConnected = connected;
        status = $"XInput: {(xi.Connected ? "slot " + xi.Slot : "-")} | SteamController: {steamStatus} | HID: {(hid.Connected ? hidName : hidOn ? "-" : "off")}";
    }

    private int FollowLastUsed(bool dummyActive)
    {
        if (dummyActive && _current[DummyIndex].Connected)
            return _active = DummyIndex;

        // Used = was connected before AND someone touched it. A pad that just appeared does not count, so a
        // controller that is merely switched on cannot take over from the one in use.
        bool Used(int i) => _current[i].Connected && _previous[i].Connected && XInput.Touched(_previous[i], _current[i].Raw);

        // Stay with the current one while it is the one being used.
        if (_active == None || !Used(_active))
        {
            for (int i = 0; i < DummyIndex; i++)
                if (Used(i))
                {
                    _active = i;
                    break;
                }
        }

        if (_active == None || !_current[_active].Connected)
        {
            _active = None;
            for (int i = 0; i < Count; i++)
                if (_current[i].Connected)
                {
                    _active = i;
                    break;
                }
        }
        return _active;
    }

    public void Dispose() => _steam.Dispose();
}
