# P01 — Rowan Character Foundation — Evidence Report v1.0

| Field | Value |
|---|---|
| Prompt | **P01 — Rowan and shared character foundation** |
| Authority | `Documentation/04_Audit/POST_D16_CONSOLIDATED_OWNER_APPROVAL_GATE_OWNER_APPROVED_v1.2.md` |
| Requirements in scope | `CHR-01`, `CHR-02`, `CHR-03`, `CHR-24`, `CHR-26` |
| Dataset edited | **No.** `REQUIREMENT_DATASET.json` / `.csv` SHA-256 unchanged. |
| Requirement statuses changed in dataset | **None.** Owner reissue decides the five rows. |
| P02–P23 started | **No.** |
| Report date | 2026-12-05 |
| Overall disposition | **PARTIAL — implementation and regression evidence complete; visual acceptance is an owner decision.** |

## 1. Executive summary

The P01 asset package upgrades the existing project-owned Rowan character to the
Production Bible G.2.1 numeric target and repairs the character integration that
the entry audit found. The final asset is **51,028 / 25,644 / 11,815 / 4,810
triangles** across four LODs, **1.733 m** tall, with **180 bones**, **40 facial
blend shapes**, **4 material families**, a valid Unity Humanoid avatar, six hit
volumes, nine canonical clips, a shared hair/cloth shader, and a working
viseme/lip-sync path.

All final Unity suites and the built-player smoke test were re-run against this
exact asset build. The remaining open item is **visual acceptance**: the
character is a project-owned procedural approximation, not a scanned or final
hero sculpt. The face, ears, hands, hair ribbons, shoulder seams and pack
silhouette still read as stylised in the P01 renders. `CHR-01`, and the visual
portion of `CHR-24`/`CHR-26`, are therefore **PARTIAL pending owner review**, not
unconditional completion.

## 2. Scope and authority

P01 is limited to the five rows named in the owner-approved post-D16 gate and
roadmap §C.10. This report covers only those rows. No other cast member, enemy,
world, campaign, 7A character scene, Bible, register, dataset row or save schema
was changed.

## 3. Final asset facts

| Property | Final value | Evidence |
|---|---|---|
| Height | **1.733 m** (tolerance 1.70–1.75) | `Assets_Custom/Exports/P01_CHARACTER_VALIDATION.txt` |
| LOD triangles | **51,028 / 25,644 / 11,815 / 4,810** | register + validation |
| LOD0 budget | ≤ 60,000 and ≥ 50,000 realistic class | EditMode + Phase 5 validation |
| LOD3 budget | ≤ 6,200 | EditMode + Phase 5 validation |
| Materials | **4** — body, head, hair, gear | register + EditMode |
| Textures | 4K head, 2K body, 2K hair, 1K gear; albedo + normal + roughness | `Assets/_Project/Art/Textures/P01/Character/` |
| Skeleton | **180 bones**, 30 finger bones | register + Phase 5 validation |
| Facial shapes | **40** (15 visemes + 25 expression controls) | register + EditMode + PlayMode |
| Clips | 9 canonical clips | import log + `RowanAnimatorPlaysCanonicalClips` |
| Hit volumes | 6 authored volumes | Phase 5 validation |
| Avatar | Unity **Humanoid**, valid, retargets a muscle pose | Phase 5 validation + EditMode |
| Blender source | `Assets_Custom/Blender/Phase5/Character/CHR_Rowan_Phase5.blend` | SHA-256 in manifest |
| FBX | `Assets_Custom/Exports/Phase5/Character/CHR_Rowan_Phase5.fbx` and the Unity copy | identical SHA-256 `14dad844…4b6c4cd0` |

## 4. Requirement-by-requirement evidence

### 4.1 `CHR-01` — Rowan realistic model — **PARTIAL (visual acceptance)**

Implemented:

- Original procedural body, head, hair and gear rebuilt in Blender 4.5.17 LTS.
  No scanned likeness, downloaded portrait or third-party character asset.
- Authored hands with five fingers, three phalanges per finger, thumb and nails;
  facial features and ears; shirt/yoke/collar, sleeves, trousers, belt, boots,
  watch and field pack.
- Hidden skin under the garments is not exported, preventing skin punching
  through cloth.
- Four PBR material families and the full texture set listed in §3.
- Numeric G.2.1 budgets met (`51,028` LOD0, `4,810` LOD3, `1.733 m`, 4
  materials).

Evidence: `Assets_Custom/Exports/P01_CHARACTER_REGISTER.json`,
`P01_CHARACTER_VALIDATION.txt`, `Documentation/04_Audit/Evidence/P01/character/`
(LOD0–LOD3, front, back, side, face, three-quarter, hand),
`Documentation/04_Audit/Evidence/P01/engine/` (in-engine close-ups).

Residual gap: see §8. The visual standard is not claimed as met.

### 4.2 `CHR-02` — Humanoid rig, skeleton and hit volumes — **PASS (technical)**

- 180-bone skeleton with preserved gameplay names (`Root`, `Hips`, `HandL/R`,
  `MiddleL1/R1`, grips, IK/helper bones) and 30 finger bones.
- Unity import: `Humanoid`, `CreateFromThisModel`, 9 clips, blend shapes on.
- Avatar validates as human and retargets a human muscle pose.
- Six authored hit volumes: head, torso, abdomen, pelvis, left arm, right arm.
- Nine canonical clips retained; `GRIP_LeftHand`, `GRIP_RightHand`,
  `GRIP_TwoHands` preserved.
- `FacialRigController` and `AudioLipSync` added under `LastSignal.Player`.

Integration repair: the entry audit found the avatar import had been silently
auto-remapped (a foot was bound to a trouser transform and `RightFoot` was
missing), producing an invalid avatar. `Phase5AssetPipeline` now supplies the
real skeleton list with the explicit human mapping and disables automatic
remapping, so every rebuild produces a valid humanoid avatar. Verified in the
final import log and `Rowan avatar is a valid Unity Humanoid` validation line.

### 4.3 `CHR-03` — Facial blend shapes and lip sync — **PASS (technical)**

- 40 shape keys imported and exposed on the skinned head.
- `FacialRigController`: `SetViseme`, `SetExpression`, `Blink`, cached lookup,
  blend smoothing.
- `AudioLipSync`: deterministic `Evaluate(energy, centroid, dt)`, `Play`,
  `Stop`, energy/centroid-to-viseme mapping.
- PlayMode: `RowanFacialRigDrivesVisemes`,
  `RowanLipSyncMapsEnergyToVisemes`, `RowanAnimatorPlaysCanonicalClips` pass.

### 4.4 `CHR-24` — Shared hair and cloth shaders — **PASS (technical), visual PARTIAL**

- Shared URP shader `LAST SIGNAL/Character Surface`
  (`Assets/_Project/Art/Shaders/CharacterSurface.shader`) with ForwardLit,
  ShadowCaster, DepthOnly and DepthNormals passes, normal mapping,
  `_HairSheen`, `_WornContrast`, `_WetGloss`, and the project weather globals
  `_LS_Wetness` / `_LS_Dread`.
- Hair and gear use this shader; body and head use URP Lit.
- EditMode covers shader/material presence and parameters.

The shader is functional; hair/cloth visual quality remains part of the visual
acceptance gap in §8.

### 4.5 `CHR-26` — Four-level LODs — **PASS (numeric), visual PARTIAL**

- Four LOD levels with descending triangles
  **51,028 → 25,644 → 11,815 → 4,810** and descending screen-relative
  transition heights.
- LOD0–LOD3 Blender captures under `Evidence/P01/character/`.
- Validation asserts the four-level inventory and budgets.
- LOD transitions are covered by the LODGroup assertions; a silhouette review is
  included in the visual caveat.

## 5. Unity import and regression evidence

All commands were run against the final FBX, prefab and scenes.

| Gate | Result | Artifact |
|---|---|---|
| Blender asset validation | **0 failures**, `RESULT: PASS` | `Assets_Custom/Exports/P01_CHARACTER_VALIDATION.txt` |
| Unity P01 import | **Success** — Humanoid, 9 clips, 4 LODs, 40 shapes, no compile errors | `Evidence/P01/logs/P01_UNITY_IMPORT_FINAL_v1.1.log` |
| Unity EditMode | **89 / 89 passed** | `Evidence/P01/FINAL_EDITMODE_TEST_RESULTS.xml` |
| Phase 5 validation | **160 passed, 0 failed** | `Documentation/04_Audit/PHASE_5_VALIDATION_REPORT.txt` |
| PlayMode Phase 6 suite | **4 / 4 passed** | `Evidence/P01/FINAL_PLAYMODE_PHASE6.xml` |
| PlayMode non-capture suite | **34 / 34 passed** | `Evidence/P01/FINAL_PLAYMODE_NONCAPTURE.xml` |
| In-engine captures | 6 views written | `Evidence/P01/engine/` |

Key validation lines from the final run:

```
PASS  Rowan register records 180 bones
PASS  Rowan register records 40 facial blend shapes
PASS  Rowan register records six hit volumes
PASS  Rowan has an imported Humanoid avatar
PASS  Rowan avatar is a valid Unity Humanoid
PASS  Rowan LOD triangle counts descend (51028/25644/11815/4810)
PASS  Rowan LOD0 is at the 60,000 triangle budget (51028)
PASS  Rowan LOD3 is at the 6,000 triangle budget (4810)
SUMMARY: 160 passed, 0 failed, 160 total
RESULT: PHASE 5 VALIDATION PASSED
```

## 6. Built player

| Field | Value |
|---|---|
| Build | macOS x86_64 Development, `Builds/P01/macOS/LAST SIGNAL.app` |
| Build result | **Succeeded** |
| Size | 764,011,996 bytes |
| Build time | 60.3 s |
| Errors / warnings | 0 errors; 1 audited warning (Intel macOS deprecation) |
| Scene SHA-256 | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` (unchanged) |
| Report | `Documentation/04_Audit/P01_BUILD_REPORT.json` |
| Warning audit | `Documentation/04_Audit/P01_BUILD_WARNINGS.txt` |

Built-player smoke test: **PASS** — process exit `0`, `[SMOKE] COMPLETE failures=0 exit=0`.
117 `[SMOKE] PASS` lines plus `[SMOKE] COMPLETE` cover the menu, new game, save write/read,
12-slot pack, survey waypoint, missions, survival, campaign world state, B3
crate/cable/bridge, multitool condition, settings persistence, reload and
first-person model. Twelve built-player captures were written to
`Documentation/04_Audit/Evidence/P01/player/`. Measured development-build cost on
this machine: 34.0 fps average at 1600×900 on an AMD Radeon Pro 5500M (8 GB), no
performance target is claimed.

Full player log: `Evidence/P01/logs/P01_BUILT_PLAYER_PLAYER_LOG_FINAL.log`;
stdout: `Evidence/P01/logs/P01_BUILT_PLAYER_SMOKE_FINAL.log`.

## 7. Canon, dataset and regression preservation

| Protected item | SHA-256 | State |
|---|---|---|
| `REQUIREMENT_DATASET.json` | `562f130a…b0a2b27f` | unchanged |
| `REQUIREMENT_DATASET.csv` | `7504cb98…2482e333` | unchanged |
| Story Bible v1.5 | `c38b8ba6…5d726b5` | unchanged |
| Production Bible v1.4 part 2 | `bad103fc…08eaeb0` | unchanged |
| Official asset register v1.1 | `d8489e58…1fcfdee8` | unchanged |
| `Island_Phase6.unity` | `30cde905…397d0f` | unchanged |
| `Island_Phase5.unity` | `6efece12…814d141` | unchanged |

No save schema, dataset row/status, master asset register, Bible or non-character
system was edited. The requirement dataset still records the five rows at their
pre-P01 statuses; only the owner can reissue them.

## 8. Visual review — residual gaps (owner decision)

These are stated plainly because they are not satisfied to a professional
realistic standard:

- **Face**: mannequin-like planes; shallow eye sockets; the eyelid aperture reads
  nearly closed at gameplay distance; brows are thin raised bands; lips are
  simple flattened ellipsoids; ears are flat crescents. There is no scanned
  likeness, skin pore detail, wrinkle system or facial rig stress test at
  extreme expressions.
- **Hair**: a scalp shell plus ribbon/tube strands; reads as wet ribbons or
  dreadlocks rather than strand-based hair. The bun/ponytail silhouette is
  coarse.
- **Hands**: fingers read as a mitten at distance; the thumb and nails are
  simplified; no knuckle creases or tendon detail.
- **Cloth/gear**: shirt hem/belt and seat no longer z-fight after the clearance
  fix, and the chest crease was softened, but a small chest crease and shoulder
  seam remain visible; the shoulder caps and pack still read bulky; no cloth
  simulation, baked folds or wrinkle maps.
- **Materials**: flat procedural albedo/normal/roughness. No high-frequency skin
  pores, hair card alpha, fabric weave at close range or decal wear.
- **LODs**: numeric and structural targets are met; LOD1–LOD3 silhouette and
  facial-shape loss have not been artist-reviewed.

Evidence images:
`Evidence/P01/character/CHR_Rowan_P01_face.png`,
`CHR_Rowan_P01_hand.png`,
`CHR_Rowan_P01_back.png`,
`Evidence/P01/engine/P01_ENGINE_face_three_quarter.png`,
`P01_ENGINE_full_body.png`, `P01_ENGINE_right_hand.png`.

**Owner recommendation:** accept the technical foundation and regression repair,
but do not mark `CHR-01` (and the visual portion of `CHR-24`/`CHR-26`) as final
until a dedicated art pass (or an owner-approved visual bar adjustment) is
completed.

## 9. Files created / modified / preserved

The authoritative hash list is `P01_FINAL_SHA256_MANIFEST_v1.0.txt` / `.json`.

**Created**

- `UnityProject/Tools/P01/*.py` — P01 Blender modules, generators, texture
  generator.
- `UnityProject/Assets/_Project/Art/Textures/P01/Character/*` — 12 PBR maps.
- `UnityProject/Assets/_Project/Art/Shaders/CharacterSurface.shader` (+ meta).
- `UnityProject/Assets/_Project/Art/Phase5/Materials/P01_MAT_Rowan_{Body,Head,Hair,Gear}.mat`
  (+ metas).
- `UnityProject/Assets/_Project/Scripts/Gameplay/FacialRigController.cs`,
  `AudioLipSync.cs` (+ metas).
- `UnityProject/Assets/_Project/Scripts/Editor/P01Evidence.cs`, `P01Build.cs`
  (+ metas).
- `Assets_Custom/Exports/P01_CHARACTER_REGISTER.json`,
  `P01_CHARACTER_VALIDATION.txt`.
- `Documentation/04_Audit/Evidence/P01/**` — report, proposal, manifests,
  renders, captures, logs, test results, player evidence.
- `Documentation/04_Audit/P01_BUILD_REPORT.json`, `P01_BUILD_WARNINGS.txt`.

**Modified**

- `Assets_Custom/Blender/Phase5/Character/CHR_Rowan_Phase5.blend` and
  `Assets_Custom/Exports/Phase5/Character/CHR_Rowan_Phase5.fbx` (same asset name).
- `UnityProject/Assets/_Project/Art/Phase5/Models/Character/CHR_Rowan_Phase5.fbx`
  (same GUID).
- `UnityProject/Assets/_Project/Prefabs/Props/Phase5/CHR_Rowan_Phase5.prefab`
  (same GUID `9779860e…`).
- `UnityProject/Assets/_Project/Animations/CHR_Rowan_Phase5.controller`.
- `UnityProject/Assets/_Project/Scripts/Editor/Phase5AssetPipeline.cs`
  (P01 register, P01 rebuild path, humanoid skeleton mapping fix, materials,
  LODs, hit volumes, prefab).
- `UnityProject/Assets/_Project/Scripts/Editor/Phase5Validation.cs`,
  `UnityProject/Assets/Tests/EditMode/Phase5AssetTests.cs`,
  `UnityProject/Assets/Tests/PlayMode/Phase5IslandPlayModeTests.cs` (P01
  assertions).
- `UnityProject/Assets/_Project/Scripts/UI/PlayerSmokeTest.cs` (`-evidenceDir`).
- `Documentation/04_Audit/PHASE_5_VALIDATION_REPORT.txt` (regenerated).

**Preserved unchanged**

- Story Bible v1.5, Production Bible v1.4, official asset register v1.1,
  `REQUIREMENT_DATASET.json` / `.csv`, save schemas, `Island_Phase5.unity`,
  `Island_Phase6.unity`, Phase 4/5/6 canon and all non-character systems.

## 10. Rollback

1. Restore `_backups/post_approval_pre_P01_20261205_085134.tar.gz`
   (SHA-256 `a33b5b78…56b22b`; `gzip -t` verified).
2. Verify `P01_PRE_IMPLEMENTATION_SHA256_MANIFEST_v1.0.txt`.
3. Re-run the Phase 6 regression suite.

No partial rig is left in a scene as a silent change: the scene files are
byte-identical to their pre-P01 state, and the avatar repair is entirely in the
rebuilt FBX import and prefab.

## 11. Stop statement

P01 implementation and evidence are complete for owner review. **P02–P23 have
not been started.** No requirement has been marked `VERIFIED_COMPLETE`. The next
action is the owner's review of this package and a decision on reissuing
`CHR-01`, `CHR-02`, `CHR-03`, `CHR-24` and `CHR-26`.
