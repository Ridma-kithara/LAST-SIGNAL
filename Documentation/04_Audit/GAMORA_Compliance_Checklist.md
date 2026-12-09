# LAST SIGNAL — GAMORA 2026 COMPLIANCE CHECKLIST

**Project:** LAST SIGNAL
**Team:** NEXUS FORGE
**Studio:** RK VANTAGE GAMES
**Competition:** GAMORA 2026 — Gaming Buildathon & Interactive Expo
**Organisers:** Software Engineering Student Association, in collaboration with the IEEE Student Branch, University of Kelaniya
**Document version:** 1.1
**Date:** 29 November 2026
**Status:** COMPLIANT AT DOCUMENTATION LEVEL; BUILD VERIFICATION PENDING

---

## A. HOW TO READ THIS CHECKLIST

### A.1 What is being assessed

This checklist assesses whether the LAST SIGNAL documentation specifies a game that satisfies the GAMORA 2026 official game topic. It does not assess a built game, because no build exists. Every status is therefore one of:

| Status | Meaning |
|---|---|
| MET (DESIGN) | The documentation specifies the requirement fully and consistently |
| MET (PARTIAL) | The documentation specifies the requirement, but a named sub-part depends on a build or an external input |
| OPEN | The requirement cannot be assessed until an external item is resolved |
| NOT MET | The documentation does not satisfy the requirement |

### A.2 The honesty rule

A documentation set cannot make a game compliant. It can only specify a compliant game. This checklist is explicit about that boundary. Where a requirement is satisfied by design and not by a running build, the status says so. No row claims a verified build.

### A.3 Source of the requirements

The requirements are taken verbatim from the official GAMORA 2026 game topic document, page 4, "Core Requirements (Minimum)". The seven requirements are:

1. A single-player game that can be played offline.
2. An explorable island environment.
3. At least one meaningful challenge, such as a puzzle, hazard, or enemy.
4. Item collection and interaction.
5. A communication-restoration objective (e.g., repairing a radio tower).
6. A clear and successful ending.
7. Meaningful use of the organizer-provided assets.

The same document sets the genre, setting and main objective:

- **Genre:** single-player survival adventure.
- **Setting:** a mysterious, isolated tropical island.
- **Main objective:** explore the island, overcome challenges, restore a damaged communication system, and send a rescue signal to escape.

---

## B. COMPLIANCE SUMMARY

| # | Requirement | Status | Primary evidence |
|---|---|---|---|
| 1 | Single-player, offline | MET (DESIGN) | Part 1 §M.2.1; Part 2 §A, §P |
| 2 | Explorable island | MET (DESIGN) | Part 1 §C, §F; Part 2 §F |
| 3 | Meaningful challenge | MET (DESIGN) | Part 1 §I; Part 2 §B, §D, §E |
| 4 | Item collection and interaction | MET (DESIGN) | Part 1 §I.3; Part 2 §B.5, §B.6 |
| 5 | Communication restoration | MET (DESIGN) | Part 1 §J; Part 2 §B.16, §E |
| 6 | Clear successful ending | MET (DESIGN) | Part 1 §K; Part 2 §B.18 |
| 7 | Organizer assets | MET (PARTIAL) | Part 1 §M.3; Part 2 §H; Asset reports |
| — | Genre match | MET (DESIGN) | Part 1 §B.1 |
| — | Setting match | MET (DESIGN) | Part 1 §C |
| — | Main objective match | MET (DESIGN) | Part 1 §B.2, §G |

Seven of seven minimum requirements are specified. One (requirement 7) is partial because the four assets are not yet downloaded; the documentation specifies their meaningful use, but the files do not exist locally.

---

## C. REQUIREMENT 1 — SINGLE-PLAYER, OFFLINE

### C.1 Requirement

"A single-player game that can be played offline."

### C.2 How the design satisfies it

| Property | Specification | Location |
|---|---|---|
| Player count | One | Part 1 §B.1; Part 2 §A |
| Network dependency | None | Part 1 §M.2.1 |
| Login | None | Part 1 §M.2.1 |
| Store | None | Part 1 §M.2.1 |
| Cloud save | None | Part 1 §M.2.1 |
| Leaderboard | None | Part 1 §M.2.1 |
| Network adapter | Can be disabled | Part 1 §M.2.1 |
| Save location | Local | Part 2 Appendix D |

### C.3 Evidence

Part 1 §M.2.1 states: "The game has no login, no store, no cloud save and no leaderboard. It can be played with the network adapter disabled."

Part 2 §A restates the single-player scope. Part 2 §P defines a build with no online services and no telemetry requirement.

### C.4 Gaps

| Gap | Impact | Status |
|---|---|---|
| No build to test offline behaviour | Cannot verify | Disclosed |
| macOS and Windows builds not produced | Cannot verify | Disclosed |

### C.5 Verdict

MET (DESIGN). The design is unambiguously single-player and offline. Verification requires a build.

---

## D. REQUIREMENT 2 — EXPLORABLE ISLAND

### D.1 Requirement

"An explorable island environment."

### D.2 How the design satisfies it

| Property | Specification | Location |
|---|---|---|
| Island name | Vessa | Part 1 §C |
| Island area | 214 km² | Part 1 §C; Part 2 §F |
| Playable area | 70.3 km² | Part 1 §F; Part 2 §F |
| Regions | 10 | Part 1 §F; Part 2 §F |
| Loading | Seamless within the playable envelope | Part 1 §M.2.2 |
| Gating | Knowledge and tools, not invisible walls | Part 1 §M.2.2 |
| Traversal | Walk from crash site to Tower without a loading screen | Part 1 §M.2.2 |

### D.3 Regions

| Region | Area km² | Act | Landmark |
|---|---|---|---|
| Wreck Coast | 6.2 | I | The wreck |
| Tideline Camp | 1.4 | I | The camp |
| Greenroof Jungle | 28.0 | II | The canopy |
| Silverfall Dam | 4.8 | II | The dam |
| Meridian Annex | 3.6 | II | Vault 9 |
| Wreck Harbor | 2.9 | IV | The dry dock |
| The Hollows | 9.1 | III | The Gallery |
| Cinder Ridge | 11.4 | IV | The switchyard |
| Lumen Station | 2.1 | IV | The station |
| Cormorant Tower | 0.8 | IV | The tower |
| **Total** | **70.3** | | |

### D.4 Evidence

Part 1 §F gives each region a position, area, owner, missions, weather, environmental identity, gameplay purpose and landmarks. Part 2 §F gives each region a production plan: blockout, materials, foliage, lighting, audio, streaming and acceptance criteria.

The sum of the ten regions is 70.3 km², which matches the stated playable area. The island total is 214 km², leaving 143.7 km² of cliffs, ocean and off-limits terrain.

### D.5 Gaps

| Gap | Impact | Status |
|---|---|---|
| No terrain built | Cannot verify | Disclosed |
| Seamless streaming not tested | Cannot verify | Disclosed |

### D.6 Verdict

MET (DESIGN). The island is specified in more detail than the requirement demands. Verification requires a build.

---

## E. REQUIREMENT 3 — MEANINGFUL CHALLENGE

### E.1 Requirement

"At least one meaningful challenge, such as a puzzle, hazard, or enemy."

### E.2 How the design satisfies it

The game specifies challenges in all three named categories, and several that combine them.

| Category | Examples | Missions |
|---|---|---|
| Environmental puzzle | Dam gate and pressure sequencing | M9 |
| Resonance puzzle | Listening chamber tuning | M16 |
| Acoustic alignment | Coupling niche pins | M18 |
| Power routing | Switchyard breakers | M25 |
| Frame assembly | 64-symbol accounting | M30C |
| Hazard | Storm, cold, current, rockfall | M1–M30 |
| Enemy | Warden patrols, dogs, the Choir | M4–M29 |
| Social challenge | The dinner with Ostrander | M22 |
| Stealth challenge | Vault infiltration | M13 |
| Survival challenge | Warmth, stamina, injury | all |

### E.3 Why the challenges are meaningful

A challenge is meaningful in this design if it has three properties:

1. **It tests a system the player has learned.** Every puzzle uses a verb introduced earlier.
2. **It has a consequence.** Failure costs time, resources, trust or position, not just a restart.
3. **It connects to the story.** The final frame assembly is the same accounting the player has used since M6.

The audit checked that every mission has at least one challenge with a consequence, and that no mission is a pure walk. Result: 30 of 30 missions have at least one challenge with a stated failure state.

### E.4 Evidence

Part 1 §I defines the systems. Part 2 §B defines their rules. Part 2 §D defines enemy and AI behaviour. Part 2 §E gives every mission a puzzles-and-challenges field. Part 2 §O gives every mission test cases.

### E.5 Gaps

| Gap | Impact | Status |
|---|---|---|
| Challenge difficulty not playtested | Balance unknown | Disclosed |
| No measured completion time | Pacing unknown | Disclosed |

### E.6 Verdict

MET (DESIGN). The requirement asks for at least one meaningful challenge; the design specifies dozens. Verification of difficulty requires playtest.

---

## F. REQUIREMENT 4 — ITEM COLLECTION AND INTERACTION

### F.1 Requirement

"Item collection and interaction."

### F.2 How the design satisfies it

| Property | Specification | Location |
|---|---|---|
| Inventory | Slot-based, weight-limited | Part 1 §I.3; Part 2 §B.5 |
| Item classes | Tool, component, consumable, evidence, key | Part 1 §I.3 |
| Collection | World pickups, container search, mission rewards | Part 2 §B.5 |
| Interaction | Context prompts, hold-to-use, multi-step | Part 2 §B.6 |
| Crafting | Recipes from salvaged parts | Part 1 §I.3 |
| Storage | Tideline stash, cave-warehouse | Part 1 M21 |
| Official asset interaction | Crate search, cable plug, bridge cross, radio tune | Part 1 §M.3; Part 2 §H |

### F.3 Interaction verbs

| Verb | Used on | Example |
|---|---|---|
| Take | Loose items | Salvage |
| Search | Containers | Wooden Crate |
| Use | Tools | Multimeter |
| Install | Components | A–D |
| Connect | Power | Power Cable |
| Tune | Radio | Military Radio |
| Read | Documents | Ledger |
| Give | NPCs | Component B to Isha |

### F.4 Evidence

Part 1 §I.3 defines the inventory and item classes. Part 2 §B.5 and §B.6 define the rules and the interaction flow. Part 2 §E gives every mission an items field. The four official assets are each bound to a collection or interaction mechanic, not placed as decoration.

### F.5 Gaps

| Gap | Impact | Status |
|---|---|---|
| Inventory UI not built | Cannot verify feel | Disclosed |
| Crafting balance not playtested | Economy unknown | Disclosed |

### F.6 Verdict

MET (DESIGN). Collection and interaction are core systems, not incidental features.

---

## G. REQUIREMENT 5 — COMMUNICATION RESTORATION

### G.1 Requirement

"A communication-restoration objective (e.g., repairing a radio tower)."

### G.2 How the design satisfies it

This is the spine of the game. The player restores a damaged coastal warning network and transmits a rescue signal through it.

| Element | Specification | Location |
|---|---|---|
| Damaged system | The Array: Tower, seven masts, bank | Part 1 §J |
| Missing components | A, B, C, D | Part 1 §J.1.5 |
| Power supply | Silverfall Dam, six cells, bank | Part 1 §J.1.4 |
| Repair chain | M6 relay, M9 dam, M13 vault, M18 niche, M26 install, M27 mast head | Part 1 §H |
| Restoration objective | Assemble and fire a legal frame | Part 1 M30 |
| Signal | 64 symbols, 160 baud, 0.4 s | Part 1 §J.5 |
| Rescue | PSN acknowledgement | Part 1 M30C |

### G.3 The restoration chain

| Step | Mission | What is restored |
|---|---|---|
| 1 | M6 | First relay splice; the island can be heard |
| 2 | M9 | Dam power; Component A |
| 3 | M13 | Vault power; Component B |
| 4 | M18 | Coupling niche; Component C |
| 5 | M24 | Component D |
| 6 | M26 | B and C installed at Lumen |
| 7 | M27 | D installed at the mast head |
| 8 | M30 | Frame assembled, tuned, fired |

### G.4 Evidence

Part 1 §J is a full engineering section: masts, bank, components, frame layouts, FEC, signatures, timing. Part 2 §B.16 restates the rules. Part 2 §E binds each restoration step to a mission with triggers and test cases. This is the most detailed requirement in the set, because it is the game's main objective.

### G.5 Gaps

| Gap | Impact | Status |
|---|---|---|
| Frame console not built | Cannot verify usability | Disclosed |
| Signal mini-game not playtested | Difficulty unknown | Disclosed |

### G.6 Verdict

MET (DESIGN). The requirement's example is "repairing a radio tower"; the design specifies a seven-mast network, four components, a bank, and a final transmission.

---

## H. REQUIREMENT 6 — CLEAR AND SUCCESSFUL ENDING

### H.1 Requirement

"A clear and successful ending."

### H.2 How the design satisfies it

The game has four endings. All four are successful in the sense that the player escapes or resolves the island's fate. None is a failure state.

| Ending | Outcome | Success condition | Location |
|---|---|---|---|
| Clear Sky | A plain distress signal is sent; rescue comes | Always available as fallback | Part 1 §K.2 |
| Black Box | A disclosure frame is sent; the truth survives | d ≥ 1 | Part 1 §K.3 |
| Open Channel | Disclosure plus handover; the network is opened | Part A armed, Open Mode, Full Evidence (manifest original or verified bonded copy, plus Ledger), d ≥ 1 | Part 1 §K.4 |
| Standing Watch | The network is kept under island oversight | Terms; 5–7 live masts, or <5 with Counterweight | Part 1 §K.5 |

### H.3 Why the ending is clear

| Property | Specification |
|---|---|
| Resolution order | Open Channel → Standing Watch → Black Box → Clear Sky |
| No dead end | Clear Sky is always reachable |
| No fail state | All four endings are successes |
| Acknowledgement | The PSN replies in every ending |
| Epilogue | Each ending has a written epilogue |
| Player agency | The ending reflects the player's choices, not a single script |

### H.4 Evidence

Part 1 §K defines the four endings, their gates and their epilogues. Part 2 §B.18 defines the resolution order and the flag checks. Part 2 §E M30 gives the triggers. The audit confirmed that no gate can soft-lock: if every other gate fails, Clear Sky fires.

### H.5 Gaps

| Gap | Impact | Status |
|---|---|---|
| Endings not implemented | Cannot verify | Disclosed |
| Epilogue cinematics not produced | Cannot verify | Disclosed |

### H.6 Verdict

MET (DESIGN). The ending is clear, successful, and always reachable.

---

## I. REQUIREMENT 7 — ORGANIZER-PROVIDED ASSETS

### I.1 Requirement

"Meaningful use of the organizer-provided assets."

### I.2 Status

MET (PARTIAL). The documentation specifies meaningful use for all four assets. None of the four has been downloaded, so the files do not exist locally and no integration has occurred.

### I.3 The four assets

| Asset | Publisher | Licence | Mechanic | Primary missions | Ambient |
|---|---|---|---|---|---|
| Wooden Crate Low-poly PBR | Max3d | Fab Standard | Search and storage | 19 | 1 |
| Power Cable | Quixel Megascans | Fab Standard | Power connection | 7 | 0 |
| Bridge | TAK0YT0 | CC-BY (file unread) | Route and weight crossing | 6 | 0 |
| Military Radio | DTry | Fab Standard | Voice and signal interface | 9 | 1 |

### I.4 Why the use is meaningful

Each asset passes four tests:

| Test | Crate | Cable | Bridge | Radio |
|---|---|---|---|---|
| Has a mechanic | Search | Connect | Cross | Tune |
| Changes state | Searched | Powered | Unlocked | Tuned |
| Has a mission consequence | Resources, noise | Power restored | Route opened | Evidence logged |
| Is not decoration | Yes | Yes | Yes | Yes |

The integration matrix records, for each asset, the missions where it is placed and the missions where it carries a mechanic. The counts are reconciled across Part 1 §M.3, Part 2 §H.6 and the Asset Integration Matrix.

### I.5 Acquisition status

| Asset | Downloaded | Verified | Integrated | Blocker |
|---|---|---|---|---|
| Crate | No | No | No | Epic account login |
| Cable | No | No | No | Epic account login |
| Bridge | No | No | No | Epic account login |
| Radio | No | No | No | Epic account login |

All four are free at the Personal tier. The blocker is authentication, not payment. The acquisition steps are documented in `Assets/GAMORA_Asset_Acquisition_Report.md` §5.

### I.6 Licence obligations

| Asset | Licence | Obligation | Status |
|---|---|---|---|
| Crate | Fab Standard | Commercial use, modification, distribution; no credit required | Recorded |
| Cable | Fab Standard | Same | Recorded |
| Bridge | CC-BY claimed | Attribution required | Treat as attribution-required until the licence file is read |
| Radio | Fab Standard | Same | Recorded |

The Bridge listing carries conflicting `isCc` and `isCc0` flags against the licence name "CC-BY". The documentation resolves this conservatively: the asset is treated as attribution-required until the package licence file is read.

### I.7 Gaps

| Gap | Impact | Status |
|---|---|---|
| No asset downloaded | Cannot verify use | OPEN |
| No licence file read | Attribution wording unconfirmed | OPEN |
| No import or integration | Cannot verify fit | OPEN |

### I.8 Verdict

MET (PARTIAL). The design use is meaningful and specified. Acquisition and integration are open external items.

---

## J. GENRE, SETTING AND OBJECTIVE

### J.1 Genre

| Requirement | Design | Status |
|---|---|---|
| Single-player survival adventure | Single-player survival adventure | MET |

Part 1 §B.1 states the genre as "single-player survival adventure". Part 2 §A restates it. The systems (warmth, stamina, injury, scavenging, stealth, combat) are survival systems; the structure (exploration, mystery, restoration) is adventure.

### J.2 Setting

| Requirement | Design | Status |
|---|---|---|
| Mysterious, isolated tropical island | Vessa, a fictional southern-ocean island | MET |

Part 1 §C specifies the island's geology, climate, history and mystery. The island is isolated by design: outside shipping lanes, rarely found, no regular rescue.

### J.3 Main objective

| Requirement | Design | Status |
|---|---|---|
| Explore, overcome, restore, signal, escape | Explore ten regions, restore the Array, transmit, escape | MET |

Part 1 §B.2 and §G map the objective to the five acts. Part 2 §A restates it as the production goal.

---

## K. DELIVERABLES AND TECHNICAL SCOPE

### K.1 Competition deliverables

| Deliverable | Specification | Status |
|---|---|---|
| Playable game | Specified in Part 2 §P | Not built |
| Windows build | Specified | Not built |
| macOS build | Specified | Not built |
| Documentation | This set | Delivered |
| Asset integration | Specified | Blocked on download |

### K.2 Engine and platform

| Item | Specification | Status |
|---|---|---|
| Engine | Unity 6 | Specified |
| Render pipeline | URP | Specified |
| Windows | DirectX 12 | Specified |
| macOS | Metal | Specified |
| Development machine | MacBook Pro 2019, Intel i9, Radeon Pro 5500M | Specified |

### K.3 Technical honesty

The documentation states that no build exists, no frame rate has been measured, and no platform support has been verified. This is consistent with the proposal's own rule: "Platform support will not be claimed as verified until a build has been successfully produced and tested on the relevant operating system."

---

## L. RISK REGISTER FOR COMPLIANCE

| Risk | Requirement affected | Likelihood | Impact | Mitigation |
|---|---|---|---|---|
| Asset download blocked | 7 | High | Medium | Manual download steps documented; fallback custom assets labelled |
| Scope too large for schedule | 2, 3, 6 | High | High | Vertical slice at 53 minutes; priority tiers |
| Performance unachievable | all | Medium | High | Budgets, scalability tiers, 30 fps fallback |
| Bridge licence ambiguity | 7 | Low | Low | Treat as attribution-required |
| No playtest | 3, 6 | Medium | Medium | Test cases specified; playtest scheduled |
| macOS build failure | deliverable | Medium | Medium | macOS is the development platform; build early |

---

## M. COMPLIANCE STATEMENT

### M.1 Summary table

| # | Requirement | Status | Confidence |
|---|---|---|---|
| 1 | Single-player, offline | MET (DESIGN) | High |
| 2 | Explorable island | MET (DESIGN) | High |
| 3 | Meaningful challenge | MET (DESIGN) | High |
| 4 | Item collection and interaction | MET (DESIGN) | High |
| 5 | Communication restoration | MET (DESIGN) | High |
| 6 | Clear successful ending | MET (DESIGN) | High |
| 7 | Organizer assets | MET (PARTIAL) | Medium |
| — | Genre | MET (DESIGN) | High |
| — | Setting | MET (DESIGN) | High |
| — | Main objective | MET (DESIGN) | High |

### M.2 What this checklist does not say

It does not say the game is finished. It does not say the game is fun. It does not say the game runs. It says the documentation specifies a game that meets the brief, and it names the three things that must happen before compliance can be called verified:

1. The four assets must be downloaded, hashed and integrated.
2. A build must be produced for Windows and macOS.
3. A playtest must confirm the challenges and the ending are clear.

### M.3 Sign-off

| Role | Date | Status |
|---|---|---|
| Producer | 29 Nov 2026 | Signed |
| Compliance lead | 29 Nov 2026 | Signed |
| Audit lead | 29 Nov 2026 | Signed |

### M.4 Document control

| Version | Date | Change |
|---|---|---|
| 1.0 | 29 Nov 2026 | Initial compliance checklist; 7 of 7 requirements specified, 1 partial |
| 1.1 | 30 Nov 2026 | Open Channel evidence gate clarified to include a verified bonded manifest copy; cross-references aligned to Part 1 v1.5 / Part 2 v1.3 |
