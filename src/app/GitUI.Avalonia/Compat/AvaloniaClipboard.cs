using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input.Platform;
using GitExtensions.Extensibility;

namespace GitUI.Compat;

/// <summary>
///  Implements <see cref="ITextClipboard"/> over the main window's Avalonia clipboard.
/// </summary>
public sealed class AvaloniaClipboard(IClassicDesktopStyleApplicationLifetime desktop) : ITextClipboard
{
    private IClipboard? PlatformClipboard => desktop.MainWindow?.Clipboard;

    public void SetText(string text)
        => DispatcherPump.Wait(async () =>
        {
            if (PlatformClipboard is { } clipboard)
            {
                await clipboard.SetTextAsync(text);
            }

            return true;
        });

    public string GetText()
        => DispatcherPump.Wait(async () =>
        {
            if (PlatformClipboard is { } clipboard)
            {
                return await clipboard.TryGetTextAsync() ?? string.Empty;
            }

            return string.Empty;
        });

    public bool ContainsText()
        => GetText().Length > 0;
}
