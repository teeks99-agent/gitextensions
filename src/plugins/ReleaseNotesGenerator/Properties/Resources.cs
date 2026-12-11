using GitExtensions.Extensibility;

namespace GitExtensions.Plugins.ReleaseNotesGenerator.Properties;

internal static class Resources
{
    internal static ImageResource IconReleaseNotesGenerator { get; } =
        ImageResource.FromManifestResource(typeof(Resources).Assembly, "GitExtensions.Plugins.ReleaseNotesGenerator.IconReleaseNotesGenerator.png");
}
