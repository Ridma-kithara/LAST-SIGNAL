# Character production status

This page exists so the count of fourteen is never mistaken for a quality claim.

## What was built

- **Blender 4.5.17 LTS** sources for the thirteen cast characters under
  `Assets_Custom/Blender/D24/Characters`, exported as FBX to
  `Assets_Custom/Exports/D24/Characters`.
- LOD0 21.8k–24.5k triangles, 180-bone skeleton, 9 actions, 4 shape keys per character.
- **11-slot PBR material palettes** per character, UV-unwrapped, retopologised on the
  shared base, rigged and LOD-authored.
- **13 distinct garment top builds**, 8 hair styles, coats, scarves, gloves, satchels, a
  headlamp and glasses; five-finger hands; per-character face proportion profiles.
- Unity import through the D24 pipeline with **0 failures**: prefabs, Animators, runtime
  controllers, `LODGroup`s with three skinned LOD meshes, URP materials and shape keys.
- **In-engine evidence:** a fourteen-character lineup on a temporary off-world stage,
  plus close-up cloth-deformation tests on Ostrander, Strand and Noor photographed in the
  built player.

## What was not built

| Gap | Detail |
|---|---|
| Unique sculpts | One shared P01 head/body topology across the cast |
| Scanned likeness | None; all faces are procedural |
| Bespoke garments | Each garment is a parametric build on the shared body |
| Lip-sync | Shape keys exist but no performance drives them |
| Voice | No approved cast, no recorded line |
| Rowan's D24 face pass | The player rig predates it and has no D24 shape keys |

## The correct way to read the evidence

- `-verifyD24` 61/61 D25 means **coverage**, not artistry.
- The lineup capture means **fourteen distinct silhouettes exist in the engine**, not that
  they reach hero-character quality.
- The cloth captures are **deformation tests at two extreme bone poses**, not shipped
  animation.

Full record: [`D24_CANONICAL_CHARACTER_REGISTER_v1.0.md`](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_CANONICAL_CHARACTER_REGISTER_v1.0.md)
