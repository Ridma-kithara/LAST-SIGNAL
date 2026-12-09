# SCENE AND ASSET FACTS — LAST SIGNAL

Generated for the master audit on 2026-12-03 from the project files. Read-only inspection.

## Island implementation

- `IslandLayout.Size = 260f` metres.
- `IslandLayout.HalfSize = 130f` metres.
- `IslandLayout.MaxHeight = 48f` metres.
- `IslandLayout.HeightmapResolution = 1025`.
- Playable slice area: 0.0676 km² (260 m × 260 m).
- Canon: Vessa Island 214 km², approximately 22 km north–south × 14 km east–west, Mount Vessa 780 m, playable envelope 70.3 km².

## Map implementation

Seven compressed regions in `WorldMapService`:

| ID | Label | X | Z | Radius |
|---|---|---:|---:|---:|
| wreck_coast | Wreck Coast | 0 | -86 | 34 |
| tideline_camp | Tideline Camp | 0 | -58 | 17 |
| greenroof | Greenroof Jungle | -62 | 0 | 54 |
| lumen | Lumen Station | 22 | -14 | 19 |
| meridian | Meridian Annex | 70 | 24 | 30 |
| throat | The Throat | 0 | -46 | 12 |
| cormorant | Cormorant Tower | 82 | 18 | 18 |

Nine authored markers plus dynamic resource markers. The map is internally aligned to the 260 m height field, not to the canon island.

## Missions

`MissionService.IsPlayable` returns true only for `M1` and `M2`.

- M1 DEAD AIR — playable.
- M2 THE WATCH THAT WASHED ASHORE — playable.
- M3 A PLACE TO BREATHE — four objectives authored; locked.
- M4–M6 — summary text only; locked.
- M7–M30 and D12 — no definition, no content.

## Rowan

`Assets_Custom/Exports/PHASE5_CHARACTER_REGISTER.json`:

- Height 1.72 m.
- LOD0 4,812 triangles; LOD1 3,372; LOD2 2,758.
- 53 bones, 30 finger bones, 5 fingers per hand.
- 15 materials.
- 9 actions: Idle, Walk, Run, CrouchIdle, CrouchWalk, Jump, Interact, Reach, LookAround.
- 0 shape keys.
- 1 UV map.
- 1K skin/hair textures.
- Original procedural interpretation, not a scan.

## Wildlife

Eight authored species: axis deer, wild boar, toque macaque, grey hornbill, junglefowl, land crab, monitor lizard, birdwing butterfly. See `WILDLIFE_FACTS.md`.

Canon/Production roster: feral goat, wild boar, reef eel, rat, gull, crab. Only boar and crab overlap. Six project species are regional additions; four canon species are absent (goat, eel, rat, gull).

## Textures

| Resolution | Count |
|---|---:|
| 1024×1024 | 63 |
| 2048×2048 | 42 |
| 512×512 | 34 |
| 4096×4096 | 8 |
| 2048×4096 | 2 |
| Other | 10 |

Most Rowan maps are 1K, terrain 2K, radio 4K.

## Official Fab assets

- `PRP_Crate_Wooden_A` GUID `d4135ee3cadc2445d9c161a3a139a1f1`
- `PRP_Cable_Power_A` GUID `6fcf5a5a5aa6d45a59d2085df9ddeabb`
- `STR_Bridge_Kakoyto_A` GUID `80d4f3304ee0044a0aa834f701b5f6eb`
- `PRP_Radio_Vintage_Prototype_A` GUID `4bdc8e1e34f594a30a0eaef9785902aa`

All four GUIDs appear in `AssetVerification.unity`. None appear in `Island_Phase4.unity`, `Island_Phase5.unity`, `Island_Phase6.unity` or `MainMenu.unity`, and no runtime script instantiates them. The Military Radio is `PAID_NOT_ACQUIRED`; the in-project radio is a Poly Haven CC0 prototype explicitly marked non-official.

## Audio

Eighteen WAV files, all Phase 5 ambience and wildlife SFX. No music, voice, footsteps, weapons, UI, radio or cinematics audio. No `AudioMixer` asset.

## Settings and input

- `activeInputHandler: 0` (legacy input).
- No Input System package, gamepad bindings or remap UI.
- Settings toggles: sensitivity, volume, invert look, subtitles, fullscreen.
- `Subtitles` is persisted but has no renderer or consumer.
- No difficulty, colourblind, text-scale, contrast, motion-reduction or screen-reader setting.

## Main menu build identity

`MainMenuController` loads `Island_Phase6` but the visible label is `PHASE 5 · LIVING ISLAND`. This is a build-identity inconsistency, not a functional blocker.
