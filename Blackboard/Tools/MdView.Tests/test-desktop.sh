#!/usr/bin/env bash
# Isolated Linux regression tests; no .NET runtime or desktop session needed.
set -Eeuo pipefail
SCRIPT="${1:?Usage: bash test-desktop.sh PATH_TO_INSTALL_DESKTOP_SH}"
ROOT="$(mktemp -d)"
trap 'rm -rf -- "$ROOT"' EXIT
APP="$ROOT/portable MdView"
export HOME="$ROOT/home"
export XDG_DATA_HOME="$ROOT/xdg"
ENTRY="$XDG_DATA_HOME/applications/afrowave-mdview.desktop"
mkdir -p -- "$APP" "$HOME"
cp -- "$SCRIPT" "$APP/install-desktop.sh"
printf '#!/usr/bin/env bash\nexit 0\n' > "$APP/mdview"
chmod +x -- "$APP/mdview"
touch -- "$APP/icon.png"
install_launcher() { timeout 5s bash "$APP/install-desktop.sh" > /dev/null 2>&1; }
expect_rejection() {
    local code=0
    install_launcher || code=$?
    [[ "$code" == 2 ]]
}
no_temporary_files() {
    [[ -z "$(find "$XDG_DATA_HOME/applications" -maxdepth 1 -name '.afrowave-mdview.*' -print -quit)" ]]
}
install_launcher
grep -Fxq "Exec=\"$APP/mdview\"" "$ENTRY"
grep -Fxq "Icon=$APP/icon.png" "$ENTRY"
grep -Fxq 'Terminal=true' "$ENTRY"
[[ "$(stat -c %a -- "$ENTRY")" == 644 ]]
no_temporary_files
printf 'PASS: fresh registration with spaces\n'
install_launcher
no_temporary_files
printf 'PASS: repeat registration\n'
rm -- "$ENTRY"
printf 'preserve me\n' > "$ROOT/other-file"
ln -- "$ROOT/other-file" "$ENTRY"
install_launcher
grep -Fxq 'preserve me' "$ROOT/other-file"
grep -Fxq 'Terminal=true' "$ENTRY"
[[ ! "$ENTRY" -ef "$ROOT/other-file" ]]
no_temporary_files
printf 'PASS: existing hard link replaced without changing other file\n'
rm -- "$ENTRY"
ln -s -- "$ROOT/other-file" "$ENTRY"
expect_rejection
[[ -L "$ENTRY" ]]
grep -Fxq 'preserve me' "$ROOT/other-file"
printf 'PASS: symlink rejected\n'
rm -- "$ENTRY"
mkfifo -- "$ENTRY"
expect_rejection
[[ -p "$ENTRY" ]]
printf 'PASS: FIFO rejected without blocking\n'
rm -- "$ENTRY"
mkdir -- "$ENTRY"
expect_rejection
[[ -d "$ENTRY" && -z "$(ls -A -- "$ENTRY")" ]]
no_temporary_files
printf 'PASS: directory rejected\n'
