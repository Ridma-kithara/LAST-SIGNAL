# LAST SIGNAL — PHASE 7A B3 DATASET STATUS CHANGE PROPOSAL

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B3-PROPOSAL-001 |
| Version | 1.1 |
| Date of record | 4 December 2026 |
| Status | **FIVE-ROW PACKAGE ACCEPTED AND APPLIED AS DATASET v1.3 UNDER D15 — PUBLICATION ROWS NOT APPLIED** |
| Authority | D14 (proposal preparation); D15 (B3 acceptance and five-row reissue), 4 December 2026 |
| Scope | Applied reissue of `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06`; separate assessment of `GOV-10`/`GOV-11` |
| Classification | Internal competition record |

**Revision note (v1.1, 4 December 2026).** The owner accepted B3 and authorized
the five-row reissue under D15. The five proposed changes in §3 were applied as
dataset v1.3; the §5.1 counts and §6 mechanics were executed. The publication
rows in §4 were **not** applied. The original proposal body is retained below;
the disposition in §10 and the D15 owner decision record control the current
state.

## 1. Decision requested

D14 authorized the preparation of proposed status changes but **not** a dataset
reissue. The owner subsequently accepted B3 and authorized the five-row package
as D15. This document is retained as the controlling change specification for
that reissue and as the historical proposal for the publication rows.

The owner is asked to decide:

1. **B3 five-row package** — accept or reject the B3 implementation and, if
   accepted, authorize a controlled reissue of `GOV-08`, `TUL-13`, `TUL-14`,
   `TUL-15` and `TUL-06` from `PARTIALLY_IMPLEMENTED` to `VERIFIED_COMPLETE`.
2. **Publication rows** — decide separately whether `GOV-10` and `GOV-11` are
   reissued from `REQUIRES_OWNER_APPROVAL` to `VERIFIED_COMPLETE` on the D9/D10
   publication evidence.
3. **Dependency consistency** — if only the five B3 rows are reissued, decide
   whether `GOV-08` may be authoritative while its declared dependency `GOV-11`
   remains `REQUIRES_OWNER_APPROVAL`. The cleaner option is to decide the two
   publication rows in the same review.

The five-row package was subsequently authorized and applied under D15
(4 December 2026). The original proposal did not invent a decision identifier.

## 2. Pre-reissue state (v1.2)

| Row | Phase | Current status | Acceptance criterion |
|---|---|---|---|
| `GOV-08` | 7A | `PARTIALLY_IMPLEMENTED` | Each official prefab is placed in at least one playable scene, exercised by an interaction or mission, and captured in the built player. |
| `TUL-13` | 7A | `PARTIALLY_IMPLEMENTED` | Crate is placed, searchable and save-aware in a playable scene. |
| `TUL-14` | 7A | `PARTIALLY_IMPLEMENTED` | Cable is placed, spliced and save-aware in a playable scene. |
| `TUL-15` | 7A | `PARTIALLY_IMPLEMENTED` | Bridge is placed, traversable and weight-tested in a playable scene. |
| `TUL-06` | 7A | `PARTIALLY_IMPLEMENTED` | Splice kit repairs cables with a consumable and condition cost. |
| `GOV-10` | OWNER | `REQUIRES_OWNER_APPROVAL` | Owner signs the correction; v1.4 carries the approved paragraph and a change-log entry; v1.3 remains byte-identical. |
| `GOV-11` | OWNER | `REQUIRES_OWNER_APPROVAL` | Register is reissued with 3 acquired + 1 blocked, or a signed supersession note is added; hashes and licence rows reconcile. |

## 3. Five-row B3 reissue (applied under D15)

### 3.1 `GOV-08`

**Current status:** `PARTIALLY_IMPLEMENTED`
**Proposed status:** `VERIFIED_COMPLETE`
**Proposed gap:** empty

**Proposed evidence:**

> B3: Wooden Crate, Power Cable and Bridge retain `ACQUIRED_AND_VERIFIED` provenance, hashes and hardened wrapper prefabs (`PROV_Wooden_Crate`, `PROV_Power_Cable`, `PROV_Bridge`; Phase 1 completion report; Phase 3 91/91 validation). The official wrappers are now connected instances in the playable `Island_Phase6` scene: `OFFICIAL_Crate_Camp` (`SearchableCrate`), `OFFICIAL_Cable_Camp` and relay cables A/B (`SpliceableCable`), and `STR_Bridge_Stream` (with `BridgeTraversal` on its `B3_BridgeTrigger` child). The B3 scene audit records `prefab=Connected` for each; PlayMode and built-player tests exercise all three assets; captures `PHASE_7A_B3_CRATE.png`, `PHASE_7A_B3_CABLE.png` and `PHASE_7A_B3_BRIDGE.png`; built-player smoke 117/117; scene SHA-256 `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f`. Evidence: `PHASE_7A_B3_IMPLEMENTATION_REPORT.md`, `PHASE_7A_B3_TRACEABILITY.md`, `PHASE_7A_B3_TEST_MATRIX_AND_RESULTS.md`, `PHASE_7A_B3_SCENE_AUDIT.txt`, `PHASE_7A_B3_BUILT_PLAYER_SMOKE.log`.

### 3.2 `TUL-13`

**Current status:** `PARTIALLY_IMPLEMENTED`
**Proposed status:** `VERIFIED_COMPLETE`
**Proposed gap:** empty

**Proposed evidence:**

> B3: `OFFICIAL_Crate_Camp` is a connected instance of the hardened `PRP_Crate_Wooden_A` wrapper at `(-3.200, 2.050, -56.500)` in the playable `Island_Phase6` scene. `SearchableCrate` replaces the event-only `SimpleInteractable` and provides a one-shot `Search crate` interaction that grants `splice_kit x1`, `cloth x2` and `bandage x1`, refuses a full pack before granting anything, marks the crate searched and persists `b3.crate.camp.searched` through the existing campaign save block. EditMode `Crate_*` tests, PlayMode scene/save tests and built-player crate checks pass; capture `PHASE_7A_B3_CRATE.png`. Evidence: `PHASE_7A_B3_IMPLEMENTATION_REPORT.md`, `PHASE_7A_B3_TRACEABILITY.md`, `PHASE_7A_B3_TEST_MATRIX_AND_RESULTS.md`, `PHASE_7A_B3_EDITMODE_TEST_RESULTS.xml`, `PHASE_7A_B3_PLAYMODE_TEST_RESULTS.xml`, `PHASE_7A_B3_BUILT_PLAYER_SMOKE.log`.

### 3.3 `TUL-14`

**Current status:** `PARTIALLY_IMPLEMENTED`
**Proposed status:** `VERIFIED_COMPLETE`
**Proposed gap:** empty

**Proposed evidence:**

> B3: `OFFICIAL_Cable_Camp` and relay cables A/B are connected instances of the hardened `PRP_Cable_Power_A` wrapper in the playable `Island_Phase6` scene. `SpliceableCable` replaces the event-only `SimpleInteractable`; a splice requires an owned, unbroken multitool and one `splice_kit`, consumes the kit, applies a 6-condition cost at camp and 8 at each relay, refuses a second splice, and persists `b3.cable.camp.spliced`, `b3.cable.relay_a.spliced` and `b3.cable.relay_b.spliced`. EditMode `Cable_*` tests, PlayMode scene/save tests and built-player splice/kit/condition checks pass; capture `PHASE_7A_B3_CABLE.png`. Evidence: `PHASE_7A_B3_IMPLEMENTATION_REPORT.md`, `PHASE_7A_B3_TRACEABILITY.md`, `PHASE_7A_B3_TEST_MATRIX_AND_RESULTS.md`, `PHASE_7A_B3_EDITMODE_TEST_RESULTS.xml`, `PHASE_7A_B3_PLAYMODE_TEST_RESULTS.xml`, `PHASE_7A_B3_BUILT_PLAYER_SMOKE.log`.

### 3.4 `TUL-15`

**Current status:** `PARTIALLY_IMPLEMENTED`
**Proposed status:** `VERIFIED_COMPLETE`
**Proposed gap:** empty

**Proposed evidence:**

> B3: `STR_Bridge_Stream` is a connected instance of the hardened `STR_Bridge_Kakoyto_A` wrapper at `(0.000, 1.900, -46.000)` in the playable `Island_Phase6` scene. `BridgeTraversal` on the `B3_BridgeTrigger` child enforces a 35 kg load limit over the intact deck MeshCollider, refuses heavier loads with feedback, sets `b3.bridge.stream.crossed` on a legal crossing and requests an auto-save. The PlayMode physical-crossing test walks the real deck and the built-player smoke exercises the bridge; capture `PHASE_7A_B3_BRIDGE.png`. Evidence: `PHASE_7A_B3_IMPLEMENTATION_REPORT.md`, `PHASE_7A_B3_TRACEABILITY.md`, `PHASE_7A_B3_TEST_MATRIX_AND_RESULTS.md`, `PHASE_7A_B3_EDITMODE_TEST_RESULTS.xml`, `PHASE_7A_B3_PLAYMODE_TEST_RESULTS.xml`, `PHASE_7A_B3_BUILT_PLAYER_SMOKE.log`.

### 3.5 `TUL-06`

**Current status:** `PARTIALLY_IMPLEMENTED`
**Proposed status:** `VERIFIED_COMPLETE`
**Proposed gap:** empty

**Proposed evidence:**

> B3: `splice_kit` is an authored `Tool` item (display name `Splice kit`, stack cap 3, 0.3 kg, belt-eligible, droppable) in `Phase6Content` and the Phase 6 content catalogue. Two authored pickups (`P6_PICKUP_splice_kit_camp`, `P6_PICKUP_splice_kit_relay`) and one crate loot entry supply it. `SpliceableCable` consumes one kit and applies the multitool condition cost only after every precondition passes; a second splice cannot consume a second kit. EditMode content/cable tests, Phase 6 validation item/pickup checks and built-player kit-delivery/consumption checks pass. Evidence: `PHASE_7A_B3_IMPLEMENTATION_REPORT.md`, `PHASE_7A_B3_TRACEABILITY.md`, `PHASE_7A_B3_TEST_MATRIX_AND_RESULTS.md`, `PHASE_7A_B3_EDITMODE_TEST_RESULTS.xml`, `PHASE_7A_B3_BUILT_PLAYER_SMOKE.log`, `PHASE_7A_B3_PHASE6_VALIDATION_REPORT.txt`.

## 4. Publication rows — separate proposal (not applied)

These rows are **not** part of the five-row B3 package. They are included because
D14 permits a proposal where the publication evidence satisfies them, and because
`GOV-08` declares `GOV-11` as a dependency.

### 4.1 `GOV-10`

**Current status:** `REQUIRES_OWNER_APPROVAL`
**Proposed status:** `VERIFIED_COMPLETE`
**Proposed gap:** empty

**Proposed evidence:**

> D9: Production Bible §A.6.2 correction published as `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md`; §A.6.2 carries the approved correction and §A.10.3 records CH-005; SHA-256 `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0`; v1.3 preserved byte-for-byte at `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624`; diff evidence `PHASE_7A_B3_PB_V1.4_DIFF.txt`. Evidence: `PHASE_7A_B3_ENTRY_GATE_AND_PUBLICATION_REPORT.md`, `PHASE_7A_OWNER_DECISION_RECORD_v1.2_D9-D14.md`.

### 4.2 `GOV-11`

**Current status:** `REQUIRES_OWNER_APPROVAL`
**Proposed status:** `VERIFIED_COMPLETE`
**Proposed gap:** empty

**Proposed evidence:**

> D10: `Documentation/Assets/GAMORA_Official_Asset_Register_v1.1.md` published; records Wooden Crate, Power Cable and Bridge as `ACQUIRED_AND_VERIFIED`, imported, hardened and integrated; Military Radio `PAID_NOT_ACQUIRED` / `NOT_IMPORTED`; Poly Haven field radio as a non-official prototype; v1.0 preserved byte-for-byte at `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e`; register SHA-256 `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8`. Evidence: `PHASE_7A_B3_ENTRY_GATE_AND_PUBLICATION_REPORT.md`, `PHASE_7A_OWNER_DECISION_RECORD_v1.2_D9-D14.md`.

## 5. Count impact (as proposed and validated)

### 5.1 Five-row B3 package only

| Status | Current v1.2 | After five-row reissue | Delta |
|---|---:|---:|---:|
| `VERIFIED_COMPLETE` | 42 | **47** | +5 |
| `PARTIALLY_IMPLEMENTED` | 94 | **89** | -5 |
| `NOT_IMPLEMENTED` | 159 | 159 | 0 |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 | 24 | 0 |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 | 2 | 0 |
| `BLOCKED` | 4 | 4 | 0 |
| `REQUIRES_OWNER_APPROVAL` | 3 | 3 | 0 |
| `SOURCE_NOT_AVAILABLE` | 1 | 1 | 0 |
| **Total** | **329** | **329** | **0** |

Phase 7A after the five-row reissue: **11/45 `VERIFIED_COMPLETE`**, 8 partial,
26 not implemented. Phase 7A would still not be complete.

### 5.2 Five B3 rows plus `GOV-10`/`GOV-11`

| Status | Current v1.2 | After seven-row reissue | Delta |
|---|---:|---:|---:|
| `VERIFIED_COMPLETE` | 42 | **49** | +7 |
| `PARTIALLY_IMPLEMENTED` | 94 | **89** | -5 |
| `REQUIRES_OWNER_APPROVAL` | 3 | **1** | -2 |
| Other statuses | 190 | 190 | 0 |
| **Total** | **329** | **329** | **0** |

Phase 7A remains **11/45** because `GOV-10` and `GOV-11` are phase `OWNER`, not
phase `7A`. The overall `VERIFIED_COMPLETE` count becomes 49.

## 6. Reissue mechanics executed under D15

The owner authorized the five-row reissue under D15. The controlled procedure
was:

1. Record the owner decision identifier and date.
2. Archive dataset v1.2 JSON and CSV byte-for-byte under
   `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.2_<date>.json` and `.csv`.
3. Change only the authorized rows: `status`, `evidence`, `gap`, `history`,
   `reissued` and `reissueAuthority`. Do not change IDs, titles, domains, phases,
   priorities, dependencies, acceptance criteria or test fields.
4. Append a `history` entry to each changed row preserving its exact v1.2 status,
   evidence and gap.
5. Regenerate the CSV from the JSON with identical row order and 15-field parity.
6. Recompute JSON and CSV SHA-256 hashes and record them in
   `PHASE_7A_DATASET_VERSION_AND_HASH_RECORD.md`.
7. Verify 329 rows, 329 unique IDs, JSON/CSV parity, status counts, and that only
   the authorized rows changed.
8. Update `PHASE_7A_GATE_STATUS.md`, `PHASE_7A_PROGRESS_SUMMARY.md`,
   `PHASE_7A_OWNER_REVIEW_STOP.md` and the B3 traceability/proposal disposition.
9. Generate a new evidence manifest and re-verify the protected-source hashes.
10. Do not treat the reissue as Phase 7A completion; B4–B7 and later phases remain
    open.

## 7. Conditions and cautions (post-D15 state)

| Condition | State |
|---|---|
| B3 implementation verified | Yes — 86/86 EditMode, 33/33 PlayMode, 167/167 Phase 6, 117/117 smoke |
| Owner acceptance of B3 | **ACCEPTED (D15)**, with the documented rollback qualification |
| Dataset reissue authorized | **Yes — D15, exactly five rows** |
| Dataset v1.2 byte-identical | **Yes — preserved in the v1.2 archive** |
| Dataset v1.3 | **Authoritative; five-row reissue applied and validated** |
| `GOV-10`/`GOV-11` publication evidence complete | Yes, but reissue remains a separate owner decision; **not applied** |
| `GOV-08` dependency `GOV-11` | `GOV-11` remains `REQUIRES_OWNER_APPROVAL`; D15 records an owner-authorized exception, not a closed dependency |
| B4/B5 prerequisites | Absent; B4/B5 remain closed and were not reissued |
| B7 | Not complete; no completion claim added |
| Phase 7A completion | Not claimed; **11/45** after the five-row reissue, still incomplete |

## 8. Application statement (D15)

The five-row package in §3 was applied as dataset v1.3. The v1.2 files are
preserved byte-for-byte and remain the historical pre-reissue state:

| File | SHA-256 | Rows | State |
|---|---|---:|---|
| `Documentation/04_Audit/Evidence/Master/Archive/REQUIREMENT_DATASET_v1.2_20261204.json` | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` | 329 | Archived v1.2 |
| `Documentation/04_Audit/Evidence/Master/Archive/REQUIREMENT_DATASET_v1.2_20261204.csv` | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` | 329 | Archived v1.2 |
| `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` | `6256c0ed1b044f71a58eb62886769ec4e90cac2522191cf9517b46568bff0356` | 329 | **Authoritative v1.3** |
| `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.csv` | `bd2fb69afe38b73138f8770973ab1752c283dff572ca6193059f2a4df3cb01a2` | 329 | **Authoritative v1.3** |

The five B3 rows are `VERIFIED_COMPLETE` in v1.3. `GOV-10` and `GOV-11` remain
`REQUIRES_OWNER_APPROVAL` and were **not** applied. Phase 7A is **11/45
authoritative `VERIFIED_COMPLETE`, 34/45 open**, and remains incomplete.

The publication rows in §4 require a separate explicit owner decision; see
`PHASE_7A_GOV_10_GOV_11_PUBLICATION_RECOMMENDATION.md`.

## 9. Owner decision block (completed by D15 for the five-row package)

| Decision | Options | Recorded choice |
|---|---|---|
| B3 implementation | Accept / Reject | **Accept (D15)** |
| Five-row B3 reissue | Authorize / Hold | **Authorize (D15)** |
| `GOV-10`/`GOV-11` reissue | Authorize / Hold / Separate decision | **Separate review; not applied (D15)** |
| Reissue decision identifier and date | — | **D15, 4 December 2026** |
| Signature | — | **Owner, RK VANTAGE GAMES; recorded in `PHASE_7A_OWNER_DECISION_RECORD_v1.3_D15.md`** |

## 10. Disposition (D15)

| Item | Result |
|---|---|
| B3 implementation and evidence | **ACCEPTED** with the documented rollback qualification |
| Five-row change specification | **APPLIED** exactly as §3 |
| Dataset version | **1.3** |
| Rows changed | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` |
| Rows unchanged | 324 of 329 |
| Overall `VERIFIED_COMPLETE` | 47 of 329 |
| Phase 7A | **11/45**, still incomplete |
| `GOV-10`/`GOV-11` | **Not applied**; both remain `REQUIRES_OWNER_APPROVAL` |
| Validation | `Evidence/Phase7A/PHASE_7A_B3_REISSUE_VALIDATION.txt` — all checks passed |
| Reissue report | `PHASE_7A_B3_REISSUE_REPORT.md` |
| Owner record | `PHASE_7A_OWNER_DECISION_RECORD_v1.3_D15.md` |
| Current-state manifest | `Evidence/Phase7A/PHASE_7A_B3_REISSUE_SHA256_MANIFEST.txt` |

No dataset row outside the five listed rows is authorized to change by this
decision.

