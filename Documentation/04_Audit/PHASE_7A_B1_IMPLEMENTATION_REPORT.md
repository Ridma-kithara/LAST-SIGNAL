# LAST SIGNAL — PHASE 7A B1 IMPLEMENTATION REPORT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B1-REPORT-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | B1 IMPLEMENTED AND VERIFIED — OWNER SIGN-OFF AND DATASET REISSUE PENDING |
| Scope | `TUL-01`, `TEC-04`, joint `MIS-32` + `TEC-01` |
| Authority | Conditional O-06 approval for B1 only |
| Classification | Internal competition record |

## 1. Executive summary

Batch 1 is implemented in the Phase 6 island slice and has passed its automated
and built-player verification:

- **70/70 EditMode tests**, including seven new B1 tests;
- **30/30 PlayMode tests**, including one new real-scene multitool test;
- **97/97 built-player smoke checks**, including 28 new B1 checks;
- **156/156 Phase 6 validation checks**, with the frozen Phase 4 and Phase 5
  scene hashes unchanged.

The four B1 rows now have their required acceptance evidence. Their proposed
status is `VERIFIED_COMPLETE` **for the B1 scope only**, subject to owner
acceptance and a controlled dataset reissue. The authoritative 329-row dataset
has not been edited by this report. `MIS-32` and `TEC-01` are proposed as a
joint pair; neither is marked complete alone.

Phase 7A is **not** complete. 41 of the 45 Phase 7A rows remain open, B2–B6 have
not started, and the Phase 6 verdict remains `PARTIALLY COMPLETE`.

## 2. Requirement outcomes

| ID | Acceptance criterion | B1 implementation | Verification | Proposed status |
|---|---|---|---|---|
| `TUL-01` | Multitool performs its canon functions with a visible model. Test: tool interaction test and capture. | First-person model, condition, pry/cut/screw, four world targets, metal-plate refusal, built-player capture. | EditMode multitool tests; PlayMode real-target test with capture; new B1 built-player checks for pickup, all three functions, refusal and condition restore. | `VERIFIED_COMPLETE` (B1) — pending sign-off |
| `TEC-04` | Every persistent choice, relationship, ending gate and world state is in the schema. Test: save round-trip for every schema field. | Save version 3 with campaign and tool snapshots, v1/v2 migration. | Save round-trip of every campaign/tool field; v2→v3 migration; built-player save/reload. | `VERIFIED_COMPLETE` (B1) — pending sign-off |
| `MIS-32` | Missions, objectives, triggers, dialogue and rewards are data assets editable without code. Test: data-asset schema validation and a mission authored without a code change. | M1–M6 assets, 36 objective assets, dialogue/reward data, data-driven `MissionService`. | Catalog validation; persisted-asset checks; in-memory authoring trial; M1/M2 runtime tests. | `VERIFIED_COMPLETE` (B1, joint) — pending sign-off |
| `TEC-01` | All content types are data assets with schemas and validation. Test: data-asset schema test and content-authoring trial. | Schemas and validator for missions, objectives, dialogue, enemies, encounters, frames and regions. | Content validation; all content type counts; authoring trial; duplicate/reference checks. | `VERIFIED_COMPLETE` (B1, joint) — pending sign-off |

`MIS-32` + `TEC-01` are recorded as one delivery. The pair is not split in the
traceability, test matrix or proposed status.

## 3. Data architecture (`MIS-32` + `TEC-01`)

### 3.1 Asset locations

| Content | Path | Count |
|---|---|---|
| Missions | `UnityProject/Assets/_Project/Data/Phase7A/Missions/` | 6 |
| Objectives | `UnityProject/Assets/_Project/Data/Phase7A/Objectives/` | 36 |
| Dialogue graphs | `UnityProject/Assets/_Project/Data/Phase7A/Dialogue/` | 4 |
| Enemies | `UnityProject/Assets/_Project/Data/Phase7A/Enemies/` | 1 |
| Encounters | `UnityProject/Assets/_Project/Data/Phase7A/Encounters/` | 1 |
| Frames | `UnityProject/Assets/_Project/Data/Phase7A/Frames/` | 4 |
| Regions | `UnityProject/Assets/_Project/Data/Phase7A/Regions/` | 1 catalogue, 10 regions |
| Runtime catalogue | `UnityProject/Assets/_Project/Resources/Phase7A/Phase7AContentCatalog.asset` | 1 |

The runtime catalogue is loaded with
`Resources.Load("Phase7A/Phase7AContentCatalog")`. It references the Phase 6
item catalogue for items and recipes, so item content is not duplicated.

### 3.2 Schemas and validation

The new data types are:

- `MissionDefinition` — id, title, act, region, summary, playable state,
  auto-start mission, objectives, dialogue graph, rewards and test-case ids;
- `ObjectiveDefinition` — id, text, objective type, target, optional flag;
- `DialogueGraph` — dialogue id, nodes, speakers, lines, choices and links;
- `EnemyDefinition` — enemy id, archetype, stats, behaviour and region;
- `EncounterDefinition` — encounter id, enemy references, triggers and rewards;
- `FrameDefinition` — frame id, 64 symbols, 384 bits, ending gates;
- `RegionCatalog` — the ten canon region ids and display names;
- `Phase7AContentCatalog` — the startup mission and all content references.

`ContentValidator` checks:

- unique and non-empty ids;
- mission → objective, dialogue, region, reward and encounter references;
- objective type/target validity;
- dialogue node and choice links, including forward references;
- frame symbol/bit totals (64 symbols, 384 bits) and ending gates;
- enemy/encounter references;
- the ten-region catalogue and canon region names.

The authoring run completed with no errors or warnings:

> `[PHASE7A] Authored 6 missions, 4 dialogue graphs, 1 enemy, 1 encounter and 4 frames.`

### 3.3 Mission content

M1 and M2 remain playable; M3–M6 are authored and visibly locked because their
world content is outside the southern slice. M1 retains its existing **three
primary objectives**:

1. Reach the beach;
2. Treat the forearm wound and stabilise the ribs;
3. Find shelter before nightfall.

M1 also has three optional objectives: read the safety card, recover the
emergency flare and recover the multitool. The canon “Escape the cockpit” beat
is narrative framing in the M1 summary; it is **not** a discrete implemented
objective in this slice and is not claimed as one. M1 auto-starts M2. M3–M6 are
not playable.

### 3.4 Runtime

`MissionService` now reads `Phase7AContentCatalog` instead of hard-coded
missions. Completion, triggers, rewards and auto-start use runtime state and
`CampaignStateService`. Mission assets are read-only definitions; progress is
never written into them. The legacy `NotifyEvent` path still satisfies
location/flag/event beats so the Phase 6 acceptance tests keep their original
expectations.

## 4. Campaign and save (`TEC-04`)

### 4.1 Campaign state

`CampaignStateService` owns:

- world flags;
- faction trust;
- character relationships and relationship state;
- dialogue choices and seen dialogue nodes;
- NPC state and location;
- ending gates and evidence;
- seen cinematics;
- world-state entries.

`Capture()` and `Restore()` cover every field.

### 4.2 Save schema version 3

`Phase6SaveState` now carries `campaign` and `tools`. `ToolState` records the
tool id, condition, equipped state and selected function. `SaveGameService`
writes version 3 and migrates version 1 → version 2 → version 3. The B1 tests
cover:

- a full version-3 round trip of every campaign field listed above;
- both tool fields (condition and selected function) and equipped state;
- migration from a version-2 file, including `migratedFromVersion2`;
- the existing version-1 migration path in the Phase 6 gate.

The Phase 6 validation check that previously asserted the literal “version 2”
now asserts `SaveGameService.CurrentVersion`. This is a schema-change update,
not a weakened test. Two new checks assert that the written save carries the
campaign block and the multitool condition block.

## 5. Multitool (`TUL-01`)

### 5.1 Asset

The tool is original LAST SIGNAL work, created in Blender 4.5.17 LTS:

| Item | Value |
|---|---|
| Source | `Assets_Custom/Blender/Tools/PROP_Multitool_A.blend` |
| Export | `Assets_Custom/Exports/Tools/PROP_Multitool_A.fbx` |
| Unity import | `UnityProject/Assets/_Project/Art/Custom/Models/Tools/PROP_Multitool_A.fbx` |
| Triangle count | **836** (budget **2,500**) |
| Condition lamp | `Multitool_ConditionLight` |
| Prefab | `UnityProject/Assets/_Project/Prefabs/Phase7A/MultitoolView.prefab` |
| Prefab GUID | `5d2fb978bc12d4af780875e2acbb9b58` |
| FBX GUID | `f77d25019b0be48aa9885cb544efdb9f` |
| Asset record | `Assets_Custom/Blender/Tools/PROP_Multitool_A_record.json` |
| Status | `PROJECT_CREATED` — not a purchased asset |

### 5.2 Functions and condition

`MultitoolService` implements:

- **Pry** — jammed panels, wood and similar targets;
- **Cut** — cables and similar targets;
- **Screw** — fasteners and access panels;
- condition 0–100 with wear per target;
- bands: Serviceable (>70), Worn (36–70), Failing (1–35), Broken (0);
- explicit refusal for `MetalPlate` (“The multitool cannot cut sheet metal.
  Find another way.”);
- refusal when broken, unowned, holstered or using the wrong function;
- repair and condition events;
- save/restore of condition, equipped state and selected function.

`MultitoolView` shows or hides the first-person model, applies the function
pose, plays a short use motion and tints the condition lamp by band. The
prefab's serialized `conditionLight` is asserted by the EditMode model test:
it resolves to the MeshRenderer named `Multitool_ConditionLight` and is also
present in `conditionRenderers`. The tool is parented under the third-person
camera and is not a world pickup.

The tool-builder diagnostic previously printed `condition light: False` because
it evaluated the reference after destroying the temporary prefab instance. The
diagnostic was corrected to capture the wiring state before destruction; the
prefab itself was already wired and was not rebuilt, so its GUIDs and scene
references are unchanged.

### 5.3 Scene targets

The rebuilt Phase 6 scene contains `P7A_MULTITOOL_TARGETS` at the wreck with:

| Object | Function | Material | Event |
|---|---|---|---|
| `P7A_Tool_PryPanel` | Pry | Wood | `wreck:panel` |
| `P7A_Tool_Cable` | Cut | Cable | `wreck:cable` |
| `P7A_Tool_ScrewPanel` | Screw | Fastener | `wreck:access_panel` |
| `P7A_Tool_HullPlate` | Pry | MetalPlate | `wreck:hull_plate` (must refuse) |

`PLAYER_Island` carries `MultitoolService`; `CAMERA_ThirdPerson` carries the
`P7A_MultitoolView` prefab instance; `SYSTEM_Campaign` carries the campaign
state. The Phase 6 save controller references the campaign and the multitool.

## 6. Verification results

| Suite | Result | Evidence |
|---|---|---|
| Content builder/validator | 6 missions, 4 dialogue graphs, 1 enemy, 1 encounter, 4 frames; no errors | `PHASE_7A_B1_SHA256_MANIFEST.txt`; builder log |
| EditMode | **70 passed / 0 failed** | `PHASE_7A_B1_EDITMODE_TEST_RESULTS.xml` |
| PlayMode | **30 passed / 0 failed** | `PHASE_7A_B1_PLAYMODE_TEST_RESULTS.xml` |
| Built-player smoke | **97 passed / 0 failed** | `PHASE_7A_B1_BUILT_PLAYER_SMOKE.log` |
| Phase 6 validation | **156 passed / 0 failed** | `PHASE_7A_B1_PHASE6_VALIDATION_REPORT.txt` |
| Tool capture (editor PlayMode) | 1600×900 PNG | `tul01_multitool_interaction.png` |
| Tool capture (built player) | 1920×1080 PNG with HUD and refusal | `tul01_multitool_built_player.png` |

The built-player smoke test is a scripted check of the real macOS development
player, not a human playthrough. It exercised the menu, new game, Phase 6
island, the multitool pickup and all three functions, the metal-plate refusal,
the save/reload path and the restored tool/campaign state.

## 7. Canon and scope preservation

| Canon / rule | Status in B1 |
|---|---|
| 214 km² total, 70.3 km² playable, 143.7 km² scenic/HLOD | Preserved as binding canon; no world-scale build or claim in B1. |
| Mount Vessa 780 m | Preserved as story canon; the Production Bible 480/520 m conflict (C-02) remains open. |
| Ten regions | The region catalogue contains all ten ids; the playable slice remains Wreck Coast/Tideline. |
| Military Radio | Remains `PAID_NOT_ACQUIRED`; no purchase or licence acceptance. |
| O-05 / GAMORA organiser rules | Remains `PARTIALLY VERIFIED — ORGANISER CLARIFICATION REQUIRED`; no missing rule was invented. |
| Official asset register | Not edited; `GOV-09` remains open and the official set remains 3/4. |
| Story Bible / Production Bible / dataset | Not edited; source hashes re-verified. |
| Phase 6 verdict | Remains `PARTIALLY COMPLETE`. |

## 8. Deliberate non-claims and limitations

- This report does **not** claim Phase 7A completion, 45/45 closure or a dataset
  reissue.
- M3–M30 and D12 content is not implemented. M3–M6 are data-authored but locked.
- The canon “Escape the cockpit” objective is not a separate implemented
  objective in this slice.
- B2–B6 were not started.
- The built-player evidence is macOS x86_64 development-player evidence. No
  Windows, RTX 5050, true-4K or platform-performance claim is made.
- The built-player smoke test is scripted; it does not replace human play
  testing or a fun/readability review.
- The multitool is original project work, not the GAMORA Fab Military Radio and
  not a purchased asset.
- No purchase, cart, checkout, payment, subscription or licence acceptance was
  performed.

## 9. Files changed or added

**Data and schemas**

- `Assets/_Project/Scripts/Data/MissionDefinition.cs`
- `Assets/_Project/Scripts/Data/ObjectiveDefinition.cs`
- `Assets/_Project/Scripts/Data/DialogueGraph.cs`
- `Assets/_Project/Scripts/Data/EnemyDefinition.cs`
- `Assets/_Project/Scripts/Data/EncounterDefinition.cs`
- `Assets/_Project/Scripts/Data/FrameDefinition.cs`
- `Assets/_Project/Scripts/Data/RegionCatalog.cs`
- `Assets/_Project/Scripts/Data/Phase7AContentCatalog.cs`
- `Assets/_Project/Scripts/Data/ContentValidator.cs`
- `Assets/_Project/Data/Phase7A/**`
- `Assets/_Project/Resources/Phase7A/Phase7AContentCatalog.asset`

**Runtime and save**

- `Assets/_Project/Scripts/Phase6/MissionService.cs`
- `Assets/_Project/Scripts/Phase6/CampaignStateService.cs`
- `Assets/_Project/Scripts/Phase6/MultitoolService.cs`
- `Assets/_Project/Scripts/Phase6/MultitoolView.cs`
- `Assets/_Project/Scripts/Phase6/ToolState.cs`
- `Assets/_Project/Scripts/Phase6/Phase6SaveState.cs`
- `Assets/_Project/Scripts/Phase6/Phase6SaveController.cs`
- `Assets/_Project/Scripts/Game/SaveGameService.cs`

**Editor, asset and scene**

- `Assets/Editor/Phase7AContentBuilder.cs`
- `Assets/Editor/Phase7AToolBuilder.cs`
- `Assets/_Project/Prefabs/Phase7A/MultitoolView.prefab`
- `Assets/_Project/Art/Custom/Models/Tools/PROP_Multitool_A.fbx`
- `Assets/Scenes/Island_Phase6.unity` (rebuilt from frozen Phase 5)
- `Assets_Custom/Blender/Tools/PROP_Multitool_A.blend`
- `Assets_Custom/Exports/Tools/PROP_Multitool_A.fbx`
- `Assets_Custom/Previews/PROP_Multitool_A.png`

**Tests and diagnostics**

- `Assets/_Project/Tests/EditMode/Phase7AB1Tests.cs`
- `Assets/_Project/Tests/PlayMode/Phase7AToolPlayModeTests.cs`
- `Assets/_Project/Scripts/Diagnostics/PlayerSmokeTest.cs`
- `Assets/Editor/Phase6Validation.cs` (version-3 assertions and campaign/tool checks)
