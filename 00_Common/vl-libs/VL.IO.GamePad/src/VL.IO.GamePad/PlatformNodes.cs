namespace VL.IO.GamePad.Advanced;

/// <summary>What the program sees of its surroundings: Windows or Proton, started by Steam or not, and the keys
/// and mouse buttons that arrive (Steam Input can send trackpads and back buttons as those).</summary>
[ProcessNode]
public sealed class PlatformInfo
{
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();
    private double _lastTime;
    private float _fps;

    /// <param name="description">e.g. "Wine 10.0 (Proton), started by Steam (App 2643400161)".</param>
    /// <param name="isWine">True under Proton/Wine.</param>
    /// <param name="startedBySteam">True when Steam set SteamAppId, i.e. Steam Input is in the chain.</param>
    /// <param name="keys">Watched keys held right now.</param>
    /// <param name="mouseButtons">Mouse buttons held right now.</param>
    /// <param name="cursor">Cursor position in screen pixels.</param>
    /// <param name="fps">Update rate of this node, smoothed.</param>
    public void Update(
        out string description,
        out bool isWine,
        out bool startedBySteam,
        out Spread<string> keys,
        out Spread<string> mouseButtons,
        out Vector2 cursor,
        out float fps)
    {
        double now = _clock.Elapsed.TotalSeconds;
        double dt = now - _lastTime;
        _lastTime = now;
        if (dt > 0)
            _fps = _fps <= 0 ? (float)(1 / dt) : _fps * 0.95f + 0.05f * (float)(1 / dt);

        description = Platform.Description;
        isWine = Platform.IsWine;
        startedBySteam = Platform.StartedBySteam;
        keys = Platform.KeysDown().ToSpread();
        mouseButtons = Platform.MouseDown().ToSpread();
        var (x, y) = Platform.Cursor();
        cursor = new Vector2(x, y);
        fps = MathF.Round(_fps);
    }
}

/// <summary>Which controller path the exe takes.</summary>
public enum PlatformMode
{
    /// <summary>SteamOS if the exe runs under Proton/Wine (or SteamDeck=1), otherwise Controller.</summary>
    Auto,
    /// <summary>Force the direct path: HID pad (Switch Pro etc.) on Windows.</summary>
    Controller,
    /// <summary>Force the Steam Input path: XInput from the virtual pad.</summary>
    SteamOS,
}

/// <summary>Detects whether the exe runs on SteamOS. Feed it into SourceSelector.IsSteamOS:
/// false = Controller (HID), true = SteamOS (XInput via Steam Input).</summary>
[ProcessNode]
public sealed class SteamOsDetect
{
    /// <param name="mode">Auto detects; the other two override it for testing.</param>
    /// <param name="isSteamOS">True when the SteamOS path applies. Wire to SourceSelector.IsSteamOS.</param>
    /// <param name="platform">e.g. "SteamOS" or "Controller", for a HUD or log.</param>
    /// <param name="description">Full platform text, e.g. "Wine 10.0 (Proton), started by Steam (App 123)".</param>
    public void Update(
        out bool isSteamOS,
        out string platform,
        out string description,
        PlatformMode mode = PlatformMode.Auto)
    {
        isSteamOS = mode switch
        {
            PlatformMode.Controller => false,
            PlatformMode.SteamOS => true,
            _ => Platform.IsSteamOS,
        };
        platform = isSteamOS ? "SteamOS" : "Controller";
        description = Platform.Description;
    }
}
