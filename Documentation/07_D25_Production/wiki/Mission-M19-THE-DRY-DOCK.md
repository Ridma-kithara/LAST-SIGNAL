# M19 — THE DRY DOCK

> **Act IV — Who Controls the Signal** · Canonical mission

## Purpose

Present the campaign's clearest faction fork: a fair deal or a clean heist. Establish the six cells as dead inventory that only Rowan values, and introduce Kestrel's debt, Hal's duplicate ledger and the moral shape of the Act IV economy.

## Summary

Rowan reaches Wreck Harbor with Isha's introduction, or alone if Driftward trust is low. The yard is loud, patched and working. Kestrel meets her at the dry dock, where six discharged cells sit in racks like empty bottles. Kestrel knows what they are and what they are worth to the Array; she also knows they are worth nothing to her until someone needs that exact cell type. She offers a deal: the cells, the manifest access and a skiff, in exchange for a share of the rescue claim and Rowan's help clearing a Warden lien on the yard. Hal, the engineer, offers the other path in a quieter voice: the cells are barely guarded, the dock drains slowly, and he can be looking the other way for a price.

### Opening image

> The dry dock from the top of the slipway: six empty racks, a drained bay, Kestrel in the doorway eating an apple with a knife.

### Closing image

> Either a handshake on the dock with the cells still in the racks, or a cut fence, a drained bay and a silent alarm counting down.

## Objectives

- Primary: Reach Wreck Harbor.
- Primary: Meet Kestrel.
- Primary: Inspect the six cells.
- Primary: Learn the terms of the deal.
- Primary: Choose deal or heist.
- Sub-objective: Speak with Hal.
- Sub-objective: Inspect the dock drain controls.
- Optional: Clear the Warden lien (deal route).
- Optional: Map the guard rotation (heist route).
- Optional: Recover Kestrel's brother's name from the crew list.

## Locations

Wreck Harbor: slipway, dry dock, Kestrel's office, cookhouse, Hal's workshop, perimeter fence.

## Characters

Rowan; Kestrel; Hal; Harrow crew (six unnamed); two Warden liaison officers on the deal route.

## Items

Cell rack keys (deal), dock drain handle (heist), Hal's duplicate ledger, crew list, Warden lien paperwork.

## Puzzles and systems

The deal route is a dialogue and paperwork puzzle: the lien has three errors the player can find and use. The heist route is an observation puzzle: the guard rotation has a four-minute gap that only opens if the dock drain is started first.

## Threats

Heist route: four Harrow guards, two dogs, one alarm panel. Deal route: none. Combat is possible but makes M20 and M23 substantially harder.

## Choices

Deal or heist. Within the deal: promise a share of the rescue claim, offer labour instead, or threaten exposure. Within the heist: bribe Hal, threaten Hal, or cut him out entirely.

## State changes

```text
M19_Route = Deal | Heist. KestrelTrust ±20. HalState = Bribed | Threatened | Excluded | Spared. WardenAlert +15 on heist. KnowsBrightMercy = true if the crew list is read.
```

## Gameplay beats

- Yard arrival: a working salvage hub, dialogue-first, weapons holstered by convention.
- Kestrel's office: the terms, the debt, the lien.
- Dry dock inspection: six cells, their charge state, their rack locks.
- Hal's corner: the heist offer, the duplicate ledger, the price.
- Route preparation: deal route clears the lien paperwork; heist route drains the dock and maps the guards.
- Commitment: the player chooses, and the mission ends on the choice.

## Cinematic beats

- The dry dock lights coming up one bank at a time, revealing six empty racks.
- Kestrel's knife cutting the apple, the blade catching the dock light.
- The choice: a hand extended, or a fence cut in the dark.

## Continuity that must not break

There are exactly six cells and they are discharged. Kestrel's brother died on the Bright Mercy in a brokered quiet window. Hal keeps a duplicate ledger. The deal is genuine and so is the heist; neither is a trap. The Warden Corps has a financial lien on the yard.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M18 — The Coupling Niche](Mission-M18-THE-COUPLING-NICHE)
 · Next: [M20 — The Manifest](Mission-M20-THE-MANIFEST)
