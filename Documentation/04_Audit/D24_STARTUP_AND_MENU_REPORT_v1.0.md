# D24 — Startup Sequence and Main Menu Report (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Determination:** **THE SHIPPED macOS INTEL PLAYER PLAYS RK VANTAGE → NEXUS FORGE → LAST SIGNAL AS THREE ORDERED VIDEO IDENTS, THEN HANDS OFF TO AN ANIMATED 3D ISLAND MENU WITH NEW GAME, CONTINUE, LOAD GAME, SETTINGS, CREDITS AND QUIT. IDENTS DO NOT REPLAY FROM SETTINGS/CREDITS. VERIFIED 14/14 STARTUP CHECKS AND 41/41 D24 CHECKS.**

---

## A. Boot order

1. `MainMenu` boot scene loads with `StartupSequence`.
2. Stage 1 — **RK VANTAGE GAMES** ident: owner MP4 (5.0 s), `STING_RK_VANTAGE.wav`.
3. Stage 2 — **NEXUS FORGE** ident: owner MP4 (5.0 s), `STING_NEXUS_FORGE.wav`.
4. Stage 3 — **LAST SIGNAL** game-name ident: owner MP4 (3.2 s), new
   `STING_LAST_SIGNAL.wav`.
5. Cinematic hand-off: the menu fades in with its diorama, rain, fog and title settle.

Per-stage fallback: if the platform cannot decode the clip (`VideoAvailable` false,
prepare timeout, or playback error), the stage shows a static `LogoReveal` sprite and
still plays its sting, so the sequence never stalls. Skip input is ignored for a
short grace period, then advances a stage; `SKIP INTRO SEQUENCES` in Settings skips
the whole sequence on later launches.

The sequence lives only in the boot scene. Entering Settings, Credits, Load Game or
returning to the menu does not re-enter it, so the idents play once per launch.

## B. Main menu features

| Control | Behaviour |
|---|---|
| NEW GAME | Slot choice → starts a new expedition, resets campaign state, plays C01 |
| CONTINUE | Loads the newest valid save (disabled state when none exists) |
| LOAD GAME | Slot picker with per-slot metadata and overwrite warning |
| SETTINGS | Master volume, quality preset (Low/Medium/High/Ultra), resolution, look sensitivity, fullscreen, invert look Y, skip intros, Graphics Options, Accessibility, Reset to Defaults |
| CREDITS | Studio/team credits modal |
| QUIT | Quits the player |

Settings changes apply through `SettingsService`; Graphics Options exposes the
`D22GraphicsSettings` controls. There is **no full key-rebinding screen**; controls
are configurable only through look sensitivity/invert Y and the standard input
scheme. That limitation is recorded rather than claimed as a remapping feature.

## C. Menu presentation

- **Realtime 3D island diorama** (`MenuDiorama`): a 128×128 mesh generated from the
  same `IslandLayout.Height` field as the game, with 4,450 generated conifers and
  scrub clumps on the interior, flank and bowl passes, a lit URP ocean with
  scrolling procedural normals, a world-aligned storm-sky cylinder with cloud noise,
  gulls and rain, rendered by a dedicated camera to a RenderTexture behind the UI.
  Menu-only relief is 2.4× so the ridge silhouette reads; it remains a low-cost
  diorama, not the full gameplay island.
- **Six-shot camera choreography** (`MenuShotDirector`): waterline approach, ridge
  glide, close pass, island reveal, high drift and descent over a 59 s cycle, with
  2.0 s dolly blends, ~−9° composition bias toward the left menu column, per-shot
  lens changes and low-amplitude handheld drift.
- **2.5D atmosphere** (`MenuCinematic`): dual fog layers, 64 rain particles,
  shot-synced lightning, letterbox bars that open to a slim frame, vignette and a
  settling title.
- **Water treatment** (`LAST SIGNAL/MenuWater`): stylised unlit storm water with two
  scrolling normal samples, a fresnel sheen, a tight highlight and distance haze, so
  the 2.4 km water plane does not read as a specular sheet.
- Palette: storm teal/green island, tan beaches, dark UI panels with cyan edge
  accents. Version label: `RELEASE CANDIDATE · D24`.
- Existing `AudioDirector` keeps `MUS_Menu` and `WX_WaveLoop` playing; D24 menu work
  is visual only, so no double audio.

## D. Verification

`-verifyStartup` (built player, `SkipIntros` forced off) asserts: sequence present,
playing, three stages, first ident RK VANTAGE, second NEXUS FORGE, third LAST SIGNAL,
game-name animation resolved, sequence completes, menu controller present, menu
animated, buttons present, idents not replayed. Result: **0 failures, exit 0**.

`-verifyD24` additionally checks the three `VideoClip`s load, their total duration
≥ 12 s (13.2 s authored), `StageCount == 3`, the LAST SIGNAL sting, the animated menu
layer, 64 rain drops, 2 fog layers, New Game/Continue/Settings buttons, six authored
camera shots, a moving camera with per-shot lens change, the generated forest
(4,450 trees) and two additional menu compositions. The full D24 suite is 41/41.

Captures (built player):

- `Evidence/D24/D24_BUILT_STARTUP_RK.png`
- `Evidence/D24/D24_BUILT_STARTUP_NEXUS.png`
- `Evidence/D24/D24_BUILT_STARTUP_LAST_SIGNAL.png`
- `Evidence/D24/D24_BUILT_STARTUP_MENU.png`
- `Evidence/D24/D24_MAIN_MENU.png`
- `Evidence/D24/D24_MENU_RIDGE_SHOT.png`
- `Evidence/D24/D24_MENU_REVEAL_SHOT.png`

## E. Limitations

- The menu island is a diorama, not the playable world. Its forest is a single
  combined mesh of repeated cone clusters, not individual trees, and the interior
  canopy is denser than the rim. It should not be read as the streamed gameplay
  island or as evidence of open-world vegetation quality.
- The diorama adds ~4,450 low-poly conifers at menu load in one mesh; it is a
  menu-only cost, not a gameplay budget.
- No controller-specific menu focus styling was separately verified; the menu uses
  the project's standard UI navigation.
- Idents depend on H.264 decoding. The sprite fallback is implemented but was not
  exercised on a platform that fails to decode.
- Menus are unsigned builds; first launch may require an OS security approval.
