# M6 — THE FIRST RELAY

> **Act I — Survive** · Canonical mission

## Purpose

Prove the silence is deliberate, unlock the wider island map, and close Act I on a note of sabotage.

## Summary

A local Driftward relay can receive but not transmit. Rowan climbs the ridge to inspect it and finds the cable cut cleanly, not torn by weather. She splices it, aligns the antenna and survives a Warden search. The relay picks up a burst containing the words "quiet window" and a timestamp. The island is being deliberately silenced.

### Opening image

> Pre-dawn. The relay hut is a small concrete box on the ridge, its antenna bent.

### Closing image

> The relay hums. A burst decodes on Tidewatch: "QUIET WINDOW 04:10–07:40." Rowan looks north toward the tower. The act card appears: ACT II — MAP THE SILENCE.

## Objectives

- Primary: Climb to the relay.
- Primary: Repair the cable splice.
- Primary: Align the antenna.
- Primary: Survive the Warden search.
- Sub-objective: Decode the burst.
- Optional: Recover the relay's maintenance log.
- Optional: Send a test transmission.

## Locations

Tideline ridge; relay hut; culvert; antenna platform; Warden search line.

## Characters

Rowan; Isha (radio support); Warden search team (two troopers, one drone).

## Items

Cable splice kit, weatherproof tape, antenna clamp, relay log, signal decoder.

## Puzzles and systems

The splice must be weatherproofed before power is restored; a bad splice arcs and reveals the position. The antenna must be aligned within five degrees; Tidewatch gives a bearing, but the player must sight along the boom.

## Threats

A Warden search team. The player can hide, distract or fight. Fighting is survivable but raises alert by 25 and risks Isha's route.

## Choices

Send a test signal (unlocks a partial map immediately, raises Warden alert by 20) or stay silent (map arrives later, alert unchanged). Hide in the hut (risky if the drone scans) or the culvert (cold, wet, safer).

## State changes

```text
SentTestSignal = true | false. WardenAlert += 20 if test signal or 10 if the drone scans the hut. HasRelayLog = true. MapUnlocked = true either way by the end of the mission.
```

## Gameplay beats

- Ridge climb: wind, loose rock, a fixed rope.
- Relay inspection: first-person cable tracing.
- Splice puzzle: three wires, correct order, weatherproofing.
- Antenna alignment: use Tidewatch bearing and a visual sight.
- Warden search: searchlights, a drone, two troopers; hide in the hut, the culvert or the rocks.
- Burst decode: a short signal-analysis interface.
- Choice: send a test signal or stay silent.

## Cinematic beats

- The clean cut: a close-up of the cable, the copper bright against the black insulation.
- The searchlight sweep: the beam passes over the hut's window; Rowan's breath fogs the glass.
- The burst: the Tidewatch screen resolves into letters.

## Continuity that must not break

The relay is a local Driftward relay, not one of the seven Array masts. The term "quiet window" is now known to the player. The Warden Corps knows someone is using the relay. Act II begins. End of M1–M6

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M5 — The People Of Tideline](Mission-M5-THE-PEOPLE-OF-TIDELINE)
 · Next: [M7 — The Cutter](Mission-M7-THE-CUTTER)
