using Avalonia.Media;
using Avalonia.Media.Imaging;
using GitExtensions.Platform.Desktop;

namespace GitUI.Compat;

internal sealed class MacAssociatedFileIconSource : IAssociatedFileIconSource
{
    public IImage? Get(string fileName)
    {
        if (MacFileIcon.Get(fileName) is not { } encoded)
        {
            return null;
        }

        try
        {
            using MemoryStream stream = new(encoded, writable: false);
            return new Bitmap(stream);
        }
        catch (Exception exception) when (exception is IOException or ArgumentException)
        {
            return null;
        }
    }
}
