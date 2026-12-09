# LAST SIGNAL — Phase 3 Asset Production Report

**Status:** Complete for the four imported assets; Military Radio remains blocked on an owner decision.

**Date:** 2026-11-30
**Unity:** 6000.6.7f1 (URP 17.6.0, Linear colour space)
**Project:** `UnityProject/`
**Verification scene:** `Assets/Scenes/AssetVerification.unity`

| Gate | Command | Result |
|---|---|---|
| Phase 3 asset validation | `Phase3Hardening.ValidateAll` | **91 PASS / 0 FAIL** |
| Phase 2 regression validation | `ProjectSetup.ValidateAll` | **44 PASS / 0 FAIL** |
| EditMode tests | `-runTests -testPlatform EditMode` | **31 / 31 passed** |
| PlayMode test | `-runTests -testPlatform PlayMode` | **1 / 1 passed** |

All four gates were run against the final state of the project after the last scene rebuild. No gate is reported from an earlier build.

---

## 1. Executive summary

Phase 2 proved that the four imported source assets could be brought into Unity 6 URP and rendered in a verification scene. Phase 3 turns those imports into production-shaped assets:

- Four self-contained wrapper prefabs under `Assets/_Project/Prefabs/Official/`.
- Geometry-appropriate colliders on every wrapper.
- A LOD Group only where the triangle count justifies one (the radio), and an explicit decision not to add LODs to the other three.
- Packed URP metallic-gloss maps generated from the original textures, with the originals left untouched.
- A runtime provenance component and four provenance records that travel with the prefabs.
- A small, input-agnostic interaction foundation with two real prompts (`Search crate`, `Splice cable`).
- A rebuilt verification scene with a `PlayerProbe`, labels and a playable camera.
- EditMode and PlayMode test coverage, plus a measured performance baseline.
- An updated `_MANIFEST.csv` and this report.

The Phase 2 import prefabs under `Assets/ThirdParty/GAMORA_Official/Prefabs/` still exist and are still referenced by the validation suite. Nothing was deleted.

---

## 2. Constraints honoured

| Constraint | How it was met |
|---|---|
| Do not modify Story Bible v1.5 or Production Bible v1.3 | Neither document was edited. Only their rules were read and applied. |
| Do not delete original assets or existing work | Original archives, extracted files, Phase 2 import prefabs and materials all remain. A pre-Phase-3 backup exists at `_backups/phase3_pre_20261130/`. |
| Do not purchase the Military Radio | No checkout was started. Status remains `PAID_NOT_ACQUIRED`. |
| Never claim the Poly Haven radio is official | The wrapper, provenance record, manifest row and scene object are all explicitly labelled non-official/prototype. |
| Keep work inside the project, avoid duplicates | Wrappers reference the existing imported meshes and materials; no asset was re-imported or duplicated. |
| Preserve the 44/44 Unity validation | Re-ran `ProjectSetup.ValidateAll` after all changes: 44/44 still passes. |
| Add LODs only where beneficial | Radio only. Crate (268 tris), cable (4,962 tris) and bridge (5,036 tris) have no LOD Group. |
| Inspect texture channels before packing | Each source map was inspected; packing rules differ per asset and are documented in §7. |
| Preserve original textures | Packed maps are new files in `Assets/_Project/Art/Textures/Generated/`; originals under `Assets_External/` are unchanged. |
| Interaction foundation only | No mission logic, no story events, no full gameplay loop. Two prop prompts and a generic sensor. |
| Do not report unrun tests as passed | Every result in §11 comes from a command that was executed; XML and log evidence is listed in §14. |
| Do not claim unmeasured performance targets | §12 records only what was measured, and labels the editor frame sample as an observation, not a benchmark. |

---

## 3. Deliverables

### 3.1 Prefabs

| Wrapper | Source | Role |
|---|---|---|
| `Assets/_Project/Prefabs/Official/PRP_Crate_Wooden_A.prefab` | `Assets/ThirdParty/GAMORA_Official/Prefabs/Wooden_Crate.prefab` | Official crate, 0.6 m cube |
| `Assets/_Project/Prefabs/Official/PRP_Cable_Power_A.prefab` | `Assets/ThirdParty/GAMORA_Official/Prefabs/Power_Cable.prefab` | Official power cable |
| `Assets/_Project/Prefabs/Official/STR_Bridge_Kakoyto_A.prefab` | `Assets/ThirdParty/GAMORA_Official/Prefabs/Bridge.prefab` | Official bridge structure |
| `Assets/_Project/Prefabs/Official/PRP_Radio_Vintage_Prototype_A.prefab` | `Assets/ThirdParty/GAMORA_Official/Prefabs/Prototype_Vintage_Radio.prefab` | Prototype-only radio stand-in |

Each wrapper fully unpacks the Phase 2 prefab instance before saving. That makes the wrapper self-contained and prevents a future edit to a Phase 2 import prefab from silently changing a production prefab. The Phase 2 prefabs themselves are not modified.

### 3.2 Runtime scripts

`Assets/_Project/Scripts/LastSignal.Runtime.asmdef` defines the `LastSignal.Runtime` assembly.

| File | Purpose |
|---|---|
| `Interaction/IInteractable.cs` | Contract for anything the sensor can target. |
| `Interaction/InteractionPrompt.cs` | Immutable prompt data; renders `Verb target` and rejects empty parts. |
| `Interaction/InteractableBase.cs` | Shared prompt, range, priority, availability and `Configure`. |
| `Interaction/SimpleInteractable.cs` | Minimal concrete interactable with a `UnityEvent<GameObject>` and one-shot option. |
| `Interaction/InteractionSensor.cs` | Range/facing/priority scan, target cycling, and `TryInteract`. |
| `Provenance/AssetProvenanceRecord.cs` | ScriptableObject holding identity, licence, hash and status. |
| `Provenance/AssetProvenance.cs` | prefab component that references a record. |

### 3.3 Data and art

| Path | Purpose |
|---|---|
| `Assets/_Project/Data/Provenance/PROV_Wooden_Crate.asset` | Crate provenance. |
| `Assets/_Project/Data/Provenance/PROV_Power_Cable.asset` | Cable provenance. |
| `Assets/_Project/Data/Provenance/PROV_Bridge.asset` | Bridge provenance, including CC BY 4.0 attribution. |
| `Assets/_Project/Data/Provenance/PROV_Radio_Prototype.asset` | Prototype radio provenance, marked non-official. |
| `Assets/_Project/Art/Textures/Generated/TEX_Crate_MetallicGloss_512.png` | Packed crate metal/gloss. |
| `Assets/_Project/Art/Textures/Generated/TEX_Cable_Power_MetallicGloss_2K.png` | Packed cable metal/gloss. |
| `Assets/_Project/Art/Textures/Generated/TEX_Bucket_Metal_MetallicGloss_2K.png` | Packed bridge-bucket metal/gloss. |
| `Assets/_Project/Art/Textures/Generated/TEX_Radio_Vintage_MetallicGloss_2K.png` | Packed radio body metal/gloss. |
| `Assets/_Project/Art/Textures/Generated/TEX_Radio_Accessories_MetallicGloss_2K.png` | Packed radio accessory metal/gloss. |
| `Assets/_Project/Art/Textures/Generated/TEX_Radio_Prototype_LOD_1x1.png` | 1×1 averaged colour for the LOD1 proxy. |
| `Assets/_Project/Art/Textures/Generated/radio_lod_color.json` | Measured average sRGB colour used by the proxy. |
| `Assets/ThirdParty/GAMORA_Official/Materials/M_Radio_Prototype_LOD.mat` | Flat proxy material. |

### 3.4 Tooling and tests

| Path | Purpose |
|---|---|
| `UnityProject/Tools/generate_packed_maps.py` | Deterministic packed-map generator; reads staging, writes generated textures. |
| `UnityProject/Assets/Editor/Phase3Hardening.cs` | Builds wrappers, materials, provenance, scene, baseline, preview, and runs Phase 3 validation. |
| `Assets/_Project/Tests/EditMode/LastSignal.Tests.EditMode.asmdef` | EditMode test assembly. |
| `Assets/_Project/Tests/EditMode/PrefabHardeningTests.cs` | 24 prefab/material/LOD/provenance cases. |
| `Assets/_Project/Tests/EditMode/InteractionTests.cs` | 7 sensor/prompt cases. |
| `Assets/_Project/Tests/PlayMode/LastSignal.Tests.PlayMode.asmdef` | PlayMode test assembly. |
| `Assets/_Project/Tests/PlayMode/AssetVerificationPlayModeTests.cs` | Scene load, sensor selection, interaction, missing-script scan, screenshot. |

---

## 4. Prefab inventory and measured geometry

Measurements come from the Phase 3 hardening log (`PHASE_3_HARDENING_LOG.txt`) and the Phase 3 validator.

| Wrapper | Renderers | LOD0 triangles | Colliders | LODs | Bounds (m) |
|---|---:|---:|---:|---:|---|
| Crate | 1 | 268 | 1 | 0 | 0.600 × 0.600 × 0.600 |
| Cable | 1 | 4,962 | 3 | 0 | 0.584 × 0.093 × 0.321 |
| Bridge | 2 | 5,036 | 2 | 0 | 1.988 × 2.190 × 8.597 |
| Radio (prototype) | 16 (15 in LOD0 + 1 proxy) | 42,350 | 1 | 2 | 0.618 × 0.434 × 0.418 |

Notes:

- The crate source mesh measures 0.240 m. The wrapper applies a measured multiplier of **2.4982** to reach a 0.600 m cube, so two crates make the 1.2 m step in Production Bible H.2.3. This is a wrapper-local scale; the source FBX is unchanged.
- The cable bounds match the documented 0.58 × 0.32 × 0.09 m within 5% on every axis.
- The bridge's Earth and Water diorama meshes remain excluded. The wrapper preserves that decision and does not reintroduce them.
- The radio's 42,350 LOD0 triangles are the full imported model. The 42,362 figure in the log includes the 12-triangle LOD1 box proxy.

---

## 5. Collider decisions

| Asset | Collider | Rationale |
|---|---|---|
| Crate | Single `BoxCollider`, 0.600 m cube | The silhouette is a cube; a box is exact enough and cheapest. |
| Cable | Three segmented `BoxCollider`s derived from mesh vertices | A convex `MeshCollider` was attempted first and Unity rejected it for exceeding the 256-polygon convex-hull limit (`Couldn't create a Convex Mesh ... Source mesh vgyiea1aw_LOD0_TIER2_000`). Three boxes follow the plug-and-cord shape without a hull limit. |
| Bridge | Non-convex `MeshCollider` on the bridge deck; `BoxCollider` on the decorative bucket | The deck is static and can use an accurate non-convex mesh. The bucket is decorative; a box is cheaper and avoids a hull. |
| Radio | Single `BoxCollider`, 0.618 × 0.434 × 0.418 m | The prototype does not need per-part collision. |

The cable's FBX `isReadable` flag was enabled only while the segmented colliders were generated from vertices, then restored to `false`. The hardening log records both transitions.

Validation confirms the crate has a `BoxCollider`, the cable has three boxes and **no** `MeshCollider`, the bridge has a non-convex `MeshCollider`, and the radio has a `BoxCollider`.

---

## 6. LOD decisions

Only the radio has a `LODGroup`:

- **LOD0** — the full 15-renderer, 42,350-triangle model, screen-relative threshold 0.10.
- **LOD1** — one cube proxy with the 1×1 averaged-colour material, threshold 0.03. Shadows are disabled on the proxy; it still receives shadows.

The crate (268 tris), cable (4,962 tris) and bridge (5,036 tris) deliberately have **no** LOD Group. Adding one would add switching cost and authoring complexity without reducing a meaningful triangle load. EditMode test `SmallPropsDoNotCarryPointlessLods` enforces this.

The LOD1 proxy is a solid-colour box rather than a decimated mesh. That avoids shipping a risky auto-decimated copy of the radio and keeps the transition honest: the proxy is clearly an impostor, not a pretend detailed model.

---

## 7. Material and texture pipeline

### 7.1 Channel inspection

The source packages do not share a channel convention. Each map was inspected before packing:

| Asset | Metallic source | Smoothness source | Finding |
|---|---|---|---|
| Crate | `Crate_Metalness.png` | Inverted `Crate_Roughness.png` | Standard metal/rough pair. |
| Cable | none supplied | `Gloss` map | No metalness map exists, so **metallic is constant 0** and smoothness comes from gloss. |
| Bridge bucket | `Bucket_Metallic` | `Bucket_Gloss` (or roughness equivalent) | Separate metal and gloss. |
| Radio body | 16-bit grayscale metal map | 16-bit grayscale roughness map | The generator normalises 16-bit values to 0–255 before packing. |
| Radio accessories | RGB metal map | RGB roughness map | Luminance is used before packing. |

The generator (`Tools/generate_packed_maps.py`) documents its channel assumptions in its header and is deterministic. It reads from `Assets_External/GAMORA_Official/` and writes only to `Assets/_Project/Art/Textures/Generated/`.

### 7.2 URP packing rule

URP Lit's `_MetallicGlossMap` reads:

- **R** = metallic
- **A** = smoothness (multiplied by `_Smoothness` at sample time)

For every packed material the editor pipeline therefore sets:

- `_MetallicGlossMap` = generated texture
- keyword `_METALLICSPECGLOSSMAP` enabled
- `_Metallic` = 1
- `_Smoothness` = 1
- `_SmoothnessTextureChannel` = 0 (metallic alpha)

Generated maps are imported as **linear** (`sRGBTexture = false`), with mipmaps, bilinear filtering and repeat wrap. The 1×1 LOD proxy texture is the only generated map imported as sRGB, because it is a colour map.

### 7.3 Materials

| Material | Treatment |
|---|---|
| `M_Crate` | Packed metallic-gloss assigned, GPU instancing on. |
| `M_PowerCable` | Packed metallic-gloss assigned; metallic remains 0 because no metalness source exists. |
| `M_Bucket` | Packed metallic-gloss assigned. |
| `M_Radio_Prototype` | Packed metallic-gloss assigned. |
| `M_Radio_Accessories` | Packed metallic-gloss assigned. |
| `M_Radio_Prototype_LOD` | New flat proxy material with the measured average radio colour. |
| `M_Bridge` | No metalness/roughness map in the package; keeps explicit scalar smoothness 0.25, metallic 0. |
| `M_Ground` | Explicit scalar smoothness 0.12, metallic 0. |

Existing material names were preserved so `ProjectSetup.cs` reproducibility and scene references still resolve.

Validation checks every material on every wrapper is URP/Lit and has a `_BaseMap`. The LOD proxy originally failed the base-map check; it now uses the 1×1 texture so the same rule applies to all materials.

---

## 8. Interaction foundation

The foundation is deliberately small and input-agnostic. It does not read input, own a player controller, or contain mission logic.

### 8.1 Behaviour

`InteractionSensor`:

1. Overlaps a sphere at its origin.
2. Collects distinct `IInteractable` components from colliders.
3. Rejects anything beyond the sensor range, beyond the interactable's own range, outside the facing cone, or currently unavailable.
4. Sorts by **priority descending, then distance ascending**.
5. Exposes `Current`, `Candidates`, `CurrentChanged`, `Scan()`, `CycleTarget(direction)` and `TryInteract(interactor)`.

`InteractionPrompt` always renders `Verb target` (for example `Search crate`) and never the generic word `Use`. It is a value type with equality and hash support.

`SimpleInteractable` counts interactions, invokes a `UnityEvent<GameObject>`, and can disable itself after one use. It contains no story event.

### 8.2 Prompts on the prefabs

| Prefab | Prompt | Hold | Priority |
|---|---|---|---|
| Crate | `Search crate` | 1.2 s | 10 |
| Cable | `Splice cable` | 2.0 s | 30 |

The bridge has no interactable, because bridge traversal is a movement concern and inventing a prompt would imply a mechanic that is not designed. The prototype radio has no interactable for the same reason.

### 8.3 Why there are no more interactables

Production Bible C.5 describes a prompt grammar and selection rules; it does not authorise specific story actions for these props. Adding more prompts would mean inventing mechanics. The two prompts above are the minimum needed to prove the foundation against real assets and are exercised by both test suites.

---

## 9. Provenance

Each wrapper carries an `AssetProvenance` component pointing at a shared `AssetProvenanceRecord`:

| Record | Key | Official | Acquisition status |
|---|---|---|---|
| `PROV_Wooden_Crate` | `wooden_crate` | Yes | `ACQUIRED_AND_VERIFIED` |
| `PROV_Power_Cable` | `power_cable` | Yes | `ACQUIRED_AND_VERIFIED` |
| `PROV_Bridge` | `bridge` | Yes | `ACQUIRED_AND_VERIFIED` |
| `PROV_Radio_Prototype` | `military_radio_prototype_alternative` | **No** | `ALTERNATIVE_FOR_PROTOTYPE_ONLY` |

Every record stores display name, publisher, licence, licence URL, source URL, attribution, original archive name, original SHA-256, acquisition status, integration status, official flag and notes.

The bridge record carries the required CC BY 4.0 attribution:

> "Bridge" by kakoyto, licensed under CC BY 4.0 (https://creativecommons.org/licenses/by/4.0/). Changes: imported to Unity 6 URP; textures resized to 2048; URP Lit materials authored in Unity; Earth and Water diorama meshes excluded; metallic-gloss map generated for the bucket.

The radio record states in its notes that it is **not** an official GAMORA asset and does not satisfy requirement 7.

Validation checks the bridge attribution contains both `CC BY 4.0` and `kakoyto`, and that the radio record remains non-official with `ALTERNATIVE_FOR_PROTOTYPE_ONLY`.

---

## 10. Verification scene

`Assets/Scenes/AssetVerification.unity` was rebuilt with:

- `Main Camera` at `(0, 2.8, −8.5)`, 45° FOV, looking at the props.
- `Directional Light` (soft shadows) and a cool `Fill Light`.
- Flat ambient light, fog off.
- A 30 m ground plane using `M_Ground`.
- `OFFICIAL_Bridge` at `(0, 0, 5.5)`.
- `OFFICIAL_Crate` at `(−2.6, 0, 0.2)`, rotated 12°.
- `OFFICIAL_Cable` at `(−0.9, 0, 0.5)`, rotated 20°.
- `PROTOTYPE_Vintage_Radio_Not_Official` at `(1.4, 0, 0.3)`, rotated −18°.
- `PlayerProbe` with `InteractionSensor` (2.5 m, facing required, 0.35 dot).
- Readable `TextMesh` labels identifying the three official assets and the prototype radio.

The scene is enabled in Build Settings.

Rendered evidence:

- `Documentation/04_Audit/phase3_asset_hardening_scene.png` — editor render from the hardening pipeline.
- `Documentation/04_Audit/phase3_playmode_scene.png` — frame captured from the PlayMode test.

---

## 11. Validation and test evidence

### 11.1 Phase 3 validator — 91/91

`Phase3Hardening.ValidateAll` checks:

- URP render pipeline in Graphics and Quality settings, and Linear colour space.
- All four wrapper prefabs exist.
- Provenance component, populated identity/hash fields, and correct official flag.
- Collider presence and type per asset.
- Non-zero bounds; crate exactly 0.6 m; cable within 5% of documented size.
- No missing materials, all URP/Lit, every material has a `_BaseMap`.
- Radio has two LOD levels with a multi-renderer LOD0 and single-renderer LOD1; other assets have no LOD Group.
- Crate and cable prompts are valid, use the expected text, do not say `Use`, and have positive range/hold.
- No missing scripts on any wrapper.
- Scene exists, opens, contains all four named objects, the probe, the sensor, camera and light, and is in Build Settings.
- All five packed maps are imported linear.
- All four Phase 2 import prefabs are still present.
- Bridge attribution and radio non-official status.

Output: `Documentation/04_Audit/PHASE_3_VALIDATION_REPORT.txt` — **ALL CHECKS PASSED**, 91 PASS lines.

### 11.2 Phase 2 regression — 44/44

`ProjectSetup.ValidateAll` was re-run after the scene rebuild. Existing checks for pipeline, colour space, imported assets, scene instances, URP materials and the original prefabs still pass.

Output: `Documentation/04_Audit/UNITY_VALIDATION_REPORT.txt` — **ALL CHECKS PASSED**, 44 PASS lines.

### 11.3 EditMode tests — 31/31

Assembly `LastSignal.Tests.EditMode` covers:

- Prompt grammar and hold duration.
- One-shot availability.
- Sensor range rejection, priority ordering, cycling and interaction.
- Prefab provenance, crate scale, cable dimensions.
- Collider type per prefab.
- Bridge non-convex collider and static flag.
- Radio two-level LOD and no LODs on small props.
- Missing-script scan.
- URP/Lit shader and `_BaseMap` on every renderer material.
- Packed metallic-gloss presence, keyword and smoothness.
- Generated-map linear import and mipmaps.
- Bridge attribution and radio prototype status.
- Canonical crate/cable prompts.

Output: `Documentation/04_Audit/PHASE_3_EDITMODE_TEST_RESULTS.xml` —
`testcasecount="31" passed="31" failed="0"`.

### 11.4 PlayMode test — 1/1

`SceneLoads_InteractionWorks_NoMissingScripts_AndScreenshot`:

1. Loads `AssetVerification`.
2. Finds `OFFICIAL_Crate` and the `InteractionSensor`.
3. Positions the probe beside the crate, outside the higher-priority cable's range.
4. Asserts the sensor selects the crate and the prompt is `Search crate`.
5. Asserts `TryInteract` increments the interaction count.
6. Walks the whole scene asserting no missing scripts.
7. Samples 60 frames and logs the interval.
8. Captures `phase3_playmode_scene.png`.

Output: `Documentation/04_Audit/PHASE_3_PLAYMODE_TEST_RESULTS.xml` —
`testcasecount="1" passed="1" failed="0"`.

The first PlayMode run failed for two real reasons: the sensor correctly preferred the higher-priority cable, and the cable's convex collider exceeded Unity's hull limit. Both were fixed (test probe position, segmented cable colliders) and the suite was re-run. The failing run is not presented as a pass.

---

## 12. Performance baseline

Source: `Documentation/04_Audit/PHASE_3_PERFORMANCE_BASELINE.txt`.

| Metric | Value |
|---|---:|
| Scene GameObjects (including inactive LOD1 proxy) | 35 |
| Visible LOD0 renderers | 24 |
| Visible LOD0 triangles | 52,816 |
| Distinct materials | 7 |
| Distinct textures | 18 |
| Estimated uncompressed texture memory | 290.3 MB |

Per-wrapper totals:

| Wrapper | LOD0 triangles | Colliders | LODs |
|---|---:|---:|---:|
| Crate | 268 | 1 | 0 |
| Cable | 4,962 | 3 | 0 |
| Bridge | 5,036 | 2 | 0 |
| Radio | 42,350 | 1 | 2 |

Interpretation and limits:

- Texture memory is an **uncompressed RGBA32-with-mips estimate**, not a platform measurement. Real memory is lower after compression.
- The PlayMode test recorded a batchmode editor frame interval of **0.45 ms** over 60 frames. That is an editor observation, not a frame-rate benchmark, and it must not be quoted as a device target.
- No player build, device profile, thermal measurement or GPU capture was run. Production Bible performance targets remain unverified.
- The radio dominates the triangle count. Its LOD1 proxy exists precisely to cut that cost at distance; the transition threshold has not been tuned against device measurements.

---

## 13. Changes, preservation and backup

### 13.1 New files

- Four wrapper prefabs and their `.meta` files.
- Four provenance records.
- Six generated textures (five packed maps plus the 1×1 LOD colour) and `radio_lod_color.json`.
- `M_Radio_Prototype_LOD.mat`.
- Seven runtime scripts, one runtime asmdef, two test asmdefs and three test scripts.
- `Assets/Editor/Phase3Hardening.cs`.
- `UnityProject/Tools/generate_packed_maps.py`.
- Audit reports and rendered evidence under `Documentation/04_Audit/`.

### 13.2 Modified files

- `Assets/Scenes/AssetVerification.unity` — rebuilt with wrappers, probe and labels.
- Seven existing materials — packed maps or scalar values and instancing configured; names preserved.
- `Assets/GAMORA_Official/_MANIFEST.csv` — Phase 3 status and evidence appended; existing rows and columns preserved.
- Power cable FBX importer — `isReadable` toggled for collider generation and restored to `false`.

### 13.3 Preserved

- `Assets/ThirdParty/GAMORA_Official/Prefabs/*.prefab` — all four Phase 2 import prefabs.
- All source archives and extracted files under `Assets_External/`.
- All original textures.
- Story Bible v1.5 and Production Bible v1.3.
- Military Radio status `PAID_NOT_ACQUIRED`.

### 13.4 Backup

`_backups/phase3_pre_20261130/` contains the pre-Phase-3 `Assets` tree, `_MANIFEST.csv` and the Phase 1/2 report (≈115 MB). Restoring it would also restore the pre-Phase-3 scene and materials.

---

## 14. Evidence index

| Evidence | Location |
|---|---|
| Hardening log (warnings = 0) | `Documentation/04_Audit/PHASE_3_HARDENING_LOG.txt` |
| Phase 3 validation | `Documentation/04_Audit/PHASE_3_VALIDATION_REPORT.txt` |
| Phase 2 regression validation | `Documentation/04_Audit/UNITY_VALIDATION_REPORT.txt` |
| EditMode XML | `Documentation/04_Audit/PHASE_3_EDITMODE_TEST_RESULTS.xml` |
| PlayMode XML | `Documentation/04_Audit/PHASE_3_PLAYMODE_TEST_RESULTS.xml` |
| Performance baseline | `Documentation/04_Audit/PHASE_3_PERFORMANCE_BASELINE.txt` |
| Editor scene render | `Documentation/04_Audit/phase3_asset_hardening_scene.png` |
| PlayMode scene render | `Documentation/04_Audit/phase3_playmode_scene.png` |
| Manifest | `Assets/GAMORA_Official/_MANIFEST.csv` |
| Pre-Phase-3 backup | `_backups/phase3_pre_20261130/` |

### Reproduce

```bash
UNITY="/Applications/Unity/Hub/Editor/6000.6.7f1/Unity.app/Contents/MacOS/Unity"
cd "UnityProject"

# Regenerate packed maps (optional; deterministic)
python3 Tools/generate_packed_maps.py

# Build wrappers, materials, provenance, scene, baseline and preview
"$UNITY" -batchmode -projectPath "$PWD" \
  -executeMethod LastSignal.EditorTools.Phase3Hardening.RunAll -quit \
  -logFile "$PWD/phase3_setup.log"

# Validate
"$UNITY" -batchmode -projectPath "$PWD" \
  -executeMethod LastSignal.EditorTools.Phase3Hardening.ValidateAll -quit \
  -logFile "$PWD/phase3_validate.log"
"$UNITY" -batchmode -projectPath "$PWD" \
  -executeMethod LastSignal.EditorTools.ProjectSetup.ValidateAll -quit \
  -logFile "$PWD/validate.log"

# Tests (omit -quit; the runner exits itself)
"$UNITY" -batchmode -projectPath "$PWD" -runTests -testPlatform EditMode \
  -testResults "$PWD/EditModeResults.xml" -logFile "$PWD/editmode_tests.log"
"$UNITY" -batchmode -projectPath "$PWD" -runTests -testPlatform PlayMode \
  -testResults "$PWD/PlayModeResults.xml" -logFile "$PWD/playmode_tests.log"
```

---

## 15. Known issues and blockers

### 15.1 Military Radio — blocked

The official Military Radio was **not** acquired. The Fab listing presents a paid Professional tier and no Free badge, despite embedded data showing a USD 0.00 Personal tier. Project decision stands: `PAID_NOT_ACQUIRED`.

The Poly Haven vintage radio is a CC0 prototype stand-in. It is **not** an official GAMORA asset, it is not a competition-compliant substitute, and no report or manifest entry claims otherwise.

Owner action required, one of:

1. Authorise acquisition of the free Personal tier and re-run the import/hardening path.
2. Formally accept an empty official radio slot for the vertical slice.
3. Replace the requirement with an approved alternative.

### 15.2 Production Bible §A.6.2 contradiction

§A.6.2 states all four assets are free at Personal tier. The recorded storefront evidence for the Military Radio conflicts with that. This contradiction was not resolved by editing either Bible. It needs an owner ruling so the audit trail is internally consistent.

### 15.3 Cable collider is an approximation

The cable uses three segmented boxes, not a hull. It is accurate enough for a small floor prop but will not match the cord's exact curve. If gameplay later requires precise cable collision, revisit with a simplified collision mesh authored deliberately rather than generated from the render mesh.

### 15.4 Texture memory is an estimate

290.3 MB is uncompressed RGBA32+mips for 18 distinct textures. It is not a build size and not a device memory measurement. Before a player build, set platform compression per texture and re-measure.

### 15.5 No performance target has been verified

No player build exists. No device, thermal or GPU profile was run. Do not treat §12 as evidence that a frame-rate target is met.

### 15.6 Radio LOD transition is untuned

Thresholds 0.10 / 0.03 are a reasonable starting point, not a measured optimum. They should be reviewed once a real camera rig and island scale exist.

---

## 16. Phase 4 handoff — playable island foundation

Phase 3 ends with four hardened, provenance-carrying prefabs and a working interaction sensor. The next milestone is the **playable island foundation**, not a mission.

Exact next milestone:

> Build a walkable island blockout in a new scene using the hardened prefabs, with a first-person or third-person controller that drives `InteractionSensor`, and prove traversal, crate stacking, cable pickup/splice targeting and bridge crossing on a real navmesh/ground layout. No story events, no mission scripting, no dialogue, and no official radio dependency.

Suggested Phase 4 work items:

1. Create `Assets/Scenes/Island_Blockout.unity`; keep `AssetVerification.unity` as the regression scene.
2. Add a minimal player controller (CharacterController-based) that owns one `InteractionSensor` and calls `Scan`/`CycleTarget`/`TryInteract` from input.
3. Lay out a small island blockout with the crate, cable and bridge wrappers at gameplay scale; verify 1.2 m crate stacking and bridge traversal.
4. Add a HUD prompt binding that reads `InteractionPrompt.Text` and a hold-progress meter driven by `HoldDuration`.
5. Decide whether bridge traversal needs a trigger volume or simply walkable collider geometry; do not add an invented `Cross bridge` prompt.
6. Re-run all four gates and add PlayMode traversal tests.
7. Only after traversal is proven, start mission-beat scripting against Story Bible v1.5.

Open owner decisions carried into Phase 4:

- Military Radio acquisition or formal empty-slot acceptance.
- Production Bible §A.6.2 free-Personal contradiction.
- Whether the island blockout should target desktop-only or also mobile thermal budgets, since that changes the texture-compression and LOD plan.

---

*End of Phase 3 report.*
