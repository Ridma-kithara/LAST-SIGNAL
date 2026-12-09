# D23 — Consolidated Execution Report (v1.0)

**Record date:** 7 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Engine:** Unity 6 URP (`6000.6.7f1`, URP 17.6.0)
**Asset tool:** Blender 4.5.17 LTS (`/Applications/Blender.app`)
**Build host:** macOS x86_64, Intel i9-9980HK / 64 GB / AMD Radeon Pro 5500M 8 GB
**Determination:** **D23 IMPLEMENTED AND VERIFIED THE BLENDER-FIRST ASSET SET AND THE FULL M7–M30 MIDDLE CAMPAIGN IN THE macOS INTEL BUILT PLAYER. THE PHASE REMAINS PARTIALLY COMPLETE AGAINST THE FULL BRIEF: NO APPROVED VOICE, SCORE OR FINAL MIX, NO FACIAL BLENDSHAPES, NO UNIQUE COSTUME SCULPTS OR SCANNED LIKENESSES, NO WINDOWS OR APPLE SILICON RUNTIME PROOF ON THIS HOST, AND `GOV-09` REMAINS BLOCKED.**

---

## A. Executive summary

D23 built on the preserved D21/D22 baseline and delivered four things that did not
exist at the end of D22:

1. **A Blender-first sourced asset set.** 13 canonical cast members, 4 missing
   canonical wildlife species and 15 story props were modelled, rigged and exported
   from Blender 4.5.17 LTS as project-owned assets. Each cast member carries a
   180-bone humanoid rig, five fingers per hand, three LODs (about 32.5k / 13.8k /
   6.0k triangles) and nine locomotion/interaction actions. Each animal carries a
   generic rig, three LODs and 4–9 actions. Each prop carries authored LODs and PBR
   material partitions.
2. **A repeatable Blender → Unity 6 URP pipeline.** `D23AssetPipeline.BuildAll`
   imports the FBX under the Unity model importer, builds humanoid/generic avatars,
   creates animator controllers with the exported clips, builds tinted URP materials
   on the project-owned P01 texture set, assembles LOD prefabs under `Resources/D23`,
   writes provenance records, removes the transient raw FBX resource copy and emits
   `D23_ASSET_PIPELINE_MANIFEST.json`. Final run: **characters=13, wildlife=4,
   props=15, failures=0**.
3. **The canonical M7–M30 middle campaign.** 24 missions and 192 objectives were
   authored from Story Bible §H.2–§H.6 into `D23ContentBuilder`, appended to the
   shipped catalogue without changing M1–M6, and chained M1→M30 with automatic
   hand-off. Runtime stations, item grants, cast placement, wildlife placement and
   the Quiet Limit gauge are live in the built island.
4. **Real runtime integration and natural ending hand-off.** Objective stations
   instantiate the matching Blender prop, wildlife prefabs wander their home sites,
   the recovered Field Cutter equips on the rig hand, and M30 completion writes the
   canonical `burst.completed` / frame state that the existing D22 resolver reads to
   start C11–C14. No fifth ending and no resolver change were introduced.

The final macOS Intel built player passed **110 / 110** `-verifyD23` checks with 0
failures, including 30/30 campaign completion, 192 D23 objectives, 13 cast prefabs,
4 wildlife prefabs, 15 props, 51 placed animals, placed quest props, Field Cutter
equip, quiet-limit gauge, snapshot round-trip and the M30 → C11 ending hand-off.

D23 does **not** claim approved voice acting, score, final mix, facial animation,
lip-sync, unique scanned likenesses or hero-quality set dressing. Those remain open
and are recorded in the defect register.

---

## B. Source authority and canon preservation

| Source | Status | SHA-256 |
|---|---|---|
| Story Bible v1.5 (incl. §H.2–§H.6 middle campaign) | authoritative, read-only | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |
| Production Bible v1.4 (incl. §K.11 ending structure) | authoritative, read-only | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` |
| `Documentation/Final/` | untouched | D23 wrote nothing there |
| D21 and D22 evidence | preserved | D22 manifest re-verified 80/80; release tree 1,243/1,243 |

Canon constants were not altered: 214 km² island, 70.3 km² playable, 143.7 km²
scenic, ~22×14 km, Mount Vessa exactly 780 m, Cormorant Tower 96 m, 260×260 m
playable slice, relay hut/mast at `(22, -14)`. The middle campaign uses the
approved Act 2–5 regions and the approved ending IDs **C11 Clear Sky, C12 Black Box,
C13 Open Channel, C14 Standing Watch** at their canonical durations
2:00 / 2:00 / 2:20 / 2:20.

New middle-campaign decisions are recorded in D23 working documents, not in the
approved opening/ending material. No reference asset, text, audio or frame from
*Alan Wake Remastered* entered the project; the local cracked copy was not inspected.

---

## C. What was implemented

| Area | Implementation | Built-player evidence |
|---|---|---|
| Mission table | `D23MissionTable.cs`; 24 missions, 192 objectives from §H.2–§H.6 | 30/30 chain and 192 objectives checked |
| Mission authoring | `D23ContentBuilder.BuildAll`; dialogue, encounters, objectives, hand-offs | catalogue 30 missions, validation errors 0 |
| Campaign world | `D23CampaignWorld`; region anchors, stations, cast, wildlife, gauge | stations 7/7 in M7, 51 animals, dry terrain |
| Stations | `D23ObjectiveStation`; interact, item grant, lore, event routing | real interaction completes objective |
| Props in world | Blender prop prefab instantiated per item objective | quest props counted on M7 stations |
| Cast in world | Blender cast prefab per mission cast entry | `D23_NPC_Pell` rig/skin check at M8 |
| Wildlife | 4 species, 51 ambient instances, land/sea height handling | prefabs rigged/LOD, 51 placed |
| Field Cutter | `D23EquipmentView`; equip/unequip blend to hand or camera | equipped on `GRIP_RightHand` |
| Quiet Limit | `D23QuietLimitGauge` from end of M7 | present at M7 and after campaign |
| Ending hand-off | M30 writes `burst.completed`; D22 resolver plays C11–C14 | resolver starts C11 |
| Assets | `D23AssetPipeline`; FBX → avatar → controller → materials → LOD prefabs | 32/32 assets imported, 0 failures |
| Provenance | `PROV23_*` assets on every prefab; registers per category | provenance references recorded |
| Build | `D23Build.BuildMacIntel` | 0 errors, 1 warning, runtime tested |

### C.1 Mission table (M7–M30)

| Act | Missions | Objectives |
|---|---|---:|
| 2 — Greenroof / Silverfall / Meridian | M7–M12 | 47 |
| 3 — Meridian Vault / Hollows | M13–M18 | 45 |
| 4 — Wreck Harbor / Tideline / Cinder Ridge | M19–M25 | 67 |
| 5 — Lumen / Cormorant Tower | M26–M30 | 33 |
| **Total** | **24 missions** | **192** |

Titles, regions, durations and objective text are recorded in
`Assets_Custom/Exports/D23_MISSION_TABLE.json` and
`Evidence/D23/D23_CAMPAIGN_CONTENT_MANIFEST.json`.

---

## D. What was verified, and where

| Verification | Environment | Result |
|---|---|---:|
| `-verifyD23` (final) | Built macOS Intel player | **110 / 110 passed, 0 failed** |
| Blender character validation | Blender 4.5.17 LTS | 13 characters, 0 failures |
| Blender wildlife validation | Blender 4.5.17 LTS | 4 animals, 0 failures |
| Blender prop validation | Blender 4.5.17 LTS | 15 props, 0 failures |
| Unity asset import | Unity 6 batchmode | 32 assets, 0 failures |
| D22 regression suite on D23 build | Built macOS Intel player | **96 / 96 passed, 0 failed** |
| macOS Intel build | Unity 6 batchmode | Success, 0 errors, 1 warning |

`-verifyD23` asserts, among other things:

- the shipped catalogue holds 30 missions and every M7–M30 objective resolves to a
  mission event;
- all 13 cast prefabs load with 156 skinned LOD meshes, controllers, LODGroups and
  URP materials;
- all 4 wildlife prefabs load rigged and LOD-switched, and 51 animals are placed;
- all 15 props load with LODGroups, and quest props are physically placed on M7
  stations;
- M7 builds seven dry stations, a real station interaction completes an objective,
  and the recovered Field Cutter equips on the rig;
- the Quiet Limit gauge exists at M7 and survives the campaign;
- a mission snapshot round-trips with M7 complete and M8 active;
- M8 spawns the Blender cast prefab with rig and skin;
- the full M1–M30 chain completes 30/30 in the built player;
- M30 writes `burst.completed` and the canonical resolver starts C11;
- the campaign leaves no mission active after M30.

### D.1 Evidence index

`Documentation/04_Audit/Evidence/D23/`:

| File | Contents |
|---|---|
| `D23_BUILT_VERIFY.log` | full 110-check built-player log |
| `D23_BUILT_PLAYER_VERIFICATION.json` | machine-readable result (110/0) |
| `D23_ASSET_IMPORT.log` | 32-asset import run |
| `D23_ASSET_PIPELINE_MANIFEST.json` | prefab, source, detail and clip per asset |
| `D23_BUILD_macOS_Intel.json` / `.log` | build result, size, warnings, runtime flag |
| `D23_CAMPAIGN_CONTENT_MANIFEST.json` | mission/objective content snapshot |
| `D23_M7_QUIET_LIMIT.png` | M7 station/gauge capture (4096×2560) |
| `D23_ASSET_LINEUP.png` | off-screen built-player render of two cast members, goat, gull, cutter, bank cell and radio |
| `D23_CAMPAIGN_COMPLETE.png` | post-campaign capture (4096×2560) |
| `Characters/` | 13 Blender preview renders |
| `Wildlife/` | 4 Blender preview renders |
| `Props/` | 15 Blender preview renders |
| `D23_EVIDENCE_MANIFEST.sha256` | evidence/source integrity manifest |

### D.2 Integrity

`D23_EVIDENCE_MANIFEST.sha256` records the SHA-256 of the D23 reports, evidence,
asset registers, mission table, Blender sources, Unity prefabs, controllers,
materials and provenance records: **245 entries, 245 / 245 OK**. The release tree
checksum `Checksums/D23_RELEASE_SHA256.txt` covers every file in the Intel app
bundle: **316 entries, 316 / 316 OK**. Verification used `shasum -a 256 -c` from
the project root and the release root; both exited `0`. The D21/D22 evidence
manifests were re-run separately and still pass (80/80 project evidence,
1,243/1,243 release tree), proving D23 did not overwrite the prior phases.

---

## E. Build matrix

| Platform | Architecture | Backend | Size | Warnings | Runtime tested |
|---|---|---|---:|---:|---|
| macOS Intel | x86_64 | Mono2x | 817,374,992 B | 1 | **Yes** |
| macOS Apple Silicon | arm64 | IL2CPP | not built this phase | — | No (no host) |
| Windows x64 | x86_64 | Mono2x | not built this phase | — | No (no host) |

The size increase over D22 (774,099,093 B) is the imported cast, wildlife, props,
controllers, materials and provenance records. The single warning are the existing
Intel/deprecation, shader-variant and prefab material notices; there were no errors.

---

## F. Blender asset delivery

| Category | Count | Evidence |
|---|---:|---|
| Canonical cast | 13 | `D23_CHARACTER_REGISTER.json`, `Characters/*.png` |
| Canonical wildlife | 4 | `D23_WILDLIFE_REGISTER.json`, `Wildlife/*.png` |
| Story props / weapons | 15 | `D23_PROP_REGISTER.json`, `Props/*.png` |
| **Total** | **32** | `D23_ASSET_PIPELINE_MANIFEST.json` |

Every asset keeps its editable `.blend` source under
`Assets_Custom/Blender/D23/`, its FBX export under `Assets_Custom/Exports/D23/`,
its Unity import under `Assets/_Project/Art/D23/Models/`, and its shipped prefab
under `Assets/_Project/Resources/D23/`. The transient raw FBX resource copy is
deleted after prefab authoring so `Resources.Load` cannot resolve two assets with
the same name.

Known asset limits are explicit:

- cast shares the project-owned P01 head topology and garment pattern with
  per-character proportions and tints; it is procedural, not a scanned likeness;
- no facial blendshape set and no lip-sync;
- no approved voice or performance;
- wildlife is a project-owned procedural interpretation, not a scan;
- the in-house Military Radio prop does **not** close the acquisition requirement
  `GOV-09`, which stays `BLOCKED / PAID_NOT_ACQUIRED`.

---

## G. Preservation and non-regression

- `Documentation/Final/` was not modified.
- D21/D22 evidence, builds, reports, checksums and archives were not overwritten.
- The D22 built-player suite re-ran on the D23 build at **96/96**, then the D22
  evidence directory was restored from backup so its records are unchanged.
- The D22 manifest re-verifies 80/80 and the release checksum tree 1,243/1,243.
- M1–M6 catalogue entries are preserved byte-for-byte in content terms; D23 only
  appends M7–M30 and the 14 quest/component items.
- The ending resolver, ending library and C11–C14 presentation were not edited.

---

## H. Remaining work and blockers

| ID | Item | Status |
|---|---|---|
| D23-D01 | Approved voice cast, score and final mix | **BLOCKED** (not supplied) |
| D23-D02 | Facial blendshapes and lip-sync | **OPEN** (not produced) |
| D23-D03 | Unique costume sculpts / scanned likenesses | **OPEN** (procedural cast) |
| D23-D04 | Hero-quality set pieces and cinematics for M7–M30 | **OPEN** (provisional runtime geometry) |
| D23-D05 | Windows x64 runtime verification | **BLOCKED** (no host) |
| D23-D06 | Apple Silicon runtime verification | **BLOCKED** (no host) |
| D23-D07 | `GOV-09` military radio acquisition | **BLOCKED / PAID_NOT_ACQUIRED** |
| D23-D08 | Full behaviour trees for wildlife | **OPEN** (ambient wander only) |

These are recorded as open or blocked, not as completed.

---

## I. Determination

D23 meets its core acceptance target in the only environment available: the built
macOS Intel player contains the Blender-sourced cast, wildlife and props, the full
playable M7–M30 campaign, working station/item/equip/gauge/save behaviour and a
natural M30 → canonical ending hand-off, all verified by 110/110 built-player
checks. The phase is **PARTIALLY COMPLETE** against the whole brief because voice,
score, facial animation, hero art and cross-platform runtime proof remain absent or
blocked.
