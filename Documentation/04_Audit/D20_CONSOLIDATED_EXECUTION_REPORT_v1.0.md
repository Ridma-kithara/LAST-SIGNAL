# D20 — Consolidated Execution Report (v1.0)

**Record date:** 6 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP (6000.6.7f1, URP 17.6.0)  
**Build host:** macOS x86_64, Intel i9-9980HK / 64 GB / Radeon Pro 5500M 8 GB  
**Authorising instruction:** Owner instruction to finish the canonical island world and begin the mandated cinematic/animation production  
**Determination:** **D20 IMPLEMENTED AND VERIFIED; CAMPAIGN AND AAA CINEMATIC/ANIMATION TARGETS REMAIN INCOMPLETE**

---

## A. Executive summary

D20 completed the canonical island layout that D19 had only described, and produced the first real in-engine opening cinematic:

1. **Canonical world:** the 260 × 260 m Act I slice is preserved and blended into a 214 km² island with a 70.3 km² playable envelope and 143.7 km² scenic/HLOD terrain. Mount Vessa remains 780 m.
2. **Ten canon regions:** ellipses are normalised so their declared areas sum to exactly 70.3 km². The canonical `Tideline Camp` village sits at (−5000, 3200); the D19 slice `Tideline Camp` at z ≈ −58 is retained as a shore outpost.
3. **Terrain and visuals:** 260 m chunk streaming with LODs, a procedural ocean, a scenic HLOD shell, a stepped causeway and 15 landmark structures. Cormorant Tower was corrected from 64 m to the canon **96 m**.
4. **Canonical survey map:** `WorldMapService.EnableCanonicalMap()` projects the ten regions, 15 landmarks and Act I mission markers onto the canonical domain at 512² resolution.
5. **Opening cinematic C01:** `D20OpeningCinematic.cs` plays a **2:10, nine-shot in-engine environment cut** on New Game. It uses only approved Story Bible M1 facts; it hides the HUD and all narrative overlays, locks input, freezes survival damage, marks C01 seen and returns control through one restore path. First viewing is not skippable; later viewings skip with Esc/Space.
6. **Cinematic gate:** a new `CinematicGate` suppresses dialogue, narrative hints, radio, frame console, archive and HUD input while a cinematic owns the screen. Every exit path clears it.
7. **Verification:** compile clean; EditMode **116/116**; PlayMode **59/59**; macOS development build **Succeeded** (0 errors, 1 audited warning, 773,392,967 bytes); built startup **failures=0**; built smoke **failures=0** (132 checks); built cinematic verification **21/21 PASS, failures=0, exit=0**; nine 1920×1080 built-player captures.

**What D20 does not deliver:** C01-A (the 45-second first-person cockpit crash), Rowan/Maren/Noor performances, approved voice, score, C02–C18, the four ending presentations, Timeline/Cinemachine, final character/animal animation, realistic AAA art, 4K, Windows/RTX or human playthrough evidence. These are recorded as open or blocked, not as completed.

---

## B. Source authority

| Source | Version / status | SHA-256 |
|---|---|---|
| `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | v1.5, current | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |
| `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md` | v1.4, authoritative; supersedes v1.3 only for §A.6.2 | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` |
| `Documentation/03_Production/Cinematic/PHASE4_FOLLOWUP_STORYBOARD.md` | v1.0, 1 Dec 2026; teaser only, final C01 not produced | — |
| `Documentation/Final/` PDFs | Predate the authoritative Markdown; left untouched | — |

No canon constant, ending name, ending meaning, mission outcome or character was changed. The four endings remain **Open Channel → Standing Watch → Black Box → Clear Sky** in the §B.18.3 precedence order, with the §K.1 presentation IDs C11 Clear Sky, C12 Black Box, C13 Open Channel and C14 Standing Watch.

---

## C. What was implemented

### C.1 Runtime scripts

| File | Purpose |
|---|---|
| `Scripts/Gameplay/D20WorldLayout.cs` | Canon constants, designed coastline, ten regions, 15 landmarks, blended height field, canonical height, region lookup and slope. |
| `Scripts/Gameplay/D20TerrainStreamer.cs` | 260 m chunk streaming, LOD selection, preserved Act I slice, procedural vegetation and colliders. |
| `Scripts/Gameplay/D20WorldVisuals.cs` | Ocean, scenic HLOD shell, causeway, 15 landmark structures, 96 m Cormorant Tower and beacon. |
| `Scripts/Gameplay/D20WorldBootstrap.cs` | Scene-gated install of the canonical world and canonical map on `Island_Phase6`. |
| `Scripts/Gameplay/WorldMapService.cs` | Canonical/slice survey domains, 512² map, regions, markers, fog and projection. |
| `Scripts/UI/D20OpeningCinematic.cs` | Nine-shot 2:10 C01 environment cut, subtitle/title overlay, letterbox, skip, HUD gate and restore path. |
| `Scripts/UI/CinematicGate.cs` | Global presentation gate for narrative, radio, archive, frame console and HUD input. |
| `Scripts/UI/D20CinematicVerification.cs` | Built-player `-verifyCinematic` checks and 1920×1080 captures. |

### C.2 Modified runtime code

- `Scripts/UI/Phase6UI.cs` — `SetCinematicMode(bool)` and `CinematicMode`; hides HUD and prompt canvas without rebuilding UI; input is gated.
- `Scripts/UI/DialogueRunner.cs` — honours the cinematic gate and hides the caption panel.
- `Scripts/UI/NarrativeRuntime.cs` — honours the gate; hides mission banner and control hint.
- `Scripts/UI/RadioSystem.cs`, `FrameConsole.cs`, `CampaignArchive.cs` — close and ignore input while gated.
- `Scripts/UI/MainMenuController.cs` — New Game sets `GameSession.PendingOpeningCinematic`; Continue/Load clears it; SkipIntros skips both briefing and opening.
- `Scripts/Gameplay/SaveGameService.cs` — `GameSession.PendingOpeningCinematic` is a one-shot request, never persisted.
- `Scripts/Gameplay/D20WorldVisuals.cs` — Cormorant Tower 96 m correction.
- `Scripts/Gameplay/WorldMapService.cs` — map colours brightened for readable 1920×1080 output.

### C.3 Tests added

- `Tests/PlayMode/D20WorldPlayModeTests.cs` — six world tests plus `D20_CormorantTowerMatchesCanonHeight`.
- `Tests/PlayMode/D20OpeningCinematicTests.cs` — New Game installs and completes the cinematic; Continue/Load does not replay it.

---

## D. Opening cinematic C01

### D.1 What plays

| Property | Value |
|---|---|
| ID | C01 |
| Duration | **2:10 (130 s)** |
| Trigger | New Game, after the five-card briefing |
| Shots | 9 |
| Skippable | No on first view; Esc/Space after first view |
| Playback | In-engine, unscaled time, scripted camera dolly, per-shot FOV |
| Overlay | Letterbox, title, subtitle, skip hint |
| HUD | Hidden through `Phase6UI.SetCinematicMode` + `CinematicGate` |
| Player state | Input locked, survival damage frozen, safety net disabled |
| Completion | Marks C01 seen in `CampaignStateService`, clears the request, restores camera/FOV/control/HUD |
| Evidence | `D20_CINEMATIC_RESULTS.xml` 2/2; `D20_BUILT_CINEMATIC_VERIFY.log` 21/21; nine built-player PNGs |

### D.2 Shot map

| Shot | Time | Image | Caption |
|---|---|---|---|
| 1 | 0:00–0:16 | Island and coast | VESSA ISLAND — a storm-battered tropical island crossed by abandoned research infrastructure |
| 2 | 0:16–0:34 | Wreck Coast approach | Northway Survey 7 came down in a squall off the south-west coast |
| 3 | 0:34–0:50 | The wreck | Rowan wakes in a flooding cockpit with broken ribs and a lacerated forearm |
| 4 | 0:50–1:06 | Dune shelter | A hut above the tide line, and the first rest point on the coast |
| 5 | 1:06–1:24 | Camp bridge and trail | The camp bridge leads inland, toward the relay ridge |
| 6 | 1:24–1:42 | High ground | From the ridge, the island opens north toward Mount Vessa |
| 7 | 1:42–1:56 | Cormorant Tower approach | The old relay tower stands above the cloud |
| 8 | 1:56–2:04 | Single tower blink | A single light blinks once, then goes dark |
| 9 | 2:04–2:10 | Beacon/sea and title | The beacon cannot acquire a channel; static carries a fragment of a voice she thinks she knows |

### D.3 What is deliberately absent

- The 45-second first-person cockpit crash (C01-A). No cockpit interior, flooding water volume or damaged canopy is built.
- Maren's performance and dialogue. No model, rig, approved casting or voice exists.
- Rowan's performed injury/exit sequence. No performance capture or final character animation exists.
- The radio fragment as audio. No approved Noor voice exists.
- Score, final mix, colour grade and final AAA art.

The cut therefore opens on the island and the wreck and restates approved M1 facts. It does not pretend to show a performance it does not have.

---

## E. Verification evidence

| Check | Result | Evidence file |
|---|---|---|
| Last compile | 0 errors | `D20_COMPILE22.log` |
| EditMode | **116/116 passed**, 0 failed | `D20_EDITMODE_FULL_RESULTS.xml` |
| PlayMode | **59/59 passed**, 0 failed, 756.6 s | `D20_PLAYMODE_FULL_RESULTS.xml` |
| Cinematic PlayMode | 2/2 passed | `D20_CINEMATIC_RESULTS.xml` |
| macOS development build | **Succeeded**, 0 errors, 1 audited warning, 773,392,967 bytes | `D20_BUILD_REPORT.json`, `D20_BUILD.log` |
| Built startup | failures=0, exit=0 | `D20_BUILT_STARTUP.log` |
| Built smoke | failures=0, exit=0, 132 PASS | `D20_BUILT_SMOKE.log` |
| Built cinematic verify | 21 PASS, failures=0, exit=0 | `D20_BUILT_CINEMATIC_VERIFY.log` |
| Built gameplay capture | 1920×1080 | `D20_BUILT_GAMEPLAY.png` |
| Built canonical map | 1920×1080 | `D20_BUILT_MAP_CANONICAL.png` |
| Built C01 captures | 9 images, 1920×1080 | `D20_OPENING_CINEMATIC.png`, `_WRECK_COAST`, `_WRECK`, `_TRAIL`, `_HIGH_GROUND`, `_TOWER_APPROACH`, `_TOWER_LIGHT`, `_BEACON`, `_AFTERMATH` |

The smoke run reports 1920×1080 at 31.7 average FPS on the Radeon Pro 5500M during the smoke workload. This is a development-build observation, not a performance claim for the full game.

---

## F. Truth table

| Category | Status | Meaning |
|---|---|---|
| Canonical layout, regions, landmarks, map | **IMPLEMENTED AND VERIFIED** | Layout/projection/streaming proven by tests and built logs. |
| Act I slice preservation | **VERIFIED** | 260 m slice retained; D20 blends around it. |
| Cormorant Tower height | **VERIFIED** | 96.2 m above ground asserted by PlayMode test and visible in C01 capture. |
| C01 opening | **PARTIAL** | Real 2:10 environment cut, built and verified; cockpit/performance/voice/score absent. |
| C02–C18 | **NOT IMPLEMENTED** | No asset, trigger or playback hook. |
| Four ending presentations | **NOT IMPLEMENTED** | Ending gates are data-only; no C11–C14 sequences. |
| Character animation | **PARTIAL / QUALITY-GAP** | Existing Rowan rig and nine clips; stylised proxy quality, no facial/lip-sync. |
| Wildlife animation | **PARTIAL / QUALITY-GAP** | Eight authored controllers and models; proxy quality, no final AAA set. |
| NPC / Warden / Noor / Maren animation | **NOT IMPLEMENTED / BLOCKED** | No rigs or performances; Maren and Noor blocked on casting/assets. |
| Timeline / Cinemachine | **NOT IMPLEMENTED** | C01 is a scripted camera; no Timeline/PlayDirector/virtual camera. |
| Voice, score, final mix | **NOT IMPLEMENTED** | No approved voice performances or composer delivery. |
| Realistic AAA visual target | **NOT MET** | Procedural low-poly world and primitive props; open visual upgrade. |
| 4K / Windows / RTX | **NOT VERIFIED** | Host is macOS Intel/Radeon Pro 5500M only. |
| Human playthrough / blind review | **NOT PERFORMED** | No human evidence; automated tests only. |

---

## G. Open defects and blockers

| ID | Item | Status | Effect |
|---|---|---|---|
| D20-B01 | C01-A cockpit, water, canopy | BLOCKED | The approved 45-second crash cannot be shot. |
| D20-B02 | Maren and Noor models/rigs/voices | BLOCKED | C01-A, C06, C07 and C11–C14 cannot be performed. |
| D20-B03 | Approved voice casting and performances | BLOCKED | No dialogue audio; subtitles only. |
| D20-B04 | Score and final mix | NOT IMPLEMENTED | C01 and endings have no score. |
| D20-B05 | C02–C18 and act transitions | NOT IMPLEMENTED | Seventeen cinematics absent. |
| D20-B06 | Timeline/Cinemachine pipeline | NOT IMPLEMENTED | Camera work is a hand-authored script. |
| D20-B07 | Realistic AAA art | OPEN | World, props, characters and animals are provisional. |
| D20-B08 | 4K and Windows/RTX verification | BLOCKED BY HOST | No evidence on target hardware. |
| D20-B09 | Acts II–V (M7–M30, D12) | NOT IMPLEMENTED | Only M1–M6 slice-scale missions exist. |
| D20-B10 | Human playthrough / blind review | NOT PERFORMED | Automated evidence only. |

---

## H. Files changed in D20

**New runtime:** `D20WorldLayout.cs`, `D20TerrainStreamer.cs`, `D20WorldVisuals.cs`, `D20WorldBootstrap.cs`, `D20OpeningCinematic.cs`, `CinematicGate.cs`, `D20CinematicVerification.cs`.  
**New tests:** `D20WorldPlayModeTests.cs`, `D20OpeningCinematicTests.cs`.  
**New tooling:** `Editor/D20Build.cs`.  
**Modified:** `WorldMapService.cs`, `SaveGameService.cs`, `MainMenuController.cs`, `Phase6UI.cs`, `DialogueRunner.cs`, `NarrativeRuntime.cs`, `RadioSystem.cs`, `FrameConsole.cs`, `CampaignArchive.cs`.  
**Evidence:** `Documentation/04_Audit/Evidence/P01/D20_*` (logs, XML, JSON, PNG).  
**Documentation:** this report, the defect register, the canonical-world report, the story-to-cinematic/animation matrix, the animation coverage audit, the asset/licence supplement and dataset v1.9.

---

## I. Determination

D20 is a **real, verified world-and-opening milestone**, not a completed game and not a final cinematic package. The canonical island now exists at the authored scale and survives a built-player run. The opening is a genuine in-engine cinematic with correct duration, skippable-after-first-view behaviour, subtitles, HUD suppression and a safe restore path.

It is **not** final C01 and it is **not** the full cinematic/animation deliverable. The missing cockpit sequence, performances, voices, score, C02–C18, ending presentations, Timeline pipeline and realistic art are recorded as open or blocked so that no reader can mistake this record for completion.
