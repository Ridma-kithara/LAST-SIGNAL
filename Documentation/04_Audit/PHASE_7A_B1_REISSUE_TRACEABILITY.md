# LAST SIGNAL — PHASE 7A B1 REISSUE TRACEABILITY (BEFORE/AFTER)

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Document ID | GAMORA-7A-B1-TRACE-002 |
| Date | 3 December 2026 |
| Scope | The four authorized B1 rows only |
| Authority | D2 controlled reissue |

## 1. Method

The v1.0 dataset was archived byte-for-byte before any change. A structural
comparison loaded both JSON files, indexed rows by ID, and compared every field
except the new reissue metadata (`history`, `reissued`, `reissueAuthority`).
Result: 329 rows in identical order, 325 unchanged, exactly four changed.

## 2. Requirement-to-code-to-test-to-evidence

### 2.1 `TUL-01` — multitool

| Link | Reference |
|---|---|
| Requirement | Multitool performs its canon functions with a visible model. |
| Implementation | `Scripts/Phase6/MultitoolService.cs`, `MultitoolTarget.cs`, `MultitoolView.cs`; `Prefabs/Phase7A/MultitoolView.prefab`; original `PROP_Multitool_A.blend` / `.fbx` |
| Interactions | Pry, cut, screw; condition bands; sheet-metal refusal; four wreck targets |
| EditMode | `Multitool_CanonModelAndPrefabExistWithinBudget`, `Multitool_ConditionBandsAndViewStateAreVisible`, `Multitool_PryCutScrewAndMetalPlateRefusalAreReal` |
| PlayMode | `Multitool_EquipsShowsModelAndPriesARealTarget` |
| Built player | 97/97 smoke; condition 85 -> 85; first-person model visible after reload |
| Captures | `Evidence/Phase7A/tul01_multitool_interaction.png`, `tul01_multitool_built_player.png` |
| Result | `VERIFIED_COMPLETE` |

### 2.2 `TEC-04` — save schema

| Link | Reference |
|---|---|
| Requirement | Every persistent choice, relationship, ending gate and world state is in the schema. |
| Implementation | `Scripts/Game/SaveGameService.cs` (`CurrentVersion = 3`), `Phase6SaveState.cs`, `Phase6SaveController.cs`, `CampaignStateService.cs`, `ToolState.cs` |
| Migration | v1 -> v2 -> v3; missing sections defaulted; previous-good backup retained |
| EditMode | `Save_VersionThreeRoundTripsEveryCampaignAndToolField`, `Save_VersionTwoMigratesToVersionThree`, `Save_VersionOneMigratesAndBackupRecovers` |
| Built player | Save/reload restores pack, survey, survival, campaign state and multitool condition |
| Result | `VERIFIED_COMPLETE` |

### 2.3 `MIS-32` + `TEC-01` — joint data architecture

| Link | Reference |
|---|---|
| Requirements | Missions/objectives/triggers/dialogue/rewards are data assets editable without code; all content types are data assets with schemas and validation. |
| Implementation | `Scripts/Data/*.cs` schemas and `ContentValidator`; `Scripts/Phase6/MissionService.cs` catalogue runtime; `Resources/Phase7A/Phase7AContentCatalog.asset`; `Data/Phase7A/**` |
| Authored content | 6 missions, 36 objectives, 4 dialogue graphs, 1 enemy, 1 encounter, 4 frames, 10 regions; 53 assets total |
| EditMode | `Data_ContentCatalogValidatesAndEveryContentTypeIsAnAsset`, `Data_AuthoredMissionValidatesWithoutACodeChange` |
| Builder evidence | `Evidence/Phase7A/PHASE_7A_B1_CONTENT_BUILDER.log` |
| Phase 6 regression | 156/156 |
| Result | `VERIFIED_COMPLETE` as one joint delivery |

The two IDs remain paired in every status record. Neither is recorded complete
without the other.

## 3. Before/after table

| ID | v1.0 status | v1.1 status | v1.0 gap | v1.1 gap |
|---|---|---|---|---|
| `TUL-01` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | No first-person model, condition state or pry/cut/screw interaction. | Empty |
| `TEC-04` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | Save could not represent the campaign. | Empty |
| `MIS-32` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | Missions hard-coded; no dialogue/encounter data. | Empty |
| `TEC-01` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | Only part of data-over-code met. | Empty |

## 4. Preservation statement

No other row, ID, dependency, phase, priority, acceptance criterion or test was
changed. The four v1.0 evidence/gap values are retained in each row's `history`
array. The pre-reissue JSON and CSV remain archived and hash-verified.
