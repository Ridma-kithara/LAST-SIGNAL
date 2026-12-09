# LAST SIGNAL — Phase 6 Future Systems Register

Status: forward-looking register after Phase 6.
Date: 2026-12-02.
Basis: `Island_Phase6.unity`,
SHA-256 `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc`.

This register records systems that are **not** implemented in Phase 6. Nothing
here is claimed as present. The current state and dependency are stated for each
row so a later phase can pick the work up without mistaking a record or a locked
menu entry for content.

Status vocabulary:

- **NOT STARTED** — no implementation exists.
- **LOCKED CONTENT** — a record exists and is visible, but the playable content
  does not.
- **FOUNDATION ONLY** — a supporting interface or data structure exists; the
  feature does not.
- **OMITTED BY CANON** — intentionally absent because canon does not author it.
- **BLOCKED** — external approval or hardware is required.

## 1. Story and mission content

| ID | System | Current state | Dependency / next step |
|---|---|---|---|
| F-01 | M3 **A PLACE TO BREATHE** playable | LOCKED CONTENT — canon title, location and four primary objectives recorded; not startable | Secure water/food, roof repair and rest set pieces; shelter state beyond the current rest point |
| F-02 | M4 **FOOTPRINTS IN THE SALT** playable | LOCKED CONTENT — title, location and summary only | Warden patrol, tracking route and northern approach geometry |
| F-03 | M5 **THE PEOPLE OF TIDELINE** playable | LOCKED CONTENT — title, location and summary only | Tideline camp population, Nuwan, water collector and trust progression |
| F-04 | M6 **THE FIRST RELAY** playable | LOCKED CONTENT — title, location and summary only | Relay cable splice, antenna alignment, Warden search and mission components |
| F-05 | Final C01 and the full story spine | NOT STARTED | Phase 7; Phase 5 dependencies only partially ready |
| F-06 | Dialogue, voice and named-character scenes | NOT STARTED | Cast, script, VO direction and recording budget; no new character was invented in Phase 6 |
| F-07 | Full-island geography beyond the southern slice | NOT STARTED | Terrain, POI, navigation and performance work for the northern/central island |
| F-08 | Radio narrative / official Fab Military Radio | BLOCKED — `PAID_NOT_ACQUIRED` | Owner purchase approval and licence |

## 2. Traversal and navigation

| ID | System | Current state | Dependency / next step |
|---|---|---|---|
| F-09 | Fast travel | OMITTED BY CANON — no route network authored in this slice | Canon route network and travel rules; do not invent nodes |
| F-10 | Pathfinding route line | FOUNDATION ONLY — straight-line distance/bearing and objective tracking exist | Navmesh/road graph, route cost and turn-by-turn HUD |
| F-11 | Map annotation / custom labels | NOT STARTED | Input for text/markers would need controller and localisation design |
| F-12 | Map marker categories beyond four | NOT STARTED | Canon POI taxonomy and icon set |
| F-13 | Compass customisation / minimap | NOT STARTED | UI design and performance budget; current compass is a fixed strip |
| F-14 | Boats, climbing, swimming traversal | NOT STARTED | Controller states, water volume rules, animation and level geometry |
| F-15 | Map reveal by vantage points / survey tools | NOT STARTED | Design rule; current reveal is walking proximity only |

## 3. Survival and crafting

| ID | System | Current state | Dependency / next step |
|---|---|---|---|
| F-16 | Torch crafting | NOT STARTED — item exists, recipe and use action do not | Fat item and a canon-supported source; no animal harvesting exists |
| F-17 | Hunting, field dressing and fat/loot | NOT STARTED | Canon permission, animal death model, carcass/loot and ethics review; Phase 6 deliberately has no kill loop |
| F-18 | Predation, breeding, migration and population ecology | NOT STARTED | Ecological simulation design and performance budget; Phase 5/6 wildlife is authored population, not ecology |
| F-19 | Boiling / purification beyond the filter | NOT STARTED | Campfire interaction, container state and water-safety rule |
| F-20 | Base building and shelter repair | NOT STARTED | M3 roof-repair design, build placement, persistence and nav impact |
| F-21 | Farming, fishing and long-term food production | NOT STARTED | Crop/fishing systems, season/time rules and economy |
| F-22 | Item durability and repair | NOT STARTED | Durability data, repair recipes and UI |
| F-23 | Equipment slots and armour | NOT STARTED | Equipment schema beyond belt/pack and a damage model that uses it |
| F-24 | Heat and rip-current hazards | FOUNDATION ONLY — enum values exist; no volume is placed | Authored hazard footprints, warning art and tuning |
| F-25 | Illness/infection deeper simulation | FOUNDATION ONLY — flags and cures exist | Disease stages, incubation, contamination sources and medical balance |
| F-26 | Sleep schedule, dreams and sanity/fear | NOT STARTED | Narrative design; Phase 5 horror remains environmental atmosphere |
| F-27 | Trading and economy | NOT STARTED | Tideline vendors, currency/barrier and canon approval |

## 4. Wildlife

| ID | System | Current state | Dependency / next step |
|---|---|---|---|
| F-28 | Hunting and stealth hunting | NOT STARTED | Canon approval, weapons/tools, animal death and loot; current wildlife is observation/flee/defence only |
| F-29 | Taming or companion animals | NOT STARTED | Design and animation sets; no canon companion is authored |
| F-30 | Wildlife damage/combat model beyond boar defence | FOUNDATION ONLY — 5.5 gore damage per 0.85 s | Full combat, weapon blocks, animal health and death |
| F-31 | Bird/butterfly observation minigame | NOT STARTED | Optional design; current observation is a hold-and-look rule |
| F-32 | Population persistence beyond authored agents | NOT STARTED | Spawn/despawn ecology and save schema for populations |

## 5. UI, accessibility and controls

| ID | System | Current state | Dependency / next step |
|---|---|---|---|
| F-33 | Controller bindings and glyphs | FOUNDATION ONLY — public panel methods and isolated input layer | Input System action map, glyph set, focus navigation and physical test |
| F-34 | Remapping and accessibility options | NOT STARTED — only UI scale and subtitles exist | Key/button remap, colour-blind palettes, text size beyond UI scale, audio cues and motion options |
| F-35 | 4K UI capture and layout verification | NOT STARTED | 4K display or offscreen capture; current evidence is 1080p |
| F-36 | Localisation | NOT STARTED — English strings are inline | String extraction, font coverage and translation budget |
| F-37 | Photo mode | NOT STARTED | Camera freeze, filters, UI hiding and save path |
| F-38 | Achievements / platform services | NOT STARTED | Platform SDK and achievement design |
| F-39 | Cloud saves / profiles | NOT STARTED — local three-slot saves only | Platform account integration and conflict policy |
| F-40 | Save-slot screenshots / playtime summaries | FOUNDATION ONLY — slot description shows date and minutes | Screenshot capture and richer metadata |

## 6. Presentation, performance and platform

| ID | System | Current state | Dependency / next step |
|---|---|---|---|
| F-41 | Photoreal art upgrade | NOT STARTED — Phase 5 stylised procedural art retained | New scanned/high-fidelity asset budget, shaders, lighting and art direction |
| F-42 | 60 FPS at 1080p Ultra on this Mac | NOT STARTED — 34.1 FPS measured | Profiler capture, shadow/CPU/geometry optimisation, or a target redefinition |
| F-43 | True-4K performance profile | NOT STARTED | 4K display/hardware and profiling |
| F-44 | Windows build and RTX 5050 verification | BLOCKED — not available on this Mac | Windows/RTX hardware and a Windows player build |
| F-45 | ARM64 macOS player | BLOCKED — Intel Mac has no ARM64 payload | Apple Silicon build machine and Unity ARM64 support |
| F-46 | Release/notarised macOS build | NOT STARTED — only a development x86_64 build exists | Signing identity, notarisation, release QA |
| F-47 | Console builds | NOT STARTED | Platform certification and controller work |
| F-48 | Multiplayer/co-op | NOT STARTED | Network architecture, authority model and scope decision |
| F-49 | Telemetry/analytics | NOT STARTED | Privacy policy, consent and event schema |
| F-50 | Full audio mix / dynamic music | FOUNDATION ONLY — Phase 5 ambience and species audio | Music system, mix states and VO integration |

## 7. Blocked project-level items

| Item | State | Dependency |
|---|---|---|
| Official Fab Military Radio | `PAID_NOT_ACQUIRED` | Owner purchase approval |
| Production Bible §A.6.2 correction | `PENDING_OWNER_APPROVAL` | Owner review and approval |
| Photoreal AAA parity | Not achieved | Art budget and production scope |
| Final C01 | Not started | Phase 7 and full story production |

## 8. What Phase 6 actually contains

To avoid ambiguity when this register is read later:

- playable M1 and M2 only;
- three recipes: bandage, splint, water filter;
- two placed hazard volumes;
- observation/flee/boar-defence wildlife, no hunting;
- flare use that returns a status message only, with no world light or map marker;
- 7 regions, 37 marker records, 128² fog, 6 waypoints, straight-line guidance;
- local three-slot version-2 saves with `.bak` recovery;
- keyboard/mouse UI with UI scale and resolution options;
- macOS x86_64 development build only.

Known open diagnostic: the development player's shutdown MemoryLeaks report
(831,160 bytes in the final run; 831,160–831,340 bytes across tier runs) is
unresolved.

Everything else in this register is future work, a locked record, a foundation,
an intentional canon omission or a blocker.
