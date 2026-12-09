# M20 — THE MANIFEST

> **Act IV — Who Controls the Signal** · Canonical mission

## Purpose

Convert the cells from inventory into evidence-bearing cargo. Deliver the manifest that links wrecks to quiet windows, and make the player choose between the deniable copy and the undeniable original.

## Summary

The cells must leave the yard, and the manifest must leave the office. On the deal route Kestrel walks Rowan through customs as a contract surveyor; on the heist route Rowan enters through the roof and the drain. The Harbor Office holds the full manifest: every wreck cleared, every window paid for, every hull that went down inside one. Rowan can scan it into Tidewatch or take the physical ledger. The haul then moves to the coast road, where a Warden patrol is waiting for a shipment that is not supposed to exist.

### Opening image

> Dawn. The office is a portacabin above the chandlery, its window full of grey water and gulls.

### Closing image

> The cells are on a skiff or a cart. The manifest is in Tidewatch or in Rowan's jacket. The patrol's light finds the road.

## Objectives

- Primary: Access the Harbor Office.
- Primary: Recover the manifest.
- Primary: Move the six cells out of the yard.
- Sub-objective: Avoid or delay the Warden patrol.
- Sub-objective: Keep the cells dry and upright.
- Optional: Copy the customs stamp.
- Optional: Read the Bright Mercy entry.
- Optional: Recover Hal's ledger if he kept it.

## Locations

Harbor Office, chandlery roof, dry dock, coast road, skiff channel.

## Characters

Rowan; Kestrel; Hal (if present); four Warden troopers at the checkpoint.

## Items

Manifest; customs stamp; six cells; skiff; cart; tarpaulin; Hal's ledger (optional).

## Puzzles and systems

The false bottom is found by weight, not by sight. The checkpoint bluff requires the customs stamp and a plausible cargo description; the player must match the manifest's own language.

## Threats

A four-person checkpoint. The deal route can pass with paperwork and a bribe. The heist route must bluff, divert or fight. A fight here raises Warden alert by 30 and follows the player into M23.

## Choices

Scan or take the manifest. Bribe, bluff or fight the checkpoint. Tell Kestrel about the Bright Mercy entry or keep it.

## State changes

```text
EvidenceState = Partial | Full. ManifestOriginal = true | false. ManifestFallback = true | false. ManifestCopyValid = true | false. KestrelTrust +10 if told, −15 if concealed and discovered later. WardenAlert +30 if the checkpoint turns violent. CellsAtHarbor = false on success. ManifestFallback = true and ManifestCopyValid = true if the certified bonded copy is obtained later.
```

## Gameplay beats

- Office approach: deal route is a conversation; heist route is a roof climb and a window.
- Manifest search: four cabinets, one false bottom, one locked drawer.
- Evidence choice: scan (fast, deniable) or take (slow, undeniable).
- Haul: load six cells onto the skiff or cart; each cell is a two-handed carry.
- Coast road: a patrol checkpoint; bribe, bluff, divert or fight.
- Escape: the skiff route is quiet but tide-dependent; the road route is fast but exposed.

## Cinematic beats

- The manifest opening: columns of dates, hull names and window codes.
- The Bright Mercy entry holding on screen for four seconds.
- The cells crossing the harbour at dawn, six shapes under tarpaulin.

## Continuity that must not break

The manifest is the evidence that, combined with the Ledger in M28, enables Open Mode. Rowan's scan yields Partial Evidence only. Taking the original yields Full Evidence when combined with the Ledger scan. A verified bonded copy acquired through M20.1 or M22 is equivalent to the original for Full Evidence and does not stack with it. The cells leave the harbor in this mission and do not return. [RECONSTRUCTED RULE] If the player leaves the Harbor Office without either the original manifest or a scan — because the customs check failed, the heist alarm forced an early exit, or the office was never entered — the manifest is not lost. A fallback route exists, and it is the only one. Why a copy is not a duplicate. The manifest exists in three physical states: the original in the Harbor Office, a customs copy held by the bonded desk, and Rowan's scan. The fallback acquires the customs copy; it does not create a second original. The original remains in the office, unclaimed, and the ending text says so if ManifestOriginal = false. For eligibility, the original and a verified bonded copy are the same item: ManifestEvidenceCount is 1, never 2, and holding both grants no extra claim, no extra handover and no second attempt. They never provide duplicate credit. What the fallback protects. Without it, losing the harbor route would make Open Channel unreachable while leaving the ending visible in the console. The fallback keeps the ending earnable at a cost. It does not make the loss free: 40 QU of margin is roughly seven minutes of M29 charging, and losing it can cost the run. What it does not do. It does not unlock Open Channel on its own. Full Evidence still requires the Ledger, the Operator Key and Ostrander's cooperation. The fallback replaces a lost manifest, not a lost argument. It also does not make an unverified copy qualify: a scan, a partial copy or a copy acquired outside the bonded desk remains Partial Evidence.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M19 — The Dry Dock](Mission-M19-THE-DRY-DOCK)
 · Next: [M21 — The Second Stash](Mission-M21-THE-SECOND-STASH)
