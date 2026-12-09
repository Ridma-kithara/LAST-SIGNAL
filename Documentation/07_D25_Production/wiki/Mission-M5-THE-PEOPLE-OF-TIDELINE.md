# M5 — THE PEOPLE OF TIDELINE

> **Act I — Survive** · Canonical mission

## Purpose

Establish the social hub, the missing-persons wall, and the cost of the island's silence. Earn Nuwan's trust and the camp map.

## Summary

Isha brings Rowan into Tideline. The camp is wary. Nuwan refuses to help until Rowan proves the crash was not followed by Warden patrols. Rowan repairs the water collector, brings medicine from the clinic stores and eats with the community. On the missing wall she sees Noor's photograph, dated two years ago. Nuwan admits the island has been "quiet" whenever ships disappear.

### Opening image

> The camp from the ridge: smoke, nets, a water tower, children watching from a doorway.

### Closing image

> Night. Nuwan spreads a hand-drawn map on the kitchen table. "You fix the relay on the ridge, you'll have your map. And maybe you'll have an answer."

## Objectives

- Primary: Gain entry to the camp.
- Primary: Repair the water collector.
- Primary: Bring medical supplies to Miri.
- Primary: Earn Nuwan's trust.
- Sub-objective: Attend the communal meal.
- Sub-objective: Examine the missing wall.
- Optional: Help Miri with a patient.
- Optional: Trade for a better water bottle.

## Locations

Tideline Camp: jetty, kitchen, clinic, water tower, missing wall, safehouse.

## Characters

Rowan; Nuwan; Isha; Miri; camp members (Bram, Sena, two children).

## Items

Filter mesh, valve seal, medicine, fresh water, cooked fish, camp map (after trust).

## Puzzles and systems

The water collector's pressure valve must be set before the filter is replaced, or the line bursts. The meal is a dialogue puzzle: the player must listen more than talk.

## Threats

None. A Warden patrol passes on the coast road at dusk; the camp goes dark and silent until it passes.

## Choices

Tell the truth about why Rowan came (searching for Noor) or repeat the survey-contract lie. Truth raises Nuwan's trust and unlocks a more honest M22; the lie gives immediate map access but risks exposure when Ostrander mentions Noor.

## State changes

```text
ToldTruthM5 = true | false affects Nuwan trust (+10 / −5) and M22 dialogue. HelpedMiri = true unlocks medical support in M29. ExaminedWall = true unlocks the Noor photo dialogue in M22.
```

## Gameplay beats

- Arrival and dialogue: Isha vouches for Rowan, conditionally.
- Camp tour: kitchen, clinic, water tower, missing wall.
- Water collector repair: pressure valve, filter mesh, seal.
- Medicine fetch: a short trip to the clinic stores, complicated by Miri's suspicion.
- Meal: dialogue hub with Nuwan, Miri, Isha and two unnamed camp members.
- Map negotiation: truth or lie.

## Cinematic beats

- The missing wall: a slow pan across photographs, names and dates. Noor's photo is fourth from the left.
- The meal: a warm, crowded table; the first time the game feels safe.
- The map: Nuwan's hands smoothing the paper, the island drawn in pencil.

## Continuity that must not break

Noor's photo is two years old. Nuwan knows Noor was working at Lumen but not what happened to her. The camp map shows the west coast, Greenroof, Silverfall and the ridge relay, but not Lumen or the Tower.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M4 — Footprints In The Salt](Mission-M4-FOOTPRINTS-IN-THE-SALT)
 · Next: [M6 — The First Relay](Mission-M6-THE-FIRST-RELAY)
