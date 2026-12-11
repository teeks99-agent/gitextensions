using System.Collections.Concurrent;
using Avalonia.Media;
using GitExtensions.Platform;

namespace GitUI.Compat;

/// <summary>
///  The icons that the desktop shows for types of files.
/// </summary>
internal static class AssociatedFileIcons
{
    private static readonly ConcurrentDictionary<string, IImage?> _iconsByExtension = new(StringComparer.OrdinalIgnoreCase);
    private static IAssociatedFileIconSource _source = NullAssociatedFileIconSource.Instance;

    /// <summary>
    ///  Gets or sets where the icons come from. The app sets the desktop's icons at startup;
    ///  until then, as in tests, there are none. Setting a source forgets the last one's icons.
    /// </summary>
    internal static IAssociatedFileIconSource Source
    {
        get => _source;
        set
        {
            _source = value;
            _iconsByExtension.Clear();
        }
    }

    /// <summary>
    ///  Creates the source of this desktop's icons.
    /// </summary>
    internal static IAssociatedFileIconSource CreateDesktopSource()
        => AppPlatform.IsWindows
            ? new WindowsAssociatedFileIconSource()
            : AppPlatform.IsMacOS
                ? new MacAssociatedFileIconSource()
                : AppPlatform.IsLinux
                    ? new FreedesktopAssociatedFileIconSource()
                    : NullAssociatedFileIconSource.Instance;

    /// <summary>
    ///  Gets the icon for the type of the file <paramref name="fileName"/>, or <see langword="null"/> for none.
    /// </summary>
    internal static IImage? Get(string fileName)
    {
        try
        {
            return _source.Get(fileName);
        }
        catch
        {
            // The desktop's icons are a nicety: a file without one shows the default.
            return null;
        }
    }

    /// <summary>
    ///  Gets the icon for the extension of the file <paramref name="fileName"/>, looking each extension up once.
    ///  A file without an extension has no icon.
    /// </summary>
    internal static IImage? GetByExtension(string fileName)
    {
        string extension = Path.GetExtension(fileName);
        return string.IsNullOrWhiteSpace(extension)
            ? null
            : _iconsByExtension.GetOrAdd(extension, _ => Get(fileName));
    }
}

internal interface IAssociatedFileIconSource
{
    /// <summary>
    ///  Gets the icon for the type of the file <paramref name="fileName"/>, from its name alone:
    ///  the file need not exist.
    /// </summary>
    IImage? Get(string fileName);
}

internal sealed class NullAssociatedFileIconSource : IAssociatedFileIconSource
{
    public static readonly NullAssociatedFileIconSource Instance = new();

    private NullAssociatedFileIconSource()
    {
    }

    public IImage? Get(string fileName) => null;
}
