# MdView application settings

Open MdView without arguments and select **Settings**. Enter cycles
enumerated/boolean choices or opens a numeric input. Save and return
commits the draft; Cancel/Escape discards it. Restore defaults is also
a draft action and requires Save.

| Setting | Meaning |
| --- | --- |
| File icons | Auto (default), On (emoji), Off |
| Unicode terminal | Auto (detected), On, Off; Off suppresses file icons even if requested |
| Local document mode | Complete (default), Source (raw), Preview (formatted), Native (mixed native tables) |
| Document page rows | 0 = viewport automatic (raw: 24), or 1–128 |
| File menu page size | 3–100, default 12 |
| Native preview max columns | 0 = automatic, or 40–4096 |
| Native preview center content | Off by default |
| Native preview long tables | Off by default |

Unicode controls console capability hints and FileBrowser detection;
it does not change code pages or transliterate document text. Literal
Unicode in documents and some existing UI text is preserved. On
requires a suitable terminal/font. Native-only options are not used
by other modes. Paging applies to files chosen in the interactive
local picker; current remote link browsers retain their existing
behavior. Explicit CLI source modes/options and redirected execution
retain their original behavior. A pager selected through Settings
returns to the main menu when exited successfully.

## Storage

- Windows: `%LOCALAPPDATA%/Afrowave/mdview/settings.json`
- Linux: `$XDG_CONFIG_HOME/afrowave/mdview/settings.json`, or
  `~/.config/afrowave/mdview/settings.json`.
- macOS: `~/Library/Application Support/Afrowave/mdview/settings.json`.

A relative XDG_CONFIG_HOME is ignored. No admin access, executable
directory writes or current-directory configuration is required.
The file is created only on Save, using a unique sibling temporary
file and replacement. Invalid or oversized (over 64 KiB) JSON
falls back to defaults with a warning and is not overwritten
until the user explicitly saves. A save error keeps the previous
in-memory settings and allows retry or cancellation. Concurrent
instances use last successful save wins; the directory must be
trusted and user-owned. No passwords or remote credentials are
stored. Unknown JSON properties are ignored and may be dropped
when the file is rewritten.

Example:

~~~json
{
  "icons": "On",
  "unicode": "On",
  "localMode": "Native",
  "pageRows": 0,
  "browserPageSize": 12,
  "maximumContentColumns": 100,
  "centerContent": true,
  "longNativeTables": true
}
~~~

[CLI](../CLI/en.md) · [MdView README](../../README.md).
