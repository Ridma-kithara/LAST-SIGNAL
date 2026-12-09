# M27 — THE MAST HEAD

> **Act IV — Who Controls the Signal** · Canonical mission

## Purpose

Install the final component and make the mast count a deliberate choice. Every mast the player disables lowers the burst demand, narrows the array's ability to absorb it, and changes which endings remain possible.

## Summary

D is the Mast Coupling Assembly: the part that ties the Tower to the seven masts and turns seven separate voices into one. Rowan climbs the tower in rising wind, hauls D up the last ladder and seats it at the mast head. With the coupling live, the tuning room can address each mast individually. Noor talks her through the coupling alignment while Vask reports Warden movement on the ridge. The player may disable masts from the tuning room: each one reduces the burst demand by 10 QU and raises Warden alert, but worsens the outcome tier; disabling at least one brings the disclosure frame inside the bank's delivery envelope.

### Opening image

> The mast head at dusk: lattice, insulators, a wind that makes the whole tower sing.

### Closing image

> The coupling is seated. The tuning room shows seven feeds, some live, some dark. The Quiet Limit gauge has a new number.

## Objectives

- Primary: Climb to the mast head.
- Primary: Install Component D.
- Primary: Couple the seven mast feeds.
- Sub-objective: Survive the wind.
- Sub-objective: Avoid the Warden patrol on the ridge.
- Optional: Disable individual masts.
- Optional: Read the tower's test log.
- Optional: Recover the original callsign plate.

## Locations

Tower base, service lift, mast head, tuning room, ridge approach.

## Characters

Rowan; Noor on radio; Vask on radio; four Warden troopers at the base.

## Items

Component D; coupling collar; torque tool; mast feed keys; test log; callsign plate.

## Puzzles and systems

The coupling alignment requires all seven feeds to be seated before the sweep, even if some masts are later disabled. A feed left loose produces a standing wave that damages D and costs a repair step.

## Threats

A four-person patrol at the base. They do not climb unless alerted. A fight at the base is survivable but raises alert by 25 and follows into M29.

## Choices

How many masts to disable (0–7). Which ones (Ridge and Lumen are guarded; Greenroof and Harbor are easier). Whether to tell Noor the real reason for disabling them.

## State changes

```text
ComponentD_Installed = true. MastsRemaining = 7 − d. QuietLimit_Plain = 110 − 10d. QuietLimit_Disclosure = 140 − 10d. WardenAlert +5 per mast disabled. d is now final.
```

## Gameplay beats

- Climb: ladders, catwalks, a lift that stops two-thirds up.
- Mast head: seat D, torque the coupling collar, connect seven feeds.
- Coupling test: a sweep that shows each mast's response.
- Tuning room: per-mast disable controls, each with a confirmation.
- Warden pressure: a patrol reaches the base; the player must finish before it climbs.
- Descent: the wind rises; a cable snaps and must be avoided.

## Cinematic beats

- D rising through the tower on a hoist, swinging in the wind.
- The coupling seating with a deep mechanical clunk that the tower answers.
- The tuning room lighting seven feeds one by one, then the player's hand on the first switch.

## Continuity that must not break

D is installed permanently. The mast count is locked after this mission. d determines the Quiet Limit, the outcome tier and which endings are legal. Disabling a mast is irreversible.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M26 — The Reunion](Mission-M26-THE-REUNION)
 · Next: [M28 — The Ledger](Mission-M28-THE-LEDGER)
