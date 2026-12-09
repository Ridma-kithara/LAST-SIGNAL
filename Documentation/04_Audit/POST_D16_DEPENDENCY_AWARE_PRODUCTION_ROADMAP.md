# LAST SIGNAL — POST-D16 DEPENDENCY-AWARE PRODUCTION ROADMAP

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-AUDIT-ROADMAP-2026-12-04 |
| Version | 1.2 (final consistency correction) |
| Date of record | 4 December 2026 |
| Status | **FINAL CONSISTENCY CORRECTION — PLANNING ONLY — P01 UNAUTHORIZED — AWAITING OWNER REVIEW** |
| Scope | Post-D16 state of all 329 requirements, dependency and blocker register, corrected owner-decision treatment, minimum-prompt roadmap through Phase 11, quality/delivery plan and audit evidence |
| Authority | Decision support only. This report creates no implementation authorization, no canon change and no status change. |
| Supersedes | v1.1, preserved byte-for-byte at `Documentation/04_Audit/_superseded/POST_D16_DEPENDENCY_AWARE_PRODUCTION_ROADMAP_v1.1.md` (SHA-256 `0b3026ca0d37a2f35b4940b903b577de8e1b7b87e32c3bb56e19cc3f5dd49153`); v1.0 preserved at `_superseded/POST_D16_DEPENDENCY_AWARE_PRODUCTION_ROADMAP_v1.0.md` (`4aae1605df62812ce54b553b29896d79b16f58ec01f446910e16ccd424a637bc`). |
| Correction authority | `Documentation/04_Audit/POST_D16_ROADMAP_CORRECTION_AUDIT.md` v1.1 (final consistency correction pass) |
| Classification | Internal competition record |

> **Correction summary.** v1.1 corrected five governance/dependency statements in
> v1.0. This **v1.2 resolves three residual authority ambiguities** in v1.1:
> (A) `OD-3` versus `OD-3a` — D5 selects the custom radio and preserves the
> official register at 3/4; it does **not** approve a formal 3/4 descope. `OD-3a`
> is the separate formal descope action.
> (B) `OD-4` versus `OD-4a` — `OD-4` covers the 23-prompt sequence, the O-06
> documentation rebase and **P01 only**; it does **not** authorize the `GOV-13`
> dependency correction. That remains `OD-4a`.
> (C) `OD-1` versus the Bible change-log — recording a historical decision in a
> change log is a **documentation-recording action**, not a canon change. No
> substantive Bible edit, no scale change and no C-02 resolution is requested.
> The 23-prompt plan, the 329-row dataset, the 280-outstanding allocation and all
> statuses are unchanged.

> **Read-only boundary.** No Unity scene, script, prefab, material, texture, model,
> save schema, Story Bible content, Production Bible content, asset register or
> dataset row was modified to produce this corrected report. No test suite was
> executed. The only documentation files touched are this roadmap, its
> byte-for-byte preserved v1.0/v1.1 predecessors under `_superseded/`, and the
> correction report. No implementation batch has started.

> **Stop state.** The project is stopped at the post-D16 owner review point:
> Phase 7A is 11/45, dataset v1.4 is authoritative, `GOV-09` is blocked, B4/B5
> remain closed and B6/B7 remain deferred/not complete. This report does not
> reopen them.

---

## A. Current State Audit

### A.1 Method and evidence basis

This is a desk audit of the current project records, the v1.4 requirement dataset
and the Unity project tree. It independently re-read the files rather than
trusting earlier summaries. Current approved records outrank the unavailable
`Final.zip` and all pre-D16 snapshots.

| Check | Result |
|---|---|
| Dataset version | `1.4` |
| Rows | 329 |
| Unique IDs | 329 |
| Schema | 15 fields, correct order |
| JSON SHA-256 | `562f130ab5ccc33cb38d495303ab8623737a9e91da72e9804d70c8efb0a2b27f` |
| CSV SHA-256 | `7504cb9842280f9a49dcc241feaefc341add4fe6470d5f1e2a2bd3792482e333` |
| JSON size | 238,026 bytes |
| CSV size | 137,938 bytes |
| CSV regeneration | Byte-identical |
| JSON/CSV parity | 4,935 cells, 0 mismatches |
| Rows changed from v1.3 | Exactly `GOV-10`, `GOV-11` |
| Rows preserved from v1.3 | 327, field-for-field |
| v1.3 archive SHA-256 | `6256c0ed1b044f71a58eb62886769ec4e90cac2522191cf9517b46568bff0356` |
| Git repository | None |

The dataset is internally consistent. The counts embedded in the JSON match a
fresh recomputation from the rows.

### A.2 Status distribution

| Status | Count | Share |
|---|---:|---:|
| `VERIFIED_COMPLETE` | 49 | 14.9% |
| `PARTIALLY_IMPLEMENTED` | 89 | 27.1% |
| `NOT_IMPLEMENTED` | 159 | 48.3% |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 | 7.3% |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 | 0.6% |
| `BLOCKED` | 4 | 1.2% |
| `REQUIRES_OWNER_APPROVAL` | 1 | 0.3% |
| `SOURCE_NOT_AVAILABLE` | 1 | 0.3% |
| **Outstanding** | **280** | **85.1%** |

### A.3 Phase distribution (actual, not the stale register totals)

| Phase | Total | Verified | Partial | Not implemented | Visual upgrade | Other |
|---|---:|---:|---:|---:|---:|---:|
| 7A Canon Foundation | 45 | 11 | 8 | 26 | 0 | 0 |
| 7B Campaign and Narrative | 87 | 0 | 29 | 58 | 0 | 0 |
| 7C Gameplay Systems | 64 | 0 | 22 | 42 | 0 | 0 |
| 8A Character and Prop Art | 19 | 0 | 6 | 4 | 9 | 0 |
| 8B Environment and Lighting | 12 | 0 | 2 | 0 | 10 | 0 |
| 8C Animation and Audio Polish | 12 | 0 | 4 | 2 | 6 | 0 |
| 9 Technical and Accessibility | 41 | 0 | 15 | 26 | 0 | 0 |
| 10 Final Verification and Release | 7 | 0 | 3 | 0 | 0 | 3 blocked, 1 functional |
| OWNER | 5 | 2 | 0 | 1 | 0 | 1 blocked, 1 owner approval |
| EVIDENCE | 1 | 0 | 0 | 0 | 0 | 1 source unavailable |
| No phase (verified legacy rows) | 36 | 36 | 0 | 0 | 0 | 0 |

The earlier future-phase register still says 36 verified and 293 outstanding.
That is pre-D16. The current authoritative totals are **49 verified and 280
outstanding**. The register must be re-based before it is used as a work order.

### A.4 What actually exists in the Unity project

The project is a credible small vertical slice, not a campaign.

| Evidence | Observed |
|---|---|
| Unity version | `6000.6.7f1` |
| Render pipeline | URP `17.6.0` |
| Scenes | `MainMenu`, `Island_Phase4`, `Island_Phase5`, `Island_Phase6`, `AssetVerification` |
| Runtime scripts under `Assets/_Project/Scripts` | 103 C# files |
| All C# files under `Assets` | 120 |
| Data assets | 53 total: 6 missions, 36 objectives, 4 dialogue graphs, 1 enemy, 1 encounter, 4 frames, 1 region catalogue (10 regions), 8 species, 1 item |
| Playable missions | M1 and M2; M3–M6 exist as data, not as a complete campaign |
| Build output | 2.7 GB of local build artifacts |
| Missing packages for future phases | Input System, Timeline, Cinemachine, AI Navigation, Addressables |
| Current world slice | 260 m × 260 m, 48 m maximum height |
| Canon world target | 214 km² total, 70.3 km² playable, 143.7 km² scenic/HLOD, ~22 × 14 km, Mount Vessa 780 m |
| Current playable fraction | 0.0676 km², about 1/1,040th of the playable envelope |

The three later-phase package absences are not cosmetic. `TEC-07` (Input System),
`TEC-09` (Timeline/Cinemachine), `TEC-08` (Addressables/streaming) and `TEC-10`
(NavMesh/AI) cannot close until the corresponding packages are added and
validated.

### A.5 Verification baseline

The last executed gate set is the B3 set. It is real evidence for the slice, but
it is not a post-D16 re-run and it does not cover any open row.

| Gate | Last recorded result | Scope limitation |
|---|---:|---|
| EditMode | 86 / 86 passed | B3-time, Phase 7A slice |
| PlayMode (rendering enabled) | 33 / 33 passed | B3-time, Phase 7A slice |
| Focused B3 PlayMode | 3 / 3 passed | B3 features only |
| Phase 6 validation | 167 / 167 passed | Frozen Phase 6 content |
| Built-player smoke | 117 / 117 passed, exit 0 | macOS development build only |
| macOS build | Succeeded, 0 errors, 1 audited warning | Development build only |
| Windows / RTX 5050 | Not executed | `TEC-15` blocked |
| True 4K | Not measured | `TEC-16` blocked |
| Physical controller | Not executed | `TEC-24` blocked |
| Human playthrough / fun review | Not performed | No evidence |
| GPU profiler / frame capture | Not available | Visual target unmeasured |

The test counts must not be presented as coverage of Phase 7B–11. They cover the
existing slice and the B1/B2/B3 seam.

### A.6 Canon and visual state

| Canon rule | State |
|---|---|
| 214 km² total | Preserved in the Story Bible; not built |
| 70.3 km² playable | Preserved in the Story Bible; not built |
| 143.7 km² scenic/HLOD | Preserved; no HLOD world exists |
| 22 × 14 km extent | Preserved; current slice is 0.26 km square |
| Mount Vessa 780 m | Story canon preserved; Production Bible still carries 480/520 m conflict; C-02 deferred |
| Ten regions | All ten are named in one region catalogue; only a southern slice is playable |
| High-end photorealistic 4K PC target | Preserved; current art is low-poly and unmeasured |

The visual audit records 24 rows as `REQUIRES_VISUAL_QUALITY_UPGRADE`. The current
character is about 4,812 triangles with 15 materials and no blend shapes against
a 60,000-triangle / 4-material / 40-shape target. The current 58.7 fps at 1080p
Medium is achieved by low detail, not by an optimized realistic pipeline. No GPU
capture exists, so no 4K or photoreal claim can be made.

### A.7 Dependency reality

The dataset contains 442 dependency edges. Of these, **398 edges point at rows
that are still open**. Only **22 open rows have all direct dependencies verified**:

`GOV-09`, `GOV-12`, `CHR-07`, `EQP-01`, `SUR-05`, `SUR-06`, `SUR-08`, `SUR-11`,
`SUR-16`, `SUR-25`, `TUL-17`, `TUL-18`, `MIS-34`, `MIS-36`, `MIS-37`, `MIS-38`,
`MIS-39`, `UAC-02`, `TEC-20`, `TEC-26`, `TEC-27`, `TEC-31`.

Being dependency-ready is not the same as being safe to start. Two of the 22 are
owner/external items, several are single-system rows whose foundation is absent,
and the rest cannot form a coherent production increment alone.

**There are 35 strongly connected components with more than one node across the
full dataset. The pre-D16 O-06 analysis counted six because it deliberately
scoped itself to SCCs that *touch Phase 7A*.** Recomputing on dataset v1.4
reproduces exactly those six 7A-touching SCCs (sizes 36, 5, 4, 2, 2, 2). The 35
and the 6 are therefore both correct at their stated scopes; they are not
competing counts. The largest is a 36-node mission cycle. A dependency-aware
plan must treat cycles as authorized joint seams, not as tickets that wait on
each other.

### A.8 Cycles that materially change sequencing

| Cycle | Size | Why it matters |
|---|---:|---|
| `TUL-03` + `MIS-06`–`MIS-31` + `TUL-07`–`TUL-11` + `STO-04/09/11` + `ENV-04` | 36 | The whole campaign is one rolling seam; M6 needs the relay mast whose Ledger Core is only obtained in M28 |
| `ENV-06` + `MIS-01` + `MIS-02` + `STO-08` + `CHR-12` | 5 | The opening act and Wreck Coast are mutually defined |
| `STO-10` + `STO-07` + `CHR-22` + `UAC-11` | 4 | Dialogue runner, data, UI and trust are one seam |
| `UAC-24` + `UAC-25` + `STO-17` | 3 | The opening cinematic and premise are one seam |
| `CHR-01` + `CHR-02` + `CHR-03` | 3 | Rowan model, rig and facial rig are one seam |
| `ENV-01` + `ENV-02` + `ENV-03` | 3 | Island area, peak and playable envelope are one seam |
| `TEC-10` + `TEC-17` + `ENM-01` | 3 | Navigation, AI architecture and the first patrol are one seam |
| `CHR-25` + `TUL-16` + `ENM-06` | 3 | Player hit volumes, weapons and human combat are one seam |
| `ENV-17` + `ENV-25` + `ENV-26` | 3 | Coast, tides and swimming are one seam |
| `UAC-17` + `TEC-11` + `TEC-18` | 3 | Audio mixer, architecture and buses are one seam |
| `VIS-06` + `VIS-07` + `VIS-12` | 3 | Water, sky/weather and VFX are one seam |
| `VIS-02` + `TEC-13` | 2 | Lighting direction and baking budget are one seam |
| `TEC-14` + `TEC-15` | 2 | 1080p target and Windows parity cannot be separated |
| 22 further 2-node cycles | 2 each | Listed in the full register; all require joint delivery |

### A.9 Governance ordering defect found by this audit

`GOV-13` is `REQUIRES_OWNER_APPROVAL` and its dataset dependencies are
`ENV-01,ENV-02,ENV-03`. All three are `NOT_IMPLEMENTED` and all three sit in the
`ENV-01/ENV-02/ENV-03` 3-cycle. `GOV-13` is **not itself a node in any SCC**;
the defect is an **ordering inversion**: a decision that must precede the world
is encoded as depending on the world.

The canon-scale choice is already the recorded policy: **Option A-2** (214 km²
total, 70.3 km² playable, 143.7 km² scenic/HLOD, Mount Vessa 780 m) is recorded
as approved and binding in `PHASE_7A_GATE_STATUS.md` §5 and in the owner brief
referenced by the O-06 analysis. It must **not** be re-opened as a scale
question. However, no standalone signed `GOV-13` decision file exists, the
dossier still shows `O-01 PENDING`, and the dataset's own `GOV-13` evidence says
“No signed scope decision reconciles the two.” The gap is the **formal
transcription and record reconciliation**, not the choice.

This is a governance record defect, not a content defect. The treatment has two
strictly separate parts. **Documentation/reconciliation (`OD-1`/`OD-1a`):**
verify the existing A-2 record, reconcile its status and dependency references,
and — only if the owner separately authorizes that documentation-recording
action — add a historical change-log entry. **Formal disposition (`OD-4a`):**
correct or formally waive the inverted `GOV-13 → ENV-01/02/03` dependency with
explicit owner authority. A change-log entry records that a decision was made; it
is **not** a canon change and it does **not** resolve the C-02 height conflict.
No Bible content, scale value or canon text is edited by this report. The C-02
Mount Vessa 780 m / Production Bible 480–520 m conflict remains deferred under D6
and is not resolved by this correction.

### A.10 Documentation currency findings

| Record | Finding |
|---|---|
| `MASTER_FUTURE_PHASE_REQUIREMENTS_REGISTER.md` | Still says 36 verified / 293 outstanding; pre-D16 |
| `OWNER_DECISION_DOSSIER.md` | Still lists O-02 and O-03 as open (closed by D9/D10/D16) and O-01 as `PENDING` (A-2 policy is recorded in the gate status); re-base needed |
| `PHASE_7A_O06_DEPENDENCY_RESOLUTION_PROPOSAL.md` | Says six cycles, correctly **scoped to Phase 7A**; not an error against the 35 full-graph SCCs |
| `PHASE_7A_IMPLEMENTATION_HANDOVER.md` | Says 33 direct non-7A dependencies and six cycles; needs re-basing to v1.4 |
| `PHASE_7A_B4_B5_PREREQUISITE_ASSESSMENT.md` | Correct for B4/B5 closure, but pre-D16 |
| `GOV_13_ISLAND_SCALE_DECISION_ANALYSIS.md` | Valid analysis; signature block still blank, so the already-selected A-2 needs formal transcription |
| `PHASE_7A_GATE_STATUS.md` §5 | Records O-01 A-2 as approved and binding, but there is no standalone signed `GOV-13` record to match it |

These are documentation-currency defects. They do not change the dataset, but
they must not be used as current work orders without the re-basing in D20.

### A.11 Audit verdict

The project is **not production-complete and not Phase 7A-complete**. It has a
working slice, a strong test habit for that slice, and a large, well-inventoried
backlog. It does not have the campaign, cast, world, combat, dialogue, cinematics,
accessibility or realistic art that the canon requires. The biggest risks are the
canon-scale world, the 36-node campaign cycle and the number of phases that must
interleave.

---

## B. Dependency/Blocker Register

### B.1 Blocker classes

| Class | Rows / issue | Consequence |
|---|---|---|
| Commercial decision | `GOV-09`, `TUL-23` | Official asset set stays 3/4; radio remains non-official |
| External platform evidence | `TEC-15`, `TEC-16`, `TEC-24` | Windows parity, true 4K and physical controller cannot be claimed |
| External source | `GOV-12` | Organiser wording, weighting and submission rules cannot be independently verified |
| Owner scope record | `GOV-13` | A-2 is already the selected policy, but the signed scope decision and corrected dependency row are absent; any Bible change-log entry is a separate documentation-recording action, not a canon change; ordering inversion, not an SCC |
| Binding compliance position | O-05 / S-04 | D4 keeps S-04 binding; missing organiser rules must not be invented |
| Deferred canon conflict | C-02 / D6 | Story Bible 780 m and Production Bible 480/520 m remain in conflict; D6 deferral stands |
| Missing technical packages | Input System, Timeline, Cinemachine, AI Navigation, Addressables | `TEC-07/08/09/10` and their dependants cannot close |
| Dependency cycles | 35 SCCs | 36-node campaign seam and 3/4-node seams must be jointly delivered |
| Documentation currency | Register, dossier, O-06, handover | Stale counts and decisions can misdirect work if used unchanged |
| No version control | No Git repository | Rollback depends on archives, manifests and hashes |

### B.2 The four `BLOCKED` rows and the one source row

| ID | Status | Phase | Priority | Blocker | Closure requires |
|---|---|---|---|---|---|
| `GOV-09` | `BLOCKED` | OWNER | P0 | Official Fab Military Radio is `PAID_NOT_ACQUIRED`; no file, hash or licence | Licensed file, hash, licence, import and scene test |
| `TEC-15` | `BLOCKED` | 10 | P0 | Windows build exists but was never executed; no Windows host | Windows launch, smoke suite and macOS comparison |
| `TEC-16` | `BLOCKED` | 10 | P1 | 4K claim cannot be made | 4K measurement on the competition envelope or signed descope |
| `TEC-24` | `BLOCKED` | 10 | P1 | Physical controller not tested | Controller completes the smoke route |
| `GOV-12` | `SOURCE_NOT_AVAILABLE` | EVIDENCE | P1 | No organiser brief or judging rubric | Brief added and compliance mapping re-checked |
| `GOV-13` | `REQUIRES_OWNER_APPROVAL` | OWNER | P0 | A-2 selected as binding policy, but no standalone signed scope decision; dependency row inverted onto `ENV-01/02/03` | Formal A-2 transcription (OD-1a), corrected/waived dependency row (OD-4a); any change-log entry only as authorized documentation |
| `TUL-23` | `NOT_IMPLEMENTED` | OWNER | P0 | Depends on `GOV-09` | Official radio used as hero radio |

`TUL-23` is not marked `BLOCKED` in the dataset but is owner-gated through
`GOV-09`. It is counted in the owner queue, not in the implementation prompts.

### B.3 Full 329-row dependency and batch register

Legend: `VER` = verified complete, `PART` = partially implemented, `NOT` = not
implemented, `VIS` = requires visual quality upgrade, `FUNC` = requires
functional verification, `BLK` = blocked, `OWN` = requires owner approval,
`SRC` = source not available. `OD-1`/`OD-2`/`OD-3` are owner-decision actions, not
implementation prompts. Batch IDs `P01`–`P23` map to Section C.

| ID | Phase | Pri | Status | Direct dependencies (state) | Primary blocker / gate | Batch |
|---|---|---|---|---|---|---|
| GOV-01 | — | — | VER | — (none) | — (closed) | — |
| GOV-02 | — | — | VER | — (none) | — (closed) | — |
| GOV-03 | — | — | VER | — (none) | — (closed) | — |
| GOV-04 | — | — | VER | — (none) | — (closed) | — |
| GOV-05 | — | — | VER | — (none) | — (closed) | — |
| GOV-06 | — | — | VER | — (none) | — (closed) | — |
| GOV-07 | — | — | VER | — (none) | — (closed) | — |
| GOV-08 | 7A | P0 | VER | GOV-11:VER | — (closed) | — |
| GOV-09 | OWNER | P0 | BLK | — (none) | Commercial/owner decision: radio not acquired | OD-3 |
| GOV-10 | OWNER | P0 | VER | — (none) | — (closed) | — |
| GOV-11 | OWNER | P0 | VER | GOV-10:VER | — (closed) | — |
| GOV-12 | EVIDENCE | P1 | SRC | — (none) | External source unavailable | OD-2 |
| STO-01 | 7B | P1 | PART | MIS-01:PART, MIS-02:PART, UAC-25:PART | Blocked by MIS-01, MIS-02, UAC-25 | P10 |
| STO-02 | 7B | P0 | NOT | MIS-07:NOT, MIS-19:NOT, MIS-30:NOT | Blocked by MIS-07, MIS-19, MIS-30 | P15 |
| STO-03 | 7B | P0 | PART | MIS-03:PART, MIS-07:NOT, MIS-31:NOT | Blocked by MIS-03, MIS-07, MIS-31 | P15 |
| STO-04 | 7B | P0 | NOT | MIS-31:NOT, MIS-36:PART, TUL-11:NOT | Blocked by MIS-31, MIS-36, TUL-11 | P15 |
| STO-05 | 7A | P0 | NOT | CHR-08:NOT, ENV-07:PART, ENM-01:NOT | Blocked by CHR-08, ENV-07, ENM-01 | P10 |
| STO-06 | 7A | P0 | PART | CHR-08:NOT, CHR-21:NOT | Blocked by CHR-08, CHR-21 | P11 |
| STO-07 | 7A | P0 | NOT | UAC-11:NOT, STO-10:NOT | Blocked by UAC-11, STO-10 | P11 |
| STO-08 | 7B | P0 | PART | MIS-02:PART, TUL-02:PART | Blocked by MIS-02, TUL-02 | P10 |
| STO-09 | 7B | P0 | NOT | STO-04:NOT, TUL-10:NOT | Blocked by STO-04, TUL-10 | P15 |
| STO-10 | 7C | P1 | NOT | STO-05:NOT, STO-07:NOT | Blocked by STO-05, STO-07 | P11 |
| STO-11 | 7B | P0 | PART | ENV-04:PART, TUL-09:NOT, TUL-11:NOT | Blocked by ENV-04, TUL-09, TUL-11 | P15 |
| STO-12 | 7B | P1 | NOT | MIS-28:NOT | Blocked by MIS-28 | P15 |
| STO-13 | 7B | P0 | NOT | STO-04:NOT | Blocked by STO-04 | P15 |
| STO-14 | — | — | VER | — (none) | — (closed) | — |
| STO-15 | 7A | P1 | PART | SUR-22:PART, MIS-02:PART | Blocked by SUR-22, MIS-02 | P17 |
| STO-16 | 7B | P2 | PART | STO-03:PART | Blocked by STO-03 | P15 |
| STO-17 | 7B | P1 | PART | UAC-25:PART | Blocked by UAC-25 | P10 |
| CHR-01 | 8A | P0 | VIS | CHR-02:PART, CHR-03:NOT | Blocked by CHR-02, CHR-03 | P01 |
| CHR-02 | 8A | P0 | PART | CHR-01:VIS | Blocked by CHR-01 | P01 |
| CHR-03 | 8A | P0 | NOT | CHR-01:VIS | Blocked by CHR-01 | P01 |
| CHR-04 | 8A | P1 | VIS | CHR-01:VIS, EQP-01:PART | Blocked by CHR-01, EQP-01 | P21 |
| CHR-05 | — | — | VER | — (none) | — (closed) | — |
| CHR-06 | — | — | VER | — (none) | — (closed) | — |
| CHR-07 | 8C | P1 | VIS | CHR-06:VER | No open dependency; own acceptance evidence outstanding | P21 |
| CHR-08 | 7A | P0 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-09 | 7A | P0 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-10 | 7A | P0 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-11 | 7A | P0 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-12 | 7A | P0 | NOT | CHR-02:PART, MIS-02:PART | Blocked by CHR-02, MIS-02 | P10 |
| CHR-13 | 7A | P0 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-14 | 7A | P0 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-15 | 7A | P0 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-16 | 7A | P1 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-17 | 7A | P2 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-18 | 7A | P1 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-19 | 7A | P2 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-20 | 7A | P2 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-21 | 7A | P2 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| CHR-22 | 7A | P0 | NOT | UAC-11:NOT, STO-07:NOT | Blocked by UAC-11, STO-07 | P11 |
| CHR-23 | 7C | P0 | NOT | TEC-17:NOT, CHR-22:NOT | Blocked by TEC-17, CHR-22 | P11 |
| CHR-24 | 8A | P1 | NOT | CHR-01:VIS | Blocked by CHR-01 | P01 |
| CHR-25 | 7C | P1 | PART | CHR-02:PART, ENM-06:NOT | Blocked by CHR-02, ENM-06 | P07 |
| CHR-26 | 8A | P1 | PART | CHR-01:VIS | Blocked by CHR-01 | P01 |
| CHR-27 | 8C | P1 | NOT | TEC-18:NOT | Blocked by TEC-18 | P16 |
| EQP-01 | 7C | P0 | PART | SUR-17:VER | No open dependency; own acceptance evidence outstanding | P04 |
| EQP-02 | 7C | P1 | NOT | EQP-01:PART | Blocked by EQP-01 | P04 |
| EQP-03 | 7C | P1 | NOT | EQP-01:PART | Blocked by EQP-01 | P04 |
| EQP-04 | 7C | P1 | NOT | EQP-01:PART | Blocked by EQP-01 | P04 |
| EQP-05 | 7C | P2 | NOT | EQP-01:PART, ENV-27:NOT | Blocked by EQP-01, ENV-27 | P10 |
| EQP-06 | 7C | P1 | NOT | EQP-01:PART, TUL-25:NOT | Blocked by EQP-01, TUL-25 | P07 |
| EQP-07 | 7C | P0 | NOT | TUL-04:NOT | Blocked by TUL-04 | P07 |
| EQP-08 | 7C | P0 | NOT | TUL-08:NOT | Blocked by TUL-08 | P15 |
| EQP-09 | 8A | P1 | NOT | EQP-01:PART | Blocked by EQP-01 | P21 |
| EQP-10 | 7C | P2 | NOT | EQP-01:PART, SUR-04:VER | Blocked by EQP-01 | P04 |
| EQP-11 | — | — | VER | — (none) | — (closed) | — |
| WLD-01 | 7A | P1 | NOT | WLD-07:PART | Blocked by WLD-07 | P08 |
| WLD-02 | 7A | P1 | PART | WLD-08:PART, WLD-09:PART | Blocked by WLD-08, WLD-09 | P08 |
| WLD-03 | 7A | P2 | NOT | WLD-07:PART, ENV-26:NOT | Blocked by WLD-07, ENV-26 | P08 |
| WLD-04 | 7A | P2 | NOT | WLD-07:PART | Blocked by WLD-07 | P08 |
| WLD-05 | 7A | P2 | NOT | WLD-07:PART | Blocked by WLD-07 | P08 |
| WLD-06 | 7A | P2 | PART | WLD-08:PART, WLD-10:NOT | Blocked by WLD-08, WLD-10 | P08 |
| WLD-07 | 8A | P1 | PART | WLD-15:VIS | Blocked by WLD-15 | P08 |
| WLD-08 | 8C | P1 | PART | WLD-07:PART | Blocked by WLD-07 | P08 |
| WLD-09 | 7C | P1 | PART | WLD-01:NOT, WLD-03:NOT, WLD-04:NOT, WLD-05:NOT | Blocked by WLD-01, WLD-03, WLD-04, WLD-05 | P08 |
| WLD-10 | 7C | P1 | NOT | WLD-09:PART, SUR-13:NOT | Blocked by WLD-09, SUR-13 | P08 |
| WLD-11 | 7C | P2 | NOT | ENM-07:NOT, WLD-10:NOT | Blocked by ENM-07, WLD-10 | P08 |
| WLD-12 | — | — | VER | — (none) | — (closed) | — |
| WLD-13 | 8C | P2 | PART | TEC-18:NOT | Blocked by TEC-18 | P16 |
| WLD-14 | — | — | VER | — (none) | — (closed) | — |
| WLD-15 | 8A | P1 | VIS | WLD-07:PART | Blocked by WLD-07 | P08 |
| WLD-16 | — | — | VER | — (none) | — (closed) | — |
| WLD-17 | — | — | VER | — (none) | — (closed) | — |
| ENM-01 | 7C | P0 | NOT | CHR-10:NOT, TEC-17:NOT | Blocked by CHR-10, TEC-17 | P06 |
| ENM-02 | 7C | P1 | NOT | CHR-11:NOT, TEC-17:NOT | Blocked by CHR-11, TEC-17 | P06 |
| ENM-03 | 7C | P1 | NOT | CHR-15:NOT, TEC-17:NOT | Blocked by CHR-15, TEC-17 | P06 |
| ENM-04 | 7C | P2 | NOT | STO-05:NOT | Blocked by STO-05 | P11 |
| ENM-05 | 7B | P1 | NOT | STO-04:NOT, TUL-15:VER | Blocked by STO-04 | P15 |
| ENM-06 | 7C | P0 | NOT | TUL-16:NOT, CHR-25:PART | Blocked by TUL-16, CHR-25 | P07 |
| ENM-07 | 7C | P0 | NOT | ENM-06:NOT, TEC-17:NOT | Blocked by ENM-06, TEC-17 | P07 |
| ENM-08 | 7C | P1 | NOT | ENM-06:NOT, ENM-07:NOT | Blocked by ENM-06, ENM-07 | P07 |
| ENM-09 | 7B | P1 | NOT | MIS-30:NOT | Blocked by MIS-30 | P15 |
| ENM-10 | 7C | P1 | NOT | ENM-01:NOT, TEC-17:NOT | Blocked by ENM-01, TEC-17 | P06 |
| ENM-11 | 7C | P1 | NOT | CHR-22:NOT, TEC-18:NOT | Blocked by CHR-22, TEC-18 | P16 |
| ENM-12 | 7A | P0 | NOT | CHR-02:PART | Blocked by CHR-02 | P05 |
| ENM-13 | 7C | P1 | NOT | STO-10:NOT, ENM-03:NOT | Blocked by STO-10, ENM-03 | P11 |
| ENM-14 | 7C | P2 | PART | WLD-02:PART | Blocked by WLD-02 | P08 |
| ENM-15 | 7C | P2 | NOT | CHR-22:NOT, TEC-17:NOT | Blocked by CHR-22, TEC-17 | P11 |
| ENV-01 | 7B | P0 | NOT | ENV-02:NOT, ENV-03:NOT | Blocked by ENV-02, ENV-03 | P02 |
| ENV-02 | 7B | P0 | NOT | ENV-01:NOT | Blocked by ENV-01 | P02 |
| ENV-03 | 7B | P0 | NOT | ENV-01:NOT | Blocked by ENV-01 | P02 |
| ENV-04 | 7B | P0 | PART | TUL-11:NOT, STO-11:PART | Blocked by TUL-11, STO-11 | P15 |
| ENV-05 | 7B | P0 | NOT | ENV-15:PART | Blocked by ENV-15 | P09 |
| ENV-06 | 7B | P0 | PART | MIS-01:PART, MIS-02:PART | Blocked by MIS-01, MIS-02 | P10 |
| ENV-07 | 7B | P0 | PART | CHR-13:NOT, CHR-18:NOT, STO-05:NOT | Blocked by CHR-13, CHR-18, STO-05 | P10 |
| ENV-08 | 7B | P0 | PART | WLD-01:NOT, ENV-27:NOT | Blocked by WLD-01, ENV-27 | P09 |
| ENV-09 | 7B | P0 | NOT | ENV-20:NOT | Blocked by ENV-20 | P09 |
| ENV-10 | 7B | P0 | PART | ENV-22:NOT | Blocked by ENV-22 | P09 |
| ENV-11 | 7B | P1 | NOT | ENV-21:NOT | Blocked by ENV-21 | P09 |
| ENV-12 | 7B | P0 | PART | ENV-19:NOT | Blocked by ENV-19 | P09 |
| ENV-13 | 7B | P1 | NOT | ENV-01:NOT | Blocked by ENV-01 | P02 |
| ENV-14 | 7B | P0 | PART | ENV-22:NOT, TUL-13:VER | Blocked by ENV-22 | P09 |
| ENV-15 | 7B | P0 | PART | ENV-05:NOT | Blocked by ENV-05 | P09 |
| ENV-16 | 7B | P0 | PART | ENV-12:PART, TUL-12:PART | Blocked by ENV-12, TUL-12 | P12 |
| ENV-17 | 7B | P1 | PART | ENV-01:NOT, ENV-25:NOT | Blocked by ENV-01, ENV-25 | P03 |
| ENV-18 | 8B | P1 | PART | ENV-08:PART | Blocked by ENV-08 | P09 |
| ENV-19 | 7B | P0 | NOT | ENV-12:PART | Blocked by ENV-12 | P09 |
| ENV-20 | 7B | P0 | NOT | ENV-09:NOT | Blocked by ENV-09 | P09 |
| ENV-21 | 7B | P1 | NOT | ENV-11:NOT | Blocked by ENV-11 | P09 |
| ENV-22 | 7B | P0 | NOT | ENV-10:PART, ENV-14:PART, ENV-15:PART | Blocked by ENV-10, ENV-14, ENV-15 | P09 |
| ENV-23 | — | — | VER | — (none) | — (closed) | — |
| ENV-24 | — | — | VER | — (none) | — (closed) | — |
| ENV-25 | 7C | P1 | NOT | ENV-17:PART, ENV-26:NOT | Blocked by ENV-17, ENV-26 | P03 |
| ENV-26 | 7C | P1 | NOT | ENV-25:NOT | Blocked by ENV-25 | P03 |
| ENV-27 | 7C | P1 | NOT | ENV-22:NOT | Blocked by ENV-22 | P09 |
| ENV-28 | — | — | VER | — (none) | — (closed) | — |
| ENV-29 | — | — | VER | — (none) | — (closed) | — |
| ENV-30 | 7B | P1 | PART | ENV-06:PART, ENV-07:PART | Blocked by ENV-06, ENV-07 | P10 |
| ENV-31 | 7B | P1 | PART | ENV-01:NOT | Blocked by ENV-01 | P02 |
| ENV-32 | — | — | VER | — (none) | — (closed) | — |
| ENV-33 | 8B | P0 | VIS | ENV-01:NOT, ENV-18:PART, VIS-08:VIS | Blocked by ENV-01, ENV-18, VIS-08 | P20 |
| SUR-01 | — | — | VER | — (none) | — (closed) | — |
| SUR-02 | — | — | VER | — (none) | — (closed) | — |
| SUR-03 | 7C | P1 | PART | EQP-01:PART | Blocked by EQP-01 | P04 |
| SUR-04 | — | — | VER | — (none) | — (closed) | — |
| SUR-05 | 7C | P1 | PART | SUR-01:VER | No open dependency; own acceptance evidence outstanding | P04 |
| SUR-06 | 7C | P1 | PART | SUR-01:VER, SUR-07:VER | No open dependency; own acceptance evidence outstanding | P04 |
| SUR-07 | — | — | VER | — (none) | — (closed) | — |
| SUR-08 | 7C | P1 | NOT | SUR-07:VER | No open dependency; own acceptance evidence outstanding | P04 |
| SUR-09 | 7C | P1 | NOT | SUR-08:NOT | Blocked by SUR-08 | P04 |
| SUR-10 | 7C | P1 | PART | SUR-08:NOT, SUR-19:VER | Blocked by SUR-08 | P04 |
| SUR-11 | 7C | P2 | PART | SUR-19:VER | No open dependency; own acceptance evidence outstanding | P04 |
| SUR-12 | 7C | P2 | NOT | SUR-10:PART, ENV-26:NOT | Blocked by SUR-10, ENV-26 | P04 |
| SUR-13 | 7C | P2 | NOT | SUR-11:PART | Blocked by SUR-11 | P04 |
| SUR-14 | 7C | P1 | NOT | WLD-10:NOT | Blocked by WLD-10 | P08 |
| SUR-15 | 7C | P2 | PART | SUR-09:NOT, SUR-20:VER | Blocked by SUR-09 | P04 |
| SUR-16 | 7C | P2 | PART | SUR-01:VER | No open dependency; own acceptance evidence outstanding | P04 |
| SUR-17 | — | — | VER | — (none) | — (closed) | — |
| SUR-18 | 7C | P1 | PART | TUL-21:PART | Blocked by TUL-21 | P04 |
| SUR-19 | — | — | VER | — (none) | — (closed) | — |
| SUR-20 | — | — | VER | — (none) | — (closed) | — |
| SUR-21 | 7C | P1 | PART | ENV-23:VER, ENV-25:NOT | Blocked by ENV-25 | P04 |
| SUR-22 | 7C | P1 | PART | UAC-04:PART | Blocked by UAC-04 | P17 |
| SUR-23 | 9 | P1 | NOT | UAC-03:NOT | Blocked by UAC-03 | P17 |
| SUR-24 | 7C | P1 | NOT | STO-10:NOT, SUR-20:VER | Blocked by STO-10 | P11 |
| SUR-25 | 7C | P2 | NOT | SUR-07:VER | No open dependency; own acceptance evidence outstanding | P04 |
| SUR-26 | 7C | P2 | NOT | ENV-31:PART | Blocked by ENV-31 | P02 |
| SUR-27 | — | — | VER | — (none) | — (closed) | — |
| SUR-28 | 7C | P1 | PART | UAC-29:PART | Blocked by UAC-29 | P17 |
| SUR-29 | 7C | P1 | NOT | ENM-07:NOT, WLD-11:NOT | Blocked by ENM-07, WLD-11 | P08 |
| SUR-30 | 7A | P2 | PART | SUR-05:PART | Blocked by SUR-05 | P04 |
| TUL-01 | 7A | P1 | VER | TUL-20:VER | — (closed) | — |
| TUL-02 | 7A | P0 | PART | UAC-05:PART | Blocked by UAC-05 | P10 |
| TUL-03 | 7A | P1 | NOT | MIS-07:NOT | Blocked by MIS-07 | P12 |
| TUL-04 | 7A | P2 | NOT | EQP-06:NOT | Blocked by EQP-06 | P07 |
| TUL-05 | 7A | P1 | NOT | UAC-11:NOT | Blocked by UAC-11 | P11 |
| TUL-06 | 7A | P1 | VER | TUL-14:VER | — (closed) | — |
| TUL-07 | 7B | P0 | NOT | MIS-09:NOT, MIS-13:NOT, MIS-18:NOT | Blocked by MIS-09, MIS-13, MIS-18 | P12 |
| TUL-08 | 7B | P0 | NOT | MIS-25:NOT, MIS-30:NOT | Blocked by MIS-25, MIS-30 | P15 |
| TUL-09 | 7B | P0 | NOT | MIS-29:NOT | Blocked by MIS-29 | P15 |
| TUL-10 | 7B | P0 | NOT | MIS-31:NOT | Blocked by MIS-31 | P15 |
| TUL-11 | 7B | P0 | NOT | MIS-28:NOT | Blocked by MIS-28 | P14 |
| TUL-12 | 7B | P0 | PART | UAC-10:NOT | Blocked by UAC-10 | P12 |
| TUL-13 | 7A | P0 | VER | GOV-08:VER | — (closed) | — |
| TUL-14 | 7A | P0 | VER | GOV-08:VER | — (closed) | — |
| TUL-15 | 7A | P0 | VER | GOV-08:VER | — (closed) | — |
| TUL-16 | 7C | P0 | NOT | ENM-06:NOT | Blocked by ENM-06 | P07 |
| TUL-17 | 7C | P0 | NOT | TUL-01:VER | No open dependency; own acceptance evidence outstanding | P07 |
| TUL-18 | 7C | P1 | NOT | TUL-01:VER | No open dependency; own acceptance evidence outstanding | P07 |
| TUL-19 | 7C | P1 | NOT | TUL-04:NOT, TUL-18:NOT | Blocked by TUL-04, TUL-18 | P07 |
| TUL-20 | — | — | VER | — (none) | — (closed) | — |
| TUL-21 | 7C | P1 | PART | SUR-18:PART | Blocked by SUR-18 | P04 |
| TUL-22 | — | — | VER | — (none) | — (closed) | — |
| TUL-23 | OWNER | P0 | NOT | GOV-09:BLK | Owner-gated by GOV-09 | OD-3 |
| TUL-24 | 8A | P1 | PART | VIS-11:VIS | Blocked by VIS-11 | P21 |
| TUL-25 | 8A | P2 | NOT | TUL-17:NOT | Blocked by TUL-17 | P07 |
| TUL-26 | 7A | P2 | PART | ENV-30:PART | Blocked by ENV-30 | P11 |
| MIS-01 | 7B | P0 | PART | STO-17:PART, CHR-12:NOT, ENV-06:PART | Blocked by STO-17, CHR-12, ENV-06 | P10 |
| MIS-02 | 7B | P0 | PART | MIS-01:PART, STO-08:PART | Blocked by MIS-01, STO-08 | P10 |
| MIS-03 | 7B | P1 | PART | MIS-02:PART, SUR-08:NOT, SUR-10:PART | Blocked by MIS-02, SUR-08, SUR-10 | P10 |
| MIS-04 | 7B | P0 | PART | MIS-03:PART, ENM-01:NOT | Blocked by MIS-03, ENM-01 | P10 |
| MIS-05 | 7B | P0 | PART | MIS-04:PART, CHR-13:NOT, ENV-07:PART | Blocked by MIS-04, CHR-13, ENV-07 | P10 |
| MIS-06 | 7B | P0 | PART | MIS-05:PART, TUL-12:PART, ENV-04:PART | Blocked by MIS-05, TUL-12, ENV-04 | P12 |
| MIS-07 | 7B | P0 | NOT | MIS-06:PART, TUL-03:NOT, WLD-01:NOT | Blocked by MIS-06, TUL-03, WLD-01 | P12 |
| MIS-08 | 7B | P0 | NOT | MIS-07:NOT, TUL-15:VER, ENV-18:PART | Blocked by MIS-07, ENV-18 | P12 |
| MIS-09 | 7B | P0 | NOT | MIS-08:NOT, ENV-20:NOT, TUL-07:NOT, ENM-01:NOT | Blocked by MIS-08, ENV-20, TUL-07, ENM-01 | P12 |
| MIS-10 | 7B | P0 | NOT | MIS-09:NOT, STO-09:NOT | Blocked by MIS-09, STO-09 | P12 |
| MIS-11 | 7B | P0 | NOT | MIS-10:NOT, ENV-22:NOT, ENV-26:NOT | Blocked by MIS-10, ENV-22, ENV-26 | P12 |
| MIS-12 | 7B | P0 | NOT | MIS-11:NOT, EQP-07:NOT | Blocked by MIS-11, EQP-07 | P12 |
| MIS-13 | 7B | P0 | NOT | MIS-12:NOT, TUL-07:NOT, CHR-14:NOT, ENV-22:NOT | Blocked by MIS-12, TUL-07, CHR-14, ENV-22 | P12 |
| MIS-14 | 7B | P0 | NOT | MIS-13:NOT, ENM-01:NOT, TUL-15:VER | Blocked by MIS-13, ENM-01 | P12 |
| MIS-15 | 7B | P0 | NOT | MIS-14:NOT, ENV-19:NOT, TUL-05:NOT | Blocked by MIS-14, ENV-19, TUL-05 | P13 |
| MIS-16 | 7B | P0 | NOT | MIS-15:NOT, CHR-15:NOT, STO-10:NOT | Blocked by MIS-15, CHR-15, STO-10 | P13 |
| MIS-17 | 7B | P0 | NOT | MIS-16:NOT, ENV-19:NOT, TUL-15:VER | Blocked by MIS-16, ENV-19 | P13 |
| MIS-18 | 7B | P0 | NOT | MIS-17:NOT, TUL-05:NOT | Blocked by MIS-17, TUL-05 | P13 |
| MIS-19 | 7B | P0 | NOT | MIS-18:NOT, ENV-11:NOT, CHR-11:NOT | Blocked by MIS-18, ENV-11, CHR-11 | P13 |
| MIS-20 | 7B | P0 | NOT | MIS-19:NOT, TUL-11:NOT | Blocked by MIS-19, TUL-11 | P13 |
| MIS-21 | 7B | P0 | NOT | MIS-20:NOT, CHR-18:NOT, CHR-14:NOT | Blocked by MIS-20, CHR-18, CHR-14 | P13 |
| MIS-22 | 7B | P0 | NOT | MIS-21:NOT, CHR-09:NOT, STO-07:NOT | Blocked by MIS-21, CHR-09, STO-07 | P13 |
| MIS-23 | 7B | P0 | NOT | MIS-22:NOT, ENM-01:NOT, ENV-07:PART | Blocked by MIS-22, ENM-01, ENV-07 | P14 |
| MIS-24 | 7B | P1 | NOT | MIS-23:NOT, ENV-13:NOT, ENV-27:NOT | Blocked by MIS-23, ENV-13, ENV-27 | P14 |
| MIS-25 | 7B | P1 | NOT | MIS-24:NOT, ENV-13:NOT, TUL-08:NOT | Blocked by MIS-24, ENV-13, TUL-08 | P14 |
| MIS-26 | 7B | P0 | NOT | MIS-25:NOT, CHR-08:NOT, ENV-22:NOT | Blocked by MIS-25, CHR-08, ENV-22 | P14 |
| MIS-27 | 7B | P0 | NOT | MIS-26:NOT, ENV-05:NOT, ENV-27:NOT | Blocked by MIS-26, ENV-05, ENV-27 | P14 |
| MIS-28 | 7B | P0 | NOT | MIS-27:NOT, TUL-11:NOT, STO-09:NOT | Blocked by MIS-27, TUL-11, STO-09 | P14 |
| MIS-29 | 7B | P1 | NOT | MIS-28:NOT, TUL-09:NOT | Blocked by MIS-28, TUL-09 | P15 |
| MIS-30 | 7B | P0 | NOT | MIS-28:NOT, ENM-06:NOT, ENM-08:NOT, TUL-08:NOT | Blocked by MIS-28, ENM-06, ENM-08, TUL-08 | P15 |
| MIS-31 | 7B | P0 | NOT | MIS-30:NOT, STO-04:NOT, TUL-10:NOT, TUL-11:NOT | Blocked by MIS-30, STO-04, TUL-10, TUL-11 | P15 |
| MIS-32 | 7A | P0 | VER | TEC-01:VER | — (closed) | — |
| MIS-33 | — | — | VER | — (none) | — (closed) | — |
| MIS-34 | 9 | P1 | NOT | MIS-33:VER | No open dependency; own acceptance evidence outstanding | P17 |
| MIS-35 | 10 | P0 | PART | MIS-01:PART | Blocked by MIS-01 | P22 |
| MIS-36 | 7B | P0 | PART | MIS-32:VER | No open dependency; own acceptance evidence outstanding | P12 |
| MIS-37 | 7B | P1 | NOT | MIS-32:VER | No open dependency; own acceptance evidence outstanding | P12 |
| MIS-38 | 9 | P1 | PART | MIS-33:VER | No open dependency; own acceptance evidence outstanding | P17 |
| MIS-39 | 7C | P2 | PART | MIS-33:VER | No open dependency; own acceptance evidence outstanding | P17 |
| MIS-40 | 7B | P0 | NOT | MIS-32:VER, UAC-25:PART | Blocked by UAC-25 | P12 |
| UAC-01 | 9 | P1 | PART | UAC-02:PART | Blocked by UAC-02 | P17 |
| UAC-02 | 7C | P1 | PART | TEC-04:VER | No open dependency; own acceptance evidence outstanding | P17 |
| UAC-03 | 7C | P1 | NOT | SUR-23:NOT | Blocked by SUR-23 | P17 |
| UAC-04 | 7C | P1 | PART | UAC-21:NOT, ACC-03:NOT | Blocked by UAC-21, ACC-03 | P17 |
| UAC-05 | 7C | P1 | PART | TUL-02:PART, UAC-07:PART | Blocked by TUL-02, UAC-07 | P10 |
| UAC-06 | — | — | VER | — (none) | — (closed) | — |
| UAC-07 | 7B | P1 | PART | ENV-31:PART | Blocked by ENV-31 | P02 |
| UAC-08 | 7B | P1 | PART | STO-15:PART | Blocked by STO-15 | P17 |
| UAC-09 | — | — | VER | — (none) | — (closed) | — |
| UAC-10 | 7B | P0 | NOT | TUL-12:PART | Blocked by TUL-12 | P12 |
| UAC-11 | 7A | P0 | NOT | CHR-22:NOT | Blocked by CHR-22 | P11 |
| UAC-12 | 7B | P0 | NOT | TUL-09:NOT, ACC-16:NOT | Blocked by TUL-09, ACC-16 | P15 |
| UAC-13 | 9 | P1 | PART | UAC-14:PART | Blocked by UAC-14 | P17 |
| UAC-14 | 9 | P0 | PART | ACC-01:PART | Blocked by ACC-01 | P17 |
| UAC-15 | 7C | P2 | PART | UAC-04:PART | Blocked by UAC-04 | P17 |
| UAC-16 | 9 | P0 | PART | ACC-08:NOT, UAC-04:PART | Blocked by ACC-08, UAC-04 | P17 |
| UAC-17 | 9 | P0 | NOT | TEC-18:NOT | Blocked by TEC-18 | P16 |
| UAC-18 | — | — | VER | — (none) | — (closed) | — |
| UAC-19 | 8C | P1 | NOT | UAC-17:NOT | Blocked by UAC-17 | P16 |
| UAC-20 | 8C | P0 | PART | UAC-17:NOT | Blocked by UAC-17 | P16 |
| UAC-21 | 7B | P0 | NOT | CHR-22:NOT | Blocked by CHR-22 | P11 |
| UAC-22 | 8C | P1 | PART | TEC-18:NOT | Blocked by TEC-18 | P16 |
| UAC-23 | 9 | P0 | NOT | ACC-01:PART | Blocked by ACC-01 | P18 |
| UAC-24 | 7B | P0 | NOT | STO-17:PART | Blocked by STO-17 | P10 |
| UAC-25 | 7B | P1 | PART | UAC-24:NOT | Blocked by UAC-24 | P10 |
| UAC-26 | 7B | P0 | NOT | UAC-27:NOT | Blocked by UAC-27 | P16 |
| UAC-27 | 7B | P0 | NOT | TEC-09:NOT, UAC-11:NOT | Blocked by TEC-09, UAC-11 | P16 |
| UAC-28 | 7B | P1 | NOT | STO-04:NOT | Blocked by STO-04 | P15 |
| UAC-29 | 7C | P1 | PART | SUR-28:PART | Blocked by SUR-28 | P17 |
| UAC-30 | 8C | P1 | VIS | VIS-14:VIS | Blocked by VIS-14 | P21 |
| UAC-31 | 8C | P1 | VIS | UAC-26:NOT | Blocked by UAC-26 | P21 |
| ACC-01 | 9 | P0 | PART | UAC-11:NOT | Blocked by UAC-11 | P17 |
| ACC-02 | 9 | P0 | NOT | ACC-01:PART | Blocked by ACC-01 | P17 |
| ACC-03 | 9 | P0 | NOT | UAC-04:PART | Blocked by UAC-04 | P17 |
| ACC-04 | 9 | P0 | PART | ACC-05:NOT | Blocked by ACC-05 | P18 |
| ACC-05 | 9 | P0 | NOT | ACC-04:PART | Blocked by ACC-04 | P18 |
| ACC-06 | 9 | P1 | NOT | UAC-14:PART | Blocked by UAC-14 | P17 |
| ACC-07 | 9 | P0 | NOT | VIS-12:VIS | Blocked by VIS-12 | P20 |
| ACC-08 | 9 | P0 | NOT | UAC-16:PART | Blocked by UAC-16 | P17 |
| ACC-09 | 9 | P1 | NOT | UAC-16:PART | Blocked by UAC-16 | P18 |
| ACC-10 | 9 | P0 | NOT | TEC-07:PART | Blocked by TEC-07 | P18 |
| ACC-11 | 9 | P1 | NOT | ACC-10:NOT | Blocked by ACC-10 | P18 |
| ACC-12 | 9 | P1 | NOT | ACC-11:NOT | Blocked by ACC-11 | P18 |
| ACC-13 | 9 | P1 | NOT | UAC-03:NOT | Blocked by UAC-03 | P18 |
| ACC-14 | 9 | P0 | NOT | UAC-17:NOT | Blocked by UAC-17 | P18 |
| ACC-15 | 9 | P1 | PART | UAC-13:PART, UAC-27:NOT | Blocked by UAC-13, UAC-27 | P18 |
| ACC-16 | 9 | P1 | NOT | UAC-12:NOT | Blocked by UAC-12 | P15 |
| ACC-17 | 9 | P1 | NOT | UAC-14:PART | Blocked by UAC-14 | P18 |
| TEC-01 | 7A | P0 | VER | MIS-32:VER | — (closed) | — |
| TEC-02 | 7A | P1 | VER | TEC-01:VER | — (closed) | — |
| TEC-03 | 7A | P0 | PART | ENV-01:NOT | Blocked by ENV-01 | P02 |
| TEC-04 | 7A | P0 | VER | MIS-33:VER | — (closed) | — |
| TEC-05 | — | — | VER | — (none) | — (closed) | — |
| TEC-06 | 7A | P1 | VER | TEC-01:VER | — (closed) | — |
| TEC-07 | 9 | P0 | PART | ACC-10:NOT | Blocked by ACC-10 | P18 |
| TEC-08 | 9 | P1 | NOT | TEC-03:PART | Blocked by TEC-03 | P19 |
| TEC-09 | 7B | P0 | NOT | UAC-27:NOT | Blocked by UAC-27 | P16 |
| TEC-10 | 7C | P0 | NOT | ENM-01:NOT | Blocked by ENM-01 | P06 |
| TEC-11 | 9 | P0 | NOT | UAC-17:NOT | Blocked by UAC-17 | P16 |
| TEC-12 | — | — | VER | — (none) | — (closed) | — |
| TEC-13 | 8B | P1 | PART | VIS-02:VIS | Blocked by VIS-02 | P20 |
| TEC-14 | 9 | P0 | PART | TEC-15:BLK | Blocked by TEC-15 | P22 |
| TEC-15 | 10 | P0 | BLK | TEC-14:PART | Blocked by TEC-14 | P23 |
| TEC-16 | 10 | P1 | BLK | TEC-14:PART | Blocked by TEC-14 | P23 |
| TEC-17 | 7C | P0 | NOT | TEC-10:NOT | Blocked by TEC-10 | P06 |
| TEC-18 | 9 | P0 | NOT | TEC-11:NOT | Blocked by TEC-11 | P16 |
| TEC-19 | 9 | P2 | NOT | UAC-16:PART | Blocked by UAC-16 | P19 |
| TEC-20 | 9 | P1 | PART | TEC-05:VER | No open dependency; own acceptance evidence outstanding | P19 |
| TEC-21 | 9 | P1 | PART | TEC-14:PART | Blocked by TEC-14 | P22 |
| TEC-22 | 9 | P2 | NOT | TEC-14:PART | Blocked by TEC-14 | P22 |
| TEC-23 | 9 | P0 | PART | TEC-20:PART | Blocked by TEC-20 | P19 |
| TEC-24 | 10 | P1 | BLK | TEC-07:PART | Blocked by TEC-07 | P23 |
| TEC-25 | 9 | P1 | NOT | TEC-08:NOT | Blocked by TEC-08 | P19 |
| TEC-26 | 9 | P1 | PART | TEC-04:VER | No open dependency; own acceptance evidence outstanding | P19 |
| TEC-27 | 9 | P2 | PART | TEC-02:VER | No open dependency; own acceptance evidence outstanding | P19 |
| TEC-28 | 9 | P0 | NOT | TEC-14:PART | Blocked by TEC-14 | P22 |
| TEC-29 | 9 | P2 | NOT | TEC-20:PART | Blocked by TEC-20 | P19 |
| TEC-30 | 10 | P2 | PART | TEC-27:PART | Blocked by TEC-27 | P22 |
| VIS-01 | 8A | P0 | VIS | CHR-01:VIS, WLD-15:VIS, ENV-33:VIS | Blocked by CHR-01, WLD-15, ENV-33 | P21 |
| VIS-02 | 8B | P0 | VIS | TEC-13:PART | Blocked by TEC-13 | P20 |
| VIS-03 | 8B | P0 | VIS | VIS-04:PART | Blocked by VIS-04 | P20 |
| VIS-04 | 8A | P1 | PART | VIS-03:VIS | Blocked by VIS-03 | P20 |
| VIS-05 | 8B | P0 | VIS | ENV-01:NOT, ENV-02:NOT | Blocked by ENV-01, ENV-02 | P20 |
| VIS-06 | 8B | P0 | VIS | ENV-25:NOT, VIS-07:VIS | Blocked by ENV-25, VIS-07 | P20 |
| VIS-07 | 8B | P1 | VIS | VIS-06:VIS, VIS-12:VIS | Blocked by VIS-06, VIS-12 | P20 |
| VIS-08 | 8B | P0 | VIS | ENV-18:PART | Blocked by ENV-18 | P20 |
| VIS-09 | 8A | P0 | VIS | CHR-01:VIS, CHR-08:NOT | Blocked by CHR-01, CHR-08 | P21 |
| VIS-10 | 8A | P1 | VIS | WLD-07:PART, WLD-15:VIS | Blocked by WLD-07, WLD-15 | P21 |
| VIS-11 | 8A | P1 | VIS | TUL-24:PART, VIS-03:VIS | Blocked by TUL-24, VIS-03 | P21 |
| VIS-12 | 8B | P1 | VIS | VIS-07:VIS | Blocked by VIS-07 | P20 |
| VIS-13 | 8B | P1 | VIS | VIS-02:VIS | Blocked by VIS-02 | P20 |
| VIS-14 | 8C | P1 | VIS | UAC-30:VIS | Blocked by UAC-30 | P21 |
| VIS-15 | 8C | P0 | VIS | UAC-31:VIS | Blocked by UAC-31 | P21 |
| VIS-16 | 8C | P1 | VIS | CHR-07:VIS, WLD-08:PART | Blocked by CHR-07, WLD-08 | P21 |
| VIS-17 | 8A | P2 | PART | CHR-26:PART | Blocked by CHR-26 | P21 |
| VIS-18 | 8B | P1 | VIS | ENV-30:PART | Blocked by ENV-30 | P20 |
| VIS-19 | 8A | P0 | VIS | VIS-01:VIS, VIS-03:VIS, VIS-09:VIS | Blocked by VIS-01, VIS-03, VIS-09 | P21 |
| VIS-20 | 8A | P0 | FUNC | TEC-14:PART, VIS-01:VIS | Blocked by TEC-14, VIS-01 | P22 |
| VIS-21 | 10 | P1 | PART | VIS-19:VIS | Blocked by VIS-19 | P22 |
| TEC-31 | 10 | P0 | FUNC | TEC-04:VER | No open dependency; own acceptance evidence outstanding | P22 |
| GOV-13 | OWNER | P0 | OWN | ENV-01:NOT, ENV-02:NOT, ENV-03:NOT | A-2 policy selected; formal signed record absent; any Bible change-log entry is documentation only; dependency ordering inverted | OD-1 / OD-4a |

### B.4 Cycle register (all 35)

The following are the multi-node strongly connected components recomputed from
dataset v1.4. Any batch that touches one of these must declare the whole component
as its seam and may not close one side while the other remains open.

| # | Size | Cycle nodes |
|---:|---:|---|
| 1 | 36 | `TUL-03` (7A) · `MIS-29` (7B) · `TUL-09` (7B) · `STO-11` (7B) · `TUL-10` (7B) · `TUL-08` (7B) · `MIS-30` (7B) · `MIS-31` (7B) · `STO-04` (7B) · `STO-09` (7B) · `TUL-07` (7B) · `MIS-08` (7B) · `MIS-09` (7B) · `MIS-10` (7B) · `MIS-11` (7B) · `MIS-12` (7B) · `MIS-13` (7B) · `MIS-14` (7B) · `MIS-15` (7B) · `MIS-16` (7B) · `MIS-17` (7B) · `MIS-18` (7B) · `MIS-19` (7B) · `MIS-20` (7B) · `MIS-21` (7B) · `MIS-22` (7B) · `MIS-23` (7B) · `MIS-24` (7B) · `MIS-25` (7B) · `MIS-26` (7B) · `MIS-27` (7B) · `MIS-28` (7B) · `TUL-11` (7B) · `ENV-04` (7B) · `MIS-06` (7B) · `MIS-07` (7B) |
| 2 | 5 | `ENV-06` (7B) · `STO-08` (7B) · `MIS-02` (7B) · `CHR-12` (7A) · `MIS-01` (7B) |
| 3 | 4 | `STO-10` (7C) · `STO-07` (7A) · `CHR-22` (7A) · `UAC-11` (7A) |
| 4 | 3 | `UAC-24` (7B) · `UAC-25` (7B) · `STO-17` (7B) |
| 5 | 3 | `CHR-03` (8A) · `CHR-01` (8A) · `CHR-02` (8A) |
| 6 | 3 | `ENV-03` (7B) · `ENV-02` (7B) · `ENV-01` (7B) |
| 7 | 3 | `TEC-10` (7C) · `TEC-17` (7C) · `ENM-01` (7C) |
| 8 | 3 | `ENV-14` (7B) · `ENV-10` (7B) · `ENV-22` (7B) |
| 9 | 3 | `CHR-25` (7C) · `TUL-16` (7C) · `ENM-06` (7C) |
| 10 | 3 | `ENV-17` (7B) · `ENV-25` (7C) · `ENV-26` (7C) |
| 11 | 3 | `UAC-17` (9) · `TEC-11` (9) · `TEC-18` (9) |
| 12 | 3 | `VIS-06` (8B) · `VIS-07` (8B) · `VIS-12` (8B) |
| 13 | 2 | `UAC-05` (7C) · `TUL-02` (7A) |
| 14 | 2 | `STO-05` (7A) · `ENV-07` (7B) |
| 15 | 2 | `UAC-10` (7B) · `TUL-12` (7B) |
| 16 | 2 | `WLD-15` (8A) · `WLD-07` (8A) |
| 17 | 2 | `ENV-05` (7B) · `ENV-15` (7B) |
| 18 | 2 | `ENV-09` (7B) · `ENV-20` (7B) |
| 19 | 2 | `TEC-01` (7A) · `MIS-32` (7A) |
| 20 | 2 | `ENV-12` (7B) · `ENV-19` (7B) |
| 21 | 2 | `ENV-21` (7B) · `ENV-11` (7B) |
| 22 | 2 | `ACC-03` (9) · `UAC-04` (7C) |
| 23 | 2 | `TUL-21` (7C) · `SUR-18` (7C) |
| 24 | 2 | `UAC-03` (7C) · `SUR-23` (9) |
| 25 | 2 | `UAC-29` (7C) · `SUR-28` (7C) |
| 26 | 2 | `VIS-04` (8A) · `VIS-03` (8B) |
| 27 | 2 | `VIS-11` (8A) · `TUL-24` (8A) |
| 28 | 2 | `ACC-16` (9) · `UAC-12` (7B) |
| 29 | 2 | `ACC-08` (9) · `UAC-16` (9) |
| 30 | 2 | `TEC-09` (7B) · `UAC-27` (7B) |
| 31 | 2 | `VIS-14` (8C) · `UAC-30` (8C) |
| 32 | 2 | `ACC-05` (9) · `ACC-04` (9) |
| 33 | 2 | `TEC-07` (9) · `ACC-10` (9) |
| 34 | 2 | `VIS-02` (8B) · `TEC-13` (8B) |
| 35 | 2 | `TEC-15` (10) · `TEC-14` (9) |


### B.5 Dependency findings that change the plan

1. **Phase order cannot be sequential.** 7A depends on 8A (`CHR-02`), 7C
   (`STO-10`, `ENM-01`, `EQP-06`), 7B (`ENV-07`, `MIS-02`, `ENV-01`) and owner
   decisions. A "finish 7A first" plan is invalid.
2. **The campaign is one rolling seam.** The 36-node cycle cannot be split into
   independent tickets. It is planned as P12–P15 under one campaign program, with
   a declared seam group.
3. **The dialogue cluster is one seam.** `STO-07`, `UAC-11`, `CHR-22` and
   `STO-10` must be delivered together in P11 after `STO-05` in P10.
4. **`GOV-13` is an inverted dependency, not an SCC.** `GOV-13` depends on
   `ENV-01`–`ENV-03`, but the A-2 scale decision is the *input* to those rows. The
   dependency must be corrected or formally waived by the owner; otherwise the
   world cannot lawfully start. `GOV-13` is not inside the `ENV` 3-cycle.
5. **The official-asset chain is closed.** `GOV-08` and `TUL-13/14/15/06` are
   verified, so the old B3 blocker is gone. `GOV-09` remains a separate radio
   gate under D5.
6. **No row is "dependency-free" in a useful sense.** The 22 ready rows still
   need their own acceptance evidence; some are owner/external.
7. **`TEC-14`/`TEC-15` is a cross-prompt seam.** The 1080p target and Windows
   parity form one SCC. P22 may implement and measure on the Mac, but neither row
   may close until P23 returns Windows evidence. See §C.8.1 for the exact handoff.
8. **`TEC-16` and `TEC-24` are not in the TEC-14/15 SCC.** `TEC-16` depends on
   `TEC-14`; `TEC-24` depends on `TEC-07`. They are assigned to P23 because they
   are external-evidence rows, not because they share the 2-cycle.

---

## C. Minimum-Prompt Roadmap

### C.1 What "minimum prompt" means here

A prompt is one controlled implementation run with a defined entry gate, scope,
exit gate, test set, evidence set and rollback point. The plan minimizes prompt
count by grouping rows that share a seam or a foundation, **not** by dropping
rows. Every one of the 280 outstanding rows is either:

- assigned to exactly one implementation prompt (`P01`–`P22`);
- assigned to the external Phase 11 verification prompt (`P23`); or
- assigned to an owner-decision action (`OD-1`–`OD-3`).

The plan is **23 prompts total**: 22 implementation prompts plus 1 external
verification prompt. Four owner actions must precede or accompany the relevant
prompts. No prompt may start without the owner's explicit authorization for that
prompt.

### C.2 Prompt count summary

| Item | Count |
|---|---:|
| Outstanding rows | 280 |
| Owner-decision/external rows | 4 |
| Rows assigned to implementation prompts | 273 |
| Rows assigned to the external verification prompt | 3 |
| Implementation prompts (`P01`–`P22`) | 22 |
| External Phase 11 verification prompt (`P23`) | 1 |
| **Minimum safe prompt count** | **23** |
| Owner/external row actions (`OD-1`–`OD-3`) | 3 |
| Owner sequencing authorization (`OD-4`) | 1 |
| Governance reconciliation items (`OD-1a`–`OD-4a`), not requirement rows | 4 |

The 23 count is the minimum that preserves the cycles, the official-asset chain,
the visual/functional split and the Phase 10/11 evidence gates. Reducing it
further would merge independent systems or hide a blocked dependency.

### C.3 Prompt ledger

| Prompt | Work package | Rows | P0 | P1 | P2 | Phase coverage |
|---|---|---:|---:|---:|---:|---|
| **P01** | Rowan and shared character foundation | 5 | 3 | 2 | 0 | 8A:5 |
| **P02** | Canon world scale, streaming and survey foundation | 8 | 4 | 3 | 1 | 7A:1, 7B:6, 7C:1 |
| **P03** | Coast, water and traversal seam | 3 | 0 | 3 | 0 | 7B:1, 7C:2 |
| **P04** | Survival, equipment and utility crafting core | 21 | 1 | 12 | 8 | 7A:1, 7C:20 |
| **P05** | Principal cast and enemy art block | 14 | 8 | 2 | 4 | 7A:14 |
| **P06** | AI navigation, Warden/Harrow/Choir actors | 6 | 3 | 3 | 0 | 7C:6 |
| **P07** | Combat, stealth, weapons and tool upgrades | 12 | 5 | 5 | 2 | 7A:1, 7C:10, 8A:1 |
| **P08** | Wildlife behaviour and yield program | 15 | 0 | 9 | 6 | 7A:6, 7C:6, 8A:2, 8C:1 |
| **P09** | Region terrain, landmarks and interiors block | 14 | 10 | 4 | 0 | 7B:12, 7C:1, 8B:1 |
| **P10** | Act I opening: Wreck Coast, Tideline, M1–M5 | 18 | 11 | 6 | 1 | 7A:3, 7B:13, 7C:2 |
| **P11** | Dialogue, voice, trust and social simulation seam | 13 | 6 | 4 | 3 | 7A:6, 7B:1, 7C:6 |
| **P12** | Act II: M6–M14, mission runtime and relay data | 17 | 15 | 2 | 0 | 7A:1, 7B:16 |
| **P13** | Act III: M15–M22 | 8 | 8 | 0 | 0 | 7B:8 |
| **P14** | Act IV: M23–M28 and the Ledger Core | 7 | 5 | 2 | 0 | 7B:7 |
| **P15** | Act V, D12, endings and campaign closure | 21 | 14 | 6 | 1 | 7B:19, 7C:1, 9:1 |
| **P16** | Audio architecture and cinematics | 12 | 7 | 4 | 1 | 7B:3, 7C:1, 8C:5, 9:3 |
| **P17** | UI/UX, HUD, journal, menus and difficulty | 22 | 6 | 14 | 2 | 7A:1, 7B:1, 7C:8, 9:12 |
| **P18** | Accessibility A-01–A-17 and input remapping | 12 | 6 | 6 | 0 | 9:12 |
| **P19** | Technical architecture, streaming, build and CI | 8 | 1 | 4 | 3 | 9:8 |
| **P20** | Environment art, lighting, water and VFX | 13 | 7 | 6 | 0 | 8A:1, 8B:11, 9:1 |
| **P21** | Character, wildlife, prop and animation polish | 15 | 4 | 10 | 1 | 8A:9, 8C:6 |
| **P22** | Performance measurement and release verification | 9 | 5 | 2 | 2 | 10:4, 8A:1, 9:4 |
| **P23** | Phase 11 external Windows/RTX/4K/controller verification | 3 | 1 | 2 | 0 | 10:3 |


### C.4 Per-prompt requirement assignment

**P01 — Rowan and shared character foundation** (5): `CHR-01`, `CHR-02`, `CHR-03`, `CHR-24`, `CHR-26`

**P02 — Canon world scale, streaming and survey foundation** (8): `ENV-01`, `ENV-02`, `ENV-03`, `ENV-13`, `ENV-31`, `TEC-03`, `SUR-26`, `UAC-07`

**P03 — Coast, water and traversal seam** (3): `ENV-17`, `ENV-25`, `ENV-26`

**P04 — Survival, equipment and utility crafting core** (21): `EQP-01`, `EQP-02`, `EQP-03`, `EQP-04`, `EQP-10`, `SUR-03`, `SUR-05`, `SUR-06`, `SUR-08`, `SUR-09`, `SUR-10`, `SUR-11`, `SUR-15`, `SUR-16`, `SUR-21`, `SUR-25`, `SUR-30`, `SUR-18`, `TUL-21`, `SUR-12`, `SUR-13`

**P05 — Principal cast and enemy art block** (14): `CHR-08`, `CHR-09`, `CHR-10`, `CHR-11`, `CHR-13`, `CHR-14`, `CHR-15`, `CHR-16`, `CHR-17`, `CHR-18`, `CHR-19`, `CHR-20`, `CHR-21`, `ENM-12`

**P06 — AI navigation, Warden/Harrow/Choir actors** (6): `TEC-10`, `TEC-17`, `ENM-01`, `ENM-02`, `ENM-03`, `ENM-10`

**P07 — Combat, stealth, weapons and tool upgrades** (12): `CHR-25`, `TUL-16`, `ENM-06`, `ENM-07`, `ENM-08`, `TUL-17`, `TUL-18`, `TUL-25`, `EQP-06`, `TUL-04`, `EQP-07`, `TUL-19`

**P08 — Wildlife behaviour and yield program** (15): `WLD-07`, `WLD-15`, `WLD-01`, `WLD-02`, `WLD-03`, `WLD-04`, `WLD-05`, `WLD-06`, `WLD-08`, `WLD-09`, `WLD-10`, `WLD-11`, `ENM-14`, `SUR-14`, `SUR-29`

**P09 — Region terrain, landmarks and interiors block** (14): `ENV-05`, `ENV-15`, `ENV-10`, `ENV-14`, `ENV-22`, `ENV-09`, `ENV-20`, `ENV-11`, `ENV-21`, `ENV-12`, `ENV-19`, `ENV-27`, `ENV-08`, `ENV-18`

**P10 — Act I opening: Wreck Coast, Tideline, M1–M5** (18): `ENV-06`, `ENV-07`, `ENV-30`, `STO-05`, `CHR-12`, `MIS-01`, `MIS-02`, `MIS-03`, `MIS-04`, `MIS-05`, `STO-01`, `STO-08`, `TUL-02`, `UAC-05`, `UAC-24`, `UAC-25`, `STO-17`, `EQP-05`

**P11 — Dialogue, voice, trust and social simulation seam** (13): `STO-06`, `STO-07`, `UAC-11`, `CHR-22`, `STO-10`, `TUL-05`, `UAC-21`, `CHR-23`, `ENM-13`, `ENM-15`, `ENM-04`, `SUR-24`, `TUL-26`

**P12 — Act II: M6–M14, mission runtime and relay data** (17): `MIS-06`, `MIS-07`, `MIS-08`, `MIS-09`, `MIS-10`, `MIS-11`, `MIS-12`, `MIS-13`, `MIS-14`, `TUL-03`, `TUL-07`, `TUL-12`, `UAC-10`, `MIS-36`, `MIS-37`, `MIS-40`, `ENV-16`

**P13 — Act III: M15–M22** (8): `MIS-15`, `MIS-16`, `MIS-17`, `MIS-18`, `MIS-19`, `MIS-20`, `MIS-21`, `MIS-22`

**P14 — Act IV: M23–M28 and the Ledger Core** (7): `MIS-23`, `MIS-24`, `MIS-25`, `MIS-26`, `MIS-27`, `MIS-28`, `TUL-11`

**P15 — Act V, D12, endings and campaign closure** (21): `MIS-29`, `MIS-30`, `MIS-31`, `STO-02`, `STO-03`, `STO-04`, `STO-09`, `STO-11`, `STO-12`, `STO-13`, `STO-16`, `TUL-08`, `TUL-09`, `TUL-10`, `ENV-04`, `UAC-12`, `ACC-16`, `UAC-28`, `ENM-05`, `ENM-09`, `EQP-08`

**P16 — Audio architecture and cinematics** (12): `TEC-09`, `UAC-26`, `UAC-27`, `TEC-11`, `TEC-18`, `UAC-17`, `UAC-19`, `UAC-20`, `UAC-22`, `CHR-27`, `WLD-13`, `ENM-11`

**P17 — UI/UX, HUD, journal, menus and difficulty** (22): `UAC-01`, `UAC-02`, `UAC-13`, `UAC-14`, `UAC-15`, `UAC-16`, `ACC-01`, `ACC-02`, `ACC-08`, `UAC-04`, `ACC-03`, `UAC-08`, `STO-15`, `SUR-22`, `UAC-29`, `SUR-28`, `UAC-03`, `SUR-23`, `MIS-34`, `MIS-38`, `MIS-39`, `ACC-06`

**P18 — Accessibility A-01–A-17 and input remapping** (12): `TEC-07`, `ACC-04`, `ACC-05`, `ACC-09`, `ACC-10`, `ACC-11`, `ACC-12`, `ACC-13`, `ACC-14`, `ACC-15`, `ACC-17`, `UAC-23`

**P19 — Technical architecture, streaming, build and CI** (8): `TEC-08`, `TEC-19`, `TEC-20`, `TEC-23`, `TEC-25`, `TEC-26`, `TEC-27`, `TEC-29`

**P20 — Environment art, lighting, water and VFX** (13): `ENV-33`, `TEC-13`, `VIS-02`, `VIS-03`, `VIS-04`, `VIS-05`, `VIS-06`, `VIS-07`, `VIS-12`, `VIS-08`, `VIS-13`, `VIS-18`, `ACC-07`

**P21 — Character, wildlife, prop and animation polish** (15): `CHR-04`, `CHR-07`, `EQP-09`, `TUL-24`, `VIS-01`, `VIS-09`, `VIS-10`, `VIS-11`, `VIS-17`, `VIS-19`, `UAC-30`, `VIS-14`, `UAC-31`, `VIS-15`, `VIS-16`

**P22 — Performance measurement and release verification** (9): `TEC-14`, `TEC-21`, `TEC-22`, `TEC-28`, `MIS-35`, `TEC-30`, `TEC-31`, `VIS-20`, `VIS-21`

**P23 — Phase 11 external Windows/RTX/4K/controller verification** (3): `TEC-15`, `TEC-16`, `TEC-24`



### C.5 Entry/exit gates and prompt rules

Every prompt uses the same control contract:

| Gate | Rule |
|---|---|
| Entry | The previous prompt's exit gate is signed; all dependencies outside the prompt's seam are `VERIFIED_COMPLETE`; owner authorization for the prompt is recorded |
| Scope | Only the listed IDs; no opportunistic refactor; no canon, Bible, register, dataset or save-schema change unless the prompt explicitly owns it |
| Tests | EditMode + PlayMode + focused tests for the seam; built-player smoke for player-facing work; Phase 6 regression remains green |
| Evidence | File, licence, Unity, functional, visual, data, save and regression evidence as applicable |
| Exit | The listed IDs are proposed for `VERIFIED_COMPLETE` with evidence; a separate owner reissue changes the dataset |
| Rollback | A pre-prompt archive plus a manifest of changed files; no prompt may overwrite a preserved version |
| Stop | The run stops for owner review; it does not roll into the next prompt |

The dataset is **not** edited by a prompt. A prompt produces evidence and a change
proposal. The owner signs a decision record, then a controlled reissue updates the
dataset. This preserves the D16 pattern.

### C.6 Dependency-aware ordering

The order is deliberately interleaved:

1. **P01** closes the Rowan 3-cycle because the whole 7A cast and 8A visual line
   depend on the rig.
2. **P02** fixes the world scale/streaming foundation after the already-selected
   A-2 decision is formally recorded and its inverted dependency row is corrected;
   everything in 7B and 8B depends on it. P02 does not re-decide the scale.
3. **P03** closes the water/traversal 3-cycle.
4. **P04** builds the survival/equipment core that missions and wildlife use.
5. **P05** builds the principal cast and enemy art, unblocking factions and
   missions.
6. **P06** builds navigation, AI architecture and the first faction actors.
7. **P07** closes the combat 3-cycle and the tool-upgrade chain.
8. **P08** builds the wildlife behaviour/yield program.
9. **P09** builds the region terrain, landmarks and interiors block.
10. **P10** closes the opening-act 5-cycle and the Wreck Coast/Tideline seam.
11. **P11** closes the dialogue/trust 4-cycle.
12. **P12–P15** deliver the 36-node campaign as one authorized rolling program,
    act by act, closing only at the end of P15.
13. **P16** builds audio and cinematics.
14. **P17–P18** build UI/UX and accessibility/input.
15. **P19** closes technical architecture, streaming, build and CI.
16. **P20–P21** art-direct the environment and the characters/wildlife/props.
17. **P22** measures performance and assembles the release candidate evidence.
18. **P23** performs the external Windows/RTX/4K/controller verification.

### C.7 The campaign seam rule

`P12`–`P15` are one **Campaign Program**. The 36-node cycle is declared a seam
group:

- The program may implement M6–M31, D12, the four endings, `TUL-03` and
  `TUL-07`–`TUL-11`, `STO-04/09/11` and `ENV-04` in act order.
- No row in the seam is marked `VERIFIED_COMPLETE` until the program's final act
  and ending tests pass.
- Intermediate evidence is recorded as `IMPLEMENTED_PENDING_PROGRAM_CLOSURE`, not
  as a verified claim.
- If the program is stopped early, the dataset remains unchanged and the partial
  work is preserved with a rollback archive.

This is the only honest way to handle the 36-node cycle. Splitting it into
independent tickets would create false dependency waits; marking early acts
complete would create false progress.

### C.8 Phase 11 position

No separate Phase 11 requirement set exists in the dataset. The project records
use "Phase 11" for the **optional external verification** of Windows/RTX 5050,
true 4K and physical controller, beyond the macOS development environment. The
three directly external rows are `TEC-15`, `TEC-16` and `TEC-24`. They are
assigned to `P23` and remain `BLOCKED` until evidence exists. They cannot be
closed on the Mac.

### C.8.1 `TEC-14`/`TEC-15` cross-prompt seam (P22 → P23)

`TEC-14` (`1080p Medium 60 fps target is met`) and `TEC-15` (`Windows build runs
and matches macOS behaviour`) are a 2-node SCC: `TEC-14 → TEC-15 → TEC-14`.
They cannot be closed independently. The corrected handoff is:

| Stage | `TEC-14` | `TEC-15` |
|---|---|---|
| P22 may do | Implement the optimisation and capture macOS 1080p Medium frame-time evidence on the target envelope; run the 10-minute soak | Prepare the Windows build/package and the parity smoke script; no claim of a run |
| P22 must record | `IMPLEMENTED_PENDING_EXTERNAL_VERIFICATION` with the macOS evidence package | `BLOCKED — awaiting P23 host` |
| P23 must do | Consume the P22 package; confirm the target envelope and frame-time evidence remain valid on the verification set | Launch the Windows build, complete the smoke suite, compare against macOS |
| P23 must return | A signed comparison confirming `TEC-14` holds on the verified platform | A Windows smoke log and macOS/Windows comparison |
| Final closure | Owner reissue may mark `TEC-14` `VERIFIED_COMPLETE` only **after** the P23 comparison exists | Owner reissue may mark `TEC-15` `VERIFIED_COMPLETE` in the same decision |

`TEC-16` (true 4K) depends on `TEC-14`; `TEC-21`, `TEC-22`, `TEC-28` and `VIS-20`
also depend on `TEC-14`. They may be implemented and measured in P22 and are
recorded as `IMPLEMENTED_PENDING_EXTERNAL_VERIFICATION`, but they may not be
reissued as `VERIFIED_COMPLETE` until the P23 comparison closes the `TEC-14`
dependency. `TEC-24` is independent of the SCC (it depends on `TEC-07`) and
closes only on controller evidence in P23.

This prevents circular acceptance: P22 cannot close `TEC-14` on Mac evidence
alone, and P23 cannot claim a Windows pass without the P22 target-envelope
measurement to compare against. No row in this seam may be marked complete by
either prompt alone.

### C.9 Realism and schedule warning

The plan is dependency-correct, not schedule-optimistic. The canon-scale world
(A-2) is a multi-year content effort at production density. A 30-mission
photoreal campaign with a full cast, 18 cinematics, full voice, 17 accessibility
requirements and Windows/4K verification cannot be delivered by the existing
24-week baseline without either:

- a much larger team and budget; or
- a formally descoped playable envelope and content set approved by the owner.

The roadmap does not hide this. The scale itself is already A-2; the real gate is
the formal recording of that decision, the corrected `GOV-13` dependency row and
the owner's schedule/funding decision — not the prompt count.

---

### C.10 First batch presented separately — P01 (not authorized)

`P01` is the only prompt proposed for immediate authorization. It is presented
separately so the owner can accept or reject it without approving the rest of the
roadmap.

| Field | P01 detail |
|---|---|
| Prompt ID | **P01** |
| Work package | Rowan and shared character foundation |
| Requirements | `CHR-01`, `CHR-02`, `CHR-03`, `CHR-24`, `CHR-26` (5 rows; 3 P0, 2 P1) |
| Phase | 8A, but it is a Phase 7A prerequisite through `CHR-02` |
| Why first | The whole 7A cast (`CHR-08`–`CHR-21`), enemy art (`ENM-12`), player hit volumes (`CHR-25`) and 8A/8C visual line depend on the Rowan rig |
| External dependencies | None beyond the 8A seam; it does not require `GOV-13` |
| Owner gate | `OD-4` must authorize P01 only |
| Entry state | `CHR-02` is `PARTIALLY_IMPLEMENTED`; `CHR-01`/`CHR-03`/`CHR-24`/`CHR-26` are open |

**P01 scope.** Close the Rowan 3-cycle and its two dependent art rows:

- `CHR-01`: Rowan playable model at the realistic target (about 60,000
  triangles, 4 materials, authored silhouette and proportions).
- `CHR-02`: Unity Humanoid avatar with the full skeleton budget, correct bone
  names, avatar mask and retargeting validation.
- `CHR-03`: 40 facial blend shapes and a working lip-sync/viseme path.
- `CHR-24`: shared hair and cloth shaders with authored parameters.
- `CHR-26`: four-level character LODs with preserved silhouette and tested
  transitions.

**P01 entry gate.** `OD-4` signed; pre-P01 archive created and `gzip -t` verified;
a SHA-256 manifest of the files to be touched is recorded; the existing Phase 6
regression baseline is captured.

**P01 exit gate.** All five rows have file, Unity import, functional, visual and
regression evidence; the EditMode/PlayMode suites pass; a built-player capture
exists; a change proposal is written. The dataset is **not** edited. The owner
then decides whether to reissue the five rows.

**P01 tests.** Asset budget test (triangle/material/blend-shape/skeleton/LOD
counts), Humanoid avatar validation, viseme/lip-sync PlayMode test, LOD transition
capture, turntable and in-engine close-up captures, Phase 6 regression.

**P01 must not do.** It must not build the rest of the cast, the enemy art, the
world, the campaign or any 7A character scene; it must not change canon, Bibles,
register, dataset or save schema; it must not add packages beyond what the rig
needs; it must not mark any row `VERIFIED_COMPLETE` without the owner reissue.

**P01 rollback.** Restore the pre-P01 archive, verify the manifest, and re-run the
regression suite. No partial rig may be left in the scene as a silent change.

**P01 stop.** Stop for owner review after the evidence package. Do not start P02.

## D. Owner Decision Register

### D.1 Closed decisions

D1–D16 are recorded and remain in force. D16 is the latest decision ID and is
limited to the `GOV-10`/`GOV-11` reissue. D1–D15 are unchanged. No decision in
this report reopens them.

| Decision | Subject | State |
|---|---|---|
| D1–D2 | B1 acceptance and reissue | Closed |
| D3–D8 | B2 authorization, acceptance and reissue | Closed |
| D9–D10 | PB v1.4 and register v1.1 publication | Closed |
| D11–D14 | Phase 7A governance and B4–B7 dispositions | Closed |
| D15 | B3 acceptance and five-row reissue | Closed |
| D16 | `GOV-10`/`GOV-11` controlled reissue | Closed; latest |

### D.2 Open decisions proposed by this audit

These are **proposals for owner action**, not decisions taken by the audit.

| ID | Decision | Why it blocks | Recommended option | Acceptance evidence |
|---|---|---|---|---|
| `OD-1` | **Documentation/reconciliation only: verify and reconcile the already-selected A-2 decision.** Do **not** re-open the scale choice. The policy is 214 km² total / 70.3 km² playable / 143.7 km² scenic / 780 m / ten regions. This action does not edit Bible content and does not resolve C-02. | `GOV-13`; all 7B world work; 8B environment art; mission travel | Verify the existing A-2 record against gate status §5/owner brief; reconcile its status and dependency references. The inverted `GOV-13 → ENV-01/02/03` row is corrected or waived only under `OD-4a`. A historical change-log entry is a **separate authorized documentation action** (`OD-1a`), not a canon change. | Verified A-2 record/disposition; `OD-4a` dependency disposition; any change-log entry only if separately authorized |
| `OD-2` | **S-04 binding is already decided by D4 and is not re-opened.** The outstanding action is to send the written GAMORA clarification request and preserve the unresolved rule conflicts (Top 5 vs Top 6; Google Drive package vs public GitHub/video; topic-brief gaps). | O-05; `GOV-12`; final compliance certainty | Keep S-04 binding; do not invent rules; record the request and any answer/non-answer. Any actual rule change is a separate decision. | Written request, answer or recorded non-answer, `GOV-12` disposition |
| `OD-3` | **Preserve the D5 path; D5 does not approve a formal descope.** The custom Blender field radio remains a project-created replacement; no Fab purchase. The official register remains **3/4** with the Military Radio `PAID_NOT_ACQUIRED` / `NOT_IMPORTED`. | `GOV-09` remains `BLOCKED`; `TUL-23` owner-gated; official asset set remains **3/4** | Keep the D5 path and the official status unchanged. If a formal 3/4 official-asset descope or organiser-approved alternative is required by closure criteria, that is the **separate** `OD-3a` disposition. `OD-3` changes no register row. | `GOV-09`/`TUL-23` disposition; `OD-3a` evidence only if a formal descope is sought; no register change under `OD-3` |
| `OD-4` | **Sequencing authorization only:** approve the corrected 23-prompt order, approve the O-06 **documentation rebase** to dataset v1.4, and authorize **P01 only**. | Phase 7A start; later phases | Approve the sequence and O-06 rebase as documentation; authorize P01 only; keep P02–P23 unauthorized. `OD-4` does **not** authorize the `GOV-13` dependency correction (that is `OD-4a`), any Bible/canon edit, a purchase or any later prompt. | Signed sequencing decision; O-06 rebase note; explicit P01 authorization. Separate `OD-4a` evidence for the `GOV-13` row. |

### D.3 What the owner is not being asked to approve

- No purchase, cart, checkout, payment, subscription or licence acceptance.
- No **substantive** canon change or Bible content edit, register edit or dataset
  edit. A historical change-log entry is a documentation-recording action under
  `OD-1a`, not a canon change, and is not part of approving this roadmap.
- No resolution of the C-02 height conflict; Story Bible 780 m is preserved and
  the Production Bible 240–480 m / −60…520 m discrepancy remains recorded.
- No start of B4, B5, B6, B7 or Phase 7B–11.
- No relaxation of the photorealistic 4K target or the canon numbers.
- No claim that the current slice meets the canon scale.

### D.4 Authorization state matrix

This matrix separates what is already authorized from what is proposed, not
authorized, or conditional. It is the controlling summary for the owner.

| Action | State | Authority / condition |
|---|---|---|
| D1–D16 decisions and their executed reissues | **Already authorized** (executed) | Signed decision records; dataset v1.4 authoritative |
| D4 S-04 binding; D5 custom radio / no purchase; D6 C-02 deferral | **Already authorized** | Signed D1–D8 record; not re-opened |
| A-2 scale as policy (214/70.3/143.7 km², 22×14 km, 780 m, ten regions) | **Recorded policy** — formal standalone signature absent | Gate status §5 + owner brief; `OD-1a` records/reconciles it |
| `OD-4` — approve the 23-prompt order, O-06 documentation rebase, **P01 only** | **Proposed for owner approval** | Owner signature required; P01 remains unauthorized until then |
| `OD-1a` — formal A-2 transcription/reconciliation; any authorized change-log entry | **Proposed for owner approval** | Documentation action only; no canon change |
| `OD-2` — send written GAMORA clarification and record the answer | **Proposed for owner action** | D4 stays binding; any rule change is `OD-2a` |
| `OD-3` — preserve the D5 path and official 3/4 status | **Already authorized policy, action outstanding** | D5 signed; `GOV-09` remains blocked |
| `OD-3a` — formal 3/4 official-asset descope or organiser-approved alternative | **Not authorized; separate disposition required** | Only if closure criteria require it; D5 does not grant it |
| `OD-4a` — correct or waive the inverted `GOV-13 → ENV-01/02/03` row | **Not authorized; separate disposition required** | `OD-4` does **not** cover it; no dataset edit yet |
| Bible substantive canon change / C-02 resolution | **Not authorized** | Separate controlled correction; D6 deferral stands |
| P01 implementation | **Not authorized** | Requires explicit P01 authorization under `OD-4` |
| P02–P23 implementation | **Not authorized** | Separate per-prompt authorization after P01 |
| Purchase/download/import of the Fab Military Radio | **Not authorized** | D5 selected no purchase |
| `OD-4a` dependency edit, dataset reissue, register edit | **Not authorized** | Requires explicit signed disposition |

### D.5 New decisions beyond D4/D5 existing authority — OWNER REVIEW REQUIRED

These are **not** part of D4/D5 and must not be inferred from them.

| ID | New decision required | Authority boundary | Evidence of need |
|---|---|---|---|
| `OD-1a` | Formally transcribe/sign the already-selected A-2 decision, or record that `PHASE_7A_GATE_STATUS.md` §5 is the owner's decision record of standing. If a change-log entry is wanted, authorize it as **documentation recording only** — not a canon change and not a C-02 resolution. | No signed standalone A-2 record exists; the dossier is `PENDING` and `GOV-13` evidence says no signed scope decision exists. A change-log entry does not alter canon. | `GOV-13` acceptance criterion; `GOV_13_ISLAND_SCALE_DECISION_ANALYSIS.md` blank signature block; `OWNER_DECISION_DOSSIER.md` §2.5; Production Bible §A.10.3 change-log format |
| `OD-2a` | Any rule change arising from a GAMORA clarification response | D4 only keeps S-04 binding; it does not authorize a rule change | `GOV-12`; S-04/S-05 conflict |
| `OD-3a` | A formal 3/4 official-asset descope or an organiser-approved alternative for the Military Radio | D5 selected a custom replacement and preserved 3/4; it did **not** sign a formal descope or organiser exception | `GOV-09`; `TUL-23`; register v1.1 radio row (`PAID_NOT_ACQUIRED` / `NOT_IMPORTED`) |
| `OD-4a` | Correct or waive the inverted `GOV-13 → ENV-01/02/03` dependency row | No existing decision authorizes a dependency edit; `OD-4` sequencing approval explicitly excludes it | Dataset v1.4 `GOV-13.deps`; `GOV-13` is not in an SCC but cannot start before the world under the current row |

### D.6 Decision dependencies

```text
OD-1a (record/reconcile existing A-2; documentation only)
    └──> OD-4a (correct/waive inverted GOV-13 row) ──> P02 ──> P03/P09/P20
OD-2 (outstanding D4 action) ──> compliance evidence, no canon change
OD-3 (D5 preserved) ──> GOV-09/TUL-23 only; OD-3a only if formal descope is sought
OD-4 (sequencing + O-06 rebase) ──> P01 only
P01 ──> P05 ──> P06/P07 ──> P10-P15
P02 ──> P03/P09 ──> P10-P15
P04/P05/P06/P07/P08 ──> P10-P15
P16/P17/P18 ──> P22
P19/P20/P21 ──> P22 ──> P23
P22 ──(TEC-14 evidence)──> P23 ──(TEC-15/16/24 evidence)──> joint closure of TEC-14/15/16/21/22/28, VIS-20
```

---

## E. Quality/Delivery Plan

### E.1 Quality gates

| Gate | Criterion | Evidence |
|---|---|---|
| QG-0 Governance | Dataset, hashes, decision record and rollback archive are current | Manifest, SHA-256, signed decision |
| QG-1 Foundation | Character rig, world scale, water, survival and AI foundations pass their seam tests | EditMode/PlayMode, scene audit, captures |
| QG-2 Content | M1–M31, D12, endings and all campaign objects are playable in sequence | Mission matrix, save round-trip, built-player smoke |
| QG-3 Systems | Combat, stealth, dialogue, trust, crafting, wildlife and traversal pass functional tests | Focused PlayMode, regression suite |
| QG-4 Art | Every art row meets its budget and the visual acceptance gates VQ-1–VQ-10 | Turntables, captures, material/texture audits |
| QG-5 Accessibility | A-01–A-17 pass their acceptance tests | Accessibility test matrix, screen-reader and remap tests |
| QG-6 Performance | 1080p Medium 60 fps and the 4K envelope are measured, not claimed | Profiler/GPU trace, 10-minute soak |
| QG-7 Release | Windows/RTX, 4K and controller evidence exists or a signed exception is recorded | External verification report |

### E.2 Evidence standard

Every row must close against its dataset acceptance criterion and test. The
following evidence types are mandatory where applicable: file, licence, Unity
import/scene GUID, functional test, built-player test, visual capture, data
schema validation, save round-trip/migration, and Phase 4/5/6 regression hashes.
"It imported", "it compiled" and "it is in the project" are not closure evidence.

### E.3 Test strategy

| Layer | Purpose | Cadence |
|---|---|---|
| EditMode | Data, schema, save, event bus, pure logic | Every prompt |
| PlayMode | Scene wiring, interaction, AI, combat, dialogue | Every prompt |
| Focused seam tests | The specific cycle or seam in the prompt | Every prompt |
| Phase 6 regression | Frozen slice remains intact | Every prompt that touches shared assets |
| Built-player smoke | Player-facing route works outside the editor | Every player-facing prompt |
| Mission matrix | Every mission, branch, ending and D12 | Campaign program and release |
| Performance soak | Memory, frame time, streaming | P19, P22, P23 |
| Accessibility matrix | Every A-01–A-17 row | P18 and release |

### E.4 Rollback and change control

There is no Git repository. Every prompt must create a pre-prompt archive under
`_backups/` and a SHA-256 manifest before changing files. The archive must be
verified with `gzip -t`. A prompt that cannot produce a rollback point does not
start. Preserved Bibles, registers and dataset versions are never overwritten;
superseded copies go to `_superseded/` or `Archive/`.

### E.5 Risk register

| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| Canon 214 km² is infeasible in the schedule | High | Critical | A-2 is already selected; use HLOD scenic envelope and re-baseline, or seek a separate formal descope |
| 36-node campaign cycle causes false progress | High | Critical | Campaign Program seam; close only at P15 |
| Photoreal art cannot hit 60 fps | High | High | P19/P20/P22 measure before claiming; budgeted LODs |
| Windows/4K/controller evidence unavailable | High | High | `P23` external host; signed exception if unavailable |
| Radio never acquired | Medium | Medium | `OD-3a` formal 3/4 descope only if sought; otherwise keep the custom radio non-official and the official slot open |
| Documentation drift | High | Medium | `OD-4` O-06 documentation rebase; `OD-4a` separately corrects the `GOV-13` row |
| No version control | Medium | High | Archives + manifests + hashes per prompt |
| Test suite overfits the slice | Medium | High | Mission matrix + built-player smoke + human review |

### E.6 Delivery sequencing and owner checkpoints

The owner reviews at every prompt boundary. The minimum checkpoints are:

1. After `OD-1`/`OD-1a`, `OD-2`, `OD-3`/`OD-3a` and `OD-4`/`OD-4a` (governance).
2. After `P01` (character foundation).
3. After `P02`–`P03` (world/water foundation).
4. After `P04`–`P08` (systems foundation).
5. After `P09`–`P11` (regions, Act I, dialogue).
6. After `P12`–`P15` (campaign program).
7. After `P16`–`P19` (audio, UI, accessibility, technical).
8. After `P20`–`P22` (art and release candidate).
9. After `P23` (external Phase 11 evidence).

### E.7 Quality non-negotiables

- The 214 km² / 70.3 km² / 143.7 km² / 22 × 14 km / 780 m canon is preserved.
- The high-end photorealistic 4K PC / Unity 6 URP target is preserved.
- Only properly licensed assets are used.
- The custom field radio is never presented as the official Military Radio.
- Missing organiser rules are never invented.
- No phase is marked complete without its own evidence.

---

## F. Audit Evidence

### F.1 Primary evidence inspected

| Evidence | Path | Hash / note |
|---|---|---|
| Requirement dataset v1.4 JSON | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` | `562f130a…b27f`, 238,026 B |
| Requirement dataset v1.4 CSV | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.csv` | `7504cb98…e333`, 137,938 B |
| Dataset v1.3 archive | `Documentation/04_Audit/Evidence/Master/Archive/REQUIREMENT_DATASET_v1.3_20261204.json` | `6256c0ed…0356` |
| Correction report (this pass) | `Documentation/04_Audit/POST_D16_ROADMAP_CORRECTION_AUDIT.md` | Correction authority for v1.1 |
| D16 decision record | `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD_v1.4_D16.md` | Signed 4 Dec 2026 |
| D15 decision record | `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD_v1.3_D15.md` | Signed 4 Dec 2026 |
| D9–D14 decision record | `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD_v1.2_D9-D14.md` | Signed 4 Dec 2026 |
| D1–D8 decision record | `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD.md` | Signed 3–4 Dec 2026 |
| D1–D6 historical record | `Documentation/04_Audit/_superseded/PHASE_7A_OWNER_DECISION_RECORD_v1.0_D1-D6.md` | Preserved |
| Gate status | `Documentation/04_Audit/PHASE_7A_GATE_STATUS.md` | v1.5 |
| Progress summary | `Documentation/04_Audit/PHASE_7A_PROGRESS_SUMMARY.md` | v1.5 |
| Owner review stop | `Documentation/04_Audit/PHASE_7A_OWNER_REVIEW_STOP.md` | v1.5 |
| Implementation handover | `Documentation/04_Audit/PHASE_7A_IMPLEMENTATION_HANDOVER.md` | Phase 7A work order |
| Future phase register | `Documentation/05_Production/MASTER_FUTURE_PHASE_REQUIREMENTS_REGISTER.md` | Pre-D16 counts |
| Owner decision dossier | `Documentation/04_Audit/OWNER_DECISION_DOSSIER.md` | Pre-D16 O-02/O-03 |
| Canon gap audit | `Documentation/04_Audit/MASTER_CANON_IMPLEMENTATION_GAP_AUDIT_COMPLETION_REPORT.md` | 329 audited |
| Visual gap audit | `Documentation/04_Audit/MASTER_VISUAL_QUALITY_GAP_AUDIT.md` | 24 visual rows |
| GOV-13 analysis | `Documentation/04_Audit/GOV_13_ISLAND_SCALE_DECISION_ANALYSIS.md` | Decision support |
| Story Bible v1.5 | `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | `c38b8ba6…26b5` |
| Production Bible v1.3 | `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | `9cf216b8…2624` |
| Production Bible v1.4 | `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md` | `bad103fc…8eaeb0` |
| Asset register v1.1 | `Documentation/Assets/GAMORA_Official_Asset_Register_v1.1.md` | `d8489e58…` |
| Official asset manifest | `Assets/GAMORA_Official/_MANIFEST.csv` | 3 acquired + 1 not acquired |
| Unity project version | `UnityProject/ProjectSettings/ProjectVersion.txt` | `6000.6.7f1` |
| Package manifest | `UnityProject/Packages/manifest.json` | URP 17.6.0; no Input System/Timeline/Cinemachine/AI Nav/Addressables |
| Scenes | `UnityProject/Assets/_Project/Scenes/` | 5 scenes |
| Runtime scripts | `UnityProject/Assets/_Project/Scripts/` | 103 C# files |
| Data assets | `UnityProject/Assets/_Project/Data/` | 53 assets |

### F.2 Measurements performed

| Measurement | Result |
|---|---|
| Dataset row count and unique IDs | 329 / 329 |
| Schema fields | 15 |
| JSON/CSV parity cells | 4,935 / 0 mismatches |
| CSV regeneration | Byte-identical |
| Changed rows vs v1.3 | 2 (`GOV-10`, `GOV-11`) |
| Status counts | Recomputed; match JSON metadata |
| Phase counts | Recomputed; 7A 45, 7B 87, 7C 64, 8A 19, 8B 12, 8C 12, 9 41, 10 7, OWNER 5, EVIDENCE 1, legacy 36 |
| Dependency edges | 442 total, 398 open |
| Dependency-ready open rows | 22 |
| Strongly connected components > 1 (full dataset) | 35 |
| SCCs touching a Phase 7A row | 6 (sizes 36, 5, 4, 2, 2, 2 — same six as O-06) |
| `GOV-13` in an SCC | No — ordering inversion onto the `ENV-01/02/03` 3-cycle |
| `TEC-14`/`TEC-15` SCC | 2 nodes; `TEC-16` and `TEC-24` are outside it |
| Largest cycle | 36 nodes |
| Missing dependency IDs | 0 |
| Prompt dependency-order violations (with declared P12–P15 and P22–P23 seams) | 0 |
| Unity scripts / scenes / data assets | 103 / 5 / 53 |
| Git repository | None |

### F.3 Limitations

- No Unity editor, test suite, build or profiler was run during this audit.
- The last test results are B3-time evidence, not a post-D16 re-run.
- `Final.zip` is unavailable in the project and the user's accessible locations;
  current records govern.
- The visual assessment is based on written targets and available captures, not
  a colour-managed art review.
- The 24 visual rows are a minimum gap list, not a complete art production plan.
- The campaign schedule estimate is not a committed plan; it depends on the
  owner's schedule/funding decision, not on a new scale choice.
- No purchase, licence acceptance or external account action was performed.
- No standalone signed `GOV-13` A-2 decision file was found. The A-2 policy is
  evidenced by `PHASE_7A_GATE_STATUS.md` §5 and the owner brief, but the formal
  signed transcription and any authorized change-log entry are outstanding
  (OD-1a); the change-log entry is documentation recording, not a canon change.
- The O-06 “six cycles” and this audit's “35 SCCs” are counts at different scopes
  (Phase-7A-touching vs full dataset), not a contradiction.

### F.4 Documentation-only change check

This is the v1.2 final consistency correction pass. The pass changed only
documentation files: this roadmap, the updated
`POST_D16_ROADMAP_CORRECTION_AUDIT.md`, and the byte-for-byte preserved v1.0/v1.1
roadmap and v1.0 audit under `_superseded/`. The implementation trees and all
protected records were checked against the pre-correction baseline. Result:

| Check | Result |
|---|---|
| Implementation files changed under `UnityProject/Assets` | **0** |
| Implementation files changed under `Assets` | **0** |
| Implementation files changed under `Assets_Custom` / `Assets_External` | **0** |
| Scenes / prefabs / scripts / materials / textures / save schema changed | **0** |
| Historical signed decisions edited | **0** |
| Dataset JSON hash | `562f130a…b27f` (unchanged) |
| Dataset CSV hash | `7504cb98…e333` (unchanged) |
| Story Bible v1.5 hash | `c38b8ba6…26b5` (unchanged) |
| Production Bible v1.3 hash | `9cf216b8…2624` (unchanged) |
| Production Bible v1.4 hash | `bad103fc…8eaeb0` (unchanged) |
| Asset register v1.0 / v1.1 hashes | `a24ffa47…ad5e` / `d8489e58…dee8` (unchanged) |

The pre-correction roadmap versions are preserved at
`Documentation/04_Audit/_superseded/POST_D16_DEPENDENCY_AWARE_PRODUCTION_ROADMAP_v1.0.md`
(SHA-256 `4aae1605df62812ce54b553b29896d79b16f58ec01f446910e16ccd424a637bc`) and
`_superseded/POST_D16_DEPENDENCY_AWARE_PRODUCTION_ROADMAP_v1.1.md`
(`0b3026ca0d37a2f35b4940b903b577de8e1b7b87e32c3bb56e19cc3f5dd49153`).
The audit v1.0 is preserved at
`_superseded/POST_D16_ROADMAP_CORRECTION_AUDIT_v1.0.md`
(`7b4d587b442b8518303ed0c1c1e47e7d9947e124116e167f9348db16d89d8325`).
The full before/after record is in the correction report §13. No scene, prefab,
script, asset, material, texture, save schema, Bible content or dataset row
changed. No implementation prompt was started.

### F.5 Audit conclusion

The post-D16 state is accurately described by dataset v1.4 and the current Phase
7A records: 49/329 verified, 280 outstanding, Phase 7A 11/45, B4/B5 closed,
B6 deferred, B7 incomplete. The full graph has 35 multi-node SCCs; the six
reported by O-06 are exactly the SCCs that touch Phase 7A. The project therefore
needs a seam-aware, interleaved plan, not a phase-sequential one.

The minimum safe plan remains **23 prompts** (22 implementation + 1 external
Phase 11 verification), preceded by the existing decisions plus the
`OD-1a`–`OD-4a` reconciliations. Only **P01** is proposed for immediate
authorization. Nothing in this report authorizes implementation.

The v1.1 correction changed **closure rules and governance wording only**. The
v1.2 final pass resolved **three residual authority ambiguities** (`OD-3`/`OD-3a`,
`OD-4`/`OD-4a`, `OD-1`/change-log) without changing the 329-row dataset, any
status, the 280/276/3/4 allocation, the 23 prompts, any prompt ID assignment,
canon, Bible substantive content, the register or any Unity file. The
`TEC-14`/`TEC-15` seam now explicitly defers `TEC-14` closure to P23.

---

## STOP FOR OWNER REVIEW

**No implementation has started. No project file outside this report has been
changed. The owner is asked to review Sections A–F and decide `OD-1`/`OD-1a`,
`OD-2`, `OD-3`/`OD-3a` and `OD-4`/`OD-4a`, and to authorize `P01` only if the
plan is accepted. `OD-4` does not authorize `OD-4a`, and no prompt is authorized
by approval of this documentation correction.**
