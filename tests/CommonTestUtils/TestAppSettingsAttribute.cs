using GitCommands;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

namespace CommonTestUtils;

[AttributeUsage(AttributeTargets.Assembly)]
public sealed class TestAppSettingsAttribute : Attribute, ITestAction
{
    // The test assemblies share the settings file, so they take turns, each holding this file open.
    // Unlike a named mutex, an open file has no owning thread, which NUnit may change between
    // BeforeTest and AfterTest, and the system closes it when a test host dies.
    private static readonly string _lockFilePath = Path.Combine(
        Path.GetTempPath(),
        $"GitExtensionsTestAssemblySerializer-{Environment.UserName}.lock");

    private FileStream? _lock;

    public ActionTargets Targets => ActionTargets.Suite;

    public void BeforeTest(ITest test)
    {
        _lock = AcquireLock();

        // A test host may run under the shared dotnet runtime rather than a native testhost.exe apphost (e.g. on the
        // arm64 CI runner, which has no native testhost.exe). In that case ApplicationInfo.ExecutablePath — and therefore
        // AppSettings.GetGitExtensionsDirectory() — points at the dotnet install directory instead of the test output,
        // so app-relative content such as the Themes folder cannot be found and theme loading throws (and, worse, pops
        // a modal error dialog that hangs the headless run). Pin the path to the test's own directory so it resolves.
        AppSettings.GetTestAccessor().ApplicationExecutablePath = Path.Combine(AppContext.BaseDirectory, "GitExtensions.exe");

        string settingsFilePath = AppSettings.SettingsContainer.SettingsCache.SettingsFilePath;
        if (File.Exists(settingsFilePath))
        {
            File.Delete(settingsFilePath);
        }

        AppSettings.SettingsContainer.SettingsCache.Load();

        AppSettings.CheckForUpdates.Value = false;
        AppSettings.ShowAvailableDiffTools.Value = false;

        // Create the settings file so that the SettingsCache does not think it should reload the file again and again
        AppSettings.SettingsContainer.SettingsCache.Save();
    }

    public void AfterTest(ITest test)
    {
        AppSettings.SettingsContainer.SettingsCache.Dispose();
        _lock?.Dispose();
        _lock = null;
    }

    private static FileStream AcquireLock()
    {
        while (true)
        {
            try
            {
                return new FileStream(_lockFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                // Another test assembly holds the file.
                Thread.Sleep(50);
            }
        }
    }
}
