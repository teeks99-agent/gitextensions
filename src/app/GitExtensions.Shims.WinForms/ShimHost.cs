namespace GitExtensions.Shims.WinForms;

/// <summary>
///  Registry for the platform services behind the WinForms stand-in types.
///  The Avalonia application installs implementations at startup; shared-tier code never
///  accesses this type directly.
/// </summary>
public static class ShimHost
{
    private static IClipboard? _clipboard;

    /// <summary>
    ///  Gets or sets the clipboard service behind <see cref="WinForms.Clipboard"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">No service has been installed.</exception>
    public static IClipboard Clipboard
    {
        get => _clipboard ?? throw new InvalidOperationException($"No {nameof(IClipboard)} has been installed. The application must assign {nameof(ShimHost)}.{nameof(Clipboard)} at startup.");
        set => _clipboard = value;
    }

    private static IOsShell? _osShell;

    /// <summary>
    ///  Gets or sets the desktop-shell service used by portable shared code.
    /// </summary>
    /// <exception cref="InvalidOperationException">No service has been installed.</exception>
    public static IOsShell OsShell
    {
        get => _osShell ?? throw new InvalidOperationException($"No {nameof(IOsShell)} has been installed. The application must assign {nameof(ShimHost)}.{nameof(OsShell)} at startup.");
        set => _osShell = value;
    }
}
