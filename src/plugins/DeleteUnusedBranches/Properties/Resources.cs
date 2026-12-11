using GitExtensions.Extensibility;

namespace GitExtensions.Plugins.DeleteUnusedBranches.Properties;

internal static class Resources
{
    internal static ImageResource IconDeleteUnusedBranches { get; } =
        ImageResource.FromManifestResource(typeof(Resources).Assembly, "GitExtensions.Plugins.DeleteUnusedBranches.IconDeleteUnusedBranches.png");
}
