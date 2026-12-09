# M4 — FOOTPRINTS IN THE SALT

> **Act I — Survive** · Canonical mission

## Purpose

Reveal that the island is inhabited, that the crash is being watched, and that the Warden Corps is not a rescue party. Introduce Isha and Vask's dissent.

## Summary

Fresh footprints lead away from the wreck. Rowan follows them north, avoiding a Warden patrol, and finds a dropped supply pouch with Warden rations and a radio. The radio carries a voice warning an unseen person not to approach the wreck. The footprints belong to Isha, who has been watching the crash site for Driftward. She does not reveal herself unless Rowan proves she is not Warden.

### Opening image

> Morning. The tide has erased most of the wreck's debris. A line of prints crosses the sand, barefoot, light.

### Closing image

> Rowan reaches the Tideline approach. Isha steps out of the scrub with a spear and a skiff hook. "You're not Warden," she says. "Warden don't limp like that."

## Objectives

- Primary: Follow the footprints.
- Primary: Avoid the Warden patrol.
- Primary: Cross the broken footbridge.
- Primary: Reach the Tideline approach.
- Sub-objective: Recover the supply pouch.
- Optional: Listen to the full radio warning.
- Optional: Leave the pouch undisturbed.

## Locations

North beach; collapsed footbridge; stream gully; Warden checkpoint; Tideline approach scrub.

## Characters

Rowan; Isha; Vask (voice); two unnamed Wardens.

## Items

Warden ration, water purification tablet, spare battery, radio handset, skiff hook (Isha's).

## Puzzles and systems

The footbridge is out; the stream is waist-deep and fast. Climbing the bank costs stamina; wading costs warmth and risks a fall. The patrol has a predictable loop the player can observe.

## Threats

Two Warden troopers and one drone. Combat is possible but costly; stealth is the intended route. The drone can be distracted with a thrown object.

## Choices

Take the pouch (resources, but Isha notices and distrusts Rowan slightly) or leave it (trust, but no supplies). Follow Isha (guide to camp, faster) or follow the patrol (learn the checkpoint, higher alert). Tell Isha the truth about the crash (she believes you) or lie (she tests you later).

## State changes

```text
TookPouch = true | false affects Isha trust by ±5. FollowedPatrol = true raises Warden alert by 15 but unlocks the checkpoint on the map. ToldIshaTruth = true | false affects M5 dialogue.
```

## Gameplay beats

- Tracking: follow prints, read disturbed sand, identify a second set.
- Patrol avoidance: two Wardens and a drone; use scrub, rocks and a shallow cave.
- Broken footbridge: climb the bank or wade the stream; both have risks.
- Supply pouch: inspect, take or leave.
- Radio warning: a voice, calm and procedural.
- Isha's reveal: dialogue choice.

## Cinematic beats

- The patrol passes within three metres of Rowan's hiding place; the drone's light sweeps the scrub.
- Isha's reveal: she is framed against the sea, spear loose in her hand.

## Continuity that must not break

Isha is Driftward's scout. Vask is the voice on the radio; his identity is not known until M22. The Warden Corps is aware of the crash and is suppressing it.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M3 — A Place To Breathe](Mission-M3-A-PLACE-TO-BREATHE)
 · Next: [M5 — The People Of Tideline](Mission-M5-THE-PEOPLE-OF-TIDELINE)
