#!/usr/bin/env bash
# Checks that an installed Git Extensions build finds every system library it needs.
#
# usage: eng/linux-packages/check-libraries.sh [install-directory]
#
# Linked libraries are checked with ldd; libraries the app and Avalonia load at
# run time (dlopen/P/Invoke) are checked against the dynamic linker cache.
set -euo pipefail

install_directory=${1:-/opt/gitextensions}
status=0

while IFS= read -r -d '' file; do
    if file_type=$(head -c 4 "$file" | od -An -c | tr -d ' ') && [[ "$file_type" == '177ELF' ]]; then
        # The LTTng trace provider is optional; .NET skips it when liblttng-ust is absent.
        [[ "$(basename "$file")" == libcoreclrtraceptprovider.so ]] && continue
        missing=$(ldd "$file" 2>/dev/null | grep 'not found' || true)
        if [[ -n "$missing" ]]; then
            echo "missing for ${file#"$install_directory"/}:"
            echo "$missing"
            status=1
        fi
    fi
done < <(find "$install_directory" -type f \( -name '*.so' -o -perm -u+x \) -print0)

required=(
    libX11.so.6 libICE.so.6 libSM.so.6 libXcursor.so.1 libXext.so.6 libXfixes.so.3
    libXi.so.6 libXrandr.so.2
    libwayland-client.so.0 libwayland-cursor.so.0 libwayland-egl.so.1 libxkbcommon.so.0
    libEGL.so.1 libdrm.so.2 libgbm.so.1
    libfontconfig.so.1
    libsecret-1.so.0 libglib-2.0.so.0 libgobject-2.0.so.0
    libssl.so.3 libcrypto.so.3
)
cache=$(ldconfig -p | awk '{print $1}')
for soname in "${required[@]}"; do
    if ! grep -qxF "$soname" <<<"$cache"; then
        echo "missing run-time library: $soname"
        status=1
    fi
done
if ! grep -qE '^libicuuc\.so\.[0-9]+$' <<<"$cache"; then
    echo "missing run-time library: libicuuc (ICU)"
    status=1
fi

if [[ $status -eq 0 ]]; then
    echo "All linked and run-time libraries were found."
fi
exit $status
