# Legacy pull request reconciliation — 2026-12-03

The repository default branch is `master`. The two historical PRs
predate the current working MdView and have merge conflicts.

## PR #2 — Backpack / AJIS 2

Preserve the complete design-document set from head
[1540354](https://github.com/afrowaveltd/Toolbox/tree/1540354761179d88b6af8823feef277145404d4b/Backpack),
including the Czech session capture and design philosophy. The
design-only scaffold and historical .NET 11 preview CI/solution
changes are deliberately excluded. No API or grammar is promoted to
implemented status; compare AJIS 1 behavior and write fixtures first.
See [Backpack](../../Backpack/README.md).

## PR #3 — Markdown low-memory paging

[PR #3](https://github.com/afrowaveltd/Toolbox/pull/3) is a draft with
an earlier **independent** design, not an already merged feature.
The reviewed files are preserved at immutable head
[4d64c18](https://github.com/afrowaveltd/Toolbox/tree/4d64c18672a2c157668994cf13e1603d5dbaacd9).
Do not delete the source branch. Closing the integration PR does not
mean all its features exist on master.

| Historical work | Current path / disposition |
|---|---|
| MarkdownStreamingReader, MarkdownDiskPageIndex, MarkdownFenceCheckpointIndex | Current incremental container scanners, validated TextFiles index, MdView journal and visual page index are the production direction. Do not introduce a parallel scanner/index API without a separate justification. |
| MarkdownListSpacingIndex | Retroactive list-group spacing is a useful candidate; evaluate against current ownership scanners before porting. |
| MarkdownPagingProfiles | Preserve HDD/SSD/LowRAM/Balanced configuration concept; benchmark the current paging pipeline rather than reuse unverified old defaults. |
| MarkdownRemoteDocumentCache | Current verified content-addressed Markdown.Cache and source adapters have a different contract. Port only useful missing quota, bounded catalog, explicit export/pruning behavior after reviewing existing capabilities and locks. |
| Showcase offline/source demos, stress tool | Preserve as references; MdView and the current benchmark utility are active consumers. Do not replace current Showcase or workflow wholesale. |
| Minimal 1-vCPU / 1-GiB VM acceptance | Still valuable as a future independent acceptance test, not yet verified by the 1-GiB file benchmark. |
| Live translation and unified documentation reader | Design reference only, not current runtime capabilities. |

Source references:
[experimental library and docs](https://github.com/afrowaveltd/Toolbox/tree/4d64c18672a2c157668994cf13e1603d5dbaacd9/ExchangeHouse/Markdown),
[Showcase](https://github.com/afrowaveltd/Toolbox/tree/4d64c18672a2c157668994cf13e1603d5dbaacd9/Blackboard/Samples/Blackboard.Showcase),
[stress tool](https://github.com/afrowaveltd/Toolbox/tree/4d64c18672a2c157668994cf13e1603d5dbaacd9/Toolroom/Markdown/Stress),
[low-memory acceptance protocol](https://github.com/afrowaveltd/Toolbox/blob/4d64c18672a2c157668994cf13e1603d5dbaacd9/Docs/Low-Memory-Linux-Acceptance/en.md).

The selected review compares the changed-file inventory and key
library contracts; it is not an exhaustive code audit or a test run
of the old draft. Future ports must be narrow, independently tested
and documented on the current master. No production Markdown source
is changed by this reconciliation.
