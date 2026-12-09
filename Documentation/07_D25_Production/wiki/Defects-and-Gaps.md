# Defects and gaps

Nothing here is softened. Each item is carried in the D25 production record (D24 audit preserved) with the same
wording.

## Open defects

| ID | Severity | Item | State |
|---|---|---|---|
| D24-D01 | High | No voice performance for any line; dialogue is subtitle-led | Open — owner must supply cast and recordings |
| D24-D02 | High | No composed score, no final mix | Open — owner |
| D24-D03 | High | C01-A cockpit prelude and C03–C10 / C16–C18 cinematics missing | Open — sets, performance and voice missing |
| D24-D04 | High | Characters share one topology; no unique sculpts or scanned likeness | Open — documented as a production gap |
| D24-D05 | Medium | Windows and Apple Silicon builds never launched | Open — no host available |
| D24-D06 | Medium | macOS builds unsigned and unnotarised | Open — no signing material |
| D24-D07 | Medium | `GOV-09` Military Radio not purchased; CC0 stand-in in place | Open — owner action |
| D24-D08 | Medium | Island scene runs 32.5 fps at 2304×1440 on the 2019 Intel host | Accepted for this release |
| D24-D09 | Low | No full key-rebinding screen | Accepted; sensitivity and invert only |
| D24-D10 | Low | Mission variety carried by stations/items/dialogue, not bespoke geometry | Accepted |
| D24-D11 | Low | Menu diorama is a purpose-built low-cost scene, not the playable island | Accepted, labelled |

## Verification gaps

- Assertion-based checks, not human acceptance testing of every mission branch.
- No full M1–M30 narrative playthrough in D25.
- The D24 character lineup proves silhouette variety, not hero-character quality.

## What is genuinely finished

- Startup idents, skip logic and no-replay rule.
- Realtime menu with working navigation on mouse, keyboard and controller.
- Campaign entry, M1 objective presentation, save/Continue.
- The full M1–M30 chain completing 30/30.
- Endings resolving with title cards and credits.
- Release integrity: 436/436 distribution, 316/316 preserved D23 baseline, 63/63
  evidence. The 942-entry build-tree manifest is kept as the builder's record; 506 debug
  entries from the original tree were not carried into the consolidated release.

Full record: [`D24_DEFECT_REGISTER_v1.0.md`](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_DEFECT_REGISTER_v1.0.md)
