using System.Diagnostics;
using System.Reflection;

namespace GitExtUtils;

/// <summary>
///  The name and version of the running application, and where it is installed and keeps its
///  data. The values come from the entry assembly and the process, as in WinForms.
/// </summary>
public static class ApplicationInfo
{
    /// <summary>
    ///  Gets the product name of the entry assembly, or the process name if it has none.
    /// </summary>
    public static string ProductName
        => Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyProductAttribute>()?.Product
            ?? Process.GetCurrentProcess().ProcessName;

    /// <summary>
    ///  Gets the informational version of the entry assembly.
    /// </summary>
    public static string ProductVersion
        => Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? "1.0.0.0";

    /// <summary>
    ///  Gets the path of the executable that started the process.
    /// </summary>
    public static string ExecutablePath
        => Environment.ProcessPath ?? Assembly.GetEntryAssembly()?.Location ?? string.Empty;

    /// <summary>
    ///  Gets the directory of the application, also when a separate .NET host started it.
    /// </summary>
    public static string StartupPath => Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory);

    /// <summary>
    ///  Gets the directory for the user's data of this version of the application:
    ///  <c>{ApplicationData}/{Company}/{Product}/{ProductVersion}</c>, where
    ///  <c>ApplicationData</c> is <c>~/.config</c> on Linux.
    /// </summary>
    public static string UserAppDataPath
    {
        get
        {
            string company = Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company ?? ProductName;
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                company,
                ProductName,
                ProductVersion);
        }
    }
}
