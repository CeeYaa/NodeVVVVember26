// What the program sees of its surroundings: Windows or Wine/Proton, and which keys and mouse buttons
// arrive. Steam Input can turn trackpads and back buttons into mouse and keyboard, so those count too.
using System.Runtime.InteropServices;

namespace VL.IO.GamePad;

internal static unsafe class Platform
{
    /// <summary>"Wine 10.0" under Proton, "Windows 10.0.26300" otherwise.</summary>
    public static readonly string Description;
    public static readonly bool IsWine;
    public static readonly bool StartedBySteam;
    /// <summary>True on SteamOS: the exe runs under Wine/Proton, or Steam says it is a Deck (SteamDeck=1).
    /// A Windows exe started on a Windows PC, with or without Steam, is false.</summary>
    public static readonly bool IsSteamOS;

    static Platform()
    {
        string? wine = null;
        if (NativeLibrary.TryLoad("ntdll.dll", out var ntdll)
            && NativeLibrary.TryGetExport(ntdll, "wine_get_version", out var fn))
        {
            var version = ((delegate* unmanaged[Cdecl]<sbyte*>)fn)();
            wine = version == null ? "?" : new string(version);
        }
        IsWine = wine != null;
        IsSteamOS = IsWine || Environment.GetEnvironmentVariable("SteamDeck") == "1";
        Description = IsWine ? $"Wine {wine} (Proton)" : $"Windows {Environment.OSVersion.Version}";
        var steamApp = Environment.GetEnvironmentVariable("SteamAppId") ?? Environment.GetEnvironmentVariable("SteamGameId");
        StartedBySteam = !string.IsNullOrEmpty(steamApp);
        if (StartedBySteam)
            Description += $", started by Steam (App {steamApp})";
        else
            Description += ", not started by Steam";
    }

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int virtualKey);

    [StructLayout(LayoutKind.Sequential)]
    private struct Point { public int X, Y; }

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out Point point);

    /// <summary>Keys worth watching: what Steam Input layouts usually emit.</summary>
    public static readonly (int Vk, string Name)[] WatchedKeys =
    {
        (0x26, "Up"), (0x28, "Down"), (0x25, "Left"), (0x27, "Right"),
        (0x57, "W"), (0x41, "A"), (0x53, "S"), (0x44, "D"),
        (0x51, "Q"), (0x45, "E"), (0x52, "R"), (0x46, "F"),
        (0x20, "Space"), (0x0D, "Enter"), (0x1B, "Esc"), (0x09, "Tab"),
        (0x10, "Shift"), (0x11, "Ctrl"), (0x12, "Alt"), (0x08, "Backspace"),
        (0x31, "1"), (0x32, "2"), (0x33, "3"), (0x34, "4"),
        (0x70, "F1"), (0x71, "F2"), (0x72, "F3"), (0x73, "F4"),
        (0x21, "PgUp"), (0x22, "PgDn"),
    };

    private static readonly (int Vk, string Name)[] MouseButtons =
    {
        (0x01, "LMB"), (0x02, "RMB"), (0x04, "MMB"), (0x05, "X1"), (0x06, "X2"),
    };

    public static bool Down(int vk) => OperatingSystem.IsWindows() && (GetAsyncKeyState(vk) & 0x8000) != 0;

    public static List<string> KeysDown()
    {
        var list = new List<string>();
        foreach (var (vk, name) in WatchedKeys)
            if (Down(vk))
                list.Add(name);
        return list;
    }

    public static List<string> MouseDown()
    {
        var list = new List<string>();
        foreach (var (vk, name) in MouseButtons)
            if (Down(vk))
                list.Add(name);
        return list;
    }

    public static (int X, int Y) Cursor()
    {
        if (OperatingSystem.IsWindows() && GetCursorPos(out var p))
            return (p.X, p.Y);
        return (0, 0);
    }
}
