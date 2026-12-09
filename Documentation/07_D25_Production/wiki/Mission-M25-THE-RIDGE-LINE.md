# M25 — THE RIDGE LINE

> **Act IV — Who Controls the Signal** · Canonical mission

## Purpose

Move the cells to the Tower and convert faction trust into visible manpower. Force the Switchyard decision that shapes M29's power budget.

## Summary

Six cells, two components already forward, and one ridge between the harbor and the Tower. The route is exposed and the cells are heavy. Whoever trusts Rowan sends hands: Driftward porters, Harrow crew with a sledge, or Choir guides who know the wind shelters. At the Switchyard, Rowan can route the Ridge Line's power to the Tower charger, to the masts, or cut it entirely. The choice determines how much charge M29 can draw and whether the masts remain available for Oversight.

### Opening image

> The Switchyard at midday: transformers, warning paint, a hum you can feel in your teeth.

### Closing image

> The cells are on the Tower road. The Switchyard is set. The ally contingent is committed or absent.

## Objectives

- Primary: Move the six cells across the ridge.
- Primary: Reach the Switchyard.
- Primary: Set the power route.
- Sub-objective: Keep the cells upright.
- Sub-objective: Avoid the Warden patrol.
- Optional: Recruit the Choir guides.
- Optional: Recruit Harrow crew.
- Optional: Secure the wind shelters.
- Optional: Disable the Ridge Mast.

## Locations

Ridge Line, wind shelters, service road, Switchyard, Tower road.

## Characters

Rowan; Isha; Nuwan; ally contingent (variable); Warden patrol (four).

## Items

Six cells; carts; tarpaulin; breaker keys; route markers.

## Puzzles and systems

The Switchyard has three feeds and two outputs; the player must choose which output receives power. A wrong setting trips the breaker and costs ten minutes of M29 charge time.

## Threats

A four-person patrol with a truck. Avoidance is possible. A fight risks the cells; a cell breach is a mission failure state that resets to the last checkpoint.

## Choices

Route power to the charger, the masts, or cut it. Recruit which faction. Push through the patrol or wait. Abandon a cart frame to save time, redistributing its cells by hand.

## State changes

```text
SwitchyardRoute = Charger | Masts | Cut. AllyContingent = Driftward | Harrow | Choir | None. CellsAtTower = true. M29_ChargeBonus +0 / +10 / −10 minutes. d += 1 if the Ridge Mast is disabled.
```

## Gameplay beats

- Loading: six cells, two per cart, three carts.
- Ridge traverse: wind, narrow ledges, a washed-out section.
- Patrol: a Warden truck on the service road; hide, divert or ambush.
- Switchyard: three breaker settings, each with a consequence.
- Escort: the ally contingent holds a section of the route while Rowan moves the last cart.
- Arrival: the Tower road, the cells intact.

## Cinematic beats

- The cells crossing the ridge in a line, tarpaulin snapping.
- The Switchyard breakers closing, the hum changing pitch.
- The ally contingent forming a chain of hands up the last slope.

## Continuity that must not break

The six cells reach the Tower in this mission. No one carries more than one cell on foot: the carts carry two each, and the last slope is a hand-to-hand chain. The Switchyard route persists into M29 and M30. Masts left powered remain available for the Standing Watch ending. Cutting power to the masts makes Oversight impossible. End of M19–M25

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M24 — The Ash Trail](Mission-M24-THE-ASH-TRAIL)
 · Next: [M26 — The Reunion](Mission-M26-THE-REUNION)
