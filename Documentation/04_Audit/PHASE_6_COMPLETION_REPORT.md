# LAST SIGNAL — Phase 6 Completion Report

Status: **PARTIALLY COMPLETE**.
Date: 2026-12-02.
Project root: `/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL`.
Production scene: `UnityProject/Assets/Scenes/Island_Phase6.unity`
(SHA-256 `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc`,
62 MiB / 65,241,008 bytes).
Frozen baselines:
`Island_Phase5.unity`
(SHA-256 `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141`)
and `Island_Phase4.unity`
(SHA-256 `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b`).

## 1. Verdict

Phase 6 adds a real, connected survival, exploration and navigation layer on top
of the frozen Phase 5 island. The layer is playable in the built macOS
development player, not just in the editor:

- health, stamina, hydration, calories, warmth, rest, pain, bleeding, infection,
  fracture, illness, exhaustion, fall damage, exposure, shelter and death
  recovery all run as real rules;
- two environmental hazard volumes, seasonal/wet/night exposure and finite
  resource gathering feed those rules;
- a 31-item catalogue, 12-slot pack, 4-slot belt, weight/load penalties, camp
  storage, drops, consumable use and three canon-approved recipes are wired;
- a 7-region survey map with 128² fog of war, discovery, filters, zoom, pan,
  waypoints, route guidance and distance/bearing is wired to the real terrain;
- M1 and M2 are playable from Story Bible v1.5 wording, with primary and optional
  objectives, map markers and journal integration; M3–M6 are recorded and
  visibly locked because their content is outside this southern slice;
- a survival/compass/objective HUD and six keyboard-driven panels work at
  1920×1080 with adjustable UI scale;
- a version-2 save persists body, pack, storage, journal, missions, fog,
  waypoints, resource nodes, loose pickups, clock, weather and a settings
  snapshot, accepts version-1 Phase 4/5 saves, and recovers a corrupt main file
  from `.bak`;
- the Phase 5 wildlife population is connected through noise, warning/defence,
  observation and habitat without adding hunting or universal aggression.

The phase is nevertheless marked **PARTIALLY COMPLETE**, not COMPLETE, for
reasons that are part of the result rather than hidden:

1. **The presentation target is not met.** Phase 6 preserves the Ultra asset set
   and adds authored props, but the island remains the Phase 5 stylised
   procedural art. It is not photoreal AAA parity.
2. **The performance target is not met.** The final macOS development player
   measured **34.1 FPS at 1920×1080 Ultra**, below 60 FPS. 720p Ultra measured
   34.4 FPS, so the limit is not pixel-bound; no profiler capture was stored, so
   the precise bottleneck is not claimed. Windows, RTX 5050 and true-4K
   performance were not tested.
3. **Mission content is intentionally partial.** M1/M2 are playable; M3–M6 are
   locked records. Their geometry, characters and set pieces do not exist in
   this southern slice.
4. **Controller support is prepared, not tested.** The UI is keyboard/mouse
   driven with public methods suitable for later binding. No physical controller
   was exercised.
5. **Three recipes are implemented.** Bandage, splint and water filter have all
   their inputs in the slice. Torch is canon-approved but needs fat, which is not
   authored here. No unapproved recipe was invented.

The project-level blockers are unchanged and are not Phase 6 regressions:
the official Fab Military Radio remains `PAID_NOT_ACQUIRED`, and the Production
Bible §A.6.2 correction remains `PENDING_OWNER_APPROVAL`. Phase 7 has not been
started.

## 2. Preservation and governance

| Item | Result |
|---|---|
| Phase 4 scene | Byte-identical; SHA-256 matches the frozen Phase 4 report |
| Phase 4 final report | Untouched; SHA-256 `5c0daba4c34d5a514860f275ca167948c508c5d2aca69bcd80f307ee6514a897` |
| Phase 5 scene | Byte-identical; SHA-256 matches the frozen Phase 5 value |
| Phase 5 completion report | Untouched; SHA-256 `45bd3842636b7163414bce71d3a52eef572eb34cfd4591aac08c60afd1f1bfb0`; verdict remains **PARTIALLY COMPLETE** |
| Pre-Phase 6 source backup | `_backups/phase6_pre_20261202_115150.tar.gz`, 9.3 MiB / 9,738,893 bytes |
| Phase 6 scene | Separate `Island_Phase6.unity`; copied from Phase 5 bytes; never writes Phase 5 |
| Editor build settings | `MainMenu`, `Island_Phase4`, `AssetVerification`, `Island_Phase5`, `Island_Phase6` |
| Built scenes in the Phase 6 player | `MainMenu`, `Island_Phase6`, `AssetVerification` |
| Main menu | Targets `Island_Phase6`; Continue/Load are enabled only for readable slots |
| Canon | No new named character, faction or location. Mission and region names come from Story Bible v1.5. |
| Fast travel | Omitted. No canon route network is authored in this slice, so no invented network was added. |
| Hunting/killing | Not added. Wildlife remains observation, flee and defensive behaviour. |
| New art | Project-generated primitive props and URP Lit materials only. No external asset was purchased or imported for Phase 6. |
| Existing asset provenance | Phase 4/5 provenance records are unchanged. |

`Phase6IslandBuilder` always deletes and re-copies the Phase 6 scene from the
frozen Phase 5 file, so a rebuild cannot silently absorb Phase 6 edits into
Phase 5. `Phase6Evidence` reopens the scene after its temporary capture lights,
so no evidence-only light is saved. The Phase 4 and Phase 5 regression runs
re-check their hashes after Phase 6.

## 3. What the phase adds to the island

| Addition | Count / detail |
|---|---|
| Dune shelter | Authored at canon `(-13, -72)`; half-buried hut with bedroll, rest point, shelter trigger, lintel carving and lore inspectable |
| Camp station | Tideline crate with 12 storage slots; workbench with camp-bench crafting |
| Wreck evidence | Fuselage, wing, tail, cargo pod and cockpit recorder; seven wreck pickups (eight authored pickups including the camp map) |
| Resource nodes | 29 finite gatherable nodes across timber, cloth, scrap, charcoal, sand, shellfish, roots, fruit, cordage, container and stream water |
| Hazard volumes | 2 placed triggers: torn wreck metal (0.35 damage/s, bleeding) and cold stream water (cold-water exposure) |
| Items | 31 definitions across Tool, Medical, Water, Food, Resource, Quest and Light |
| Recipes | 3 approved recipes: bandage, splint, water filter |
| Missions | M1 and M2 fully authored with objectives; M3–M6 recorded and locked |
| Map | 7 regions; 37 marker records; 128² fog mask; 320² survey texture |
| UI | HUD plus Map, Inventory, Crafting, Journal, Missions and Settings panels |
| Save | Version 2 payload with Phase 6 state and version-1 migration |

The Phase 5 wildlife population, vegetation, day/night cycle, weather, ambience
and five horror zones remain in the scene. The smoke test checks the wildlife
manager, wildlife population, vegetation population and five horror zones after
the Phase 6 load, so the layer is additive rather than a replacement.

## 4. Survival, health and recovery rules

`PlayerSurvival` owns a 0–100 body state and exposes a deterministic `Tick`
for tests. All values below are the shipped values.

### 4.1 Needs and condition

| Rule | Value |
|---|---|
| Hydration drain | `1/180` per second (100 → 0 in 5 hours) |
| Calorie drain | `1/300` per second (100 → 0 in 8 h 20 m) |
| Rest drain | `1/360` per second while unsheltered (100 → 0 in 10 hours) |
| Stamina sprint drain | `12` per second while sprinting and moving |
| Stamina regeneration | `8` per second while not sprinting |
| Exhaustion | Set at stamina 0; cleared after 6 s once stamina is above 12 |
| Bleeding | `0.7` health per second, plus pain |
| Infection | `0.18` health per second |
| Illness | `0.12` hydration per second |
| Starvation | After 8 s at zero hydration or calories: `0.12` health per second |
| Cold | At zero warmth and unsheltered: `0.15` health per second |
| Passive healing | `0.035` health per second when not bleeding/infected, health < 100, and hydration, calories and warmth are all above 20 |

### 4.2 Warmth and exposure

While unsheltered, warmth drains at `(1/120) × exposure` per second, where:

- base exposure is `0.35`;
- wetness adds `1.8`, or `2.7` at night;
- night adds `0.35`;
- cold water adds `1.2`;
- cold-exposure hazard adds `0.8`.

Inside the dune shelter trigger, the player is flagged sheltered: warmth
regenerates at `0.9` per second and rest stops draining. Shelter is a real
trigger volume, not a menu flag.

### 4.3 Injury, fall damage and defence

- `ApplyDamage(amount, cause)` removes health and adds
  `clamp(amount × 1.4, 2, 35)` pain.
- Metal, fall and gore damage of 4 or more causes bleeding.
- A gore hit of 12 or more fractures; the Phase 6 boar contact is 5.5, so it
  bleeds but does not fracture by itself.
- Fall damage uses the last airborne vertical velocity. Below `-8 m/s`, damage
  is `(impact − 8) × 2`; damage above 10 also fractures.
- A defending boar within 1.75 m deals 5.5 damage every 0.85 s and causes
  bleeding. It does not create a kill loop or hunting reward.

### 4.4 Speed and sprint penalties

`ThirdPersonController.SpeedMultiplier` is multiplied by:

| Condition | Multiplier |
|---|---|
| Exhausted | 0.72 |
| Hydration ≤ 20 | 0.92 |
| Calories ≤ 20 | 0.92 |
| Pain ≥ 50 | 0.94 |
| Fractured | 0.78 |
| Loaded pack (50–80% capacity) | 0.90 |
| Heavy pack (80–100%) | 0.75 |
| Overloaded (>100%) | 0.55 |

The final multiplier is clamped to `0.35–1.0`. Sprint is disabled when
exhausted, fractured, out of stamina or overloaded.

### 4.5 Consumables

| Item | Effect |
|---|---|
| Bandage | +8 health, stops bleeding, −12 pain |
| Antiseptic | +2 health, clears infection flag |
| Painkillers | −35 pain, +10 stamina; the sixth use sets a persistent habit flag |
| Splint | Clears fracture and −25 pain; refused if there is no fracture and pain < 30 |
| Antibiotics | Clears infection, +4 health |
| Space blanket | +30 warmth |
| Fresh water | +35 hydration |
| Untreated water | +25 hydration; 25% illness chance |
| Shellfish | +15 calories; 12% illness chance |
| Edible roots | +20 calories |
| Jungle fruit | +10 calories, +4 hydration |
| Warden ration | +40 calories |
| Emergency flare | Consumable use is acknowledged with a status message; no world light, map marker or combat effect is implemented in this slice |
| Torch | Exists as an item but has no use action and no recipe in this slice |

### 4.6 Rest, death and recovery

- Resting at the dune bedroll advances the clock 6 hours, sets rest to 100,
  adds 25 warmth, 12 health and 100 stamina.
- Death holds for 2.2 real seconds, then returns the player to the last shelter
  point with 40 health, at least 35 hydration/calories, 45 warmth/rest,
  60 stamina and 25 pain. Bleeding, infection, fracture and illness are cleared.
  Inventory, storage, resources and mission progress are kept. This is the
  canonical §I.17 failure rule.
- A new game starts with the crash injury: health 82, hydration 70, calories 65,
  warmth 74, rest 60, stamina 85, pain 28 and bleeding. Restored saves are not
  overwritten with this state.

## 5. Inventory, items, crafting and storage

### 5.1 Pack, belt and load

| Rule | Value |
|---|---|
| Pack slots | 12 |
| Belt slots | 4 |
| Weight capacity | 40 kg |
| Load tiers | Light ≤ 50%, Loaded > 50%, Heavy > 80%, Overloaded ≥ 100% |
| Belt priority | Belt-eligible items fill the belt first, then the pack |
| Stacking | Data-driven per item; stacks range from 1 to 10 |
| Quest items | Non-droppable; they cannot be discarded or lost |
| Icons | Authored glyph and colour per item, plus a generated world token for pickups and drops |

The catalogue contains **31 items**:

- 3 Tool, 5 Medical, 2 Water, 4 Food, 8 Resource, 7 Quest, 2 Light.
- Every item has a stable id, display name, description, category, stack cap,
  weight, icon colour and glyph.
- Every recipe ingredient and output resolves to a real catalogue item; a
  validation check enforces this.

### 5.2 Pickup, drop and storage

- `ItemPickup` is used for authored wreck evidence and for player-dropped items.
  It has a small trigger, a world visual, a prompt and a stable id.
- Dropping removes one item from the pack and spawns a real pickup 1.15 m in
  front of the player. Quest items and non-droppable items are refused.
- Authored pickups are saved by id; dropped pickups are saved with item id,
  amount, position and yaw. Restore rebuilds them, so a dropped item does not
  vanish on reload.
- The Tideline crate holds 12 slots. Deposit and withdraw move one item per
  click and respect stack and weight rules.

### 5.3 Starting kit

A new record starts with:

- bandage ×2;
- painkillers ×1;
- fresh water ×1;
- space blanket ×1.

The multitool and emergency flare are deliberately **not** in the starting kit.
They are wreck pickups, which keeps the M1 optional recovery objectives
meaningful. A migrated Phase 4/5 save receives the same kit only if it has no
bandages, and M1 is started if no mission is active.

### 5.4 Recipes

| Recipe | Station | Ingredients | Output |
|---|---|---|---|
| Bandage | Field kit | cloth ×2 | bandage ×2 |
| Splint | Field kit | timber ×1, cloth ×1 | splint ×1 |
| Water filter | Camp bench | sand ×1, charcoal ×1, cloth ×1, container ×1 | water filter ×1 |

Field recipes are available anywhere through the portable field kit. The camp
bench exposes field recipes plus the water filter. A craft checks station,
ingredients and output capacity before consuming anything. The water filter is
also a passive pack tool: gathering stream water with a filter in the pack
yields clean water instead of untreated water.

Torch is listed as a canon field-kit recipe in Story Bible §I.6 but requires
fat. No fat item or animal-harvesting loop exists in this slice, so torch is not
craftable. This is a content-scope omission, not an unapproved recipe.

## 6. Map, compass and navigation

### 6.1 Survey map

| Rule | Value |
|---|---|
| Base map | 320×320 texture generated from the same deterministic height field as the terrain |
| Fog of war | 128×128 RGBA mask, persisted as a PNG in the save |
| Regions | 7: Wreck Coast, Tideline Camp, Greenroof Jungle, Lumen Station, Meridian Annex, The Throat, Cormorant Tower |
| Markers | 37 records: 8 authored landmark/shelter/mission markers plus 29 resource nodes |
| Plotted dots | 8 authored markers plus the first 3 resource markers (11 plotted dots); the other 26 resource markers remain in the marker record without cluttering the chart |
| Start reveal | 30 m around the spawn |
| Walking reveal | 26 m radius, refreshed every 0.35 s when the player has moved at least 2 m |
| Region discovery | Entering the authored region radius |
| Marker discovery | Within 22 m of the marker |
| Waypoints | Up to 6; the oldest is removed when a seventh is set |
| Zoom | 1× to 4× with the mouse wheel |
| Pan | Drag, clamped to the zoomed map bounds |
| Reset | `R` returns zoom and pan to the default view |
| Filters | Cycle All → Shelter → Landmark → Resource → Mission with `F` |
| Fast travel | Not offered; no canon route network exists in this slice |

The chart is not a decorative image. The coastline, stream, forest, camp,
bridge and relay come from the terrain height field. Fog lifts only where the
player has walked. Markers and regions are discovered by proximity and are
logged in the journal.

### 6.2 Waypoints and route guidance

- Clicking charted ground sets a waypoint; clicking under fog is refused with a
  message.
- `T` tracks the current mission objective if its marker has been charted.
- `X` clears all waypoints.
- The side panel shows coordinates (`X`, `Z`, region, percent charted and mark
  count), the tracked waypoint, straight-line distance and bearing.
- The HUD compass draws eight cardinal/intercardinal marks over a 3-cycle strip,
  a numeric heading, a waypoint diamond clamped to the strip edge, and the
  distance in metres.
- Distance and bearing are straight-line values. No pathfinding route is
  claimed, and no fast-travel node is invented.

## 7. Missions, journal and progression

### 7.1 Mission scope

M1 **DEAD AIR** is started automatically on a new record. Its primary
objectives are:

1. Reach the beach.
2. Treat the forearm wound and stabilise the ribs.
3. Find shelter before nightfall.

Optional objectives are: recover the emergency flare, recover the multitool,
and read the aircraft safety card.

Completing M1 unlocks and starts M2 **THE WATCH THAT WASHED ASHORE**. Its
primary objectives are:

1. Return to the wreck.
2. Recover Tidewatch.
3. Recover Maren's flight log.
4. Open the cargo pod.

Optional objectives are: power the cockpit recorder, recover the emergency
beacon for spare parts, and recover the aircraft's first-aid kit.

M3 **A PLACE TO BREATHE**, M4 **FOOTPRINTS IN THE SALT**, M5 **THE PEOPLE OF
TIDELINE** and M6 **THE FIRST RELAY** are defined with their canon titles,
locations and summaries, and are visibly locked. M3 has its four primary
objectives recorded; M4–M6 have no authored objectives because their content is
outside the slice. Completing M2 does not unlock them.

No mission order, objective wording, named character, faction or location was
invented. Mission text is copied from Story Bible v1.5 §H.1.

### 7.2 Mission tracking

- Item objectives complete on `PlayerInventory.ItemAdded`.
- The bandage objective completes on `PlayerSurvival.Bandaged`.
- The beach objective is a place test: player `z < -70`, terrain above −0.1,
  and player height below 6, held for 0.8 s.
- Event objectives complete through `MissionEventInteractable` and
  `LoreInspectable`.
- The mission panel shows primary and optional objectives, progress and the
  active operation.
- Mission changes trigger an immediate save.

### 7.3 Journal

The journal has three entry kinds: wildlife, flora and lore. Entries store a
stable id plus display text, so a save remains readable if a prefab is renamed.

- **Wildlife observation** requires the animal to be calm (not fleeing, warning
  or defending), within 24 m, inside a 32° view cone, with clear line of sight,
  held for 1.2 s. It records the common name, scientific name, habitat,
  activity and diet.
- **Flora identification** scans every 1.25 s for an undiscovered
  `VegetationSpecies` within 8 m and records its common name, scientific name,
  layer, habitat and mature height.
- **Lore** is recorded by the Tide Keeper lintel, cargo pod, cockpit recorder,
  aircraft safety card and other authored interactables.
- Region discovery also creates a lore entry.

This makes observation a real act rather than a checklist that fills itself.

## 8. Wildlife connection

Phase 6 does not add hunting, taming, breeding or universal aggression. It makes
the existing Phase 5 population respond to the player's actual state.

| Rule | Value |
|---|---|
| Base noise | 1.0 |
| Loaded pack | +0.15 |
| Heavy pack | +0.35 |
| Overloaded pack | +0.55 |
| Wet player | +0.15 |
| Sprinting | +1.1 |
| Moving faster than 3.4 m/s | +0.55 |
| Moving faster than 0.4 m/s | +0.12 |
| Noise clamp | 0.6–2.5 |

`WildlifeAgent` uses that process-wide noise level in its hearing check, so a
sprinting, wet, overloaded player is detected earlier than a still, light one.
The existing sight detection, group alarm, day/night activity and flee
behaviour remain.

Only the wild boar has the authored aggression profile to warn. Inside
`defendDistance × 2.4`, it enters `Warn`; if the player stays inside
`defendDistance` when the warning expires, it enters `Defend`, then flees.
Contact is handled by `WildlifePlayerLink` at 5.5 damage per 0.85 s. Deer,
macaques, birds, crabs, monitor lizards and butterflies keep their authored
flee/rest behaviour. There is no kill, loot or carcass system.

## 9. HUD, panels and controls

### 9.1 HUD

- Top-left: active operation, current objective, progress and optional count.
- Top-centre: compass strip, numeric heading, waypoint marker and distance.
- Top-right: region name, clock and day/night state.
- Bottom-left: six vitals (health, stamina, water, calories, warmth, rest) with
  numeric values and a condition line for bleeding, infection, fracture,
  illness, exhaustion or pain.
- Bottom-right: contextual controls help.
- Toasts: objective, discovery, item and save messages.

The HUD is built in code as screen-space uGUI, so it exists identically in the
editor, tests and build. It hides the legacy Phase 4 controls line in the
Phase 6 scene only, because that line duplicated the Phase 6 help and collided
with the vitals card at 1080p.

### 9.2 Panels

| Tab | Key | Contents |
|---|---|---|
| Map | `M` | Survey, fog, regions, markers, filters, waypoints, distance/bearing |
| Inventory | `I` | Pack, belt, weight/load, item detail, use/drop/store, camp storage |
| Crafting | `C` | Field and bench recipes, ingredient state, craft action |
| Journal | `J` | Wildlife, flora and lore entries with counts |
| Missions | `L` | M1/M2 progress and locked M3–M6 records |
| Settings | `Esc` | UI scale, quality, look, invert, subtitles, fullscreen, resolution, save, menu |

Map controls inside the panel: mouse wheel zoom, drag pan, click to set a
waypoint, `R` reset, `F` filter, `T` track objective, `X` clear waypoints.
`F5` saves immediately while a panel is closed. `Esc` closes a panel or opens
Settings when no panel is open.

### 9.3 Scale and resolution

The UI uses `CanvasScaler.ScaleWithScreenSize` at a 1920×1080 reference with a
0.5 width/height match. UI scale changes the reference resolution to
`1920/scale × 1080/scale`; the supported range is 0.75–1.5 and the value is
persisted in PlayerPrefs and captured in the save. Resolution choices are
1600×900, 1920×1080, 2560×1440 and 3840×2160. The layout was captured and
reviewed at 1920×1080; 4K is selectable and scaling is resolution-independent,
but no 4K capture or performance run was produced.

Controller readiness is structural: the panels expose public `OpenTab`,
`ToggleMap`, `ToggleInventory`, `ToggleJournal`, `ToggleMissions` and
`ToggleCrafting` methods, and the input layer is isolated in `Phase6UI`. No
controller bindings or glyph set were authored or tested.

## 10. Save system and compatibility

### 10.1 Version-2 schema

`SaveData` keeps the Phase 4/5 fields and adds a `phase6` payload:

| Field group | Contents |
|---|---|
| Root | `version`, `slot`, `scene`, `position`, `yaw`, `savedUtc`, `playSeconds` |
| Survival | health, hydration, calories, warmth, rest, stamina, pain, bleeding, infection, fracture, illness, exhaustion, painkiller uses, respawn point |
| Inventory | 12 pack slots and 4 belt slots with item id and count |
| Storage | every container id and its slots |
| Journal | every entry id, kind, title and detail |
| Missions | active mission, completed objectives, completed missions, unlocked missions |
| Map | fog PNG, discovered regions, discovered markers, waypoints |
| Resources | every node id and remaining yields |
| Pickups | every loose pickup id, item, amount, position and yaw |
| World | clock hour/pause, wetness, wind, storm, play seconds, migration flag, intro flag |
| Settings | master volume, quality, fullscreen, resolution, look sensitivity, invert Y, subtitles, UI scale |

Settings also live in PlayerPrefs and are applied at startup. The save records
the settings snapshot for audit and slot provenance; loading an old slot does
not overwrite the player's current global display settings.

### 10.2 Compatibility and recovery

- `SaveGameService.CurrentVersion = 2`; `OldestSupportedVersion = 1`.
- A version-1 Phase 4/5 save is read, migrated in memory to version 2, and
  rewritten as version 2 on the next save. Its scene is redirected to
  `Island_Phase6`, and it receives the starting kit and M1 if needed.
- The main file is backed up to `.bak` before every write.
- If the main file is unreadable, has non-finite values, or has an unsupported
  version, the reader tries `.bak`.
- If both fail, the slot is quarantined as `.corrupt-<timestamp>` and a new
  record begins rather than crashing.
- Phase 6 disables the legacy `PlayerAutoSave`, which only knows version-1
  fields and would erase the richer payload.
- Autosave runs every 30 s, and immediate saves occur on rest, death recovery,
  mission start/completion/objective change, pause and quit.
- The save controller waits for restore before autosaving; it does not write a
  default state over a slot during scene load.

## 11. Quality profiles, rendering and performance

Four profiles keep the same Ultra asset set. Only the rendering budget changes:

| Profile | Render scale | MSAA | Shadow distance | Cascades | Shadow map | LOD bias | Mip limit | Target FPS |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Low | 0.67 | 1 | 40 m | 1 | 1024 | 0.8 | 2 | 60 |
| Medium | 0.85 | 2 | 70 m | 2 | 2048 | 1.2 | 1 | 90 |
| High | 1.00 | 4 | 110 m | 3 | 4096 | 1.8 | 0 | 144 |
| Ultra | 1.00 | 4 | 150 m | 4 | 4096 | 2.2 | 0 | 240 |

The tier is auto-detected from VRAM (≥7.5 GB Ultra, ≥5.5 GB High, ≥3 GB Medium,
otherwise Low; unknown hardware starts at High). A saved preference is honoured;
an auto-detected tier is adopted for the session without writing a preference.

Measured on the final macOS development player, fixed spawn view, windowed,
vsync off:

| Setting | Frames | Avg FPS | Avg ms | p95 ms | Worst ms |
|---|---:|---:|---:|---:|---:|
| 1920×1080 Low | 324 | 64.7 | 15.45 | 16.10 | 17.14 |
| 1920×1080 Medium | 294 | 58.7 | 17.02 | 18.09 | 19.11 |
| 1920×1080 High | 228 | 45.5 | 21.97 | 23.14 | 24.11 |
| 1920×1080 Ultra | 171 | 34.1 | 29.34 | 31.07 | 32.09 |
| 1280×720 Ultra | 173 | 34.4 | 29.06 | 31.08 | 32.09 |

Phase 5 measured 32.3 FPS at 1920×1080. Phase 6 measures 34.1 FPS on the same
class of machine: a small improvement, within a plausible run-to-run range, not
a 60 FPS pass. The near-identical 720p and 1080p Ultra results show the limit is
not pixel fill on this machine. Shadows, CPU, geometry or a mix are plausible,
but no Unity Profiler capture was stored, so the report does not claim a root
cause.

What was done on editor workflow and rendering:

- the Phase 6 scene is a one-command rebuild from frozen Phase 5 bytes;
- content has a runtime fallback, so a missing catalogue reference cannot break
  gameplay or tests;
- validation, EditMode, PlayMode and the player smoke test all run headless;
- quality profiles can be overridden from the command line for measurement;
- the Phase 5 build warning class was audited and cleared: the final build has
  **0 errors and 1 warning**, the accepted macOS x86_64 deprecation warning.
  Phase 5 shipped 21 warnings. The collision-warning class was removed by
  enabling pre-baked triangle collision on the affected FBX importers. The
  remaining warning exists because this Intel Mac has no ARM64 player payload.

The final build is 735,435,865 bytes (701 MiB), x86_64 development, built in
30.78 s. It is not a release or notarised build.

## 12. Verification

| Gate | Result | Evidence |
|---|---:|---|
| Phase 6 validation | 154 / 154 | `PHASE_6_VALIDATION_REPORT.txt`, SHA-256 `379ba626bf600742748ce622c734f4c50ae591ea29aa4ecfdbde25ced6cd5338` |
| Phase 6 EditMode | 63 / 63 | `PHASE_6_EDITMODE_TEST_RESULTS.xml`, SHA-256 `464ce6754489980d78ea735c28548f58723bd5aaebc23164952296f6bb6f79b5` |
| Phase 6 PlayMode | 29 / 29 | `PHASE_6_PLAYMODE_TEST_RESULTS.xml`, SHA-256 `6d2fe0eb33a50b67f4bdd0036b709f131438ee77f1532d1beca36f641b703129` |
| macOS player smoke | 69 / 69, exit 0 | `PHASE_6_MACOS_SMOKE_TEST.txt`; `_backups/phase6_smoke_final4.log`; shutdown MemoryLeaks report noted in §14.1 |
| Phase 2 regression | 44 / 44 | `PHASE_6_PHASE2_REGRESSION.txt` |
| Phase 3 regression | 91 / 91 | `PHASE_6_PHASE3_REGRESSION.txt` |
| Phase 4 regression | 224 / 224 | `PHASE_6_PHASE4_REGRESSION.txt`; hashes match frozen values |
| Phase 5 regression | 148 / 148 | `PHASE_6_PHASE5_REGRESSION.txt`; hashes match frozen values |
| macOS build | Succeeded; 0 errors; 1 warning | `PHASE_6_BUILD_REPORT.json`, SHA-256 `13f5f5e5b7a83c8ce8029869c5aa451e8815ce22cb6ba041b51c067052b11c49` |

That is **822 recorded pass results** across the eight suites (154 + 63 + 29 +
69 + 44 + 91 + 224 + 148). They are different suites, not 822 independent
gameplay hours. The smoke test is scripted; it proves that the shipped build
loads, exercises the systems and saves/reloads, not that every route is fun or
clear to a human.

The smoke test covers the menu, island load, Phase 5 population retention,
starting kit, crash injury, M1 start, map/fog, all six panels, waypoint
distance, gathering, water use, the approved bandage craft, the version-2 save
payload, PlayerPrefs persistence, Continue, and a full reload with pack,
waypoint and survival restore. It uses the same fixed spawn view for the
gameplay capture and the performance sample.

## 13. Evidence

The canonical evidence index is
`Documentation/04_Audit/PHASE_6_EVIDENCE_INDEX.md`. It records:

- 8 real built-player captures at 1920×1080 with SHA-256 hashes;
- 11 editor composition renders at 1600×900 with hashes and capture notes;
- validation, test XML, build, warning and smoke hashes;
- the frozen Phase 4/5 preservation hashes;
- explicit non-evidence.

The main completion-report hash is written by the audit step after this file is
finalised; it is not self-referential inside the report.

## 14. Limitations and blockers

### 14.1 Phase 6 limits

- The art remains a stylised original procedural interpretation, not photoreal
  AAA parity. Phase 6 adds gameplay and authored props, not a new asset tier.
- Ultra is 34.1 FPS at 1920×1080 on the development Mac, below 60. 720p Ultra is
  34.4 FPS. No profiler capture identifies the exact bottleneck.
- Native 3840×2160 is selectable, but no 4K capture or performance profile was
  produced. No true-4K claim is made.
- No Windows build, Windows gameplay or RTX 5050 test was run.
- The build is x86_64 only. Unity warns that Intel macOS support is deprecated;
  this Intel Mac has no ARM64 player payload.
- M3–M6 are locked records, not playable missions.
- Only three recipes are craftable. Torch is blocked by the absence of fat, not
  by an approval problem.
- Fast travel is deliberately absent because no canon route network exists in
  the slice.
- No hunting, killing, looting, taming, breeding or population ecology exists.
- No physical controller was tested; controller support is a prepared public
  interface, not a verified binding set.
- The performance sample is a fixed spawn view, not a whole-island average.
- The final development-player log ends with a Unity PlayerConnection
  MemoryLeaks report (831,160 bytes; 831,160–831,340 bytes across the tier
  runs). It is a shutdown diagnostic, not an exception, and was not
  investigated.
- The emergency flare has no world light or map marker; its use currently
  returns a status message only, and the item description still promises the
  light and position marker.
- The smoke test is scripted and does not replace human play testing.

### 14.2 Project-level blockers

| Blocker | State |
|---|---|
| Official Fab Military Radio | `PAID_NOT_ACQUIRED`; owner approval required; no checkout, licence or download |
| Production Bible §A.6.2 correction | `PENDING_OWNER_APPROVAL`; not edited |
| Windows/RTX 5050 verification | Not available on this Mac |
| True-4K performance verification | Not available on this 1920×1080 machine |
| Photoreal AAA parity | Not achieved; Phase 5 art remains stylised |
| Final C01 | Phase 7 work; Phase 5 dependencies only partially ready |

## 15. Phase 7 status

Phase 7 has **not** been started. No Phase 7 scene, mission, character, faction,
location or system was created during Phase 6.

Phase 6 is ready for review as a playable southern-slice layer, with the
PARTIALLY COMPLETE verdict above. Phase 7 should not begin until the Phase 6
review accepts:

- the M1/M2-only mission scope and the locked M3–M6 records;
- the deliberate absence of fast travel and hunting;
- the stylised art baseline and the unverified 4K/Windows/RTX performance;
- the three-recipe crafting scope;
- the owner-approval blockers that remain outside this phase.
