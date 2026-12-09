# D24 — Mission and Campaign Report (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Determination:** **A COMPLETE M1–M30 CAMPAIGN (30 MISSIONS, 192 OBJECTIVES) IS PLAYABLE IN THE SHIPPED macOS INTEL PLAYER. THE BUILT-PLAYER REGRESSION COMPLETES THE FULL CHAIN 30/30, LEAVES NO MISSION ACTIVE, AND HANDS OFF TO THE CANONICAL C11–C14 ENDING RESOLVER. THE M30 COMPLETION PATH STARTS C11 CLEAR SKY; NO FIFTH ENDING EXISTS.**

---

## A. Structure

| Act | Regions | Missions | D23 objectives added |
|---|---|---|---:|
| 1 | Meridian Annex / Act I island | M1–M6 | (opening block, preserved from D20–D22) |
| 2 | Greenroof / Silverfall / Meridian | M7–M12 | 47 |
| 3 | Meridian Vault / the Hollows | M13–M18 | 45 |
| 4 | Wreck Harbor / Tideline / Cinder Ridge | M19–M25 | 67 |
| 5 | Lumen Station / Cormorant Tower | M26–M30 | 33 |
| **Total catalogue** | | **30** | **192** |

Titles, regions, durations and objective text are in
`Assets_Custom/Exports/D23_MISSION_TABLE.json`; the shipped catalogue is validated
by `-verifyD23` (30 missions, every M7–M30 objective resolves to a mission event).

## B. Moment-to-moment loop

1. New Game starts C01 (2:10, provisional, subtitle-led where performance is
   missing), then hands control back on the island with M1 active.
2. Each mission exposes objective stations in the campaign world. A station carries
   an interact prompt, item grants, lore and an event route; completing it advances
   the objective through the real `MissionService`.
3. From M7 the four-act middle campaign adds region anchors, cast NPCs, quest props,
   wildlife and the Quiet Limit gauge. The recovered Field Cutter equips on the
   right-hand grip and plays a 0.38 s cutting swing.
4. Progress is serialised through `SaveGameService` (three slots plus Continue).
   `-verifyD24` writes/reads slot 3 and restores the owner's prior slot byte-for-byte
   after the check.
5. M30 completion writes `burst.completed`. The D22 resolver then starts the
   canonical ending presentation: C11 Clear Sky, C12 Black Box, C13 Open Channel or
   C14 Standing Watch. Credits follow every ending.

## C. Built-player verification

`-verifyD23` (run on the final D24 macOS Intel build, **110 / 110 pass, exit 0**)
asserts, among other things:

- 30 missions in the shipped catalogue, all M7–M30 objective events resolve;
- 13 cast prefabs load with 156 skinned LOD meshes, controllers, LODGroups and URP
  materials; 4 wildlife prefabs rigged/LOD-switched; 15 props with LODGroups;
- M7 builds seven dry stations; a real station interaction completes an objective;
- the Field Cutter equips on the rig and is present after the campaign;
- the Quiet Limit gauge exists at M7 and survives to the end;
- a mission snapshot round-trips with M7 complete and M8 active;
- M8 spawns the Blender cast prefab (`D23_NPC_Pell`) with rig and skin;
- the M1–M30 chain completes **30/30** and leaves no mission active;
- M30 writes `burst.completed` and the resolver starts C11.

D24 itself adds `-verifyD24` (41/41) which re-checks M1 start, mission service
presence, save/Continue and the Field Cutter on the same build.

## D. Endings

| ID | Ending | Canon length | Status |
|---|---|---:|---|
| C11 | Clear Sky | 2:00 | Five-beat in-engine presentation, title card, credits |
| C12 | Black Box | 2:00 | Five-beat presentation, title card, credits |
| C13 | Open Channel | 2:20 | Five-beat presentation, title card, credits |
| C14 | Standing Watch | 2:20 | Five-beat presentation, title card, credits |

These are real camera moves on the canonical island/relay hut with title cards and
automatic credits, but their character-performance beats are subtitle-led because
the required performances do not exist. They are documented as PARTIAL, not final
cinematic quality. The resolver, ending library and C11–C14 structure were preserved
from D22 and were not edited in D24.

## E. Deceased characters

Idris Maren and Emilia Rusk remain deceased throughout the campaign. Maren appears
only in the C01 opening recording/flashback framing and in outcome text; Rusk only
in evidence/outcome material. Neither is spawned as a living, controllable or
quest-giving character.

## F. Limitations

- C01-A (the 45 s cockpit-crash prelude) and C03–C10/C16–C18 are not implemented;
  the campaign's connective tissue is station interaction, dialogue and transitions,
  not full cinematic coverage.
- Mission variety is delivered through stations, items, events and dialogue rather
  than bespoke level geometry per mission.
- No voice-over; all lines are subtitle/text led.
- Performance in the island scene is below 60 fps on the 2019 Intel test host
  (documented in the performance report); mission logic itself is unchanged.
