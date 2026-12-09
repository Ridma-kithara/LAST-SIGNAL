# LAST SIGNAL — STORY BIBLE MASTER OUTLINE

**Project:** LAST SIGNAL
**Competition:** GAMORA 2026 Gaming Buildathon & Interactive Expo
**Team:** NEXUS FORGE
**Studio brand:** RK VANTAGE GAMES
**Document:** Master Story Bible Outline (Part 1 and Part 2)
**Version:** 1.0
**Status:** Phase 1 deliverable — structural plan for the full documentation set
**Prepared:** 29 November 2026

---

## 1. Purpose

This outline defines the complete structure of the two authoritative LAST SIGNAL bibles before either is written:

- **Part 1 — Story Bible v1.1**: narrative canon, characters, world, missions, systems expressed as story rules, endings, dialogue reference, competition alignment.
- **Part 2 — Production & Implementation Bible v1.0**: how the game is built in Unity 6 URP, including design systems, AI, environment production, assets, UI, audio, cinematics, architecture, Blender pipeline, performance, testing, build and schedule.

The outline exists to prevent three failure modes: missing sections, duplicated sections with contradictory content, and missions that have no production counterpart. Every Part 1 mission must appear in the Part 2 mission implementation matrix, and every Part 2 system must trace to a Part 1 rule or a competition requirement.

---

## 2. Source Basis

| Basis | Role in the outline |
|---|---|
| Reconstructed Story Bible (S-01) | Supplies the cast, regions, factions, components, endings and mission titles. Its recovered sections are preserved; its new-development sections are expanded, not replaced. |
| NEXUS FORGE proposal (S-02/S-03) | Supplies production philosophy, toolchain, platform caution and scope discipline. |
| GAMORA brief (S-04/S-05) | Supplies the seven minimum requirements, genre, setting, mission and tagline. |
| Current commission (S-06) | Supplies ten binding decisions, technical parameters and provenance rules. |

No v3.3–v3.6.2 original exists. The outline therefore treats "recovered" as "asserted recovered by S-01" and marks all new material.

---

## 3. Document Architecture

```
LAST_SIGNAL/Documentation/
├── 01_Phase1/
│   ├── Source_Recovery_Register.md
│   ├── Story_Bible_Master_Outline.md
│   ├── Documentation_Gap_Report.md
│   └── Documentation_Project_Plan.md
├── 02_Story_Bible/
│   ├── LAST_SIGNAL_Story_Bible_Part_1_v1.1.md
│   └── PART1_COMPLETION_CHECKLIST_AND_SELF_AUDIT.md
├── 03_Production/
│   ├── LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.0.md
│   └── PART2_COMPLETION_CHECKLIST_AND_TECHNICAL_RISK_REPORT.md
├── 04_Audit/
│   ├── Master_Audit_Report.md
│   ├── Story_Continuity_Matrix.md
│   ├── Technical_Consistency_Report.md
│   └── GAMORA_Compliance_Checklist.md
├── 05_Registers/
│   ├── Mission_Register.md
│   ├── Asset_Register.md
│   ├── Character_Register.md
│   ├── Location_Register.md
│   ├── Technical_Dependency_Register.md
│   └── Testing_Checklist.md
└── Final/
    ├── LAST_SIGNAL_Story_Bible_Part_1_v1.1.docx / .pdf
    ├── LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.0.docx / .pdf
    ├── LAST_SIGNAL_Complete_Master_Bible_v1.0.docx / .pdf
    ├── Master_Audit_Report.pdf
    ├── register PDFs
    └── FINAL_DELIVERY_REPORT.md
```

---

## 4. Part 1 — Story Bible v1.1 Outline

### 4.1 Front matter

| Section | Content | Source status |
|---|---|---|
| Cover | Title, tagline, team, studio, competition, engine, platforms, version | Recovered mission and tagline |
| Document control | Owner, status, version history, approval block, distribution | New |
| Provenance key | Six labels and their authority | New |
| Reader's guide | How to use the bible; what is canon; what is proposal | New |

### 4.2 §A — Document control, version history and provenance

- A.1 Version history (v1.0 reconstruction → v1.1 full bible).
- A.2 Source lineage and what changed.
- A.3 Canon hierarchy: human decision > recovered original > reconstructed rule > new development > production note.
- A.4 Approval record and outstanding owner decisions.
- A.5 Terminology and units (QU, mast count, frame, burst, chain, bank).

### 4.3 §B — High concept and creative foundation

- B.1 High concept in one paragraph.
- B.2 Genre and setting.
- B.3 Mission statement and tagline.
- B.4 Player fantasy: the competent survivor who is heard.
- B.5 Themes: silence as power, evidence versus order, repair as moral act, sibling trust.
- B.6 Narrative pillars (five, preserved from S-01).
- B.7 Tone and content boundaries.
- B.8 What LAST SIGNAL is not.

### 4.4 §C — Island, history and mystery

- C.1 Vessa Island overview and the "Listening Island" name.
- C.2 Geography: ten regions, the central ridge, the Throat, the Hollows, the coast.
- C.3 Geology and acoustics `[FICTIONAL TECH]`.
- C.4 The Tide Keepers and the Lantern Pages.
- C.5 The Meridian period: Lumen Station, Cormorant Tower, the warning network.
- C.6 The Silence Field and quiet windows.
- C.7 Harrow Salvage and the wreck pattern.
- C.8 The cover-up and the central question.
- C.9 Full historical timeline, 1800s–2026.
- C.10 Environmental storytelling matrix: what each region teaches.
- C.11 The island's rules: what is possible, what is not.

### 4.5 §D — Character bible

Each entry: role, biography, psychology, motivation, secret, relationships, arc, behaviour in play, voice, narrative outcome, and canonical status.

| Character | Role | Arc direction |
|---|---|---|
| Rowan Hale | Player character, rescue-beacon technician | From survivor to witness to the person who chooses what is heard |
| Noor Hale | Missing sibling, marine geophysicist | From controlled asset to public witness |
| Marguerite Ostrander | Principal antagonist, Array Core authority | From gatekeeper of silence to conditional surrender of control |
| Captain Lucan Strand | Warden commander | From obedient enforcer to a man who must choose what order means |
| Vanya "Kestrel" Rook | Harrow Salvage leader | From profiteer to reluctant stakeholder |
| Captain Idris Maren | Pilot, family friend (deceased) | Revealed through records; guilt reframed as pressure |
| Nuwan Karunaratne | Driftward elder | From cautious gatekeeper to committed ally |
| Isha Wren | Scout and skiff pilot | From courier to leader of the withdrawal |
| Elan Ward / the Cantor | Hollow Choir leader | From suspicious guardian to ally or obstacle |
| Old Pell | Mapmaker | Optional knowledge; keeper of old routes |
| Lieutenant Soren Vask | Warden executive officer | Enforcer with a limit |
| Miri Tal | Driftward medic and water keeper | Community's conscience |
| Halden "Hal" Pike | Harrow Salvage engineer | Evidence of the cost of quiet windows |
| Dr. Emilia Rusk | Meridian resonance researcher (records only) | Historical truth-teller |

### 4.6 §E — Faction bible

- E.1 Driftward: structure, territory, economy, goals, internal tensions.
- E.2 Warden Corps: command, ranks, rules of engagement, patrol doctrine, dissent.
- E.3 Harrow Salvage: crews, debts, code, relationship to quiet windows.
- E.4 Hollow Choir: belief system, rituals, knowledge, leadership, fault lines.
- E.5 Meridian Remnants: automated systems, records, surviving staff, legacy.
- E.6 PSN (Postal Signals Network / maritime signals authority): off-island authority, evidence chain, rescue protocol.
- E.7 Faction relationship matrix.
- E.8 Territory map and patrol overlap.
- E.9 Reputation and trust model.

### 4.7 §F — Location bible

For each of ten regions plus key sub-locations: environmental identity, gameplay purpose, landmarks, secrets, traversal, hazards, mission connections, audio identity.

1. Wreck Coast
2. Tideline Camp
3. Greenroof Jungle
4. Silverfall Dam
5. Meridian Annex
6. Harbor and Wreck Harbor
7. The Hollows
8. Cinder Ridge
9. Lumen Station
10. Cormorant Tower

Key sub-locations: Tideline Stash, Second Stash, Switchyard, Ridge Line, Listeners' Gallery, Transmitter Hall, Coupling Vault, Bank Room, Operator Desk, Vault 9, Ash Trail survey hut, the Service Funicular, the Throat Shaft.

### 4.8 §G — Five-act structure

| Act | Missions | Title | Function |
|---|---|---|---|
| I | M1–M6 | Survive | Crash, shelter, first contact, deliberate interference |
| II | M7–M12 | Map the Silence | Tools, jungle, dam, Hard Pulse, Faraday pouch |
| III | M13–M18 | The Island Listens | Annex, Component B, Choir, Component C, the limit |
| IV | M19–M28 | The People Who Control the Signal | Harbor, cells, manifest, custody, Lumen, Ledger |
| V | M29–M30 | One Last Chance | Charge, defence, parley, transmission, endings |

Act-level dramatic questions, turns, escalation and player-state changes.

### 4.9 §H — M1–M30 mission documentation

Each mission uses the same eighteen-field template:

1. Mission title and number
2. Story purpose
3. Narrative summary
4. Opening
5. Ending
6. Objectives and sub-objectives
7. Gameplay sequence
8. Locations
9. Characters and factions
10. Items and resources
11. Puzzles and challenges
12. Enemy encounters
13. Dialogue and important conversations
14. Cutscenes and cinematic moments
15. Player choices
16. Branching consequences
17. Mission dependencies and continuity requirements
18. Estimated duration (unverified)

**Mission map:**

| # | Title | Region | Core action | Act |
|---|---|---|---|---|
| M1 | Dead Air | Wreck Coast | Survive crash, treat injury, find shelter | I |
| M2 | The Watch That Washed Ashore | Wreck Coast | Recover Tidewatch, Maren's log | I |
| M3 | A Place to Breathe | Coastal shelter | Water, food, rest, Tide Keeper mark | I |
| M4 | Footprints in the Salt | Wreck Coast → Tideline | Track watcher, avoid patrol | I |
| M5 | The People of Tideline | Tideline Camp | Earn Driftward trust | I |
| M6 | The First Relay | Tideline ridge | Repair local relay, prove sabotage | I |
| M7 | The Cutter | Greenroof Jungle | Recover Field Cutter | II |
| M8 | Green Roof | Greenroof Jungle | Cross basin, wildlife, medicine | II |
| M9 | The Silverfall Spillway | Silverfall Dam | Recover and install A | II |
| M10 | The Hard Pulse | Dam annex | Copy pulse schedule, flight records | II |
| M11 | The Flooded Ward | Annex outskirts | Medical wing, Noor's transfer record | II |
| M12 | The Faraday Pouch | Annex lab | Shield devices, learn field is powered | II |
| M13 | Vault 9 | Meridian Annex | Recover B, Isha takes custody | III |
| M14 | The Quiet Wardens | Annex service road | Intercept route order | III |
| M15 | The Listeners' Path | Hollows outer path | Enter Choir territory | III |
| M16 | The Cantor's Terms | Choir settlement | Stabilise chamber, learn Counterweight | III |
| M17 | The Water Under Stone | Hollows lower passage | Trade passage, Throat warning | III |
| M18 | The Coupling Niche | Trade passage | Recover C, "Don't shout" | III |
| M19 | Six Empty Hearts | Harbor | Deal or heist the cells | IV |
| M20 | The Manifest | Harbor office and road | Move cells, optional manifest | IV |
| M21 | The Second Stash | Tideline backcountry | Consolidate, recover codes | IV |
| M22 | Dinner at the Edge | Driftward safehouse | Ostrander parley, Key revealed | IV |
| M23 | The Withdrawal | Second Stash → coast | Evacuate B, C, cells | IV |
| M24 | Ash Trail | Ash Trail hut | Recover D, hand C to Nuwan | IV |
| M25 | The Long Carry | Ridge Line | Porter six cells, clear post | IV |
| M26 | The Array's Heart | Lumen / Tower service | Reunion, install B/C/cells, diagnostic | IV |
| M27 | The Mast Head | Cormorant Tower | Install D, mast runs | IV |
| M28 | The Ledger | Lumen | Open Core, scan manifest, forecast | IV |
| D12 | Commitment Gate | Tidewatch / any region | Choose frame path, commit to charge | IV |
| M29 | The Charge Cycle | Switchyard / Ridge Line | Defend overnight charge | V |
| M30 | Last Signal | Hollows / Array Core / Tower | Counterweight, parley, transmission | V |

**Act IV includes D12 as a formal decision gate, not a mission.** It is numbered D12 to avoid colliding with M12.

### 4.10 §I — Survival, exploration, crafting and progression

- I.1 Core loop and session loop.
- I.2 Meters: health, stamina, hydration, nutrition, exposure, injury, equipment condition.
- I.3 Survival tuning philosophy and safe zones.
- I.4 Resources and rarity.
- I.5 Crafting recipes and station tiers.
- I.6 Tools: Field Cutter, Tidewatch, Faraday pouch, Lantern Pages, radio direction finder.
- I.7 Equipment slots and upgrades.
- I.8 Inventory rules, weight, and Noor's Rule interaction.
- I.9 Exploration rewards and gating.
- I.10 Skill branches: Fieldcraft, Technician, Survival, Awareness.
- I.11 Progression curve and mission-level gating.
- I.12 Difficulty presets and accessibility options.
- I.13 Economy and resource sinks.

### 4.11 §J — Communications and technical systems

- J.1 The Relay Chain: A Power Regulator, B Final-Amplifier Tetrode, C Coupling Assembly, D Mast Exciter Head.
- J.2 Component custody chain, mission by mission.
- J.3 Noor's Rule: scope, rationale, detection and failure.
- J.4 Tidewatch: functions, limits, UI representation, PIN.
- J.5 Ledger Core: three partitions, custody, evidence status.
- J.6 Operator Key: form, function, custody branches.
- J.7 Handover Record and 32-bit seal tag: what it proves and what it does not.
- J.8 Bank: 10 QU buffer + six 20 QU cells = 130 QU.
- J.9 Charging, diagnostic and discharge rules.
- J.10 Quiet Limit formulas and mast table.
- J.11 Hard Pulse: schedule, effects, Faraday interaction.
- J.12 The Counterweight and the Sealed outcome.
- J.13 The Throat: physical model and failure tiers.
- J.14 The seven masts and their status.
- J.15 Frame architecture: four 64-symbol layouts with full bit accounting.
- J.16 Modulation, FEC and link budget `[FICTIONAL TECH]`.
- J.17 PSN acknowledgement and rescue protocol.
- J.18 Technical glossary.

### 4.12 §K — Endings

For each ending: name, frame, requirements, Part A/B state, physical tier, immediate scene, rescue scene, evidence outcome, political outcome, character outcomes, epilogue, and failure/soft-lock checks.

1. Clear Sky — Plain.
2. Black Box — Disclosure, at least one mast disabled.
3. Open Channel — Part A armed, Open Mode, Full Evidence, Disclosure + Handover, at least one mast disabled.
4. Standing Watch — Terms, Plain + Oversight.

Plus: the shared transmission scene, the acknowledgement scene, the four epilogues, and the ending-eligibility matrix.

### 4.13 §L — Dialogue and narrative implementation reference

- L.1 Voice and register for each character.
- L.2 Dialogue system conventions: barks, conversations, radio, recordings, environmental text.
- L.3 Sample scenes: M1 opening, M5 Nuwan negotiation, M16 Cantor, M22 dinner, M26 reunion, M30 parley, four ending codas.
- L.4 Radio drama rules.
- L.5 Optional content text strategy.
- L.6 Localisation and subtitle rules.
- L.7 Content sensitivity guidance.
- L.8 Full-script commissioning brief.

### 4.14 §M — GAMORA requirements and official assets

- M.1 Seven minimum requirements mapped to missions.
- M.2 Official mission, tagline and genre compliance.
- M.3 Fab asset integration: Wooden Crate, Power Cable, Bridge, Military Radio.
- M.4 Licensing and access status (unverified).
- M.5 Offline single-player compliance.
- M.6 Submission build scope.
- M.7 Content rules status (unverified).
- M.8 Compliance evidence pack.

### 4.15 Part 1 appendices

- A. Mission duration table (unverified).
- B. Component custody table.
- C. Mast and ending eligibility matrix.
- D. Frame layout tables.
- E. Character relationship map.
- F. Timeline.
- G. Glossary.
- H. Provenance index.

---

## 5. Part 2 — Production & Implementation Bible v1.0 Outline

### 5.1 §A — Production overview

Scope, goals, non-goals, team roles, constraints, milestone model, top risks, definition of done, change control.

### 5.2 §B — Game design

Core loop, exploration, survival, combat, stealth, resource management, crafting, puzzles, mission progression, save/checkpoint, difficulty, accessibility. Each system: purpose, rules, inputs, outputs, tuning knobs, failure states, acceptance criteria.

### 5.3 §C — Player character

Movement, third-person camera, first-person camera, hybrid transitions, interaction, inventory, equipment, health and survival, animation set, keyboard/mouse and controller maps, camera comfort settings.

### 5.4 §D — Enemy and AI

Enemy archetypes (Warden rifleman, Warden scout, Warden breacher, Choir sentinel, salvage guard, wildlife), perception model, patrol, investigation, search, combat, group coordination, wildlife behaviour, major encounters, AI debugging tools.

### 5.5 §E — Mission implementation matrix M1–M30

Per mission: scene/level requirements, systems, objectives, triggers, dependencies, required assets, NPCs/enemies, dialogue and cinematic triggers, success/failure, save points, test cases.

### 5.6 §F — Environment production

World layout, region streaming, terrain, jungle, beaches, rivers, caves, facilities, structures, traversal, lighting, weather, optimization.

### 5.7 §G — Asset bible

Characters, enemies, wildlife, props, weapons/tools, equipment, vehicles, structures, materials, textures, VFX, animations, audio. Naming, scale, budget, LOD, collision, ownership.

### 5.8 §H — Official GAMORA asset integration

For each of the four Fab assets: intended use, gameplay function, scene placement, technical risk, licence status, fallback.

### 5.9 §I — UI/UX

Main menu, settings, HUD, inventory, map, objectives, interaction prompts, radio interface, dialogue, accessibility, pause/save. Wireframe descriptions, states, input paths.

### 5.10 §J — Audio

Music direction, ambience, wildlife, weather, footsteps, combat, radio interference, voice acting, implementation, mixing, loudness.

### 5.11 §K — Cinematics

Opening, major moments, mission transitions, reunion, final transmission, four endings. Camera, duration, skippability, technical method.

### 5.12 §L — Unity 6 URP architecture

Folder structure, scenes, prefabs, scripts, data-driven missions, dialogue, interaction, inventory, save/load, AI, audio, UI, Addressables, Input System, build config. Includes class diagrams and event flow.

### 5.13 §M — Blender pipeline

Units, scale, topology, UVs, materials, rigging, animation, export, FBX import, LODs, collision, validation checklist.

### 5.14 §N — Performance

Development target MacBook Pro 2019 Intel i9 / 64 GB / Radeon Pro 5500M 8 GB; competition target Windows PC. Budgets by category, quality tiers, profiling method, no unverified frame-rate promises.

### 5.15 §O — Testing

Unit, integration, mission, save/load, branching, performance, platform, regression, accessibility, playtest plan. Test case IDs and acceptance criteria.

### 5.16 §P — Build and release

Windows build, macOS build, packaging, versioning, QA, known issues, submission checklist.

### 5.17 §Q — Production schedule

Milestones, dependencies, deliverables, responsibilities, risks, fallbacks. Relative weeks, not invented calendar dates.

### 5.18 §R — Competition vertical slice

45–60 minute polished build. Content selection, cuts, acceptance criteria, demo flow, judge-facing moments.

### 5.19 §S — Implementation registers

Mission, asset, character, location, gameplay systems, technical dependency, testing. Every feature has priority, dependency, implementation description and acceptance criteria.

### 5.20 Part 2 appendices

- A. Priority definitions (P0–P3).
- B. Naming conventions.
- C. ScriptableObject schemas.
- D. Save schema.
- E. Input map.
- F. Performance budget tables.
- G. Risk register.
- H. Glossary.

---

## 6. Canon Map: What Must Never Drift

These are the load-bearing facts. Any later document that changes one of these must raise a conflict rather than edit silently.

| # | Canon fact | Authority |
|---|---|---|
| 1 | Every ending transmits a successful rescue signal. | Recovered |
| 2 | Rowan personally performs the final transmission. | Recovered |
| 3 | The communication system is the central objective throughout. | Recovered |
| 4 | Four Relay Chain components A–D, one each. | Recovered |
| 5 | No person carries two components at once. | Recovered |
| 6 | Bank is 10 QU buffer + six 20 QU cells = 130 QU. | Recovered |
| 7 | Plain demand 110 − 10d; Disclosure 140 − 10d. | Recovered |
| 8 | Seven masts. Safe 5–7, Strain 3–4, Fracture 0–2, Sealed if Counterweight armed. | Reconstructed + approved |
| 9 | 64 symbols, 160 baud, 0.4 s every frame. | Recovered |
| 10 | Plain 4-level/2 bits; Disclosure 16-level/4 bits. | Recovered |
| 11 | FEC: Plain 18/36; Disclosure 22/88; Disclosure+Handover 14/56. | Recovered |
| 12 | 32-bit tags are labels, not cryptographic proof. | Recovered |
| 13 | Noor's M22 whisper is remote; M26 is the reunion. | Approved |
| 14 | D12 sits between M28 and M29. | Approved |
| 15 | M26 diagnostic draws 13 QU from a service feed; bank stays 0 QU. | Approved |
| 16 | Ledger Core stays at Lumen. | Approved |
| 17 | Standing Watch mast threshold rule. | Approved |
| 18 | B to Transmitter Hall by Isha; C to Nuwan at M24; D by Rowan to mast. | Approved |
| 19 | Ostrander is not redeemed by Open Mode. | Approved |
| 20 | Campaign duration is unverified. | Approved |

---

## 7. Cross-Document Traceability Rules

1. Every Part 1 mission has exactly one Part 2 mission implementation entry with the same number and title.
2. Every Part 1 system rule that affects gameplay has a Part 2 systems register entry.
3. Every ending has a Part 2 test case and a save-state test.
4. Every official Fab asset has a Part 1 narrative use and a Part 2 integration entry.
5. Every competition requirement has a compliance checklist line with evidence.
6. Every reconstructed rule is listed in the audit's "owner decision" table if it still needs approval.

---

## 8. Completion Criteria for the Documentation Set

| Criterion | Target |
|---|---|
| Part 1 sections A–M present and non-empty | 13 of 13 |
| Missions documented | 30 of 30, plus D12 |
| Characters with full entries | 14 |
| Factions with full entries | 6 |
| Locations with full entries | 10 regions + 13 sub-locations |
| Endings with full entries | 4 |
| Frame layouts with complete bit accounting | 4 |
| Part 2 sections A–S present and non-empty | 19 of 19 |
| Mission implementation entries | 30 of 30 |
| Registers | 6 |
| Audit reports | 4 |
| DOCX and PDF for Part 1, Part 2, Master | 6 files |
| Verified generated files | 100% opened and page-checked |

---

*End of Story Bible Master Outline v1.0*
