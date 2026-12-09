# M29 — THE LONG NIGHT

> **Act V — One Last Chance** · Canonical mission

## Purpose

Convert preparation into endurance. The player must charge the bank to the frame's demand while managing heat, load and a Warden assault, using allies earned across the campaign.

## Summary

The charger ramps. Six cells accept energy at a rate the player controls. The Warden Corps attacks in waves, driven by Strand's last order and by the fear that the Array is being stolen. Noor manages the coupling; Vask tries to talk the assault down; the allies hold the ridge, the stair or the gate depending on who trusts Rowan. The player balances charge rate against thermal limits and defends the bank room. By dawn the bank holds enough for the chosen frame, or it does not.

### Opening image

> The bank room at night: six cells glowing faintly, the charger whining, the first flare hanging over the ridge.

### Closing image

> The bank meter reads the target. The charger shuts down. The tower is still standing. The storm begins to clear.

## Objectives

- Primary: Charge the bank to the frame demand.
- Primary: Hold the Tower.
- Primary: Keep the cells within thermal limits.
- Sub-objective: Coordinate allies.
- Sub-objective: Repair damaged feeds.
- Optional: Talk Strand down.
- Optional: Save the wounded.
- Optional: Preserve the coolant reserve.

## Locations

Bank room, charger bay, service stair, ridge line, gate.

## Characters

Rowan; Noor; Vask; Strand; Driftward defenders; Harrow crew or Choir guides; Warden assault (up to twelve).

## Items

Six cells; charger; coolant; coolant reserve (optional); breakers; medical supplies; ammunition.

## Puzzles and systems

The charge is a resource management problem under fire. Charging faster raises heat; venting heat slows charge; a damaged feed forces a reroute that costs minutes. The player cannot do everything, so allies matter.

## Threats

Three waves, escalating. Wave one: four troopers. Wave two: six troopers and a breacher. Wave three: Strand and four loyalists. Non-lethal resolution is possible if Vask is allied and Strand's resolve breaks.

## Choices

Charge fast or safe. Vent or push. Hold the bank room or fall back to the vault. Accept Strand's surrender or press the fight. Spend the coolant reserve or keep it.

## State changes

```text
BankCharge 0–130. ThermalDamage 0–100. TowerDamage 0–100. StrandState = Surrendered | Dead | Escaped. AllyLosses 0–6. ChargerState = COMPLETE.
```

## Gameplay beats

- Ramp: set charge rate; watch temperature and load.
- Wave one: a probe on the ridge; allies engage.
- Thermal event: a cell overheats; the player must vent or throttle.
- Wave two: a breach at the service stair; close combat in the bank room.
- Load balancing: reroute power around a damaged feed.
- Wave three: Strand's last push; a dialogue or a fight.
- Completion: the meter reaches target; the charger shuts down.

## Cinematic beats

- The first cell reaching full charge, its indicator shifting from amber to white.
- A coolant line bursting and the player's hand closing the valve.
- Strand lowering his weapon, or not.

## Continuity that must not break

The bank target is the frame demand: 110 − 10d QU for Plain, 140 − 10d QU for Disclosure or Disclosure with Handover. If the bank does not reach the target, M30 Part C fails at the power phase and the player receives a retry, not an ending. The charger cannot be restarted after M29.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M28 — The Ledger](Mission-M28-THE-LEDGER)
 · Next: [M30 — One Last Chance](Mission-M30-ONE-LAST-CHANCE)
