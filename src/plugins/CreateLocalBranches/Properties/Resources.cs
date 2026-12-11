using GitExtensions.Extensibility;

namespace GitExtensions.Plugins.CreateLocalBranches.Properties;

internal static class Resources
{
    internal static ImageResource IconCreateLocalBranches { get; } =
        ImageResource.FromManifestResource(typeof(Resources).Assembly, "GitExtensions.Plugins.CreateLocalBranches.IconCreateLocalBranches.png");
}
