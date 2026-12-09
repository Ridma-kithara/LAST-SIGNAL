# M13 — VAULT 9

> **Act III — The Island Listens** · Canonical mission

## Purpose

Deliver the second component, establish its fragility, and show that the chain now requires other people's hands.

## Summary

Rowan infiltrates the Annex to reach Vault 9. She restores vault power, solves a mechanical lock and recovers Component B, the Final-Amplifier Tetrode, from a foam cradle. Isha arrives with a skiff team to take custody. A service log shows B was removed from the Tower chain after an unexplained overload. Isha carries B toward the Tideline Stash.

### Opening image

> The Annex at night. A perimeter fence, a guard tower, a service gate.

### Closing image

> Isha's skiff pulls away from the sea cave with B strapped in a shock frame. Rowan watches from the cliff. The component is no longer hers.

## Objectives

- Primary: Infiltrate the Annex.
- Primary: Restore Vault 9 power.
- Primary: Open the vault.
- Primary: Recover Component B.
- Primary: Hand B to Isha.
- Sub-objective: Avoid the patrol sweep.
- Sub-objective: Read the service log.
- Optional: Disable the Annex Mast.
- Optional: Recover the vault manifest.

## Locations

Annex perimeter; service gate; power house; Vault 9; sea cave; cliff path.

## Characters

Rowan; Isha; Warden patrols (four); two Driftward porters.

## Items

Component B; shock frame; vault manifest; service log; Lantern Page B.

## Puzzles and systems

The vault lock has three dials and a physical tell: the second dial clicks differently at the correct number. The power restoration must be sequenced to avoid a short. Carrying B while crouching or climbing risks damage; a damage meter appears.

## Threats

Four Warden troopers on rotation, one dog. Stealth is strongly encouraged. Combat risks B. A scripted patrol passes the vault corridor at 90 seconds.

## Choices

Disable the Annex Mast (d + 1, alert +15) or leave it. Read the service log (foreshadows the 1998 incident) or skip it. Carry B personally to the sea cave (slower, safer) or let the porters take it at the vault (faster, risk of damage).

## State changes

```text
ComponentB_Recovered = true. B_Custody = Isha. B_Damage = 0–100 (affects M26 installation if damaged). ReadServiceLog = true. d += 1 if Annex Mast disabled.
```

## Gameplay beats

- Perimeter infiltration: fence, gate, guard tower; stealth or distraction.
- Power restoration: a generator, two breakers, a cable run.
- Vault lock: a mechanical combination lock with a physical tell.
- B recovery: unbolt the cradle, disconnect the shock frame, lift with two hands.
- Carry: B is fragile; the player must walk slowly and avoid bumps.
- Handoff: Isha's team takes B at the sea cave.
- Service log: a short read before the handoff.

## Cinematic beats

- Vault 9 opening: a dark room, a single cradle lit by a emergency strip.
- The handoff: Isha takes the shock frame; Rowan's hands are empty.
- The skiff leaving: the sea cave mouth, the engine echo.

## Continuity that must not break

B is fragile and must be carried carefully. Isha takes custody. The service log connects B to the 1998 Coringa event and the overload. B is not installed until M26.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M12 — The Faraday Pouch](Mission-M12-THE-FARADAY-POUCH)
 · Next: [M14 — The Quiet Wardens](Mission-M14-THE-QUIET-WARDENS)
