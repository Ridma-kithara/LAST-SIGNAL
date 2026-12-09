# GAMORA ASSET TECHNICAL AUDIT
## LAST SIGNAL — NEXUS FORGE

| Field | Value |
|---|---|
| Document ID | GAMORA-TEC-001 |
| Version | 1.0 |
| Date | 2026-11-29 |
| Engine target | Unity 6 URP |
| Pipeline | Blender → FBX → Unity |
| Assets in scope | 4 |
| Files inspected | 0 |
| File-level checks passed | 0 |
| File-level checks failed | 0 |
| Checks not performed | All — no files acquired |
| Status | **PRE-ACQUISITION AUDIT — METADATA ONLY** |

---

## 1. Audit status statement

This document is an honest technical audit of an empty asset folder.

No mesh, texture, material or archive has been inspected, because none has been downloaded. Every check that requires a file is marked `NOT PERFORMED` with the reason. Nothing in this document should be read as a measurement.

What this document *does* provide:

1. A verified record of what each listing publishes about its own technical content.
2. A structured checklist that will be executed the moment files arrive.
3. A pre-emptive risk analysis derived from the published data.
4. The conversion and optimisation standard the assets must meet before they enter `Unity_Ready/`.

### Status legend

| Status | Meaning |
|---|---|
| `PUBLISHED` | Stated by the listing itself. Treated as a claim, not a measurement. |
| `NOT PERFORMED` | Could not be checked; no file. |
| `PASS` | Measured and acceptable. |
| `CONDITIONAL` | Measured and acceptable only with the stated processing. |
| `FAIL` | Measured and requires rework or rejection. |

At version 1.0, there are no `PASS`, `CONDITIONAL` or `FAIL` results. Any future version that reports one must cite the file and the measurement.

---

## 2. Method

| Step | Detail |
|---|---|
| Listing metadata | Parsed from each listing's embedded JSON payload, captured 2026-11-29 |
| Description text | Extracted from listing body |
| Format availability | Extracted from the listing's "Included formats" tabs and badge labels |
| File inspection | Not possible — no download |
| Scene inspection | Not possible — no import |
| Performance measurement | Not possible — no scene |

---

## 3. Global technical standard

Every asset must satisfy the following before it is copied into `Unity_Ready/`. This standard applies to all four and is not repeated per asset except where an asset has a specific exception.

### 3.1 Scale and orientation

| Requirement | Standard |
|---|---|
| Unit scale | 1 Blender unit = 1 metre |
| Unity import scale factor | 1.0 |
| Up axis | Y-up in Unity; Blender Z-up handled by FBX exporter |
| Forward axis | −Z forward in Unity |
| Applied transforms | Location, rotation and scale applied in Blender before export |
| Pivot | Base-centre for props placed on ground; origin at the functional pivot for interactive parts |
| Ground contact | Mesh sits at y = 0 with no offset fudge in the prefab |

**Verification.** Import the FBX into an empty Unity scene with a 1 m cube. Compare bounding boxes. A mismatch greater than 2% is a `FAIL` and requires a Blender rescale on a copy.

### 3.2 Mesh integrity

| Check | Acceptance |
|---|---|
| Non-manifold geometry | None on visible surfaces |
| Degenerate faces | Zero |
| Flipped normals | Zero on exterior |
| Duplicate vertices | Merged where they do not break UV seams |
| Interior geometry | Removed if never visible |
| Ngons | Triangulated or quads only; no ngons at export |
| UV seams | Present where needed; no stretched islands |
| Lightmap UVs | Generated in Unity, not authored |

### 3.3 Materials and URP conversion

All four assets ship with PBR map sets authored for a generic or Unreal workflow. Unity 6 URP/Lit expects a packed mask map, not separate metallic and roughness textures. Conversion is mandatory.

| Source map | URP destination | Channel |
|---|---|---|
| Base Color / Albedo | `_BaseMap` | RGB |
| Normal | `_BumpMap` | RGB (OpenGL or DirectX — must be set correctly) |
| Metallic | `_MetallicMap` | R |
| Roughness / Gloss | `_MetallicMap` | A (smoothness = 1 − roughness) |
| Ambient Occlusion | `_OcclusionMap` | G |
| Height / Displacement | Not used at runtime | — |
| Specular | Not used in URP/Lit metallic workflow | — |
| Cavity | Optional detail mask | — |

**Two valid conversion routes:**

1. **Unity Importer route.** Use the URP material upgrader or a custom `AssetPostprocessor` that packs metallic/smoothness/AO into a single mask texture on import. Keeps the source textures untouched.
2. **Blender bake route.** Repack in Blender or an image tool, export a `_MaskMap` PNG, and author the URP material in Unity. Produces a cleaner artefact but adds a manual step per asset.

For four assets, route 1 is preferred: it is repeatable and keeps provenance clean.

**Normal map convention.** The Military Radio and Bridge are likely authored for DirectX (Unreal) normal maps. Unity expects OpenGL convention by default. If lighting looks inverted on import, flip the green channel in the importer settings rather than editing the texture.

### 3.4 Texture budget

The project targets realistic but performance-balanced presentation on Windows PC and macOS. Proposed caps:

| Asset | Authored | Target max | Rationale |
|---|---|---|---|
| Wooden Crate | PNG, size unpublished | 1024 | Small prop, repeated frequently |
| Power Cable | Megascans set, 5388 px/m | 1024 | Small prop, close inspection only |
| Bridge | 4096 × 4096 | 2048 hero / 1024 background | Large surface, mid-distance |
| Military Radio | 2K–4K | 2048 hero | Interactive hero prop |

Compression: BC7 on desktop, ASTC 6×6 if a mobile or Mac Apple Silicon variant is produced. Mipmaps on. Streaming on for the 2048 sets. sRGB off for mask and normal maps.

These caps are a proposal. They are not measurements, and they are not yet validated against a running build.

### 3.5 LOD policy

| Asset | LOD0 | LOD1 | LOD2 | Notes |
|---|---|---|---|---|
| Wooden Crate | Source | 50% | 20% + billboard optional | Crate is small; LOD1 may be unnecessary |
| Power Cable | Source | 50% | 25% | Only needed if many instances |
| Bridge | Source | 50% | 25% | Required; large screen coverage at distance |
| Military Radio | Source (hero only) | 40% | 15% | Required for set dressing; hero radio may run LOD0 only |

The Military Radio listing explicitly states "no LODs". LOD generation is therefore mandatory, not optional. The Wooden Crate is mobile-optimised and may already be light enough to skip LODs; that decision waits for a triangle count.

### 3.6 Collision policy

| Asset | Collider | Rationale |
|---|---|---|
| Wooden Crate | Box collider, one per crate | Cheap, exact enough for a rectangular prop |
| Power Cable | Capsule or box per segment; no mesh collider | Thin geometry; mesh colliders are wasteful and unstable |
| Bridge | Mesh collider on the walkable deck only; box colliders on rails | Player must walk on it; rails must block falls |
| Military Radio | Box collider on casing; separate small colliders on interactive controls | Interaction needs precise hits on knobs and handset |

Convex mesh colliders are acceptable for the crate only if the box proves insufficient. Never use a non-convex mesh collider on a dynamic rigidbody.

### 3.7 Naming and folder output

```
Unity_Ready/
  <AssetName>/
    <AssetName>_LOD0.fbx
    <AssetName>_LOD1.fbx
    <AssetName>_LOD2.fbx
    Textures/
      T_<AssetName>_BaseColor.png
      T_<AssetName>_Normal.png
      T_<AssetName>_MaskMap.png
    Materials/
      M_<AssetName>.mat
    Prefabs/
      PF_<AssetName>.prefab
```

---

## 4. Asset 1 — Wooden Crate Low-poly PBR

### 4.1 Published technical claims

| Property | Value | Source |
|---|---|---|
| Style | Low-poly | Description |
| Texture format | PNG | Description |
| Workflow | PBR metalness, one set | Description |
| Optimisation claim | "optimized for mobile games" | Description |
| Triangle count | Not published | — |
| Dimensions | Not published | — |
| LODs | Not stated | — |
| Rig | None expected | — |
| Animations | None expected | — |

### 4.2 Check results

| Check | Status | Reason / finding |
|---|---|---|
| File formats present | NOT PERFORMED | No archive |
| Mesh integrity | NOT PERFORMED | No mesh |
| Scale | NOT PERFORMED | No dimensions published |
| Orientation | NOT PERFORMED | — |
| UVs | NOT PERFORMED | — |
| Materials | NOT PERFORMED | — |
| Textures present | NOT PERFORMED | — |
| Missing dependencies | NOT PERFORMED | — |
| Polygon count | NOT PERFORMED | Not published |
| Normals | NOT PERFORMED | — |
| Collision suitability | NOT PERFORMED | — |
| URP compatibility | NOT PERFORMED | — |
| Optimisation need | NOT PERFORMED | — |
| Blender conversion needed | NOT PERFORMED | — |

### 4.3 Pre-emptive risk analysis

| ID | Risk | Reasoning | Mitigation |
|---|---|---|---|
| CR-01 | Unknown scale | No dimensions published; low-poly props are often authored at arbitrary scale | Measure bounding box against a 1 m reference on import |
| CR-02 | Pivot at world origin | Common in marketplace props | Re-pivot to base-centre in Blender on a copy |
| CR-03 | Separate metallic and roughness maps | "PBR metalness" implies unpacked maps | Pack to URP mask map |
| CR-04 | Texture resolution unknown | Mobile-optimised suggests 512–1024, but unconfirmed | Measure and cap at 1024 |
| CR-05 | Lid not separable | A single mesh cannot open | If the crate must open, cut the lid in Blender on a copy, or use a static closed crate and animate a separate lid mesh |
| CR-06 | UV layout not tileable | Crate faces may share a single atlas | Acceptable; do not attempt tiling |

### 4.4 Required processing

1. Measure bounding box and triangle count.
2. Re-pivot to base-centre if needed.
3. Pack textures to URP mask map.
4. Cap texture at 1024.
5. Add box collider.
6. Author `PF_Wooden_Crate` prefab with an optional lid variant.
7. Produce `LOD1` only if triangle count exceeds 3,000.

### 4.5 Acceptance criteria

- Imports at 1:1 scale within 2%.
- Sits at y = 0 with no offset.
- Renders correctly under URP/Lit with no magenta.
- Triangle count recorded and within budget.
- Prefab has a working collider.
- No missing texture references.

---

## 5. Asset 2 — Power Cable

### 5.1 Published technical claims

| Property | Value | Source |
|---|---|---|
| Texel density | 5388 px/m | Description |
| Physical size | 0.32 m × 0.58 m × 0.09 m | Description |
| Mesh type | Closed mesh | Description |
| Maps | AO, Displacement (high tier only), Specular, BaseColor, Bump, Cavity, Gloss, Normal, Roughness | Description |
| Publisher | Quixel Megascans | Listing |
| Triangle count | Not published | — |
| LODs | Not stated | — |

### 5.2 Check results

| Check | Status | Reason / finding |
|---|---|---|
| File formats present | NOT PERFORMED | No archive |
| Mesh integrity | NOT PERFORMED | Listing claims closed mesh; unverified |
| Scale | NOT PERFORMED | Listing states 0.32 × 0.58 × 0.09 m; unverified in file |
| Orientation | NOT PERFORMED | — |
| UVs | NOT PERFORMED | — |
| Materials | NOT PERFORMED | — |
| Textures present | NOT PERFORMED | — |
| Missing dependencies | NOT PERFORMED | — |
| Polygon count | NOT PERFORMED | Not published; Megascans props are often high |
| Normals | NOT PERFORMED | — |
| Collision suitability | NOT PERFORMED | Closed mesh is a good sign |
| URP compatibility | NOT PERFORMED | — |
| Optimisation need | NOT PERFORMED | Likely high; Megascans source is dense |
| Blender conversion needed | NOT PERFORMED | Likely yes for decimation and LODs |

### 5.3 The scale finding

This is the most consequential pre-acquisition finding in the whole audit.

The asset measures **0.58 m in its longest axis**. It is a plug with a short cord. It is not a cable run, not a span, not a reel.

The integration brief asks for "generator repair, radio restoration, electrical connection puzzles, power-routing interactions". Those mechanics imply cables that reach between two points several metres apart. The official asset cannot do that on its own.

**Design response — approved approach for planning:**

| Role | Implementation |
|---|---|
| Connector at each end | The official asset, used at authored scale |
| Span between connectors | A separate tiled cable spline or a simple tube mesh, authored in-house as `Custom_Assets`, clearly labelled as custom |
| Short jumper runs | The official asset alone, where 0.58 m is correct |

This preserves the official asset in a meaningful gameplay role (the plug is the thing the player interacts with and the thing that visibly connects) while not pretending a 0.58 m cord is a 12 m power run. The custom span is not an official asset and must never be labelled as one.

### 5.4 Pre-emptive risk analysis

| ID | Risk | Reasoning | Mitigation |
|---|---|---|---|
| PC-01 | Asset is far shorter than the mechanic needs | Published 0.58 m length | Connector-plus-spline design; do not stretch the mesh |
| PC-02 | High triangle density | Megascans source quality | Decimate on a copy; target under 5,000 tris for a prop |
| PC-03 | 8K or 4K textures | Megascans default | Downscale to 1024; texel density is already generous |
| PC-04 | Displacement map absent in free tier | Listing says "high tier only" | Do not rely on displacement; use normal map |
| PC-05 | Specular and gloss maps do not map to URP/Lit metallic | Different workflow | Convert gloss to smoothness; discard specular |
| PC-06 | Pivot at plug or at cord midpoint | Unknown | Re-pivot to the plug face for snapping |
| PC-07 | Non-uniform scaling artifacts if stretched | Thin cylindrical geometry | Never non-uniformly scale; tile instead |

### 5.5 Required processing

1. Measure actual bounding box; confirm 0.58 m.
2. Count triangles; decimate to under 5,000 if above.
3. Re-pivot to the plug mating face.
4. Convert gloss to smoothness; pack mask map.
5. Downscale textures to 1024.
6. Build a socket-snap prefab with a defined connection transform.
7. Author a separate custom cable-span prefab for runs.
8. Add capsule colliders along the cord; no mesh collider.

### 5.6 Acceptance criteria

- Plug mates visually with the custom socket at 1:1 scale.
- No stretching in any prefab instance.
- Triangle count under 5,000.
- Textures at or below 1024.
- Mask map present; no magenta under URP.
- Snap transform aligns within 1 cm.

---

## 6. Asset 3 — Bridge

### 6.1 Published technical claims

| Property | Value | Source |
|---|---|---|
| Texture resolution | 4096 × 4096 | Description |
| Material | PBR, "all necessary textures" | Description |
| Formats | FBX, OBJ, glTF, GLB, USDZ | Listing |
| Span | Not published | — |
| Triangle count | Not published | — |
| Modularity | Not published | — |
| LODs | Not stated | — |
| Collision | Not stated | — |

### 6.2 Check results

| Check | Status | Reason / finding |
|---|---|---|
| File formats present | NOT PERFORMED | No archive |
| Mesh integrity | NOT PERFORMED | — |
| Scale | NOT PERFORMED | Span not published |
| Orientation | NOT PERFORMED | — |
| UVs | NOT PERFORMED | — |
| Materials | NOT PERFORMED | — |
| Textures present | NOT PERFORMED | 4K claimed |
| Missing dependencies | NOT PERFORMED | — |
| Polygon count | NOT PERFORMED | — |
| Normals | NOT PERFORMED | — |
| Collision suitability | NOT PERFORMED | Walkable deck required |
| URP compatibility | NOT PERFORMED | — |
| Optimisation need | NOT PERFORMED | 4K textures are the main concern |
| Blender conversion needed | NOT PERFORMED | Likely for modular splitting and LODs |

### 6.3 Pre-emptive risk analysis

| ID | Risk | Reasoning | Mitigation |
|---|---|---|---|
| BR-01 | Single non-modular mesh | Most marketplace bridges are one object | Measure span; if fixed, design ravines to the asset, not the reverse |
| BR-02 | 4K textures on a mid-distance object | Published 4096 | Downscale to 2048 hero, 1024 background |
| BR-03 | No collision | Not stated | Author deck mesh collider plus rail box colliders |
| BR-04 | Walkable surface has gaps or steps | Plank geometry | Add an invisible collision ramp over the deck if needed |
| BR-05 | Span too short for the ravine | Unknown | Scale the environment, or split and repeat a module on a copy |
| BR-06 | CC-BY attribution missed | Licence | Record credit before the asset enters a build |
| BR-07 | High triangle count on repeated instances | Unknown | LOD1 and LOD2 mandatory |

### 6.4 Required processing

1. Measure span, width, deck height and triangle count.
2. Determine whether the mesh is modular; document the result.
3. Split into modules on a copy if needed for variable spans.
4. Downscale textures.
5. Author deck and rail colliders.
6. Generate LOD1 and LOD2.
7. Add the attribution line to project credits.

### 6.5 Acceptance criteria

- Player can walk across the deck without snagging.
- Rails prevent falling.
- Span documented in metres.
- Textures at or below 2048 hero.
- LODs present and visually acceptable at 40 m.
- Attribution recorded.

---

## 7. Asset 4 — Military Radio

### 7.1 Published technical claims

| Property | Value | Source |
|---|---|---|
| Textures | 2K–4K, no UDIMs | Description |
| Meshes | 11 | Description |
| Topology | Triangulated | Description |
| Polycount | 260 – 23,600 triangles | Description |
| LODs | None | Description |
| Formats | FBX, Blender, Unreal Engine | Listing |
| Rig | Not stated | — |
| Animations | Not stated | — |

### 7.2 Check results

| Check | Status | Reason / finding |
|---|---|---|
| File formats present | NOT PERFORMED | No archive |
| Mesh integrity | NOT PERFORMED | — |
| Scale | NOT PERFORMED | Dimensions not published |
| Orientation | NOT PERFORMED | — |
| UVs | NOT PERFORMED | No UDIMs claimed; good |
| Materials | NOT PERFORMED | — |
| Textures present | NOT PERFORMED | — |
| Missing dependencies | NOT PERFORMED | — |
| Polygon count | NOT PERFORMED | Range published, per-mesh split unknown |
| Normals | NOT PERFORMED | — |
| Collision suitability | NOT PERFORMED | — |
| URP compatibility | NOT PERFORMED | — |
| Optimisation need | NOT PERFORMED | LODs absent |
| Blender conversion needed | NOT PERFORMED | Likely for LODs and part separation |

### 7.3 Pre-emptive risk analysis

| ID | Risk | Reasoning | Mitigation |
|---|---|---|---|
| MR-01 | No LODs | Explicitly stated | Generate LOD1 and LOD2 |
| MR-02 | 23,600 tri upper bound | Stated range | Use the high-poly only as the hero prop |
| MR-03 | 4K textures | Stated 2K–4K | Cap hero at 2048 |
| MR-04 | Eleven meshes with unclear hierarchy | Stated count | Map the hierarchy before prefabbing; name parts |
| MR-05 | Interactive parts not separated | Unknown | Separate knobs, handset and antenna on a copy |
| MR-06 | Unreal material instances in the UE package | Format offered | Use the FBX, not the `.uasset` |
| MR-07 | Scale unknown | Not published | Measure against a 1 m reference |
| MR-08 | Antenna thin geometry | Typical | Capsule collider, not mesh |

### 7.4 Required processing

1. Import FBX, not the Unreal package.
2. Map the eleven meshes and name them by function.
3. Measure scale and re-pivot.
4. Separate interactive parts on a copy: tuning knob, volume knob, handset, antenna, power switch.
5. Generate LOD1 and LOD2.
6. Cap textures at 2048 hero.
7. Author box collider on the casing plus small colliders on controls.
8. Build `PF_Military_Radio` with animation hooks for knob rotation and handset lift.

### 7.5 Acceptance criteria

- Eleven meshes accounted for and named.
- Interactive parts animate without intersecting the casing.
- LOD1 and LOD2 present.
- Hero texture at or below 2048.
- Triangle count recorded per mesh.
- Radio reads clearly at interaction distance under URP lighting.

---

## 8. Cross-asset findings

### 8.1 What the four assets have in common

| Finding | Consequence |
|---|---|
| All are static PBR props | No rigging, animation or shader dependency to resolve |
| All offer FBX | One import path for all four; no format divergence |
| All are free at Personal | No budget approval needed |
| All are login-gated | One blocker for the whole set |
| None publishes triangle counts except the Radio | Four unknowns until download |
| None publishes dimensions except the Cable | Scale is the top technical risk across the set |
| None ships URP materials | Conversion is mandatory for all four |

### 8.2 The three real technical risks

1. **Scale.** Only the Power Cable publishes a size. The other three must be measured, and marketplace props frequently import at 100× or 0.01× scale.
2. **Texture weight.** Two assets publish 4K. In a performance-balanced game, 4K on a crate-sized prop or a mid-distance bridge is waste. Downscaling is a certainty, not a maybe.
3. **The Power Cable's role.** The asset is a 0.58 m plug. The mechanic wants a cable run. This is a design constraint discovered before import, which is the cheapest possible time to discover it.

### 8.3 What is *not* a risk

- Shader complexity. These are opaque PBR props.
- Rigging. None required.
- Animation. None shipped; all interaction animation is authored in Unity.
- Licence cost. Zero for all four.
- Format lock-in. FBX is universal.

---

## 9. Blender conversion requirements

| Asset | Blender work required | Estimated effort |
|---|---|---|
| Wooden Crate | Re-pivot, optional lid cut, optional decimate | Low |
| Power Cable | Decimate, re-pivot, optional span authoring (separate custom asset) | Medium |
| Bridge | Measure, possible modular split, decimate for LODs, collider proxy | Medium to high |
| Military Radio | Part separation, LOD generation, decimate | Medium |

Rules:

1. Never open the file in `Original/`.
2. Copy to `Extracted/`, work there.
3. Save Blender sources in `Extracted/` as `<AssetName>_work.blend`.
4. Export only final meshes to `Unity_Ready/`.
5. Keep a written note of every destructive operation (decimate ratio, cut, merge).

---

## 10. URP conversion matrix

| Asset | Base map | Normal | Mask map needed | Emission | Transparency | Double-sided |
|---|---|---|---|---|---|---|
| Wooden Crate | Yes | Yes | Yes | No | No | No |
| Power Cable | Yes | Yes | Yes | No | No | No |
| Bridge | Yes | Yes | Yes | No | No | Maybe on rails |
| Military Radio | Yes | Yes | Yes | Optional dial glow | No | No |

All four use `Universal Render Pipeline/Lit`. None requires a custom shader. None requires Shader Graph. If a dial glow is added to the radio, use emission on the Lit material rather than a separate shader.

---

## 11. Performance budget proposal

Not validated. Proposed only.

| Asset | Tris LOD0 | Tris LOD1 | Tris LOD2 | Texture | Draw calls |
|---|---|---|---|---|---|
| Wooden Crate | ≤ 3,000 | ≤ 1,500 | ≤ 600 | 1024 | 1 |
| Power Cable | ≤ 5,000 | ≤ 2,500 | ≤ 1,000 | 1024 | 1 |
| Bridge | ≤ 20,000 | ≤ 10,000 | ≤ 4,000 | 2048 | 1–3 |
| Military Radio | ≤ 24,000 | ≤ 9,000 | ≤ 3,500 | 2048 | 1–2 |

These figures are targets for the audit to test against, not measurements. A build must confirm them before any performance claim is made.

---

## 12. Execution checklist for the day files arrive

Run in this order. Record every result in a new version of this document.

1. Hash each archive; add to register.
2. Extract to `Extracted/`; confirm original archive untouched.
3. List every file in the package; record formats, texture counts, texture sizes.
4. Open each FBX in Blender on a copy; record bounding box in metres.
5. Record triangle count per mesh.
6. Check normals and non-manifold geometry.
7. Check UV presence and obvious stretching.
8. Identify every material and its texture slots.
9. Identify missing dependencies.
10. Decide LOD strategy per asset.
11. Perform conversion and export to `Unity_Ready/`.
12. Import into a Unity 6 URP test scene.
13. Verify scale against a 1 m cube.
14. Verify materials render without magenta.
15. Assign colliders.
16. Build prefabs.
17. Capture screenshots as evidence.
18. Update this audit with `PASS` / `CONDITIONAL` / `FAIL` per check.
19. Update the register's acquisition and integration fields.
20. Only then mark any asset as integrated.

---

## 13. Sign-off

| Question | Answer |
|---|---|
| Were the four assets technically audited? | No. Their listings were audited; their files were not. |
| Is any asset ready for Unity? | No. |
| Is any asset verified against URP? | No. |
| Is the audit useful anyway? | Yes — it converts four listing pages into a risk register, a conversion standard and a 20-step execution plan, and it catches the Power Cable scale problem before any work is done. |
| What unblocks it? | Four downloaded archives in the four `Original/` folders. |

**Status: PRE-ACQUISITION AUDIT COMPLETE. FILE-LEVEL AUDIT NOT STARTED.**
