# LAST SIGNAL — PHASE 1 COMPLETION AND PHASE 2 PROGRESS REPORT

**Project:** LAST SIGNAL
**Team:** NEXUS FORGE
**Studio:** RK VANTAGE GAMES
**Competition:** GAMORA 2026
**Document ID:** GAMORA-P1-P2-COMP-001
**Version:** 1.0
**Date of record:** 30 November 2026
**Scope:** Completion of the free official Fab acquisitions, verification, Unity 6 URP import and asset test scene
**Staging root:** `LAST_SIGNAL/Assets_External/GAMORA_Official/`
**Unity project:** `LAST_SIGNAL/UnityProject/`
**Manifest:** `LAST_SIGNAL/Assets/GAMORA_Official/_MANIFEST.csv`
**Phase 1 result:** `COMPLETE FOR THE THREE FREE OFFICIAL ASSETS; MILITARY RADIO NOT ACQUIRED`
**Phase 2 result:** `UNITY 6 URP PROJECT CREATED; 3 OFFICIAL + 1 PROTOTYPE IMPORTED; 44/44 VALIDATION CHECKS PASSED`
**Gameplay:** `NOT STARTED` (by instruction; the test scene is asset verification only)

---

## 1. Executive summary

The three free GAMORA Fab assets were downloaded through the normal, visible
Safari session that was already signed in to Fab. The My Library page showed
exactly three assets — **Bridge**, **Power Cable** and **Wooden Crate Low-poly
PBR** — and each was downloaded from its own Fab download modal. The Military
Radio was not downloaded, carted or purchased.

All three archives passed `unzip -t`, were hashed with SHA-256, unpacked into
separate `Extracted/` working folders, and inspected at file level. Their FBX
files are valid Kaydara FBX Binary files; their textures are readable; their
material and dependency behaviour is recorded below. Original archives remain
unmodified in `Original/`. The Bridge CC BY 4.0 attribution is recorded in
`Bridge/ATTRIBUTION.txt`.

A Unity 6 project was created at `LAST_SIGNAL/UnityProject/` with Unity
**6000.6.7f1** and URP **17.6.0**. The three official assets were imported from
copies of `Extracted/`; the CC0 Poly Haven radio stand-in was imported from its
verified `Original/` folder. All four were given URP Lit materials and prefabs,
and placed in `Assets/Scenes/AssetVerification.unity`. A batchmode validation run passed
**44/44** checks, and a 1600×900 preview was rendered to
`Documentation/04_Audit/asset_verification_scene.png`.

**What this report does not claim.** No player build was made. No play-mode or
gameplay test was run. No device performance measurement exists. The Military
Radio is still absent and requirement 7 is still not fully met. The Production
Bible's wrapper-prefab requirements (colliders, LOD groups, provenance and
interaction components) are not yet implemented; this pass produced the import
and a basic verification scene, not the final integration prefabs.

---

## 2. Authority, inputs and document control

### 2.1 Authoritative inputs

| Input | Version / state | Use in this pass |
|---|---|---|
| `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | v1.5, current | Asset roles, mission bindings, Power Cable size constraint |
| `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | v1.3, current | Import rules, wrapper-prefab contract, validation criteria |
| `Documentation/04_Audit/Master_Audit_Report.md` | current | Audit status and open blockers |
| `Documentation/04_Audit/GAMORA_Compliance_Checklist.md` | current | Requirement 7 status |
| `Assets/GAMORA_Official_Asset_Register.md` | v1.0 | Listing facts and prior status |
| `Assets/GAMORA_Asset_Acquisition_Report.md` | v1.0 | Prior acquisition attempt and manual steps |
| `Assets/GAMORA_Asset_Technical_Audit.md` | v1.0 | Intended file-level audit method |
| `Assets/GAMORA_Asset_Integration_Matrix.md` | v1.0 | Intended mission usage |
| `Assets/GAMORA_Official/_MANIFEST.csv` | updated 30 Nov 2026 | Authoritative asset status |

### 2.2 Canon protection

The Story Bible v1.5 and the Production Bible v1.3 were read but **not
modified**. Their acquisition-status lines are historical and are now
superseded for the three free assets by this report and the manifest:

- Story Bible §M.3.2 still says all four assets are “Accessible, not
  downloaded” with an Epic login blocker.
- Production Bible §A.6.2 still describes authentication as the blocker.
- Production Bible §H.2.1, §H.3.1 and §H.4.1 still say “Not downloaded”.

Those lines are left untouched because the canon must not be edited in an asset
pass. The current status is the manifest and this report. A future canon revision
may reconcile them.

Two further canon notes:

1. Story Bible §M.3 lists the Bridge publisher as **TAK0YT0**. The live seller
   name in the listing payload is **kakoyto**. The manifest records the live
   value with the prior value in parentheses; the canon is unchanged.
2. Production Bible §A.6.2 says all four official assets are free at the
   Personal tier and that the USD 10.99 Professional tier is not required. The
   Military Radio storefront nevertheless presented a paid purchase flow with no
   `Free` badge. The project decision to record `PAID_NOT_ACQUIRED` and make no
   purchase stands; the contradiction is recorded in §4.4 and §9.

---

## 3. Safari acquisition record

### 3.1 Session and evidence

- Browser: Safari, normal visible UI only.
- Fab My Library: `https://www.fab.com/library`, authenticated session already
  present.
- My Library contents: exactly three asset cards — Bridge, Power Cable, Wooden
  Crate Low-poly PBR.
- Download flow: asset card download icon → Fab `Download` modal → the `fbx`
  row download button. The modal for the crate showed `Standard License`,
  `Included formats`, an `fbx` row (`wooden-crate-low-poly-pbr.zip`, 5.63 MB),
  and converted glTF/GLB/USDZ rows. The FBX row was used.
- No password, cookie, token, browser session store or protected endpoint was
  read, exported, copied or replayed. No authentication was bypassed. No
  purchase, cart, checkout or Professional licence was opened.
- Listing evidence captured in Phase 1:
  `Documentation/Assets/_evidence/phase1_20261130/` (four listing HTML pages,
  fetch log, Poly Haven page/files/info/licence, `EVIDENCE_SHA256.txt`).
- Bridge licence deed captured in Phase 2:
  `Documentation/Assets/_evidence/phase2_20261130/cc_by_4_0_deed.html` and
  `cc_licenses_list.html`.

### 3.2 Safari auto-extraction incident and fix

The first Wooden Crate download was automatically unpacked by Safari because
`Safari → Settings → General → Open “safe” files after downloading` was enabled.
The outer `.zip` was consumed and only the extracted folder
`~/Downloads/wooden-crate-low-poly-pbr/` remained (`source/Crate.zip` plus five
PNG textures). That was not acceptable as the preserved original archive.

The setting was unchecked through the visible Safari Settings UI and the crate
FBX was downloaded again. The second attempt produced a real archive
`wooden-crate-low-poly-pbr.zip` of 5,900,781 bytes. Its successful preservation
also confirms behaviourally that auto-extraction is now off. An intermediate
failed attempt left a 13-byte `wooden-crate-low-poly-pbr.zip.txt` containing
`expired token`; it is a download artefact, not an asset, and remains outside
the project in `~/Downloads`.

### 3.3 Downloads and hashes

All archives were moved with `mv -n` into empty `Original/` folders after
checking that the destination was empty. Nothing was overwritten.

| Asset | File | Bytes | SHA-256 | Original location |
|---|---|---:|---|---|
| Wooden Crate Low-poly PBR (Max3d) | `wooden-crate-low-poly-pbr.zip` | 5,900,781 | `67ccbb4bf6212057d51728270794ee43a902d26246b255bec863dec5b91b4061` | `Assets_External/GAMORA_Official/Wooden_Crate/Original/` |
| Power Cable (Quixel Megascans) | `power_cable_vgyiea1aw_mid.zip` | 9,406,069 | `ae2cd16d3dac8f0f388b263ee0131986911dd6de1b23d4f0d71f79f071cb2281` | `Assets_External/GAMORA_Official/Power_Cable/Original/` |
| Bridge (kakoyto) | `bridge.zip` | 49,911,707 | `b839323747d363b2d02eedf788a3113425358811bd613da9ab002126478ede4c` | `Assets_External/GAMORA_Official/Bridge/Original/` |
| Bridge (kakoyto) | `bridge.fbx` (separate Fab format download) | 595,580 | `0d922c4239bfb212de126a9ea863ad80f6b9878c3e79d1885b034f6f4e0e49b8` | `Assets_External/GAMORA_Official/Bridge/Original/` |

Download window: 30 November 2026, approximately 10:07–10:30 local time
(UTC+05:30). The manifest's `last_verified_utc` values are UTC.

---

## 4. Licence findings and attribution

### 4.1 Summary

| Asset | Licence as recorded | Attribution | Evidence |
|---|---|---|---|
| Wooden Crate | Fab Standard License (Personal and Professional both USD 0.00) | Not required | Listing payload; download modal `Standard License` |
| Power Cable | Fab Standard License (Personal and Professional both USD 0.00) | Not required | Listing payload; download modal `Standard License` |
| Bridge | CC BY 4.0 (version inferred from the captured deed) | **Required** | Listing name `CC-BY`; licence link → CC licence list; BY 4.0 deed captured |
| Military Radio | Fab Standard License (not acquired) | — | Listing payload; storefront paid flow |
| Poly Haven radio | CC0 1.0 | Not required (credit retained voluntarily) | Poly Haven licence page and API |

### 4.2 Fab Standard License assets

The Wooden Crate and Power Cable listings record both a Personal and a
Professional tier at USD 0.00. The Fab download modal exposed a single free
`Standard License` download and did **not** expose a Personal/Professional tier
selector in this flow. No paid tier, cart, checkout or payment flow was opened.
The acquisition is recorded under the free Standard licence; this is an
inference from the free listing and the absence of any paid flow, not a claim
that a “Personal” radio button was clicked.

The Fab Standard License permits project use and modification and forbids
standalone resale or redistribution. No credit is required. The licence text
remains the publisher's; this report does not replace it.

### 4.3 Bridge — CC BY 4.0

The listing's licence name is `CC-BY`, and its payload contains both `isCc` and
`isCc0` flags. The licence link in the Fab download modal resolves to the
Creative Commons licence list; the captured deed is **Attribution 4.0
International (CC BY 4.0)**. The listing does not print a version number, so the
4.0 version is inferred from the deed the licence link leads to. The package
itself contains no licence deed.

The conservative reading required by Production Bible §H.4.2 is therefore
retained: **CC BY 4.0, attribution required**. Because the package contains no
licence file, the listing's `CC-BY` name and the captured 4.0 deed are the
controlling evidence. The attribution is recorded in:

- `Assets_External/GAMORA_Official/Bridge/ATTRIBUTION.txt`
- `UnityProject/Assets/ThirdParty/GAMORA_Official/Bridge/ATTRIBUTION.txt`

Required credit line:

> “Bridge” by kakoyto, licensed under CC BY 4.0
> (https://creativecommons.org/licenses/by/4.0/)

Changes indicated for CC BY: imported to Unity 6 URP; textures resized to a 2048
maximum on import; URP Lit materials authored in Unity; the Earth and Water
diorama meshes excluded from the prefab; display-only normalisation in the test
scene. The original archive and textures are unchanged in `Original/`.

### 4.4 Military Radio — not acquired

- Listing: `https://www.fab.com/listings/3ede1715-cfb0-4645-9afa-0e3122e733ab`
- Storefront: `Buy now`, `Add to cart`, `Select a license`; no `Free` badge.
- Embedded payload: USD 10.99 Professional tier; a USD 0.00 Personal tier is
  also present in the data.
- Action taken: none. No checkout, no cart, no payment, no download.
- Recorded status: `PAID_NOT_ACQUIRED`, Unity status `NOT_IMPORTED`.

This conflicts with Production Bible §A.6.2, which says the Personal tier is
free and the Professional tier is not required. The project decision to make no
purchase was applied as instructed. The owner must resolve the contradiction in
§9 before the Military Radio slot can be filled.

### 4.5 Poly Haven prototype alternative

The Vintage Radio Transceiver by Mateusz Sadek (Poly Haven) is CC0 1.0. All nine
files match the publisher's MD5 and byte size; the staged set totals 63,542,366
bytes. It remains `ALTERNATIVE_FOR_PROTOTYPE_ONLY`. It is **not** an official
GAMORA asset, does not satisfy requirement 7, and must never be presented as the
Fab Military Radio.

---

## 5. Archive verification and extraction

### 5.1 Integrity

All three official archives passed `unzip -t` with “No errors detected in
compressed data”. Working copies were extracted to separate `Extracted/`
folders and hashed into `HASHES.sha256` per folder. `Original/` was not touched.

### 5.2 Wooden Crate contents

Outer archive `wooden-crate-low-poly-pbr.zip`:

| Entry | Bytes |
|---|---:|
| `source/Crate.zip` | 2,965,487 |
| `textures/Crate_AO.png` | 63,186 |
| `textures/Crate_Roughness.png` | 145,944 |
| `textures/Crate_Metalness.png` | 2,580 |
| `textures/Crate_Albedo.png` | 1,195,335 |
| `textures/Crate_Normal.png` | 1,527,485 |

Inner `source/Crate.zip`:

| Entry | Bytes | Notes |
|---|---:|---|
| `Crate/Crate.fbx` | 40,400 | Kaydara FBX Binary; SHA-256 `15875c66acbd91cb7b717bf118f37960cb31c9baac6306137a4a8fdc59962f2e` |
| `Crate/Crate.obj` | 17,514 | OBJ also supplied |
| `Crate/Crate.mtl` | 241 | 3ds Max Wavefront exporter material |
| `Crate/textures/Crate_Albedo.png` | 1,197,014 | 1024×1024 |
| `Crate/textures/Crate_Normal.png` | 1,529,164 | 1024×1024 |
| `Crate/textures/Crate_AO.png` | 69,787 | 512×512 |
| `Crate/textures/Crate_Metalness.png` | 4,463 | 512×512 |
| `Crate/textures/Crate_Roughness.png` | 147,466 | 512×512 |

Dependency finding: the FBX references `textures\Crate_*.png` relatively and
resolves correctly when the FBX and `textures/` sit together under
`Extracted/source/FBX/Crate/`. No external dependency is missing.

The OBJ is also readable: 128 vertices, 64 UVs, 138 normals and 268 triangles.
It references `Crate.mtl`, whose single material is a neutral `wire_204204204`
entry with no texture maps; the PNG textures are supplied separately and the
FBX is the textured import path.

### 5.3 Power Cable contents

| Entry | Bytes | Notes |
|---|---:|---|
| `Power_Cable_vgyiea1aw_Mid.fbx` | 167,488 | Kaydara FBX Binary; SHA-256 `b00c1ec347a9442f407c3901f13e7ccdd406d5fe49917e14a6b982fbd9a2c07f` |
| `Power_Cable_vgyiea1aw_Mid_2K_AO.jpg` | 1,062,924 | 2048×2048 |
| `Power_Cable_vgyiea1aw_Mid_2K_BaseColor.jpg` | 1,027,319 | 2048×2048 |
| `Power_Cable_vgyiea1aw_Mid_2K_Bump.jpg` | 752,677 | 2048×2048 |
| `Power_Cable_vgyiea1aw_Mid_2K_Cavity.jpg` | 1,179,348 | 2048×2048 |
| `Power_Cable_vgyiea1aw_Mid_2K_Gloss.jpg` | 817,327 | 2048×2048 |
| `Power_Cable_vgyiea1aw_Mid_2K_Normal.jpg` | 3,057,095 | 2048×2048 |
| `Power_Cable_vgyiea1aw_Mid_2K_Roughness.jpg` | 791,603 | 2048×2048 |
| `Power_Cable_vgyiea1aw_Mid_2K_Specular.jpg` | 517,024 | 2048×2048 |
| `vgyiea1aw.json` | 30,315 | Quixel metadata |

The JSON records `physicalSize = 1x1`, `highest_available_res = 8192` and a
texel density of 5388. The `mid` tier was chosen for Intel Mac performance; the
high tier (36.54 MB) and raw 8K tier (241.21 MB) were not downloaded.

Dependency finding: the FBX has **no embedded texture references**. Materials
must be assigned manually; this was done in Unity.

### 5.4 Bridge contents

`bridge.zip` (49,911,707 bytes):

| Entry | Bytes | Notes |
|---|---:|---|
| `Bridge.blend` | 2,502,272 | Blender source |
| `Bridge_BaseColor.jpg` | 12,544,943 | 4096×4096 |
| `Bridge_Normal.jpg` | 17,097,510 | 4096×4096 |
| `Bucket_BaseColor.jpg` | 4,555,309 | 2048×2048 |
| `Bucket_Metallic.jpg` | 4,466,157 | 2048×2048 |
| `Bucket_Normal.jpg` | 5,279,869 | 2048×2048 |
| `lilienstein_2k.exr` | 6,015,061 | 2048×1024 environment EXR |

Separate Fab format download: `bridge.fbx` (595,580 bytes), Kaydara FBX Binary,
SHA-256 `0d922c4239bfb212de126a9ea863ad80f6b9878c3e79d1885b034f6f4e0e49b8`.

Dependency finding: the FBX references `\Bridge\*.jpg` with Windows separators;
those paths do not resolve in the delivered layout. Textures were reassigned
manually in Unity. The FBX contains four mesh objects — **Bridge**, **Bucket**,
**Earth** and **Water**. Earth and Water are diorama environment meshes, not the
bridge asset; they were excluded from the Unity prefab. The originals are
untouched.

### 5.5 Poly Haven radio contents

`Original/` contains `vintage_radio_transceiver_2k.fbx` (1,530,908 bytes) and
eight 2048×2048 textures: main diffuse/normal/roughness/metal and accessories
diffuse/normal/roughness/metal. Embedded texture paths do not resolve in the
staged layout, so materials were reassigned manually. This is a prototype-only
asset.

---

## 6. Manifest status

`Assets/GAMORA_Official/_MANIFEST.csv` remains a 5-row, 19-column manifest.
Current statuses:

| `asset_key` | Acquisition | Unity integration |
|---|---|---|
| `wooden_crate` | `ACQUIRED_AND_VERIFIED` | `IMPORTED_AND_TEST_SCENE_VERIFIED` |
| `power_cable` | `ACQUIRED_AND_VERIFIED` | `IMPORTED_AND_TEST_SCENE_VERIFIED` |
| `bridge` | `ACQUIRED_AND_VERIFIED` | `IMPORTED_AND_TEST_SCENE_VERIFIED` |
| `military_radio` | `PAID_NOT_ACQUIRED` | `NOT_IMPORTED` |
| `military_radio_prototype_alternative` | `ALTERNATIVE_FOR_PROTOTYPE_ONLY` | `IMPORTED_AS_PROTOTYPE_ONLY` |

The manifest retains the exact archive hashes, per-asset evidence notes and the
distinction between the official assets and the prototype stand-in.

---

## 7. Unity Phase 2

### 7.1 Environment

| Item | Value |
|---|---|
| Editor | Unity 6000.6.7f1 (revision `b22767f04f04`) |
| Install | `/Applications/Unity/Hub/Editor/6000.6.7f1` |
| Render pipeline | URP 17.6.0 (built-in package, resolved from the editor) |
| Colour space | Linear |
| Project | `LAST_SIGNAL/UnityProject/` |
| URP assets | `Assets/Settings/URP_AssetTest_Pipeline.asset`, `Assets/Settings/URP_AssetTest_Renderer.asset` |
| Pipeline GUID | `49ce454fdb7274fc89cad97e3f2d5b90` |

No Unity project existed before this pass. The project was created with:

```bash
"/Applications/Unity/Hub/Editor/6000.6.7f1/Unity.app/Contents/MacOS/Unity" \
  -createProject "$PWD/UnityProject" -quit -batchmode \
  -logFile "$PWD/UnityProject/create.log"
```

`Packages/manifest.json` was extended with `com.unity.render-pipelines.universal`
17.6.0, `com.unity.ugui` 2.6.0 and `com.unity.test-framework` 1.8.0. The URP
pipeline asset is assigned in `GraphicsSettings.defaultRenderPipeline` and in the
current quality level. The remaining quality levels inherit the GraphicsSettings
default.

### 7.2 Import structure

The Unity import follows the Production Bible's `ThirdParty/GAMORA_Official`
location while keeping originals outside Unity:

```
UnityProject/Assets/ThirdParty/GAMORA_Official/
  Wooden_Crate/          Crate.fbx + Textures/
  Power_Cable/           FBX + Textures/
  Bridge/                bridge.fbx + Textures/ + ATTRIBUTION.txt
  Prototype_Alternative/PolyHaven_Vintage_Radio_Transceiver/
  Materials/             M_Crate, M_PowerCable, M_Bridge, M_Bucket,
                         M_Radio_Prototype, M_Radio_Accessories, M_Ground
  Prefabs/               Wooden_Crate, Power_Cable, Bridge,
                         Prototype_Vintage_Radio
```

The official imports were copied from
`Assets_External/GAMORA_Official/*/Extracted/`, never from `Original/`. The
separate `bridge.fbx` was first copied into `Bridge/Extracted/` (byte-identical
and hashed there) and imported from that working copy. The staging `Original/`
folders remain the untouched reference copies. The Poly Haven prototype has no
`Extracted/` copy; it was imported from its verified `Original/` folder because
that folder is the only copy of the CC0 download. `Assets_External/.../Unity_Ready/` was not used; the Unity-ready output
lives in the Unity project's `Materials/` and `Prefabs/` folders.

### 7.3 Import results

| Asset | Renderers | Triangles | Raw bounds (m) | URP material |
|---|---:|---:|---|---|
| Wooden Crate | 1 | 268 | 0.240 × 0.240 × 0.240 | `M_Crate` |
| Power Cable | 1 | 4,962 | 0.584 × 0.093 × 0.321 | `M_PowerCable` |
| Bridge | 2 | 5,036 | 1.988 × 2.190 × 8.597 | `M_Bridge` + `M_Bucket` |
| Poly Haven radio | 15 | 42,350 | 0.618 × 0.434 × 0.418 | `M_Radio_Prototype` + `M_Radio_Accessories` |

Notes:

- The Bridge count excludes the Earth and Water diorama meshes. The full FBX
  would report 21,158 triangles including them.
- The Power Cable's raw length of 0.584 m matches the Story Bible's documented
  0.58 m within 1%. Its scale is correct and it must not be stretched to span a
  room (Story Bible §M.3.3).
- The crate's raw size is 0.240 m. The listing does not state a size, so this is
  a measured value, not a mismatch. Gameplay scale is a Phase 3 decision.
- Orientation is Y-up after import for all four. The crate sits upright, the
  cable lies flat, the bridge is horizontal with railings above the deck, and
  the radio is upright. This was confirmed visually in the rendered preview.

### 7.4 Materials and textures

- All materials use `Universal Render Pipeline/Lit`. No pink or missing shaders
  were found.
- Texture import: colour maps are sRGB; normal maps are `NormalMap` and linear;
  AO/metalness/roughness/gloss maps are linear. Mipmaps are enabled. Maximum
  texture size is 2048; the crate's 512–1024 maps are below that cap.
- Crate: albedo + normal + AO assigned; metallic 0, smoothness 0.18.
- Power Cable: BaseColor + normal + AO assigned; metallic 0.15, smoothness 0.38.
- Bridge: BaseColor + normal assigned; Bucket gets its own BaseColor + normal;
  metallic 0, smoothness 0.25–0.30.
- Radio: main diffuse + normal and accessories diffuse + normal assigned;
  metallic 0.2–0.4, smoothness 0.30–0.35.

Limitation: URP Lit expects metallic in the red channel and smoothness in the
alpha of a packed metallic-gloss map. The source packages provide separate
metalness/roughness/gloss maps in incompatible channel layouts. This pass used
scalar metallic/smoothness values plus the albedo/normal/AO maps rather than
inventing a packed map. A Phase 3 technical-art pass should generate packed maps
from the originals if higher material fidelity is required.

### 7.5 Test scene

`Assets/Scenes/AssetVerification.unity` contains:

- `Main Camera` at (0, 2.2, −8), looking at (0, 0.8, 0), 42° FOV, solid dark
  background.
- `Directional Light` (soft shadows, 1.45 intensity) and a cool `Fill Light`
  (0.5 intensity, no shadows).
- `Ground` plane (22 m × 22 m) with a neutral URP Lit material.
- `OFFICIAL_Crate`, `OFFICIAL_Cable`, `OFFICIAL_Bridge` and
  `PROTOTYPE_Vintage_Radio_Not_Official`, each instantiated from its prefab.
- The instances are normalised for display only (crate ×5.0, cable ×2.57,
  bridge ×0.28, radio ×1.94). This is a framing decision, not a gameplay scale
  decision. Raw bounds are recorded above.

The prototype is labelled in the object name and in its prefab path so it cannot
be mistaken for the official Military Radio.

Rendered preview (1600×900, 204,559 bytes):
`Documentation/04_Audit/asset_verification_scene.png`.

### 7.6 Validation results

`Documentation/04_Audit/UNITY_VALIDATION_REPORT.txt` records **44 PASS, 0 FAIL**.
The checks cover:

- URP assigned in GraphicsSettings and QualitySettings.
- Linear colour space.
- All four prefabs exist and have renderers.
- No missing materials; all materials use URP/Lit; every material has a
  `_BaseMap`.
- Non-zero bounds for every prefab.
- All four normal maps imported as `NormalMap` and linear.
- The scene file exists and opens.
- The scene contains the three official instances, the clearly labelled
  prototype, the camera and the directional light.
- The scene renders through URP at runtime.

### 7.7 Commands actually run

| Command | Result |
|---|---|
| `Unity -createProject ... -quit -batchmode` | exit 0; project created |
| `Unity -batchmode -executeMethod LastSignal.EditorTools.ProjectSetup.RunAll -quit` | exit 0; `LAST_SIGNAL_SETUP_OK`; 0 warnings |
| `Unity -batchmode -executeMethod LastSignal.EditorTools.ProjectSetup.ValidateAll -quit` | exit 0; `LAST_SIGNAL_VALIDATION_OK`; 44/44 |

No player build, no `-runTests`, no play-mode session, no frame-time capture and
no thermal or memory profiling were run.

### 7.8 Performance posture (Intel Mac)

- Power Cable `mid` tier (2K) rather than the 8K raw tier.
- All imported textures capped at 2048; crate maps remain 512–1024.
- URP MSAA 4, shadow distance 40 m, no post-processing volumes or heavy effects.
- No LOD groups yet; the four assets are low enough poly for the test scene
  (268–42,350 triangles each).
- The Unity project currently occupies about 1.0 GB, of which about 936 MB is
  the generated `Library/` cache. `Library/`, `Logs/`, `Temp/` and `obj/` are
  regenerable and should be excluded from any source delivery.

---

## 8. Compliance mapping (this pass only)

| Check | Status |
|---|---|
| Original archives preserved and hashed | Met for all three free assets |
| Working copies extracted separately | Met |
| FBX/OBJ readability | Met |
| Textures readable and correctly typed | Met |
| Materials assigned and shaders valid | Met (URP Lit; scalar metallic/smoothness approximation) |
| Dependencies identified | Met; Bridge path mismatch and Cable/Radio missing refs handled |
| Licence rows and attribution | Met; Bridge CC BY 4.0 recorded |
| Unity 6 URP project | Met |
| Basic asset verification scene | Met |
| Wrapper prefab: colliders | **Not yet** |
| Wrapper prefab: LOD groups | **Not yet** |
| Wrapper prefab: provenance component | **Not yet** |
| Wrapper prefab: interaction component | **Not yet** |
| Military Radio official asset | **Missing — `PAID_NOT_ACQUIRED`** |
| Requirement 7 overall | **Still PARTIAL** (3 of 4 official assets present) |

Production Bible H1-AC-01 (untouched Original folder) and H1-AC-04 (no in-place
edits) are met. H1-AC-02 and H1-AC-03 are not yet met because the wrapper
prefabs do not yet carry colliders, LOD groups, provenance or interaction
components. This is expected at the end of a basic import pass.

---

## 9. Remaining blockers and risks

1. **Military Radio is not acquired.** The storefront presents a paid flow and
   no `Free` badge, while the embedded payload and Production Bible §A.6.2
   describe a free Personal tier. The owner must either authorise the Personal
   acquisition or formally accept that the official slot stays empty. No
   purchase has been made.
2. **Wrapper prefabs are incomplete.** Colliders, LOD groups, provenance and
   interaction components are Phase 3 work. The current prefabs are import and
   visual-verification prefabs, not gameplay-ready wrappers.
3. **Material fidelity is approximate.** Separate metalness/roughness/gloss maps
   were not packed into URP's metallic-gloss layout; scalar values were used.
   This is visually acceptable in the test scene but should be revisited for
   hero assets.
4. **Bridge source is a diorama.** The FBX includes Earth and Water meshes. The
   prefab excludes them, but any future re-import must repeat that exclusion or
   use the `.blend` source to export a bridge-only mesh.
5. **Scale convention is unresolved.** The crate's raw 0.240 m size is measured,
   not documented. Gameplay scale and stacking dimensions must be approved
   before level blockout.
6. **No build or play-mode test.** Import and validation are batchmode-only.
   Nothing here proves runtime gameplay, input, collision or performance.
7. **Canon and audit status lines are stale but intentionally unedited.**
   Story Bible §M.3.2 and Production Bible §A.6.2/§H still describe the
   pre-acquisition state. The GAMORA Compliance Checklist still says none of the
   four assets has been downloaded. Those documents were not edited inside this
   asset pass; the manifest and this report are the current status record, and a
   dedicated audit reconciliation should update the checklist narrative.
8. **Bridge publisher name discrepancy.** Canon says TAK0YT0; live seller is
   kakoyto. The manifest records both. A canon revision should reconcile them.

---

## 10. Exact next action

**Owner decision first:** review §4.4 and decide whether to authorise the Fab
Military Radio Personal acquisition or formally record that the official slot
will remain empty. Do not purchase anything without that decision.

**Then, in order:**

1. Open `LAST_SIGNAL/UnityProject/` in Unity 6000.6.7f1 and open
   `Assets/Scenes/AssetVerification.unity`; confirm the preview matches
   `Documentation/04_Audit/asset_verification_scene.png`.
2. Build the Phase 3 wrapper prefabs under
   `Assets/ThirdParty/GAMORA_Official/Prefabs/`: add MeshColliders (convex where
   appropriate), LOD groups, a provenance component (asset name, publisher,
   licence, SHA-256) and interaction stubs. Re-run the validator with collision
   and LOD checks added.
3. Approve gameplay scale conventions, starting with the crate's 0.240 m raw
   size and the Power Cable's 0.584 m fixed length.
4. Only after the wrapper prefabs and scale conventions are accepted, begin the
   first mission blockout. Do not start full gameplay before that gate.

If the Military Radio is authorised later, import it through the same visible
Safari My Library flow, preserve the archive in
`Assets_External/GAMORA_Official/Military_Radio/Original/`, hash it, verify it,
and only then replace the prototype in the test scene. The Poly Haven model
remains labelled prototype-only until that happens.

---

## 11. Evidence and file index

| Evidence | Path |
|---|---|
| Phase 1 listing captures | `Documentation/Assets/_evidence/phase1_20261130/` |
| Bridge CC BY 4.0 deed | `Documentation/Assets/_evidence/phase2_20261130/cc_by_4_0_deed.html` |
| CC licence list | `Documentation/Assets/_evidence/phase2_20261130/cc_licenses_list.html` |
| Import log | `Documentation/04_Audit/UNITY_IMPORT_TEST_REPORT.txt` |
| Validation log | `Documentation/04_Audit/UNITY_VALIDATION_REPORT.txt` |
| Rendered preview | `Documentation/04_Audit/asset_verification_scene.png` |
| Crate working-copy hashes | `Assets_External/GAMORA_Official/Wooden_Crate/Extracted/HASHES.sha256` |
| Cable working-copy hashes | `Assets_External/GAMORA_Official/Power_Cable/Extracted/HASHES.sha256` |
| Bridge working-copy hashes | `Assets_External/GAMORA_Official/Bridge/Extracted/HASHES.sha256` |
| Bridge attribution | `Assets_External/GAMORA_Official/Bridge/ATTRIBUTION.txt` |
| Unity project | `LAST_SIGNAL/UnityProject/` |
| Test scene | `UnityProject/Assets/Scenes/AssetVerification.unity` |
| Manifest | `Assets/GAMORA_Official/_MANIFEST.csv` |

---

*End of report. No purchase was made. No official Military Radio file exists.
No player build, play-mode test or performance measurement was run.*
