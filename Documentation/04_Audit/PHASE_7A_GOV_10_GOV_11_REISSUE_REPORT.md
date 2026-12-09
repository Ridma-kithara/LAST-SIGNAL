# LAST SIGNAL — `GOV-10` / `GOV-11` CONTROLLED DATASET REISSUE REPORT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-GOV-REISSUE-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Authority | Owner decision D16, 4 December 2026 (`PHASE_7A_OWNER_DECISION_RECORD_v1.4_D16.md`) |
| Scope | Controlled reissue of `GOV-10` and `GOV-11` only |
| Status | **EXECUTED — DATASET v1.4 AUTHORITATIVE; ALL VALIDATIONS PASSED** |
| Classification | Internal competition record |

## 1. Outcome

The owner authorized a controlled dataset reissue for `GOV-10` and `GOV-11`
only. Both evidence gates passed independently, so both rows were reissued from
`REQUIRES_OWNER_APPROVAL` to `VERIFIED_COMPLETE`.

Dataset **v1.4** is authoritative. Exactly **two of 329 rows** changed and
**327 rows** remain field-for-field unchanged. Overall
`VERIFIED_COMPLETE` is **49/329**. Phase 7A remains **11/45** and **INCOMPLETE**,
because `GOV-10` and `GOV-11` are phase `OWNER`, not phase `7A`.

No gameplay, scene, prefab, asset, material, save-schema, canon, Story Bible,
Production Bible or asset-register file was changed. No purchase or licence
acceptance occurred.

## 2. Pre-edit inspection

| Item | Finding |
|---|---|
| Project root | `/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL` |
| Git repository | None |
| `Final.zip` | **Not present** in the project or accessible user search paths. No file of that name was found. The ZIP is an older reference bundle and was not required; the current project records were used as authoritative. |
| Current dataset before D16 | v1.3, 329 rows, 15 CSV fields |
| `GOV-10` before | `REQUIRES_OWNER_APPROVAL`, phase `OWNER`, deps `—` |
| `GOV-11` before | `REQUIRES_OWNER_APPROVAL`, phase `OWNER`, deps `GOV-10` |
| Current decision sequence | v1.0 (D1–D6), v1.1 (D1–D8), v1.2 (D9–D14), v1.3 (D15) |
| Next decision ID | **D16** |
| Resulting decision record | v1.4, `PHASE_7A_OWNER_DECISION_RECORD_v1.4_D16.md` |

### 2.1 Conflicting-version resolution

`Final.zip` was not available. The current authoritative records are the existing
project files, not the absent ZIP. The latest Story Bible is v1.5; the latest
Production Bible is v1.4 (v1.3 preserved); the latest official asset register is
v1.1 (v1.0 preserved); the latest dataset is v1.3 before this reissue. These
versions were taken as authoritative and were verified by hash before any edit.

### 2.2 Applicable acceptance criteria

| Row | Acceptance criterion |
|---|---|
| `GOV-10` | Owner signs the correction; v1.4 carries the approved paragraph and a change-log entry; v1.3 remains byte-identical. |
| `GOV-11` | Register is reissued with 3 acquired + 1 blocked, or a signed supersession note is added; hashes and licence rows reconcile. |

### 2.3 Expected files to change

The dataset JSON and CSV, the dataset version/hash record, the gate status, the
progress summary, the owner review stop notice, the `GOV-10`/`GOV-11`
recommendation disposition, and the B3 evidence index note. New records: D16,
this report, validation, protected-source verification, machine-readable change
report, file-change record, evidence index and current-state manifest. The v1.3
dataset is archived byte-for-byte, and superseded current-state records are
copied to `_superseded/` before edit.

## 3. Evidence verification

### 3.1 `GOV-10` — independently verified

| Element | Evidence | Result |
|---|---|---|
| Owner signs the correction | D9 in the signed v1.2 decision record approves the replacement text | **PASS** |
| Approved paragraph in v1.4 | §A.6.2 records three acquired/imported assets; radio `PAID_NOT_ACQUIRED` / `NOT_IMPORTED`; in-house field radio distinguished | **PASS** |
| Change-log entry | CH-005 in §A.10.3 records the correction and scope | **PASS** |
| v1.3 byte-identical | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | **PASS** |
| No unrelated change | Diff limited to version marker, status/date note, §A.6.2 and CH-005 | **PASS** |
| v1.4 hash | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` | **PASS** |

### 3.2 `GOV-11` — independently verified

| Element | Evidence | Result |
|---|---|---|
| Owner signature / approval | D10 in the signed v1.2 decision record authorizes register v1.1 | **PASS** |
| Register reissued | v1.1 published; SHA-256 `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` | **PASS** |
| 3 acquired + 1 blocked | Crate, Cable and Bridge `ACQUIRED_AND_VERIFIED`; Military Radio `PAID_NOT_ACQUIRED` / `NOT_IMPORTED` | **PASS** |
| Supersession | v1.1 supersedes v1.0; v1.0 byte-identical at `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` | **PASS** |
| Non-official prototype | Poly Haven radio `ALTERNATIVE_FOR_PROTOTYPE_ONLY`; explicitly non-official | **PASS** |
| Hash reconciliation | Archive and extracted files match the register/manifest/provenance | **PASS** |
| Licence reconciliation | Fab Standard (Crate/Cable), CC BY 4.0 with attribution (Bridge), radio paid/not acquired, prototype CC0 non-official | **PASS** |
| No purchase / licence acceptance | Register and D10 record none | **PASS** |

Both gates passed independently. Neither result was inferred from the
recommendation alone.

## 4. Backup and rollback protection

| Item | Value |
|---|---|
| Pre-reissue archive | `_backups/phase7a_gov_reissue_pre_20261204_172420.tar.gz` |
| SHA-256 | `140eeef89a1a254feb233ffc5c7089557c02c04aec293e2f5095a177bbf7619b` |
| Size | 160,261,515 bytes |
| Entries | 350 |
| `gzip -t` | **PASS** |
| Contents | Complete pre-D16 `Documentation/04_Audit` tree |

The pre-D16 dataset v1.3 was copied byte-for-byte to
`Documentation/04_Audit/Evidence/Master/Archive/` before editing:

| Artifact | SHA-256 | Size |
|---|---|---:|
| `REQUIREMENT_DATASET_v1.3_20261204.json` | `6256c0ed1b044f71a58eb62886769ec4e90cac2522191cf9517b46568bff0356` | 235,219 bytes |
| `REQUIREMENT_DATASET_v1.3_20261204.csv` | `bd2fb69afe38b73138f8770973ab1752c283dff572ca6193059f2a4df3cb01a2` | 136,339 bytes |

The v1.2 archives remain byte-identical. Rollback to the pre-D16 state is
possible from the archive and the v1.3 dataset copies.

## 5. Controlled change set

| Row | Before | After |
|---|---|---|
| `GOV-10` | `REQUIRES_OWNER_APPROVAL` | **`VERIFIED_COMPLETE`** |
| `GOV-11` | `REQUIRES_OWNER_APPROVAL` | **`VERIFIED_COMPLETE`** |

For both rows, the ID, domain, title, phase, priority, dependency, acceptance
criterion, test, tags, current, target and severity are unchanged. The `gap` is
emptied, `evidence` records the executed publication evidence, one `history`
entry preserves the exact v1.3 status/evidence/gap, `reissued` is
`2026-12-04`, and `reissueAuthority` names D16.

All other **327 rows** are field-for-field identical, including requirement text,
IDs, dependencies and acceptance criteria.

## 6. Reissued dataset v1.4

| Item | Value |
|---|---|
| Dataset version | `1.4` |
| Supersedes | `1.3` |
| Rows | 329 |
| Unique IDs | 329 |
| CSV fields | 15, exact established order |
| JSON/CSV parity | 4,935 cells, 0 mismatches |
| CSV regeneration | Byte-identical |
| Rows changed | 2 (`GOV-10`, `GOV-11`) |
| Rows unchanged | 327 |
| Unauthorized changed rows | 0 |

| File | SHA-256 | Size |
|---|---|---:|
| `Evidence/Master/REQUIREMENT_DATASET.json` | `562f130ab5ccc33cb38d495303ab8623737a9e91da72e9804d70c8efb0a2b27f` | 238,026 bytes |
| `Evidence/Master/REQUIREMENT_DATASET.csv` | `7504cb9842280f9a49dcc241feaefc341add4fe6470d5f1e2a2bd3792482e333` | 137,938 bytes |

### 6.1 Status counts

| Status | Before (v1.3) | After (v1.4) |
|---|---:|---:|
| `VERIFIED_COMPLETE` | 47 | **49** |
| `PARTIALLY_IMPLEMENTED` | 89 | 89 |
| `NOT_IMPLEMENTED` | 159 | 159 |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 | 24 |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 | 2 |
| `BLOCKED` | 4 | 4 |
| `REQUIRES_OWNER_APPROVAL` | 3 | **1** |
| `SOURCE_NOT_AVAILABLE` | 1 | 1 |
| **Total** | **329** | **329** |

### 6.2 Phase 7A

| Status | Count |
|---|---:|
| `VERIFIED_COMPLETE` | 11 |
| `PARTIALLY_IMPLEMENTED` | 8 |
| `NOT_IMPLEMENTED` | 26 |
| **Total** | **45** |

Phase 7A is **11/45 — INCOMPLETE**. `GOV-10` and `GOV-11` are phase `OWNER` and
are not counted in the 45.

## 7. Validation

| Check | Result |
|---|---|
| JSON parses | **PASS** |
| CSV parses | **PASS** |
| 329 unique IDs | **PASS** |
| Exactly `GOV-10` and `GOV-11` changed | **PASS** |
| 327 rows field-for-field unchanged | **PASS** |
| JSON/CSV identical data | **PASS** — 4,935 cells, 0 mismatches |
| CSV header and field order | **PASS** — exactly 15 fields |
| CSV regeneration byte-identical | **PASS** |
| All relevant hashes and manifest entries verify | **PASS** |
| Historical dataset archives unchanged | **PASS** |
| Protected sources unchanged | **PASS** |
| Dependency and owner-approval states accurate | **PASS** |
| Status totals reconcile with the dataset | **PASS** |

Full detail: `Evidence/Phase7A/PHASE_7A_GOV_10_GOV_11_REISSUE_VALIDATION.txt`.
Machine-readable change report:
`Evidence/Phase7A/PHASE_7A_GOV_10_GOV_11_REISSUE_CHANGE_REPORT.json`.

## 8. Protected sources and unchanged gameplay state

| Protected item | State |
|---|---|
| Story Bible v1.5 | Unchanged; hash verified |
| Production Bible v1.3 | Unchanged; byte-identical |
| Production Bible v1.4 | Unchanged from D9 publication |
| Official asset register v1.0 | Unchanged; byte-identical |
| Official asset register v1.1 | Unchanged from D10 publication |
| Playable scene, content catalogue, sky material | Unchanged; hashes verified |
| Gameplay code, prefabs, assets, materials, save schema | Not modified |

Full detail:
`Evidence/Phase7A/PHASE_7A_GOV_10_GOV_11_REISSUE_PROTECTED_SOURCE_VERIFICATION.txt`.

## 9. Dependencies, blockers and qualifications

- `GOV-11` previously depended on `GOV-10`; the `GOV-10` gate passed, so the
  joint reissue satisfies that dependency.
- `GOV-08` declares `GOV-11` as a dependency. `GOV-11` is now
  `VERIFIED_COMPLETE`, so the dependency is materially satisfied. The D15
  owner-authorized exception remains recorded unchanged in the `GOV-08` row and
  is not erased.
- `GOV-09` remains **BLOCKED**. The official Fab asset set remains **3/4**. The
  Military Radio remains `PAID_NOT_ACQUIRED` / `NOT_IMPORTED`.
- Poly Haven/custom field radio remains non-official.
- O-05 remains partial; S-04 remains binding.
- C-02 remains deferred; Mount Vessa 780 m remains binding.
- B4 and B5 remain **NOT STARTED** and closed.
- B6 remains **DEFERRED**.
- B7 remains **NOT COMPLETE**.
- Phase 7A remains **INCOMPLETE**; Phase 7B onward remains **NOT STARTED**.
- No purchase, cart, checkout, payment, subscription or licence acceptance
  occurred.

## 10. Work not started

- No B4, B5, B6 or B7 work.
- No Phase 7B, 7C, 8A, 8B, 8C, 9, 10 or 11 work.
- No gameplay, scene, prefab, asset, material or save-schema change.
- No canon, Story Bible, Production Bible or asset-register edit.
- No scope reduction.

## 11. Attestation

| # | Statement | State |
|---:|---|---|
| 1 | Owner authorization D16 is recorded, limited to `GOV-10` and `GOV-11`. | Confirmed |
| 2 | Both evidence gates passed independently of the recommendation. | Confirmed |
| 3 | Exactly two authorized rows changed; 327 rows were preserved field-for-field. | Confirmed |
| 4 | Dataset v1.4 JSON and CSV are authoritative and parity-verified. | Confirmed |
| 5 | Dataset v1.3 is preserved byte-for-byte in the Master archive. | Confirmed |
| 6 | Historical archives and protected sources are unchanged. | Confirmed |
| 7 | Overall `VERIFIED_COMPLETE` is 49/329. | Confirmed |
| 8 | Phase 7A remains 11/45 and incomplete. | Confirmed |
| 9 | `GOV-09` remains blocked; the official asset set remains 3/4. | Confirmed |
| 10 | B4/B5 are not started; B6 is deferred; B7 is not complete; Phase 7B onward is not started. | Confirmed |
| 11 | No gameplay or production phase was started. | Confirmed |

**STOP FOR OWNER REVIEW.**
