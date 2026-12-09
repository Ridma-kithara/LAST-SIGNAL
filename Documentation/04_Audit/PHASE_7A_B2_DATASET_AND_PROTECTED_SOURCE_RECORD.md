# LAST SIGNAL — PHASE 7A B2 DATASET AND PROTECTED-SOURCE RECORD

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B2-DATA-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **DATASET v1.1 UNCHANGED BY B2; PROTECTED SOURCES VERIFIED** |
| Scope | `TEC-02` and `TEC-06` implementation; dataset, canon and source preservation |
| Classification | Internal competition record |

## 1. Dataset identity

| Field | Value |
|---|---|
| Dataset path | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` |
| Dataset version | 1.1 |
| Rows | 329 |
| Phase 7A rows | 45 |
| Phase 7A `VERIFIED_COMPLETE` | 4 |
| Phase 7A `PARTIALLY_IMPLEMENTED` | 15 |
| Phase 7A `NOT_IMPLEMENTED` | 26 |
| JSON SHA-256 | `52af6583c28aad7811d53a12fe76a7e749bc0bc4c74831246002951fb649dc2b` |
| CSV path | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.csv` |
| CSV SHA-256 | `47f9fc9f36baaab0a055803d4ab32e24a5675c3fb634c403d5e155f7c56dccf8` |
| B2 reissue | **None** |

The four B1 rows remain authoritative `VERIFIED_COMPLETE`:

| Row | Status | Dependency |
|---|---|---|
| `TUL-01` | `VERIFIED_COMPLETE` | `TUL-20` |
| `TEC-04` | `VERIFIED_COMPLETE` | `MIS-33` |
| `MIS-32` | `VERIFIED_COMPLETE` (joint) | `TEC-01` |
| `TEC-01` | `VERIFIED_COMPLETE` (joint) | `MIS-32` |

The two B2 rows remain unchanged:

| Row | Status | Dependency | Note |
|---|---|---|---|
| `TEC-02` | `PARTIALLY_IMPLEMENTED` | `TEC-01` | Implementation verified; reissue not authorized |
| `TEC-06` | `PARTIALLY_IMPLEMENTED` | `TEC-01` | Implementation verified; reissue not authorized |

D3 authorized implementation only. It did not authorize a dataset reissue.
Any status change for `TEC-02`/`TEC-06` requires the separate owner decisions
D7 and D8 recorded in the B2 gate report.

## 2. Protected documents

| Document | SHA-256 | Baseline | Result |
|---|---|---|---|
| Story Bible v1.5 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | B1 manifest match | Unchanged |
| Production Bible v1.3 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | B1 manifest match | Unchanged |
| Official asset register | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` | 30 November backup match | Unchanged |
| Requirement dataset JSON | `52af6583c28aad7811d53a12fe76a7e749bc0bc4c74831246002951fb649dc2b` | v1.1 D2 reissue | Unchanged by B2 |
| Requirement dataset CSV | `47f9fc9f36baaab0a055803d4ab32e24a5675c3fb634c403d5e155f7c56dccf8` | v1.1 D2 reissue | Unchanged by B2 |

The dataset's pre-reissue v1.0 hash in the B1 manifest was
`fec114d19cb127f83f0ec2a6a74e03c95ec9505673a048bb2728c22a516fbb59`.
The only difference between that baseline and the current dataset is the
owner-authorized D2 four-row reissue, recorded in
`PHASE_7A_B1_ACCEPTANCE_AND_REISSUE_REPORT.md` and
`PHASE_7A_DATASET_VERSION_AND_HASH_RECORD.md`.

## 3. Canon preservation

| Canon item | State |
|---|---|
| 214 km² total / 70.3 km² playable / 143.7 km² scenic/HLOD | Preserved; no change |
| Mount Vessa 780 m | Preserved in Story Bible v1.5; no terrain or canon edit |
| Ten canon regions | Preserved; region catalogue unchanged |
| Production Bible 480/520 m conflict (`C-02`) | Deferred by D6; still recorded, not edited |
| Phase 7B/7C/8A/8B/8C world work | Not started |

B2 is a code/structure batch. It built no world-scale content and made no
terrain, narrative or canon change.

## 4. GUID and content preservation

The full verification output is
`Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B2_PROTECTED_SOURCE_VERIFICATION.txt`.

| Asset class | Before | After | Result |
|---|---:|---:|---|
| Prefab GUIDs (all) | 68 | 68 | 68/68 preserved; 0 missing |
| Project prefabs | 64 | 64 | 64/64 preserved; 60 moved byte-identically |
| `.cs` GUIDs (all) | 106 | 113 | 106/106 preserved; 7 new; 0 missing |
| Project runtime/editor script GUIDs | 93 | 98 | 93/93 preserved; 5 new |
| Editor script GUIDs | 22 | 22 | 22/22 preserved |
| Data `.asset` files | 133 | 133 | 133/133 byte-identical |
| Materials | 131 | 131 | 131/131 byte-identical |
| Prefabs | 68 | 68 | 68/68 byte-identical |
| Controllers | 9 | 9 | 9/9 byte-identical |
| Scenes | 5 | 5 | 4/5 byte-identical; `Island_Phase6` authorized repair |
| `Packages` | 2 files | 2 files | Unchanged |

The three legacy assembly definitions were intentionally replaced by the
§L.1.1 assembly set: six runtime assemblies, `NexusForge.Editor`, and the split
`NexusForge.Tests` / `NexusForge.Tests.PlayMode` assemblies. No script GUID was
lost.

## 5. Authorized changes

| Change | Count | Authorization | Verification |
|---|---:|---|---|
| Typed event-bus producer/consumer migration | 9 runtime systems | D3 / `TEC-02` | EditMode event tests; 79/79 suite |
| `IInteractionHud` UI/gameplay decoupling | 2 scripts | D3 / assembly boundary | UI assembly has no gameplay/UI cycle; tests pass |
| Assembly-safe smoke-harness lookup | 1 script | D3 / `TEC-06` | Same checks and thresholds; 97/97 smoke |
| Editor path constants to §L.1.1 | 20 scripts | D3 / `TEC-06` | Static diff; Phase 6 validation 156/156 |
| Test path constants | 3 EditMode files | D3 / `TEC-06` | Path-only diff; no assertion weakened |
| Evidence capture filename | 1 PlayMode file | D3 / evidence integrity | B1 capture restored; B2 capture separate |
| Scene target script repair | 4 leaves | D3 / `TEC-06` verification | Non-target content hash-identical; diagnostics 0 missing |
| Folder/assembly move | 62 runtime + 22 editor scripts; 60 prefabs; data assets | D3 / `TEC-06` | GUIDs preserved; 55/55 B1 manifest data entries match |

## 6. Restored runtime side effects

| Artifact | Drift | Final state |
|---|---|---|
| `Art/Custom/Materials/Phase4_Sky.mat` | Runtime day/night serialization during PlayMode | Restored to pre-B2 `dafe2669…f57a65`; final build and smoke left it unchanged |
| `Evidence/Phase7A/tul01_multitool_interaction.png` | Overwritten by an earlier B2 PlayMode run | Restored to B1 hash `be87ddb8…c08f`; B2 capture now writes a separate file |

These are test-environment side effects, not design changes. Both were
restored and re-hashed before the final build and smoke.

## 7. Disposition

- The dataset is **v1.1, unchanged by B2**.
- `TEC-02` and `TEC-06` are **implemented and verified, not reissued**.
- Phase 7A remains **4/45 authoritative `VERIFIED_COMPLETE`, 41/45 open**.
- No protected source was edited outside the recorded D2 reissue.
- No purchase, licence acceptance or asset-register change occurred.
- The B2 run stops for owner review.
