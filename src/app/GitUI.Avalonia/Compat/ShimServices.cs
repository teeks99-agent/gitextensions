using Avalonia.Controls.ApplicationLifetimes;
using GitExtensions.Extensibility;
using GitExtensions.Platform.Desktop;
using GitExtensions.Shims.WinForms;

namespace GitUI.Compat;

/// <summary>
///  Installs the Avalonia implementations of the desktop services
///  (see <see cref="DesktopServices"/> and <see cref="ShimHost"/>).
/// </summary>
public static class ShimServices
{
    public static void Install(IClassicDesktopStyleApplicationLifetime desktop)
        => Install(desktop, new XdgDesktopPortal());

    // parity-scaffolding: substitute only external OS detection and portal I/O in headless tests.
    internal static void Install(IClassicDesktopStyleApplicationLifetime desktop, IXdgDesktopPortal portal, Func<bool>? isLinux = null)
    {
        DesktopServices.MessageBoxHost = new AvaloniaMessageBoxHost(desktop);
        DesktopServices.FolderPicker = new AvaloniaFolderPicker(desktop);
        ShimHost.Clipboard = new AvaloniaClipboard(desktop);
        ShimHost.OsShell = new AvaloniaOsShell(desktop, portal, isLinux);
    }
}
