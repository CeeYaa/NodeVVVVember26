-- Fünf Startmenüs im Tusche-Look. Alles hängt am Cursor (0–30, stufenlos, im Kreis).
-- look: 0 Tresor, 1 Leporello, 2 Karteikasten, 3 Spirale, 4 Faden. auto = 1 blättert von selbst (Vorschau ohne vvvv).
local signs = require("signs")
local hand = require("hand")

type P = { number }                       -- x, y, x, y …
type M = { number }                       -- a, b, c, d, x, y
type Menus = {
    cursor: Input<number>, look: Input<number>, auto: Input<number>,
    size: Vector, time: number, seed: number, own: number, used: number,
    paths: { Path }, pens: { [string]: Paint }, r: Renderer?, scale: number,
}

local INK, GRAY, WHITE, PENCIL = Color.rgb(18, 18, 18), Color.rgb(221, 221, 221), Color.rgb(255, 255, 255), Color.rgb(119, 119, 119)
local NAMES = { "ORIGAMI", "FURNITURE", "STITCH", "BRASS", "CLOCKWORK", "VAULT", "TREE", "MYCELIUM", "WINGED", "GEODE", "CAVERNOUS", "EROSION", "DUNE", "SHELL", "PEARL", "WAVE", "CAUSTICS", "PRISM", "SHIMMER", "SMOKE", "SUNBEAM", "LENS", "ANALOGUE", "HALATION", "NEON", "BIOLUMINESCENT", "GHOST", "X-RAY", "CHROMATIC", "FRACTAL" }
local BLOCKS = { "MATTER 01 - 10", "EARTH & WATER 11 - 20", "LIGHT 21 - 30" }
local T = math.pi * 2

local function clamp(x: number, a: number, b: number): number return math.max(a, math.min(b, x)) end
local function mix(a: number, b: number, f: number): number return a + (b - a) * f end
local function smooth(x: number): number
    x = clamp(x, 0, 1)
    return x * x * (3 - 2 * x)
end
local function near(i: number, c: number): number return (i - c + 15) % 30 - 15 end
local function two(i: number): string return string.format("%02d", i + 1) end
local function at(x: number, y: number, s: number, turn: number): M
    local c, d = math.cos(turn) * s, math.sin(turn) * s
    return { c, d, -d, c, x, y }
end

-- Stift ---------------------------------------------------------------------
local function pen(self: Menus, color: Color, width: number): Paint
    local key = tostring(color) .. ":" .. tostring(math.floor(width * 20000))
    local p = self.pens[key]
    if p == nil then
        p = if width <= 0 then Paint.with({ style = "fill", color = color })
            else Paint.with({ style = "stroke", color = color, thickness = width * self.scale, cap = "round", join = "round" })
        self.pens[key] = p
    end
    return p
end

local function fresh(self: Menus): Path
    self.used += 1
    local p = self.paths[self.used]
    if p == nil then
        p = Path.new()
        self.paths[self.used] = p
    end
    p:reset()
    return p
end

-- Linie in Stücke teilen und jeden Punkt leicht verwackeln
local function trace(self: Menus, path: Path, p: P, closed: boolean, wobble: number, step: number)
    local n, k = #p // 2, 0
    local s, ox, oy = self.scale, self.size.x / 2, self.size.y / 2
    local function put(x: number, y: number)
        k += 1
        local a = if wobble > 0 then (math.noise(k * 1.73, self.seed * 3.17, x * 5) * 2) * wobble else 0
        local b = if wobble > 0 then (math.noise(y * 5, k * 2.31, self.seed * 1.91) * 2) * wobble else 0
        local v = Vector.xy(ox + (x + a) * s, oy + (y + b) * s)
        if k == 1 then path:moveTo(v) else path:lineTo(v) end
    end
    for i = 1, if closed then n else n - 1 do
        local j = i % n + 1
        local x, y, u, v = p[i * 2 - 1], p[i * 2], p[j * 2 - 1], p[j * 2]
        local m = clamp(math.floor(math.sqrt((u - x) ^ 2 + (v - y) ^ 2) / step + 0.5), 1, 60)
        for q = 0, m - 1 do put(mix(x, u, q / m), mix(y, v, q / m)) end
    end
    if closed then path:close() else put(p[n * 2 - 1], p[n * 2]) end
end

local function shape(self: Menus, p: P, closed: boolean, fill: Color?, width: number, color: Color?, wobble: number?)
    local r = self.r
    if r == nil then return end
    local path = fresh(self)
    trace(self, path, p, closed, wobble or 0.0026, 0.06)
    if fill then r:drawPath(path, pen(self, fill, 0)) end
    if width > 0 then r:drawPath(path, pen(self, color or INK, width)) end
end

local function circle(self: Menus, x: number, y: number, radius: number, fill: Color?, width: number)
    local p: P, n = {}, math.max(14, math.floor(radius * 90))
    for i = 0, n - 1 do
        table.insert(p, x + radius * math.cos(i / n * T))
        table.insert(p, y + radius * math.sin(i / n * T))
    end
    shape(self, p, true, fill, width, INK, math.min(0.0026, radius * 0.05))
end

local function strokes(self: Menus, list: { P }, m: M, width: number, color: Color?, wobble: number)
    local r = self.r
    if r == nil then return end
    local path = fresh(self)
    for _, s in list do
        local q: P = {}
        for i = 1, #s, 2 do
            table.insert(q, m[1] * s[i] + m[3] * s[i + 1] + m[5])
            table.insert(q, m[2] * s[i] + m[4] * s[i + 1] + m[6])
        end
        trace(self, path, q, false, wobble, 0.1)
    end
    r:drawPath(path, pen(self, color or INK, width))
end

local function sign(self: Menus, day: number, m: M, width: number)
    strokes(self, signs[day % 30 + 1], m, width, INK, 0.0018)
end

-- Text: size wie die Schriftgröße in vvvv, Mitte auf dem Punkt, m dreht und staucht
local function write(self: Menus, text: string, m: M, size: number, color: Color?, left: boolean?)
    local k = size * 0.078
    if k < 0.0006 then return end
    local x = if left then 0 else -hand.width(text) / 2
    local list: { P } = {}
    for i = 1, #text do
        local g = hand.glyph(string.sub(text, i, i))
        for _, s in g.strokes do
            local q: P = {}
            for j = 1, #s, 2 do
                table.insert(q, (x + s[j]) * k)
                table.insert(q, (s[j + 1] - 5) * k)
            end
            table.insert(list, q)
        end
        x += g.width + 1.7
    end
    strokes(self, list, m, clamp(size * 0.062, 0.0016, 0.0095), color, math.min(0.0012, size * 0.012))
end
local function place(x: number, y: number): M return { 1, 0, 0, 1, x, y } end
local function nameSize(day: number): number return if day % 30 == 25 then 0.075 else 0.105 end

-- 1 · Tresor ------------------------------------------------------------------
local function dial(self: Menus, c: number)
    local cy = 0.02
    circle(self, 0.03, cy + 0.035, 0.92, GRAY, 0)
    circle(self, 0, cy, 0.92, WHITE, 0.011)
    circle(self, 0, cy, 0.6, nil, 0.0035)
    for i = 0, 89 do
        local a = (i / 3 - c) / 30 * T - T / 4
        local r = if i % 3 == 0 then 0.88 else 0.902
        shape(self, { math.cos(a) * 0.92, cy + math.sin(a) * 0.92, math.cos(a) * r, cy + math.sin(a) * r }, false, nil, if i % 3 == 0 then 0.006 else 0.003)
    end
    for i = 0, 29 do
        local d = near(i, c)
        local a, f = d / 30 * T - T / 4, smooth(1 - math.abs(d))
        local x, y = math.cos(a) * (0.72 - 0.01 * f), cy + math.sin(a) * (0.72 - 0.01 * f)
        if f > 0.01 then circle(self, x, y, 0.085 * f, GRAY, 0) end
        sign(self, i, at(x, y, 0.042 + 0.022 * f, a + T / 4), 0.0035 + 0.002 * f)
    end
    shape(self, { -0.045, -0.97, 0.045, -0.97, 0, -0.885 }, true, INK, 0.004)
    circle(self, 0.02, cy + 0.025, 0.5, GRAY, 0)
    circle(self, 0, cy, 0.5, WHITE, 0.008)
    local near_ = math.floor(c + 0.5)
    local off, day = c - near_, near_ % 30
    sign(self, day, at(0, cy - 0.09, 0.25 * smooth((1 - math.abs(off) * 2) * 1.6), off * 1.2), 0.008)
    write(self, NAMES[day + 1], place(0, 0.295), nameSize(day))
    write(self, two(day) .. " / 30", place(0, 0.395), 0.05, PENCIL)
end

-- 2 · Leporello -----------------------------------------------------------------
local function leporello(self: Menus, c: number)
    local first = math.floor(c) - 9
    local xs, ws, os, x, middle = {}, {}, {}, 0, 0
    for i = 0, 19 do
        local d = first + i - c
        local open = math.exp(-d * d * 1.1)
        local w = 0.9 * mix(0.2, 1, open)
        xs[i], ws[i], os[i] = x, w, open
        if d <= 0.5 and d > -0.5 then middle = x + w * (0.5 - d) end
        x += w
    end
    for pass = 1, 2 do
        for i = 0, 19 do
            local a, w, open, day = xs[i] - middle, ws[i], os[i], (first + i) % 30
            local b, up = a + w, (first + i) % 2 == 1
            if b > -1.75 and a < 1.75 then
                local skew = 0.13 * (1 - open)
                local ha, hb = 0.52 + (if up then 0 else skew), 0.52 + (if up then skew else 0)
                if pass == 1 then
                    shape(self, { a + 0.022, 0.032 - ha, b + 0.022, 0.032 - hb, b + 0.022, hb + 0.032, a + 0.022, ha + 0.032 }, true, GRAY, 0)
                else
                    shape(self, { a, -ha, b, -hb, b, hb, a, ha }, true, if up and open < 0.6 then GRAY else WHITE, 0.0065)
                    local m = (a + b) / 2
                    sign(self, day, { w * 0.33, 0, 0, 0.24 + 0.06 * open, m, -0.1 }, mix(0.004, 0.008, open))
                    write(self, two(day), place(m, 0.075 - (ha + hb) / 2), 0.045 + 0.01 * open, PENCIL)
                    if open > 0.72 then write(self, NAMES[day + 1], place(m, 0.37), nameSize(day) * smooth((open - 0.7) * 3.4)) end
                end
            end
        end
    end
    local now = math.floor(c + 0.5) % 30
    for k = 0, 29 do circle(self, k * 0.06 - 0.87, 0.82, if k == now then 0.017 else 0.007, if k == now then INK else WHITE, 0.003) end
end

-- 3 · Karteikasten ----------------------------------------------------------------
local function drawer(self: Menus, c: number)
    for j = 11, 0, -1 do
        local i = math.floor(c) + j
        local d, day = i - c, i % 30
        local deep, flip = math.max(d, 0), math.max(-d, 0)
        local s = 1 / (1 + deep * 0.12)
        local foot = 0.34 - 0.74 * (1 - s) - 0.07 * deep * s
        local stand, lean = math.cos(flip * T / 4), math.sin(flip * T / 4)
        if flip < 0.94 then
            local w, h = 0.62 * s, 0.74 * s
            local top, wide = foot - h * stand + lean * 0.12, w * (1 + lean * 0.45)
            local tab = -w + 0.12 * s + (i % 5) * 0.235 * s
            local ear = top - 0.075 * s * stand
            local p: P = { -w, foot, -wide, top, tab, top, tab + 0.02 * s, ear, tab + 0.18 * s, ear, tab + 0.2 * s, top, wide, top, w, foot }
            if j < 2 then
                local q: P = {}
                for k = 1, #p, 2 do q[k], q[k + 1] = p[k] + 0.02, p[k + 1] + 0.025 end
                shape(self, q, true, GRAY, 0)
            end
            shape(self, p, true, WHITE, 0.0065 * mix(0.6, 1, s))
            write(self, two(day), { 1, 0, 0, stand, tab + 0.1 * s, top - 0.034 * s * stand }, 0.05 * s, if d < 0.5 then INK else PENCIL)
            if j < 2 then
                shape(self, { -wide * 0.93, top + 0.13 * stand, wide * 0.93, top + 0.13 * stand }, false, nil, 0.003)
                write(self, NAMES[day + 1], { 1, 0, 0, stand, 0, top + 0.072 * stand }, nameSize(day) * 0.8)
                sign(self, day, { 0.215, 0, 0, 0.215 * stand, 0, mix(top, foot, 0.6) }, 0.008)
            end
        end
    end
    shape(self, { -0.8, 0.34, 0.8, 0.34, 0.86, 0.84, -0.86, 0.84 }, true, WHITE, 0)
    shape(self, { -0.8, 0.34, -0.86, 0.84, -0.8, 0.84, -0.75, 0.34 }, true, GRAY, 0)
    shape(self, { -0.8, 0.34, 0.8, 0.34, 0.86, 0.84, -0.86, 0.84 }, true, nil, 0.011)
    shape(self, { -0.28, 0.5, 0.28, 0.5, 0.29, 0.63, -0.29, 0.63 }, true, WHITE, 0.005)
    write(self, BLOCKS[math.floor(c + 0.5) % 30 // 10 + 1], place(0, 0.567), 0.036)
    shape(self, { -0.1, 0.72, -0.08, 0.77, 0.08, 0.77, 0.1, 0.72 }, false, nil, 0.012)
end

-- 4 · Spirale -----------------------------------------------------------------------
local function spiral(self: Menus, c: number)
    for j = -1, 10 do
        local i = math.floor(c) + j
        local d, day = i - c, i % 30
        local s, turn = 0.8 * 0.64 ^ d, d * T / 16
        local m = at(0, 0, s, turn)
        local function q(x: number, y: number): (number, number) return m[1] * x + m[3] * y, m[2] * x + m[4] * y end
        local x1, y1 = q(-1, -1)
        local x2, y2 = q(1, -1)
        shape(self, { x1, y1, x2, y2, -x1, -y1, -x2, -y2 }, true, if i % 2 == 1 then GRAY else WHITE, clamp(0.009 * s, 0.002, 0.012))
        if s > 0.08 then
            local ex, ey = q(-0.8, -0.8)
            sign(self, day, at(ex, ey, s * 0.135, turn), clamp(0.008 * s, 0.0015, 0.008))
            local nx, ny = q(0.8, -0.8)
            write(self, two(day), at(nx, ny, 1, turn), s * 0.15)
            local tx, ty = q(0, 0.905)
            if d > -0.6 then write(self, NAMES[day + 1], at(tx, ty, 1, turn), s * (if day == 25 then 0.09 else 0.105)) end
        end
    end
end

-- 6 · Faden -------------------------------------------------------------------------
local function station(i: number): (number, number)
    return i * 0.62, math.sin(i * 1.35) * 0.34 + math.sin(i * 0.6 + 1) * 0.16
end
local function thread(u: number): (number, number)
    local i = math.floor(u)
    local t = u - i
    local wa, wb = t * (t * (2 - t) - 1) / 2, (t * t * (3 * t - 5) + 2) / 2
    local wc, wd = t * (t * (4 - 3 * t) + 1) / 2, t * t * (t - 1) / 2
    local ax, ay = station(i - 1)
    local bx, by = station(i)
    local cx, cy = station(i + 1)
    local dx, dy = station(i + 2)
    return ax * wa + bx * wb + cx * wc + dx * wd, ay * wa + by * wb + cy * wc + dy * wd
end
local function sewing(self: Menus, c: number)
    local ox, oy = thread(c)
    oy = oy * 0.75
    local first = math.floor(c) - 3
    local under: P = {}
    for k = 0, 76 do
        local x, y = thread(first + k / 11)
        table.insert(under, x - ox + 0.02)
        table.insert(under, y - oy + 0.03)
    end
    shape(self, under, false, nil, 0.02, GRAY, 0)
    for k = 0, 76 do
        local p: P = {}
        for j = 0, 2 do
            local x, y = thread(first + k / 11 + j * 0.028)
            table.insert(p, x - ox)
            table.insert(p, y - oy)
        end
        shape(self, p, false, nil, 0.011)
    end
    for i = first, first + 7 do
        local sx, sy = station(i)
        local x, y, f = sx - ox, sy - oy, smooth(1 - math.abs(i - c))
        local r = 0.13 + 0.21 * f
        circle(self, x + 0.02, y + 0.025, r, GRAY, 0)
        circle(self, x, y, r, WHITE, 0.0065)
        sign(self, i, at(x, y, r * 0.6, 0), mix(0.0045, 0.008, f))
        write(self, two(i % 30), place(x, y - r - 0.05), 0.045, PENCIL)
    end
    local day = math.floor(c + 0.5) % 30
    write(self, NAMES[day + 1], place(0, 0.8), nameSize(day) * 1.14)
end

-- Leben -------------------------------------------------------------------------------
local looks = { dial, leporello, drawer, spiral, sewing }

function resize(self: Menus, size: Vector)
    self.size = size
    self.scale = math.min(size.x / 3.2, size.y / 2)
    self.pens = {}
end

function advance(self: Menus, seconds: number): boolean
    self.time += seconds
    self.seed = math.floor(self.time * 6)
    if self.auto > 0.5 then
        -- alle 1,6 s ein Tag weiter: erst warten, dann weich hinüber
        local beat = self.time / 1.6
        self.own = math.floor(beat) + smooth((beat % 1 - 0.55) / 0.45)
    end
    return true
end

function draw(self: Menus, renderer: Renderer)
    self.r, self.used = renderer, 0
    local c = self.cursor + (if self.auto > 0.5 then self.own else 0)
    looks[math.floor(self.look + 0.5) % 5 + 1](self, c)
    shape(self, { -1.59, -0.97, -0.88, -0.97, -0.88, -0.85, -1.59, -0.85 }, true, WHITE, 0, nil, 0)
    write(self, "NODEVVVVEMBER 26", place(-1.55, -0.91), 0.055, INK, true)
    shape(self, { -1.59, 0.91, -0.78, 0.91, -0.78, 0.98, -1.59, 0.98 }, true, WHITE, 0, nil, 0)
    write(self, "A PLAY   MENU SETTINGS   B SCREENSAVER", place(-1.55, 0.945), 0.029, PENCIL, true)
    self.r = nil
end

return function(): Layout<Menus>
    return {
        cursor = 0, look = 0, auto = 1,
        size = Vector.xy(1920, 1200), time = 0, seed = 0, own = 0, used = 0,
        paths = {}, pens = {}, r = nil, scale = 600,
        resize = resize, advance = advance, draw = draw,
    }
end
