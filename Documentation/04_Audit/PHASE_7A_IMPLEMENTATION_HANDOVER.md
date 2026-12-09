# LAST SIGNAL — PHASE 7A IMPLEMENTATION HANDOVER

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MSR-7A-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | HANDOVER COMPLETE — IMPLEMENTATION NOT STARTED; OWNER SEQUENCING REQUIRED |
| Scope | The 45 Phase 7A requirements, exact sources, status, gaps, dependencies, priorities, implementation, acceptance criteria, tests, evidence and blockers. |
| Authority | Planning and handover record. It does not implement Phase 7A and does not amend the requirement dataset or the future-phase register. |
| Purpose | Give the implementation team an exact, dependency-aware Phase 7A work order that cannot be mistaken for permission to start. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only revalidation boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/`. Phase 7A has
> not been implemented.

## 1. Boundary

This is a handover, not an implementation. It records what Phase 7A contains,
what is missing, what must be built, how it will be tested and what blocks it.

**Phase 7A has not been started.** No Unity scene, script, prefab, material,
texture, Blender model, Story Bible, Production Bible, frozen phase asset or
prior audit document was modified to produce this handover.

The handover does not authorise:

- Phase 7A implementation before the owner signs O-06 and the relevant O-01 to
  O-05 decisions;
- Phase 7B, 7C, 8A, 8B, 8C, 9 or 10 work;
- a purchase, cart, checkout, payment, subscription or licence acceptance for
  the Military Radio;
- a change to the Story Bible, Production Bible, official asset register or
  requirement dataset.

## 2. Phase 7A at a glance

| Metric | Value |
|---|---:|
| Phase 7A requirements | **45** |
| `VERIFIED_COMPLETE` | 0 |
| `PARTIALLY_IMPLEMENTED` | 19 |
| `NOT_IMPLEMENTED` | 26 |
| P0 / P1 / P2 | 23 / 11 / 11 |
| Direct non-7A dependency (total) | 33 |
| — open forward/owner dependency | 31 |
| — only on an already-verified item | 2 |
| Only in-phase dependencies | 12 |
| Dependency-free | 0 |
| At least one open dependency of any kind | 43 |
| All dependencies closed | 2 (`TUL-01`, `TEC-04`) |
| Dependency cycles touching 7A | 6 |
| 7A requirements inside those cycles | 9 |

The dataset is `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json`
(SHA-256 `fec114d19cb127f83f0ec2a6a74e03c95ec9505673a048bb2728c22a516fbb59`). The future-phase register is
`Documentation/05_Production/MASTER_FUTURE_PHASE_REQUIREMENTS_REGISTER.md`
(SHA-256 `383612d5d4fe022fadb7cc57832a0d48245ea4d6c1e2e73d725e10322f3c9d6c`). Both were read, not edited.

## 3. What Phase 7A is

Phase 7A is the canon-foundation phase. It contains four groups:

| Group | Count | IDs |
|---|---:|---|
| Official assets and tools | 11 | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06`, `TUL-01`, `TUL-02`, `TUL-03`, `TUL-04`, `TUL-05`, `TUL-26` |
| Story, cast, factions and dialogue | 19 | `STO-05`, `STO-06`, `STO-07`, `STO-15`, `CHR-08`–`CHR-22` |
| Wildlife roster and consumables | 7 | `WLD-01`–`WLD-06`, `SUR-30` |
| Data, events, scenes, save and folders | 8 | `ENM-12`, `MIS-32`, `UAC-11`, `TEC-01`, `TEC-02`, `TEC-03`, `TEC-04`, `TEC-06` |

Phase 7A is **not** the campaign. M3–M30, D12, the ten-region world build, the
full social simulation, cinematics, audio production and final art belong to
7B/7C/8A/8B/8C. Those phases must not be pulled into 7A to make the dependency
graph look sequential.

## 4. Owner decisions and sequencing

### 4.1 Decision gates

| Decision | Requirement | Status | Effect on Phase 7A |
|---|---|---|---|
| O-01 Island scale | `GOV-13` | **Open** | No direct dataset edge to a 7A row, but it fixes the scale assumptions for `TEC-03`, `STO-05` and `TUL-26`; it gates all 7B world work |
| O-02 §A.6.2 correction | `GOV-10` | **Open** | Removes the documentation contradiction that supports the register reissue; no direct dataset edge |
| O-03 Register reissue | `GOV-11` | **Open** | Directly gates `GOV-08`; through it `TUL-13`, `TUL-14`, `TUL-15` and `TUL-06` (5 Phase 7A IDs) |
| O-04 Military Radio | `GOV-09` | **Open** | No direct 7A edge, but blocks the official 4/4 position and the radio variant in `TUL-26` |
| O-05 GAMORA clarification | `GOV-12` | **Open** | No direct 7A edge; blocks final compliance certainty and the requirement-7 claim |
| O-06 Phase 7A sequencing | New planning decision | **Open** | Required before any 7A work because 33/45 have non-7A dependencies and 6 cycles touch 7A |

### 4.2 The sequencing problem in one paragraph

A strict phase gate would say “finish 7A, then 7B, then 7C”. The dataset does not
support that order: 31 of the 45 7A requirements have an open dependency on 8A,
7B, 7C or an owner decision; two more depend only on already-verified items; 12
have only in-phase dependencies; none is dependency-free. Six cycles touch 7A,
and nine 7A requirements sit inside them. The owner must approve either a
dependency-aware activation order (O-06 Option 1), a formal reallocation of
forward-gated IDs (Option 2), or a hold (Option 3). This handover assumes
**Option 1** only as a recommendation, not as an approved decision.

## 5. Dependency reality

### 5.1 Direct non-7A dependencies (33)

| 7A ID | Non-7A dependency | Phase / status | Gate | Priority |
|---|---|---|---|---|
| GOV-08 | GOV-11 | OWNER / REQUIRES_OWNER_APPROVAL | open | P0 |
| STO-05 | ENV-07, ENM-01 | 7B / PARTIALLY_IMPLEMENTED, 7C / NOT_IMPLEMENTED | open | P0 |
| STO-07 | STO-10 | 7C / NOT_IMPLEMENTED | open | P0 |
| STO-15 | SUR-22, MIS-02 | 7C / PARTIALLY_IMPLEMENTED, 7B / PARTIALLY_IMPLEMENTED | open | P1 |
| CHR-08 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P0 |
| CHR-09 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P0 |
| CHR-10 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P0 |
| CHR-11 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P0 |
| CHR-12 | CHR-02, MIS-02 | 8A / PARTIALLY_IMPLEMENTED, 7B / PARTIALLY_IMPLEMENTED | open | P0 |
| CHR-13 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P0 |
| CHR-14 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P0 |
| CHR-15 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P0 |
| CHR-16 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P1 |
| CHR-17 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P2 |
| CHR-18 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P1 |
| CHR-19 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P2 |
| CHR-20 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P2 |
| CHR-21 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P2 |
| WLD-01 | WLD-07 | 8A / PARTIALLY_IMPLEMENTED | open | P1 |
| WLD-02 | WLD-08, WLD-09 | 8C / PARTIALLY_IMPLEMENTED, 7C / PARTIALLY_IMPLEMENTED | open | P1 |
| WLD-03 | WLD-07, ENV-26 | 8A / PARTIALLY_IMPLEMENTED, 7C / NOT_IMPLEMENTED | open | P2 |
| WLD-04 | WLD-07 | 8A / PARTIALLY_IMPLEMENTED | open | P2 |
| WLD-05 | WLD-07 | 8A / PARTIALLY_IMPLEMENTED | open | P2 |
| WLD-06 | WLD-08, WLD-10 | 8C / PARTIALLY_IMPLEMENTED, 7C / NOT_IMPLEMENTED | open | P2 |
| ENM-12 | CHR-02 | 8A / PARTIALLY_IMPLEMENTED | open | P0 |
| SUR-30 | SUR-05 | 7C / PARTIALLY_IMPLEMENTED | open | P2 |
| TUL-01 | TUL-20 | — / VERIFIED_COMPLETE | closed (verified) | P1 |
| TUL-02 | UAC-05 | 7C / PARTIALLY_IMPLEMENTED | open | P0 |
| TUL-03 | MIS-07 | 7B / NOT_IMPLEMENTED | open | P1 |
| TUL-04 | EQP-06 | 7C / NOT_IMPLEMENTED | open | P2 |
| TUL-26 | ENV-30 | 7B / PARTIALLY_IMPLEMENTED | open | P2 |
| TEC-03 | ENV-01 | 7B / NOT_IMPLEMENTED | open | P0 |
| TEC-04 | MIS-33 | — / VERIFIED_COMPLETE | closed (verified) | P0 |

The 31 open rows must wait for the named phase or owner decision. The two closed
rows are `TUL-01` (depends on verified `TUL-20`) and `TEC-04` (depends on
verified `MIS-33`). A closed dependency is not a completed requirement: both
rows are still `PARTIALLY_IMPLEMENTED`.

### 5.2 In-phase-only dependencies (12)

| 7A ID | In-phase dependency | Dependency status | Priority |
|---|---|---|---|
| STO-06 | CHR-08, CHR-21 | NOT_IMPLEMENTED, NOT_IMPLEMENTED | P0 |
| CHR-22 | UAC-11, STO-07 | NOT_IMPLEMENTED, NOT_IMPLEMENTED | P0 |
| TUL-05 | UAC-11 | NOT_IMPLEMENTED | P1 |
| TUL-06 | TUL-14 | PARTIALLY_IMPLEMENTED | P1 |
| TUL-13 | GOV-08 | PARTIALLY_IMPLEMENTED | P0 |
| TUL-14 | GOV-08 | PARTIALLY_IMPLEMENTED | P0 |
| TUL-15 | GOV-08 | PARTIALLY_IMPLEMENTED | P0 |
| MIS-32 | TEC-01 | PARTIALLY_IMPLEMENTED | P0 |
| UAC-11 | CHR-22 | NOT_IMPLEMENTED | P0 |
| TEC-01 | MIS-32 | PARTIALLY_IMPLEMENTED | P0 |
| TEC-02 | TEC-01 | PARTIALLY_IMPLEMENTED | P1 |
| TEC-06 | TEC-01 | PARTIALLY_IMPLEMENTED | P1 |

These 12 cannot be treated as dependency-free. They depend on another 7A item
that is itself open:

- `STO-06` depends on `CHR-08` and `CHR-21`;
- `CHR-22` depends on `UAC-11` and `STO-07`;
- `TUL-05` depends on `UAC-11`;
- `TUL-06` depends on `TUL-14`;
- `TUL-13`, `TUL-14` and `TUL-15` depend on `GOV-08`;
- `MIS-32` depends on `TEC-01`, and `TEC-01` depends on `MIS-32`;
- `UAC-11` depends on `CHR-22`;
- `TEC-02` and `TEC-06` depend on `TEC-01`.

### 5.3 Cycles touching Phase 7A

| Cycle | 7A IDs in cycle | Other nodes | Size | Why it cannot be split naively |
|---|---|---|---:|---|
| TUL-02 ↔ UAC-05 | `TUL-02` | `UAC-05` (7C) | 2 | TUL-02 needs the 7C Tidewatch interaction |
| CHR-12 ↔ MIS-02 chain | `CHR-12` | `ENV-06`, `MIS-01`, `MIS-02`, `STO-08` (7B/7C) | 5 | CHR-12 needs the M2 body/cockpit beat |
| STO-05 ↔ ENV-07 | `STO-05` | `ENV-07` (7B) | 2 | Faction presence needs the Tideline region |
| MIS-32 ↔ TEC-01 | `MIS-32`, `TEC-01` | none outside the pair | 2 | Mission data and mission runtime are mutually defined |
| CHR-22 ↔ STO-07/UAC-11 | `CHR-22`, `STO-07`, `UAC-11` | `STO-10` (7C) | 4 | Dialogue runner, dialogue data and dialogue UI are one seam |
| TUL-03 ↔ MIS-07 mission cycle | `TUL-03` | 36-node M6–M31 mission cycle (7B/7C) | 36 | Field Cutter is acquired in M7 |

The nine 7A IDs inside cycles are `TUL-02`, `CHR-12`, `STO-05`, `MIS-32`,
`TEC-01`, `CHR-22`, `STO-07`, `UAC-11` and `TUL-03`.

The two pure intra-7A cycles are `MIS-32 ↔ TEC-01` and
`CHR-22 ↔ UAC-11` (the latter with `STO-07` and `STO-10`). They must be delivered
as joint seams, not as sequential tickets that each wait for the other.

## 6. Recommended activation order (subject to O-06)

This is a dependency-aware order, not permission to start. Each stage begins
only after its stated gate is closed and after the owner signs O-06 Option 1.

| Stage | Work | Precondition | Why |
|---:|---|---|---|
| 0 | Owner decisions O-01 to O-05 and O-06 | None | Remove the owner and compliance blockers |
| 1 | `TUL-01`, `TEC-04` | O-06 signed | The only two rows whose dependencies are already verified |
| 1 | `MIS-32` + `TEC-01` as one joint delivery | O-06 signed | Pure 2-cycle; mission data and mission runtime must be designed together |
| 2 | `TEC-02`, `TEC-06` | `TEC-01` complete | Typed event bus and folder/assembly tree depend on the data model |
| 3 | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` | O-03 (register v1.1) and O-02 | The official-asset chain is gated by `GOV-11`; `TUL-06` follows `TUL-14` |
| 4 | `UAC-11` + `CHR-22` + `STO-07` as one joint seam | `STO-10` (7C) or an owner-approved joint 7A/7C slice | The dialogue UI, runner and data are one cycle; `STO-07` also needs 7C state |
| 4 | `TUL-05` | `UAC-11` complete | The tuning fork drives the dialogue/resonance seam |
| 5 | `CHR-08`–`CHR-21`, `ENM-12`, `WLD-01`–`WLD-06`, `SUR-30` | 8A `CHR-02`/`WLD-07`, 8C `WLD-08`, 7C `SUR-05`/`WLD-09/10`/`ENV-26` | These are art/content deliveries whose foundations are later-phase work |
| 5 | `STO-05`, `STO-06`, `STO-15`, `TUL-26`, `TEC-03` | 7B `ENV-07`/`MIS-02`/`ENV-30`/`ENV-01`, 7C `ENM-01`/`SUR-22` | World, mission and social foundations are not in 7A |
| 6 | Verification of all 45 | Every row implemented | Phase 7A closes only at 45/45 verified |

**Stage 4 is the honest inversion.** `STO-07` depends on `STO-10` (7C), and
`CHR-22`/`UAC-11` depend on each other. Either the owner authorises a joint
7A/7C dialogue slice, or `STO-07` is reallocated to 7C and the 7A count changes.
Do not pretend the 7A dialogue cluster is independent.

## 7. Phase 7A roster (45)

The following tables are the exact roster. Every row carries the dataset status,
priority, canon source, current gap, dependencies, implementation, acceptance
criteria and test, current evidence and blocker.

### 7.1 Official assets and tools (11)

| ID | P | Status | Canon source | Current gap | Dependencies | Implementation required | Acceptance criteria / test | Current evidence | Blocker |
|---|---|---|---|---|---|---|---|---|---|
| GOV-08 | P0 | PARTIALLY_IMPLEMENTED | SB §M.3 (PDF p.157); PB §G.15 (p.90), §H.0–H.4 (pp.92–98) | Acquisition and prefab hardening are verified; gameplay integration is not. The playable slice uses generated substitutes, not the official prefabs. | GOV-11 | Place each acquired wrapper prefab in a playable scene, wire its interaction or mission use, test it in the built player and capture the result. | AC: Each official prefab is placed in at least one playable scene, exercised by an interaction or mission, and captured in the built player. Test: Scene GUID reference check, PlayMode interaction test and built-player capture. | Three wrapper prefabs acquired and hardened; all four GUIDs only in `AssetVerification.unity`; no playable-scene use. | GOV-11 (owner). No 7A close until the asset register is reissued. |
| TUL-13 | P0 | PARTIALLY_IMPLEMENTED | SB §M.3 (PDF p.157); PB §G.15 (p.90), §H.2 (p.93) | Prefab is not placed in a playable scene; only AssetVerification uses it. | GOV-08 | Place the crate in a playable scene; wire search, loot and save state. | AC: Crate is placed, searchable and save-aware in a playable scene. Test: Scene GUID check and search test. | Prefab only in `AssetVerification.unity`. | GOV-08 → GOV-11 (owner). |
| TUL-14 | P0 | PARTIALLY_IMPLEMENTED | SB §M.3 (PDF p.157); PB §G.15 (p.90), §H.3 (p.94) | Prefab is not placed in a playable scene; only AssetVerification uses it. | GOV-08 | Place the cable in a playable scene; wire splice, power and save state. | AC: Cable is placed, spliced and save-aware in a playable scene. Test: Scene GUID check and splice test. | Prefab only in `AssetVerification.unity`. | GOV-08 → GOV-11 (owner). |
| TUL-15 | P0 | PARTIALLY_IMPLEMENTED | SB §M.3 (PDF p.157); PB §G.15 (p.90), §H.4 (p.96) | Prefab is not placed in a playable scene; only AssetVerification uses it. | GOV-08 | Place the bridge in a playable scene; wire traversal, weight and save state. | AC: Bridge is placed, traversable and weight-tested in a playable scene. Test: Traversal test and capture. | Prefab only in `AssetVerification.unity`. | GOV-08 → GOV-11 (owner). |
| TUL-06 | P1 | PARTIALLY_IMPLEMENTED | SB §I.7 (PDF p.119); PB §G.6.2 (p.86) | No splice-kit consumable, repair condition or gameplay relay use. | TUL-14 | Add the splice-kit consumable, repair condition and gameplay relay use. | AC: Splice kit repairs cables with a consumable and condition cost. Test: Cable repair test. | Verification-scene prompt only. | TUL-14 → GOV-08 → GOV-11 (owner). |
| TUL-01 | P1 | PARTIALLY_IMPLEMENTED | SB §I.7 (PDF p.119); PB §G.6.2 (p.86) | No first-person model, condition state or pry/cut/screw interaction. | TUL-20 | Add the first-person multitool model, condition state and pry/cut/screw interactions. | AC: Multitool performs its canon functions with a visible model. Test: Tool interaction test and capture. | Quest item only; no first-person model, condition or function. | None open; TUL-20 is verified. |
| TUL-02 | P0 | PARTIALLY_IMPLEMENTED | SB §I.7 (PDF p.119); PB §G.6.2 (p.86) | No device model, scan, decode, battery or pouch interaction. | UAC-05 | Add the physical Tidewatch model, scan/decode, battery and pouch interactions. | AC: Tidewatch performs map, scan and decode as a physical device. Test: Device interaction test. | Quest item and map UI only. | UAC-05 (7C) in a 2-cycle. |
| TUL-03 | P1 | NOT_IMPLEMENTED | SB §I.7 (PDF p.119); PB §G.6.2 (p.86) | No Field Cutter item, mesh, fuel, blade or brush-clearing interaction. | MIS-07 | Add the Field Cutter item, mesh, fuel, blade and brush/Hum Zone clearing. | AC: Cutter clears Hum Zones and consumes fuel. Test: Cutter/fuel/Hum Zone test. | No cutter asset or function. | MIS-07 (7B) in the mission cycle. |
| TUL-04 | P2 | NOT_IMPLEMENTED | SB §I.7 (PDF p.119); PB §G.6.2 (p.86) | No lantern item, placed light, fuel or refill behaviour. | EQP-06 | Add the lantern item, placed light, fuel and refill behaviour. | AC: Lantern provides fuelled light with a readable fuel state. Test: Lantern/fuel test. | No lantern; the flare is separate. | EQP-06 (7C). |
| TUL-05 | P1 | NOT_IMPLEMENTED | SB §I.7 (PDF p.119); PB §G.6.2 (p.86) | No tuning fork item, resonance target, audio cue or frame interaction. | UAC-11 | Add the tuning-fork item, resonance targets, audio cue and frame interaction. | AC: Tuning fork drives the canon resonance puzzles. Test: Resonance puzzle test. | No tuning fork. | UAC-11 (7A cycle). |
| TUL-26 | P2 | PARTIALLY_IMPLEMENTED | PB §G.5 (p.85) | Canon counts (120 crates, 60 barrels, 18 radio sets) are not met. | ENV-30 | Author the canon prop counts/placements or obtain a signed formal revision. | AC: Canon prop counts and placements are met or formally revised. Test: Placement count audit. | Small prop set; canon counts unmet. | ENV-30 (7B). |

### 7.2 Story, cast, factions and dialogue (19)

| ID | P | Status | Canon source | Current gap | Dependencies | Implementation required | Acceptance criteria / test | Current evidence | Blocker |
|---|---|---|---|---|---|---|---|---|---|
| STO-05 | P0 | NOT_IMPLEMENTED | SB §E.1–E.7 (PDF pp.44–50) | Factions are lore-only; no world presence or social simulation. | CHR-08,ENV-07,ENM-01 | Create the six faction actors with territory, a named representative, world presence and a trust path. | AC: Each faction has a presence, at least one named representative, territory and a trust path. Test: Faction presence scene checks, dialogue tests and trust-state tests. | Faction lore only; one Warden ration item; no faction actors. | GOV-13 scale; ENV-07 (7B); ENM-01 (7C); CHR-08 (7A). |
| STO-06 | P0 | PARTIALLY_IMPLEMENTED | SB §D.1–D.17 (PDF pp.22–42); PB §B.17 (p.30) | 13 named characters and the four supporting cast are absent; no relationship or outcome state. | CHR-08,CHR-21 | Author the encounter matrix, arcs, relationships and ending outcomes for every named character and the four supporting cast. | AC: Every named character is encounterable and their canon arc/outcome is represented. Test: Character encounter matrix and dialogue/outcome tests. | Rowan only; relationship matrix is documentation, not runtime state. | CHR-02 (8A); CHR-08–21 (7A). |
| STO-07 | P0 | NOT_IMPLEMENTED | SB §D.15 (PDF p.41); PB §B.17 (p.30) | No social or narrative choice layer. | UAC-11,STO-10 | Author data-driven dialogue, choices and consequences; persist them and route them to trust and ending state. | AC: Dialogue and choices are data-driven, recorded in save, and affect trust/outcomes. Test: Dialogue runner tests, save round-trip and branch-route tests. | No dialogue, choice or trust state. | STO-10 (7C); 7A cycle with UAC-11/CHR-22. |
| STO-15 | P1 | PARTIALLY_IMPLEMENTED | SB §C.12 (PDF p.20); PB §B.6 (p.19) | Only a small subset of canon documents exists. | SUR-22,MIS-02 | Author every canon document, letter, manifest and readable evidence item; link each to the journal and collection system. | AC: All canon evidence documents are readable, collectible and journal-linked. Test: Document inventory test and journal capture. | Six lore items; key canon documents absent. | SUR-22 (7C); MIS-02 (7B). |
| CHR-08 | P0 | NOT_IMPLEMENTED | SB §D.2 (PDF p.24); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Author Noor's model, rig, animations, voice and canon scene placement. | AC: Noor is modelled, rigged, animated, voiced and encounterable in her canon scenes. Test: Character encounter test and capture. | No mesh, prefab, dialogue or scene. | CHR-02 (8A). |
| CHR-09 | P0 | NOT_IMPLEMENTED | SB §D.3 (PDF p.26); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Author Ostrander's model, rig, animations, voice and canon scene placement. | AC: Ostrander is modelled, rigged, voiced and encounterable in her canon scenes. Test: Character encounter test and capture. | No mesh, prefab, dialogue or scene. | CHR-02 (8A). |
| CHR-10 | P0 | NOT_IMPLEMENTED | SB §D.4 (PDF p.27); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Author Strand's model, rig, animations, voice and canon scene placement. | AC: Strand is modelled, rigged, voiced and encounterable in his canon scenes. Test: Character encounter test and capture. | No mesh, prefab, dialogue or scene. | CHR-02 (8A). |
| CHR-11 | P0 | NOT_IMPLEMENTED | SB §D.5 (PDF p.29); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Author Kestrel's model, rig, animations, voice and canon scene placement. | AC: Kestrel is modelled, rigged, voiced and encounterable in her canon scenes. Test: Character encounter test and capture. | No mesh, prefab, dialogue or scene. | CHR-02 (8A). |
| CHR-12 | P0 | NOT_IMPLEMENTED | SB §D.6 (PDF p.30); PB §G.2.2 (p.84) | Named character absent; the M2 body/cockpit beat is not staged. | CHR-02,MIS-02 | Stage Maren's body, cockpit scene, voice recording and the canon dignity/evidence beats. | AC: Maren's body and cockpit scene are staged with the canon dignity and evidence. Test: M2 scene capture and asset check. | Flight-log text only; no body, cockpit or voice. | CHR-02 (8A); MIS-02 (7B). |
| CHR-13 | P0 | NOT_IMPLEMENTED | SB §D.7 (PDF p.32); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Author Nuwan's model, rig, animations, voice and Tideline placement. | AC: Nuwan is modelled, rigged, voiced and encounterable in Tideline. Test: Character encounter test and capture. | No mesh, prefab, dialogue or scene. | CHR-02 (8A). |
| CHR-14 | P0 | NOT_IMPLEMENTED | SB §D.8 (PDF p.33); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Author Isha's model, rig, animations, voice and canon scene placement. | AC: Isha is modelled, rigged, voiced and encounterable in her canon scenes. Test: Character encounter test and capture. | No mesh, prefab, dialogue or scene. | CHR-02 (8A). |
| CHR-15 | P0 | NOT_IMPLEMENTED | SB §D.9 (PDF p.34); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Author the Cantor's model, robe/mask, rig, voice and Hollows placement. | AC: The Cantor is modelled, robed/masked, voiced and encounterable in the Hollows. Test: Character encounter test and capture. | No mesh, robe, mask, dialogue or scene. | CHR-02 (8A). |
| CHR-16 | P1 | NOT_IMPLEMENTED | SB §D.10 (PDF p.36); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Author Pell's model, rig, animations, voice and Greenroof rim placement. | AC: Pell is modelled, rigged, voiced and encounterable on the Greenroof rim. Test: Character encounter test and capture. | No mesh, prefab, dialogue or scene. | CHR-02 (8A). |
| CHR-17 | P2 | NOT_IMPLEMENTED | SB §D.11 (PDF p.37); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Author Vask's model, rig, animations, voice and Warden placement. | AC: Vask is modelled, rigged, voiced and encounterable in Warden content. Test: Character encounter test and capture. | No mesh, prefab, dialogue or scene. | CHR-02 (8A). |
| CHR-18 | P1 | NOT_IMPLEMENTED | SB §D.12 (PDF p.38); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Author Miri's model, rig, animations, voice and Tideline placement. | AC: Miri is modelled, rigged, voiced and encounterable in Tideline. Test: Character encounter test and capture. | No mesh, prefab, dialogue or scene. | CHR-02 (8A). |
| CHR-19 | P2 | NOT_IMPLEMENTED | SB §D.13 (PDF p.39); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Author Hal's model, rig, animations, voice and Harrow placement. | AC: Hal is modelled, rigged, voiced and encounterable in Harrow content. Test: Character encounter test and capture. | No mesh, prefab, dialogue or scene. | CHR-02 (8A). |
| CHR-20 | P2 | NOT_IMPLEMENTED | SB §D.14 (PDF p.40); PB §G.2.2 (p.84) | Named character absent. | CHR-02 | Stage Rusk's recording and remains in Vault 9 / Ledger content. | AC: Rusk's recording and remains are staged in Vault 9/Ledger content. Test: Scene capture and audio playback test. | No model or recording. | CHR-02 (8A). |
| CHR-21 | P2 | NOT_IMPLEMENTED | SB §D.17 (PDF p.42); PB §G.2.2 (p.84) | Supporting cast absent. | CHR-02 | Cast, model, place and voice the four supporting-cast members. | AC: All four supporting cast are cast, placed and voiced where canon requires. Test: Cast inventory test and capture. | No supporting-cast assets. | CHR-02 (8A). |
| CHR-22 | P0 | NOT_IMPLEMENTED | PB §B.17 (p.30), §G.13 (p.90) | No spoken or written NPC dialogue. | UAC-11,STO-07 | Implement the dialogue runner, voice/barks, lip-sync and subtitle consumer; persist state. | AC: Dialogue is authored, voiced where required, subtitled and recorded in save. Test: Dialogue runner test, subtitle coverage test and audio capture. | No runner, voice or lip-sync; `Subtitles` is persisted but has no consumer. | 7A cycle with UAC-11/STO-07; no owner decision. |

### 7.3 Wildlife roster and consumables (7)

| ID | P | Status | Canon source | Current gap | Dependencies | Implementation required | Acceptance criteria / test | Current evidence | Blocker |
|---|---|---|---|---|---|---|---|---|---|
| WLD-01 | P1 | NOT_IMPLEMENTED | PB §G.4 (p.85) | Canon species absent. | WLD-07 | Author the feral goat model, rig, actions and flee/food behaviour; place it in its habitat. | AC: Goat is modelled, animated, flees, can be cornered for food and is placed in its habitat. Test: Species profile test, behaviour test and capture. | No goat asset or profile. | WLD-07 (8A). |
| WLD-02 | P1 | PARTIALLY_IMPLEMENTED | PB §G.4 (p.85) | Boar exists and defends, but the full territorial/charge/death set is incomplete. | WLD-08,WLD-09 | Add root, charge and die actions, telegraph/counterplay and food yield to the wild boar. | AC: Boar has root, charge, die and food yield, with charge telegraph and counterplay. Test: Behaviour test and animation inventory. | Boar model and seven actions; no root, charge, die or food yield. | WLD-08 (8C); WLD-09 (7C). |
| WLD-03 | P2 | NOT_IMPLEMENTED | PB §G.4 (p.85) | Canon species absent. | WLD-07,ENV-26 | Author the reef eel model, rig, swim/strike actions and night water-bite behaviour. | AC: Eel swims, strikes in water at night and can be avoided. Test: Water behaviour test and capture. | No eel asset. | WLD-07 (8A); ENV-26 (7C). |
| WLD-04 | P2 | NOT_IMPLEMENTED | PB §G.4 (p.85) | Canon species absent. | WLD-07 | Author the rat model, rig, scurry actions and food-theft/noise behaviour. | AC: Rats scurry, steal unattended food and act as a noise cue. Test: Scavenge test and capture. | No rat asset. | WLD-07 (8A). |
| WLD-05 | P2 | NOT_IMPLEMENTED | PB §G.4 (p.85) | Canon species absent. | WLD-07 | Author the gull model/flock, glide/flap/land/take-off actions and disturbance behaviour. | AC: Gull flock circles, lands, rises when disturbed and reveals player position. Test: Flock behaviour test and capture. | No gull asset. | WLD-07 (8A). |
| WLD-06 | P2 | PARTIALLY_IMPLEMENTED | PB §G.4 (p.85) | Crab exists but the food loop and death state are missing. | WLD-08,WLD-10 | Add the crab death action, edible yield and the complete scuttle/flee loop. | AC: Crab has death, edible yield and full scuttle/flee behaviour. Test: Behaviour/food test and capture. | Crab model and four actions; no death or food yield. | WLD-08 (8C); WLD-10 (7C). |
| SUR-30 | P2 | PARTIALLY_IMPLEMENTED | PB §B.3, §B.5 (pp.19–23) | No Lantern Pages, full medkit tiers or canon-specific medicines. | SUR-05 | Add the missing Lantern Pages, medkit tiers and canon medicines to the item catalogue. | AC: The consumable/medical set matches the canon item list. Test: Item inventory audit. | Ten items; Lantern Pages and full medkit tiers missing. | SUR-05 (7C). |

### 7.4 Data, events, scenes, save and folders (8)

| ID | P | Status | Canon source | Current gap | Dependencies | Implementation required | Acceptance criteria / test | Current evidence | Blocker |
|---|---|---|---|---|---|---|---|---|---|
| ENM-12 | P0 | NOT_IMPLEMENTED | PB §G.3 (pp.83–84) | Enemy art absent. | CHR-02 | Author faction-specific modular enemy bodies, heads, gear, weapons and rigs to the §G.3 budgets. | AC: Faction-specific modular enemies and weapons meet the G.3/G.6 budgets. Test: Asset inventory and turnaround review. | No enemy mesh, rig, kit or weapon. | CHR-02 (8A). |
| MIS-32 | P0 | PARTIALLY_IMPLEMENTED | PB §B.12 (p.26), §L.4 (p.131), §L.5 (p.132) | Violates Production Bible §L.0 data-over-code principle; 25 missions have no definition at all. | TEC-01 | Move the M1–M6 definitions into data assets; add schemas, validation and the authoring flow. | AC: Missions, objectives, triggers, dialogue and rewards are data assets editable without code. Test: Data-asset schema validation and a mission authored without a code change. | M1–M6 hard-coded; 25 missions have no definition. | TEC-01 (7A 2-cycle). |
| UAC-11 | P0 | NOT_IMPLEMENTED | PB §I.11 (p.107), §B.17 (p.30) | Dialogue layer absent. | CHR-22 | Build the dialogue panel with speaker, text, choices, subtitles, history and accessibility. | AC: Dialogue UI presents speaker, text, choices and accessible subtitles. Test: Dialogue UI test and subtitle capture. | No dialogue UI, subtitles or history. | CHR-22 (7A 2-cycle). |
| TEC-01 | P0 | PARTIALLY_IMPLEMENTED | PB §L.0 (p.128), §L.4 (p.131) | Only part of the data-over-code principle is met. | MIS-32 | Convert missions, dialogue, enemies, encounters and frames to data assets with schemas and validation. | AC: All content types are data assets with schemas and validation. Test: Data-asset schema test and content-authoring trial. | Items/recipes are data; missions, dialogue, enemies and frames are not. | MIS-32 (7A 2-cycle). |
| TEC-02 | P1 | PARTIALLY_IMPLEMENTED | PB §L.0 (p.128), §L.16 (p.139) | Eventing is ad hoc and coupled. | TEC-01 | Implement one typed event bus and migrate cross-system events to it. | AC: A typed event bus carries cross-system events with tests. Test: Event-bus unit tests and dependency audit. | C# events and direct references; no typed bus. | TEC-01 (7A). |
| TEC-03 | P0 | PARTIALLY_IMPLEMENTED | PB §F.2 (p.73), §L.0 (p.128) | Scene architecture does not match §L.1.1. | ENV-01 | Build the bootstrap/menu/region additive scene architecture with clean state boundaries. | AC: Bootstrap, menu and region scenes load additively with clean state boundaries. Test: Scene-load test and state-reset test. | One compressed slice; no additive regions. | ENV-01 (7B); GOV-13 scale decision. |
| TEC-04 | P0 | PARTIALLY_IMPLEMENTED | PB §B.13 (p.27), §L.0 (p.128) | Save is broad for the slice but cannot represent the campaign. | MIS-33 | Extend the save schema for dialogue, trust, endings, NPC and cinematic state. | AC: Every persistent choice, relationship, ending gate and world state is in the schema. Test: Save round-trip test for every schema field. | V2 save; no dialogue, trust, endings, NPC or cinematic state. | None open; MIS-33 is verified. |
| TEC-06 | P1 | PARTIALLY_IMPLEMENTED | PB §L.1.1 (p.129) | Structure is a slice subset. | TEC-01 | Create the §L.1.1 folder/assembly tree and move content into it. | AC: Folder tree and assembly boundaries match §L.1.1. Test: Folder audit. | Slice subset; the data folders are missing. | TEC-01 (7A). |


## 8. Acceptance, test and evidence standard

Every row must close against the dataset acceptance criterion and test, not
against a claim of intent. The following standards apply across Phase 7A:

| Standard | Requirement |
|---|---|
| File evidence | The asset or data file exists at a recorded path with a SHA-256 where applicable |
| Licence evidence | The licence is recorded from the listing/deed; no invented terms |
| Unity evidence | Import path, prefab GUID, scene GUID or data-asset reference is recorded |
| Functional evidence | PlayMode test or equivalent execution test passes |
| Built-player evidence | The feature is exercised in the macOS development player for the slice; Windows/RTX is Phase 11 optional verification, not a 7A gate |
| Visual evidence | A capture at the stated view is compared with the authored target; import success is not quality proof |
| Data evidence | Schema validation and a content-authoring trial pass without a code change |
| Save evidence | Round-trip and migration tests cover every new persistent field |
| Regression evidence | Phase 4/5/6 frozen scenes and hashes remain unchanged |
| No proxy | “It imported”, “it compiled” or “it is in the project” does not close a requirement |

The visual target is not lowered for the Mac. Ultra is the visual reference and
the Mac is development hardware only. A 7A visual row cannot be marked verified
because the Mac runs it; it must meet the authored asset budget and quality bar.

## 9. Phase 7A close checklist

Phase 7A is complete only when all of the following are true:

1. All 45 IDs are `VERIFIED_COMPLETE` in a reissued dataset; the 329/293 totals
   are reconciled without silently changing the requirement set.
2. O-01 to O-06 are signed and recorded, or their deferrals are formally recorded
   with the resulting scope consequence.
3. The official asset register v1.1 is issued (or a signed supersession exists),
   and the `GOV-08`/`TUL-13/14/15/06` official-asset chain is closed in playable
   content.
4. The Military Radio is either acquired and verified, or a signed 3/4 descope
   and alternative decision is recorded.
5. The Production Bible §A.6.2 correction is approved for v1.4; v1.3 remains
   byte-identical.
6. The GAMORA clarification is sent and answered, or the S-04-binding position is
   formally recorded.
7. Every character, wildlife, tool, prop and data row has its own file, test and
   capture evidence.
8. The six dependency cycles are closed by joint delivery or formal
   reallocation, not by marking one side complete while the other is open.
9. No 7B/7C/8/9/10 work is counted as 7A.
10. The Phase 6 verdict remains `PARTIALLY COMPLETE`; 7A closure does not rewrite
    history.

## 10. Do-not-implement boundary

The following are explicitly outside this handover:

- M3–M30 and D12 mission content;
- the ten-region 70.3 km² world build and 214 km² scenic envelope;
- full social simulation, faction reputation and trust systems beyond the 7A
  seams;
- full survival, inventory, crafting, combat and enemy AI systems;
- cinematics, Timeline, audio mix, voice production and final art;
- performance, accessibility and platform verification (Phase 9/10);
- any purchase, cart, checkout, payment, subscription or EULA acceptance;
- any edit to the Story Bible, Production Bible, register, dataset, prior audit,
  Unity scene, prefab, script, material, texture or Blender file.

## 11. Handover sign-off

| Role | Name | Acceptance | Date |
|---|---|---|---|
| Owner / Creative Director |  | ☐ Accept handover ☐ Revise |  |
| Producer |  | ☐ Accept handover ☐ Revise |  |
| Technical Director |  | ☐ Accept handover ☐ Revise |  |
| Art Lead |  | ☐ Accept handover ☐ Revise |  |

**Sequencing option approved:** ☐ O-06 Option 1 ☐ O-06 Option 2 ☐ O-06 Option 3

**Conditions / notes:** _______________________________________________________

## 12. Verdict

**HANDOVER COMPLETE — IMPLEMENTATION NOT STARTED; OWNER SEQUENCING REQUIRED.**

The 45 requirements are fully listed and traceable. The phase is not ready to
start as a whole: 33/45 depend on later-phase or owner work, six cycles touch 7A,
and the owner has not signed the sequencing decision.
