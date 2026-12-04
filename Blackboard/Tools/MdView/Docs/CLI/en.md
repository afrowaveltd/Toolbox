# mdview CLI: early preview interface

**Current status (2026-11-22):** in-repository .NET 10 executable,
version 0.1.0-preview.2, with complete rendering, interactive
source selection, public repository/HTTPS navigation and
opt-in disk-backed local paging. The latest
[Windows x64 / Linux x64 portable prerelease](https://github.com/afrowaveltd/Toolbox/releases/tag/mdview-v0.1.0-preview.2)
includes the original desktop icon, Windows EXE ICO,
and an optional Linux Freedesktop `Terminal=true`
user launcher. All package and icon smoke tests
passed on both systems. **No system-wide installer is
provided.** See [preview.2 distribution](../Second-Preview-Release/en.md).

## Source selection

Positional forms:

```text
mdview PATH
mdview local PATH
mdview source PATH           # interactive raw UTF-8 line pager
mdview URL
mdview url HTTPS_URL
mdview git OWNER REPO
mdview git OWNER/REPO
mdview github:OWNER/REPO
mdview --help
mdview --version
```

With no arguments, a Spectre.Console menu offers Local Markdown file, HTTPS URL, **GitHub repository (browse Markdown links)** and Exit. The Local choice opens the existing SpectreFileBrowser with a Markdown filename filter, folder navigation and search; Escape inside the browser returns to the source menu. URL and GitHub use Spectre text prompts. [Interaction details](../Interactive-Source-Picker/en.md). Explicit `browse PATH` and `browse-url HTTPS_URL` commands now provide separate opt-in relative-link navigation with bounded Back/Forward history; this is not yet part of the default source menu. Exact terminal-row scrolling and themes remain future work. Interactive GitHub selection now launches the repository-relative link browser; explicit `git` remains one-shot. Explicit source commands bypass the menu. The argument parser is independent and unit tested. GitHub owner/repo capitalization is left as input for network requests and normalized by the source adapter for cache keys; local filename casing is preserved.

## Rendering and storage

Local documents are decoded with `TextFilePreviewReader.ReadCompleteAsync` (including supported BOM encodings). Remote documents use the cache-validated UTF-8 blob path; the HTTP and GitHub adapters expose explicit `Downloaded`, `NotModified`, `Stale`, or `Error` status. Stale fallback is printed to stderr, never silently represented as freshly verified. The app uses `MarkdownSpectreRenderer` and does not embed a second parser. The command currently reads the whole Markdown string and renders all lines; it does **not** use `IAsyncEnumerable` streaming Markdown blocks or screen paging.

## Exit and error handling

`0`: displayed successfully or user requested help/quit. `1`: I/O, source validation or network failure with no usable cache. `2`: invalid command/menu arguments or an unsupported local extension. Exceptions are caught and shown without printing fetched Markdown as executable markup. A large-document notice appears above one MiB, but does not cap output.

## Deliberate exclusions and follow-up

- No automatic following of HTTP redirects or GitHub renamed repository redirects.
- No authenticated GitHub/API clients, network query URLs or arbitrary remote protocols.
- No `Docs/**` link-following in the **default** one-shot modes; explicit `browse PATH` and `browse-url HTTPS_URL` now support scoped Markdown links and heading jumps. GitHub file navigation, arbitrary external links, true visual-row Markdown paging and reverse search remain future work. An explicitly raw, indexed source-line pager is available via `source PATH`.
- Current parser/renderer remain in-memory; a 1 GB Markdown benchmark is still a target, not demonstrated.
- The no-argument Spectre FileBrowser and virtual-terminal picker tests are implemented, but the new test run, full CLI end-to-end rendering checks and live terminal acceptance remain pending.

[README](../../README.md) · [Implementation status](../../IMPLEMENTATION_STATUS.md).

## Syntax highlighting (2026-11-04)

`mdview` now creates a Markdown theme with the optional TextMate grammar adapter, so fenced blocks in supported bundled languages are colored whether the document came from a local file, HTTPS or GitHub README. This is **syntax highlighting**, not code execution. The language follows the Markdown fence tag; missing tags and unsupported language IDs remain plain. Language names and common filename suffix aliases are case-insensitive and the adapter checks the entire bundled grammar catalog. See the [supported-language guide](../../../../SpectreConsole/Markdown.TextMate/Docs/Supported-Grammars/en.md). No automatic guessing from the code body, remote grammar downloads or 1 GB streaming rendering are implied.

## GitHub owner-only selection (2026-11-04)

```text
mdview afrowaveltd
mdview git afrowaveltd
mdview github:afrowaveltd
```

These forms open the public [GitHub owner/repository selector](../GitHub-Owner-Discovery/en.md). A short tree is shown for up to 20 repositories; the paged `SelectionPrompt` can filter names and descriptions or cancel with Escape. Only the selected README is downloaded. The catalog is cached independently of README contents for 30 minutes and supports explicit stale/offline fallback. The first 1,000 repositories are displayed with a warning if more exist. Bare owners are interpreted as GitHub; use `local PATH` for local paths without extensions. Noninteractive scripts should use `git OWNER REPOSITORY`.

## Disk-backed raw source pager (2026-11-04)

`mdview source PATH` opens an opt-in, strict UTF-8 **raw source** pager on local files. It uses a temporary disk-backed physical-line index and exposes Next page, Previous page, Go to line and Exit. Unlike normal `mdview local PATH`, it does **not** parse or syntax-color Markdown; normal fully rendered behavior remains unchanged. Indexing validates all bytes before display, limits index and page allocations and makes no silent truncation. A formatted, visual-row-aware streaming Markdown pager is still future work.

[Source pager guide](../Raw-Source-Pager/en.md) · [Disk index](../../../../TextFiles/Docs/Disk-Line-Index/en.md).

## Reopen the source menu after reading (2026-11-04)

After any successfully displayed **fully rendered** Markdown document in an interactive terminal, `mdview` waits for a single completion action: **Enter** reopens the main source menu, **Escape** exits and other keys are ignored. The behavior applies to direct local, URL and GitHub invocation as well as documents chosen from the no-argument menu. This provides repeated reading without restarting `mdview`.

Redirected stdin/stdout or a noninteractive console skips the prompt and exits normally. The `--help` and error paths retain their exit behavior. The independent `mdview source PATH` raw pager is not double-prompted because it already supports its own page navigation. This change does not yet add `F` search, PageUp/PageDown or formatted Markdown paging.

[Document completion details](../Document-End-Navigation/en.md).

## Planned relative links and document history (2026-11-09)

The existing viewer does **not** yet support interactive link navigation,
even though the renderer can display Markdown link text. The accepted
[design and security contract](../Link-Navigation/en.md) covers relative
local file paths, HTTPS bases, GitHub repository paths/refs, in-document
anchors, keyboard selection and bounded Back/Forward history. All are
planned features, not existing commands.

## Opt-in local link browser (2026-11-09)

```text
mdview browse README.md
```

This separate interactive mode uses a validated local snapshot, the
existing Markdown parser/renderer, a selectable list of relative
Markdown links and bounded Back/Forward history. The initial document
directory is the permitted lexical navigation root. Only `.md` and
`.markdown` documents inside that root are allowed; source files above
1 MiB UTF-8 are rejected. External links and online/GitHub navigation
are not yet supported. A selected anchor is recorded but scrolling
to the heading is not implemented. A failed link does not replace
the currently open document. See
[Link Navigation](../Link-Navigation/en.md).

Existing `local`, `url`, `git`, `source` and `preview` behavior
remains unchanged; the default completion prompt is not used in
`browse` mode.

## HTTPS links: opt-in interactive browser (2026-11-09)

```text
mdview browse-url https://docs.example.org/README.md
```

This command accepts an absolute HTTPS Markdown URL without credentials,
query string or fragment. Relative links remain on the same host and
port; the user selects each link explicitly through Spectre.Console.
**Back/Forward** revalidate the previous URL using the existing verified
cache; offline or failed requests may reuse a previously validated blob
as an explicitly labeled **Stale** document. Destination open failures
do not advance history. A same-document anchor is resolved from the
already verified content without a new network request.

The browser supports a **1 MiB maximum Markdown document** and
renders the selected heading or full small document. No arbitrary
GitHub repository-file following, cross-origin navigation or automatic
redirects. The existing `url HTTPS_URL` single-document command
continues to behave independently.
[Detailed link navigation contract](../Link-Navigation/en.md).

## GitHub relative Markdown navigation (2026-11-09)

```text
mdview browse-git afrowaveltd Toolbox
mdview browse-git afrowaveltd/Toolbox
```

This opt-in interactive command discovers the repository's actual
default branch and README filename through GitHub REST metadata. It
then retrieves each selected Markdown file through the official
Contents endpoint at the **same explicit ref**. Links are resolved
relative to the active file path, not the command working directory,
and cannot cross repository boundaries or invoke unsupported schemes.

The browser supports Follow a link, Back, Forward, anchor-based
display and Exit/Escape. It preserves only a bounded path/fragment
history; document retrieval uses the existing validated conditional
disk cache and clearly labels offline/Stale content and metadata.
Maximum displayed Markdown file: 1 MiB. A noninteractive terminal
is rejected before contacting GitHub.

This is separate from `git OWNER REPOSITORY`, which retains its
existing one-shot README behavior. The current GitHub mode supports
public Markdown documentation only; private repositories, cross-ref
links, HTML/blob pages and external links are not followed.

## GitHub repository catalog failure recovery (2026-11-09)

An owner-only choice such as `git afrowaveltd` or the interactive
source menu normally loads a public repository catalog. If that
catalog fails with HTTP 403, 404, an expired limit or another error
without a verified cached index, the selector now offers a manual
repository name instead of aborting `mdview`. Type `Toolbox` to
select `afrowaveltd/Toolbox`, or submit an empty name to go back.
Invalid names are rejected locally before making another HTTP request.

If GitHub has rate-limited all relevant API calls, manual selection
does not circumvent the limit. Retry after GitHub's reported reset
or use an already validated cached document where available.


## Default GitHub menu vs explicit one-shot GitHub CLI (2026-11-11)

The **no-argument menu** GitHub choice now launches the interactive
GitHub Markdown browser. Enter `afrowaveltd/Toolbox` directly or
`afrowaveltd` and then select `Toolbox` from the repository catalog;
both routes support repository-relative Markdown links and
Back/Forward. The first three navigable links are previewed above the
rendered README, and the full picker is available under
`Follow a link` after the document.

The existing explicit `git afrowaveltd Toolbox` remains the
single-document renderer and deliberately has no link navigation.
Use `browse-git afrowaveltd Toolbox` for an explicit CLI navigation
command. The interactive GitHub menu change does not alter local/URL
source choices.

## GitHub page navigation in long READMEs (2026-11-11)

`browse-git OWNER REPOSITORY` and the no-argument GitHub source
choice now show only a bounded source-line page when the current
Markdown document has more than 24 physical lines.

The navigation menu retains **Follow a link**, Back/Forward history
and Exit, and adds **Next page**, **Previous page**,
**Go to heading**, and **Go to source line** for long documents.
The current source-line range is shown above the page. Choosing a
heading positions that source line at the top of the next view;
following a Markdown link still opens and verifies the destination
before changing history. Up to 512 headings are offered in the
initial picker, while the line-number prompt can reach any line
within the bounded document.

A page emits at most 16 Ki UTF-16 characters. Long physical lines
are shortened for display only. Fenced code stays literal across
boundaries; complete cross-page list/quote formatting and
visual-row/terminal-height pagination are not yet solved. The
existing 1 MiB verified GitHub file cap remains. Short source files
retain their original single-document presentation. The one-shot
`git OWNER REPOSITORY` command is unchanged.

[Technical behavior and tests](../Paged-GitHub-Browsing/en.md).

## Experimental local disk-index navigation (2026-11-11)

Use `mdview preview PATH` for local validated large Markdown files.
Its terminal menu now offers **Find heading (disk index)** and
**Find link location (disk index)**. The first use triggers a
one-pass index construction using the existing validated snapshot;
later result pages are read from temporary disk offsets in bounded
batches of 12. Selected results jump to their physical source lines,
not to a different document. The existing Next/Previous and Go to
source line functionality is unchanged.

The GitHub reader still enforces its independent 1 MiB source limit;
this local disk index is the next step toward large-document
navigation, not an instruction to remove that limit.
[Technical details](../Disk-Navigation-Index/en.md).

## Terminal-aware visual pagination for `preview` (2026-11-11)

```bash
mdview preview README.md
```

Local experimental preview now automatically adapts its content
height and soft-wrapping width to the detected terminal window.
The geometry is read again on the **next** page draw after a resize.
The grey header is separated from document content by a single
blank row. A grey footer reads **Page X of Y** and includes the
physical source range for the displayed visual page.

Ordinary prose wraps at natural sentence/clause/word boundaries;
unbreakable words are split as necessary. Fenced-code lines
are not wrapped; `→` indicates content hidden beyond the right
edge. The original file and validated snapshot remain unchanged.
The total page count is computed by a disk index for the active
geometry, not an in-RAM document copy.

For a manual source-line or indexed heading jump, a
`(jump view)` annotation distinguishes the custom start from
canonical page boundaries. This is a deterministic source-
visual layout, still experimental for nested Markdown containers,
complex inline tokens and terminal-dependent Unicode widths.
[Responsive preview internals](../Responsive-Preview/en.md).

The default `preview` content height is **automatic**: all
available screen rows after the 16-row header/footer/menu reserve
can be used, up to 128 visual rows. An explicit `linesPerPage`
parameter still constrains callers who need a smaller page size.

## Wrapped lists and inline formatting in preview (2026-11-13)

The experimental local `mdview preview PATH` retains list
bullets and numeric markers on the first visual row, uses
hanging indentation for wrapped continuation rows, repeats
a quote gutter across wrapped quotes, and displays only the
visible styled label of Markdown links. The viewport page
index now measures these same rendered rows, improving
`Page X of Y` consistency.

Inline strong/emphasis/code spans retain their style across
wraps. Code fences and indented code remain literal and
unwrapped as before. The existing source and GitHub/HTTPS
navigation commands are unchanged. See
[the shared visual layout guide](../Styled-Visual-Layout/en.md).

## Compact Markdown table layout (2026-11-13)

For `mdview preview PATH`, explicitly framed Markdown
pipe-table rows are displayed as separate numbered cells
instead of a horizontal grid that would overflow the
terminal. Cell text wraps to the available viewport width,
preserving inline link and code styling. Divider rows
remain visible as horizontal separators. The table
renderer is shared with the disk visual page index;
changing terminal dimensions rebuilds the index using
the same compact layout.

Ambiguous pipe text, code fences and unsupported nested
table constructs are not converted to table cells.
This remains an experimental, deliberately conservative
subset of Markdown/GFM. [Details](../Compact-Pipe-Tables/en.md).

## Native Spectre table inspector (2026-11-13)

`mdview preview PATH` now offers **View table (Spectre)** when
the current page contains a top-level pipe-table header followed
by a matching delimiter row. The inspector draws a native
Spectre.Console table with rounded borders and aligned columns,
or a two-column Column/Value table at narrower widths. It
reads only small chunks through the existing validated source
cursor and preserves the current document page on return.

Unlike compact in-page table rows, this opt-in modal does not
yet affect main-document `Page X of Y`. Terminal widths under
28 columns continue using compact rendering. Full GFM
table block measurement for seamless in-page native
tables is a future incremental milestone.

[Native table details](../Native-Spectre-Tables/en.md).


## Native installer candidate

See [MSI/DEB installation and PATH](../Installers/en.md) for the next preview.3 source candidate. The earlier preview.2 remains published.


See [application settings](../Settings/en.md) for interactive defaults; explicit CLI modes retain their documented behavior.
