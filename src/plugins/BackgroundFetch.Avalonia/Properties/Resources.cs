using GitExtensions.Extensibility;

namespace GitExtensions.Plugins.BackgroundFetch.Properties;

internal static class Resources
{
    internal static ImageResource IconBackgroundFetch { get; } =
        ImageResource.FromManifestResource(typeof(Resources).Assembly, "GitExtensions.Plugins.BackgroundFetch.IconBackgroundFetch.png");
}
