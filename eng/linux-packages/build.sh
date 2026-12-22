#!/usr/bin/env bash
# Builds a self-contained Linux publish of the Avalonia app with its portable plugins.
#
# usage: eng/linux-packages/build.sh <publish-directory> [runtime-identifier]
#
# Mirrors the publish steps of begota98's maintainer build
# (.github/workflows/avalonia-maintainer-release.yml), so upstream changes to the
# app or its plugin list are picked up without edits here.
set -euo pipefail

publish_directory=${1:-}
rid=${2:-linux-x64}
if [[ -z "$publish_directory" ]]; then
    echo "usage: build.sh <publish-directory> [runtime-identifier]" >&2
    exit 2
fi

repo_root=$(git -C "$(dirname "${BASH_SOURCE[0]}")" rev-parse --show-toplevel)
cd "$repo_root"

case "$publish_directory" in
    /*) ;;
    *) publish_directory="$PWD/$publish_directory" ;;
esac

for tool in dotnet pwsh; do
    if ! command -v "$tool" >/dev/null 2>&1; then
        echo "error: required command '$tool' is not installed" >&2
        exit 1
    fi
done

if [[ ! -f externals/Git.hub/Git.hub.sln && ! -d externals/Git.hub/Git.hub ]]; then
    echo "error: submodules are missing; run: git submodule update --init --recursive" >&2
    exit 1
fi

dotnet --version

# Security advisories for packages that only test projects use don't stop the build
# (see nuget-audit.targets). The publish below restores only shipped projects.
audit_targets="$repo_root/eng/linux-packages/nuget-audit.targets"
audit=(-p:CustomAfterMicrosoftCommonTargets="$audit_targets"
    -p:CustomAfterMicrosoftCommonCrossTargetingTargets="$audit_targets")
dotnet restore GitExtensions.Avalonia.slnx --force-evaluate "${audit[@]}"
dotnet restore GitExtensions.Avalonia.slnx -p:Configuration=Release --force-evaluate "${audit[@]}"
dotnet build GitExtensions.Avalonia.slnx -c Release -m:1 --no-restore "${audit[@]}"

rm -rf -- "$publish_directory"
dotnet publish src/app/GitExtensions.Avalonia/GitExtensions.Avalonia.csproj \
    -c Release -p:BuildAvalonia=true -r "$rid" --self-contained true -m:1 \
    --output "$publish_directory"
pwsh -NoProfile -NonInteractive -File eng/avalonia/Stage-MaintainerPublish.ps1 \
    -PublishDirectory "$publish_directory"

if [[ ! -x "$publish_directory/GitExtensions.Avalonia" ]]; then
    echo "error: publish output has no GitExtensions.Avalonia executable" >&2
    exit 1
fi
echo "Published $(du -sh "$publish_directory" | cut -f1) to $publish_directory"
