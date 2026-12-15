#!/usr/bin/env bash
# Packages a self-contained Linux publish (see build.sh) as a Debian/Ubuntu .deb.
#
# usage: eng/linux-packages/make-deb.sh <publish-directory> <version> <output.deb>
#
# The package installs the app in /opt/gitextensions, a `gitextensions` command,
# a desktop entry, icons and an "Open Git Extensions here" entry for the right-click
# menu of KDE's Dolphin. Dependencies cover Ubuntu 24.04 and 26.04 (and their
# Debian counterparts) through alternatives where package names differ.
# Optional environment: DEB_ARCH (default amd64), DEB_MAINTAINER, BUILD_INFO (text
# written to /usr/share/doc/gitextensions/BUILD-INFO).
set -euo pipefail

publish_directory=${1:-}
version=${2:-}
output=${3:-}
if [[ -z "$publish_directory" || -z "$version" || -z "$output" ]]; then
    echo "usage: make-deb.sh <publish-directory> <version> <output.deb>" >&2
    exit 2
fi
if [[ ! -x "$publish_directory/GitExtensions.Avalonia" ]]; then
    echo "error: $publish_directory does not contain the GitExtensions.Avalonia executable" >&2
    exit 1
fi

arch=${DEB_ARCH:-amd64}
maintainer=${DEB_MAINTAINER:-Git Extensions Linux builds <noreply@users.noreply.github.com>}
here=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)
repo_root=$(git -C "$here" rev-parse --show-toplevel)
app_id=com.github.gitextensions.GitExtensions.Avalonia

work=$(mktemp -d)
trap 'rm -rf -- "$work"' EXIT
root="$work/root"

install -d "$root/opt/gitextensions" "$root/usr/bin" "$root/DEBIAN"
cp -a "$publish_directory/." "$root/opt/gitextensions/"
install -m 0755 "$here/gitextensions" "$root/usr/bin/gitextensions"
install -D -m 0644 "$here/$app_id.desktop" "$root/usr/share/applications/$app_id.desktop"
# Dolphin service menu. KDE trusts it without the executable bit because it is
# owned by root (see KDesktopFile::isAuthorizedDesktopFile).
install -D -m 0644 "$here/dolphin-servicemenu.desktop" "$root/usr/share/kio/servicemenus/gitextensions.desktop"
sed -e 's/\r$//' \
    -e 's#<binary>GitExtensions.Avalonia</binary>#<binary>gitextensions</binary>#' \
    "$repo_root/eng/avalonia/flatpak/$app_id.metainfo.xml" > "$work/metainfo.xml"
install -D -m 0644 "$work/metainfo.xml" "$root/usr/share/metainfo/$app_id.metainfo.xml"

logo_directory="$repo_root/setup/assets/Logo"
for size in 16 24 32 48 64 128 256 512; do
    if [[ -f "$logo_directory/git-extensions-logo-${size}px.png" ]]; then
        install -D -m 0644 "$logo_directory/git-extensions-logo-${size}px.png" \
            "$root/usr/share/icons/hicolor/${size}x${size}/apps/$app_id.png"
    fi
done
if [[ -f "$logo_directory/git-extensions-logo.svg" ]]; then
    install -D -m 0644 "$logo_directory/git-extensions-logo.svg" \
        "$root/usr/share/icons/hicolor/scalable/apps/$app_id.svg"
fi

doc_directory="$root/usr/share/doc/gitextensions"
install -d "$doc_directory"
{
    echo "Git Extensions (Avalonia port), unofficial Linux build."
    echo "Source: https://github.com/begota98/gitextensions (branch Avalonia_Port)"
    echo "License: GPL-3.0-only"
    echo
    sed 's/\r$//' "$repo_root/LICENSE.md"
} > "$doc_directory/copyright"
if [[ -n "${BUILD_INFO:-}" ]]; then
    printf '%s\n' "$BUILD_INFO" > "$doc_directory/BUILD-INFO"
fi

# Owner rwX, everyone else r-X; dpkg-deb sets root ownership.
chmod -R u+rwX,go+rX,go-w "$root"

installed_size=$(du -s -k --exclude=DEBIAN "$root" | cut -f1)

# Runtime libraries:
#  .NET:            libc6 libgcc-s1 libstdc++6 libicu* libssl3 (crypto, HTTPS) tzdata
#  Avalonia X11:    libX11 libICE libSM libXcursor libXext libXfixes libXi libXrandr
#  Avalonia Wayland: libwayland-client/cursor/egl libxkbcommon libEGL libdrm libgbm
#  Skia text:       libfontconfig1
#  Credentials:     libsecret-1 with GLib/GObject
cat > "$root/DEBIAN/control" <<CONTROL
Package: gitextensions
Version: $version
Architecture: $arch
Maintainer: $maintainer
Installed-Size: $installed_size
Section: vcs
Priority: optional
Homepage: https://github.com/gitextensions/gitextensions/pull/13189
Depends: git (>= 1:2.43), libc6, libgcc-s1, libstdc++6,
 libicu78 | libicu77 | libicu76 | libicu74 | libicu72,
 libssl3t64 | libssl3, tzdata, ca-certificates,
 libx11-6, libice6, libsm6, libxcursor1, libxext6, libxfixes3, libxi6, libxrandr2,
 libwayland-client0, libwayland-cursor0, libwayland-egl1, libxkbcommon0,
 libegl1, libdrm2, libgbm1, libfontconfig1,
 libsecret-1-0, libglib2.0-0t64 | libglib2.0-0
Recommends: xdg-desktop-portal, xdg-desktop-portal-gtk | xdg-desktop-portal-backend,
 libgl1, libgssapi-krb5-2, openssh-client
Suggests: libsecret-tools, gource
Description: Git Extensions graphical Git client (Avalonia port, unofficial build)
 Git Extensions is a graphical user interface for Git that lets you browse
 history, commit, branch, merge and work with remotes.
 .
 This is an automated build of begota98's cross-platform Avalonia port
 (upstream pull request 13189). It is a development snapshot, not an
 official Git Extensions release.
CONTROL

mkdir -p "$(dirname "$output")"
dpkg-deb --root-owner-group -Zxz --build "$root" "$output"
dpkg-deb --info "$output" | sed -n '1,12p'
