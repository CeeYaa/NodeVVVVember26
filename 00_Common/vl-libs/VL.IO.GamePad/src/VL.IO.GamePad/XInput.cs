// Connection: which controller, is it there, what does it send raw. Nothing is interpreted here.
namespace VL.IO.GamePad;

/// <summary>One controller connection as seen by the program in this frame. Read it with the getters,
/// or pass it to GamePad, Calibrator and Rumble.</summary>
/// <param name="Slot">XInput slot 0..3, or -1 when no controller is there.</param>
/// <param name="Connected">True while a controller is in the slot.</param>
/// <param name="Raw">Unprocessed values of this frame.</param>
public sealed record GamePadConnection(int Slot, bool Connected, GamePadRaw Raw)
{
    /// <summary>XInput device subtype, e.g. "GamePad". Steam Input's virtual pad reports itself as GamePad.</summary>
    public string DeviceName => Raw.DeviceName;
    /// <summary>Which XInput DLL answered, e.g. "xinput1_4.dll".</summary>
    public string Backend => XInputNative.LibraryName;
}

/// <summary>Connects to an XInput controller and hands out its raw state every frame.</summary>
[ProcessNode]
public sealed class XInput
{
    private readonly XInputPoller _poller = new();
    private bool _wasConnected;

    /// <param name="connection">The connection; feed it into GamePad, Calibrator and Rumble.</param>
    /// <param name="connected">True while a controller is in the active slot.</param>
    /// <param name="activeSlot">The slot in use, -1 when none.</param>
    /// <param name="deviceName">XInput subtype of the active controller.</param>
    /// <param name="slots">Per slot 0..3: is something connected.</param>
    /// <param name="onConnect">True in the frame a controller appears.</param>
    /// <param name="onDisconnect">True in the frame it is gone.</param>
    /// <param name="backend">XInput DLL that was loaded, empty if none.</param>
    /// <param name="slot">XInput slot 0..3; -1 takes the first connected one.</param>
    public void Update(
        out GamePadConnection connection,
        out bool connected,
        out int activeSlot,
        out string deviceName,
        out Spread<bool> slots,
        out bool onConnect,
        out bool onDisconnect,
        out string backend,
        int slot = -1)
    {
        _poller.Poll();
        int active = slot >= 0 && slot < XInputNative.SlotCount ? slot : FollowLastUsed();
        var raw = active >= 0 ? _poller.Pads[active] : GamePadRaw.Disconnected(Math.Max(slot, 0));

        var current = new GamePadConnection(raw.Connected ? active : -1, raw.Connected, raw);

        onConnect = raw.Connected && !_wasConnected;
        onDisconnect = !raw.Connected && _wasConnected;
        _wasConnected = raw.Connected;

        connection = current;
        connected = raw.Connected;
        activeSlot = current.Slot;
        deviceName = raw.DeviceName;
        slots = _poller.Pads.Select(p => p.Connected).ToSpread();
        backend = XInputNative.LibraryName;
    }

    // Slot -1: the controller that was used last leads. On the Deck, Steam Input hands out one virtual pad per
    // controller (built-in controls, Steam Controller, ...); with "first connected" only the built-in one would count.
    private readonly GamePadRaw[] _previous = Enumerable.Range(0, XInputNative.SlotCount).Select(GamePadRaw.Disconnected).ToArray();
    private int _lastUsed = -1;

    private int FollowLastUsed()
    {
        var pads = _poller.Pads;
        for (int i = 0; i < pads.Count; i++)
        {
            var now = pads[i];
            var before = _previous[i];
            if (now.Connected && i != _lastUsed && Touched(before, now))
                _lastUsed = i;
            _previous[i] = now;
        }
        if (_lastUsed < 0 || !pads[_lastUsed].Connected)
            _lastUsed = _poller.FirstConnected();
        return _lastUsed;
    }

    /// <summary>A new button press, or a stick/trigger pushed past half way (not just noise).</summary>
    internal static bool Touched(GamePadRaw before, GamePadRaw now)
    {
        if ((now.Buttons & ~before.Buttons) != GamePadButtons.None)
            return true;
        static bool Past(float a, float b) => a < 0.5f && b >= 0.5f;
        return Past(before.LeftStick.Length(), now.LeftStick.Length())
            || Past(before.RightStick.Length(), now.RightStick.Length())
            || Past(before.LeftTrigger, now.LeftTrigger)
            || Past(before.RightTrigger, now.RightTrigger);
    }
}

/// <summary>Drives the two rumble motors of a connection; stops them when the values drop to 0 or the node goes away.</summary>
[ProcessNode]
public sealed class Rumble : IDisposable
{
    private int _slot = -1;

    /// <param name="connection">From XInput.</param>
    /// <param name="left">Low-frequency motor 0..1.</param>
    /// <param name="right">High-frequency motor 0..1.</param>
    public void Update(GamePadConnection? connection, float left = 0f, float right = 0f)
    {
        // Steam Controller from SteamController: no XInput slot, the request goes to SteamController (next frame).
        if (connection is { Connected: true, Slot: < 0 } && connection.DeviceName.StartsWith("Steam Controller", StringComparison.Ordinal))
            SteamRumble.Request(left, right);

        int slot = connection?.Connected == true ? connection.Slot : -1;
        if (slot != _slot && _slot >= 0)
            XInputNative.SetVibration(_slot, 0f, 0f);
        if (slot >= 0 && (left > 0f || right > 0f))
        {
            XInputNative.SetVibration(slot, left, right);
            _slot = slot;
        }
        else if (_slot >= 0)
        {
            XInputNative.SetVibration(_slot, 0f, 0f);
            _slot = -1;
        }
    }

    public void Dispose()
    {
        if (_slot >= 0)
            XInputNative.SetVibration(_slot, 0f, 0f);
    }
}
