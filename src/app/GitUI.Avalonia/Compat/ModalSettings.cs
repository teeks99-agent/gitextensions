using GitCommands;
using GitExtensions.Extensibility;

namespace GitUI.Compat;

internal static class ModalSettings
{
    public static void RefreshAfterSave(DialogResult result)
    {
        if (result == DialogResult.OK)
        {
            // Command refresh can precede the file watcher notification for the committed snapshot.
            AppSettings.SettingsContainer.SettingsCache.Load();
        }
    }
}
