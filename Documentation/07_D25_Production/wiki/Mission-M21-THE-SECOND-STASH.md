# M21 — THE SECOND STASH

> **Act IV — Who Controls the Signal** · Canonical mission

## Purpose

Consolidate the component chain, formalise custody, and deliver Noor's logistics plan in her own handwriting. Make the player physically handle the risk of storing two fragile components in one place.

## Summary

B arrives from Isha's skiff and C comes up from the Tideline Stash. The second stash is a backcountry cave-warehouse with separate shielded bays. Miri insists the components be stored apart; Isha insists they be stored together so they can be moved in one trip. In a supply crate Rowan finds a folded page in Noor's handwriting: a logistics plan for the four-component chain, written two years ago, ending with the line "don't shout". The page proves Noor planned for someone to finish her work.

### Opening image

> The cave mouth is low and wet. Inside, three bays have been cut into the rock and lined with salvaged shielding.

### Closing image

> The bays are sealed or shared. Noor's page is folded into Rowan's jacket. Tidewatch shows three components located and one unknown.

## Objectives

- Primary: Receive B from Isha.
- Primary: Move C from the first stash.
- Primary: Store both components safely.
- Primary: Find Noor's logistics plan.
- Sub-objective: Choose bay separation.
- Sub-objective: Shield the bays.
- Optional: Repair the cave drainage.
- Optional: Catalogue the stash inventory.

## Locations

Second Stash: cave mouth, three bays, drainage channel, supply crates.

## Characters

Rowan; Miri; Isha; two Driftward porters.

## Items

Component B; Component C; shielding liner; grounding stakes; Noor's logistics page; stash inventory.

## Puzzles and systems

Bay separation is a risk decision, not a puzzle: one bay is faster to guard and faster to lose; two bays cost time and hands. The drainage puzzle is real: if the channel is not cleared, a rain event floods the lower bay in M23.

## Threats

None. A Warden drone passes the ridge, but the cave mouth is hidden.

## Choices

One bay or two. Tell Miri the truth about Noor's condition (unknown at this point) or deflect. Let Isha keep B's frame key or take it.

## State changes

```text
StashLayout = Single | Split. StashIntegrity = 100. NoorPlanFound = true. B_FrameKey = Isha | Rowan. Single-bay storage doubles component loss risk in M23.
```

## Gameplay beats

- Skiff handoff: B on a shock frame, Isha impatient.
- Carry: B and C are two-handed; the cave path is narrow.
- Bay preparation: line, ground, seal.
- Storage choice: one bay or two.
- Crate search: Noor's page in a supply crate.
- Drainage repair: a small water puzzle that protects the bays from flooding.

## Cinematic beats

- B settling into its bay, the shock frame ticking as it cools.
- Noor's handwriting in close-up: a neat diagram, a hurried signature.
- The cave dark closing as the liner is sealed.

## Continuity that must not break

B and C are stored at the second stash from M21 until M26. Noor's plan is a real document written before her disappearance. The drainage channel affects M23.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M20 — The Manifest](Mission-M20-THE-MANIFEST)
 · Next: [M22 — The Dinner](Mission-M22-THE-DINNER)
