namespace GitExtensions.Extensibility;

/// <summary>
///  The desktop services that the application provides to code that cannot use its user
///  interface, such as the git engine and plugins. The application sets them at startup.
/// </summary>
public static class DesktopServices
{
    private static IMessageBoxHost? _messageBoxHost;
    private static IFolderPicker? _folderPicker;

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

    private static InvalidOperationException NotSet(string service)
        => new($"The application must set {nameof(DesktopServices)}.{service} at startup.");
}
