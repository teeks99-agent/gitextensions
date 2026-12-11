namespace GitExtensions.Extensibility;

/// <summary>
///  Shows message boxes for plugins and other projects that cannot reference GitUI. The
///  application shows them through <see cref="DesktopServices.MessageBoxHost"/>.
///  Projects within GitUI should prefer the <c>GitUI.MessageBoxes</c> class
///  which provides additional domain-specific methods with translatable strings.
/// </summary>
public static class MessageBoxes
{
    /// <summary>
    ///  Shows a message box with the specified parameters.
    /// </summary>
    /// <returns>The <see cref="DialogResult"/> selected by the user.</returns>
    public static DialogResult Show(IDialogOwner? owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        => DesktopServices.MessageBoxHost.Show(owner, text, caption, buttons, icon, defaultButton);

    /// <summary>
    ///  Shows a message box without specifying an icon.
    /// </summary>
    /// <returns>The <see cref="DialogResult"/> selected by the user.</returns>
    public static DialogResult Show(IDialogOwner? owner, string text, string caption, MessageBoxButtons buttons)
        => Show(owner, text, caption, buttons, MessageBoxIcon.None);

    /// <summary>
    ///  Shows a message box without an explicit owner window.
    /// </summary>
    /// <returns>The <see cref="DialogResult"/> selected by the user.</returns>
    public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        => Show(owner: null, text, caption, buttons, icon, defaultButton);

    /// <summary>
    ///  Shows a message box without an explicit owner window.
    /// </summary>
    /// <returns>The <see cref="DialogResult"/> selected by the user.</returns>
    public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        => Show(owner: null, text, caption, buttons, icon);

    /// <summary>
    ///  Shows a message box without an explicit owner window or icon.
    /// </summary>
    /// <returns>The <see cref="DialogResult"/> selected by the user.</returns>
    public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
        => Show(owner: null, text, caption, buttons, MessageBoxIcon.None);

    /// <summary>
    ///  Shows an error message box.
    /// </summary>
    public static void ShowError(IDialogOwner? owner, string text, string? caption = null)
        => Show(owner, text, caption ?? "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

    /// <summary>
    ///  Shows a Yes/No confirmation dialog.
    /// </summary>
    /// <returns><see langword="true"/> if the user selected Yes.</returns>
    public static bool Confirm(IDialogOwner? owner, string text, string caption, MessageBoxIcon icon = MessageBoxIcon.Question, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        => Show(owner, text, caption, MessageBoxButtons.YesNo, icon, defaultButton) == DialogResult.Yes;
}
