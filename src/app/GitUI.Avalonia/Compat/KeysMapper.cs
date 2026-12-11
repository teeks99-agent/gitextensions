using Avalonia.Input;
using GitExtensions.Platform;
using ResourceManager.Hotkey;

namespace GitUI.Compat;

/// <summary>Maps between Avalonia keys and the <see cref="Keys"/> values that hotkey settings save.</summary>
internal static class KeysMapper
{
    public static KeyGesture? ToKeyGesture(Keys? keyData)
        => ToKeyGesture(keyData, AppPlatform.IsMacOS);

    // parity-scaffolding: Verifies the macOS Command projection on Windows and Linux test hosts.
    internal static KeyGesture? ToKeyGesture(Keys? keyData, bool useMetaForControl)
    {
        if (keyData is null)
        {
            return null;
        }

        Keys keyCode = keyData.Value & Keys.KeyCode;
        Key key = keyCode switch
        {
            >= Keys.A and <= Keys.Z => Key.A + (keyCode - Keys.A),
            >= Keys.D0 and <= Keys.D9 => Key.D0 + (keyCode - Keys.D0),
            >= Keys.NumPad0 and <= Keys.NumPad9 => Key.NumPad0 + (keyCode - Keys.NumPad0),
            >= Keys.F1 and <= Keys.F24 => Key.F1 + (keyCode - Keys.F1),
            Keys.Back => Key.Back,
            Keys.Tab => Key.Tab,
            Keys.Enter => Key.Enter,
            Keys.Escape => Key.Escape,
            Keys.Space => Key.Space,
            Keys.PageUp => Key.PageUp,
            Keys.PageDown => Key.PageDown,
            Keys.End => Key.End,
            Keys.Home => Key.Home,
            Keys.Left => Key.Left,
            Keys.Up => Key.Up,
            Keys.Right => Key.Right,
            Keys.Down => Key.Down,
            Keys.Insert => Key.Insert,
            Keys.Delete => Key.Delete,
            Keys.Multiply => Key.Multiply,
            Keys.Add => Key.Add,
            Keys.Subtract => Key.Subtract,
            Keys.Decimal => Key.Decimal,
            Keys.Divide => Key.Divide,
            Keys.OemSemicolon => Key.OemSemicolon,
            Keys.Oemplus => Key.OemPlus,
            Keys.Oemcomma => Key.OemComma,
            Keys.OemMinus => Key.OemMinus,
            Keys.OemPeriod => Key.OemPeriod,
            Keys.OemQuestion => Key.OemQuestion,
            Keys.Oemtilde => Key.OemTilde,
            Keys.OemOpenBrackets => Key.OemOpenBrackets,
            Keys.OemPipe => Key.OemPipe,
            Keys.OemCloseBrackets => Key.OemCloseBrackets,
            Keys.OemQuotes => Key.OemQuotes,
            Keys.OemBackslash => Key.OemBackslash,
            Keys.BrowserBack => Key.BrowserBack,
            Keys.BrowserForward => Key.BrowserForward,
            _ => Key.None,
        };
        if (key == Key.None)
        {
            return null;
        }

        KeyModifiers modifiers = KeyModifiers.None;
        if (keyData.Value.HasFlag(Keys.Shift))
        {
            modifiers |= KeyModifiers.Shift;
        }

        if (keyData.Value.HasFlag(Keys.Control))
        {
            modifiers |= useMetaForControl ? KeyModifiers.Meta : KeyModifiers.Control;
        }

        if (keyData.Value.HasFlag(Keys.Alt))
        {
            modifiers |= KeyModifiers.Alt;
        }

        return new KeyGesture(key, modifiers);
    }

    public static Keys ToKeys(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        return ToKeys(e.Key, e.KeyModifiers);
    }

    public static Keys ToKeys(Key key, KeyModifiers modifiers)
    {
        Keys mappedKey = key switch
        {
            >= Key.A and <= Key.Z => Keys.A + (key - Key.A),
            >= Key.D0 and <= Key.D9 => Keys.D0 + (key - Key.D0),
            >= Key.NumPad0 and <= Key.NumPad9 => Keys.NumPad0 + (key - Key.NumPad0),
            >= Key.F1 and <= Key.F24 => Keys.F1 + (key - Key.F1),
            Key.Back => Keys.Back,
            Key.Tab => Keys.Tab,
            Key.Enter => Keys.Enter,
            Key.Escape => Keys.Escape,
            Key.Space => Keys.Space,
            Key.PageUp => Keys.PageUp,
            Key.PageDown => Keys.PageDown,
            Key.End => Keys.End,
            Key.Home => Keys.Home,
            Key.Left => Keys.Left,
            Key.Up => Keys.Up,
            Key.Right => Keys.Right,
            Key.Down => Keys.Down,
            Key.Insert => Keys.Insert,
            Key.Delete => Keys.Delete,
            Key.Multiply => Keys.Multiply,
            Key.Add => Keys.Add,
            Key.Subtract => Keys.Subtract,
            Key.Decimal => Keys.Decimal,
            Key.Divide => Keys.Divide,
            Key.OemSemicolon => Keys.OemSemicolon,
            Key.OemPlus => Keys.Oemplus,
            Key.OemComma => Keys.Oemcomma,
            Key.OemMinus => Keys.OemMinus,
            Key.OemPeriod => Keys.OemPeriod,
            Key.OemQuestion => Keys.OemQuestion,
            Key.OemTilde => Keys.Oemtilde,
            Key.OemOpenBrackets => Keys.OemOpenBrackets,
            Key.OemPipe => Keys.OemPipe,
            Key.OemCloseBrackets => Keys.OemCloseBrackets,
            Key.OemQuotes => Keys.OemQuotes,
            Key.OemBackslash => Keys.OemBackslash,
            Key.BrowserBack => Keys.BrowserBack,
            Key.BrowserForward => Keys.BrowserForward,
            _ => Keys.None,
        };

        if (mappedKey == Keys.None)
        {
            return mappedKey;
        }

        if (modifiers.HasFlag(KeyModifiers.Shift))
        {
            mappedKey |= Keys.Shift;
        }

        if (modifiers.HasFlag(KeyModifiers.Control) || modifiers.HasFlag(KeyModifiers.Meta))
        {
            // Persisted Git Extensions Ctrl shortcuts map to Command on macOS.
            mappedKey |= Keys.Control;
        }

        if (modifiers.HasFlag(KeyModifiers.Alt))
        {
            mappedKey |= Keys.Alt;
        }

        return mappedKey;
    }
}
