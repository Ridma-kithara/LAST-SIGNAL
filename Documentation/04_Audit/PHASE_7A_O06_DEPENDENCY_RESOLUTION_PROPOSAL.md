# LAST SIGNAL — O-06 PHASE 7A DEPENDENCY RESOLUTION PROPOSAL

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MSR-O06-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | ANALYSIS COMPLETE — OWNER APPROVAL REQUIRED; NO IMPLEMENTATION |
| Scope | Dependency, cycle, sequencing and owner-decision analysis for the 45 Phase 7A requirements. |
| Authority | Decision-support analysis only. It does not implement Phase 7A, change the 329-requirement register, change phase allocation, or amend any Bible, asset or Unity file. |
| Purpose | Resolve O-06 with an exact, evidence-based sequencing proposal that preserves every requirement ID and acceptance criterion. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only investigation boundary.** No Unity scene, script, prefab, material,
> texture, Blender file, Story Bible v1.5, Production Bible v1.3, asset register,
> requirement dataset, future-phase register or prior audit document was modified
> to produce this report. Phase 7A has not been started. No purchase, cart,
> checkout, payment, subscription or licence acceptance was performed.

## 1. Executive summary

All **45** Phase 7A IDs reconcile exactly across the requirement dataset, the
Phase 7A handover and the future-phase register. The 45 rows contain **0**
`VERIFIED_COMPLETE`, **19** `PARTIALLY_IMPLEMENTED` and **26**
`NOT_IMPLEMENTED`; the priority split is **23 P0 / 11 P1 / 11 P2**.

The dependency graph is not sequential:

- **55 direct dependency edges** connect the 45 rows to **29 unique
  dependencies**.
- **33/45** rows have a direct non-7A dependency; **31** of those are open and
  **2** depend only on already-verified items (`TUL-01`, `TEC-04`).
- **12/45** have only in-phase dependencies, but only **4** of those can close
  entirely inside 7A (`MIS-32`, `TEC-01`, `TEC-02`, `TEC-06`).
- **43/45** have at least one open dependency of any kind.
- **Six strongly connected components** (dependency cycles) touch Phase 7A.
  They contain **nine** Phase 7A IDs: `TUL-02`, `CHR-12`, `STO-05`, `MIS-32`,
  `TEC-01`, `CHR-22`, `STO-07`, `UAC-11` and `TUL-03`.

The six cycles are:

1. **C1** — 36-node mission cycle, containing `TUL-03`.
2. **C2** — 5-node M1/M2/Wreck Coast cycle, containing `CHR-12`.
3. **C3** — 4-node dialogue/trust cycle, containing `CHR-22`, `STO-07` and
   `UAC-11`.
4. **C4** — 2-node Tideline/faction cycle, containing `STO-05`.
5. **C5** — 2-node mission-data/runtime cycle, containing `MIS-32` and
   `TEC-01`.
6. **C6** — 2-node Tidewatch cycle, containing `TUL-02`.

The owner brief records O-01 to O-03 as approved, O-04 as decided and O-05 as
partially verified. Those decisions are treated here as policy decisions,
**not** as evidence that the corresponding requirements, documents or assets
have been implemented. No signed O-01 to O-05 decision record was found in the
project; the dossier still shows `PENDING`, the asset register is still v1.0,
the Production Bible is still v1.3, and no official radio file exists. This
distinction is material: the O-02 and O-03 decisions do not satisfy the
`GOV-10`/`GOV-11` acceptance criteria, so the `GOV-08` official-asset chain
remains blocked until the documents are actually reissued.

**Recommendation.** Approve O-06 **conditionally** as a dependency-aware,
sub-batched activation plan — not as one batch and not as blanket permission to
start all 45 rows. The smallest safe start after signature is **Batch 1**:
`TUL-01`, `TEC-04`, and the joint `MIS-32`/`TEC-01` delivery. The official-asset
chain, dialogue seam, Tidewatch seam and forward-gated content require the
separate prerequisites and decisions listed in this report. O-06 can be approved
safely **as a conditional sequencing decision**; it cannot be approved safely as
an unconditional Phase 7A start.

## 2. Method and authority

The analysis is read-only. The authoritative dependency records are the
`deps` fields in the 329-row requirement dataset. The graph convention is:

- an edge `A -> B` means **A depends on B**;
- a cycle is a strongly connected component (SCC) with more than one node;
- a transitive dependency is any node reachable by following `deps` edges;
- a row is **cycle-involved** when it is inside an SCC that touches 7A, or when
  a direct dependency is inside such an SCC;
- no edge was deleted, reversed or re-weighted.

The six cycles were recomputed from the dataset, not copied from prose. The
45-ID roster and every acceptance criterion/test were cross-checked against the
handover and the future-phase register. The source hashes below were measured
before this report was written.

| Source | Path | SHA-256 |
|---|---|---|
| Requirement dataset | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` | `fec114d19cb127f83f0ec2a6a74e03c95ec9505673a048bb2728c22a516fbb59` |
| Phase 7A handover | `Documentation/04_Audit/PHASE_7A_IMPLEMENTATION_HANDOVER.md` | `6f7d78fa139cba2e42ee6728f65964ca255d7a50e04bd9cef390316166c60a34` |
| Future-phase register | `Documentation/05_Production/MASTER_FUTURE_PHASE_REQUIREMENTS_REGISTER.md` | `383612d5d4fe022fadb7cc57832a0d48245ea4d6c1e2e73d725e10322f3c9d6c` |
| Owner decision dossier | `Documentation/04_Audit/OWNER_DECISION_DOSSIER.md` | `5a4018f942cf6930a3f1e80c2aaae8a5ead926166cbc86686cfdf8443f2e153b` |
| Master source revalidation report | `Documentation/04_Audit/MASTER_SOURCE_REVALIDATION_REPORT.md` | `c47472a582c8a042ae8901b28fe5fb1e796d9fb3f1204ad2a8ff25787a3be60b` |
| Master source evidence index | `Documentation/04_Audit/MASTER_SOURCE_REVALIDATION_EVIDENCE_INDEX.md` | `e76dfeadaa927210b401faed7852eb66ae5ba180276cc2259f3209ee6d0a3ce0` |
| Story Bible v1.5 | `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |
| Production Bible v1.3 | `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` |

The requirement dataset is the source of truth for status, priority,
dependencies, acceptance criteria and tests. The handover and future-phase
register agree with it for all 45 IDs and all 45 acceptance/test pairs. No
requirement was invented, removed or re-labelled.

**Approval-record caveat.** The owner brief for this task records O-01 to O-03
as approved, O-04 as decided and O-05 as partially verified. The project files
still show the dossier as `PENDING`, the register as v1.0 and the Production
Bible as v1.3. This report therefore treats the brief as the policy decision
and separately records the missing signed records and unimplemented documents.
It does not treat “approved” or “decided” as “implemented” or “verified”.

## 3. The 45 Phase 7A requirements

### 3.1 Reconciliation

| Check | Result |
|---|---|
| Dataset Phase 7A rows | 45 |
| Handover Phase 7A rows | 45 |
| Future-register Phase 7A rows | 45 |
| Exact ID set match | Yes — 45/45, no missing, no extra |
| Status split | 0 verified / 19 partially implemented / 26 not implemented |
| Priority split | 23 P0 / 11 P1 / 11 P2 |
| Acceptance/test match | 45/45 exact between dataset and future-phase register; 45/45 present in handover |
| Direct dependency edges | 55 |
| Unique direct dependencies | 29 |
| Cycles touching 7A | 6 SCCs |
| 7A IDs inside cycles | 9 |

### 3.2 Roster: status, dependencies and blocking condition

The tables below preserve the handover grouping. “Indirect” is the transitive
closure excluding the row itself; the exact set for every row is in Appendix A.
“Activation” classifies what the row needs before it can close, not what it
needs before design work can begin.

#### Official assets and tools (11)

| ID | P | Status | Direct deps | Indirect (open) | Activation | Blocking condition |
|---|---|---|---|---|---|---|
| `GOV-08` | P0 | `PARTIALLY_IMPLEMENTED` | `GOV-11` | 2 (2 open): `GOV-10`, `GOV-11` | owner-only | `GOV-11` (OWNER/OWNER); O-02/O-03 approvals not yet implemented; register v1.1 and PB v1.4 absent |
| `TUL-13` | P0 | `PARTIALLY_IMPLEMENTED` | `GOV-08` | 3 (3 open): `GOV-08`, `GOV-10`, `GOV-11` | owner-only | `GOV-08` (7A/PARTIAL); chain through GOV-08 -> GOV-11 |
| `TUL-14` | P0 | `PARTIALLY_IMPLEMENTED` | `GOV-08` | 3 (3 open): `GOV-08`, `GOV-10`, `GOV-11` | owner-only | `GOV-08` (7A/PARTIAL); chain through GOV-08 -> GOV-11 |
| `TUL-15` | P0 | `PARTIALLY_IMPLEMENTED` | `GOV-08` | 3 (3 open): `GOV-08`, `GOV-10`, `GOV-11` | owner-only | `GOV-08` (7A/PARTIAL); chain through GOV-08 -> GOV-11 |
| `TUL-06` | P1 | `PARTIALLY_IMPLEMENTED` | `TUL-14` | 4 (4 open): `GOV-08`, `GOV-10`, `GOV-11`, `TUL-14` | owner-only | `TUL-14` (7A/PARTIAL); chain through TUL-14 -> GOV-08 -> GOV-11 |
| `TUL-01` | P1 | `PARTIALLY_IMPLEMENTED` | `TUL-20` | 1 (0 open): `TUL-20` | verified-only | None open; `TUL-20` is `VERIFIED_COMPLETE`. |
| `TUL-02` | P0 | `PARTIALLY_IMPLEMENTED` | `UAC-05` | 6 (6 open): `ENV-01`, `ENV-02`, `ENV-03`, `ENV-31`, `UAC-05`, `UAC-07` | forward | `UAC-05` (7C/PARTIAL; C6); UAC-05 is 7C; C6 |
| `TUL-03` | P1 | `NOT_IMPLEMENTED` | `MIS-07` | 123 (119 open); 7A:23/7B:68/7C:19/8A:6/8B:1/OWNER:2/—:4; Appendix A | owner+forward | `MIS-07` (7B/NOT_IMPL; C1); M7 is 7B; 36-node C1 |
| `TUL-04` | P2 | `NOT_IMPLEMENTED` | `EQP-06` | 7 (5 open): `EQP-01`, `EQP-06`, `SUR-17`, `TUL-01`, `TUL-17`, `TUL-20`, `TUL-25` | forward | `EQP-06` (7C/NOT_IMPL); EQP-06 is 7C |
| `TUL-05` | P1 | `NOT_IMPLEMENTED` | `UAC-11` | 16 (16 open); 7A:8/7B:1/7C:4/8A:3; Appendix A | forward | `UAC-11` (7A/NOT_IMPL; C3); UAC-11 is in C3 |
| `TUL-26` | P2 | `PARTIALLY_IMPLEMENTED` | `ENV-30` | 28 (28 open); 7A:7/7B:14/7C:4/8A:3; Appendix A | forward | `ENV-30` (7B/PARTIAL); O-01 A-2 approved; 7B ENV-30 not built |

#### Story, cast, factions and dialogue (19)

| ID | P | Status | Direct deps | Indirect (open) | Activation | Blocking condition |
|---|---|---|---|---|---|---|
| `STO-05` | P0 | `NOT_IMPLEMENTED` | `CHR-08`, `ENV-07`, `ENM-01` | 11 (11 open); 7A:4/7B:1/7C:3/8A:3; Appendix A | forward | `CHR-08` (7A/NOT_IMPL); `ENV-07` (7B/PARTIAL; C4); `ENM-01` (7C/NOT_IMPL); O-01 A-2 approved; 7B ENV-07 not built |
| `STO-06` | P0 | `PARTIALLY_IMPLEMENTED` | `CHR-08`, `CHR-21` | 5 (5 open): `CHR-01`, `CHR-02`, `CHR-03`, `CHR-08`, `CHR-21` | forward | `CHR-08` (7A/NOT_IMPL); `CHR-21` (7A/NOT_IMPL); CHR-08/CHR-21 reach CHR-02 in 8A |
| `STO-07` | P0 | `NOT_IMPLEMENTED` | `UAC-11`, `STO-10` | 15 (15 open); 7A:7/7B:1/7C:4/8A:3; Appendix A | forward | `UAC-11` (7A/NOT_IMPL; C3); `STO-10` (7C/NOT_IMPL; C3); STO-10 is 7C; no 7A-only closure |
| `STO-15` | P1 | `PARTIALLY_IMPLEMENTED` | `SUR-22`, `MIS-02` | 35 (35 open); 7A:10/7B:14/7C:7/8A:3/9:1; Appendix A | forward | `SUR-22` (7C/PARTIAL); `MIS-02` (7B/PARTIAL; C2); MIS-02 is in C2; SUR-22 is 7C |
| `CHR-08` | P0 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-09` | P0 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-10` | P0 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-11` | P0 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-12` | P0 | `NOT_IMPLEMENTED` | `CHR-02`, `MIS-02` | 17 (17 open); 7A:1/7B:12/7C:1/8A:3; Appendix A | forward | `CHR-02` (8A/PARTIAL); `MIS-02` (7B/PARTIAL; C2); M2/CHR-02 not available; C2 |
| `CHR-13` | P0 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-14` | P0 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-15` | P0 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-16` | P1 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-17` | P2 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-18` | P1 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-19` | P2 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-20` | P2 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-21` | P2 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL) |
| `CHR-22` | P0 | `NOT_IMPLEMENTED` | `UAC-11`, `STO-07` | 15 (15 open); 7A:7/7B:1/7C:4/8A:3; Appendix A | forward | `UAC-11` (7A/NOT_IMPL; C3); `STO-07` (7A/NOT_IMPL; C3); STO-10 is 7C; C3 |

#### Wildlife roster and consumables (7)

| ID | P | Status | Direct deps | Indirect (open) | Activation | Blocking condition |
|---|---|---|---|---|---|---|
| `WLD-01` | P1 | `NOT_IMPLEMENTED` | `WLD-07` | 2 (2 open): `WLD-07`, `WLD-15` | forward | `WLD-07` (8A/PARTIAL) |
| `WLD-02` | P1 | `PARTIALLY_IMPLEMENTED` | `WLD-08`, `WLD-09` | 14 (14 open); 7A:4/7B:4/7C:3/8A:2/8C:1; Appendix A | forward | `WLD-08` (8C/PARTIAL); `WLD-09` (7C/PARTIAL) |
| `WLD-03` | P2 | `NOT_IMPLEMENTED` | `WLD-07`, `ENV-26` | 8 (8 open): `ENV-01`, `ENV-02`, `ENV-03`, `ENV-17`, `ENV-25`, `ENV-26`, `WLD-07`, `WLD-15` | forward | `WLD-07` (8A/PARTIAL); `ENV-26` (7C/NOT_IMPL) |
| `WLD-04` | P2 | `NOT_IMPLEMENTED` | `WLD-07` | 2 (2 open): `WLD-07`, `WLD-15` | forward | `WLD-07` (8A/PARTIAL) |
| `WLD-05` | P2 | `NOT_IMPLEMENTED` | `WLD-07` | 2 (2 open): `WLD-07`, `WLD-15` | forward | `WLD-07` (8A/PARTIAL) |
| `WLD-06` | P2 | `PARTIALLY_IMPLEMENTED` | `WLD-08`, `WLD-10` | 18 (17 open); 7A:4/7B:4/7C:6/8A:2/8C:1/—:1; Appendix A | forward | `WLD-08` (8C/PARTIAL); `WLD-10` (7C/NOT_IMPL) |
| `SUR-30` | P2 | `PARTIALLY_IMPLEMENTED` | `SUR-05` | 2 (1 open): `SUR-01`, `SUR-05` | forward | `SUR-05` (7C/PARTIAL); SUR-05 is 7C |

#### Data, events, scenes, save and folders (8)

| ID | P | Status | Direct deps | Indirect (open) | Activation | Blocking condition |
|---|---|---|---|---|---|---|
| `ENM-12` | P0 | `NOT_IMPLEMENTED` | `CHR-02` | 3 (3 open): `CHR-01`, `CHR-02`, `CHR-03` | forward | `CHR-02` (8A/PARTIAL); CHR-02 is 8A |
| `MIS-32` | P0 | `PARTIALLY_IMPLEMENTED` | `TEC-01` | 1 (1 open): `TEC-01` | 7A-only | `TEC-01` (7A/PARTIAL; C5); joint delivery with TEC-01; no edge change |
| `UAC-11` | P0 | `NOT_IMPLEMENTED` | `CHR-22` | 15 (15 open); 7A:7/7B:1/7C:4/8A:3; Appendix A | forward | `CHR-22` (7A/NOT_IMPL; C3); C3; no 7A-only closure |
| `TEC-01` | P0 | `PARTIALLY_IMPLEMENTED` | `MIS-32` | 1 (1 open): `MIS-32` | 7A-only | `MIS-32` (7A/PARTIAL; C5); joint delivery with MIS-32; no edge change |
| `TEC-02` | P1 | `PARTIALLY_IMPLEMENTED` | `TEC-01` | 2 (2 open): `MIS-32`, `TEC-01` | 7A-only | `TEC-01` (7A/PARTIAL; C5); TEC-01 is in C5 |
| `TEC-03` | P0 | `PARTIALLY_IMPLEMENTED` | `ENV-01` | 3 (3 open): `ENV-01`, `ENV-02`, `ENV-03` | forward | `ENV-01` (7B/NOT_IMPL); O-01 A-2 approved; 7B ENV-01 not built |
| `TEC-04` | P0 | `PARTIALLY_IMPLEMENTED` | `MIS-33` | 1 (0 open): `MIS-33` | verified-only | None open; `MIS-33` is `VERIFIED_COMPLETE`. |
| `TEC-06` | P1 | `PARTIALLY_IMPLEMENTED` | `TEC-01` | 2 (2 open): `MIS-32`, `TEC-01` | 7A-only | `TEC-01` (7A/PARTIAL; C5); TEC-01 is in C5 |

### 3.3 Acceptance criteria and required tests

These are the exact dataset acceptance criteria and tests. The handover §8
evidence standard applies in addition: a file, hash, licence record, Unity
reference, PlayMode or execution test, built-player capture, visual comparison,
schema validation or save round-trip is required as applicable. “It imported”,
“it compiled” or “it is in the project” does not close a row.

| ID | Acceptance criterion | Required test / evidence |
|---|---|---|
| `GOV-08` | Each official prefab is placed in at least one playable scene, exercised by an interaction or mission, and captured in the built player. | Scene GUID reference check, PlayMode interaction test and built-player capture. |
| `TUL-13` | Crate is placed, searchable and save-aware in a playable scene. | Scene GUID check and search test. |
| `TUL-14` | Cable is placed, spliced and save-aware in a playable scene. | Scene GUID check and splice test. |
| `TUL-15` | Bridge is placed, traversable and weight-tested in a playable scene. | Traversal test and capture. |
| `TUL-06` | Splice kit repairs cables with a consumable and condition cost. | Cable repair test. |
| `TUL-01` | Multitool performs its canon functions with a visible model. | Tool interaction test and capture. |
| `TUL-02` | Tidewatch performs map, scan and decode as a physical device. | Device interaction test. |
| `TUL-03` | Cutter clears Hum Zones and consumes fuel. | Cutter/fuel/Hum Zone test. |
| `TUL-04` | Lantern provides fuelled light with a readable fuel state. | Lantern/fuel test. |
| `TUL-05` | Tuning fork drives the canon resonance puzzles. | Resonance puzzle test. |
| `TUL-26` | Canon prop counts and placements are met or formally revised. | Placement count audit. |
| `STO-05` | Each faction has a presence, at least one named representative, territory and a trust path. | Faction presence scene checks, dialogue tests and trust-state tests. |
| `STO-06` | Every named character is encounterable and their canon arc/outcome is represented. | Character encounter matrix and dialogue/outcome tests. |
| `STO-07` | Dialogue and choices are data-driven, recorded in save, and affect trust/outcomes. | Dialogue runner tests, save round-trip and branch-route tests. |
| `STO-15` | All canon evidence documents are readable, collectible and journal-linked. | Document inventory test and journal capture. |
| `CHR-08` | Noor is modelled, rigged, animated, voiced and encounterable in her canon scenes. | Character encounter test and capture. |
| `CHR-09` | Ostrander is modelled, rigged, voiced and encounterable in her canon scenes. | Character encounter test and capture. |
| `CHR-10` | Strand is modelled, rigged, voiced and encounterable in his canon scenes. | Character encounter test and capture. |
| `CHR-11` | Kestrel is modelled, rigged, voiced and encounterable in her canon scenes. | Character encounter test and capture. |
| `CHR-12` | Maren's body and cockpit scene are staged with the canon dignity and evidence. | M2 scene capture and asset check. |
| `CHR-13` | Nuwan is modelled, rigged, voiced and encounterable in Tideline. | Character encounter test and capture. |
| `CHR-14` | Isha is modelled, rigged, voiced and encounterable in her canon scenes. | Character encounter test and capture. |
| `CHR-15` | The Cantor is modelled, robed/masked, voiced and encounterable in the Hollows. | Character encounter test and capture. |
| `CHR-16` | Pell is modelled, rigged, voiced and encounterable on the Greenroof rim. | Character encounter test and capture. |
| `CHR-17` | Vask is modelled, rigged, voiced and encounterable in Warden content. | Character encounter test and capture. |
| `CHR-18` | Miri is modelled, rigged, voiced and encounterable in Tideline. | Character encounter test and capture. |
| `CHR-19` | Hal is modelled, rigged, voiced and encounterable in Harrow content. | Character encounter test and capture. |
| `CHR-20` | Rusk's recording and remains are staged in Vault 9/Ledger content. | Scene capture and audio playback test. |
| `CHR-21` | All four supporting cast are cast, placed and voiced where canon requires. | Cast inventory test and capture. |
| `CHR-22` | Dialogue is authored, voiced where required, subtitled and recorded in save. | Dialogue runner test, subtitle coverage test and audio capture. |
| `WLD-01` | Goat is modelled, animated, flees, can be cornered for food and is placed in its habitat. | Species profile test, behaviour test and capture. |
| `WLD-02` | Boar has root, charge, die and food yield, with charge telegraph and counterplay. | Behaviour test and animation inventory. |
| `WLD-03` | Eel swims, strikes in water at night and can be avoided. | Water behaviour test and capture. |
| `WLD-04` | Rats scurry, steal unattended food and act as a noise cue. | Scavenge test and capture. |
| `WLD-05` | Gull flock circles, lands, rises when disturbed and reveals player position. | Flock behaviour test and capture. |
| `WLD-06` | Crab has death, edible yield and full scuttle/flee behaviour. | Behaviour/food test and capture. |
| `SUR-30` | The consumable/medical set matches the canon item list. | Item inventory audit. |
| `ENM-12` | Faction-specific modular enemies and weapons meet the G.3/G.6 budgets. | Asset inventory and turnaround review. |
| `MIS-32` | Missions, objectives, triggers, dialogue and rewards are data assets editable without code. | Data-asset schema validation and a mission authored without a code change. |
| `UAC-11` | Dialogue UI presents speaker, text, choices and accessible subtitles. | Dialogue UI test and subtitle capture. |
| `TEC-01` | All content types are data assets with schemas and validation. | Data-asset schema test and content-authoring trial. |
| `TEC-02` | A typed event bus carries cross-system events with tests. | Event-bus unit tests and dependency audit. |
| `TEC-03` | Bootstrap, menu and region scenes load additively with clean state boundaries. | Scene-load test and state-reset test. |
| `TEC-04` | Every persistent choice, relationship, ending gate and world state is in the schema. | Save round-trip test for every schema field. |
| `TEC-06` | Folder tree and assembly boundaries match §L.1.1. | Folder audit. |

### 3.4 Required implementation and evidence

The “Required implementation” column below is the handover §7 text, preserved exactly. The acceptance test in §3.3 and the evidence standard in §11.2 together define the proof required for each row; neither a compile nor an import is sufficient.

| ID | Required implementation |
|---|---|
| `GOV-08` | Place each acquired wrapper prefab in a playable scene, wire its interaction or mission use, test it in the built player and capture the result. |
| `TUL-13` | Place the crate in a playable scene; wire search, loot and save state. |
| `TUL-14` | Place the cable in a playable scene; wire splice, power and save state. |
| `TUL-15` | Place the bridge in a playable scene; wire traversal, weight and save state. |
| `TUL-06` | Add the splice-kit consumable, repair condition and gameplay relay use. |
| `TUL-01` | Add the first-person multitool model, condition state and pry/cut/screw interactions. |
| `TUL-02` | Add the physical Tidewatch model, scan/decode, battery and pouch interactions. |
| `TUL-03` | Add the Field Cutter item, mesh, fuel, blade and brush/Hum Zone clearing. |
| `TUL-04` | Add the lantern item, placed light, fuel and refill behaviour. |
| `TUL-05` | Add the tuning-fork item, resonance targets, audio cue and frame interaction. |
| `TUL-26` | Author the canon prop counts/placements or obtain a signed formal revision. |
| `STO-05` | Create the six faction actors with territory, a named representative, world presence and a trust path. |
| `STO-06` | Author the encounter matrix, arcs, relationships and ending outcomes for every named character and the four supporting cast. |
| `STO-07` | Author data-driven dialogue, choices and consequences; persist them and route them to trust and ending state. |
| `STO-15` | Author every canon document, letter, manifest and readable evidence item; link each to the journal and collection system. |
| `CHR-08` | Author Noor's model, rig, animations, voice and canon scene placement. |
| `CHR-09` | Author Ostrander's model, rig, animations, voice and canon scene placement. |
| `CHR-10` | Author Strand's model, rig, animations, voice and canon scene placement. |
| `CHR-11` | Author Kestrel's model, rig, animations, voice and canon scene placement. |
| `CHR-12` | Stage Maren's body, cockpit scene, voice recording and the canon dignity/evidence beats. |
| `CHR-13` | Author Nuwan's model, rig, animations, voice and Tideline placement. |
| `CHR-14` | Author Isha's model, rig, animations, voice and canon scene placement. |
| `CHR-15` | Author the Cantor's model, robe/mask, rig, voice and Hollows placement. |
| `CHR-16` | Author Pell's model, rig, animations, voice and Greenroof rim placement. |
| `CHR-17` | Author Vask's model, rig, animations, voice and Warden placement. |
| `CHR-18` | Author Miri's model, rig, animations, voice and Tideline placement. |
| `CHR-19` | Author Hal's model, rig, animations, voice and Harrow placement. |
| `CHR-20` | Stage Rusk's recording and remains in Vault 9 / Ledger content. |
| `CHR-21` | Cast, model, place and voice the four supporting-cast members. |
| `CHR-22` | Implement the dialogue runner, voice/barks, lip-sync and subtitle consumer; persist state. |
| `WLD-01` | Author the feral goat model, rig, actions and flee/food behaviour; place it in its habitat. |
| `WLD-02` | Add root, charge and die actions, telegraph/counterplay and food yield to the wild boar. |
| `WLD-03` | Author the reef eel model, rig, swim/strike actions and night water-bite behaviour. |
| `WLD-04` | Author the rat model, rig, scurry actions and food-theft/noise behaviour. |
| `WLD-05` | Author the gull model/flock, glide/flap/land/take-off actions and disturbance behaviour. |
| `WLD-06` | Add the crab death action, edible yield and the complete scuttle/flee loop. |
| `SUR-30` | Add the missing Lantern Pages, medkit tiers and canon medicines to the item catalogue. |
| `ENM-12` | Author faction-specific modular enemy bodies, heads, gear, weapons and rigs to the §G.3 budgets. |
| `MIS-32` | Move the M1–M6 definitions into data assets; add schemas, validation and the authoring flow. |
| `UAC-11` | Build the dialogue panel with speaker, text, choices, subtitles, history and accessibility. |
| `TEC-01` | Convert missions, dialogue, enemies, encounters and frames to data assets with schemas and validation. |
| `TEC-02` | Implement one typed event bus and migrate cross-system events to it. |
| `TEC-03` | Build the bootstrap/menu/region additive scene architecture with clean state boundaries. |
| `TEC-04` | Extend the save schema for dialogue, trust, endings, NPC and cinematic state. |
| `TEC-06` | Create the §L.1.1 folder/assembly tree and move content into it. |

## 4. Dependency classification

### 4.1 Direct dependencies by class

Classification precedence is: cyclic first, then already verified, then owner,
then external source or asset, then not implemented, then partially implemented.
A dependency inside any 7A-touching SCC is classified cyclic even when the
dependent row is outside that SCC, because it cannot be closed by ordinary
sequencing.

| Class | Unique deps | Direct edges | IDs |
|---|---:|---:|---|
| Already satisfied and verified | 2 | 2 | `TUL-20`, `MIS-33` |
| Partially implemented but not accepted | 9 | 29 | `CHR-02`, `ENV-30`, `GOV-08`, `SUR-05`, `SUR-22`, `TUL-14`, `WLD-07`, `WLD-08`, `WLD-09` |
| Not implemented (non-cyclic) | 7 | 8 | `CHR-08`, `CHR-21`, `ENM-01`, `ENV-01`, `ENV-26`, `EQP-06`, `WLD-10` |
| Requires an owner decision | 1 | 1 | `GOV-11` |
| Blocked by an external source or asset | 0 | 0 | No direct 7A edge. External blockers are `GOV-09` (radio), `GOV-12` (organiser rules) and the 7B/7C/8A/8C/9 content dependencies. |
| Cyclic dependency requiring controlled resolution | 10 | 15 | `CHR-22`, `ENV-07`, `MIS-02`, `MIS-07`, `MIS-32`, `STO-07`, `STO-10`, `TEC-01`, `UAC-05`, `UAC-11` |
| **Total** | **29** | **55** |  |

The 15 cyclic edges are: `STO-05 -> ENV-07`; `STO-07 -> UAC-11`; `STO-07 ->
STO-10`; `STO-15 -> MIS-02`; `CHR-12 -> MIS-02`; `CHR-22 -> UAC-11`; `CHR-22 ->
STO-07`; `TUL-02 -> UAC-05`; `TUL-03 -> MIS-07`; `TUL-05 -> UAC-11`; `MIS-32 ->
TEC-01`; `UAC-11 -> CHR-22`; `TEC-01 -> MIS-32`; `TEC-02 -> TEC-01`; `TEC-06 ->
TEC-01`.

### 4.2 Row-level gate classification

There are two useful views. The first is the direct-edge view used by the
handover: 33 rows have at least one direct non-7A dependency — 31 open and 2
verified-only — and 12 have only in-phase dependencies. The second is the
transitive view, which is the honest activation view.

| View | Class | Count | IDs |
|---|---|---:|---|
| Direct edge | Direct non-7A dependency — open | 31 | `GOV-08`, `TUL-02`, `TUL-03`, `TUL-04`, `TUL-26`, `STO-05`, `STO-07`, `STO-15`, `CHR-08`, `CHR-09`, `CHR-10`, `CHR-11`, `CHR-12`, `CHR-13`, `CHR-14`, `CHR-15`, `CHR-16`, `CHR-17`, `CHR-18`, `CHR-19`, `CHR-20`, `CHR-21`, `WLD-01`, `WLD-02`, `WLD-03`, `WLD-04`, `WLD-05`, `WLD-06`, `SUR-30`, `ENM-12`, `TEC-03` |
| Direct edge | Direct non-7A dependency — verified only | 2 | `TUL-01`, `TEC-04` |
| Direct edge | Only in-phase dependencies | 12 | `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06`, `TUL-05`, `STO-06`, `CHR-22`, `MIS-32`, `UAC-11`, `TEC-01`, `TEC-02`, `TEC-06` |
| Transitive | Verified-only closure | 2 | `TUL-01`, `TEC-04` |
| Transitive | 7A-only open closure | 4 | `MIS-32`, `TEC-01`, `TEC-02`, `TEC-06` |
| Transitive | Owner-only closure | 5 | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` |
| Transitive | Owner + forward closure | 1 | `TUL-03` |
| Transitive | Forward-gated closure | 33 | `TUL-02`, `TUL-04`, `TUL-05`, `TUL-26`, `STO-05`, `STO-06`, `STO-07`, `STO-15`, `CHR-08`, `CHR-09`, `CHR-10`, `CHR-11`, `CHR-12`, `CHR-13`, `CHR-14`, `CHR-15`, `CHR-16`, `CHR-17`, `CHR-18`, `CHR-19`, `CHR-20`, `CHR-21`, `CHR-22`, `WLD-01`, `WLD-02`, `WLD-03`, `WLD-04`, `WLD-05`, `WLD-06`, `SUR-30`, `ENM-12`, `UAC-11`, `TEC-03` |

The 31 open direct non-7A rows include every character row except `CHR-22`,
all six wildlife rows, `GOV-08`, `TUL-26`, the Tidewatch (`TUL-02`), Field
Cutter (`TUL-03`), lantern (`TUL-04`), scene-architecture (`TEC-03`) and lore
(`STO-15`) rows. The 12 in-phase rows are
not automatically safe: `MIS-32`/`TEC-01` are the C5 pair, `CHR-22`/`UAC-11` are
in C3, `TUL-05` depends on C3, and `TUL-13`/`TUL-14`/`TUL-15`/`TUL-06` chain to
`GOV-08`, which chains to the owner-gated `GOV-11`.

### 4.3 External and owner blockers

| Blocker | Type | Affected 7A rows | Evidence / limit |
|---|---|---|---|
| `GOV-11` register reissue | Owner decision + documentation | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` | Register v1.0 still says all four assets `NOT ACQUIRED`; O-03 approval does not itself issue v1.1 or a signed supersession. |
| `GOV-10` §A.6.2 correction | Owner decision + documentation | `GOV-08` chain through `GOV-11` | Production Bible v1.3 unchanged; v1.4 not published; O-02 approval does not itself satisfy the `GOV-10` acceptance criterion. |
| O-01 A-2 scale policy | Owner decision + 7B implementation | `TEC-03`, `STO-05`, `TUL-26` | A-2 is approved as policy, but `ENV-01`, `ENV-07` and `ENV-30` are not built. The Production Bible §F.1.2/§F.3.1 height conflict remains outside O-02. |
| `GOV-09` official radio | External asset / owner decision | No direct 7A edge; `TUL-26` radio-set counts are separate | Radio remains `PAID_NOT_ACQUIRED`; custom replacement selected but not evidenced as implemented; official set is 3/4. |
| `GOV-12` organiser rules | External source | Final compliance, not a technical 7A edge | Rubric, deadline, file limits, engine rules, credits, presentation and team-size rules remain unavailable; O-05 is `PARTIALLY_VERIFIED`. |
| `CHR-02` 8A rig | Forward implementation | `CHR-08`–`CHR-21`, `STO-06`, `ENM-12`, `CHR-12`, `STO-05` | 53-bone generic rig; Humanoid/180-bone/6-hit-volume acceptance is not met. |
| `WLD-07`/`WLD-08`/`WLD-09`/`WLD-10` | Forward implementation | `WLD-01`–`WLD-06` | Shared creature shader, animation sets, behaviour model and food loop are 8A/8C/7C work. |
| `ENV-01`/`ENV-07`/`ENV-30` | Forward implementation | `TEC-03`, `STO-05`, `TUL-26` | The playable build is a 260 m × 260 m southern slice; the 70.3 km² envelope and region dressing do not exist. |
| `MIS-02`/`MIS-07` | Forward implementation | `CHR-12`, `TUL-03`, `STO-15` | M2 is a compressed slice; M7 is absent; both are inside cycles. |
| `ACC-03` phase 9 audio cue ring | Forward implementation | `STO-15` | The path is `STO-15 -> SUR-22 -> UAC-04 -> ACC-03`; the HUD/audio cue ring is phase 9 work. |
| `STO-10`/`UAC-05`/`ENM-01`/`SUR-05`/`ENV-26`/`EQP-06` | Forward implementation | Dialogue, Tidewatch, faction, survival, wildlife and lantern rows | 7C systems are not implemented; see the cycle sections. |

## 5. The six dependency cycles

### 5.1 Cycle summary

| Cycle | Size | 7A IDs | Non-7A nodes | Internal edges |
|---|---:|---|---|---:|
| C1 | 36 | `TUL-03` | `ENV-04`, `MIS-06`, `MIS-07`, `MIS-08`, `MIS-09`, `MIS-10`, `MIS-11`, `MIS-12`, `MIS-13`, `MIS-14`, `MIS-15`, `MIS-16`, `MIS-17`, `MIS-18`, `MIS-19`, `MIS-20`, `MIS-21`, `MIS-22`, `MIS-23`, `MIS-24`, `MIS-25`, `MIS-26`, `MIS-27`, `MIS-28`, `MIS-29`, `MIS-30`, `MIS-31`, `STO-04`, `STO-09`, `STO-11`, `TUL-07`, `TUL-08`, `TUL-09`, `TUL-10`, `TUL-11` | 57 |
| C2 | 5 | `CHR-12` | `ENV-06`, `MIS-01`, `MIS-02`, `STO-08` | 8 |
| C3 | 4 | `CHR-22`, `STO-07`, `UAC-11` | `STO-10` | 6 |
| C4 | 2 | `STO-05` | `ENV-07` | 2 |
| C5 | 2 | `MIS-32`, `TEC-01` | None | 2 |
| C6 | 2 | `TUL-02` | `UAC-05` | 2 |

Every cycle below is an SCC: each node can reach every other node by following
dependency edges. Therefore no topological order exists inside the SCC. A
normal ticket sequence that says “finish A, then B” cannot work when B is also
a prerequisite of A. The correct treatments are joint delivery, deferral to the
phase that owns the missing foundation, or a formally approved reallocation.
They are not permission to delete an edge or mark one side complete while the
other is open.

### 5.2 C1 — 36-node mission cycle (`TUL-03`)

**Nodes (36):** `ENV-04`, `MIS-06`, `MIS-07`, `MIS-08`, `MIS-09`, `MIS-10`,
`MIS-11`, `MIS-12`, `MIS-13`, `MIS-14`, `MIS-15`, `MIS-16`, `MIS-17`,
`MIS-18`, `MIS-19`, `MIS-20`, `MIS-21`, `MIS-22`, `MIS-23`, `MIS-24`,
`MIS-25`, `MIS-26`, `MIS-27`, `MIS-28`, `MIS-29`, `MIS-30`, `MIS-31`,
`STO-04`, `STO-09`, `STO-11`, `TUL-03`, `TUL-07`, `TUL-08`, `TUL-09`,
`TUL-10`, `TUL-11`.

**Why it prevents normal sequencing.** The cycle is anchored by `TUL-03 ->
MIS-07 -> MIS-06 -> ENV-04 -> STO-11 -> TUL-11 -> MIS-28 -> ... -> MIS-31 ->
STO-04 -> MIS-31`, with mission, tool and story branches throughout. `TUL-03`
is the Field Cutter; its acceptance criterion requires it to clear Hum Zones,
and `MIS-07` is the M7 mission that introduces the cutter. M7 cannot be
verified without the cutter, and the cutter cannot be verified without M7. The
cycle also contains the M6–M31 mission chain, `TUL-07`–`TUL-11`, `STO-04`,
`STO-09` and `STO-11`. This is a campaign dependency spanning 7B/7C/8A/8B and
the owner-gated `GOV-11`, not a 7A foundation dependency.

**Treatment.** Do not attempt to close `TUL-03` in 7A. Defer it until the M7
mission and the mission chain exist in 7B, its 7C/8A/8B dependencies are
available and `GOV-11` is closed, or formally reallocate it to 8B or later. A
joint 7A/7B slice would still import 7B mission work into 7A and is not
recommended. The exact 57 internal edges are in Appendix B.

### 5.3 C2 — 5-node M1/M2/Wreck Coast cycle (`CHR-12`)

**Nodes (5):** `CHR-12`, `ENV-06`, `MIS-01`, `MIS-02`, `STO-08`.

**Internal edges (8):** `CHR-12 -> MIS-02`; `ENV-06 -> MIS-01`; `ENV-06 ->
MIS-02`; `MIS-01 -> CHR-12`; `MIS-01 -> ENV-06`; `MIS-02 -> MIS-01`;
`MIS-02 -> STO-08`; `STO-08 -> MIS-02`.

**Why it prevents normal sequencing.** `CHR-12` (Maren's body/cockpit scene)
depends on `MIS-02` (M2), M2 depends on `MIS-01` (M1), and M1 depends on
`CHR-12`; `ENV-06` (Wreck Coast) and `STO-08` (Noor mystery/M2 evidence) close
the loop. The M1/M2 route exists only as a compressed slice; `CHR-02` is an 8A
rig dependency and `UAC-05` is a 7C interface dependency, both outside the
cycle. There is no 7A-only source node.

**Treatment.** Defer `CHR-12` until the M1/M2/Wreck Coast/Noor slice exists and
the `CHR-02` rig (8A) and `UAC-05` interface (7C) are available, or reallocate it
to 8A or later. A joint 7B delivery of `CHR-12` + `ENV-06` + `MIS-01` + `MIS-02`
+ `STO-08` is technically coherent only if the 7C/8A dependencies are handled
separately; it is not 7A work.

### 5.4 C3 — 4-node dialogue/trust cycle (`CHR-22`, `STO-07`, `UAC-11`)

**Nodes (4):** `CHR-22`, `STO-07`, `STO-10`, `UAC-11`.

**Internal edges (6):** `CHR-22 -> UAC-11`; `CHR-22 -> STO-07`; `STO-07 ->
UAC-11`; `STO-07 -> STO-10`; `STO-10 -> STO-07`; `UAC-11 -> CHR-22`.

**Why it prevents normal sequencing.** The dialogue UI (`UAC-11`), dialogue
runner/voice (`CHR-22`) and branching/consequence layer (`STO-07`) are mutually
defined; `STO-10` (faction trust/reputation, 7C) is also mutually dependent on
`STO-07`. There is no first node. `TUL-05` (tuning fork) depends on `UAC-11`,
so it inherits the cycle.

**Treatment.** Either (a) authorize a joint 7A/7C dialogue seam with `STO-10`'s
trust interface as a named 7C dependency and explicit 8A/8C character/voice
dependencies, or (b) formally reallocate `STO-07` and the dependent 7A rows to
8A/8C or later, or (c) defer the cluster. A “UI first” or “runner first” sequence
would produce code that cannot pass the acceptance tests because the
trust/consequence side and the rig/voice side are missing. It must not be
marked complete.

### 5.5 C4 — 2-node Tideline/faction cycle (`STO-05`)

**Nodes (2):** `ENV-07`, `STO-05`.

**Internal edges (2):** `ENV-07 -> STO-05`; `STO-05 -> ENV-07`.

**Why it prevents normal sequencing.** `STO-05` (six faction actors with
territory, representatives and trust paths) depends on `ENV-07` (Tideline Camp
region), while `ENV-07` depends on `STO-05` and on `CHR-13`/`CHR-18` (8A
characters). `STO-05` also depends on `CHR-08` (7A but 8A-gated) and `ENM-01`
(7C Warden patrols). No 7A-only order exists.

**Treatment.** Defer `STO-05` until Tideline (7B), the `CHR-02` rig (8A) and the
`ENM-01` enemy foundation (7C) exist, or reallocate it to 8A or later. O-01 A-2
approval fixes the scale policy but does not build Tideline.

### 5.6 C5 — 2-node mission-data/runtime cycle (`MIS-32`, `TEC-01`)

**Nodes (2):** `MIS-32`, `TEC-01`.

**Internal edges (2):** `MIS-32 -> TEC-01`; `TEC-01 -> MIS-32`.

**Why it prevents normal sequencing.** Mission content (`MIS-32`) must be data
assets, and the data architecture (`TEC-01`) must cover missions, dialogue,
enemies, encounters and frames. Each is the other's schema authority. There is
no external node in the SCC, so this is the one cycle that is genuinely a 7A
joint delivery.

**Treatment.** Deliver `MIS-32` + `TEC-01` as one joint data-architecture
batch. Define the schemas, migrate M1–M6, author at least one mission without a
code change, and run both acceptance tests before either row is marked
verified. No dependency edge change is needed.

### 5.7 C6 — 2-node Tidewatch cycle (`TUL-02`)

**Nodes (2):** `TUL-02`, `UAC-05`.

**Internal edges (2):** `TUL-02 -> UAC-05`; `UAC-05 -> TUL-02`.

**Why it prevents normal sequencing.** `TUL-02` is the physical Tidewatch
device (map/scan/decode/battery/pouch); `UAC-05` is the Tidewatch interface
(tabs, scan/decode states, battery/pouch feedback, 7C). Each is defined by the
other's state contract. `UAC-05` also depends on `UAC-07`. There is no 7A-only
source node.

**Treatment.** Either (a) authorize a joint 7A/7C Tidewatch seam with a frozen
device/UI interface, or (b) reallocate `TUL-02` to 7C or later, or (c) defer it.
A device-only implementation can be prototyped, but it cannot pass the
“map/scan/decode as a physical device” acceptance test without the UI contract
and the 7B map/region work. Do not mark `TUL-02` complete on a model alone.

### 5.8 The nine cycle-involved Phase 7A IDs

| ID | Cycle | In-cycle direct deps | Other direct deps | Indirect / open | 7A-only closure | Required resolution |
|---|---|---|---|---|---|---|
| `TUL-03` | C1 | `MIS-07` | None | 123 / 119 | No | Defer until 7B/7C/8A/8B and `GOV-11` exist or reallocate to 8B or later; no 7A-only closure. |
| `CHR-12` | C2 | `MIS-02` | `CHR-02` | 17 / 17 | No | Defer until 7B/7C/8A exist or reallocate to 8A or later; joint M1/M2 slice only. |
| `STO-05` | C4 | `ENV-07` | `CHR-08`, `ENM-01` | 11 / 11 | No | Defer until 7B/7C/8A exist or reallocate to 8A or later; needs Tideline and 8A/7C. |
| `MIS-32` | C5 | `TEC-01` | None | 1 / 1 | Yes, joint | Joint 7A data-architecture delivery with `TEC-01`. |
| `TEC-01` | C5 | `MIS-32` | None | 1 / 1 | Yes, joint | Joint 7A data-architecture delivery with `MIS-32`. |
| `CHR-22` | C3 | `UAC-11`, `STO-07` | None | 15 / 15 | No | Joint 7A/7C dialogue seam or reallocate to 8A/8C; needs `STO-10`. |
| `STO-07` | C3 | `UAC-11`, `STO-10` | None | 15 / 15 | No | Joint 7A/7C dialogue seam or reallocate to 8A/8C; needs `STO-10`. |
| `UAC-11` | C3 | `CHR-22` | None | 15 / 15 | No | Joint 7A/7C dialogue seam or reallocate to 8A/8C; needs `STO-10`. |
| `TUL-02` | C6 | `UAC-05` | None | 6 / 6 | No | Joint 7A/7C Tidewatch seam or reallocate to 7C or later. |

## 6. Proposed safe sequence

### 6.1 Decision

Phase 7A should **not** be executed as one batch. It should be divided into
prerequisite and implementation sub-batches, with a hard rule that a row closes
only when its own acceptance test and evidence exist. The sequence below is a
refined **O-06 Option 1** (dependency-aware activation). It preserves all 45
IDs and all acceptance criteria. It does not reallocate anything by itself.

Relative to the dossier's Option 1 wording, this is a stricter refinement:
(a) the dialogue cluster is not started as ordinary 7A work because it cannot
close without `STO-10`; it becomes the conditional B4; (b) the official-asset
chain becomes B3, gated on published `GOV-10`/`GOV-11` artefacts rather than
approval alone; and (c) `TEC-02`/`TEC-06` are separated into B2 after `TEC-01`.
The 45 IDs and the phase count are unchanged.

### 6.2 Batches

| Stage | Batch | IDs | Precondition | Can close in 7A? | Why |
|---|---|---|---|---|---|
| P0 | Governance record | O-01 to O-06 signed/recorded; no implementation | Owner | No | The brief records the O-01–O-05 decisions; the project still needs signed records. O-06 is this decision. |
| P1 | Document prerequisites | PB v1.4 §A.6.2; asset register v1.1 or signed supersession; O-01 A-2 record | Owner / documentation | No | `GOV-10` and `GOV-11` acceptance criteria require published documents, not approval alone. |
| B1 | Independent foundation | `TUL-01`, `TEC-04`, `MIS-32` + `TEC-01` joint | O-06 signed | Yes — 4 IDs | The only rows with a verified-only closure or a pure 7A joint seam; nothing outside 7A is needed. |
| B2 | Data consumers | `TEC-02`, `TEC-06` | `TEC-01` complete | Yes — 2 IDs | Typed event bus and folder/assembly tree follow the data model. |
| B3 | Official asset chain | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` | P1: `GOV-11` register + `GOV-10` v1.4 | Yes — 5 IDs | Provenance evidence says the three official prefabs are acquired and verified; playable placement plus the register/PB prerequisites remain. |
| B4 | Dialogue seam | `UAC-11`, `CHR-22`, `STO-07`, `TUL-05` | C3 resolution: joint 7A/7C seam or reallocation | Only if seam authorized | `STO-10` is 7C, the rig/voice work is 8A/8C; no 7A-only closure. `TUL-05` depends on `UAC-11`. |
| B5 | Tidewatch seam | `TUL-02` | C6 resolution: joint 7A/7C seam or reallocation | Only if seam authorized | `UAC-05` is 7C and the map/region work is 7B; the device/UI contract is mutual. |
| B6 | Forward-gated content | 29 rows: CHR-08–CHR-21, ENM-12, STO-06, WLD-01–WLD-06, SUR-30, STO-15, STO-05, TUL-03, TUL-04, TEC-03, TUL-26 | 8A `CHR-02`/`WLD-07`, 8C `WLD-08`, 7C `WLD-09/10`/`ENV-26`/`SUR-05`/`SUR-22`/`UAC-04`/`UAC-05`/`STO-10`/`ENM-01`/`EQP-06`, 7B `ENV-01`/`ENV-07`/`ENV-30`/`MIS-02`/`MIS-07`, 9 `ACC-03` | No, not in 7A | These rows are real 7A requirements but their foundations are later-phase work. Defer or reallocate. |
| B7 | Verification | All 45 rows | B1–B6 complete or formally reallocated | Yes — only at 45/45 | Phase 7A closes only when every row has its own acceptance evidence. |

### 6.3 What must happen outside Phase 7A before 7A can begin

“Begin” has two meanings, and they must not be conflated.

**Before any 7A implementation starts:**

1. O-06 is signed.
2. The O-01 to O-05 policy decisions are recorded in a signed project record.
   The brief is not a substitute for the project record.
3. The owner accepts that B1/B2 start while the forward-gated rows remain open.
   This is the non-sequential phase plan, not a claim that 7A is complete.

**Before the official-asset chain (B3) starts:**

1. `GOV-10` is closed by a published Production Bible v1.4 carrying the
   approved §A.6.2 text and a change-log entry, with v1.3 byte-identical.
2. `GOV-11` is closed by asset register v1.1 or a signed supersession that
   records 3 acquired + 1 not acquired, with hashes and licence rows reconciled.
3. The bridge publisher/attribution conflict (`TAK0YT0` vs `kakoyto`) has a
   recorded decision. It does not block the code, but it blocks a clean credits
   claim.

**Before B4/B5/B6 close:**

1. The dialogue seam requires `STO-10` (7C) and the `CHR-02`/voice work
   (8A/8C), or a signed reallocation.
2. The Tidewatch seam requires `UAC-05` (7C) and 7B map/region work, or a
   signed reallocation.
3. The forward-gated rows require the named 7B/7C/8A/8C/9 work. No amount of
   7A scheduling can substitute for it.

**Before the Phase 7A close verdict:**

1. O-01 to O-06 are signed and recorded.
2. The 45 rows are `VERIFIED_COMPLETE` in a reissued dataset.
3. The official asset register and §A.6.2 correction are published.
4. The radio position is a recorded 3/4 descope or a completed acquisition.
5. The GAMORA clarification is answered or the S-04-binding position is
   formally recorded.
6. The six cycles are closed by joint delivery or formal reallocation.

### 6.4 Work that can be completed independently

The following can be completed and verified without falsely claiming a
forward-gated row:

- `TUL-01` — the only open dependency is `TUL-20`, which is verified.
- `TEC-04` — the only open dependency is `MIS-33`, which is verified.
- `MIS-32` + `TEC-01` — a joint 7A data-architecture delivery; both acceptance
  tests must pass together.
- `TEC-02`, `TEC-06` — after `TEC-01`, both are 7A-only.
- `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` — after the register/PB
  prerequisites, the three acquired official prefabs can be placed, exercised
  and captured in playable content.

### 6.5 Work that cannot be completed in 7A without a scope change

- `TUL-03`, `CHR-12`, `STO-05` — their closures include 7B/7C/8A/8B
  foundations; `TUL-03` also reaches owner-gated `GOV-11`.
- `CHR-22`, `STO-07`, `UAC-11`, `TUL-05` — the dialogue/trust cycle includes
  `STO-10` (7C) and the `CHR-02`/voice work (8A/8C).
- `TUL-02` — the Tidewatch cycle includes `UAC-05` (7C) and 7B map/region work.
- `CHR-08`–`CHR-21`, `ENM-12`, `STO-06` — need `CHR-02` (8A).
- `WLD-01`–`WLD-06`, `SUR-30` — need `WLD-07`/`WLD-08`/`WLD-09`/`WLD-10`/
  `ENV-26`/`SUR-05`.
- `TUL-04` — needs `EQP-06` (7C).
- `STO-15` — needs `MIS-02` (7B), `SUR-22`/`UAC-04` (7C) and `ACC-03` (9).
- `TEC-03`, `TUL-26` — need 7B world and prop work.

## 7. Dependency-change proposals

### 7.1 No dependency edge is deleted or reversed

This report proposes **zero changes to the dependency edges**. The six cycles
are resolved by joint delivery, deferral or a formal phase reallocation. That
preserves the 329-requirement register and the 45/87/64 allocation unless the
owner separately chooses Option 2.

For every cycle, the original dependency, proposed treatment, justification,
risks, approval and evidence are:

| Cycle | Original dependency | Proposed treatment | Technical justification | Risks / consequences | Owner approval | Audit evidence |
|---|---|---|---|---|---|---|
| C5 | `MIS-32 -> TEC-01`; `TEC-01 -> MIS-32` | Keep both edges; joint 7A delivery | Mission data and the schema/runtime are one design seam; neither can pass its acceptance test alone. | Scope creep; both rows must be signed off together; no partial closure. | O-06 batch approval | Both ACs; schema validation; mission authored without code; data-asset test. |
| C3 | `CHR-22 -> UAC-11/STO-07`; `STO-07 -> UAC-11/STO-10`; `STO-10 -> STO-07`; `UAC-11 -> CHR-22` | Keep edges; joint 7A/7C seam or reallocate `STO-07`/cluster to 8A/8C | UI, runner, branching and trust are one contract; `STO-10` is the trust owner, and the `CHR-02` rig/voice work is 8A/8C. | Pulling 7C/8A/8C work into 7A; false closure if UI ships without consequences. | Owner decision O-06-B | Dialogue runner, subtitle coverage, save round-trip, branch/trust tests. |
| C6 | `TUL-02 -> UAC-05`; `UAC-05 -> TUL-02` | Keep edges; joint 7A/7C seam or reallocate `TUL-02` to 7C or later | Device state and UI state are one contract; the map/scan/decode test needs both, with 7B map/region dependencies. | A model-only Tidewatch passes no acceptance test; 7C work pulled into 7A. | Owner decision O-06-C | Device interaction test; UI tabs/scan/decode/battery/pouch capture. |
| C1 | `TUL-03 -> MIS-07`; 57 internal edges | Keep edges; defer/reallocate `TUL-03` to 8B or later | The Field Cutter is introduced in M7 (7B), but its closure also needs 7C, 8A/8B and `GOV-11`. | A 36-node mission cycle cannot be absorbed by 7A; a 7B-only move would still leave 7C/8A/8B and GOV-11 blockers. | Owner decision O-06-D; GOV-11 via O-03 | M7 PlayMode route; cutter/fuel/Hum Zone test. |
| C2 | `CHR-12 -> MIS-02`; 8 internal edges | Keep edges; defer/reallocate `CHR-12` to 8A or later | Maren's body/cockpit beat needs M2 (7B), the `CHR-02` rig (8A) and `UAC-05` (7C). | Character art without the mission beat or rig cannot pass the M2 capture test. | Owner decision O-06-D | M2 scene capture; Maren asset check. |
| C4 | `STO-05 -> ENV-07`; `ENV-07 -> STO-05` | Keep edges; defer/reallocate `STO-05` to 8A or later | Faction presence needs Tideline (7B), the `CHR-02` rig (8A) and `ENM-01` (7C). | Lore-only faction work cannot pass presence/trust tests; 7B/7C/8A content pulled into 7A. | Owner decision O-06-D | Faction presence scene checks; dialogue/trust tests. |

### 7.2 Optional phase reallocations (Option 2 only)

If the owner wants Phase 7A to close within a bounded window, the honest
alternative is a formal reallocation, not a dependency edit. These are options,
not recommendations. Any one of them changes the 45/87/64 allocation and
requires a register revision, an audit note and a re-baseline of the phase
counts.

| ID(s) | Original phase | Earliest safe phase | Technical justification | Risks / consequences | Required approval | Required audit evidence |
|---|---|---|---|---|---|---|
| `TUL-03` | 7A | 8B or later | The cutter is introduced in M7 (7B), but its closure also needs 7C, 8A/8B and owner-gated `GOV-11`; a single 7B move would not clear it. | 7A count becomes 44; 8B grows; the cutter is delivered after M7 unless M7 is re-sequenced. | Owner + producer; register revision | M7 PlayMode route; cutter/fuel/Hum Zone test; revised phase counts. |
| `CHR-12` | 7A | 8A or later | Maren's body/cockpit beat needs M2 (7B), the `CHR-02` rig (8A) and `UAC-05` (7C). | 7A count becomes 44; 8A grows; the M2 beat is delivered after the mission unless jointly scheduled. | Owner + producer; register revision | M2 capture; Maren asset check; revised phase counts. |
| `STO-05` | 7A | 8A or later | Faction presence needs Tideline (7B), the `CHR-02` rig (8A) and `ENM-01` (7C). | 7A count becomes 44; 8A grows; faction/trust design moves after the region. | Owner + producer; register revision | Faction presence/trust tests; revised phase counts. |
| `STO-07` + `CHR-22` + `UAC-11` + `TUL-05` | 7A | 8A/8C or later | The seam needs `STO-10` (7C), the `CHR-02` rig (8A) and voice/subtitle work (8C); 7C alone is insufficient. | 7A count becomes 41 if all four move; 8A/8C grows; the dialogue foundation is no longer a 7A deliverable. | Owner + producer; register revision | Dialogue runner/UI/subtitle/save/branch tests; revised phase counts. |
| `TUL-02` | 7A | 7C or later | The Tidewatch device and `UAC-05` interface are one 7C seam, with 7B map/region dependencies. | 7A count becomes 44; 7C grows; the device is delivered with the interface; the 7A tool set loses the Tidewatch. | Owner + producer; register revision | Device interaction test; UI capture; revised phase counts. |

No combination is applied by this report. The owner must choose a combination
explicitly; the 7A count must then be recomputed and the register reissued. If
the owner chooses none, the 45-row 7A phase remains open until 7B/7C/8A/8C/9
work exists.

## 8. Approved decisions check

The owner brief records O-01 to O-03 as approved, O-04 as decided and O-05 as
partially verified. The table separates the **policy decision** from the
**implementation/documentation evidence**. The latter is not complete.

| Decision | Owner decision / policy | Project record | Implementation / document status | Effect on 7A / remaining blocker |
|---|---|---|---|---|
| O-01 | A-2: 70.3 km² playable + 143.7 km² scenic/HLOD; total 214 km²; Mount Vessa 780 m | Approved in the owner brief; no signed record found; dossier still `PENDING` | Policy only; `ENV-01`/`ENV-02`/`ENV-03` not built; current slice 260 m × 260 m, 48 m | `TEC-03`, `STO-05`, `TUL-26` still gated by 7B; PB §F.1.2/§F.3.1 height conflict remains |
| O-02 | Controlled correction of Production Bible §A.6.2 | Approved in the owner brief; no signed record; proposal still `PENDING`; v1.3 unchanged | v1.4 not published; `GOV-10` AC not met | `GOV-11` chain and B3 official-asset chain remain blocked |
| O-03 | Controlled Official Asset Register update | Approved in the owner brief; no signed record; register v1.0 unchanged | v1.1/supersession not issued; `GOV-11` AC not met | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` remain blocked |
| O-04 | Military Radio remains `PAID_NOT_ACQUIRED`; custom Blender replacement selected | Approved in the owner brief; no signed record; `GOV-09` still `BLOCKED`; no official radio file | Custom replacement not evidenced as imported/integrated; official set 3/4 | No direct 7A edge; `GOV-09`/`TUL-23` remain open; requirement 7 and 3/4 disclosure remain |
| O-05 | `PARTIALLY_VERIFIED — ORGANISER CLARIFICATION REQUIRED` | Partially verified in the owner brief; no clarification response; dossier still `PENDING` | S-04 remains binding; missing rubric/deadline/file/engine/rating/credits/presentation/team rules | Final compliance certainty and the requirement-7 claim remain open; not a technical 7A edge |
| O-06 | This sequencing decision | This report — pending signature | No implementation started | Batch 1 may start only after signature; B3–B6 require the stated prerequisites |

**Key finding.** O-02 and O-03 are approvals to make controlled changes, not the
changes themselves. `GOV-10` requires a signed correction and a published v1.4;
`GOV-11` requires a reissued register or signed supersession. Until those
artefacts exist, `GOV-08` cannot close, and the five-row official-asset chain
cannot start. O-01 approval fixes the scale target but does not build the 7B
world. O-04 records a 3/4 position but does not create the official radio.
O-05 is explicitly partial.

## 9. Owner decisions still required

| ID | Decision required | Why it is needed | Required before |
|---|---|---|---|
| O-06 | Approve the conditional, sub-batched Option 1 plan | A one-batch start is impossible without ignoring 31 open forward/owner dependencies and six cycles. | Any 7A implementation |
| O-06-A | Confirm Batch 1 (`TUL-01`, `TEC-04`, `MIS-32` + `TEC-01`) may start after signature | These are the only rows with a verified-only closure or a pure 7A joint seam. | Batch 1 |
| O-06-B | Choose the C3 treatment: joint 7A/7C dialogue seam or reallocate `STO-07`/cluster to 8A/8C | `STO-10` is 7C and the rig/voice work is 8A/8C; UI/runner cannot pass without the trust/consequence and character layers. | B4 |
| O-06-C | Choose the C6 treatment: joint 7A/7C Tidewatch seam or reallocate `TUL-02` to 7C or later | `UAC-05` is 7C and the map/region work is 7B; device and UI share one state contract. | B5 |
| O-06-D | Choose defer or reallocate for C1/C2/C4 (`TUL-03`, `CHR-12`, `STO-05`) | Their closures include 7B/7C/8A/8B foundations; 7A cannot close them alone. | B6 |
| O-06-E | Authorize the P1 documentation prerequisites | `GOV-10`/`GOV-11` need published artefacts, not approval alone. | B3 |
| O-01 | Record the A-2 approval in a signed decision record | The project dossier still says `PENDING`. | Any 7B scale work; B6 scale rows |
| O-02 | Publish Production Bible v1.4 §A.6.2 and change log | `GOV-10` acceptance criterion is not met by approval alone. | B3 / `GOV-11` |
| O-03 | Issue asset register v1.1 or signed supersession | `GOV-11` acceptance criterion is not met by approval alone. | B3 / `GOV-08` |
| O-04 | Record the 3/4 descope and custom replacement acceptance | The official radio is still absent; requirement 7 remains at risk. | Final compliance; not a 7A technical edge |
| O-05 | Send the organiser clarification and record the response | S-04 remains binding; missing rules cannot be invented. | Final compliance / 7A close |

## 10. Risks

| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| Marking one side of a cycle complete | High if a normal ticket queue is used | False 7A progress; failed acceptance | Joint delivery or reallocation; both ACs required. |
| Pulling 7B/7C/8/9 work into 7A | High | Phase boundary collapse; schedule and scope explosion | B4/B5/B6 gates; no 7B/7C/8/9 closure counted as 7A. |
| Treating O-02/O-03 approval as document completion | High | `GOV-08` chain cannot close; audit contradiction | P1 prerequisites; published v1.4 and register v1.1. |
| Starting B3 before `GOV-11` | Medium | Official prefabs placed against a stale register | Block B3 until register/supersession exists. |
| 3/4 official asset position | Certain | Requirement 7 and competition claim at risk | Recorded O-04 descope; no false 4/4 claim. |
| O-01 scale mismatch | Certain | 7B world cannot match canon in the current slice | A-2 plan; 7B re-baseline; do not claim 214 km² is built. |
| O-05 missing rules | Certain | Compliance cannot be certified | Clarification request; keep S-04 binding. |
| Reallocation changes counts | Medium if Option 2 | 329/293/45 reconciliation breaks | Register revision, audit note, recomputed counts. |
| Mac-only performance evidence | Certain | Windows/RTX/native-4K/controller claims unsupported | Phase 11 optional verification; do not lower quality. |
| Missing signed O-01–O-05 records | High | O-06 approval lacks a clean governance chain | Sign/record all decisions before implementation. |

## 11. Acceptance and verification plan

### 11.1 O-06 acceptance criteria

O-06 is accepted only when:

1. The owner signs the conditional sub-batch plan and the Batch 1 start.
2. The 45 IDs remain unchanged; no dependency edge is edited.
3. Any reallocation is separately signed and reflected in a reissued register
   with recomputed counts.
4. The P0/P1 prerequisites are assigned to named owners and dates.
5. No Phase 7A implementation starts before the signature.

### 11.2 Batch verification

Every batch uses the exact acceptance criterion and test in §3.3. The evidence
standard is:

- file path and SHA-256 where applicable;
- licence record where applicable;
- Unity import/prefab/scene GUID;
- PlayMode or equivalent execution test;
- built-player capture for the macOS development slice;
- visual capture against the authored target;
- schema validation and content-authoring trial;
- save round-trip for every new persistent field;
- regression check that frozen Phase 4/5/6 scenes and hashes are unchanged.

No proxy closes a row. A model, a compile, an import or a scene reference is not
an acceptance result.

### 11.3 Phase 7A close checklist

Phase 7A closes only when:

1. All 45 IDs are `VERIFIED_COMPLETE` in a reissued dataset, or a signed
   reallocation has changed the phase count.
2. O-01 to O-06 are signed and recorded.
3. The asset register v1.1/supersession and Production Bible v1.4 §A.6.2 are
   published.
4. The radio position is a recorded 3/4 descope or a completed acquisition.
5. The GAMORA clarification is answered or the S-04-binding position is
   recorded.
6. The six cycles are closed by joint delivery or formal reallocation.
7. No 7B/7C/8/9/10 work is counted as 7A.
8. The Phase 6 verdict remains `PARTIALLY COMPLETE`.

### 11.4 Audit evidence for this decision

- This report's SHA-256, reported after the final write.
- The 45/45 reconciliation table and the exact six-cycle list.
- The dependency dataset hash and the handover/register hashes in §2.
- A signed O-06 record and the O-01–O-05 records.
- If reallocation is chosen, the register revision and recomputed 329/293 and
  phase counts.

## 12. Final O-06 recommendation

**O-06 can be approved safely only as a conditional sequencing decision.** The
recommended decision is:

1. Approve **Option 1**, refined into the sub-batches in §6.
2. Authorize **Batch 1** after signature: `TUL-01`, `TEC-04`, and the joint
   `MIS-32` + `TEC-01` delivery.
3. Do **not** authorize B3 until `GOV-10` and `GOV-11` are actually closed by
   published documents.
4. Do **not** authorize B4/B5 until the owner chooses a joint 7A/7C seam or a
   formal reallocation.
5. Do **not** authorize B6 until the named 7B/7C/8A/8C/9 foundations exist.
6. Do **not** delete or reverse any dependency edge, and do **not** mark any
   cycle side complete while the other side is open.
7. If the owner will not accept sub-batching, the honest fallback is a formal
   Option 2 reallocation or a hold until the forward phases exist, not a
   one-batch 7A start.

This preserves the 45 IDs, the acceptance criteria and the 329-requirement
register. It does not claim that any approved decision has been implemented.

## 13. Validation and integrity

| Check | Result |
|---|---|
| Dataset 7A IDs | 45 unique |
| Handover 7A IDs | 45 unique; exact set match |
| Future-register 7A IDs | 45 unique; exact set match |
| Acceptance/test pairs | 45/45 exact between dataset and register; 45/45 present in handover |
| Status split | 0 verified / 19 partial / 26 not implemented |
| Priority split | 23 P0 / 11 P1 / 11 P2 |
| Direct edges / unique deps | 55 / 29 |
| Cycles / 7A IDs in cycles | 6 / 9 |
| Dependency edges changed | 0 |
| Phase allocation changed | 0 (unless owner separately chooses Option 2) |
| Source hashes | Match the values in §2 |
| Implementation started | No |

The report was generated from the dataset, not from memory. The six cycles were
recomputed with a strongly connected components pass over all 329 rows. No
requirement was added, removed, re-labelled or reallocated. No source, Bible,
Unity, Blender or asset file was modified. The only new file is this report.

**Document hash note.** A file cannot contain its own final SHA-256 without
changing that hash. The final SHA-256 of this report is reported in the delivery
response after the last write.

## Appendix A — Full transitive dependency sets

Each row lists every transitive dependency (excluding the row itself), in
sorted order. These are the exact sets used for the “Indirect” column and the
activation classification.

- **GOV-08** (2): `GOV-10`, `GOV-11`
- **TUL-13** (3): `GOV-08`, `GOV-10`, `GOV-11`
- **TUL-14** (3): `GOV-08`, `GOV-10`, `GOV-11`
- **TUL-15** (3): `GOV-08`, `GOV-10`, `GOV-11`
- **TUL-06** (4): `GOV-08`, `GOV-10`, `GOV-11`, `TUL-14`
- **TUL-01** (1): `TUL-20`
- **TUL-02** (6): `ENV-01`, `ENV-02`, `ENV-03`, `ENV-31`, `UAC-05`, `UAC-07`
- **TUL-03** (123): `CHR-01`, `CHR-02`, `CHR-03`, `CHR-08`, `CHR-09`, `CHR-10`, `CHR-11`, `CHR-12`, `CHR-13`, `CHR-14`, `CHR-15`, `CHR-18`, `CHR-22`, `CHR-25`, `ENM-01`, `ENM-06`, `ENM-07`, `ENM-08`, `ENV-01`, `ENV-02`, `ENV-03`, `ENV-04`, `ENV-05`, `ENV-06`, `ENV-07`, `ENV-08`, `ENV-09`, `ENV-10`, `ENV-11`, `ENV-12`, `ENV-13`, `ENV-14`, `ENV-15`, `ENV-17`, `ENV-18`, `ENV-19`, `ENV-20`, `ENV-21`, `ENV-22`, `ENV-25`, `ENV-26`, `ENV-27`, `ENV-31`, `EQP-01`, `EQP-06`, `EQP-07`, `GOV-08`, `GOV-10`, `GOV-11`, `MIS-01`, `MIS-02`, `MIS-03`, `MIS-04`, `MIS-05`, `MIS-06`, `MIS-07`, `MIS-08`, `MIS-09`, `MIS-10`, `MIS-11`, `MIS-12`, `MIS-13`, `MIS-14`, `MIS-15`, `MIS-16`, `MIS-17`, `MIS-18`, `MIS-19`, `MIS-20`, `MIS-21`, `MIS-22`, `MIS-23`, `MIS-24`, `MIS-25`, `MIS-26`, `MIS-27`, `MIS-28`, `MIS-29`, `MIS-30`, `MIS-31`, `MIS-32`, `MIS-36`, `STO-04`, `STO-05`, `STO-07`, `STO-08`, `STO-09`, `STO-10`, `STO-11`, `STO-17`, `SUR-07`, `SUR-08`, `SUR-10`, `SUR-17`, `SUR-19`, `TEC-01`, `TEC-10`, `TEC-17`, `TUL-01`, `TUL-02`, `TUL-04`, `TUL-05`, `TUL-07`, `TUL-08`, `TUL-09`, `TUL-10`, `TUL-11`, `TUL-12`, `TUL-13`, `TUL-15`, `TUL-16`, `TUL-17`, `TUL-20`, `TUL-25`, `UAC-05`, `UAC-07`, `UAC-10`, `UAC-11`, `UAC-24`, `UAC-25`, `WLD-01`, `WLD-07`, `WLD-15`
- **TUL-04** (7): `EQP-01`, `EQP-06`, `SUR-17`, `TUL-01`, `TUL-17`, `TUL-20`, `TUL-25`
- **TUL-05** (16): `CHR-01`, `CHR-02`, `CHR-03`, `CHR-08`, `CHR-10`, `CHR-13`, `CHR-18`, `CHR-22`, `ENM-01`, `ENV-07`, `STO-05`, `STO-07`, `STO-10`, `TEC-10`, `TEC-17`, `UAC-11`
- **TUL-26** (28): `CHR-01`, `CHR-02`, `CHR-03`, `CHR-08`, `CHR-10`, `CHR-12`, `CHR-13`, `CHR-18`, `ENM-01`, `ENV-01`, `ENV-02`, `ENV-03`, `ENV-06`, `ENV-07`, `ENV-30`, `ENV-31`, `MIS-01`, `MIS-02`, `STO-05`, `STO-08`, `STO-17`, `TEC-10`, `TEC-17`, `TUL-02`, `UAC-05`, `UAC-07`, `UAC-24`, `UAC-25`
- **STO-05** (11): `CHR-01`, `CHR-02`, `CHR-03`, `CHR-08`, `CHR-10`, `CHR-13`, `CHR-18`, `ENM-01`, `ENV-07`, `TEC-10`, `TEC-17`
- **STO-06** (5): `CHR-01`, `CHR-02`, `CHR-03`, `CHR-08`, `CHR-21`
- **STO-07** (15): `CHR-01`, `CHR-02`, `CHR-03`, `CHR-08`, `CHR-10`, `CHR-13`, `CHR-18`, `CHR-22`, `ENM-01`, `ENV-07`, `STO-05`, `STO-10`, `TEC-10`, `TEC-17`, `UAC-11`
- **STO-15** (35): `ACC-03`, `CHR-01`, `CHR-02`, `CHR-03`, `CHR-08`, `CHR-10`, `CHR-12`, `CHR-13`, `CHR-18`, `CHR-22`, `ENM-01`, `ENV-01`, `ENV-02`, `ENV-03`, `ENV-06`, `ENV-07`, `ENV-31`, `MIS-01`, `MIS-02`, `STO-05`, `STO-07`, `STO-08`, `STO-10`, `STO-17`, `SUR-22`, `TEC-10`, `TEC-17`, `TUL-02`, `UAC-04`, `UAC-05`, `UAC-07`, `UAC-11`, `UAC-21`, `UAC-24`, `UAC-25`
- **CHR-08** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-09** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-10** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-11** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-12** (17): `CHR-01`, `CHR-02`, `CHR-03`, `ENV-01`, `ENV-02`, `ENV-03`, `ENV-06`, `ENV-31`, `MIS-01`, `MIS-02`, `STO-08`, `STO-17`, `TUL-02`, `UAC-05`, `UAC-07`, `UAC-24`, `UAC-25`
- **CHR-13** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-14** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-15** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-16** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-17** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-18** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-19** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-20** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-21** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **CHR-22** (15): `CHR-01`, `CHR-02`, `CHR-03`, `CHR-08`, `CHR-10`, `CHR-13`, `CHR-18`, `ENM-01`, `ENV-07`, `STO-05`, `STO-07`, `STO-10`, `TEC-10`, `TEC-17`, `UAC-11`
- **WLD-01** (2): `WLD-07`, `WLD-15`
- **WLD-02** (14): `ENV-01`, `ENV-02`, `ENV-03`, `ENV-17`, `ENV-25`, `ENV-26`, `WLD-01`, `WLD-03`, `WLD-04`, `WLD-05`, `WLD-07`, `WLD-08`, `WLD-09`, `WLD-15`
- **WLD-03** (8): `ENV-01`, `ENV-02`, `ENV-03`, `ENV-17`, `ENV-25`, `ENV-26`, `WLD-07`, `WLD-15`
- **WLD-04** (2): `WLD-07`, `WLD-15`
- **WLD-05** (2): `WLD-07`, `WLD-15`
- **WLD-06** (18): `ENV-01`, `ENV-02`, `ENV-03`, `ENV-17`, `ENV-25`, `ENV-26`, `SUR-11`, `SUR-13`, `SUR-19`, `WLD-01`, `WLD-03`, `WLD-04`, `WLD-05`, `WLD-07`, `WLD-08`, `WLD-09`, `WLD-10`, `WLD-15`
- **SUR-30** (2): `SUR-01`, `SUR-05`
- **ENM-12** (3): `CHR-01`, `CHR-02`, `CHR-03`
- **MIS-32** (1): `TEC-01`
- **UAC-11** (15): `CHR-01`, `CHR-02`, `CHR-03`, `CHR-08`, `CHR-10`, `CHR-13`, `CHR-18`, `CHR-22`, `ENM-01`, `ENV-07`, `STO-05`, `STO-07`, `STO-10`, `TEC-10`, `TEC-17`
- **TEC-01** (1): `MIS-32`
- **TEC-02** (2): `MIS-32`, `TEC-01`
- **TEC-03** (3): `ENV-01`, `ENV-02`, `ENV-03`
- **TEC-04** (1): `MIS-33`
- **TEC-06** (2): `MIS-32`, `TEC-01`

## Appendix B — C1 internal edges (57)

These are the exact internal dependency edges of the 36-node SCC. They are
listed as `dependent -> dependency`.

```text
ENV-04 -> TUL-11
ENV-04 -> STO-11
MIS-06 -> ENV-04
MIS-07 -> MIS-06
MIS-07 -> TUL-03
MIS-08 -> MIS-07
MIS-09 -> MIS-08
MIS-09 -> TUL-07
MIS-10 -> MIS-09
MIS-10 -> STO-09
MIS-11 -> MIS-10
MIS-12 -> MIS-11
MIS-13 -> MIS-12
MIS-13 -> TUL-07
MIS-14 -> MIS-13
MIS-15 -> MIS-14
MIS-16 -> MIS-15
MIS-17 -> MIS-16
MIS-18 -> MIS-17
MIS-19 -> MIS-18
MIS-20 -> MIS-19
MIS-20 -> TUL-11
MIS-21 -> MIS-20
MIS-22 -> MIS-21
MIS-23 -> MIS-22
MIS-24 -> MIS-23
MIS-25 -> MIS-24
MIS-25 -> TUL-08
MIS-26 -> MIS-25
MIS-27 -> MIS-26
MIS-28 -> MIS-27
MIS-28 -> TUL-11
MIS-28 -> STO-09
MIS-29 -> MIS-28
MIS-29 -> TUL-09
MIS-30 -> MIS-28
MIS-30 -> TUL-08
MIS-31 -> MIS-30
MIS-31 -> STO-04
MIS-31 -> TUL-10
MIS-31 -> TUL-11
STO-04 -> MIS-31
STO-04 -> TUL-11
STO-09 -> STO-04
STO-09 -> TUL-10
STO-11 -> ENV-04
STO-11 -> TUL-09
STO-11 -> TUL-11
TUL-03 -> MIS-07
TUL-07 -> MIS-09
TUL-07 -> MIS-13
TUL-07 -> MIS-18
TUL-08 -> MIS-25
TUL-08 -> MIS-30
TUL-09 -> MIS-29
TUL-10 -> MIS-31
TUL-11 -> MIS-28
```

## Appendix C — Source and boundary statement

No purchase, cart, checkout, payment, subscription or licence acceptance was
performed. No Phase 7A, 7B, 7C, 8, 9 or 10 implementation was started. No Unity
scene, script, prefab, material, texture or Blender file was modified. No Story
Bible, Production Bible, asset register, requirement dataset or future-phase
register was modified. The report is decision support only; it is not an
implementation order.

**End of report.**
