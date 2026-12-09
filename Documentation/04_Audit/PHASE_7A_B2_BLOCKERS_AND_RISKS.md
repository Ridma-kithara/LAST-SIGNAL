# LAST SIGNAL — PHASE 7A B2 BLOCKERS AND RISKS

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B2-RISK-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **B2 IMPLEMENTED; DOWNSTREAM GATES REMAIN BLOCKED** |
| Scope | B2 close-out and the gates that remain closed |
| Classification | Internal competition record |

## 1. Blockers

### 1.1 Owner decisions on B2

| Blocker | State | Consequence |
|---|---|---|
| D7 — accept/reject B2 evidence | **OPEN** | `TEC-02`/`TEC-06` cannot be treated as accepted |
| D8 — authorize controlled B2 reissue | **OPEN** | The two rows remain `PARTIALLY_IMPLEMENTED` in dataset v1.1 |

D1–D3 do not imply D7 or D8. B2 implementation is complete, but no authoritative
status change has occurred.

### 1.2 Downstream batches

| Batch | Blocker | State |
|---|---|---|
| B3 | O-02 v1.4 and O-03 register v1.1 not published; `GOV-10`/`GOV-11` open | **CLOSED** |
| B4 | 7C `STO-10`, 8A rig, 8C voice/subtitles and explicit seam approval absent | **CLOSED** |
| B5 | 7C `UAC-05`, 7B map/region work and explicit seam approval absent | **CLOSED** |
| B6 | No owner reallocation decision for the 29 forward-gated rows | **DEFERRED** |
| B7 | 45/45 not reached | **CLOSED** |

### 1.3 Governance, asset and canon blockers

| Blocker | State | Consequence |
|---|---|---|
| `GOV-09` official asset chain | **BLOCKED** | Official asset set remains 3/4 |
| Military Radio | `PAID_NOT_ACQUIRED` | D5 selected the original Blender replacement; no purchase or licence acceptance |
| O-05 organiser rules | `PARTIALLY VERIFIED — ORGANISER CLARIFICATION REQUIRED` | S-04 remains binding; missing rules must not be invented |
| C-02 Mount Vessa conflict | **DEFERRED by D6** | Story Bible 780 m preserved; Production Bible 480/520 m conflict remains recorded |
| Phase 7A completion | **NOT COMPLETE** | 4/45 authoritative `VERIFIED_COMPLETE`; 41/45 open |

### 1.4 Evidence limitations

| Limitation | State |
|---|---|
| Windows build/player | Not executed |
| RTX 5050 GPU behaviour | Not executed |
| True-4K resolution/performance | Not executed |
| High-end performance profiling | Not executed |
| Human playthrough, fun/readability/balance | Not performed |
| Organiser clarification | Not received |

These are evidence limits, not failures. No untested item is reported as passed.

## 2. Risks

| # | Risk | Likelihood | Impact | Mitigation / state |
|---:|---|---|---|---|
| R1 | A PlayMode run rewrites `Phase4_Sky.mat` through `IslandTimeOfDay` serialization | Medium | Low | Final sky restored to pre-B2 `dafe2669…f57a65`; final build and smoke verified unchanged. Re-check after any future PlayMode run. |
| R2 | A PlayMode run overwrites the B1 multitool capture | Medium | Medium | B2 test now writes `PHASE_7A_B2_MULTITOOL_INTERACTION.png`; B1 capture restored to `be87ddb8…c08f`. |
| R3 | Folder/assembly migration breaks serialized script references | Medium | High | 106/106 pre-B2 `.cs` GUIDs preserved; 0 missing scripts; scene repair content-diff PASS; 79/79 EditMode and 30/30 PlayMode. |
| R4 | Scene repair changes unrelated scene content | Low | High | Only four target script references changed; 116,333 non-target objects digest-identical; transforms, meshes, materials and colliders matched. |
| R5 | No Git repository; rollback depends on archives | Certain | Medium | Pre-B1 and pre-B2 archives hash-verified and gzip-tested; procedure recorded. Archives must not be deleted. |
| R6 | B2 archive is large (1.18 GB) and excludes `Builds`/`Library` | Certain | Low | Source and audit evidence are covered; the player is reproducible from source. Store the archive intact. |
| R7 | macOS x86_64 development build only | Certain | Medium | Claim is limited to the executed platform; Windows/RTX/4K remain untested. |
| R8 | One build warning (Intel macOS deprecation) | Certain | Low | Audited; no error. Track Unity's future removal of x86_64 support. |
| R9 | Event-bus migration changes cross-system timing | Low | Medium | Typed payload tests, lifecycle tests, 79/79 EditMode, 30/30 PlayMode, 97/97 smoke. |
| R10 | Assembly boundary change forces reflective/type-name lookups | Low | Low | `PlayerSmokeTest` keeps the same checks/thresholds using assembly-safe lookup; 97/97 smoke. |
| R11 | Content builder not rerun after path updates | Low | Low | B2 did not change content assets; builder path constants were updated and statically checked; 55/55 B1 data manifest entries matched byte-for-byte. A future content change must rerun the builder. |
| R12 | Intermediate 25/30 PlayMode result mistaken for final | Low | Medium | Superseded XML/log retained and explicitly labelled; final 30/30 result is authoritative. |
| R13 | Dataset accidentally reissued without authority | Low | High | B2 did not edit the dataset; v1.1 hash re-verified; D7/D8 remain open. |

## 3. Conditions for resuming

1. Owner records D7 (accept/reject B2 evidence).
2. If accepted, owner records D8 and a separate controlled reissue is executed for
   `TEC-02` and `TEC-06` only.
3. B3 remains closed until O-02 v1.4 and O-03 register v1.1 are published and
   `GOV-10`/`GOV-11` are satisfied.
4. B4/B5 remain closed until the named 7C/7B/8A/8C prerequisites and explicit
   seam approvals exist.
5. B6 remains deferred until a separate reallocation decision.
6. Any organiser clarification conflicting with S-04 stops the affected work.
7. The pre-B1 and pre-B2 archives remain available and are not removed before
   the next controlled phase is authorized.

No further implementation is authorized by this record.
