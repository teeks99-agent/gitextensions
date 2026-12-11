using System.Diagnostics;
using System.Runtime.CompilerServices;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using GitExtensions.Extensibility;

namespace GitUI;

/// <summary>
///  Decodes the images that plugins and the engine refer to, once for each reference.
/// </summary>
internal static class ImageResourceLoader
{
    private static readonly ConditionalWeakTable<ImageResource, IImage?> _images = new();

    internal static IImage? Load(ImageResource? resource)
        => resource is null ? null : _images.GetValue(resource, Decode);

    private static IImage? Decode(ImageResource resource)
    {
        try
        {
            using Stream stream = resource.Open();
            return new Bitmap(stream);
        }
        catch (Exception exception)
        {
            Trace.WriteLine($"Could not load an image: {exception}");
            return null;
        }
    }
}
