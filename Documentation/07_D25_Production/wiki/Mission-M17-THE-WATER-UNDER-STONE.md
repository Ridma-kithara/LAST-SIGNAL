# M17 — THE WATER UNDER STONE

> **Act III — The Island Listens** · Canonical mission

## Purpose

Reveal the Throat's fragility and recover the Gallery Page. Deepen the Safe/Sealed foreshadowing.

## Summary

Rowan discovers an old route connecting the Hollows to the Meridian trade passage. A recent Warden team has disturbed the chamber. She navigates a cave traversal puzzle, manages light and sound, recovers the Gallery Page and escapes a rising-water event. A carved record describes the Throat as fragile, not divine: too much force can close it.

### Opening image

> The lower passage descends into darkness. Water drips. A Warden boot print is fresh in the mud.

### Closing image

> Rowan climbs out of the rising water with the page in a waterproof sleeve. The carved record is photographed on Tidewatch. The Cantor's voice on the radio: "You have it. Come up. The water is angry."

## Objectives

- Primary: Enter the lower passage.
- Primary: Recover the Gallery Page.
- Primary: Escape the rising water.
- Sub-objective: Read the carved record.
- Sub-objective: Avoid the Warden survey team.
- Optional: Recover Rusk's instrument.
- Optional: Map the trade passage.

## Locations

Lower passage; survey chamber; carved wall; flooded crawl; trade passage junction.

## Characters

Rowan; three Warden survey troopers; the Cantor on radio.

## Items

Gallery Page; survey case; Rusk's instrument (optional); waterproof sleeve; carved record photograph.

## Puzzles and systems

The water rises in stages; the player must choose between the page and the instrument, or find a third route. The carved record is in a chamber that floods first.

## Threats

Three Warden survey troopers. They are not expecting combat and can be avoided. Fighting them risks the page.

## Choices

Take the page first (alliance) or the instrument first (Rusk's evidence). Save the Warden trooper trapped by the water (Choir trust/Rowan character) or leave him. Both choices have later dialogue consequences.

## State changes

```text
HasGalleryPage = true. SavedWarden = true | false. HasRuskInstrument = true | false. KnowsThroatFragile = true. ChoirTrust += 15 if the page is returned.
```

## Gameplay beats

- Descent: narrow crawl, ladder, slippery rock.
- Warden survey team: three troopers with lights and a survey rig; stealth or fight.
- Gallery Page: in a survey case, guarded.
- Carved record: a wall inscription, translated by Tidewatch.
- Rising water: a sluice gate opens; the passage floods.
- Escape: climb, swim, squeeze.

## Cinematic beats

- The carved record: the camera traces the words with a light.
- The water hits: a wall of white, the sound dropping out.
- The escape: Rowan's hand breaking the surface.

## Continuity that must not break

The Throat is fragile. The Counterweight is the "hand" that closes it. The trade passage connects to the Annex. Rusk's instrument is optional evidence for M28.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M16 — The Cantor'S Terms](Mission-M16-THE-CANTOR-S-TERMS)
 · Next: [M18 — The Coupling Niche](Mission-M18-THE-COUPLING-NICHE)
