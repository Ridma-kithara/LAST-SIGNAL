# P01 — Rowan Character Foundation — Evidence Report v1.1 (P01-VIS)

| Field | Value |
|---|---|
| Prompt | **P01 — Rowan and shared character foundation**, P01-VIS visual finalization batch |
| Authority | `Documentation/04_Audit/Evidence/P01/P01_VIS_OWNER_AUTHORIZATION_v1.0.md` (owner authorization for P01-VIS) |
| Requirements in scope | `CHR-01`, `CHR-02`, `CHR-03`, `CHR-24`, `CHR-26` only |
| Dataset | **Reissued**: `REQUIREMENT_DATASET.json` / `.csv` v1.5, five rows only |
| P02–P23 started | **No** |
| Report date | 2026-12-05 |
| Supersedes | `P01_EVIDENCE_REPORT_v1.0.md` (preserved unchanged) |
| Overall disposition | **CHR-02 and CHR-03 VERIFIED_COMPLETE; CHR-01, CHR-24, CHR-26 remain partial / approval-gated.** |

## 1. Executive summary

P01-VIS rebuilt the Rowan asset and fixed the visual defects found in the P01
v1.0 review. The final asset is **59,282 / 32,478 / 13,786 / 6,000 triangles**
across four LODs, **1.735 m** tall, with **180 bones**, **40 facial shapes**,
**4 material families**, a valid Unity Humanoid (9 clips), six hit volumes, and
4K head / 2K body / 1K gear / 2K hair PBR maps.

All gates were re-run against this exact build: Blender validation 0 failures;
Phase 5 validation **160 / 0**; EditMode **89 / 89**; PlayMode **35 / 35**;
macOS build **Succeeded**; built-player smoke `[SMOKE] COMPLETE failures=0 exit=0`.

The earlier cyan shoulder/chest artefact is gone (rigid watch binding plus dark
watch glass; **0** bright-teal pixels across all six engine views, versus 368 /
155 / 4,052 in the three views that previously showed it). The eyes now read
with a visible iris and pupil, the neck/armhole seams are closed, and the hair
and gear were reworked.

The asset is still a **stylised project-owned procedural character, not a
photoreal AAA hero**. That residual visual gap is recorded in §8 and is why
`CHR-01` is not marked complete. No approval or acceptance is invented.

## 2. Scope and exclusions

Only the five rows above were touched in the dataset. No named NPC was built and
no P02–P23 work was started. Bibles, the official asset register, the Phase 6
scene, other requirement rows, save schema and unrelated systems were not
edited. `Documentation/Final` deliverables were not overwritten; only the
markdown delivery report received a dated addendum (§10).

## 3. Final asset facts

| Property | Final value | Evidence |
|---|---|---|
| Height | **1.7351 m** (tolerance 1.70–1.75) | `Assets_Custom/Exports/P01_CHARACTER_VALIDATION.txt` |
| LOD triangles | **59,282 / 32,478 / 13,786 / 6,000** | register + validation |
| LOD0 budget | ≤ 60,000 and realistic class | Blender validation + EditMode |
| LOD3 budget | ≤ 6,200 | Blender validation + EditMode |
| Materials | **4** — body, head, hair, gear | register + EditMode |
| Textures | 4K head, 2K body, 2K hair, 1K gear; albedo + normal + roughness | `Art/Textures/P01/Character/` |
| Skeleton | **180 bones**, 30 finger bones | register + validation |
| Facial shapes | **40** (15 visemes + 25 expression controls) | register + EditMode + PlayMode |
| Clips | 9 canonical clips | Unity import + PlayMode |
| Hit volumes | 6 authored volumes | Phase 5 validation |
| Avatar | Valid Unity **Humanoid**, retargets a muscle pose | Phase 5 validation + EditMode |
| Blend/FBX | `Assets_Custom/Blender/Phase5/Character/CHR_Rowan_Phase5.blend`; FBX SHA-256 `a366e6ca91a8e907d03a02060782f62ccd5901a53442e4fee576196c08190c6f` (source and Unity copy identical) | manifest |
| Scene | `Island_Phase6.unity` SHA-256 `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` (unchanged) | build report + manifest |

## 4. Implemented changes (files)

| Area | Change | File |
|---|---|---|
| Face | Deeper eye sockets; skin-toned socket backing moved behind the eyeball; almond aperture with thinner lids; surface-hugging brows/lips; ears reworked; authored iris and pupil caps so gaze reads in-engine | `UnityProject/Tools/P01/p01_meshes.py` |
| Hair | 240 swept cards, 22 fringe strands, 6 short flyaways, bun/ponytail cards; reduced sheen and roughness rebalanced | `p01_meshes.py`, `generate_p01_textures.py` |
| Hands | Palm, thenar/hypothenar, three-phalanx fingers with knuckles/nails, thumb and wrist connector | `p01_meshes.py` |
| Gear | Inner torso shell, neck-base/collar fills, armhole plugs, continuous shirt-to-neck surface; pack roll and short shoulder straps; removed floating placket, chest buckles, cargo box and heel block; slimmer trousers/seat/boots | `p01_meshes.py` |
| Gear fix | Tidewatch rigidly bound to the `Watch` bone (distance weighting had pulled it toward the sleeve/trouser bones); watch screen changed from bright teal emissive to dark glass | `UnityProject/Tools/P01/generate_p01_rowan.py`, `p01_meshes.py`, `generate_p01_textures.py` |
| Materials | Dew gloss reduced, hair sheen and smoothness lowered, normal strength tuned for new geometry | `Phase5AssetPipeline.cs` |
| Rig | Eyeballs bound to the Head bone; `EyeL`/`EyeR` no longer mapped to the Humanoid eye slots (Unity's retarget pre-rotation was spinning the authored iris sideways) | `Phase5AssetPipeline.cs`, `generate_p01_rowan.py` |
| Textures | Face wrinkles/crow's feet/nasolabial/nostrils; hand creases/nail beds; gear stitching/pocket/knee wear/boot welt; stronger normal maps; eye sclera/iris/lip treatment | `generate_p01_textures.py` |

No new third-party or purchased asset was used. All work is original and
project-owned, generated procedurally in Blender 4.5.17 LTS.

## 5. Before / after visual evidence

| Item | P01 v1.0 | P01-VIS v1.1 |
|---|---|---|
| Cyan shoulder/chest artefact | 368 teal px (upper body), 155 (full body), 4,052 (three-quarter face) | **0 / 0 / 0**, and 0 in all six engine views |
| Eyes | White rectangle with a tiny offset pupil | Visible green iris and black pupil with sclera |
| Shoulder/neckline | Open seam showing background | Continuous shirt-to-neck surface with filled armhole/neck rings |
| Hair | Sparse spiky cards | 240 cards + fringe + flyaways with lower sheen |
| LOD0 / LOD3 | 51,028 / 4,810 tris | 59,282 / 6,000 tris |
| Watch | Displaced bright screen near the shoulder | Locked to the wrist as dark glass |

Teal threshold used for the regression check: `g > 120 && g > r + 40 && b > r + 20 && b > 90`.
Evidence: `Documentation/04_Audit/Evidence/P01/engine/P01_ENGINE_*.png` (six
views) and `Documentation/04_Audit/Evidence/P01/character/CHR_Rowan_P01_*.png`
(LOD0–LOD3, front, back, side, face, three-quarter, hand).

## 6. Requirement-by-requirement outcome

### 6.1 `CHR-01` — realistic Rowan model — **PARTIALLY_IMPLEMENTED**

All numeric G.2.1 budgets are met (triangles, materials, bones, shapes, LODs,
texture sizes) and the asset passes every technical gate. It is not photoreal
AAA: the shirt silhouette is tubular, hair is card-based, eyes use flat iris
caps, and hands and cloth remain simplified. Status is intentionally not
`VERIFIED_COMPLETE`.

### 6.2 `CHR-02` — Humanoid rig, skeleton and hit volumes — **VERIFIED_COMPLETE**

180 bones, 30 finger bones, valid Humanoid avatar, 9 clips, 6 hit volumes,
retarget verified. Phase 5 160/0, EditMode 89/89, PlayMode 35/35, smoke exit 0.

### 6.3 `CHR-03` — facial blend shapes and lip sync — **VERIFIED_COMPLETE**

40 shapes, `FacialRigController` and `AudioLipSync`; PlayMode viseme,
lip-sync and canonical-clip tests pass.

### 6.4 `CHR-24` — shared hair/cloth shaders — **REQUIRES_OWNER_APPROVAL**

The shared `LAST SIGNAL/Character Surface` shader is implemented and used by
hair and gear, with `_HairSheen`, `_WetGloss`, `_WornContrast` and weather
globals, and is covered by EditMode. No owner approval is recorded, so the row
is approval-gated rather than complete.

### 6.5 `CHR-26` — four-level LODs — **PARTIALLY_IMPLEMENTED**

Rowan now has four LODs at 59,282 / 32,478 / 13,786 / 6,000 with descending
screen heights, imported as a 4-level LODGroup and visually reviewed. Named-NPC
LOD sets do not exist, so the row's player-and-named-NPC acceptance is partial.

## 7. Test, build and smoke evidence

| Gate | Result | Artifact |
|---|---|---|
| Blender asset validation | **0 failures, RESULT: PASS** | `Assets_Custom/Exports/P01_CHARACTER_VALIDATION.txt` |
| Unity P01 import | Humanoid, 9 clips, 4 LOD levels, 40 shapes, no compile errors | `Evidence/P01/logs/P01_VIS_UNITY_IMPORT_v1.1.log` |
| Phase 5 validation | **160 passed, 0 failed** | `Documentation/04_Audit/PHASE_5_VALIDATION_REPORT.txt` |
| EditMode | **89 / 89 passed, 0 failed** | `Evidence/P01/engine/P01_EDITMODE_RESULTS.xml` |
| PlayMode | **35 / 35 passed, 0 failed** | `Evidence/P01/engine/P01_PLAYMODE_RESULTS.xml` |
| macOS build | **Succeeded**, 766,248,093 bytes, 46.06 s, 0 errors, 1 audited warning | `Documentation/04_Audit/P01_BUILD_REPORT.json` |
| Built-player smoke | **PASS**, 117 `[SMOKE] PASS`, 0 FAIL, `[SMOKE] COMPLETE failures=0 exit=0` | `Evidence/P01/player/P01_MACOS_SMOKE.log` |

The known headless render-texture crash did **not** occur; the normal PlayMode
route completed 35/35.

Key validation lines:

```
PASS  height 1.735 m within 1.70-1.75 m
PASS  bone count 180 (target 180)
PASS  finger bones 30 (5 x 3 x 2)
PASS  facial blend shapes 40 (target 40)
PASS  canonical actions 9
PASS  materials 4 (target 4)
PASS  LOD0 59282 triangles <= 60,000
PASS  LOD3 6000 triangles <= 6,200
PASS  LOD triangles descend 59282/32478/13786/6000
SUMMARY: 0 failures
RESULT: PASS
```

## 8. Residual visual gaps (honest limitation)

These remain and are the reason `CHR-01` is not final:

- **Face**: procedural planes; no scanned likeness, pore-level displacement or
  wrinkle system. The authored iris/pupil caps read correctly but are flat.
- **Hair**: card/ribbon-based, not strand-based; the silhouette is coarse at
  close range.
- **Hands**: fingers and nails are modelled but simplified; no tendon stress or
  extreme-pose validation.
- **Cloth/gear**: no cloth simulation, baked folds or wrinkle maps; the shirt
  silhouette is tubular and the shoulder caps read bulky.
- **Materials**: procedural albedo/normal/roughness; no high-frequency fabric
  weave or decal wear at close range.
- **LODs**: numeric and structural targets are met and the four levels were
  reviewed, but art-approved transition tuning is still an owner decision.

Procedural generation in this pipeline cannot reach true photoreal AAA. The
project does not claim it does.

## 9. Dataset reissue (controlled, five rows only)

`REQUIREMENT_DATASET.json` and `.csv` were reissued to **v1.5** (supersedes
1.4). Exactly five rows changed; all other rows and fields are byte-identical
to v1.4 apart from the version/count metadata.

| Row | Previous status | Reissued status |
|---|---|---|
| `CHR-01` | `REQUIRES_VISUAL_QUALITY_UPGRADE` | `PARTIALLY_IMPLEMENTED` |
| `CHR-02` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` |
| `CHR-03` | `NOT_IMPLEMENTED` | `VERIFIED_COMPLETE` |
| `CHR-24` | `NOT_IMPLEMENTED` | `REQUIRES_OWNER_APPROVAL` |
| `CHR-26` | `PARTIALLY_IMPLEMENTED` | `PARTIALLY_IMPLEMENTED` (evidence updated) |

Resulting counts (329 rows): `VERIFIED_COMPLETE` 51, `PARTIALLY_IMPLEMENTED`
89, `NOT_IMPLEMENTED` 157, `REQUIRES_VISUAL_QUALITY_UPGRADE` 23,
`REQUIRES_FUNCTIONAL_VERIFICATION` 2, `BLOCKED` 4,
`REQUIRES_OWNER_APPROVAL` 2, `SOURCE_NOT_AVAILABLE` 1.

Dataset hashes after reissue:

```
fa71a2a1aadab860dd563641e70533c5ac772ab744ca32251edb7fb4ad001b6a  REQUIREMENT_DATASET.json
80bb15a91d883ef5d81ea59e119df59ae20ecbe79f6ce0f817dea6680ff1dacb  REQUIREMENT_DATASET.csv
```

## 10. Final delivery folder

`Documentation/Final` keeps all 38 existing files; only a dated "P01-VIS
addendum" was appended to `FINAL_DELIVERY_REPORT.md` (backed up to
`_backups/p01_vis_reissue_20261205_161255/`) to record this reissue and to
restate that the full game (P02–P23) is **not** complete. No deliverable
PDF/DOCX file or hash was altered.

## 11. Remaining dependencies

1. **CHR-01** — owner/art acceptance of the stylised visual bar, or a dedicated
   hero-art pass beyond this procedural pipeline.
2. **CHR-24** — owner approval of the shared `Character Surface` shader.
3. **CHR-26** — named-NPC models, rigs and LOD sets (P02–P23), not started.
4. Windows / RTX 5050 / true-4K profiling remain unclaimed.

## 12. Preservation statement

| Protected item | SHA-256 | State |
|---|---|---|
| Story Bible v1.5 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | unchanged |
| Production Bible v1.3 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | unchanged |
| Official asset register v1.1 | `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` | unchanged |
| `Island_Phase6.unity` | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` | unchanged |
| `Island_Phase5.unity` | `6efece12…814d141` | unchanged |
| P01 v1.0 evidence report | preserved at `P01_EVIDENCE_REPORT_v1.0.md` | unchanged |

The pre-change backup for this batch is under `_backups/p01_vis_reissue_*`.
P02–P23 were **not** started.
