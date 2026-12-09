# D24 — Canonical Character Register (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Scope:** 14 canonical characters = 13 Blender-authored cast prefabs + Rowan, the live player rig.
**Determination:** **ALL 14 RESOLVE IN THE SHIPPED macOS INTEL PLAYER AND ALL 13 PREFABS CARRY A RIG, THREE SKINNED LODs, URP MATERIALS AND FOUR FACIAL SHAPE KEYS. THE LIKENESSES REMAIN PROCEDURAL INTERPRETATIONS ON SHARED P01 TOPOLOGY — NOT SCANNED PERFORMANCES — AND ROWAN'S LIVE RIG DOES NOT YET CARRY THE D24 SHAPE-KEY SET.**

---

## A. Shared production specification

| Property | Value |
|---|---|
| Topology source | Project-owned P01 rigged humanoid (shared across the cast) |
| Rig | 180 bones, humanoid, Unity Avatar |
| Hands | Five fingers per hand, modelled |
| LODs | 3 combined LODs per prefab |
| Triangles | ≈32,478 / 13,786 / 6,000 |
| Materials | Body, Head, Hair, Gear (URP Lit) |
| Textures | Project-owned P01 albedo + normal set, per-character tint |
| Actions | Idle, Walk, Run, CrouchIdle, CrouchWalk, Jump, Interact, Reach, LookAround |
| Facial shape keys (D24) | `Basis`, `Blink`, `JawOpen`, `Smile`, `BrowRaise` |
| Face profiles (D24) | Per-character jaw, cheek, nose, mouth, brow, eye, chin, forehead and hair length |
| Prefab path | `UnityProject/Assets/_Project/Resources/D23/Characters/CHR_<Name>.prefab` |
| Source | `Assets_Custom/Blender/D23/Characters/CHR_<Name>.blend` |
| Provenance | `PROV23_CHR_<Name>` on the prefab |

D24 did not replace the cast topology. It added a per-character `FACE` profile
(jaw 0.94–1.10, cheek 0.94–1.10, nose 0.94–1.14, mouth 0.94–1.06, brow 0.94–1.14,
eyes 0.95–1.07, chin 0.92–1.10, forehead 0.97–1.05, hair length 0.88–1.24) that
reshapes the shared head, and authored four shape keys with geometric fallbacks so
every character produced valid keys. Heights in the register span 1.617–1.866 m.

## B. Cast register

| Asset | Character | Role | Age | Height | Built player |
|---|---|---:|---:|---:|---|
| `CHR_Noor` | Noor Hale | Missing sibling, geophysicist | 34 | 1.683 m | Pass |
| `CHR_Ostrander` | Marguerite Ostrander | Array Core director, antagonist | 58 | 1.725 m | Pass |
| `CHR_Strand` | Captain Lucan Strand | Warden commander | 47 | 1.879 m | Pass |
| `CHR_Kestrel` | Vanya "Kestrel" Rook | Harrow Salvage leader | 39 | 1.737 m | Pass |
| `CHR_Maren` | Captain Idris Maren | Deceased pilot, family friend | 51 | 1.796 m | Pass |
| `CHR_Nuwan` | Nuwan Karunaratne | Tideline elder | 63 | 1.674 m | Pass |
| `CHR_Isha` | Isha Wren | Scout and skiff pilot | 29 | 1.653 m | Pass |
| `CHR_Cantor` | Elan Ward / the Cantor | Hollow Choir leader | 55 | 1.756 m | Pass |
| `CHR_Pell` | Old Pell | Optional mapmaker | 68 | 1.622 m | Pass + in world (M8) |
| `CHR_Vask` | Lieutenant Soren Vask | Warden XO, dissenter | 41 | 1.817 m | Pass |
| `CHR_Miri` | Miri Tal | Driftward medic | 32 | 1.633 m | Pass |
| `CHR_Hal` | Halden "Hal" Pike | Salvage engineer | 44 | 1.776 m | Pass |
| `CHR_Rusk` | Dr. Emilia Rusk | Deceased resonance researcher | 57 | 1.685 m | Pass |
| *Rowan* | Rowan (player) | Protagonist, live rig | canon | live rig | Pass |

**Deceased-cast rule:** Idris Maren and Emilia Rusk are never spawned as living,
controllable characters. Their prefabs exist for the C01 opening recording/flashback
framing and for outcome presentation only. This matches the canon status of both
characters and is stated here because the asset presence must not be read as a
living-performance claim.

**Rowan** is not a Resources prefab: the player rig is created by the island builder
and verified live in `Island_Phase6` (Animator with a runtime controller and a
SkinnedMeshRenderer). Rowan counts as the 14th canonical character for coverage, but
the facial shape-key work applies to the 13 cast prefabs only.

## C. What the built player actually verifies

`-verifyD24` (41/41 pass) reads the shipped build, not the editor:

- 13/13 cast prefabs load from Resources.
- 13/13 have an Animator with a runtime controller and a `LODGroup`.
- 13/13 carry at least three `SkinnedMeshRenderer` LOD meshes.
- 13/13 use `Universal Render Pipeline` materials.
- 13/13 expose at least four blend shapes (Blink/JawOpen/Smile/BrowRaise over Basis).
- Rowan's rig is present, animated and has a skinned mesh.
- 13 prefabs + Rowan = 14 characters resolving.
- All 14 instantiate together on a temporary in-engine stage and are photographed
  (`Evidence/D24/D24_UNITY_CAST_LINEUP.png`). Rowan appears in his live in-game
  pose because he is the runtime player rig, not a staged prefab.
- Three characters (Noor, Ostrander, Strand) are posed by rotating their runtime
  spine and upper-arm bones to two deliberately extreme states and photographed
  close-up (`D24_UNITY_CLOTH_A_*` / `D24_UNITY_CLOTH_B_*`), so skinned garment
  deformation is shown in the built player, not only in Blender. These are
  deformation test poses, not shipped animation.

Static register data (face profile values, shape-key names, tint, provenance,
limitations) is in `Assets_Custom/Exports/D23_CHARACTER_REGISTER.json`.

## D. Artistic quality boundary

D24 improves face variation and adds a usable facial-state vocabulary, but it does
not deliver hero-character quality:

- One shared head/body topology across the cast. Faces differ by proportion
  profiles, hair/beard construction, eye and brow treatment and material palettes;
  they are not unique sculpts.
- Clothing is genuinely per-character in silhouette (13 authored garment builds,
  8 hair styles, coat tails, scarves, gloves, satchels, headlamp, glasses), but each
  piece is a parametric build on the shared body, not a bespoke garment sculpt with
  unique topology per character.
- No scanned likeness, no photogrammetry, no licensed likeness rights.
- Shape keys are authored at rest and are not driven by a lip-sync take; the
  in-engine line delivery remains subtitle-led.
- No approved voice performance is attached to any character.
- Rowan's mesh predates the D24 face pass and has no D24 shape keys.

These are tracked as defects D24-R02 and D24-R08 in the consolidated report. Asset
counts (14 characters, 13 prefabs, 4 keys) are coverage evidence, not quality proof.
