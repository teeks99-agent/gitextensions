namespace GitExtensions.Extensibility;

/// <summary>
///  Lets the user pick a folder. The application implements it, and sets it as
///  <see cref="DesktopServices.FolderPicker"/> at startup.
/// </summary>
public interface IFolderPicker
{
    /// <summary>
    ///  Asks the user to pick a folder and waits until the user closes the dialog.
    /// </summary>
    /// <param name="owner">The window or control that the dialog belongs to, or <see langword="null"/> for the active window.</param>
    /// <param name="selectedPath">The folder that the dialog starts in, if any.</param>
    /// <returns>The folder that the user picked, or <see langword="null"/> if the user cancelled.</returns>
    string? PickFolder(IDialogOwner? owner, string? selectedPath);
}
