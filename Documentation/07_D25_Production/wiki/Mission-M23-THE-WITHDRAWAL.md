# M23 — THE WITHDRAWAL

> **Act IV — Who Controls the Signal** · Canonical mission

## Purpose

Test the custody chain under attack. Force the player to choose what to save when they cannot save everything. Establish that the components are not abstractions.

## Summary

A Warden unit moves on the first stash during the withdrawal. The order is ambiguous: Strand calls it a security sweep, Vask calls it a raid. The player must move B and C to the second stash, or defend the first, or abandon one to save the other. The drainage channel from M21 determines whether the lower bay floods. If Vask trusts Rowan, he delays the unit by ten minutes; if not, the attack arrives early.

### Opening image

> Dusk on the stash road. A drone crosses the ridge, then another.

### Closing image

> The components are safe, damaged or lost. The first stash is burned or abandoned. Someone does not come back.

## Objectives

- Primary: Move B and C to the second stash.
- Primary: Survive the raid.
- Sub-objective: Clear the drainage channel.
- Sub-objective: Hold the cave mouth.
- Optional: Save the first stash's supplies.
- Optional: Capture a Warden for questioning.
- Optional: Call Vask for a delay.

## Locations

First stash, stash road, cave mouth, lower bay, second stash.

## Characters

Rowan; Isha; Miri; four to eight Warden troopers; Vask and Strand on radio.

## Items

Components B and C; traps; shielding; medical supplies; drainage tools.

## Puzzles and systems

The player cannot carry both components at once. The choice of which to move first determines which is exposed. Traps are limited and placed in real time.

## Threats

Three waves. Wave one is a probe (two troopers). Wave two is a sweep (three troopers, one dog). Wave three is a breach (three troopers, one shotgun, one shield). Lethal force is available; non-lethal is possible but slower.

## Choices

Move B first or C first. Stand and fight or fall back. Save the supplies or the components. Accept Vask's delay or refuse it to keep him safe.

## State changes

```text
StashIntegrity reduced by damage. ComponentDamage_B / _C 0–60. FirstStashLost = true | false. VaskAlly = true | false. WardenAlert +25. DriftwardCasualties 0–3.
```

## Gameplay beats

- Warning: drone sighting; the player has 90 seconds to start moving.
- Load: two components, two carriers, one narrow path.
- Defence: set traps, choose a fallback, use the cave mouth as a chokepoint.
- Flood event: if drainage was not cleared, the lower bay fills and one component is at risk.
- Raid: three waves of Wardens, escalating; the third is a breaching team.
- Aftermath: count what survived.

## Cinematic beats

- The drone light passing over the cave mouth and moving on.
- The lower bay flooding in real time, crates lifting and turning.
- The third wave breaching, and the player's choice of what to drop.

## Continuity that must not break

The components can be damaged but not destroyed before M26; a destroyed component would break the chain, so the worst outcome is severe damage that complicates installation. The first stash is lost or abandoned permanently. Vask's delay is the first concrete proof of his dissent.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M22 — The Dinner](Mission-M22-THE-DINNER)
 · Next: [M24 — The Ash Trail](Mission-M24-THE-ASH-TRAIL)
