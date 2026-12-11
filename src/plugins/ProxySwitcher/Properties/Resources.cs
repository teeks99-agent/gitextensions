using GitExtensions.Extensibility;

namespace GitExtensions.Plugins.ProxySwitcher.Properties;

internal static class Resources
{
    internal static ImageResource IconProxySwitcher { get; } =
        ImageResource.FromManifestResource(typeof(Resources).Assembly, "GitExtensions.Plugins.ProxySwitcher.IconProxySwitcher.png");
}
