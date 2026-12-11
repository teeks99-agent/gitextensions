using System.Net;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using GitExtensions.Extensibility.Settings;
using GitUI.Compat;

namespace GitUI.SettingControlBindings;

internal sealed class CredentialsSettingControlBinding : SettingControlBinding<CredentialsSetting, Grid>
{
    public CredentialsSettingControlBinding(CredentialsSetting setting)
        : base(setting, customControl: null)
    {
    }

    public override Grid CreateControl()
    {
        TextBox passwordTextBox = new()
        {
            Height = 23,
            Name = "passwordTextBox",
            PasswordChar = '\u25CF',
            VerticalAlignment = VerticalAlignment.Top,
        };
        TextBox userNameTextBox = new()
        {
            Height = 23,
            Name = "userNameTextBox",
            VerticalAlignment = VerticalAlignment.Top,
        };
        Grid mainTableLayoutPanel = new()
        {
            Name = "mainTableLayoutPanel",
            ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto,*"),
            Height = 24,
        };
        Grid control = new()
        {
            Height = 24,
            Children = { mainTableLayoutPanel },
        };
        control.Tag = (userNameTextBox, passwordTextBox);
        TextBlock userNameLabel = CreateLabel("User name", "userNameLabel", column: 0);
        TextBlock passwordLabel = CreateLabel("API token/Password", "passwordLabel", column: 2);
        PlaceTextBox(userNameTextBox, column: 1);
        PlaceTextBox(passwordTextBox, column: 3);

        // Match the source TableLayoutPanel.Controls order, which is also the semantic
        // accessibility and capture-tree order.
        mainTableLayoutPanel.Children.Add(userNameLabel);
        mainTableLayoutPanel.Children.Add(userNameTextBox);
        mainTableLayoutPanel.Children.Add(passwordTextBox);
        mainTableLayoutPanel.Children.Add(passwordLabel);
        return control;

        static TextBlock CreateLabel(string labelText, string labelName, int column)
        {
            TextBlock label = new()
            {
                Height = 20,
                Margin = column == 0 ? new Thickness(0, 3, 4, 0) : new Thickness(4, 3, 4, 0),
                Name = labelName,
                Text = labelText,
                VerticalAlignment = VerticalAlignment.Top,
            };
            Grid.SetColumn(label, column);
            WinFormsAutoSizeTextBlock.Attach(label);
            return label;
        }

        static void PlaceTextBox(TextBox textBox, int column)
        {
            textBox.Margin = column == 1 ? new Thickness(4, 0) : new Thickness(4, 0, 0, 0);
            Grid.SetColumn(textBox, column);
        }
    }

    public override void LoadSetting(SettingsSource settings, Grid control)
    {
        (TextBox userNameTextBox, TextBox passwordTextBox) = ((TextBox, TextBox))control.Tag!;
        if (SettingLevelSupported(settings.SettingLevel))
        {
            NetworkCredential credentials = Setting.GetValueOrDefault(settings);
            userNameTextBox.Text = credentials.UserName;
            passwordTextBox.Text = credentials.Password;
            control.IsEnabled = true;
        }
        else
        {
            userNameTextBox.Text = string.Empty;
            passwordTextBox.Text = string.Empty;
            control.IsEnabled = false;
        }
    }

    public override void SaveSetting(SettingsSource settings, Grid control)
    {
        (TextBox userNameTextBox, TextBox passwordTextBox) = ((TextBox, TextBox))control.Tag!;
        if (SettingLevelSupported(settings.SettingLevel))
        {
            Setting.SaveValue(settings, userNameTextBox.Text ?? string.Empty, passwordTextBox.Text ?? string.Empty);

            // Reload actual settings.
            LoadSetting(settings, control);
        }
    }

    private static bool SettingLevelSupported(SettingLevel settingLevel)
    {
        return settingLevel switch
        {
            SettingLevel.Global or SettingLevel.Local or SettingLevel.Effective => true,
            _ => false,
        };
    }
}
