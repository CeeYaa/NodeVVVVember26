// Calibration and button mapping as plain data with getters and setters, plus the node that measures it.
using System.Text.Json;
using System.Text.Json.Serialization;

namespace VL.IO.GamePad;

/// <summary>Physical button Source arrives as logical button Target. Unmapped buttons pass through unchanged.</summary>
public sealed record ButtonMapping(GamePadButtons Source, GamePadButtons Target);

/// <summary>How raw controller values become usable signals. Create it, set properties, or let Calibrator measure it.</summary>
public sealed record GamePadCalibration
{
    // XInput's documented default dead zones.
    public const float DefaultLeftDeadZone = 7849f / 32767f;
    public const float DefaultRightDeadZone = 8689f / 32767f;
    public const float DefaultTriggerDeadZone = 30f / 255f;

    /// <summary>Radial dead zone of the left stick, 0..1 of the raw range.</summary>
    public float LeftDeadZone { get; init; } = DefaultLeftDeadZone;
    /// <summary>Radial dead zone of the right stick.</summary>
    public float RightDeadZone { get; init; } = DefaultRightDeadZone;
    /// <summary>Trigger values below this count as 0; the rest is rescaled to 0..1.</summary>
    public float TriggerDeadZone { get; init; } = DefaultTriggerDeadZone;
    /// <summary>Raw position of the left stick at rest; subtracted before the dead zone.</summary>
    public Vector2 LeftCenter { get; init; }
    /// <summary>Raw position of the right stick at rest.</summary>
    public Vector2 RightCenter { get; init; }
    /// <summary>Largest raw deflection the left stick reaches; values are divided by it.</summary>
    public float LeftRange { get; init; } = 1f;
    /// <summary>Largest raw deflection the right stick reaches.</summary>
    public float RightRange { get; init; } = 1f;
    public bool InvertLeftY { get; init; }
    public bool InvertRightY { get; init; }
    /// <summary>Response exponent after the dead zone: 1 linear, 2 finer control near the center.</summary>
    public float Curve { get; init; } = 1f;
    /// <summary>Button remapping, applied before everything else reads the buttons.</summary>
    [JsonIgnore]
    public Spread<ButtonMapping> Mapping { get; init; } = Spread<ButtonMapping>.Empty;

    // JSON cannot serialize Spread; this mirrors Mapping for Save and Load.
    [JsonPropertyName("Mapping")]
    public List<ButtonMapping> MappingList
    {
        get => Mapping.ToList();
        init => Mapping = value.ToSpread();
    }

    public GamePadButtons MapButtons(GamePadButtons raw)
    {
        if (Mapping.IsEmpty)
            return raw;
        var result = raw;
        foreach (var map in Mapping)
            result &= ~map.Source;
        foreach (var map in Mapping)
            if ((raw & map.Source) == map.Source && map.Source != GamePadButtons.None)
                result |= map.Target;
        return result;
    }

    public Vector2 ApplyLeft(Vector2 raw) => ApplyStick(raw, LeftCenter, LeftRange, LeftDeadZone, InvertLeftY);
    public Vector2 ApplyRight(Vector2 raw) => ApplyStick(raw, RightCenter, RightRange, RightDeadZone, InvertRightY);

    public float ApplyTrigger(float raw)
    {
        float dz = Math.Clamp(TriggerDeadZone, 0f, 0.95f);
        return raw <= dz ? 0f : Math.Clamp((raw - dz) / (1f - dz), 0f, 1f);
    }

    private Vector2 ApplyStick(Vector2 raw, Vector2 center, float range, float deadZone, bool invertY)
    {
        var v = (raw - center) / Math.Max(range, 0.1f);
        float length = v.Length();
        deadZone = Math.Clamp(deadZone, 0f, 0.95f);
        if (length <= deadZone || length <= 0f)
            return Vector2.Zero;
        float scaled = Math.Min((length - deadZone) / (1f - deadZone), 1f);
        if (Curve > 0f && Curve != 1f)
            scaled = MathF.Pow(scaled, Curve);
        v = v / length * scaled;
        return invertY ? new Vector2(v.X, -v.Y) : v;
    }

    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
    }

    public static GamePadCalibration Load(string path) =>
        JsonSerializer.Deserialize<GamePadCalibration>(File.ReadAllText(path), JsonOptions) ?? new GamePadCalibration();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter(), new Vector2Converter() },
    };

    private sealed class Vector2Converter : JsonConverter<Vector2>
    {
        public override Vector2 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var values = JsonSerializer.Deserialize<float[]>(ref reader) ?? new float[2];
            return new Vector2(values.ElementAtOrDefault(0), values.ElementAtOrDefault(1));
        }

        public override void Write(Utf8JsonWriter writer, Vector2 value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            writer.WriteNumberValue(value.X);
            writer.WriteNumberValue(value.Y);
            writer.WriteEndArray();
        }
    }
}

/// <summary>Holds a GamePadCalibration and measures it from the live controller:
/// Measure Center (hands off, 1 s) finds the rest position and suggests dead zones,
/// Measure Range (circle both sticks while on) finds how far they reach.</summary>
[ProcessNode]
public sealed class Calibrator
{
    private const int CenterFrames = 60;
    private const float DeadZoneMargin = 0.03f;

    private Vector2 _leftCenter, _rightCenter;
    private float _leftRange = 1f, _rightRange = 1f;
    private GamePadCalibration _output = new();
    private int _centerFrames = -1;
    private Vector2 _sumLeft, _sumRight;
    private readonly List<Vector2> _samplesLeft = new(), _samplesRight = new();
    private float _rangeLeft, _rangeRight;
    private bool _measuringRange;
    private bool _lastCenter, _lastReset, _lastSave, _lastLoad;
    private string _status = "default calibration";
    private float _suggestLeft = GamePadCalibration.DefaultLeftDeadZone, _suggestRight = GamePadCalibration.DefaultRightDeadZone;

    /// <param name="calibration">Feed into GamePad. A new instance whenever something changes.</param>
    /// <param name="status">What the calibrator did last.</param>
    /// <param name="measuring">True while a measurement runs.</param>
    /// <param name="suggestedLeftDeadZone">From the last center measurement: rest noise plus margin.</param>
    /// <param name="suggestedRightDeadZone">Same for the right stick.</param>
    /// <param name="connection">From XInput.</param>
    /// <param name="measureCenter">Trigger: one second hands off measures the rest position.</param>
    /// <param name="measureRange">While on, circle both sticks along the rim.</param>
    /// <param name="useSuggestedDeadZones">Uses the measured dead zones instead of the pins below.</param>
    /// <param name="leftDeadZone">Radial dead zone of the left stick.</param>
    /// <param name="rightDeadZone">Radial dead zone of the right stick.</param>
    /// <param name="triggerDeadZone">Trigger values below this count as 0.</param>
    /// <param name="invertLeftY">Flips the left stick's y axis.</param>
    /// <param name="invertRightY">Flips the right stick's y axis.</param>
    /// <param name="curve">Response exponent; 1 linear.</param>
    /// <param name="mapping">Button remapping, e.g. ButtonMapping (A → B) to swap a Nintendo-style layout.</param>
    /// <param name="reset">Trigger: forgets the measured center and range.</param>
    /// <param name="path">JSON file for Save and Load.</param>
    /// <param name="save">Trigger: writes the calibration to Path.</param>
    /// <param name="load">Trigger: reads measured center, range and mapping from Path.</param>
    public void Update(
        out GamePadCalibration calibration,
        out string status,
        out bool measuring,
        out float suggestedLeftDeadZone,
        out float suggestedRightDeadZone,
        GamePadConnection? connection,
        bool measureCenter = false,
        bool measureRange = false,
        bool useSuggestedDeadZones = false,
        float leftDeadZone = GamePadCalibration.DefaultLeftDeadZone,
        float rightDeadZone = GamePadCalibration.DefaultRightDeadZone,
        float triggerDeadZone = GamePadCalibration.DefaultTriggerDeadZone,
        bool invertLeftY = false,
        bool invertRightY = false,
        float curve = 1f,
        Spread<ButtonMapping>? mapping = null,
        bool reset = false,
        string path = "",
        bool save = false,
        bool load = false)
    {
        var raw = connection?.Raw ?? GamePadRaw.Disconnected(0);

        if (reset && !_lastReset)
        {
            _leftCenter = _rightCenter = Vector2.Zero;
            _leftRange = _rightRange = 1f;
            _suggestLeft = GamePadCalibration.DefaultLeftDeadZone;
            _suggestRight = GamePadCalibration.DefaultRightDeadZone;
            _status = "reset to defaults";
        }
        _lastReset = reset;

        if (load && !_lastLoad && !string.IsNullOrWhiteSpace(path))
        {
            try
            {
                var loaded = GamePadCalibration.Load(path);
                _leftCenter = loaded.LeftCenter;
                _rightCenter = loaded.RightCenter;
                _leftRange = loaded.LeftRange;
                _rightRange = loaded.RightRange;
                _status = "loaded " + Path.GetFileName(path);
            }
            catch (Exception e) { _status = "load failed: " + e.Message; }
        }
        _lastLoad = load;

        // Center: average over one second, rest noise becomes the suggested dead zone.
        if (measureCenter && !_lastCenter && raw.Connected)
        {
            _centerFrames = 0;
            _sumLeft = _sumRight = Vector2.Zero;
            _samplesLeft.Clear();
            _samplesRight.Clear();
            _status = "measuring center: hands off";
        }
        _lastCenter = measureCenter;
        if (_centerFrames >= 0 && raw.Connected)
        {
            _sumLeft += raw.LeftStick;
            _sumRight += raw.RightStick;
            _samplesLeft.Add(raw.LeftStick);
            _samplesRight.Add(raw.RightStick);
            if (++_centerFrames >= CenterFrames)
            {
                var left = _sumLeft / _centerFrames;
                var right = _sumRight / _centerFrames;
                _leftCenter = left;
                _rightCenter = right;
                _suggestLeft = MathF.Round(_samplesLeft.Max(s => (s - left).Length()) + DeadZoneMargin, 3);
                _suggestRight = MathF.Round(_samplesRight.Max(s => (s - right).Length()) + DeadZoneMargin, 3);
                _status = $"center L {left.X:0.000},{left.Y:0.000}  R {right.X:0.000},{right.Y:0.000}";
                _centerFrames = -1;
            }
        }

        // Range: largest distance from the center while the pin is on.
        if (measureRange && raw.Connected)
        {
            if (!_measuringRange)
            {
                _rangeLeft = _rangeRight = 0f;
                _status = "measuring range: circle both sticks";
            }
            _rangeLeft = MathF.Max(_rangeLeft, (raw.LeftStick - _leftCenter).Length());
            _rangeRight = MathF.Max(_rangeRight, (raw.RightStick - _rightCenter).Length());
        }
        else if (_measuringRange)
        {
            if (_rangeLeft > 0.5f) _leftRange = MathF.Round(MathF.Min(_rangeLeft, 1.5f), 3);
            if (_rangeRight > 0.5f) _rightRange = MathF.Round(MathF.Min(_rangeRight, 1.5f), 3);
            _status = $"range L {_leftRange:0.000}  R {_rightRange:0.000}";
        }
        _measuringRange = measureRange && raw.Connected;

        var next = new GamePadCalibration
        {
            LeftDeadZone = useSuggestedDeadZones ? _suggestLeft : leftDeadZone,
            RightDeadZone = useSuggestedDeadZones ? _suggestRight : rightDeadZone,
            TriggerDeadZone = triggerDeadZone,
            LeftCenter = _leftCenter,
            RightCenter = _rightCenter,
            LeftRange = _leftRange,
            RightRange = _rightRange,
            InvertLeftY = invertLeftY,
            InvertRightY = invertRightY,
            Curve = curve,
            Mapping = mapping ?? Spread<ButtonMapping>.Empty,
        };
        // Same instance as long as nothing changed, so downstream caches stay valid.
        if (!next.Equals(_output))
            _output = next;

        if (save && !_lastSave && !string.IsNullOrWhiteSpace(path))
        {
            try
            {
                _output.Save(path);
                _status = "saved " + Path.GetFileName(path);
            }
            catch (Exception e) { _status = "save failed: " + e.Message; }
        }
        _lastSave = save;

        calibration = _output;
        status = _status;
        measuring = _centerFrames >= 0 || _measuringRange;
        suggestedLeftDeadZone = _suggestLeft;
        suggestedRightDeadZone = _suggestRight;
    }
}
