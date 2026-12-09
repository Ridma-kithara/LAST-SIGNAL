#!/usr/bin/env python3
"""LAST SIGNAL D23 - canonical cast character build (Blender 4.5 LTS).

Builds the thirteen named characters who had no model at D22 on the project's
own P01 rigged-humanoid pipeline. The P01 topology, rig, animation clips and
texture sets are project-owned; this script applies character-specific
proportions, skin tint, hair colour and field-gear colour so each named role
has a real skinned mesh, humanoid rig and exported action set.

Honest scope: the cast shares the P01 base head topology and field-garment
pattern. These are original procedural models with distinct proportions and
palettes, not photographed likenesses, unique costume sculpts, facial
blendshape sets or voice performances. The register records that limitation.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/D23/generate_d23_characters.py
"""

from __future__ import annotations

import json
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

ROOT = Path("/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
P01 = ROOT / "UnityProject/Tools/P01"
if str(P01) not in sys.path:
    sys.path.insert(0, str(P01))

import p01_common as C  # noqa: E402
import p01_meshes as M  # noqa: E402
import p01_bones as B  # noqa: E402
import p01_anim as A  # noqa: E402
import generate_p01_rowan as R  # noqa: E402

BLEND_DIR = ROOT / "Assets_Custom/Blender/D23/Characters"
FBX_DIR = ROOT / "Assets_Custom/Exports/D23/Characters"
# D24: Unity imports models through the asset pipeline (Art/D23/Models); the
# generator no longer writes duplicate raw FBX copies into Resources, which
# previously shadowed the built prefabs and confused Resources.Load.
UNITY_DIR = None
EVIDENCE = ROOT / "Documentation/04_Audit/Evidence/D23/Characters"
REGISTER = ROOT / "Assets_Custom/Exports/D23_CHARACTER_REGISTER.json"
VALIDATION = ROOT / "Assets_Custom/Exports/D23_CHARACTER_VALIDATION.txt"

# D24 per-character facial proportion profile. These are original design
# values applied to the project-owned head topology so each named character has
# a distinct face rather than a recolour: jaw width, cheekbone width, nose
# projection, mouth width, brow ridge, eye spacing, chin length and forehead
# height. 1.0 is the P01 base.
FACE = {
    "Noor":      dict(jaw=1.02, cheek=1.03, nose=1.05, mouth=1.00, brow=1.00,
                      eyes=1.02, chin=1.03, forehead=1.00, hair_len=0.92),
    "Ostrander": dict(jaw=0.96, cheek=1.06, nose=1.12, mouth=0.96, brow=1.08,
                      eyes=1.06, chin=0.94, forehead=1.02, hair_len=1.06),
    "Strand":    dict(jaw=1.10, cheek=0.98, nose=1.08, mouth=1.04, brow=1.14,
                      eyes=0.97, chin=1.10, forehead=1.04, hair_len=0.88),
    "Kestrel":   dict(jaw=0.98, cheek=1.02, nose=0.96, mouth=0.98, brow=0.98,
                      eyes=1.04, chin=0.97, forehead=0.99, hair_len=1.00),
    "Maren":     dict(jaw=1.08, cheek=0.99, nose=1.10, mouth=1.02, brow=1.10,
                      eyes=0.98, chin=1.06, forehead=1.03, hair_len=0.90),
    "Nuwan":     dict(jaw=0.97, cheek=1.05, nose=1.06, mouth=1.06, brow=1.02,
                      eyes=1.03, chin=0.96, forehead=1.00, hair_len=0.94),
    "Isha":      dict(jaw=0.95, cheek=1.06, nose=0.94, mouth=1.03, brow=0.96,
                      eyes=1.05, chin=0.94, forehead=0.98, hair_len=1.14),
    "Cantor":    dict(jaw=0.94, cheek=1.10, nose=1.14, mouth=0.94, brow=1.12,
                      eyes=1.07, chin=0.92, forehead=1.05, hair_len=1.02),
    "Pell":      dict(jaw=1.04, cheek=0.94, nose=1.12, mouth=0.98, brow=1.06,
                      eyes=0.95, chin=1.08, forehead=1.02, hair_len=0.96),
    "Vask":      dict(jaw=1.07, cheek=1.00, nose=1.04, mouth=1.00, brow=1.08,
                      eyes=0.98, chin=1.06, forehead=1.02, hair_len=0.90),
    "Miri":      dict(jaw=0.94, cheek=1.07, nose=0.95, mouth=1.05, brow=0.94,
                      eyes=1.06, chin=0.93, forehead=0.97, hair_len=1.08),
    "Hal":       dict(jaw=1.05, cheek=1.03, nose=1.03, mouth=1.02, brow=1.03,
                      eyes=1.00, chin=1.04, forehead=1.00, hair_len=1.24),
    "Rusk":      dict(jaw=0.97, cheek=1.04, nose=1.02, mouth=0.97, brow=1.04,
                      eyes=1.03, chin=0.96, forehead=1.01, hair_len=1.00),
}

# Canonical cast from Story Bible §D.1-§D.14. Height is a design value for the
# procedural interpretation, not a canon measurement; canon age/role is kept.
CAST = [
    dict(key="Noor", name="Noor Hale", role="Missing sibling, geophysicist",
         height=1.68, width=0.96, head=(0.98, 0.99, 0.99),
         skin=(0.72, 0.52, 0.40), hair=(0.10, 0.08, 0.07),
         gear=(0.20, 0.28, 0.34), age=34),
    dict(key="Ostrander", name="Marguerite Ostrander",
         role="Array Core director, antagonist", height=1.70, width=1.02,
         head=(1.00, 1.01, 1.01), skin=(0.80, 0.66, 0.55),
         hair=(0.62, 0.60, 0.57), gear=(0.18, 0.18, 0.19), age=58),
    dict(key="Strand", name="Captain Lucan Strand", role="Warden commander",
         height=1.86, width=1.10, head=(1.05, 1.02, 1.02),
         skin=(0.74, 0.58, 0.45), hair=(0.30, 0.29, 0.27),
         gear=(0.22, 0.26, 0.22), age=47),
    dict(key="Kestrel", name="Vanya 'Kestrel' Rook",
         role="Harrow Salvage leader", height=1.72, width=1.00,
         head=(0.99, 1.00, 1.01), skin=(0.66, 0.47, 0.35),
         hair=(0.14, 0.10, 0.08), gear=(0.42, 0.30, 0.18), age=39),
    dict(key="Maren", name="Captain Idris Maren",
         role="Deceased pilot, family friend", height=1.78, width=1.04,
         head=(1.01, 1.00, 1.00), skin=(0.58, 0.40, 0.29),
         hair=(0.12, 0.11, 0.10), gear=(0.26, 0.30, 0.28), age=51),
    dict(key="Nuwan", name="Nuwan Karunaratne", role="Tideline elder",
         height=1.66, width=0.99, head=(1.01, 1.00, 0.99),
         skin=(0.60, 0.42, 0.30), hair=(0.68, 0.66, 0.62),
         gear=(0.52, 0.47, 0.33), age=63),
    dict(key="Isha", name="Isha Wren", role="Scout and skiff pilot",
         height=1.64, width=0.94, head=(0.97, 0.99, 0.99),
         skin=(0.55, 0.38, 0.27), hair=(0.09, 0.08, 0.07),
         gear=(0.28, 0.36, 0.31), age=29),
    dict(key="Cantor", name="Elan Ward / the Cantor",
         role="Hollow Choir leader", height=1.74, width=1.01,
         head=(1.02, 1.01, 1.00), skin=(0.70, 0.55, 0.44),
         hair=(0.74, 0.72, 0.68), gear=(0.30, 0.26, 0.34), age=55),
    dict(key="Pell", name="Old Pell", role="Optional mapmaker",
         height=1.61, width=0.98, head=(1.02, 1.01, 0.98),
         skin=(0.76, 0.61, 0.48), hair=(0.78, 0.77, 0.74),
         gear=(0.42, 0.36, 0.26), age=68),
    dict(key="Vask", name="Lieutenant Soren Vask", role="Warden XO, dissenter",
         height=1.80, width=1.06, head=(1.01, 1.00, 1.01),
         skin=(0.78, 0.63, 0.51), hair=(0.28, 0.24, 0.19),
         gear=(0.24, 0.28, 0.24), age=41),
    dict(key="Miri", name="Miri Tal", role="Driftward medic",
         height=1.62, width=0.93, head=(0.97, 0.98, 0.99),
         skin=(0.62, 0.45, 0.33), hair=(0.16, 0.12, 0.09),
         gear=(0.56, 0.51, 0.40), age=32),
    dict(key="Hal", name="Halden 'Hal' Pike", role="Salvage engineer",
         height=1.76, width=1.05, head=(1.02, 1.00, 1.00),
         skin=(0.72, 0.55, 0.43), hair=(0.36, 0.30, 0.23),
         gear=(0.46, 0.34, 0.20), age=44),
    dict(key="Rusk", name="Dr. Emilia Rusk",
         role="Deceased resonance researcher", height=1.67, width=0.95,
         head=(0.98, 1.00, 1.00), skin=(0.71, 0.55, 0.44),
         hair=(0.52, 0.49, 0.45), gear=(0.30, 0.32, 0.36), age=57),
]


def reset() -> None:
    C.reset_scene()
    C.FPS = 30


def tint_material(mat, colour):
    """Multiply a textured PBR material by a character-specific tint."""
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")
    if bsdf is None:
        return
    base = bsdf.inputs["Base Color"]
    mix = nodes.new("ShaderNodeMixRGB")
    mix.blend_type = "MULTIPLY"
    mix.inputs["Fac"].default_value = 1.0
    mix.inputs["Color2"].default_value = (*colour, 1.0)
    mix.location = (-260, 280)
    if base.is_linked:
        source = base.links[0].from_socket
        links.remove(base.links[0])
        links.new(source, mix.inputs["Color1"])
    else:
        mix.inputs["Color1"].default_value = base.default_value
    links.new(mix.outputs["Color"], base)
    mat.diffuse_color = (*colour, 1.0)


def scale_mesh(obj, sx, sy, sz, pivot=(0.0, 0.0, 0.0)):
    px, py, pz = pivot
    for vertex in obj.data.vertices:
        co = vertex.co
        co.x = px + (co.x - px) * sx
        co.y = py + (co.y - py) * sy
        co.z = pz + (co.z - pz) * sz


def scaled_bones(spec):
    bones = B.humanoid_bones()
    sx = spec["width"]
    sz = spec["height"] / C.HEIGHT
    sy = (sx + sz) * 0.5
    out = []
    for bone in bones:
        head = tuple(v * f for v, f in zip(bone["head"], (sx, sy, sz)))
        tail = tuple(v * f for v, f in zip(bone["tail"], (sx, sy, sz)))
        item = dict(bone)
        item["head"] = head
        item["tail"] = tail
        out.append(item)
    return out, sx, sy, sz


def skin_head_scaled(obj, arm, sx, sy, sz):
    """R.skin_head with the jaw thresholds scaled with the character."""
    head_group = R.ensure_vgroup(obj, "Head")
    jaw_group = R.ensure_vgroup(obj, "Jaw")
    eye_l = R.ensure_vgroup(obj, "EyeL")
    eye_r = R.ensure_vgroup(obj, "EyeR")
    tongue = R.ensure_vgroup(obj, "Tongue1")
    eye_l_id = obj.vertex_groups["EYE_L"].index if obj.vertex_groups.get("EYE_L") else -1
    eye_r_id = obj.vertex_groups["EYE_R"].index if obj.vertex_groups.get("EYE_R") else -1
    tongue_id = obj.vertex_groups["TONGUE"].index if obj.vertex_groups.get("TONGUE") else -1
    z_hi, z_lo = 1.575 * sz, 1.470 * sz
    for vertex in obj.data.vertices:
        p = vertex.co
        is_eye_l = any(g.group == eye_l_id and g.weight > 0.5 for g in vertex.groups)
        is_eye_r = any(g.group == eye_r_id and g.weight > 0.5 for g in vertex.groups)
        is_tongue = any(g.group == tongue_id and g.weight > 0.5 for g in vertex.groups)
        if is_eye_l or is_eye_r:
            for group in (eye_l, eye_r):
                group.remove([vertex.index])
            head_group.add([vertex.index], 1.0, "REPLACE")
            continue
        if is_tongue:
            tongue.add([vertex.index], 1.0, "REPLACE")
            continue
        jaw = 0.0
        if p.z < z_hi:
            jaw = C.smoothstep(z_hi, z_lo, p.z) * 0.75
            jaw *= C.smoothstep(0.035 * sy, -0.060 * sy, p.y) * 0.35 + 0.65
        head_group.add([vertex.index], 1.0 - jaw, "REPLACE")
        if jaw > 0:
            jaw_group.add([vertex.index], jaw, "REPLACE")
    modifier = obj.modifiers.new("Armature", "ARMATURE")
    modifier.object = arm
    obj.parent = arm
    obj.matrix_parent_inverse = arm.matrix_world.inverted()
    return obj


def _smooth(z, a, b):
    if z <= a:
        return 0.0
    if z >= b:
        return 1.0
    t = (z - a) / (b - a)
    return t * t * (3.0 - 2.0 * t)


def sculpt_face(obj, profile, hair=False):
    """D24 original facial proportion pass on the project-owned head mesh.
    Distinct jaw, cheek, nose, mouth, brow, eye spacing, chin and forehead
    values per named character; applied before the character body scaling so
    every LOD deforms identically."""
    if not profile:
        return
    for v in obj.data.vertices:
        x, y, z = v.co
        if hair:
            length = profile.get("hair_len", 1.0)
            v.co.z = 1.60 + (z - 1.60) * length
            v.co.x *= 1.0 + (profile.get("cheek", 1.0) - 1.0) * 0.35
            continue
        # Jaw and chin: strongest at 1.50, fading out by 1.57.
        jaw_band = 1.0 - _smooth(z, 1.500, 1.575)
        v.co.x *= 1.0 + (profile["jaw"] - 1.0) * jaw_band
        # Chin length: drop the very bottom of the face slightly.
        chin_band = 1.0 - _smooth(z, 1.495, 1.535)
        v.co.z -= (profile["chin"] - 1.0) * 0.020 * chin_band
        # Cheekbones: mid-face width.
        cheek_band = _smooth(z, 1.520, 1.560) * (1.0 - _smooth(z, 1.590, 1.620))
        v.co.x *= 1.0 + (profile["cheek"] - 1.0) * cheek_band
        # Eye spacing: widen/narrow the eye region about the face centre.
        eye_band = _smooth(z, 1.585, 1.600) * (1.0 - _smooth(z, 1.618, 1.630))
        v.co.x *= 1.0 + (profile["eyes"] - 1.0) * eye_band
        # Nose projection: push the nose forward (negative y).
        nose_band = (_smooth(z, 1.572, 1.588) *
                     (1.0 - _smooth(z, 1.618, 1.628)))
        if y < -0.070 and abs(x) < 0.026:
            v.co.y -= (profile["nose"] - 1.0) * 0.030 * nose_band
        # Mouth width.
        mouth_band = _smooth(z, 1.525, 1.538) * (1.0 - _smooth(z, 1.556, 1.566))
        if y < -0.080:
            v.co.x *= 1.0 + (profile["mouth"] - 1.0) * mouth_band
        # Brow ridge height.
        brow_band = _smooth(z, 1.625, 1.633) * (1.0 - _smooth(z, 1.646, 1.654))
        if y < -0.045:
            v.co.z += (profile["brow"] - 1.0) * 0.012 * brow_band
        # Forehead height.
        if z > 1.640:
            v.co.z += (profile["forehead"] - 1.0) * 0.020 * _smooth(z, 1.640, 1.670)


def _group_indices(obj, *names):
    wanted = {obj.vertex_groups[n].index for n in names if obj.vertex_groups.get(n)}
    if not wanted:
        return []
    return [v.index for v in obj.data.vertices
            if any(g.group in wanted and g.weight > 0.25 for g in v.groups)]


def add_face_shape_keys(obj):
    """Adds original facial shape keys used by Unity for blinks, jaw motion,
    smiles and brow raises. No third-party morph data is involved."""
    if obj.data.shape_keys is not None:
        return []
    obj.shape_key_add(name="Basis", from_mix=False)
    mesh = obj.data
    added = []

    def make(name, indices, mover):
        if not indices:
            return
        key = obj.shape_key_add(name=name, from_mix=False)
        for index in indices:
            co = mesh.vertices[index].co.copy()
            mover(co)
            key.data[index].co = co
        key.value = 0.0
        added.append(name)

    # Robust geometric fallbacks based on this head's own vertical range, so
    # every character exports all four shape keys regardless of its sculpt.
    zs = sorted(v.co.z for v in mesh.vertices)
    lo, hi = zs[0], zs[-1]
    span = max(1e-4, hi - lo)

    def band(a, b, front=None):
        indices = []
        for v in mesh.vertices:
            t = (v.co.z - lo) / span
            if not (a <= t <= b):
                continue
            if front is not None and v.co.y > front:
                continue
            indices.append(v.index)
        if not indices:
            mid = (a + b) * 0.5
            indices = [v.index for v in mesh.vertices
                       if abs((v.co.z - lo) / span - mid) < 0.12]
        return indices

    def lowest(fraction):
        cut = lo + span * fraction
        indices = [v.index for v in mesh.vertices if v.co.z <= cut]
        return indices or [v.index for v in mesh.vertices if v.co.z <= lo + span * 0.3]

    blink = _group_indices(obj, "LID_Upper_L", "LID_Upper_R", "EyelidUpperL",
                           "EyelidUpperR")
    if not blink:
        blink = band(0.70, 0.82, front=-0.02)
    make("Blink", blink, lambda c: setattr(c, "z", c.z - 0.0075))

    jaw = _group_indices(obj, "Jaw", "Chin", "JawEnd")
    if not jaw:
        jaw = lowest(0.18)
    make("JawOpen", jaw, lambda c: setattr(c, "z", c.z - 0.0120))

    smile = _group_indices(obj, "LipCornerL", "LipCornerR")
    if not smile:
        smile = band(0.28, 0.40, front=-0.02)
    def smile_move(c):
        c.z += 0.0042
        c.y += 0.0016
    make("Smile", smile, smile_move)

    brow = _group_indices(obj, "BrowInnerL", "BrowInnerR", "BrowOuterL", "BrowOuterR")
    if not brow:
        brow = band(0.80, 0.92, front=-0.01)
    make("BrowRaise", brow, lambda c: setattr(c, "z", c.z + 0.0045))
    return added


def build_one(spec):
    reset()
    R.NAME = "CHR_" + spec["key"]
    bones, sx, sy, sz = scaled_bones(spec)
    arm = R.make_armature(bones)
    arm.name = R.NAME + "_Rig"

    mats = {
        "body": C.make_pbr_material("MAT_" + spec["key"] + "_Body",
                                    "TEX_Rowan_Body_2K", roughness=0.62,
                                    normal_strength=0.55, subsurface=0.06),
        "head": C.make_pbr_material("MAT_" + spec["key"] + "_Head",
                                    "TEX_Rowan_Head_4K", roughness=0.58,
                                    normal_strength=0.65, subsurface=0.07),
        "hair": C.make_pbr_material("MAT_" + spec["key"] + "_Hair",
                                    "TEX_Rowan_Hair_2K", roughness=0.66,
                                    normal_strength=0.8, hair=True),
        "gear": C.make_pbr_material("MAT_" + spec["key"] + "_Gear",
                                    "TEX_Rowan_Gear_1K", roughness=0.68,
                                    normal_strength=0.9),
    }
    tint_material(mats["body"], spec["skin"])
    tint_material(mats["head"], spec["skin"])
    tint_material(mats["hair"], spec["hair"])
    tint_material(mats["gear"], spec["gear"])
    for mat in mats.values():
        mat.use_backface_culling = False

    sets = R.bone_name_sets(B.humanoid_bones())
    stats = {}
    all_objs = []
    # NPCs ship three game LODs; LOD1 is the playable/world mesh.
    for index, lod in enumerate((1, 2, 3)):
        builders = (
            ("Body", M.build_body, "body"),
            ("Head", M.build_head, "head"),
            ("Hair", M.build_hair, "hair"),
            ("Gear", M.build_gear, "gear"),
        )
        group_objs = []
        for group, builder, mat_key in builders:
            obj = builder(lod, mats[mat_key])
            obj.name = f"{R.NAME}_{group}_LOD{index}"
            obj.data.name = obj.name + "_Mesh"
            face = FACE.get(spec["key"])
            if group in ("Head", "Hair"):
                sculpt_face(obj, face, hair=(group == "Hair"))
            if group == "Head":
                hx, hy, hz = spec["head"]
                scale_mesh(obj, hx, hy, hz, pivot=(0.0, -0.005, 1.604))
                scale_mesh(obj, sx, sy, sz)
            elif group == "Hair":
                hx, hy, hz = spec["head"]
                scale_mesh(obj, hx, hy, hz, pivot=(0.0, -0.005, 1.604))
                scale_mesh(obj, sx, sy, sz)
            else:
                scale_mesh(obj, sx, sy, sz)
            group_objs.append(obj)

        body, head, hair, gear = group_objs
        R.skin_distance(body, arm, sets["body"])
        skin_head_scaled(head, arm, sx, sy, sz)
        R.skin_distance(hair, arm, sets["hair"])
        R.skin_distance(gear, arm, sets["gear"])
        if lod in (1, 2, 3):
            add_face_shape_keys(head)
        stats[index] = sum(R.tri_count(o) for o in group_objs)
        all_objs.extend(group_objs)
        print(f"[D23-CHR] {spec['key']} LOD{index}: {stats[index]} tris")

    actions = A.build_actions(arm)
    lo, hi = R.lod_bounds([o for o in all_objs if "_LOD0" in o.name])
    height = hi[2] - lo[2]

    FBX_DIR.mkdir(parents=True, exist_ok=True)
    BLEND_DIR.mkdir(parents=True, exist_ok=True)
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    fbx_path = FBX_DIR / f"{R.NAME}.fbx"
    R.export_fbx(fbx_path)
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_DIR / f"{R.NAME}.blend"))

    R.add_preview_lighting()
    R.render_view(EVIDENCE / f"{R.NAME}_three_quarter.png",
                  (2.3, -3.0, 1.28), (0, 0, 0.95), 60, 0)

    shape_keys = ["Basis"]
    for o in all_objs:
        if o.data.shape_keys is not None:
            for k in o.data.shape_keys.key_blocks:
                if k.name not in shape_keys:
                    shape_keys.append(k.name)

    return {
        "name": R.NAME,
        "character": spec["name"],
        "role": spec["role"],
        "canon_age": spec["age"],
        "height_m": round(height, 3),
        "blend": str((BLEND_DIR / f"{R.NAME}.blend").relative_to(ROOT)),
        "fbx": str(fbx_path.relative_to(ROOT)),
        "unity_resources": ("UnityProject/Assets/_Project/Resources/D23/"
                              f"Characters/{R.NAME}.prefab"),
        "combined_lods": True,
        "lod_count": 3,
        "lod_triangles": [stats[0], stats[1], stats[2]],
        "bones": len(arm.data.bones),
        "fingers_per_hand": 5,
        "actions": actions,
        "materials": [m.name for m in mats.values()],
        "face_profile": FACE.get(spec["key"], {}),
        "shape_keys": shape_keys,
        "skin_tint": spec["skin"],
        "hair_tint": spec["hair"],
        "gear_tint": spec["gear"],
        "provenance": ("Original LAST SIGNAL procedural character on the project-owned "
                       "P01 humanoid topology and texture set. Character-specific "
                       "proportions, skin tint, hair and field-gear colour. No scanned "
                       "likeness, downloaded portrait or third-party character asset."),
        "limitations": ["Shared P01 head topology with per-character facial proportions",
                         "Facial blend shapes authored (Blink/JawOpen/Smile/BrowRaise); no lip-sync takes",
                         "Procedural likeness, not a scanned performance",
                         "No approved voice or performance"],
    }


def main():
    records = []
    for spec in CAST:
        print(f"[D23-CHR] building {spec['name']}")
        records.append(build_one(spec))

    REGISTER.parent.mkdir(parents=True, exist_ok=True)
    REGISTER.write_text(json.dumps({
        "generated_by": "UnityProject/Tools/D23/generate_d23_characters.py",
        "blender": "4.5.17 LTS",
        "units": "meters",
        "licence": "Original LAST SIGNAL procedural assets (project-owned)",
        "topology_source": "P01 project-owned rigged humanoid",
        "assets": records,
    }, indent=2))

    lines = ["LAST SIGNAL D23 CHARACTER VALIDATION", ""]
    failures = 0
    for record in records:
        fbx = ROOT / record["fbx"]
        ok = fbx.exists() and fbx.stat().st_size > 4096
        lines.append(("PASS  " if ok else "FAIL  ") + record["name"] + " FBX")
        if "Blink" not in record.get("shape_keys", []):
            lines.append("FAIL  " + record["name"] + " facial shape keys missing")
            failures += 1
        if not ok:
            failures += 1
        if record["bones"] < 60 or len(record["actions"]) < 5:
            lines.append("FAIL  " + record["name"] + " rig/action inventory too small")
            failures += 1
        if not (record["lod_triangles"][0] > record["lod_triangles"][1] >
                record["lod_triangles"][2]):
            lines.append("FAIL  " + record["name"] + " LOD chain is not descending")
            failures += 1
    lines += ["", f"SUMMARY: {len(records)} characters, {failures} failures",
              "RESULT: " + ("PASS" if failures == 0 else "FAIL")]
    VALIDATION.write_text("\n".join(lines) + "\n")
    print(f"[D23-CHR] built {len(records)} characters, failures={failures}")
    if failures:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
