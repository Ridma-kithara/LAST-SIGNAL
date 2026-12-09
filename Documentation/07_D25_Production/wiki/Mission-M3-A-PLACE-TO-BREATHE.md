# M3 — A PLACE TO BREATHE

> **Act I — Survive** · Canonical mission

## Purpose

Teach the survival loop and establish the island's older human history. Give the player a safe rest point and the first Tide Keeper symbol.

## Summary

Rowan secures the dune shelter. She collects water, builds a filter, finds food, repairs the roof and sleeps. In the shelter's lintel she finds a carved wave and three short lines: a Tide Keeper route marker. Tidewatch records a second interference pattern, this one rhythmic, like a pulse.

### Opening image

> Midday. The shelter is a half-buried fishing hut with a collapsed roof and a dry inner room. The sea is visible through the door.

### Closing image

> Night. Rowan sleeps. The Tidewatch screen glows on the crate beside her, showing a pulse. The camera pulls back through the doorway to the stars.

## Objectives

- Primary: Secure drinking water.
- Primary: Secure food.
- Primary: Repair the shelter roof.
- Primary: Rest until morning.
- Sub-objective: Build a water filter.
- Sub-objective: Build a fire.
- Optional: Read the shelter's carvings.

## Locations

Dune shelter; freshwater stream; tide pools; rock overhang.

## Characters

Rowan only.

## Items

Water, untreated water, shellfish, edible roots, medicinal plants, cloth, timber, charcoal, sand, cordage.

## Puzzles and systems

The filter must be assembled in the right order; a wrong order produces cloudy water and a hydration risk. The fire must be shielded from wind; the player can use the shelter wall or a rock.

## Threats

None. A wild boar can be heard at night but does not approach if the fire is lit.

## Choices

Spend the remaining daylight on the roof (better rest, less time for signal analysis) or on the signal (more information, worse rest). Both are viable.

## State changes

```text
ShelterQuality = Good | Poor. Poor shelter causes an exposure state at the start of M4. ReadCarving = true unlocks a Tide Keeper dialogue option in M15.
```

## Gameplay beats

- Resource scan: three water sources, two food sources, timber and cloth nodes.
- Water filter craft: sand, charcoal, cloth, container.
- Fire craft: dry tinder, airflow, shelter from wind.
- Roof repair: three timber beams, two cloth patches, one lashing.
- Rest: a short dialogue with Rowan's log, then a fade.
- Night event: Tidewatch pulse; a distant light on the ridge.

## Cinematic beats

- The filter: a short, tactile craft animation.
- The carving: first-person inspection, the wave symbol filling the frame.
- Night: a slow pull-back, the shelter small against the dark.

## Continuity that must not break

The shelter becomes a rest point the player can return to until M29. The carving is the first Tide Keeper marker. The pulse is the first Hard Pulse trace; its schedule is not understood until M10.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M2 — The Watch That Washed Ashore](Mission-M2-THE-WATCH-THAT-WASHED-ASHORE)
 · Next: [M4 — Footprints In The Salt](Mission-M4-FOOTPRINTS-IN-THE-SALT)
