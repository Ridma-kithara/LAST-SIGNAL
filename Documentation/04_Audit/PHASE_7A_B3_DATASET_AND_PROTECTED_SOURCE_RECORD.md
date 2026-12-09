# LAST SIGNAL — PHASE 7A B3 DATASET AND PROTECTED-SOURCE RECORD

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B3-DATA-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **DATASET v1.2 UNCHANGED BY B3; PROTECTED SOURCES VERIFIED** |
| Scope | B3 implementation, dataset preservation, canon and source integrity |
| Classification | Internal competition record |

## 1. Dataset identity

| Field | Value |
|---|---|
| Dataset path | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` |
| Dataset version | 1.2 |
| Rows | 329 |
| Phase 7A rows | 45 |
| Phase 7A `VERIFIED_COMPLETE` | 6 |
| Phase 7A `PARTIALLY_IMPLEMENTED` | 13 |
| Phase 7A `NOT_IMPLEMENTED` | 26 |
| Overall `VERIFIED_COMPLETE` | 42 |
| Overall `PARTIALLY_IMPLEMENTED` | 94 |
| Overall `NOT_IMPLEMENTED` | 159 |
| JSON SHA-256 | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` |
| CSV path | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.csv` |
| CSV SHA-256 | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` |
| B3 reissue | **None** — D14 withholds it |

The dataset is byte-identical to the B2 reissue state and to the B3 entry gate.
B3 changed no requirement row, status, evidence field, gap field, dependency,
acceptance criterion or history entry.

### 1.1 B3 rows

| Row | Current status | Proposed status | Applied? |
|---|---|---|---|
| `GOV-08` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | **No** |
| `TUL-13` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | **No** |
| `TUL-14` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | **No** |
| `TUL-15` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | **No** |
| `TUL-06` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | **No** |

The proposed evidence and gap text is in
`PHASE_7A_B3_DATASET_STATUS_CHANGE_PROPOSAL.md`. It is a proposal, not a
dataset edit.

### 1.2 Publication rows

`GOV-10` and `GOV-11` are also eligible for reissue on the D9/D10 publication
evidence, but they are not part of the five-row B3 package. Their proposal is
recorded separately in the same proposal document. They remain
`REQUIRES_OWNER_APPROVAL` until a separate reissue is authorized.

## 2. Protected documents

| Document | SHA-256 | Baseline | Result |
|---|---|---|---|
| Story Bible v1.5 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | B1/B2 manifest | **Unchanged** |
| Production Bible v1.3 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | B1/B2 manifest | **Unchanged** |
| Official asset register v1.0 | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` | B1/B2 manifest | **Unchanged** |
| Requirement dataset JSON | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` | B2 reissue | **Unchanged by B3** |
| Requirement dataset CSV | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` | B2 reissue | **Unchanged by B3** |
| Story Bible canon | 214 km² total / 70.3 km² playable / 143.7 km² scenic/HLOD | O-01 A-2 | **Unchanged** |
| Mount Vessa | 780 m | Story Bible v1.5 | **Unchanged** |
| C-02 | Production Bible 480/520 m conflict | D6 deferral | **Recorded, not edited** |

The authorized B3 publications are separate from the protected set:

| Document | SHA-256 | State |
|---|---|---|
| Production Bible v1.4 | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` | Published under D9; supersedes v1.3 only for §A.6.2 |
| Official asset register v1.1 | `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` | Published under D10; supersedes v1.0 |

## 3. Authorized B3 changes

### 3.1 New runtime and test sources

| File | Purpose |
|---|---|
| `Scripts/Gameplay/SearchableCrate.cs` | Crate search, loot, flag and full-pack refusal |
| `Scripts/Gameplay/SpliceableCable.cs` | Cable splice, kit and condition costs, flag |
| `Scripts/Gameplay/BridgeTraversal.cs` | Bridge weight test, crossing flag |
| `Scripts/Editor/Phase7AB3Wiring.cs` | Idempotent scene wiring and catalogue refresh |
| `Scripts/Editor/Phase7AB3SceneAudit.cs` | Read-only scene audit |
| `Assets/Tests/EditMode/Phase7AB3Tests.cs` | Seven B3 EditMode tests |
| `Assets/Tests/PlayMode/Phase7AB3PlayModeTests.cs` | Three B3 PlayMode tests |

### 3.2 Modified files

| File | B3 change |
|---|---|
| `Scripts/Data/Phase6Content.cs` | Adds the `splice_kit` item |
| `Data/Items/Phase6ContentCatalog.asset` | Regenerated with `splice_kit` |
| `Scripts/Editor/Phase6IslandBuilder.cs` | Calls `Phase7AB3Wiring.Apply()` before saving |
| `Scripts/Editor/Phase6Validation.cs` | Adds eleven B3 checks and updates three count/wording lines |
| `Scripts/Gameplay/PlayerInteractionBridge.cs` | Updates interaction feedback; removes stale cable/bridge lines |
| `Scripts/UI/PlayerSmokeTest.cs` | Adds B3 built-player checks; fixes three deterministic lookups |
| `Assets/Tests/EditMode/Phase6SystemsTests.cs` | Adds one `splice_kit` category assertion |
| `Scenes/Island_Phase6.unity` | Adds B3 components, trigger and pickups |

### 3.3 Audit and publication documents

| File | Purpose |
|---|---|
| `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md` | D9 publication |
| `Documentation/Assets/GAMORA_Official_Asset_Register_v1.1.md` | D10 publication |
| `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD_v1.2_D9-D14.md` | D9–D14 authority |
| `Documentation/04_Audit/PHASE_7A_B3_ENTRY_GATE_AND_PUBLICATION_REPORT.md` | Entry gate and publication evidence |
| `Documentation/04_Audit/PHASE_7A_B3_*.md` | B3 close-out records |
| `Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_*` | B3 evidence |

## 4. GUID and content preservation

| Asset class | Result |
|---|---|
| Scene GUID | `08c812a5cdea347e881733bd12a5e396` preserved |
| Official wrapper prefabs | Not edited; crate, cable and bridge prefab bytes unchanged |
| Wrapper GUIDs | `d4135ee3…a1f1`, `6fcf5a5a…eabb`, `80d4f330…f6eb` preserved |
| Existing script GUIDs | No existing script renamed or re-GUIDed |
| New script GUIDs | Seven new `.meta` GUIDs; no collision |
| Content catalogue | Intentionally regenerated with `splice_kit` |
| Scene content | B3 adds components, one trigger child and two pickups; the bridge deck collider and non-B3 scene content are untouched |
| B1 capture | Restored to `be87ddb8bf24c0c3de6e68ed616e0c6503eea6a9aee4f33107313b654c20c08f` |
| B2 capture | Restored to `5dc42e16ab76048673997227b51df39c8703856da2fba49c027bf39a3e5bcb4b` |
| Sky material | Restored to `dafe266986f33534fd397895d373f55caab7c4d50b4f0396eddc8fc614f57a65` |

The official wrapper prefab files were not modified. B3 attaches behaviour to
connected scene instances, preserving the Phase 3 hardened wrappers and their
provenance.

## 5. Restored runtime side effects

| Artifact | Drift | Final state |
|---|---|---|
| `Art/Custom/Materials/Phase4_Sky.mat` | Runtime day/night serialization during PlayMode | Restored to `dafe2669…f57a65`; final build and smoke left it unchanged |
| `Evidence/Phase7A/PHASE_7A_B2_MULTITOOL_INTERACTION.png` | Overwritten by the B3 PlayMode run | Restored to B2 hash `5dc42e16…bcb4b` |
| `Evidence/Phase7A/tul01_multitool_interaction.png` | No drift | B1 hash `be87ddb8…c08f` |

These are test-environment side effects, not design changes. All were restored
and re-hashed before the final build and smoke.

## 6. Dataset and protected-source verification

| Check | Result |
|---|---|
| Dataset JSON hash matches B3 entry gate | Pass |
| Dataset CSV hash matches B3 entry gate | Pass |
| Dataset rows | 329 |
| Phase 7A rows | 45 |
| B3 rows unchanged | 5 / 5 |
| Story Bible v1.5 hash | Pass |
| Production Bible v1.3 hash | Pass |
| Official asset register v1.0 hash | Pass |
| Production Bible v1.4 hash | Pass |
| Official asset register v1.1 hash | Pass |
| No purchase or licence acceptance | Pass |
| No canon edit | Pass |

## 7. Disposition

- The dataset is **v1.2, unchanged by B3**.
- The five B3 rows are **implemented and verified, not reissued**.
- Phase 7A remains **6/45 authoritative `VERIFIED_COMPLETE`, 39/45 open**.
- The proposed five-row reissue is recorded, not applied.
- `GOV-10` and `GOV-11` remain `REQUIRES_OWNER_APPROVAL` pending a separate
  reissue decision.
- No protected source was edited outside the D9/D10 publications.
- The B3 run stops for owner review.
