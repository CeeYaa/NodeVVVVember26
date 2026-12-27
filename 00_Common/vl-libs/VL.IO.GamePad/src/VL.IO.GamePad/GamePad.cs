// Connection + calibration in, usable signals out. This is the node a patch reads.
namespace VL.IO.GamePad;

/// <summary>Processed controller state of one frame. Read it with the getters or IsDown / WasPressed.</summary>
public sealed record GamePadState
{

    public int Slot { get; init; } = -1;
    public bool Connected { get; init; }
    /// <summary>The unprocessed values the state was made from.</summary>
    public GamePadRaw Raw { get; init; } = GamePadRaw.Disconnected(0);
    /// <summary>Left stick after center, range, dead zone and curve; -1..1, y up.</summary>
    public Vector2 LeftStick { get; init; }
    public Vector2 RightStick { get; init; }
    public float LeftTrigger { get; init; }
    public float RightTrigger { get; init; }
    /// <summary>Buttons held, after the mapping.</summary>
    public GamePadButtons Buttons { get; init; }
    /// <summary>Buttons that went down this frame.</summary>
    public GamePadButtons Pressed { get; init; }
    /// <summary>Buttons that went up this frame.</summary>
    public GamePadButtons Released { get; init; }
    /// <summary>D-pad as a vector, y up.</summary>
    public Vector2 DPad { get; init; }

    public bool IsDown(GamePadButtons button) => button != GamePadButtons.None && (Buttons & button) == button;
    public bool WasPressed(GamePadButtons button) => (Pressed & button) != 0;
    public bool WasReleased(GamePadButtons button) => (Released & button) != 0;

    public static GamePadState Empty { get; } = new();
}

/// <summary>Fixed order of the buttons in every spread the input nodes hand out.</summary>
public static class GamePadLayout
{
    internal static readonly GamePadButtons[] Order =
    {
        GamePadButtons.A, GamePadButtons.B, GamePadButtons.X, GamePadButtons.Y,
        GamePadButtons.DPadUp, GamePadButtons.DPadDown, GamePadButtons.DPadLeft, GamePadButtons.DPadRight,
        GamePadButtons.LeftShoulder, GamePadButtons.RightShoulder, GamePadButtons.LeftThumb, GamePadButtons.RightThumb,
        GamePadButtons.Back, GamePadButtons.Start,
    };

    /// <summary>The buttons in the order of Button States.</summary>
    public static Spread<GamePadButtons> Buttons() => Order.ToSpread();

    /// <summary>Short labels in the order of Button States: A B X Y ↑ ↓ ← → LB RB L3 R3 View Menu.</summary>
    public static Spread<string> Labels() => new[]
    {
        "A", "B", "X", "Y", "Up", "Down", "Left", "Right", "LB", "RB", "L3", "R3", "View", "Menu",
    }.ToSpread();
}

/// <summary>Turns a connection and a calibration into the signals a scene needs.</summary>
[ProcessNode]
public sealed class GamePad
{
    private static readonly GamePadCalibration DefaultCalibration = new();
    private GamePadButtons _previous;
    private readonly bool[] _states = new bool[GamePadLayout.Order.Length];

    /// <param name="state">Everything in one object, for nodes further down (getters, IsDown, WasPressed).</param>
    /// <param name="connected">True while a controller is there.</param>
    /// <param name="leftStick">-1..1, y up, calibrated.</param>
    /// <param name="rightStick">-1..1, y up, calibrated.</param>
    /// <param name="leftTrigger">0..1, calibrated.</param>
    /// <param name="rightTrigger">0..1, calibrated.</param>
    /// <param name="dPad">D-pad as a vector, y up.</param>
    /// <param name="buttons">Buttons held, after the mapping.</param>
    /// <param name="pressed">Buttons that went down this frame.</param>
    /// <param name="buttonStates">Held per button, order as GamePadLayout.Buttons.</param>
    /// <param name="leftStickRaw">Left stick before calibration, for display and diagnosis.</param>
    /// <param name="rightStickRaw">Right stick before calibration.</param>
    /// <param name="connection">From XInput.</param>
    /// <param name="calibration">From Calibrator; without one the XInput defaults apply.</param>
    public void Update(
        out GamePadState state,
        out bool connected,
        out Vector2 leftStick,
        out Vector2 rightStick,
        out float leftTrigger,
        out float rightTrigger,
        out Vector2 dPad,
        out GamePadButtons buttons,
        out GamePadButtons pressed,
        out Spread<bool> buttonStates,
        out Vector2 leftStickRaw,
        out Vector2 rightStickRaw,
        GamePadConnection? connection,
        GamePadCalibration? calibration)
    {
        var raw = connection?.Raw ?? GamePadRaw.Disconnected(0);
        var cal = calibration ?? DefaultCalibration;

        var mapped = raw.Connected ? cal.MapButtons(raw.Buttons) : GamePadButtons.None;
        bool on = raw.Connected;
        bool Down(GamePadButtons b) => (mapped & b) == b;
        var current = new GamePadState
        {
            Slot = connection?.Slot ?? -1,
            Connected = on,
            Raw = raw,
            LeftStick = on ? cal.ApplyLeft(raw.LeftStick) : Vector2.Zero,
            RightStick = on ? cal.ApplyRight(raw.RightStick) : Vector2.Zero,
            LeftTrigger = on ? cal.ApplyTrigger(raw.LeftTrigger) : 0f,
            RightTrigger = on ? cal.ApplyTrigger(raw.RightTrigger) : 0f,
            Buttons = mapped,
            Pressed = mapped & ~_previous,
            Released = _previous & ~mapped,
            DPad = new Vector2(
                (Down(GamePadButtons.DPadRight) ? 1 : 0) - (Down(GamePadButtons.DPadLeft) ? 1 : 0),
                (Down(GamePadButtons.DPadUp) ? 1 : 0) - (Down(GamePadButtons.DPadDown) ? 1 : 0)),
        };
        _previous = mapped;
        var _state = current;

        for (int i = 0; i < _states.Length; i++)
            _states[i] = _state.IsDown(GamePadLayout.Order[i]);

        state = _state;
        connected = _state.Connected;
        leftStick = _state.LeftStick;
        rightStick = _state.RightStick;
        leftTrigger = _state.LeftTrigger;
        rightTrigger = _state.RightTrigger;
        dPad = _state.DPad;
        buttons = _state.Buttons;
        pressed = _state.Pressed;
        buttonStates = _states.ToSpread();
        leftStickRaw = raw.LeftStick;
        rightStickRaw = raw.RightStick;
    }
}
