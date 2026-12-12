#!/usr/bin/env bash
# Installs or updates Git Extensions from the newest Linux build release.
#
# usage: install-latest.sh [owner/repository]
#
#   curl -fsSL https://raw.githubusercontent.com/teeks99-agent/gitextensions/linux-builds/eng/linux-packages/install-latest.sh | bash
#
# Downloads gitextensions-linux-amd64.deb from the repository's latest release,
# checks it against SHA256SUMS, and installs it with apt (which pulls in any
# missing libraries). Does nothing when that version is already installed.
set -euo pipefail

repository=${1:-${GITEXTENSIONS_BUILDS_REPOSITORY:-teeks99-agent/gitextensions}}
package=gitextensions-linux-amd64.deb
base=${GITEXTENSIONS_BUILDS_URL:-https://github.com/$repository/releases/latest/download}

if [[ "$(dpkg --print-architecture)" != amd64 ]]; then
    echo "error: builds are only published for amd64 (x86-64)" >&2
    exit 1
fi

work=$(mktemp -d)
trap 'rm -rf -- "$work"' EXIT
chmod 755 "$work"

echo "Downloading the latest build from $repository..."
curl -fsSL --retry 3 -o "$work/$package" "$base/$package"
curl -fsSL --retry 3 -o "$work/SHA256SUMS" "$base/SHA256SUMS"
(cd "$work" && grep " $package\$" SHA256SUMS | sha256sum --check --quiet -)
chmod 644 "$work/$package"

new_version=$(dpkg-deb --field "$work/$package" Version)
installed_version=$(dpkg-query --show --showformat='${Version}' gitextensions 2>/dev/null || true)
if [[ "$installed_version" == "$new_version" ]]; then
    echo "Git Extensions $new_version is already installed."
    exit 0
fi

sudo=
if [[ $EUID -ne 0 ]]; then
    sudo=sudo
fi
$sudo apt-get install -y "$work/$package"
echo "Installed Git Extensions $new_version${installed_version:+ (was $installed_version)}."
echo "Start it from the app menu or with: gitextensions"
