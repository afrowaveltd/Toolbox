# MdView 0.1.0-preview.3 — installer candidate

The Toolbox remains a library collection; MdView is a standalone
example application. This candidate adds native system packages,
while keeping the portable ZIP and TAR.GZ archives. The earlier
published preview.1 and preview.2 remain immutable.

## Windows x64 (MSI)

The Windows Installer package uses WiX, a self-contained executable,
and installs under Program Files/Afrowave/MdView for all users.
Administrative approval is needed. It appends the installation
directory to the machine PATH using the MSI Environment table, not a
custom registry-editing script. Reopen PowerShell or Command Prompt
after installation (sign out/in if the parent process has stale PATH):

~~~powershell
mdview --version
mdview
mdview README.md
~~~

Uninstall from Settings > Apps > Installed apps, or run
`msiexec /x mdview-0.1.0-preview.3-win-x64.msi` with the original file.
Windows Installer removes its executable and PATH entry.
The MSI is unsigned; enterprise application policies may block it.
The numeric MSI version 0.1.3 is independent of the CLI SemVer and
must increase monotonically for subsequent MSI upgrades.

## Debian / Ubuntu x64 (DEB)

Download the DEB and verify its separate SHA-256 file. From the
download directory:

~~~bash
sudo apt install ./mdview_0.1.0~preview.3_amd64.deb
mdview --version
mdview
mdview README.md
~~~

The package owns /usr/lib/mdview/mdview and the relative symlink
/usr/bin/mdview, so no shell profile edit is needed. It also owns
a Freedesktop terminal launcher and icon under /usr/share.
APT resolves the listed native runtime dependencies; no .NET SDK
or runtime installation is needed. Remove it with:

~~~bash
sudo apt remove mdview
~~~

The package does not delete user settings, caches or documents.
Remove an old manually registered portable desktop launcher
separately if necessary. The first DEB target is Debian/Ubuntu amd64. ARM is not yet packaged.

## Fedora x86-64 (RPM candidate)

The upstream RPM packages the same self-contained binary as the Linux
archive and DEB. It installs a command under /usr/bin, a private
executable under /usr/libexec/mdview, and a terminal desktop entry.

~~~bash
sudo dnf install ./mdview-0.1.0~preview.3-1.x86_64.rpm
mdview --version
mdview
sudo dnf remove mdview
~~~

Verify the separate SHA-256 file before local installation. The
candidate is unsigned and must not be presented as an official
Fedora package. Fedora 44 clean-container installation, local
rendering, reinstall and uninstall are CI gates. Rocky/AlmaLinux,
other Fedora releases and physical desktop acceptance remain
unverified. Containers are used only for CI; no container runtime
is required to run the installed application.

## Build and verification

The distribution workflow builds both packages from the same
self-contained publish directories as the portable archives,
then installs, runs the command via PATH, reinstalls and uninstalls
on disposable Windows/Ubuntu runners. All five artifacts get
SHA-256 files; the explicit preview release branch may publish
only after the smoke checks pass, including the RPM and its checksum. No publication is implied by
this source documentation.

Local DEB fixture checks covered syntax, build, extraction,
relative PATH symlink, executable permissions and missing input.
Full .NET builds and real installer smoke checks are CI gates.
Real Debian 13 and Windows desktop acceptance remain separate.\n\nSee [Public distribution](../Public-Distribution/en.md) for future repository and Snap options.

[MdView README](../../README.md).


## Software-center metadata

DEB and RPM install `ltd.afrowave.MdView.metainfo.xml` under `/usr/share/metainfo`. The screenshots are hosted in the public GitHub repository and referenced by HTTPS URL, not downloaded by installation scripts. A software catalog must ingest this metadata for pre-installation display; a local DEB viewer may not show screenshots. The screenshots are actual Windows terminal captures and are also presented in the [project README](../../README.md). MSI retains its standard installer interface.
