# LAST SIGNAL — Future Systems Register

Status: living register, Phase 5 snapshot (2026-12-02).
Purpose: record every player-facing or production system that is **not** part of
the Phase 5 deliverable, so future work is not mistaken for implemented scope.

Status vocabulary: **IMPLEMENTED**, **PARTIAL**, **NOT STARTED**, **BLOCKED**.

## 1. Presentation and navigation

| System | Current state | Phase 5 touchpoint | Future work | Owner phase | Status |
|---|---|---|---|---|---|
| World map | No map UI or map data | Island terrain and canon region names exist | Surveyed map, region polygons, landmark pins, map legend | Phase 6+ | NOT STARTED |
| Fog of war | None | None | Discovery mask, per-region reveal, save integration | Phase 6+ | NOT STARTED |
| Compass / bearing HUD | None | Camera and player transforms exist | Bearing strip, landmark markers, off-screen indicators | Phase 6+ | NOT STARTED |
| Objective / mission HUD | None | None | Objective stack, distance, radio callouts | Phase 6+ | NOT STARTED |
| Interaction HUD | Prompt HUD and marker exist | Used by Phase 4 crates, cables, bridge | Context actions, hold progress, multi-choice prompts | Phase 4 baseline | PARTIAL |
| Pause menu | Main menu and settings exist | None | Pause, resume, settings, quit-to-menu, confirmations | Phase 6+ | PARTIAL |
| Main menu / boot flow | Implemented Phase 4 | None | Final art, build metadata, continue flow | Phase 4 baseline | IMPLEMENTED |
| Settings | Implemented Phase 4 | Quality tiers | Key rebinding, audio mix, subtitle size, colour-blind options | Phase 6+ | PARTIAL |
| Photo mode | None | Rich vegetation, wildlife and lighting | Free camera, FOV, exposure, hide HUD, gallery | Phase 7+ | NOT STARTED |
| Accessibility | Basic settings only | None | Remapping, subtitles, captions, motion reduction, high-contrast prompts | Phase 6+ | NOT STARTED |
| Localisation | English only | None | String tables, font coverage, RTL layout, audio localisation | Phase 7+ | NOT STARTED |

## 2. Travel and world state

| System | Current state | Phase 5 touchpoint | Future work | Owner phase | Status |
|---|---|---|---|---|---|
| Fast travel | None | Trail, bridge, relay plateau, coast | Unlockable trailheads, funicular, skiff routes; travel cost and time advance | Phase 6+ | NOT STARTED |
| Save / load | `SaveGameService` and `PlayerAutoSave` exist | Clock and weather expose setter hooks | Persist time, weather, wildlife, quests, inventory, discovered map | Phase 6+ | PARTIAL |
| World time persistence | Clock is runtime-only | `IslandTimeOfDay.SetHour` / `AdvanceHours` | Save/load hour, paused state, day count | Phase 6+ | PARTIAL |
| Weather persistence | Weather is runtime-only | `IslandWeather.SetWeather` | Save/load storm, wetness, wind seed | Phase 6+ | PARTIAL |
| Wildlife persistence | Runtime population only | `WildlifeManager`, `WildlifeAgent` | Population state, culling, respawn, save policy | Phase 6+ | PARTIAL |
| Region discovery | None | Canon region names in design docs | Discovery events, map reveal, journal entries | Phase 6+ | NOT STARTED |
| Swimming / boats | None | Ocean and stream exist | Swim state, drowning, skiff handling, coastal routes | Phase 6+ | NOT STARTED |
| Climbing / traversal | Basic slope limit and jump | Terrain and cliffs exist | Climb volumes, ladders, ropes, stamina | Phase 6+ | NOT STARTED |
| Falling / rescue | `PlayerSafetyNet` exists | Used in Phase 4 | Fall damage, rescue fade, checkpoint return | Phase 4 baseline | PARTIAL |

## 3. Interaction and progression

| System | Current state | Phase 5 touchpoint | Future work | Owner phase | Status |
|---|---|---|---|---|---|
| Inventory | Carry-one interaction only | Crates and carry anchor | Grid/weight inventory, quick slots, examine | Phase 6+ | NOT STARTED |
| Crafting / repair | None | Radio and cable interactables | Recipes, repair minigames, component tiers | Phase 6+ | NOT STARTED |
| Quest / mission state | None | Canon mission list exists in Story Bible | Mission graph, objectives, fail/retry, rewards | Phase 6+ | NOT STARTED |
| Dialogue | None | None | Dialogue graph, portraits, radio voice, barks | Phase 6+ | NOT STARTED |
| Radio / comms | Field radio prop and interaction exist | Phase 4 radio asset | Tuning, signal minigame, narrative calls, frequency log | Phase 6+ | PARTIAL |
| Journal / codex | None | Species and vegetation metadata exist | Bestiary, flora codex, lore entries | Phase 6+ | NOT STARTED |
| Player health / fear | None | Horror zones exist | Health, injury, fear/sanity rules (if canon-approved) | Phase 6+ | NOT STARTED |
| Combat | None | None | Melee/ranged, stealth, enemy reactions | Phase 6+ | NOT STARTED |
| NPC / human AI | None | Rowan only | Wardens, settlers, pathfinding, schedules, dialogue | Phase 6+ | NOT STARTED |
| Scripted horror events | None | Five dread zones | Event director, triggers, stalker, hallucinations | Phase 6+ | NOT STARTED |

## 4. World simulation

| System | Current state | Phase 5 touchpoint | Future work | Owner phase | Status |
|---|---|---|---|---|---|
| Vegetation growth / damage | Static authored instances | 12 species, LODs, wind/wetness | Growth stages, clearing, fire, regrowth | Phase 7+ | NOT STARTED |
| Wildlife ecology | Local state machine | 8 species, groups, day/night | Predation, breeding, population balance, migration | Phase 7+ | NOT STARTED |
| Ambient events | Beds and one-shots | Ambience director | Bird flocks, weather events, distant calls, scripted quiet windows | Phase 7+ | NOT STARTED |
| Tide / ocean simulation | Stylised water shader | Ocean surface | Tide schedule, shoreline wetness, boat depth | Phase 7+ | NOT STARTED |
| Erosion / terrain deformation | None | Terrain height field | Runtime deformation, footprints, mud | Phase 7+ | NOT STARTED |

## 5. Technical and production

| System | Current state | Phase 5 touchpoint | Future work | Owner phase | Status |
|---|---|---|---|---|---|
| Quality tiers | Four Phase 4 profiles | Ultra is the reference profile | Per-platform matrix, dynamic resolution, upscaling | Phase 6+ | PARTIAL |
| Native 4K output | Output-resolution support only | 3840×2160 capture path exists | True-4K performance profile on target hardware | Final Windows verification | BLOCKED |
| Windows / RTX 5050 verification | Not run | macOS editor and player only | Windows build, driver validation, frame-time capture | Final Windows verification | BLOCKED |
| Texture streaming | Phase 4 streaming budget | Phase 5 1K/2K maps | Budget per tier, memory capture, mip bias tests | Phase 6+ | PARTIAL |
| GPU instancing | Enabled on Phase 5 materials | Joined vegetation meshes | Verify on Windows, measure draw calls and GPU time | Phase 6+ | PARTIAL |
| Occlusion culling | Phase 4 Umbra artifact | Phase 5 scene rebuilt | Re-bake, validate, measure | Phase 6+ | PARTIAL |
| Telemetry / diagnostics | Validation and logs | Phase 5 validation report | Runtime telemetry, crash reporting, opt-in consent | Phase 7+ | NOT STARTED |
| Modding / data authoring | ScriptableObjects and JSON registers | Species and vegetation registers | Public schema, validation tool, mod load order | Phase 7+ | NOT STARTED |
| Build pipeline | macOS and Windows development builds proven in Phase 4 | Phase 5 scene added to build settings | Signed release builds, installer, notarisation | Phase 7+ | PARTIAL |
| Automated visual regression | Editor capture tool | `Phase5Evidence` | Deterministic camera set, image diff thresholds | Phase 6+ | PARTIAL |

## 6. Dependencies and blockers

1. **Official Fab Military Radio** — `PAID_NOT_ACQUIRED`; owner approval required
   before purchase or licence acceptance.
2. **Production Bible §A.6.2 correction** — pending owner approval; not edited.
3. **Windows / RTX 5050 / true-4K profiling** — unavailable on this macOS
   development machine; belongs to final Windows verification.
4. **Full-island geography** — Phase 4/5 model the southern slice. Canon regions
   such as Cinder Ridge must be re-sited when the full island is built.
5. **Photoreal art parity** — current Phase 5 art is an original stylised
   procedural interpretation. Photoreal scanning, grooming and facial rigs are
   future production work, not a Phase 5 claim.
6. **Final C01 cinematic** — scheduled Phase 7; Phase 5 character/score
   dependencies are only partially ready.

## 7. Rule for future updates

When a system moves from NOT STARTED to PARTIAL or IMPLEMENTED, update this
register, add a test or validation check, and record the evidence path. Do not
mark a system implemented because a placeholder component exists.
