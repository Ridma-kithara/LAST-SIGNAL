# Campaign structure

Five acts, thirty standard missions (M1–M30) plus the Act IV gate **D12, The Quiet
Window**, and four endings.

| Act | Missions | Function | Canon runtime |
|---|---|---|---:|
| I — Survive | M1–M6 | Survival tutorial disguised as a mystery | 72 min |
| II — Map the Silence | M7–M12 | Learn the island's systems and who watches them | — |
| III — The Island Listens | M13–M18 | The network answers back | — |
| IV — Who Controls the Signal | M19–M28 + D12 | Factions, choices, the Quiet Limit | — |
| V — One Last Chance | M29–M30 | Choose what the signal becomes | — |

## Endings

| ID | Ending | Length | Status |
|---|---|---:|---|
| C11 | Clear Sky | 2:00 | Five-beat in-engine presentation, title card, credits |
| C12 | Black Box | 2:00 | Five-beat presentation, title card, credits |
| C13 | Open Channel | 2:20 | Five-beat presentation, title card, credits |
| C14 | Standing Watch | 2:20 | Five-beat presentation, title card, credits |

The ending is resolved by prior choices; M30 writes `burst.completed` and the resolver
starts C11 in the verification path. The character-performance beats inside the endings
are subtitle-led because the performances do not exist.

## Mission loop

Survival (injury, shelter, thirst, weather) → repair (fuse bypasses, antenna alignment,
relay parts) → evidence (recordings, manifests, letters, logs) → choice (who gets the
signal, who gets the truth).

## Implementation reality

Mission variety is delivered through stations, items, events and dialogue rather than
bespoke level geometry per mission. The 31/31 chain is driven to completion by
`-verifyD23`; individual missions were not separately play-tested with a human in D25.

- [Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md)
- D12 has its own page: [Mission D12 The Quiet Window](Mission-D12-THE-QUIET-WINDOW)
- Every mission has its own page in this wiki — see the sidebar.
