using Avalonia.Platform;
using GitExtensions.Extensibility;

namespace GitExtensionsTests;

/// <summary>
///  Images for test plugins to name as their icons.
/// </summary>
internal static class TestImageResources
{
    public static ImageResource Plugin { get; } =
        new(() => AssetLoader.Open(new Uri("avares://GitUI.Avalonia/Resources/Icons/plugin.png")));
}
