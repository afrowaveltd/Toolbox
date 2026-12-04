# Upstream binary distribution, not a Fedora distribution source-package submission.
# The .NET single-file apphost contains a native bundle; do not strip, rewrite,
# or create debuginfo from it after dotnet publish.
%global debug_package %{nil}
%global __os_install_post %{nil}
Name:           mdview
Version:        0.1.0~preview.3
Release:        1
Summary:        Terminal Markdown reader from Afrowave.Toolbox
License:        MIT
URL:            https://github.com/afrowaveltd/Toolbox
ExclusiveArch:  x86_64
AutoReqProv:    no
Requires:       glibc, libgcc, libstdc++, ca-certificates, openssl-libs, libicu, tzdata, krb5-libs, zlib

%description
Self-contained .NET Markdown CLI with optional disk-backed paging,
interactive file browsing, and native terminal tables.

%prep
# Files are supplied by the already smoke-tested upstream publish directory.

%build

%install
install -Dm755 "%{_sourcedir}/mdview" "%{buildroot}%{_libexecdir}/mdview/mdview"
install -Dm644 "%{_sourcedir}/icon.png" "%{buildroot}%{_datadir}/pixmaps/afrowave-mdview.png"
install -Dm644 "%{_sourcedir}/LICENSE.txt" "%{buildroot}%{_licensedir}/mdview/LICENSE.txt"
install -Dm644 "%{_sourcedir}/README.md" "%{buildroot}%{_docdir}/mdview/README.md"
install -Dm644 "%{_sourcedir}/afrowave-mdview.desktop" "%{buildroot}%{_datadir}/applications/afrowave-mdview.desktop"
install -Dm644 "%{_sourcedir}/ltd.afrowave.MdView.metainfo.xml" "%{buildroot}%{_datadir}/metainfo/ltd.afrowave.MdView.metainfo.xml"
mkdir -p "%{buildroot}%{_bindir}"
ln -s ../libexec/mdview/mdview "%{buildroot}%{_bindir}/mdview"

%files
%{_bindir}/mdview
%dir %{_libexecdir}/mdview
%{_libexecdir}/mdview/mdview
%{_datadir}/pixmaps/afrowave-mdview.png
%{_datadir}/applications/afrowave-mdview.desktop
%{_datadir}/metainfo/ltd.afrowave.MdView.metainfo.xml
%dir %{_licensedir}/mdview
%license %{_licensedir}/mdview/LICENSE.txt
%dir %{_docdir}/mdview
%doc %{_docdir}/mdview/README.md
