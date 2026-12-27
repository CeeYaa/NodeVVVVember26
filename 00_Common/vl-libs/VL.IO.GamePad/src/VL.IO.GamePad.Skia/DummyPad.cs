// Virtual controller for testing patches without hardware: a transparent Skia overlay with every button of a
// Switch Pro / Joy-Con pair, clickable with the mouse. It hands out the same GamePadConnection as XInput and
// HID, so GamePad and Calibrator work unchanged. Rumble (slot -1) does nothing; the
// rumble inputs shake the drawing instead.
//
// Mouse: left button = hold while pressed, right button = latch on/off (e.g. hold View + Menu).
// Sticks: drag with the left button, they spring back; drag with the right button, they stay; right click resets.
using System.Diagnostics;
using SkiaSharp;
using VL.Lib.IO.Notifications;
using VL.Skia;

namespace VL.IO.GamePad;

/// <summary>Mouse-driven virtual controller. Layer → into the Group in front of the Renderer (last = on top).
/// Connection → SourceSelector (or directly GamePad).</summary>
[ProcessNode]
public sealed class DummyPad
{
    private readonly DummyPadLayer _layer = new();
    private uint _packet;
    private GamePadButtons _lastButtons;
    private Vector2 _lastLeft, _lastRight;
    private float _lastLt, _lastRt;

    /// <param name="layer">Overlay; put it last into the Group in front of the Renderer so it is on top.</param>
    /// <param name="connection">Same type as XInput.Connection; feed it into SourceSelector or GamePad.</param>
    /// <param name="connected">True while Enabled.</param>
    /// <param name="active">True while anything is pressed, latched or off-centre. SourceSelector Auto uses it.</param>
    /// <param name="buttons">Buttons held (clicked or latched).</param>
    /// <param name="leftStick">-1..1, y up.</param>
    /// <param name="rightStick">-1..1, y up.</param>
    /// <param name="leftTrigger">ZL, 0 or 1.</param>
    /// <param name="rightTrigger">ZR, 0 or 1.</param>
    /// <param name="mouseCaptured">True while the mouse is over the overlay or drags one of its controls.
    /// Use it to keep the scene's own mouse input from reacting to clicks on the overlay.</param>
    /// <param name="enabled">Off: connection disconnected, overlay hidden.</param>
    /// <param name="visible">Shows the overlay. Latched buttons stay active while hidden.</param>
    /// <param name="scale">Size relative to the default (62 % of the window width).</param>
    /// <param name="opacity">0..1, how strongly the overlay covers the scene.</param>
    /// <param name="nintendoLabels">True: Switch letters (A right, B bottom). Mapping is by position as with
    /// HID and Steam Input: Switch B (bottom) = XInput A. False: Xbox letters.</param>
    /// <param name="rumbleLeft">From the scene's rumble, 0..1: shakes the left Joy-Con.</param>
    /// <param name="rumbleRight">0..1: shakes the right Joy-Con.</param>
    /// <param name="reset">Releases all latches and centres the sticks.</param>
    public void Update(
        out ILayer layer,
        out GamePadConnection connection,
        out bool connected,
        out bool active,
        out GamePadButtons buttons,
        out Vector2 leftStick,
        out Vector2 rightStick,
        out float leftTrigger,
        out float rightTrigger,
        out bool mouseCaptured,
        bool enabled = true,
        bool visible = true,
        float scale = 1f,
        float opacity = 0.85f,
        bool nintendoLabels = true,
        float rumbleLeft = 0f,
        float rumbleRight = 0f,
        bool reset = false)
    {
        var s = _layer.State;
        s.Visible = enabled && visible;
        s.Scale = Math.Clamp(scale, 0.2f, 3f);
        s.Opacity = Math.Clamp(opacity, 0f, 1f);
        s.NintendoLabels = nintendoLabels;
        s.RumbleLeft = Math.Clamp(rumbleLeft, 0f, 1f);
        s.RumbleRight = Math.Clamp(rumbleRight, 0f, 1f);
        if (reset)
            s.Reset();

        var b = enabled ? s.Buttons : GamePadButtons.None;
        var ls = enabled ? s.Stick[0] : Vector2.Zero;
        var rs = enabled ? s.Stick[1] : Vector2.Zero;
        float lt = enabled && s.TriggerDown(0) ? 1f : 0f;
        float rt = enabled && s.TriggerDown(1) ? 1f : 0f;

        if (b != _lastButtons || ls != _lastLeft || rs != _lastRight || lt != _lastLt || rt != _lastRt)
            _packet++;
        (_lastButtons, _lastLeft, _lastRight, _lastLt, _lastRt) = (b, ls, rs, lt, rt);

        s.Connected = enabled;
        layer = _layer;
        connection = new GamePadConnection(-1, enabled, new GamePadRaw(0, enabled, _packet, b, ls, rs, lt, rt, "Dummy Controller"));
        connected = enabled;
        active = enabled && (b != GamePadButtons.None || ls != Vector2.Zero || rs != Vector2.Zero || lt > 0f || rt > 0f);
        buttons = b;
        leftStick = ls;
        rightStick = rs;
        leftTrigger = lt;
        rightTrigger = rt;
        mouseCaptured = s.Visible && (s.Hover || s.Captured >= 0);
    }
}

/// <summary>State shared between the node (Update) and the layer (Notify, Render). Both run on the vvvv main thread.</summary>
internal sealed class DummyPadState
{
    public bool Visible = true, Connected = true, NintendoLabels = true, Collapsed, Hover;
    public float Scale = 1f, Opacity = 0.85f, RumbleLeft, RumbleRight;

    /// <summary>Held by the mouse right now (momentary).</summary>
    public GamePadButtons Held;
    /// <summary>Toggled with the right mouse button.</summary>
    public GamePadButtons Latched;
    public readonly bool[] TriggerHeld = new bool[2], TriggerLatched = new bool[2];
    public readonly Vector2[] Stick = new Vector2[2];
    public readonly bool[] StickLatched = new bool[2];

    /// <summary>Index of the element under a pressed mouse button, -1 none.</summary>
    public int Captured = -1;
    public bool CapturedRight;
    public Vector2 DownAt;

    public GamePadButtons Buttons => Held | Latched;
    public bool TriggerDown(int i) => TriggerHeld[i] || TriggerLatched[i];

    public void Reset()
    {
        Held = Latched = GamePadButtons.None;
        Array.Clear(TriggerHeld);
        Array.Clear(TriggerLatched);
        Array.Clear(Stick);
        Array.Clear(StickLatched);
        Captured = -1;
    }
}

internal sealed class DummyPadLayer : ILayer
{
    private enum Kind { Button, Trigger, Stick, Hide, Reset, Tab }

    private sealed record El(Kind Kind, SKRect Box, bool Round, string Label, string Sub,
        GamePadButtons Button = GamePadButtons.None, int Index = 0, int Side = 0, int Arrow = -1);

    // Design space: 1000 × 460 units, origin top left, y down. Side 0 = left Joy-Con, 1 = right, 2 = middle.
    private const float DesignW = 1000f, DesignH = 460f, StickTravel = 44f, KnobR = 26f;

    private static El Circle(Kind k, float x, float y, float r, string label, string sub, GamePadButtons b = GamePadButtons.None,
        int index = 0, int side = 0, int arrow = -1) =>
        new(k, new SKRect(x - r, y - r, x + r, y + r), true, label, sub, b, index, side, arrow);

    private static El Rect(Kind k, float l, float t, float r, float b, string label, string sub, GamePadButtons btn = GamePadButtons.None,
        int index = 0, int side = 0) =>
        new(k, new SKRect(l, t, r, b), false, label, sub, btn, index, side);

    private static readonly SKRect LeftBody = new(20, 50, 320, 450), RightBody = new(680, 50, 980, 450), Panel = new(340, 60, 660, 440);

    private readonly El[] _els =
    {
        Rect(Kind.Trigger, 30, 0, 160, 36, "ZL", "LT", index: 0, side: 0),
        Rect(Kind.Button, 170, 0, 310, 36, "L", "LB", GamePadButtons.LeftShoulder, side: 0),
        Rect(Kind.Button, 690, 0, 830, 36, "R", "RB", GamePadButtons.RightShoulder, side: 1),
        Rect(Kind.Trigger, 840, 0, 970, 36, "ZR", "RT", index: 1, side: 1),
        Circle(Kind.Button, 270, 95, 20, "−", "View", GamePadButtons.Back, side: 0),
        Circle(Kind.Button, 730, 95, 20, "+", "Menu", GamePadButtons.Start, side: 1),
        Circle(Kind.Button, 70, 95, 19, "L3", "", GamePadButtons.LeftThumb, side: 0),
        Circle(Kind.Button, 930, 95, 19, "R3", "", GamePadButtons.RightThumb, side: 1),
        Circle(Kind.Stick, 170, 205, 70, "", "", index: 0, side: 0),
        Circle(Kind.Stick, 830, 362, 66, "", "", index: 1, side: 1),
        // D-pad, arrow 0 up 1 right 2 down 3 left
        Circle(Kind.Button, 170, 307, 24, "", "", GamePadButtons.DPadUp, side: 0, arrow: 0),
        Circle(Kind.Button, 218, 355, 24, "", "", GamePadButtons.DPadRight, side: 0, arrow: 1),
        Circle(Kind.Button, 170, 403, 24, "", "", GamePadButtons.DPadDown, side: 0, arrow: 2),
        Circle(Kind.Button, 122, 355, 24, "", "", GamePadButtons.DPadLeft, side: 0, arrow: 3),
        // Face buttons by position; labels are set per frame (Nintendo or Xbox letters). Index = position 0 top 1 right 2 bottom 3 left.
        Circle(Kind.Button, 830, 140, 26, "", "", GamePadButtons.Y, index: 0, side: 1),
        Circle(Kind.Button, 882, 190, 26, "", "", GamePadButtons.B, index: 1, side: 1),
        Circle(Kind.Button, 830, 240, 26, "", "", GamePadButtons.A, index: 2, side: 1),
        Circle(Kind.Button, 778, 190, 26, "", "", GamePadButtons.X, index: 3, side: 1),
        Rect(Kind.Reset, 350, 70, 440, 100, "reset", "", side: 2),
        Rect(Kind.Hide, 560, 70, 650, 100, "hide", "", side: 2),
    };

    private static readonly string[] Nintendo = { "X", "A", "B", "Y" }, Xbox = { "Y", "B", "A", "X" };

    private readonly SKPaint _fill = new() { IsAntialias = true, Style = SKPaintStyle.Fill };
    private readonly SKPaint _stroke = new() { IsAntialias = true, Style = SKPaintStyle.Stroke };
    private readonly SKPaint _text = new() { IsAntialias = true, TextAlign = SKTextAlign.Center, Typeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold) };
    private readonly SKPaint _small = new() { IsAntialias = true, TextAlign = SKTextAlign.Left, Typeface = SKTypeface.FromFamilyName("Consolas") };
    private readonly SKPath _path = new();
    private readonly Stopwatch _clock = Stopwatch.StartNew();

    public readonly DummyPadState State = new();

    public RectangleF? Bounds => null;

    // ---------- layout: design units → pixels, bottom centre of the viewport ----------

    private (float S, float Ox, float Oy) Layout(float vw, float vh)
    {
        float w = MathF.Min(vw * 0.62f * State.Scale, vw - 16f);
        float s = w / DesignW;
        if (DesignH * s > vh - 16f)
            s = (vh - 16f) / DesignH;
        return (s, (vw - DesignW * s) / 2f, vh - DesignH * s - 10f);
    }

    private static SKRect TabBox(float vw, float vh) => new(vw / 2f - 55f, vh - 30f, vw / 2f + 55f, vh - 4f);

    private int HitTest(Vector2 p, float vw, float vh, out Vector2 design)
    {
        design = default;
        if (State.Collapsed)
            return TabBox(vw, vh).Contains(p.X, p.Y) ? -2 : -1;
        var (s, ox, oy) = Layout(vw, vh);
        design = new Vector2((p.X - ox) / s, (p.Y - oy) / s);
        for (int i = 0; i < _els.Length; i++)
        {
            var e = _els[i];
            if (e.Round)
            {
                var c = new Vector2(e.Box.MidX, e.Box.MidY);
                if (Vector2.Distance(c, design) <= e.Box.Width / 2f + 4f)
                    return i;
            }
            else if (e.Box.Contains(design.X, design.Y))
                return i;
        }
        return -1;
    }

    private bool OverBody(Vector2 d) =>
        !State.Collapsed && (LeftBody.Contains(d.X, d.Y) || RightBody.Contains(d.X, d.Y) || Panel.Contains(d.X, d.Y) || d.Y is >= 0 and < 40 && d.X is >= 20 and <= 980);

    // ---------- input ----------

    public bool Notify(INotification notification, CallerInfo caller)
    {
        var st = State;
        if (!st.Visible)
        {
            st.Hover = false;
            if (st.Captured >= 0)
                Release(st.Captured, Vector2.Zero, cancelled: true);
            return false;
        }
        if (notification is not MouseNotification m)
            return false;

        float vw = m.ClientArea.X, vh = m.ClientArea.Y;
        int hit = HitTest(m.Position, vw, vh, out var design);
        st.Hover = hit != -1 || OverBody(design);

        switch (m)
        {
            case MouseDownNotification down when st.Captured < 0:
            {
                bool right = (down.Buttons & VL.Lib.IO.MouseButtons.Right) != 0;
                if (hit == -2)
                {
                    st.Collapsed = false;
                    return true;
                }
                if (hit < 0)
                    return st.Hover;
                Press(hit, right, design);
                return true;
            }
            case MouseMoveNotification when st.Captured >= 0:
            {
                var e = _els[st.Captured];
                if (e.Kind == Kind.Stick)
                    Drag(e, design);
                return true;
            }
            case MouseUpNotification when st.Captured >= 0:
                Release(st.Captured, design, cancelled: false);
                return true;
        }
        return st.Hover || st.Captured >= 0;
    }

    private void Press(int i, bool right, Vector2 design)
    {
        var st = State;
        var e = _els[i];
        st.Captured = i;
        st.CapturedRight = right;
        st.DownAt = design;
        switch (e.Kind)
        {
            case Kind.Button when right:
                st.Latched ^= e.Button;
                break;
            case Kind.Button:
                st.Held |= e.Button;
                break;
            case Kind.Trigger when right:
                st.TriggerLatched[e.Index] = !st.TriggerLatched[e.Index];
                break;
            case Kind.Trigger:
                st.TriggerHeld[e.Index] = true;
                break;
            case Kind.Stick:
                Drag(e, design);
                break;
        }
    }

    private void Drag(El e, Vector2 design)
    {
        var c = new Vector2(e.Box.MidX, e.Box.MidY);
        var v = (design - c) / StickTravel;
        v.Y = -v.Y; // y up like GamePadRaw
        if (v.Length() > 1f)
            v = Vector2.Normalize(v);
        State.Stick[e.Index] = v;
    }

    private void Release(int i, Vector2 design, bool cancelled)
    {
        var st = State;
        var e = _els[i];
        bool click = Vector2.Distance(design, st.DownAt) < 3f;
        switch (e.Kind)
        {
            case Kind.Button:
                st.Held &= ~e.Button;
                break;
            case Kind.Trigger:
                st.TriggerHeld[e.Index] = false;
                break;
            case Kind.Stick when st.CapturedRight && click && !cancelled:
                st.Stick[e.Index] = Vector2.Zero;
                st.StickLatched[e.Index] = false;
                break;
            case Kind.Stick when st.CapturedRight:
                st.StickLatched[e.Index] = true;
                break;
            case Kind.Stick:
                st.Stick[e.Index] = Vector2.Zero;
                st.StickLatched[e.Index] = false;
                break;
            case Kind.Reset when !cancelled:
                st.Reset();
                break;
            case Kind.Hide when !cancelled:
                st.Collapsed = true;
                st.Hover = false;
                break;
        }
        st.Captured = -1;
    }

    // ---------- drawing ----------

    public void Render(CallerInfo caller)
    {
        var st = State;
        if (!st.Visible)
            return;
        var canvas = caller.Canvas;
        var vp = caller.ViewportBounds;
        canvas.Save();
        canvas.SetMatrix(SKMatrix.CreateTranslation(vp.Left, vp.Top));
        float vw = vp.Width, vh = vp.Height;
        byte a = (byte)(255 * st.Opacity);

        if (st.Collapsed)
        {
            var tab = TabBox(vw, vh);
            Fill(canvas, tab, false, new SKColor(255, 255, 255, (byte)(a * 0.8f)));
            Stroke(canvas, tab, false, new SKColor(18, 18, 18, a), 1.5f);
            _text.TextSize = 14f;
            _text.Color = new SKColor(18, 18, 18, a);
            string tabText = st.Buttons != GamePadButtons.None || st.Latched != GamePadButtons.None ? "PAD  ●" : "PAD  ▴";
            canvas.DrawText(tabText, tab.MidX, tab.MidY + 5f, _text);
            canvas.Restore();
            return;
        }

        var (s, ox, oy) = Layout(vw, vh);
        float t = (float)_clock.Elapsed.TotalSeconds;
        float shakeL = MathF.Sin(t * 95f) * st.RumbleLeft * 6f / s;
        float shakeR = MathF.Sin(t * 120f + 1f) * st.RumbleRight * 6f / s;

        var ink = new SKColor(18, 18, 18, a);
        var paper = new SKColor(255, 255, 255, (byte)(a * 0.55f));
        var gray = new SKColor(150, 150, 150, a);

        for (int side = 0; side < 3; side++)
        {
            canvas.Save();
            float dx = side == 0 ? shakeL : side == 1 ? shakeR : 0f;
            canvas.SetMatrix(SKMatrix.CreateTranslation(vp.Left, vp.Top).PreConcat(SKMatrix.CreateTranslation(ox, oy))
                .PreConcat(SKMatrix.CreateScale(s, s)).PreConcat(SKMatrix.CreateTranslation(dx, 0)));

            if (side < 2)
            {
                var body = side == 0 ? LeftBody : RightBody;
                _path.Reset();
                _path.AddRoundRect(body, 70, 70);
                _fill.Color = paper;
                canvas.DrawPath(_path, _fill);
                _stroke.Color = ink;
                _stroke.StrokeWidth = 2.5f;
                canvas.DrawPath(_path, _stroke);
            }
            else
                DrawPanel(canvas, ink, gray, paper);

            for (int i = 0; i < _els.Length; i++)
                if (_els[i].Side == side)
                    DrawElement(canvas, i, ink, gray, paper);
            canvas.Restore();
        }
        canvas.Restore();
    }

    private void DrawPanel(SKCanvas canvas, SKColor ink, SKColor gray, SKColor paper)
    {
        var st = State;
        _fill.Color = new SKColor(255, 255, 255, (byte)(paper.Alpha * 0.8f));
        canvas.DrawRoundRect(Panel, 18, 18, _fill);
        _stroke.Color = gray;
        _stroke.StrokeWidth = 1.5f;
        canvas.DrawRoundRect(Panel, 18, 18, _stroke);

        _text.Color = ink;
        _text.TextSize = 20f;
        canvas.DrawText("DUMMY CONTROLLER", Panel.MidX, 135, _text);

        _small.Color = ink;
        _small.TextSize = 15f;
        float x = Panel.Left + 22, y = 172;
        void Line(string s) { canvas.DrawText(s, x, y, _small); y += 21; }
        Line($"LS {st.Stick[0].X,5:0.00} {st.Stick[0].Y,5:0.00}{(st.StickLatched[0] ? "  fix" : "")}");
        Line($"RS {st.Stick[1].X,5:0.00} {st.Stick[1].Y,5:0.00}{(st.StickLatched[1] ? "  fix" : "")}");
        Line($"LT {(st.TriggerDown(0) ? 1 : 0)}   RT {(st.TriggerDown(1) ? 1 : 0)}");
        string held = st.Buttons == GamePadButtons.None ? "–" : st.Buttons.ToString().Replace(", ", " ");
        foreach (var chunk in Wrap("BTN " + held, 32))
            Line(chunk);

        _small.Color = gray;
        _small.TextSize = 13f;
        y = 380;
        Line("Links: halten   Rechts: einrasten");
        Line("Stick rechts ziehen: bleibt stehen");
        Line("Stick Rechtsklick: Mitte");
    }

    private static IEnumerable<string> Wrap(string text, int width)
    {
        var words = text.Split(' ');
        var line = "";
        foreach (var w in words)
        {
            if (line.Length + w.Length + 1 > width && line.Length > 0)
            {
                yield return line;
                line = "    ";
            }
            line += (line.Length > 0 && !line.EndsWith(' ') ? " " : "") + w;
        }
        if (line.Trim().Length > 0)
            yield return line;
    }

    private void DrawElement(SKCanvas canvas, int i, SKColor ink, SKColor gray, SKColor paper)
    {
        var st = State;
        var e = _els[i];
        bool down = e.Kind switch
        {
            Kind.Button => (st.Held & e.Button) != 0,
            Kind.Trigger => st.TriggerHeld[e.Index],
            _ => st.Captured == i,
        };
        bool latched = e.Kind switch
        {
            Kind.Button => (st.Latched & e.Button) != 0,
            Kind.Trigger => st.TriggerLatched[e.Index],
            Kind.Stick => st.StickLatched[e.Index],
            _ => false,
        };

        if (e.Kind == Kind.Stick)
        {
            Fill(canvas, e.Box, true, new SKColor(221, 221, 221, (byte)(paper.Alpha * 0.9f)));
            Stroke(canvas, e.Box, true, ink, 2f);
            var v = st.Stick[e.Index];
            var c = new SKPoint(e.Box.MidX + v.X * StickTravel, e.Box.MidY - v.Y * StickTravel);
            _fill.Color = down ? ink : new SKColor(255, 255, 255, (byte)Math.Min(255, paper.Alpha * 1.6f));
            canvas.DrawCircle(c, KnobR, _fill);
            _stroke.Color = ink;
            _stroke.StrokeWidth = 2.5f;
            canvas.DrawCircle(c, KnobR, _stroke);
            if (latched)
            {
                _fill.Color = down ? new SKColor(255, 255, 255, ink.Alpha) : ink;
                canvas.DrawCircle(c, 5f, _fill);
            }
            return;
        }

        Fill(canvas, e.Box, e.Round, down ? ink : latched ? new SKColor(150, 150, 150, ink.Alpha) : new SKColor(255, 255, 255, (byte)Math.Min(255, paper.Alpha * 1.4f)));
        Stroke(canvas, e.Box, e.Round, ink, e.Kind is Kind.Hide or Kind.Reset ? 1.5f : 2f);
        var fg = down || latched ? new SKColor(255, 255, 255, ink.Alpha) : ink;

        if (e.Arrow >= 0)
        {
            DrawArrow(canvas, new SKPoint(e.Box.MidX, e.Box.MidY), e.Arrow, 10f, fg);
            return;
        }

        string label = e.Label, sub = e.Sub;
        if (e.Kind == Kind.Button && e.Button is GamePadButtons.A or GamePadButtons.B or GamePadButtons.X or GamePadButtons.Y)
        {
            label = st.NintendoLabels ? Nintendo[e.Index] : Xbox[e.Index];
            sub = st.NintendoLabels ? Xbox[e.Index] : "";
        }

        _text.Color = fg;
        _text.TextSize = e.Kind is Kind.Hide or Kind.Reset ? 15f : e.Round && e.Box.Width < 42 ? 16f : 22f;
        bool hasSub = sub.Length > 0;
        float y = e.Box.MidY + _text.TextSize * 0.36f - (hasSub && !e.Round ? 0f : 0f);
        if (!e.Round && hasSub)
        {
            canvas.DrawText(label, e.Box.MidX - 18f, y, _text);
            _text.TextSize = 13f;
            _text.Color = down || latched ? fg : gray;
            canvas.DrawText(sub, e.Box.MidX + 26f, e.Box.MidY + 5f, _text);
            return;
        }
        canvas.DrawText(label, e.Box.MidX, y, _text);
        if (hasSub)
        {
            // small XInput / Xbox name outside the button
            _text.TextSize = 12f;
            _text.Color = gray;
            float off = e.Box.Width / 2f + 11f;
            var (sx, sy) = e.Button switch
            {
                GamePadButtons.Back or GamePadButtons.Start => (e.Box.MidX, e.Box.Bottom + 15f),
                _ => e.Index switch
                {
                    0 => (e.Box.MidX + off + 2f, e.Box.Top + 8f),
                    1 => (e.Box.MidX + off - 4f, e.Box.Top - 2f),
                    2 => (e.Box.MidX + off + 2f, e.Box.Bottom + 4f),
                    _ => (e.Box.MidX - off - 2f, e.Box.Top + 2f),
                },
            };
            canvas.DrawText(sub, sx, sy, _text);
        }
    }

    private void DrawArrow(SKCanvas canvas, SKPoint c, int dir, float r, SKColor color)
    {
        _path.Reset();
        // triangle pointing up, rotated by dir * 90°
        var pts = new[] { new SKPoint(0, -r), new SKPoint(r * 0.9f, r * 0.6f), new SKPoint(-r * 0.9f, r * 0.6f) };
        var rot = SKMatrix.CreateRotationDegrees(dir * 90f);
        _path.MoveTo(c + rot.MapPoint(pts[0]));
        _path.LineTo(c + rot.MapPoint(pts[1]));
        _path.LineTo(c + rot.MapPoint(pts[2]));
        _path.Close();
        _fill.Color = color;
        canvas.DrawPath(_path, _fill);
    }

    private void Fill(SKCanvas canvas, SKRect box, bool round, SKColor color)
    {
        _fill.Color = color;
        if (round)
            canvas.DrawCircle(box.MidX, box.MidY, box.Width / 2f, _fill);
        else
            canvas.DrawRoundRect(box, 10, 10, _fill);
    }

    private void Stroke(SKCanvas canvas, SKRect box, bool round, SKColor color, float width)
    {
        _stroke.Color = color;
        _stroke.StrokeWidth = width;
        if (round)
            canvas.DrawCircle(box.MidX, box.MidY, box.Width / 2f, _stroke);
        else
            canvas.DrawRoundRect(box, 10, 10, _stroke);
    }
}
