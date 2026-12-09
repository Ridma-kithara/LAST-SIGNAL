# LAST SIGNAL — Phase 5 Asset Production Contract

Status: active for Phase 5. This contract is the single source of truth for
parallel asset work. Do not edit files outside your assigned ownership.

Project root:
`/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL`

Blender:
`/Applications/Blender.app/Contents/MacOS/Blender` (4.5.17 LTS)

Unity:
6000.6.7f1, URP. Do not run Unity. The coordinator integrates assets.

## Honesty rules

1. Never claim photoreal, AAA, scanned, or captured-from-reality quality for a
   procedurally authored asset. Use the phrase **original procedural
   interpretation** in provenance.
2. Never download a model or texture unless it is CC0 and recorded. Research
   photographs are reference only and are not shipped.
3. Every asset must be original Blender geometry or a documented CC0 derivative.
4. A failed or missing export must be reported, not hidden.
5. Do not touch `UnityProject/Assets/Scenes/*`, `ProjectSettings/*`, existing
   Phase 4 scripts, existing registers, `Logos/*`, or `Documentation/04_Audit/
   PHASE_4_*`.

## Common paths

- Blender sources: `Assets_Custom/Blender/Phase5/<Group>/<NAME>.blend`
- FBX exports: `Assets_Custom/Exports/Phase5/<Group>/<NAME>.fbx`
- LOD exports: `<NAME>_LOD1.fbx`, `<NAME>_LOD2.fbx`
- Render previews: `Documentation/04_Audit/Evidence/Phase5/<group>/<NAME>.png`
- Registers: `Assets_Custom/Exports/PHASE5_<GROUP>_REGISTER.json`
- Research: `Documentation/05_Production/PHASE_5_<GROUP>_RESEARCH.md`

All units are metres, Z-up in Blender, exported with the standard FBX
axis conversion. Root object origin at the ground/feet contact point, centred
on X/Y unless the asset is a shoreline prop.

## Required register schema

The coordinator parses these with Unity `JsonUtility`, so use exactly these
public field names (extra fields are allowed but ignored).

```json
{
  "generated_by": "UnityProject/Tools/Blender/generate_phase5_vegetation.py",
  "blender": "4.5.17 LTS",
  "units": "meters",
  "assets": [
    {
      "name": "VEG_Hora_A",
      "category": "Vegetation",
      "scientific_name": "Dipterocarpus zeylanicus",
      "common_names": "Hora; Sri Lankan rosewood",
      "origin": "Sri Lanka",
      "habitat": "lowland wet evergreen forest",
      "blend": "Assets_Custom/Blender/Phase5/Vegetation/VEG_Hora_A.blend",
      "fbx": "Assets_Custom/Exports/Phase5/Vegetation/VEG_Hora_A.fbx",
      "lod1_fbx": "Assets_Custom/Exports/Phase5/Vegetation/VEG_Hora_A_LOD1.fbx",
      "lod2_fbx": "Assets_Custom/Exports/Phase5/Vegetation/VEG_Hora_A_LOD2.fbx",
      "width_m": 14.0,
      "depth_m": 14.0,
      "height_m": 26.0,
      "triangles": 18000,
      "lod1_triangles": 6000,
      "lod2_triangles": 1800,
      "materials": ["MAT_Bark_Hora", "MAT_Leaf_Hora"],
      "provenance": "Original LAST SIGNAL procedural interpretation of ..."
    }
  ]
}
```

For wildlife add: `"rig": "Generic"`, `"bones": 24`,
`"animations": ["Idle", "Walk", "Run", "Flee"]`.
For the character add: `"rig": "Humanoid"`, `"bones": 40`,
`"animations": [...], "sex": "female", "height_m": 1.72`.

## Material palette (use these exact material names)

Vegetation:
`MAT_Bark_Hora`, `MAT_Bark_Na`, `MAT_Bark_Jakfruit`, `MAT_Bark_Coconut`,
`MAT_Bark_FishtailPalm`, `MAT_Bark_Kapok`, `MAT_Bark_Mangrove`,
`MAT_Bark_TreeFern`, `MAT_Leaf_Hora`, `MAT_Leaf_Na`, `MAT_Leaf_Jakfruit`,
`MAT_Leaf_Coconut`, `MAT_Leaf_FishtailPalm`, `MAT_Leaf_Kapok`,
`MAT_Leaf_Mangrove`, `MAT_Leaf_TreeFern`, `MAT_Leaf_Shrub`,
`MAT_Leaf_Fern`, `MAT_Flower`, `MAT_Fruit`, `MAT_Grass`.

Wildlife:
`MAT_Fur_Macaque`, `MAT_Fur_Boar`, `MAT_Fur_Deer`, `MAT_Skin_Lizard`,
`MAT_Feather_Junglefowl`, `MAT_Feather_Hornbill`, `MAT_Shell_Crab`,
`MAT_Wing_Butterfly`, `MAT_Eye_Dark`, `MAT_Horn`, `MAT_Claw`, `MAT_Beak`,
`MAT_Tongue`, `MAT_Antler`.

Character:
`MAT_Skin_Rowan`, `MAT_Hair_Rowan`, `MAT_Shirt_Rowan`,
`MAT_Trousers_Rowan`, `MAT_Boots_Rowan`, `MAT_Pack_Rowan`, `MAT_Eye_Rowan`,
`MAT_Metal_Rowan`.

The support-assets agent creates matching 1K/2K PBR textures in
`UnityProject/Assets/_Project/Art/Textures/Phase5/`. If a texture is missing,
use the closest existing project texture and record it in provenance.

## Geometry and LOD rules

- LOD0 must carry the silhouette and close-up detail.
- LOD1 is 30–45% of LOD0 triangles; LOD2 is 8–18%.
- Every tree must have a distinct trunk/branch/crown construction; do not clone
  one mesh with recoloured leaves.
- Alpha-card foliage is allowed, but each species needs its own leaf texture
  layout and silhouette. Cards must not face the same direction.
- Animals need a continuous body mesh, four/three/zero limbs as appropriate,
  eyes, mouth, ears and a tail where the species has one. No floating parts.
- The character needs five fingers per hand, facial features, boots and a
  backpack. Hands must be modelled, not cubes.
- Armatures: one root bone at the origin, deform bones named consistently,
  no more than 60 bones per animal and 90 for the character.
- Animations must be stored as separate Actions and exported as separate FBX
  animation clips. Loop Idle/Walk/Run/Flutter. No T-pose-only exports.

## Export command pattern

```
/Applications/Blender.app/Contents/MacOS/Blender -b -P <script>
```

Use `bpy.ops.export_scene.fbx(..., use_selection=True, apply_scale_options='FBX_SCALE_ALL',
object_types={'ARMATURE','MESH'}, export_animations=True, export_animation_mode='ACTIONS',
add_leaf_bones=False, bake_anim=True, armature_nodetype='NULL')` for rigged assets.
Use `export_animations=False` for vegetation.

## Validation the agent must run before reporting

- all declared .blend and .fbx files exist and are > 1 KB;
- every FBX can be re-imported into a clean Blender scene;
- triangle counts in the register match the LOD0 mesh;
- every rigged asset has >= 1 armature and >= 4 actions;
- prints a compact table of asset, tris, LOD1, LOD2, actions, bones;
- writes a short `*_VALIDATION.txt` next to the register.

If a step cannot be completed, stop and report the exact failure. Do not
fabricate counts or actions.
