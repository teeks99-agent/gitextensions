using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using GitCommands.Settings;
using GitExtensions.Extensibility.Settings;
using GitUI.SettingControlBindings;

namespace GitUI.Compat;

/// <summary>
/// Provides the native Avalonia control boundary used by setting-control bindings.
/// </summary>
public abstract class PluginSettingBinding
{
    public abstract Control GetControl();

    public abstract void LoadSetting(SettingsSource settings);

    public abstract void SaveSetting(SettingsSource settings);

    public abstract string? Caption();

    public abstract ISetting GetSetting();

    internal Control Control => GetControl();

    internal void Load(SettingsSource settings) => LoadSetting(settings);

    internal void Save(SettingsSource settings) => SaveSetting(settings);

    internal void SetPlaceholder(string numberPlaceholder, string stringPlaceholder)
    {
        NumberSettingControlBinding.PlaceholderText = numberPlaceholder;
        StringSettingControlBinding.PlaceholderText = stringPlaceholder;

        switch (GetControl())
        {
            case NumericUpDown numericUpDown when GetSetting() is NumberSetting<int>:
                numericUpDown.PlaceholderText = numberPlaceholder;
                break;
            case TextBox textBox when GetSetting().GetType().IsGenericType
                && GetSetting().GetType().GetGenericTypeDefinition() == typeof(NumberSetting<>):
                textBox.PlaceholderText = numberPlaceholder;
                break;
            case TextBox textBox when GetSetting() is StringSetting or PasswordSetting:
                textBox.PlaceholderText = string.Format(stringPlaceholder, StringSettingControlBinding.EmptyStringValue);
                break;
        }
    }
}

internal static class PluginSettingControlFactory
{
    internal const string EmptyStringValue = StringSettingControlBinding.EmptyStringValue;
    internal const string NumberPlaceholder = "no value set";
    internal const string StringPlaceholder = "no value set; for empty string, enter \"{0}\" without the double quotes";

    internal static PluginSettingBinding Create(ISetting setting)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return SettingControlBindingsProvider.CreateControlBinding(setting);
    }

    internal static TextBox CreateTextBox()
    {
        // WinForms' single-line TextBox preferred height is 23 DIPs at the shared 9 pt
        // UI font. Preserve that implicit source default at the toolkit boundary.
        TextBox control = new() { Height = 23 };
        control.Classes.Add("plugin-setting-text");
        return control;
    }

    // Avalonia cannot call the internal parser exposed only to the original GitUI assembly.
    internal static bool TryConvertNumberFromString<T>(string? value, out object? result)
    {
        Type type = typeof(T);
        if (type == typeof(int) && int.TryParse(value, out int intResult))
        {
            result = intResult;
            return true;
        }

        if (type == typeof(float) && float.TryParse(value, out float floatResult))
        {
            result = floatResult;
            return true;
        }

        if (type == typeof(double) && double.TryParse(value, out double doubleResult))
        {
            result = doubleResult;
            return true;
        }

        if (type == typeof(long) && long.TryParse(value, out long longResult))
        {
            result = longResult;
            return true;
        }

        result = null;
        return false;
    }
}
