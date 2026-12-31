using static MixDeck.L;
using System.Text.Json.Serialization;
using System.Windows.Input;

namespace MixDeck;

// Store Win32 VK codes, not layout-dependent text or translated key names.
internal readonly record struct Hotkey(int Vk, int Mods)
{
    private const int Alt = 1, Ctrl = 2, Shift = 4;
    public static Hotkey Stop => new(0x30, Ctrl | Alt);
    public static Hotkey Default(int oneBased) =>
        oneBased is >= 1 and <= 9 ? new(0x30 + oneBased, Ctrl | Alt) : default;

    [JsonIgnore] public bool IsValid => ValidationError() == null;

    // Let the search box receive text, navigation and editing commands.
    [JsonIgnore] public bool IsTypingKey =>
        (Mods & Alt) == 0 &&
        (Vk is 0x08 or 0x09 or 0x0D or 0x20 or >= 0x21 and <= 0x28 or 0x2D or 0x2E ||
         ((Mods & Ctrl) == 0 && Vk is >= 0x30 and <= 0x5A or >= 0x60 and <= 0x6F or >= 0xBA and <= 0xE2) ||
         ((Mods & Ctrl) != 0 && Vk is 'A' or 'C' or 'V' or 'X' or 'Y' or 'Z'));

    [JsonIgnore] public string Label =>
        ((Mods & Ctrl) != 0 ? "Ctrl+" : "") +
        ((Mods & Alt) != 0 ? "Alt+" : "") +
        ((Mods & Shift) != 0 ? "Shift+" : "") +
        (KeyName(Vk) ?? "—");

    public static bool TryCapture(KeyEventArgs e, out Hotkey key, out string? error)
    {
        var pressed = e.Key switch
        {
            Key.System => e.SystemKey,
            Key.ImeProcessed => e.ImeProcessedKey,
            Key.DeadCharProcessed => e.DeadCharProcessedKey,
            _ => e.Key
        };
        return TryCreate(pressed, e.KeyboardDevice.Modifiers, out key, out error);
    }

    internal static bool TryCreate(Key pressed, ModifierKeys modifiers, out Hotkey key, out string? error)
    {
        key = default;
        error = null;
        if (pressed is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt
            or Key.LeftShift or Key.RightShift) return false;

        var candidate = new Hotkey(KeyInterop.VirtualKeyFromKey(pressed), (int)modifiers);
        error = candidate.ValidationError();
        if (error != null) return false;
        key = candidate;
        return true;
    }

    private string? ValidationError()
    {
        if ((Mods & 8) != 0 || Vk is 0x5B or 0x5C)
            return T("ReservedWin");
        if (Vk == 0x7B) return T("ReservedDebug");
        if (((Mods & Alt) != 0 && Vk is 0x09 or 0x1B or 0x20 or 0x73) ||
            ((Mods & (Ctrl | Alt)) == (Ctrl | Alt) && Vk == 0x2E) ||
            ((Mods & Ctrl) != 0 && Vk == 0x1B))
            return T("ReservedSystem");
        if (Vk == 0x1B || (Mods == 0 && Vk is 0x0D or 0x20) || (Mods == Ctrl && Vk is 'O' or 'F'))
            return T("ReservedApp");
        return (Mods & ~(Alt | Ctrl | Shift)) != 0 || KeyName(Vk) == null
            ? T("UnsupportedKey") : null;
    }

    private static string? KeyName(int vk) => vk switch
    {
        >= 'A' and <= 'Z' or >= '0' and <= '9' => ((char)vk).ToString(),
        >= 0x60 and <= 0x69 => $"Num {vk - 0x60}",
        >= 0x70 and <= 0x87 => $"F{vk - 0x70 + 1}",
        0x08 => "Backspace", 0x09 => "Tab", 0x0C => "Clear", 0x0D => "Enter",
        0x13 => "Pause", 0x14 => "Caps Lock", 0x1B => "Esc", 0x20 => T("Space"),
        0x21 => "PgUp", 0x22 => "PgDn", 0x23 => "End", 0x24 => "Home",
        0x25 => "←", 0x26 => "↑", 0x27 => "→", 0x28 => "↓",
        0x2C => "PrtSc", 0x2D => "Ins", 0x2E => "Del", 0x5D => T("Menu"),
        0x6A => "Num *", 0x6B => "Num +", 0x6C => "Num ,", 0x6D => "Num -",
        0x6E => "Num .", 0x6F => "Num /", 0x90 => "Num Lock", 0x91 => "Scroll Lock",
        0xAD => "Mute", 0xAE => "Vol -", 0xAF => "Vol +", 0xB0 => "Next",
        0xB1 => "Prev", 0xB2 => "Stop", 0xB3 => "Play",
        0xBA => ";", 0xBB => "=", 0xBC => ",", 0xBD => "-", 0xBE => ".",
        0xBF => "/", 0xC0 => "`", 0xDB => "[", 0xDC => "\\", 0xDD => "]",
        0xDE => "'", 0xE2 => "OEM 102",
        _ => null
    };
}
