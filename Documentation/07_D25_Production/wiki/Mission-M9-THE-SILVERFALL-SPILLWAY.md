# M9 — THE SILVERFALL SPILLWAY

> **Act II — Map the Silence** · Canonical mission

## Purpose

Deliver the first Relay Chain component and teach the game's core repair fantasy: drain, route, install, restore.

## Summary

Rowan reaches the dam and finds the spillway dry, the reservoir low and the service chamber flooded. Component A, the Power Regulator, sits in a sealed cradle in the lower gallery. Rowan drains the service passage, solves a gate and pressure puzzle, recovers A and installs it at the dam relay. The Lantern Page with A describes the regulator as "the first breath" of the chain.

### Opening image

> The dam wall from below: concrete, rust, a dry spillway, a single service door.

### Closing image

> The dam relay hums. A reads full. Tidewatch shows the first link of the chain as active. The objective "Find the Hard Pulse schedule" appears.

## Objectives

- Primary: Enter the dam service area.
- Primary: Drain the flooded service passage.
- Primary: Recover Component A.
- Primary: Install A at the dam relay.
- Sub-objective: Open the lower gallery gate.
- Sub-objective: Stabilise the pressure.
- Optional: Disable the Silverfall Mast.
- Optional: Read the maintenance log.

## Locations

Dam crest; control room; spillway; lower gallery; dam relay; Silverfall Mast anchor (optional).

## Characters

Rowan; a Warden patrol on the crest (avoidable).

## Items

Component A; cradle harness; coupling seals; maintenance log; Lantern Page A; dam relay key.

## Puzzles and systems

The gate and pressure puzzle has three states: high water (access to the upper gallery), mid water (access to the cradle), low water (access to the drain). The player must sequence the gates correctly. A wrong sequence can strand the component or flood the gallery.

## Threats

A two-person Warden patrol on the dam crest. Stealth is easy; combat is possible but risks damaging the regulator.

## Choices

Disable the Silverfall Mast (reduces final demand by 10 QU, raises alert, commits a sabotage) or leave it. Read the maintenance log (foreshadows the Counterweight) or skip it.

## State changes

```text
ComponentA_Installed = true. d += 1 if mast disabled. ReadMaintenanceLog = true unlocks a Pell/Choir dialogue about the 1996 installation. WardenAlert += 15 if mast disabled.
```

## Gameplay beats

- Dam exterior: climb the service ladder, avoid a collapsing catwalk.
- Control room: read the pressure gauges, open the spillway gate.
- Lower gallery: water drains in stages; the player must move before the level drops too far or too little.
- Component A recovery: unbolt the cradle, disconnect two couplings, lift with a harness.
- Installation: align the regulator, connect the feed and return, prime the line.
- Power test: a short sequence of breaker and gauge checks.

## Cinematic beats

- The spillway gate opening: water thunders down the dry channel.
- The regulator's first hum: the camera holds on Rowan's face, lit by the gauge.
- The chain UI: four links, one lit.

## Continuity that must not break

A is permanently installed at the dam. The dam relay feeds the Ridge Line charger. The maintenance log records the Counterweight's installation in 1996.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M8 — Green Roof](Mission-M8-GREEN-ROOF)
 · Next: [M10 — The Hard Pulse](Mission-M10-THE-HARD-PULSE)
