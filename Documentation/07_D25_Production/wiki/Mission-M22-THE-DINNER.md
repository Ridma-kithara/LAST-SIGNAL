# M22 — THE DINNER

> **Act IV — Who Controls the Signal** · Canonical mission

## Purpose

Put the antagonist across a table. Reveal the Operator Key and its custody. Deliver the first contact with Noor since the crash — remote, monitored, and far too short. This is the act's political turn.

## Summary

Ostrander arrives at Tideline under a flag of truce with two Wardens and Vask, who stays outside. She is calm, prepared and not armed. She wants the components secured, the island quiet and the survivor rescued — on her terms. She wears the Operator Key on a chain, and she lets Rowan see it. Over dinner she makes her offer: amnesty, a seat on the rescue flight, and a version of events that keeps the Array running. Halfway through, her field set receives a narrow-band transmission from Lumen: Noor's voice, live but one-way, intercepted rather than addressed to the room, three sentences long. Ostrander cuts the feed. The table does not recover.

### Opening image

> The safehouse table: fish, rice, a lamp, five plates and one empty chair.

### Closing image

> Ostrander leaves with her Wardens. The Key goes with her. Noor's three sentences stay in the room.

## Objectives

- Primary: Attend the dinner.
- Primary: Hear Ostrander's offer.
- Primary: Inspect the Operator Key.
- Primary: Hear Noor's transmission.
- Sub-objective: Keep the peace at the table.
- Sub-objective: Learn the Key's custody.
- Optional: Question Vask outside.
- Optional: Record the dinner on Tidewatch.
- Optional: Refuse the truce publicly.
- Optional: Ask Ostrander for the bonded manifest copy (only if the M20 manifest was lost).

## Locations

Tideline Camp: gate, kitchen, safehouse, jetty.

## Characters

Rowan; Ostrander; Nuwan; Miri; Isha; Vask; two Warden escorts.

## Items

Dinner; Ostrander's field set; the Operator Key (not obtainable); Tidewatch recorder.

## Puzzles and systems

The dinner is a dialogue puzzle with a hidden failure state: aggression closes topics permanently. The player must balance truth, pressure and courtesy to keep Ostrander talking long enough for the transmission to arrive.

## Threats

None. The two Wardens are escorts, not enemies. Violence here is possible and catastrophic: it fails the truce, raises alert to maximum and locks the Standing Watch ending.

## Choices

Accept the truce, refuse it, or neither. Press Ostrander on Maren, on Noor, or on the wrecks. Warn her about Strand, or conceal it. Record the dinner or not. If the manifest was lost in M20, ask her for the bonded copy — which she can grant only under an accepted truce, and which she will price.

## State changes

```text
TruceState = Accepted | Refused | Unresolved. KnowsKeyCustody = true. HeardNoorRemote = true. WardenAlert −20 if truce accepted, +20 if refused. RecordedDinner = true | false. ManifestFallback = true and ManifestCopyValid = true if Ostrander grants the bonded copy; this requires TruceState = Accepted and ManifestOriginal = false.
```

## Gameplay beats

- Arrival: Ostrander's party at the gate; weapons checked at the door.
- Dinner dialogue: a long conversation with branching topics — the crash, Noor, the Array, the wrecks, the Key.
- Key inspection: a close first-person look; the player can note the serial, the wear, the chain.
- Transmission: the set crackles; Noor speaks; Ostrander cuts it.
- Aftermath: the table breaks up; the player chooses how to respond.
- Vask outside: an optional conversation that reveals his dissent.

## Cinematic beats

- The Key turning slowly in the lamplight, its serial worn smooth.
- Noor's voice arriving in a room full of people who all stop eating.
- Ostrander's hand on the set, and the silence after she turns it off.

## Continuity that must not break

The bonded copy is the M22 route to the M20.1 fallback. Ostrander can authorise it because the bonded desk is a Meridian customs arrangement, not a Harrow one. She grants it only under an accepted truce and only if the original was never taken; she will not hand over a copy while the original is missing from a locked office she still controls. If she grants it, ManifestFallback = true, ManifestCopyValid = true, and EvidenceState = Partial until the Ledger scan; with the Ledger it satisfies Full Evidence exactly as the original does. She never grants a copy while the original is in hand, so the two never stack. Noor is alive at Lumen and can transmit on a narrow band. The M22 transmission is intercepted, one-way and cannot be answered; Noor does not know Rowan is listening, and Rowan cannot reply. The Operator Key is unique, worn by Ostrander, and required for Open Mode at M30 Part B. Noor's phrase "trust the one who limps" refers to Vask, who walks with a limp from an old injury. Ostrander does not surrender the Key here under any branch.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M21 — The Second Stash](Mission-M21-THE-SECOND-STASH)
 · Next: [M23 — The Withdrawal](Mission-M23-THE-WITHDRAWAL)
