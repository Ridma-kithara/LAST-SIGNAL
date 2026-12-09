# Story-to-Cinematic-and-Animation Traceability Matrix — v1.1

**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Record date:** 6 December 2026  
**Milestone:** D20 / D21 (updated)  
**Authoritative sources:** `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` (SHA-256 `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5`); `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md` (SHA-256 `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0`); `Documentation/03_Production/Cinematic/PHASE4_FOLLOWUP_STORYBOARD.md` v1.0.  
**Status vocabulary:** `VERIFIED` (built, integrated and verified in the built player), `PARTIAL` (real content exists but a required part is missing), `NOT_IMPLEMENTED`, `BLOCKED` (cannot proceed without an external asset, performance, approval or infrastructure).

## 1. Canon and source control

No character, line of dialogue, chronology, mission outcome or ending meaning is invented in this matrix. The four endings keep their canonical order and meaning: **Open Channel → Standing Watch → Black Box → Clear Sky** as the precedence order in Production Bible v1.4 §B.18.3, while the presentation IDs remain C11 Clear Sky, C12 Black Box, C13 Open Channel, C14 Standing Watch as listed in §K.1. Where the source documents are silent on shot size, lens or camera path, the missing value is recorded as a proposal, not as canon (Phase 4 Follow-up Storyboard v1.0).

## 2. Cinematic inventory and implementation status

| ID | Title | Duration | Trigger | Source | Characters | Location | Purpose | Unity integration point | Campaign placement | Built-game evidence | Status | Gap / blocker |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| C01 | The Fall | 2:10 | New Game | PB v1.4 §K.1, §K.2.1–K.2.4; SB v1.5 §D M1; Phase 4 Follow-up Storyboard v1.0 | Rowan Hale; Maren (blocked performance) | Vessa Island; Wreck Coast; Cormorant Tower | Opening. Establish the island, the crash premise, the tower light and the failed beacon before M1 control. | `D20OpeningCinematic.cs` (9 shots, 130 s, unscaled time, subtitle/title overlay, skip after first view, HUD gate, restore path); `MainMenuController` New Game; `GameSession.PendingOpeningCinematic`; `Phase6UI.SetCinematicMode`; `CinematicGate`. | New Game, after the five-card briefing and before M1 hands over control. | `D20_CINEMATIC_RESULTS.xml` 2/2 passed; `D20_BUILT_CINEMATIC_VERIFY.log` failures=0 exit=0; `D20_OPENING_CINEMATIC.png`, `_WRECK_COAST`, `_WRECK`, `_TRAIL`, `_HIGH_GROUND`, `_TOWER_APPROACH`, `_TOWER_LIGHT`, `_BEACON` (1920×1080 built-player captures). | **PARTIAL** | C01-A (45 s first-person cockpit, flooding water, Maren) is not shot. No Rowan/Maren performance, cockpit set, water volume, approved voice, score or final AAA art. The cut uses approved environment beats and captions only; it must not be presented as final C01. |
| C02 | The Island | 0:45 | M1 end | PB v1.4 §K.1; SB v1.5 §D M1; §F | Rowan | Vessa Island | First full look at the island after M1. | `D21CinematicLibrary.C02` (4 shots) + `D21CinematicPlayer`; `D21CinematicDirector` M1→C02; `CinematicGate`; shared restore path. | M1 completion, once per save. | `D21_BUILT_CINEMATIC_VERIFY.log` failures=0; `D21_C02_ISLAND.png`, `_GREENROOF`, `_VESSA`, `_CORMORANT` (1920×1080 built-player captures). | **PARTIAL** | Environmental flyover only; no character performance, no final art, no focus pulls/DOF. Mount Vessa framing and haze remain D21-V08/V09. |
| C03 | Tideline | 0:50 | M5 entry | PB v1.4 §K.1; SB v1.5 §D M5 | Rowan; Miri; Nuwan; Isha; Bram | Tideline Camp | Mark the arrival at the village and its social threshold. | None. | M5 entry. | None. | **NOT_IMPLEMENTED** | Village art, NPC performance and crowd animation are not built; M5 has only proxy NPCs. |
| C04 | The Pulse | 0:40 | M10 mid | PB v1.4 §K.1, §K.4.1–K.4.3; SB v1.5 §D M10 | Rowan | Meridian Annex / interior | Show the Hard Pulse once from inside so later pulses are recognised. | None. | M10 mid-mission. | None. | **NOT_IMPLEMENTED** | M10 is data-only; no pulse VFX, electronic-bus silence design or first-person Rowan performance. |
| C05 | The Choir | 0:55 | M16 entry | PB v1.4 §K.1, §K.5.1–K.5.3; SB v1.5 §D M16 | Rowan; the Cantor; Hollow Choir | The Hollows | Introduce the Choir as people with a ritual, not monsters. | None. | M16 entry. | None. | **NOT_IMPLEMENTED** | M16 and the Hollows set are not built; no Choir models, Cantor mask, diegetic song or approved voices. |
| C06 | The Reunion | 1:40 | M26 entry | PB v1.4 §K.1; SB v1.5 §D M26 | Rowan; Noor | Lumen Station | The physical reunion and the argument that precedes it. | None. | M26 entry. | None. | **NOT_IMPLEMENTED** | Noor has no model, rig, facial set or approved voice; Lumen is not built. Cannot be faked with a proxy or stock performance. |
| C07 | The Ledger | 1:20 | M28 mid | PB v1.4 §K.1; SB v1.5 §D M28 | Rowan; Noor; Ostrander | Lumen Station | The evidence, the custody rule and the Ledger Core. | None. | M28 mid-mission. | None. | **NOT_IMPLEMENTED** | M28, Ledger Core prop, Noor and Ostrander performances and the custody staging are not built. |
| C08 | The Window | 0:35 | D12 open | PB v1.4 §K.1; SB v1.5 §D D12 | Rowan | Lumen / Tower interface | Open D12 and the launch window. | None. | D12 opening. | None. | **NOT_IMPLEMENTED** | D12 is data-only; no cinematic, interface staging or playback hook. |
| C09 | The Long Night | 0:50 | M29 start | PB v1.4 §K.1; SB v1.5 §D M29 | Rowan; Warden Corps | Cinder Ridge / Cormorant approach | Mark the final night and the Warden pressure. | None. | M29 start. | None. | **NOT_IMPLEMENTED** | M29 is data-only; no storm-night staging, Warden performance or cinematic. |
| C10 | The Burst | 1:10 | M30 Part C | PB v1.4 §K.1; SB v1.5 §D M30 | Rowan | Cormorant Tower | The transmission burst at the tower. | None. | M30 Part C. | None. | **NOT_IMPLEMENTED** | M30 is data-only; tower interior/emitter VFX and the burst presentation are not built. |
| C11 | Clear Sky | 2:00 | Ending | PB v1.4 §K.1, §K.11.2; SB v1.5 §K.7 | Rowan; Tideline resident | Tuning room; island; Tideline | Deliver the Clear Sky ending through the shared five-beat structure. | None. | Ending, after the Clear Sky gate. | None. | **NOT_IMPLEMENTED** | The ending gate exists only as data; no ending sequence, character outcome shot, PSN receipt presentation or end-title flow. |
| C12 | Black Box | 2:00 | Ending | PB v1.4 §K.1, §K.11.3; SB v1.5 §K.7 | Rowan; Ostrander (or absent) | Tuning room; island; custody | Deliver the Black Box ending through the shared five-beat structure. | None. | Ending, after the Black Box gate. | None. | **NOT_IMPLEMENTED** | No ending sequence or Ostrander performance; ending gates remain data-only. |
| C13 | Open Channel | 2:20 | Ending | PB v1.4 §K.1, §K.11.4; SB v1.5 §K.7 | Rowan; Noor; PSN | Tuning room; the Throat; island | Deliver the Open Channel ending; preserve the Handover meaning exactly. | None. | Ending, after the Open Channel gate. | None. | **NOT_IMPLEMENTED** | No Counterweight/Throat VFX, Noor performance, PSN handover staging or ending sequence. |
| C14 | Standing Watch | 2:20 | Ending | PB v1.4 §K.1, §K.11.5; SB v1.5 §K.7 | Rowan; Ostrander or Vask; PSN inspector | Tuning room; island; oversight | Deliver the Standing Watch ending; preserve the oversight meaning exactly. | None. | Ending, after the Standing Watch gate. | None. | **NOT_IMPLEMENTED** | No oversight-block staging, inspector code, character outcome shot or ending sequence. |
| C15 | Act I transition | 0:30 | M6 end | PB v1.4 §K.1, §K.3.1–K.3.2 | Rowan | Ridge above Tideline | Wordless time passage; dawn over the ridge, smoke from Tideline. | `D21CinematicLibrary.C15` (2 shots) + `D21CinematicPlayer`; `D21CinematicDirector` M6→C15. | M6 completion, once per save. | Shared runtime verified through C02; C15 not separately captured. | **PARTIAL** | Two-shot environmental transition; no smoke simulation, dawn time-of-day shift, character or final art. |
| C16 | Act II transition | 0:30 | M12 end | PB v1.4 §K.1, §K.3.1–K.3.2 | Rowan | Silverfall Dam | Wordless time passage; rain on the dam, spillway running. | None. | M12 completion / Act II end. | None. | **NOT_IMPLEMENTED** | Act II is not implemented; no dam, spillway or transition asset. |
| C17 | Act III transition | 0:30 | M18 end | PB v1.4 §K.1, §K.3.1–K.3.2 | Rowan | The Hollows | Wordless time passage; the Hollows breathing, lantern light. | None. | M18 completion / Act III end. | None. | **NOT_IMPLEMENTED** | Act III is not implemented; no Hollows interior, lantern staging or transition asset. |
| C18 | Act IV transition | 0:30 | M28 end | PB v1.4 §K.1, §K.3.1–K.3.2 | Rowan | Cormorant Tower | Wordless time passage; the Tower at dusk, lights coming on. | None. | M28 completion / Act IV end. | None. | **NOT_IMPLEMENTED** | Act IV is not implemented; no tower interior/dusk lighting or transition asset. |

## 3. What C01 actually contains

C01 is a real in-engine, 2:10, nine-shot environment cut built on the shipped Act I set and the canonical island. It runs on unscaled time, hides the gameplay HUD and narrative overlays through `CinematicGate`, freezes survival damage, disables player input, marks C01 as seen, and returns control through the same restore path. The first viewing is not skippable; later viewings can be skipped with Esc or Space. It is **not** a claim that C01 is final: the 45-second cockpit sequence, Maren, Rowan's performance, the water volume, the approved voice and the score are absent.

| Shot | Time | Content | Canon source |
|---|---|---|---|
| 1 | 0:00–0:16 | Island and coast establishing | SB §C, §F.1; PB §K.2.2 shot 1 proposal |
| 2 | 0:16–0:34 | Wreck Coast approach | SB §D M1 ('came down in a squall off the south-west coast') |
| 3 | 0:34–0:50 | The wreck and the injury premise | SB §D M1 (flooding cockpit, broken ribs, lacerated forearm) |
| 4 | 0:50–1:06 | The dune shelter | SB §D M1; §F.1.3 |
| 5 | 1:06–1:24 | Camp bridge and inland trail | Project Act I set; neutral staging, no new lore |
| 6 | 1:24–1:42 | High ground toward Mount Vessa | SB §C.1; §D M1 |
| 7 | 1:42–1:56 | Cormorant Tower approach | SB §C/F.10; PB §K.2.2 |
| 8 | 1:56–2:04 | Single tower blink, then dark | SB §D M1 ('a single blink, held for three seconds, then dark') |
| 9 | 2:04–2:10 | Beacon fails; title | SB §D M1 radio fragment; premise line |

## 4. Animation coverage matrix

| ID | Category | Source | Integration | Status | Evidence | Gap |
|---|---|---|---|---|---|---|
| AN-C01 | Cinematic camera | PB v1.4 §K.12; §K.2 | `D20OpeningCinematic.cs` 9-shot scripted dolly with eased interpolation and per-shot FOV. | **PARTIAL** | Built-player captures D20_OPENING_*.png; verifier failures=0. | Scripted transform interpolation, not Timeline/Cinemachine; no focus pulls, handheld noise, motion blur or final colour grade. |
| AN-C02 | Rowan skeletal locomotion | PB v1.4 §C; §K.12; Story Bible v1.5 | `CHR_Rowan_Phase5.controller` (Idle, Walk, Run, CrouchIdle, CrouchWalk, Jump, Interact, Reach, LookAround) driven by `CharacterRigController`. | **PARTIAL** | Controller and rig exist in project; gameplay capture shows the player rig in the built build. | Stylized proxy-quality motion, no motion capture, no facial rig, no blend-space polish. Not the realistic AAA target (CHR-07). |
| AN-C03 | Rowan actions and tool use | PB v1.4 §C; §G | `CharacterRigController.PlayAction` for Interact/Reach/LookAround; hand anchors. | **PARTIAL** | Code and controller states exist. | No per-tool (multitool, flare, radio, splice) authored clips; actions are shared one-shots. |
| AN-C04 | Facial animation and lip-sync | PB v1.4 §C; §K.12 | None. | **NOT_IMPLEMENTED** | None. | No facial rig, blendshapes, jaw bones or audio-driven lip-sync. |
| AN-C05 | NPC dialogue performance | PB v1.4 §E; §K | `DialogueRunner` presents text only; D19 NPCs are static primitive proxies. | **NOT_IMPLEMENTED** | None. | No NPC rigs, gestures, idles or facial performance; M5 dialogue is text-only. |
| AN-C06 | Maren performance | SB v1.5 §D M1; PB §K.2 | None. | **BLOCKED** | None. | No Maren model, rig, approved casting or voice. C01-A cannot be shot without inventing a performance. |
| AN-C07 | Noor performance | SB v1.5 §D M22–M30; PB §K | None. | **BLOCKED** | None. | No Noor model, rig, facial set, approved casting or voice. |
| AN-C08 | Warden characters and combat | PB v1.4 §C; §E | `WardenPatrolAgent` moves a primitive proxy; no Animator. | **NOT_IMPLEMENTED** | D19 patrol/search is functional, not animated. | No Warden model, rig, locomotion, aim, cover or incapacitation animations. |
| AN-C09 | Wildlife animation | PB v1.4 §C; Story Bible §F | Eight controllers (`ANI_AxisDeer`, `ANI_GreyHornbill`, `ANI_MonitorLizard`, `ANI_BirdwingButterfly`, `ANI_ToqueMacaque`, `ANI_WildBoar`, `ANI_LandCrab`, `ANI_Junglefowl`) and `WildlifeAgent`. | **PARTIAL** | Controllers and FBX models exist in project. | Proxy-quality models; no final AAA wildlife animation; WLD-01/03/04/05 remain unimplemented for the canon species set. |
| AN-C10 | Environment animation | PB v1.4 §K.3; §F | Procedural ocean, weather and time-of-day; wind/vegetation shaders where present. | **PARTIAL** | C01 captures show ocean, sky and time-of-day; built gameplay capture. | No authored storm performance, volumetric weather, water interaction or final vegetation wind at the realistic target. |
| AN-C11 | Act transitions and endings | PB v1.4 §K.3; §K.11 | C15 two-shot transition on the shared player (D21); C16–C18 and C11–C14 absent. | **PARTIAL** | C02 built capture; C15 shares the runtime. | No C16–C18, no endings, no time-of-day change or smoke simulation. |
| AN-C12 | Traversal (swim, climb, fall) | PB v1.4 §C | None beyond jump/fall controller states. | **NOT_IMPLEMENTED** | None. | No swim, climb, ladder or fall-recovery animation set. |

## 5. Status summary

| Status | Cinematics | Animation categories |
|---|---:|---:|
| VERIFIED | 0 | 0 |
| PARTIAL | 3 | 6 |
| NOT_IMPLEMENTED | 15 | 4 |
| BLOCKED | 0 (within C01-A: blocked) | 2 |

C01, C02 and C15 are counted as PARTIAL because real built cinematics exist; their missing performance, voice, final art and staging are recorded in the rows. C03–C14 and C16–C18 remain NOT_IMPLEMENTED. No animation category reaches the realistic AAA target.

## 6. Determination

D20 delivered **one partial cinematic** (C01 environment cut); D21 adds **two more partial, environmental cinematics** (C02 and C15) on a tested reusable runtime and still **no final animation set**. The matrix exists so that the remaining work is not mistaken for completed content. C02–C18, the four ending presentations, the cockpit sequence, character/animal performance, facial/lip-sync, Timeline/Cinemachine integration and final audio remain open.
