# M30 — ONE LAST CHANCE

> **Act V — One Last Chance** · Canonical mission

## Purpose

Convert eleven days of preparation into four-tenths of a second, and make the technical act feel like the moral act it is.

## Summary

Seven phases, one burst. The player assembles the frame, tunes the array, authenticates the transmission and fires a 0.4-second, 64-symbol burst at 160 baud. Then the player waits. The waiting is the point: the game has trained the player to read signal, and now there is nothing to read but a carrier and a voice.

### Opening image

> The frame console dark. The bank meter at its target. Noor's hands on the coupling, steady for the first time since M26.

### Closing image

> The acknowledgement: two tones, a station identifier, a receipt code. The room in silence. Somewhere below, the first PSN vessel's horn, or the wind, or nothing.

## Objectives

- Primary: Complete all seven phases.
- Primary: Transmit the selected frame.
- Primary: Receive the acknowledgement.
- Sub-objective: Keep the island within tolerance.
- Optional: Send a personal message after the receipt.
- Optional: Record the acknowledgement.
- Optional: Keep the coolant reserve intact.

## Locations

Bank room, charger bay, tuning room, frame console, comms room, mast head (remote readout only). The player does not leave the Tower during Part C.

## Characters

Rowan; Noor; Vask on radio; the PSN watch desk voice; one Warden loyalist if Strand escaped. Noor is present throughout and speaks in every phase except the burst itself.

## Items

Frame tools, signature key, evidence tag, authority block, spare fuse, coolant, coolant reserve, the frame console's physical strips, the receipt printer. The coolant reserve is optional and can be spent to absorb a thermal event.

## Puzzles and systems

Three interlocking problems. The frame accounting must total 64 symbols and 384 bits or the console refuses to arm. The tuning hold must keep the island's response matched to the Quiet Limit for a continuous eight seconds while that response drifts. The authentication sequence must apply signature, tag and authority in the correct order; a wrong order produces a valid-looking frame that the PSN rejects, and the player must rebuild it.

## Threats

None during the burst. A final Warden loyalist may attempt to cut the feed in Phase 1 if Strand escaped; the encounter is a short, close fight in the charger bay with the bank live, and a stray round can damage a cell.

## Choices

Rebuild a rejected frame or accept the retry. Spend the coolant reserve or keep it. Answer the PSN or listen. Send a personal message or leave the record clean. Tell Noor what happens next or say nothing.

## State changes

```text
TransmissionComplete = true. Acknowledged = true. ComponentB_Destroyed = true. BankCharge = 0. SpareCellUsed = true | false. PersonalMessageSent = true | false. EndingID resolved from frame, mode, Counterweight, mast count and evidence.
```

## Gameplay beats

- Power (4 min). Close the discharge breaker, verify the feed, bring the exciter online. A bank below target fails here with a retry from Phase 1.
- Coupling (4 min). Confirm all four components, seat the mast coupling, verify the seven feeds. A damaged component adds a calibration step.
- Tuning (5 min). Match the carrier to the Quiet Limit. The player holds a tuning control while the island's response shifts; overshoot raises strain by one step.
- Frame assembly (5 min). Select the frame layout, encode the payload, apply the FEC. The console shows the symbol and bit accounting; a wrong selection is caught here, not after the burst.
- Authentication (3 min). Apply the signature, the 32-bit tag and, for Handover, the authority block. The tag is an integrity check, not a proof of identity; the game says so.
- Burst (3 min). The 0.4-second transmission. The screen goes quiet. The tower shudders. Component B destroys itself. The bank spends.
- Acknowledgement (3 min). The PSN watch desk responds: a two-tone carrier, a station identifier, a receipt code. The player can answer or listen.

## Cinematic beats

- The burst: 0.4 seconds of white noise rendered as a single held frame, no strobe.
- Component B failing: glass, heat, a small sound, and the transmitter hall going dark.
- The acknowledgement: two tones, then a human voice.
- Noor sitting down on the floor of the tuning room, laughing once, without sound.

## Continuity that must not break

Every ending includes a successful transmission and an acknowledgement. The acknowledgement always arrives. What differs is the island's state, the evidence chain and who controls the record. The burst is always 64 symbols at 160 baud for 0.4 seconds. Component B is destroyed by every burst and is not replaced during the campaign. End of M26–M30 and D12

## Production status in D25

Runtime-checked: `-verifyD23` completes M30, writes `burst.completed` and the resolver starts ending C11. The other three endings are selected by prior choices.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M29 — The Long Night](Mission-M29-THE-LONG-NIGHT)
