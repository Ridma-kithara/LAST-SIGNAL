# M7 — THE CUTTER

> **Act II — Map the Silence** · Canonical mission

## Purpose

Unlock the Field Cutter, open the jungle routes, and introduce the Quiet Limit gauge as a persistent interface element.

## Summary

A blocked route into the Greenroof basin forces Rowan to detour to an abandoned ranger station. The station's tool case holds a Field Cutter, but its battery is dead and its blade is seized. Rowan restores both, clears the marked Hum Zones and opens a shortcut. From this mission onward, Tidewatch displays the Quiet Limit gauge: a live estimate of the final burst's energy demand against the bank's capacity.

### Opening image

> A wall of vine and light brush, too dense to push through. Beyond it, the ranger station's roof is visible.

### Closing image

> The cutter hums. Rowan cuts the first vine and the jungle opens. Tidewatch chimes: a new gauge appears in the corner of the screen, labelled "QUIET LIMIT — 7 MASTS."

## Objectives

- Primary: Reach the ranger station.
- Primary: Recover the Field Cutter.
- Primary: Restore the cutter's battery.
- Primary: Clear the marked Hum Zones.
- Sub-objective: Free the seized blade.
- Optional: Read the ranger log.
- Optional: Recover the station's medical cache.

## Locations

Greenroof approach; ranger station; flooded gully; three Hum Zones; shortcut ridge.

## Characters

Rowan; Isha on radio.

## Items

Field Cutter; cutter battery; solvent; cloth; ranger log; medical cache (bandages, antiseptic).

## Puzzles and systems

The battery must be reassembled with correct polarity; a reversed cell damages the cutter and requires a spare. The blade must be cleaned before it is powered, or it strips the motor.

## Threats

None mandatory. A wild boar can be avoided or distracted. A Warden drone passes overhead once.

## Choices

Clear all three Hum Zones (more resources, more time) or only the main route (faster, fewer resources).

## State changes

```text
HasFieldCutter = true. QuietLimitGauge = visible. GreenroofShortcut = true | false.
```

## Gameplay beats

- Detour through a flooded gully; first exposure to leeches and heat.
- Ranger station exploration: locked case, dead battery, seized blade.
- Battery restoration: salvage cells from a radio, check polarity.
- Blade repair: solvent, cloth, elbow grease (a short timed interaction).
- Hum Zone clearing: three vine walls, each with a cut pattern.
- Shortcut unlock: a zip line or a fallen log bridge.

## Cinematic beats

- The cutter's first cut: a clean line through vine, sunlight through the gap.
- The gauge appearing: a subtle UI bloom, not a pop-up.

## Continuity that must not break

The Field Cutter is required for mast disabling, Hum Zones and several optional routes. The Quiet Limit gauge now shows d and the projected tier.

## Production status in D25

Runtime-checked: `-verifyD23` builds the seven dry stations, completes a real station objective, equips the Field Cutter and creates the Quiet Limit gauge.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M6 — The First Relay](Mission-M6-THE-FIRST-RELAY)
 · Next: [M8 — Green Roof](Mission-M8-GREEN-ROOF)
