# LAST SIGNAL — PHASE 7A B1 TRACEABILITY

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Document ID | GAMORA-7A-B1-TRACE-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | B1 TRACE COMPLETE — OWNER REVIEW REQUIRED |
| Scope | `TUL-01`, `TEC-04`, joint `MIS-32` + `TEC-01` |
| Classification | Internal competition record |

## 1. Trace method

Each B1 row is traced from:

1. the requirement dataset and handover text;
2. the canon source cited by the handover;
3. the B1 implementation;
4. the acceptance criterion and test;
5. the executed test result;
6. the evidence path and SHA-256.

The trace does not change any acceptance criterion, dependency edge or status in
the authoritative dataset. Proposed statuses are for owner acceptance and a
controlled reissue only.

## 2. Source-to-delivery table

| Requirement | Canon / handover source | B1 delivery | Acceptance criterion | Executed test | Evidence |
|---|---|---|---|---|---|
| `TUL-01` | Story Bible v1.5 §I.7 (PDF p.119); Production Bible v1.3 §G.6.2 (p.86) | First-person multitool model; condition 0–100; pry/cut/screw; four wreck targets; metal-plate refusal; save state | Multitool performs its canon functions with a visible model. Test: tool interaction test and capture. | `Phase7AB1Tests.Multitool_*`; `Phase7AToolPlayModeTests.Multitool_EquipsShowsModelAndPriesARealTarget`; built-player smoke checks | `tul01_multitool_interaction.png`; `tul01_multitool_built_player.png`; smoke log; EditMode/PlayMode XML |
| `TEC-04` | Production Bible v1.3 §B.13 (p.27), §L.0 (p.128) | Save schema v3 with campaign and tool snapshots; v1/v2 migration; full campaign state capture/restore | Every persistent choice, relationship, ending gate and world state is in the schema. Test: save round-trip for every schema field. | `Phase7AB1Tests.Save_VersionThreeRoundTripsEveryCampaignAndToolField`; `Save_VersionTwoMigratesToVersionThree`; Phase 6 save gate | EditMode XML; Phase 6 validation report; built-player save/reload checks |
| `MIS-32` | Production Bible v1.3 §B.12 (p.26), §L.4 (p.131), §L.5 (p.132) | M1–M6 mission assets; 36 separate objectives; dialogue/reward references; data-driven `MissionService`; runtime completion state | Missions, objectives, triggers, dialogue and rewards are data assets editable without code. Test: data-asset schema validation and a mission authored without a code change. | `Phase7AB1Tests.Data_ContentCatalogValidatesAndEveryContentTypeIsAnAsset`; `Data_AuthoredMissionValidatesWithoutACodeChange`; existing mission runtime tests | EditMode XML; catalogue and asset manifest; builder log |
| `TEC-01` | Production Bible v1.3 §L.0 (p.128), §L.4 (p.131) | Schemas and validation for missions, objectives, dialogue, enemies, encounters, frames and regions; runtime catalogue | All content types are data assets with schemas and validation. Test: data-asset schema test and content-authoring trial. | Same data tests as `MIS-32`, plus all-content-type count checks and frame/region validation | EditMode XML; asset manifest; builder log |

**Joint rule:** `MIS-32` and `TEC-01` are one delivery. The pair is not split
and neither is marked complete alone.

## 3. Detailed trace

### 3.1 `TUL-01` — multitool

**Requirement text (preserved):** Add the first-person multitool model,
condition state and pry/cut/screw interactions.

**Implementation trace:**

| Element | Where | What it proves |
|---|---|---|
| Blender model | `Assets_Custom/Blender/Tools/PROP_Multitool_A.blend` | Original editable source, 836 triangles, under the 2,500 budget |
| FBX export | `Assets_Custom/Exports/Tools/PROP_Multitool_A.fbx` | Unity-ready export |
| Unity import | `Assets/_Project/Art/Custom/Models/Tools/PROP_Multitool_A.fbx` | Imported mesh with condition lamp |
| Prefab | `Assets/_Project/Prefabs/Phase7A/MultitoolView.prefab` | First-person view prefab, `MultitoolView` component |
| Service | `Scripts/Phase6/MultitoolService.cs` | Pry/cut/screw, condition wear, bands, refusal, save |
| View | `Scripts/Phase6/MultitoolView.cs` | Visible/hidden model, pose, condition tint |
| Targets | `Scripts/Phase6/MultitoolService.cs` (`MultitoolTarget`) | World interactions and mission events |
| Scene | `Assets/Scenes/Island_Phase6.unity` | `P7A_MultitoolView`, `P7A_MULTITOOL_TARGETS`, four targets |
| Save | `ToolState.cs`, `Phase6SaveState.cs` | Condition/equipped/function persistence |

**Acceptance trace:**

| Criterion element | Test | Result |
|---|---|---|
| Visible model | `Multitool_ConditionBandsAndViewStateAreVisible`; PlayMode view assertions; built-player capture | Pass |
| Pry | EditMode `Multitool_PryCutScrewAndMetalPlateRefusalAreReal`; PlayMode real pry target; built-player pry check | Pass |
| Cut | EditMode cut target; PlayMode real cable target; built-player cut check | Pass |
| Screw | EditMode screw target; PlayMode real fastener target; built-player screw check | Pass |
| Condition state | Condition bands, wear, broken refusal; save/reload condition 85→85 in built player | Pass |
| Metal-plate refusal | EditMode refusal; built-player refusal with HUD message; no condition consumed | Pass |
| Model budget | `Multitool_CanonModelAndPrefabExistWithinBudget` (≤2,500 triangles) | Pass (836) |

**Evidence hashes:** see `PHASE_7A_B1_SHA256_MANIFEST.txt` entries for the
Blender source, FBX, prefab, captures and test XML.

---

### 3.2 `TEC-04` — campaign/save schema

**Requirement text (preserved):** Extend the save schema for dialogue, trust,
endings, NPC and cinematic state.

**Schema trace:**

| Persistent field | Schema member | Round-trip test |
|---|---|---|
| Persistent choices | `CampaignSnapshot.dialogueChoices` | Choice id, node, dialogue and value |
| Seen dialogue | `CampaignSnapshot.seenDialogueNodes` | Dialogue:node key |
| Faction trust | `CampaignSnapshot.trust` | Faction id and value |
| Relationships | `CampaignSnapshot.relationships` | Character, value and state |
| NPC state | `CampaignSnapshot.npcs` | NPC id, state and location |
| Ending gates | `CampaignSnapshot.endingGates` | Ending id, unlocked, evidence |
| Cinematics | `CampaignSnapshot.cinematics` | Cinematic id |
| World state | `CampaignSnapshot.worldState` | Key/value entries |
| World flags | `CampaignSnapshot.worldFlags` | Flag set |
| Tool state | `ToolSnapshot.tools` | Tool id, condition, equipped, function |

**Acceptance trace:**

| Criterion element | Test | Result |
|---|---|---|
| Every campaign field round-trips | `Save_VersionThreeRoundTripsEveryCampaignAndToolField` | Pass |
| Version-2 migration | `Save_VersionTwoMigratesToVersionThree` | Pass |
| Version-1 migration | Phase 6 validation `Version-1 save migrates to the current schema version` | Pass |
| Built-player save/reload | Smoke checks for campaign world state and tool condition | Pass (85→85) |
| Schema version | `SaveGameService.CurrentVersion` = 3; Phase 6 gate asserts current version | Pass |

**Evidence:** EditMode XML; Phase 6 validation report; built-player smoke log.

---

### 3.3 `MIS-32` + `TEC-01` — data architecture and authored content

**Requirement text (preserved):**

- `MIS-32`: Move the M1–M6 definitions into data assets; add schemas,
  validation and the authoring flow.
- `TEC-01`: Convert missions, dialogue, enemies, encounters and frames to data
  assets with schemas and validation.

**Content trace:**

| Content type | Assets | Count | Validation |
|---|---|---|---|
| Missions | `MIS_M1`–`MIS_M6` | 6 | ids, titles, objective references, region, playable/auto-start |
| Objectives | `OBJ_M1_*`–`OBJ_M6_*` | 36 | id, type, target, optional flag |
| Dialogue | `DLG_M1_WRECK`, `DLG_M2_TIDEWATCH`, `DLG_M5_TIDELINE`, `DLG_M6_RELAY` | 4 | node/choice links, speakers |
| Enemies | `ENM_WARDEN_PATROL` | 1 | id, region, stats |
| Encounters | `ENC_M6_WARDEN_SEARCH` | 1 | enemy/mission references |
| Frames | `FRM_PLAIN`, `FRM_DISCLOSURE`, `FRM_HANDOVER`, `FRM_OVERSIGHT` | 4 | 64 symbols, 384 bits, ending gates |
| Regions | `RegionCatalog` | 10 | canon ids and names |

**Mission runtime trace:**

| Behaviour | Where | Test |
|---|---|---|
| Load from catalogue | `MissionService.LoadCatalog()` | Data tests and mission tests |
| M1 starts; three primaries | `MIS_M1` and objective assets | Existing M1 tests |
| M1 completes; M2 auto-starts | `autoStartMissionId = M2` | `Missions_M1LeadsToM2AndLaterActsStayLocked` |
| M2 completes | M2 objectives | Existing M2 test |
| M3/M6 locked | `playable = false` | Existing lock test |
| Progress not stored in assets | Runtime state / save snapshot | Save tests |
| Legacy event compatibility | `NotifyEvent` accepts event/flag/location | Existing mission tests |

**Acceptance trace:**

| Criterion element | Test | Result |
|---|---|---|
| All content types are assets | `Data_ContentCatalogValidatesAndEveryContentTypeIsAnAsset` | Pass |
| No schema/reference errors | `ContentValidator.Validate(catalog)` in test and builder | Pass (0 errors) |
| Objectives are separate assets | Asset path assertion per objective | Pass (36) |
| Mission authored without code | `Data_AuthoredMissionValidatesWithoutACodeChange` | Pass (in-memory authoring trial) |
| Frames close at 64/384 | Per-frame assertions | Pass (4/4) |
| Ten regions | Region catalogue count | Pass (10) |
| Runtime uses data | Mission tests + built-player M1 active | Pass |

**Limitations recorded:**

- M1–M6 are authored; mission content outside M1–M6 is not authored by B1.
- M3–M6 are data-complete but locked because their world content is outside the
  slice.
- The “Escape the cockpit” beat remains narrative framing, not a separate M1
  objective in this slice.
- The authoring trial is an in-memory/validator trial, not a new shipped mission
  beyond M1–M6.

**Evidence:** EditMode XML; builder output; `PHASE_7A_B1_SHA256_MANIFEST.txt`;
asset paths and GUIDs.

## 4. Canon and governance trace

| Rule | Trace |
|---|---|
| 214 km² / 70.3 km² / 143.7 km² | O-01 A-2 binding; B1 does not build or claim the world scale. The southern slice is unchanged. |
| Mount Vessa 780 m | Story Bible binding; C-02 conflict with Production Bible 480/520 m remains recorded, not resolved by B1. |
| Ten regions | `RegionCatalog` contains all ten; only Wreck Coast/Tideline are playable in the slice. |
| Military Radio | `PAID_NOT_ACQUIRED`; no purchase, no licence acceptance, no official-set change. |
| `GOV-09` | Remains blocked; official set 3/4. |
| O-05 | Remains `PARTIALLY VERIFIED — ORGANISER CLARIFICATION REQUIRED`; no rule invented. |
| O-02 / O-03 | Approved policy, not published/reissued; `GOV-10`/`GOV-11` remain open. |
| Story/Production Bibles and dataset | Hashes re-verified; not edited. |
| Phase 6 verdict | Remains `PARTIALLY COMPLETE`. |

## 5. Proposed status record

| ID | Proposed status | Basis | Owner action |
|---|---|---|---|
| `TUL-01` | `VERIFIED_COMPLETE` (B1) | AC and evidence complete | Accept and authorize reissue |
| `TEC-04` | `VERIFIED_COMPLETE` (B1) | AC and evidence complete | Accept and authorize reissue |
| `MIS-32` | `VERIFIED_COMPLETE` (B1, joint) | AC and evidence complete as a pair | Accept pair and authorize reissue |
| `TEC-01` | `VERIFIED_COMPLETE` (B1, joint) | AC and evidence complete as a pair | Accept pair and authorize reissue |

No dataset row is changed by this document. The proposed statuses become
authoritative only through a controlled reissue.
