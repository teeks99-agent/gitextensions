namespace ResourceManager.Hotkey;

public static class KeysExtensions
{
    /// <summary>
    /// Strips the modifier from KeyData.
    /// </summary>
    public static Keys GetKeyCode(this Keys keyData)
    {
        return keyData & Keys.KeyCode;
    }

    public static bool IsModifierKey(this Keys key)
    {
        return key == Keys.ShiftKey ||
               key == Keys.ControlKey ||
               key == Keys.Alt;
    }

    public static Keys[] GetModifiers(this Keys key)
    {
        // Retrieve the modifiers, mask away the rest
        Keys modifier = key & Keys.Modifiers;

        List<Keys> modifierList = [];

        void AddIfContains(Keys m)
        {
            if (m == (m & modifier))
            {
                modifierList.Add(m);
            }
        }

        AddIfContains(Keys.Control);
        AddIfContains(Keys.Shift);
        AddIfContains(Keys.Alt);

        return [.. modifierList];
    }

    public static string ToText(this Keys key)
    {
        return string.Join(
            "+",
            key.GetModifiers()
                .Union(new[] { key.GetKeyCode() })
                .Select(k => k.ToFormattedString())
                .ToArray());
    }

    public static string? ToFormattedString(this Keys key)
    {
        if (key == Keys.Oemcomma)
        {
            return ",";
        }

        if (key == Keys.Decimal)
        {
            return ".";
        }

        // Get the string representation
        string? str = key.GetName();

        // Strip the leading 'D' if it's a Decimal Key (D1, D2, ...)
        if (str?.Length is 2 && str[0] == 'D')
        {
            str = str[1].ToString();
        }

        return str;
    }

    public static string ToShortcutKeyDisplayString(this Keys key)
        => key.ToText();

    public static string ToShortcutKeyToolTipString(this Keys key)
        => key == Keys.None ? "" : $"({key.ToShortcutKeyDisplayString()})";

    /// <summary>
    ///  Gets the name of one key or modifier, as menus show it.
    /// </summary>
    private static string? GetName(this Keys key)
        => key switch
        {
            Keys.None => null,
            Keys.Control => "Ctrl",
            Keys.Shift => "Shift",
            Keys.Alt => "Alt",

            // Enum.ToString() may name the 0xE2 key by its Oem102 alias.
            Keys.OemBackslash => nameof(Keys.OemBackslash),
            _ => key.ToString(),
        };
}
