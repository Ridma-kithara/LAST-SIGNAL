# LAST SIGNAL — Phase 6 Requirements Register

Status: Phase 6 implementation and audit register.
Date: 2026-12-02.
Project root: `/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL`.
Scene under test: `UnityProject/Assets/Scenes/Island_Phase6.unity`,
SHA-256 `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc`.
Frozen baselines:
`Island_Phase5.unity`
(SHA-256 `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141`)
and `Island_Phase4.unity`
(SHA-256 `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b`).

Status vocabulary:

- **PASS** — implemented and verified with the evidence named.
- **PASS WITH CONDITIONS** — implemented and verified, but the stated limit is
  part of the result.
- **PARTIAL** — a real implementation exists, but part of the requested scope is
  missing or unverified.
- **BLOCKED** — an external dependency prevents completion.
- **NOT STARTED** — deliberately deferred; not claimed.
- **OMITTED BY CANON** — intentionally absent because the Story Bible does not
  author the content; not a failure.

## 1. Governance and preservation

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| G-01 | Preserve Phase 4 work and canon | Phase 4 scene never opened for writing; Phase 6 is a separate copy. | Phase 4 SHA-256 matches the frozen report; validation G-01 checks | PASS |
| G-02 | Preserve Phase 5 work and the PARTIALLY COMPLETE verdict | Phase 5 scene and completion report untouched; Phase 6 copies Phase 5 bytes. | Phase 5 hashes match; `PHASE_5_COMPLETION_REPORT.md` unchanged | PASS |
| G-03 | Do not invent named characters, factions or locations | No new named story entity. Region and mission names come from Story Bible v1.5. | Mission/region tables; validation | PASS |
| G-04 | Do not alter canon mission order or wording | M1/M2 wording copied from §H.1; M3–M6 recorded and locked. | `MissionService.cs`; missions evidence | PASS |
| G-05 | Do not start Phase 7 | No Phase 7 scene, mission or system exists. | Repository inventory; report §15 | PASS |
| G-06 | Create a pre-change backup | `_backups/phase6_pre_20261202_115150.tar.gz`, 9.3 MB. | Archive exists | PASS |
| G-07 | Record asset provenance | All Phase 6 additions are project-generated primitives and URP Lit materials. No external asset was added. Phase 4/5 provenance is unchanged. | Completion report §2; material paths | PASS |
| G-08 | Avoid concurrent edits to shared scenes/config | Phase 6 is built by one editor pipeline from frozen bytes; shared build settings and menu are updated sequentially. | Builder; build settings; menu smoke check | PASS |
| G-09 | Official Fab Military Radio requires owner approval | Remains `PAID_NOT_ACQUIRED`; no checkout, licence or download. | Existing Phase 4 provenance/report | BLOCKED |
| G-10 | Production Bible §A.6.2 correction requires owner approval | Remains pending; not edited. | Correction proposal; report §14 | BLOCKED |
| G-11 | Do not claim Windows, RTX 5050 or true-4K testing | macOS x86_64 development player only; 4K is resolution support, not a measured profile. | Build report notes; smoke report §5 | PASS |
| G-12 | Use a versioned save without destroying Phase 4/5 records | Version 2 with version-1 migration and `.bak` recovery. | Validation save section; smoke reload | PASS |

## 2. Survival, health and recovery

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| S-01 | Health, stamina, hydration, calories, warmth and rest | Six 0–100 needs with authored drain/regen rates and HUD bars. | `PlayerSurvival.cs`; HUD capture; validation | PASS |
| S-02 | Bleeding, infection, fracture, illness and pain | Real flags with health/hydration/pain consequences and condition HUD line. | Survival tests; condition capture | PASS |
| S-03 | Stamina and exhaustion | Sprint drain 12/s, regen 8/s, exhaustion at 0 for 6 s, sprint lockout. | EditMode/PlayMode survival tests | PASS |
| S-04 | Environmental hazards | Wreck metal 0.35 damage/s + bleeding; cold stream exposure. Wet/night/cold exposure and fall damage also apply. | `SurvivalHazardVolume`; builder; survival tests | PASS WITH CONDITIONS — two placed volumes; Heat and RipCurrent enum values exist but no volume is authored |
| S-05 | Healing and medical consumables | Bandage, antiseptic, painkillers, splint, antibiotics, blanket and food/water effects. | `TryUse`; consumable tests; validation | PASS |
| S-06 | Resource gathering feeds survival | 29 finite nodes; water filter converts stream water to clean water. | Resource node tests; smoke gathering check | PASS |
| S-07 | Death and recovery | 2.2 s hold, respawn at last shelter, injuries cleared, resources kept. | `RespawnRoutine`; validation | PASS |
| S-08 | New-game crash injury | Health 82, bleeding, pain 28, reduced needs. | Smoke check "new record starts with the crash laceration" | PASS |
| S-09 | Shelter and rest | Dune bedroll advances 6 h and restores rest/warmth/health/stamina; shelter trigger blocks exposure. | Shelter tests; smoke shelter check | PASS |
| S-10 | Speed and sprint consequences | Load, pain, fracture, exhaustion and dehydration reduce speed; overload blocks sprint. | Inventory/survival tests | PASS |
| S-11 | Survival rules documented | Completion report §4 gives exact rates, thresholds and effects. | `PHASE_6_COMPLETION_REPORT.md` | PASS |
| S-12 | Survival HUD readable | Six labelled bars with numeric values and condition line at 1920×1080. | `phase6_build_gameplay.png` | PASS WITH CONDITIONS — 4K capture not produced |

## 3. Wildlife connection

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| W-01 | Detection responds to player state | `PlayerNoise.Level` feeds hearing; sprint, load, wetness and movement raise it. | `WildlifePlayerLink.UpdateNoise`; `WildlifeAgent` hearing | PASS |
| W-02 | Warning and defence | Boar warns inside `defendDistance × 2.4`, defends if the player stays inside `defendDistance`, then flees. Contact deals 5.5 damage per 0.85 s. | Agent state machine; defence link; tests | PASS WITH CONDITIONS — boar only; no combat or killing model |
| W-03 | Sound response | Existing call/flee audio remains; detection and flee transitions use species sound. | Audio sources; agent source | PASS |
| W-04 | Observation is a real act | Calm animal within 24 m, 32° cone, clear line of sight, held 1.2 s, records journal entry. | `Observe`; journal tests | PASS |
| W-05 | Habitat and activity retained | Phase 5 home territory, terrain sampling, diurnal/crepuscular/nocturnal windows and group alarm. | Phase 5 systems; smoke population checks | PASS |
| W-06 | No universal aggression or hunting | Only the boar has the authored warning profile. No kill, loot, carcass or hunting reward. | Profile data; report §8 | PASS |
| W-07 | Wildlife does not replace Phase 5 behaviour | Deer, macaques, birds, crabs, monitor lizards and butterflies keep flee/rest/fly behaviour. | `WildlifeAgent`; PlayMode tests | PASS |
| W-08 | Wildlife connection tested | Detection/noise, boar defence and observation are covered by Phase 6 tests. | EditMode/PlayMode XMLs | PASS |

## 4. Map, compass and navigation

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| M-01 | Open and close an interactive map | `M` toggles the map panel; `Esc` closes it; closing resumes play. | Smoke map checks; UI source | PASS |
| M-02 | Zoom, pan and reset | Mouse-wheel 1×–4×, drag pan with clamp, `R` reset. | `UpdateMapInteraction`; map capture | PASS |
| M-03 | Player position and heading | Player arrow moves and rotates with `PlayerHeading`; coordinates shown. | Map capture; map code | PASS |
| M-04 | Regions, coordinates, compass and legend | 7 regions, `X`/`Z`, region name, percent charted, mark count, compass and legend. | Map capture | PASS |
| M-05 | Markers and filters | 37 marker records; filter cycles All/Shelter/Landmark/Resource/Mission. | Map UI; validation ≥25 markers | PASS |
| M-06 | Fog of war and discovery | 128² mask, 26 m walking reveal, 22 m marker discovery, region entry discovery, persisted PNG. | Map tests; save validation | PASS |
| M-07 | Waypoints and route guidance | Up to 6 waypoints, click-to-set on charted ground, objective tracking, distance/bearing, compass marker. | Smoke waypoint check; map capture | PASS WITH CONDITIONS — straight-line guidance only, no pathfinding; objective tracking requires a charted marker |
| M-08 | Map matches playable geography | Survey generated from the same height field; coastline, stream, camp, bridge and relay align. | `BuildSurveyTexture`; overview render | PASS |
| M-09 | Fast travel | Not offered. | Map hint; report §6 | OMITTED BY CANON — no route network authored in this slice |
| M-10 | Map readable at 1080p/4K | 1080p capture reviewed; UI scale and resolution-independent layout. | `phase6_survey_map.png` | PASS WITH CONDITIONS — 4K layout not captured |
| M-11 | Map persistence | Fog, discovered regions/markers and waypoints are captured/restored. | Validation save section; smoke reload | PASS |

## 5. Inventory, items, crafting and storage

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| I-01 | Item definitions, categories, stacks, descriptions and icons | 31 items in 7 categories; stack caps, weights, descriptions, glyph/colour icons. | Validation 31 items; inventory capture | PASS |
| I-02 | Pickup and drop | Authored pickups and runtime drops use the same `ItemPickup`; drops are saved. | Pickup tests; smoke gathering | PASS |
| I-03 | Storage | Tideline crate with 12 slots; deposit/withdraw with capacity checks. | Storage tests; storage render | PASS |
| I-04 | Consumables | Medical, water, food and flare use paths; invalid uses are refused. | `TryUse`; consumable tests | PASS WITH CONDITIONS — flare use is a status message, not a world light or marker |
| I-05 | Approved crafting only | Bandage, splint and water filter; station and ingredient checks; output capacity check. | Validation 3 recipes; crafting tests; panel capture | PASS WITH CONDITIONS — torch is canon-approved but needs fat, which is not authored |
| I-06 | Inventory persistence | Pack, belt and storage captured and restored. | Smoke save reload; validation | PASS |
| I-07 | Weight and load | 40 kg capacity; four load tiers; speed and sprint penalties. | Inventory tests | PASS |
| I-08 | Starting kit | Bandage ×2, painkillers ×1, water ×1, space blanket ×1; multitool/flare are wreck pickups. | Smoke starting-kit check | PASS |
| I-09 | No unapproved recipe | Catalogue contains exactly 3 recipes; every ingredient/output resolves. | Validation | PASS |
| I-10 | Equipment/progression foundation | Belt slots, quest items, mission unlocks and mission progress are persisted. No separate equipment stat system is claimed. | Save tests | PASS WITH CONDITIONS — progression is mission/unlock based, not a skill tree |

## 6. HUD, panels and controls

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| U-01 | Compass, objective and waypoint HUD | Eight-point compass strip, numeric heading, objective card, waypoint marker/distance, region/clock, six vitals. | `phase6_build_gameplay.png` | PASS |
| U-02 | Readable at 1080p | Final HUD capture reviewed after fixing the condition-line and legacy-controls overlap. | Gameplay capture | PASS |
| U-03 | Readable at 4K | 3840×2160 is selectable; CanvasScaler is resolution-independent. | Settings capture/source | PASS WITH CONDITIONS — no 4K capture or playtest |
| U-04 | Adjustable UI scale | 0.75–1.5, persisted in PlayerPrefs and captured in save. | Smoke UI-scale check; settings capture | PASS |
| U-05 | Integrated map, inventory, crafting, missions, journal, collectibles, settings and save/load | Six tabs with shared frame, active-tab underline, footer hints and back/close affordances. | Seven panel captures | PASS |
| U-06 | Keyboard and mouse now | `M/I/C/J/L/Esc/F5`, map `R/F/T/X`, click/drag/scroll. | UI source; smoke panel checks | PASS |
| U-07 | Controller-ready | Public `OpenTab`, `Toggle*` methods; input isolated in `Phase6UI`. | UI source | PASS WITH CONDITIONS — no controller binding or physical test |
| U-08 | No gameplay content removed by quality | All four profiles keep the Ultra asset set. | `QualityTierController`; settings note | PASS |
| U-09 | No legacy HUD collision | Phase 4 controls line hidden in Phase 6; help line consolidated. | Final gameplay capture | PASS |
| U-10 | Panel evidence is real | Eight built-player captures at 1920×1080. | Evidence index | PASS |

## 7. Missions, journal and progression

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| C-01 | Approved missions only | M1/M2 wording from Story Bible v1.5 §H.1; M3–M6 recorded, not invented. | `MissionService.BuildDefinitions`; missions capture | PASS |
| C-02 | M1 playable | Auto-starts; beach, bandage and shelter objectives; optional flare, multitool and card. | PlayMode mission tests; smoke M1 check | PASS |
| C-03 | M2 playable | Unlocks after M1; return, Tidewatch, flight log and cargo pod; three optional beats. | Mission tests | PASS |
| C-04 | M3–M6 visibly locked | Displayed with canon titles/locations/summaries; not startable. | Missions capture; `IsPlayable` | PASS |
| C-05 | No mission order changes | M1 → M2 only; M2 completion does not unlock M3. | `Complete`; missions tests | PASS |
| C-06 | Map and navigation integration | Objective markers feed `TrackCurrentObjective` and the compass. | Map/mission code; smoke waypoint | PASS |
| C-07 | Journal | Wildlife, flora and lore entries with stable ids and restore. | Journal tests; journal capture | PASS |
| C-08 | Collectibles foundation | Canon quest items, lore objects and map discovery are persisted. No separate collection score is claimed. | Save tests; journal capture | PASS WITH CONDITIONS — collectibles are content objects, not a meta-collection system |
| C-09 | Mission persistence | Active mission, completed objectives/missions and unlocks are captured/restored. | Validation; smoke save reload | PASS |

## 8. Save, settings and compatibility

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| V-01 | Versioned save | `CurrentVersion = 2`, `OldestSupportedVersion = 1`. | `SaveGameService`; validation | PASS |
| V-02 | Persist transform, survival, inventory, resources, missions, tracking, map, waypoints, unlocks, settings and progression | Full `Phase6SaveState`; settings snapshot; mission unlocks; fog/waypoints; node/pickup state. | Validation save section; smoke reload | PASS |
| V-03 | Preserve Phase 4/5 saves | Version-1 migration; scene redirected; starting kit/M1 for a legacy record. | Migration tests | PASS |
| V-04 | Handle corruption | `.bak` fallback; non-finite/version rejection; `.corrupt-<timestamp>` quarantine. | Corrupt/backup tests | PASS |
| V-05 | Autosave and meaningful saves | 30 s autosave; rest, death, mission change, pause and quit saves. | `Phase6SaveController` | PASS |
| V-06 | Do not overwrite the rich save with legacy autosave | `PlayerAutoSave` disabled in Phase 6. | Validation check | PASS |
| V-07 | Do not save default state during load | Restore gate before autosave; save-on-start disabled. | Save controller; smoke reload | PASS |
| V-08 | Slot UI truthfulness | Continue/Load enabled only for readable slots; corrupt slots quarantined. | Menu smoke checks | PASS |
| V-09 | Settings persistence | PlayerPrefs owns live settings; save records a snapshot. Loading a slot does not overwrite global display settings. | Smoke PlayerPrefs checks; save validation | PASS WITH CONDITIONS — slot settings are a record, not a per-slot override |
| V-10 | Save tests | Version-2 payload, fog, waypoint, pack, survival and reload are covered. | EditMode/PlayMode/validation/smoke | PASS |

## 9. Quality, performance and rendering

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| Q-01 | Ultra/High/Medium/Low profiles | Four profiles varying render scale, MSAA, shadows, cascades, shadow map, LOD bias, mip limit and target FPS. | `QualityTierController`; tier measurements | PASS |
| Q-02 | Profiles do not remove gameplay content | Same scene and Ultra asset set at every tier. | Settings note; source | PASS |
| Q-03 | Native 3840×2160 support | Resolution option and resolution-independent UI. | Settings capture | PASS WITH CONDITIONS — selectable, not captured or performance-tested |
| Q-04 | Photoreal visual target | Phase 5 stylised procedural art retained; Phase 6 adds authored props only. | Evidence renders | PARTIAL — no photoreal upgrade |
| Q-05 | 60 FPS target | Low 64.7, Medium 58.7, High 45.5, Ultra 34.1 FPS at 1080p. | Smoke report §2 | PARTIAL — Medium, High and Ultra below 60 |
| Q-06 | Investigate Phase 5 32.3 FPS | Re-measured at 34.1 FPS; 720p Ultra 34.4 FPS shows a non-pixel-bound limit. No profiler capture, so no root-cause claim. | Smoke report §2 | PASS WITH CONDITIONS — measured, not profiled |
| Q-07 | Audit all 21 macOS build warnings | Final build has 1 warning, the accepted x86_64 deprecation. Collision warnings cleared. | `PHASE_6_BUILD_WARNINGS.txt` | PASS WITH CONDITIONS — one accepted architecture warning |
| Q-08 | No asset-quality downgrade for Mac FPS | Quality profiles change budget, not assets; Ultra reference preserved. | Source; captures | PASS |
| Q-09 | Editor workflow | One-command scene rebuild; runtime content fallback; headless validation/tests/smoke. | Builder; reports | PASS |
| Q-10 | Windows/RTX 5050 verification | Not available on this Mac. | Build report notes | NOT STARTED — external hardware |
| Q-11 | True-4K performance | Not measured. | Evidence index §5 | NOT STARTED — display/hardware limit |

## 10. Verification and evidence

| ID | Requirement | Implementation | Evidence | Status |
|---|---|---|---|---|
| T-01 | Phase 6 acceptance validation | 154 checks. | `PHASE_6_VALIDATION_REPORT.txt` — 154/154 | PASS |
| T-02 | EditMode tests | 63 tests. | `PHASE_6_EDITMODE_TEST_RESULTS.xml` — 63/63 | PASS |
| T-03 | PlayMode tests | 29 tests. | `PHASE_6_PLAYMODE_TEST_RESULTS.xml` — 29/29 | PASS |
| T-04 | macOS player smoke test | 69 checks, real built player, exit 0. | `PHASE_6_MACOS_SMOKE_TEST.txt`; final log | PASS WITH CONDITIONS — development player logs an ~831 KB shutdown MemoryLeaks report, not investigated |
| T-05 | Phase 2/3/4/5 regressions | All re-run after Phase 6. | 44/44, 91/91, 224/224, 148/148; hashes match | PASS |
| T-06 | Real screenshots and evidence | 8 player captures, 11 editor renders, XML/JSON/text reports. | `PHASE_6_EVIDENCE_INDEX.md` | PASS |
| T-07 | No fabricated captures | Every image is generated by the named tool; hashes recorded. | Evidence index | PASS |
| T-08 | Honest machine caveat | No Windows/RTX/true-4K claim; 34.1 FPS reported as below target. | Report §1/§11/§14 | PASS |
| T-09 | Human playtest | Not performed. | — | NOT STARTED |
| T-10 | Physical controller test | Not performed. | — | NOT STARTED |
| T-11 | 4K capture/readability test | Not performed. | — | NOT STARTED |

## 11. Result summary

- Phase 6 validation: **154 / 154 passed**.
- Phase 6 EditMode: **63 / 63 passed**.
- Phase 6 PlayMode: **29 / 29 passed**.
- macOS player smoke: **69 / 69 passed**, exit 0.
- Regressions: Phase 2 **44 / 44**, Phase 3 **91 / 91**, Phase 4 **224 / 224**,
  Phase 5 **148 / 148**.
- Total recorded pass results: **822** across eight suites.
- Build: **0 errors, 1 accepted warning**; 735,435,865 bytes; macOS x86_64
  development.
- Performance: **34.1 FPS at 1920×1080 Ultra**, below 60; 720p Ultra 34.4 FPS.
- The phase is **PARTIALLY COMPLETE** because the photoreal target, 60 FPS
  target, true-4K/Windows/RTX verification, physical controller test and full
  M3–M6 content are not present. Those limits are not hidden behind the pass
  counts.
