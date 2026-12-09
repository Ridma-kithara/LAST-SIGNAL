# D23 — Story-to-Object Coverage Register (v1.0)

**Record date:** 7 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Scope:** the M7–M30 middle campaign, its cast, items, props, wildlife and runtime
evidence. Approved opening (M1–M6) and endings (C11–C14) are unchanged.

---

## A. Authority and chain

| Link | Authoritative source |
|---|---|
| Story | Story Bible v1.5 §H.2–§H.6 (approved middle campaign) |
| Mission table | `Assets_Custom/Exports/D23_MISSION_TABLE.json`, `Data/D23MissionTable.cs` |
| Catalogue authoring | `Editor/D23ContentBuilder.cs` → shipped `Phase6ContentCatalog` |
| Runtime host | `UI/D23CampaignWorld.cs`, `Gameplay/D23ObjectiveStation.cs` |
| Props/cast/wildlife | Blender sources → Unity prefabs under `Resources/D23` |
| Player proof | `UI/D23Verification.cs` → `Evidence/D23/D23_BUILT_VERIFY.log` |

The chain is: **story section → mission → objective → station → item/prop prefab →
Blender source/register → built-player check.** No objective, item or prefab exists
without a source in the table or register.

---

## B. Mission coverage (24 missions, 192 objectives)

| ID | Title | Location | Min | Cast | Item props placed |
|---|---|---|---:|---|---|
| M7 | THE CUTTER | Greenroof Jungle | 12 | — | Cutter Battery, Field Cutter |
| M8 | GREEN ROOF | Greenroof Jungle | 14 | Pell | — |
| M9 | THE SILVERFALL SPILLWAY | Silverfall Dam | 18 | — | Power Regulator, Solvent |
| M10 | THE HARD PULSE | Dam control annex | 12 | — | — |
| M11 | THE FLOODED WARD | Meridian Annex outskirts | 12 | — | — |
| M12 | THE FARADAY POUCH | Meridian Annex laboratory | 12 | — | Faraday Pouch |
| M13 | VAULT 9 | Meridian Annex | 18 | Isha | Final Amplifier Tetrode |
| M14 | THE QUIET WARDENS | Annex service road | 12 | — | Warden Route Order |
| M15 | THE LISTENERS' PATH | Hollows outer path | 14 | Cantor | — |
| M16 | THE CANTOR'S TERMS | Hollow Choir settlement | 18 | Cantor | Gallery Page |
| M17 | THE WATER UNDER STONE | Hollows lower passage | 16 | — | Gallery Page |
| M18 | THE COUPLING NICHE | Hollows trade passage | 16 | — | Coupling Assembly |
| M19 | THE DRY DOCK | Wreck Harbor | 16 | Kestrel, Hal | Bank Cell |
| M20 | THE MANIFEST | Wreck Harbor / Harbor Office | 16 | Kestrel, Hal | Bank Cell, Ledger Copy |
| M21 | THE SECOND STASH | Tideline backcountry | 14 | Miri, Isha | — |
| M22 | THE DINNER | Tideline Camp safehouse | 16 | Ostrander, Nuwan, Miri, Isha, Vask | Operator Key |
| M23 | THE WITHDRAWAL | Tideline approach / stash road | 16 | Isha, Miri | — |
| M24 | THE ASH TRAIL | Cinder Ridge | 16 | Nuwan | Mast Coupling |
| M25 | THE RIDGE LINE | Cinder Ridge / Switchyard | 16 | Isha, Nuwan | Bank Cell |
| M26 | THE REUNION | Lumen Station / Cormorant Tower | 19 | Noor | Coupling Assembly, Final Amplifier Tetrode, Retune Model |
| M27 | THE MAST HEAD | Cormorant Tower mast head | 16 | — | Mast Coupling |
| M28 | THE LEDGER | Lumen records vault | 18 | Noor, Vask | Ledger Copy, Retune Model |
| M29 | THE LONG NIGHT | Cinder Ridge / Cormorant Tower | 28 | Noor, Vask, Strand | — |
| M30 | ONE LAST CHANCE | Hollows / Lumen / Cormorant Tower | 45 | Noor, Ostrander, Cantor, Vask | Gallery Page |

Item placement is resolved from the objective wording by
`D23CampaignWorld.ResolveGrant`; the table lists the props that actually appear on
the active mission's stations.

---

## C. Item and prop coverage

| Item ID | Prop prefab | Missions | Gameplay |
|---|---|---|---|
| `field_cutter` | `PROP_FieldCutter` | M7 | Equip on rig, cutting swing (44° arc) |
| `cutter_battery` | `PROP_CutterBattery` | M7 | Cutter repair component |
| `solvent` | `PROP_SolventCan` | M9 | Gate mechanism component |
| `power_regulator` | `PROP_PowerRegulator` | M9 | Dam relay component A |
| `final_amplifier_tetrode` | `PROP_FinalAmplifierTetrode` | M13, M26 | Array component B |
| `coupling_assembly` | `PROP_CouplingAssembly` | M18, M26 | Array component C |
| `mast_coupling` | `PROP_MastCoupling` | M24, M27 | Array component D |
| `bank_cell` | `PROP_BankCell` | M19, M20, M25 | Lumen bank cells |
| `faraday_pouch` | `PROP_FaradayPouch` | M12 | Shielded carry item |
| `gallery_page` | `PROP_GalleryPage` | M16, M17, M30 | Evidence page |
| `warden_route_order` | `PROP_WardenRouteOrder` | M14 | Evidence route order |
| `operator_key` | `PROP_OperatorKey` | M22 | Cormorant panel key |
| `retune_model` | `PROP_RetuneModel` | M26, M28 | Retune evidence model |
| `ledger_copy` | `PROP_LedgerCopy` | M20, M28 | Requisition ledger copy |
| — | `PROP_MilitaryRadio` | Wreck Harbor, Lumen Station | Static set dressing (not `GOV-09`) |

Every one of the 14 campaign items has an authored Blender prop. The 15th prop is
static dressing. `GOV-09` remains **BLOCKED / PAID_NOT_ACQUIRED**; the in-house radio
does not close it.

---

## D. Cast coverage

| Character | Missions | Runtime evidence |
|---|---|---|
| Noor | M26, M28, M29, M30 | prefab + placement |
| Ostrander | M22, M30 | prefab + placement |
| Strand | M29, M30 | prefab + placement |
| Kestrel | M19, M20 | prefab + placement |
| Maren | (canonical cast; no middle-mission appearance) | prefab available |
| Nuwan | M22, M24, M25 | prefab + placement |
| Isha | M13, M21, M22, M23, M25 | prefab + placement |
| Cantor | M15, M16, M30 | prefab + placement |
| Pell | M8 | built-player rig/skin check |
| Vask | M22, M29, M30 | prefab + placement |
| Miri | M21, M22, M23 | prefab + placement |
| Hal | M19, M20 | prefab + placement |
| Rusk | (canonical cast; no middle-mission appearance) | prefab available |

All 13 prefabs load in the built player with rig, skin, LODs and URP materials;
M8 `D23_NPC_Pell` is additionally checked in the world with its Animator and
SkinnedMeshRenderer. Maren and Rusk are canonically deceased; their assets exist
for the approved flashback/ending context but are not spawned as middle-mission NPCs.

---

## E. Wildlife coverage

| Region | Species placed |
|---|---|
| Wreck Coast | Gull, Ship Rat |
| Tideline Camp | Gull, Ship Rat |
| Greenroof Jungle | Feral Goat, Ship Rat |
| Silverfall Dam | Feral Goat |
| Meridian Annex | Ship Rat, Gull |
| Wreck Harbor | Gull, Reef Eel, Ship Rat |
| The Hollows | Ship Rat, Feral Goat |
| Cinder Ridge | Feral Goat |
| Lumen Station | Ship Rat |
| Cormorant Tower | Gull |

Built-player result: **51 animals** placed with LODs and ambient wander; the reef eel
stays at sea level, land animals follow terrain height.

---

## F. Objective and station behaviour

`D23ObjectiveStation` supports `Use`, `Recover`, `Read` and `Talk` verbs. Each
station:

- carries the objective text and optional lore for `Read`;
- grants the resolved item and satisfies the objective through the shipped
  `MissionService` path;
- shows the matching Blender prop at the station;
- rebuilds when the active mission changes.

The built-player check drives a real station interaction rather than calling the
mission API directly, proving the shipped interaction path works.

---

## G. Ending hand-off

M30 has no invented continuation. On completion `D23CampaignWorld` writes
`burst.completed=true`, `masts.disabled=7` and default frame/core values if unset,
then calls the existing `D22EndingService.ResolveAndPlay`. The canonical
`EndingResolver` selects C11–C14 from real campaign state. The built player observes
`CurrentClipId = C11`. No fifth ending, no modified precedence, no edited C11–C14
content.

---

## H. Evidence cross-reference

| Claim | Evidence |
|---|---|
| 30 missions and 192 D23 objectives | `D23_BUILT_VERIFY.log` (chain + objective checks) |
| 13 cast prefabs with rig/skin/LOD/URP | built-player cast checks |
| M8 cast spawned | `D23_NPC_Pell` check |
| 4 wildlife prefabs, 51 placed | built-player wildlife checks |
| 15 props, LODs, placed on stations | built-player prop checks |
| Field Cutter equip and cutting swing | built-player equip + swing checks |
| Quiet Limit gauge | M7 + post-campaign checks |
| Snapshot round-trip | M7 complete / M8 active check |
| M30 → ending | `burst.completed` + C11 resolver checks |
| Import provenance | `D23_ASSET_PIPELINE_MANIFEST.json` |
| Visual proof of cast/wildlife/props | `D23_ASSET_LINEUP.png` off-screen built-player render |
