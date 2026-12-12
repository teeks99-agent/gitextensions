#!/usr/bin/env bash
# Packages a self-contained Linux publish (see build.sh) as a portable tarball.
#
# usage: eng/linux-packages/make-tarball.sh <publish-directory> <version> <output.tar.gz>
#
# Extract anywhere and run ./gitextensions/GitExtensions.Avalonia. Needs the same
# system libraries as the .deb (see make-deb.sh), which Ubuntu desktops already have.
set -euo pipefail

publish_directory=${1:-}
version=${2:-}
output=${3:-}
if [[ -z "$publish_directory" || -z "$version" || -z "$output" ]]; then
    echo "usage: make-tarball.sh <publish-directory> <version> <output.tar.gz>" >&2
    exit 2
fi
if [[ ! -x "$publish_directory/GitExtensions.Avalonia" ]]; then
    echo "error: $publish_directory does not contain the GitExtensions.Avalonia executable" >&2
    exit 1
fi

work=$(mktemp -d)
trap 'rm -rf -- "$work"' EXIT

top="$work/gitextensions"
mkdir -p "$top"
cp -a "$publish_directory/." "$top/"
cat > "$top/README-LINUX.txt" <<README
Git Extensions (Avalonia port), unofficial Linux build $version
Source: https://github.com/begota98/gitextensions (branch Avalonia_Port)

Run:   ./GitExtensions.Avalonia            (or: ./GitExtensions.Avalonia browse /path/to/repo)
Needs: git, plus the desktop libraries every Ubuntu desktop already has.
On Ubuntu, the .deb from the same release installs a menu entry and the
'gitextensions' command, and pulls in any missing libraries.
${BUILD_INFO:-}
README
chmod -R u+rwX,go+rX,go-w "$top"

mkdir -p "$(dirname "$output")"
tar -C "$work" --owner=0 --group=0 --numeric-owner -czf "$output" gitextensions
echo "Wrote $output ($(du -h "$output" | cut -f1))"
