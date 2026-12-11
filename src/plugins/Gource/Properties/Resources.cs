using GitExtensions.Extensibility;

namespace GitExtensions.Plugins.Gource.Properties;

internal static class Resources
{
    internal static ImageResource IconGource { get; } =
        ImageResource.FromManifestResource(typeof(Resources).Assembly, "GitExtensions.Plugins.Gource.IconGource.png");
}
