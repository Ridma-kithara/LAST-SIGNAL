# LAST SIGNAL — PHASE 7A B4/B5 PREREQUISITE ASSESSMENT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B4B5-ASSESS-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **B4 AND B5 REMAIN CLOSED — PREREQUISITES AND SEAM APPROVALS ABSENT** |
| Authority | D12, 4 December 2026 |
| Scope | B4 (`UAC-11`, `CHR-22`, `STO-07`, `TUL-05`) and B5 (`TUL-02`) assessment only |
| Classification | Internal competition record |

## 1. Purpose and method

D12 authorizes an assessment of whether B4 and B5 may proceed. It does **not**
authorize implementation of B4, B5, 7B, 7C, 8A, 8B, 8C, 9 or 10.

The assessment checked:

- the authoritative 329-row dataset v1.2 statuses and evidence fields;
- the runtime scripts, data assets and save model;
- scene and prefab references;
- the prior blocker records `BLK-03` and `BLK-04`;
- the implementation handover's seam definitions;
- whether any written owner/producer seam approval exists.

No dependency was inferred from a summary. No prerequisite was treated as
satisfied because a partial foundation exists. No implementation was performed.

The raw search record is
`Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B4_B5_PREREQUISITE_GREP.txt`.

## 2. B4 gate summary

| Row | Requirement | Dataset status | Prerequisite verdict |
|---|---|---|---|
| `UAC-11` | Dialogue interface with choices, speaker names and subtitles | `NOT_IMPLEMENTED` | **Closed** — no dialogue UI, runner, speaker name, subtitle renderer or history |
| `CHR-22` | NPC dialogue, voice and barks | `NOT_IMPLEMENTED` | **Closed** — no NPC dialogue runner, voice clips, lip sync or subtitle consumer |
| `STO-07` | Branching dialogue, choices and consequences | `NOT_IMPLEMENTED` | **Closed** — no dialogue runner, choice UI or consequence routing; 7C `STO-10` is not implemented |
| `TUL-05` | Tuning fork for resonance puzzles | `NOT_IMPLEMENTED` | **Closed** — no tuning-fork item, resonance target, audio cue or frame interaction |

## 3. B4 evidence

### 3.1 What exists — data and state only

The project does contain a dialogue **data schema** and some **state storage**:

| Element | Location | What it provides |
|---|---|---|
| `DialogueGraph` | `Scripts/Data/DialogueGraph.cs` | ScriptableObject schema with nodes and choices |
| `DialogueNodeDefinition` | `Scripts/Data/DialogueGraph.cs` | Node id, speaker, text, choices, next node |
| `DialogueChoiceDefinition` | `Scripts/Data/DialogueGraph.cs` | Choice id, text, target node, flags/trust metadata |
| Dialogue assets | `Assets/_Project/Data/Dialogue/` | Four authored graphs, including `DLG_M2_TIDEWATCH` |
| `CampaignStateService` | `Scripts/Gameplay/CampaignStateService.cs` | Stores `DialogueChoiceState`, seen nodes, faction trust and relationships; exposes `RecordChoice`, `HasChosen`, `ChoiceValue`, `MarkDialogueNodeSeen` |
| `DialogueChoiceRecordedEvent` | `Scripts/Core/GameEvents.cs` | Typed event payload for a recorded choice |
| `TrustChangedEvent` | `Scripts/Core/GameEvents.cs` | Typed event payload for a trust change |
| `MissionService` | `Scripts/Gameplay/MissionService.cs` | Applies authored `trustDelta` rewards to campaign trust |

This is a foundation, not a delivered dialogue layer. There is no consumer that
loads a graph, presents a node, offers choices, displays a speaker, renders a
subtitle or routes a consequence into the world.

### 3.2 `UAC-11` — dialogue interface

| Check | Result |
|---|---|
| Dialogue panel or canvas | **Absent** |
| Choice list / choice buttons | **Absent** |
| Speaker-name field | **Absent** |
| Subtitle renderer | **Absent** |
| Dialogue history | **Absent** |
| Dialogue runner that reads `DialogueGraph` | **Absent** |
| `Subtitles` setting | Present in `SettingsService` and `Phase6SaveState`, but read only by the settings toggles; no subtitle consumer |
| Tests for a dialogue UI | **Absent** |

`UAC-11` remains `NOT_IMPLEMENTED`. A subtitle toggle is not a subtitle
interface, and a data schema is not a dialogue UI.

### 3.3 `CHR-22` — NPC dialogue, voice and barks

| Check | Result |
|---|---|
| NPC dialogue runner | **Absent** |
| Voice clips for NPC lines | **Absent** |
| Lip sync or viseme driver | **Absent** |
| Barks / one-shot combat or exploration lines | **Absent** |
| Subtitle consumer | **Absent** |
| Named NPC models and scenes | **Absent** — only Rowan has a playable model |
| 8C voice/subtitle foundation (`CHR-27`) | `NOT_IMPLEMENTED` — no footstep system, gear foley or player voice; the audio bank contains ambience and wildlife SFX only |

`CHR-22` remains `NOT_IMPLEMENTED`. The dataset's `STO-06` note is also relevant:
13 named characters and the four supporting cast are absent, and the relationship
matrix is documentation-only.

### 3.4 `STO-07` — branching dialogue, choices and consequences

`STO-07` depends on `UAC-11` and 7C `STO-10`.

| Check | Result |
|---|---|
| Dialogue runner | **Absent** |
| Choice UI | **Absent** |
| Consequence flags routed from choices | **Absent** as a gameplay path; the state container exists but no dialogue choice writes to it |
| Branch-route tests | **Absent** |
| 7C `STO-10` faction trust/reputation model | `NOT_IMPLEMENTED` |

The code has trust storage, a trust event and mission trust rewards. It does
**not** have the 0–100 threshold model, faction reputation consequences, a
reputation UI or a dialogue-driven consequence path that `STO-10` requires. The
dataset's `STO-10` wording ("No trust value ... exists") is stale against the
partial storage/reward code, but the accurate blocker is stronger and unchanged:
there is no threshold or consequence model. This assessment records the
discrepancy; it does not edit the dataset.

`STO-07` remains `NOT_IMPLEMENTED`.

### 3.5 `TUL-05` — tuning fork

| Check | Result |
|---|---|
| `tuning_fork` item in the content catalogue | **Absent** |
| Resonance target or puzzle object | **Absent** |
| Resonance audio cue | **Absent** |
| Frame/window interaction | **Absent** |
| Tuning-fork tests | **Absent** |

The only search hits are incidental: a `[Header("Tuning")]` in
`PlayerSurvival.cs` (camera/survival tuning, not an item) and the word
"resonance" in the intro text. Neither is a tuning-fork implementation.

`TUL-05` remains `NOT_IMPLEMENTED`. Its declared dependency `UAC-11` is also
absent, so it cannot be pulled forward alone.

## 4. B5 gate summary

| Row | Requirement | Dataset status | Prerequisite verdict |
|---|---|---|---|
| `TUL-02` | Tidewatch as a map/scan/decode device | `PARTIALLY_IMPLEMENTED` | **Closed** — quest item and map tab only; no device model, scan, decode, battery or pouch |
| `UAC-05` (7C) | Tidewatch interface with map, scan, decode and tabs | `PARTIALLY_IMPLEMENTED` | **Closed** — map surface only |
| 7B map/region foundation | `ENV-31`, `UAC-07` | `PARTIALLY_IMPLEMENTED` | **Closed** — compressed 7-region slice, not the canon 10-region 70.3 km² island |

## 5. B5 evidence

### 5.1 `TUL-02` — Tidewatch

| Check | Result |
|---|---|
| `tidewatch` item | Present as a non-droppable `Quest` item |
| M2 objective and pickup | Present — `recover_tidewatch`; `MissionService.NotifyItem("tidewatch")` |
| Map tab | Present — labelled `TIDEWATCH SURVEY` |
| Physical device model | **Absent** |
| Scan interaction | **Absent** |
| Decode interaction | **Absent** |
| Battery state or drain | **Absent** |
| Pouch / holster interaction | **Absent** |
| Device interaction test | **Absent** |

`TUL-02` remains `PARTIALLY_IMPLEMENTED`. A quest item that unlocks the map tab
is not a physical map/scan/decode device.

### 5.2 `UAC-05` — Tidewatch interface

| Check | Result |
|---|---|
| Map tab with pan, filters, waypoints and objective tracking | Present |
| Scan tab or scan surface | **Absent** |
| Decode tab or decode surface | **Absent** |
| Signal / battery / device frame | **Absent** |
| Device UI tests | **Absent** |

`UAC-05` remains `PARTIALLY_IMPLEMENTED`; only the map surface exists.

### 5.3 7B map and region foundation

| Check | Result |
|---|---|
| Region catalogue | 7 compressed regions |
| Canon region count | 10 |
| Markers | 37 |
| Fog | 128² |
| Survey texture | 320² |
| Geography | 260 m height-field slice |
| Canon playable envelope | 70.3 km² |
| `ENV-31` | `PARTIALLY_IMPLEMENTED` — internally consistent compressed slice, not the canon island |
| `UAC-07` | `PARTIALLY_IMPLEMENTED` — functional map, geographically compressed |

B5's acceptance criterion is that the Tidewatch performs map, scan and decode as
a physical device. Even a device-only implementation would sit on a map that
represents 7 compressed regions rather than the canon 10-region island. The 7B
work is therefore a real prerequisite, not a cosmetic one.

`TUL-02` remains `PARTIALLY_IMPLEMENTED` and B5 remains closed.

## 6. Seam approvals

| Seam | Prior blocker | State | Written approval |
|---|---|---|---|
| B4 dialogue/character seam (`UAC-11`, `CHR-22`, `STO-07`, `TUL-05`) | `BLK-03` in `PHASE_7A_B1_BLOCKERS_AND_RISKS.md` | **CLOSED** | **None found** |
| B5 Tidewatch/map seam (`TUL-02`) | `BLK-04` in `PHASE_7A_B1_BLOCKERS_AND_RISKS.md` | **CLOSED** | **None found** |

The implementation handover describes the dialogue UI, runner and data as one
joint seam and describes `TUL-05` as depending on `UAC-11`. A description of a
seam is not an approval of a seam. O-06 is a conditional B1 approval and does
not approve B4 or B5. No owner/producer record authorizes a joint 7A/7C slice or
waives the 7C/8A/8C/7B prerequisites.

The seam gate is therefore **closed** for both batches.

## 7. Prerequisite matrix

### 7.1 B4

| Prerequisite | Dataset status | Actual state | Satisfied? |
|---|---|---|---|
| 7C `STO-10` faction trust/reputation (0–100 thresholds, consequences) | `NOT_IMPLEMENTED` | Trust storage/event/reward foundation only; no threshold or consequence model | **No** |
| 8A `CHR-02` Humanoid avatar, 180-bone budget, six hit volumes | `PARTIALLY_IMPLEMENTED` | 53-bone Generic rig with a Generic Unity Avatar and hand anchors; no Humanoid avatar, 180-bone budget or six hit volumes | **No** |
| 8C `CHR-27` voice/subtitle/footstep/gear audio | `NOT_IMPLEMENTED` | Ambience and wildlife SFX only | **No** |
| `UAC-11` dialogue UI | `NOT_IMPLEMENTED` | No panel, choices, speaker, subtitles or history | **No** |
| `CHR-22` NPC dialogue/voice/barks | `NOT_IMPLEMENTED` | No runner, clips, lip sync or subtitle consumer | **No** |
| `STO-07` branching/consequences | `NOT_IMPLEMENTED` | No runner, choice UI or consequence routing | **No** |
| `TUL-05` tuning fork | `NOT_IMPLEMENTED` | No item, target, cue or frame interaction | **No** |
| Explicit joint 7A/7C seam approval | — | None found | **No** |

### 7.2 B5

| Prerequisite | Dataset status | Actual state | Satisfied? |
|---|---|---|---|
| 7C `UAC-05` map/scan/decode interface | `PARTIALLY_IMPLEMENTED` | Map surface only | **No** |
| 7B `ENV-31` survey map of the real playable geography | `PARTIALLY_IMPLEMENTED` | 7 compressed regions, 260 m slice, not 10 regions / 70.3 km² | **No** |
| 7B `UAC-07` map UI regions/markers/fog/waypoints | `PARTIALLY_IMPLEMENTED` | Functional but geographically compressed | **No** |
| `TUL-02` physical Tidewatch | `PARTIALLY_IMPLEMENTED` | Quest item and map tab only | **No** |
| Explicit joint 7A/7C seam approval | — | None found | **No** |

## 8. What would be required before B4/B5 could start

This section records prerequisites only. None of it is authorized by D12.

### 8.1 B4

1. A separate owner decision that either implements the 7C `STO-10` trust model
   and the 8A/8C character work, or explicitly approves a bounded joint 7A/7C
   slice.
2. A written B4 seam approval naming the dialogue runner, UI, subtitle, voice
   and consequence boundaries.
3. A dialogue runner and UI that consume the existing `DialogueGraph` assets.
4. Subtitle rendering driven by the `Subtitles` setting, with coverage tests.
5. Choice recording through `CampaignStateService` and branch-route tests.
6. NPC voice clips, lip sync or an explicit voice-scope decision, plus barks.
7. A tuning-fork item, resonance target, audio cue and frame interaction.
8. Save round-trip coverage for choices, seen nodes, trust and consequences.

### 8.2 B5

1. A separate owner decision that either implements 7C `UAC-05` and the 7B
   region/map work, or explicitly approves a bounded joint 7A/7C/7B slice.
2. A written B5 seam approval naming the device, map, scan and decode boundaries.
3. A physical Tidewatch model and interaction surface.
4. Scan and decode behaviours, battery state/drain and pouch interaction.
5. A map that represents the canon 10-region island or an approved compressed
   scope with the limitation recorded in the acceptance evidence.
6. Device interaction and save tests.

No prerequisite may be invented, and no partial foundation may be treated as a
completed dependency.

## 9. Disposition

| Item | State |
|---|---|
| B4 | **CLOSED** — all four rows remain `NOT_IMPLEMENTED`; 7C/8A/8C prerequisites and seam approval absent |
| B5 | **CLOSED** — `TUL-02` remains `PARTIALLY_IMPLEMENTED`; 7C/7B prerequisites and seam approval absent |
| B4/B5 implementation | **Not started** |
| B4/B5 dataset changes | **None** |
| Runtime, scene or prefab changes | **None** |
| Dependency invention | **None** |
| Seam approval | **None found** |
| Phase 7A count | **6/45 authoritative `VERIFIED_COMPLETE`; 39/45 open** |

B4 and B5 remain closed. The next move requires a separate owner decision; this
assessment does not authorize one.
