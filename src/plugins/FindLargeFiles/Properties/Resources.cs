using GitExtensions.Extensibility;

namespace GitExtensions.Plugins.FindLargeFiles.Properties;

internal static class Resources
{
    internal static ImageResource IconFindLargeFiles { get; } =
        ImageResource.FromManifestResource(typeof(Resources).Assembly, "GitExtensions.Plugins.FindLargeFiles.IconFindLargeFiles.png");
}
