using System.Collections.Concurrent;
using Avalonia.Media;
using GitUI.Compat;

namespace GitExtensionsTests;

/// <summary>
///  A source of file icons that keeps the names it is asked about and lets the test answer.
/// </summary>
internal sealed class TestIconSource(Func<string, IImage?> getIcon) : IAssociatedFileIconSource
{
    private readonly ConcurrentQueue<string> _requests = new();

    /// <summary>
    ///  Gets the names of the files that the source was asked about, in order.
    /// </summary>
    public IReadOnlyList<string> Requests => [.. _requests];

    public IImage? Get(string fileName)
    {
        _requests.Enqueue(fileName);
        return getIcon(fileName);
    }
}
