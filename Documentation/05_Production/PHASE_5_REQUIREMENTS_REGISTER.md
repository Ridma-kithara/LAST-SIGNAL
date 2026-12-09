# LAST SIGNAL — Phase 5 Requirements Register

Status: Phase 5 implementation and audit register.
Date: 2026-12-02.
Project root: `/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL`.
Scene under test: `UnityProject/Assets/Scenes/Island_Phase5.unity`.
Frozen baseline: `UnityProject/Assets/Scenes/Island_Phase4.unity`,
SHA-256 `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b`.

Status vocabulary:

- **PASS** — implemented and verified with the evidence named.
- **PASS WITH CONDITIONS** — implemented and verified, but the stated limit is
  part of the result (stylised art, editor-only evidence, output-resolution
  evidence instead of performance profiling).
- **PARTIAL** — a real implementation exists, but part of the requested scope is
  not present.
- **BLOCKED** — an external dependency prevents completion.
- **NOT STARTED** — deliberately deferred; not claimed.

## 1. Governance and preservation

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| G-01 | Preserve Phase 4 work and canon | Phase 4 scene never opened for writing; Phase 5 scene is a separate copy. Phase 4 final report untouched. | Phase 4 scene hash matches the Phase 4 report; `PHASE_5_VALIDATION_REPORT.txt` G-01 checks | PASS |
| G-02 | Do not overwrite Phase 4 assets without backups | Pre-Phase 5 archive `_backups/phase5_pre_20261202_003641.tar.gz` (263 MB, SHA-256 `ab56f38c…c5032`) | Archive exists; validation checks size | PASS |
| G-03 | Do not invent story characters or alter Story Bible v1.5 / Production Bible v1.3 | No new named story character. Rowan is the existing player identity. Horror zones use canon landmark names only. | `PHASE_5_HORROR_ATMOSPHERE_DESIGN.md`; scene zone names | PASS |
| G-04 | Do not start Phase 6 | No Phase 6 scene, system or asset was created. | Repository inventory; completion report | PASS |
| G-05 | Do not claim Windows gameplay, RTX 5050 or true-4K profiling | macOS editor and macOS player only. 4K evidence is output resolution, not performance. | Completion report §10 | PASS |
| G-06 | Official Fab Military Radio requires owner approval | Remains `PAID_NOT_ACQUIRED`; no checkout, licence or download. | Existing Phase 4 provenance and report | BLOCKED |
| G-07 | Production Bible §A.6.2 correction requires owner approval | Remains pending; not edited. | Existing Phase 4 report | BLOCKED |
| G-08 | Keep the existing `PHASE_4_COMPLETION_REPORT.md` untouched | No Phase 4 report file was modified. Phase 5 writes only new Phase 5 documents. | File timestamps / audit | PASS |

## 2. Research, species accuracy and licensing

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| R-01 | Research real botanical species and use scientific names | 12 species with scientific names, origin, habitat and provenance. | `PHASE5_VEGETATION_REGISTER.json`; `VegetationSpecies` metadata | PASS |
| R-02 | Research real wildlife species and use scientific names | 8 species with scientific names, diet, conservation status and habitat. | `PHASE5_WILDLIFE_REGISTER.json`; `SpeciesProfile` assets | PASS |
| R-03 | Create distinct species, not recoloured clones | Distinct meshes, triangle budgets, leaf atlases, rigs and action sets. Validation checks 12/12 and 8/8 distinct LOD0 meshes. | Validation report; registers | PASS |
| R-04 | Do not use copyrighted Google Images as final assets | No web imagery shipped. All Phase 5 art is original procedural work. | Provenance records; registers | PASS |
| R-05 | Use only project-owned, CC0 or properly licensed sources | All Phase 5 assets are project-owned procedural work. Phase 4 CC0 sources remain documented separately. | Registers; provenance components | PASS |
| R-06 | No paid purchases or licences without owner approval | No paid asset acquired. | Completion report; existing Phase 4 radio status | PASS |
| R-07 | Label art honestly | Every register and provenance record says “original procedural interpretation … not a scan”. | Registers; validation | PASS |

## 3. Vegetation

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| V-01 | Full vegetation layers | Emergent (Hora, Kapok), canopy (Na, Jakfruit, Coconut, Fishtail palm), coastal (Mangrove, Sea Hibiscus), fern (Tree Fern, King Fern), vine (Liana), understory (shrub). | `PHASE5_VEGETATION_REGISTER.json`; scene counts | PASS |
| V-02 | 12 distinct species | 1,666 planted instances across 12 species. | Scene validation; `PHASE_5_VALIDATION_REPORT.txt` | PASS |
| V-03 | Species-accurate form and leaf character | Per-species procedural meshes and 12 distinct 1024² leaf atlases. | Leaf atlas register; evidence renders | PASS WITH CONDITIONS — stylised, not photoreal scans |
| V-04 | Wind interaction | `LAST SIGNAL/Foliage` vertex wind with global `_LS_WindMultiplier`. | Shader source; weather behavioural check | PASS |
| V-05 | Wetness response | Global `_LS_Wetness` darkens and glosses foliage. | Shader source; weather check | PASS |
| V-06 | Player interaction | `_LS_PlayerPush`, `_LS_PlayerRadius`, `_LS_PlayerPosition` push cards aside. | Shader source; validation | PASS WITH CONDITIONS — shader-level push, not per-leaf physics |
| V-07 | LODs | 3 LODs per species, monotonic triangle reduction. | Prefab inspection; validation 12/12 | PASS |
| V-08 | Instancing / draw-call control | Per-material joined FBX meshes (2–3 renderers per tree instead of thousands of leaf objects); GPU instancing enabled on Phase 5 materials. | Pipeline logs; prefab inspection | PASS WITH CONDITIONS — renderer counts measured, GPU instancing not profiled on Windows |
| V-09 | Collision | Trunk capsule colliders on all nine tree species; ferns, shrubs and lianas intentionally collider-free. | Scene validation 516/516 tree instances | PASS |
| V-10 | Ground cover retained | Phase 4 grass ground cover retained; legacy trees, shrubs and ferns removed. | Builder log; scene validation | PASS |
| V-11 | Vegetation provenance | Every prefab carries `AssetProvenance` and `VegetationSpecies`. | Validation 12/12 | PASS |

## 4. Wildlife

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| W-01 | 8 distinct wildlife species | Toque macaque, wild boar, Axis deer, water monitor, Sri Lanka junglefowl, Sri Lanka grey hornbill, land crab, Sri Lanka birdwing butterfly. | `PHASE5_WILDLIFE_REGISTER.json`; scene validation | PASS |
| W-02 | Anatomy and rigs | Generic rigs, 6–25 bones per species, skinned meshes, 3 LODs. | Registers; prefab validation | PASS WITH CONDITIONS — stylised low-poly anatomy |
| W-03 | Animations | 2–9 authored actions per species; canonical Idle/Walk/Run/Flee where applicable. | Register; animator controllers; PlayMode tests | PASS |
| W-04 | Sounds | 3D one-shot AudioSources; species call and flee clips; 18 original synthesised audio clips. | Audio register; prefab validation 8/8 | PASS |
| W-05 | Habitat and behaviour AI | State machine: Idle, Wander, Graze, Look, Call, Flee, Defend, Sleep, Fly, Rest. Terrain sampling, home territory, group alarm. | `WildlifeAgent.cs`; PlayMode flee/sleep test | PASS |
| W-06 | Day/night detection | Diurnal, crepuscular and nocturnal activity windows drive sleep and wake. | `SpeciesProfile.IsActiveAt`; PlayMode crab test | PASS |
| W-07 | Flee and defend | Detection by sight/hearing, flee, defensive aggression for boar, group alarm propagation. | PlayMode flee test; profile data | PASS WITH CONDITIONS — no combat damage model |
| W-08 | Groups | Authored group populations; manager alerts nearby same-species agents. | Scene counts; `WildlifeManager.AlertNearby` | PASS |
| W-09 | Performance-conscious updates | Distance-banded update intervals (0 / 0.08 / 0.18 / 0.35 / 0.6 s), active radius and max active agents. | `WildlifeManager`; PlayMode interval test; macOS smoke measurement 32.3 FPS at 1920×1080 | PASS WITH CONDITIONS — not profiled on Windows/RTX and below 60 FPS on the macOS dev machine |
| W-10 | Wildlife collision | Capsule colliders on all ground species; butterfly intentionally collider-free. | Scene validation 124/124 ground agents | PASS |
| W-11 | Wildlife provenance | Every prefab carries `AssetProvenance` and a species profile. | Validation 8/8 | PASS |

## 5. Human character

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| C-01 | Realistic proportions and face/hands | 1.72 m Rowan, 53-bone skeleton, 30 finger bones, authored face, hair, clothing, boots and pack. | Character register; preview renders; validation | PASS WITH CONDITIONS — readable stylised interpretation, not photoreal or scanned |
| C-02 | Correct rig | Generic rig with explicit Hips/Spine/Chest/Neck/Head, arms, legs and five fingers per hand. | `PHASE5_CHARACTER_REGISTER.json`; EditMode test | PASS |
| C-03 | Hand/object alignment | Grip anchors on the palm midpoint between wrist and middle-finger root; right/left anchor error 0.0000 m. | Validation; EditMode test; `CharacterRigController` | PASS |
| C-04 | Nine canonical actions | Idle, Walk, Run, CrouchIdle, CrouchWalk, Jump, Interact, Reach, LookAround. | Animator controller; PlayMode animation test | PASS |
| C-05 | Integrate with Phase 4 controller | Rowan replaces the primitive avatar under `PLAYER_Island`; controller height 1.72 m; camera retargeted. | Scene validation; PlayMode | PASS |
| C-06 | Do not alter Story Bible identity | No new backstory, dialogue, relationship or plot detail added. | Horror design doc; completion report | PASS |

## 6. Horror, atmosphere and world mood

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| H-01 | Horror/thriller contrast, not permanent darkness | Day/night cycle with a daylight island, golden dusk, readable moonlit night and local dread only. | Clock behavioural checks; night evidence renders | PASS |
| H-02 | Use real island locations | The Hollows, Meridian Annex, Lumen Station, Cormorant Tower and The Throat. | Scene zones; horror design doc | PASS |
| H-03 | Local post-process dread | Five local Volumes with trigger colliders, vignette, colour adjustments, film grain and chromatic aberration. | Validation 5/5; horror PlayMode test; `15_horror_hollows_dread.png` | PASS |
| H-04 | Global dread drives fog and foliage | `IslandTimeOfDay.GlobalDread` raises fog density and tints foliage. | Clock/zone code; behavioural checks | PASS |
| H-05 | Ambience direction | Day/night jungle beds, coast wind, stream, frogs, insects and dread layer. | `AmbienceDirector`; audio register | PASS |
| H-06 | Weather | Wind, wetness, storm state and rain particles; storm pushes shader globals. | Weather PlayMode test; scene validation | PASS WITH CONDITIONS — rain is a particle system, not a fluid simulation |
| H-07 | No scripted horror events yet | No jump-scare triggers, stalker AI, hallucination system or narrative horror sequence. | Horror design doc §5 | NOT STARTED — future phase |

## 7. Scene, integration and editor evidence

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| S-01 | Separate Phase 5 scene | `Island_Phase5.unity`, 62 MB, distinct hash from Phase 4. | Validation; scene file | PASS |
| S-02 | Preserve Phase 4 systems | Terrain, ocean, stream, bridge, camp, relay, crates, HUD, post volume, controller and interaction bridge retained. | Scene validation | PASS |
| S-03 | Wildlife populations in scene | 144 agents, 8 species. | Scene validation; builder log | PASS |
| S-04 | Rowan in scene | One `AVATAR_Rowan`, no primitive `Avatar`, one `CharacterRigController`. | Scene validation; PlayMode | PASS |
| S-05 | Open the production scene in Unity Editor | Editor opened with `Island_Phase5` and left open for the final evidence capture. | `Documentation/04_Audit/Evidence/Phase5/scene/unity_editor_phase5_open.png` | PASS |
| S-06 | Scene in build settings | `Island_Phase5.unity` added and enabled. | `EditorBuildSettings.asset` | PASS |
| S-07 | No missing scripts/materials/meshes | Full-scene scan returns 0 for each. | Validation | PASS |
| S-08 | URP-only materials | Every scene material uses a URP or LAST SIGNAL shader. | Validation | PASS |
| S-09 | Menu launches the Phase 5 island | `MainMenuController.islandScene = Island_Phase5`; menu scene updated; menu test expectation updated. | Menu PlayMode tests; macOS smoke test | PASS |
| S-10 | Player build includes the Phase 5 scene | Project build settings: MainMenu, Island_Phase4, Island_Phase5, AssetVerification. The Phase 5 player build includes MainMenu, Island_Phase5 and AssetVerification. | `EditorBuildSettings.asset`; `PHASE_5_BUILD_REPORT.json` | PASS |

## 8. Verification and regressions

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| T-01 | Blender source and FBX round-trip tests | 12 vegetation, 8 wildlife and 1 character source; FBX round-trip validates meshes, armatures and clips. | `PHASE5_*_REGISTER.json`; validation logs | PASS |
| T-02 | Prefab/LOD tests | 3 LODs per asset, monotonic triangle counts, colliders and material binding. | Phase 5 validation 148/148; EditMode tests | PASS |
| T-03 | Rig and animation tests | 53-bone Rowan rig, 30 finger bones, 9 clips; wildlife controllers expose every profile clip. | EditMode/PlayMode Phase 5 tests | PASS |
| T-04 | Collision tests | Tree colliders, ground wildlife colliders, butterfly exception, player capsule. | Validation; PlayMode | PASS |
| T-05 | AI tests | Flee movement, nocturnal sleep/wake, manager distance bands. | PlayMode Phase 5 tests | PASS |
| T-06 | EditMode regression | Full EditMode suite, 52 Phase 4 + 4 Phase 5 tests. | `PHASE_5_FINAL_EDITMODE_TEST_RESULTS.xml` — 56/56 | PASS |
| T-07 | PlayMode regression | Full PlayMode suite, 18 Phase 4 + 7 Phase 5 tests. | `PHASE_5_FINAL_PLAYMODE_TEST_RESULTS.xml` — 25/25 | PASS |
| T-08 | Phase 2 regression | Re-run `ProjectSetup.ValidateAll`. | `PHASE_5_PHASE2_REGRESSION.txt` | PASS |
| T-09 | Phase 3 regression | Re-run the Phase 3 validator. | `PHASE_5_PHASE3_REGRESSION.txt` | PASS |
| T-10 | Phase 4 regression | Re-run `Phase4Validation.ValidateAll`. | `PHASE_5_PHASE4_REGRESSION.txt` | PASS |
| T-11 | Real evidence, not fabricated captures | Editor renders, test XMLs, validation logs and hashes are stored under `Documentation/04_Audit`. | Evidence index | PASS |
| T-12 | No Windows/RTX/true-4K claims | macOS-only tests; 4K remains an output-resolution capability. | Completion report §10 | PASS |
| T-13 | macOS development player smoke test | Build `Builds/Phase5/macOS/LAST SIGNAL.app`, run with `-smokeTest`, exercise menu → Phase 5 → save → continue, and measure the development player. | `PHASE_5_BUILD_REPORT.json`; `PHASE_5_MACOS_SMOKE_TEST.txt` (25/25, exit 0, 32.3 FPS at 1920×1080); `phase5_build_menu.png`; `phase5_build_gameplay.png` | PASS WITH CONDITIONS — 32.3 FPS is below 60 FPS and is not a target pass |

## 9. Future systems

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| F-01 | Create/update a future-systems register | Map, HUD, menus, fast travel, fog of war, save/load and related systems recorded with current state and dependencies. | `PHASE_5_FUTURE_SYSTEMS_REGISTER.md` | PASS |
| F-02 | Do not present future systems as implemented | Every deferred system is marked NOT STARTED or PARTIAL with its dependency. | Future-systems register | PASS |

## 10. Result summary

- Phase 5 validation: **148 / 148 passed**.
- Phase 5 EditMode tests: **56 / 56 passed**
  (`PHASE_5_FINAL_EDITMODE_TEST_RESULTS.xml`).
- Phase 5 PlayMode tests: **25 / 25 passed**
  (`PHASE_5_FINAL_PLAYMODE_TEST_RESULTS.xml`).
- Phase 4 regression: **224 / 224 passed**; Phase 3: **91 / 91 passed**;
  Phase 2: **44 / 44 passed**.
- Major systems are functional, not placeholders: vegetation, wildlife, character,
  clock, weather, ambience and horror zones all run in the built scene.
- The phase is nevertheless **PARTIALLY COMPLETE** because the art is a stylised
  procedural interpretation rather than photoreal AAA parity, the character is
  not a scanned likeness, and Windows/RTX/true-4K profiling has not been done.
  These limits are stated in the completion report and are not hidden.
