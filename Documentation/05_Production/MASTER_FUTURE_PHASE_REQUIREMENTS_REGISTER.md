# LAST SIGNAL — MASTER FUTURE PHASE REQUIREMENTS REGISTER

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MASTER-FUT-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | ACTIVE — ALL REQUIREMENTS ALLOCATED; NO PHASE 7 WORK STARTED |
| Scope | Every non-verified requirement (293), allocated to a future phase, owner decision or evidence-acquisition task with priority, dependencies, rationale, acceptance criteria, required evidence and tests. |
| Authority | This document is an audit/planning record. It does not edit the Story Bible v1.5, Production Bible v1.3, frozen Phase 4/5 assets or the Phase 6 completion report/verdict. |
| Purpose | Turn the audit gaps into an executable, traceable production plan without starting Phase 7 or changing the current project. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only audit boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/` and
> `Documentation/05_Production/`. Phase 7 work has not started.

## 1. Allocation summary

This register contains every requirement that is not `VERIFIED_COMPLETE`: **293**
of **329**. The 36 verified requirements are closed and are not repeated
here. No Phase 7 work has started; this is a plan, not a progress claim.

| Phase | Name | P0 | P1 | P2 | Total |
|---|---|---:|---:|---:|---:|
| 7A | Phase 7A — Canon Foundation | 23 | 11 | 11 | 45 |
| 7B | Phase 7B — Campaign, Narrative and Cinematics | 66 | 20 | 1 | 87 |
| 7C | Phase 7C — Gameplay Systems | 11 | 38 | 15 | 64 |
| 8A | Phase 8A — Character, Wildlife and Prop Art | 7 | 10 | 2 | 19 |
| 8B | Phase 8B — Environment, Lighting and VFX | 6 | 6 | 0 | 12 |
| 8C | Phase 8C — Animation, Audio and Cinematic Polish | 2 | 9 | 1 | 12 |
| 9 | Phase 9 — Technical, Performance and Accessibility | 19 | 18 | 4 | 41 |
| 10 | Phase 10 — Final Verification and Release | 3 | 3 | 1 | 7 |
| OWNER | Owner Decision and Owner-Gated Queue | 5 | 0 | 0 | 5 |
| EVIDENCE | Evidence Acquisition Queue | 0 | 1 | 0 | 1 |
| **Total** | | **142** | **116** | **35** | **293** |

### 1.1 Status of the outstanding set

| Status | Count |
|---|---:|
| `PARTIALLY_IMPLEMENTED` | 100 |
| `NOT_IMPLEMENTED` | 159 |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 |
| `BLOCKED` | 4 |
| `REQUIRES_OWNER_APPROVAL` | 3 |
| `SOURCE_NOT_AVAILABLE` | 1 |
| **Total outstanding** | **293** |

### 1.2 Phase rules

1. A phase starts only when its P0 dependencies are closed and the owner has
   signed any scope decision that changes canon.
2. A requirement moves to `VERIFIED_COMPLETE` only with the acceptance evidence
   and test listed against it. Code authorship alone is not closure.
3. Visual work does not start on a system that is functionally absent. Build the
   system first, then art-direct it.
4. Blocked items are not silently dropped. They stay in the phase with a named
   blocker and an owner/evidence action.
5. Phase 10 cannot pass while any P0 requirement is open or any `BLOCKED` item
   lacks a signed exception.

## 2. Critical path

```text
Owner decisions (GOV-09/10/11/13)
        |
        v
Phase 7A  Canon foundation: data, characters, factions, world, equipment,
          wildlife roster, dialogue framework, official assets
        |
        +-----------------------------+
        v                             v
Phase 7B  Campaign                Phase 7C  Systems
M1-M30 + D12, cinematics,         combat, stealth, AI, traversal,
endings, narrative                economy, schedules, UI feedback
        |                             |
        +-------------+---------------+
                      v
Phase 8A  Character/wildlife/prop art
Phase 8B  Environment/lighting/water/VFX
Phase 8C  Animation/audio/cinematics
                      |
                      v
Phase 9  Performance, platform, input, accessibility
                      |
                      v
Phase 10 Final verification, Windows/4K/controller evidence, release candidate
```

Phase 7B and 7C can run in parallel after 7A, but missions that depend on combat
or stealth cannot be accepted until the relevant 7C system is verified. Phase 8
can start on assets that are already final in 7A/7B, but not on content that is
still being reworked. Phase 9 is not a cleanup phase: accessibility and input
architecture must be built into 7C/8C, not retrofitted at the end.


## Phase 7A — Canon Foundation (45)

Build the canon foundation the campaign needs: data-driven content architecture, all named characters and factions, the canon-scale or formally descoped world, equipment, wildlife roster, dialogue framework, lore and the official assets.

**Exit criteria.** All P0 items in this phase are `VERIFIED_COMPLETE`; every P1 item is either complete or has a signed deferral; every blocked item has an owner/evidence action. Phase total: 45 requirements.


### P0 — 23 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| GOV-08 | Three free official Fab assets are acquired, verified and integrated into gameplay | `PARTIALLY_IMPLEMENTED` | GOV-11 | Acquisition and prefab hardening are verified; gameplay integration is not. The playable slice uses generated substitutes, not the official prefabs. | Each official prefab is placed in at least one playable scene, exercised by an interaction or mission, and captured in the built player. | Wooden Crate, Power Cable and Bridge have `ACQUIRED_AND_VERIFIED` provenance, hashes and hardened wrapper prefabs (`PROV_Wooden_Crate`, `PROV_Power_Cable`, `PROV_Bridge`; Phase 1 completion report; Phase 3 91/91 validation). All four wrapper GUIDs resolve only in `AssetVerification.unity`; none appear in `Island_Phase4/5/6` or `MainMenu`, and no runtime script instantiates them. | Scene GUID reference check, PlayMode interaction test and built-player capture. |
| STO-05 | Six factions exist as world actors (Driftward, Warden Corps, Harrow Salvage, Hollow Choir, Meridian Remnants, PSN) | `NOT_IMPLEMENTED` | CHR-08,ENV-07,ENM-01 | Factions are lore-only; no world presence or social simulation. | Each faction has a presence, at least one named representative, territory and a trust path. | No faction actor, HQ, patrol, trader, dialogue or trust state exists. Only names in canon/reference text and one `Warden ration` item. | Faction presence scene checks, dialogue tests and trust-state tests. |
| STO-06 | Named cast arcs, relationships and outcomes are dramatised | `PARTIALLY_IMPLEMENTED` | CHR-08,CHR-21 | 13 named characters and the four supporting cast are absent; no relationship or outcome state. | Every named character is encounterable and their canon arc/outcome is represented. | Rowan exists as a playable model; no other named character has a model, dialogue or scene. Relationship matrix is documentation-only. | Character encounter matrix and dialogue/outcome tests. |
| STO-07 | Branching dialogue, player choices and consequences are implemented | `NOT_IMPLEMENTED` | UAC-11,STO-10 | No social or narrative choice layer. | Dialogue and choices are data-driven, recorded in save, and affect trust/outcomes. | No dialogue system, choice UI, consequence flag or relationship state exists; settings has a subtitle toggle with no consumer. | Dialogue runner tests, save round-trip and branch-route tests. |
| CHR-08 | Noor Hale character model, rig and scenes | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | Noor is modelled, rigged, animated, voiced and encounterable in her canon scenes. | No Noor mesh, prefab, animation controller, dialogue or scene object exists. | Character encounter test and capture. |
| CHR-09 | Marguerite Ostrander character model, rig and scenes | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | Ostrander is modelled, rigged, voiced and encounterable in her canon scenes. | No Ostrander mesh, prefab, dialogue or scene object exists. | Character encounter test and capture. |
| CHR-10 | Captain Lucan Strand character model, rig and scenes | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | Strand is modelled, rigged, voiced and encounterable in his canon scenes. | No Strand mesh, prefab, dialogue or scene object exists. | Character encounter test and capture. |
| CHR-11 | Vanya “Kestrel” Rook character model, rig and scenes | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | Kestrel is modelled, rigged, voiced and encounterable in her canon scenes. | No Kestrel mesh, prefab, dialogue or scene object exists. | Character encounter test and capture. |
| CHR-12 | Captain Idris Maren body/scene presence | `NOT_IMPLEMENTED` | CHR-02,MIS-02 | Named character absent; the M2 body/cockpit beat is not staged. | Maren's body and cockpit scene are staged with the canon dignity and evidence. | Only `Maren's flight log` item text exists; no Maren body, cockpit scene or voice recording. | M2 scene capture and asset check. |
| CHR-13 | Nuwan Karunaratne character model, rig and scenes | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | Nuwan is modelled, rigged, voiced and encounterable in Tideline. | No Nuwan mesh, prefab, dialogue or scene object exists. | Character encounter test and capture. |
| CHR-14 | Isha Wren character model, rig and scenes | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | Isha is modelled, rigged, voiced and encounterable in her canon scenes. | No Isha mesh, prefab, dialogue or scene object exists. | Character encounter test and capture. |
| CHR-15 | Elan Ward / The Cantor character model, rig and scenes | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | The Cantor is modelled, robed/masked, voiced and encounterable in the Hollows. | No Cantor mesh, robe/mask, prefab, dialogue or scene object exists. | Character encounter test and capture. |
| CHR-22 | NPC dialogue, voice and barks are implemented | `NOT_IMPLEMENTED` | UAC-11,STO-07 | No spoken or written NPC dialogue. | Dialogue is authored, voiced where required, subtitled and recorded in save. | No dialogue runner, voice clips, lips sync or subtitle consumer exists; `Subtitles` is persisted but unused. | Dialogue runner test, subtitle coverage test and audio capture. |
| ENM-12 | Enemy visual assets, rigs and modular kits are authored | `NOT_IMPLEMENTED` | CHR-02 | Enemy art absent. | Faction-specific modular enemies and weapons meet the G.3/G.6 budgets. | No enemy mesh, rig, armour kit or weapon model exists. | Asset inventory and turnaround review. |
| TUL-02 | Tidewatch exists as a map/scan/decode device | `PARTIALLY_IMPLEMENTED` | UAC-05 | No device model, scan, decode, battery or pouch interaction. | Tidewatch performs map, scan and decode as a physical device. | `tidewatch` is an M2 quest item and the map UI is separate; no device model, scan, decode, battery or pouch interaction. | Device interaction test. |
| TUL-13 | Official wooden crate is used in gameplay | `PARTIALLY_IMPLEMENTED` | GOV-08 | Prefab is not placed in a playable scene; only AssetVerification uses it. | Crate is placed, searchable and save-aware in a playable scene. | Hardened `PRP_Crate_Wooden_A` prefab and `Search crate` interaction exist only in `AssetVerification.unity`; no playable-scene placement. | Scene GUID check and search test. |
| TUL-14 | Official power cable is used in gameplay | `PARTIALLY_IMPLEMENTED` | GOV-08 | Prefab is not placed in a playable scene; only AssetVerification uses it. | Cable is placed, spliced and save-aware in a playable scene. | Hardened `PRP_Cable_Power_A` prefab and `Splice cable` interaction exist only in `AssetVerification.unity`; no playable-scene placement. | Scene GUID check and splice test. |
| TUL-15 | Official bridge is used in gameplay | `PARTIALLY_IMPLEMENTED` | GOV-08 | Prefab is not placed in a playable scene; only AssetVerification uses it. | Bridge is placed, traversable and weight-tested in a playable scene. | Hardened `STR_Bridge_Kakoyto_A` prefab exists only in `AssetVerification.unity`; no playable-scene placement or traversal test. | Traversal test and capture. |
| MIS-32 | Mission content is data-driven, not hard-coded | `PARTIALLY_IMPLEMENTED` | TEC-01 | Violates Production Bible §L.0 data-over-code principle; 25 missions have no definition at all. | Missions, objectives, triggers, dialogue and rewards are data assets editable without code. | M1–M6 are built in `MissionService.BuildDefinitions()` C# code; only objectives are serialisable. No `Data/Missions` assets, dialogue assets or encounter data exist. | Data-asset schema validation and a mission authored without a code change. |
| UAC-11 | Dialogue interface with choices, speaker names and subtitles is implemented | `NOT_IMPLEMENTED` | CHR-22 | Dialogue layer absent. | Dialogue UI presents speaker, text, choices and accessible subtitles. | No dialogue panel, choice list, speaker name, subtitle renderer or history exists; the `Subtitles` toggle has no consumer. | Dialogue UI test and subtitle capture. |
| TEC-01 | Missions, dialogue, items, enemies and frames are data assets, not hard-coded classes | `PARTIALLY_IMPLEMENTED` | MIS-32 | Only part of the data-over-code principle is met. | All content types are data assets with schemas and validation. | Items and recipes are `ScriptableObject` catalogs; missions M1–M6 are hard-coded in `MissionService`; no dialogue, enemy, encounter or frame data assets exist. | Data-asset schema test and content-authoring trial. |
| TEC-03 | Scenes are places, not features; region scenes load additively | `PARTIALLY_IMPLEMENTED` | ENV-01 | Scene architecture does not match §L.1.1. | Bootstrap, menu and region scenes load additively with clean state boundaries. | Five authored scenes exist; `Island_Phase6` is one compressed slice with all systems, not region scenes; no additive loader or bootstrap scene. | Scene-load test and state-reset test. |
| TEC-04 | Save schema stores every choice that matters | `PARTIALLY_IMPLEMENTED` | MIS-33 | Save is broad for the slice but cannot represent the campaign. | Every persistent choice, relationship, ending gate and world state is in the schema. | Version-2 save stores survival, inventory, missions M1/M2, world map, resources, storage, settings and position. No dialogue, faction trust, endings, NPC state or cinematic state. | Save round-trip test for every schema field. |

### P1 — 11 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| STO-15 | Lore documents, letters, manifests and readable evidence are implemented | `PARTIALLY_IMPLEMENTED` | SUR-22,MIS-02 | Only a small subset of canon documents exists. | All canon evidence documents are readable, collectible and journal-linked. | `flight_log`, `safety_card`, `tide_keeper_rubbing`, `camp_map`, `beacon`, `first_aid_kit`; lore inspectables and journal. No Noor letter, Lantern Pages, manifest, maintenance log or Ledger evidence. | Document inventory test and journal capture. |
| CHR-16 | Old Pell character model, rig and scenes | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | Pell is modelled, rigged, voiced and encounterable on the Greenroof rim. | No Pell mesh, prefab, dialogue or scene object exists. | Character encounter test and capture. |
| CHR-18 | Miri Tal character model, rig and scenes | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | Miri is modelled, rigged, voiced and encounterable in Tideline. | No Miri mesh, prefab, dialogue or scene object exists. | Character encounter test and capture. |
| WLD-01 | Feral goat is implemented with idle/graze/walk/run/die and flee behaviour | `NOT_IMPLEMENTED` | WLD-07 | Canon species absent. | Goat is modelled, animated, flees, can be cornered for food and is placed in its habitat. | No feral goat mesh, rig, animation or profile exists; the 8-species Phase 5 set does not include a goat. | Species profile test, behaviour test and capture. |
| WLD-02 | Wild boar is implemented with territorial charge, root and death behaviour | `PARTIALLY_IMPLEMENTED` | WLD-08,WLD-09 | Boar exists and defends, but the full territorial/charge/death set is incomplete. | Boar has root, charge, die and food yield, with charge telegraph and counterplay. | `ANI_WildBoar_A` exists: 958 tris, 19 bones, actions Eat/Flee/Graze/Idle/Look/Run/Walk; contact defence deals 5.5 damage every 0.85 s. No root, charge or die action; no hunting reward. | Behaviour test and animation inventory. |
| TUL-01 | Multitool exists with pry/cut/screw functions and a first-person model | `PARTIALLY_IMPLEMENTED` | TUL-20 | No first-person model, condition state or pry/cut/screw interaction. | Multitool performs its canon functions with a visible model. | A `multitool` quest item is recoverable in M1; no first-person model, condition state or pry/cut/screw interaction. | Tool interaction test and capture. |
| TUL-03 | Field Cutter exists with brush/Hum Zone cutting | `NOT_IMPLEMENTED` | MIS-07 | No Field Cutter item, mesh, fuel, blade or brush-clearing interaction. | Cutter clears Hum Zones and consumes fuel. | No Field Cutter item, mesh, fuel, blade or brush-clearing interaction exists. | Cutter/fuel/Hum Zone test. |
| TUL-05 | Tuning fork exists for resonance puzzles | `NOT_IMPLEMENTED` | UAC-11 | No tuning fork item, resonance target, audio cue or frame interaction. | Tuning fork drives the canon resonance puzzles. | No tuning fork item, resonance target, audio cue or frame interaction exists. | Resonance puzzle test. |
| TUL-06 | Splice kit exists for cable repair | `PARTIALLY_IMPLEMENTED` | TUL-14 | No splice-kit consumable, repair condition or gameplay relay use. | Splice kit repairs cables with a consumable and condition cost. | A `Splice cable` prompt and cable repair interaction exist in the Phase 3 verification scene; no splice-kit consumable, repair condition or gameplay relay use. | Cable repair test. |
| TEC-02 | A single typed event bus decouples systems | `PARTIALLY_IMPLEMENTED` | TEC-01 | Eventing is ad hoc and coupled. | A typed event bus carries cross-system events with tests. | Systems expose C# events (`MissionService.Changed`, `PlayerInventory.ItemAdded`, etc.) and direct references; no central typed event bus exists. | Event-bus unit tests and dependency audit. |
| TEC-06 | Folder structure matches §L.1.1 | `PARTIALLY_IMPLEMENTED` | TEC-01 | Structure is a slice subset. | Folder tree and assembly boundaries match §L.1.1. | `Assets/_Project` has Art, Audio, Data, Prefabs, Scenes, Scripts and Settings; missing Data/Missions, Dialogue, Enemies, Encounters, Frames, Weather, Difficulty and the region scene set. | Folder audit. |

### P2 — 11 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| CHR-17 | Lieutenant Soren Vask character model, rig and scenes | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | Vask is modelled, rigged, voiced and encounterable in Warden content. | No Vask mesh, prefab, dialogue or scene object exists. | Character encounter test and capture. |
| CHR-19 | Halden “Hal” Pike character model, rig and scenes | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | Hal is modelled, rigged, voiced and encounterable in Harrow content. | No Hal mesh, prefab, dialogue or scene object exists. | Character encounter test and capture. |
| CHR-20 | Dr. Emilia Rusk recording/body presence | `NOT_IMPLEMENTED` | CHR-02 | Named character absent. | Rusk's recording and remains are staged in Vault 9/Ledger content. | No Rusk model or recording exists; only canon text references her. | Scene capture and audio playback test. |
| CHR-21 | Four supporting cast members are present | `NOT_IMPLEMENTED` | CHR-02 | Supporting cast absent. | All four supporting cast are cast, placed and voiced where canon requires. | No supporting-cast model, nameplate, dialogue or scene object exists. | Cast inventory test and capture. |
| WLD-03 | Reef eel is implemented with swim/strike and night water bite | `NOT_IMPLEMENTED` | WLD-07,ENV-26 | Canon species absent. | Eel swims, strikes in water at night and can be avoided. | No reef eel mesh, rig, animation or water-bite behaviour exists. | Water behaviour test and capture. |
| WLD-04 | Rat is implemented with idle/scurry and food theft | `NOT_IMPLEMENTED` | WLD-07 | Canon species absent. | Rats scurry, steal unattended food and act as a noise cue. | No rat mesh, rig, animation or scavenging behaviour exists. | Scavenge test and capture. |
| WLD-05 | Gull flock is implemented with glide/flap/land/take-off and disturbance | `NOT_IMPLEMENTED` | WLD-07 | Canon species absent. | Gull flock circles, lands, rises when disturbed and reveals player position. | No gull mesh, flock, animation or disturbance behaviour exists; the grey hornbill is a different species. | Flock behaviour test and capture. |
| WLD-06 | Land crab is implemented with idle/scuttle and edible yield | `PARTIALLY_IMPLEMENTED` | WLD-08,WLD-10 | Crab exists but the food loop and death state are missing. | Crab has death, edible yield and full scuttle/flee behaviour. | `ANI_LandCrab_A` exists: 418 tris, 22 bones, actions Claw/Flee/Idle/Scuttle. It flees and scuttles; no die action or edible yield. | Behaviour/food test and capture. |
| SUR-30 | Consumable and medical item set matches canon | `PARTIALLY_IMPLEMENTED` | SUR-05 | No Lantern Pages, full medkit tiers or canon-specific medicines. | The consumable/medical set matches the canon item list. | Bandage, antiseptic, painkillers, splint, antibiotics, space blanket, flare, water, food and filter exist; no Lantern Pages, full medkit tiers or canon-specific medicines. | Item inventory audit. |
| TUL-04 | Lantern exists as a fuelled light source | `NOT_IMPLEMENTED` | EQP-06 | No lantern item, placed light, fuel or refill behaviour. | Lantern provides fuelled light with a readable fuel state. | No lantern item, placed light, fuel or refill behaviour exists; the emergency flare is a separate one-shot light. | Lantern/fuel test. |
| TUL-26 | Canon prop counts and placements are met | `PARTIALLY_IMPLEMENTED` | ENV-30 | Canon counts (120 crates, 60 barrels, 18 radio sets) are not met. | Canon prop counts and placements are met or formally revised. | A small prop set exists (crates, barrels, cable, bridge, relay, camp, Meridian fragments); canon counts such as 120 crates, 60 barrels and 18 radio sets are not met. | Placement count audit. |

## Phase 7B — Campaign, Narrative and Cinematics (87)

Build the playable campaign: all 31 mission entries (M1–M30 + D12), the 18 in-engine cinematics, the four endings and their gates, and the narrative/dialogue content that binds them.

**Exit criteria.** All P0 items in this phase are `VERIFIED_COMPLETE`; every P1 item is either complete or has a signed deferral; every blocked item has an owner/evidence action. Phase total: 87 requirements.


### P0 — 66 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| STO-02 | Five-act campaign structure (Acts I–V) is playable | `NOT_IMPLEMENTED` | MIS-07,MIS-19,MIS-30 | Acts II–V, their transitions and act-level pacing are absent. | All five acts are playable in order with the canon transitions and act cards. | Only Act I missions M1/M2 are playable; M3–M6 are locked records; no Act II–V content exists. | End-to-end campaign PlayMode test and chapter-select smoke check. |
| STO-03 | 30-mission campaign plus D12 is authored and playable | `PARTIALLY_IMPLEMENTED` | MIS-03,MIS-07,MIS-31 | 2 of 31 mission entries playable; 4 partial records; 25 absent. | Every M1–M30 and D12 entry is playable in canon order with objectives, content and persistence. | M1/M2 playable; M3–M6 recorded and locked; M7–M30 and D12 absent. `MissionService.IsPlayable` returns true only for M1/M2. | Per-mission PlayMode tests plus a full campaign smoke run. |
| STO-04 | Four endings and their gates are implemented (Clear Sky, Black Box, Open Channel, Standing Watch) | `NOT_IMPLEMENTED` | MIS-31,MIS-36,TUL-11 | All four endings and the mast-count/evidence/Counterweight gates are absent. | All four endings are reachable, mutually exclusive and gated by the canon rules. | No ending name, gate, branch or epilogue exists in scripts or scenes; the only narrative closure is the M1/M2 objective text. | Branch-route PlayMode tests and ending captures. |
| STO-08 | Noor mystery and M2 letter/cargo evidence are delivered | `PARTIALLY_IMPLEMENTED` | MIS-02,TUL-02 | The personal mystery and Noor's letter are not present. | M2 delivers the letter, the Harrow manifest clue and the first interference trace as canon. | M2 has `recover_tidewatch`, `recover_flightlog` and `open_cargo_pod`; the cargo pod and flight log exist. No Noor letter item, no readable letter, no M2 narrative beat beyond objective text. | M2 PlayMode test and document/journal capture. |
| STO-09 | Silence Field, Hard Pulse and Array reveal chain is playable | `NOT_IMPLEMENTED` | STO-04,TUL-10 | The central mystery and its mechanical consequences are absent. | The reveal chain is playable and the field state affects radio, Tidewatch and missions. | No Hard Pulse event, no Array chain, no field suppression mechanic, no reveal beats after M2. | Scripted reveal tests and field-state PlayMode tests. |
| STO-11 | Array, seven masts and frame-engineering narrative is represented | `PARTIALLY_IMPLEMENTED` | ENV-04,TUL-09,TUL-11 | 1 of 7 masts, no Array/frame fiction in play. | Seven masts, the chain state and the frame-engineering rules are playable and legible. | One relay mast/receiver prop and a relay plateau exist; no seven-mast network, no frame console, no chain state. | Mast-state tests and frame-console route tests. |
| STO-13 | Ending-specific character and island outcomes are delivered | `NOT_IMPLEMENTED` | STO-04 | The four endings' outcomes are absent. | Each ending delivers the canon character/island outcomes and evidence state. | No ending branch, epilogue, character outcome or island outcome state exists. | Ending-route tests and capture review. |
| ENV-01 | Vessa Island is 214 km², roughly 22 km N–S × 14 km E–W | `NOT_IMPLEMENTED` | ENV-02,ENV-03 | Land area and dimensions are ~0.07 km² vs 214 km². | The playable island matches the canon dimensions, area and coastline. | `IslandLayout.cs`: `Size = 260 m`, `MaxHeight = 48 m`, heightmap 1025². This is a 260 m × 260 m southern slice, not the canon island. | World-scale measurement and map overlay. |
| ENV-02 | Mount Vessa rises to 780 m on the central ridge | `NOT_IMPLEMENTED` | ENV-01 | The island's defining mountain is absent. | Mount Vessa and the central ridge are traversable and visually dominant. | Maximum terrain height is 48 m; no Mount Vessa, central ridge or 780 m elevation exists. | Height audit and summit capture. |
| ENV-03 | The 70.3 km² playable envelope is authored | `NOT_IMPLEMENTED` | ENV-01 | Playable area is three orders of magnitude short. | The connected playable envelope matches the canon area and route network. | The entire playable slice is 0.0676 km²; no 70.3 km² connected envelope exists. | Area measurement and route traversal test. |
| ENV-04 | Seven relay masts are placed and interactable | `PARTIALLY_IMPLEMENTED` | TUL-11,STO-11 | 1 of 7 masts. | All seven masts are placed, repairable/disableable and feed the chain. | One relay mast/receiver and a relay plateau exist (`COM_RelayMast`, `PROP_Radio_Relay`); no seven-mast network or mast state. | Mast inventory and state test. |
| ENV-05 | Cormorant Tower is a 96 m landmark | `NOT_IMPLEMENTED` | ENV-15 | Landmark absent. | Cormorant Tower is a 96 m enterable landmark with the control station. | Only a map label and horror-zone name; no tower geometry, interior or 96 m height. | Height/asset check and interior capture. |
| ENV-06 | Wreck Coast region (6.2 km²) is authored | `PARTIALLY_IMPLEMENTED` | MIS-01,MIS-02 | Beach and wreck set exist, but the region is a slice, not 6.2 km²; the aircraft is not three accessible sections with a flooded rear cabin. | Wreck Coast matches the canon landmarks, scale and traversal. | Spawn beach, wreck debris, dune shelter, fuselage/wing/tail markers and coastal resources exist in a compressed area. | Region walkthrough and landmark capture. |
| ENV-07 | Tideline Camp region (1.4 km²) is authored | `PARTIALLY_IMPLEMENTED` | CHR-13,CHR-18,STO-05 | A compressed camp station, not the working village. | Tideline is a dense social hub with all canon landmarks and NPCs. | Camp station, workbench, storage crate, water tower prop and camp map exist; no village, jetty, kitchen, trade or dialogue spaces. | Region walkthrough and NPC/dialogue capture. |
| ENV-08 | Greenroof Jungle region (28 km²) is authored | `PARTIALLY_IMPLEMENTED` | WLD-01,ENV-27 | Jungle slice exists, but the region's scale and landmarks are absent. | Greenroof is a 28 km² navigable jungle with its canon landmarks. | Forest slice with 12 species and 1,666 planted instances; no 28 km² basin, ranger station, Hum Zones or canopy ridge. | Region walkthrough and landmark capture. |
| ENV-09 | Silverfall Dam region (4.8 km²) is authored | `NOT_IMPLEMENTED` | ENV-20 | Region absent. | Silverfall Dam and its interiors are playable. | No dam, spillway, reservoir, service chamber or flooded gallery exists. | Region walkthrough and dam capture. |
| ENV-10 | Meridian Annex region (3.6 km²) is authored | `PARTIALLY_IMPLEMENTED` | ENV-22 | Placeholder zone only. | The Annex is an enterable institutional complex with its canon rooms. | A `DREAD_MeridianAnnex` volume, map marker and Meridian wall/floor props exist; no annex building, lab, Vault 9 or interior. | Interior walkthrough and capture. |
| ENV-12 | The Hollows cave network is authored | `PARTIALLY_IMPLEMENTED` | ENV-19 | Named zone only; the cave network is absent. | The Hollows is a navigable cave network with the Gallery and Counterweight chamber. | A `DREAD_Hollows` volume and map marker exist; no cave geometry, Gallery, Listeners' chamber or acoustic system. | Cave walkthrough and acoustics test. |
| ENV-14 | Lumen Station region is authored | `PARTIALLY_IMPLEMENTED` | ENV-22,TUL-13 | Relay plateau placeholder only. | Lumen Station is an enterable control station with its canon rooms. | Relay plateau, Lumen Station map marker and `DREAD_LumenStation` volume exist; no station building, Operator Desk, Ledger Core room or interiors. | Interior walkthrough and capture. |
| ENV-15 | Cormorant Tower region is authored | `PARTIALLY_IMPLEMENTED` | ENV-05 | Named zone only. | The Tower region is traversable and the tower is enterable. | Map marker and `DREAD_CormorantTower` volume exist; no tower, plateau, control room or ascent. | Region walkthrough and ascent capture. |
| ENV-16 | The Throat passage is authored | `PARTIALLY_IMPLEMENTED` | ENV-12,TUL-12 | Compressed surface placeholder. | The Throat is a traversable cave passage that can be sealed. | Map region and `DREAD_Throat` volume sit at the stream/bridge crossing; no cave throat, tidal passage or Counterweight closure geometry. | Passage walkthrough and seal test. |
| ENV-19 | Caves and underground interiors are authored | `NOT_IMPLEMENTED` | ENV-12 | Underground layer absent. | Caves are navigable, lit, acoustically distinct and mission-ready. | No cave mesh, tunnel, chamber, acoustics or underground lighting exists. | Cave walkthrough and acoustics test. |
| ENV-20 | Dam, reservoir and spillway are authored | `NOT_IMPLEMENTED` | ENV-09 | Dam content absent. | Dam and spillway are playable with the canon water/pressure puzzle. | No dam wall, reservoir, spillway, pressure puzzle or flooded service passage exists. | Dam walkthrough and puzzle test. |
| ENV-22 | Interiors for Annex, Lumen and Tower are authored | `NOT_IMPLEMENTED` | ENV-10,ENV-14,ENV-15 | Interior content absent. | All canon interiors are enterable and mission-ready. | No enterable Annex, Lumen or Tower interior exists; only exterior props and zone volumes. | Interior walkthrough and capture. |
| TUL-07 | Components A–D exist as unique quest objects | `NOT_IMPLEMENTED` | MIS-09,MIS-13,MIS-18 | No Component A–D item, mesh, placement or frame-console use. | All four components exist, can be carried and install in sequence. | No Component A–D item, mesh, placement or frame-console use exists. | Component custody/install test. |
| TUL-08 | Six energy cells exist and can be transported | `NOT_IMPLEMENTED` | MIS-25,MIS-30 | No cell item, charge state, transport or installation. | Six cells can be transported, charged and installed. | No cell item, charge state, transport or installation exists. | Cell logistics test. |
| TUL-09 | Frame console and demand/charge/forecast interface exist | `NOT_IMPLEMENTED` | MIS-29 | No frame console object or frame-engineering state. | Frame console reads demand/charge/forecast and accepts commands. | No frame console object, frame-engineering state or readable demand/charge/forecast display exists. | Frame console test. |
| TUL-10 | Counterweight exists as a unique physical object | `NOT_IMPLEMENTED` | MIS-31 | No Counterweight mesh, carry state, installation or Throat-seal interaction. | Counterweight can be moved and installed at the Throat. | No Counterweight mesh, carry state, installation or Throat-seal interaction exists. | Counterweight carry/install test. |
| TUL-11 | Ledger Core exists as the central evidence object | `NOT_IMPLEMENTED` | MIS-28 | No Ledger Core mesh, data state, Vault 9 placement or ending use. | Ledger Core can be recovered, read and used in the endings. | No Ledger Core mesh, data state, Vault 9 placement or ending use exists. | Ledger route test. |
| TUL-12 | Radio equipment, relay tuning and burst decode are implemented | `PARTIALLY_IMPLEMENTED` | UAC-10 | No tuning, frequency, burst-decode or PSN contact loop. | Radio tuning and burst decode work as canon. | Radio relay set dressing, a receiver prompt and a Phase 3 cable splice exist; no tuning, frequency, burst-decode or PSN contact loop. | Radio decode test. |
| MIS-01 | M1 — DEAD AIR | `PARTIALLY_IMPLEMENTED` | STO-17,CHR-12,ENV-06 | The loop works, but the mission is a slice-sized tutorial without its cinematic, characters or narrative payload. | M1 is playable start-to-finish at canon scale with C01, Maren's body, the letter seed and full audio. | Playable in Phase 6: reach beach, treat wound, find shelter, optional flare/multitool/safety card; objective tracking and save pass. No C01, Maren body, Noor letter, voice or canon-scale beach. | M1 PlayMode route test, cinematic skip test and built-player capture. |
| MIS-02 | M2 — THE WATCH THAT WASHED ASHORE | `PARTIALLY_IMPLEMENTED` | MIS-01,STO-08 | The mechanical route exists; the evidence and personal mystery are missing. | M2 delivers Tidewatch, the flight log, the cargo manifest, Noor's letter and Maren's recording as canon. | Playable objectives: return to wreck, recover Tidewatch, recover flight log, open cargo pod; optional recorder, beacon, first-aid kit. Save and objective tests pass. No Noor letter, Maren recording, cargo manifest content, body or radio drama. | M2 PlayMode route test, document/journal capture and audio playback test. |
| MIS-04 | M4 — FOOTPRINTS IN THE SALT | `PARTIALLY_IMPLEMENTED` | MIS-03,ENM-01 | No playable content. | M4 is playable with the footprint trail, patrol avoidance and Tideline approach. | Summary text only in `MissionService`; no objectives, footprints, Warden patrol or Tideline approach content. Locked. | M4 PlayMode route test and stealth capture. |
| MIS-05 | M5 — THE PEOPLE OF TIDELINE | `PARTIALLY_IMPLEMENTED` | MIS-04,CHR-13,ENV-07 | No playable social hub. | M5 is playable with entry, water collector repair, Nuwan's trust and the camp hub. | Summary text only; Tideline camp station exists as a small set, but no entry gate, water collector, Nuwan, trust or village content. Locked. | M5 PlayMode route test and dialogue capture. |
| MIS-06 | M6 — THE FIRST RELAY | `PARTIALLY_IMPLEMENTED` | MIS-05,TUL-12,ENV-04 | Relay set dressing only. | M6 is playable with the climb, splice, alignment, first burst and Warden search. | Summary text only; a relay mast/receiver placeholder and cable splice prompt exist, but no climb, antenna alignment, Warden search or M6 objective chain. Locked. | M6 PlayMode route test and relay capture. |
| MIS-07 | M7 — THE CUTTER | `NOT_IMPLEMENTED` | MIS-06,TUL-03,WLD-01 | Mission absent. | M7 is playable with cutter repair, three Hum Zones, shortcut and Quiet Limit unlock. | No ranger station, cutter, battery, seized blade, Hum Zone, shortcut or Pell note exists; no M7 definition in `MissionService`. | T-M07-01..04 plus PlayMode route test. |
| MIS-08 | M8 — GREEN ROOF | `NOT_IMPLEMENTED` | MIS-07,TUL-15,ENV-18 | Mission absent. | M8 is playable with basin traversal, bridge, plants, listening post and rim climb. | No basin crossing, bridge build, medicinal plant nodes, listening post or Pell recording exists; forest slice only. | T-M08-01..04 plus PlayMode route test. |
| MIS-09 | M9 — THE SILVERFALL SPILLWAY | `NOT_IMPLEMENTED` | MIS-08,ENV-20,TUL-07,ENM-01 | Mission absent. | M9 is playable with drain, gate, Component A, installation and Wardens. | No dam, spillway, pressure puzzle, Component A or Warden fireteam exists. | T-M09-01..04 plus PlayMode route test. |
| MIS-10 | M10 — THE HARD PULSE | `NOT_IMPLEMENTED` | MIS-09,STO-09 | Mission absent. | M10 is playable with the pulse set piece, schedule copy and flight records. | No annex, timing chart, cabinet, pulse clock, schedule or flight records exists; no Hard Pulse event. | T-M10-01..04 plus pulse capture. |
| MIS-11 | M11 — THE FLOODED WARD | `NOT_IMPLEMENTED` | MIS-10,ENV-22,ENV-26 | Mission absent. | M11 is playable with flooding, lighting, medicine, archive and transfer log. | No flooded ward, emergency lighting, medicine cabinets, patient archive or transfer log exists. | T-M11-01..04 plus PlayMode route test. |
| MIS-12 | M12 — THE FARADAY POUCH | `NOT_IMPLEMENTED` | MIS-11,EQP-07 | Mission absent. | M12 is playable with the pouch acquisition, controlled pulse test and lockdown escape. | No lab, shielded cabinet, pulse source, pouch test or lockdown escape exists; no Faraday pouch item. | T-M12-01..04 plus pouch condition test. |
| MIS-13 | M13 — VAULT 9 | `NOT_IMPLEMENTED` | MIS-12,TUL-07,CHR-14,ENV-22 | Mission absent. | M13 is playable with infiltration, vault power, Component B and Isha's handover. | No perimeter, power house, vault, Component B, Isha, skiff team or sea-cave exit exists. | T-M13-01..04 plus custody test. |
| MIS-14 | M14 — THE QUIET WARDENS | `NOT_IMPLEMENTED` | MIS-13,ENM-01,TUL-15 | Mission absent. | M14 is playable with convoy infiltration, order copy/steal, sabotage and escape. | No convoy, truck, route order, dog, patrol or Vask radio voice exists; no vehicle interaction. | T-M14-01..04 plus no-kill route test. |
| MIS-15 | M15 — THE LISTENERS' PATH | `NOT_IMPLEMENTED` | MIS-14,ENV-19,TUL-05 | Mission absent. | M15 is playable with the marker trail, sound puzzles and Choir challenge. | No cave mouth, Tide Keeper markers, resonant pockets, Choir challenge or tuning-fork answer exists. | T-M15-01..04 plus acoustic capture. |
| MIS-16 | M16 — THE CANTOR'S TERMS | `NOT_IMPLEMENTED` | MIS-15,CHR-15,STO-10 | Mission absent. | M16 is playable with the Cantor's terms, marker repair, page and Counterweight flag. | No settlement, listening chamber, Cantor, stolen page or Counterweight reveal exists. | T-M16-01..04 plus dialogue branch test. |
| MIS-17 | M17 — THE WATER UNDER STONE | `NOT_IMPLEMENTED` | MIS-16,ENV-19,TUL-15 | Mission absent. | M17 is playable with span crossing, Page recovery and flood escape. | No lower passage, collapsed span, rising water, Gallery Page or Rusk instrument exists. | T-M17-01..04 plus flood hazard test. |
| MIS-18 | M18 — THE COUPLING NICHE | `NOT_IMPLEMENTED` | MIS-17,TUL-05 | Mission absent. | M18 is playable with the alignment puzzle, Component C custody and Lantern Page. | No niche, acoustic alignment puzzle, three pins, Lantern Page C or speaker exists. | T-M18-01..04 plus alignment test. |
| MIS-19 | M19 — THE DRY DOCK | `NOT_IMPLEMENTED` | MIS-18,ENV-11,CHR-11 | Mission absent. | M19 is playable with the harbor route, Kestrel dialogue, cell recovery and faction fork. | No harbor, dry dock, cell racks, Kestrel office, chandlery, drain or skiff exists. | T-M19-01..04 plus trust test. |
| MIS-20 | M20 — THE MANIFEST | `NOT_IMPLEMENTED` | MIS-19,TUL-11 | Mission absent. | M20 is playable with the manifest heist, roof/drain routes and evidence. | No Harbor Office, manifest lockbox, customs desk, roof route or cart road exists. | T-M20-01..04 plus stealth route test. |
| MIS-21 | M21 — THE SECOND STASH | `NOT_IMPLEMENTED` | MIS-20,CHR-18,CHR-14 | Mission absent. | M21 is playable with stash custody, storage, dialogue and crafting. | No cave-warehouse, shielded bays, drainage channel, supply crates or Miri/Isha argument exists. | T-M21-01..04 plus custody test. |
| MIS-22 | M22 — THE DINNER | `NOT_IMPLEMENTED` | MIS-21,CHR-09,STO-07 | Mission absent. | M22 is playable with the dinner, social puzzle, Operator Key and trust consequences. | No safehouse table, kitchen, Warden escort, Ostrander field set or social puzzle exists. | T-M22-01..04 plus dialogue/social test. |
| MIS-23 | M23 — THE WITHDRAWAL | `NOT_IMPLEMENTED` | MIS-22,ENM-01,ENV-07 | Mission absent. | M23 is playable with the withdrawal, custody choices and Warden sweep. | No stash road, Warden sweep, cart, skiff option or ambush positions exist. | T-M23-01..04 plus route test. |
| MIS-26 | M26 — THE REUNION | `NOT_IMPLEMENTED` | MIS-25,CHR-08,ENV-22 | Mission absent. | M26 is playable with the Noor reunion, diagnostic loop and component integration. | No funicular, dormitory, Resonance Lab, transmitter hall, coupling vault, bank room or Noor scene exists. | T-M26-01..04 plus dialogue/installation test. |
| MIS-27 | M27 — THE MAST HEAD | `NOT_IMPLEMENTED` | MIS-26,ENV-05,ENV-27 | Mission absent. | M27 is playable with the tower climb, D installation and seven feed indicators. | No tower exterior, ladders, service platforms, mast head, wind zones or D socket exists. | T-M27-01..04 plus climb/weather test. |
| MIS-28 | M28 — THE LEDGER | `NOT_IMPLEMENTED` | MIS-27,TUL-11,STO-09 | Mission absent. | M28 is playable with the Ledger partitions, evidence choices and custody decision. | No vault door, three partitions, Operations console, Wreck Accounting terminal or Retune Model exists. | T-M28-01..04 plus evidence/decision test. |
| MIS-30 | M29 — THE LONG NIGHT | `NOT_IMPLEMENTED` | MIS-28,ENM-06,ENM-08,TUL-08 | Mission absent. | M29 is playable with the 28-minute defence, energy management and ally command. | No charger room, ridge defences, three defensive lines, thermal vents or assault exists. | T-M29-01..04 plus defence performance test. |
| MIS-31 | M30 — ONE LAST CHANCE | `NOT_IMPLEMENTED` | MIS-30,STO-04,TUL-10,TUL-11 | Mission absent. | M30 is playable across all three parts and resolves into one of the four endings. | No Throat Shaft, Gallery, Counterweight chamber, Lumen Core, operator desk, frame console or receipt printer exists. | T-M30-01..04 plus full ending-route tests. |
| MIS-36 | Mission dependency and unlock chain is implemented | `PARTIALLY_IMPLEMENTED` | MIS-32 | The 30-mission chain and D12 gate are absent. | Every mission unlocks only from its canon dependencies and the full chain is traversable. | M1 completion unlocks M2; M3–M6 are permanently locked and no later dependency exists. | Dependency graph test and full campaign route test. |
| MIS-40 | Mission dialogue, cinematics and scripted events are hooked | `NOT_IMPLEMENTED` | MIS-32,UAC-25 | Narrative presentation layer absent. | Every mission triggers its authored dialogue, cinematics and scripted events. | Missions have no dialogue, cinematic, scripted sequence, radio call or event scheduler; only notifications and objective text. | Event-trace test and capture review. |
| UAC-10 | Radio interface, tuning and burst decode are implemented | `NOT_IMPLEMENTED` | TUL-12 | Radio layer absent. | Radio UI supports tuning, signal, decode and contact as canon. | No radio panel, frequency dial, tuning, signal meter, burst display or PSN contact exists. | Radio interaction test and capture. |
| UAC-12 | Frame console UI shows demand, charge and forecast | `NOT_IMPLEMENTED` | TUL-09,ACC-16 | Frame console absent. | Frame console shows numeric and verbal demand/charge/forecast states. | No frame console screen or gauge exists. | Frame console test and accessibility check. |
| UAC-21 | Voice acting and dialogue audio are implemented | `NOT_IMPLEMENTED` | CHR-22 | Voice layer absent. | All canon dialogue is voiced or intentionally text-only with a signed decision. | No voice clip, lipsync track, barks or radio voice exists. | Voice inventory and playback test. |
| UAC-24 | C01 The Fall cinematic is implemented | `NOT_IMPLEMENTED` | STO-17 | Opening cinematic absent. | C01 is in-engine, skippable after first view and hands control to M1. | No C01, crash sequence, cockpit hand-off or in-engine cinematic exists; only five intro text cards. | C01 capture and skip/resume test. |
| UAC-26 | Cinematics C02–C18 are implemented | `NOT_IMPLEMENTED` | UAC-27 | 17 of 18 cinematics absent. | All 18 cinematics are in-engine, skippable and integrated at their mission beats. | No Timeline asset, cinematic camera, letterbox, subtitle track or C02–C18 content exists. | Cinematic inventory and per-cue playback tests. |
| UAC-27 | Cinematic playback, skip, pause and subtitle system is implemented | `NOT_IMPLEMENTED` | TEC-09,UAC-11 | Playback infrastructure absent. | Cinematics play, skip, pause and subtitle correctly on all routes. | No cinematic director, Timeline, skip prompt, pause or subtitle track exists. | Playback/skip/pause test. |
| TEC-09 | Timeline and Cinemachine drive cinematics and cameras | `NOT_IMPLEMENTED` | UAC-27 | Cinematic infrastructure absent. | Timeline and Cinemachine author all 18 cinematics and gameplay cameras. | No Timeline asset, PlayableDirector, Cinemachine package or virtual camera exists. | Timeline playback test. |

### P1 — 20 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| STO-01 | Vessa Island premise, history and the Silence Field are delivered in playable narrative | `PARTIALLY_IMPLEMENTED` | MIS-01,MIS-02,UAC-25 | The intro is a text-card placeholder; the island's history, Meridian collapse and Silence Field are not dramatised or discovered in play. | The premise and the Silence Field are delivered through playable scenes, documents and radio without contradicting v1.5. | Five canon-safe intro cards (`IntroSequence.cs`); M1/M2 summaries and objectives; environmental lore inspectables; item descriptions. No full premise/history delivery. | PlayMode narrative test, lore journal coverage and built-player capture. |
| STO-12 | D12 Quiet Window dispatch is delivered between M28 and M29 | `NOT_IMPLEMENTED` | MIS-28 | The optional interlude and its 12-minute budget are absent. | D12 is playable as a 12-minute interlude with its own objective and consequence. | No `D12`, `Quiet Window` or related event exists in project code or content. | D12 PlayMode test and timing capture. |
| STO-17 | Opening image and crash premise are delivered as canon | `PARTIALLY_IMPLEMENTED` | UAC-25 | The opening is a placeholder, not the canon C01 sequence. | C01 The Fall is playable/in-engine, skippable after first view and hands control to the player. | Five intro text cards restate the approved premise; no C01 cinematic, crash set piece or cockpit hand-off exists. | C01 capture and skip/resume test. |
| ENM-05 | PSN presence and protocol are implemented | `NOT_IMPLEMENTED` | STO-04,TUL-15 | The external authority is absent. | PSN contact is reachable and its protocol gates the endings. | No PSN contact, protocol, receiver or ending handshake exists. | Radio/ending route test. |
| ENM-09 | Unique encounters and set-piece enemies are implemented | `NOT_IMPLEMENTED` | MIS-30 | Set-piece content absent. | The canon unique encounters are authored and testable. | No unique encounter, boss, scripted assault or M29 lockdown exists. | Encounter tests and captures. |
| ENV-11 | Wreck Harbor region is authored | `NOT_IMPLEMENTED` | ENV-21 | Region absent. | Wreck Harbor is a working salvage port with its canon landmarks. | No harbor, dry dock, crane, salvage yard, jetty or skiff exists. | Region walkthrough and capture. |
| ENV-13 | Cinder Ridge region is authored | `NOT_IMPLEMENTED` | ENV-01 | Region absent. | Cinder Ridge is a distinct volcanic region with its canon landmarks. | No Cinder Ridge terrain, ash field, wreck line or landmark exists. | Region walkthrough and capture. |
| ENV-17 | Coastline, beaches and reef are authored at canon scale | `PARTIALLY_IMPLEMENTED` | ENV-01,ENV-25 | Coast reads as a small island, not the canon coastline. | Coastline, reef and beaches match the canon geography and hazards. | Beach ring, ocean surface, shore foam and coastal props exist around the 260 m slice; no reef, currents, sea stacks or 6.2 km coast. | Coastal traversal and capture. |
| ENV-21 | Harbor, dry dock and crane are authored | `NOT_IMPLEMENTED` | ENV-11 | Harbor content absent. | Harbor and dry dock are playable with the canon salvage route. | No harbor, dry dock, crane, salvage yard or skiff exists. | Harbor walkthrough and capture. |
| ENV-30 | Environmental storytelling props and landmark dressing are authored | `PARTIALLY_IMPLEMENTED` | ENV-06,ENV-07 | A small prop set supports the slice, not the full island. | Every canon landmark has authored environmental storytelling. | Wreck debris, dune shelter, camp props, lintel carving, relay installation and Meridian wall fragments exist; most canon landmarks and interiors are absent. | Landmark inventory and capture. |
| ENV-31 | Survey map represents the real playable geography | `PARTIALLY_IMPLEMENTED` | ENV-01 | Map is internally consistent but represents a compressed slice, not the canon island. | Map covers all canon regions at their true relative positions and scale. | 7 compressed regions, 37 markers, 128² fog and 320² survey texture aligned to the 260 m height field; canon has 10 regions and a 70.3 km² envelope. | Map-to-world coordinate audit. |
| MIS-03 | M3 — A PLACE TO BREATHE | `PARTIALLY_IMPLEMENTED` | MIS-02,SUR-08,SUR-10 | Authored placeholders only; not playable. | M3 is playable with water, food, roof repair, rest and the first morning. | Four primary objectives are authored in `MissionService` (water, food, roof, rest), but `IsPlayable` returns false and the journal shows the mission locked. No water/food/roof content exists. | M3 PlayMode route test and shelter capture. |
| MIS-24 | M24 — THE ASH TRAIL | `NOT_IMPLEMENTED` | MIS-23,ENV-13,ENV-27 | Mission absent. | M24 is playable with the ridge climb, Component D and wind/patrol pressure. | No Cinder Ridge, exposed ridge climb, survey cache, Ash Trail hut or wind VFX exists. | T-M24-01..04 plus climb/carry test. |
| MIS-25 | M25 — THE RIDGE LINE | `NOT_IMPLEMENTED` | MIS-24,ENV-13,TUL-08 | Mission absent. | M25 is playable with cell logistics, breaker routing and faction support. | No ridge road, Switchyard, breaker routes, cell carts or Tower road exists. | T-M25-01..04 plus logistics test. |
| MIS-29 | D12 — THE QUIET WINDOW | `NOT_IMPLEMENTED` | MIS-28,TUL-09 | Optional interlude absent. | D12 is playable as a 12-minute commitment interlude between M28 and M29. | No D12 definition, tuning room, seven feeds, bank meter, breaker, frame console or commitment board exists. | D12 PlayMode test and 12-minute timing capture. |
| MIS-37 | Mission failure, recovery and retry rules are implemented | `NOT_IMPLEMENTED` | MIS-32 | Failure/recovery columns of the mission matrix are unimplemented. | Each mission implements its authored failure and recovery rule without a dead end. | No mission failure state, retry prompt, soft-fail or recovery branch exists; player death reloads the last save. | Failure-path tests for every mission. |
| UAC-07 | Map UI represents regions, markers, fog and waypoints | `PARTIALLY_IMPLEMENTED` | ENV-31 | Map is functional but geographically compressed. | Map matches canon geography and markers at true relative scale. | 7 compressed regions, 37 markers, fog, filters, pan/zoom and waypoints. It represents the 260 m slice, not the canon 10-region island. | Map-to-world coordinate audit and capture. |
| UAC-08 | Objectives and journal UI are implemented | `PARTIALLY_IMPLEMENTED` | STO-15 | Lists work; the authored journal content is thin. | Journal contains every canon document, page and audio log with readable layout. | Operations Log lists M1–M6 with complete/available/locked states; Journal lists lore entries and detail text. No canon document reader, page images or audio logs. | Journal coverage test and capture. |
| UAC-25 | Intro sequence delivers the premise without contradicting canon | `PARTIALLY_IMPLEMENTED` | UAC-24 | Placeholder presentation; no visuals, voice or cinematic language. | The opening delivers the premise through the canon C01, not text cards. | `IntroSequence` shows five canon-safe text cards and fades to gameplay. | Opening capture and narrative review. |
| UAC-28 | Credits, ending titles and post-credits presentation are implemented | `NOT_IMPLEMENTED` | STO-04 | Ending presentation absent. | Credits and four ending presentations are authored and skippable. | No credits, ending card, epilogue or post-credits scene exists. | Ending capture and credits test. |

### P2 — 1 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| STO-16 | Campaign time budget (486 minutes + 12-minute D12) is achievable | `PARTIALLY_IMPLEMENTED` | STO-03 | Cannot verify the 486+12 minute target; most content absent. | A full campaign route is timed and falls within the canon budget or an approved revision. | Only M1/M2 are playable; no measured full-campaign duration exists. Mission definitions carry act/location but no duration budget or pacing check. | Timed playtest with per-act breakdown. |

## Phase 7C — Gameplay Systems (64)

Build the missing gameplay systems: survival depth, human combat and stealth, human AI, traversal (swim/climb/vehicles), economy/trade, NPC schedules, and the supporting UI/feedback layers.

**Exit criteria.** All P0 items in this phase are `VERIFIED_COMPLETE`; every P1 item is either complete or has a signed deferral; every blocked item has an owner/evidence action. Phase total: 64 requirements.


### P0 — 11 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| CHR-23 | NPC schedules and world behaviour are implemented | `NOT_IMPLEMENTED` | TEC-17,CHR-22 | NPCs cannot inhabit the world. | Named NPCs have daily schedules, work/idle states and mission-aware placement. | No NPC AI, schedule, patrol, workstation or social behaviour exists. | Schedule simulation test and observation capture. |
| EQP-01 | Wearable equipment slots (body, feet, hands, back, waist, head) exist | `PARTIALLY_IMPLEMENTED` | SUR-17 | Only pack/belt carrying is implemented; the equipment layer is absent. | Six wearable slots exist, accept items, affect stats and persist. | Phase 6 has 12 pack slots and 4 belt slots (`PlayerInventory.cs`), but no body/feet/hands/head equipment slots or wearable items. | Equipment slot tests and save round-trip. |
| EQP-07 | Faraday pouch protects electronics | `NOT_IMPLEMENTED` | TUL-04 | Item and effect absent. | Faraday pouch exists and protects carried electronics from field pulses. | No Faraday pouch item, protection state or electronics degradation exists. | Pulse-protection test. |
| EQP-08 | Coupling harness carries components | `NOT_IMPLEMENTED` | TUL-08 | Item and effect absent. | Harness exists and enables safe component carry. | No coupling harness item or component-carry state exists. | Carry/weight test. |
| ENM-01 | Warden Corps patrols and checkpoints are implemented | `NOT_IMPLEMENTED` | CHR-10,TEC-17 | The principal human threat is absent. | Wardens patrol, inspect, challenge, search and escalate as canon. | No Warden NPC, patrol route, checkpoint, weapon or alert state exists. | Patrol/alert PlayMode test. |
| ENM-06 | Human combat (weapons, damage, death, reactions) is implemented | `NOT_IMPLEMENTED` | TUL-16,CHR-25 | Combat layer absent. | Weapons, damage, death, reactions and combat audio work for player and enemies. | No weapon, damage, death, hit reaction, cover or combat audio exists; the only damage is environmental/boar contact. | Combat PlayMode test and capture. |
| ENM-07 | Stealth, perception, detection and alert escalation are implemented | `NOT_IMPLEMENTED` | ENM-06,TEC-17 | Stealth layer absent. | Perception, suspicion, search and lockdown states work and are readable. | No sight/hearing model, suspicion meter, stealth takedown, hiding or alert escalation exists. | Stealth/alert PlayMode test. |
| TUL-16 | Player weapons (knife, rifle) exist with damage and ammo | `NOT_IMPLEMENTED` | ENM-06 | No weapon model, data, ammo, damage or attack input. | Player knife and rifle work with damage, ammo and audio. | No weapon model, weapon data, ammo, damage or attack input exists. | Weapon combat test. |
| TUL-17 | Every tool and weapon has a first-person model | `NOT_IMPLEMENTED` | TUL-01 | Third-person only; no first-person arms, tool or weapon rig. | Every tool/weapon has a first-person model and animation. | The project is third-person only; no first-person arms, tool or weapon rig exists. | First-person model inventory and capture. |
| TEC-10 | NavMesh and AI navigation support NPCs and enemies | `NOT_IMPLEMENTED` | ENM-01 | AI navigation absent. | NavMesh/flow-field navigation supports patrols, schedules and combat. | No NavMesh data, NavMeshAgent, behaviour tree or utility AI exists. | Navigation test and patrol capture. |
| TEC-17 | NPC and enemy AI architecture supports schedules, perception and squads | `NOT_IMPLEMENTED` | TEC-10 | Human AI architecture absent. | AI supports schedules, perception, alert propagation, squads and commands. | Wildlife has a simple state machine; no human AI, perception, schedule, squad, cover or command layer exists. | AI behaviour tests. |

### P1 — 38 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| STO-10 | Faction trust/reputation model (0–100 thresholds) is implemented | `NOT_IMPLEMENTED` | STO-05,STO-07 | The social model is absent. | Trust values persist and change dialogue, access, prices and ending routes. | No trust value, threshold or consequence exists in scripts or save. | Trust threshold tests and save round-trip. |
| CHR-25 | Player collision and six hit volumes are authored | `PARTIALLY_IMPLEMENTED` | CHR-02,ENM-06 | Only a capsule exists. | Player has capsule plus six hit volumes and damage regions. | Capsule-based controller collision works; no six hit volumes or damage-region model. | Collider inventory and combat hit test. |
| EQP-02 | Field jacket with three colour variants and +10 warmth | `NOT_IMPLEMENTED` | EQP-01 | Item and effect absent. | Jacket exists in three variants, adds warmth and shows worn state. | No field jacket item, mesh, variant or warmth modifier exists. | Item/equipment test and visual capture. |
| EQP-03 | Rain shell with wetness resistance and two variants | `NOT_IMPLEMENTED` | EQP-01 | Item and effect absent. | Rain shell exists in two variants and reduces wetness gain. | No rain shell item, mesh or wetness-resistance effect exists. | Wetness test and visual capture. |
| EQP-04 | Work boots with grip and −10% noise | `NOT_IMPLEMENTED` | EQP-01 | Item and effect absent. | Boots exist in two variants and modify grip/noise. | No boots item; Rowan's mesh has boot materials but no equipment effect. | Movement/noise test. |
| EQP-06 | Headlamp with hands-free light | `NOT_IMPLEMENTED` | EQP-01,TUL-25 | Item and effect absent. | Headlamp provides a hands-free light with battery drain. | No headlamp item, light or battery behaviour exists. | Light/battery test and night capture. |
| WLD-09 | Wildlife behaviour model (flee, territorial, predatory, scavenger, ambient) | `PARTIALLY_IMPLEMENTED` | WLD-01,WLD-03,WLD-04,WLD-05 | Core state machine exists, but most canon species-specific behaviours are absent. | Each species exhibits its authored temperament and counterplay. | `WildlifeAgent`/`WildlifeManager` implement Idle, Wander, Graze, Look, Call, Flee, Defend, Sleep, Fly, Rest, group alarm and habitat. Boar defends; no predatory eel, scavenging rat or gull disturbance; no scent/food distraction. | Per-species behaviour tests. |
| WLD-10 | Hunting, killing and food yield are implemented | `NOT_IMPLEMENTED` | WLD-09,SUR-13 | The food loop from wildlife is absent. | Wildlife can be killed, yields food and makes noise, without affecting endings. | Phase 6 explicitly omits hunting/killing; wildlife has no health, death loot or carcass. Canon says killing wildlife is allowed and yields food. | Hunt/kill/loot test and noise propagation test. |
| ENM-02 | Harrow Salvage crews are implemented | `NOT_IMPLEMENTED` | CHR-11,TEC-17 | Faction threat absent. | Harrow crews occupy salvage sites and react to theft/evidence. | No Harrow NPC, salvage crew, territory or encounter exists. | Encounter test. |
| ENM-03 | Hollow Choir conditional allies/hostiles are implemented | `NOT_IMPLEMENTED` | CHR-15,TEC-17 | Faction presence absent. | Choir behaviour changes with trust and mission state. | No Choir NPC, ritual, Gallery or conditional hostility exists. | Trust/hostility test. |
| ENM-08 | Squad tactics, cover and flanking are implemented | `NOT_IMPLEMENTED` | ENM-06,ENM-07 | Tactical AI absent. | Enemies use cover, suppress, flank and retreat coherently. | No squad coordination, cover selection or flanking AI exists. | Squad behaviour test. |
| ENM-10 | Enemy patrol territory and schedules are implemented | `NOT_IMPLEMENTED` | ENM-01,TEC-17 | World AI absent. | Patrols follow authored territories and schedules that react to alert state. | No territory map, patrol schedule or faction overlap exists. | Schedule/territory test. |
| ENM-11 | Enemy dialogue, barks and voice are implemented | `NOT_IMPLEMENTED` | CHR-22,TEC-18 | Enemy audio absent. | Enemies bark, radio and react with voiced/subtitled lines. | No enemy voice, bark, radio chatter or subtitle line exists. | Audio/subtitle test. |
| ENM-13 | Faction trust and reputation affect encounters | `NOT_IMPLEMENTED` | STO-10,ENM-03 | Social/combat link absent. | Trust changes patrol behaviour, access, dialogue and endings. | No trust value or encounter consequence exists. | Trust-consequence test. |
| ENV-25 | Tides, currents and dynamic water hazards are implemented | `NOT_IMPLEMENTED` | ENV-17,ENV-26 | Water is visual only; no tidal simulation. | Tides/currents change routes and create the canon hazards. | Ocean is a surface shader/plane; no tide state, current, rip, flooding or water-level change. | Tide-state test and route capture. |
| ENV-26 | Swimming, diving and water traversal are implemented | `NOT_IMPLEMENTED` | ENV-25 | Water traversal absent. | Player can swim/dive with stamina, breath and cold exposure. | No swim state, dive, breath, water entry/exit or underwater traversal exists. | Water traversal PlayMode test. |
| ENV-27 | Climbing and vertical traversal are implemented | `NOT_IMPLEMENTED` | ENV-22 | Vertical traversal absent. | Climbing/ledges/ladders support the canon routes. | No climb, ledge, ladder, rope, zipline or vault system exists; controller is ground-based. | Climb route PlayMode test. |
| SUR-03 | Warmth, wetness and cold exposure are simulated | `PARTIALLY_IMPLEMENTED` | EQP-01 | Clothing warmth, biome temperature and heat illness are absent. | Warmth, wetness, clothing and biome exposure form a readable, testable system. | Warmth drains with night/wetness and restores in shelter; `IslandWeather` supplies wetness. No clothing warmth values, no biome temperature, no heat illness. | Cold/wet/hot exposure PlayMode test and HUD capture. |
| SUR-05 | Bleeding, infection, fracture and illness have treatment loops | `PARTIALLY_IMPLEMENTED` | SUR-01 | No wound-cleaning interaction, doctor NPC or lasting consequence. | Every injury state has a treatment path and a consequence if untreated. | Bandage, antiseptic, antibiotics, splint and painkillers exist; infection/fracture/illness states persist. No wound-cleaning interaction, doctor NPC or lasting consequence beyond stats. | Injury/treatment matrix test and save round-trip. |
| SUR-06 | Death and recovery follow the canon failure rule | `PARTIALLY_IMPLEMENTED` | SUR-01,SUR-07 | No full-game failure screen, difficulty variants or mission-failure accounting. | Death and recovery follow the canon rule on every route. | Death returns the player to the last shelter with injuries cleared and resources kept (`PlayerSurvival.BeginDeath`). No full-game failure screen, difficulty variants or mission-failure accounting. | Death/respawn route test and capture. |
| SUR-08 | Fire lighting, fuel and heat are implemented | `NOT_IMPLEMENTED` | SUR-07 | No fire interaction, fuel, heat radius or fire audio. | Fire can be lit, fuelled, used for warmth/cooking and extinguished. | No fire interaction, fuel, heat radius or fire audio exists; torches are inventory items without a placed fire loop. | Fire lighting/fuel/heat test. |
| SUR-09 | Cooking and food preparation are implemented | `NOT_IMPLEMENTED` | SUR-08 | No cooking station, recipe, raw/cooked state or spoilage clock. | Food can be cooked with readable states and outcomes. | Food items restore calories directly; no cooking station, recipe, raw/cooked state or spoilage clock. | Cooking recipe test and capture. |
| SUR-10 | Water collection, boiling and purification are implemented | `PARTIALLY_IMPLEMENTED` | SUR-08,SUR-19 | No collection node, boiling step, container fill or purification station. | Water can be collected, boiled or filtered and carried safely. | Untreated water carries an illness risk and a craftable `water_filter` exists; no collection node, boiling step, container fill or purification station. | Water collection/purification test. |
| SUR-14 | Butchering and carcass harvest are implemented | `NOT_IMPLEMENTED` | WLD-10 | No wildlife death, carcass, butcher interaction or meat item. | Killed wildlife can be butchered into food and materials. | No wildlife death, carcass, butcher interaction or meat item exists. | Hunt/butcher/loot test. |
| SUR-18 | Crafting and recipe progression are implemented | `PARTIALLY_IMPLEMENTED` | TUL-21 | Only three recipes; no discovery, tool requirements, failure chance or canon breadth. | Crafting covers the canon recipe set with discovery and station requirements. | Three recipes (bandage, splint, water filter), camp bench and field kit; no recipe discovery, tool requirements, failure chance or broader canon crafting. | Recipe/station test and inventory capture. |
| SUR-21 | Environmental hazards and status effects are implemented | `PARTIALLY_IMPLEMENTED` | ENV-23,ENV-25 | No poison plants, heat stroke, hypothermia stages, lightning or gas. | All canon environmental hazards have readable states and counterplay. | Two hazard volumes plus fall/water exposure; no poison plants, heat stroke, hypothermia stages, lightning strike or gas. | Hazard matrix test. |
| SUR-22 | Readable status feedback and survival HUD are implemented | `PARTIALLY_IMPLEMENTED` | UAC-04 | No condition icons, trend warnings or colour-independent states. | Survival state is readable at a glance and accessible. | `Phase6UI` shows status messages and survival values; no full HUD with condition icons, trend warnings or colour-independent states. | HUD condition test and capture. |
| SUR-24 | Trade, barter and a working economy are implemented | `NOT_IMPLEMENTED` | STO-10,SUR-20 | No currency, trader, price, trade UI or faction economy. | Trade and barter work with faction trust and persistent prices. | No currency, trader, price, trade UI or faction economy exists. | Trade transaction test. |
| SUR-28 | New-game and onboarding flow teaches survival systems | `PARTIALLY_IMPLEMENTED` | UAC-29 | No interactive tutorial for crafting, weight or weather. | All core survival verbs are taught contextually. | Five intro cards and M1 objective prompts teach movement, wound treatment and shelter; no interactive tutorial for crafting, inventory weight or weather. | New-player tutorial test. |
| SUR-29 | Noise, light and scent affect stealth and wildlife | `NOT_IMPLEMENTED` | ENM-07,WLD-11 | No noise, light or scent model; wildlife flee is proximity-based. | Noise/light/scent affect stealth and wildlife legibly. | No noise emission, light visibility or scent model exists; wildlife flee triggers are proximity-based. | Noise propagation test. |
| TUL-18 | Tools have visible condition/durability states | `NOT_IMPLEMENTED` | TUL-01 | No durability, wear stage or material swap. | Tools show condition and degrade with use. | No durability value, wear stage or material swap exists for any tool. | Durability test. |
| TUL-19 | Tools consume battery or fuel | `NOT_IMPLEMENTED` | TUL-04,TUL-18 | No device drain, refuel or failure. | Tools consume battery/fuel and can be recharged/refuelled. | Battery and torch items exist, but no device drains, refuels or fails. | Battery/fuel test. |
| TUL-21 | Crafting stations are placed and usable | `PARTIALLY_IMPLEMENTED` | SUR-18 | Only a camp bench and field kit; one station type. | All canon crafting stations are placed and usable. | Camp bench, field crafting kit and storage exist; only three recipes and one station type. | Station interaction test. |
| UAC-02 | Main menu layout, continue and new-game flow match §I.2 | `PARTIALLY_IMPLEMENTED` | TEC-04 | Core buttons exist; the authored layout and states are incomplete. | Menu matches the §I.2 layout, states, focus order and version stamp. | New Game, Continue and Settings work; no slot selection, no build/version stamp, no accessibility entry point, no credits. | UI acceptance test and capture. |
| UAC-03 | Difficulty and new-game options screen is implemented | `NOT_IMPLEMENTED` | SUR-23 | Difficulty layer absent. | Difficulty is selectable and independently affects combat, survival and puzzle hints. | No difficulty screen, combat/survival/puzzle separation or custom settings exist. | Difficulty UI test and gameplay effect test. |
| UAC-04 | Gameplay HUD shows objective, region, compass, vitals and prompts | `PARTIALLY_IMPLEMENTED` | UAC-21,ACC-03 | HUD exists but is a functional prototype, not the §I.4 acceptance layout. | HUD meets §I.4 with readable vitals, conditions, compass and prompts at 1280×720. | `Phase6UI.BuildHud` creates objective, region, compass, six vitals, toast and prompt areas; values update at runtime. No condition icons, trend warnings, directional audio ring or colour-independent encoding. | HUD acceptance test and 720p capture. |
| UAC-05 | Tidewatch interface provides map, scan, decode and tabs | `PARTIALLY_IMPLEMENTED` | TUL-02,UAC-07 | Only the map surface exists. | Tidewatch has the canon tabs, scan/decode states and battery/pouch feedback. | The map tab is labelled `TIDEWATCH SURVEY` and supports pan, filters, waypoints and objective tracking; no scan, decode, signal, battery or device frame. | Tidewatch interaction test and capture. |
| UAC-29 | Tutorial and control prompts teach every core verb | `PARTIALLY_IMPLEMENTED` | SUR-28 | Tutorial coverage is partial. | Every core verb is taught contextually and can be revisited. | M1 prompts teach movement, interact, bandage and shelter; no tutorial for map, inventory weight, crafting, weather, stealth or combat. | Tutorial coverage matrix and new-player test. |

### P2 — 15 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| EQP-05 | Gloves with climb +5% and two variants | `NOT_IMPLEMENTED` | EQP-01,ENV-27 | Item and effect absent. | Gloves exist in two variants and modify climbing. | No gloves item or climb modifier exists. | Climb test and visual capture. |
| EQP-10 | Clothing changes are restricted to shelters | `NOT_IMPLEMENTED` | EQP-01,SUR-04 | Rule absent. | Clothing can be changed only at a shelter, with a clear prompt. | No clothing-change interaction or shelter restriction exists. | Interaction test at shelter and non-shelter. |
| WLD-11 | Wildlife noise alerts human enemies | `NOT_IMPLEMENTED` | ENM-07,WLD-10 | Cross-system feature absent. | Wildlife noise raises human alert states and can reveal the player. | No human enemy exists, so noise propagation to enemies is untestable and unimplemented. | Alert propagation test. |
| ENM-04 | Meridian Remnants presence is implemented | `NOT_IMPLEMENTED` | STO-05 | Faction presence absent. | Meridian remnants appear through recordings, systems and at least one encounter. | No Meridian Remnant NPC, recording or automated system exists. | Content inventory test. |
| ENM-14 | Wildlife defensive damage is implemented | `PARTIALLY_IMPLEMENTED` | WLD-02 | Only one defensive contact exists. | All authored defensive wildlife behaves correctly within the combat model. | Boar contact deals 5.5 damage every 0.85 s and causes bleeding; no other species damages the player and there is no combat model. | Damage test and capture. |
| ENM-15 | Companion and escort AI is implemented | `NOT_IMPLEMENTED` | CHR-22,TEC-17 | Companion layer absent. | Companions follow, wait, interact and survive mission routes. | No companion, escort, follow or command AI exists. | Companion route test. |
| SUR-11 | Foraging and plant identification are implemented | `PARTIALLY_IMPLEMENTED` | SUR-19 | No identification skill, seasonal availability or poison lookalike. | Foraging requires identification and carries a real risk. | Resource nodes yield fruit, roots, shellfish, cloth, timber, charcoal, sand, cordage and scrap; no identification skill, seasonal availability or poison lookalike. | Forage/identify test. |
| SUR-12 | Fishing is implemented | `NOT_IMPLEMENTED` | SUR-10,ENV-26 | No fishing rod, cast, catch, fish species or water interaction. | Fishing is a viable food route with gear and skill. | No fishing rod, cast, catch, fish species or water fishing interaction exists. | Fishing PlayMode test. |
| SUR-13 | Trapping and snaring are implemented | `NOT_IMPLEMENTED` | SUR-11 | No trap item, placement, catch or bait system. | Trapping is a viable, placeable food route. | No trap item, placement, catch or bait system exists. | Trap placement/catch test. |
| SUR-15 | Food spoilage and storage preservation are implemented | `PARTIALLY_IMPLEMENTED` | SUR-09,SUR-20 | No timed spoilage, cold storage, smoking or drying. | Food spoils over time and can be preserved. | Shellfish has a 12% illness roll and untreated water 25%; no timed spoilage, cold storage, smoking or drying. | Spoilage/preservation test. |
| SUR-16 | Pain, painkiller use and dependence are implemented | `PARTIALLY_IMPLEMENTED` | SUR-01 | No withdrawal, dialogue or ending consequence for painkiller dependence. | Painkiller use has a visible dependence arc and consequence. | Pain value, painkiller relief and a `painkillerHabit` flag at six uses exist; no withdrawal, dialogue or ending consequence. | Dependence arc test. |
| SUR-25 | Camp upgrades and shelter improvement are implemented | `NOT_IMPLEMENTED` | SUR-07 | No upgrade state or built shelter improvement. | Shelter can be repaired and upgraded with persistent benefits. | Shelter roof repair is an M3 summary only; no upgrade state or built improvement. | Shelter upgrade test. |
| SUR-26 | Fast travel and route shortcuts are implemented | `NOT_IMPLEMENTED` | ENV-31 | No fast-travel node, route unlock or shortcut gate. | Unlocked routes shorten travel without breaking pacing. | No fast-travel node, route unlock or shortcut gate exists. | Route unlock/travel test. |
| MIS-39 | Mission markers and objective guidance are implemented | `PARTIALLY_IMPLEMENTED` | MIS-33 | Guidance is minimal and not canon-complete. | Objectives have readable markers, distance and off-screen direction without breaking immersion. | 37 map marker records and `CurrentObjectiveMarker` drive a marker; M1/M2 route markers work. No dynamic path, distance or off-screen indicator. | Marker/guidance PlayMode test. |
| UAC-15 | UI states, feedback and error handling are implemented | `PARTIALLY_IMPLEMENTED` | UAC-04 | Feedback is functional but incomplete. | Every UI state has a designed, readable treatment. | Toasts, status messages, disabled buttons and objective updates exist; no loading, saving, error, conflict or empty-state designs beyond a few labels. | UI state matrix review. |

## Phase 8A — Character, Wildlife and Prop Art (19)

Raise character, wildlife and prop art to the authored realistic budgets and a single cohesive art direction, with 4K head/2K body character textures, 4 LODs and shared shaders.

**Exit criteria.** All P0 items in this phase are `VERIFIED_COMPLETE`; every P1 item is either complete or has a signed deferral; every blocked item has an owner/evidence action. Phase total: 19 requirements.


### P0 — 7 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| CHR-01 | Rowan Hale playable character model meets the realistic character target | `REQUIRES_VISUAL_QUALITY_UPGRADE` | CHR-02,CHR-03 | Target is 60,000 LOD0 triangles, 4 materials, 180 bones, 40 facial blend shapes, 4 LODs, 4K head / 2K body textures; delivered asset is far below and visibly stylised. | Rowan meets the G.2.1 realistic budget and reads as the canon character in face, hands, hair and gear. | `Assets_Custom/Exports/PHASE5_CHARACTER_REGISTER.json`: 4,812 LOD0 triangles, 15 materials, 53 bones, 0 blend shapes, 3 LODs, 1 UV map; skin/hair textures 1K; renders `CHR_Rowan_Phase5_face.png` and `_full.png` show a stylised low-poly interpretation. | Art review against G.2.1, before/after turnarounds, in-engine close-up and performance check. |
| CHR-02 | Rowan rig is a Unity Humanoid avatar with the full skeleton budget | `PARTIALLY_IMPLEMENTED` | CHR-01 | Generic rig works for the slice but does not meet the Humanoid/180-bone target; retargeting to NPCs is unproven. | Rig is Humanoid, retargetable, 180 bones, with 6 hit volumes and all canon actions. | 53-bone generic rig with 30 finger bones and hand anchors (`PHASE5_CHARACTER_REGISTER.json`; `CharacterRigController.cs`). No Unity Avatar, no 180-bone budget, no 6 hit volumes. | Avatar validation, retarget test and hit-volume verification. |
| CHR-03 | Rowan facial blend shapes and lip sync are implemented | `NOT_IMPLEMENTED` | CHR-01 | The 40-shape face and any dialogue lip sync are absent. | 40 facial shapes, visemes and lip sync drive dialogue and emotional beats. | Blender inspection reports `shapekeys []`; no facial animation controller, viseme set or lip-sync track exists. | Blend-shape inventory, viseme test and dialogue capture. |
| VIS-01 | The game reads as realistic and performance-balanced, not stylised low-poly | `REQUIRES_VISUAL_QUALITY_UPGRADE` | CHR-01,WLD-15,ENV-33 | The delivered art is a blockout/stylised interpretation. The Production Bible asks for realistic, performance-balanced art direction. | The whole game reads as a believable southern-ocean island at gameplay and cinematic distance. | Island overview, spawn coast, Rowan and wildlife renders are clearly low-poly and flat-shaded; terrain max 48 m; most materials are URP Lit with simple colours. | Blind art review against the Bible and reference board. |
| VIS-09 | Character art reads as the canon cast at realistic fidelity | `REQUIRES_VISUAL_QUALITY_UPGRADE` | CHR-01,CHR-08 | Character art is far below the 60,000-tri / 4-material / 40-blendshape target. | Every named character reads as a specific, believable person in face, hair, hands and gear. | Rowan is 4,812 tris, 15 materials, 1K maps, 0 blend shapes; renders show a stylised low-poly face and hands. All other named characters are absent. | Character turntables and in-engine close-ups. |
| VIS-19 | Visual cohesion across characters, wildlife, environment, props and UI | `REQUIRES_VISUAL_QUALITY_UPGRADE` | VIS-01,VIS-03,VIS-09 | The game does not read as one art-directed world. | All asset classes share scale, palette, material response and silhouette language. | Assets were authored in separate phases with different proportions, palette and material assumptions; the official PBR props sit beside low-poly generated assets. | Cohesion review across a mixed scene. |
| VIS-20 | The visual target is achievable within the 60 fps frame budget | `REQUIRES_FUNCTIONAL_VERIFICATION` | TEC-14,VIS-01 | The visual upgrade has no proven performance envelope. | The upgraded art holds 1080p Medium 60 fps with measured headroom. | Current art achieves 58.7 fps at Medium largely because it is low-detail; the cost of the realistic upgrade is unmeasured. No GPU profiler capture exists. | Before/after GPU capture and frame-time budget. |

### P1 — 10 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| CHR-04 | Rowan clothing and equipment read at the authored detail target | `REQUIRES_VISUAL_QUALITY_UPGRADE` | CHR-01,EQP-01 | No cloth/hair shader, no worn/dirty states, no garment layering; detail is below the realistic target. | Garments and gear meet the G.2/G.7 material and silhouette targets with worn/clean states. | 15 materials include shirt, trousers, boots, pack, brace, Tidewatch, eyes, hair and lips; textures are 1K; geometry is simple and flat-shaded in renders. | Material/texture review, turnaround capture and cloth/hair shader check. |
| CHR-24 | Shared hair and cloth shaders are used | `NOT_IMPLEMENTED` | CHR-01 | No shader-based hair/cloth treatment. | Hair and cloth use the approved shared shaders with wet/worn response. | Rowan uses distinct URP Lit materials; no shared hair/cloth shader exists. | Shader/material inspection and close-up capture. |
| CHR-26 | Character LODs meet the four-level target | `PARTIALLY_IMPLEMENTED` | CHR-01 | One LOD level short; NPC LODs absent. | Player and named NPCs have 4 LODs at the authored budgets. | Rowan has 3 LODs (4,812 / 3,372 / 2,758 tris), not 4. | LOD inventory and screen-size transition review. |
| EQP-09 | Clothing has worn and clean material states | `NOT_IMPLEMENTED` | EQP-01 | Condition states absent. | Every garment has worn/clean states driven by play. | No worn/clean state, dirt layer or material swap exists. | State transition test and visual capture. |
| WLD-07 | Shared creature shader, three LODs and authored triangle budgets | `PARTIALLY_IMPLEMENTED` | WLD-15 | LOD count is met, but the geometry is low-detail and does not use the authored budget; no shared creature shader. | Species meet G.4 budgets, share the creature shader and keep 3 LODs. | 8 species have 3 LODs and 12–25 bones; triangle counts are 40–1,084, far below the G.4 budgets (boar 958 vs 12,000; deer 720 vs 8,000). Materials include shared fur/feather/eye sets. | Mesh/shader audit and LOD capture. |
| WLD-15 | Wildlife visual fidelity meets the realistic direction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | WLD-07 | Anatomy, fur/feather/shell detail and materials are below the realistic G.4 target. | Wildlife reads as the real species at gameplay distance with correct anatomy and material response. | Renders of boar, deer, macaque, hornbill and crab show low-poly, flat-shaded, stylised anatomy; 40–1,084 triangles; 1K albedo/normal maps. | Art review, turnarounds and in-engine distance captures. |
| TUL-24 | Props meet tier triangle/texture budgets and have collision proxies | `PARTIALLY_IMPLEMENTED` | VIS-11 | No full tier audit; placeholders are primitive; hero props are below tier. | Every prop meets its tier budget and has a collision proxy. | Official wrappers and many props have colliders; no full tier audit, and several placeholder props are primitive shapes. Hero props are far below the 8,000–20,000 tri tier. | Tier/collider audit. |
| VIS-04 | Texture resolution and channel packing follow §G.11 | `PARTIALLY_IMPLEMENTED` | VIS-03 | Resolution policy is partly followed; packing and compression are inconsistent. | Every asset class meets its resolution, compression and channel-packing rule. | Textures: 63×1024², 42×2048², 34×512², 8×4096²; most Rowan maps are 1K, terrain 2K, radio 4K. No consistent BC7/ORM/mask packing audit. | Texture audit and import-setting report. |
| VIS-10 | Wildlife art reads as the real species | `REQUIRES_VISUAL_QUALITY_UPGRADE` | WLD-07,WLD-15 | Wildlife is recognizable but not realistic. | Wildlife has correct anatomy, fur/feather/shell detail and material response. | 8 stylised species at 40–1,084 tris with simple anatomy and 1K maps; boar/deer/crab renders are blocky. | Species turnarounds and distance captures. |
| VIS-11 | Props and equipment read at the authored tier | `REQUIRES_VISUAL_QUALITY_UPGRADE` | TUL-24,VIS-03 | Prop art does not meet the hero/standard/set-dressing tier system. | Every prop meets its tier and reads as a physical, used object. | Official crate/cable/bridge and generated props exist; hero props such as Tidewatch, radio and tools are placeholders or absent; many props are primitives. | Prop tier audit and close-up captures. |

### P2 — 2 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| TUL-25 | Hero props have first-person and third-person versions where needed | `NOT_IMPLEMENTED` | TUL-17 | No first-person prop versions exist. | Hero props have first- and third-person versions where needed. | No first-person prop versions exist. | Prop version inventory. |
| VIS-17 | LODs, culling and transitions preserve silhouette and avoid popping | `PARTIALLY_IMPLEMENTED` | CHR-26 | LOD coverage is partial and untested visually. | Every asset has appropriate LODs with no visible popping at gameplay distance. | Rowan has 3 LODs; wildlife has 3 LODs; most props have none. No screen-size transition review or culling audit. | LOD transition capture and frame-time check. |

## Phase 8B — Environment, Lighting and VFX (12)

Raise the island itself: terrain/geology, coastline, water, sky/weather, foliage, lighting, VFX and environmental storytelling at canon scale or the owner-approved scope.

**Exit criteria.** All P0 items in this phase are `VERIFIED_COMPLETE`; every P1 item is either complete or has a signed deferral; every blocked item has an owner/evidence action. Phase total: 12 requirements.


### P0 — 6 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| ENV-33 | Environment art meets the realistic, performance-balanced direction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | ENV-01,ENV-18,VIS-08 | The environment reads as a stylised blockout, not the realistic island the Bible directs. | The island reads as a believable southern-ocean volcano with realistic terrain, water, foliage and light. | Overview and gameplay renders show a small, low-poly island with flat lighting, simple water and uniform foliage; terrain max 48 m; textures mostly 1K/2K. | Art review, before/after captures and performance check. |
| VIS-02 | Lighting, atmosphere and time-of-day read realistically | `REQUIRES_VISUAL_QUALITY_UPGRADE` | TEC-13 | Lighting is functional but flat and game-like. | Lighting conveys time, weather, interior/exterior contrast and the island's mood. | Realtime directional sun/moon, ambient colour and fog exist; no baked GI, light probes, volumetric light, cloud shadows or authored exposure. | Lighting study captures at dawn/day/dusk/night/storm. |
| VIS-03 | The material and shader library matches §G.10 | `REQUIRES_VISUAL_QUALITY_UPGRADE` | VIS-04 | Material library is ad hoc, not the authored set. | All §G.10 materials exist, share channel packing and compile on both platforms. | 131 materials, mostly URP Lit; custom foliage and water shaders exist; no basalt/limestone/sand/jungle-floor/metal-rust/concrete library with ORM packing and mobile variants. | Material library audit and shader compile report. |
| VIS-05 | Terrain, geology and coastline read as a volcanic island | `REQUIRES_VISUAL_QUALITY_UPGRADE` | ENV-01,ENV-02 | Terrain is a small game slice, not a volcanic island. | Terrain has readable volcanic geology, elevation and coastal erosion at canon scale. | 260 m height field with 48 m max height, simple beach ring and cliffs; no 780 m Mount Vessa, basalt columns, sea stacks, erosion or ridge geology. | Geology/terrain art review and flythrough. |
| VIS-06 | Ocean, shoreline and water read realistically | `REQUIRES_VISUAL_QUALITY_UPGRADE` | ENV-25,VIS-07 | Water is a placeholder surface. | Ocean and shoreline have depth, scale, foam, spray and storm response. | A flat ocean plane with a simple shader, shore foam and no refraction, depth absorption, waves, spray or underwater volume. | Water study captures and performance check. |
| VIS-08 | Foliage density, variety and canopy read as a tropical jungle | `REQUIRES_VISUAL_QUALITY_UPGRADE` | ENV-18 | Jungle is sparse and uniform. | Jungle has layered canopy, variety, density and believable scale. | 12 species and 1,666 planted instances; low uniform canopy; no emergent layer, lianas, epiphytes, ground litter or wind-driven density. | Canopy flythrough and density metrics. |

### P1 — 6 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| ENV-18 | Jungle and forest canopy are authored | `PARTIALLY_IMPLEMENTED` | ENV-08 | Forest slice, not the canon jungle. | Jungle has emergent/canopy/understory layers, trails and landmarks. | 12 species and 1,666 instances create a readable forest; canopy is low and uniform, with no 28 km² basin or vertical layering. | Canopy capture and density measurement. |
| TEC-13 | Lighting is baked where appropriate and meets the lighting budget | `PARTIALLY_IMPLEMENTED` | VIS-02 | Lighting is realtime-only and unmeasured. | Baked/realtime lighting meets the §N budget and reads at all times of day. | Realtime directional light, ambient and local URP Volumes; no lightmaps, light probes beyond basic setup or baked GI; no lighting budget measurement. | Lighting capture and frame-time measurement. |
| VIS-07 | Sky, weather and storm VFX read realistically | `REQUIRES_VISUAL_QUALITY_UPGRADE` | VIS-06,VIS-12 | Weather is functional, not cinematic. | Sky and weather communicate the southern-ocean climate and storm danger. | Procedural skybox, rain particles and wind; no volumetric clouds, lightning bolts, storm wall, wet-surface response or weather transitions. | Weather sequence captures. |
| VIS-12 | VFX library covers weather, combat, signal and interaction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | VIS-07 | VFX coverage is minimal. | All §G.12 effects exist, are pooled, culled and photosensitivity-reviewed. | Rain, wind and simple particles exist; no blood, muzzle flash, smoke, embers, signal burst, Hard Pulse, resonance shimmer, crystal glow or component spark. | VFX inventory and capture. |
| VIS-13 | Post-processing and colour grading create a authored look | `REQUIRES_VISUAL_QUALITY_UPGRADE` | VIS-02 | Post-processing is local and minimal. | A global grade and per-region looks support the story and remain readable. | URP Volumes provide vignette, colour adjustments, grain and chromatic aberration in five dread zones; no global grade, bloom, depth of field, motion blur or per-region look. | Grade comparison captures. |
| VIS-18 | Environmental storytelling detail density supports the island's history | `REQUIRES_VISUAL_QUALITY_UPGRADE` | ENV-30 | Detail density is sparse and uneven. | Every landmark tells its story through authored props, wear and layout. | Wreck debris, dune shelter, camp props, lintel carving, relay and Meridian fragments exist; most landmarks, interiors and settlement detail are absent. | Landmark walkthrough and detail capture. |

## Phase 8C — Animation, Audio and Cinematic Polish (12)

Polish motion, audio and cinematic presentation: animation weight, footsteps/foley/voice/music, the 18 cinematics, UI motion and the final mix.

**Exit criteria.** All P0 items in this phase are `VERIFIED_COMPLETE`; every P1 item is either complete or has a signed deferral; every blocked item has an owner/evidence action. Phase total: 12 requirements.


### P0 — 2 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| UAC-20 | Gameplay SFX coverage is implemented | `PARTIALLY_IMPLEMENTED` | UAC-17 | SFX coverage is narrow. | Every gameplay action has an authored, spatialised sound. | 18 synthesized WAVs cover wildlife calls, water splash, butterfly wing, rain and ambience; no footsteps, gear, crafting, UI, damage, radio, weapon or cinematic SFX. | SFX event inventory and playback test. |
| VIS-15 | Cinematic framing, lighting and composition are authored | `REQUIRES_VISUAL_QUALITY_UPGRADE` | UAC-31 | No cinematic visual language. | Every cinematic has authored framing, lighting, composition and pacing. | No cinematics exist; only five text cards. | Cinematic review reel. |

### P1 — 9 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| CHR-07 | Rowan animation quality meets the realistic target | `REQUIRES_VISUAL_QUALITY_UPGRADE` | CHR-06 | Clips are functional but not assessed as realistic; locomotion, transitions and interaction weight need art direction. | Locomotion, transitions and interactions read naturally at gameplay and cinematic distance. | Nine clips exist and pass functional tests; no frame-by-frame quality review, no motion-capture/retarget polish, no facial layer. | Animation review reel, transition capture and motion-quality sign-off. |
| CHR-27 | Character footsteps, gear and voice audio are implemented | `NOT_IMPLEMENTED` | TEC-18 | Character audio layer absent. | Surface-aware footsteps, gear foley and player effort/voice are implemented. | No footstep system, gear foley or player voice; audio bank contains only ambience and wildlife SFX. | Audio event test and mix capture. |
| WLD-08 | Wildlife animation sets match the authored behaviour | `PARTIALLY_IMPLEMENTED` | WLD-07 | Animation sets are broad but omit key behaviour and the absent species. | Every species has its full idle/locomotion/behaviour/death set. | Actions per species: macaque 8, boar 7, deer 7, monitor 9, junglefowl 9, hornbill 9, crab 4, butterfly 2. Missing canon actions include boar root/charge/die, crab die and the four absent species. | Animation inventory and behaviour-driven playback test. |
| UAC-19 | Music score and adaptive music are implemented | `NOT_IMPLEMENTED` | UAC-17 | Music absent. | Music supports exploration, tension, combat and endings with adaptive layers. | No music clip, composer asset, adaptive layer or music bus exists. | Music cue sheet and playback test. |
| UAC-22 | Spatial audio, occlusion and reverb zones are implemented | `PARTIALLY_IMPLEMENTED` | TEC-18 | Basic 3D audio only. | Audio occludes, reverberates by space and mixes by state. | Wildlife one-shots use 3D AudioSources; no occlusion, reverb zone, mixer snapshot or distance filtering exists. | Spatial audio test and capture. |
| UAC-30 | UI visual art meets the authored direction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | VIS-14 | No icon set, texture, typographic system, motion or platform-safe layout. | UI reads as a coherent, legible survival interface with authored icons and motion. | UGUI panels use flat colours, default fonts and simple rectangles; functional but not the production UI art direction. | UI art review and 720p/1080p captures. |
| UAC-31 | Cinematic visual language meets the authored direction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | UAC-26 | No cinematic visual language to assess. | Cinematics use authored framing, lighting, sound and pacing. | Only five text cards exist; no camera language, lighting, composition or sound design has been authored. | Cinematic review reel. |
| VIS-14 | UI art and typography meet the production direction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | UAC-30 | UI is a functional prototype. | UI has authored iconography, type, texture, motion and responsive layout. | Flat UGUI panels, default font and simple rectangles; no icon set, texture, motion or responsive layout. | UI art review and 720p/1080p captures. |
| VIS-16 | Animation reads with weight, intention and emotion | `REQUIRES_VISUAL_QUALITY_UPGRADE` | CHR-07,WLD-08 | Animation is functional but stiff. | Locomotion, interactions and cinematics read naturally and emotionally. | Nine functional Rowan clips and simple wildlife actions; no facial layer, motion capture, additive layers or cinematic animation. | Animation review reel and transition capture. |

### P2 — 1 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| WLD-13 | Wildlife calls and flee audio are implemented | `PARTIALLY_IMPLEMENTED` | TEC-18 | Calls exist, but the full behaviour audio and mix are incomplete. | Every species has call, flee, death and interaction audio on a mixer bus. | 18 WAV clips including bird calls, boar grunt, deer alarm, macaque call, hornbill call, water splash, insect/frog beds; 3D one-shot AudioSources on 8/8 prefabs. No death/hunt sounds; no mix bus. | Audio inventory and spatial playback test. |

## Phase 9 — Technical, Performance and Accessibility (41)

Make the game technically shippable: performance at 1080p Medium 60 fps, Windows/Apple Silicon builds, streaming, input remapping, audio buses, accessibility A-01–A-17 and platform verification.

**Exit criteria.** All P0 items in this phase are `VERIFIED_COMPLETE`; every P1 item is either complete or has a signed deferral; every blocked item has an owner/evidence action. Phase total: 41 requirements.


### P0 — 19 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| UAC-14 | Settings screen exposes display, audio, controls and accessibility options | `PARTIALLY_IMPLEMENTED` | ACC-01 | Only a minimal subset exists. | Settings covers every §I.14 category with persisted values and defaults. | Settings has sensitivity, volume, invert look, subtitles and fullscreen toggles; no key remap, audio buses, difficulty, colourblind, text scale, motion or screen reader. | Settings persistence test and UI coverage audit. |
| UAC-16 | UI acceptance summary §I.17 is met | `PARTIALLY_IMPLEMENTED` | ACC-08,UAC-04 | Only part of §I.17 is satisfied. | All §I.17 criteria pass at 1280×720 and 1920×1080. | Inventory, prompts, map and journal pass functional tests; layout, text scale, contrast, gamepad focus and accessibility acceptance are not met. | §I.17 acceptance checklist and captures. |
| UAC-17 | Audio mixer with master/music/SFX/voice/UI buses is implemented | `NOT_IMPLEMENTED` | TEC-18 | Audio architecture absent. | Five buses, mono downmix and dynamic-range compression work and persist. | No `AudioMixer` asset or bus routing exists; `SettingsService` explicitly notes volume is deferred until a mixer ships. | Mixer routing test and audio capture. |
| UAC-23 | Audio acceptance tests T-ACC-01..09 pass | `NOT_IMPLEMENTED` | ACC-01 | Accessibility audio tests absent. | All T-ACC tests pass with evidence. | No subtitle, cue-parity, colour-independence, motion, text-scale, remap, motor, mix or screen-reader test exists. | T-ACC test report. |
| ACC-01 | A-01 Subtitles for all voiced content, speaker names, three sizes and opacities | `PARTIALLY_IMPLEMENTED` | UAC-11 | Toggle only; the feature is absent. | All voiced lines have subtitles with speaker names and three size/opacity options. | A persisted `Subtitles` toggle exists in menu/settings, but there is no subtitle renderer, no voiced content, no size or opacity control. | T-ACC-01 subtitle coverage test. |
| ACC-02 | A-02 Subtitle timing is readable and controllable | `NOT_IMPLEMENTED` | ACC-01 | Feature absent. | Lines last 2–6 s or hold, and never advance before readable. | No subtitle timing, hold control or line-length rule exists. | T-ACC-01 timing test. |
| ACC-03 | A-03 Eight-sector directional audio cue ring | `NOT_IMPLEMENTED` | UAC-04 | Feature absent. | Critical sounds show direction with colour plus shape. | No directional audio ring or visual cue for gameplay-critical sound exists. | T-ACC-02 cue-parity test. |
| ACC-04 | A-04 Colour independence for every colour state | `PARTIALLY_IMPLEMENTED` | ACC-05 | No audited colour-independence pass. | Every colour state carries a shape, icon or label. | Most UI states use text labels, but map markers, vitals and world states rely on colour without a systematic shape/icon alternative. | T-ACC-03 colour-independence audit. |
| ACC-05 | A-05 Protan, deutan, tritan and custom colourblind presets | `NOT_IMPLEMENTED` | ACC-04 | Feature absent. | Four presets apply to UI, Tidewatch, map and frame console. | No colourblind preset or shader/LUT exists. | T-ACC-03 preset capture. |
| ACC-07 | A-07 Photosensitivity-safe flashes and burst | `NOT_IMPLEMENTED` | VIS-12 | Feature absent. | No full-screen luminance change above 3 Hz; burst is static. | No flash limiter, static burst or >3 Hz luminance guard exists. | T-ACC-04 flash test. |
| ACC-08 | A-08 Text scale 100–150% with reflow at 1280×720 | `NOT_IMPLEMENTED` | UAC-16 | Feature absent. | Text scales 100–150% without clipping at 1280×720. | UGUI text is fixed-size; no scale setting or reflow test exists. | T-ACC-05 text-scale capture. |
| ACC-10 | A-10 Full keyboard, mouse and gamepad remapping with conflict flags | `NOT_IMPLEMENTED` | TEC-07 | Feature absent. | Every action remaps on all devices and conflicts are flagged. | Input is legacy `Input.GetKey` with hard-coded keys; no remap screen, gamepad support or conflict detection. | T-ACC-06 remap test. |
| ACC-14 | A-14 Separate master/music/SFX/voice/UI buses, mono downmix and compression | `NOT_IMPLEMENTED` | UAC-17 | Feature absent. | Five buses, mono downmix and DRC work. | No AudioMixer or bus routing exists. | T-ACC-08 mix test. |
| TEC-07 | Input System package, gamepad support and remapping are implemented | `PARTIALLY_IMPLEMENTED` | ACC-10 | Only legacy keyboard/mouse input. | Input System actions support keyboard, mouse and gamepad with remapping. | `activeInputHandler: 0` (legacy input); keyboard/mouse works; no Input System package, gamepad bindings or remap UI. | Input device test and remap test. |
| TEC-11 | AudioMixer, snapshots and spatial audio architecture exist | `NOT_IMPLEMENTED` | UAC-17 | Audio architecture absent. | Mixer, snapshots and spatial settings meet §J. | No mixer, snapshot, bus or spatial audio settings exist. | Mixer test and capture. |
| TEC-14 | 1080p Medium 60 fps target is met | `PARTIALLY_IMPLEMENTED` | TEC-15 | Target missed at Medium and above; no profiler capture identifies the bottleneck. | 1080p Medium holds 60 fps on the target envelope with frame-time evidence. | Phase 6 macOS x86_64 development player: 1080p Low 64.7, Medium 58.7, High 45.5, Ultra 34.1 FPS; 720p Ultra 34.4 FPS. Medium is 1.3 FPS short of the 60 fps target; High/Ultra are well below. | Profiler capture, per-pass GPU/CPU breakdown and 10-minute soak. |
| TEC-18 | Audio architecture supports buses, voice, music and spatialisation | `NOT_IMPLEMENTED` | TEC-11 | Audio architecture absent. | Audio architecture meets §J and supports all content types. | No mixer, voice limiter, music layer or spatial audio manager exists. | Audio architecture review. |
| TEC-23 | Player builds are native to each target platform | `PARTIALLY_IMPLEMENTED` | TEC-20 | Architecture coverage is incomplete. | macOS is universal/Apple Silicon and Windows is x86_64 IL2CPP. | macOS player is x86_64 only; Unity warns Intel macOS support is deprecated. No Apple Silicon or Windows IL2CPP build was produced. | Architecture inspection and launch test. |
| TEC-28 | Profiler and frame-capture evidence exist for the performance claim | `NOT_IMPLEMENTED` | TEC-14 | Bottleneck unknown. | Profiler and GPU captures explain the frame time and support optimisation. | No Unity Profiler capture, GPU trace or frame-time graph is stored; only FPS summaries in the smoke log. | Profiler capture review. |

### P1 — 18 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| SUR-23 | Difficulty modes and survival tuning are implemented | `NOT_IMPLEMENTED` | UAC-03 | No difficulty screen or combat/survival/puzzle separation. | Difficulty axes are independent and persist. | No difficulty screen, combat/survival/puzzle separation or custom sliders. | Difficulty effect test. |
| MIS-34 | Chapter select, replay and mission checkpointing exist | `NOT_IMPLEMENTED` | MIS-33 | Cannot replay or recover a mission without a full save. | Completed missions are replayable and checkpointed without corrupting campaign state. | No chapter select, replay, checkpoint menu or per-mission save point exists; only a single autosave slot. | Chapter-select test and checkpoint restore test. |
| MIS-38 | Per-mission save points and autosave cadence are implemented | `PARTIALLY_IMPLEMENTED` | MIS-33 | No per-mission save points, chapter slots or quicksave. | Save points exist at the matrix's authored beats and restore mission state exactly. | A single version-2 autosave and manual save exist; save points are not tied to the mission matrix. | Save-point capture and restore test. |
| UAC-01 | Boot sequence and main menu are implemented | `PARTIALLY_IMPLEMENTED` | UAC-02 | Menu functions, but the phase label is stale and there is no canon C01 hand-off. | Boot and menu present the correct build identity and flow into the canon opening. | `MainMenu.unity` and `MainMenuController` provide New Game, Continue, Settings and Quit. The menu header still reads `PHASE 5 · LIVING ISLAND` while loading `Island_Phase6`, so the build identity is wrong. | Menu smoke test and screenshot review. |
| UAC-13 | Pause and save UI are implemented | `PARTIALLY_IMPLEMENTED` | UAC-14 | Pause/save exists but is fused into settings. | Pause, resume, save, load and quit are separate, readable and safe. | Escape opens the Settings tab with Save Now and Return to Main Menu; there is no dedicated pause overlay, resume countdown or save-slot list. | Pause/save PlayMode test. |
| ACC-06 | A-06 Independent motion reduction for shake, sway, FOV, blend and bob | `NOT_IMPLEMENTED` | UAC-14 | Feature absent. | Each motion source scales to zero independently. | No motion-reduction settings or camera layers exist. | T-ACC-04 motion test. |
| ACC-09 | A-09 High-contrast theme with 4.5:1 body text | `NOT_IMPLEMENTED` | UAC-16 | Feature absent. | Body text meets 4.5:1 and prompts 3:1. | No high-contrast theme or measured contrast ratios exist. | T-ACC-05 contrast measurement. |
| ACC-11 | A-11 Hold/toggle for sprint, aim, interact, crouch, Listen and tune | `NOT_IMPLEMENTED` | ACC-10 | Feature absent. | Each action supports hold or toggle. | Sprint/crouch are hold-only; no toggle options exist. | T-ACC-06 input-mode test. |
| ACC-12 | A-12 Motor tolerance: no more than two inputs/second and hold alternatives | `NOT_IMPLEMENTED` | ACC-11 | Feature absent. | No mandatory rapid repeat; timed actions have holds. | No motor-tolerance audit, rapid-repeat guard or hold alternative exists. | T-ACC-07 motor audit. |
| ACC-13 | A-13 Independent combat, survival and puzzle-hint difficulty | `NOT_IMPLEMENTED` | UAC-03 | Feature absent. | Three difficulty axes are independent and do not lock content. | No difficulty settings at all. | T-ACC-07 difficulty test. |
| ACC-15 | A-15 Pause anywhere except the skippable C01 | `PARTIALLY_IMPLEMENTED` | UAC-13,UAC-27 | Partial and unverified for cinematics. | Pause works in gameplay and every cutscene except C01. | Escape opens Settings during gameplay; there are no cutscenes to test, and no pause guard exists for future cinematics. | T-ACC-08 pause test. |
| ACC-16 | A-16 Readable frame console with numbers and words | `NOT_IMPLEMENTED` | UAC-12 | Dependent feature absent. | Demand, charge and forecast are shown as numbers and words. | No frame console exists. | T-ACC-03 frame-console review. |
| ACC-17 | A-17 Platform screen reader for menus, settings and objectives | `NOT_IMPLEMENTED` | UAC-14 | Feature absent. | Menu labels, settings and objectives are exposed to the platform screen reader. | No accessibility API, semantic labels or screen-reader bridge exists. | T-ACC-09 screen-reader test. |
| TEC-08 | Addressables and streaming manage assets by region | `NOT_IMPLEMENTED` | TEC-03 | Single-scene direct references only. | Region content streams through Addressables with memory budgets. | No Addressables package, groups, labels, async loader or region streaming exists. | Streaming test and memory capture. |
| TEC-20 | Build pipeline is reproducible and automated | `PARTIALLY_IMPLEMENTED` | TEC-05 | Manual build process. | One command produces a versioned, hashed build for each platform. | Editor build scripts and validation menus exist; builds are run manually, with no CI, artifact manifest or deterministic version stamp. | Clean build from a fresh clone and artifact verification. |
| TEC-21 | Memory and leak budgets are met | `PARTIALLY_IMPLEMENTED` | TEC-14 | Memory is observed, not budgeted. | Memory stays within budget across a 10-minute soak with no growth. | Phase 6 shutdown reports ~831,160 bytes of allocations; no per-scene memory budget, leak trend or 10-minute soak. | Memory profiler soak and leak report. |
| TEC-25 | Region loading, streaming and transition budgets are implemented | `NOT_IMPLEMENTED` | TEC-08 | Streaming absent. | Region transitions meet the 1.5 s target and preserve state. | One scene loads synchronously; no region transition, async load or 1.5 s budget measurement. | Transition timing test. |
| TEC-26 | Crash, error and corrupted-save handling are implemented | `PARTIALLY_IMPLEMENTED` | TEC-04 | Save resilience exists; general error handling does not. | Corrupt saves, missing assets and runtime errors fail safely with a readable message. | `SaveGameService` validates version, backs up previous-good files and recovers from unreadable saves; no global error boundary, crash reporter or telemetry. | Corruption injection test and error-path test. |

### P2 — 4 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| TEC-19 | All player-facing text is externalised and localisable | `NOT_IMPLEMENTED` | UAC-16 | Localisation readiness absent. | All text is in string tables with locale switching and font coverage. | Strings are hard-coded in C# and scene text; no string table, locale or font fallback. | String-table audit and pseudo-localisation test. |
| TEC-22 | Shader variants are measured and stripped | `NOT_IMPLEMENTED` | TEC-14 | Variant control absent. | Variant count is measured and stripped per platform. | No shader variant collection, stripping report or keyword audit exists. | Variant build report. |
| TEC-27 | Assembly definitions and code boundaries are clean | `PARTIALLY_IMPLEMENTED` | TEC-02 | Code structure is functional but not enforced. | Assemblies enforce system boundaries and compile without cyclic references. | Runtime code is under `LastSignal.*` namespaces with some assembly definitions; no enforced layer boundaries or static analysis. | Assembly dependency graph and build. |
| TEC-29 | Continuous integration runs validation and tests | `NOT_IMPLEMENTED` | TEC-20 | All gates are manual. | CI runs validation, EditMode, PlayMode and build on every change. | No CI configuration, automated test runner or nightly artifact exists. | CI pipeline run. |

## Phase 10 — Final Verification and Release (7)

Prove the result: full mission/campaign regression, Windows/4K/controller evidence where available, performance soak, save-corruption tests, accessibility sign-off, and release-candidate packaging.

**Exit criteria.** All P0 items in this phase are `VERIFIED_COMPLETE`; every P1 item is either complete or has a signed deferral; every blocked item has an owner/evidence action. Phase total: 7 requirements.


### P0 — 3 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| MIS-35 | Mission test coverage matches the authored matrix | `PARTIALLY_IMPLEMENTED` | MIS-01 | Only 2 of 31 missions have any test. | Every mission has its authored positive, failure and recovery tests. | M1/M2 have PlayMode route coverage within 29/29 Phase 6 tests; the matrix's T-M07-01..T-M30-04 cases do not exist. | Per-mission test report with traceability to the matrix. |
| TEC-15 | Windows build runs and matches macOS behaviour | `BLOCKED` | TEC-14 | Platform parity is unverified; cannot be closed on this Mac. | Windows build launches, completes the smoke suite and matches macOS results. | A Phase 4 Windows build exists (680,568,495 bytes) but was never executed; no Windows host or RTX 5050 is available. Phase 6 built macOS only (735,435,865 bytes). | Windows smoke run and platform comparison. |
| TEC-31 | Save corruption, migration and backup recovery are fault-injection tested | `REQUIRES_FUNCTIONAL_VERIFICATION` | TEC-04 | The recovery code exists but has no adversarial test evidence; a failed recovery could lose a campaign. | Corrupt, truncated, future-version and interrupted-write saves recover without data loss or crash. | `SaveGameService` implements version checks, `.bak` backup, migration from v1 to v2 and unreadable-file fallback. Phase 6 tested normal round-trips, not corrupted, truncated, future-version or interrupted-write files. | Fault-injection test matrix and recovered-save diff. |

### P1 — 3 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| TEC-16 | True 4K performance is verified | `BLOCKED` | TEC-14 | 4K claim cannot be made. | 4K target is measured on the competition envelope or explicitly descoped by the owner. | No 4K display, capture device or GPU with headroom is available; only 1080p and 720p were measured. | 4K capture and frame-time report. |
| TEC-24 | Physical controller support is verified | `BLOCKED` | TEC-07 | Cannot verify controller play. | A physical controller completes the smoke route with correct prompts. | No controller hardware is available; no gamepad input path exists to test. | Controller smoke test. |
| VIS-21 | Visual evidence covers every region, character and key asset | `PARTIALLY_IMPLEMENTED` | VIS-19 | Evidence is partial and cannot support a visual sign-off. | A complete capture set covers every region, character, enemy, prop tier, UI state and cinematic. | Evidence folders contain Rowan face/full, boar/deer and island/spawn renders; there are no captures for most regions, all absent characters, UI states or cinematics. | Evidence index completeness check. |

### P2 — 1 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| TEC-30 | Technical documentation and traceability are current | `PARTIALLY_IMPLEMENTED` | TEC-27 | Documentation is phase-based, not architecture-based. | Architecture, data schemas and decisions are documented and linked to tests. | Phase reports, evidence indexes and this audit exist; no architecture decision records, API docs or up-to-date system diagrams. | Documentation review. |

## Owner Decision and Owner-Gated Queue (5)

Owner decisions that block or rescope work, plus the integration task gated by the radio purchase. These cannot be closed by the team alone.

**Exit criteria.** Every owner decision is signed or explicitly deferred with a dated record; every owner-gated requirement has a go/no-go. Phase total: 5 requirements.


### P0 — 5 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| GOV-09 | Official Fab Military Radio is acquired and imported | `BLOCKED` | — | Official radio slot remains empty. No licensed file, hash or import verification exists. | A licensed Military Radio file exists, has a recorded hash and licence, and is imported and tested. | `PROV_Radio_Prototype` records the official radio as `PAID_NOT_ACQUIRED`; the in-project radio is a Poly Haven CC0 prototype, explicitly non-official. Listing shows USD 0 Personal / USD 10.99 Professional; owner decision unresolved. | File/hash/licence check, Unity import validation and in-scene placement capture. |
| GOV-10 | Production Bible §A.6.2 correction is approved and published | `REQUIRES_OWNER_APPROVAL` | — | Authoritative text is stale. Corrected text must be approved for v1.4; v1.3 must remain preserved. | Owner signs the correction; v1.4 carries the approved paragraph and a change-log entry; v1.3 remains byte-identical. | `Documentation/04_Audit/PRODUCTION_BIBLE_A.6.2_CORRECTION_PROPOSAL.md`; status `PENDING_OWNER_APPROVAL`; the v1.3 text still says all four assets are unacquired and treats authentication as the only blocker. | Signed approval record and version diff. |
| GOV-11 | Official asset register matches current acquisition state | `REQUIRES_OWNER_APPROVAL` | GOV-10 | Authoritative register contradicts provenance and project files. It must be corrected or explicitly superseded. | Register is reissued with 3 acquired + 1 blocked, or a signed supersession note is added; hashes and licence rows reconcile. | `Documentation/Assets/GAMORA_Official_Asset_Register.md` still records all four as `NOT ACQUIRED`, but `PROV_Wooden_Crate`, `PROV_Power_Cable` and `PROV_Bridge` record `ACQUIRED_AND_VERIFIED` and Phase 3 records integration. | Register-to-provenance cross-check and owner signature. |
| TUL-23 | Official Military Radio is integrated as the hero radio | `NOT_IMPLEMENTED` | GOV-09 | Official radio is not acquired; the prototype is explicitly non-official. | The official radio is licensed, imported and used as the hero radio. | The official radio is `PAID_NOT_ACQUIRED`; the in-project radio is a Poly Haven CC0 prototype explicitly marked non-official. | Licence/hash check and in-scene capture. |
| GOV-13 | Canon-scale world target is confirmed or formally descoped | `REQUIRES_OWNER_APPROVAL` | ENV-01,ENV-02,ENV-03 | Without an owner decision, Phase 7B cannot know whether to build the canon island or revise the target. Building 214 km² is a multi-year content effort, not a phase task. | The owner signs either the full canon-scale target or a formally revised playable envelope, and the Story/Production Bible change is recorded. | The Story Bible requires a 214 km² Vessa Island with a 70.3 km² playable envelope and 780 m Mount Vessa. The project contains a 260 m × 260 m southern slice with a 48 m maximum height. No signed scope decision reconciles the two. | Signed scope decision and Bible change-log entry. |

## Evidence Acquisition Queue (1)

Acquire missing external evidence so the audit can be re-checked against the primary source.

**Exit criteria.** The missing source is acquired and mapped, or a signed exception records why the audit will proceed without it. Phase total: 1 requirements.


### P1 — 1 requirements

| ID | Requirement | Status | Dependencies | Rationale / gap | Acceptance criteria | Required implementation evidence | Test |
|---|---|---|---|---|---|---|---|
| GOV-12 | External GAMORA 2026 organiser brief and judging rubric are available | `SOURCE_NOT_AVAILABLE` | — | Cannot independently verify the external competition wording, weighting or submission rules. | The organiser brief is added to the audit evidence set and the compliance mapping is re-checked against it. | No organiser brief or judging rubric file was found in `Documentation/`; the audit uses Production Bible §H and `GAMORA_Compliance_Checklist.md` as the available proxy. | Document comparison against §H and the compliance checklist. |

## 3. Blocked items and external dependencies

These items cannot be closed by the team alone. They remain allocated to Phase 10
or the Owner queue and must not be reported as passed.

| ID | Requirement | Blocker | Required action |
|---|---|---|---|
| GOV-09 | Official Fab Military Radio is acquired and imported | Official radio slot remains empty. No licensed file, hash or import verification exists. | A licensed Military Radio file exists, has a recorded hash and licence, and is imported and tested. |
| TEC-15 | Windows build runs and matches macOS behaviour | Platform parity is unverified; cannot be closed on this Mac. | Windows build launches, completes the smoke suite and matches macOS results. |
| TEC-16 | True 4K performance is verified | 4K claim cannot be made. | 4K target is measured on the competition envelope or explicitly descoped by the owner. |
| TEC-24 | Physical controller support is verified | Cannot verify controller play. | A physical controller completes the smoke route with correct prompts. |

The Windows/RTX 5050 build, true-4K measurement and physical-controller test are
the three external verification blockers. The Military Radio is a fourth,
commercial decision. None of these can be replaced by a claim.

## 4. Owner decision queue

| ID | Decision | Why it blocks | Acceptance |
|---|---|---|---|
| GOV-09 | Official Fab Military Radio is acquired and imported | Official radio slot remains empty. No licensed file, hash or import verification exists. | A licensed Military Radio file exists, has a recorded hash and licence, and is imported and tested. |
| GOV-10 | Production Bible §A.6.2 correction is approved and published | Authoritative text is stale. Corrected text must be approved for v1.4; v1.3 must remain preserved. | Owner signs the correction; v1.4 carries the approved paragraph and a change-log entry; v1.3 remains byte-identical. |
| GOV-11 | Official asset register matches current acquisition state | Authoritative register contradicts provenance and project files. It must be corrected or explicitly superseded. | Register is reissued with 3 acquired + 1 blocked, or a signed supersession note is added; hashes and licence rows reconcile. |
| TUL-23 | Official Military Radio is integrated as the hero radio | Official radio is not acquired; the prototype is explicitly non-official. | The official radio is licensed, imported and used as the hero radio. |
| GOV-13 | Canon-scale world target is confirmed or formally descoped | Without an owner decision, Phase 7B cannot know whether to build the canon island or revise the target. Building 214 km² is a multi-year content effort, not a phase task. | The owner signs either the full canon-scale target or a formally revised playable envelope, and the Story/Production Bible change is recorded. |

## 5. Evidence acquisition queue

| ID | Missing source | Why it matters | Acceptance |
|---|---|---|---|
| GOV-12 | External GAMORA 2026 organiser brief and judging rubric are available | Cannot independently verify the external competition wording, weighting or submission rules. | The organiser brief is added to the audit evidence set and the compliance mapping is re-checked against it. |

## 6. Traceability rules

- Every row in this register carries the same ID as the canon or visual audit.
- `MASTER_AUDIT_EVIDENCE_INDEX.md` records the source hashes and the evidence
  standard.
- A phase report must list, for each ID, the evidence path and test result that
  closes it.
- A requirement may be re-scoped only by an owner-approved change to the Story
  Bible or Production Bible; the change must be recorded in the document change
  log and the old version preserved.
- The Phase 6 verdict remains `PARTIALLY COMPLETE`. This register does not
  retroactively close Phase 6 requirements.

## 7. What this register does not do

- It does not start Phase 7.
- It does not create scenes, missions, characters, prefabs or art.
- It does not edit the Story Bible v1.5 or Production Bible v1.3.
- It does not convert a missing feature into a visual task or a visual task into
  a functional claim.
- It does not promise that the 214 km² canon island is feasible within the
  competition schedule. That is exactly why `GOV-13` is an owner decision.
