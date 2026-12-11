using GitExtensions.Extensibility;

namespace GitUI.CommandsDialogs.BrowseDialog;

public interface IUpdateCheckService
{
    void SearchForUpdatesAndShow(IDialogOwner ownerWindow, Version currentVersion, bool alwaysShow);
}
