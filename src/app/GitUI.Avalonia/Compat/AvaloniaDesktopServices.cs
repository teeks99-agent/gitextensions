using Avalonia.Controls.ApplicationLifetimes;
using GitExtensions.Extensibility;
using GitExtensions.Platform.Desktop;

namespace GitUI.Compat;

/// <summary>
///  Installs the Avalonia implementations of the <see cref="DesktopServices"/>.
/// </summary>
public static class AvaloniaDesktopServices
{
    public static void Install(IClassicDesktopStyleApplicationLifetime desktop)
        => Install(desktop, new XdgDesktopPortal());

    // parity-scaffolding: substitute only external OS detection and portal I/O in headless tests.
    internal static void Install(IClassicDesktopStyleApplicationLifetime desktop, IXdgDesktopPortal portal, Func<bool>? isLinux = null)
    {
        DesktopServices.MessageBoxHost = new AvaloniaMessageBoxHost(desktop);
        DesktopServices.FolderPicker = new AvaloniaFolderPicker(desktop);
        DesktopServices.Clipboard = new AvaloniaClipboard(desktop);
        DesktopServices.OsShell = new AvaloniaOsShell(desktop, portal, isLinux);
    }
}
