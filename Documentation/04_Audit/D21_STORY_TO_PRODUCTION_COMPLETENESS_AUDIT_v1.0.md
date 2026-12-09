# D21 — Story-to-Production Completeness Audit (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Authority:** `Documentation/Final/` Story Bible and Production Bible; `Documentation/02_Story_Bible/_parts/`; `Documentation/03_Production_Bible/_parts/`; `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` v2.0  
**Companion registers:** `D21_CANONICAL_CHARACTER_REGISTER_v1.0.md`, `D21_WILDLIFE_AND_ANIMAL_REGISTER_v1.0.md`, `D21_STORY_TO_OBJECT_REGISTER_v1.0.md`  
**Determination:** **PARTIALLY COMPLETE — the Act I slice, its opening, its save/Continue path and two act cinematics are real and verified; the campaign, the cast, the canonical wildlife set, the campaign-spine objects and C03–C18 are not built**

---

## 1. Evidence standard

This audit counts only what exists in the built player and is backed by a file,
a test result or a captured frame. It does not count:

- authored data as gameplay;
- a primitive proxy as a finished character or prop;
- a procedural sound as a voice performance;
- a cinematic record as a cinematic;
- a mapped region as a playable region;
- an editor screenshot as built-player evidence.

Where a required item is missing, the row says so. Nothing is invented to fill a canon
gap, and no paid, NonCommercial or unapproved external asset is counted.

---

## 2. Campaign coverage

| Measure | Canon | Implemented | Status | Evidence |
|---|---:|---:|---|---|
| Main missions | 30 | 6 (M1–M6) | `PARTIALLY_IMPLEMENTED` | `Assets/_Project/Data/Missions/MIS_M1..M6.asset`; PlayMode mission tests |
| Chronology gate D12 | 1 | 0 | `NOT_IMPLEMENTED` | No D12 asset or scene |
| Total missions | 31 | 6 | 19.4% | Mission table below |
| Acts | 5 (I–V) | 1 (Act I) | 20% | M7–M30 absent |
| Endings | 4 | 0 presented | `NOT_IMPLEMENTED` | `EndingResolver` logic only; C11–C14 absent |
| Dialogue graphs | 30 missions + barks | 4 data assets + 3 runtime Act I graphs | `PARTIALLY_IMPLEMENTED` | `DLG_M1`, `DLG_M2`, `DLG_M5`, `DLG_M6`; `CampaignDialogueLibrary` |
| Radio transmissions | Canon event set | 12 transcript/decoder hooks | `PARTIALLY_IMPLEMENTED` | `RadioSystem`; no voice cast |

### 2.1 Mission status

| Mission | Act | Status | What exists | What is missing |
|---|---|---|---|---|
| M1 Dead Air | I | `PARTIALLY_IMPLEMENTED` | Wreck set, pickups, tool targets, M1 objectives, C01 opening, C02 at hand-off | Cockpit escape, Maren performance, injury presentation, dune-hut choice |
| M2 The Watch That Washed Ashore | I | `PARTIALLY_IMPLEMENTED` | Tidewatch, flight log, beacon, first-aid kit, cargo-pod and recorder interactions, objectives | Maren's body, sealed letter, recorder audio, dawn staging |
| M3 A Place To Breathe | I | `PARTIALLY_IMPLEMENTED` | D19 runtime shelter/set-piece logic | Final shelter set, injury treatment staging |
| M4 Footprints In The Salt | I | `PARTIALLY_IMPLEMENTED` | Warden patrol/search, coast-road set piece | Final Warden actors, Vask radio warning |
| M5 The People Of Tideline | I | `PARTIALLY_IMPLEMENTED` | Nuwan, Miri, Isha interactions and written dialogue; clinic delivery | Character models, voices, village art, C03 |
| M6 The First Relay | I | `PARTIALLY_IMPLEMENTED` | Relay alignment, splice, decoder, Warden search, C15 | Final relay art, Vask warning, full mission staging |
| M7–M30 + D12 | II–V | `NOT_IMPLEMENTED` | Data records only | Every set, mission, performance and cinematic |

The six Act I missions are playable in the slice but are not final productions. The
project must not describe the campaign as complete.

---

## 3. Character coverage

Source: `D21_CANONICAL_CHARACTER_REGISTER_v1.0.md`.

| Measure | Canon | Real model + rig | Placeholder + written role | Text only / absent |
|---|---:|---:|---:|---:|
| Named cast §D.1–§D.14 | 14 | 1 (Rowan) | 3 (Nuwan, Isha, Miri) | 10 |
| Approved voice performances | 7 minimum for the slice | 0 | — | 7 |
| Final AAA faces / performance animation | 14 | 0 | — | 14 |

The only character with a real skinned mesh, skeleton, animator and facial rig is
Rowan. Nuwan, Isha and Miri are primitive box proxies with written dialogue. Maren
exists only as two approved subtitle lines. No approved voice is integrated. C01-A
and every character-driven cinematic therefore remain blocked.

---

## 4. Wildlife coverage

Source: `D21_WILDLIFE_AND_ANIMAL_REGISTER_v1.0.md`.

| Measure | Canon | Implemented | Status |
|---|---:|---:|---|
| Canonical species (§G.4) | 6 | 2 (wild boar, land crab) | `PARTIALLY_IMPLEMENTED` |
| Canonical species with full animation + cue set | 6 | 0 | `NOT_IMPLEMENTED` |
| Missing canonical species | — | 4 (feral goat, reef eel, rat swarm, gull flock) | `NOT_IMPLEMENTED` |
| Extra regional species installed | — | 6 (deer, butterfly, hornbill, junglefowl, monitor, macaque) | `PARTIALLY_IMPLEMENTED` |
| AAA fidelity | 6 | 0 | `BLOCKED` |

The shared `WildlifeAgent` simulation is real and the boar/land-crab profiles are
functional. They are project-authored proxies, not scans, and the four missing
canonical species must not be replaced with unrelated animals.

---

## 5. Object coverage

Source: `D21_STORY_TO_OBJECT_REGISTER_v1.0.md`.

| Category | Canonical objects | Functional in build | Data/text only | Absent / blocked |
|---|---:|---:|---:|---:|
| M1 opening | 12 | 9 | 0 | 3 |
| M2 | 8 | 6 | 0 | 2 |
| Campaign spine | 15 | 0 | 0 | 15 |
| **Total key objects** | **35** | **15** | **0** | **20** |

The opening item loop is functional: the player can recover and use the multitool,
Tidewatch, beacon, flight log, first-aid kit, safety card, flare and medical items.
Fifteen of 35 registered key objects exist in the build; none is a finished hero prop.
They are primitive tokens, not hero props. The four Relay Chain components, the
Operator Key, the Ledger and all evidence documents are absent.

---

## 6. Cinematic coverage

Source: `D21_CINEMATIC_COVERAGE_REPORT_v1.0.md`.

| Status | Count | IDs |
|---|---:|---|
| Implemented in the built player | 2 | C02, C15 |
| Partial | 1 | C01 (environment cut + approved prelude lines; no C01-A cockpit) |
| Not implemented | 15 | C03–C14, C16–C18 |
| Blocked by missing performance/assets | 7 | C06, C07, C11–C14, C01-A |
| Recorded as a system transition (not a story cinematic) | 1 | `SYS_CONTINUE` |

C02 and C15 run on the project-authored `D21CinematicPlayer`, not Timeline or
Cinemachine. They are real in-engine clips with letterbox, titles/subtitles, input
lock, HUD gate, skip and one restore path. They are not final AAA cinematics.

---

## 7. Region coverage

| Measure | Canon | Mapped | Playable with content | Status |
|---|---:|---:|---:|---|
| Regions | 10 (70.3 km²) | 10 | 1 full slice + 1 shore outpost | `PARTIALLY_IMPLEMENTED` |
| Canonical terrain | 214 km² / Vessa 780 m | Streamed outside the 160 m slice | Slice only | `PARTIALLY_IMPLEMENTED` |
| Landmarks | 15 | 15 placed | Wreck, dune shelter, shore outpost, relay slice | `PARTIALLY_IMPLEMENTED` |
| Region interiors / settlements | 10 | 0 final sets | 1 camp proxy | `NOT_IMPLEMENTED` |

The canonical coordinate system, coastline area and Vessa summit exist in data and in
the streamed terrain. Playable, dressed content exists only in the preserved 260 × 260 m
southern slice and its shore outpost. A mapped region is not a finished region.

---

## 8. New Game and Continue (D21 addition)

| Requirement | Status | Evidence |
|---|---|---|
| New Game shows a short canon context sequence before the island | `VERIFIED_COMPLETE` for the implemented cards | 4 cards restating §D.1/§H.1 M1 facts; built `-verifyIntroContinue` 52/52 checks |
| C01 plays after New Game and never on Continue/Load | `VERIFIED_COMPLETE` in the built player | `D20OpeningCinematic`; `PendingOpeningCinematic` set only by New Game; verifier asserts C01 absent on Continue |
| First C01 viewing is not skippable; later viewings are | `VERIFIED_COMPLETE` in the built player | `CanSkip` false on first view; `PlayerPrefs` first-view flag; verifier PASS |
| No player control and no save during the opening | `VERIFIED_COMPLETE` in the built player | `CinematicGate` + `CinematicBlockingSave`; verifier asserts locked control, hidden HUD, no save until hand-off |
| M1 is the active mission at hand-off | `VERIFIED_COMPLETE` in the built player | verifier asserts `ActiveMissionId == "M1"` |
| Continue shows a short island-overview-to-saved-location transition | `VERIFIED_COMPLETE` in the built player | `D21ContinueTransition`, 3 shots / 8.5 s, region named from canonical coordinates |
| Continue restores the exact saved position and facing | `VERIFIED_COMPLETE` in the built player | verifier compares `< 0.05 m` and `< 1°` after the transition; body re-seated at hand-off |
| Continue restores inventory, mission and play time | `VERIFIED_COMPLETE` in the built player | verifier compares bandage count, active mission and session time |
| Continue never replays C01 | `VERIFIED_COMPLETE` in the built player | verifier asserts no `D20OpeningCinematic` during Continue |
| Corrupt primary record recovers from the previous-good backup | `VERIFIED_COMPLETE` in the built player | verifier corrupts slot, expects backup recovery at the same pose |
| Unreadable record is distinguishable from an empty slot and never loads as a new game | `VERIFIED_COMPLETE` in the built player | `SaveGameService.IsCorrupt`, `"UNREADABLE RECORD"`, `LoadSlot` rejection, island not loaded |
| Final C01-A cockpit and Maren performance | `BLOCKED` | No cockpit set, water volume, Maren model or voice |

The built verification is `Documentation/04_Audit/Evidence/P01/D21_BUILT_INTRO_CONTINUE_VERIFY.log`,
52 PASS / 0 FAIL / exit 0, against `Builds/D21/macOS/LAST SIGNAL.app`.
Captures: `D21_NEWGAME_CONTEXT.png`, `D21_C01_MAREN.png`, `D21_C01_ROWAN.png`,
`D21_NEWGAME_PLAY.png`, `D21_CONTINUE_OVERVIEW.png`, `D21_CONTINUE_ARRIVAL.png`,
`D21_CONTINUE_RESTORED.png`, `D21_SAVE_REJECTED.png`.

---

## 9. Verification status

| Check | Result | Evidence |
|---|---|---|
| Unity compile | 0 errors, 61 CS0618 obsolete-API warnings (all in editor/test files; 0 in D21-authored files) | `Evidence/P01/D21_COMPILE17.log` |
| macOS development build | Succeeded, 0 errors, 1 warning (Intel macOS deprecation) | `Evidence/P01/D21_BUILD_REPORT.json` |
| EditMode suite | 116 passed / 0 failed / 0 skipped / 0 inconclusive | `Evidence/P01/D21_EDITMODE_FINAL_RESULTS.xml` |
| PlayMode suite | 66 passed / 0 failed / 0 skipped / 0 inconclusive | `Evidence/P01/D21_PLAYMODE_RESULTS.xml` |
| Built cinematic verifier | 34 PASS / 0 FAIL / exit 0 | `Evidence/P01/D21_BUILT_CINEMATIC_VERIFY.log` |
| Built intro/Continue verifier | 52 PASS / 0 FAIL / exit 0 | `Evidence/P01/D21_BUILT_INTRO_CONTINUE_VERIFY.log` |
| Built startup verifier | 10 PASS / 0 FAIL / exit 0 | `Evidence/P01/D21_BUILT_STARTUP.log` |
| Built gameplay smoke | 132 PASS / 0 FAIL / exit 0 | `Evidence/P01/D21_BUILT_SMOKE.log` |

### 9.1 Final suite tallies

The final EditMode tally is **116/116**
(`Evidence/P01/D21_EDITMODE_FINAL_RESULTS.xml`). The final PlayMode tally is
**66/66**, 0 failed, 0 skipped, 0 inconclusive, 30.3 min
(`Evidence/P01/D21_PLAYMODE_RESULTS.xml`). This audit reports the XML totals only and
never counts a partial or interrupted run as a pass.

---

## 10. Blockers and required production

| Blocker | Effect | Required work |
|---|---|---|
| No realistic human cast (13 named characters) | C01-A, C03–C14, C16–C18 blocked | Licensed/commissioned meshes, rigs, faces, animation, voice |
| No approved voice cast | All dialogue is text | Cast the seven slice performers and record |
| No cockpit, water volume or Maren performance | C01-A blocked | Build/source the cockpit and shoot the 45-second opening |
| Missing canonical wildlife (goat, eel, rat, gull) | Wildlife register incomplete | Source/commission under approved licence |
| No campaign-spine objects | M9–M30 cannot be played | Model components, Ledger, evidence, tools |
| Acts II–V absent | 25 missions and most cinematics absent | Multi-phase production |
| No Timeline/Cinemachine | Camera work is scripted | Package and authoring decision |
| No score or final mix | Every cinematic is musicless | Commission composer |
| No Windows/4K/RTX evidence | Platform parity unproven | Target hardware and a GPU verification job |
| GOV-09 Military Radio not acquired | One official asset slot open | Approved acquisition or waiver |
| No human blind playthrough | Automated evidence only | Human playtest |

---

## 11. Verdict

**PARTIALLY COMPLETE.**

What is true:

- the Act I slice runs in the built player;
- New Game carries a canon-safe context sequence into a real, first-view-locked C01
  environment cut and hands control to M1;
- Continue shows a real island-to-record transition and restores the exact saved pose,
  inventory and mission;
- corrupt and unreadable records are handled without silently starting a new game;
- C02 and C15 are real data-driven in-engine cinematics;
- the cast, wildlife, object, cinematic and region gaps are registered with evidence.

What is not true and must not be claimed:

- the campaign is not complete (6 of 31 missions; Act I only);
- the cast is not complete (1 of 14 named characters has a real model);
- the canonical wildlife set is not complete (2 of 6 species);
- the campaign-spine objects and evidence set are absent;
- C03–C14 and C16–C18 do not exist;
- the visual target is not realistic AAA;
- no platform, hardware, voice, score or human-playtest claim is supported.

**PASS is not available for the full D21 scope. The milestone passes only as a
truthfully documented partial production, with the built-player evidence above.**
