# M8 — GREEN ROOF

> **Act II — Map the Silence** · Canonical mission

## Purpose

Teach route reading and temporary construction; deepen the Tide Keeper history; introduce Old Pell and the idea that the island's dead ends are connected.

## Summary

Rowan crosses a dense basin where rain channels and unstable ground make the direct route unsafe. She builds a temporary crossing, collects medicinal plants and avoids a wildlife encounter. A field recording in an old listening post mentions the Tide Keepers and their listening practices. On the rim she may find Old Pell's hut.

### Opening image

> Rain. The basin is a green bowl with a silver thread of water running through it.

### Closing image

> Rowan reaches the northern rim. The dam is visible in the distance, mist rising from the spillway. If Pell was met, he gives her a route sketch and a warning about the Warden patrols.

## Objectives

- Primary: Cross the rain basin.
- Primary: Build a temporary crossing.
- Primary: Reach the northern rim.
- Sub-objective: Collect medicinal plants.
- Sub-objective: Avoid the wildlife trail.
- Optional: Find the listening post.
- Optional: Meet Old Pell.

## Locations

Greenroof basin; rain channels; listening post; northern rim; Pell's hut (optional).

## Characters

Rowan; Pell (optional).

## Items

Timber, cordage, medicinal plants, recorder tape, Pell's map (optional).

## Puzzles and systems

The crossing must be anchored to living trees, not dead ones; a wrong anchor collapses and costs time. The poisonous lookalike has a different leaf vein; Tidewatch can identify it after a scan.

## Threats

A wild boar. It is not a boss; it is a hazard with a clear warning. The player can retreat, distract or climb.

## Choices

Build the crossing carefully (safe, slow) or quickly (risky, may collapse). Visit Pell (optional lore, shortcut, map) or press on.

## State changes

```text
MetPell = true | false. HasPellMap = true | false. CollectedMedicine = true. Optional Greenroof Mast can be disabled here if the player finds the anchor path; doing so sets d += 1 and raises Warden alert by 15.
```

## Gameplay beats

- Basin descent: mud, roots, water.
- Crossing construction: three logs, two lashings, a anchor point.
- Wildlife encounter: a boar and her piglets; the player must back away or use a distraction.
- Listening post: a small stone hut with a carved seat and a rusted recorder.
- Medicinal plant collection: three species, one poisonous lookalike.
- Rim ascent: a climb through roots.

## Cinematic beats

- The crossing collapses behind Rowan; she does not look back.
- The listening post: a carved seat facing a stone wall, worn smooth by generations.
- Pell's hut: walls covered in maps, a kettle on a stove.

## Continuity that must not break

Pell knows the old routes and the Counterweight's location. The Greenroof Mast is one of the seven. The listening post is a Tide Keeper site.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M7 — The Cutter](Mission-M7-THE-CUTTER)
 · Next: [M9 — The Silverfall Spillway](Mission-M9-THE-SILVERFALL-SPILLWAY)
