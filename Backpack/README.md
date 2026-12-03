# Backpack — AJIS 2.0 in Afrowave.Toolbox

> **Status: DESIGN / knowledge capture, not a working AJIS 2 implementation.**
> Last design capture: 2026-10-27. API names, wire format and syntax examples are provisional.

Backpack is the proposed **.NET 11** successor to AJIS 1.x, developed within [Afrowave.Toolbox](https://github.com/afrowaveltd/Toolbox). It is a new, independent project: do not copy AJIS 1 code wholesale, alter the AJIS 1 repository or claim AJIS 2 capabilities are implemented.

**Philosophy:** A small JSON-familiar surface, a few composable rules, powerful optional capabilities, and no mandatory complexity for simple documents. AJIS is a portable smart data backpack, not a scripting language.

## Engineering rule

Use the [Toolbox-wide design philosophy](../Docs/Design-Philosophy/en.md): do not reject an idea simply because it is ambitious; first capture what it enables, then look for common mechanisms that make it simpler. Keep a JSON-simple path for ordinary users.

**Language targets:** .NET 11 first; **vanilla JavaScript and TypeScript are important planned first-class implementations**, not incidental ports. The AJIS document contract stays common, while the JS API should feel like JavaScript (including model-local callback functions), not a literal C#-style DI translation. Our [JSLinq](https://github.com/afrowaveltd/JSLinq) and existing JavaScript SignalR work are potential complementary integrations, **not required dependencies** of the AJIS core.

## Start here

- [AJIS 1 baseline and real sources](Docs/AJIS1_BASELINE.md) — what is implemented, what was designed, and where to look.
- [Architecture and invariants](Docs/ARCHITECTURE.md) — minimal framing, pointers, unified directives, streaming, binary layout, storage, agent workspaces, handlers.
- [Requirements / AJIS 1 → Backpack gaps](Docs/REQUIREMENTS_AND_GAPS.md) — specific follow-up work.
- [Decision log / questions](Docs/DECISIONS_AND_OPEN_QUESTIONS.md) — established directions vs open proposals.
- [Czech conversation capture](Docs/IDEAS_2026-10-27.cs.md) — preserve the rationale and examples from the design session.
- [Use cases](Docs/USE_CASES.md) — Hardware Revival, cross-environment data.
- [JSLinq / JS AjisFS integration](Docs/JSLINQ_AJISFS_INTEGRATION.md) — source-based assessment of in-memory LINQ, async streams, disk-index pushdown and resource cleanup.
- [JSignalR optional integration](Docs/JSIGNALR_INTEGRATION.md) — Node SignalR-compatible server, AJIS revision notifications, protocol boundaries and hardening review.
- [Compatibility tests to write](Docs/COMPATIBILITY_TESTS.md).

**Earlier discussion:** [../Ajis/DESIGN_NOTES.md](../Ajis/DESIGN_NOTES.md), captured September 2026, is retained untouched. It includes ideas on profiles, large-data processing, transport variants, security, A2FS, tooling and testing. Those ideas remain input to the review, not automatically accepted normative requirements. Note that it assumes a future separate A2 repository; the current decision is **to develop .NET Backpack inside Toolbox**.

## Existing implementations to compare

- [Ajis.Dotnet (AJIS 1 family)](https://github.com/afrowaveltd/Ajis.Dotnet), default branch `master`.
- [AJIS_ATP (C implementation and format work)](https://github.com/afrowaveltd/AJIS_ATP), default branch `main`.
- [Toolbox](https://github.com/afrowaveltd/Toolbox), default branch `master`.

## Design-only integration (2026-12-03)

The design records from PR #2 are now preserved on master. No empty
project, solution entry, SDK or workflow change is carried forward.
.NET 11 is a historical design direction, to be verified before an
implementation is created; the existing Toolbox remains .NET 10.
Backpack is the historical working name, not a final package naming
decision (Suitcase is also in the roadmap). The original Czech design
session is preserved as historical evidence, not as a new translation.
See [implementation status](IMPLEMENTATION_STATUS.md).

## Next work

1. Verify the AJIS 1 behavior against actual tests, not only historical roadmap prose.
2. Reduce the design to a minimal formal grammar, unambiguous streaming fixtures and versioned wire contract.
3. Establish conformance tests for **round-trip preservation** and JSON-compatible basic usage.
4. Design C# objects and serializers from the grammar (not vice versa).
5. Implement incrementally with a small executable slice and test each invariant.

Do not promote examples from the discussion to normative grammar without a specific decision and test case.
