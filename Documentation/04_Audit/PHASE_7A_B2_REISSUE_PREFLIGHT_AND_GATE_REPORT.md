# LAST SIGNAL — PHASE 7A B2 OWNER ACCEPTANCE AND REISSUE PREFLIGHT GATE REPORT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B2-REISSUE-GATE-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Authority | Owner decisions D7 (ACCEPT) and D8 (AUTHORIZE reissue), 4 December 2026 |
| Scope | Read-only preflight for the controlled reissue of `TEC-02` and `TEC-06` |
| Status | **PASS — REISSUE AUTHORIZED** |
| Classification | Internal competition record |

## 1. Purpose

This report records the mandatory read-only preflight performed before the D8
controlled dataset reissue. It confirms that the authoritative dataset, the B2
evidence, the decision record and the change-control conventions support the
reissue of exactly two rows: `TEC-02` and `TEC-06`.

No dataset, runtime, scene, prefab, assembly or content file was modified during
this preflight. The only authoritative record written before the reissue was the
transcription of the owner's D7/D8 instruction into
`PHASE_7A_OWNER_DECISION_RECORD.md` v1.1. The pre-reissue rollback archive and
the visible v1.0 superseded copy were also created as preservation actions;
neither changed dataset content.

## 2. Preflight checklist

| # | Requirement | Result | Evidence |
|---:|---|---|---|
| 1 | Inspect the current authoritative dataset JSON and CSV | **PASS** | `Evidence/Master/REQUIREMENT_DATASET.json` and `.csv` read and parsed |
| 2 | Confirm both represent the same 329 requirements | **PASS** | 329 JSON rows, 329 CSV rows, identical ID order, 329 x 15 field parity, 0 mismatches |
| 3 | Inspect the B2 reports and evidence | **PASS** | B2 gate, implementation, traceability, test matrix, evidence index and `Evidence/Phase7A/` reviewed |
| 4 | Confirm D7 and D8 are recorded in the project decision records | **PASS after transcription** | Owner instruction dated 4 December 2026; D7/D8 transcribed into `PHASE_7A_OWNER_DECISION_RECORD.md` v1.1 before the dataset edit; v1.0 retained |
| 5 | Confirm `TEC-02` and `TEC-06` are still `PARTIALLY_IMPLEMENTED` | **PASS** | Both rows confirmed `PARTIALLY_IMPLEMENTED` in v1.1 immediately before reissue |
| 6 | Confirm the executed B2 evidence supports acceptance of both rows | **PASS** | See §4; all named executed gates passed |
| 7 | Inspect schema, status vocabulary, versioning, change control and reissue procedure | **PASS** | See §5; existing v1.0 -> v1.1 convention reused |
| 8 | Confirm the B1 authoritative rows and unrelated requirements are intact | **PASS** | All four B1 rows `VERIFIED_COMPLETE`; 327 non-B2 rows unchanged in v1.1 |

## 3. Pre-reissue authoritative state

| Field | Value |
|---|---|
| Dataset version | 1.1 |
| Total rows | 329 |
| JSON SHA-256 | `52af6583c28aad7811d53a12fe76a7e749bc0bc4c74831246002951fb649dc2b` |
| CSV SHA-256 | `47f9fc9f36baaab0a055803d4ab32e24a5675c3fb634c403d5e155f7c56dccf8` |
| JSON size / lines | 226,807 bytes / 5,664 lines |
| CSV size / lines | 131,971 bytes / 330 lines |
| `VERIFIED_COMPLETE` | 40 |
| `PARTIALLY_IMPLEMENTED` | 96 |
| Other statuses | 193 across six remaining vocabulary values |
| B1 authoritative rows | `TUL-01`, `TEC-04`, `MIS-32`, `TEC-01` — all `VERIFIED_COMPLETE` |
| B2 target rows | `TEC-02`, `TEC-06` — both `PARTIALLY_IMPLEMENTED` |

The JSON and CSV were confirmed to be the same 329 requirements in the same
order before any edit. Both are canonical; neither is a derived afterthought.

## 4. B2 evidence acceptance check

### 4.1 `TEC-02` — typed event bus

| Check | Executed result | Evidence |
|---|---|---|
| Typed bus implementation | `GameEventBus` with 27 immutable `readonly struct` payloads | `PHASE_7A_B2_IMPLEMENTATION_REPORT.md`; source at `Assets/_Project/Scripts/Core/` |
| Producer/consumer migration | Inventory, missions, survival, tools, crafting, storage, settings, notifications, UI | Implementation report and traceability |
| Subscription lifecycle | `IDisposable` token; idempotent unsubscribe/dispose; snapshot dispatch; one-failure isolation | Source and code review |
| Event-bus tests | 5 / 5 passed | `PHASE_7A_B2_EDITMODE_TEST_RESULTS.xml` |
| EditMode regression | 79 / 79 passed | Same XML |
| PlayMode regression | 30 / 30 passed with rendering enabled | `PHASE_7A_B2_PLAYMODE_TEST_RESULTS.xml` |
| Built-player smoke | 97 / 97 passed, exit 0 | `PHASE_7A_B2_BUILT_PLAYER_SMOKE.log` |

The five event-bus tests are
`EventBus_DeliversOnlyTheMatchingTypedPayload`,
`EventBus_UnsubscribeAndDisposeStopDelivery`,
`EventBus_OneFailingHandlerDoesNotBlockTheRest`,
`EventBus_InventoryAddPublishesTypedCrossSystemEvent` and
`EventBus_InventoryEventDrivesMissionObjectiveWithoutDirectReference`.
The last test exercises a real inventory-to-mission path without a direct
reference.

### 4.2 `TEC-06` — §L.1.1 folder and assembly structure

| Check | Executed result | Evidence |
|---|---|---|
| Required folder tree | Present; legacy roots gone | `FolderAudit_RequiredTreeExistsAndLegacyRootsAreGone` |
| Runtime script placement | All runtime scripts in their assembly folder | `FolderAudit_AllRuntimeScriptsLiveInTheirAssemblyFolder` |
| Assembly boundaries | Six runtime assemblies plus `NexusForge.Editor`; split test assemblies | `FolderAudit_AssemblyDefinitionsMatchTheBoundaryTable` |
| Content placement | Content types in their target data folders | `FolderAudit_ContentTypesLiveInTheirTargetDataFolders` |
| Folder/assembly tests | 4 / 4 passed | `PHASE_7A_B2_EDITMODE_TEST_RESULTS.xml` |
| Missing scripts | 0 in all five scenes | `PHASE_7A_B2_DIAGNOSTICS.txt` |
| Multitool targets | 4 / 4 valid, five live and five serialized components each | `PHASE_7A_B2_DEEP_DIAGNOSTICS.txt` |
| Scene content diff | PASS; 116,333 non-target objects digest-identical | `PHASE_7A_B2_SCENE_REPAIR_DIFF.txt` |
| GUID preservation | 106/106 pre-B2 `.cs` GUIDs; 68/68 prefab GUIDs | `PHASE_7A_B2_PROTECTED_SOURCE_VERIFICATION.txt` |

### 4.3 Regression and preservation

| Check | Executed result | Evidence |
|---|---|---|
| Phase 6 validation | 156 / 156 passed, 0 failed | `PHASE_7A_B2_PHASE6_VALIDATION_REPORT.txt` |
| macOS development build | Succeeded; 0 errors, 1 audited warning | `PHASE_7A_B2_MACOS_BUILD_REPORT.json` |
| Phase 4/5/6 asset preservation | Data, material and prefab hashes matched | `PHASE_7A_B2_PROTECTED_SOURCE_VERIFICATION.txt` |
| Protected documents | Story Bible v1.5, Production Bible v1.3 and official asset register hashes matched | Same verification file |
| B2 evidence manifest | 533 entries, all verified at freeze | `PHASE_7A_B2_SHA256_MANIFEST.txt` |

The single build warning is the Intel macOS x86_64 deprecation notice. The
evidence is macOS x86_64 development only. No Windows, RTX 5050, true-4K or
human-playthrough claim is made.

## 5. Dataset schema and change-control preflight

| Item | Observed convention |
|---|---|
| Canonical JSON | `Evidence/Master/REQUIREMENT_DATASET.json` |
| Canonical CSV | `Evidence/Master/REQUIREMENT_DATASET.csv` |
| Version metadata | Top-level `datasetVersion`, `supersedes`, `reissued`, `reissueAuthority` |
| Status vocabulary | Eight fixed values; both targets use `PARTIALLY_IMPLEMENTED` -> `VERIFIED_COMPLETE` |
| Per-row reissue metadata | `history`, `reissued`, `reissueAuthority` |
| Historical archive | `Evidence/Master/Archive/REQUIREMENT_DATASET_v<version>_<date>.json` / `.csv` |
| Change scope | Only authorized rows may change; all other rows byte/field preserved |
| CSV relationship | Flat export of the same rows and fields, same order |
| B1 precedent | v1.0 -> v1.1 with four rows, 325 unchanged, archived v1.0 |

The D8 reissue follows the established v1.0 -> v1.1 procedure. The next version
is **1.2**, superseding **1.1**. The v1.1 JSON and CSV were archived
byte-for-byte before the edit.

## 6. Preflight gate decision

**PASS.** The dataset, evidence and authority support the controlled reissue of
`TEC-02` and `TEC-06` only. No blocker was found.

| Gate | State |
|---|---|
| Owner acceptance D7 | Recorded and effective |
| Owner reissue authorization D8 | Recorded and effective |
| B2 evidence sufficiency | Pass |
| Dataset integrity before edit | Pass |
| B1 preservation before edit | Pass |
| Versioning/change-control readiness | Pass |
| Rollback archive | Created and verified before edit |

## 7. Boundaries

This preflight does not authorize B3, B4, B5, B6, B7, Phase 7B, 7C, 8, 9 or 10.
It does not authorize runtime, scene, prefab, assembly, asset, content-catalogue,
Bible, register or canon changes. It authorizes only the two-row dataset reissue
and its audit records.
