#!/usr/bin/env bash
# Run only in a clean disposable Fedora environment with root privileges.
set -Eeuo pipefail
if [[ $# != 1 || $EUID != 0 ]]; then
    printf 'Usage (root in disposable environment): %s PACKAGE_RPM\n' "$0" >&2
    exit 2
fi
PACKAGE="$(realpath -- "$1")"
if rpm -q mdview >/dev/null 2>&1 || command -v mdview >/dev/null 2>&1; then
    printf 'A clean environment without mdview is required.\n' >&2
    exit 2
fi
FIXTURE="$(mktemp -d)"
trap 'rm -rf -- "$FIXTURE"' EXIT
printf '# RPM smoke\n\nSafe **Markdown**.\n' > "$FIXTURE/smoke.md"
dnf -y install "$PACKAGE"
rpm -q mdview
[[ "$(command -v mdview)" == /usr/bin/mdview ]]
[[ "$(readlink /usr/bin/mdview)" == ../libexec/mdview/mdview ]]
[[ "$(mdview --version)" == 'mdview 0.1.0-preview.3' ]]
mdview local "$FIXTURE/smoke.md" | grep -F 'RPM smoke'
test -f /usr/share/pixmaps/afrowave-mdview.png
test -f /usr/share/metainfo/ltd.afrowave.MdView.metainfo.xml
grep -Fx 'Terminal=true' /usr/share/applications/afrowave-mdview.desktop
rpm -V mdview
rpm -U --replacepkgs "$PACKAGE"
[[ "$(mdview --version)" == 'mdview 0.1.0-preview.3' ]]
dnf -y remove mdview
if rpm -q mdview; then exit 1; fi
test ! -e /usr/bin/mdview
test ! -L /usr/bin/mdview
test ! -e /usr/libexec/mdview/mdview
test ! -e /usr/share/applications/afrowave-mdview.desktop
test ! -e /usr/share/pixmaps/afrowave-mdview.png
test ! -e /usr/share/metainfo/ltd.afrowave.MdView.metainfo.xml
if command -v mdview; then exit 1; fi
