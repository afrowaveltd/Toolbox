#!/usr/bin/env bash
# Run only on a disposable Ubuntu CI runner.
set -Eeuo pipefail
PACKAGE="$(realpath -- "$1")"
if dpkg-query -W -f='${db:Status-Status}' mdview 2>/dev/null | grep -qx installed; then
    printf 'Smoke test requires a clean runner.\n' >&2
    exit 2
fi
trap 'sudo apt-get remove -y mdview >/dev/null' EXIT
sudo apt-get install -y "$PACKAGE"
[[ "$(command -v mdview)" == /usr/bin/mdview ]]
[[ "$(mdview --version)" == 'mdview 0.1.0-preview.3' ]]
grep -Fxq 'Terminal=true' /usr/share/applications/afrowave-mdview.desktop
test -f /usr/share/pixmaps/afrowave-mdview.png
test -f /usr/share/metainfo/ltd.afrowave.MdView.metainfo.xml
sudo dpkg -i "$PACKAGE"
[[ "$(mdview --version)" == 'mdview 0.1.0-preview.3' ]]
sudo apt-get remove -y mdview
trap - EXIT
hash -r
test ! -e /usr/bin/mdview
test ! -L /usr/bin/mdview
test ! -e /usr/lib/mdview/mdview
test ! -e /usr/share/applications/afrowave-mdview.desktop
test ! -e /usr/share/metainfo/ltd.afrowave.MdView.metainfo.xml
printf 'DEB install, PATH resolution, reinstall and uninstall passed.\n'
