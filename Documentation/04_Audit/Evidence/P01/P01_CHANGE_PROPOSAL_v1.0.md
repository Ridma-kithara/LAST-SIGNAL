# P01 — Rowan Character Foundation — Change Proposal v1.0

| Field | Value |
|---|---|
| Prompt | **P01 — Rowan and shared character foundation** |
| Authority | `POST_D16_CONSOLIDATED_OWNER_APPROVAL_GATE_OWNER_APPROVED_v1.2.md` (E1), owner-approved |
| Requirements in scope | `CHR-01`, `CHR-02`, `CHR-03`, `CHR-24`, `CHR-26` |
| Phase | 8A (Phase 7A prerequisite through `CHR-02`) |
| Dataset edited | **No.** `REQUIREMENT_DATASET.json` SHA-256 unchanged. |
| Requirement statuses changed in dataset | **None.** Owner reissue decides the five rows. |
| P02–P23 started | **No.** |
| Date | 2026-12-05 |

## 1. Purpose

P01 upgrades the existing project-owned Rowan Hale character from the Phase 5
stylised slice asset to the Production Bible G.2.1 realistic target and adds the
shared character foundations that later cast work depends on: a full Humanoid
rig, facial blend shapes with a viseme/lip-sync path, shared hair/cloth shaders,
and four-level LODs.

Only Rowan is rebuilt. No other cast member, enemy, world, campaign or 7A
character scene is touched.

## 2. Proposed change set

### 2.1 `CHR-01` — Rowan realistic model

- Rebuilt body, head, hair and gear procedurally in Blender 4.5.17 LTS as an
  original LAST SIGNAL visual interpretation. No scanned likeness, downloaded
  portrait or third-party character asset.
- Authored anatomy: proportioned neck and hands with five fingers and three
  phalanges per finger, thumb opposition and nails; facial features and ears;
  scalp hair, bun and ponytail; shirt/yoke/collar, sleeves, trousers, belt,
  boots, wristwatch and field gear. Hidden body geometry under the garments is
  intentionally not exported to prevent skin punching through cloth.
- Budget delivered: **51,028 / 25,644 / 11,815 / 4,810** triangles across four
  LODs (LOD0 ≤ 60,000; LOD3 ≤ 6,200), height **1.733 m**.
- Exactly **4 PBR material families**: body, head, hair, gear.
- Textures: 4K head, 2K body, 1K gear, 2K hair; albedo, normal and roughness
  per family, authored for this asset.

### 2.2 `CHR-02` — Humanoid rig and hit volumes

- **180-bone** skeleton with preserved gameplay bone names (`Root`, `Hips`,
  `HandL/R`, `MiddleL1/R1`, etc.) and **30 finger bones**.
- Unity import configured as **Humanoid**, `CreateFromThisModel`, blend shapes
  enabled; avatar validates as human and retargets a human muscle pose.
- Six authored hit volumes: head, torso, abdomen, pelvis, left arm, right arm.
- Nine canonical clips retained: Idle, Walk, Run, CrouchIdle, CrouchWalk, Jump,
  Interact, Reach, LookAround; grip anchors preserved.
- `FacialRigController` and `AudioLipSync` added in `LastSignal.Player` so
  dialogue and emotional beats can drive the 40-shape face.

### 2.3 `CHR-03` — Facial shapes and lip sync

- **40 facial blend shapes** authored in Blender: 15 visemes and 25 expression
  controls; names match `FacialRigController.Visemes` and `.Expressions`.
- Shape keys are imported into Unity and exposed on the skinned head.
- `FacialRigController` provides `SetViseme`, `SetExpression`, `Blink`, cached
  name lookup and blend-to-viseme smoothing.
- `AudioLipSync` provides deterministic `Evaluate(energy, centroid, dt)` and
  `Play`/`Stop`, choosing visemes from audio energy/centroid.
- PlayMode tests drive `aa`/`oh`/`BlinkL` and verify that audible energy opens
  the mouth and silence closes it.

### 2.4 `CHR-24` — Shared hair/cloth shader

- New shared URP shader `LAST SIGNAL/Character Surface`
  (`Assets/_Project/Art/Shaders/CharacterSurface.shader`) with ForwardLit,
  ShadowCaster, DepthOnly and DepthNormals passes, normal mapping,
  `_HairSheen`, `_WornContrast`, `_WetGloss`, and the project weather globals
  `_LS_Wetness` / `_LS_Dread`.
- Hair and gear use this shader; body and head use URP Lit. Materials expose the
  wet/worn response and are covered by an EditMode shader/material test.

### 2.5 `CHR-26` — Four-level LODs

- Four LOD levels with descending triangles
  **51,028 → 25,644 → 11,815 → 4,810** and descending screen-relative
  transition heights.
- LOD capture set written for all four levels under
  `Documentation/04_Audit/Evidence/P01/character/`.
- Validation asserts the four-level inventory and the authored budgets.

## 3. Files created / modified / preserved

The authoritative list with SHA-256 hashes is
`P01_SHA256_MANIFEST_v1.0.txt` / `.json`. Summary:

- **Created** — `UnityProject/Tools/P01/*` (Blender modules and generators),
  P01 PBR textures, `CharacterSurface.shader` + `Packing.hlsl`,
  `FacialRigController.cs`, `AudioLipSync.cs`, P01 register/validation,
  P01 evidence.
- **Modified** — `Phase5AssetPipeline.cs`, `Phase5Validation.cs`,
  `Phase5AssetTests.cs`, `Phase5IslandPlayModeTests.cs`, and the Rowan
  `.blend` / `.fbx` / prefab payload (same asset names and GUIDs).
- **Preserved unchanged** — Story Bible v1.5, Production Bible v1.4, master
  asset register v1.1, `REQUIREMENT_DATASET.json` / `.csv`, save schemas,
  island scenes, Phase 4/5/6 canon and all non-character systems.

## 4. Verification and rollback

- Blender validation: 0 failures (`P01_CHARACTER_VALIDATION.txt`).
- Unity EditMode, PlayMode (Phase 6 and non-capture suites) and Phase 5
  validation: see `P01_EVIDENCE_REPORT_v1.0.md`.
- Built-player capture and in-engine character close-ups accompany the report.
- Rollback: restore `_backups/post_approval_pre_P01_20261205_085134.tar.gz`
  (SHA-256 `a33b5b78…56b22b`), verify the pre-implementation manifest, and re-run
  the Phase 6 regression suite. No partial rig is left as a silent change.

### 4.1 Known visual limitations (owner review)

The delivered Rowan is a project-owned procedural model. It meets the numeric
G.2.1 budget and the functional rig/face/shader/LOD contract, but it is **not a
final hero-quality sculpt**. In the P01 renders the face, hair ribbons, shoulder
seam and pack silhouette still read as a stylised procedural approximation
rather than a scanned/final character. The owner should treat `CHR-01`, `CHR-24`
and the visual half of `CHR-26` as **pending visual acceptance**, not as a
claim of photoreal completion. No dataset status is changed by this proposal.


## 5. Decision requested from owner

Owner to review the P01 evidence package and decide whether to reissue
`CHR-01`, `CHR-02`, `CHR-03`, `CHR-24` and `CHR-26` in the requirement dataset.
P01 does not edit the dataset and does not start P02–P23.
