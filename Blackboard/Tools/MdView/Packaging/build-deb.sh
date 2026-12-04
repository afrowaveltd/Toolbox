#!/usr/bin/env bash
# Build a Debian package from the self-contained linux-x64 publish directory.
set -Eeuo pipefail
if [[ $# != 2 ]]; then
    printf 'Usage: %s PUBLISH_DIR OUTPUT_DEB\n' "$0" >&2
    exit 2
fi
PUBLISH="$1"
OUTPUT="$2"
SCRIPT_DIR="$(cd -- "$(dirname -- "$0")" && pwd)"
for file in mdview icon.png LICENSE.txt README.md; do
    if [[ ! -f "$PUBLISH/$file" || -L "$PUBLISH/$file" ]]; then
        printf 'Missing or invalid package input: %s\n' "$PUBLISH/$file" >&2
        exit 2
    fi
done
ROOT="$(mktemp -d)"
trap 'rm -rf -- "$ROOT"' EXIT
install -Dm755 -- "$PUBLISH/mdview" "$ROOT/usr/lib/mdview/mdview"
install -Dm644 -- "$PUBLISH/icon.png" "$ROOT/usr/share/pixmaps/afrowave-mdview.png"
install -Dm644 -- "$PUBLISH/LICENSE.txt" "$ROOT/usr/share/doc/mdview/copyright"
install -Dm644 -- "$PUBLISH/README.md" "$ROOT/usr/share/doc/mdview/README.md"
install -Dm644 -- "$SCRIPT_DIR/ltd.afrowave.MdView.metainfo.xml" "$ROOT/usr/share/metainfo/ltd.afrowave.MdView.metainfo.xml"
mkdir -p -- "$ROOT/usr/bin" "$ROOT/usr/share/applications" "$ROOT/DEBIAN"
ln -s ../lib/mdview/mdview "$ROOT/usr/bin/mdview"
cat > "$ROOT/usr/share/applications/afrowave-mdview.desktop" <<'DESKTOP'
[Desktop Entry]
Version=1.0
Type=Application
Name=MdView
GenericName=Markdown Reader
Comment=Terminal Markdown reader by Afrowave
Exec=/usr/bin/mdview
Icon=afrowave-mdview
Terminal=true
Categories=Utility;Viewer;
StartupNotify=false
DESKTOP
cat > "$ROOT/DEBIAN/control" <<'CONTROL'
Package: mdview
Version: 0.1.0~preview.3
Section: utils
Priority: optional
Architecture: amd64
Maintainer: Afrowave
Depends: libc6, libgcc-s1, libstdc++6, zlib1g, libicu76 | libicu74 | libicu72, libssl3t64 | libssl3, libgssapi-krb5-2
Homepage: https://github.com/afrowaveltd/Toolbox
Description: Terminal Markdown reader from Afrowave.Toolbox
 Self-contained .NET Markdown CLI with optional disk-backed paging.
CONTROL
chmod 755 -- "$ROOT" "$ROOT/DEBIAN"
chmod 644 -- "$ROOT/DEBIAN/control" "$ROOT/usr/share/applications/afrowave-mdview.desktop"
dpkg-deb --root-owner-group --build "$ROOT" "$OUTPUT"
