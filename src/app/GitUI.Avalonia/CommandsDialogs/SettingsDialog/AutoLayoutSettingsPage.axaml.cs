using Avalonia.Controls;
using GitExtensions.Extensibility.Settings;
using GitUI.Compat;

namespace GitUI.CommandsDialogs.SettingsDialog;

public abstract partial class AutoLayoutSettingsPage : DistributedSettingsPage, ISettingsLayout
{
    private ISettingsLayout? _settingsLayout;

    public AutoLayoutSettingsPage(IServiceProvider serviceProvider)
       : base(serviceProvider)
    {
    }

    protected virtual ISettingsLayout GetSettingsLayout()
    {
        if (_settingsLayout is null)
        {
            _settingsLayout = CreateSettingsLayout();
            if (_settingsLayout.GetControl().Parent is null)
            {
                Content = new ScrollViewer
                {
                    HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
                    VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
                    Content = _settingsLayout.GetControl(),
                };
            }
        }

        return _settingsLayout;
    }

    protected virtual ISettingsLayout CreateSettingsLayout()
    {
        return new TableSettingsLayout(this, CreateDefaultTableLayoutPanel());
    }

    public static Grid CreateDefaultTableLayoutPanel()
    {
        return new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"),
        };
    }

    public void AddSettingControl(PluginSettingBinding controlBinding)
    {
        GetSettingsLayout().AddSettingControl(controlBinding);
    }

    public Control GetControl()
    {
        throw new NotImplementedException();
    }

    public void AddSettingsLayout(ISettingsLayout layout)
    {
        GetSettingsLayout().AddSettingsLayout(layout);
    }
}

public interface ISettingsLayout
{
    void AddSettingControl(PluginSettingBinding controlBinding);
    void AddSettingsLayout(ISettingsLayout layout);
    Control GetControl();
    void AddControlBinding(PluginSettingBinding controlBinding);
}

public abstract class BaseSettingsLayout : ISettingsLayout
{
    public readonly ISettingsLayout ParentLayout;

    protected BaseSettingsLayout(ISettingsLayout parentLayout)
    {
        ParentLayout = parentLayout;
    }

    public void AddControlBinding(PluginSettingBinding controlBinding)
    {
        ParentLayout.AddControlBinding(controlBinding);
    }

    public void AddSettingControl(PluginSettingBinding controlBinding)
    {
        AddControlBinding(controlBinding);
        AddSettingControlImpl(controlBinding);
    }

    public abstract void AddSettingControlImpl(PluginSettingBinding controlBinding);
    public abstract void AddSettingsLayout(ISettingsLayout layout);
    public abstract Control GetControl();
}

public class TableSettingsLayout : BaseSettingsLayout
{
    protected Grid Panel { get; }
    private int _currentRow = -1;

    public TableSettingsLayout(ISettingsLayout parentLayout, Grid panel)
        : base(parentLayout)
    {
        Panel = panel;
    }

    public override void AddSettingControlImpl(PluginSettingBinding binding)
    {
        _currentRow++;
        Panel.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        string? caption = binding.Caption();
        if (caption is not null)
        {
            TextBlock label = new()
            {
                Text = caption,
                Margin = new Avalonia.Thickness(0, 2, 0, 0),
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top,
            };
            Grid.SetRow(label, _currentRow);
            Panel.Children.Add(label);
        }

        Grid.SetRow(binding.Control, _currentRow);
        Grid.SetColumn(binding.Control, 1);
        binding.Control.Margin = new Avalonia.Thickness(3);
        Panel.Children.Add(binding.Control);
    }

    public override void AddSettingsLayout(ISettingsLayout layout)
    {
        _currentRow++;
        Control control = layout.GetControl();
        Panel.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Grid.SetRow(control, _currentRow);
        Grid.SetColumn(control, 1);
        control.Margin = new Avalonia.Thickness(3);
        Panel.Children.Add(control);
    }

    public override Control GetControl()
    {
        return Panel;
    }
}
