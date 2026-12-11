using System.Reflection;

namespace GitExtensions.Extensibility;

/// <summary>
///  An image for the UI to show, such as a plugin's icon: the encoded bytes of a PNG or of
///  another bitmap format, which the UI decodes.
/// </summary>
public sealed class ImageResource
{
    private readonly Func<Stream> _open;

    /// <param name="open">Opens a new stream of the image's encoded bytes.</param>
    public ImageResource(Func<Stream> open)
    {
        ArgumentNullException.ThrowIfNull(open);
        _open = open;
    }

    /// <summary>
    ///  Refers to an image embedded in <paramref name="assembly"/> as the manifest resource <paramref name="name"/>.
    /// </summary>
    public static ImageResource FromManifestResource(Assembly assembly, string name)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        ArgumentException.ThrowIfNullOrEmpty(name);
        return new ImageResource(() => assembly.GetManifestResourceStream(name)
            ?? throw new FileNotFoundException($"{assembly.GetName().Name} has no resource named {name}.", name));
    }

    /// <summary>
    ///  Opens a new stream of the image's encoded bytes.
    /// </summary>
    public Stream Open() => _open();
}
