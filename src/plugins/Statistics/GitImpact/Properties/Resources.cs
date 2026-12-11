using GitExtensions.Extensibility;

namespace GitExtensions.Plugins.GitImpact.Properties;

internal static class Resources
{
    internal static ImageResource IconGitImpact { get; } =
        ImageResource.FromManifestResource(typeof(Resources).Assembly, "GitExtensions.Plugins.GitImpact.IconGitImpact.png");
}
