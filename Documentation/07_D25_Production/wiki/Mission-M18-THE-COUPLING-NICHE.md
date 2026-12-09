# M18 — THE COUPLING NICHE

> **Act III — The Island Listens** · Canonical mission

## Purpose

Deliver Component C, close Act III, and make the Quiet Limit warning explicit in Noor's voice.

## Summary

Rowan recovers Component C, the Coupling Assembly, from a concealed niche and carries it to the Tideline Stash. The niche is protected by an acoustic alignment puzzle. Lantern Page C reads: "The Throat has a limit." A small speaker in the niche triggers Noor's recorded voice: "Don't shout, Rowan."

### Opening image

> The trade passage is a dry, narrow corridor with Meridian-era rails and a sealed niche.

### Closing image

> Rowan reaches the Tideline Stash and sets C down in its shielded bay. The chain UI shows A installed, B with Isha, C at the stash, D unknown. Act IV begins.

## Objectives

- Primary: Reach the coupling niche.
- Primary: Solve the acoustic alignment.
- Primary: Recover Component C.
- Primary: Carry C to the Tideline Stash.
- Sub-objective: Recover Lantern Page C.
- Sub-objective: Avoid carrying another component.
- Optional: Trigger Noor's recording.
- Optional: Map the trade passage exit.

## Locations

Trade passage; coupling niche; rail junction; Tideline Stash.

## Characters

Rowan; Noor (recording); Nuwan on radio; Choir guide (if allied).

## Items

Component C; Lantern Page C; coupling harness; resonance pins; handcar (optional).

## Puzzles and systems

The acoustic alignment requires the player to tap each pin and match a beat frequency. A wrong setting produces a loud resonance that alerts the Choir or triggers a rockfall.

## Threats

None mandatory. A Warden patrol passes the trade passage exit; the player can hide C and wait.

## Choices

Trigger the recording (emotional, lore) or leave it (faster, avoids the noise). Carry C personally (Noor's Rule, safe) or use the handcar (faster, risk of damage). The handcar is a valid but noisy choice.

## State changes

```text
ComponentC_Recovered = true. C_Custody = Rowan. C_Damage = 0–100. HeardNoorRecording = true. KnowsQuietLimit = true. Act IV begins.
```

## Gameplay beats

- Trade passage traversal: rails, collapsed sections, a handcar.
- Niche alignment: three resonance pins must be set to the correct depth by sound.
- C recovery: unbolt the coupling, disconnect the phase lines, lift with a harness.
- Recording: a proximity trigger plays Noor's voice.
- Carry: C is heavy; the player must manage stamina and avoid noise.
- Stash arrival: place C in the shielded bay.

## Cinematic beats

- The niche opening: dust, a foam cradle, the coupling assembly.
- Noor's voice: the camera holds on Rowan's face, not the speaker.
- The stash: C settles into the bay; the chain UI updates.

## Continuity that must not break

C is with Rowan at the Tideline Stash. Noor's recording is a recording, not a live call. C is not installed until M26. The chain now has A installed, B with Isha, C with Rowan, D unknown. End of M13–M18

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M17 — The Water Under Stone](Mission-M17-THE-WATER-UNDER-STONE)
 · Next: [M19 — The Dry Dock](Mission-M19-THE-DRY-DOCK)
