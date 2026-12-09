# LAST SIGNAL — PHASE 7A B3 BLOCKERS AND RISKS

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B3-RISK-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **B3 VERIFIED; OPEN BLOCKERS AND RESIDUAL RISKS RECORDED** |
| Scope | B3 close-out, B4/B5, B7, governance, rollback and evidence integrity |
| Classification | Internal competition record |

## 1. Open blockers

| ID | Blocker | Evidence | Consequence | Owner action required |
|---|---|---|---|---|
| `BLK-B3-01` | B4 prerequisites absent | `PHASE_7A_B4_B5_PREREQUISITE_ASSESSMENT.md`; `BLK-03`; 7C `STO-10` `NOT_IMPLEMENTED`; 8A `CHR-02` partial Generic rig; 8C `CHR-27` `NOT_IMPLEMENTED`; no seam approval | B4 (`UAC-11`, `CHR-22`, `STO-07`, `TUL-05`) remains closed | Separate decision to implement 7C/8A/8C or approve a bounded joint slice, plus a written seam approval |
| `BLK-B3-02` | B5 prerequisites absent | `PHASE_7A_B4_B5_PREREQUISITE_ASSESSMENT.md`; `BLK-04`; 7C `UAC-05` map-only; 7B `ENV-31`/`UAC-07` compressed 7-region slice; no seam approval | B5 (`TUL-02`) remains closed | Separate decision to implement 7C/7B or approve a bounded joint slice, plus a written seam approval |
| `BLK-B3-03` | Dataset reissue withheld | D14; dataset v1.2 unchanged | B3 rows remain `PARTIALLY_IMPLEMENTED`; Phase 7A remains 6/45 authoritative | Accept/reject B3, then authorize a separate controlled reissue if accepted |
| `BLK-B3-04` | Exact pre-B3 byte-identical scene/source point absent | `PHASE_7A_B3_ROLLBACK_RECORD.md`; B2 final scene hash `e03b6160…b9c`; no retained copy after B3 wiring | Cannot roll back B3 source/scene byte-for-byte; post-B3 recovery archive and pre-B2 fallback only | Accept the documented gap or authorize a future pre-change archive policy |
| `BLK-B3-05` | `GOV-09` official asset chain incomplete | Official set 3/4; Military Radio `PAID_NOT_ACQUIRED` / `NOT_IMPORTED`; register v1.1 | `GOV-09` remains blocked; no radio integration claim | Confirm the D5 radio path or keep the official set at 3/4 |
| `BLK-B3-06` | O-05 organiser clarification absent | D4; S-04 binding; no written organiser clarification | Organiser-rule status remains `PARTIALLY VERIFIED`; missing rules must not be invented | Obtain written clarification or confirm S-04 remains binding |
| `BLK-B3-07` | C-02 canon conflict unresolved | D6; Story Bible 780 m vs Production Bible 480/520 m | Conflict remains recorded; no terrain/canon edit | Confirm deferral or authorize a canon correction |
| `BLK-B3-08` | B6 deferred | No reallocation decision | 29 forward-gated IDs remain deferred | Separate owner reallocation decision |
| `BLK-B3-09` | B7 not complete | D13; prior gate label said “closed” although 45/45 verification was never performed | Phase 7A completion claim withheld | Correct the label in audit records; do not treat B7 as complete |
| `BLK-B3-10` | `GOV-10`/`GOV-11` not reissued | D14; PB v1.4 and register v1.1 published but dataset rows remain `REQUIRES_OWNER_APPROVAL` | Publication evidence is complete, but the dataset still records the pre-publication state | Decide whether to reissue `GOV-10`/`GOV-11` separately or with the B3 rows |

## 2. Residual risks

| ID | Risk | Likelihood | Impact | Mitigation / current state |
|---|---|---|---|---|
| `RSK-B3-01` | The B2 manifest is mistaken for a current-state manifest | Medium | High — false “unchanged” or “missing” conclusions | The manifest is labelled a historical pre-B3 snapshot; `PHASE_7A_B3_CHANGE_SET.txt` records 518 unchanged / 15 differing / 0 missing and identifies the B3 additions |
| `RSK-B3-02` | The missing pre-B3 scene baseline is forgotten | Medium | High — an attempted rollback may restore the wrong baseline | Documented in the rollback record; post-B3 archive and pre-B2 fallback are separately described |
| `RSK-B3-03` | Intermediate smoke failures are mistaken for current failures | Low | Medium — misleading test narrative | Final log is authoritative; the three-iteration history is recorded in the test matrix; only the final 117/117 log is retained |
| `RSK-B3-04` | Diagnostic bridge logs are cited as acceptance evidence | Low | Medium — non-authoritative result cited | Moved to `Evidence/Phase7A/_diagnostics/` with a README; the evidence index excludes them |
| `RSK-B3-05` | Runtime test side effects drift protected captures or materials | Medium | High — prior evidence overwritten | B2 capture and sky material were restored and re-hashed after the final smoke; future runs should stage captures outside the evidence tree |
| `RSK-B3-06` | Binary scene text greps return false zeroes | Medium | Medium — wrong conclusion about scene contents | Scene facts are verified by the read-only editor audit and PlayMode tests, not by text grep |
| `RSK-B3-07` | Dataset wording is stale against partial code foundations | Medium | Medium — assessment repeats an inaccurate “nothing exists” claim | B4/B5 assessment records the actual trust/avatar foundations and the stronger missing threshold/Humanoid/180-bone requirements |
| `RSK-B3-08` | Publication rows remain open after publication | High | Medium — `GOV-08` dependency row is not authoritative | Proposal covers `GOV-10`/`GOV-11` separately; owner decides whether to reissue them with the five B3 rows |
| `RSK-B3-09` | B7 “closed” label survives in older records | Medium | High — false completion impression | D13 correction recorded; current gate/progress/stop records state B7 is not complete |
| `RSK-B3-10` | Platform scope is overstated | Low | High — unsupported Windows/RTX/4K claim | All records state macOS x86_64 development only; no Windows, RTX 5050 or true-4K claim |
| `RSK-B3-11` | Scripted smoke is treated as a human playthrough | Medium | Medium — fun/readability/balance overstated | Test matrix and stop notice state no human playthrough was performed |
| `RSK-B3-12` | B3 save flags conflict with a future save-schema change | Low | Medium — migration work | B3 uses the existing campaign world-flag block; no schema version change; future schema work must include the flags in migration tests |
| `RSK-B3-13` | New B3 scripts are lost in a future builder rebuild | Low | High — scene wiring regression | `Phase6IslandBuilder` calls `Phase7AB3Wiring.Apply()` before saving; the wiring is idempotent and tested |
| `RSK-B3-14` | Official wrapper prefabs are accidentally edited | Low | High — provenance and Phase 3 hardening damage | B3 attaches behaviour to connected scene instances; wrapper bytes and GUIDs are recorded as unchanged |

## 3. Risk acceptance

| Risk | Accepted by | Basis |
|---|---|---|
| Pre-B3 byte-identical rollback gap | Controller, pending owner review | No retained copy exists; the gap is documented rather than concealed |
| Scripted smoke only | Controller, pending owner review | The smoke is deterministic and repeatable; it is not a human playthrough |
| macOS x86_64 development only | Controller, pending owner review | The build target is explicit; no other platform is claimed |
| Dataset reissue withheld | Owner D14 | The authoritative dataset remains v1.2 until a separate decision |

The owner is asked to accept or reject these residual risks with the B3 result.

## 4. Disposition

- B3 implementation and evidence are complete and verified.
- B4 and B5 remain closed on real prerequisites, not on invented ones.
- B6 remains deferred; B7 is not complete.
- `GOV-09` remains blocked at 3/4; the radio remains `PAID_NOT_ACQUIRED`.
- O-05 remains unresolved with S-04 binding; C-02 remains deferred.
- Dataset v1.2 is unchanged; Phase 7A remains **6/45 authoritative
  `VERIFIED_COMPLETE`, 39/45 open**.
- The run stops for owner review.
