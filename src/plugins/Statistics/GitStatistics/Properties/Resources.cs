using GitExtensions.Extensibility;

namespace GitExtensions.Plugins.GitStatistics.Properties;

internal static class Resources
{
    internal static ImageResource IconGitStatistics { get; } =
        ImageResource.FromManifestResource(typeof(Resources).Assembly, "GitExtensions.Plugins.GitStatistics.IconGitStatistics.png");
}
