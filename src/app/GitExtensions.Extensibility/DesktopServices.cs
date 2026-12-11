namespace GitExtensions.Extensibility;

/// <summary>
///  The desktop services that the application provides to code that cannot use its user
///  interface, such as the git engine and plugins. The application sets them at startup.
/// </summary>
public static class DesktopServices
{
    private static IMessageBoxHost? _messageBoxHost;
    private static IFolderPicker? _folderPicker;
    private static ITextClipboard? _clipboard;
    private static IOsShell? _osShell;

    /// <summary>
    ///  Gets or sets what shows the message boxes of <see cref="MessageBoxes"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The application has not set it.</exception>
    public static IMessageBoxHost MessageBoxHost
    {
        get => _messageBoxHost ?? throw NotSet(nameof(MessageBoxHost));
        set => _messageBoxHost = value;
    }

    /// <summary>
    ///  Gets or sets what lets the user pick a folder.
    /// </summary>
    /// <exception cref="InvalidOperationException">The application has not set it.</exception>
    public static IFolderPicker FolderPicker
    {
        get => _folderPicker ?? throw NotSet(nameof(FolderPicker));
        set => _folderPicker = value;
    }

    /// <summary>
    ///  Gets or sets the clipboard.
    /// </summary>
    /// <exception cref="InvalidOperationException">The application has not set it.</exception>
    public static ITextClipboard Clipboard
    {
        get => _clipboard ?? throw NotSet(nameof(Clipboard));
        set => _clipboard = value;
    }

    /// <summary>
    ///  Gets or sets the desktop shell, which opens files, folders and URIs.
    /// </summary>
    /// <exception cref="InvalidOperationException">The application has not set it.</exception>
    public static IOsShell OsShell
    {
        get => _osShell ?? throw NotSet(nameof(OsShell));
        set => _osShell = value;
    }

    private static InvalidOperationException NotSet(string service)
        => new($"The application must set {nameof(DesktopServices)}.{service} at startup.");
}
