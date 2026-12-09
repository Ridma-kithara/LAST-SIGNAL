# D20 — Animation Coverage Audit (v1.0)

**Record date:** 6 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Authority:** Story Bible v1.5 §D/§F; Production Bible v1.4 §C (camera, movement, interaction) and §K (cinematics)  
**Companion:** `STORY_TO_CINEMATIC_AND_ANIMATION_TRACEABILITY_MATRIX_v1.0.md`, `REQUIREMENT_DATASET.json` v1.9  
**Determination:** **FIVE ANIMATION CATEGORIES PARTIAL; TWO BLOCKED; FIVE NOT IMPLEMENTED; NONE AT THE REALISTIC AAA TARGET**

---

## 1. What this audit counts

This audit counts **authored animation that exists in the project and is wired to
a runtime driver** — not intent, not a plan, not a controller with no clips. It does
not upgrade any category to "complete" because a controller file exists. Each
category is `PARTIAL`, `NOT_IMPLEMENTED` or `BLOCKED`, matching the dataset in
`Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` (v1.9).

---

## 2. Player animation — Rowan Hale

Source: Production Bible v1.4 §C.1 (locomotion), §C.5 (interaction); Story Bible v1.5.

| Item | Evidence | Status |
|---|---|---|
| Unity Humanoid avatar and full skeleton budget | `CHR_Rowan_Phase5.controller`; `CharacterRigController` | `VERIFIED_COMPLETE` (CHR-02) |
| Nine canonical clips | Idle, Walk, Run, CrouchIdle, CrouchWalk, Jump, Interact, Reach, LookAround | `VERIFIED_COMPLETE` (CHR-06) |
| Hand/object alignment | hand anchors under finger root; carried/installed objects | `VERIFIED_COMPLETE` (CHR-05) |
| Four-level LOD set | `CHR-26a` | `VERIFIED_COMPLETE` (CHR-26a) |
| Animation quality at realistic target | proxy stylised motion; no mocap/blend-space polish | `REQUIRES_VISUAL_QUALITY_UPGRADE` (CHR-07) |
| Facial blend shapes and lip-sync | no facial rig or audio-driven jaw | `VERIFIED_COMPLETE` claims blendshapes (CHR-03) but **no lip-sync clips are authored for cinematics**; dialogue remains subtitle-only |
| Traversal (swim, climb, ladder, fall-recovery) | only jump/fall controller states | `NOT_IMPLEMENTED` (AN-C12) |

**Driver:** `CharacterRigController` maps locomotion, crouch, jump and one-shot
Interact/Reach/LookAround onto the controller states. Actions are shared
one-shots; there are no per-tool clips (multitool, flare, radio, splice kit).

---

## 3. Wildlife animation

Eight authored controllers exist over proxy meshes, driven by `WildlifeAgent`
(`LastSignal.World`) with flee/eat/graze/look/call state selection.

| Species controller | Clips present | Dataset status |
|---|---|---|
| `ANI_AxisDeer_A` | Idle, Walk, Run, Flee, Eat, Graze, Look | WLD not closed |
| `ANI_GreyHornbill_A` | Idle, Walk, Run, Fly, Flap, Peck, PerchIdle, Call, Look | WLD not closed |
| `ANI_Junglefowl_A` | Idle, Walk, Run, Fly, Flap, Peck, PerchIdle, Call, Look | WLD not closed |
| `ANI_MonitorLizard_A` | Idle, Walk, Run, Swim, Eat, Graze, Flee, Look, TongueFlick | WLD not closed |
| `ANI_ToqueMacaque_A` | Idle, Walk, Run, Climb, Eat, Graze, Flee, Look | WLD not closed |
| `ANI_WildBoar_A` | Idle, Walk, Run, Eat, Graze, Flee, Look | WLD-02 `PARTIALLY_IMPLEMENTED` |
| `ANI_LandCrab_A` | Idle, Scuttle, Claw, Flee | WLD-06 `PARTIALLY_IMPLEMENTED` |
| `ANI_BirdwingButterfly_A` | Flutter, Rest | WLD not closed |

**Canon species gaps (dataset v1.9):** feral goat (WLD-01), reef eel (WLD-03), rat
(WLD-04) and gull flock (WLD-05) are `NOT_IMPLEMENTED`. Wildlife visual fidelity
(WLD-15) is `REQUIRES_VISUAL_QUALITY_UPGRADE`. Behaviour model, activity windows,
collision and provenance are partly/fully done (WLD-09, WLD-12, WLD-14, WLD-16,
WLD-17). Hunting/kill yields (WLD-10) and noise-alerts-human behaviour (WLD-11) are
absent.

---

## 4. NPC, Warden and character performance

| Category | Evidence | Status |
|---|---|---|
| Tideline NPCs (Miri, Isha, Nuwan, Bram) | `D19CampaignWorld.BuildPerson` builds primitive proxies; `MissionNpc` drives text interaction | `PARTIALLY_IMPLEMENTED` (CHR-13/14/18) |
| NPC dialogue performance | text-only `DialogueRunner`; no gestures, idles or facial performance | `NOT_IMPLEMENTED` (AN-C05) |
| Warden characters and combat | `WardenPatrolAgent` moves a primitive proxy; no Animator, aim, cover or incapacitation | `NOT_IMPLEMENTED` (AN-C08) |
| Maren performance | no model, rig, casting or voice | `BLOCKED` (AN-C06) |
| Noor performance | no model, rig, facial set, casting or voice | `BLOCKED` (AN-C07) |
| Ostrander, Strand, Kestrel, Cantor, Vask, Pell, other cast | not modelled | `NOT_IMPLEMENTED` (CHR-08…CHR-21) |

---

## 5. Environment and cinematic animation

| Category | Evidence | Status |
|---|---|---|
| C01 cinematic camera | `D20OpeningCinematic.cs` nine-shot scripted dolly, eased interpolation, per-shot FOV | `PARTIAL` (AN-C01) |
| Ocean / weather / time-of-day | procedural ocean and sky; no storm performance or volumetric weather | `PARTIAL` (AN-C10) |
| Timeline / Cinemachine | none | `NOT_IMPLEMENTED` (TEC-09) |
| Act transitions C15–C18 and endings C11–C14 | none | `NOT_IMPLEMENTED` (AN-C11) |

---

## 6. Category summary against the traceability matrix

| ID | Category | Status |
|---|---|---|
| AN-C01 | Cinematic camera | PARTIAL |
| AN-C02 | Rowan skeletal locomotion | PARTIAL |
| AN-C03 | Rowan actions and tool use | PARTIAL |
| AN-C04 | Facial animation and lip-sync | NOT_IMPLEMENTED |
| AN-C05 | NPC dialogue performance | NOT_IMPLEMENTED |
| AN-C06 | Maren performance | BLOCKED |
| AN-C07 | Noor performance | BLOCKED |
| AN-C08 | Warden characters and combat | NOT_IMPLEMENTED |
| AN-C09 | Wildlife animation | PARTIAL |
| AN-C10 | Environment animation | PARTIAL |
| AN-C11 | Act transitions and endings | NOT_IMPLEMENTED |
| AN-C12 | Traversal (swim, climb, fall) | NOT_IMPLEMENTED |

**Totals:** 0 VERIFIED · 5 PARTIAL · 5 NOT_IMPLEMENTED · 2 BLOCKED.

---

## 7. Determination

The project has a working player rig with nine canon clips, eight wildlife
controllers with real clips and a scripted C01 camera. It does **not** have the
realistic AAA animation target: no motion capture, no facial/lip-sync performance,
no NPC gestures, no Warden combat animation, no traversal set, no Timeline and no
endings or act transitions. Maren and Noor are blocked until models, rigs, casting
and approved voice exist. No animation category is recorded as complete.
