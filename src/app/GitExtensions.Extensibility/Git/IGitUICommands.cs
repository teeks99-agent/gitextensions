using System.Security.Cryptography;
using GitExtensions.Extensibility.Plugins;
using GitExtensions.Extensibility.Settings;
using GitUIPluginInterfaces;

namespace GitExtensions.Extensibility.Git;

public interface IGitUICommands : IServiceProvider
{
    event EventHandler<GitUIEventArgs>? PostBrowseInitialize;
    event EventHandler<GitUIPostActionEventArgs>? PostCheckoutBranch;
    event EventHandler<GitUIPostActionEventArgs>? PostCheckoutRevision;
    event EventHandler<GitUIPostActionEventArgs>? PostCommit;
    event EventHandler<GitUIPostActionEventArgs>? PostEditGitIgnore;
    event EventHandler<GitUIEventArgs>? PostRegisterPlugin;
    event EventHandler<GitUIEventArgs>? PostRepositoryChanged;
    event EventHandler<GitUIPostActionEventArgs>? PostSettings;
    event EventHandler<GitUIPostActionEventArgs>? PostUpdateSubmodules;
    event EventHandler<GitUIEventArgs>? PreCheckoutBranch;
    event EventHandler<GitUIEventArgs>? PreCheckoutRevision;
    event EventHandler<GitUIEventArgs>? PreCommit;

    IBrowseRepo? BrowseRepo { get; set; }

    IGitModule Module { get; }

    /// <summary>
    /// RepoChangedNotifier.Notify() should be called after each action that changes repo state
    /// </summary>
    ILockableNotifier RepoChangedNotifier { get; }

    void AddCommitTemplate(string key, Func<string> addingText, ImageResource? icon, bool isRegex = false);
    void AddUpstreamRemote(IDialogOwner? owner, IRepositoryHostPlugin gitHoster);
    IGitRemoteCommand CreateRemoteCommand();
    bool DoActionOnRepo(Func<bool> action);
    void OpenWithDifftool(IDialogOwner? owner, IReadOnlyList<GitRevision?> revisions, string fileName, string? oldFileName, RevisionDiffKind diffKind, bool isTracked, string? customTool = null);
    void RaisePostBrowseInitialize(IDialogOwner? owner);
    void RaisePostRegisterPlugin(IDialogOwner? owner);
    void RemoveCommitTemplate(string key);
    bool RunCommand(IReadOnlyList<string> args);
    bool StartAddFilesDialog(IDialogOwner? owner, string? addFiles = null);
    bool StartAddToGitIgnoreDialog(IDialogOwner? owner, bool localExclude, params string[] filePattern);
    bool StartAmendCommitDialog(IDialogOwner? owner, GitRevision revision);
    bool StartApplyPatchDialog(IDialogOwner? owner, string? patchFile = null);
    bool StartArchiveDialog(IDialogOwner? owner = null, GitRevision? revision = null, GitRevision? revision2 = null, string? path = null);
    void StartBatchFileProcessDialog(string batchFile);
    bool StartBrowseDialog(IDialogOwner? owner, BrowseArguments? args = null);
    bool StartCheckoutBranch(IDialogOwner? owner, IReadOnlyList<ObjectId>? containObjectIds);
    bool StartCheckoutBranch(IDialogOwner? owner, string branch = "", bool remote = false, IReadOnlyList<ObjectId>? containObjectIds = null);
    bool StartCheckoutRemoteBranch(IDialogOwner? owner, string branch);
    bool StartCheckoutRevisionDialog(IDialogOwner? owner, string? revision = null);
    bool StartCherryPickDialog(IDialogOwner? owner = null, GitRevision? revision = null);
    bool StartCherryPickDialog(IDialogOwner? owner, IEnumerable<GitRevision> revisions);
    bool StartCleanupRepositoryDialog(IDialogOwner? owner = null, string? path = null);
    bool StartCloneDialog(IDialogOwner? owner, string url, EventHandler<GitModuleEventArgs> gitModuleChanged);
    bool StartCloneDialog(IDialogOwner? owner, string? url = null, bool openedFromProtocolHandler = false, EventHandler<GitModuleEventArgs>? gitModuleChanged = null);
    void StartCloneForkFromHoster(IDialogOwner? owner, IRepositoryHostPlugin gitHoster, EventHandler<GitModuleEventArgs>? gitModuleChanged);
    bool StartCommandLineProcessDialog(IDialogOwner? owner, IGitCommand command);
    bool StartCommandLineProcessDialog(IDialogOwner? owner, string? command, ArgumentString arguments);
    bool StartCommitDialog(IDialogOwner? owner, string? commitMessage = null, bool showOnlyWhenChanges = false);
    bool StartCompareRevisionsDialog(IDialogOwner? owner = null);
    bool StartCreateBranchDialog(IDialogOwner? owner = null, ObjectId objectId = default, string? newBranchNamePrefix = null);
    bool StartCreateBranchDialog(IDialogOwner? owner, string? branch);
    void StartCreatePullRequest(IDialogOwner? owner);
    void StartCreatePullRequest(IDialogOwner? owner, IRepositoryHostPlugin gitHoster, string? chooseRemote = null, string? chooseBranch = null);
    bool StartCreateTagDialog(IDialogOwner? owner = null, GitRevision? revision = null);
    bool StartDeleteBranchDialog(IDialogOwner? owner, IEnumerable<string> branches);
    bool StartDeleteBranchDialog(IDialogOwner? owner, string branch);
    bool StartDeleteRemoteBranchDialog(IDialogOwner? owner, string remoteBranch);
    bool StartDeleteTagDialog(IDialogOwner? owner, string? tag);
    bool StartEditGitAttributesDialog(IDialogOwner? owner = null);
    bool StartEditGitIgnoreDialog(IDialogOwner? owner, bool localExcludes);
    bool StartFileEditorDialog(string? filename, bool showWarning = false, int? lineNumber = null);
    void StartFileHistoryDialog(IDialogOwner? owner, string fileName, GitRevision? revision = null, bool filterByRevision = false, bool showBlame = false);
    bool StartFixupCommitDialog(IDialogOwner? owner, GitRevision revision);
    bool StartFormCommitDiff(ObjectId objectId);
    bool StartFormatPatchDialog(IDialogOwner? owner = null);
    bool StartGeneralSettingsDialog(IDialogOwner? owner);
    bool StartGitCommandProcessDialog(IDialogOwner? owner, ArgumentString arguments);
    bool StartInitializeDialog(IDialogOwner? owner = null, string? dir = null, EventHandler<GitModuleEventArgs>? gitModuleChanged = null);
    bool StartInteractiveRebase(IDialogOwner? owner, string onto);
    bool StartMailMapDialog(IDialogOwner? owner = null);
    bool StartMergeBranchDialog(IDialogOwner? owner, string? branch);
    bool StartPluginSettingsDialog(IDialogOwner? owner);
    bool StartPullDialog(IDialogOwner? owner = null, string? remoteBranch = null, string? remote = null, GitPullAction pullAction = GitPullAction.None);
    bool StartPullDialogAndPullImmediately(IDialogOwner? owner = null, string? remoteBranch = null, string? remote = null, GitPullAction pullAction = GitPullAction.None);
    bool StartPullDialogAndPullImmediately(out bool pullCompleted, IDialogOwner? owner = null, string? remoteBranch = null, string? remote = null, GitPullAction pullAction = GitPullAction.None);
    void StartPullRequestsDialog(IDialogOwner? owner, IRepositoryHostPlugin gitHoster);
    bool StartPushDialog(IDialogOwner? owner, bool pushOnShow);
    bool StartPushDialog(IDialogOwner? owner, bool pushOnShow, bool forceWithLease, out bool pushCompleted, string? branchName = null);
    bool StartRebase(IDialogOwner? owner, string onto);
    bool StartRebaseDialog(IDialogOwner? owner, string? from, string? to, string? onto, bool interactive = false, bool startRebaseImmediately = true);
    bool StartRebaseDialog(IDialogOwner? owner, string? onto);
    bool StartRebaseDialogWithAdvOptions(IDialogOwner? owner, string onto, string from = "");

    /// <summary>
    /// Opens the FormRemotes.
    /// </summary>
    /// <param name="preselectRemote">Makes the FormRemotes initially select the given remote.</param>
    /// <param name="preselectLocal">Makes the FormRemotes initially show the tab "Default push behavior" and select the given local.</param>
    bool StartRemotesDialog(IDialogOwner? owner, string? preselectRemote = null, string? preselectLocal = null);
    bool StartRenameDialog(IDialogOwner? owner, string branch);
    bool StartRepoSettingsDialog(IDialogOwner? owner);
    bool StartResetChangesDialog(IDialogOwner? owner, IReadOnlyCollection<GitItemStatus> workTreeFiles, bool onlyWorkTree);
    bool StartResetCurrentBranchDialog(IDialogOwner? owner, string branch);
    bool StartResolveConflictsDialog(IDialogOwner? owner = null, bool offerCommit = true);
    bool StartRevertCommitDialog(IDialogOwner? owner, GitRevision revision);
    bool StartSettingsDialog(IGitPlugin gitPlugin);
    bool StartSettingsDialog(IDialogOwner? owner, SettingsPageReference? initialPage = null);
    bool StartSettingsDialog(Type pageType);
    bool StartSparseWorkingCopyDialog(IDialogOwner? owner);
    bool StartSquashCommitDialog(IDialogOwner? owner, GitRevision revision);
    bool StartStashDialog(IDialogOwner? owner = null, bool manageStashes = true, string? initialStash = null);
    bool StartSubmodulesDialog(IDialogOwner? owner);
    bool StartSyncSubmodulesDialog(IDialogOwner? owner);
    bool StartTheContinueRebaseDialog(IDialogOwner? owner);
    bool StartUpdateSubmoduleDialog(IDialogOwner? owner, string submoduleLocalPath, string submoduleParentPath);
    bool StartUpdateSubmodulesDialog(IDialogOwner? owner, string submoduleLocalPath = "");
    bool StartVerifyDatabaseDialog(IDialogOwner? owner = null);
    bool StartViewPatchDialog(IDialogOwner? owner, string? patchFile = null);
    bool StartViewPatchDialog(string patchFile);
    bool StashApply(IDialogOwner? owner, string stashName);
    bool StashDrop(IDialogOwner? owner, string stashName);
    bool StashPop(IDialogOwner? owner, string stashName = "");
    bool StashSave(IDialogOwner? owner, bool includeUntrackedFiles, bool keepIndex = false, string message = "", IReadOnlyList<string>? selectedFiles = null);
    bool StashStaged(IDialogOwner? owner);
    void UpdateSubmodules(IDialogOwner? owner);
    IGitUICommands WithGitModule(IGitModule module);
    IGitUICommands WithWorkingDirectory(string? workingDirectory);

    /// <summary>
    ///  Shows the create worktree dialog and optionally switches to the new worktree.
    /// </summary>
    /// <param name="owner">Owner window for dialogs.</param>
    /// <param name="mainWorktreePath">Path of the main worktree (used as the base directory).</param>
    /// <returns><see langword="true"/> if a worktree was created.</returns>
    bool WorktreeCreate(IDialogOwner? owner, string mainWorktreePath);

    /// <summary>
    ///  Confirms with the user and removes a worktree by <c>git worktree remove</c>, or by deleting its directory
    ///  and running <c>git worktree prune</c> if git refuses.
    /// </summary>
    /// <param name="owner">Owner window for dialogs.</param>
    /// <param name="worktreePath">Absolute path of the worktree to delete.</param>
    /// <returns><see langword="true"/> if the user confirmed and the directory was successfully removed.</returns>
    bool WorktreeDelete(IDialogOwner? owner, string worktreePath);

    /// <summary>
    ///  Optionally confirms with the user, then switches the current browse window to the specified worktree.
    /// </summary>
    /// <param name="owner">Owner window for the confirmation dialog. Must be or have <see cref="IBrowseRepo"/> as the owning <c>FormBrowse</c>.</param>
    /// <param name="worktreePath">Absolute path of the worktree to switch to.</param>
    /// <returns><see langword="true"/> if the switch was performed.</returns>
    bool WorktreeSwitch(IDialogOwner? owner, string worktreePath);
}
