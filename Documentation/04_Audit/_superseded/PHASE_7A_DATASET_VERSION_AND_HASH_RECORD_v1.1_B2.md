# LAST SIGNAL — PHASE 7A DATASET VERSION AND SHA-256 RECORD

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Document ID | GAMORA-7A-DATASET-001 |
| Version | 1.1 |
| Date | 4 December 2026 |
| Authority | D2 B1 controlled reissue; D8 B2 controlled reissue |
| Dataset | Authoritative 329-row requirements dataset |

## 1. Version record

| Version | State | JSON SHA-256 | CSV SHA-256 | Rows | Notes |
|---|---|---|---:|---:|---|
| 1.0 | Superseded | `fec114d19cb127f83f0ec2a6a74e03c95ec9505673a048bb2728c22a516fbb59` | `8e65edc1cebbcf47272068aad4460812004ebd0fbe7c1f5754a927c30f5c1b40` | 329 | Pre-B1 authoritative dataset; archived unchanged |
| 1.1 | Superseded | `52af6583c28aad7811d53a12fe76a7e749bc0bc4c74831246002951fb649dc2b` | `47f9fc9f36baaab0a055803d4ab32e24a5675c3fb634c403d5e155f7c56dccf8` | 329 | Four-row B1 reissue only; 325 rows preserved; archived 4 December 2026 |
| 1.2 | **Current** | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` | 329 | Two-row B2 reissue only; 327 rows preserved |

## 2. Locations

| Version | JSON | CSV |
|---|---|---|
| 1.0 | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.0_20261203.json` | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.0_20261203.csv` |
| 1.1 | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.1_20261204.json` | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.1_20261204.csv` |
| 1.2 | `Evidence/Master/REQUIREMENT_DATASET.json` | `Evidence/Master/REQUIREMENT_DATASET.csv` |

## 3. Integrity rules

1. The v1.0 and v1.1 archives are read-only historical evidence. They must not
   be edited.
2. The v1.2 JSON is the current authoritative dataset.
3. The v1.2 CSV is the flat export of the same rows and must be regenerated
   with the JSON if a later controlled change is authorized.
4. The old hashes recorded in historical audit indexes remain valid for their
   own versions; they are not evidence of the current file.
5. No hash in this record is inferred. Each was produced with
   `shasum -a 256` against the named file.
6. The v1.1 archive was created byte-for-byte before the D8 reissue and its
   hashes match the pre-reissue authoritative files exactly.

## 4. Status counts

| Status | v1.0 | v1.1 | v1.2 |
|---|---:|---:|---:|
| `VERIFIED_COMPLETE` | 36 | 40 | 42 |
| `PARTIALLY_IMPLEMENTED` | 100 | 96 | 94 |
| `NOT_IMPLEMENTED` | 159 | 159 | 159 |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 | 24 | 24 |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 | 2 | 2 |
| `BLOCKED` | 4 | 4 | 4 |
| `REQUIRES_OWNER_APPROVAL` | 3 | 3 | 3 |
| `SOURCE_NOT_AVAILABLE` | 1 | 1 | 1 |
| **Total** | **329** | **329** | **329** |

## 5. Controlled change history

| Transition | Authority | Rows changed | Rows unchanged | Result |
|---|---|---|---:|---|
| 1.0 -> 1.1 | D1 ACCEPT; D2 reissue | `TUL-01`, `TEC-04`, `MIS-32`, `TEC-01` | 325 | Four-row B1 reissue |
| 1.1 -> 1.2 | D7 ACCEPT; D8 reissue | `TEC-02`, `TEC-06` | 327 | Two-row B2 reissue |

### 5.1 v1.1 -> v1.2 row changes

| ID | v1.1 status | v1.2 status | Change basis |
|---|---|---|---|
| `TEC-02` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D7/D8; B2 typed event-bus evidence |
| `TEC-06` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D7/D8; B2 §L.1.1 folder/assembly evidence |

Each changed row retains a `history` entry with its exact v1.1 status, evidence
and gap, and adds `reissued` and `reissueAuthority` metadata. No requirement ID,
title, domain, phase, priority, dependency, acceptance criterion, test field or
other unchanged field was modified.

## 6. Verification

| Check | Result |
|---|---|
| JSON parse and schema shape | Pass |
| CSV parse | Pass |
| JSON rows | 329 |
| CSV rows | 329 |
| Unique IDs in JSON and CSV | 329 / 329 |
| JSON/CSV parity | 329 rows x 15 fields, 0 mismatches |
| Rows changed from v1.1 | Exactly 2 (`TEC-02`, `TEC-06`) |
| Rows unchanged from v1.1 | 327 |
| B1 rows unchanged | 4 / 4 |
| Other 323 statuses unchanged | Pass |
| Counts match actual statuses | Pass |
| v1.1 archive hashes match pre-reissue files | Pass |

Full validation detail is in `PHASE_7A_B2_REISSUE_REPORT.md`.
