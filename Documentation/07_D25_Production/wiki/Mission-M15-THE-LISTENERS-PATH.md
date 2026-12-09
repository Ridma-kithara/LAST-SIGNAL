# M15 — THE LISTENERS' PATH

> **Act III — The Island Listens** · Canonical mission

## Purpose

Introduce the Hollows and the Choir, and teach sound-based navigation.

## Summary

Rowan follows Tide Keeper markers toward the caves and is challenged by the Hollow Choir. She must interpret environmental sound cues, follow safe markers and avoid unstable resonant pockets. The Choir believes the caves are warning the island. Their fear is based on real acoustic changes.

### Opening image

> The cave mouth is a dark triangle in a green hillside, marked with a carved wave.

### Closing image

> Rowan stands before the Choir in a lantern-lit chamber. The Cantor steps forward. "You came down here with a lamp and a question. The island answered before you asked."

## Objectives

- Primary: Follow the Tide Keeper markers.
- Primary: Interpret the sound cues.
- Primary: Avoid the resonant pockets.
- Primary: Reach the Choir settlement.
- Sub-objective: Light the route markers.
- Optional: Recover the fallen lantern.
- Optional: Map the outer path.

## Locations

Hollows outer path; marker galleries; resonant pocket; Choir settlement antechamber.

## Characters

Rowan; Choir listeners (four); the Cantor (glimpsed).

## Items

Lantern; chalk; Tide Keeper marker map; resonant stone (optional).

## Puzzles and systems

The sound puzzle requires the player to stop and listen. Visual cues are deliberately insufficient. A wrong turn triggers a resonant pocket: 20% health damage and a brief camera distortion.

## Threats

None. The Choir does not attack unless provoked. The cave itself is the hazard.

## Choices

Respect the Choir's warning (trust +10) or push past (trust −15, faster). Light the markers (safer route, more time) or move in darkness (faster, risk).

## State changes

```text
ChoirTrust starts at 0 and changes. ChoirAlerted = true. KnowsSoundNavigation = true. ReadCarving from M3 unlocks a dialogue option.
```

## Gameplay beats

- Cave entry: light management, first sound cue.
- Marker trail: three carved symbols, each indicating a safe direction.
- Resonant pockets: visible dust and a low hum; entering causes damage and disorientation.
- Sound puzzle: a sequence of taps, echoes and water sounds indicates the safe path.
- Choir encounter: figures in the dark, then lanterns.
- Challenge: the Cantor's listeners test Rowan.

## Cinematic beats

- The first lanterns appear one by one in the dark.
- The Cantor steps into the light: barefoot, calm, hands open.
- The resonant pocket: the camera shudders, the sound drops out, dust falls.

## Continuity that must not break

The Choir controls the Hollows. The Cantor is the leader. The caves' sound behaviour is real within the fiction. The Choir is not hostile by default.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M14 — The Quiet Wardens](Mission-M14-THE-QUIET-WARDENS)
 · Next: [M16 — The Cantor'S Terms](Mission-M16-THE-CANTOR-S-TERMS)
