# D22 — Cinematic and Ending Coverage Report (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Authority:** Production Bible v1.4 §K.1, §K.11.1–§K.11.6; Story Bible v1.5 §K.7  
**Evidence:** `-verifyD22` 96/96, `-verifyCinematic` 34/34, `-verifyIntroContinue` 52/52; 16 ending captures; `D22_ENDINGS_C11_C14_REVIEW_960x540.mov`  
**Determination:** **C11–C14 ARE IMPLEMENTED AS REAL IN-ENGINE, FIVE-BEAT PRESENTATIONS WITH CANONICAL DURATIONS, TITLE CARDS AND AUTOMATIC CREDITS. THEIR CHARACTER-PERFORMANCE BEATS REMAIN PLACEHOLDER/SUBTITLE-LIMITED. C03–C10, C16–C18 AND C01-A REMAIN ABSENT.**

---

## 1. Canonical structure

§K.11 fixes a shared five-beat ending structure:

| Beat | Content | Canon length (C11/C12) | Canon length (C13/C14) |
|---|---|---:|---:|
| 1 | Tuning room, immediately after the decision | 0:20 | 0:20 |
| 2 | The acknowledgement / receipt | 0:30 | 0:40 |
| 3 | The island from above | 0:30 | 0:30 |
| 4 | One character's outcome | 0:30 | 0:40 |
| 5 | Title card | 0:10 | 0:10 |
| **Total** | | **2:00** | **2:20** |

The final frame is the canonical title card. Credits follow every ending. No fifth
ending and no alternate fate are introduced.

---

## 2. Implemented ending clips

| ID | Ending | Duration | Beats staged | Evidence | Status |
|---|---|---:|---|---|---|
| C11 | CLEAR SKY | 2:00 | Relay-hut interior → receipt → unchanged island → Tideline-side outcome → title | `D22_ENDING_C11_ROOM/ISLAND/OUTCOME/SCREEN.png`; 22 checks | **PARTIAL** |
| C12 | BLACK BOX | 2:00 | Console interior → slower receipt → island with the Throat → custody outcome → title | `D22_ENDING_C12_*`; 22 checks | **PARTIAL** |
| C13 | OPEN CHANNEL | 2:20 | Counterweight/Throat closing → handover receipt → sealed island → archive outcome → title | `D22_ENDING_C13_*`; 22 checks | **PARTIAL** |
| C14 | STANDING WATCH | 2:20 | Oversight block → inspector acknowledgement → island with live masts → signature outcome → title | `D22_ENDING_C14_*`; 22 checks | **PARTIAL** |

Each clip carries exactly five `D21Shot` entries. C13 and C14 extend beats 2 and 4 by
ten seconds each, preserving the five-beat structure and the canonical 2:20 total. The
built-player verifier reads the duration, the last-shot start/length and the title text
from the live clip.

### 2.1 Beat content

| Ending | Beat 1 | Beat 2 | Beat 3 | Beat 4 | Beat 5 |
|---|---|---|---|---|---|
| Clear Sky | "The tuning room, after. Rowan is alone on the floor." | "The PSN returns a receipt code." | "The island, unchanged." | "In Tideline, a resident looks at the sky." | `CLEAR SKY` |
| Black Box | "Rowan at the console. The evidence is sealed." | "The PSN acknowledgement, slower." | "The island, with the Throat visible." | "Ostrander in custody, or absent." | `BLACK BOX` |
| Open Channel | "The Counterweight is engaged. The Throat is closing." | "The PSN receives the handover." | "The island, sealed." | "Noor transmits the archive." | `OPEN CHANNEL` |
| Standing Watch | "The oversight block is written." | "The PSN acknowledgement carries an inspector's code." | "The island. The masts are live." | "Ostrander signs. Or Vask." | `STANDING WATCH` |

Every beat renders a real camera move on the canonical island or the relay-hut
location. None is a black screen with text. Beat 4 is subtitle-led because the required
character models and performances do not exist.

---

## 3. Runtime, trigger and flow

| Element | Implementation |
|---|---|
| Clip data | `D22EndingLibrary.cs` (C11–C14, `D21CinematicClip`, five shots each) |
| Runtime | Existing `D21CinematicPlayer` with `HoldOnFinish`, `Finished` callback and one restore path |
| Service | `D22EndingService.cs`, persistent `SYSTEM_D22_Endings` host |
| Natural trigger | `burst.completed == "true"` in campaign world state, then `EndingResolver.Resolve(...)` |
| Precedence | Open Channel → Standing Watch → Black Box → Clear Sky; incomplete burst returns Retry |
| End screen | Canonical ending name, clip ID, outcome line, studio mark |
| Credits | Automatic 22-second roll after every ending; return control after the roll |
| Dev preview | F9 cycles C11→C14 in development builds |
| Review playback | `-reviewEndings` loads the island and plays all four in real time, then quits |
| Input during ending | Player control locked; HUD hidden; save blocked through `CinematicGate` |

The F9 and `-reviewEndings` paths are QA tools. They do not invent an ending from an
incomplete burst: `Play(EndingId)` presents a chosen canonical clip, while
`ResolveAndPlay` still requires `burst.completed`.

---

## 4. Verification

| Suite | Result |
|---|---|
| `-verifyD22` (ending/graphics/state) | **96 / 96 passed, 0 failed** |
| `-verifyCinematic` (C01/C02/C15 runtime) | **34 / 34 passed, 0 failed** |
| `-verifyIntroContinue` (New Game / Continue) | **52 / 52 passed, 0 failed** |
| `-smokeTest` | **132 / 132 passed, 0 failed** |
| EditMode | **116 / 116 passed, 0 failed** |
| PlayMode | **66 / 66 passed, 0 failed** |

Ending-specific built-player checks include: clip exists, five-beat count, canonical
duration, title-card final frame, service present, clip starts, player input locked,
end screen reached, credits rolling, ending recorded in campaign state, end screen
dismissed.

### 4.1 Review video

`/Users/ridma/Games/LAST_SIGNAL_BUILDS/Videos/D22_ENDINGS_C11_C14_REVIEW_960x540.mov`
records the four endings in real time from the Intel build at 960×540. A 9.5-minute
capture includes the splash, the four full endings, each end screen and the opening of
each credit roll. It is a review artifact, not a marketing trailer. The raw 3072×1920
capture was transcoded with macOS `avconvert`; no frames were replaced or staged.

---

## 5. Character-performance limits

| Ending | Required beat | D22 presentation | Classification |
|---|---|---|---|
| C11 | Rowan alone on the floor; a resident looks up | Relay-hut and Tideline-side cameras + subtitles | **PARTIAL / subtitle-limited** |
| C12 | Rowan at the console; Ostrander in custody or absent | Console-door camera + subtitle; no Ostrander | **PARTIAL / placeholder** |
| C13 | Noor transmits the archive | Relay/Throat camera + subtitle; no Noor | **PARTIAL / placeholder** |
| C14 | Ostrander signs, or Vask | Relay-hut camera + subtitle; no Ostrander/Vask | **PARTIAL / placeholder** |

No proxy is presented as a final character. The ending register and the canonical
character register record the same limitation.

---

## 6. Cinematic coverage beyond the endings

| ID | Status | Note |
|---|---|---|
| C01 | **PARTIAL** | 2:10 ten-shot environment cut with two approved M1 subtitle lines; C01-A cockpit performance absent |
| C02 | **PARTIAL** | 0:45 four-shot island flyover; built-verified |
| C03–C10 | **NOT_IMPLEMENTED** | No content or hooks |
| C11–C14 | **PARTIAL** | Present five-beat endings; character performance limited |
| C15 | **PARTIAL** | 0:30 two-shot Act I transition; built-verified through the shared runtime |
| C16–C18 | **NOT_IMPLEMENTED** | No content or hooks |

`SYS_CONTINUE` (8.5 s) remains a system transition, not a story cinematic.

---

## 7. Determination

**CINEMATIC COVERAGE PARTIALLY IMPLEMENTED.** The four canonical endings now exist as
real in-engine sequences with canonical names, durations, ordering, title cards and
credits, and they were verified in the built player and exported as a review video. The
character outcomes are still carried by subtitles over canonical locations because the
cast, rigs, performances and voices do not exist. C01-A, C03–C10 and C16–C18 remain
absent.
