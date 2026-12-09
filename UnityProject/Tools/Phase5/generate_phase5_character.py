#!/usr/bin/env python3
"""LAST SIGNAL Phase 5 - Rowan Hale humanoid character.

Original procedural interpretation of the canon player character: female
signals engineer, 1.72 m, practical field clothing, heavy pack, bad knee,
Tidewatch. No story detail is added and no scanned or downloaded likeness is
used.

The rig is a generic humanoid with a five-finger hand rig per side. Three
skinned LODs share one armature and the ten Phase 5 actions. Exported to FBX
with baked actions, then rendered for evidence.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/Phase5/generate_phase5_character.py
"""

from __future__ import annotations

import json
import math
import random
from pathlib import Path

import bpy
from mathutils import Euler, Vector

ROOT = Path("/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
BLEND_DIR = ROOT / "Assets_Custom/Blender/Phase5/Character"
FBX_DIR = ROOT / "Assets_Custom/Exports/Phase5/Character"
EVIDENCE = ROOT / "Documentation/04_Audit/Evidence/Phase5/character"
TEX = ROOT / "UnityProject/Assets/_Project/Art/Textures/Phase5/Character"
REGISTER = ROOT / "Assets_Custom/Exports/PHASE5_CHARACTER_REGISTER.json"
VALIDATION = ROOT / "Assets_Custom/Exports/PHASE5_CHARACTER_VALIDATION.txt"

FPS = 30
HEIGHT = 1.72
NAME = "CHR_Rowan_Phase5"


# --------------------------------------------------------------------- scene
def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 900
    scene.render.resolution_y = 900
    scene.render.fps = FPS
    scene.view_settings.view_transform = "AgX"
    scene.view_settings.look = "AgX - Medium High Contrast"


def load_image(path: Path, non_color=False):
    if not path.exists():
        return None
    image = bpy.data.images.load(str(path), check_existing=True)
    if non_color:
        image.colorspace_settings.name = "Non-Color"
    return image


def material(name, color, roughness=0.72, texture=None, normal=None,
             metallic=0.0, emission=None):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    mat.diffuse_color = (*color, 1.0)
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    if texture:
        image = load_image(TEX / texture)
        if image:
            tex = nodes.new("ShaderNodeTexImage")
            tex.image = image
            tex.location = (-520, 260)
            links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
        else:
            bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    else:
        bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    if normal:
        image = load_image(TEX / normal, non_color=True)
        if image:
            tex = nodes.new("ShaderNodeTexImage")
            tex.image = image
            tex.location = (-520, -20)
            nrm = nodes.new("ShaderNodeNormalMap")
            nrm.location = (-220, -20)
            nrm.inputs["Strength"].default_value = 0.8
            links.new(tex.outputs["Color"], nrm.inputs["Color"])
            links.new(nrm.outputs["Normal"], bsdf.inputs["Normal"])
    if emission:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = 1.4
    return mat


def mesh_object(name, verts, faces, mat, uvs=None):
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(mat)
    if uvs:
        layer = mesh.uv_layers.new(name="UVMap")
        for poly in mesh.polygons:
            for li in poly.loop_indices:
                layer.data[li].uv = uvs[mesh.loops[li].vertex_index]
    return obj


def loft(name, points, rx, rz, sides, mat, cap=True):
    verts, faces, rings = [], [], []
    for i, p in enumerate(points):
        p = Vector(p)
        if i == 0:
            d = Vector(points[1]) - p
        elif i == len(points) - 1:
            d = p - Vector(points[-2])
        else:
            d = Vector(points[i + 1]) - Vector(points[i - 1])
        d.normalize()
        ref = Vector((0, 0, 1)) if abs(d.z) < 0.92 else Vector((0, 1, 0))
        side = d.cross(ref).normalized()
        up = d.cross(side).normalized()
        ring = []
        for k in range(sides):
            a = math.tau * k / sides
            v = p + side * (math.cos(a) * rx[i]) + up * (math.sin(a) * rz[i])
            ring.append(len(verts))
            verts.append(tuple(v))
        rings.append(ring)
    for i in range(len(rings) - 1):
        for k in range(sides):
            faces.append((rings[i][k], rings[i][(k + 1) % sides],
                          rings[i + 1][(k + 1) % sides], rings[i + 1][k]))
    if cap:
        faces.append(tuple(reversed(rings[0])))
        faces.append(tuple(rings[-1]))
    return mesh_object(name, verts, faces, mat)


def tube(name, points, radii, sides, mat, cap=True):
    return loft(name, points, radii, radii, sides, mat, cap)


def sphere(name, center, radius, mat, scale=(1, 1, 1), segments=16, rings=10):
    verts, faces = [], []
    for r in range(rings + 1):
        phi = math.pi * r / rings
        for s in range(segments):
            theta = math.tau * s / segments
            verts.append((center[0] + radius * math.sin(phi) * math.cos(theta) * scale[0],
                          center[1] + radius * math.sin(phi) * math.sin(theta) * scale[1],
                          center[2] + radius * math.cos(phi) * scale[2]))
    for r in range(rings):
        for s in range(segments):
            a = r * segments + s
            b = r * segments + (s + 1) % segments
            c = (r + 1) * segments + (s + 1) % segments
            d = (r + 1) * segments + s
            faces.append((a, b, c, d))
    return mesh_object(name, verts, faces, mat)


def cone(name, base, tip, r0, r1, sides, mat):
    base, tip = Vector(base), Vector(tip)
    d = (tip - base).normalized()
    ref = Vector((0, 0, 1)) if abs(d.z) < 0.92 else Vector((0, 1, 0))
    side = d.cross(ref).normalized()
    up = d.cross(side).normalized()
    verts, faces = [], []
    for p, r in ((base, r0), (tip, r1)):
        for k in range(sides):
            a = math.tau * k / sides
            verts.append(tuple(p + side * math.cos(a) * r + up * math.sin(a) * r))
    for k in range(sides):
        faces.append((k, (k + 1) % sides, sides + (k + 1) % sides, sides + k))
    faces.append(tuple(reversed(range(sides))))
    faces.append(tuple(range(sides, sides * 2)))
    return mesh_object(name, verts, faces, mat)


def box(name, center, size, mat):
    cx, cy, cz = center
    sx, sy, sz = size
    verts = [(cx + x * sx, cy + y * sy, cz + z * sz)
             for x, y, z in ((-1, -1, -1), (1, -1, -1), (1, 1, -1), (-1, 1, -1),
                             (-1, -1, 1), (1, -1, 1), (1, 1, 1), (-1, 1, 1))]
    faces = [(0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (1, 5, 6, 2),
             (2, 6, 7, 3), (3, 7, 4, 0)]
    return mesh_object(name, verts, faces, mat)


# ------------------------------------------------------------------ armature
def make_armature(name, bones):
    data = bpy.data.armatures.new(name + "_Armature")
    arm = bpy.data.objects.new(name + "_Rig", data)
    bpy.context.collection.objects.link(arm)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.mode_set(mode="EDIT")
    created = {}
    for spec in bones:
        bone = data.edit_bones.new(spec["name"])
        bone.head = spec["head"]
        bone.tail = spec["tail"]
        bone.roll = 0.0
        if spec.get("parent"):
            bone.parent = created[spec["parent"]]
            bone.use_connect = False
        created[spec["name"]] = bone
    bpy.ops.object.mode_set(mode="OBJECT")
    for pb in arm.pose.bones:
        pb.rotation_mode = "XYZ"
    return arm


def point_segment_distance(p, a, b):
    p, a, b = Vector(p), Vector(a), Vector(b)
    ab = b - a
    denom = ab.length_squared
    t = 0.0 if denom < 1e-9 else max(0.0, min(1.0, (p - a).dot(ab) / denom))
    return (p - (a + ab * t)).length


def skin(obj, arm, bone_names, rigid=None):
    groups = {name: obj.vertex_groups.new(name=name) for name in bone_names}
    if rigid:
        groups[rigid].add(list(range(len(obj.data.vertices))), 1.0, "REPLACE")
    else:
        segments = []
        for name in bone_names:
            bone = arm.data.bones.get(name)
            if bone:
                segments.append((name, bone.head_local.copy(), bone.tail_local.copy()))
        for vertex in obj.data.vertices:
            p = obj.matrix_world @ vertex.co
            distances = [(point_segment_distance(p, a, b), name)
                         for name, a, b in segments]
            distances.sort(key=lambda item: item[0])
            chosen = distances[:3]
            weights = [(1.0 / (d * d + 0.002), name) for d, name in chosen]
            total = sum(w for w, _ in weights)
            for w, name in weights:
                groups[name].add([vertex.index], w / total, "REPLACE")
    modifier = obj.modifiers.new("Armature", "ARMATURE")
    modifier.object = arm
    obj.parent = arm
    obj.matrix_parent_inverse = arm.matrix_world.inverted()
    return obj


# ------------------------------------------------------------- hand skeleton
FINGERS = (
    ("Index", 0.030, 0.076),
    ("Middle", 0.010, 0.082),
    ("Ring", -0.010, 0.075),
    ("Pinky", -0.029, 0.062),
)


def hand_bones(side, sx, bones):
    wrist = Vector((sx * 0.205, 0.0, 0.885))
    hand_tail = Vector((sx * 0.205, 0.0, 0.815))
    bones.append({"name": f"Hand{side}", "head": wrist, "tail": hand_tail,
                  "parent": f"LowerArm{side}"})
    for finger, y, length in FINGERS:
        base = Vector((sx * 0.205, y, 0.815))
        seg = length / 3.0
        parent = f"Hand{side}"
        for i in range(3):
            name = f"{finger}{side}{i + 1}"
            head = base + Vector((0, 0, -seg * i))
            tail = base + Vector((0, 0, -seg * (i + 1)))
            bones.append({"name": name, "head": head, "tail": tail,
                          "parent": parent})
            parent = name
    # Thumb sits on the inner side of the palm and points forward/down.
    base = Vector((sx * 0.188, -0.030, 0.858))
    pts = [base,
           Vector((sx * 0.183, -0.052, 0.840)),
           Vector((sx * 0.178, -0.066, 0.822)),
           Vector((sx * 0.175, -0.074, 0.808))]
    parent = f"Hand{side}"
    for i in range(3):
        name = f"Thumb{side}{i + 1}"
        bones.append({"name": name, "head": pts[i], "tail": pts[i + 1],
                      "parent": parent})
        parent = name


def humanoid_bones():
    bones = [
        {"name": "Root", "head": (0, 0, 0), "tail": (0, 0, 0.20)},
        {"name": "Hips", "head": (0, 0, 0.93), "tail": (0, 0, 1.02), "parent": "Root"},
        {"name": "Spine", "head": (0, 0, 1.02), "tail": (0, 0, 1.17), "parent": "Hips"},
        {"name": "Chest", "head": (0, 0, 1.17), "tail": (0, 0, 1.38), "parent": "Spine"},
        {"name": "Neck", "head": (0, 0, 1.38), "tail": (0, 0, 1.48), "parent": "Chest"},
        {"name": "Head", "head": (0, 0, 1.48), "tail": (0, 0, 1.68), "parent": "Neck"},
        {"name": "Jaw", "head": (0, -0.02, 1.545), "tail": (0, -0.075, 1.525), "parent": "Head"},
    ]
    for side, sx in (("L", 1), ("R", -1)):
        bones += [
            {"name": f"Clavicle{side}", "head": (sx * 0.025, 0, 1.375),
             "tail": (sx * 0.155, 0, 1.395), "parent": "Chest"},
            {"name": f"UpperArm{side}", "head": (sx * 0.165, 0, 1.39),
             "tail": (sx * 0.190, 0, 1.135), "parent": f"Clavicle{side}"},
            {"name": f"LowerArm{side}", "head": (sx * 0.190, 0, 1.135),
             "tail": (sx * 0.205, 0, 0.885), "parent": f"UpperArm{side}"},
            {"name": f"Thigh{side}", "head": (sx * 0.085, 0, 0.94),
             "tail": (sx * 0.085, 0, 0.50), "parent": "Hips"},
            {"name": f"Calf{side}", "head": (sx * 0.085, 0, 0.50),
             "tail": (sx * 0.085, 0, 0.10), "parent": f"Thigh{side}"},
            {"name": f"Foot{side}", "head": (sx * 0.085, 0, 0.10),
             "tail": (sx * 0.085, -0.11, 0.035), "parent": f"Calf{side}"},
            {"name": f"Toe{side}", "head": (sx * 0.085, -0.11, 0.035),
             "tail": (sx * 0.085, -0.18, 0.025), "parent": f"Foot{side}"},
        ]
        hand_bones(side, sx, bones)
    return bones


# ----------------------------------------------------------------- animation
def deg(x):
    return math.radians(x)


def clear_pose(arm):
    for pb in arm.pose.bones:
        pb.rotation_mode = "XYZ"
        pb.rotation_euler = (0, 0, 0)
        pb.location = (0, 0, 0)
        pb.scale = (1, 1, 1)


def key_all(arm, frame):
    for pb in arm.pose.bones:
        pb.keyframe_insert("rotation_euler", frame=frame)
        pb.keyframe_insert("location", frame=frame)


def make_action(arm, name, keys):
    arm.animation_data_create()
    action = bpy.data.actions.new(name)
    action.use_fake_user = True
    arm.animation_data.action = action
    for frame, rotations, locations in keys:
        clear_pose(arm)
        for bone, rot in rotations.items():
            if bone in arm.pose.bones:
                arm.pose.bones[bone].rotation_euler = Euler(
                    (deg(rot[0]), deg(rot[1]), deg(rot[2])), "XYZ")
        for bone, loc in locations.items():
            if bone in arm.pose.bones:
                arm.pose.bones[bone].location = Vector(loc)
        key_all(arm, frame)
    arm.animation_data.action = None
    clear_pose(arm)
    return action


def hand_curl(side, amount, thumb=0.0):
    """Finger curl around local Z; left and right palms face opposite ways."""
    sign = 1.0 if side == "L" else -1.0
    rot = {}
    for finger, _, _ in FINGERS:
        for i, factor in ((1, 1.0), (2, 0.9), (3, 0.7)):
            rot[f"{finger}{side}{i}"] = (0, 0, sign * amount * factor)
    for i, factor in ((1, 0.8), (2, 0.9), (3, 0.7)):
        rot[f"Thumb{side}{i}"] = (0, 0, sign * thumb * factor)
    return rot


def idle_keys():
    keys = []
    for frame, breath, sway in ((1, 0.0, -5.0), (21, 1.2, 4.0),
                                (41, 0.4, 7.0), (61, 0.0, -5.0)):
        rot = {
            "Spine": (1.5 + breath * 0.3, 0, sway * 0.10),
            "Chest": (1.0 + breath * 0.5, 0, sway * 0.08),
            "Neck": (-1.0, 0, -sway * 0.10),
            "Head": (-1.0 + breath * 0.2, sway * 0.45, -sway * 0.18),
            "UpperArmL": (2.0, 0, -4.0),
            "UpperArmR": (2.0, 0, 4.0),
            "LowerArmL": (-5.0, 0, 0),
            "LowerArmR": (-5.0, 0, 0),
            "ThighL": (-1.0, 0, 0),
            "ThighR": (-1.0, 0, 0),
            "CalfL": (2.0, 0, 0),
            "CalfR": (2.0, 0, 0),
        }
        rot.update(hand_curl("L", 6.0, 3.0))
        rot.update(hand_curl("R", 6.0, 3.0))
        keys.append((frame, rot, {"Root": (0, -0.004 + breath * 0.002, 0)}))
    return keys


def walk_keys():
    keys = []
    frames = 31
    for i in range(5):
        t = i / 4.0
        phase = math.tau * t
        s = math.sin(phase)
        c = math.cos(phase)
        thigh_l = -28.0 * s
        thigh_r = 28.0 * s
        knee_l = 34.0 * max(0.0, math.sin(phase + 1.0))
        knee_r = 34.0 * max(0.0, math.sin(phase + math.pi + 1.0))
        rot = {
            "Hips": (0, -4.0 * s, 2.2 * c),
            "Spine": (2.0, 4.0 * s, -1.0 * c),
            "Chest": (1.0, -3.0 * s, 0),
            "Neck": (-1.0, 2.0 * s, 0),
            "Head": (0, -3.0 * s, 0),
            "ThighL": (thigh_l, 0, 1.0),
            "ThighR": (thigh_r, 0, -1.0),
            "CalfL": (knee_l, 0, 0),
            "CalfR": (knee_r, 0, 0),
            "FootL": (-thigh_l * 0.45 - knee_l * 0.35, 0, 0),
            "FootR": (-thigh_r * 0.45 - knee_r * 0.35, 0, 0),
            "UpperArmL": (-28.0 * s, 0, -5.0),
            "UpperArmR": (28.0 * s, 0, 5.0),
            "LowerArmL": (-18.0 - 8.0 * abs(s), 0, 0),
            "LowerArmR": (-18.0 - 8.0 * abs(s), 0, 0),
        }
        rot.update(hand_curl("L", 10.0, 4.0))
        rot.update(hand_curl("R", 10.0, 4.0))
        keys.append((int(1 + (frames - 1) * t), rot,
                     {"Root": (0, -0.018 + 0.018 * abs(math.sin(phase)), 0)}))
    return keys


def run_keys():
    keys = []
    frames = 21
    for i in range(5):
        t = i / 4.0
        phase = math.tau * t
        s = math.sin(phase)
        rot = {
            "Spine": (9.0, 6.0 * s, 0),
            "Chest": (4.0, -5.0 * s, 0),
            "Neck": (-6.0, 3.0 * s, 0),
            "Head": (-3.0, -4.0 * s, 0),
            "ThighL": (-52.0 * s, 0, 2.0),
            "ThighR": (52.0 * s, 0, -2.0),
            "CalfL": (60.0 * max(0.0, math.sin(phase + 1.0)), 0, 0),
            "CalfR": (60.0 * max(0.0, math.sin(phase + math.pi + 1.0)), 0, 0),
            "FootL": (18.0 * s, 0, 0),
            "FootR": (-18.0 * s, 0, 0),
            "UpperArmL": (-48.0 * s + 6.0, 0, -8.0),
            "UpperArmR": (48.0 * s + 6.0, 0, 8.0),
            "LowerArmL": (-72.0, 0, 0),
            "LowerArmR": (-72.0, 0, 0),
            "Hips": (2.0, -7.0 * s, 3.0 * math.cos(phase)),
        }
        rot.update(hand_curl("L", 24.0, 10.0))
        rot.update(hand_curl("R", 24.0, 10.0))
        keys.append((int(1 + (frames - 1) * t), rot,
                     {"Root": (0, 0.012 * abs(math.sin(phase * 2)), 0)}))
    return keys


def crouch_pose(depth=0.26):
    rot = {
        "Spine": (16, 0, 0), "Chest": (8, 0, 0), "Neck": (-10, 0, 0),
        "Head": (-6, 0, 0),
        "ThighL": (-58, 0, 3), "ThighR": (-58, 0, -3),
        "CalfL": (84, 0, 0), "CalfR": (84, 0, 0),
        "FootL": (-30, 0, 0), "FootR": (-30, 0, 0),
        "UpperArmL": (-14, 0, -8), "UpperArmR": (-14, 0, 8),
        "LowerArmL": (-32, 0, 0), "LowerArmR": (-32, 0, 0),
    }
    rot.update(hand_curl("L", 14.0, 6.0))
    rot.update(hand_curl("R", 14.0, 6.0))
    return rot, {"Root": (0, -depth, 0)}


def crouch_idle_keys():
    keys = []
    for frame, breath in ((1, 0.0), (31, 1.0), (61, 0.0)):
        rot, loc = crouch_pose()
        rot["Chest"] = (8 + breath * 0.6, 0, 0)
        rot["Head"] = (-6 + breath * 0.5, 0, 0)
        keys.append((frame, rot, loc))
    return keys


def crouch_walk_keys():
    keys = []
    for i in range(5):
        t = i / 4.0
        phase = math.tau * t
        s = math.sin(phase)
        rot, loc = crouch_pose()
        rot["ThighL"] = (-58 - 20.0 * s, 0, 3)
        rot["ThighR"] = (-58 + 20.0 * s, 0, -3)
        rot["CalfL"] = (84 + 18.0 * max(0.0, s), 0, 0)
        rot["CalfR"] = (84 - 18.0 * min(0.0, s), 0, 0)
        rot["UpperArmL"] = (-14 - 14.0 * s, 0, -8)
        rot["UpperArmR"] = (-14 + 14.0 * s, 0, 8)
        keys.append((int(1 + 36 * t), rot,
                     {"Root": (0, loc["Root"][1] + 0.008 * abs(s), 0)}))
    return keys


def jump_keys():
    stand = {
        "Spine": (1, 0, 0), "Chest": (1, 0, 0),
        "UpperArmL": (2, 0, -4), "UpperArmR": (2, 0, 4),
        "LowerArmL": (-5, 0, 0), "LowerArmR": (-5, 0, 0),
    }
    stand.update(hand_curl("L", 6, 3))
    stand.update(hand_curl("R", 6, 3))
    crouch, crouch_loc = crouch_pose(0.18)
    launch = {
        "Spine": (-4, 0, 0), "Chest": (-2, 0, 0), "Neck": (2, 0, 0),
        "ThighL": (6, 0, 0), "ThighR": (6, 0, 0),
        "CalfL": (4, 0, 0), "CalfR": (4, 0, 0),
        "FootL": (-18, 0, 0), "FootR": (-18, 0, 0),
        "UpperArmL": (-120, 0, -6), "UpperArmR": (-120, 0, 6),
        "LowerArmL": (-12, 0, 0), "LowerArmR": (-12, 0, 0),
    }
    launch.update(hand_curl("L", 8, 4))
    launch.update(hand_curl("R", 8, 4))
    air = {
        "Spine": (8, 0, 0), "Chest": (4, 0, 0),
        "ThighL": (-46, 0, 3), "ThighR": (-28, 0, -3),
        "CalfL": (64, 0, 0), "CalfR": (40, 0, 0),
        "FootL": (-18, 0, 0), "FootR": (-10, 0, 0),
        "UpperArmL": (-80, 0, -10), "UpperArmR": (-80, 0, 10),
        "LowerArmL": (-40, 0, 0), "LowerArmR": (-40, 0, 0),
    }
    air.update(hand_curl("L", 18, 8))
    air.update(hand_curl("R", 18, 8))
    return [
        (1, stand, {"Root": (0, 0, 0)}),
        (7, crouch, {"Root": (0, -0.18, 0)}),
        (12, launch, {"Root": (0, 0.18, 0)}),
        (19, air, {"Root": (0, 0.52, 0)}),
        (25, air, {"Root": (0, 0.42, 0)}),
        (29, crouch, {"Root": (0, -0.18, 0)}),
        (34, stand, {"Root": (0, 0, 0)}),
    ]


def interact_keys():
    rot = {
        "Spine": (5, 0, 0), "Chest": (4, -4, 0), "Neck": (-4, 4, 0),
        "Head": (-2, 6, 0),
        "UpperArmR": (-82, 0, 12), "LowerArmR": (-24, 0, 0),
        "UpperArmL": (-8, 0, -5), "LowerArmL": (-10, 0, 0),
    }
    rot.update(hand_curl("R", 46, 24))
    rot.update(hand_curl("L", 6, 3))
    rest = {
        "Spine": (2, 0, 0), "UpperArmR": (2, 0, 4),
        "LowerArmR": (-6, 0, 0), "UpperArmL": (2, 0, -4),
        "LowerArmL": (-6, 0, 0),
    }
    rest.update(hand_curl("R", 8, 4))
    rest.update(hand_curl("L", 8, 4))
    return [
        (1, rest, {}),
        (11, rot, {"Root": (0, -0.02, 0)}),
        (19, rot, {"Root": (0, -0.02, 0)}),
        (27, rot, {"Root": (0, -0.02, 0)}),
        (41, rest, {}),
    ]


def reach_keys():
    rot = {
        "Spine": (3, 0, 0), "Chest": (3, 0, 0), "Neck": (-3, 0, 0),
        "UpperArmL": (-96, 0, -16), "UpperArmR": (-96, 0, 16),
        "LowerArmL": (-8, 0, 0), "LowerArmR": (-8, 0, 0),
    }
    rot.update(hand_curl("L", 10, 5))
    rot.update(hand_curl("R", 10, 5))
    rest = {
        "UpperArmL": (2, 0, -4), "UpperArmR": (2, 0, 4),
        "LowerArmL": (-5, 0, 0), "LowerArmR": (-5, 0, 0),
    }
    rest.update(hand_curl("L", 6, 3))
    rest.update(hand_curl("R", 6, 3))
    return [(1, rest, {}), (13, rot, {}), (23, rot, {}), (31, rest, {})]


def look_keys():
    keys = []
    for frame, yaw, pitch in ((1, 0, 0), (16, 26, -2), (31, 0, 2),
                              (46, -28, -3), (61, 0, 0)):
        rot = {
            "Neck": (-2, yaw * 0.35, 0),
            "Head": (pitch, yaw * 0.65, 0),
            "Chest": (1, yaw * 0.12, 0),
            "Spine": (1, yaw * 0.05, 0),
        }
        rot.update(hand_curl("L", 6, 3))
        rot.update(hand_curl("R", 6, 3))
        keys.append((frame, rot, {}))
    return keys


# -------------------------------------------------------------------- meshes
class Rowan:
    def __init__(self, arm, lod):
        self.arm = arm
        self.lod = lod
        self.meshes = []
        self.mats = {}

    def mat(self, name):
        existing = bpy.data.materials.get(name)
        if existing:
            self.mats[name] = existing
            return existing
        if name not in self.mats:
            defs = {
                "MAT_Skin_Rowan": ((0.62, 0.45, 0.35), 0.62,
                                   "TEX_Skin_Rowan_1K_Albedo.png",
                                   "TEX_Skin_Rowan_1K_Normal.png"),
                "MAT_Shirt_Rowan": ((0.29, 0.32, 0.22), 0.82,
                                    "TEX_Shirt_Rowan_1K_Albedo.png",
                                    "TEX_Shirt_Rowan_1K_Normal.png"),
                "MAT_Trousers_Rowan": ((0.22, 0.21, 0.18), 0.86,
                                       "TEX_Trousers_Rowan_1K_Albedo.png",
                                       "TEX_Trousers_Rowan_1K_Normal.png"),
                "MAT_Boots_Rowan": ((0.18, 0.14, 0.11), 0.74,
                                    "TEX_Boots_Rowan_1K_Albedo.png",
                                    "TEX_Boots_Rowan_1K_Normal.png"),
                "MAT_Pack_Rowan": ((0.26, 0.22, 0.16), 0.88,
                                   "TEX_Pack_Rowan_1K_Albedo.png",
                                   "TEX_Pack_Rowan_1K_Normal.png"),
            }
            if name in defs:
                color, rough, tex, normal = defs[name]
                mat = material(name, color, roughness=rough,
                               texture=tex, normal=normal)
            elif name == "MAT_Screen":
                mat = material(name, (0.08, 0.20, 0.18), roughness=0.25,
                               emission=(0.10, 0.85, 0.72))
            elif name == "MAT_Tidewatch":
                mat = material(name, (0.07, 0.08, 0.08), roughness=0.38,
                               metallic=0.55)
            else:
                defaults = {
                    "MAT_Hair_Rowan": ((0.055, 0.040, 0.030), 0.68),
                    "MAT_Eye_White": ((0.82, 0.80, 0.76), 0.32),
                    "MAT_Eye_Iris": ((0.22, 0.13, 0.07), 0.30),
                    "MAT_Eye_Pupil": ((0.012, 0.010, 0.009), 0.25),
                    "MAT_Lips_Rowan": ((0.42, 0.24, 0.20), 0.55),
                    "MAT_Brow_Rowan": ((0.045, 0.032, 0.025), 0.80),
                    "MAT_Brace": ((0.10, 0.11, 0.12), 0.82),
                    "MAT_Sole": ((0.055, 0.052, 0.048), 0.90),
                }
                color, rough = defaults[name]
                mat = material(name, color, roughness=rough)
            self.mats[name] = mat
        return self.mats[name]

    def add(self, obj, bone_names, rigid=None):
        self.meshes.append((obj, bone_names, rigid))
        return obj

    def loft(self, name, points, rx, rz, sides, mat, bones, rigid=None):
        return self.add(loft(name, points, rx, rz, sides, self.mat(mat)),
                        bones, rigid)

    def tube(self, name, points, radii, sides, mat, bones, rigid=None):
        return self.add(tube(name, points, radii, sides, self.mat(mat)),
                        bones, rigid)

    def sphere(self, name, center, radius, mat, bones, rigid=None,
               scale=(1, 1, 1), segments=None, rings=None):
        if segments is None:
            segments = 16 if self.lod == 0 else (12 if self.lod == 1 else 8)
        if rings is None:
            rings = 10 if self.lod == 0 else (7 if self.lod == 1 else 5)
        return self.add(sphere(name, center, radius, self.mat(mat), scale,
                               segments, rings), bones, rigid)

    def cone(self, name, base, tip, r0, r1, sides, mat, bones, rigid=None):
        return self.add(cone(name, base, tip, r0, r1, sides, self.mat(mat)),
                        bones, rigid)

    def box(self, name, center, size, mat, bones, rigid=None):
        return self.add(box(name, center, size, self.mat(mat)), bones, rigid)

    def finish_lod(self):
        for obj, bones, rigid in self.meshes:
            obj.name = f"{NAME}_LOD{self.lod}_{obj.name}"
            skin(obj, self.arm, bones, rigid)
        self.meshes = []


def build_hand(c, side, sx):
    hand = f"Hand{side}"
    palm = c.loft(f"{side}_Palm",
                  [(sx * 0.205, 0.0, 0.89), (sx * 0.205, 0.0, 0.855),
                   (sx * 0.205, 0.0, 0.815)],
                  [0.019, 0.023, 0.021], [0.032, 0.040, 0.036],
                  8 if c.lod == 0 else (6 if c.lod == 1 else 4),
                  "MAT_Skin_Rowan", [hand], rigid=hand)
    # Four fingers, three rigid segments each so every joint can curl.
    for finger, y, length in FINGERS:
        seg = length / 3.0
        for i in range(3):
            z0 = 0.815 - seg * i
            z1 = z0 - seg - 0.002
            radius = 0.0068 - i * 0.0007
            c.tube(f"{side}_{finger}{i + 1}",
                   [(sx * 0.205, y, z0), (sx * 0.205, y, z1)],
                   [radius, radius * 0.88],
                   5 if c.lod == 0 else (4 if c.lod == 1 else 3),
                   "MAT_Skin_Rowan", [f"{finger}{side}{i + 1}"],
                   rigid=f"{finger}{side}{i + 1}")
        if c.lod == 0:
            c.sphere(f"{side}_{finger}_Nail",
                     (sx * 0.205, y, 0.815 - length - 0.001),
                     0.0052, "MAT_Eye_White", [f"{finger}{side}3"],
                     rigid=f"{finger}{side}3", scale=(1.0, 0.8, 0.5),
                     segments=5, rings=4)
    pts = [(sx * 0.188, -0.030, 0.858), (sx * 0.183, -0.052, 0.840),
           (sx * 0.178, -0.066, 0.822), (sx * 0.175, -0.074, 0.808)]
    for i in range(3):
        c.tube(f"{side}_Thumb{i + 1}", [pts[i], pts[i + 1]],
               [0.0075 - i * 0.0008, 0.0065 - i * 0.0008],
               5 if c.lod == 0 else 4, "MAT_Skin_Rowan",
               [f"Thumb{side}{i + 1}"], rigid=f"Thumb{side}{i + 1}")


def build_body(c):
    lod = c.lod
    sides = 14 if lod == 0 else (10 if lod == 1 else 7)
    # Shirt torso.
    c.loft("Torso",
           [(0, 0, 0.90), (0, 0, 1.00), (0, 0.005, 1.10),
            (0, 0.005, 1.22), (0, 0, 1.34), (0, 0, 1.41)],
           [0.145, 0.145, 0.140, 0.160, 0.175, 0.170],
           [0.095, 0.095, 0.092, 0.105, 0.105, 0.085],
           sides, "MAT_Shirt_Rowan", ["Hips", "Spine", "Chest"])
    # Trouser pelvis.
    c.loft("Pelvis",
           [(0, 0, 0.80), (0, 0, 0.88), (0, 0, 0.95)],
           [0.125, 0.150, 0.155], [0.090, 0.105, 0.100],
           sides, "MAT_Trousers_Rowan", ["Hips", "ThighL", "ThighR"])
    # Collar.
    c.loft("Collar", [(0, 0, 1.405), (0, 0, 1.445)],
           [0.060, 0.058], [0.060, 0.058], 10, "MAT_Shirt_Rowan",
           ["Chest", "Neck"])
    # Neck.
    c.loft("Neck", [(0, 0, 1.41), (0, 0, 1.50)],
           [0.038, 0.036], [0.038, 0.036], 10, "MAT_Skin_Rowan",
           ["Neck", "Head"])
    for side, sx in (("L", 1), ("R", -1)):
        # Sleeve down to the wrist, then skin hand.
        c.tube(f"{side}_Sleeve",
               [(sx * 0.165, 0, 1.39), (sx * 0.185, 0, 1.26),
                (sx * 0.195, 0, 1.13), (sx * 0.205, 0, 0.90)],
               [0.055, 0.052, 0.043, 0.034],
               8 if lod == 0 else (6 if lod == 1 else 5),
               "MAT_Shirt_Rowan", [f"UpperArm{side}", f"LowerArm{side}"])
        c.loft(f"{side}_Cuff",
               [(sx * 0.205, 0, 0.900), (sx * 0.205, 0, 0.882)],
               [0.037, 0.036], [0.037, 0.036], 8,
               "MAT_Shirt_Rowan", [f"LowerArm{side}"])
        build_hand(c, side, sx)
        # Trousers leg.
        c.tube(f"{side}_Thigh",
               [(sx * 0.085, 0, 0.94), (sx * 0.085, 0, 0.72),
                (sx * 0.085, 0, 0.50)],
               [0.083, 0.075, 0.062],
               8 if lod == 0 else (6 if lod == 1 else 5),
               "MAT_Trousers_Rowan", [f"Thigh{side}", f"Calf{side}"])
        c.tube(f"{side}_Calf",
               [(sx * 0.085, 0, 0.50), (sx * 0.085, 0.005, 0.30),
                (sx * 0.085, 0, 0.15)],
               [0.060, 0.050, 0.042],
               8 if lod == 0 else (6 if lod == 1 else 5),
               "MAT_Trousers_Rowan", [f"Calf{side}", f"Foot{side}"])
        c.loft(f"{side}_BootShaft",
               [(sx * 0.085, 0, 0.17), (sx * 0.085, 0, 0.08)],
               [0.048, 0.050], [0.048, 0.052], 8,
               "MAT_Boots_Rowan", [f"Foot{side}"], rigid=f"Foot{side}")
        c.loft(f"{side}_Boot",
               [(sx * 0.085, 0.075, 0.055), (sx * 0.085, 0.02, 0.055),
                (sx * 0.085, -0.08, 0.045), (sx * 0.085, -0.155, 0.04)],
               [0.050, 0.055, 0.048, 0.030], [0.038, 0.045, 0.036, 0.022],
               8, "MAT_Boots_Rowan", [f"Foot{side}", f"Toe{side}"])
        c.loft(f"{side}_Sole",
               [(sx * 0.085, 0.075, 0.022), (sx * 0.085, -0.15, 0.018)],
               [0.052, 0.032], [0.014, 0.012], 6, "MAT_Sole",
               [f"Foot{side}", f"Toe{side}"])
    # Left knee brace: Rowan's bad knee is part of her canon.
    c.loft("KneeBraceA", [(0.085, 0, 0.535), (0.085, 0, 0.505)],
           [0.067, 0.067], [0.067, 0.067], 10, "MAT_Brace",
           ["ThighL", "CalfL"])
    c.loft("KneeBraceB", [(0.085, 0, 0.475), (0.085, 0, 0.445)],
           [0.063, 0.063], [0.063, 0.063], 10, "MAT_Brace",
           ["CalfL"])
    c.sphere("KneePad", (0.085, -0.062, 0.505), 0.040, "MAT_Brace",
             ["CalfL"], rigid="CalfL", scale=(0.8, 0.45, 1.0),
             segments=8, rings=5)
    # Tidewatch on the left wrist.
    c.loft("Tidewatch", [(0.205, 0, 0.925), (0.205, 0, 0.895)],
           [0.039, 0.039], [0.039, 0.039], 8, "MAT_Tidewatch",
           ["LowerArmL"], rigid="LowerArmL")
    c.box("TidewatchScreen", (0.238, -0.005, 0.910), (0.006, 0.020, 0.014),
          "MAT_Screen", ["LowerArmL"], rigid="LowerArmL")
    # Pack and straps.
    c.loft("PackBody",
           [(0, 0.155, 1.02), (0, 0.185, 1.10), (0, 0.195, 1.26),
            (0, 0.175, 1.40), (0, 0.150, 1.45)],
           [0.120, 0.150, 0.155, 0.135, 0.095],
           [0.055, 0.075, 0.080, 0.070, 0.045],
           10, "MAT_Pack_Rowan", ["Spine", "Chest"], rigid="Chest")
    c.loft("PackTop", [(0, 0.155, 1.43), (0, 0.140, 1.48)],
           [0.095, 0.070], [0.048, 0.035], 8, "MAT_Pack_Rowan",
           ["Chest"], rigid="Chest")
    for sx in (-1, 1):
        # Shoulder strap over the chest.
        c.tube("Strap",
               [(sx * 0.10, 0.04, 1.42), (sx * 0.09, -0.09, 1.30),
                (sx * 0.075, -0.105, 1.14), (sx * 0.06, -0.08, 1.00)],
               [0.016, 0.018, 0.016, 0.012], 5, "MAT_Brace",
               ["Chest", "Spine"], rigid="Chest")
        c.box("Buckle", (sx * 0.075, -0.115, 1.17),
              (0.018, 0.008, 0.012), "MAT_Tidewatch",
              ["Chest"], rigid="Chest")
        if lod == 0:
            c.loft("PackPocket",
                   [(sx * 0.13, 0.19, 1.10), (sx * 0.13, 0.19, 1.24)],
                   [0.035, 0.035], [0.020, 0.020], 6, "MAT_Pack_Rowan",
                   ["Chest"], rigid="Chest")


def build_head(c):
    lod = c.lod
    if lod == 0:
        seg, rings = 20, 12
    elif lod == 1:
        seg, rings = 14, 9
    else:
        seg, rings = 10, 7
    # Skull and jaw.
    c.sphere("Head", (0, 0.005, 1.600), 0.095, "MAT_Skin_Rowan",
             ["Head"], rigid="Head", scale=(0.80, 0.92, 1.08),
             segments=seg, rings=rings)
    c.sphere("Jaw", (0, -0.030, 1.545), 0.062, "MAT_Skin_Rowan",
             ["Head"], rigid="Head", scale=(0.92, 0.85, 0.72),
             segments=seg, rings=max(5, rings - 3))
    # Ears.
    for sx in (-1, 1):
        c.sphere("Ear", (sx * 0.076, 0.005, 1.590), 0.030,
                 "MAT_Skin_Rowan", ["Head"], rigid="Head",
                 scale=(0.35, 0.75, 1.0), segments=8, rings=6)
    # Nose bridge and tip.
    c.loft("NoseBridge", [(0, -0.074, 1.625), (0, -0.088, 1.580)],
           [0.010, 0.014], [0.012, 0.016], 6, "MAT_Skin_Rowan",
           ["Head"], rigid="Head")
    c.sphere("NoseTip", (0, -0.093, 1.570), 0.016, "MAT_Skin_Rowan",
             ["Head"], rigid="Head", scale=(0.85, 0.65, 0.60),
             segments=8, rings=5)
    # Eyes.
    for sx in (-1, 1):
        c.sphere("EyeWhite", (sx * 0.030, -0.067, 1.608), 0.014,
                 "MAT_Eye_White", ["Head"], rigid="Head",
                 scale=(1.0, 0.55, 0.72), segments=10, rings=6)
        c.sphere("Iris", (sx * 0.030, -0.080, 1.608), 0.0072,
                 "MAT_Eye_Iris", ["Head"], rigid="Head",
                 scale=(1.0, 0.35, 1.0), segments=8, rings=5)
        c.sphere("Pupil", (sx * 0.030, -0.083, 1.608), 0.0034,
                 "MAT_Eye_Pupil", ["Head"], rigid="Head",
                 scale=(1.0, 0.30, 1.0), segments=6, rings=4)
        # Brow.
        c.box("Brow", (sx * 0.031, -0.080, 1.627),
              (0.020, 0.004, 0.003), "MAT_Brow_Rowan",
              ["Head"], rigid="Head")
        if lod < 2:
            # Upper eyelid line.
            c.box("Lid", (sx * 0.030, -0.079, 1.619),
                  (0.016, 0.002, 0.0025), "MAT_Brow_Rowan",
                  ["Head"], rigid="Head")
    # Lips.
    c.sphere("LipUpper", (0, -0.084, 1.550), 0.022, "MAT_Lips_Rowan",
             ["Head"], rigid="Head", scale=(0.80, 0.30, 0.18),
             segments=8, rings=4)
    c.sphere("LipLower", (0, -0.083, 1.540), 0.020, "MAT_Lips_Rowan",
             ["Head"], rigid="Head", scale=(0.72, 0.28, 0.20),
             segments=8, rings=4)
    # Hair cap, bun and ponytail.
    c.sphere("HairCap", (0, 0.018, 1.640), 0.105, "MAT_Hair_Rowan",
             ["Head"], rigid="Head", scale=(0.82, 0.92, 0.78),
             segments=seg, rings=rings)
    c.sphere("HairBun", (0, 0.105, 1.600), 0.045, "MAT_Hair_Rowan",
             ["Head"], rigid="Head", scale=(1.0, 0.9, 0.85),
             segments=10 if lod == 0 else 7, rings=6)
    if lod < 2:
        c.tube("Ponytail", [(0, 0.115, 1.575), (0, 0.145, 1.505),
                            (0, 0.155, 1.435)],
               [0.030, 0.022, 0.012], 6, "MAT_Hair_Rowan",
               ["Head", "Neck"], rigid="Head")
        # Side locks frame the face.
        for sx in (-1, 1):
            c.tube("SideLock",
                   [(sx * 0.070, -0.020, 1.640), (sx * 0.078, -0.040, 1.575),
                    (sx * 0.073, -0.045, 1.520)],
                   [0.012, 0.009, 0.005], 5, "MAT_Hair_Rowan",
                   ["Head"], rigid="Head")
    if lod == 0:
        # A few loose strands on the crown.
        for i in range(5):
            a = -0.5 + i * 0.25
            c.tube("HairStrand",
                   [(0, 0.02, 1.715), (a * 0.05, 0.05, 1.725),
                    (a * 0.07, 0.08, 1.700)],
                   [0.004, 0.003, 0.001], 4, "MAT_Hair_Rowan",
                   ["Head"], rigid="Head")


def build_lod(c):
    build_body(c)
    build_head(c)
    c.finish_lod()


# ------------------------------------------------------------------ validate
def ensure_uvs():
    for obj in bpy.context.scene.objects:
        if obj.type != "MESH" or obj.data.uv_layers:
            continue
        bpy.context.view_layer.objects.active = obj
        obj.select_set(True)
        bpy.ops.object.mode_set(mode="EDIT")
        bpy.ops.mesh.select_all(action="SELECT")
        bpy.ops.uv.smart_project(angle_limit=math.radians(66.0),
                                 island_margin=0.015,
                                 correct_aspect=True,
                                 scale_to_bounds=False)
        bpy.ops.object.mode_set(mode="OBJECT")
        uv_layer = obj.data.uv_layers.active
        for datum in uv_layer.data:
            datum.uv = (datum.uv[0] * 1.6, datum.uv[1] * 1.6)
        obj.select_set(False)


def fix_normals():
    for obj in bpy.context.scene.objects:
        if obj.type == "MESH":
            bpy.context.view_layer.objects.active = obj
            obj.select_set(True)
            bpy.ops.object.mode_set(mode="EDIT")
            bpy.ops.mesh.select_all(action="SELECT")
            bpy.ops.mesh.normals_make_consistent(inside=False)
            bpy.ops.object.mode_set(mode="OBJECT")
            obj.select_set(False)


def join_lods():
    for lod in (0, 1, 2):
        prefix = f"{NAME}_LOD{lod}"
        parts = [o for o in bpy.context.scene.objects
                 if o.type == "MESH" and o.name.startswith(prefix)]
        if not parts:
            continue
        bpy.ops.object.select_all(action="DESELECT")
        for obj in parts:
            obj.select_set(True)
        bpy.context.view_layer.objects.active = parts[0]
        bpy.ops.object.join()
        result = bpy.context.view_layer.objects.active
        result.name = prefix
        result.data.name = prefix + "_Mesh"
        bpy.ops.object.select_all(action="DESELECT")


def scene_bounds(prefix=None):
    xs, ys, zs = [], [], []
    for obj in bpy.context.scene.objects:
        if obj.type != "MESH":
            continue
        if prefix and not obj.name.startswith(prefix):
            continue
        for corner in obj.bound_box:
            co = obj.matrix_world @ Vector(corner)
            xs.append(co.x)
            ys.append(co.y)
            zs.append(co.z)
    if not xs:
        return None
    return (min(xs), min(ys), min(zs)), (max(xs), max(ys), max(zs))


def export_fbx(path):
    path.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in bpy.context.scene.objects:
        if obj.type in {"MESH", "ARMATURE"}:
            obj.select_set(True)
    bpy.context.view_layer.objects.active = next(
        o for o in bpy.context.scene.objects if o.type == "ARMATURE")
    bpy.ops.export_scene.fbx(
        filepath=str(path), use_selection=True,
        apply_scale_options="FBX_SCALE_ALL", apply_unit_scale=True,
        axis_forward="-Z", axis_up="Y", bake_space_transform=True,
        mesh_smooth_type="FACE", add_leaf_bones=False,
        armature_nodetype="NULL", use_armature_deform_only=True,
        bake_anim=True, bake_anim_use_all_actions=True,
        bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True,
        bake_anim_use_all_bones=True, bake_anim_step=1,
        path_mode="AUTO", embed_textures=False,
        object_types={"ARMATURE", "MESH"},
    )


def preview(path, camera_location, target, lens=60):
    for obj in bpy.context.scene.objects:
        if obj.type == "MESH" and "_LOD0" not in obj.name:
            obj.hide_render = True
        elif obj.type == "MESH":
            obj.hide_render = False
    scene = bpy.context.scene
    cam_data = bpy.data.cameras.new("Camera")
    cam_data.lens = lens
    cam = bpy.data.objects.new("Camera", cam_data)
    bpy.context.collection.objects.link(cam)
    scene.camera = cam
    cam.location = camera_location
    cam.rotation_euler = (Vector(target) - Vector(camera_location)).to_track_quat("-Z", "Y").to_euler()
    scene.render.filepath = str(path)
    scene.render.resolution_x = 900
    scene.render.resolution_y = 900
    scene.render.resolution_percentage = 100
    bpy.ops.render.render(write_still=True)


def add_preview_lighting():
    scene = bpy.context.scene
    ground = material("PreviewGround", (0.24, 0.26, 0.20), roughness=0.95)
    mesh_object("PreviewGround",
                [(-4, -4, 0), (4, -4, 0), (4, 4, 0), (-4, 4, 0)],
                [(0, 1, 2, 3)], ground)
    sun_data = bpy.data.lights.new("Sun", "SUN")
    sun_data.energy = 3.4
    sun_data.angle = math.radians(9)
    sun = bpy.data.objects.new("Sun", sun_data)
    bpy.context.collection.objects.link(sun)
    sun.rotation_euler = (math.radians(50), 0, math.radians(-38))
    fill_data = bpy.data.lights.new("Fill", "AREA")
    fill_data.energy = 220
    fill_data.size = 3
    fill = bpy.data.objects.new("Fill", fill_data)
    bpy.context.collection.objects.link(fill)
    fill.location = (-2.4, -2.2, 2.6)
    fill.rotation_euler = (math.radians(55), 0, math.radians(-135))
    world = bpy.data.worlds.new("PreviewWorld")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.34, 0.40, 0.46, 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 0.75
    scene.world = world


def main():
    reset_scene()
    FBX_DIR.mkdir(parents=True, exist_ok=True)
    BLEND_DIR.mkdir(parents=True, exist_ok=True)
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    arm = make_armature(NAME, humanoid_bones())
    stats = {}
    for lod in (0, 1, 2):
        builder = Rowan(arm, lod)
        build_lod(builder)
        meshes = [o for o in bpy.context.scene.objects
                  if o.type == "MESH" and o.name.startswith(f"{NAME}_LOD{lod}")]
        tris = 0
        for obj in meshes:
            for poly in obj.data.polygons:
                tris += max(0, len(poly.vertices) - 2)
        stats[lod] = tris
    ensure_uvs()
    fix_normals()
    join_lods()
    bounds = scene_bounds(f"{NAME}_LOD0")
    height = bounds[1][2] - bounds[0][2] if bounds else 0.0
    actions = []
    for name, keys in (
        ("Idle", idle_keys()), ("Walk", walk_keys()), ("Run", run_keys()),
        ("CrouchIdle", crouch_idle_keys()), ("CrouchWalk", crouch_walk_keys()),
        ("Jump", jump_keys()), ("Interact", interact_keys()),
        ("Reach", reach_keys()), ("LookAround", look_keys()),
    ):
        make_action(arm, name, keys)
        actions.append(name)
    export_fbx(FBX_DIR / f"{NAME}.fbx")
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_DIR / f"{NAME}.blend"))

    add_preview_lighting()
    preview(EVIDENCE / f"{NAME}_full.png", (2.2, -3.1, 1.35), (0, 0, 0.95), 55)
    preview(EVIDENCE / f"{NAME}_face.png", (0.55, -0.75, 1.62), (0, 0, 1.585), 75)
    preview(EVIDENCE / f"{NAME}_hand.png", (0.55, -0.55, 0.95), (0.205, 0, 0.86), 85)

    fingers = sum(1 for b in arm.data.bones if any(
        b.name.startswith(f) for f in ("Index", "Middle", "Ring", "Pinky", "Thumb")))
    record = {
        "name": NAME,
        "category": "Character",
        "role": "Rowan Hale, player character",
        "height_m": round(height, 3),
        "blend": str((BLEND_DIR / f"{NAME}.blend").relative_to(ROOT)),
        "fbx": str((FBX_DIR / f"{NAME}.fbx").relative_to(ROOT)),
        "combined_lods": True,
        "lod_triangles": {str(k): v for k, v in stats.items()},
        "bones": len(arm.data.bones),
        "finger_bones": fingers,
        "fingers_per_hand": 5,
        "actions": actions,
        "materials": ["MAT_Skin_Rowan", "MAT_Shirt_Rowan", "MAT_Trousers_Rowan",
                      "MAT_Boots_Rowan", "MAT_Pack_Rowan", "MAT_Hair_Rowan",
                      "MAT_Eye_White", "MAT_Eye_Iris", "MAT_Eye_Pupil",
                      "MAT_Lips_Rowan", "MAT_Brow_Rowan", "MAT_Brace",
                      "MAT_Tidewatch", "MAT_Screen", "MAT_Sole"],
        "provenance": ("Original LAST SIGNAL procedural visual interpretation of "
                       "Rowan Hale. No scanned likeness, downloaded portrait or "
                       "third-party character asset; no story canon added."),
    }
    REGISTER.write_text(json.dumps({
        "generated_by": "UnityProject/Tools/Phase5/generate_phase5_character.py",
        "blender": "4.5.17 LTS",
        "units": "meters",
        "licence": "Original LAST SIGNAL procedural asset (project-owned)",
        "assets": [record],
    }, indent=2))

    lines = ["LAST SIGNAL PHASE 5 CHARACTER VALIDATION", ""]
    failures = 0
    if not (1.70 <= height <= 1.75):
        lines.append(f"FAIL  height {height:.3f} m outside 1.70-1.75 m")
        failures += 1
    else:
        lines.append(f"PASS  height {height:.3f} m")
    if fingers != 30:
        lines.append(f"FAIL  finger bones {fingers}, expected 30")
        failures += 1
    else:
        lines.append("PASS  30 finger bones (5 fingers x 3 joints x 2 hands)")
    if len(arm.data.bones) < 50:
        lines.append(f"FAIL  total bones {len(arm.data.bones)} < 50")
        failures += 1
    else:
        lines.append(f"PASS  total bones {len(arm.data.bones)}")
    expected = {"Idle", "Walk", "Run", "CrouchIdle", "CrouchWalk", "Jump",
                "Interact", "Reach", "LookAround"}
    missing = expected - set(actions)
    if missing:
        lines.append(f"FAIL  missing actions {sorted(missing)}")
        failures += 1
    else:
        lines.append("PASS  all 9 required actions authored")
    for lod in (0, 1, 2):
        path = FBX_DIR / f"{NAME}.fbx"
        lines.append(f"INFO  LOD{lod} {stats[lod]} triangles")
    if not (stats[0] > stats[1] > stats[2]):
        lines.append("FAIL  LOD triangle counts are not strictly descending")
        failures += 1
    else:
        lines.append("PASS  LOD triangle counts descend LOD0 > LOD1 > LOD2")
    lines.append("")
    lines.append(f"SUMMARY: {failures} failures")
    lines.append("RESULT: " + ("PASS" if failures == 0 else "FAIL"))
    VALIDATION.write_text("\n".join(lines) + "\n")
    print("\n".join(lines))
    if failures:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
