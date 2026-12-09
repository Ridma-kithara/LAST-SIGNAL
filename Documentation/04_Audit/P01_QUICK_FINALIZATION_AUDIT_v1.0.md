# P01 — Quick Finalization Audit v1.0

| Field | Value |
|---|---|
| Scope | `CHR-01`, `CHR-02`, `CHR-03`, `CHR-24`, `CHR-26` |
| Inputs reviewed | P01 evidence report, change proposal, final manifests, register, validation, test XML, engine/character captures |
| Dataset / Bibles / register / statuses changed | **No** |
| P02–P23 started | **No** |
| Date | 2026-12-05 |
| Disposition | **Technical foundation PASS; visual quality PARTIAL. Do not mark all five rows complete.** |

## 1. Requirement statuses

| Row | Audit status | Basis |
|---|---|---|
| `CHR-01` Rowan realistic model | **PARTIAL — visual** | Numeric G.2.1 budgets met (51,028 / 25,644 / 11,815 / 4,810 tris; 1.733 m; 4 materials; 4K head / 2K body). Visuals still read as a stylised procedural mannequin, not the realistic canon character. |
| `CHR-02` Humanoid rig / hit volumes | **PASS — technical** | Valid Unity Humanoid avatar (55 human bones, `isHuman=True`, `isValid=True`), 180-bone skeleton, 30 finger bones, 6 hit volumes, 9 canon clips, grips preserved. Retarget and validation pass. |
| `CHR-03` Facial shapes / lip sync | **PASS — technical** | 40 imported shape keys; `FacialRigController` + `AudioLipSync`; PlayMode viseme/lip-sync/animator tests pass. No dialogue-scene performance capture; extreme-expression quality not artist-reviewed. |
| `CHR-24` Shared hair / cloth shaders | **PARTIAL — approval + visual** | Shared `LAST SIGNAL/Character Surface` shader exists and is used by hair/gear, with wet/worn response. Owner approval of the new shader is outstanding, and hair/cloth visuals remain stylised. |
| `CHR-26` Four-level LODs | **PARTIAL — scope + visual** | Rowan has 4 descending LODs at budget. The requirement's acceptance text also covers named NPCs, which P01 does not build; LOD1–LOD3 silhouette/facial loss has not been artist-reviewed. |

## 2. Remaining visual gaps (all five rows)

- **Face / head:** smooth mannequin planes; eye apertures read nearly closed with blank gaze; brows are floating rods; lips look detached; flat crescent ears; no pores, wrinkles, skin breakup, asymmetry or scan-based likeness. Facial shapes exist but have no visual stress test at expression extremes.
- **Hair:** scalp shell plus glossy ribbon/strip geometry; no strand cards, anisotropic highlight, flyaways, or believable bun/ponytail silhouette.
- **Hands:** paddle/mitten silhouette; detached-looking thumb; no knuckle creases, tendons or nail beds; dark seam and cyan sliver at the wrist/cuff.
- **Cloth / gear:** floating shoulder caps, collar gap and dark chest slit, cyan shoulder artifact, slab-like pack with floating straps; no folds, wrinkles, fabric weave, wear or decals; trousers read as blocky tubes.
- **Materials / presentation:** flat procedural albedo/normal/roughness; plastic specular response; no SSS approximation, hair alpha/anisotropy, or cloth sheen detail.
- **LODs:** numeric budgets pass, but LOD1–LOD3 silhouettes and facial-shape degradation are unreviewed.

## 3. Technical evidence check

| Gate | Result |
|---|---|
| Blender validation | 0 failures, `RESULT: PASS` |
| EditMode | 89 / 89 passed |
| Phase 5 validation | 160 passed, 0 failed |
| PlayMode Phase 6 | 4 / 4 passed |
| PlayMode non-capture | 34 / 34 passed |
| Built-player smoke | `COMPLETE failures=0 exit=0` |
| Protected files | Dataset, Bibles, register, scenes unchanged |

## 4. Manifest integrity

`P01_FINAL_SHA256_MANIFEST_v1.0.json` — **163 / 163 entries verified**, 0 missing, 0 mismatch (108,689,080 bytes).

- JSON SHA-256: `a12415728152b12d9581743382373c38b953e76b3bdb13bb0eda611d3283ede3`
- TXT SHA-256: `71d980cbcb8a8aa568fa66c23326df08e12987e0ad2cf7a5682247a0482bc437`

Audit nits for the next document revision (not edited here, to keep the manifest intact): the change proposal cites `P01_SHA256_MANIFEST_v1.0.*` instead of the actual `P01_FINAL_SHA256_MANIFEST_v1.0.*`, and lists a `Packing.hlsl` that is the URP package include, not a project file.

## 5. Five-row reissue safety

**Not safe as an all-five `VERIFIED_COMPLETE` reissue.** `CHR-01`, `CHR-24` and `CHR-26` do not meet their acceptance text, and `CHR-26` additionally names NPC LODs outside P01. A controlled mixed reissue (for example only `CHR-02`/`CHR-03` to `VERIFIED_COMPLETE`) is technically defensible but would fragment the five-row set. Recommended: **defer any reissue** and reissue all five once after the visual batch, when their true statuses are known.

## 6. Proposed consolidated improvement batch (not implemented)

**P01-VIS — Rowan visual finalization** (single art pass, then one reissue):

1. **Head/face rebuild:** anatomically grounded skull, eyelids/apertures, cornea/iris, brows, lips, nose, ears; 4K skin with pores/wrinkles/SSS; refit and stress-test all 40 shapes and visemes.
2. **Hair groom:** strand/card-based hair with alpha-tested cards, anisotropic shading, flyaways, believable bun/ponytail; hair LOD cards.
3. **Hands:** correct palm/finger topology, thumb opposition, knuckles, tendons, nails; remove wrist/cuff seam and cyan artifact.
4. **Gear/cloth:** tailored shoulder/collar/hem, redesigned pack and straps, fold/wrinkle normals, fabric weave, wear decals; remove chest slit and shoulder sliver.
5. **Shaders/materials:** extend `Character Surface` for hair anisotropy/alpha and cloth sheen; add SSS approximation for skin; align wet/worn response.
6. **LOD + evidence:** rebuild four LODs after art changes, artist-review LOD1–LOD3 silhouettes, re-run retarget/face/lip-sync and performance checks, regenerate register, captures, report and a fresh manifest.
7. **Regression:** preserve `CHR-02`/`CHR-03` behaviour and re-run EditMode, PlayMode and built-player suites.

Rows covered: `CHR-01` (primary), `CHR-24` (shader/visual), `CHR-26` (LOD visual + player), with `CHR-02`/`CHR-03` regression revalidation.

## 7. Recommended next action

1. Owner reviews this audit and the P01 evidence.
2. Approve **P01-VIS** as the next bounded batch (it resolves the visual debt for `CHR-01`, `CHR-24`, and the Rowan half of `CHR-26`).
3. After P01-VIS, re-run the full suite, regenerate evidence and manifest, then perform one controlled five-row reissue with mixed, truthful statuses as required.
4. No dataset, register, Bible or status change now; no P02–P23 work.

**STOP FOR OWNER REVIEW.**
