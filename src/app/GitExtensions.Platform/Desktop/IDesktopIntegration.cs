using GitExtensions.Extensibility;

namespace GitExtensions.Platform.Desktop;

public interface IDesktopIntegration
{
    Task<bool> TryLaunchAsync(string target, OsShellLaunchKind kind);
}
