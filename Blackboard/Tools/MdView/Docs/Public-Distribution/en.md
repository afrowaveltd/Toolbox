# Public distribution roadmap

Status: planning only; no new public release, repository, signing key,
publisher account or official distribution submission has been created.
The maintainer will approve publication after local acceptance.

## First installer release

Windows x64 MSI, Debian/Ubuntu amd64 DEB, Fedora x86-64 RPM, Windows
ZIP and Linux TAR.GZ archives. CI must test all formats before the
explicit release branch can publish. Package versions must increase
for updates. Public checksums are not a substitute for code signing
or signed repository metadata.

## Afrowave package repositories (proposal)

A static HTTPS service, e.g. packages.afrowave.ltd (proposed hostname,
not provisioned), can serve APT packages and DNF repositories. Keep
source, builds and release provenance in GitHub; publish only
approved, immutable CI artifacts. Generate signed APT InRelease
metadata and RPM package/repository signatures. Scope APT keys with
Signed-By; publish verified fingerprints and plan key rotation.
Do not place private keys in the repository. Separate preview from
stable feeds. Do not silently add an update repository during
installation; give users an explicit choice.

- [APT archive authentication](https://manpages.debian.org/trixie/apt/apt-secure.8.en.html)
- Debian official archive: source packaging, ITP, sponsorship and NEW review:
  [Debian Mentors](https://mentors.debian.net/intro-maintainers/).
- Ubuntu PPA and Fedora COPR: separate community distribution options;
  neither is equivalent to an official distribution archive.
- Official distro submissions require separate source-build and licensing
  review of all dependencies, including the .NET runtime and NuGet assets.
  Current upstream binary packages are not such source packages.

## Snap (optional, deferred)

The [Snap publishing guide](https://ubuntu.com/docs/snapcraft/latest/how-to/publishing/publish-a-snap/)
describes publisher registration, upload and release channels. First
verify name availability and test strict confinement: home excludes
hidden files by default, removable-media and network access have
separate interfaces. Arbitrary host paths are important for MdView;
a restricted Snap must clearly communicate limits, and classic
confinement requires review rather than being assumed available.
See [confinement](https://documentation.ubuntu.com/security/security-features/privilege-restriction/snap-confinement/).
No Snap recipe, Store account or submission is claimed at this stage.
