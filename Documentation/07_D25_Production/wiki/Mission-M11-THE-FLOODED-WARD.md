# M11 — THE FLOODED WARD

> **Act II — Map the Silence** · Canonical mission

## Purpose

Make Noor's presence concrete. Show the human cost of the station's secrecy and give the player a reason to enter the Annex proper.

## Summary

Rowan searches a partially flooded medical wing for supplies and finds signs that survivors were detained there. She restores emergency lighting, gathers medicine and opens a sealed patient archive. A patient log refers to a marine geophysicist transferred to Lumen two years earlier. The initials are N.H.

### Opening image

> The medical wing is knee-deep in black water. Wheelchairs, beds and filing cabinets float or lean.

### Closing image

> Rowan holds a wet patient file. The name is redacted, but the initials and the transfer date match Noor. The objective "Find a way into the Annex" appears.

## Objectives

- Primary: Enter the medical wing.
- Primary: Restore emergency lighting.
- Primary: Gather medicine for Driftward.
- Primary: Open the patient archive.
- Sub-objective: Drain the ward.
- Optional: Recover the ward log, which carries Rusk's 1997 objection.
- Optional: Find the children's ward.

## Locations

Medical wing: reception, ward, operating room, archive, children's ward, service corridor.

## Characters

Rowan; Miri on radio.

## Items

Medicine, bandages, antiseptic, patient file, ward log (with Rusk's 1997 objection), transfer order.

## Puzzles and systems

The archive door is pressure-sealed; the player must equalise pressure by opening a small valve, which takes time and raises the water level.

## Threats

None. The water is the threat. A corpse in the ward is a quiet horror beat, not a jump scare.

## Choices

Take the medicine (helps Driftward, raises trust) or leave it for the Annex survivors (no survivors, but the choice reveals character). Open the children's ward (a difficult scene, optional) or skip it.

## State changes

```text
HasMedicine = true. KnowsNoorAtLumen = true. SawChildrensWard = true affects Rowan's dialogue in M26 and M28.
```

## Gameplay beats

- Wading: slow movement, obscured water, submerged obstacles.
- Lighting: a fuse box, two breakers, a flooded corridor.
- Medicine: three cabinets, one locked, one floating.
- Archive: a sealed door with a pressure lock.
- Patient log: a file, a photograph, a transfer order.
- Exit: the water rises; the player must leave before the corridor floods.

## Cinematic beats

- The emergency lights flicker on, revealing the ward.
- The archive door opens on a room full of files, not people.
- The transfer order: Noor's initials, a date, a signature.

## Continuity that must not break

Noor was transferred to Lumen two years ago. The Annex was used to detain people. The patient archive is in the Annex, not Lumen. The ward log is the first appearance of Dr. Emilia Rusk as a name: her 1997 objection to the test schedule, annotated and ignored. She is not present and not alive; the log is a document. Her instrument and final log follow in M17.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M10 — The Hard Pulse](Mission-M10-THE-HARD-PULSE)
 · Next: [M12 — The Faraday Pouch](Mission-M12-THE-FARADAY-POUCH)
