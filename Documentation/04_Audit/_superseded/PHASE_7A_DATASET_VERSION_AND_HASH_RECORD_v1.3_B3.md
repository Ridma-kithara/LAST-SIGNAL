# LAST SIGNAL — PHASE 7A DATASET VERSION AND SHA-256 RECORD

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Document ID | GAMORA-7A-DATASET-001 |
| Version | 1.3 |
| Date | 4 December 2026 |
| Authority | D2 B1 controlled reissue; D8 B2 controlled reissue; D14 B3 no-reissue during implementation; D15 B3 acceptance and five-row controlled reissue |
| Dataset | Authoritative 329-row requirements dataset, v1.3 |

## 1. Version record

| Version | State | JSON SHA-256 | CSV SHA-256 | Rows | Notes |
|---|---|---|---|---:|---|
| 1.0 | Superseded | `fec114d19cb127f83f0ec2a6a74e03c95ec9505673a048bb2728c22a516fbb59` | `8e65edc1cebbcf47272068aad4460812004ebd0fbe7c1f5754a927c30f5c1b40` | 329 | Pre-B1 authoritative dataset; archived unchanged |
| 1.1 | Superseded | `52af6583c28aad7811d53a12fe76a7e749bc0bc4c74831246002951fb649dc2b` | `47f9fc9f36baaab0a055803d4ab32e24a5675c3fb634c403d5e155f7c56dccf8` | 329 | Four-row B1 reissue only; 325 rows preserved; archived 4 December 2026 |
| 1.2 | Superseded | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` | 329 | Two-row B2 reissue; B3 implementation verified but not reissued under D14; archived 4 December 2026 before D15 |
| 1.3 | **Current** | `6256c0ed1b044f71a58eb62886769ec4e90cac2522191cf9517b46568bff0356` | `bd2fb69afe38b73138f8770973ab1752c283dff572ca6193059f2a4df3cb01a2` | 329 | Five-row B3 reissue only; 324 rows preserved; D15 |

## 2. Locations

| Version | JSON | CSV |
|---|---|---|
| 1.0 | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.0_20261203.json` | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.0_20261203.csv` |
| 1.1 | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.1_20261204.json` | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.1_20261204.csv` |
| 1.2 | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.2_20261204.json` | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.2_20261204.csv` |
| 1.3 | `Evidence/Master/REQUIREMENT_DATASET.json` | `Evidence/Master/REQUIREMENT_DATASET.csv` |

The v1.2 archive copies are byte-identical to the pre-D15 authoritative files:

| Artifact | SHA-256 | Size |
|---|---|---|
| v1.2 JSON archive | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` | 229,210 bytes |
| v1.2 CSV archive | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` | 133,415 bytes |
| v1.3 JSON | `6256c0ed1b044f71a58eb62886769ec4e90cac2522191cf9517b46568bff0356` | 235,219 bytes |
| v1.3 CSV | `bd2fb69afe38b73138f8770973ab1752c283dff572ca6193059f2a4df3cb01a2` | 136,339 bytes |

## 3. Integrity rules

1. The v1.0, v1.1 and v1.2 archives are read-only historical evidence. They must
   not be edited.
2. The v1.3 JSON is the current authoritative dataset.
3. The v1.3 CSV is the flat export of the same rows and must be regenerated with
   the JSON if a later controlled change is authorized.
4. The old hashes recorded in historical audit indexes remain valid for their own
   versions; they are not evidence of the current file.
5. No hash in this record is inferred. Each was produced with
   `shasum -a 256` against the named file.
6. The CSV preserves the established 15-field schema and order:
   `id,domain,title,status,phase,priority,deps,evidence,gap,ac,test,current,target,severity,tags`.

## 4. Status counts

| Status | v1.0 | v1.1 | v1.2 | v1.3 |
|---|---:|---:|---:|---:|
| `VERIFIED_COMPLETE` | 36 | 40 | 42 | **47** |
| `PARTIALLY_IMPLEMENTED` | 100 | 96 | 94 | **89** |
| `NOT_IMPLEMENTED` | 159 | 159 | 159 | 159 |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 | 24 | 24 | 24 |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 | 2 | 2 | 2 |
| `BLOCKED` | 4 | 4 | 4 | 4 |
| `REQUIRES_OWNER_APPROVAL` | 3 | 3 | 3 | 3 |
| `SOURCE_NOT_AVAILABLE` | 1 | 1 | 1 | 1 |
| **Total** | **329** | **329** | **329** | **329** |

Phase 7A in v1.3: **11 `VERIFIED_COMPLETE`, 8 `PARTIALLY_IMPLEMENTED`, 26
`NOT_IMPLEMENTED` — 11/45**. Phase 7A remains incomplete.

## 5. Controlled change history

| Transition | Authority | Rows changed | Rows unchanged | Result |
|---|---|---|---|---:|---|
| 1.0 -> 1.1 | D1 ACCEPT; D2 reissue | `TUL-01`, `TEC-04`, `MIS-32`, `TEC-01` | 325 | Four-row B1 reissue |
| 1.1 -> 1.2 | D7 ACCEPT; D8 reissue | `TEC-02`, `TEC-06` | 327 | Two-row B2 reissue |
| 1.2 -> 1.3 | D15 ACCEPT; D15 reissue | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` | 324 | Five-row B3 reissue |

### 5.1 v1.1 -> v1.2 row changes (historical)

| ID | v1.1 status | v1.2 status | Change basis |
|---|---|---|---|
| `TEC-02` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D7/D8; B2 typed event-bus evidence |
| `TEC-06` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D7/D8; B2 §L.1.1 folder/assembly evidence |

Each changed row retains a `history` entry with its exact v1.1 status, evidence
and gap, and adds `reissued` and `reissueAuthority` metadata.

### 5.2 v1.2 -> v1.3 row changes (D15)

| ID | v1.2 status | v1.3 status | Change basis |
|---|---|---|---|
| `GOV-08` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D15; official assets placed, exercised and captured |
| `TUL-13` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D15; searchable crate with persistent save state |
| `TUL-14` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D15; spliceable camp/relay cables with kit and condition cost |
| `TUL-15` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D15; traversable, weight-tested bridge with persistent flag |
| `TUL-06` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D15; splice-kit item, pickups, loot and consumption |

Each changed row retains a `history` entry with its exact v1.2 status, evidence
and gap, and adds `reissued: "2026-12-04"` and the D15 `reissueAuthority`
metadata. No requirement ID, title, domain, phase, priority, dependency,
acceptance criterion, test field or other unchanged field was modified.

`GOV-08` still declares `GOV-11` as its dependency. D15 did not change `GOV-11`;
it remains `REQUIRES_OWNER_APPROVAL`. This is recorded as an owner-authorized
exception, not a closed dependency.

## 6. Verification

| Check | Result |
|---|---|
| JSON parse and schema shape | Pass |
| CSV parse | Pass |
| JSON rows | 329 |
| CSV rows | 329 |
| Unique IDs in JSON and CSV | 329 / 329 |
| CSV schema | 15 fields, exact established order |
| JSON/CSV parity | 329 rows x 15 fields, 4,935 cells, 0 mismatches |
| Rows changed from v1.2 | Exactly 5 (`GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06`) |
| Rows unchanged from v1.2 | 324 |
| Unauthorized changed rows | 0 |
| All other rows field-for-field identical | Pass |
| Counts match actual statuses | Pass |
| Counts sum to total | 329 |
| Phase 7A count | 11/45 |
| v1.2 archive hashes match pre-reissue files | Pass |
| v1.3 hashes recomputed | Pass |
| Protected-source hashes | Pass |

Full validation detail is in `PHASE_7A_B3_REISSUE_REPORT.md` and
`Evidence/Phase7A/PHASE_7A_B3_REISSUE_VALIDATION.txt`.

## 7. D14 no-reissue record (historical)

B3 was implemented and verified while D14 withheld a dataset reissue. During that
run the dataset remained **v1.2, byte-identical** to the B2 reissue state. The
five B3 rows remained `PARTIALLY_IMPLEMENTED`, and `GOV-10`/`GOV-11` remained
`REQUIRES_OWNER_APPROVAL`.

That no-reissue state is superseded by D15. It is retained here as history and is
preserved in the v1.2 archive and the pre-reissue archive.

## 8. D15 controlled reissue record (current)

D15 accepts the B3 implementation and evidence and authorizes exactly five row
changes. The reissue is documentation-only. It did not modify gameplay code,
scenes, prefabs, assets, materials or save schema.

| Item | Result |
|---|---|
| Owner decision | D15, 4 December 2026 |
| Rows changed | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` |
| Rows unchanged | 324 |
| Dataset version | 1.3 |
| Overall `VERIFIED_COMPLETE` | 47/329 |
| Phase 7A `VERIFIED_COMPLETE` | 11/45 |
| Phase 7A state | **INCOMPLETE** |
| Reissue validation | **All checks passed** |
| Reissue manifest | `Evidence/Phase7A/PHASE_7A_B3_REISSUE_SHA256_MANIFEST.txt` |
| v1.2 preservation | Byte-identical archive |
| Pre-reissue archive | `_backups/phase7a_b3_reissue_pre_20261204_153114.tar.gz`; SHA-256 `c41a07999037ffae485deaf93b73561a38bb888ac8bd5dc6d421e2349849510d` |

## 9. Publication rows remained unchanged

`GOV-10` and `GOV-11` remain `REQUIRES_OWNER_APPROVAL`. D15 authorized a separate
evidence-based recommendation only. The recommendation
(`PHASE_7A_GOV_10_GOV_11_PUBLICATION_RECOMMENDATION.md`) finds both rows supported
by the D9/D10 publication evidence, but no status change was applied. A separate
explicit owner decision is required.

If a later owner decision reissues both publication rows, the expected overall
`VERIFIED_COMPLETE` count would be 49/329 and the `REQUIRES_OWNER_APPROVAL` count
would be 1. Phase 7A would remain **11/45**, because both rows are phase `OWNER`.

## 10. Rollback and historical evidence

| Item | State |
|---|---|
| Git repository | None |
| Pre-reissue archive | `_backups/phase7a_b3_reissue_pre_20261204_153114.tar.gz`; 341 entries; SHA-256 `c41a07999037ffae485deaf93b73561a38bb888ac8bd5dc6d421e2349849510d`; `gzip -t` passed |
| Post-B3 implementation archive | `_backups/phase7a_b3_post_20261204_143414.tar.gz`; SHA-256 `bee56ef00b93a026a16894d0a8c61bfaccfc1f42296000906c9bea052cf256af`; verified |
| B1/B2/B2-reissue archives | Preserved |
| Pre-B3 byte-identical scene/source | **Absent**; documented, not concealed |
| B3 implementation manifest | Historical pre-reissue snapshot; not the current-state manifest |
| B3 change set | B3 implementation-time comparison; its `NOW` dataset hash is pre-reissue and must not be cited as current |
