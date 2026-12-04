#!/usr/bin/env python3
"""Verify the checked-in AppStream screenshot map without network access."""
from pathlib import Path
import struct
import xml.etree.ElementTree as ET

root = Path(__file__).resolve().parents[1] / "MdView"
meta = root / "Packaging/ltd.afrowave.MdView.metainfo.xml"
xml = ET.parse(meta).getroot()
prefix = ("https://raw.githubusercontent.com/afrowaveltd/Toolbox/master/"
          "Blackboard/Tools/MdView/Docs/Screenshots/")
expected = {"main-menu.png", "file-browser.png", "native-preview.png",
            "continued-table.png", "document-end.png"}
assert xml.findtext("id") == "ltd.afrowave.MdView"
assert xml.findtext("launchable") == "afrowave-mdview.desktop"
screens = xml.findall("./screenshots/screenshot")
assert len(screens) == 5
assert sum(s.get("type") == "default" for s in screens) == 1
seen = set()
readme = (root / "README.md").read_text(encoding="utf-8")
for shot in screens:
    image = shot.find("image")
    assert image is not None and image.get("type") == "source"
    assert shot.findtext("caption")
    url = image.text
    assert url is not None and url.startswith(prefix)
    name = url[len(prefix):]
    assert name in expected and name not in seen
    seen.add(name)
    with (root / "Docs/Screenshots" / name).open("rb") as stream:
        header = stream.read(24)
    assert header[:8] == b"\x89PNG\r\n\x1a\n" and header[12:16] == b"IHDR"
    assert struct.unpack(">II", header[16:24]) == (
        int(image.get("width")), int(image.get("height")))
    assert f"Docs/Screenshots/{name}" in readme
assert seen == expected
print("AppStream screenshot map, PNG dimensions and README links verified.")
