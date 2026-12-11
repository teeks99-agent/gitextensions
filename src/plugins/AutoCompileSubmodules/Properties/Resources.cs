using GitExtensions.Extensibility;

namespace GitExtensions.Plugins.AutoCompileSubmodules.Properties;

internal static class Resources
{
    internal static ImageResource IconAutoCompileSubmodules { get; } =
        ImageResource.FromManifestResource(typeof(Resources).Assembly, "GitExtensions.Plugins.AutoCompileSubmodules.IconAutoCompileSubmodules.png");
}
