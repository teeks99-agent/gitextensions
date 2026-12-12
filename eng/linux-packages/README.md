# Linux packages for the Avalonia port

This branch (`linux-builds`) is begota98's
[Avalonia port](https://github.com/begota98/gitextensions/tree/Avalonia_Port) of Git
Extensions plus the packaging in this folder. The
[Linux packages workflow](../../.github/workflows/linux-packages.yml) turns it into
installable builds for Ubuntu 24.04 and 26.04.

## Install or update

```bash
curl -fsSL https://raw.githubusercontent.com/teeks99-agent/gitextensions/linux-builds/eng/linux-packages/install-latest.sh | bash
```

The script downloads `gitextensions-linux-amd64.deb` from the latest release, checks its
SHA-256 sum and installs it with apt. Run it again to update; it does nothing when the
newest build is already installed. Start the app from the app menu or with
`gitextensions`. Remove it with `sudo apt remove gitextensions`.

Each release also has `gitextensions-linux-x64.tar.gz`, a portable copy: extract it and
run `gitextensions/GitExtensions.Avalonia`.

## What a build does

1. Merges the newest commit of begota98's `Avalonia_Port` into this branch (in the CI
   workspace only; nothing is pushed). A merge conflict fails the run.
2. Builds a self-contained linux-x64 publish with the portable plugins
   ([build.sh](build.sh)) and runs begota98's startup and view-construction tests.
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

The workflow runs on every push to this branch and on demand (Actions, Linux packages, Run
workflow; GitHub shows that button once the workflow is on the default branch). A run
skips the build when a release already exists for the same `Avalonia_Port` and branch
commits.

There is no daily schedule. GitHub disables scheduled workflows in forks, and while this
workflow had a `schedule` trigger, pushes did not start it either. A daily build would need
`linux-builds` as the default branch (GitHub runs schedules only there) and a scheduled
workflow enabled by hand in the Actions tab.

Package versions look like `0.0~git202612122300.122176b7`: the build time in UTC and the
`Avalonia_Port` commit. They always increase, so apt treats each build as an upgrade.

## Build locally

With the .NET 10 SDK, PowerShell (`pwsh`) and the submodules checked out:

```bash
eng/linux-packages/build.sh /tmp/publish
eng/linux-packages/make-deb.sh /tmp/publish 0.0~local1 /tmp/gitextensions-linux-amd64.deb
sudo apt install /tmp/gitextensions-linux-amd64.deb
```

## Follow a different upstream branch

Change `UPSTREAM_REPOSITORY` and `UPSTREAM_BRANCH` at the top of the workflow. To bring the
branch itself up to date, merge the upstream branch into `linux-builds` and push.
