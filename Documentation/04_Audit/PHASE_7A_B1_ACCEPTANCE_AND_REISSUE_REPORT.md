# LAST SIGNAL — PHASE 7A B1 ACCEPTANCE AND CONTROLLED REISSUE REPORT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B1-REISSUE-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Authority | Owner decisions D1 (ACCEPT) and D2 (AUTHORIZE reissue), 3 December 2026 |
| Scope | Independent acceptance of B1 and controlled reissue of `TUL-01`, `TEC-04`, `MIS-32`, `TEC-01` only |
| Classification | Internal competition record |

## 1. Outcome

D1 is recorded as **ACCEPT**. D2 is recorded as **AUTHORIZED** and has been
executed as a controlled four-row reissue.

The four B1 rows are now authoritative `VERIFIED_COMPLETE` in
`Evidence/Master/REQUIREMENT_DATASET.json` v1.1:

- `TUL-01`
- `TEC-04`
- `MIS-32` + `TEC-01` (joint delivery; recorded complete together)

The other 325 rows are unchanged. Dataset counts changed only by the four
status transitions: `VERIFIED_COMPLETE` 36 -> 40 and
`PARTIALLY_IMPLEMENTED` 100 -> 96.

Phase 7A is **4/45 authoritative `VERIFIED_COMPLETE`, 41/45 open** at the end
of Stage A. B2 is not counted until its own acceptance criteria are verified.

## 2. Independent B1 verification

### 2.1 Executed gates checked

| Gate | Expected | Executed artifact | Result |
|---|---:|---|---|
| EditMode | 70/70 | `Evidence/Phase7A/PHASE_7A_B1_EDITMODE_TEST_RESULTS.xml` | 70 total, 70 passed, 0 failed |
| PlayMode | 30/30 | `Evidence/Phase7A/PHASE_7A_B1_PLAYMODE_TEST_RESULTS.xml` | 30 total, 30 passed, 0 failed |
| Built-player smoke | 97/97 | `Evidence/Phase7A/PHASE_7A_B1_BUILT_PLAYER_SMOKE.log` | 97 PASS, 0 FAIL |
| Phase 6 validation | 156/156 | `Evidence/Phase7A/PHASE_7A_B1_PHASE6_VALIDATION_REPORT.txt` | 156 passed, 0 failed |
| Content builder | Authoring complete | `Evidence/Phase7A/PHASE_7A_B1_CONTENT_BUILDER.log` | 6 missions, 4 dialogue graphs, 1 enemy, 1 encounter, 4 frames; no error |
| macOS development build | 0 errors, 1 audited warning | `Evidence/Phase7A/PHASE_7A_B1_MACOS_BUILD_REPORT.json` | Succeeded; 0 errors, 1 warning |

The built-player log records the condition save/reload as `saved=85 loaded=85`
and the campaign world state as restored. The smoke log contains no `FAIL`
line.

### 2.2 Implementation checks

| Check | Evidence | Result |
|---|---|---|
| First-person model and canon functions | `MultitoolView.prefab`, `MultitoolService.cs`, EditMode `Multitool_*` tests, PlayMode `Multitool_EquipsShowsModelAndPriesARealTarget` | Present; pry/cut/screw; sheet-metal refusal; four targets |
| Condition system and lamp | `Multitool_ConditionLight` in prefab; EditMode assertion at `Phase7AB1Tests.cs` lines 354–363 | Condition lamp resolves to `Multitool_ConditionLight`; renderer is in `conditionRenderers` |
| Save schema v3 and migration | `SaveGameService.CurrentVersion = 3`; `Save_VersionThreeRoundTripsEveryCampaignAndToolField`, `Save_VersionTwoMigratesToVersionThree`, `Save_VersionOneMigratesAndBackupRecovers` | Passed in EditMode artifact |
| Built-player save/reload | Smoke log lines 1315–1366 | Tool, pack, survey, survival, campaign and first-person model restored |
| Joint data catalogue | `Phase7AContentCatalog.asset`; `MissionService` loads `Resources/Phase7A/Phase7AContentCatalog`; `ContentValidator` | 53 assets; 6 missions/36 objectives/4 dialogue/1 enemy/1 encounter/4 frames/10 regions |
| Temporary diagnostic cleanup | Filesystem check | No `Phase7ADiagnostics.cs` remains |
| Scene hash preservation | `UnityProject/Assets/Scenes/Island_Phase6.unity` | `d32feab53082a889fef43f6d52aa175449286978360d59782280db4bd27632d2` |
| Prefab hash preservation | `UnityProject/Assets/_Project/Prefabs/Phase7A/MultitoolView.prefab` | `010302377d786cb1d7748ca83ce189d6ed7404b940afd473c6a111f0ffc26a8f` |
| Blender source and export | `PROP_Multitool_A.blend` / `.fbx` | Present; 836-triangle runtime model within the 2,500-triangle budget |

### 2.3 Discrepancy recorded

`SaveGameService.TryRead` contains a comment that version 1 files are
“rewritten as version 2 on the next save”. The code writes
`CurrentVersion = 3`. This is a comment-only documentation inconsistency; it
does not affect behaviour, the executed migration tests, or the B1
acceptance. It is recorded here and may be corrected in a later authorized
change; it is not a reason to reject the evidence.

No contradiction was found between the executed artifacts and the B1 report.

## 3. Controlled reissue

### 3.1 Archive of the pre-reissue dataset

| Artifact | Path | SHA-256 |
|---|---|---|
| v1.0 JSON | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.0_20261203.json` | `fec114d19cb127f83f0ec2a6a74e03c95ec9505673a048bb2728c22a516fbb59` |
| v1.0 CSV | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.0_20261203.csv` | `8e65edc1cebbcf47272068aad4460812004ebd0fbe7c1f5754a927c30f5c1b40` |

### 3.2 Reissued dataset

| Artifact | Path | SHA-256 |
|---|---|---|
| v1.1 JSON | `Evidence/Master/REQUIREMENT_DATASET.json` | `52af6583c28aad7811d53a12fe76a7e749bc0bc4c74831246002951fb649dc2b` |
| v1.1 CSV | `Evidence/Master/REQUIREMENT_DATASET.csv` | `47f9fc9f36baaab0a055803d4ab32e24a5675c3fb634c403d5e155f7c56dccf8` |

The reissued JSON is 5,664 lines; the CSV is 330 lines (header plus 329 rows).
The JSON retains all 329 rows in their original order and adds:

- `datasetVersion: "1.1"`, `supersedes: "1.0"`, `reissued`, `reissueAuthority`;
- updated `counts`;
- per-row `history` for the four reissued rows, preserving the v1.0 status,
  evidence and gap;
- `reissued` and `reissueAuthority` on the four rows.

### 3.3 Row changes

| ID | v1.0 status | v1.1 status | Change basis |
|---|---|---|---|
| `TUL-01` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D1/D2; B1 multitool evidence |
| `TEC-04` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D1/D2; B1 save schema/migration evidence |
| `MIS-32` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D1/D2; joint B1 data-architecture evidence |
| `TEC-01` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | D1/D2; joint B1 data-architecture evidence |

### 3.4 Preservation check

A structural comparison of the archived v1.0 JSON and the reissued v1.1 JSON
found:

- 329 rows before and after; row order identical.
- 325 rows with no field change.
- Exactly the four authorized rows changed in status/evidence/gap.
- No requirement ID, title, domain, phase, priority, dependency, acceptance
  criterion or test field changed for any row.
- Total remains 329.

## 4. Resulting counts

| Status | v1.0 | v1.1 |
|---|---:|---:|
| `VERIFIED_COMPLETE` | 36 | 40 |
| `PARTIALLY_IMPLEMENTED` | 100 | 96 |
| `NOT_IMPLEMENTED` | 159 | 159 |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 | 24 |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 | 2 |
| `BLOCKED` | 4 | 4 |
| `REQUIRES_OWNER_APPROVAL` | 3 | 3 |
| `SOURCE_NOT_AVAILABLE` | 1 | 1 |
| **Total** | **329** | **329** |

Phase 7A: 45 rows; 4 `VERIFIED_COMPLETE`; 41 open.

## 5. B2 gate handoff

The reissue establishes `TEC-01` as authoritatively `VERIFIED_COMPLETE`. This
is the direct dependency of both B2 requirements. The B2 dependency gate is
recorded separately in `PHASE_7A_B2_DEPENDENCY_GATE_REPORT.md`.

## 6. Rollback

The pre-reissue dataset is archived under
`Evidence/Master/Archive/`. The pre-B1 project rollback archive remains
untouched. B2 will create its own pre-implementation rollback point before any
code or asset move.
