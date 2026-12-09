# M12 — THE FARADAY POUCH

> **Act II — Map the Silence** · Canonical mission

## Purpose

Give the player protection against the Hard Pulse and confirm that the Silence Field is powered and directional. This is the story's midpoint.

## Summary

Rowan enters the laboratory block and finds a Faraday pouch in a shielded cabinet. A lab note explains that the field is selective, powered and directional — not an island-wide natural phenomenon. Rowan tests the pouch against a pulse source, triggers a security lockdown and escapes.

### Opening image

> The lab is dark, humid and full of broken fume hoods. A single cabinet has power.

### Closing image

> Rowan is outside, in rain, with the pouch dry and the lab note sealed inside her jacket. The Warden lockdown klaxon fades behind her. Act III is close.

## Objectives

- Primary: Enter the laboratory.
- Primary: Open the shielded cabinet.
- Primary: Recover the Faraday pouch.
- Primary: Test the pouch against a pulse source.
- Primary: Escape the lockdown.
- Sub-objective: Read the lab note.
- Optional: Recover the emitter schematic.
- Optional: Wipe the security log.

## Locations

Laboratory block: foyer, main lab, shielded cabinet room, pulse test chamber, service tunnel.

## Characters

Rowan; Warden lockdown voice; no named characters.

## Items

Faraday pouch; lab note; emitter schematic; security keycard; Tidewatch.

## Puzzles and systems

The cabinet must be grounded before it is opened, or the pouch is damaged. The pulse test must be run at low power; a high-power test destroys Tidewatch.

## Threats

No infantry. The lockdown is the enemy: sealed doors, gas vents, a countdown. A Warden response team arrives after 90 seconds; the player must be gone.

## Choices

Wipe the security log (delays Warden response, but destroys evidence of who was in the lab) or leave it (faster escape, more evidence). Take the emitter schematic (helps M28 and M30) or leave it.

## State changes

```text
HasFaradayPouch = true. KnowsFieldIsPowered = true. HasEmitterSchematic = true | false. WardenAlert += 20 if the log is not wiped.
```

## Gameplay beats

- Lab access: a keycard, a manual override or a vent.
- Cabinet: a magnetic lock, a grounding strap, a delicate procedure.
- Pouch test: place Tidewatch inside, trigger a low pulse, observe.
- Lab note: a short read, with the key sentence highlighted.
- Lockdown: doors seal, lights turn red, a countdown starts.
- Escape: vent, roof or service tunnel.

## Cinematic beats

- The pulse test: the world distorts, Tidewatch survives inside the pouch.
- The lockdown: red light, sealing doors, the countdown.
- The escape: Rowan slides under a closing door.

## Continuity that must not break

The Faraday pouch protects Tidewatch and Rowan in designated Hard Pulse zones. The field is powered and directional. The Annex lab is the source of the technical understanding that Noor later confirms. End of M7–M12

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M11 — The Flooded Ward](Mission-M11-THE-FLOODED-WARD)
 · Next: [M13 — Vault 9](Mission-M13-VAULT-9)
