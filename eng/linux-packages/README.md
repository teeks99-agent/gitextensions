# Linux packages for the Avalonia port

This branch (`linux-builds`) is begota98's
[Avalonia port](https://github.com/begota98/gitextensions/tree/Avalonia_Port) of Git
Extensions plus the packaging in this folder. The
[Linux packages workflow](../../.github/workflows/linux-packages.yml) builds the newest
commit of his `Avalonia_Port` branch with this folder added, and turns it into
installable builds for Ubuntu 24.04 and 26.04.

## Install or update

Download the `.deb` and `SHA256SUMS` from the
[latest release](https://github.com/teeks99-agent/gitextensions/releases/latest), check the
download, and install it with apt, which also installs any libraries it needs:

```bash
cd "$(mktemp -d)"
wget https://github.com/teeks99-agent/gitextensions/releases/latest/download/gitextensions-linux-amd64.deb
wget https://github.com/teeks99-agent/gitextensions/releases/latest/download/SHA256SUMS
sha256sum --check --ignore-missing SHA256SUMS
sudo apt install ./gitextensions-linux-amd64.deb
```

Do the same to update: apt replaces the installed build with the newer one. Start the app
from the app menu or with `gitextensions`. Remove it with `sudo apt remove gitextensions`.

In KDE's Dolphin, right-click a folder, or empty space inside one, and choose
**Open Git Extensions here** to open the repository that folder belongs to. KDE can't
limit the entry to repositories, so it shows on every local folder; outside a
repository, Git Extensions opens its start page. The entry comes from
[dolphin-servicemenu.desktop](dolphin-servicemenu.desktop), installed in
`/usr/share/kio/servicemenus`.

In a checkout of this branch, [install-latest.sh](install-latest.sh) runs those steps for
you and does nothing when the newest build is already installed.

Each release also has `gitextensions-linux-x64.tar.gz`, a portable copy: extract it and
run `gitextensions/GitExtensions.Avalonia`.

## What a build does

1. Checks out the newest commit of begota98's `Avalonia_Port` and adds this folder from
   `linux-builds` (in the CI workspace only; nothing is pushed). Nothing else comes from
   this branch, so builds keep working when he rebases or rewrites his branch.
2. Builds a self-contained linux-x64 publish with the portable plugins
   ([build.sh](build.sh)) and runs begota98's startup and view-construction tests. A
   security advisory for a package fails the build, unless only test projects, which
   aren't shipped, use that package ([nuget-audit.targets](nuget-audit.targets)).
3. Packages a `.deb` ([make-deb.sh](make-deb.sh)) that installs to `/opt/gitextensions`
   with a `gitextensions` command, a desktop entry and icons, and a tarball
   ([make-tarball.sh](make-tarball.sh)). The .NET runtime is bundled, so no .NET install
   is needed.
4. Installs the `.deb` on clean `ubuntu:24.04` and `ubuntu:26.04` containers, checks that
   every library it loads is present ([check-libraries.sh](check-libraries.sh)), and opens
   a repository on X11 and Wayland ([smoke-test.sh](smoke-test.sh)). Screenshots are kept
   as run artifacts.
5. Publishes a GitHub release with the packages and `SHA256SUMS`, and deletes all but the
   newest 10 builds.

The workflow runs on every push to this branch, on demand (Actions, Linux packages, Run
workflow), and daily at 09:23 UTC. A daily run builds only when `Avalonia_Port` or this
branch has changed. GitHub only runs schedules from the repository's default branch, so
`linux-builds` must be the default branch for the daily build.

Package versions look like `0.0~git202612122300.122176b7`: the build time in UTC and the
`Avalonia_Port` commit. They always increase, so apt treats each build as an upgrade.

## If builds stop running

GitHub can turn off workflows on a fork. The fork's Actions tab then says that workflows
are not being run on this fork, and pushes start no builds. Re-enable them on that tab
(signed in as the fork's owner), then push to this branch or use Run workflow. GitHub
also pauses the daily schedule of a public repository after 60 days without activity;
the workflow's page in the Actions tab has a button to turn it back on.

## Build locally

With the .NET 10 SDK, PowerShell (`pwsh`) and the submodules checked out:

```bash
eng/linux-packages/build.sh /tmp/publish
eng/linux-packages/make-deb.sh /tmp/publish 0.0~local1 /tmp/gitextensions-linux-amd64.deb
sudo apt install /tmp/gitextensions-linux-amd64.deb
```

## Follow a different upstream branch

Change `UPSTREAM_REPOSITORY` and `UPSTREAM_BRANCH` at the top of the workflow.

## Bring this branch's copy of the code up to date

Builds don't use the code on this branch, only this folder, so it can fall behind
begota98's branch without harm. To refresh it, for example after he rewrites his branch,
make a merge commit that takes his code as it is and keeps the packaging:

```bash
git fetch https://github.com/begota98/gitextensions Avalonia_Port
git merge --no-ff --no-commit -s ours FETCH_HEAD
git read-tree --reset -u FETCH_HEAD
git checkout HEAD -- eng/linux-packages .github/workflows/linux-packages.yml
git commit -m "merge: follow begota98's Avalonia_Port"
git push origin linux-builds
```
