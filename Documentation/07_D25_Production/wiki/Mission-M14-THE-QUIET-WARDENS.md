# M14 — THE QUIET WARDENS

> **Act III — The Island Listens** · Canonical mission

## Purpose

Reveal the Warden Corps' operational role in the cover-up and open the route to the Hollows.

## Summary

Rowan intercepts a Warden patrol carrying a route order that contradicts the official evacuation story. The order directs patrols to keep civilians away from the Hollows during scheduled quiet windows. Rowan can steal or copy the order, avoid or confront the patrol, and escape. The order includes a map of the eastern Hollows approach.

### Opening image

> The service road at dusk. A Warden truck is parked at a bend, its cab lit.

### Closing image

> Rowan has the order (or a copy) and the Hollows approach on Tidewatch. A Warden radio call names her: "The survivor is on the service road." The hunt is now personal.

## Objectives

- Primary: Observe the patrol.
- Primary: Obtain the route order.
- Primary: Escape the service road.
- Sub-objective: Copy the order without being seen.
- Sub-objective: Learn the Hollows approach.
- Optional: Sabotage the truck.
- Optional: Disable the Annex Mast (if not already).

## Locations

Annex service road; truck; culvert; tree line; eastern Hollows approach.

## Characters

Rowan; three Warden troopers; Strand (radio); Vask (radio).

## Items

Route order; Hollows map; truck keys (optional); Warden radio (optional).

## Puzzles and systems

The order is in the truck cab, which is locked and alarmed. The player can pickpocket it from the patrol leader, copy it through the window, or lure the leader away. Each has a different risk.

## Threats

Three Warden troopers. The player can avoid them entirely with patience. A chase sequence triggers if the theft is noticed.

## Choices

Steal the order (more evidence, higher alert) or copy it (safer, same information). Confront the patrol (combat, high alert) or evade. Sabotage the truck (slows pursuit, raises alert).

## State changes

```text
HasRouteOrder = true. WardenAlert += 20 if detected. HollowsApproachUnlocked = true. StrandKnowsRowan = true.
```

## Gameplay beats

- Approach: use the culvert and the tree line.
- Observation: listen to the patrol's conversation, mark their loop.
- Theft or copy: pickpocket the order, photograph it, or take it from the truck.
- Escape: the patrol notices; a short chase or stealth sequence.
- Radio call: Strand and Vask argue about the response.

## Cinematic beats

- The order in close-up: "Civilians are to be denied access to the Hollows during all scheduled windows."
- The chase: a truck's headlights sweeping the trees.
- Strand's first direct radio address to Rowan: "This is Captain Strand. You are on a restricted road. Stop moving."

## Continuity that must not break

The Warden Corps knows civilians are kept away from the Hollows during quiet windows. Strand is now personally aware of Rowan. The eastern Hollows approach is unlocked.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M13 — Vault 9](Mission-M13-VAULT-9)
 · Next: [M15 — The Listeners' Path](Mission-M15-THE-LISTENERS-PATH)
