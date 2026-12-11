using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using GitExtensions.Extensibility.Settings;
using GitUI.Compat;

namespace GitUI.SettingControlBindings;

internal class PseudoSettingControlBinding : SettingControlBinding<PseudoSetting, Control>
{
    public PseudoSettingControlBinding(PseudoSetting setting)
        : base(setting, customControl: null)
    {
    }

    public override Control CreateControl()
    {
        if (Setting.Click is { } click)
        {
            HyperlinkButton link = new() { Content = Setting.Text };
            link.Click += (_, _) => click();
            return link;
        }

        TextBox textBox = PluginSettingControlFactory.CreateTextBox();
        textBox.Text = Setting.Text;
        textBox.IsReadOnly = true;
        textBox.BorderThickness = new Thickness(0);
        if (Setting.Height is int height)
        {
            textBox.AcceptsReturn = true;
            textBox.TextWrapping = TextWrapping.Wrap;
            textBox.Height = height;
        }

        return textBox;
    }

    public override void LoadSetting(SettingsSource settings, Control control)
    {
        // A pseudo setting has no value.
    }

    public override void SaveSetting(SettingsSource settings, Control control)
    {
        // A pseudo setting has no value.
    }
}
