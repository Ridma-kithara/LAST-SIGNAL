# LAST SIGNAL — Phase 4 Follow-up Completion Report

Generated: 1 December 2026
Engine: Unity 6000.6.7f1 (b22767f04f04)
Authoring: Blender 4.5.17 LTS, Python 3, Chrome headless
Hardware: Intel Core i9-9980HK, 64 GB RAM, AMD Radeon Pro 5500M 8 GB, Intel UHD 630, macOS
Prior report: `Documentation/04_Audit/PHASE_4_COMPLETION_REPORT.md` (left untouched)

---

## 1. Verdict

**PHASE 4 FOLLOW-UP: PARTIALLY COMPLETE — all deliverable code, assets, builds and
tests were produced and verified; the owner, canon and hardware gates listed in
§10 remain open.**

| Mandatory task | Result | Evidence |
|---|---|---|
| Three distinct original identities with animation | **Delivered** | `Logos/Studio_RK_Vantage/`, `Logos/Team_Nexus_Forge/`, `Logos/Game_LastSignal/` |
| Original Blender military/field radio in Unity | **Delivered** as an original asset | 9,224 tris, LOD0/1/2, 4K + 1K PBR, FBX, prefab, provenance |
| Official Fab Military Radio | **Still `PAID_NOT_ACQUIRED`** | Not replaced, not imitated, not claimed |
| Raise visual quality toward AAA | **Partial** — pipeline and lighting improved; art remains stylised | Shots 01–08, honest assessment in §5 |
| Extended cinematic pipeline with real footage | **Teaser delivered**, final C01 not | 28 s 1080p MP4 + storyboard + audio |
| macOS development build | **Delivered and run** | Build + `-smokeTest` exit 0 |
| Windows development build | **Delivered**, not run on Windows | Build report, PE icon resources |
| Unity Hub / Editor open verification | **Editor open verified**; Hub open verified; Hub cannot add project by CLI in 4.0.2 | `unity_hub_launch.png`, `unity_editor_open.png`, `EditorInstance.json` |
| Phase 2 / 3 / 4 regression suites | **All pass** | 44 / 91 / 201 checks |
| EditMode / PlayMode | **All pass** | 52 / 52 and 18 / 18 |
| Follow-up report | This file | — |

---

## 2. Identity system (RK VANTAGE GAMES, NEXUS FORGE, LAST SIGNAL)

Three separate, original identities now live in three folders. They share no
geometry, palette or animation scene.

| Identity | Role | Folder | Dark palette | Light palette |
|---|---|---|---|---|
| **RK VANTAGE GAMES** | Studio | `Logos/Studio_RK_Vantage/` | gold `#C8A24A`, ivory `#F2EDE2` | gold `#A67C1E`, navy `#0B1A24` |
| **NEXUS FORGE** | Competition team | `Logos/Team_Nexus_Forge/` | orange `#FF6B2C`, cyan `#59C7D8` | orange `#D9501B`, cyan `#137D92` |
| **LAST SIGNAL** | The game | `Logos/Game_LastSignal/` | cyan `#F0FEFF`, peach `#FFD9C7` | teal `#0E7C93`, ember `#D9501B` |

### Per-identity deliverables

The two new studio/team identities each have:

- 4 editable SVG sources: logo and mark, dark and light
  (`Source/`), with wordmarks converted to outlines.
- 10 raster exports (`Exports/`): transparent logo and mark PNGs for both
  variants, 4K and 1080p presentation plates, 1024 px mark plates.
- 3D animated reveal: editable `.blend`, 1920×1080 120-frame MP4, poster PNG,
  GIF preview (`Animations/`).
- A 4K cinematic still.
- `identity_manifest.json` with exported file list, palettes and SHA-256 hashes.

The LAST SIGNAL identity now also ships the same vector/raster/animation set
that was previously missing:

- 4 editable SVG sources (`LAST_SIGNAL_Logo_dark.svg`,
  `_Logo_light.svg`, `_Mark_dark.svg`, `_Mark_light.svg`) in `Source/`, with
  the wordmark converted to outlines and the signal glyph authored as paths.
- 10 new raster exports in `Exports/`: dark/light transparent logo and mark
  PNGs, 4K and 1080p presentation plates, and 1024 px mark plates. These sit
  beside the existing Blender-rendered logo, glyph, icon and presentation art.
- A 3.2 s 1920×1080 H.264 reveal video
  (`Animations/LAST_SIGNAL_LogoReveal.mp4`), a poster frame, the editable
  reveal `.blend`, the 96-frame sequence and the existing GIF.
- `identity_manifest.json` with file list, palettes, icon list and SHA-256
  hashes.

Examples:

- `Logos/Studio_RK_Vantage/Animations/RK_VANTAGE_LogoReveal.mp4`
- `Logos/Studio_RK_Vantage/Exports/STUDIO_RK_VANTAGE_Logo_dark_Transparent.png`
- `Logos/Team_Nexus_Forge/Animations/NEXUS_FORGE_LogoReveal.mp4`
- `Logos/Team_Nexus_Forge/Exports/TEAM_NEXUS_FORGE_Mark_light_1024.png`
- `Logos/Game_LastSignal/Source/LAST_SIGNAL_Logo_dark.svg`
- `Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal.mp4`

`Logos/branding_manifest.json` indexes all three identities with **184 SHA-256
hashes** and records that the owner-supplied registered marks are still absent.
`Logos/README.md` documents provenance, rerun order and the font-licensing gate.

Provenance: every mark is drawn by project scripts
(`generate_identities.py`, `export_identities.py`,
`render_identity_animation.py` for the studio/team identities;
`generate_branding.py`, `generate_game_identity.py`, `compose_branding.py`,
`render_logo_reveal.py` and `render_logo_video.py` for LAST SIGNAL). No stock,
downloaded or AI-generated logo is used. The identities are project originals,
**not** the registered trademarks of RK VANTAGE GAMES or NEXUS FORGE, and are
labelled as such in the README.

---

## 3. Original field radio

| Field | Value |
|---|---|
| Asset name | `PROP_Radio_FieldReceiver_A` |
| Category | Communication |
| Editable source | `Assets_Custom/Blender/Communication/PROP_Radio_FieldReceiver_A.blend` (1.5 MB) |
| Source generator | `UnityProject/Tools/Blender/generate_radio.py` |
| Texture generator | `UnityProject/Tools/Blender/generate_radio_textures.py` |
| Unity model | `Assets_Custom/Exports/Communication/PROP_Radio_FieldReceiver_A.fbx` |
| LOD models | `..._LOD1.fbx` (3,505 tris), `..._LOD2.fbx` (1,291 tris) |
| Triangles | **9,224** LOD0 |
| Dimensions | 0.387 × 0.378 × 1.092 m |
| Materials | `MAT_Radio_Paint_4K`, `MAT_Radio_Metal_4K`, `MAT_Radio_Rubber_4K`, `MAT_Radio_Label_4K`, `MAT_Radio_Screen`, `MAT_Radio_DisplayInk`, `MAT_Radio_DarkPlastic` |
| Textures | 4K (4096) hero base/normal for paint, metal, rubber and label; generated 1K (1024) LOD variants |
| Unity prefab | `Assets/_Project/Prefabs/Phase4/PROP_Radio_FieldReceiver_A.prefab` |
| Collider | Efficient box collider on the wrapper, not the render mesh |
| LODs | LOD0 60 %, LOD1 22 %, LOD2 5 % screen height |
| Scene instance | `PROP_Radio_Relay`, on the equipment cabinet at the relay compound, position (23.6, 10.71, −14.6), yaw 142° |
| Interaction | `FieldRadio` toggles receiver standby power and display emission only |
| Provenance | `isOfficialGamoraAsset = false`; notes record `PAID_NOT_ACQUIRED` for the official Fab asset |

Detail on the model: housing with chamfered corners, corner bumpers, carry
handle, telescopic antenna and mount, three control knobs with pointer marks,
6-button keypad, two toggle switches, speaker grille, front display bezel,
Backlit display ink, screws, side vents and rubber feet. UV-unwrapped and PBR
textured at 4K for the hero, 1K for LODs.

The original asset is **not** the official Fab Military Radio and is never
presented as it. The official asset remains undelivered; see §10.

Key hashes:

```
4f2c4b6f…a577  PROP_Radio_FieldReceiver_A.blend
7eba7812…1d42  PROP_Radio_FieldReceiver_A.fbx
```

---

## 4. Gameplay, scene and visual changes

- **Ocean**: replaced the flat primitive with a 160×160 subdivided ocean mesh
  (`CreateOceanMesh`, 256 m) driven by the new `LAST SIGNAL/Water` shader.
  Vertex waves, dual scrolling normal maps, Fresnel horizon, sun specular,
  crest foam, fog integration and transparent sorting.
- **Sky**: `LAST SIGNAL/Sky Gradient` now renders a wind-driven FBM cloud deck
  with coverage, scale, opacity and speed controls.
- **Lighting**: sun intensity 1.62, soft cool fill light `SUN_Fill` at 0.34,
  ambient 0.92, fog density 0.0019.
- **Post-processing**: added Film Grain, White Balance, Chromatic Aberration and
  Shadows/Midtones/Highlights alongside the existing Bloom, Vignette, Colour
  Adjustments and Tonemapping.
- **Quality tiers**: `QualityTierController` detects GPU memory and applies
  Low/Medium/High bounds for shadow distance, cascades, LOD bias, MSAA, mip
  limit and frame-rate target. This machine selects **High** (8,176 MB).
- **Interaction marker build fix**: the ring used `Shader.Find`, which returned
  null in the player and threw `ArgumentNullException`. A
  `Resources/Shaders/InteractionMarker.shader` asset is now loaded explicitly,
  with null guards. The player log is clean after the fix.
- **Radio integration**: `BuildFieldRadio()` places the prefab, replaces the
  generic prompt with `FieldRadio`, enables shadows and registers three LODs.
- **Evidence**: new `07_radio_closeup.png` and `08_shore_water.png`.

### Honest visual assessment

The scene is coherent and readable but **not AAA**. It remains a stylised,
procedural low-poly island: visible terrain tiling, simple foliage silhouettes,
flat background mountains and a capsule-based avatar. The follow-up improves
water, sky, lighting, post-processing, material discipline and hardware scaling,
but it does not close the art-quality gap to Far Cry 5/6, New Dawn or Tomb
Raider. Closing it needs authored high-poly environment art, scanned/PBR
vegetation, a character model, terrain blending and a lighting artist — not more
procedural primitives. This is recorded as an open gate in §10.

---

## 5. Unity Hub and Editor verification

### RK UNIVERSAL OPERATOR

Not installed. `ls /Applications` and `pgrep` found no RK UNIVERSAL OPERATOR or
related process. **No Operator GUI action is claimed.**

### What was actually verified

1. **Unity Hub 4.0.2 launched natively** (`open -a "Unity Hub" --args --
   --projectPath …`). Process PID 69962. Window captured in
   `Documentation/04_Audit/Evidence/Phase4/unity_hub_launch.png`.
2. Hub 4.0.2 no longer accepts the old headless `projects add/open` commands;
   its own help redirects to the new standalone Unity CLI, which is not
   installed. The `--projectPath` argument did **not** add or open the project,
   and the Hub list still showed only `NEON VELOCITY`.
3. **Unity Editor 6000.6.7f1 was opened directly with the real project**:
   `/Applications/Unity/Hub/Editor/6000.6.7f1/Unity.app/Contents/MacOS/Unity
   -projectPath ".../LAST_SIGNAL/UnityProject"`.
   Verified by:
   - process PID 70603 (`pgrep`);
   - `editor_gui.log` reporting `Initialize engine version: 6000.6.7f1
     (b22767f04f04)` and the project path;
   - screenshot `unity_editor_open.png` showing the window title
     `Unity 6.0 (6000.6.7f1)`, the LAST SIGNAL project panel,
     `Assets/_Project/Resources/Branding`, the `LAST SIGNAL` menu and a scene
     view. (The scene shown is an untitled empty scene, not
     `Island_Phase4`; the GUI session was used only to prove the project
     opens, and it was closed without saving.)
4. The Editor was closed with SIGTERM after capture; no project files were
   modified by the GUI session.

### Exact manual Hub steps (owner action)

1. Open **Unity Hub**.
2. **Projects → Add → Add project from disk**.
3. Select `/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/UnityProject`.
4. Ensure editor version **6000.6.7f1** is selected, then **Open**.
5. If prompted, sign in to the Unity account that holds the licence.
6. In the Editor: **File → Open Scene → `Assets/Scenes/Island_Phase4.unity`**.

---

## 6. Build verification

Both standalone support modules are installed. Builds are **Development**
builds with the three shipped scenes in order: `MainMenu`, `Island_Phase4`,
`AssetVerification`.

| Target | Result | Size | Time | Output |
|---|---|---|---|---|
| macOS x86_64 | **Succeeded** | 439,707,062 B (421 MB) | 11.0 s | `Builds/macOS/LAST SIGNAL.app` |
| Windows x86_64 | **Succeeded** | 430,869,212 B (411 MB) | 20.6 s | `Builds/Windows/LAST SIGNAL/LAST SIGNAL.exe` |

Reports:

- `Documentation/04_Audit/PHASE_4_FOLLOWUP_BUILD_REPORT_macos.json`
- `Documentation/04_Audit/PHASE_4_FOLLOWUP_BUILD_REPORT_windows.json`

### Icon in the build output

**macOS** — verified from the bundle:

- `Contents/Info.plist`: `CFBundleIconFile = PlayerIcon.icns`,
  `CFBundleName = LAST SIGNAL`,
  `CFBundleIdentifier = com.RK-VANTAGE-GAMES.LAST-SIGNAL`.
- `Contents/Resources/PlayerIcon.icns` exists, 419 KB, 1024×1024.
- SHA-256 `02306656…3e7a`.

**Windows** — verified by walking the PE resource directory of
`LAST SIGNAL.exe`:

- resource types present: `RT_ICON (3)`, `RT_GROUP_ICON (14)`,
  `RT_VERSION (16)`, `RT_MANIFEST (24)`;
- **9 icon images** in **1 icon group** (group id 103).

The Windows build was produced on macOS. It was **not executed on Windows
hardware**, so Windows runtime behaviour is not claimed.

### Built-player smoke test

`PlayerSmokeTest` is compiled only for development builds or the Editor and is
activated with `-smokeTest`; it uses public runtime APIs and quits with a process
exit code. Final run at 1920×1080:

```
[SMOKE] start; product=LAST SIGNAL version=1.0 screen=1920x1080
PASS menu controller present
PASS boot scene is MainMenu
PASS NEW GAME button exists
PASS SETTINGS button exists
PASS screenshot build_menu
PASS third-person controller spawned in island scene
PASS island scene loaded
PASS screenshot build_gameplay
PASS save written
PASS save read back at the recorded position
PASS master volume persisted through PlayerPrefs
PASS menu reloaded
PASS CONTINUE enabled with a save present
PASS LoadSlot accepted the written save
PASS island reloaded from the save
PASS player restored near the saved position
[SMOKE] COMPLETE failures=0 exit=0
```

This verifies, in the shipped player: icon-bearing app launch, menu boot, New
Game, scene load, gameplay spawn, save write/read, settings persistence,
Continue availability, Load and position restore.

Screenshots: `Documentation/04_Audit/Evidence/Phase4/build_menu.png`,
`build_gameplay.png`.

### Performance measurements (real player, not a claim of 4K)

Measured in the development player, spawn view, 5-second sample after warm-up,
High tier, vSync off and the shipping 120 fps cap temporarily raised to 1000 for
measurement only. GPU: AMD Radeon Pro 5500M 8 GB.

| Requested resolution | Actual framebuffer | Frames | Avg FPS | Avg ms | p95 ms | Worst ms |
|---|---|---|---|---|---|---|
| 1280×720 | 1280×720 | 2,900 | 579.8 | 1.72 | 2.09 | 2.45 |
| 1920×1080 | 1920×1080 | 1,886 | 376.1 | 2.66 | 6.98 | 27.94 |
| 3840×2160 | **3840×1289** | 999 | 199.8 | 5.01 | 19.92 | 38.44 |

Limitations:

- The 4K request was **clamped by the display to 3840×1289**. This is not a true
  4K profile; **no stable-4K FPS is claimed**.
- The sample is the spawn view, not a worst-case vista with water and all
  vegetation on screen.
- Results are specific to this machine and this development build.

---

## 7. Cinematic

Storyboard: `Documentation/03_Production/Cinematic/PHASE4_FOLLOWUP_STORYBOARD.md`.

It restates only approved canon from Story Bible v1.5 (M1/C01): the crash in a
squall off the south-west coast, the 45-second first-person cockpit opening,
Rowan and Maren, the beach, the tower light, and the failed beacon/static
fragment. It marks shot sizes, lens choices and cut rhythm as proposals, because
the Bible does not specify them.

Delivered teaser:

- `Documentation/03_Production/Cinematic/Exports/LAST_SIGNAL_Prologue_Teaser_1080p.mp4`
  — **28 s, 1920×1080, 24 fps, H.264 + AAC 192 kb/s**, 19 MB,
  SHA-256 `9d63a0da…3851`.
- `..._Poster.png` — 1920×1080 poster frame.
- `.../Audio/PROLOGUE_AMBIENCE.wav` — original synthesised ocean/drone ambience
  (no library recording, no music, no voice).
- Assembled in Blender VSE from shipped island stills with title/lower-third
  cards, slow push/drift moves and 0.5–0.6 s crossfades.

The teaser deliberately depicts **no crash, no character, no tower light and no
voice**, because those assets and performances are neither built nor approved.
It is labelled a development teaser, not C01.

Not produced: the final 2:10 C01. It needs cockpit interior/water/canopy assets,
Rowan and Maren rigs and performances, approved casting for the voice fragment,
and a score.

---

## 8. Automated verification

| Suite | Command | Result |
|---|---|---|
| Phase 2 | `ProjectSetup.ValidateAll` | **44 PASS / 0 FAIL**, `RESULT: ALL CHECKS PASSED` |
| Phase 3 | `Phase3Hardening.ValidateAll` | **91 PASS / 0 FAIL**, `RESULT: ALL CHECKS PASSED` |
| Phase 4 | `Phase4Validation.ValidateAll` | **201 PASS / 0 FAIL**, `RESULT: PHASE 4 VALIDATION PASSED` |
| EditMode | Unity Test Runner | **52 / 52 passed** |
| PlayMode | Unity Test Runner | **18 / 18 passed** |

Phase 4 grew from 147 to **201** checks. New checks cover:

- three identity folders, SVG sources, transparent PNGs, 4K and 1080p plates,
  1024 mark plates, MP4, GIF, per-identity manifests and distinct hashes;
- the LAST SIGNAL vector master, its dark/light transparent PNGs and 4K plate,
  its 1080p reveal MP4 and its identity manifest;
- radio `.blend`, FBX LOD0/1/2, prefab, 3-level LOD group, collider, 4K hero
  material set, 4K/1K importer sizes, provenance text and `PAID_NOT_ACQUIRED`;
- radio scene instance, `FieldRadio` prompt and power toggle;
- custom water shader, `_NormalMap` binding, ocean surface;
- cool fill light, quality controller, film grain and white balance;
- storyboard, teaser MP4, poster and ambience audio.

New EditMode tests: prompt contract, power toggle, idempotent `SetPowered`, no
story/transmission API on `FieldRadio`, quality-tier clamping, monotonic cost and
tier names. New PlayMode test drives the relay receiver from close range and
confirms the power state flips and restores.

Reports:

- `Documentation/04_Audit/PHASE_4_VALIDATION_REPORT.txt`
- `Documentation/04_Audit/PHASE_4_FOLLOWUP_EDITMODE_TEST_RESULTS.xml`
- `Documentation/04_Audit/PHASE_4_FOLLOWUP_PLAYMODE_TEST_RESULTS.xml`
- `Documentation/04_Audit/UNITY_VALIDATION_REPORT.txt`
- `Documentation/04_Audit/PHASE_3_VALIDATION_REPORT.txt`

---

## 9. Files added or changed

**Code and shaders**

- `UnityProject/Assets/_Project/Scripts/Interaction/FieldRadio.cs`
- `UnityProject/Assets/_Project/Scripts/World/QualityTierController.cs`
- `UnityProject/Assets/_Project/Scripts/Diagnostics/PlayerSmokeTest.cs`
- `UnityProject/Assets/_Project/Scripts/Interaction/InteractionMarker.cs` (build fix)
- `UnityProject/Assets/_Project/Scripts/World/OceanSurface.cs` (normal map property)
- `UnityProject/Assets/_Project/Art/Shaders/Water.shader`
- `UnityProject/Assets/_Project/Art/Shaders/SkyGradient.shader` (clouds)
- `UnityProject/Assets/_Project/Resources/Shaders/InteractionMarker.shader`

**Editor pipelines**

- `UnityProject/Assets/Editor/Phase4IslandBuilder.cs`
- `UnityProject/Assets/Editor/Phase4AssetPipeline.cs`
- `UnityProject/Assets/Editor/Phase4Validation.cs`
- `UnityProject/Assets/Editor/Phase4Build.cs`

**Content and tools**

- `Assets_Custom/Blender/Communication/PROP_Radio_FieldReceiver_A.blend`
- `Assets_Custom/Exports/Communication/PROP_Radio_FieldReceiver_A*.fbx`
- `Assets_Custom/Blender/Materials/Textures/TEX_Radio_*_4K.png` and `_1K.png`
- `UnityProject/Tools/Blender/generate_radio.py`
- `UnityProject/Tools/Blender/generate_radio_textures.py`
- `UnityProject/Tools/Branding/generate_identities.py`
- `UnityProject/Tools/Branding/export_identities.py`
- `UnityProject/Tools/Branding/render_identity_animation.py`
- `UnityProject/Tools/Branding/generate_game_identity.py`
- `UnityProject/Tools/Branding/render_logo_video.py`
- `UnityProject/Tools/Branding/build_branding_manifest.py`
- `UnityProject/Tools/Cinematic/generate_prologue_audio.py`
- `UnityProject/Tools/Cinematic/render_prologue_teaser.py`
- `Logos/Game_LastSignal/Source/LAST_SIGNAL_Logo_*.svg` and `LAST_SIGNAL_Mark_*.svg`
- `Logos/Game_LastSignal/Exports/LAST_SIGNAL_Logo_*_{Transparent,4K,1080p}.png`
- `Logos/Game_LastSignal/Exports/LAST_SIGNAL_Mark_*_{Transparent,1024}.png`
- `Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal.mp4` and `_Poster.png`
- `Logos/Game_LastSignal/identity_manifest.json`
- `Logos/` (three identity folders and manifests)
- `Documentation/03_Production/Cinematic/` (storyboard, audio, exports)

**Scenes and builds**

- `UnityProject/Assets/Scenes/Island_Phase4.unity` rebuilt,
  SHA-256 `f8c6ef12…8313`
- `Builds/macOS/LAST SIGNAL.app`
- `Builds/Windows/LAST SIGNAL/`

`UnityProject/Library` (~936 MB) remains generated cache and is not a delivery
artifact.

---

## 10. Remaining gates (explicit, not hidden)

1. **AAA visual quality not achieved.** The island is stylised and low-poly.
   Needs authored environment art, vegetation, character and lighting passes.
   Owner: art direction. This is the largest gap.
2. **Official Fab Military Radio still absent.** Status remains
   `PAID_NOT_ACQUIRED`. The custom radio is an original substitute only.
   Owner: acquisition.
3. **Final C01 cinematic not produced.** Teaser only. Needs approved shot list,
   cockpit/character assets, casting and score.
4. **True 4K profiling impossible on this display.** Rendering clamped to
   3840×1289. No 4K FPS claim is made.
5. **Windows build not executed.** Built successfully on macOS, but no Windows
   machine was available for runtime verification.
6. **macOS build is x86_64 only.** The installed 6000.6.7f1 macOS player payload
   is missing its ARM64 `UnityPlayer.dylib`; requesting ARM64 fails to copy.
   Apple Silicon users need Rosetta or a repaired editor install.
7. **Unity Hub CLI cannot add/open projects in 4.0.2**, and the new standalone
   Unity CLI is not installed. The Editor was opened directly instead. Manual
   Hub steps are in §5.
8. **RK UNIVERSAL OPERATOR unavailable.** No Operator GUI action is claimed.
9. **Identity wordmarks use system font outlines** (Futura/DIN). Replace with
   licensed or custom type before commercial release.
10. **Production Bible §A.6.2 conflict** still claims all four GAMORA assets are
    free at Personal tier, conflicting with `PAID_NOT_ACQUIRED`. Owner ruling
    pending.
11. **Radio behaviour is intentionally narrow.** It toggles power/display only;
    no transmission, story event or radio-standard behaviour was invented.

---

## 11. What is not claimed

- No claim that the official Fab Military Radio was acquired or used.
- No claim that RK UNIVERSAL OPERATOR performed any GUI step.
- No claim that Unity Hub opened the project; the Editor was opened directly.
- No claim of AAA visual parity with the reference games.
- No claim of stable 4K frame rates.
- No claim that the Windows build was run.
- No claim that the identities are the registered trademarks of their owners.
- No new story event, dialogue, character, location or chronology was introduced
  by the teaser or the radio.

---

## 12. Reproduction commands

```sh
# Identities
python3 UnityProject/Tools/Branding/generate_identities.py
python3 UnityProject/Tools/Branding/export_identities.py
/Applications/Blender.app/Contents/MacOS/Blender --background \
  --python UnityProject/Tools/Branding/render_identity_animation.py -- \
  --svg Logos/Studio_RK_Vantage/Source/STUDIO_RK_VANTAGE_Logo_dark.svg \
  --identity rk --name RK_VANTAGE_LogoReveal \
  --out-blend Logos/Studio_RK_Vantage/Animations/RK_VANTAGE_LogoReveal.blend \
  --frames /tmp/rk_frames \
  --mp4 Logos/Studio_RK_Vantage/Animations/RK_VANTAGE_LogoReveal.mp4 \
  --still Logos/Studio_RK_Vantage/Exports/RK_VANTAGE_Cinematic_Still_4K.png

# LAST SIGNAL game identity vectors, variants and reveal video
python3 UnityProject/Tools/Branding/generate_game_identity.py
/Applications/Blender.app/Contents/MacOS/Blender --background \
  --python UnityProject/Tools/Branding/render_logo_video.py -- \
  --frames Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal/frames \
  --out Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal \
  --poster Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal_Poster.png
python3 UnityProject/Tools/Branding/build_branding_manifest.py

# Radio
python3 UnityProject/Tools/Blender/generate_radio_textures.py
python3 UnityProject/Tools/Blender/generate_radio.py

# Scene, validation, tests
UNITY=/Applications/Unity/Hub/Editor/6000.6.7f1/Unity.app/Contents/MacOS/Unity
"$UNITY" -batchmode -quit -projectPath UnityProject \
  -executeMethod LastSignal.EditorTools.Phase4IslandBuilder.BuildFromScratch
"$UNITY" -batchmode -quit -projectPath UnityProject \
  -executeMethod LastSignal.EditorTools.Phase4Validation.ValidateAll
"$UNITY" -batchmode -projectPath UnityProject -runTests -testPlatform EditMode \
  -testResults Documentation/04_Audit/PHASE_4_FOLLOWUP_EDITMODE_TEST_RESULTS.xml
"$UNITY" -batchmode -projectPath UnityProject -runTests -testPlatform PlayMode \
  -testResults Documentation/04_Audit/PHASE_4_FOLLOWUP_PLAYMODE_TEST_RESULTS.xml

# Builds and built-player smoke test
"$UNITY" -batchmode -quit -projectPath UnityProject \
  -executeMethod LastSignal.EditorTools.Phase4Build.BuildMacDevelopment
"$UNITY" -batchmode -quit -projectPath UnityProject \
  -executeMethod LastSignal.EditorTools.Phase4Build.BuildWindowsDevelopment
"Builds/macOS/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" \
  -smokeTest -smokeRes 1920x1080 -screen-fullscreen 0

# Cinematic
python3 UnityProject/Tools/Cinematic/generate_prologue_audio.py
/Applications/Blender.app/Contents/MacOS/Blender --background \
  --python UnityProject/Tools/Cinematic/render_prologue_teaser.py -- \
  --stills Documentation/04_Audit/Evidence/Phase4 \
  --audio Documentation/03_Production/Cinematic/Audio/PROLOGUE_AMBIENCE.wav \
  --out Documentation/03_Production/Cinematic/Exports/LAST_SIGNAL_Prologue_Teaser_1080p \
  --poster Documentation/03_Production/Cinematic/Exports/LAST_SIGNAL_Prologue_Teaser_Poster.png
```

---

## 13. Closing statement

The follow-up produced real, inspectable files: two new original identities with
editable sources and rendered animation, an original detailed field radio with
LODs and PBR textures integrated into the relay scene, a custom ocean and sky,
post-processing and quality scaling, working macOS and Windows development
builds, a rendered 28-second teaser with original audio, and a clean verification
record of 201 + 52 + 18 checks. It also found and fixed a real player-build bug
in the interaction marker shader.

It did **not** acquire the official Fab asset, reach AAA visual fidelity, produce
the final C01 cinematic, run the Windows build, or profile true 4K. Those remain
open and are listed above rather than presented as complete.
