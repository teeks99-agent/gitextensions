#!/usr/bin/env bash
# Smoke-tests an installed Git Extensions Linux build on a headless display.
#
# usage: eng/linux-packages/smoke-test.sh <x11|wayland> <evidence-directory> [command]
#
# Starts a private Xvfb (x11) or headless Weston (wayland) display, opens a
# throwaway repository with `gitextensions browse`, waits for the main window,
# takes a screenshot and fails if the app exits or logs an unhandled exception.
# Needs: xvfb xdotool x11-apps imagemagick (x11) or weston (wayland), and git.
set -euo pipefail

backend=${1:-}
evidence=${2:-}
app=${3:-gitextensions}
if [[ "$backend" != x11 && "$backend" != wayland ]] || [[ -z "$evidence" ]]; then
    echo "usage: smoke-test.sh <x11|wayland> <evidence-directory> [command]" >&2
    exit 2
fi
mkdir -p "$evidence"
evidence=$(cd "$evidence" && pwd)

work=$(mktemp -d "${TMPDIR:-/tmp}/gitextensions-smoke.XXXXXX")
display_pid=
app_pid=
cleanup()
{
    for pid in $app_pid $display_pid; do
        if kill -0 "$pid" 2>/dev/null; then
            kill -TERM "$pid" 2>/dev/null || true
            for _ in $(seq 1 20); do kill -0 "$pid" 2>/dev/null || break; sleep 0.25; done
            kill -KILL "$pid" 2>/dev/null || true
        fi
    done
    rm -rf -- "$work"
}
trap cleanup EXIT

# Throwaway repository with a little history and a branch.
repo="$work/sample-repo"
git init -q -b main "$repo"
git -C "$repo" config user.name "Smoke Test"
git -C "$repo" config user.email "smoke@example.invalid"
printf 'hello\n' > "$repo/README.md"
git -C "$repo" add README.md
git -C "$repo" commit -q -m "Initial commit"
git -C "$repo" switch -q -c feature
printf 'more\n' >> "$repo/README.md"
git -C "$repo" commit -q -am "Feature work"
git -C "$repo" switch -q main
printf 'docs\n' > "$repo/CONTRIBUTING.md"
git -C "$repo" add CONTRIBUTING.md
git -C "$repo" commit -q -m "Add contributing notes"
printf 'uncommitted\n' >> "$repo/README.md"

# Isolated settings: skip the language picker, the telemetry question and the first-run
# settings checklist.
export HOME="$work/home"
export XDG_CONFIG_HOME="$work/config"
export XDG_DATA_HOME="$work/data"
export XDG_CACHE_HOME="$work/cache"
export XDG_RUNTIME_DIR="$work/runtime"
mkdir -p "$HOME" "$XDG_DATA_HOME" "$XDG_CACHE_HOME" "$XDG_RUNTIME_DIR" \
    "$XDG_CONFIG_HOME/GitExtensions/GitExtensions"
chmod 700 "$XDG_RUNTIME_DIR"
cat > "$XDG_CONFIG_HOME/GitExtensions/GitExtensions/GitExtensions.settings" <<'SETTINGS'
<?xml version="1.0" encoding="utf-8"?>
<dictionary>
  <item>
    <key><string>CheckSettings</string></key>
    <value><string>false</string></value>
  </item>
  <item>
    <key><string>translation</string></key>
    <value><string>English</string></value>
  </item>
  <item>
    <key><string>TelemetryEnabled</string></key>
    <value><string>false</string></value>
  </item>
</dictionary>
SETTINGS
export GIT_CONFIG_GLOBAL="$work/gitconfig"
printf '[user]\n\tname = Smoke Test\n\temail = smoke@example.invalid\n' > "$GIT_CONFIG_GLOBAL"
export GITEXTENSIONS_DEBUG_FAIL_FAST=1
export LIBGL_ALWAYS_SOFTWARE=1

screenshot="$evidence/$backend-window.png"
stdout_log="$evidence/$backend-stdout.log"
stderr_log="$evidence/$backend-stderr.log"

if [[ "$backend" == x11 ]]; then
    unset WAYLAND_DISPLAY
    display_number=
    for candidate in $(seq 99 140); do
        if [[ ! -e /tmp/.X$candidate-lock && ! -e /tmp/.X11-unix/X$candidate ]]; then
            display_number=$candidate
            break
        fi
    done
    [[ -n "$display_number" ]] || { echo "error: no free X display number" >&2; exit 1; }
    Xvfb ":$display_number" -screen 0 1280x900x24 -nolisten tcp >"$evidence/xvfb.log" 2>&1 &
    display_pid=$!
    export DISPLAY=":$display_number"
    for _ in $(seq 1 50); do
        [[ -S /tmp/.X11-unix/X$display_number ]] && break
        sleep 0.2
    done
    [[ -S /tmp/.X11-unix/X$display_number ]] || { echo "error: Xvfb did not start" >&2; exit 1; }
else
    unset DISPLAY
    socket=wayland-smoke
    weston --backend=headless --renderer=pixman --width=1280 --height=900 \
        --socket="$socket" --idle-time=0 --debug >"$evidence/weston.log" 2>&1 &
    display_pid=$!
    for _ in $(seq 1 50); do
        [[ -S "$XDG_RUNTIME_DIR/$socket" ]] && break
        sleep 0.2
    done
    [[ -S "$XDG_RUNTIME_DIR/$socket" ]] || { echo "error: Weston did not start" >&2; cat "$evidence/weston.log" >&2; exit 1; }
    export WAYLAND_DISPLAY="$socket"
fi

"$app" browse "$repo" >"$stdout_log" 2>"$stderr_log" &
app_pid=$!

save_x11_screen()
{
    xwd -root -silent -out "$work/screen.xwd" || return 1
    if command -v magick >/dev/null 2>&1; then
        magick "xwd:$work/screen.xwd" "$1"
    else
        convert "xwd:$work/screen.xwd" "$1"
    fi
}

fail()
{
    echo "error: $*" >&2
    if [[ "$backend" == x11 ]]; then
        # Name what is on screen instead (such as an unexpected dialog) and keep a picture of it.
        echo "--- visible windows ---" >&2
        for window in $(xdotool search --onlyvisible --name . 2>/dev/null || true); do
            xdotool getwindowname "$window" 2>/dev/null || true
        done >&2
        save_x11_screen "$evidence/$backend-failure.png" 2>/dev/null \
            && echo "screenshot: $evidence/$backend-failure.png" >&2
    fi
    echo "--- stderr (first 100 lines) ---" >&2
    sed -n '1,100p' "$stderr_log" >&2 || true
    exit 1
}

expected_backend=Avalonia.X11.dll
[[ "$backend" == wayland ]] && expected_backend=Avalonia.Wayland.dll
for _ in $(seq 1 60); do
    kill -0 "$app_pid" 2>/dev/null || fail "Git Extensions exited during startup"
    grep -qF "$expected_backend" "/proc/$app_pid/maps" 2>/dev/null && break
    sleep 1
done
grep -qF "$expected_backend" "/proc/$app_pid/maps" || fail "the app did not load $expected_backend"

window_title=
if [[ "$backend" == x11 ]]; then
    for _ in $(seq 1 90); do
        kill -0 "$app_pid" 2>/dev/null || fail "Git Extensions exited before showing a window"
        window_id=$(xdotool search --onlyvisible --name "Git Extensions" 2>/dev/null | tail -n 1 || true)
        if [[ -n "$window_id" ]]; then
            window_title=$(xdotool getwindowname "$window_id" 2>/dev/null || true)
            break
        fi
        sleep 1
    done
    [[ -n "$window_title" ]] || fail "no window titled 'Git Extensions' appeared"
    # Let the revision graph and file list load before the screenshot.
    sleep 15
    kill -0 "$app_pid" 2>/dev/null || fail "Git Extensions exited after showing its window"
    save_x11_screen "$screenshot"
else
    sleep 25
    kill -0 "$app_pid" 2>/dev/null || fail "Git Extensions exited after starting on Wayland"
    rm -f "$work"/wayland-screenshot-*.png
    (cd "$work" && timeout 30 weston-screenshooter) >"$evidence/screenshooter.log" 2>&1 \
        || echo "warning: weston-screenshooter failed; see screenshooter.log" >&2
    shots=("$work"/wayland-screenshot-*.png)
    if [[ -f "${shots[0]}" ]]; then
        mv -- "${shots[0]}" "$screenshot"
    fi
fi

kill -0 "$app_pid" 2>/dev/null || fail "Git Extensions exited during the screenshot"
if grep -Eiq 'Unhandled exception|fatal error|^([[:alpha:]_][[:alnum:]_]*\.)+[[:alnum:]_]*Exception:' \
    "$stdout_log" "$stderr_log"; then
    fail "the app logged an exception"
fi

echo "$backend smoke test passed${window_title:+; window: $window_title}"
if [[ -f "$screenshot" ]]; then
    echo "screenshot: $screenshot"
fi
