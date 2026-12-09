# M10 — THE HARD PULSE

> **Act II — Map the Silence** · Canonical mission

## Purpose

Turn the interference into a timetable and connect Maren's flight to the quiet-window system. This is the act's evidentiary turn.

## Summary

A scheduled power pulse threatens to overload the route. Rowan enters the control annex, decodes a timing chart, bypasses a locked cabinet and copies the Hard Pulse schedule to Tidewatch. In the same cabinet she finds the flight and schedule records for Northway Survey 7: two diversion requests, an approved northern lane, and a cargo manifest that does not match the survey contract.

### Opening image

> The annex is a single-storey concrete building with a dead generator and a live emergency light.

### Closing image

> Tidewatch displays the pulse schedule: four windows a day. Rowan opens the flight record. The camera holds on the Northway Survey 7 line, then on Maren's signature.

## Objectives

- Primary: Enter the control annex.
- Primary: Decode the timing chart.
- Primary: Bypass the locked cabinet.
- Primary: Copy the Hard Pulse schedule.
- Sub-objective: Evade the Warden sweep.
- Optional: Copy the flight records.
- Optional: Restore the annex lights.

## Locations

Dam control annex: chart room, records room, roof, generator shed.

## Characters

Rowan; Warden sweep (three troopers); Maren (records).

## Items

Hard Pulse schedule; flight records; cabinet code; Tidewatch copy.

## Puzzles and systems

The code is derived from the chart's peak times, not a random number. The player can find it by reading the chart or by searching the desk for a note.

## Threats

A three-person Warden sweep. The player can hide, distract or fight. A Hard Pulse occurs during the mission, disabling radios and Tidewatch for 40 seconds; the player must navigate without the HUD.

## Choices

Copy the flight records (evidence, risk of detection) or leave them (safer, less evidence). The records are not required for the ending, but they change the M28 Ledger scene and Maren's epilogue.

## State changes

```text
HasHardPulseSchedule = true. HasFlightRecords = true | false. WardenAlert += 10 if detected. MarenRecordKnown = true.
```

## Gameplay beats

- Annex approach: a Warden sweep is moving through the building.
- Timing chart: a wall chart with coloured bands; the player photographs it with Tidewatch.
- Cabinet lock: a simple three-digit code derived from the chart.
- Flight records: a folder in the cabinet, including Maren's diversion requests.
- Escape: the sweep returns; hide in the records room or the roof.
- Download: a short progress bar under threat.

## Cinematic beats

- The Hard Pulse hits: lights die, Tidewatch blanks, the world goes silent except for a low hum.
- The flight record: a close-up of Maren's handwriting and Ostrander's signature.

## Continuity that must not break

Decision 3: this mission provides the flight and schedule records that ground Maren's route. The later confirmation is the M28 Ledger entry. The Hard Pulse schedule is required for safe passage through pulse zones and for M29 timing.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M9 — The Silverfall Spillway](Mission-M9-THE-SILVERFALL-SPILLWAY)
 · Next: [M11 — The Flooded Ward](Mission-M11-THE-FLOODED-WARD)
