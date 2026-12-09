# D23 — Canonical Character Register (v1.0)

**Record date:** 7 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Assets:** 13 canonical cast members, Blender 4.5.17 LTS → Unity 6 URP
**Determination:** all 13 cast prefabs are imported, rigged, skinned, LOD-switched
and URP-materialled, and load in the built macOS Intel player. They are procedural
project-owned interpretations on shared P01 topology, **not** scanned likenesses,
and carry **no facial blendshapes and no voice**.

---

## A. Shared production specification

| Property | Value |
|---|---|
| Topology source | Project-owned P01 rigged humanoid |
| Rig | 180 bones, humanoid, Unity Avatar |
| Hands | 5 fingers per hand |
| LODs | 3 combined LODs per character |
| Triangle counts | ≈32,478 / 13,786 / 6,000 |
| Material slots | Body, Head, Hair, Gear |
| Shader | Universal Render Pipeline/Lit |
| Textures | Project-owned P01 body/head/hair/gear albedo + normal |
| Actions | Idle, Walk, Run, CrouchIdle, CrouchWalk, Jump, Interact, Reach, LookAround |
| Controller | `Assets/_Project/Animations/D23/CHR_<Name>.controller` |
| Prefab | `Assets/_Project/Resources/D23/Characters/CHR_<Name>.prefab` |
| Source | `Assets_Custom/Blender/D23/Characters/CHR_<Name>.blend` |
| FBX | `Assets_Custom/Exports/D23/Characters/CHR_<Name>.fbx` |
| Provenance | `PROV23_CHR_<Name>` referenced on the prefab |

Unity import settings: humanoid rig, avatar created from the model, skin weights
imported from Blender, all nine clips imported, materials remapped to the D23 URP
material set, LOD prefab saved with `LODGroup` (screen heights 0.55 / 0.22 / 0.06).

---

## B. Cast register

| Asset | Character | Role | Age | Height | Built-player |
|---|---|---:|---:|---:|---|
| `CHR_Noor` | Noor Hale | Missing sibling, geophysicist | 34 | 1.694 m | Pass |
| `CHR_Ostrander` | Marguerite Ostrander | Array Core director, antagonist | 58 | 1.716 m | Pass |
| `CHR_Strand` | Captain Lucan Strand | Warden commander | 47 | 1.879 m | Pass |
| `CHR_Kestrel` | Vanya "Kestrel" Rook | Harrow Salvage leader | 39 | 1.737 m | Pass |
| `CHR_Maren` | Captain Idris Maren | Deceased pilot, family friend | 51 | 1.796 m | Pass |
| `CHR_Nuwan` | Nuwan Karunaratne | Tideline elder | 63 | 1.674 m | Pass |
| `CHR_Isha` | Isha Wren | Scout and skiff pilot | 29 | 1.653 m | Pass |
| `CHR_Cantor` | Elan Ward / the Cantor | Hollow Choir leader | 55 | 1.756 m | Pass |
| `CHR_Pell` | Old Pell | Optional mapmaker | 68 | 1.622 m | Pass + in-world |
| `CHR_Vask` | Lieutenant Soren Vask | Warden XO, dissenter | 41 | 1.817 m | Pass |
| `CHR_Miri` | Miri Tal | Driftward medic | 32 | 1.633 m | Pass |
| `CHR_Hal` | Halden "Hal" Pike | Salvage engineer | 44 | 1.776 m | Pass |
| `CHR_Rusk` | Dr. Emilia Rusk | Deceased resonance researcher | 57 | 1.685 m | Pass |

`CHR_Pell` is additionally instantiated as `D23_NPC_Pell` during M8 and checked in
the built player for Animator, controller and SkinnedMeshRenderer.

---

## C. Anatomy, face and surface treatment

- The body is a continuous quad-dominant humanoid mesh with separate head, hair and
  gear shells sharing the P01 topology. It has modelled eyes, ears, nose, mouth
  line, fingers and thumbs; it is not a capsule or mannequin substitute.
- Skin, hair and gear render through URP Lit with P01 albedo and normal maps,
  per-character tint on `_BaseColor`, smoothness values 0.58–0.68 and back-face
  culling for garment shells.
- The cast is clothed in the field-garment pattern with per-character tint and
  proportion changes. There is **no unique costume sculpt** per character.
- UVs are present for every material slot and the P01 texture layout is preserved.

---

## D. Animation and facial state

| Item | Status |
|---|---|
| Locomotion and interaction clips | 9 per character, imported and assigned |
| Facial blendshapes | **None** |
| Lip-sync | **None** |
| Voice/performance | **None approved or recorded** |
| In-world NPC behaviour | Mission marker + ambient id; no conversation animation tree |

The `LookAround`, `Reach` and `Interact` clips provide mission-appropriate gesture
coverage, but they are not facial or dialogue performance.

---

## E. LOD and game-readiness

| LOD | Screen height | Triangles |
|---|---:|---:|
| 0 | 0.55 | ≈32,478 |
| 1 | 0.22 | ≈13,786 |
| 2 | 0.06 | ≈6,000 |

Each prefab has a `LODGroup`, skinned renderers at each level, a capsule collider on
the root, an assigned controller and a provenance component. The raw staging FBX was
removed from `Resources` after prefab authoring so there is exactly one runtime
prefab per character.

---

## F. Evidence

| Evidence | Result |
|---|---|
| Blender character validation | 13 / 13 PASS |
| `D23_CHARACTER_REGISTER.json` | 13 records with source, LODs, bones, actions |
| Unity import | 13 characters, 0 failures |
| Built-player prefab checks | 13 prefabs, 156 skinned LOD meshes, 13 controllers, 13 LODGroups, 13 URP-material prefabs |
| M8 in-world cast | `D23_NPC_Pell` rig/skin check PASS |
| Previews | `Evidence/D23/Characters/*.png` (13) |

---

## G. Known limits

1. Shared P01 head topology and garment pattern; procedural proportions and tints,
   not unique sculpts or scanned likenesses.
2. No facial blendshape set, no lip-sync.
3. No approved voice cast or performance.
4. NPCs are placed and animated but have no dialogue behaviour tree in D23.
5. Maren and Rusk assets exist for canonical context but are not spawned as
   middle-mission NPCs because both characters are deceased in canon.
