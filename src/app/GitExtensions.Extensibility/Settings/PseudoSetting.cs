namespace GitExtensions.Extensibility.Settings;

/// <summary>
///  Not a real setting, as it saves no value: a text, or a link that runs an action, shown among
///  the settings.
/// </summary>
public class PseudoSetting : ISetting
{
    /// <summary>
    ///  Shows read-only text.
    /// </summary>
    /// <param name="text">The text to show.</param>
    /// <param name="caption">The caption next to the text.</param>
    /// <param name="height">The height of a text with several lines; <see langword="null"/> for one line.</param>
    public PseudoSetting(string text, string caption = "    ", int? height = null)
    {
        Text = text;
        Caption = caption;
        Height = height;
    }

    /// <summary>
    ///  Shows a link.
    /// </summary>
    /// <param name="text">The text of the link.</param>
    /// <param name="click">The action to run when the link is clicked.</param>
    /// <param name="caption">The caption next to the link.</param>
    public PseudoSetting(string text, Action click, string caption = "")
    {
        Text = text;
        Click = click;
        Caption = caption;
    }

    public string Name { get; } = "PseudoSetting";
    public string Caption { get; }

    /// <summary>
    ///  Gets the text, or the text of the link.
    /// </summary>
    public string Text { get; }

    /// <summary>
    ///  Gets the height of a text with several lines, or <see langword="null"/> for one line.
    /// </summary>
    public int? Height { get; }

    /// <summary>
    ///  Gets the action of a link, or <see langword="null"/> for a text.
    /// </summary>
    public Action? Click { get; }
}
