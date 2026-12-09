# LAST SIGNAL — Phase 5 Evidence Index

Canonical audit copy. A pointer to this index is kept beside the evidence at
`Documentation/04_Audit/Evidence/Phase5/EVIDENCE_INDEX.md`.

Status: Phase 5 audit evidence, captured 2026-12-02 on macOS.
Scene: `UnityProject/Assets/Scenes/Island_Phase5.unity`.
Frozen baseline: `UnityProject/Assets/Scenes/Island_Phase4.unity`,
SHA-256 `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b`.

## 1. Scene composition renders

These first fifteen rows are single-frame editor renders from
`Phase5Evidence.CaptureSceneViews`. They prove composition and asset integration.
They are **not** gameplay captures, frame-time measurements or a platform
performance claim. The editor-open and built-player rows are separate capture
types, noted in the table.

| File | What it shows | Capture note |
|---|---|---|
| `scene/01_spawn_coast.png` | Spawn beach, camp, trail and coastal vegetation | Authored 09:24 start |
| `scene/02_forest_understory.png` | Understory shrubs, ferns, trunks and canopy | Authored 09:24 start |
| `scene/03_emergent_canopy.png` | Emergent Hora/Kapok canopy and lianas | Authored 09:24 start |
| `scene/04_horror_throat.png` | Stream crossing and bridge at The Throat | Daylight baseline, no forced dread |
| `scene/05_island_overview.png` | Whole southern island slice from offshore | Authored 09:24 start |
| `scene/06_wildlife_deer.png` | Axis deer at its authored scene position | Ground cover within 3.5–8 m hidden; soft fill light |
| `scene/07_wildlife_boar.png` | Wild boar at its authored scene position | Ground cover within 3.5–8 m hidden; soft fill light |
| `scene/08_wildlife_macaque.png` | Toque macaque at its authored scene position | Ground cover within 3.5–8 m hidden; soft fill light |
| `scene/09_wildlife_hornbill.png` | Grey hornbill at its authored scene position | Ground cover within 3.5–8 m hidden; soft fill light |
| `scene/10_wildlife_crab.png` | Land crab at its authored scene position | Ground cover within 3.5–8 m hidden; soft fill light |
| `scene/11_night_forest.png` | Moonlit forest floor and canopy silhouettes | Clock forced to 21:00 |
| `scene/12_night_coast.png` | Moonlit camp, bridge, coast and a deer | Clock forced to 21:00 |
| `scene/13_rowan_front.png` | Rowan integrated under `PLAYER_Island` | Soft evidence fill; spawn faces the sea |
| `scene/14_rowan_right_hand.png` | Rowan's right hand and grip anchor at the carry crate | Soft evidence fill |
| `scene/15_horror_hollows_dread.png` | The Hollows with its authored 0.72 dread grade | Zone evaluated from the capture camera |
| `scene/unity_editor_phase5_open.png` | Unity Editor with `Island_Phase5` open | GUI editor capture |
| `scene/contact_sheet.png` | Contact sheet of all scene renders | Generated from the files above |
| `phase5_build_menu.png` | Real built-player main menu | macOS development player, 1920×1080 |
| `phase5_build_gameplay.png` | Real built-player gameplay on the bridge | macOS development player, 1920×1080 |

The wildlife and Rowan captures use a temporary editor-only fill light, and the
wildlife captures temporarily disable nearby ground-cover renderers. Neither
change is saved into the scene. The animals remain at their authored positions;
they are not moved or posed for the shot. The night captures are the authored
clock at 21:00, not a separate night scene.

## 2. Asset previews

### Character

- `character/CHR_Rowan_Phase5_full.png` — full body, 1.72 m.
- `character/CHR_Rowan_Phase5_face.png` — face and hair.
- `character/CHR_Rowan_Phase5_hand.png` — five-finger hand and grip.

These are Blender renders of the authored source. Rowan is an original stylised
procedural interpretation, not a scan or a photoreal likeness.

### Wildlife

`wildlife/ANI_*.png` for all eight species:

- Axis deer (`Axis axis`)
- Wild boar (`Sus scrofa`)
- Toque macaque (`Macaca sinica`)
- Water monitor (`Varanus salvator`)
- Sri Lanka junglefowl (`Gallus lafayettii`)
- Sri Lanka grey hornbill (`Ocyceros gingalensis`)
- Land crab (`Cardisoma carnifex`)
- Sri Lanka birdwing butterfly (`Troides darsius`)

These are Blender renders of the authored low-poly interpretations, not
photographs or scans.

### Vegetation

`vegetation/VEG_*.png` for all twelve species:

- Hora (`Dipterocarpus zeylanicus`)
- Na (`Mesua ferrea`)
- Jakfruit (`Artocarpus heterophyllus`)
- Coconut (`Cocos nucifera`)
- Fishtail palm (`Caryota urens`)
- Kapok (`Ceiba pentandra`)
- Mangrove (`Rhizophora apiculata`)
- Tree fern (`Cyathea gigantea`)
- Understory shrub (`Psychotria spp.`)
- King fern (`Angiopteris evecta`)
- Sea hibiscus (`Hibiscus tiliaceus`)
- Liana (`Entada rheedii`)

These are Blender renders of the authored procedural interpretations. Leaf
atlases are 1024 × 1024; no bark texture was authored in Phase 5, so the shared
Phase 4 jungle and palm bark textures are reused and recorded as such.

## 3. Machine evidence

| Evidence | Path | Result |
|---|---|---|
| Phase 5 validation | `Documentation/04_Audit/PHASE_5_VALIDATION_REPORT.txt` | 148 / 148 |
| Phase 5 EditMode tests | `Documentation/04_Audit/PHASE_5_FINAL_EDITMODE_TEST_RESULTS.xml` | 56 / 56 passed |
| Phase 5 PlayMode tests | `Documentation/04_Audit/PHASE_5_FINAL_PLAYMODE_TEST_RESULTS.xml` | 25 / 25 passed |
| Phase 2 regression | `Documentation/04_Audit/PHASE_5_PHASE2_REGRESSION.txt` | 44 / 44 passed |
| Phase 3 regression | `Documentation/04_Audit/PHASE_5_PHASE3_REGRESSION.txt` | 91 / 91 passed |
| Phase 4 regression | `Documentation/04_Audit/PHASE_5_PHASE4_REGRESSION.txt` | 224 / 224 passed |
| macOS development build | `Documentation/04_Audit/PHASE_5_BUILD_REPORT.json` | Succeeded; 701 MB; 0 errors; 21 warnings |
| macOS player smoke test | `Documentation/04_Audit/PHASE_5_MACOS_SMOKE_TEST.txt` | 25 / 25 passed; exit 0; 32.3 FPS at 1920×1080 (below 60 FPS target) |
| Editor scene open | `Documentation/04_Audit/Evidence/Phase5/scene/unity_editor_phase5_open.png` | GUI editor capture |

## 4. Explicit non-evidence

- No Windows build was executed in Phase 5. The Phase 4 Windows build remains
  the only Windows artifact, and it was not run on Windows.
- No RTX 5050 measurement exists. The only performance number in Phase 5 is the
  macOS development-player measurement in the smoke-test log.
- No true-4K performance profile exists. Output-resolution support is a
  capability, not a measured 4K frame rate.
- The 1600×900, 1400×1000 and 1200×1600 renders are evidence resolution, not
  performance settings.
- The art is not photoreal AAA parity. It is an original stylised procedural
  interpretation, and the completion report says so.
