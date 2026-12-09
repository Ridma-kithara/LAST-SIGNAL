# Story-to-Cinematic-and-Animation Traceability Matrix — v1.3

**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Record date:** 7 December 2026  
**Milestone:** D22 (requirement dataset v2.2)  
**Authoritative sources:** `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` (SHA-256 `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5`); `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md` (SHA-256 `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0`); `Documentation/03_Production/Cinematic/PHASE4_FOLLOWUP_STORYBOARD.md` v1.0.  
**Status vocabulary:** `VERIFIED` (built, integrated and verified in the built player), `PARTIAL` (real content exists but a required part is missing), `NOT_IMPLEMENTED`, `BLOCKED` (cannot proceed without an external asset, performance, approval or infrastructure).

## 1. Canon and source control

No character, line of dialogue, chronology, mission outcome or ending meaning is invented in this matrix. The four endings keep their canonical order and meaning: **Open Channel → Standing Watch → Black Box → Clear Sky** as the precedence order in Production Bible v1.4 §B.18.3, while the presentation IDs remain C11 Clear Sky, C12 Black Box, C13 Open Channel, C14 Standing Watch as listed in §K.1. Where the source documents are silent on shot size, lens or camera path, the missing value is recorded as a proposal, not as canon (Phase 4 Follow-up Storyboard v1.0).

## 2. Cinematic inventory and implementation status

| ID | Title | Duration | Trigger | Source | Characters | Location | Purpose | Unity integration point | Campaign placement | Built-game evidence | Status | Gap / blocker |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| C01 | The Fall | 2:10 | New Game | PB v1.4 §K.1, §K.2.1–K.2.4; SB v1.5 §D M1; Phase 4 Follow-up Storyboard v1.0 | Rowan Hale; Maren (subtitles only; performance blocked) | Vessa Island; Wreck Coast; Cormorant Tower | Opening. Establish the crash premise, the tower light and the failed beacon before M1 control. | `D20OpeningCinematic.cs` (10 shots, 130 s, unscaled time, subtitle/title overlay, first-view skip lock, HUD gate, save block, restore path); `IntroSequence` four-card briefing; `MainMenuController` New Game; `GameSession.PendingOpeningCinematic`; `Phase6UI.SetCinematicMode`; `CinematicGate`. | New Game, after the four-card briefing and before M1 hands over control. | Built `-verifyCinematic` 34/34; built `-verifyIntroContinue` 52/52; `D21_C01_MAREN.png`, `D21_C01_ROWAN.png`, `D21_C01_TOWER.png`. | **PARTIAL** | C01-A (45 s first-person cockpit, flooding water, Maren) is not shot. The cut carries only the two approved §H.1 M1 lines as subtitles over environment beats. No cockpit set, water volume, character performance, approved voice, score or final AAA art. |
| C02 | The Island | 0:45 | M1 end | PB v1.4 §K.1; SB v1.5 §D M1; §F | Rowan | Vessa Island | First full look at the island after M1. | `D21CinematicLibrary.C02` (4 shots) + `D21CinematicPlayer`; `D21CinematicDirector` M1→C02; `CinematicGate`; shared restore path. | M1 completion, once per save. | Built `-verifyCinematic` 34/34, failures=0, exit=0; `D21_C02_ISLAND.png`, `_GREENROOF`, `_VESSA`, `_CORMORANT` (1920×1080 built-player captures). | **PARTIAL** | Functionally complete and built-verified four-shot flyover; no final art, score, focus pulls/DOF. Mount Vessa framing and haze remain D21-V08/V09. |
| C03 | Tideline | 0:50 | M5 entry | PB v1.4 §K.1; SB v1.5 §D M5 | Rowan; Miri; Nuwan; Isha; Bram | Tideline Camp | Mark the arrival at the village and its social threshold. | None. | M5 entry. | None. | **NOT_IMPLEMENTED** | Village art, NPC performance and crowd animation are not built; M5 has only proxy NPCs. |
| C04 | The Pulse | 0:40 | M10 mid | PB v1.4 §K.1, §K.4.1–K.4.3; SB v1.5 §D M10 | Rowan | Meridian Annex / interior | Show the Hard Pulse once from inside so later pulses are recognised. | None. | M10 mid-mission. | None. | **NOT_IMPLEMENTED** | M10 is data-only; no pulse VFX, electronic-bus silence design or first-person Rowan performance. |
| C05 | The Choir | 0:55 | M16 entry | PB v1.4 §K.1, §K.5.1–K.5.3; SB v1.5 §D M16 | Rowan; the Cantor; Hollow Choir | The Hollows | Introduce the Choir as people with a ritual, not monsters. | None. | M16 entry. | None. | **NOT_IMPLEMENTED** | M16 and the Hollows set are not built; no Choir models, Cantor mask, diegetic song or approved voices. |
| C06 | The Reunion | 1:40 | M26 entry | PB v1.4 §K.1; SB v1.5 §D M26 | Rowan; Noor | Lumen Station | The physical reunion and the argument that precedes it. | None. | M26 entry. | None. | **NOT_IMPLEMENTED** | Noor has no model, rig, facial set or approved voice; Lumen is not built. Cannot be faked with a proxy or stock performance. |
| C07 | The Ledger | 1:20 | M28 mid | PB v1.4 §K.1; SB v1.5 §D M28 | Rowan; Noor; Ostrander | Lumen Station | The evidence, the custody rule and the Ledger Core. | None. | M28 mid-mission. | None. | **NOT_IMPLEMENTED** | M28, Ledger Core prop, Noor and Ostrander performances and the custody staging are not built. |
| C08 | The Window | 0:35 | D12 open | PB v1.4 §K.1; SB v1.5 §D D12 | Rowan | Lumen / Tower interface | Open D12 and the launch window. | None. | D12 opening. | None. | **NOT_IMPLEMENTED** | D12 is data-only; no cinematic, interface staging or playback hook. |
| C09 | The Long Night | 0:50 | M29 start | PB v1.4 §K.1; SB v1.5 §D M29 | Rowan; Warden Corps | Cinder Ridge / Cormorant approach | Mark the final night and the Warden pressure. | None. | M29 start. | None. | **NOT_IMPLEMENTED** | M29 is data-only; no storm-night staging, Warden performance or cinematic. |
| C10 | The Burst | 1:10 | M30 Part C | PB v1.4 §K.1; SB v1.5 §D M30 | Rowan | Cormorant Tower | The transmission burst at the tower. | None. | M30 Part C. | None. | **NOT_IMPLEMENTED** | M30 is data-only; tower interior/emitter VFX and the burst presentation are not built. |
| C11 | Clear Sky | 2:00 | Ending | PB v1.4 §K.1, §K.11.2; SB v1.5 §K.7 | Rowan; Tideline resident | Tuning room; island; Tideline | Deliver the Clear Sky ending through the shared five-beat structure. | `D22EndingLibrary.C11` (5 shots, 0:20/0:30/0:30/0:30/0:10) + `D21CinematicPlayer`; `D22EndingService`; `EndingResolver` gate; end screen + automatic credits. | Ending, after the Clear Sky gate. | Built `-verifyD22` 22 ending checks passed; `D22_ENDING_C11_ROOM/ISLAND/OUTCOME/SCREEN.png`; review video. | **PARTIAL** | Real five-beat presentation on canonical locations. Beat 4 is subtitle-only: no Rowan floor performance and no Tideline resident model. Interior is primitive. |
| C12 | Black Box | 2:00 | Ending | PB v1.4 §K.1, §K.11.3; SB v1.5 §K.7 | Rowan; Ostrander (or absent) | Tuning room; island; custody | Deliver the Black Box ending through the shared five-beat structure. | `D22EndingLibrary.C12` (5 shots, 2:00) + `D21CinematicPlayer`; `D22EndingService`; end screen + automatic credits. | Ending, after the Black Box gate. | Built `-verifyD22` 22 ending checks passed; `D22_ENDING_C12_*`; review video. | **PARTIAL** | Real five-beat presentation. No Ostrander asset; custody outcome is subtitle-only. |
| C13 | Open Channel | 2:20 | Ending | PB v1.4 §K.1, §K.11.4; SB v1.5 §K.7 | Rowan; Noor; PSN | Tuning room; the Throat; island | Deliver the Open Channel ending; preserve the Handover meaning exactly. | `D22EndingLibrary.C13` (5 shots, 0:20/0:40/0:30/0:40/0:10) + `D21CinematicPlayer`; `D22EndingService`; end screen + automatic credits. | Ending, after the Open Channel gate. | Built `-verifyD22` 22 ending checks passed; `D22_ENDING_C13_*`; review video. | **PARTIAL** | Real five-beat presentation at the canon 2:20. No Noor asset, no Counterweight/Throat VFX; archive outcome is subtitle-only. |
| C14 | Standing Watch | 2:20 | Ending | PB v1.4 §K.1, §K.11.5; SB v1.5 §K.7 | Rowan; Ostrander or Vask; PSN inspector | Tuning room; island; oversight | Deliver the Standing Watch ending; preserve the oversight meaning exactly. | `D22EndingLibrary.C14` (5 shots, 0:20/0:40/0:30/0:40/0:10) + `D21CinematicPlayer`; `D22EndingService`; end screen + automatic credits. | Ending, after the Standing Watch gate. | Built `-verifyD22` 22 ending checks passed; `D22_ENDING_C14_*`; review video. | **PARTIAL** | Real five-beat presentation at the canon 2:20. No Ostrander/Vask asset; signature outcome is subtitle-only. |
| C15 | Act I transition | 0:30 | M6 end | PB v1.4 §K.1, §K.3.1–K.3.2 | Rowan | Ridge above Tideline | Wordless time passage; dawn over the ridge, smoke from Tideline. | `D21CinematicLibrary.C15` (2 shots) + `D21CinematicPlayer`; `D21CinematicDirector` M6→C15. | M6 completion, once per save. | Shared runtime verified through C02; C15 not separately captured (D21-V13). | **PARTIAL** | Functionally complete two-shot transition; no smoke simulation, dawn time-of-day shift, character, score or final art. |
| C16 | Act II transition | 0:30 | M12 end | PB v1.4 §K.1, §K.3.1–K.3.2 | Rowan | Silverfall Dam | Wordless time passage; rain on the dam, spillway running. | None. | M12 completion / Act II end. | None. | **NOT_IMPLEMENTED** | Act II is not implemented; no dam, spillway or transition asset. |
| C17 | Act III transition | 0:30 | M18 end | PB v1.4 §K.1, §K.3.1–K.3.2 | Rowan | The Hollows | Wordless time passage; the Hollows breathing, lantern light. | None. | M18 completion / Act III end. | None. | **NOT_IMPLEMENTED** | Act III is not implemented; no Hollows interior, lantern staging or transition asset. |
| C18 | Act IV transition | 0:30 | M28 end | PB v1.4 §K.1, §K.3.1–K.3.2 | Rowan | Cormorant Tower | Wordless time passage; the Tower at dusk, lights coming on. | None. | M28 completion / Act IV end. | None. | **NOT_IMPLEMENTED** | Act IV is not implemented; no tower interior/dusk lighting or transition asset. |

## 3. What C01 actually contains

C01 is a real in-engine, 2:10, ten-shot cut built on the shipped Act I set and the canonical island. It runs on unscaled time, hides the gameplay HUD and narrative overlays through `CinematicGate`, freezes survival damage, disables player input, blocks saving, marks C01 as seen, and returns control through the same restore path. The first viewing is not skippable; later viewings can be skipped with Esc or Space. It is **not** a claim that C01 is final: the 45-second cockpit sequence, Maren, Rowan's performance, the water volume, the approved voice and the score are absent.

Shots 1–2 carry only the two approved Story Bible §H.1 M1 lines as subtitles. No additional dialogue or action is invented.

| Shot | Time | Content | Canon source |
|---|---|---|---|
| 1 | 0:00–0:08 | Island and coast approach; MAREN line as subtitle | SB §H.1 M1 approved line |
| 2 | 0:08–0:16 | Wreck Coast approach; ROWAN line as subtitle | SB §H.1 M1 approved line |
| 3 | 0:16–0:34 | Wreck Coast and the crash premise | SB §D M1 ('came down in a squall off the south-west coast') |
| 4 | 0:34–0:50 | The wreck and the injury premise | SB §D M1 (flooding cockpit, broken ribs, lacerated forearm) |
| 5 | 0:50–1:06 | The dune shelter | SB §D M1; §F.1.3 |
| 6 | 1:06–1:24 | Camp bridge and inland trail | Project Act I set; neutral staging, no new lore |
| 7 | 1:24–1:42 | High ground toward Mount Vessa | SB §C.1; §D M1 |
| 8 | 1:42–1:56 | Cormorant Tower approach | SB §C/F.10; PB §K.2.2 |
| 9 | 1:56–2:04 | Single tower blink, then dark | SB §D M1 ('a single blink, held for three seconds, then dark') |
| 10 | 2:04–2:10 | Beacon fails; title | SB §D M1 radio fragment; premise line |

## 3.1 New Game and Continue (D21)

The system transition `SYS_CONTINUE` is not a story cinematic. It is a three-shot,
8.5 s island-overview-to-saved-location transition that reuses `D21CinematicPlayer`
with `recordAsSeen:false`, then re-seats the exact saved pose.

| Requirement | Status | Evidence |
|---|---|---|
| Four canon-safe New Game context cards before C01 | VERIFIED | built `-verifyIntroContinue` 52/52 |
| C01 plays once after New Game and never on Continue/Load | VERIFIED | built verifiers |
| First C01 view is not skippable; later views are | VERIFIED | built `-verifyIntroContinue` |
| No control, HUD or save during C01/Continue transition | VERIFIED | built verifiers |
| M1 active at hand-off | VERIFIED | built `-verifyIntroContinue` |
| Continue overview → saved region → hand-off | VERIFIED | `D21ContinueTransition`; captures |
| Exact pose, yaw, inventory, mission and time restored | VERIFIED | built `-verifyIntroContinue` |
| Corrupt primary recovers; unreadable slot rejected | VERIFIED | built `-verifyIntroContinue` |
| C01-A cockpit and Maren performance | BLOCKED | no cockpit, water, model or voice |

---

## 4. Animation coverage matrix

| ID | Category | Source | Integration | Status | Evidence | Gap |
|---|---|---|---|---|---|---|
| AN-C01 | Cinematic camera | PB v1.4 §K.12; §K.2 | `D20OpeningCinematic.cs` 10-shot scripted dolly with eased interpolation and per-shot FOV; `D21CinematicPlayer` for C02/C15 and Continue. | **PARTIAL** | Built `-verifyCinematic` 34/34 and `-verifyIntroContinue` 52/52; D21 captures. | Scripted transform interpolation, not Timeline/Cinemachine; no focus pulls, handheld noise, motion blur or final colour grade. |
| AN-C02 | Rowan skeletal locomotion | PB v1.4 §C; §K.12; Story Bible v1.5 | `CHR_Rowan_Phase5.controller` (Idle, Walk, Run, CrouchIdle, CrouchWalk, Jump, Interact, Reach, LookAround) driven by `CharacterRigController`. | **PARTIAL** | Controller and rig exist in project; gameplay capture shows the player rig in the built build. | Stylised proxy-quality motion, no motion capture, no blend-space polish. A 40-blendshape facial rig exists but carries no authored performance. Not the realistic AAA target (CHR-07). |
| AN-C03 | Rowan actions and tool use | PB v1.4 §C; §G | `CharacterRigController.PlayAction` for Interact/Reach/LookAround; hand anchors. | **PARTIAL** | Code and controller states exist. | No per-tool (multitool, flare, radio, splice) authored clips; actions are shared one-shots. |
| AN-C04 | Facial animation and lip-sync | PB v1.4 §C; §K.12 | `FacialRigController` drives 40 blendshapes (15 visemes, 25 expressions) on Rowan; `AudioLipSync` maps clip amplitude/spectrum to visemes; PlayMode viseme/blink tests pass. | **PARTIAL** | `Tests/PlayMode/Phase5IslandPlayModeTests.cs`; `Tests/EditMode/Phase5AssetTests.cs`; `AudioLipSync.cs`. | Rig, blendshapes and amplitude lip-sync exist, but there are no recorded dialogue clips to drive them, no authored facial performance and no facial set on any other character. |
| AN-C05 | NPC dialogue performance | PB v1.4 §E; §K | `DialogueRunner` presents text only; D19 NPCs are static primitive proxies. | **NOT_IMPLEMENTED** | None. | No NPC rigs, gestures, idles or facial performance; M5 dialogue is text-only. |
| AN-C06 | Maren performance | SB v1.5 §D M1; PB §K.2 | None. | **BLOCKED** | None. | No Maren model, rig, approved casting or voice. C01-A cannot be shot without inventing a performance. |
| AN-C07 | Noor performance | SB v1.5 §D M22–M30; PB §K | None. | **BLOCKED** | None. | No Noor model, rig, facial set, approved casting or voice. |
| AN-C08 | Warden characters and combat | PB v1.4 §C; §E | `WardenPatrolAgent` moves a primitive proxy; no Animator. | **NOT_IMPLEMENTED** | D19 patrol/search is functional, not animated. | No Warden model, rig, locomotion, aim, cover or incapacitation animations. |
| AN-C09 | Wildlife animation | PB v1.4 §C; Story Bible §F | Eight controllers (`ANI_AxisDeer`, `ANI_GreyHornbill`, `ANI_MonitorLizard`, `ANI_BirdwingButterfly`, `ANI_ToqueMacaque`, `ANI_WildBoar`, `ANI_LandCrab`, `ANI_Junglefowl`) and `WildlifeAgent`. | **PARTIAL** | Controllers and FBX models exist in project. | Proxy-quality models; no final AAA wildlife animation; WLD-01/03/04/05 remain unimplemented for the canon species set. |
| AN-C10 | Environment animation | PB v1.4 §K.3; §F | Procedural ocean, weather and time-of-day; wind/vegetation shaders where present. | **PARTIAL** | C01 captures show ocean, sky and time-of-day; built gameplay capture. | No authored storm performance, volumetric weather, water interaction or final vegetation wind at the realistic target. |
| AN-C11 | Act transitions and endings | PB v1.4 §K.3; §K.11 | C15 two-shot transition on the shared player (D21); D22 adds four five-beat ending sequences C11–C14 with end screens and credits. C16–C18 absent. | **PARTIAL** | C02 and C15 built-verified; 16 C11–C14 ending captures; `-verifyD22` 96/96; `-reviewEndings` video. | No C16–C18; ending character beats are subtitle/placeholder limited; no time-of-day change or smoke simulation. |
| AN-C12 | Traversal (swim, climb, fall) | PB v1.4 §C | None beyond jump/fall controller states. | **NOT_IMPLEMENTED** | None. | No swim, climb, ladder or fall-recovery animation set. |

## 5. Status summary

| Status | Cinematics | Animation categories |
|---|---:|---:|
| VERIFIED | 0 | 0 |
| PARTIAL | 7 | 7 |
| NOT_IMPLEMENTED | 11 | 3 |
| BLOCKED | 0 (within C01-A: blocked) | 2 |

C01, C02, C15 and C11–C14 are counted as PARTIAL because real built cinematics exist; their missing performance, voice, final art and staging are recorded in the rows. C02 and C15 are functionally complete and built-verified; C11–C14 are complete five-beat presentations but subtitle/placeholder limited; C01 remains partial because C01-A is not shot. `SYS_CONTINUE` is verified as a system transition, not counted as a story cinematic. C03–C10 and C16–C18 remain NOT_IMPLEMENTED. No animation category reaches the realistic AAA target.

## 6. Determination

D20 delivered **one partial cinematic** (C01 environment cut); D21 added **two functionally complete, built-verified environmental cinematics** (C02 and C15); D22 adds **all four canonical ending presentations** (C11–C14) with canonical durations, title cards and automatic credits, verified in the built player and exported as a review video. The matrix still records **no final animation set**. C01-A, C03–C10, C16–C18, character/animal performance, facial/lip-sync, Timeline/Cinemachine integration and final audio remain open.
