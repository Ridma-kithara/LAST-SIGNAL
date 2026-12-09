# M28 — THE LEDGER

> **Act IV — Who Controls the Signal** · Canonical mission

## Purpose

Commit. D12 is the point of no return: the charger is armed, the frame path is chosen, the Counterweight decision is made, and the quiet window closes behind the player.

## Summary

In the afternoon the island enters a scheduled quiet window. For twelve minutes the Hard Pulse is absent, the masts are stable and the band is clear enough to do work that cannot be done at any other time. Noor runs the pre-charge checklist. Rowan must arm the charger, select the frame path, decide whether to send anyone to the Listeners' Gallery, and confirm the departure plan. The window is real time. When it closes, the storm arrives and M29 begins.

### Opening image

> The tuning room in the afternoon. Seven feeds, one bank meter at zero, one charger breaker in the open position.

### Closing image

> The breaker closes. The bank begins to accept charge. The window shuts. Somewhere below, the first Warden flare goes up.

## Objectives

- Primary: Complete the pre-charge checklist.
- Primary: Arm the charger.
- Primary: Select the frame path.
- Primary: Commit the Counterweight decision.
- Sub-objective: Confirm the component chain.
- Sub-objective: Confirm the evidence chain, including whether a manifest copy was obtained under M20.1.
- Sub-objective: Confirm ally positions.
- Optional: Send a final message to the PSN.
- Optional: Brief the allies.
- Optional: Record a personal log.

## Locations

Tuning room, bank room, charger bay, Lumen comms room.

## Characters

Rowan; Noor; Vask on radio; Ostrander on radio; ally leaders on radio.

## Items

Charger breaker; frame console; Counterweight order; pre-charge checklist; bank meter.

## Puzzles and systems

The frame console enforces the rules: Disclosure is unavailable at d = 0 because its demand (140 QU) is larger than the bank's delivery envelope (130 QU); Handover is unavailable without Full Evidence. The player sees the gate and its reason, not a greyed-out button. Evidence check. The checklist has a fourth confirmation that reports the manifest state in plain words: original — Full Evidence eligible with the Ledger; verified bonded copy — Full Evidence eligible with the Ledger, original unclaimed; scan only — Partial Evidence, Open Channel unavailable; no qualifying evidence — Open Channel unavailable. If the player has no qualifying manifest evidence, the console offers the bonded-copy route one last time and states that the route closes with the window. If the player arms the charger without a qualifying original or verified copy, Handover stays unavailable for the rest of the campaign, and the console says so before the breaker closes. A copy that fails the bond, chain-of-custody or integrity check does not qualify.

## Threats

None. The window is protected by the storm, not by force.

## Choices

Frame path. Counterweight. Whether to send the final PSN message. Who holds which position.

## State changes

```text
FramePath = Plain | Disclosure | Handover. CounterweightOrdered = true | false. ChargerArmed = true. FinalPSNMessage = true | false. D12Complete = true.
```

## Gameplay beats

- Checklist: four confirmations, each a physical interaction in the room.
- Frame selection: a console choice between Plain, Disclosure and Disclosure with Handover, gated by evidence and mast count.
- Counterweight decision: send a team to the Gallery or leave it.
- Charger arming: close the breaker, verify the feed, start the ramp.
- Window close: the lights flicker; the storm hits; M29 loads.

## Cinematic beats

- The breaker closing: a heavy lever, a deep thunk, the bank meter twitching off zero for the first time.
- The window closing: the sky going the colour of a bruise.
- The first flare.

## Continuity that must not break

D12 is a separate twelve-minute gate, not part of the 486-minute campaign total. It occurs in the afternoon between M28 and M29, and ends as the light turns gold; M29 begins at dusk. The charger is armed here and cannot be disarmed without aborting the ending. Frame availability is enforced by the rules in §J.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M27 — The Mast Head](Mission-M27-THE-MAST-HEAD)
 · Next: [M29 — The Long Night](Mission-M29-THE-LONG-NIGHT)
