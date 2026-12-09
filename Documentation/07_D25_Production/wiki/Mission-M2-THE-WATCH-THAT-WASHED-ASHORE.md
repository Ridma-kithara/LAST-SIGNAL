# M2 — THE WATCH THAT WASHED ASHORE

> **Act I — Survive** · Canonical mission

## Purpose

Give Rowan Tidewatch, confirm Maren's death, and plant the first hard evidence that the crash was connected to something on the island. Establish the cargo pod and Noor's letter.

## Summary

At dawn Rowan returns to the wreck. The tide has shifted the fuselage. She bypasses a fuse to power the cockpit recorder, hears Maren's last two minutes, and finds his body still strapped in the pilot seat. In the tail section she finds a cargo pod that does not belong to the survey company: Harrow Salvage markings, an unlisted manifest, and a sealed packet addressed to her in Noor's handwriting. Tidewatch, the aircraft's rugged field terminal, survives in a shock case. Its first scan shows a repeating interference pattern from inland.

### Opening image

> Dawn. The wreck is half-buried. Rowan approaches from the dune, favouring her ribs. The sea is calm, which makes the scene worse.

### Closing image

> Rowan sits on the tail with the letter unopened, Tidewatch in her lap. The device chirps: a repeating pattern, eleven seconds on, four seconds off. The objective "Follow the interference" appears.

## Objectives

- Primary: Return to the wreck.
- Primary: Recover Tidewatch.
- Primary: Recover Maren's flight log.
- Primary: Open the cargo pod.
- Sub-objective: Power the cockpit recorder.
- Sub-objective: Recover the emergency beacon for spare parts.
- Optional: Recover the aircraft's first-aid kit.

## Locations

Cockpit; rear cabin; tail section; cargo pod; tidal rocks.

## Characters

Rowan; Maren (recording and body); Harrow Salvage implied by the pod.

## Items

Tidewatch; flight log; cargo manifest; Noor's letter; microcassette; fuse; spare battery; first-aid kit.

## Puzzles and systems

Fuse bypass; antenna alignment; tide timing (the tail is accessible for a limited window before the tide returns).

## Threats

None. A Warden drone passes overhead at the end of the mission; the player must stay still or be scanned. Being scanned raises Warden alert by 10 but does not fail the mission.

## Choices

Open the letter immediately or wait until shelter. Opening it immediately gives a short dialogue beat and a stamina penalty (Rowan stops moving); waiting gives the same information at M3 with a different tone.

## State changes

```text
M2_LetterRead = Now | Later. WardenAlert += 10 if scanned. HasCargoManifest = true.
```

## Gameplay beats

- Wreck navigation: crouch, climb, first-person inspection.
- Fuse bypass: a simple three-node circuit; wrong connections blow a fuse and cost a spare.
- Cockpit recording: audio plays while the player can look around; no control is taken away.
- Body discovery: a quiet beat with no prompt except "Stay" or "Leave".
- Cargo pod: pry the latch, inspect the manifest, take the packet.
- Tidewatch boot: a short diagnostic sequence; the player aligns the antenna by rotating the device.

## Cinematic beats

- The cockpit recording: 90 seconds, no cutaways, the player free to look.
- The body: a 10-second held shot. Rowan's hand on the seat frame, not on him.
- The letter: close-up, Noor's handwriting, a water stain across the date.

## Continuity that must not break

Maren is dead. The cargo pod is Harrow property. Noor's letter is from 2024 and does not prove she is alive. Tidewatch works. The interference pattern originates inland, roughly north-northeast. Decision 3: the flight log records two diversion requests and an unlisted cargo pod; the full flight-path confirmation comes in M10 and M28.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M1 — Dead Air](Mission-M1-DEAD-AIR)
 · Next: [M3 — A Place To Breathe](Mission-M3-A-PLACE-TO-BREATHE)
