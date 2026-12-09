# LAST SIGNAL — PHASE 7A B3 ACCEPTANCE AND CONTROLLED DATASET REISSUE REPORT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B3-REISSUE-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Authority | Owner decision D15, 4 December 2026 (`PHASE_7A_OWNER_DECISION_RECORD_v1.3_D15.md`) |
| Scope | B3 acceptance; controlled reissue of `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15` and `TUL-06` only |
| Status | **EXECUTED — DATASET v1.3 AUTHORITATIVE; ALL VALIDATIONS PASSED** |
| Classification | Internal competition record |

## 1. Outcome

The owner accepted the Phase 7A B3 implementation and evidence. The acceptance
explicitly acknowledges that no byte-identical pre-B3 scene/source rollback
archive exists, that the post-B3 archive is the documented implementation
recovery point, and that the B2 manifest is historical pre-B3 evidence rather
than a current-state manifest.

D15 authorized a documentation-only reissue of exactly five B3 rows. The reissue
has been executed as dataset **v1.3**:

| Row | v1.2 status | v1.3 status |
|---|---|---|
| `GOV-08` | `PARTIALLY_IMPLEMENTED` | **`VERIFIED_COMPLETE`** |
| `TUL-13` | `PARTIALLY_IMPLEMENTED` | **`VERIFIED_COMPLETE`** |
| `TUL-14` | `PARTIALLY_IMPLEMENTED` | **`VERIFIED_COMPLETE`** |
| `TUL-15` | `PARTIALLY_IMPLEMENTED` | **`VERIFIED_COMPLETE`** |
| `TUL-06` | `PARTIALLY_IMPLEMENTED` | **`VERIFIED_COMPLETE`** |

The other 324 rows are unchanged. `GOV-10` and `GOV-11` remain
`REQUIRES_OWNER_APPROVAL`; D15 authorized a separate recommendation only.

Phase 7A is now **11/45 authoritative `VERIFIED_COMPLETE`**, with 8 partial and
26 not implemented. Phase 7A is **still incomplete**. No B4, B5, B6 or B7 work
was started, and no Phase 7B onward work was started.

## 2. Pre-reissue state

| Item | Value |
|---|---|
| Dataset version | `1.2` |
| Rows | 329 |
| JSON path | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` |
| JSON SHA-256 | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` |
| JSON size | 229,210 bytes |
| CSV path | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.csv` |
| CSV SHA-256 | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` |
| CSV size | 133,415 bytes |
| Overall `VERIFIED_COMPLETE` | 42 |
| Overall `PARTIALLY_IMPLEMENTED` | 94 |
| Phase 7A `VERIFIED_COMPLETE` | 6/45 |

The five authorized rows were verified as `PARTIALLY_IMPLEMENTED` before any
edit. The proposal's evidence text was checked against the actual B3 artifacts
before it was applied: the scene audit records the official objects as connected
prefab instances; the EditMode XML records 86/86; the PlayMode XML records 33/33;
the focused B3 XML records 3/3; the Phase 6 validation records 167/167; the
built-player smoke log records 117 PASS lines, 0 FAIL lines and
`COMPLETE failures=0 exit=0`; and the three B3 captures match their recorded
hashes.

## 3. Backup and rollback protection

### 3.1 Dedicated pre-reissue archive

A timestamped archive was created before any authoritative file was edited. It
contains the complete `Documentation/04_Audit` tree, Story Bible v1.5, Production
Bible v1.3 and v1.4, and official asset registers v1.0 and v1.1.

| Field | Value |
|---|---|
| Path | `_backups/phase7a_b3_reissue_pre_20261204_153114.tar.gz` |
| Created | 4 December 2026, 15:31:14 local record time |
| Entries | 341 |
| Size | 160,544,522 bytes |
| SHA-256 | `c41a07999037ffae485deaf93b73561a38bb888ac8bd5dc6d421e2349849510d` |
| Gzip integrity | `gzip -t` passed |
| Read check | Archive listing read successfully |
| Extraction check | Three representative files extracted; their hashes matched the live pre-edit files exactly |

The archive was not exercised for a rollback. It is the pre-reissue documentation
recovery point.

### 3.2 Preserved v1.2 dataset

The v1.2 JSON and CSV were copied byte-for-byte before the reissue and verified:

| Artifact | Path | SHA-256 | Size |
|---|---|---|---|
| v1.2 JSON archive | `Documentation/04_Audit/Evidence/Master/Archive/REQUIREMENT_DATASET_v1.2_20261204.json` | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` | 229,210 bytes |
| v1.2 CSV archive | `Documentation/04_Audit/Evidence/Master/Archive/REQUIREMENT_DATASET_v1.2_20261204.csv` | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` | 133,415 bytes |

`cmp` confirmed both archive copies are byte-identical to the pre-reissue
authoritative files. The v1.0 and v1.1 archives remain untouched.

### 3.3 Existing recovery points

| Archive | SHA-256 | State |
|---|---|---|
| `_backups/phase7a_b1_pre_20261203_165116.tar.gz` | `1c9d140d4d75a1f4cb6a50ad5cfdbbccb589a5060f9f4166c117140af14c293e` | Preserved |
| `_backups/phase7a_b2_pre_20261203_180529.tar.gz` | `aefac541e55e2e24f1dba2a4a7b4761b4465e2d9717a5d7cc3e60a1d05a88553` | Preserved |
| `_backups/phase7a_b2_reissue_pre_20261204_044415.tar.gz` | `9195d0d804e6dfeee449521546258e182357fe705eeb0b7eea1622714344619b` | Preserved |
| `_backups/phase7a_b3_post_20261204_143414.tar.gz` | `bee56ef00b93a026a16894d0a8c61bfaccfc1f42296000906c9bea052cf256af` | Preserved, verified |

There is no Git repository. The documented rollback limitation is unchanged:
no byte-identical pre-B3 scene/source archive exists. The B2 final scene hash
`e03b6160af6dea2acc64833a4a6e2a64a67a0a0d0f7b1517dff43a4519ca9b9c` is known, but
those bytes were not retained after B3 wiring. The post-B3 archive is the
implementation recovery point; it is not represented as a pre-B3 rollback point.

## 4. Controlled change set

Only the following JSON fields on the five authorized rows were changed:

| Field | Change |
|---|---|
| `status` | `PARTIALLY_IMPLEMENTED` → `VERIFIED_COMPLETE` |
| `evidence` | Replaced with the proposal's B3 evidence paragraph |
| `gap` | Cleared to an empty string |
| `history` | Added one v1.2 snapshot preserving the exact prior status, evidence and gap |
| `reissued` | Added `2026-12-04` |
| `reissueAuthority` | Added the D15 five-row authority string |

Every other field on those rows was preserved: `id`, `domain`, `title`, `phase`,
`priority`, `deps`, `ac`, `test`, `tags`, `current`, `target` and `severity`.
Every field on the other 324 rows was preserved. Row order was preserved.

Top-level metadata changed from v1.2 to v1.3:

| Field | v1.3 value |
|---|---|
| `datasetVersion` | `1.3` |
| `supersedes` | `1.2` |
| `reissued` | `4 December 2026` |
| `reissueAuthority` | Owner decision D15, 4 December 2026: B3 acceptance and controlled reissue of `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15` and `TUL-06` only. |

The `generated` field remains `3 December 2026` to preserve the original dataset
generation date. The `total` field remains 329.

### 4.1 Dependency note — `GOV-08` and `GOV-11`

`GOV-08` declares `GOV-11` as its dependency. D15 authorized the five B3 rows
only and did not authorize any `GOV-11` status change. Therefore:

- `GOV-08` is now authoritative `VERIFIED_COMPLETE` under D15;
- `GOV-11` remains `REQUIRES_OWNER_APPROVAL`;
- the dependency is **not** silently closed, removed or rewritten;
- this is recorded as an owner-authorized exception and an open governance risk.

The separate `GOV-10`/`GOV-11` recommendation explains the clean resolution: a
later explicit owner decision may reissue both publication rows together.

## 5. Reissued dataset v1.3

| Artifact | Path | SHA-256 | Size |
|---|---|---|---|
| v1.3 JSON | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` | `6256c0ed1b044f71a58eb62886769ec4e90cac2522191cf9517b46568bff0356` | 235,219 bytes |
| v1.3 CSV | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.csv` | `bd2fb69afe38b73138f8770973ab1752c283dff572ca6193059f2a4df3cb01a2` | 136,339 bytes |

| Check | Result |
|---|---|
| JSON rows | 329 |
| CSV rows | 329 |
| JSON unique IDs | 329 / 329 |
| CSV unique IDs | 329 / 329 |
| CSV fields | 15, exact existing order |
| JSON/CSV parity | 4,935 cells compared, 0 mismatches |
| Rows changed from v1.2 | Exactly 5 |
| Rows unchanged from v1.2 | 324 |
| Phase 7A rows | 45 |
| Phase 7A `VERIFIED_COMPLETE` | 11 |

### 5.1 Counts

| Status | v1.2 | v1.3 | Delta |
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

Phase 7A after the reissue: **11 verified, 8 partial, 26 not implemented — still
INCOMPLETE**. Overall `VERIFIED_COMPLETE` is 47/329.

## 6. Validation

The executed validation record is
`Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_REISSUE_VALIDATION.txt`
(SHA-256 `a7bcfe09d13ae5d072bc89b2ec9b164414a52a1aec0c77ceef7e69a8a9f6d964`).

| Requirement | Result |
|---|---|
| JSON parses | **PASS** |
| CSV parses | **PASS** |
| 329 rows in both files | **PASS** |
| 15-field CSV schema and order preserved | **PASS** |
| 329 unique requirement IDs | **PASS** |
| JSON/CSV parity across all rows and fields | **PASS** — 4,935 cells, 0 mismatches |
| Exactly five authorized rows changed | **PASS** — `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` |
| No unauthorized row changed | **PASS** |
| All 324 other rows field-for-field unchanged | **PASS** |
| All five authorized rows `VERIFIED_COMPLETE` | **PASS** |
| All five gaps empty | **PASS** |
| All five contain one exact v1.2 history snapshot | **PASS** |
| Counts match actual statuses and sum to 329 | **PASS** |
| Phase 7A 11/45 | **PASS** |
| v1.2 archives byte-identical to pre-reissue files | **PASS** |
| New hashes recomputed | **PASS** |

The validation did not force any count. The expected 47/329 overall and 11/45
Phase 7A counts were produced by the actual five status changes and matched the
metadata.

## 7. Protected sources and unchanged gameplay state

The executed verification is
`Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_REISSUE_PROTECTED_SOURCE_VERIFICATION.txt`
(SHA-256 `b17814afcf30e35fe7a9bb1bea18fc06aa48416bd7a1925a99fac062c7e8ea6f`).

| Protected item | SHA-256 | State |
|---|---|---|
| Story Bible v1.5 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | Unchanged |
| Production Bible v1.3 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | Unchanged |
| Production Bible v1.4 | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` | Unchanged |
| Official asset register v1.0 | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` | Unchanged |
| Official asset register v1.1 | `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` | Unchanged |
| Playable scene | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` | Unchanged from accepted B3 |
| Content catalogue | `4ce2220f64a21d2177c8d9f9d93d02eeeb5029b50cbd2b6bad918161715e821e` | Unchanged from accepted B3 |
| Canonical sky material | `dafe266986f33534fd397895d373f55caab7c4d50b4f0396eddc8fc614f57a65` | Unchanged from accepted B3 |

No gameplay code, scene, prefab, asset, material or save-schema file was edited
in this run. The reissue is documentation-only.

## 8. `GOV-10` / `GOV-11` separate recommendation

The separate recommendation is
`Documentation/04_Audit/PHASE_7A_GOV_10_GOV_11_PUBLICATION_RECOMMENDATION.md`.
It finds that both publication rows are supported by the actual D9/D10 evidence
and qualify for a future controlled reissue, **but neither status was changed in
this operation**. Both remain `REQUIRES_OWNER_APPROVAL`. A separate explicit
owner decision is required. Publication was not treated as automatic acceptance.

If a later owner decision reissues both rows, the expected result would be 49/329
overall `VERIFIED_COMPLETE` and 1 remaining `REQUIRES_OWNER_APPROVAL`; Phase 7A
would remain **11/45**, because both rows are phase `OWNER`. That future action
is not authorized or executed here.

## 9. Evidence and historical manifest status

New reissue evidence:

| Artifact | SHA-256 |
|---|---|
| Validation record | `a7bcfe09d13ae5d072bc89b2ec9b164414a52a1aec0c77ceef7e69a8a9f6d964` |
| Protected-source verification | `b17814afcf30e35fe7a9bb1bea18fc06aa48416bd7a1925a99fac062c7e8ea6f` |
| Machine-readable change report | `Evidence/Phase7A/PHASE_7A_B3_REISSUE_CHANGE_REPORT.json` |
| Reissue manifest | `Evidence/Phase7A/PHASE_7A_B3_REISSUE_SHA256_MANIFEST.txt` |

The B3 implementation manifest
`Evidence/Phase7A/PHASE_7A_B3_SHA256_MANIFEST.txt` is a **historical pre-reissue
snapshot**. It is retained byte-for-byte and is not the current-state manifest.
Its dataset entries and the entries for the documents updated by this reissue no
longer match the current tree by design. The reissue manifest is the current
state list and is verified with `shasum -a 256 -c`.

The B3 change set is also a B3 implementation-time record. Its `NOW` comparison
was computed against the pre-reissue dataset v1.2 and must not be cited as the
current dataset hash.

## 10. Remaining blockers and risks

| Item | State |
|---|---|
| `GOV-09` | Blocked; official Fab asset set remains 3/4; Military Radio `PAID_NOT_ACQUIRED` / `NOT_IMPORTED` |
| `GOV-10` / `GOV-11` | Both remain `REQUIRES_OWNER_APPROVAL`; separate owner decision required |
| `GOV-08` dependency | `GOV-11` remains open; owner-authorized exception recorded, not silently resolved |
| O-05 / D4 | `PARTIALLY VERIFIED — ORGANISER CLARIFICATION REQUIRED`; S-04 binding |
| C-02 / D6 | Deferred; Mount Vessa 780 m preserved; 480/520 m Production Bible conflict remains recorded |
| B4 | Closed; 7C `STO-10`, 8A rig, 8C voice/subtitles and explicit seam approval absent |
| B5 | Closed; 7C `UAC-05`, 7B map/region work and explicit seam approval absent |
| B6 | Deferred; no reallocation authorized |
| B7 | Not complete; final 45/45 verification never performed |
| Pre-B3 rollback | No byte-identical pre-B3 scene/source archive; documented, not concealed |
| B3 acceptance qualification | Owner acknowledged the rollback limitation |
| Platform/human evidence | macOS x86_64 development only; no Windows, RTX 5050, true-4K or human playthrough |

## 11. Work not started

No B4, B5, B6 or B7 implementation. No Phase 7B, 7C, 8A, 8B, 8C, 9 or 10 work.
No M3–M30 or D12 content. No ten-region 70.3 km² world build or 214 km² scenic
envelope. No full social simulation, combat, enemy AI, cinematics, voice or final
art. No gameplay, scene, prefab, asset, material or save-schema change. No
`GOV-10` or `GOV-11` status change. No purchase, cart, checkout, payment,
subscription or licence acceptance. No dataset row outside the five authorized
B3 rows. No human playthrough. No Windows, RTX 5050 or true-4K claim.

## 12. Attestation

1. B3 implementation and evidence: **ACCEPTED** under D15, with the documented
   rollback qualification.
2. Exactly five authorized rows changed; 324 rows unchanged.
3. Dataset v1.3 JSON and CSV are authoritative and parity-verified.
4. v1.2 is preserved byte-for-byte in the archive.
5. Protected sources and gameplay state are unchanged.
6. `GOV-10`/`GOV-11` are unchanged and remain `REQUIRES_OWNER_APPROVAL`.
7. Phase 7A is **INCOMPLETE** at 11/45.
8. B4/B5 are **NOT STARTED** and remain closed. B6 is **DEFERRED**. B7 is
   **NOT COMPLETE**. Phase 7B onward is **NOT STARTED**.
9. The run stops for owner review.

**STOP FOR OWNER REVIEW.**
