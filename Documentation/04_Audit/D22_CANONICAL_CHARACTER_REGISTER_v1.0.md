# D22 — Canonical Character Coverage Register (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Authority:** Story Bible v1.5 §D.1–§D.17 (`Documentation/02_Story_Bible/_parts/p02_D.md`), mirrored D21 register  
**Scope:** every named character and non-voiced background class required by the approved Story Bible, re-checked against the D22 build  
**Change from D21:** no character asset was added in D22. The four endings now stage
their canonical character beats, but the beats remain subtitle/placeholder limited.  
**Determination:** **0 OF 14 NAMED CHARACTERS VERIFIED COMPLETE. ROWAN IS A REAL RIGGED
PLAYABLE MODEL WITHOUT VOICE OR PERFORMANCE. THREE NAMED ISLANDERS ARE BOX-PROXY
SPEAKERS. MAREN IS TEXT-ONLY. NINE NAMED CHARACTERS HAVE NO ASSET. NO APPROVED VOICE
EXISTS.**

---

## 1. Status vocabulary

| Status | Meaning |
|---|---|
| `VERIFIED_COMPLETE` | Model, rig, animation, facial set, approved voice and every required scene exist and were checked in the built player. |
| `PARTIALLY_IMPLEMENTED` | A real asset or a written/presented role exists, but fidelity, performance, voice or scenes are incomplete. |
| `NOT_IMPLEMENTED` | No character asset exists; data or dialogue references only. |
| `BLOCKED` | Completion requires an external asset, performance, voice approval or unavailable hardware/asset. |

A primitive is never recorded as a finished character.

---

## 2. Named cast

| ID | Character | Canon role | Real model + rig | Animation / facial | Approved voice | D22 scenes | Status | Evidence / missing |
|---|---|---|---|---|---|---|---|---|
| CHR-01 | **Rowan Hale** | Protagonist, beacon technician | `CHR_Rowan_Phase5.prefab` (skinned, humanoid) | Locomotion, interaction, hit reactions; 40-blendshape face; amplitude lip-sync | None | Playable Act I; C11/C12 ending staging (subtitle-limited) | `PARTIALLY_IMPLEMENTED` | Real rig; no recorded voice, no performance capture, no cockpit C01-A, no final fidelity. |
| CHR-02 | **Noor Hale** | Missing sibling, geophysicist | None | None | None | Text references only; C13 beat is subtitle-only | `BLOCKED` | No model, portrait, recording or M1 radio fragment. |
| CHR-03 | **Marguerite Ostrander** | Antagonist, Array Core director | None | None | None | C12/C14 beats subtitle-only | `NOT_IMPLEMENTED` | No model, rig, voice or Warden scene. |
| CHR-04 | **Captain Lucan Strand** | Warden commander | None | None | None | Generic patrol proxy only | `BLOCKED` | No Strand asset or performance; box proxy is not Strand. |
| CHR-05 | **Vanya "Kestrel" Rook** | Harrow Salvage leader | None | None | None | None | `NOT_IMPLEMENTED` | No asset, voice or Wreck Harbor scene. |
| CHR-06 | **Captain Idris Maren** | Deceased pilot, family friend | None | None | None | C01 subtitles only | `PARTIALLY_IMPLEMENTED` | Two approved M1 lines as text; no body, cockpit or voice. |
| CHR-07 | **Nuwan Karunaratne** | Tideline elder | Box proxy | None | None | M5 camp dialogue | `PARTIALLY_IMPLEMENTED` | Named, interactable, written; no model, rig, voice or animation. |
| CHR-08 | **Isha Wren** | Scout, skiff pilot | Box proxy | None | None | M5 camp dialogue | `PARTIALLY_IMPLEMENTED` | Named, interactable, written; no model, rig or traversal performance. |
| CHR-09 | **Elan Ward / the Cantor** | Hollow Choir leader | None | None | None | None | `NOT_IMPLEMENTED` | No model, robe, rig, voice or Choir set. |
| CHR-10 | **Old Pell** | Optional mapmaker | None | None | None | None | `NOT_IMPLEMENTED` | No model, voice or M8 scene. |
| CHR-11 | **Lieutenant Soren Vask** | Warden XO, dissenter | None | None | None | C14 beat subtitle-only | `NOT_IMPLEMENTED` | No model, voice or limp performance. |
| CHR-12 | **Miri Tal** | Driftward medic | Box proxy | None | None | M5 camp dialogue + first aid | `PARTIALLY_IMPLEMENTED` | Named, interactable, written; no model, rig, voice or clinic. |
| CHR-13 | **Halden "Hal" Pike** | Salvage engineer | None | None | None | None | `NOT_IMPLEMENTED` | No model, voice or Wreck Harbor scene. |
| CHR-14 | **Dr. Emilia Rusk** | Deceased resonance researcher | None | None | None | None | `BLOCKED` | Recorded-voice role with no recording, ward log or instrument. |

### 2.1 Non-voiced background classes

| Class | Canon use | Implementation | Status | Note |
|---|---|---|---|---|
| Warden patrol | Armed human threat | Primitive bodies + patrol/search state machine | `PARTIALLY_IMPLEMENTED` | Generic threat proxy, not a named Warden. |
| Warden dog | Handler support | None | `NOT_IMPLEMENTED` | No asset or behaviour. |
| Background islanders | Tideline crowd | Primitive bodies, one named interaction | `PARTIALLY_IMPLEMENTED` | Set dressing only. |
| Noor photograph | M5 missing wall | Text description only | `NOT_IMPLEMENTED` | No image asset. |

---

## 3. D22 ending cast

| Ending | Canon character beat | D22 presentation | Honest classification |
|---|---|---|---|
| C11 Clear Sky | Rowan alone on the floor | Relay-hut exterior staged on the island; subtitle carries the line | **PARTIAL / subtitle-limited.** Rowan's rig is not posed on the floor in a performance. |
| C12 Black Box | Rowan at the console; Ostrander in custody or absent | Console-door staging; subtitle; absent custody figure | **PARTIAL / placeholder.** No Ostrander asset. |
| C13 Open Channel | Noor transmitting the archive | Relay mast staging; subtitle | **PARTIAL / placeholder.** No Noor asset. |
| C14 Standing Watch | Ostrander signing, or Vask | Relay-hut staging; subtitle | **PARTIAL / placeholder.** No Ostrander or Vask asset. |

No ending invents a character appearance that the build cannot show. Where the canon
beat requires a person who has no asset, the sequence frames the canonical location and
states the beat in approved text.

---

## 4. Coverage count

| Category | Canonical | Real model + rig | Named proxy + dialogue | Text only | Absent |
|---|---:|---:|---:|---:|---:|
| Named cast §D.1–§D.14 | 14 | 1 (Rowan) | 3 (Nuwan, Isha, Miri) | 1 (Maren) | 9 |
| Supporting names §D.17 | 4 (same people) | 0 | 0 | 0 | 4 |
| Background classes | 3 | 0 | 2 | 0 | 1 |

**VERIFIED_COMPLETE:** 0. **PARTIALLY_IMPLEMENTED:** 5 (Rowan, Maren, Nuwan, Isha,
Miri). **NOT_IMPLEMENTED:** 8. **BLOCKED:** 3 (Noor, Strand, Rusk).

---

## 5. What closes this register

1. License or commission realistic meshes, rigs and facial blendshapes for the 13
   remaining named characters at the canonical ages.
2. Record the seven-performer vertical-slice voice set under approved terms.
3. Build the hosting sets: cockpit, Tideline interior, Wreck Harbor, Hollows, Lumen,
   Cormorant Tower.
4. Author performance and facial animation; a static mesh is not a performance.
5. Replace every proxy and re-run the built-player check.

---

## 6. Determination

**PARTIALLY IMPLEMENTED.** D22 improves the endings but adds no character asset. The
cast remains one real rig, three written proxies, one text-only performance and nine
absent or blocked roles. No character is `VERIFIED_COMPLETE`.
