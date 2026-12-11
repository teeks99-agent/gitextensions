namespace GitExtensions.Extensibility;

/// <summary>
///  A window, or a control in one, that a dialog can belong to. A dialog opens over the window
///  of its owner and keeps the user from using that window until it closes.
/// </summary>
/// <remarks>
///  The application's windows and controls implement this interface. Code without a user
///  interface of its own, such as the git engine and plugins, passes on the owner that it was
///  given, or <see langword="null"/> for the active window.
/// </remarks>
public interface IDialogOwner
{
}
