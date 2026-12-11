using Avalonia.Media;
using GitExtensions.Extensibility.Plugins;
using GitUI.Properties;

namespace GitUI.Compat;

internal static class PluginIconProvider
{
    internal static IImage? GetIcon(IGitPlugin plugin)
        => plugin is FailedPluginWrapper ? Images.Bug : ImageResourceLoader.Load(plugin.Icon);
}
