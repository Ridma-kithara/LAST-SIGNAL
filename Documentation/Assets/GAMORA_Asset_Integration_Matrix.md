# GAMORA ASSET INTEGRATION MATRIX
## LAST SIGNAL — NEXUS FORGE

| Field | Value |
|---|---|
| Document ID | GAMORA-INT-001 |
| Version | 1.0 |
| Date | 2026-11-29 |
| Assets covered | 4 |
| Missions touched | 21 |
| Integration status | DESIGN ONLY — no asset imported |
| Governing rule | No asset may exist only as decoration |

---

## 1. The rule

GAMORA requires the four official assets to have meaningful gameplay roles. This document defines those roles so precisely that a reviewer can point at any instance of an asset in a level and name the mechanic it serves.

**Test for compliance.** For every placed instance, answer three questions:

1. What can the player *do* to it or *with* it?
2. What changes in the game state when they do?
3. Which mission objective or system does that change serve?

If any answer is "nothing", the instance is decoration and must be removed or given a function.

### 1.1 Three legitimate roles

| Role | Definition | Example |
|---|---|---|
| **Systemic** | The asset is the physical interface to a game system | Crate opens a loot table; radio opens a frequency |
| **Route** | The asset enables or blocks traversal | Bridge spans a ravine the player cannot otherwise cross |
| **State** | The asset visually communicates a state the player caused | Cable powered vs unpowered; crate searched vs unsearched |

### 1.2 One illegitimate role

| Role | Why it fails | What to do instead |
|---|---|---|
| Decoration | Contributes nothing to play | Give it a function, or move it to `Custom_Assets` as scenery |

---

## 2. Integration principles

| # | Principle | Consequence |
|---|---|---|
| P1 | **Diegetic first.** Interaction happens in the world, not in a menu. | Search a crate by holding on the lid, not by opening an inventory panel. |
| P2 | **Every interaction has a cost.** Time, noise, exposure or resource. | Searching a crate takes four seconds and makes noise. |
| P3 | **State persists.** What the player did remains true. | A searched crate stays searched across the session. |
| P4 | **Failure is legible.** A wrong action produces a clear, non-punitive result. | A mis-wired cable sparks and resets; it does not kill. |
| P5 | **The asset is the interface.** The official mesh is what the player touches. | Do not replace the radio with a UI panel; the player turns its knob. |
| P6 | **No new canon.** Integration must not contradict the Story Bible. | The radio is a fixed station, not Tidewatch. |
| P7 | **Performance-aware.** Instances are budgeted, not sprayed. | Crates are pooled and LOD'd; bridges are few. |

---

## 3. Summary matrix

| Asset | Primary mechanic | Secondary mechanic | Missions | System touched |
|---|---|---|---|---|
| Wooden Crate | Searchable container | Carry and stack for cover | M1, M2, M4, M5, M8, M9, M11, M12, M14, M17, M19, M20, M21, M22, M24, M25, M26, M29, M30 | Inventory, trust, evidence |
| Power Cable | Socket-to-socket connection | Cable tracing and continuity test | M6, M9, M12, M14, M26, M29, M30 | Power routing, relay repair, charger |
| Bridge | Route unlock across a gap | Weight-limited component transport | M4, M8, M17, M24, M25, M30 | Traversal, mission gating |
| Military Radio | Frequency tuning and receiving | Audio-log playback and two-way call | M2, M4, M6, M14, M22, M26, M28, M29, M30 | Communications, evidence, narrative |

### 3.1 Mission coverage table

| Mission | Crate | Cable | Bridge | Radio |
|---|---|---|---|---|
| M1 Dead Air | ● search wreck cargo | — | — | ○ aircraft set, damaged |
| M2 The Watch That Washed Ashore | ● cargo pod crate | — | — | ● cockpit set, recorder playback |
| M4 Footprints in the Salt | ● Warden supply crate | — | ● broken footbridge | ● Warden handset in pouch |
| M5 The People of Tideline | ● camp stores, stash | — | — | ○ camp receiver, ambient |
| M6 The First Relay | — | ● cable splice | — | ● relay receiver |
| M8 Green Roof | ● Pell's stores | — | ● basin crossing | — |
| M9 The Silverfall Spillway | ● maintenance stores | ● dam power routing | — | ○ dam intercom |
| M11 The Flooded Ward | ● medicine cabinets as crates | — | — | — |
| M12 The Faraday Pouch | ● lab supply crate | ● grounding strap | — | — |
| M14 The Quiet Wardens | ● truck cargo crate | ● truck sabotage | — | ● truck radio |
| M17 The Water Under Stone | ● survey team crate | — | ● trade passage span | ○ survey team set |
| M19 The Dry Dock | ● dock crates | — | — | ○ Kestrel's office set |
| M20 The Manifest | ● manifest lockbox | — | — | ○ harbor office set |
| M21 The Second Stash | ● stash crates | — | — | — |
| M22 The Dinner | ● kitchen stores | — | — | ● Ostrander's set |
| M24 The Ash Trail | ● survey hut crate | — | ● ridge crossing | — |
| M25 The Ridge Line | ● porter loads | — | ● switchyard bridge | ○ convoy radio |
| M26 The Reunion | ● Tower stores | ● charger link | — | ● Lumen comms |
| M28 The Ledger | — | — | — | ● Ledger terminal audio |
| M29 The Long Night | ● ammunition and medical crates | ● breaker and bank isolation | — | ● defence coordination |
| M30 Part A/B/C | ● Tower final stores | ● bank isolation | ● sea cave approach | ● PSN acknowledgement |

● primary use  ○ secondary or ambient use  — not used

---

## 4. Wooden Crate

### 4.1 Role

The crate is the game's **universal container interface**. It is how the player converts the world into resources. Every crate is a small decision: spend time and make noise to gain supplies, or move on.

### 4.2 Mechanic specification

| Property | Specification |
|---|---|
| Interaction | Hold interact for 1.5 s to open; 2.5 s to fully search |
| Camera | Third-person default; first-person inspection optional on open |
| Noise | Emits a search noise radius of 8 m; attracts patrols within that radius |
| Loot | Weighted table by crate tag: `medical`, `tools`, `food`, `electrical`, `warden`, `salvage` |
| Capacity | 2–4 items per crate |
| State | `Closed` → `Opening` → `Searched` → `Empty` |
| Persistence | State saved per instance ID |
| Failure | None; searching cannot fail, only cost time |
| Cancellation | Releasing interact before 1.5 s cancels with no noise |

### 4.3 Variants

| Variant | Tag | Loot bias | Visual state |
|---|---|---|---|
| Supply crate | `food` | Rations, water, salt | Intact |
| Medical crate | `medical` | Bandages, antiseptic, painkillers | White cross stencil |
| Tool crate | `tools` | Multitool parts, wire, tape | Open lid, tools visible |
| Electrical crate | `electrical` | Fuses, cells, cable ends | Scorched |
| Warden crate | `warden` | Rations, batteries, radio parts | Stencilled serial |
| Salvage crate | `salvage` | Scrap, components, manifest fragments | Weathered, rope-bound |

Variants are material and decal changes on the same mesh, not new geometry. This keeps the draw call and memory cost to one asset with a small material set.

### 4.4 Mission bindings

| Mission | Placement | Function | Why it matters |
|---|---|---|---|
| M1 | Wreck cargo nodes | First scavenging tutorial | Teaches the core loop |
| M2 | Cargo pod | Contains the manifest and Noor's letter | Story-critical evidence |
| M4 | Warden supply crate | Alternative to the pouch | Rewards exploration, risks alert |
| M5 | Camp stores | Food and water for the road | Establishes camp economy |
| M11 | Medicine cabinets | Driftward medicine supply | Raises Driftward trust |
| M19 | Dry dock crates | Salvage trade goods | Supports the deal route |
| M20 | Harbor Office lockbox | Manifest fragment | Evidence chain |
| M21 | Second Stash | Consolidated supplies | Logistics for Act IV |
| M22 | Kitchen stores | Dinner scene props | Social texture with function |
| M26 | Tower stores | Charger components | Feeds M29 |
| M29 | Defensive crates | Ammunition and medical resupply | Combat sustain |
| M30 | Final stores | Last resupply before the burst | Tension relief |

### 4.5 Anti-patterns

| Anti-pattern | Why it fails | Correction |
|---|---|---|
| A crate that cannot be opened | Pure decoration | Give it a loot table or remove it |
| Fifty crates in one room | Noise and time cost become meaningless | Cap at 4–6 per room |
| Every crate contains something | No decision | 30% empty, and show emptiness quickly |
| Loot appears in a UI list | Breaks P1 | Items drop into the world or into the hand |

### 4.6 Acceptance criteria

- Player can open and search a crate within 2.5 s.
- Searching emits noise that a patrol can hear.
- Crate state persists across a save and load.
- Empty crates read as empty within 0.5 s of looking.
- No crate exists in a shipping level without a loot table.

---

## 5. Power Cable

### 5.1 Role

The cable is the game's **connection primitive**. It is how the player turns a dead system into a live one. It appears wherever power, signal or continuity must be restored.

### 5.2 The scale constraint, restated

The official asset is **0.58 m long**. It is a plug with a short cord. It cannot span a room.

The integration therefore uses a **two-part visual grammar**:

| Part | Source | Function |
|---|---|---|
| Plug and cord end | Official Power Cable asset | The thing the player grabs, drags and inserts |
| Span | Custom tiled cable mesh in `Custom_Assets` | The visual distance between two plugs |

The player interacts with the official asset. The custom span is the wire between. This is honest, it keeps the official asset central, and it does not require stretching a 0.58 m prop into a 12 m lie.

### 5.3 Mechanic specification

| Property | Specification |
|---|---|
| Interaction | Grab plug, drag to socket, release to snap |
| Snap tolerance | 0.25 m radius; visual highlight on valid socket |
| Cable path | Spline from plug to socket, sagging under gravity |
| Validation | Continuity check: correct socket pair, correct polarity |
| Success | Material swaps to powered; hum audio; system state changes |
| Failure | Spark VFX, brief screen shake, plug pops out, no damage |
| Time cost | 2–4 s per connection |
| Noise | Small; 4 m radius |
| Persistence | Connection state saved |

### 5.4 Cable puzzle grammar

| Puzzle type | Description | Used in |
|---|---|---|
| **Direct link** | One plug, one socket | M12 grounding |
| **Pair matching** | Two plugs, two sockets, one correct pairing | M9 power routing |
| **Sequence** | Three connections in the correct order | M26 charger link |
| **Polarity** | Two sockets look identical; one is correct | M14 truck sabotage |
| **Continuity trace** | Follow a cable through a wall to find the break | M6 relay splice |

### 5.5 Mission bindings

| Mission | Placement | Function | Why it matters |
|---|---|---|---|
| M6 | Relay hut | Splice the cut cable | Proves the silence is deliberate |
| M9 | Dam control room | Route power to the lower gallery | Opens the component route |
| M12 | Shielded cabinet | Grounding strap before opening | Teaches safe procedure |
| M14 | Warden truck | Sabotage or restore the radio | Creates a diversion |
| M26 | Tower charger | Link the bank to the charger | Enables M29 |
| M29 | Bank room | Manual isolation lever and cable | Survive the assault |
| M30 | Bank room | Final isolation before the burst | Prevents a catastrophic discharge |

### 5.6 Anti-patterns

| Anti-pattern | Why it fails | Correction |
|---|---|---|
| Cable as static scenery | Decoration | Make at least one end interactive |
| Stretching the 0.58 m mesh | Visible texture distortion | Use the custom span |
| A cable puzzle with no feedback | Player cannot tell success from failure | Powered material, hum, and a HUD continuity icon |
| Instant connection | No cost, no tension | Require a hold and a snap |

### 5.7 Acceptance criteria

- Plug snaps to a valid socket within 0.25 m.
- Invalid socket produces a spark and a reset, never a soft-lock.
- Powered state is visually unmistakable at 5 m.
- Cable span follows terrain without clipping through walls.
- Every cable in a level is part of a puzzle or a state change.

---

## 6. Bridge

### 6.1 Role

The bridge is the game's **route authority**. It converts a gap from impassable to passable. It is the clearest expression of the game's repair theme: the player does not fight the island, she reconnects it.

### 6.2 Mechanic specification

| Property | Specification |
|---|---|
| Function | Traversal across a gap |
| States | `Intact` / `Damaged` / `Collapsed` / `Repaired` |
| Traversal | Walk, run, crouch; no jump required |
| Weight rule | Carrying a component slows movement by 40% and adds a sway |
| Fall | Falling from the deck triggers a respawn at the last safe point with a stamina cost |
| Repair | Requires planks, lashings and a hold interaction |
| Persistence | State saved |

### 6.3 State behaviour

| State | Player experience |
|---|---|
| Intact | Cross freely; the bridge is a shortcut |
| Damaged | Cross slowly; one section sags; sprinting causes a stumble |
| Collapsed | Cannot cross; must repair or find another route |
| Repaired | Cross freely; the repair is visible and permanent |

### 6.4 Mission bindings

| Mission | Placement | Function | Why it matters |
|---|---|---|---|
| M4 | Collapsed footbridge | Repair or wade | First route choice under patrol pressure |
| M8 | Rain basin | Build a temporary crossing | Teaches construction |
| M17 | Trade passage span | Cross a flooded gap | Escape route |
| M24 | Ridge crossing | Reach the survey hut | Component D route |
| M25 | Switchyard approach | Move the cells across | Logistics climax |
| M30 | Sea cave approach | Reach the Tower's base | Final approach |

### 6.5 The component transport rule

Bridges are where the game's custody rules become physical. Carrying Component C across a damaged bridge:

- Movement speed drops.
- The camera sways.
- A stumble risks a damage roll on the component.
- The player can set the component down, cross, and return for it — at a time cost.

This makes the bridge a decision, not a corridor.

### 6.6 Anti-patterns

| Anti-pattern | Why it fails | Correction |
|---|---|---|
| A bridge over nothing | Decoration | Every bridge spans a real gap with a real consequence |
| A bridge that cannot be crossed | Frustration | Provide a repair path or an alternate route |
| Invisible collision mismatch | Player snags or falls unfairly | Author a collision ramp over the deck |
| Bridge spam | Visual noise, performance cost | One bridge per gap; reuse the module |

### 6.7 Acceptance criteria

- Player crosses without snagging at any speed.
- Falling is possible and survivable.
- Repair is visible and permanent.
- Component carry is slower and riskier on a damaged bridge.
- No bridge exists without a gap and a destination.

---

## 7. Military Radio

### 7.1 Role

The radio is the game's **voice interface**. It is how the island speaks, how the player listens, and how the final acknowledgement arrives. It is the thematic centre of a game about signal.

### 7.2 Continuity guard

Tidewatch is the player's field terminal. It is not this asset. The Military Radio is used for:

- Fixed stations (relay hut, Lumen, Tower).
- Vehicle sets (Warden truck, skiff).
- The aircraft's comm set in the wreck.

This distinction preserves the Story Bible's technology hierarchy and prevents the radio from becoming a magic omni-device.

### 7.3 Mechanic specification

| Property | Specification |
|---|---|
| Interaction | Approach, hold to power, then tune |
| Tuning | Rotary control with a frequency band; static resolves into voice at the correct band |
| Bands | 4 bands; 1 correct per objective |
| Feedback | Static, heterodyne whine, then a clear carrier |
| Audio logs | Some bands play a recorded log instead of a live voice |
| Two-way | A few bands open a dialogue prompt |
| Power | Some sets need a cable connection first |
| Persistence | Tuned band saved per set |

### 7.4 Interaction loop

1. Player approaches the set.
2. Prompt: `Hold to power`.
3. Set hums; static plays.
4. Player turns the tuning knob; the static changes pitch.
5. Near the correct band, a heterodyne whine appears.
6. On the correct band, the carrier locks and audio plays.
7. A subtitle and a log entry are added.
8. The objective updates.

### 7.5 Mission bindings

| Mission | Placement | Function | Why it matters |
|---|---|---|---|
| M1 | Aircraft comm set | Damaged; produces the first voice fragment | Inciting incident |
| M2 | Cockpit set | Plays Maren's recorder | Confirms his death |
| M4 | Warden handset | Overheard order | Reveals the cover-up |
| M6 | Relay receiver | Decodes the quiet-window burst | Act I turn |
| M14 | Truck radio | Strand and Vask argument | Reveals the hunt |
| M22 | Ostrander's set | Noor's recorded whisper | Act IV turn |
| M26 | Lumen comms | Noor's live voice | Reunion |
| M28 | Ledger terminal | Wreck accounting audio | Evidence |
| M30 | PSN receiver | The acknowledgement | Resolution |

### 7.6 Anti-patterns

| Anti-pattern | Why it fails | Correction |
|---|---|---|
| Radio as a menu | Breaks P1 | Tune the physical knob |
| Instant correct band | No tension | Require a search across four bands |
| Radio that works without power | Ignores the cable system | Require a cable connection first |
| Every radio says something | No silence, no meaning | Some bands are dead; silence is content |

### 7.7 Acceptance criteria

- Tuning produces continuous audio feedback.
- Correct band locks within 0.5 s of alignment.
- Subtitle appears with the audio.
- Log entry is created.
- Radio without power produces no audio and a clear prompt.
- The M30 acknowledgement is delivered through this asset, not a cutscene overlay.

---

## 8. Cross-asset combinations

The strongest integrations use two or more assets in one beat. These are the moments that justify the set.

### 8.1 The relay (M6)

| Step | Asset | Action |
|---|---|---|
| 1 | Crate | Search the relay hut stores for a splice kit |
| 2 | Cable | Trace the cut, connect the splice |
| 3 | Radio | Power the receiver, tune to the burst |

Three assets, one mission, one act turn.

### 8.2 The dam (M9)

| Step | Asset | Action |
|---|---|---|
| 1 | Crate | Find the maintenance key and seals |
| 2 | Cable | Route power to the lower gallery |
| 3 | Bridge | Cross the spillway catwalk |

### 8.3 The truck (M14)

| Step | Asset | Action |
|---|---|---|
| 1 | Crate | Search the truck bed for tools |
| 2 | Cable | Pull the ignition or radio lead |
| 3 | Radio | Listen to the patrol's response |

### 8.4 The charger (M26 → M29)

| Step | Asset | Action |
|---|---|---|
| 1 | Crate | Recover charger components from Tower stores |
| 2 | Cable | Link the bank to the charger |
| 3 | Radio | Confirm the link with Noor |

### 8.5 The final hour (M30)

| Step | Asset | Action |
|---|---|---|
| 1 | Bridge | Cross the sea cave approach |
| 2 | Cable | Isolate the bank |
| 3 | Crate | Final resupply |
| 4 | Radio | Receive the acknowledgement |

---

## 9. System integration

| Existing system | How the assets plug in |
|---|---|
| Tidewatch | Remains the player's terminal; radios are separate fixed sets |
| Quiet Limit gauge | Unaffected; the cable and radio do not change d |
| Component custody | Crates store components; bridges test the carry rule |
| Evidence chain | Crates hold manifest fragments; radios play recordings |
| Faction trust | Crate loot can be shared or hoarded; radio eavesdropping raises alert |
| Warden alert | Crate noise and radio use raise alert |
| Hard Pulse | Radios go dead during a pulse; this is a designed beat |

---

## 10. Implementation phasing

| Phase | Assets | Deliverable | Dependency |
|---|---|---|---|
| 0 | None | Folder contract and prefab naming | Complete |
| 1 | Crate | Searchable container prefab and loot tables | Asset download |
| 2 | Cable | Plug, socket, span and continuity system | Asset download |
| 3 | Radio | Tuning, audio and log system | Asset download |
| 4 | Bridge | Traversal, states and repair | Asset download |
| 5 | All | Cross-asset beats in M6, M9, M14, M26, M30 | Phases 1–4 |

Crate first because it is the simplest and touches the most missions. Bridge last because it needs level geometry to span.

---

## 11. Verification plan

| Test | Method | Pass condition |
|---|---|---|
| Crate search | Manual, 20 repetitions | Completes in under 2.5 s; noise triggers a patrol |
| Cable snap | Manual, 20 attempts | Snaps within 0.25 m; no soft-lock on invalid socket |
| Cable span | Visual, 10 placements | No clipping through walls or terrain |
| Bridge traversal | Manual, 20 crossings | No snag; fall is survivable |
| Bridge carry | Manual, 10 crossings with component | Speed reduction and sway present |
| Radio tuning | Manual, 20 tunes | Correct band locks; audio and subtitle match |
| Radio power | Manual, 5 sets | No audio without cable |
| Cross-asset | M6, M9, M14, M26, M30 | All three or four assets usable in sequence |

No test in this table has been run. The table defines what must be run once assets exist.

---

## 12. Compliance statement

| GAMORA requirement | How this matrix satisfies it |
|---|---|
| Crate: searchable supply containers, resource collection, abandoned camps | §4 — loot tables, search mechanic, camp placements |
| Cable: generator repair, radio restoration, electrical puzzles, power routing | §5 — five puzzle types, six missions |
| Bridge: ravine/river traversal, environmental challenges, route access | §6 — four states, six missions, carry rule |
| Radio: communication restoration, radio interaction, signal objectives | §7 — tuning loop, nine missions, final acknowledgement |
| Not decoration only | §1 rule, §4.5, §5.6, §6.6, §7.6 anti-patterns |

**Status: design complete, implementation blocked on asset acquisition.**
