# M26 — THE REUNION

> **Act IV — Who Controls the Signal** · Canonical mission

## Purpose

Deliver the emotional centre of the campaign, install two components, run the diagnostic that proves the bank can stay at zero, and let Noor tell Rowan what Maren was carrying.

## Summary

Rowan enters Lumen through the service funicular or the trade passage. The station is warm, lit and wrong: a research facility running on habit with six staff and a machine that has been waiting. Noor is in the Resonance Lab, thinner, angrier and entirely alive. She does not embrace Rowan. She checks her hands for tremors, then checks the components. C had arrived at dawn on a Driftward cart, Noor says, brought by Nuwan himself because he would not hand it to anyone else, and it was waiting under seal. B came up the service road two hours later with Isha's skiff team, under canvas, on a shock frame. Both go in: B into the transmitter hall, C into the coupling vault. Noor refuses to charge the bank. Instead she runs a diagnostic: thirteen QU drawn from the dam's service feed through an isolated loop and a dummy load, with the charger physically off and the bank at zero. The measurement tells her how the coupling will behave under load without committing a single joule to the cells. While the diagnostic runs, she talks about Maren.

### Opening image

> The lab door opening on a woman standing at a bench with her back to the door, soldering something small.

### Closing image

> The diagnostic completes. Thirteen QU spent, bank at zero, charger off. Noor sits down for the first time. "He was carrying the ledger, Rowan. That's what was in the pod."

## Objectives

- Primary: Reach Noor.
- Primary: Install Component B.
- Primary: Install Component C.
- Primary: Run the coupling diagnostic.
- Sub-objective: Keep the bank at zero.
- Sub-objective: Keep the charger off.
- Optional: Read Noor's lab notes.
- Optional: Repair the funicular.
- Optional: Recover the hidden Retune Model copy.
- Optional: Ask Noor about the transfer order.

## Locations

Lumen Station: funicular, Resonance Lab, transmitter hall (Tower), coupling vault (Tower), dormitory, records vault door.

## Characters

Rowan; Noor; Ostrander on the radio; Vask on the radio; three Meridian technicians in the background.

## Items

Component B; Component C; dummy load; service feed cable; isolation switch; Noor's lab notes; Retune Model copy.

## Puzzles and systems

The diagnostic is a sequence puzzle with a hard constraint: the bank isolation must be verified before the sweep, and the charger breaker must be physically open, not just switched off at the console. A player who skips the physical check gets a warning, then a failed sweep that costs time but not safety.

## Threats

Two Warden patrols outside the station. Inside, none. The station is a dialogue and puzzle space until M30.

## Choices

Embrace Noor, confront her, or stay professional. Trust her with the Retune Model or keep it. Run the diagnostic immediately or talk first. Tell her about Maren's recording or keep it.

## State changes

```text
NoorAlliance = true | false. DiagnosticComplete = true. BankCharge = 0. ChargerState = OFF. KnowsMarenTruth = true. B_Installed = true. C_Installed = true.
```

## Gameplay beats

- Entry: funicular or trade passage; Warden patrols on the station perimeter.
- Reunion: a long dialogue with Noor, branching on what Rowan knows.
- B installation: align the tetrode, seat the shock frame, connect the final amplifier. Damage from M13 raises the alignment difficulty.
- C installation: seat the coupling assembly, phase the lines, torque the collar. Damage from M18 adds a calibration step.
- Diagnostic: connect the service feed, attach the dummy load, isolate the bank, run the sweep.
- Maren's truth: Noor talks while the sweep runs; the player can listen or work.

## Cinematic beats

- The lab door, and Noor not turning around for three full seconds.
- B seating into the transmitter hall with a sound like a held breath released.
- The diagnostic sweep: the dummy load glowing dull red, the bank meter flat at zero.
- Noor sitting down, her hands finally still.

## Continuity that must not break

The diagnostic spends exactly 13 QU, drawn from the dam service feed through an isolated loop and dummy load. The bank remains at 0 QU. The charger is physically OFF and stays off until D12. B and C are installed and cannot be removed. Noor is alive, compromised and co-operative on her own terms. Maren was carrying a Ledger extract, not survey equipment.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M25 — The Ridge Line](Mission-M25-THE-RIDGE-LINE)
 · Next: [M27 — The Mast Head](Mission-M27-THE-MAST-HEAD)
