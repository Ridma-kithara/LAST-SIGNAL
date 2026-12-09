# M1 — DEAD AIR

> **Act I — Survive** · Canonical mission

## Purpose

Establish Rowan, her competence, her injury and her reason to move inland. Introduce the hybrid camera, the interaction grammar and the first mystery: a voice in the static and a tower light that answers.

## Summary

Northway Survey 7 comes down in a squall off the southwest coast. Rowan wakes in a flooding cockpit with broken ribs and a lacerated forearm. Maren, the pilot, gets her out and goes back for the beacon. The aircraft breaks apart. Rowan reaches the beach, treats her injuries and climbs to high ground, where she sees a light blink once on a distant tower. Her emergency beacon cannot acquire a channel. In the static she hears a fragment of a voice she thinks she knows.

### Opening image

> Black water, a seat harness, a voice saying her name. The camera is first-person, tilted, half-submerged. The player must find the harness release, surface, and look at Maren through a cracked canopy. The scene is disorienting but not chaotic: every interactive object glows faintly when looked at.

### Closing image

> Rowan sits in the lee of a dune with a space blanket, looking north. The tower light blinks once. Tidewatch is not yet in her possession. The objective "Find shelter before dark" appears. The screen fades on the sound of the beacon's flat tone.

## Objectives

- Primary: Escape the cockpit.
- Primary: Reach the beach.
- Primary: Treat the forearm wound and stabilise the ribs.
- Primary: Find shelter before nightfall.
- Sub-objective: Recover the emergency flare.
- Sub-objective: Recover the multitool from the seat pocket.
- Optional: Read the aircraft safety card (tutorial for inspection).

## Locations

Cockpit; fuselage; tail section; surf line; dune fishing hut; high ground overlook.

## Characters

Rowan. Maren, heard only. No faction present.

## Items

Multitool, emergency flare, space blanket, bandage, painkillers, two batteries, a water bottle, a waterproof matches tin.

## Puzzles and systems

The cockpit door is jammed; the player must wedge the flotation seat under the frame and pull the release. The puzzle has no fail state, only a slower solution.

## Threats

None. The sea and the cold are the antagonists. A rip current can carry the player offshore if they enter the water at high tide; the HUD warns with a colour shift and audio cue.

## Choices

Shelter in the fuselage (closer, drier, but the tide returns at 02:00) or the dune hut (farther, colder, but safe). Both are viable; the hut is the canonical first rest point.

## State changes

```text
M1_Shelter = Fuselage | Hut. The fuselage choice costs stamina at the start of M2 and adds a soaked-clothing exposure state. The hut choice grants a dry start.
```

## Gameplay beats

- First-person cockpit escape: release harness, find the door, use the flotation seat as a lever.
- Transition to third-person on the beach: movement, sprint, crouch, camera swap tutorial.
- Injury treatment: select bandage, apply, manage pain (screen edge vignette).
- Scavenging tutorial: three wreck nodes, each with a context prompt.
- Shelter choice: the flooded fuselage or the dune fishing hut.
- Nightfall: a short walk to high ground, the tower light, the radio fragment.

## Cinematic beats

- Opening crash: 45 seconds inside the cockpit, part of cinematic C01 (2:10 total), first-person, no cutaways.
- Maren's exit: he pushes Rowan toward the door and turns back. The camera holds on his hand on the frame.
- The tower light: a single blink, held for three seconds, then dark.

## Continuity that must not break

Rowan has broken ribs and a bandaged forearm for M2–M4. Maren is alive at the start and dead by M2. The tower light is visible from the coast on clear nights. The radio fragment is Noor's voice but is not identified until M22.

## Production status in D25

Runtime-checked in D25 and D25: the built player loads M1, shows the wound objective and the cockpit panel prompt. Full M1 branch not replayed end to end.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

 · Next: [M2 — The Watch That Washed Ashore](Mission-M2-THE-WATCH-THAT-WASHED-ASHORE)
