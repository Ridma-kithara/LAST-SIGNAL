# D21 — Canonical Character Register (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Authority:** `Documentation/Final/LAST_SIGNAL_Part_1_Story_Bible.pdf` / `.docx`, §D.1–§D.17; mirrored in `Documentation/02_Story_Bible/_parts/p02_D.md`  
**Scope:** every named character, supporting-cast entry and non-voiced background class that the approved Story Bible requires, checked against what actually exists in the project  
**Determination:** **1 OF 14 NAMED CHARACTERS IS PARTIALLY REPRESENTED WITH A REAL RIGGED MODEL (ROWAN); 3 SUPPORTING NAMES ARE PRIMITIVE PLACEHOLDERS WITH WRITTEN DIALOGUE (NUWAN, MIRI, ISHA); 10 NAMED CHARACTERS HAVE NO MODEL, RIG, ANIMATION OR VOICE; NO APPROVED VOICE PERFORMANCE IS INTEGRATED**

---

## 1. Method and status vocabulary

The register was derived from the §D cast summary and supporting-cast register, not
from an asset list. Each entry records the canonical facts first, then the evidence
that exists on disk, then the honest status.

| Status | Meaning in this register |
|---|---|
| `VERIFIED_COMPLETE` | Model, rig, animation set, voice and required scenes all exist and were checked in the built player. **No character reaches this status.** |
| `PARTIALLY_IMPLEMENTED` | A real model or written/presented role exists, but fidelity, performance, voice or required scenes are incomplete. |
| `NOT_IMPLEMENTED` | No character asset or scene exists; only data/text references may exist. |
| `BLOCKED` | The character cannot be completed without an external asset, performance, voice approval or a build not present in this environment. |

A primitive proxy is never recorded as a character. No missing performance is invented,
and no external model is implied to exist.

---

## 2. Named cast (Story Bible §D.1–§D.14 and §D.16)

| ID | Character | Canonical role | Age / pronouns | First / final appearance | Model + rig | Animation / facial | Voice | Implemented scenes | Status | Evidence and missing work |
|---|---|---|---|---|---|---|---|---|---|---|
| CHR-01 | **Rowan Hale** | Protagonist; player; rescue-beacon technician | 31; she/her | M1 cockpit → M30 transmitter | `CHR_Rowan_Phase5.fbx` / `.prefab`; skinned mesh, humanoid animator, `CharacterRigController`, `FacialRigController` | `CHR_Rowan_Phase5.controller`; locomotion, interaction and hit reactions exist; 40-blendshape `FacialRigController` and amplitude `AudioLipSync` exist; no recorded dialogue, performance capture, authored facial acting or injury-specific animation | None | Third-person player across the Act I slice | `PARTIALLY_IMPLEMENTED` | Real rigged model, controller, 40-blendshape face and amplitude lip-sync; no recorded voice, no C01-A cockpit performance, no final AAA fidelity. `Assets/_Project/Prefabs/Props/Phase5/CHR_Rowan_Phase5.prefab`; built frames `D21_NEWGAME_PLAY.png`, `D21_CONTINUE_RESTORED.png`. |
| CHR-02 | **Noor Hale** | Missing sibling; marine geophysicist; Ledger Core keeper | 34; she/her | M1 radio fragment (unidentified); M18/M22 recordings; M26, M28, M29, M30C depicted; M27/M30B radio | None | None | None | Text references only: M5 dialogue, missing-wall description | `BLOCKED` | No model, rig, portrait, recording or M1 radio fragment playback. Canon gives her M1 radio line `"—can you hear me? Don't—"`; it is not integrated. |
| CHR-03 | **Marguerite Ostrander** | Principal antagonist; Array Core director | 61; she/her | M10 name, M26 radio, D12 radio; M22 and M30 depicted; M28 remote | None | None | None | Data/dialogue references only | `NOT_IMPLEMENTED` | No model, rig, facial set, voice or Warden-channel scene (M10/M26 radio, M22/M30 depicted). |
| CHR-04 | **Captain Lucan Strand** | Warden commander; organised human threat | 48; he/him | M6–M29 depicted (M14/M23 radio); M30 referenced only | None | None | None | Warden patrol uses generic primitive bodies, not Strand | `BLOCKED` | No Strand model, rig, voice or patrol performance. A box proxy in `D19CampaignWorld.BuildPerson` must not be presented as Strand. |
| CHR-05 | **Vanya "Kestrel" Rook** | Harrow Salvage leader; manifest holder | 39; she/her | M19–M20 depicted; M25 and M29 conditional; no M30 scene | None | None | None | None | `NOT_IMPLEMENTED` | No model, rig, voice or Wreck Harbor scene. |
| CHR-06 | **Captain Idris Maren** | Pilot of Northway Survey 7; family friend; deceased | 57 at death; he/him | Recordings only: M1, M2, M10, M18, M28 | None | None | None | Two approved lines exist only as C01 subtitles | `PARTIALLY_IMPLEMENTED` | No model, body, cockpit performance or recorded voice. C01 shows Maren's two approved M1 lines as text over environment shots (`D20OpeningCinematic.cs`); this is not a performance. |
| CHR-07 | **Nuwan Karunaratne** | Tideline elder; former Meridian foreman; Component C carrier | 66; he/him | M5, M22, M24, M25 depicted; M16/M18 radio; M26 referenced; M29 conditional; no M30 scene | Primitive box proxy only | None | None | M5 camp NPC with written dialogue graph | `PARTIALLY_IMPLEMENTED` | Named, interactable and written; no character model, rig, voice or animation. `D19_NPC_Nuwan` in `D19CampaignWorld.cs`; `CampaignDialogueLibrary.Nuwan()`. |
| CHR-08 | **Isha Wren** | Scout; skiff pilot; Component B carrier | 27; she/her | M4, M5, M13, M19, M21, M23, M25 depicted; M7 radio; M26 referenced; M29 conditional; no M30 scene | Primitive box proxy only | None | None | M5 camp NPC with written dialogue graph | `PARTIALLY_IMPLEMENTED` | Named, interactable and written; no model, rig, voice or traversal performance. |
| CHR-09 | **Elan Ward / the Cantor** | Hollow Choir leader; Gallery guardian | 44; they/them | M15 glimpsed, M16 depicted, M17 radio; M25 conditional; M30 depicted | None | None | None | None | `NOT_IMPLEMENTED` | No model, robe, rig, voice, Hollows set or Choir crowd. |
| CHR-10 | **Old Pell** | Optional mapmaker; Tide Keeper routes | 72; he/him | M8 optional only; not cast in M15/M28; no M30 scene | None | None | None | None | `NOT_IMPLEMENTED` | Optional character, but no model, voice or M8 scene exists. |
| CHR-11 | **Lieutenant Soren Vask** | Warden XO; dissenter; M4 warning | 36; he/him | M4 voice, M14 radio; M22, M28–M30 depicted; M23, M25–M27, D12 radio | None | None | None | None | `NOT_IMPLEMENTED` | No model, voice, limp performance or radio scene. |
| CHR-12 | **Miri Tal** | Driftward medic and water keeper | 44; she/her | M5, M21–M23 depicted; M11 radio; M29 conditional; no M30 scene | Primitive box proxy only | None | None | M5 camp NPC with written dialogue graph + first-aid delivery | `PARTIALLY_IMPLEMENTED` | Named, interactable and written; no model, rig, voice or clinic performance. |
| CHR-13 | **Halden "Hal" Pike** | Harrow salvage engineer; duplicate ledger | 46; he/him | M19 depicted; M20 optional; no M23/M25/M29/M30 scene | None | None | None | None | `NOT_IMPLEMENTED` | No model, voice or Wreck Harbor scene. |
| CHR-14 | **Dr. Emilia Rusk** | Meridian resonance researcher; deceased | 46 at death (1998); she/her | Recorded only: M11 ward log, M17 instrument/final log, M28 model header | None | None | None | None | `BLOCKED` | Recorded-voice character only; no recording, no ward-log playback, no instrument. |

### 2.1 Supporting-cast register (§D.17)

The four §D.17 names are the same canonical people as CHR-11 to CHR-14. They are
listed separately in the Story Bible to protect their `[NEW DEVELOPMENT]` provenance;
this register therefore does not double-count them.

### 2.2 Non-voiced background classes

| Class | Canonical use | Implementation | Status | Note |
|---|---|---|---|---|
| Warden patrol | M4–M29 armed patrols | Primitive box bodies, patrol/search state machine (`WardenPatrolAgent`) | `PARTIALLY_IMPLEMENTED` | A generic threat proxy only. It is not Strand, Vask or a final Warden model. |
| Warden dog | Handler support | None | `NOT_IMPLEMENTED` | Canon archetype exists; no model or behaviour. |
| Background islanders | Tideline crowd | Primitive box bodies, one named `Bram` interaction | `PARTIALLY_IMPLEMENTED` | Set dressing only; not final characters. |
| Noor photograph | Missing wall, M5 | Text description only | `NOT_IMPLEMENTED` | No photograph asset; the wall is readable but the image is not present. |

---

## 3. Coverage count

| Category | Canonical count | Real model + rig | Named placeholder + dialogue | Text/data only | Absent |
|---|---:|---:|---:|---:|---:|
| Named cast §D.1–§D.14 | 14 | 1 (Rowan) | 3 (Nuwan, Isha, Miri) | 1 (Maren, subtitles) | 9 |
| Supporting names §D.17 | 4 (same people) | 0 | 0 | 0 | 4 |
| Non-voiced background classes | 3 | 0 | 2 (patrol, islanders) | 0 | 1 (dog) |

No named character other than Rowan has a real mesh and skeleton. No character has an
approved voice. No character has a final AAA facial or performance set. The C01-A
cockpit beat therefore remains blocked exactly as recorded in D20-B01/D20-B02 and
D21-V07.

---

## 4. What would close the register

1. Commission or license realistic human meshes, rigs and facial blendshapes for the
   13 remaining named characters, with the canonical ages and body descriptions.
2. Record the seven-performer vertical-slice voice set (Rowan, Noor, Nuwan, Isha,
   Miri, Vask, Maren) under approved terms.
3. Build the missing sets that host them: cockpit, Tideline, Wreck Harbor, Hollows,
   Lumen, Cormorant Tower.
4. Author performance animation and facial acting; a static mesh alone does not
   satisfy §D or the visual target.
5. Re-run the built-player character check and replace every placeholder.

Until then, the project may present Rowan as a playable proxy, the three Tideline
speakers as written placeholder NPCs, and nothing else as a finished character.

---

## 5. Determination

**PARTIALLY IMPLEMENTED.** The canonical cast is complete on paper and incomplete in
the build. One playable character has a real rigged model; three named islanders are
written but visually placeholder; ten named characters are absent. This register exists
so that no omission is hidden behind a generic "characters implemented" claim.
