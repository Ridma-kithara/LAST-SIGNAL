# Defects and gaps

Nothing here is softened. Each item is carried in the D25 production record
(`Documentation/07_D25_Production/D25_DEFECT_REGISTER.md`); the D24 register is preserved.

## Open defects

| ID | Severity | Item | State |
|---|---|---|---|
| D25-D01 | High | No voice performance for any line; dialogue is subtitle-led | Open — owner must supply cast and recordings |
| D25-D02 | High | No composed score, no final mix | Open — owner |
| D25-D03 | High | C01-A and C10 are library clips with no automatic trigger; no character performance inside any clip | Open — presentation design |
| D25-D04 | High | Characters share one topology; no unique sculpts or scanned likeness | Open — documented as a production gap |
| D25-D05 | Medium | Windows and Apple Silicon builds never launched | Open — no host available |
| D25-D06 | Medium | macOS builds unsigned and unnotarised | Open — no signing material |
| D25-D07 | Medium | `GOV-09` Military Radio not purchased; in-house prop only | Open — owner action |
| D25-D08 | Medium | Island scene runs 32.5 fps at 2304×1440 on the 2019 Intel host | Accepted for this release |
| D25-D09 | Low | No full key-rebinding screen | Accepted; sensitivity and invert only |
| D25-D10 | Low | Mission variety carried by stations/items/dialogue, not bespoke geometry | Accepted |
| D25-D11 | Low | Menu diorama is a purpose-built low-cost scene, not the playable island | Accepted, labelled |
| D25-D12 | Low | D24 menu-composition check is timing-sensitive (one flake, passed on re-run) | Open — test robustness |
| D25-D13 | Disclosed | M20.1 bonded-copy route cannot raise `evidence_full` in normal play; Handover unavailable | Canon gap, disclosed |

## Fixed in the D25 gameplay pass

| ID | Was | Fix |
|---|---|---|
| D25-D14 | Loading was synchronous and could appear to freeze | Asynchronous load with milestone progress, input gate and no-double-load guard |
| D25-D15 | Stale persisted "skip intros" hid the three idents | Session-only skip override plus a build stamp that shows idents once per update |
| D25-D16 | No player attack or enemy health | `PlayerCombat` and `CombatEnemy`; wards can be guarded, dodged, staggered and driven off |
| D25-D17 | One volume slider only | Master / Music / Sound Effects / Ambience buses, persisted |
| D25-D18 | No controls reference | CONTROLS menu page and in-game F1 card |

Combat is deliberately melee-only. Rowan uses the pry bar and field cutter; there is no
player firearm and no supernatural ability. Wardens are driven off rather than killed, so
no mission flag changes and no ending is altered.

## Verification gaps

- Assertion-based checks, not human acceptance testing of every mission branch.
- No full human M1–M30 + D12 playthrough; the built-player walkthrough drives the chain.
- Windows x64 and Apple Silicon were built and manifested, never launched.
- The cast lineup proves silhouette variety, not hero-character quality.

## What is genuinely finished

- Startup idents, skip logic and no-replay rule; emblem → title → menu sequence.
- Realtime menu with working navigation on mouse, keyboard and controller.
- Campaign entry, M1 objective presentation, save/Continue.
- The full M1–M30 + D12 chain completing 31/31.
- Endings resolving with title cards and credits; precedence preserved.
- Release integrity: 435/435 D25 build tree, 436/436 preserved D24 distribution,
  316/316 preserved D23 baseline.

Full record: `Documentation/07_D25_Production/D25_DEFECT_REGISTER.md`.
