using GitExtensions.Extensibility;

namespace GitExtensions.Plugins.GitHub3.Properties;

internal static class Resources
{
    internal static ImageResource IconGitHub { get; } =
        ImageResource.FromManifestResource(typeof(Resources).Assembly, "GitExtensions.Plugins.GitHub3.IconGitHub.png");
}
