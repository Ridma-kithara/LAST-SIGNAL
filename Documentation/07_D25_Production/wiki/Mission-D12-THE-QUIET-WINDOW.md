# Mission D12 — THE QUIET WINDOW

**Act IV · Story Bible v1.5 §H.5 · Lumen Station / Cormorant Tower · 12 minutes**

D12 is a separate canon gate, not one of the thirty standard missions and not part of
the 486-minute M1–M30 total. In the campaign chain it sits immediately between M28
(The Ledger) and M29 (The Long Night): `M28 → D12 → M29`. Completion raises the
`d12_complete` reward flag and starts M29.

## Canon objectives (10)

**Primary (4)**
- Complete the pre-charge checklist.
- Arm the charger.
- Commit the Counterweight decision.
- Select the frame path.

**Sub-objective (3)**
- Confirm the component chain.
- Confirm the evidence chain, including any manifest copy obtained under M20.1.
- Brief the allies.

**Optional (3)**
- Confirm ally positions.
- Send a final message to the PSN.
- Record a personal log.

## How it plays

The gate is driven by the shipped interaction path, not a test harness. The player works
the Lumen Station control set: pre-charge checklist, charger breaker, frame-path station
which opens the real `FrameConsole`, the two-option Counterweight decision panel, and a
final PSN message choice. The frame console requires an armed charger and a legal frame;
a Disclosure frame needs at least one disabled mast. All world keys are written through
the existing mission/station services: `charger.armed`, `frame.committed`,
`counterweight.armed`, `psn.final_sent`, plus `d12_complete`.

## What is verified

- 10/10 D12 objectives resolve to a D23 station event.
- The charger and frame-path stations exist and open the shipped console.
- A legal Disclosure frame commits and resolves in the console.
- Counterweight and final-PSN decisions are real choices, not automatic beats.
- The whole chain, including D12 between M28 and M29, completes 31/31 in the built
  player.

## What is not claimed

D12 is not a rendered twelve-minute character performance. Voice, lip-sync and animated
character acting are not produced; the gate is an in-engine, subtitle-led presentation.
