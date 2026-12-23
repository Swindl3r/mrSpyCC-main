using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace mrSpyCC.Core.KeyMatrix;

public static class KeyMapTable
{
    public const int ScKeyOffset = 333;
    public const int IsoEnterPrimaryOffset = 349;
    public const int IsoEnterSecondaryOffset = 321;

    private static readonly List<KeyEntry> _entries = new()
    {
        new("Esc", 21, 0, 0, 0, 0, .925, 1, "Esc", 0x1B, false, KeyGroup.FunctionRow),
        new("F1", 45, 0, 1, 1.025, 0, .925, 1, "F1", 0x70, false, KeyGroup.FunctionRow),
        new("F2", 69, 0, 2, 1.95, 0, .925, 1, "F2", 0x71, false, KeyGroup.FunctionRow),
        new("F3", 93, 0, 3, 2.875, 0, .925, 1, "F3", 0x72, false, KeyGroup.FunctionRow),
        new("F4", 117, 0, 4, 3.8, 0, .925, 1, "F4", 0x73, false, KeyGroup.FunctionRow),
        new("F5", 141, 0, 5, 4.825, 0, .925, 1, "F5", 0x74, false, KeyGroup.FunctionRow),
        new("F6", 165, 0, 6, 5.75, 0, .925, 1, "F6", 0x75, false, KeyGroup.FunctionRow),
        new("F7", 189, 0, 7, 6.675, 0, .925, 1, "F7", 0x76, false, KeyGroup.FunctionRow),
        new("F8", 213, 0, 8, 7.6, 0, .925, 1, "F8", 0x77, false, KeyGroup.FunctionRow),
        new("F9", 237, 0, 9, 8.625, 0, .925, 1, "F9", 0x78, false, KeyGroup.FunctionRow),
        new("F10", 261, 0, 10, 9.55, 0, .925, 1, "F10", 0x79, false, KeyGroup.FunctionRow),
        new("F11", 285, 0, 11, 10.475, 0, .925, 1, "F11", 0x7A, false, KeyGroup.FunctionRow),
        new("F12", 309, 0, 12, 11.4, 0, .925, 1, "F12", 0x7B, false, KeyGroup.FunctionRow),
        new("Sc", 333, 0, 13, 12.325, 0, .925, 1, "Sc", 0x91, false, KeyGroup.FunctionRow),
        new("PrtSc", 357, 0, 14, 13.25, 0, .925, 1, "PrtSc", 0x2C, false, KeyGroup.FunctionRow),
        new("Del", 381, 0, 15, 14.175, 0, .925, 1, "Del", 0x2E, false, KeyGroup.FunctionRow),
        new("Home", 405, 0, 16, 16.35, 0, 1, 1, "Home", 0x24, false, KeyGroup.FunctionRow),
        new("PgUp", 429, 0, 17, 17.35, 0, 1, 1, "PgUp", 0x21, false, KeyGroup.FunctionRow),
        new("PgDn", 453, 0, 18, 18.35, 0, 1, 1, "PgDn", 0x22, false, KeyGroup.FunctionRow),
        new("End", 477, 0, 19, 19.35, 0, 1, 1, "End", 0x23, false, KeyGroup.FunctionRow),
        new("Grave", 17, 1, 0, 0, 1, 1, 1, "\"", 0xC0, false, KeyGroup.Numbers),
        new("1", 41, 1, 1, 1, 1, 1, 1, "1", '1', false, KeyGroup.Numbers),
        new("2", 65, 1, 2, 2, 1, 1, 1, "2", '2', false, KeyGroup.Numbers),
        new("3", 89, 1, 3, 3, 1, 1, 1, "3", '3', false, KeyGroup.Numbers),
        new("4", 113, 1, 4, 4, 1, 1, 1, "4", '4', false, KeyGroup.Numbers),
        new("5", 137, 1, 5, 5, 1, 1, 1, "5", '5', false, KeyGroup.Numbers),
        new("6", 161, 1, 6, 6, 1, 1, 1, "6", '6', false, KeyGroup.Numbers),
        new("7", 185, 1, 7, 7, 1, 1, 1, "7", '7', false, KeyGroup.Numbers),
        new("8", 209, 1, 8, 8, 1, 1, 1, "8", '8', false, KeyGroup.Numbers),
        new("9", 233, 1, 9, 9, 1, 1, 1, "9", '9', false, KeyGroup.Numbers),
        new("0", 257, 1, 10, 10, 1, 1, 1, "0", '0', false, KeyGroup.Numbers),
        new("Minus", 281, 1, 11, 11, 1, 1, 1, "*", 0xBD, false, KeyGroup.Numbers),
        new("Equals", 305, 1, 12, 12, 1, 1, 1, "-", 0xBB, false, KeyGroup.Numbers),
        new("Backspace", 353, 1, 13, 13, 1, 2.1, 1, "Bksp", 0x08, false, KeyGroup.Modifiers),
        new("NumLock", 377, 1, 14, 16.35, 1, 1, 1, "Num", 0x90, false, KeyGroup.Numpad),
        new("NumpadDiv", 401, 1, 15, 17.35, 1, 1, 1, "/", 0x6F, true, KeyGroup.Numpad),
        new("NumpadMul", 425, 1, 16, 18.35, 1, 1, 1, "*", 0x6A, false, KeyGroup.Numpad),
        new("NumpadMinus", 449, 1, 17, 19.35, 1, 1, 1, "-", 0x6D, false, KeyGroup.Numpad),
        new("Tab", 13, 2, 0, 0, 2, 1.5, 1, "Tab", 0x09, false, KeyGroup.Modifiers),
        new("Q", 61, 2, 1, 1.5, 2, 1, 1, "Q", 'Q', false, KeyGroup.Alphanumeric),
        new("W", 85, 2, 2, 2.5, 2, 1, 1, "W", 'W', false, KeyGroup.Wasd),
        new("E", 109, 2, 3, 3.5, 2, 1, 1, "E", 'E', false, KeyGroup.Alphanumeric),
        new("R", 133, 2, 4, 4.5, 2, 1, 1, "R", 'R', false, KeyGroup.Alphanumeric),
        new("T", 157, 2, 5, 5.5, 2, 1, 1, "T", 'T', false, KeyGroup.Alphanumeric),
        new("Y", 181, 2, 6, 6.5, 2, 1, 1, "Y", 'Y', false, KeyGroup.Alphanumeric),
        new("U", 205, 2, 7, 7.5, 2, 1, 1, "U", 'U', false, KeyGroup.Alphanumeric),
        new("I", 229, 2, 8, 8.5, 2, 1, 1, "I", 'I', false, KeyGroup.Alphanumeric),
        new("O", 253, 2, 9, 9.5, 2, 1, 1, "O", 'O', false, KeyGroup.Alphanumeric),
        new("P", 277, 2, 10, 10.5, 2, 1, 1, "P", 'P', false, KeyGroup.Alphanumeric),
        new("BracketL", 301, 2, 11, 11.5, 2, 1, 1, "Ğ", 0xDB, false, KeyGroup.Alphanumeric),
        new("BracketR", 325, 2, 12, 12.5, 2, 1, 1, "Ü", 0xDD, false, KeyGroup.Alphanumeric),
        new("Enter", 349, 2, 13, 13.5, 2, 1.6, 2, "Enter", 0x0D, false, KeyGroup.Modifiers),
        new("Numpad7", 373, 2, 14, 16.35, 2, 1, 1, "7", 0x67, false, KeyGroup.Numpad),
        new("Numpad8", 397, 2, 15, 17.35, 2, 1, 1, "8", 0x68, false, KeyGroup.Numpad),
        new("Numpad9", 421, 2, 16, 18.35, 2, 1, 1, "9", 0x69, false, KeyGroup.Numpad),
        new("NumpadPlus", 445, 2, 17, 19.35, 2, 1, 2, "+", 0x6B, false, KeyGroup.Numpad),
        new("CapsLock", 9, 3, 0, 0, 3, 1.75, 1, "Caps", 0x14, false, KeyGroup.Modifiers),
        new("A", 57, 3, 1, 1.75, 3, 1, 1, "A", 'A', false, KeyGroup.Wasd),
        new("S", 81, 3, 2, 2.75, 3, 1, 1, "S", 'S', false, KeyGroup.Wasd),
        new("D", 105, 3, 3, 3.75, 3, 1, 1, "D", 'D', false, KeyGroup.Wasd),
        new("F", 129, 3, 4, 4.75, 3, 1, 1, "F", 'F', false, KeyGroup.Alphanumeric),
        new("G", 153, 3, 5, 5.75, 3, 1, 1, "G", 'G', false, KeyGroup.Alphanumeric),
        new("H", 177, 3, 6, 6.75, 3, 1, 1, "H", 'H', false, KeyGroup.Alphanumeric),
        new("J", 201, 3, 7, 7.75, 3, 1, 1, "J", 'J', false, KeyGroup.Alphanumeric),
        new("K", 225, 3, 8, 8.75, 3, 1, 1, "K", 'K', false, KeyGroup.Alphanumeric),
        new("L", 249, 3, 9, 9.75, 3, 1, 1, "L", 'L', false, KeyGroup.Alphanumeric),
        new("Semicolon", 273, 3, 10, 10.75, 3, 1, 1, "Ş", 0xBA, false, KeyGroup.Alphanumeric),
        new("Quote", 297, 3, 11, 11.75, 3, 1, 1, "İ", 0xDE, false, KeyGroup.Alphanumeric),
        new("Backslash", 321, 3, 12, 13.5, 2, 1.6, 2, "", 0xDC, false, KeyGroup.Modifiers),
        new("Numpad4", 369, 3, 13, 16.35, 3, 1, 1, "4", 0x64, false, KeyGroup.Numpad),
        new("Numpad5", 393, 3, 14, 17.35, 3, 1, 1, "5", 0x65, false, KeyGroup.Numpad),
        new("Numpad6", 417, 3, 15, 18.35, 3, 1, 1, "6", 0x66, false, KeyGroup.Numpad),
        new("ShiftL", 29, 4, 0, 0, 4, 1.25, 1, "Shift", 0xA0, false, KeyGroup.Modifiers),
        new("ISO_Backslash", 53, 4, 1, 1.25, 4, 1, 1, "<", 0xE2, false, KeyGroup.Alphanumeric),
        new("Z", 77, 4, 2, 2.25, 4, 1, 1, "Z", 'Z', false, KeyGroup.Alphanumeric),
        new("X", 101, 4, 3, 3.25, 4, 1, 1, "X", 'X', false, KeyGroup.Alphanumeric),
        new("C", 125, 4, 4, 4.25, 4, 1, 1, "C", 'C', false, KeyGroup.Alphanumeric),
        new("V", 149, 4, 5, 5.25, 4, 1, 1, "V", 'V', false, KeyGroup.Alphanumeric),
        new("B", 173, 4, 6, 6.25, 4, 1, 1, "B", 'B', false, KeyGroup.Alphanumeric),
        new("N", 197, 4, 7, 7.25, 4, 1, 1, "N", 'N', false, KeyGroup.Alphanumeric),
        new("M", 221, 4, 8, 8.25, 4, 1, 1, "M", 'M', false, KeyGroup.Alphanumeric),
        new("Comma", 245, 4, 9, 9.25, 4, 1, 1, "Ö", 0xBC, false, KeyGroup.Alphanumeric),
        new("Period", 269, 4, 10, 10.25, 4, 1, 1, "Ç", 0xBE, false, KeyGroup.Alphanumeric),
        new("Slash", 293, 4, 11, 11.25, 4, 1, 1, ".", 0xBF, false, KeyGroup.Alphanumeric),
        new("ShiftR", 341, 4, 12, 12.25, 4, 1.75, 1, "Shift", 0xA1, false, KeyGroup.Modifiers),
        new("ArrowUp", 337, 4, 13, 14.1, 4, 1, 1, "▲", 0x26, true, KeyGroup.Arrows),
        new("Numpad1", 365, 4, 14, 16.35, 4, 1, 1, "1", 0x61, false, KeyGroup.Numpad),
        new("Numpad2", 389, 4, 15, 17.35, 4, 1, 1, "2", 0x62, false, KeyGroup.Numpad),
        new("Numpad3", 413, 4, 16, 18.35, 4, 1, 1, "3", 0x63, false, KeyGroup.Numpad),
        new("NumpadEnter", 437, 4, 17, 19.35, 4, 1, 2, "Ent", 0x0D, true, KeyGroup.Numpad),
        new("CtrlL", 1, 5, 0, 0, 5, 1.25, 1, "Ctrl", 0xA2, false, KeyGroup.Modifiers),
        new("Fn", 49, 5, 1, 1.25, 5, 1, 1, "Fn", 0, false, KeyGroup.Modifiers),
        new("Windows", 73, 5, 2, 2.25, 5, 1.25, 1, "Win", 0x5B, false, KeyGroup.Modifiers),
        new("AltL", 97, 5, 3, 3.5, 5, 1.25, 1, "Alt", 0xA4, false, KeyGroup.Modifiers),
        new("Space", 169, 5, 4, 4.75, 5, 5.25, 1, "Space", 0x20, false, KeyGroup.Alphanumeric),
        new("AltGr", 241, 5, 5, 10, 5, 1.25, 1, "AltGr", 0xA5, true, KeyGroup.Modifiers),
        new("CopilotKey", 289, 5, 6, 11.25, 5, 1.25, 1, "Copilot", 0x86, false, KeyGroup.Modifiers),
        new("ArrowLeft", 313, 5, 7, 13, 5, 1, 1, "◄", 0x25, true, KeyGroup.Arrows),
        new("ArrowDown", 433, 5, 8, 14.1, 5, 1, 1, "▼", 0x28, true, KeyGroup.Arrows),
        new("ArrowRight", 361, 5, 9, 15.2, 5, 1, 1, "►", 0x27, true, KeyGroup.Arrows),
        new("Numpad0", 385, 5, 10, 16.35, 5, 2, 1, "0", 0x60, false, KeyGroup.Numpad),
        new("NumpadDecimal", 409, 5, 11, 18.35, 5, 1, 1, ".", 0x6E, false, KeyGroup.Numpad),
    };

    public static ReadOnlyCollection<KeyEntry> AllKeys { get; } = _entries.AsReadOnly();
    private static readonly Dictionary<int, KeyEntry> _byOffset = new();
    private static readonly Dictionary<(int vk, bool extended), KeyEntry> _byVk = new();
    private static readonly Dictionary<(int row, int col), KeyEntry> _byGrid = new();
    private static readonly Dictionary<(int scanCode, bool extended), KeyEntry> _byScanCode = new();

    private static readonly Dictionary<string, (int scanCode, bool extended)> PhysicalKeys = new()
    {
        ["Esc"] = (0x01, false),
        ["F1"] = (0x3B, false),
        ["F2"] = (0x3C, false),
        ["F3"] = (0x3D, false),
        ["F4"] = (0x3E, false),
        ["F5"] = (0x3F, false),
        ["F6"] = (0x40, false),
        ["F7"] = (0x41, false),
        ["F8"] = (0x42, false),
        ["F9"] = (0x43, false),
        ["F10"] = (0x44, false),
        ["F11"] = (0x57, false),
        ["F12"] = (0x58, false),
        ["Grave"] = (0x29, false),
        ["1"] = (0x02, false),
        ["2"] = (0x03, false),
        ["3"] = (0x04, false),
        ["4"] = (0x05, false),
        ["5"] = (0x06, false),
        ["6"] = (0x07, false),
        ["7"] = (0x08, false),
        ["8"] = (0x09, false),
        ["9"] = (0x0A, false),
        ["0"] = (0x0B, false),
        ["Minus"] = (0x0C, false),
        ["Equals"] = (0x0D, false),
        ["Backspace"] = (0x0E, false),
        ["Tab"] = (0x0F, false),
        ["Q"] = (0x10, false),
        ["W"] = (0x11, false),
        ["E"] = (0x12, false),
        ["R"] = (0x13, false),
        ["T"] = (0x14, false),
        ["Y"] = (0x15, false),
        ["U"] = (0x16, false),
        ["I"] = (0x17, false),
        ["O"] = (0x18, false),
        ["P"] = (0x19, false),
        ["BracketL"] = (0x1A, false),
        ["BracketR"] = (0x1B, false),
        ["CapsLock"] = (0x3A, false),
        ["A"] = (0x1E, false),
        ["S"] = (0x1F, false),
        ["D"] = (0x20, false),
        ["F"] = (0x21, false),
        ["G"] = (0x22, false),
        ["H"] = (0x23, false),
        ["J"] = (0x24, false),
        ["K"] = (0x25, false),
        ["L"] = (0x26, false),
        ["Semicolon"] = (0x27, false),
        ["Quote"] = (0x28, false),
        ["Enter"] = (0x1C, false),
        ["ShiftL"] = (0x2A, false),
        ["ISO_Backslash"] = (0x56, false),
        ["Z"] = (0x2C, false),
        ["X"] = (0x2D, false),
        ["C"] = (0x2E, false),
        ["V"] = (0x2F, false),
        ["B"] = (0x30, false),
        ["N"] = (0x31, false),
        ["M"] = (0x32, false),
        ["Comma"] = (0x33, false),
        ["Period"] = (0x34, false),
        ["Slash"] = (0x35, false),
        ["ShiftR"] = (0x36, false),
        ["CtrlL"] = (0x1D, false),
        ["Windows"] = (0x5B, true),
        ["AltL"] = (0x38, false),
        ["Space"] = (0x39, false),
        ["AltGr"] = (0x38, true),
        ["ArrowUp"] = (0x48, true),
        ["ArrowDown"] = (0x50, true),
        ["ArrowLeft"] = (0x4B, true),
        ["ArrowRight"] = (0x4D, true),
        ["NumLock"] = (0x45, false),
        ["NumpadDiv"] = (0x35, true),
        ["NumpadMul"] = (0x37, false),
        ["NumpadMinus"] = (0x4A, false),
        ["NumpadPlus"] = (0x4E, false),
        ["Numpad7"] = (0x47, false),
        ["Numpad8"] = (0x48, false),
        ["Numpad9"] = (0x49, false),
        ["Numpad4"] = (0x4B, false),
        ["Numpad5"] = (0x4C, false),
        ["Numpad6"] = (0x4D, false),
        ["Numpad1"] = (0x4F, false),
        ["Numpad2"] = (0x50, false),
        ["Numpad3"] = (0x51, false),
        ["Numpad0"] = (0x52, false),
        ["NumpadDecimal"] = (0x53, false),
        ["NumpadEnter"] = (0x1C, true),
        ["Home"] = (0x47, true),
        ["PgUp"] = (0x49, true),
        ["PgDn"] = (0x51, true),
        ["End"] = (0x4F, true),
        ["Del"] = (0x53, true),
        ["PrtSc"] = (0x37, true),
    };

    static KeyMapTable()
    {
        foreach (var key in _entries)
        {
            _byOffset[key.Offset] = key;
            _byGrid[(key.Row, key.Col)] = key;
            if (key.VirtualKey != 0)
            {
                _byVk[(key.VirtualKey, key.IsExtended)] = key;
                _byVk.TryAdd((key.VirtualKey, false), key);
            }
            if (PhysicalKeys.TryGetValue(key.Name, out var physical))
                _byScanCode[physical] = key;
        }
        if (_byOffset.TryGetValue(ScKeyOffset, out var scKey))
        {
            _byVk.TryAdd((0xFF, false), scKey);
            _byVk.TryAdd((0xFF, true), scKey);
        }
    }

    public static KeyEntry? FindByOffset(int offset) => _byOffset.GetValueOrDefault(offset);
    public static KeyEntry? FindByScanCode(int scanCode, bool extended)
        => _byScanCode.GetValueOrDefault((scanCode, extended));

    public static KeyEntry? FindByVirtualKey(int vk, bool isExtended)
    {
        if (_byVk.TryGetValue((vk, isExtended), out var key)) return key;
        if (_byVk.TryGetValue((vk, false), out key)) return key;
        return null;
    }

    public static KeyEntry? FindByGrid(int row, int col)
        => _byGrid.GetValueOrDefault((row, col));

    public static KeyEntry FindNearest(double x, double y)
    {
        KeyEntry best = _entries[0];
        double bestDistSq = double.MaxValue;
        foreach (var key in _entries)
        {
            double dx = key.X + key.Width * 0.5 - x;
            double dy = key.Y + key.Height * 0.5 - y;
            double distSq = dx * dx + dy * dy;
            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                best = key;
            }
        }
        return best;
    }
}
