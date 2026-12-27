namespace VL.IO.GamePad;

/// <summary>Which controller SourceSelector hands on.</summary>
public enum SourceMode
{
    /// <summary>Dummy while it is being used; otherwise XInput on SteamOS (Steam Input), HID elsewhere;
    /// if that one is not connected, the other real one, and finally the dummy.</summary>
    Auto,
    /// <summary>XInput; on SteamOS the virtual Steam Input pad.</summary>
    XInput,
    /// <summary>HID: Switch Pro, Joy-Con or a generic HID pad (USB or Bluetooth).</summary>
    HID,
    /// <summary>DummyPad: the mouse overlay.</summary>
    Dummy,
}

/// <summary>Picks one of three connections (XInput, HID, Dummy) and hands it to GamePad.</summary>
[ProcessNode]
public sealed class SourceSelector
{
    /// <param name="connection">The chosen one; into GamePad and Rumble.</param>
    /// <param name="source">Name of the chosen source, for a HUD or log.</param>
    /// <param name="index">0 XInput, 1 HID, 2 Dummy, -1 none.</param>
    /// <param name="xInput">From XInput.</param>
    /// <param name="hid">From HID.</param>
    /// <param name="dummy">From DummyPad.</param>
    /// <param name="dummyActive">From DummyPad.Active; in Auto the dummy takes over while it is used.</param>
    /// <param name="isSteamOS">From SteamOsDetect; decides the preferred real pad in Auto.</param>
    /// <param name="mode">Auto, or force one source.</param>
    public void Update(
        out GamePadConnection? connection,
        out string source,
        out int index,
        GamePadConnection? xInput,
        GamePadConnection? hid,
        GamePadConnection? dummy,
        bool dummyActive = false,
        bool isSteamOS = false,
        SourceMode mode = SourceMode.Auto)
    {
        index = mode switch
        {
            SourceMode.XInput => 0,
            SourceMode.HID => 1,
            SourceMode.Dummy => 2,
            _ => Auto(xInput, hid, dummy, dummyActive, isSteamOS),
        };
        connection = index switch { 0 => xInput, 1 => hid, 2 => dummy, _ => null };
        source = index switch { 0 => "XInput", 1 => "HID", 2 => "Dummy", _ => "none" };
    }

    private static int Auto(GamePadConnection? xInput, GamePadConnection? hid, GamePadConnection? dummy, bool dummyActive, bool isSteamOS)
    {
        bool d = dummy?.Connected == true;
        if (d && dummyActive)
            return 2;
        int first = isSteamOS ? 0 : 1, second = isSteamOS ? 1 : 0;
        bool Connected(int i) => (i == 0 ? xInput : hid)?.Connected == true;
        if (Connected(first))
            return first;
        if (Connected(second))
            return second;
        if (d)
            return 2;
        return first;
    }
}

