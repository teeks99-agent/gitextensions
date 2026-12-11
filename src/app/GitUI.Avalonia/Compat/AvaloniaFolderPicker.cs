using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using GitExtensions.Extensibility;

namespace GitUI.Compat;

/// <summary>
///  Implements <see cref="IFolderPicker"/> over the Avalonia storage provider
///  (which uses the XDG desktop portal on Linux).
/// </summary>
public sealed class AvaloniaFolderPicker(IClassicDesktopStyleApplicationLifetime desktop) : IFolderPicker
{
    public string? PickFolder(IDialogOwner? owner, string? selectedPath)
    {
        return DispatcherPump.Wait(() =>
        {
            Window? ownerWindow = ModalDialog.ResolveOwner(owner, desktop) ?? desktop.MainWindow;
            return ownerWindow is null
                ? Task.FromResult<string?>(null)
                : NativePicker.PickPathAsync(ownerWindow, new FolderPickerOpenOptions(), selectedPath);
        });
    }
}
