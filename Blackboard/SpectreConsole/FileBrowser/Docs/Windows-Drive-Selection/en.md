# Windows drive selection

The shared FileBrowser now exposes **Change drive** in the local
Windows file and folder picker. Select a root such as C:, D: or H:
and continue browsing normally. The list is refreshed when the
submenu is opened. Mapped drive letters are included when exposed
by Windows to the current process; no network connections are
created automatically. Volume labels, free space and readiness
are not queried for every drive.

A selected root is checked for readable directory listing before
navigation. An unavailable or inaccessible drive reports the
normal listing error and leaves the original directory unchanged.
Escape or Back returns to the previous folder; the existing
filename filter is kept. The picker never changes process CWD.
Linux/macOS local providers retain the original menu; no drive
letters are invented. The drive selector is independent of recursive
search and the folder tree.

The optional public `IFileBrowserDriveSource` contract extends
`IFileBrowserSource` without modifying existing implementations.
The local provider supports it on Windows; test/custom providers
can supply their own qualified drive roots. New prompt labels are
customizable via `SpectreFileBrowserLabels`.

MdView, Showcase, the sample and UnderstandMe Configurator use the
same shared picker. Existing published NuGet packages and released
MdView archives are not modified; this is a source improvement.
Seven FileBrowser regression cases exercise a simulated two-drive
source and real platform enumeration; the MdView local-picker test
checks platform-specific menu visibility. CI is required to verify
the tests, and physical secondary-drive acceptance remains separate.

[FileBrowser README](../../README.md).
