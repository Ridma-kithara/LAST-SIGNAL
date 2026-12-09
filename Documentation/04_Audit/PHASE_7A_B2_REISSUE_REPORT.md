# LAST SIGNAL — PHASE 7A B2 CONTROLLED DATASET REISSUE REPORT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B2-REISSUE-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Authority | Owner decisions D7 (ACCEPT) and D8 (AUTHORIZE reissue), 4 December 2026 |
| Scope | Controlled reissue of `TEC-02` and `TEC-06` only |
| Status | **EXECUTED — AUTHORITATIVE DATASET v1.2** |
| Classification | Internal competition record |

## 1. Outcome

D7 is recorded as **ACCEPT**. D8 is recorded as **AUTHORIZED** and has been
executed as a controlled two-row reissue.

The two B2 rows are now authoritative `VERIFIED_COMPLETE` in dataset **v1.2**:

- `TEC-02` — typed event bus.
- `TEC-06` — §L.1.1 folder and assembly structure.

The four B1 rows remain authoritative and unchanged:

- `TUL-01`
- `TEC-04`
- `MIS-32` + `TEC-01` (joint delivery)

Dataset v1.2 contains 329 rows. Exactly two rows changed relative to v1.1;
327 rows are unchanged.

Phase 7A is now **6/45 authoritative `VERIFIED_COMPLETE`**, with **39/45 open**.
Phase 7A is **not complete**.

## 2. Pre-reissue state

| Field | Value |
|---|---|
| Dataset version | 1.1 |
| Total rows | 329 |
| JSON SHA-256 | `52af6583c28aad7811d53a12fe76a7e749bc0bc4c74831246002951fb649dc2b` |
| CSV SHA-256 | `47f9fc9f36baaab0a055803d4ab32e24a5675c3fb634c403d5e155f7c56dccf8` |
| `TEC-02` | `PARTIALLY_IMPLEMENTED` |
| `TEC-06` | `PARTIALLY_IMPLEMENTED` |
| `VERIFIED_COMPLETE` count | 40 |
| `PARTIALLY_IMPLEMENTED` count | 96 |

## 3. Rollback protection

### 3.1 Dedicated pre-reissue archive

A dedicated archive was created before any dataset or audit-document edit. It
contains the complete `Documentation/04_Audit` tree, Story Bible v1.5,
Production Bible v1.3 and the official asset register.

| Field | Value |
|---|---|
| Path | `_backups/phase7a_b2_reissue_pre_20261204_044415.tar.gz` |
| Created (UTC) | 2026-12-04 04:44:15Z |
| Entries | 281 |
| Size | 142,221,911 bytes |
| SHA-256 | `9195d0d804e6dfeee449521546258e182357fe705eeb0b7eea1622714344619b` |
| gzip integrity | `gzip -t` passed |
| Listing | Read and confirmed |
| Extraction check | Extracted to a temporary directory; all seven pre-edit target files matched their current SHA-256 exactly |

The archive was not exercised for rollback. Both earlier archives remain
preserved:

| Archive | SHA-256 |
|---|---|
| `_backups/phase7a_b1_pre_20261203_165116.tar.gz` | `1c9d140d4d75a1f4cb6a50ad5cfdbbccb589a5060f9f4166c117140af14c293e` |
| `_backups/phase7a_b2_pre_20261203_180529.tar.gz` | `aefac541e55e2e24f1dba2a4a7b4761b4465e2d9717a5d7cc3e60a1d05a88553` |
| `_backups/phase7a_b2_reissue_pre_20261204_044415.tar.gz` | `9195d0d804e6dfeee449521546258e182357fe705eeb0b7eea1622714344619b` |

### 3.2 Preserved v1.1 dataset

The v1.1 JSON and CSV were copied byte-for-byte before the reissue and verified
against the pre-reissue hashes:

| Artifact | Path | SHA-256 |
|---|---|---|
| v1.1 JSON archive | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.1_20261204.json` | `52af6583c28aad7811d53a12fe76a7e749bc0bc4c74831246002951fb649dc2b` |
| v1.1 CSV archive | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.1_20261204.csv` | `47f9fc9f36baaab0a055803d4ab32e24a5675c3fb634c403d5e155f7c56dccf8` |

The v1.0 archive remains untouched at
`Evidence/Master/Archive/REQUIREMENT_DATASET_v1.0_20261203.json` / `.csv`.

## 4. Controlled row changes

Only `TEC-02` and `TEC-06` were edited. For each row:

| Field | v1.1 | v1.2 |
|---|---|---|
| `status` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` |
| `evidence` | Pre-B2 ad hoc eventing / partial folder tree | B2 implementation, tests and evidence references |
| `gap` | Recorded gap | Cleared |
| `history` | Absent | One v1.1 snapshot preserving the exact prior status, evidence and gap |
| `reissued` | Absent | `2026-12-04` |
| `reissueAuthority` | Absent | `D7 ACCEPT; D8 controlled reissue (owner, 4 December 2026)` |

All other row fields were preserved exactly: ID, domain, title, phase, priority,
dependencies, acceptance criterion, test, tags, current, target and severity.

### 4.1 `TEC-02` evidence recorded

Typed `GameEventBus` with 27 immutable `readonly struct` payloads; producer and
consumer migration across inventory, missions, survival, tools, crafting,
storage, settings, notifications and UI; `IDisposable` subscription tokens,
snapshot dispatch and one-failure isolation; `MissionService` lifecycle
unsubscribe hardening.

Executed evidence: EditMode 79/79 including 5 event-bus tests, PlayMode 30/30,
built-player smoke 97/97, Phase 6 validation 156/156. References include
`PHASE_7A_B2_IMPLEMENTATION_REPORT.md`, `PHASE_7A_B2_TRACEABILITY.md`,
`PHASE_7A_B2_TEST_MATRIX_AND_RESULTS.md`,
`PHASE_7A_B2_EDITMODE_TEST_RESULTS.xml`, `PHASE_7A_B2_PLAYMODE_TEST_RESULTS.xml`
and `PHASE_7A_B2_BUILT_PLAYER_SMOKE.log`.

### 4.2 `TEC-06` evidence recorded

§L.1.1 folder tree with `Art`, `Animations`, `Audio`, `Data/*`, `Prefabs/*`,
`Scenes`, `Scripts/*`, `Settings/*` and `UI`; six runtime assemblies plus
`NexusForge.Editor`; split `NexusForge.Tests` and `NexusForge.Tests.PlayMode`;
62 runtime and 22 editor scripts plus 60 prefabs moved with `.meta` GUIDs
preserved; 4 folder/assembly audit tests.

Executed evidence: zero missing scripts in all five scenes; 4/4 multitool
targets valid; scene content diff PASS with 116,333 non-target objects
identical; EditMode 79/79, PlayMode 30/30, built-player smoke 97/97. References
include `PHASE_7A_B2_IMPLEMENTATION_REPORT.md`, `PHASE_7A_B2_TRACEABILITY.md`,
`PHASE_7A_B2_TEST_MATRIX_AND_RESULTS.md`,
`PHASE_7A_B2_EDITMODE_TEST_RESULTS.xml`, `PHASE_7A_B2_DIAGNOSTICS.txt`,
`PHASE_7A_B2_DEEP_DIAGNOSTICS.txt`, `PHASE_7A_B2_SCENE_REPAIR_DIFF.txt` and
`PHASE_7A_B2_PROTECTED_SOURCE_VERIFICATION.txt`.

## 5. Reissued dataset

| Artifact | Path | SHA-256 | Size | Lines |
|---|---|---|---:|---:|
| v1.2 JSON | `Evidence/Master/REQUIREMENT_DATASET.json` | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` | 229,210 bytes | 5,684 |
| v1.2 CSV | `Evidence/Master/REQUIREMENT_DATASET.csv` | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` | 133,415 bytes | 330 |

Top-level metadata:

| Field | Value |
|---|---|
| `datasetVersion` | `1.2` |
| `supersedes` | `1.1` |
| `reissued` | `4 December 2026` |
| `reissueAuthority` | Owner decisions D7 and D8, 4 December 2026: controlled reissue of TEC-02 and TEC-06 only. |
| `total` | 329 |

### 5.1 Counts

| Status | v1.1 | v1.2 | Change |
|---|---:|---:|---:|
| `VERIFIED_COMPLETE` | 40 | 42 | +2 |
| `PARTIALLY_IMPLEMENTED` | 96 | 94 | -2 |
| `NOT_IMPLEMENTED` | 159 | 159 | 0 |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 | 24 | 0 |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 | 2 | 0 |
| `BLOCKED` | 4 | 4 | 0 |
| `REQUIRES_OWNER_APPROVAL` | 3 | 3 | 0 |
| `SOURCE_NOT_AVAILABLE` | 1 | 1 | 0 |
| **Total** | **329** | **329** | **0** |

## 6. Preservation and parity verification

| Check | Result |
|---|---|
| JSON rows before / after | 329 / 329 |
| CSV rows before / after | 329 / 329 |
| Row order preserved | Pass |
| Unique IDs in JSON | 329 / 329 |
| Unique IDs in CSV | 329 / 329 |
| Rows changed from v1.1 | Exactly 2: `TEC-02`, `TEC-06` |
| Rows unchanged from v1.1 | 327 |
| B1 rows unchanged | 4 / 4 |
| Other 323 statuses unchanged | Pass |
| Per-row non-authorized fields preserved | Pass |
| JSON/CSV parity | 329 rows x 15 fields, 0 mismatches |
| Counts match actual statuses | Pass |
| Counts sum to total | 329 |
| Version/history consistency | Pass |

The comparison loaded the archived v1.1 JSON and the v1.2 JSON, indexed by ID
and compared every field. The only changed rows were `TEC-02` and `TEC-06`.
The only added keys on those rows were `history`, `reissued` and
`reissueAuthority`; the only changed keys were `status`, `evidence` and `gap`.
Every other row is field-for-field identical to v1.1.

## 7. Validation requirements

| # | Requirement | Result |
|---:|---|---|
| 1 | Parse and validate JSON | **PASS** |
| 2 | Parse and validate CSV | **PASS** |
| 3 | Both files contain exactly 329 rows | **PASS** — 329 / 329 |
| 4 | Requirement IDs are unique | **PASS** — 329 / 329 in both |
| 5 | JSON and CSV contain identical requirement data | **PASS** — 329 x 15, 0 mismatches |
| 6 | Exactly `TEC-02` and `TEC-06` changed relative to v1.1 | **PASS** |
| 7 | Both B2 rows are `VERIFIED_COMPLETE` | **PASS** |
| 8 | All four B1 rows remain `VERIFIED_COMPLETE` | **PASS** |
| 9 | All other 323 statuses and fields remain unchanged | **PASS** |
| 10 | Dataset version and change history are internally consistent | **PASS** |
| 11 | SHA-256 recomputed for all changed authoritative files | **PASS** |
| 12 | New reissue manifest generated and every listed file verified | **PASS** |
| 13 | Previous B1 and B2 evidence manifests remain unchanged | **PASS** — manifest file hashes unchanged |
| 14 | Protected documents and unrelated sources remain unchanged | **PASS** |

## 8. Evidence manifest

The new reissue manifest is:

`Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B2_REISSUE_SHA256_MANIFEST.txt`

It lists the v1.2 dataset, both v1.1 archives, the updated and new audit
records, the preserved B1/B2 manifests, the protected documents, the
pre-reissue rollback archive and the authoritative B2 evidence files. Every
entry was verified with `shasum -a 256 -c` after the audit documents were
frozen. The manifest excludes itself; its own SHA-256 is reported in the
controller's final response and can be recomputed with `shasum -a 256`.

The B1 manifest (`a253d293...e785f3`) and B2 manifest
(`937bd3ce...3de1d`) remain byte-unchanged. They are point-in-time records:
the B1 manifest describes the pre-B1 baseline and the B2 manifest describes the
B2 implementation/v1.1 state. Their dataset and updated-document entries are
therefore superseded by v1.2 by design, not by corruption. The v1.1 archive and
the new reissue manifest preserve the chain.

The B2 gate, implementation, traceability, test-matrix, dataset/protected-source,
evidence-index, blockers and rollback documents are retained as B2-time records.
Statements in them that D7/D8 were open and that `TEC-02`/`TEC-06` remained
`PARTIALLY_IMPLEMENTED` were correct at the B2 implementation freeze. They are
superseded by this report and by `PHASE_7A_GATE_STATUS.md` v1.2, not rewritten.

## 9. Protected sources

| Document | SHA-256 | State |
|---|---|---|
| Story Bible v1.5 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | Unchanged |
| Production Bible v1.3 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | Unchanged |
| Official asset register | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` | Unchanged |

Mount Vessa remains 780 m in Story Bible canon. C-02 remains deferred. O-05
remains `PARTIALLY VERIFIED — ORGANISER CLARIFICATION REQUIRED`; S-04 remains
binding. The Military Radio remains `PAID_NOT_ACQUIRED`; the official asset set
remains 3/4; `GOV-09` remains blocked. No purchase, cart, checkout, payment,
subscription or licence acceptance occurred.

## 10. Scope attestation

1. Only the D7 acceptance, D8 two-row reissue and associated audit records were
   performed in this run.
2. No B3, B4, B5, B6, B7, Phase 7B, 7C, 8, 9 or 10 work was started.
3. No runtime code, Unity scene, prefab, assembly, asset, material or content
   catalogue was modified.
4. No Story Bible, Production Bible, official asset register or canon was
   modified.
5. No content builder was rerun; the reissue changed requirements metadata only.
6. Phase 7A is not complete: **6/45 authoritative, 39/45 open**.
7. The run stops for owner review.

## 11. Remaining blockers

| Blocker | State |
|---|---|
| B3 | Closed until O-02 v1.4 and O-03 register v1.1/supersession exist; `GOV-10`/`GOV-11` open |
| B4 | Closed until 7C `STO-10`, 8A rig, 8C voice/subtitles and explicit seam approval exist |
| B5 | Closed until 7C `UAC-05`, 7B map/region work and explicit seam approval exist |
| B6 | Deferred; no reallocation decision |
| B7 | Closed; 45/45 not reached |
| `GOV-09` | Blocked; official asset set 3/4; radio `PAID_NOT_ACQUIRED` |
| O-05 | `PARTIALLY VERIFIED — ORGANISER CLARIFICATION REQUIRED`; S-04 binding |
| C-02 | Deferred; 780 m preserved; Production Bible 480/520 m conflict remains recorded |
| Platform/human evidence | No Windows, RTX 5050, true-4K or human playthrough |
