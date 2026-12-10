# Avalonia visual-parity captures

The Avalonia test project renders ported AXAML windows and controls with headless Skia.
It discovers views in `src/app/GitUI.Avalonia` and captures them through the configured plan.
Build one representative fixture with Python 3 and Git before capturing a full window.

From the repository root on Windows:

```powershell
$fixture = Join-Path ([IO.Path]::GetTempPath()) ("gitextensions-parity-" + [Guid]::NewGuid().ToString("N"))
python eng/avalonia/build-representative-repository.py $fixture
$env:GITEXT_CAPTURE_PARITY_REPOSITORY = Join-Path $fixture "repository"
$env:GITEXT_CAPTURE_PARITY_SHOTS = "1"
$env:GITEXT_CAPTURE_PARITY_SCALE = "100"
dotnet test tests/app/UnitTests/GitUI.Avalonia.Tests/GitUI.Avalonia.Tests.csproj --filter 'Category=VisualParityCapture'
```

On Linux, use `python3 eng/avalonia/build-representative-repository.py "$(mktemp -d)/fixture"`
and export the corresponding `GITEXT_CAPTURE_PARITY_REPOSITORY`, `GITEXT_CAPTURE_PARITY_SHOTS` and
`GITEXT_CAPTURE_PARITY_SCALE` values before running the same test command. The builder accepts
`--variant clean`, `--variant conflicted`, `--variant detached` and `--variant wide-graph` in
addition to the default mixed working tree. Use the wide graph only to check the lane limit.
The builder records HEAD, refs, the index and working-tree status as JSON.

The command replaces the generated `Light/` and `Dark/` directories under
`eng/avalonia/parity-shots/` and writes a PNG for each theme/scale/view plus `manifest.json`.
Other local comparison directories are preserved. The folder is intentionally excluded in
`.git/info/exclude`: captures are developer artifacts, not golden files. Normal test runs do
not regenerate them, but they do verify that every AXAML view resolves to a control with its
required public parameterless constructor.

For a targeted repository-tree capture with the recursive submodule node and its context menu,
also set `GITEXT_CAPTURE_PARITY_VIEW=RepoObjectsTree` and
`GITEXT_CAPTURE_REPO_TREE_CONTEXT=submodule`.

Place owner-supplied WinForms screenshots in the likewise excluded
`eng/avalonia/parity-reference/` folder. Compare those references with the generated browse,
diff, commit, and dialog captures during a visual-parity review. Relevant run-time dialogs
use the seeded repository and real constructors; standalone controls receive representative
refs, revisions, changes, patches, and text without opening external programs.

## Runtime smokes and conformance


On Windows, the WSL helper builds and tests from a native-ext4 WSL mirror of the Windows
checkout. Invoke it through Ubuntu, not from the mirror and not through a container. On Linux,
run `linux-runtime-smoke.sh` and the conformance scripts directly. The WSL and Ubuntu packages:

```console
sudo apt-get update
sudo apt-get install libice6 libsm6 libfontconfig1 libwayland-client0 libxkbcommon0 libegl1 \
  rsync lsof weston wayland-utils xserver-xephyr x11-apps x11-utils xdotool imagemagick iproute2 \
  sway wl-clipboard xclip \
  flatpak flatpak-builder dbus-bin python3-gi
```

```powershell
.\eng\avalonia\windows-runtime-smoke.ps1

wsl -d Ubuntu -- bash -lc `
  '/mnt/c/path/to/gitextensions/eng/avalonia/wsl-gate.sh gate TestCategory=P0_6'

wsl -d Ubuntu -- bash -lc `
  '/mnt/c/path/to/gitextensions/eng/avalonia/wsl-gate.sh runtime'

wsl -d Ubuntu -- bash -lc `
  'cd ~/src/gitextensions-wsl && eng/avalonia/wayland-conformance.sh /mnt/c/path/to/gitextensions/eng/avalonia/parity-evidence/P8.1/protocols'

wsl -d Ubuntu -- bash -lc `
  'cd ~/src/gitextensions-wsl && eng/avalonia/wayland-fractional-scale.sh /mnt/c/path/to/gitextensions/eng/avalonia/parity-evidence/P8.1/fractional'

wsl -d Ubuntu -- bash -lc `
  'cd ~/src/gitextensions-wsl && eng/avalonia/x11-conformance.sh /mnt/c/path/to/gitextensions/eng/avalonia/parity-evidence/P8.5/x11'
```

The runtime smoke and X11 and Wayland conformance commands build the same representative
fixture and record its repository state in `repository.json`. The Windows command launches
from a disposable portable runtime and captures the prerequisite
checklist without writing the real settings or registry. The WSL `gate` command synchronizes,
restores, builds, and runs the focused Linux tests. The `runtime` command builds once, launches
a real temporary-repository Browse window through native Wayland and through X11, records the
loaded backend packages, and proves the active path through an exclusive compositor-native
capture. It writes isolated evidence below `eng/avalonia/parity-evidence/P0.6/`. The Linux
smokes use temporary XDG settings and never read or write the operator's Git Extensions
configuration.

The P8.1 conformance commands use the same isolated settings and repository discipline. The
rendered Weston run verifies modal ownership, edge tooltip/context-menu placement, external
plain-text and `text/html` clipboard reads, and drag/drop. The Sway headless run supplies real
1.25 and 1.5 output scales and moves the live window between differently scaled outputs. A
headless wlroots compositor without a DRM renderer is protocol/scaling evidence only; it is
never reported as a rendered surface capture.

The P8.5 X11 conformance command hosts the application directly in nested Xephyr. It proves
the exclusive X11 backend load, modal ownership and global window movement, external
plain-text and `text/html` clipboard reads, native tooltip/context-menu windows at the server
edge, and drag/drop while retaining the same temporary settings and repository isolation.

WSLg currently advertises `xdg_wm_base` version 1 on this machine, while Avalonia requires
version 3 or later. The harness therefore hosts the native Wayland process in nested Weston
when the session compositor is too old. Its X11 leg uses nested Xephyr so the rootless WSLg
surface can be captured reliably. Neither leg bitmap-scales or substitutes a headless render.

The development Flatpak is deliberately separate from release packaging:

```powershell
wsl -d Ubuntu -- bash -lc `
  '/mnt/c/path/to/gitextensions/eng/avalonia/wsl-gate.sh flatpak'
```

It publishes a self-contained Linux build, packages it against the Freedesktop 25.08 SDK,
installs it for the current user, and launches it with `--filesystem=host`. The smoke still
uses dedicated settings and a throwaway repository under
`~/.local/share/gitextensions-parity-smoke`. The manifest exposes native Wayland but no X11
socket; the smoke explicitly revokes both X11 socket types, verifies the installed filesystem
permission, and captures the application through nested Weston. P10 owns the release manifest.
The macOS leg is recorded in `macos-smoke-checklist.md` until a macOS runner is available.

On a WSL installation whose ext4 VHD has remounted read-only, stop and restart WSL before
continuing. If the failure repeats only during RID publish, cross-publish `linux-x64` from
Windows and set `GITEXTENSIONS_FLATPAK_PREBUILT` to its WSL path; Flatpak packaging, launch,
confinement, and capture still run in WSL.
