# LAST SIGNAL — PHASE 7A BLOCKERS AND RISK REGISTER

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B1-BLOCK-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | OPEN ITEMS RECORDED — B1 VERIFIED, B2–B6 GATED |
| Scope | Blockers and risks affecting Phase 7A after B1 |
| Classification | Internal competition record |

## 1. Blocking items

A blocker is an item that prevents a defined next action. It is not a defect in
the completed B1 slice. B1 itself is verified; the items below gate B2–B7 and
the governance chain.

| ID | Area | State | Effect | Required to close | Decision owner |
|---|---|---|---|---|---|
| `BLK-01` | B2 authorization | **CLOSED** | `TEC-02` and `TEC-06` may not start. B1 `TEC-01` is implemented and verified, but the batch still needs explicit owner authorization. | Owner accepts B1 and authorizes B2 in writing. | Owner |
| `BLK-02` | B3 official asset chain | **CLOSED** | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15` and `TUL-06` remain gated. | Publish Production Bible v1.4 with the §A.6.2 correction (`GOV-10`); issue asset register v1.1 or a signed supersession (`GOV-11`). | Owner / documentation |
| `BLK-03` | B4 dialogue seam | **CLOSED** | `UAC-11`, `CHR-22`, `STO-07` and `TUL-05` may not start. | 7C `STO-10`, 8A `CHR-02` rig, 8C voice/subtitle work and an explicit joint 7A/7C seam approval. | Owner + producer |
| `BLK-04` | B5 Tidewatch seam | **CLOSED** | `TUL-02` may not start. | 7C `UAC-05`, 7B map/region work and an explicit joint 7A/7C seam approval. | Owner + producer |
| `BLK-05` | B6 forward-gated rows | **DEFERRED** | 29 rows remain outside 7A delivery until their foundations exist. No reallocation is authorized. | Separate owner reallocation or the named 7B/7C/8A/8C/9 prerequisites. | Owner |
| `BLK-06` | O-05 organiser rules | **OPEN** | The GAMORA development-start restriction is not fully confirmed. Missing organiser rules must not be invented. | Written organiser clarification, or a recorded owner decision that S-04 remains binding without it. | Owner / organiser |
| `BLK-07` | `GOV-09` official asset chain | **OPEN** | Official asset set remains 3/4. The Military Radio remains `PAID_NOT_ACQUIRED`. The O-04 custom replacement is selected but does not satisfy `GOV-09` or create an acquired-asset entry. | An owner decision on the radio path and verified existence/provenance for any custom replacement before it may be labelled `PROJECT_CREATED`. | Owner |
| `BLK-08` | Canon C-02 | **OPEN** | Production Bible v1.3 gives 480/520 m for Mount Vessa; Story Bible v1.5 gives 780 m. The conflict is recorded, not resolved. | Controlled canon correction in the owning document; no silent edit. | Owner / canon owner |
| `BLK-09` | Dataset reissue | **OPEN** | The four B1 rows are proposed `VERIFIED_COMPLETE`, not authoritative. The 329-row dataset has not been edited. | Owner acceptance plus a controlled reissue record. | Owner |
| `BLK-10` | B7 verification | **CLOSED** | Phase 7A cannot close. | All 45 rows have their own acceptance evidence, or are formally reallocated. | Owner |

## 2. Effect on the next run

| Next action | Permitted now? | Reason |
|---|---|---|
| Accept/reject B1 evidence | Yes | Owner review is the purpose of this stop. |
| Reissue the four B1 rows | No | Requires owner acceptance and a controlled dataset reissue. |
| Start B2 | No | `BLK-01`; B1 acceptance and explicit B2 authorization are absent. |
| Start B3 | No | `BLK-02`; O-02 v1.4 and O-03 v1.1 are not published/issued. |
| Start B4 | No | `BLK-03`; 7C/8A/8C prerequisites and seam approval are absent. |
| Start B5 | No | `BLK-04`; 7C/7B prerequisites and seam approval are absent. |
| Start B6 | No | `BLK-05`; no reallocation is authorized. |
| Change canon, Bibles or register | No | Controlled-change process only; B1 did not edit them. |
| Purchase or accept a licence | No | No purchase or licence action is authorized by B1. |

## 3. Risk register

| ID | Risk | Likelihood | Impact | Mitigation / current control |
|---|---|---|---|---|
| `R-01` | B1 proposed statuses are mistaken for an authoritative dataset reissue. | Medium | High | Every B1 document labels the statuses **proposed**; the 329-row dataset is unchanged; `BLK-09` records the reissue gate. |
| `R-02` | B2 starts without written authorization because `TEC-01` now exists. | Medium | High | `BLK-01`; gate status explicitly closes B2; the stop notice requires written authorization. |
| `R-03` | The O-05 organiser ambiguity is filled with an invented rule. | Low | High | S-04 remains binding; no missing rule was invented; `BLK-06` requires written clarification. |
| `R-04` | `GOV-09` or the official asset set is reported complete without an acquired radio. | Low | High | Official set remains 3/4; Military Radio is `PAID_NOT_ACQUIRED`; O-04 selection is not acquisition. |
| `R-05` | C-02 (480/520 m versus 780 m) is silently “fixed” in one document. | Low | Medium | Conflict remains recorded; no Bible edit; `BLK-08` requires a controlled correction. |
| `R-06` | Rollback is assumed to cover files the archive does not contain. | Medium | Medium | The rollback record states the exact archive coverage and the separate pre-B1 player backup; new B1-only files must be quarantined, not deleted. |
| `R-07` | Scripted built-player smoke is presented as a human playthrough or a cross-platform result. | Medium | Medium | Test matrix, B1 report and evidence index state the macOS x86_64 development-player limit and the scripted nature of the smoke test. |
| `R-08` | Rebuilding the tool prefab changes fileIDs and breaks scene references. | Low | High | The prefab was already correctly wired; only the builder diagnostic was corrected. The prefab was not rebuilt. Scene hash remains `d32feab5…`. |
| `R-09` | Test counts drift between documents and evidence. | Low | Medium | All documents use the executed counts: EditMode 70/70, PlayMode 30/30, built player 97/97, Phase 6 validation 156/156. |
| `R-10` | macOS Intel deprecation warning becomes a release blocker. | Medium | Low | The single warning is audited in `PHASE_6_BUILD_WARNINGS.txt`; it is a platform deprecation notice, not a build failure. |

## 4. Resolved during B1

| Item | Resolution | Evidence |
|---|---|---|
| Built-player `multitool condition restored from the save` failure | The smoke harness compared against the previous scene's destroyed tool object. It now records the saved condition and compares the reloaded tool to that value. The final built-player run passes 97/97 with condition 85 → 85. | `PHASE_7A_B1_BUILT_PLAYER_SMOKE.log` |
| Tool-builder `condition light: False` diagnostic | The reference was evaluated after the temporary prefab instance was destroyed, producing a false negative. The diagnostic now captures the wiring state before destruction. The prefab itself was already wired and was not rebuilt. | `Phase7AB1Tests.Multitool_CanonModelAndPrefabExistWithinBudget`; `PHASE_7A_B1_SHA256_MANIFEST.txt` |
| Temporary `Phase7ADiagnostics.cs` | Removed before the final evidence run. | File no longer present under `UnityProject/Assets`. |
| Build-warning count | Final build records 1 audited warning (Intel macOS deprecation), 0 errors. | `PHASE_6_BUILD_WARNINGS.txt`; `PHASE_7A_B1_MACOS_BUILD_REPORT.json` |

## 5. Items explicitly not treated as blockers

- M3–M6 are data-authored but locked; this is intended B1 scope, not a defect.
- M1's “Escape the cockpit” beat remains narrative framing in this slice and is
  not claimed as a discrete objective.
- The southern playable slice remains Wreck Coast/Tideline; the full ten-region
  70.3 km² world is future work.
- The editor PlayMode capture and the built-player capture are evidence of the
  executed checks, not a substitute for human playtesting.

## 6. Owner attention order

1. Accept or reject the B1 evidence.
2. If accepted, authorize the controlled reissue of the four B1 rows.
3. Decide whether to authorize B2.
4. Record the O-05 organiser position.
5. Decide the `GOV-09` radio path.
6. Decide the C-02 canon correction.

No item in this register is closed by the B1 result alone.
