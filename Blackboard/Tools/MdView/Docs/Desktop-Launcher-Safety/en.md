# Linux desktop launcher safety

The optional portable MdView launcher registers a user-local
Freedesktop entry. It does not install binaries or require sudo.
The source installer writes a private temporary file in the same
applications directory, sets its final permissions to 0644, and
atomically replaces the launcher directory entry using GNU
`mv -fT`. This avoids truncating an existing hard-linked inode
and prevents an incomplete launcher from replacing the previous one
if writing the temporary file fails.

Existing symbolic links (including dangling ones), FIFOs, directories
and other nonregular destination files are rejected. An ordinary
existing launcher is replaced when re-running the installer.
Temporary files are removed on normal shell exit/failure. This is
not protection against arbitrary concurrent changes to an untrusted
parent directory; use a trusted user-owned XDG data directory.

## Regression tests

From the repository root on Linux:

~~~bash
bash Blackboard/Tools/MdView.Tests/test-desktop.sh Blackboard/Tools/MdView/Assets/install-desktop.sh
~~~

Six isolated tests cover a path containing spaces, repeated installation,
hard-link preservation, symlink rejection, FIFO rejection without blocking,
and directory rejection. They use Bash and GNU coreutils, disposable
temporary paths and a fixture executable; no desktop session or .NET SDK
is needed. The Linux distribution workflow executes these tests before
publishing an archive.

This is a source improvement after the published 0.1.0-preview.2.
It does not modify existing release artifacts or claim KDE/GNOME
manual acceptance. See [MdView README](../../README.md).
