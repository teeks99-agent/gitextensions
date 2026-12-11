namespace GitExtensions.Extensibility.Git;

public interface IGitRemoteCommand
{
    /// <summary>
    ///  Gets or sets the window or control that the command's progress dialog belongs to.
    /// </summary>
    IDialogOwner? Owner { get; set; }
    string? Remote { get; set; }
    string? Title { get; set; }
    string? CommandText { get; set; }
    bool ErrorOccurred { get; }
    string? CommandOutput { get; }

    event EventHandler<GitRemoteCommandCompletedEventArgs> Completed;

    void Execute();
}
