# LAST SIGNAL — Phase 5 Completion Report

Status: **PARTIALLY COMPLETE**.
Date: 2026-12-02.
Project root: `/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL`.
Production scene: `UnityProject/Assets/Scenes/Island_Phase5.unity`
(SHA-256 `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141`,
62 MB).
Frozen baseline: `UnityProject/Assets/Scenes/Island_Phase4.unity`
(SHA-256 `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b`).

## 1. Verdict

Phase 5 is **not** a photoreal AAA deliverable, and this report does not claim
that it is. It is a complete, playable, verified implementation of the Phase 5
systems on top of a deliberately stylised original art set:

- twelve distinct vegetation species with botanical metadata, LODs and collision;
- eight distinct wildlife species with rigs, actions, audio and behaviour AI;
- one integrated human character, Rowan, with a 53-bone rig, thirty finger
  bones, nine actions and calibrated hand anchors;
- a working day/night cycle, weather, ambience and five local horror zones;
- a rebuilt island scene with 1,666 plants, 144 animals and the Phase 4 systems
  preserved;
- validation, EditMode, PlayMode, Phase 2/3/4 regressions and a macOS player
  smoke test.

The phase is marked **PARTIALLY COMPLETE** for four honest reasons:

1. The art is an original stylised procedural interpretation, not photoreal or
   scanned. This applies to vegetation, wildlife and Rowan.
2. Windows gameplay, RTX 5050 behaviour and true-4K performance were not tested.
   The macOS development player is the only executed build. It measured
   **32.3 FPS at 1920×1080**, which is below a 60 FPS target and is reported as
   a limitation, not a pass.
3. Scripted horror events, a stalker, sanity/fear mechanics and full-island
   geography are not implemented. The five dread zones are atmospheric, not
   scripted set pieces.
4. The paid Fab Military Radio and the Production Bible §A.6.2 correction remain
   blocked on owner approval.

Phase 6 has not been started.

## 2. Preservation and governance

| Item | Result |
|---|---|
| Phase 4 scene | Byte-identical; SHA-256 matches the Phase 4 report |
| Phase 4 final report | Untouched; SHA-256 `5c0daba4c34d5a514860f275ca167948c508c5d2aca69bcd80f307ee6514a897` |
| Pre-Phase 5 backup | `_backups/phase5_pre_20261202_003641.tar.gz`, 263 MB, SHA-256 `ab56f38c41ea879ee3a8b44222e509be579522f06f9e5353c86095fc441c5032` |
| Phase 5 scene | Separate file; never writes the Phase 4 scene |
| Canon | No new story character, faction or location; zone names come from Story Bible v1.5 |
| Phase 6 | Not started |

The main menu now targets `Island_Phase5` instead of `Island_Phase4`, so a built
game starts in the Phase 5 world. The menu test expectation was updated with it.
The Phase 4 scene remains in build settings and is still loaded directly by the
Phase 4 regression suite. The Phase 4 scene file and final report were not
modified.

An earlier working name, “Cider Ridge”, was a typo for **Cinder Ridge**. Cinder
Ridge is the central-north spine in canon and is not part of this southern scene
slice, so the eastern rise is correctly named **Meridian Annex** instead. The
typo and the correction are recorded in the horror design note.

## 3. Vegetation

Twelve species were authored in Blender as original procedural interpretations.
Each has a `.blend`, LOD0/1/2 FBX exports, a 1024² leaf atlas, a species profile
and provenance.

| Species | Scientific name | Layer | Planted | LOD0/1/2 triangles |
|---|---|---|---:|---|
| Hora | *Dipterocarpus zeylanicus* | Emergent | 42 | 5,856 / 1,624 / 948 |
| Kapok | *Ceiba pentandra* | Emergent | 20 | 5,526 / 1,580 / 982 |
| Na | *Mesua ferrea* | Canopy | 96 | 6,426 / 1,444 / 712 |
| Jakfruit | *Artocarpus heterophyllus* | Canopy | 52 | 5,188 / 1,476 / 878 |
| Coconut | *Cocos nucifera* | Canopy / coastal | 54 | 440 / 316 / 264 |
| Fishtail palm | *Caryota urens* | Canopy / understory | 28 | 188 / 84 / 38 |
| Mangrove | *Rhizophora apiculata* | Coastal | 38 | 4,506 / 1,254 / 740 |
| Sea hibiscus | *Hibiscus tiliaceus* | Coastal | 68 | 1,454 / 536 / 402 |
| Tree fern | *Cyathea gigantea* | Fern | 118 | 204 / 156 / 148 |
| King fern | *Angiopteris evecta* | Fern | 260 | 104 / 72 / 64 |
| Understory shrub | *Psychotria spp.* | Understory | 760 | 1,442 / 388 / 280 |
| Liana | *Entada rheedii* | Vine | 130 | 570 / 238 / 144 |

Totals: **1,666 planted instances**, 31,904 triangles across the twelve LOD0
source meshes, 9,168 across LOD1 and 5,600 across LOD2. The instance total is
2.76 million LOD0 triangles if every plant is drawn at LOD0; that is an authored
budget, not a measured frame cost.

- Every planted instance has an `LODGroup` with three descending levels.
- All 516 tree instances have trunk colliders. Ferns, shrubs and lianas are
  intentionally collider-free.
- The `LAST SIGNAL/Foliage` shader supports vertex wind, a global wind
  multiplier, wetness darkening/gloss, dread tint and player push.
- The legacy Phase 4 trees, shrubs and ferns (2,774 objects) were removed from
  the Phase 5 scene. The Phase 4 grass ground cover was retained.
- Bark reuses the Phase 4 jungle and palm textures; no Phase 5 bark texture was
  authored. This is recorded in the texture register.

Honest limit: the canopies are leaf-card procedural forms. They read as a dense
tropical forest at gameplay distance, but they are not photoreal scans or
speed-tree parity.

## 4. Wildlife

Eight species were authored with a single armature, three skinned LODs, actions
and a species profile.

| Species | Scientific name | Planted | LOD0/1/2 triangles | Bones | Actions | Activity |
|---|---|---:|---|---:|---:|---|
| Toque macaque | *Macaca sinica* | 28 | 1,084 / 880 / 784 | 25 | 8 | Diurnal |
| Wild boar | *Sus scrofa* | 16 | 958 / 706 / 622 | 19 | 7 | Crepuscular |
| Axis deer | *Axis axis* | 21 | 720 / 540 / 456 | 19 | 7 | Crepuscular |
| Water monitor | *Varanus salvator* | 6 | 534 / 458 / 426 | 21 | 9 | Diurnal |
| Sri Lanka junglefowl | *Gallus lafayettii* | 26 | 436 / 420 / 412 | 12 | 9 | Diurnal |
| Sri Lanka grey hornbill | *Ocyceros gingalensis* | 10 | 376 / 360 / 352 | 12 | 9 | Diurnal |
| Land crab | *Cardisoma carnifex* | 17 | 418 / 400 / 394 | 22 | 4 | Nocturnal |
| Sri Lanka birdwing | *Troides darsius* | 20 | 40 / 20 / 12 | 6 | 2 | Diurnal |

- `WildlifeAgent` implements Idle, Wander, Graze, Look, Call, Flee, Defend,
  Sleep, Fly and Rest, with terrain sampling, home territory, sight/hearing
  detection and group alarm.
- `SpeciesProfile.IsActiveAt` drives diurnal, crepuscular and nocturnal sleep
  windows. The PlayMode suite verifies a nocturnal crab sleeps at noon and wakes
  at night.
- `WildlifeManager` registers the population, alerts nearby same-species agents
  and updates at distance-banded intervals (0 / 0.08 / 0.18 / 0.35 / 0.6 s).
- Every ground species has a body collider; the butterfly is intentionally
  collider-free. Every prefab has a 3D one-shot `AudioSource` with call and flee
  clips.
- Eighteen original WAV clips were synthesised for Phase 5; they are not field
  recordings.

Honest limit: the animals are low-poly stylised interpretations with authored
actions. There is no predation, breeding, migration or population ecology.

## 5. Rowan

`CHR_Rowan_Phase5` is the existing player identity, authored as an original
procedural character. No new backstory, relationship or dialogue was invented.

| Property | Value |
|---|---|
| Height | 1.720 m |
| Rig | Generic, 53 bones |
| Finger bones | 30 (five fingers × three joints × two hands) |
| Actions | Idle, Walk, Run, CrouchIdle, CrouchWalk, Jump, Interact, Reach, LookAround |
| LOD0/1/2 triangles | 4,812 / 3,372 / 2,758 |
| Grip anchor error | 0.0000 m right and left |

Rowan replaces the primitive Phase 4 avatar under `PLAYER_Island`. The
`CharacterController` is resized to 1.72 m, the third-person camera retargets to
the player, and the Phase 4 controller and interaction bridge are retained.
The PlayMode suite drives the real animator through Walk, Interact and Run.

Honest limit: Rowan is a readable stylised interpretation, not a photoreal or
scanned likeness. The face, hands and clothing are authored low-poly forms.

## 6. Atmosphere, weather and horror

`IslandTimeOfDay` drives the sun, moon, sky, ambient trilight, fog and exposure.
The clock starts at **09:24**, completes a day in 24 real minutes by default and
is paused in tests.

| Phase | Hours | Result |
|---|---|---|
| Dawn | 05:30–08:30 | Warm low sun, lifting fog |
| Day | 08:30–16:30 | Bright key, high ambient |
| Dusk | 16:30–19:30 | Orange sun, warmer haze |
| Night | 19:30–05:30 | Blue moon key, ambient floor 0.55, finite fog |

A real bug was found and fixed during evidence review: the moon directional
light was pitched **upward** (`-24°`), so it lit nothing and night rendered
nearly black. It now pitches down at `38°` with intensity 0.55 at full night.
The night evidence renders show the camp, bridge, coast, trees and a deer.

Five local zones use canon landmark names: **The Hollows**, **Meridian Annex**,
**Lumen Station**, **Cormorant Tower** and **The Throat**. Each has a
`HorrorAtmosphereZone`, a local URP `Volume` with a trigger `SphereCollider`,
vignette, colour adjustments, film grain and chromatic aberration, and a global
dread contribution. A second real bug was found here: URP skips non-global
Volumes without a collider, so the zones initially changed only fog. The
colliders now make the local grade apply, and validation checks for them.

`IslandWeather` provides base wind, gusting, wetness, storm state and rain
particles. Storms push `_LS_WindMultiplier`, `_LS_Wetness` and `_LS_Storm` to the
foliage shader. `AmbienceDirector` mixes day/night jungle beds, coast wind,
stream, frogs, insects and a low dread layer.

Honest limit: there are no scripted jump scares, stalker AI, hallucinations,
sanity/fear meter or narrative horror events. Horror is environmental contrast,
not a set-piece system.

## 7. Scene integration

| Check | Result |
|---|---|
| Vegetation instances | 1,666 |
| Plant species | 12 |
| Wildlife agents | 144 |
| Wildlife species | 8 |
| Horror zones | 5 |
| Clock / weather / ambience | Present and wired |
| Rowan rigs under the player | 1 |
| Missing scripts | 0 |
| Missing materials | 0 |
| Missing meshes | 0 |
| Non-URP / non-LAST SIGNAL materials | 0 |
| Plants without LODGroup | 0 |
| Tree instances without collider | 0 |

The Phase 4 terrain, ocean, stream, bridge, camp, relay mast, crates, HUD,
global post volume, third-person controller and interaction bridge are retained.
The Phase 5 scene is in build settings after `Island_Phase4`. The Phase 5 player
build includes `MainMenu`, `Island_Phase5` and `AssetVerification`.

## 8. Verification

| Check | Result | Evidence |
|---|---|---|
| Phase 5 validation | **148 / 148** | `PHASE_5_VALIDATION_REPORT.txt` |
| Phase 5 EditMode | **56 / 56** (52 Phase 4 + 4 Phase 5) | `PHASE_5_FINAL_EDITMODE_TEST_RESULTS.xml` |
| Phase 5 PlayMode | **25 / 25** (18 Phase 4 + 7 Phase 5) | `PHASE_5_FINAL_PLAYMODE_TEST_RESULTS.xml` |
| Phase 2 regression | **44 / 44** | `PHASE_5_PHASE2_REGRESSION.txt` |
| Phase 3 regression | **91 / 91** | `PHASE_5_PHASE3_REGRESSION.txt` |
| Phase 4 regression | **224 / 224** | `PHASE_5_PHASE4_REGRESSION.txt` |
| macOS development build | **Succeeded**, 701 MB, 85.9 s, 0 errors, 21 warnings | `PHASE_5_BUILD_REPORT.json` |
| macOS player smoke test | **25 / 25 PASS, exit 0**; 32.3 FPS at 1920×1080 | `PHASE_5_MACOS_SMOKE_TEST.txt` |
| Editor scene open | captured | `scene/unity_editor_phase5_open.png` |

The Phase 5 tests are not only asset inspections. They drive the real scene:

- clock through 0, 3, 6, 9, 12, 15, 18 and 21 hours, checking the ambient floor,
  key light and fog at every step;
- horror zone entry, local volume weight, global dread and exit fade;
- deer flee movement and nocturnal crab sleep/wake;
- Rowan's Walk, Interact and Run states;
- weather globals reaching the foliage shader;
- wildlife manager distance bands;
- menu → Phase 5 scene load and save/continue restore;
- player smoke test from the built macOS application.

## 9. Evidence

All evidence is indexed in
`Documentation/04_Audit/PHASE_5_EVIDENCE_INDEX.md`:

- 15 scene composition renders, an editor-open capture and a contact sheet;
- 12 vegetation previews;
- 8 wildlife previews;
- 3 Rowan previews;
- 2 built-player captures (menu and gameplay);
- validation report, test XMLs, regression logs, build report and smoke log.

The scene renders are editor composition captures. Wildlife and Rowan shots use
a temporary fill light, and wildlife shots temporarily hide nearby ground cover
so the subject is visible. Those changes are not saved into the scene. The
animals remain at their authored positions. The renders are not gameplay or
performance captures.

## 10. Honest limitations and blockers

1. **Photoreal parity is not achieved.** The art is an original stylised
   procedural interpretation. It is not scanned, photogrammetric or AAA
   character/creature parity.
2. **Windows and RTX 5050 are unverified.** No Windows build was executed on
   Windows in Phase 5. The Phase 4 Windows development build remains unexecuted.
3. **True-4K performance is unprofiled.** Output-resolution support exists, but
   no 4K frame-time measurement was made. The 4K request in Phase 4 was clamped
   to 3840×1289, and Phase 5 makes no 4K performance claim.
4. **macOS is x86_64 only.** This editor install lacks the ARM64 player payload.
5. **Scripted horror is absent.** No jump scares, stalker, hallucinations,
   sanity meter or narrative horror sequence.
6. **Full-island geography is absent.** Phase 4/5 model the southern slice. The
   canon regions are local encounters and must be re-sited when the full island
   is built.
7. **The paid Fab Military Radio is not acquired.** `PAID_NOT_ACQUIRED`; owner
   approval is required before purchase or licence acceptance.
8. **Production Bible §A.6.2 correction is pending.** It was not edited.
9. **Final C01 is Phase 7 work.** Its Phase 5 dependencies are only partially
   ready.
10. **Audio is synthesised.** The 18 clips are original sound design, not field
    recordings.
11. **The macOS development player measured 32.3 FPS at 1920×1080.** The
    measurement is 162 frames on an AMD Radeon Pro 5500M with 8 GB VRAM in a
    development build. It is below a 60 FPS target. LODs, joined vegetation
    meshes, GPU instancing and distance-banded wildlife updates are in place,
    but this result shows that further optimisation is required before any
    performance claim. It is not a Windows, RTX 5050 or true-4K result.

### Resolution and profiling separation

Phase 5 keeps three separate things separate:

- **Texture resolution:** leaf atlases are 1024 × 1024; creature and character
  maps are authored at their registered sizes; bark reuses the Phase 4 2K
  jungle and palm textures.
- **Output resolution:** the render pipeline supports a 3840 × 2160 output
  target. That is a capability, not a measured frame rate.
- **Profiling:** the only Phase 5 performance measurement is the macOS
  development-player run at 1920 × 1080. No true-4K profile and no Windows/RTX
  5050 profile exist.

Ultra remains the reference quality profile inherited from Phase 4. Phase 5 did
not lower the art budget because the development machine is a Mac; it also did
not turn the Mac result into a target-hardware claim.

## 11. Phase 6

Phase 6 has not been started. No Phase 6 scene, system or asset was created.
The next phase should not begin until the owner accepts the stylised art
direction or commissions a photoreal asset pass, and until Windows/RTX/true-4K
verification is scheduled on the target hardware.

## 12. Key files

- `UnityProject/Assets/Scenes/Island_Phase5.unity`
- `UnityProject/Assets/Editor/Phase5IslandBuilder.cs`
- `UnityProject/Assets/Editor/Phase5AssetPipeline.cs`
- `UnityProject/Assets/Editor/Phase5Validation.cs`
- `UnityProject/Assets/Editor/Phase5Evidence.cs`
- `UnityProject/Assets/Editor/Phase5Build.cs`
- `UnityProject/Assets/_Project/Scripts/Phase5/`
- `UnityProject/Assets/_Project/Tests/EditMode/Phase5AssetTests.cs`
- `UnityProject/Assets/_Project/Tests/PlayMode/Phase5IslandPlayModeTests.cs`
- `Documentation/05_Production/PHASE_5_ASSET_CONTRACT.md`
- `Documentation/05_Production/PHASE_5_REQUIREMENTS_REGISTER.md`
- `Documentation/05_Production/PHASE_5_HORROR_ATMOSPHERE_DESIGN.md`
- `Documentation/05_Production/PHASE_5_FUTURE_SYSTEMS_REGISTER.md`
- `Documentation/04_Audit/PHASE_5_VALIDATION_REPORT.txt`
- `Documentation/04_Audit/PHASE_5_EVIDENCE_INDEX.md`
