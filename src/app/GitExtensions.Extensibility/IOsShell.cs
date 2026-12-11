namespace GitExtensions.Extensibility;

/// <summary>
///  Opens files, folders, and URIs through the desktop shell. The application implements it, and
///  sets it as <see cref="DesktopServices.OsShell"/> at startup.
/// </summary>
public interface IOsShell
{
    /// <summary>
    ///  Attempts to launch the requested target.
    /// </summary>
    /// <param name="target">A local path or absolute URI.</param>
    /// <param name="kind">The requested desktop-shell operation.</param>
    /// <returns><see langword="true"/> when the desktop accepted the request.</returns>
    bool TryLaunch(string target, OsShellLaunchKind kind);
}

/// <summary>
///  The operation that <see cref="IOsShell.TryLaunch"/> asks the desktop shell to do.
/// </summary>
public enum OsShellLaunchKind
{
    /// <summary>Open a local file or directory with its default application.</summary>
    Open,

    /// <summary>Ask the user which application opens a local file.</summary>
    OpenAs,

    /// <summary>Open a directory in the platform file manager.</summary>
    OpenDirectory,

    /// <summary>Open the directory containing a local path.</summary>
    ShowInDirectory,

    /// <summary>Open an absolute URI with its registered handler.</summary>
    OpenUri,
}
