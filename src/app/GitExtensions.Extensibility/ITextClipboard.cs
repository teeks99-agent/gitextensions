namespace GitExtensions.Extensibility;

/// <summary>
///  Reads and writes text on the clipboard. The application implements it, and sets it as
///  <see cref="DesktopServices.Clipboard"/> at startup. Each call returns when the clipboard has
///  done it.
/// </summary>
public interface ITextClipboard
{
    /// <summary>
    ///  Places text on the clipboard.
    /// </summary>
    void SetText(string text);

    /// <summary>
    ///  Returns the clipboard text, or an empty string when the clipboard holds no text.
    /// </summary>
    string GetText();

    /// <summary>
    ///  Returns whether the clipboard currently holds text.
    /// </summary>
    bool ContainsText();
}
