# PART 2 — APPENDICES

## Appendix A — Priority definitions

| Priority | Meaning | Cut rule |
|---|---|---|
| P0 | Required for the vertical slice or a GAMORA requirement | Never cut |
| P1 | Required for the campaign to be complete | Cut only with Creative Director approval |
| P2 | Important for quality, not completion | Cut first under schedule pressure |
| P3 | Stretch or polish | Cut without approval |

### A.1 Assignment rules

1. A system is P0 if the vertical slice cannot run without it.
2. A mission is P0 if it is in the slice or demonstrates a requirement.
3. An asset is P0 if a P0 mission uses it as a mechanic.
4. A P0 item may depend only on P0 items.
5. If a P1 item becomes a dependency of a P0 item, it is promoted to P0.

---

## Appendix B — Naming conventions

### B.1 Prefixes

| Prefix | Category |
|---|---|
| `CHR_` | Named character |
| `ENM_` | Enemy |
| `WLD_` | Wildlife |
| `PRP_` | Prop |
| `WPN_` | Weapon |
| `EQP_` | Equipment or tool |
| `VEH_` | Vehicle |
| `STR_` | Structure |
| `MAT_` | Material |
| `TEX_` | Texture |
| `VFX_` | Visual effect |
| `ANM_` | Animation |
| `SFX_` | Sound effect |
| `AMB_` | Ambience |
| `MUS_` | Music |
| `VO_` | Voice |
| `UI_` | Interface |
| `DAT_` | Data asset |
| `BENCH_` | Benchmark scene |

### B.2 Suffixes

| Suffix | Meaning |
|---|---|
| `_A`, `_B` | Variant |
| `_LOD0`–`_LOD3` | Level of detail |
| `_COL` | Collision |
| `_BC` | Base colour |
| `_N` | Normal |
| `_ORM` | Occlusion, roughness, metallic |
| `_E` | Emissive |
| `_MASK` | Mask |
| `_2K`, `_1K`, `_512` | Texture size |
| `_SK` | Skeletal |
| `_ST` | Static |

### B.3 Examples

```
CHR_Rowan_Body_LOD0
ENM_Warden_Rifleman_LOD2
PRP_Crate_Wooden_A
TEX_Crate_Wooden_BC_1K
MAT_Crate_Wooden
ANM_Rowan_Walk_F
VO_Rowan_M01_001
DAT_Mission_M01
BENCH_Jungle
```

### B.4 Rules

1. No spaces in asset names.
2. No version numbers in asset names; versions live in the repository.
3. No personal names in asset names.
4. Names are ASCII.
5. The validator rejects violations.

---

## Appendix C — ScriptableObject schemas

### C.1 MissionDefinition

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Mission")]
public class MissionDefinition : ScriptableObject
{
    [Header("Identity")]
    public string id;
    public string title;
    public int act;
    public string regionId;
    public int estimatedMinutes;

    [Header("Content")]
    public ObjectiveDefinition[] objectives;
    public MissionTrigger[] triggers;
    public string[] dependencies;
    public SavePointDefinition[] savePoints;
    public string[] requiredAssets;
    public string[] testCaseIds;
}
```

### C.2 ObjectiveDefinition

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Objective")]
public class ObjectiveDefinition : ScriptableObject
{
    public string id;
    public string text;
    public ObjectiveType type;   // Primary, Optional
    public string targetId;
    public string completionFlag;
    public bool optional;
}
```

### C.3 MissionTrigger

```csharp
[Serializable]
public class MissionTrigger
{
    public string id;
    public TriggerType type;     // Enter, Interact, Item, Flag, Timer, Dialogue, Combat
    public string targetId;
    public string eventName;
    public bool repeatable;
}
```

### C.4 DialogueGraph

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Dialogue")]
public class DialogueGraph : ScriptableObject
{
    public string id;
    public string startNodeId;
    public DialogueNode[] nodes;
}

[Serializable]
public class DialogueNode
{
    public string id;
    public NodeType type;        // Line, Choice, Branch, Event, End
    public string speaker;
    public string text;
    public string audioId;
    public string nextId;
    public DialogueChoice[] choices;
    public string condition;
    public string effect;
}
```

### C.5 ItemDefinition

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Item")]
public class ItemDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    public ItemCategory category; // Resource, Tool, Evidence, Key, Component
    public float weight;
    public int maxStack;
    public Sprite icon;
    public bool droppable;
    public bool concealable;
}
```

### C.6 EnemyDefinition

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Enemy")]
public class EnemyDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    public float health;
    public float speed;
    public float sightRange;
    public float hearingRange;
    public float damage;
    public float accuracy;
    public float morale;
    public LootEntry[] loot;
}
```

### C.7 FrameDefinition

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Frame")]
public class FrameDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    public FrameField[] fields;
    public int totalSymbols;     // must be 64
    public int totalBits;        // must be 384
    public string demandFormula; // "110-10d" or "140-10d"
    public string requiredEvidence;
    public int minimumDisabledMasts;
    public bool requiresCounterweight;
}
```

### C.8 WeatherProfile

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Weather")]
public class WeatherProfile : ScriptableObject
{
    public string id;
    public float visibility;
    public float noiseMask;
    public float warmthDrain;
    public bool electronicsDead;
    public bool routesClosed;
    public AudioSnapshot snapshot;
}
```

### C.9 DifficultyProfile

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Difficulty")]
public class DifficultyProfile : ScriptableObject
{
    public string id;
    public float needsMultiplier;
    public float enemyDamageMultiplier;
    public float detectionMultiplier;
    public float resourceMultiplier;
}
```

### C.10 Validation rules

| Asset | Rule |
|---|---|
| Mission | Unique id, title, act, duration, objectives, tests |
| Objective | Unique id within mission, text, type |
| Dialogue | Start node exists, all next ids resolve |
| Item | Unique id, category, weight |
| Enemy | Unique id, positive health |
| Frame | 64 symbols, 384 bits, valid formula |
| Weather | Valid snapshot |
| Difficulty | Positive multipliers |

---

## Appendix D — Save schema

### D.1 Top level

```json
{
  "schemaVersion": 1,
  "gameVersion": "1.4.0",
  "build": "067",
  "savedAt": "2026-11-29T14:00:00Z",
  "playtimeSeconds": 18420,
  "meta": {},
  "player": {},
  "world": {},
  "story": {},
  "social": {},
  "signal": {}
}
```

### D.2 meta

| Field | Type | Notes |
|---|---|---|
| slot | int | 0–9 |
| difficulty | string | story, standard, hard, signalLoss |
| hudMode | string | minimal, standard, off |
| bindings | object | action to binding array |
| accessibility | object | settings |
| lastRegion | string | region id |

### D.3 player

| Field | Type | Notes |
|---|---|---|
| position | float[3] | world position |
| rotation | float[4] | quaternion |
| health | float | 0–100 |
| injuries | object[] | type, limb, severity |
| pain | float | 0–100 |
| needs | object | hydration, calories, warmth, rest |
| stamina | float | 0–100 |
| loadTier | string | light, loaded, heavy, overloaded |
| inventory | object[] | itemId, count, condition |
| belt | object[] | four slots |
| equipped | object | hands, back, body |
| pouchCondition | float | 0–100 |

### D.4 world

| Field | Type | Notes |
|---|---|---|
| region | string | current region |
| containers | object[] | id, searched |
| doors | object[] | id, state |
| routes | object[] | id, open |
| masts | object[] | id, live |
| weather | string | state |
| timeBand | string | dawn to night |
| fires | object[] | id, lit |

### D.5 story

| Field | Type | Notes |
|---|---|---|
| missionId | string | current mission |
| missionState | string | dormant to completed |
| objectives | object[] | id, complete |
| checkpoints | object[] | id, reached |
| flags | object[] | name, value |
| evidence | string[] | evidence ids |
| dialogueSeen | string[] | node ids |
| cinematicsSeen | string[] | cinematic ids |

### D.6 social

| Field | Type | Notes |
|---|---|---|
| trust | object | faction to 0–100 |
| allies | object[] | character, status |
| alert | int | 0–100 |
| killed | string[] | enemy ids |
| promises | object[] | id, kept |

### D.7 signal

| Field | Type | Notes |
|---|---|---|
| bankCharge | float | QU |
| componentDamage | object | A–D to 0–100 |
| custody | object | A–D to holder |
| frameSelected | string | frame id |
| counterweight | string | notOrdered, ordered, armed |
| coreCustody | string | tidewatch, noor, ostrander, psn |
| mode | string | hostile, terms, open |
| ending | string | clearSky, blackBox, openChannel, standingWatch |

### D.8 Migration

| From | To | Change |
|---|---|---|
| 1 | 2 | Add `pouchCondition` |
| 2 | 3 | Add `promises` |
| 3 | 4 | Add `coreCustody` |

### D.9 Rules

1. Every field has a default.
2. Missing sections are filled with defaults and logged.
3. Unknown fields are preserved, not discarded.
4. Migration is a pure function chain.
5. A save that fails migration falls back to the previous slot.

---

## Appendix E — Input map

### E.1 Keyboard and mouse

| Action | Primary | Secondary |
|---|---|---|
| Move | W A S D | Arrows |
| Look | Mouse | — |
| Sprint | Left Shift | — |
| Crouch | Left Ctrl | C |
| Jump or mantle | Space | — |
| Interact | E | — |
| Listen | Q | — |
| Tune left | Wheel down | Z |
| Tune right | Wheel up | X |
| Inventory | Tab | I |
| Map | M | — |
| Objectives | J | — |
| Quick 1–4 | 1 2 3 4 | — |
| Melee | Left Mouse | — |
| Aim | Right Mouse | — |
| Fire | Left Mouse | — |
| Reload | R | — |
| Pause | Esc | — |
| Skip | Space | — |

### E.2 Gamepad

| Action | Xbox | PlayStation |
|---|---|---|
| Move | Left stick | Left stick |
| Look | Right stick | Right stick |
| Sprint | L3 | L3 |
| Crouch | B | Circle |
| Jump | A | Cross |
| Interact | X | Square |
| Listen | LB | L1 |
| Tune | Right stick rotate | Right stick rotate |
| Inventory | Y | Triangle |
| Map | View | Touchpad |
| Objectives | Hold View | Hold Touchpad |
| Quick | D-pad | D-pad |
| Melee | RB | R1 |
| Aim | LT | L2 |
| Fire | RT | R2 |
| Reload | X hold | Square hold |
| Pause | Menu | Options |

### E.3 Rules

1. Every action is rebindable.
2. Two bindings per action.
3. Prompts swap on last input.
4. Sensitivity is separate for camera, aim and tuning.
5. Invert Y is per camera mode.

---

## Appendix F — Performance budget tables

### F.1 Frame

| Budget | 60 fps | 30 fps |
|---|---|---|
| CPU frame, concurrent | 8.0 ms | 12.0 ms |
| GPU frame, critical path | 12.0 ms | 30.0 ms |
| Present and sync overhead | 4.0 ms | 1.3 ms |
| Budgeted frame | 16.0 ms | 31.3 ms |
| Frame limit | 16.6 ms | 33.3 ms |
| Margin | 0.6 ms | 2.0 ms |

### F.2 Rendering

| Metric | Exterior | Interior |
|---|---|---|
| Draw calls | 1,800 | 1,200 |
| Triangles | 2.5 M | 1.8 M |
| Shadow casters | 250 | 150 |
| Real-time lights | 12 | 16 |
| Decals | 64 | 64 |
| Particles | 2,000 | 1,500 |
| Foliage | 25,000 | 2,000 |

### F.3 Memory

| Pool | Budget |
|---|---|
| VRAM | 6.5 GB |
| System RAM | 9.3 GB |
| Managed heap | 1.5 GB |
| Streaming cache | 1.0 GB |

### F.4 Load

| Operation | Target |
|---|---|
| Boot to menu | 20 s |
| Region transition | 1.5 s |
| Save | 0.5 s |
| Load | 2.0 s |

All values are targets, not measurements.

---

## Appendix G — Risk register

| # | Risk | Likelihood | Impact | Mitigation | Owner |
|---|---|---|---|---|---|
| R01 | Official assets not acquired | High | High | Manual path, fallback assets | Producer |
| R02 | Scope exceeds team | High | High | Slice protected, cut order | Producer |
| R03 | Frame console too complex | Medium | High | Physical UI, live totals, tutorial | Design |
| R04 | Performance below target | Medium | Medium | Budgets, tiers, profiling | Technical Art |
| R05 | Windows untested | Medium | High | Borrow hardware, cloud smoke | Producer |
| R06 | Narrative drift | Medium | High | §E matrix, dual sign-off | Narrative |
| R07 | Save corruption | Low | High | Versioned schema, migration tests | Engineering |
| R08 | Audio masks Listen | Medium | Medium | Snapshot mix, accessibility mode | Audio |
| R09 | Docs outrun build | Medium | High | Provenance labels, audit | Creative |
| R10 | Bridge licence breach | Low | High | Treat as attribution, credits | Producer |
| R11 | Voice recording slips | Medium | Medium | Temp VO, subtitles | Audio |
| R12 | Streaming hitch | Medium | Medium | Budgets, hysteresis | Technical Art |
| R13 | AI feels unfair | Medium | High | Readable states, no wall sight | Design |
| R14 | Mission soft-lock | Medium | High | Fallback routes, test matrix | QA |
| R15 | Ending unreachable | Low | High | Gate tests, fixtures | Design |
| R16 | Asset scale wrong | Medium | Medium | Import validator | Technical Art |
| R17 | Shader variant explosion | Medium | Medium | Stripping, measurement | Technical Art |
| R18 | Controller rebinding bug | Low | Medium | One action asset, tests | Engineering |
| R19 | Cinematic skip breaks state | Medium | High | Post-state restore tests | Engineering |
| R20 | Team member unavailable | Medium | High | Role merge, schedule extension | Producer |

### G.1 Review cadence

Risks are reviewed at every milestone and whenever a dependency changes. A risk without an owner is removed from the register or assigned one.

---

## Appendix H — Glossary

| Term | Meaning |
|---|---|
| Array | The seven-mast communication system and the Tower that drives it |
| Bank | The 130 QU energy store: 10 QU buffer plus six 20 QU cells |
| Burst | The 0.4 s transmission of one 64-symbol frame |
| Cell | One 20 QU storage unit; six exist |
| Component | One of four Relay Chain parts A–D |
| Counterweight | The mechanism that seals the Throat |
| Custody | Who holds a component or the Ledger Core |
| D12 | The twelve-minute quiet window between M28 and M29 |
| Demand | The energy a frame requires, 110 − 10d or 140 − 10d |
| d | Number of disabled masts, 0–7 |
| Disclosure | The frame that carries a claim digest and a 56-bit signature |
| Envelope | The bank's 130 QU delivery capacity |
| FEC | Forward error correction; 18/36, 22/88, 14/56 |
| Frame | One 64-symbol, 384-bit transmission unit |
| Handover | The disclosure frame with an evidence tag and authority block |
| Hard Pulse | The 40 s electronic silence that recurs four times a day |
| Ledger Core | The Meridian record of wrecks, windows and payments |
| Listen | The verb that rebalances the mix toward signal |
| Open Mode | The lawful handover that requires the Counterweight |
| Oversight | The supervision block in the Standing Watch frame |
| PSN | Postal Signals Network, the fictional rescue authority |
| QU | Quanta Unit, a fictional unit of energy only |
| Quiet Limit | The frame's demand on the island, expressed in QU |
| Quiet window | A scheduled period when the Hard Pulse is absent |
| Relay Chain | The four components that restore the Array |
| Sealed | The island state produced by the Counterweight |
| Signature | A 28-bit or 56-bit identifier, not cryptographic proof |
| Tag | A 32-bit evidence index, not a seal |
| Terms | The supervised mode that leads to Standing Watch |
| Throat | The resonant karst shaft under the Tower |
| Tier | Safe, Strain, Fracture or Sealed |
| Tidewatch | Rowan's wrist device: map, scan, log, signal |
| Vessa | The island |

---

*End of Part 2 appendices*
