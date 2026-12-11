namespace GitExtensions.Extensibility;

/// <summary>
///  Shows the message boxes of <see cref="MessageBoxes"/>. The application implements it, and
///  sets it as <see cref="DesktopServices.MessageBoxHost"/> at startup.
/// </summary>
public interface IMessageBoxHost
{
    /// <summary>
    ///  Shows a message box and waits until the user closes it.
    /// </summary>
    /// <param name="owner">The window or control that the message box belongs to, or <see langword="null"/> for the active window.</param>
    /// <returns>The button that the user chose.</returns>
    DialogResult Show(IDialogOwner? owner, string? text, string? caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton);
}
