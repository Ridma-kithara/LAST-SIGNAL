# Phase 4 Evidence Index

All images below are real renders or captures produced by the project. None are
concept art, marketplace previews or fabricated profiling screenshots.

## Island — final quality pass

The twelve current shots were rendered by
`Phase4IslandBuilder.CaptureScreenshots` from `Assets/Scenes/Island_Phase4.unity`
at 1600×900, except `12_island_composition_4k.png`, which is 3840×2160. A
warm-up frame is rendered and discarded first. SHA-256 hashes and dimensions are
recorded in `Documentation/04_Audit/PHASE_4_FINAL_EVIDENCE_MANIFEST.json`.

| File | Shows |
|---|---|
| `01_beach_spawn.png` | Spawn beach, trailhead, marker/planks, meadow and the bridge in the middle distance |
| `02_camp_hut.png` | Camp hut, carryable crates, cable, barrel and the creek/bridge at the west edge |
| `03_bridge_crossing.png` | Timber bridge over the stream, visible water surface, banks and dense forest |
| `04_relay_plateau.png` | Relay mast, dish, cabinet, cables and the plateau at golden hour |
| `05_island_overview.png` | Whole island silhouette, beach ring, forest canopy and distant ridges |
| `06_forest_edge.png` | Forest edge from the shoreline: palms, understory, beach and surf |
| `07_radio_closeup.png` | Original in-house field receiver on the relay cabinet; 4K hero textures |
| `08_shore_water.png` | Water shader at the shoreline: depth colour, normals, thin surf, horizon |
| `09_vegetation_closeup.png` | Trunk, boulder, ground cover and watchtower at the camp/forest boundary |
| `10_shoreline_water.png` | Long shoreline, shallow-to-deep water transition and reduced foam band |
| `11_long_distance_ridges.png` | Hazy background ridge rings and the open sea |
| `12_island_composition_4k.png` | Full-island 3840×2160 composition; output-resolution evidence only, not a performance profile |

Historical diagnostics retained for the terrain-sheen investigation:
`00_before_sheen_fix.png`, `00_sheen_isolated.png`.

## Menu and branding

| File | Source | Shows |
|---|---|---|
| `menu_boot.png` | PlayMode test `MenuPlayModeTests.Boot_MenuOffersEveryOptionAndCapturesEvidence` | Boot-to-menu with logo, background, six options |
| `menu_settings.png` | Same test, Settings modal open | Persisted settings controls |
| `menu_intro.png` | PlayMode test `NewGame_WithoutSave_IsEnabledAndStartsIntro` | Canon-safe prologue card after New Game |

Logo and icon artwork lives under `Logos/` and is indexed in
`Logos/branding_manifest.json`. The three identities are separated into
`Logos/Studio_RK_Vantage/`, `Logos/Team_Nexus_Forge/` and
`Logos/Game_LastSignal/`; each folder has its own `identity_manifest.json`.
The LAST SIGNAL vector masters are in `Logos/Game_LastSignal/Source/`; its
dark/light transparent logo and mark, 4K/1080p plates and 1024 px mark plates
are in `Exports/`; and its 3.2 s 1080p reveal MP4, poster, GIF and frame
sequence are in `Animations/`.

Typography is the project-owned `Logos/Fonts/LastSignalDisplay-Bold.ttf`
(SHA-256 `50c660120f106851e566538e41bc56acecaf904901b3d504db1ee3a1e1a3b073`),
with its licence record in `Logos/Fonts/LAST_SIGNAL_Display_LICENSE.txt`.

## Built player verification

| File | Source | Shows |
|---|---|---|
| `build_menu.png` | macOS development player, `-smokeTest`, 1920×1080 | Real build booting to the menu |
| `build_gameplay.png` | Same run, island loaded | Real build in gameplay at spawn |
| `build_boot_menu.png` | Earlier built-player capture | Menu boot regression evidence |
| `unity_hub_launch.png` | Native launch of Unity Hub 4.0.2 | Hub process and window open |
| `unity_editor_open.png` | Earlier native launch of Unity 6000.6.7f1 | Editor open with the LAST SIGNAL project and assets |
| `unity_editor_island_open.png` | Final GUI launch with `Phase4IslandBuilder.OpenIslandScene` | Editor with `Island_Phase4` open in the Hierarchy and the island visible in the Scene view; left open |

## Cinematic (Phase 4 follow-up, not C01)

| File | Source | Shows |
|---|---|---|
| `Documentation/03_Production/Cinematic/PHASE4_FOLLOWUP_STORYBOARD.md` | Hand-authored, canon-referenced | C01 structure and teaser shot board |
| `Documentation/03_Production/Cinematic/Exports/LAST_SIGNAL_Prologue_Teaser_1080p.mp4` | Blender VSE, 28 s, 1920×1080, H.264/AAC | Rendered prologue teaser |
| `Documentation/03_Production/Cinematic/Exports/LAST_SIGNAL_Prologue_Teaser_Poster.png` | Blender VSE frame 336 | Teaser poster frame |
| `Documentation/03_Production/Cinematic/Audio/PROLOGUE_AMBIENCE.wav` | `generate_prologue_audio.py` | Original synthesised ambience |

## Blender asset renders

`Documentation/04_Audit/Evidence/Blender/` contains real Blender renders of the
custom library, one per representative asset: `VEG_Palm_A/B`,
`VEG_Banyan_A`, `VEG_Mangrove_A`, `VEG_FernTree_A`, `ROCK_Basalt_B`,
`CLIFF_Basalt_A`, `PROP_Driftwood_Log_A`, `STR_Timber_Stilt_A`,
`STR_Timber_WaterTower_A`, `STR_Meridian_Wall_A`, `COM_Relay_Mast_A`,
`COM_Antenna_Dish_A`, `COM_Cable_Spool_A`. These are renders of the editable
`.blend` sources, not concept art.

## Reports and machine-readable records

| File | Contents |
|---|---|
| `PHASE_4_FINAL_QUALITY_UPGRADE_REPORT.md` | This pass: changes, evidence, per-area verdicts, blockers |
| `PHASE_4_VALIDATION_REPORT.txt` | Final Phase 4 automated checks: 224 passed, 0 failed |
| `PHASE_4_FINAL_EVIDENCE_MANIFEST.json` | Dimensions and SHA-256 of the twelve current island shots |
| `PHASE_4_FINAL_EDITMODE_TEST_RESULTS.xml` | Final EditMode results (52/52) |
| `PHASE_4_FINAL_PLAYMODE_TEST_RESULTS.xml` | Final PlayMode results (18/18), including bridge crossing |
| `PHASE_4_FINAL_BUILD_REPORT_macos.json` | Final macOS x86_64 development build result |
| `PHASE_4_FINAL_BUILD_REPORT_windows.json` | Final Windows x86_64 development build result (not executed on Windows) |
| `PHASE_4_FINAL_BRANDING_HASH_VERIFICATION.json` | 186-entry branding hash verification |
| `PHASE_4_FINAL_EXTERNAL_ASSET_VERIFICATION.json` | 30 CC0 texture hashes and 12 external model files verified |
| `PRODUCTION_BIBLE_A.6.2_CORRECTION_PROPOSAL.md` | Pending owner-approved correction proposal |
| `PHASE_4_COMPLETION_REPORT.md` | Phase 4 completion, gates A–K, blockers (historical, untouched) |
| `PHASE_4_FOLLOWUP_COMPLETION_REPORT.md` | Follow-up: identities, radio, visual pass, builds, profiling, cinematic, remaining gates |
| `PHASE_4_FOLLOWUP_EDITMODE_TEST_RESULTS.xml` | Follow-up EditMode results (52/52) |
| `PHASE_4_FOLLOWUP_PLAYMODE_TEST_RESULTS.xml` | Follow-up PlayMode results (18/18) |
| `PHASE_4_FOLLOWUP_BUILD_REPORT_macos.json` | Follow-up macOS development build result |
| `PHASE_4_FOLLOWUP_BUILD_REPORT_windows.json` | Follow-up Windows development build result |
| `PHASE_4_EDITMODE_TEST_RESULTS.xml` | Phase 4 EditMode results (45/45) |
| `PHASE_4_PLAYMODE_TEST_RESULTS.xml` | Phase 4 PlayMode results (17/17) |
| `PHASE_3_VALIDATION_REPORT.txt` | Phase 3 regression evidence |
| `PHASE_3_EDITMODE_TEST_RESULTS.xml` | Phase 3 EditMode results |
| `PHASE_3_PLAYMODE_TEST_RESULTS.xml` | Phase 3 PlayMode results |
