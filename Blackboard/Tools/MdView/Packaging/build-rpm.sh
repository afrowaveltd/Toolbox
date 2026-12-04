#!/usr/bin/env bash
# Package the existing linux-x64 publish directory using rpmbuild.
set -Eeuo pipefail
if [[ $# != 2 ]]; then
    printf 'Usage: %s PUBLISH_DIR OUTPUT_RPM\n' "$0" >&2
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
TOP="$(mktemp -d)"
trap 'rm -rf -- "$TOP"' EXIT
mkdir -p -- "$TOP"/{BUILD,BUILDROOT,RPMS,SOURCES,SPECS,SRPMS}
for file in mdview icon.png LICENSE.txt README.md; do
    cp -- "$PUBLISH/$file" "$TOP/SOURCES/$file"
done
cp -- "$SCRIPT_DIR/ltd.afrowave.MdView.metainfo.xml" "$TOP/SOURCES/"
cat > "$TOP/SOURCES/afrowave-mdview.desktop" <<'DESKTOP'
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
rpmbuild -bb --define "_topdir $TOP" --target x86_64 "$SCRIPT_DIR/mdview.spec"
install -m644 -- "$TOP/RPMS/x86_64/mdview-0.1.0~preview.3-1.x86_64.rpm" "$OUTPUT"
