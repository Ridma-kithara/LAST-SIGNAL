#!/usr/bin/env python3
"""LAST SIGNAL Phase 5 - rigged, animated wildlife library.

Builds eight original, anatomically informed animals. Each asset contains one
armature and three skinned LOD meshes in a single FBX, so Unity can drive all
three LODs from the same Animator. Actions are authored as separate Blender
Actions and baked into the FBX.

Animals face -Y in Blender (the standard glTF/FBX forward convention used by
the project). The Unity prefab applies a visual yaw offset if required.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/Phase5/generate_phase5_wildlife.py
"""

from __future__ import annotations

import json
import math
import os
import random
from pathlib import Path

import bpy
from mathutils import Euler, Vector

ROOT = Path("/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
BLEND_DIR = ROOT / "Assets_Custom/Blender/Phase5/Wildlife"
FBX_DIR = ROOT / "Assets_Custom/Exports/Phase5/Wildlife"
EVIDENCE = ROOT / "Documentation/04_Audit/Evidence/Phase5/wildlife"
TEX = ROOT / "UnityProject/Assets/_Project/Art/Textures/Phase5/Creatures"
REGISTER = ROOT / "Assets_Custom/Exports/PHASE5_WILDLIFE_REGISTER.json"
VALIDATION = ROOT / "Assets_Custom/Exports/PHASE5_WILDLIFE_VALIDATION.txt"

FPS = 30


# --------------------------------------------------------------------- scene

def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 800
    scene.render.resolution_y = 800
    scene.render.fps = FPS
    scene.view_settings.view_transform = "AgX"
    scene.view_settings.look = "AgX - Medium High Contrast"


TEXTURE_MAP = {
    "MAT_Fur_Macaque": "TEX_Fur_Macaque_1K_Albedo.png",
    "MAT_Fur_Boar": "TEX_Fur_Boar_1K_Albedo.png",
    "MAT_Fur_Deer": "TEX_Fur_Deer_1K_Albedo.png",
    "MAT_Skin_Lizard": "TEX_Skin_Lizard_1K_Albedo.png",
    "MAT_Feather_Junglefowl": "TEX_Feather_Junglefowl_1K_Albedo.png",
    "MAT_Feather_Hornbill": "TEX_Feather_Hornbill_1K_Albedo.png",
    "MAT_Shell_Crab": "TEX_Shell_Crab_1K_Albedo.png",
    "MAT_Wing_Butterfly": "TEX_Wing_Butterfly_1K_Albedo.png",
}

NORMAL_MAP = {name.replace("_Albedo", "_Normal"): name for name in TEXTURE_MAP.values()}

DEFAULT_COLOURS = {
    "MAT_Eye_Dark": (0.025, 0.020, 0.016),
    "MAT_Beak": (0.44, 0.36, 0.22),
    "MAT_Claw": (0.25, 0.21, 0.16),
    "MAT_Antler": (0.52, 0.45, 0.33),
    "MAT_Tongue": (0.52, 0.16, 0.18),
    "MAT_Horn": (0.70, 0.66, 0.54),
    "MAT_Face_Macaque": (0.44, 0.31, 0.24),
    "MAT_Crest_Junglefowl": (0.62, 0.16, 0.10),
}


def material(name, color, roughness=0.72, texture=None, alpha=False,
             normal=None):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    mat.diffuse_color = (*color, 1.0)
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = 0.0
    if texture:
        path = TEX / texture
        if path.exists():
            image = bpy.data.images.load(str(path), check_existing=True)
            tex = nodes.new("ShaderNodeTexImage")
            tex.image = image
            tex.location = (-520, 260)
            links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
            if alpha:
                links.new(tex.outputs["Alpha"], bsdf.inputs["Alpha"])
    else:
        bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    if normal:
        path = TEX / normal
        if path.exists():
            image = bpy.data.images.load(str(path), check_existing=True)
            image.colorspace_settings.name = "Non-Color"
            tex = nodes.new("ShaderNodeTexImage")
            tex.image = image
            tex.location = (-520, -20)
            nrm = nodes.new("ShaderNodeNormalMap")
            nrm.location = (-220, -20)
            nrm.inputs["Strength"].default_value = 0.9
            links.new(tex.outputs["Color"], nrm.inputs["Color"])
            links.new(nrm.outputs["Normal"], bsdf.inputs["Normal"])
    if alpha:
        try:
            mat.surface_render_method = "DITHERED"
        except Exception:
            pass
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
    """Elliptical tube through points, with per-point X/Z radii."""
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
    rx = [r for r in radii]
    return loft(name, points, rx, rx, sides, mat, cap)


def sphere(name, center, radius, mat, scale=(1, 1, 1), segments=10, rings=6):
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
    for i, (p, r) in enumerate(((base, r0), (tip, r1))):
        for k in range(sides):
            a = math.tau * k / sides
            verts.append(tuple(p + side * math.cos(a) * r + up * math.sin(a) * r))
    for k in range(sides):
        faces.append((k, (k + 1) % sides, sides + (k + 1) % sides, sides + k))
    faces.append(tuple(reversed(range(sides))))
    faces.append(tuple(range(sides, sides * 2)))
    return mesh_object(name, verts, faces, mat)


def card(name, center, width, height, yaw, tilt, mat, uv_full=True):
    verts = [(-width * 0.5, 0, 0), (width * 0.5, 0, 0),
             (width * 0.5, 0, height), (-width * 0.5, 0, height)]
    rot = Euler((tilt, 0, yaw), "XYZ").to_matrix()
    verts = [tuple(rot @ Vector(v) + Vector(center)) for v in verts]
    uvs = {0: (0, 0), 1: (1, 0), 2: (1, 1), 3: (0, 1)} if uv_full else None
    return mesh_object(name, verts, [(0, 1, 2, 3)], mat, uvs)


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
    groups = {}
    for name in bone_names:
        groups[name] = obj.vertex_groups.new(name=name)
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
            distances = [(point_segment_distance(p, a, b), name) for name, a, b in segments]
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


# ----------------------------------------------------------------- animation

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
                arm.pose.bones[bone].rotation_euler = Euler(rot, "XYZ")
        for bone, loc in locations.items():
            if bone in arm.pose.bones:
                arm.pose.bones[bone].location = Vector(loc)
        key_all(arm, frame)
    arm.animation_data.action = None
    clear_pose(arm)
    return action


def deg(x):
    return math.radians(x)


def leg_rot(phase):
    return deg(28 * math.sin(phase))


def quadruped_actions(arm, prefix, arms=False, climbing=False):
    names = set(pb.name for pb in arm.pose.bones)
    leg_names = ["LegFL", "LegFR", "LegHL", "LegHR"]
    if arms:
        leg_names = ["ArmL", "ArmR", "LegHL", "LegHR"]

    def leg_key(phase):
        rot = {}
        for i, name in enumerate(leg_names):
            upper = name + "_Upper" if name + "_Upper" in names else name + "_Upper"
            lower = name + "_Lower"
            if upper not in names:
                continue
            s = math.sin(phase + (0 if i % 2 == 0 else math.pi))
            rot[upper] = (deg(26) * s, 0, 0)
            if lower in names:
                rot[lower] = (deg(18) * (0.5 + 0.5 * math.cos(phase + (0 if i % 2 == 0 else math.pi))), 0, 0)
        return rot

    idle = [
        (1, {"Spine": (deg(1), 0, 0), "Head": (0, 0, deg(5)),
             "Tail1": (0, 0, deg(4)), "Tail2": (0, 0, deg(-6))}, {}),
        (31, {"Spine": (deg(-1.2), 0, 0), "Head": (0, deg(3), deg(-6)),
              "Tail1": (0, 0, deg(-4)), "Tail2": (0, 0, deg(7))}, {}),
        (61, {"Spine": (deg(1), 0, 0), "Head": (0, 0, deg(5)),
              "Tail1": (0, 0, deg(4)), "Tail2": (0, 0, deg(-6))}, {}),
    ]
    make_action(arm, "Idle", idle)

    walk = []
    for frame, phase in ((1, 0.0), (7, math.pi * 0.5), (13, math.pi),
                         (19, math.pi * 1.5), (25, math.tau)):
        rot = leg_key(phase)
        rot["Spine"] = (deg(2) * math.sin(phase * 2), 0, deg(2) * math.sin(phase))
        rot["Head"] = (deg(2) * math.sin(phase * 2 + 0.5), 0, deg(3) * math.sin(phase))
        walk.append((frame, rot, {"Root": (0, 0, 0.018 * math.sin(phase * 2))}))
    make_action(arm, "Walk", walk)

    run = []
    for frame, phase in ((1, 0.0), (5, math.pi * 0.5), (9, math.pi),
                         (13, math.pi * 1.5), (17, math.tau)):
        rot = leg_key(phase)
        for name in leg_names:
            upper = name + "_Upper"
            if upper in names:
                rot[upper] = (deg(48) * math.sin(phase + (0 if leg_names.index(name) % 2 == 0 else math.pi)), 0, 0)
        rot["Spine"] = (deg(-8), 0, deg(3) * math.sin(phase))
        rot["Neck"] = (deg(6), 0, 0)
        rot["Head"] = (deg(-4), 0, deg(2) * math.sin(phase))
        rot["Tail1"] = (deg(-12), 0, deg(10) * math.sin(phase))
        run.append((frame, rot, {"Root": (0, 0, 0.05 * abs(math.sin(phase * 2)))}))
    make_action(arm, "Run", run)
    make_action(arm, "Flee", [
        (frame, {**rot, "Neck": (deg(-8), 0, 0)}, loc) for frame, rot, loc in run
    ])

    graze = [
        (1, {"Neck": (deg(34), 0, 0), "Head": (deg(18), 0, 0), "Spine": (deg(2), 0, 0)}, {}),
        (25, {"Neck": (deg(40), 0, 0), "Head": (deg(26), 0, 0), "Spine": (deg(4), 0, 0)}, {}),
        (51, {"Neck": (deg(34), 0, 0), "Head": (deg(18), 0, 0), "Spine": (deg(2), 0, 0)}, {}),
    ]
    make_action(arm, "Graze", graze)
    make_action(arm, "Eat", graze)

    look = [
        (1, {"Head": (0, 0, deg(-24)), "Neck": (0, 0, deg(-8))}, {}),
        (21, {"Head": (deg(-4), deg(6), deg(24)), "Neck": (0, 0, deg(8))}, {}),
        (41, {"Head": (0, 0, deg(-24)), "Neck": (0, 0, deg(-8))}, {}),
    ]
    make_action(arm, "Look", look)

    if climbing:
        climb = [
            (1, {"Spine": (deg(28), 0, 0), "Neck": (deg(-10), 0, 0),
                 "ArmL_Upper": (deg(-70), 0, 0), "ArmR_Upper": (deg(-35), 0, 0),
                 "LegHL_Upper": (deg(45), 0, 0), "LegHR_Upper": (deg(20), 0, 0)}, {}),
            (21, {"Spine": (deg(28), 0, 0), "Neck": (deg(-10), 0, 0),
                  "ArmL_Upper": (deg(-35), 0, 0), "ArmR_Upper": (deg(-70), 0, 0),
                  "LegHL_Upper": (deg(20), 0, 0), "LegHR_Upper": (deg(45), 0, 0)}, {}),
            (41, {"Spine": (deg(28), 0, 0), "Neck": (deg(-10), 0, 0),
                  "ArmL_Upper": (deg(-70), 0, 0), "ArmR_Upper": (deg(-35), 0, 0),
                  "LegHL_Upper": (deg(45), 0, 0), "LegHR_Upper": (deg(20), 0, 0)}, {}),
        ]
        make_action(arm, "Climb", climb)


def bird_actions(arm):
    names = set(pb.name for pb in arm.pose.bones)
    idle = [
        (1, {"Neck": (0, 0, deg(4)), "Head": (0, 0, deg(-3)), "Tail": (0, 0, deg(3))}, {}),
        (31, {"Neck": (0, 0, deg(-5)), "Head": (0, 0, deg(5)), "Tail": (0, 0, deg(-3))}, {}),
        (61, {"Neck": (0, 0, deg(4)), "Head": (0, 0, deg(-3)), "Tail": (0, 0, deg(3))}, {}),
    ]
    make_action(arm, "PerchIdle", idle)
    make_action(arm, "Idle", idle)
    make_action(arm, "Look", [
        (1, {"Head": (0, deg(-10), deg(-28))}, {}),
        (21, {"Head": (0, deg(8), deg(28))}, {}),
        (41, {"Head": (0, deg(-10), deg(-28))}, {}),
    ])
    make_action(arm, "Call", [
        (1, {"Neck": (deg(-18), 0, 0), "Head": (deg(-10), 0, 0), "Beak": (deg(12), 0, 0)}, {}),
        (11, {"Neck": (deg(-22), 0, 0), "Head": (deg(-14), 0, 0), "Beak": (deg(26), 0, 0)}, {}),
        (21, {"Neck": (deg(-18), 0, 0), "Head": (deg(-10), 0, 0), "Beak": (deg(6), 0, 0)}, {}),
    ])
    fly = [
        (1, {"WingL1": (0, deg(42), 0), "WingR1": (0, deg(-42), 0),
             "WingL2": (0, deg(24), 0), "WingR2": (0, deg(-24), 0),
             "Neck": (deg(-8), 0, 0), "Tail": (deg(-6), 0, 0)}, {"Root": (0, 0, 0.02)}),
        (7, {"WingL1": (0, deg(-34), 0), "WingR1": (0, deg(34), 0),
             "WingL2": (0, deg(-14), 0), "WingR2": (0, deg(14), 0),
             "Neck": (deg(-8), 0, 0), "Tail": (deg(-6), 0, 0)}, {"Root": (0, 0, 0.06)}),
        (13, {"WingL1": (0, deg(42), 0), "WingR1": (0, deg(-42), 0),
              "WingL2": (0, deg(24), 0), "WingR2": (0, deg(-24), 0),
              "Neck": (deg(-8), 0, 0), "Tail": (deg(-6), 0, 0)}, {"Root": (0, 0, 0.02)}),
    ]
    make_action(arm, "Fly", fly)
    make_action(arm, "Flap", fly)
    make_action(arm, "Peck", [
        (1, {"Neck": (deg(36), 0, 0), "Head": (deg(24), 0, 0), "Beak": (deg(-10), 0, 0)}, {}),
        (13, {"Neck": (deg(44), 0, 0), "Head": (deg(30), 0, 0), "Beak": (deg(4), 0, 0)}, {}),
        (25, {"Neck": (deg(36), 0, 0), "Head": (deg(24), 0, 0), "Beak": (deg(-10), 0, 0)}, {}),
    ])
    make_action(arm, "Walk", [
        (1, {"LegL": (deg(20), 0, 0), "LegR": (deg(-20), 0, 0)}, {}),
        (13, {"LegL": (deg(-20), 0, 0), "LegR": (deg(20), 0, 0)}, {}),
        (25, {"LegL": (deg(20), 0, 0), "LegR": (deg(-20), 0, 0)}, {}),
    ])
    make_action(arm, "Run", [
        (1, {"LegL": (deg(42), 0, 0), "LegR": (deg(-42), 0, 0),
             "WingL1": (0, deg(12), 0), "WingR1": (0, deg(-12), 0)}, {}),
        (9, {"LegL": (deg(-42), 0, 0), "LegR": (deg(42), 0, 0),
             "WingL1": (0, deg(-12), 0), "WingR1": (0, deg(12), 0)}, {}),
        (17, {"LegL": (deg(42), 0, 0), "LegR": (deg(-42), 0, 0),
              "WingL1": (0, deg(12), 0), "WingR1": (0, deg(-12), 0)}, {}),
    ])


def monitor_actions(arm):
    make_action(arm, "Swim", [
        (1, {"Spine": (0, deg(8), 0), "Tail1": (0, deg(16), 0), "Tail2": (0, deg(-12), 0),
             "LegFL_Upper": (deg(24), 0, 0), "LegHR_Upper": (deg(-24), 0, 0)}, {}),
        (19, {"Spine": (0, deg(-8), 0), "Tail1": (0, deg(-16), 0), "Tail2": (0, deg(12), 0),
              "LegFR_Upper": (deg(24), 0, 0), "LegHL_Upper": (deg(-24), 0, 0)}, {}),
        (37, {"Spine": (0, deg(8), 0), "Tail1": (0, deg(16), 0), "Tail2": (0, deg(-12), 0),
              "LegFL_Upper": (deg(24), 0, 0), "LegHR_Upper": (deg(-24), 0, 0)}, {}),
    ])
    make_action(arm, "TongueFlick", [
        (1, {"Tongue": (0, 0, 0)}, {"Tongue": (0, 0, 0)}),
        (9, {"Tongue": (0, 0, 0)}, {"Tongue": (0, 0.28, 0)}),
        (17, {"Tongue": (0, 0, 0)}, {"Tongue": (0, 0, 0)}),
    ])


def crab_actions(arm):
    legs = [pb.name for pb in arm.pose.bones if pb.name.startswith("Leg")]
    idle = [
        (1, {}, {"Root": (0, 0, 0)}),
        (31, {"Body": (0, 0, deg(2))}, {"Root": (0, 0, 0.006)}),
        (61, {}, {"Root": (0, 0, 0)}),
    ]
    make_action(arm, "Idle", idle)
    scuttle = []
    for frame, phase in ((1, 0.0), (7, math.pi * 0.5), (13, math.pi), (19, math.pi * 1.5), (25, math.tau)):
        rot = {}
        for i, name in enumerate(legs):
            if name.endswith("_Upper"):
                rot[name] = (deg(18) * math.sin(phase + i * 1.7), 0, 0)
        rot["Body"] = (0, 0, deg(3) * math.sin(phase))
        scuttle.append((frame, rot, {"Root": (0, 0, 0.008 * math.sin(phase * 2))}))
    make_action(arm, "Scuttle", scuttle)
    make_action(arm, "Flee", scuttle)
    make_action(arm, "Claw", [
        (1, {"ClawL": (0, 0, deg(10)), "ClawR": (0, 0, deg(-10))}, {}),
        (13, {"ClawL": (0, 0, deg(-24)), "ClawR": (0, 0, deg(24))}, {}),
        (25, {"ClawL": (0, 0, deg(10)), "ClawR": (0, 0, deg(-10))}, {}),
    ])


def butterfly_actions(arm):
    make_action(arm, "Flutter", [
        (1, {"WingL1": (0, deg(58), 0), "WingR1": (0, deg(-58), 0),
             "WingL2": (0, deg(45), 0), "WingR2": (0, deg(-45), 0)}, {}),
        (6, {"WingL1": (0, deg(-30), 0), "WingR1": (0, deg(30), 0),
             "WingL2": (0, deg(-22), 0), "WingR2": (0, deg(22), 0)}, {}),
        (11, {"WingL1": (0, deg(58), 0), "WingR1": (0, deg(-58), 0),
              "WingL2": (0, deg(45), 0), "WingR2": (0, deg(-45), 0)}, {}),
    ])
    make_action(arm, "Rest", [
        (1, {"WingL1": (0, deg(72), 0), "WingR1": (0, deg(-72), 0)}, {}),
        (31, {"WingL1": (0, deg(70), 0), "WingR1": (0, deg(-70), 0)}, {}),
        (61, {"WingL1": (0, deg(72), 0), "WingR1": (0, deg(-72), 0)}, {}),
    ])


# ------------------------------------------------------------- species build

class Creature:
    def __init__(self, spec):
        self.spec = spec
        self.meshes = []
        self.arm = None
        self.mats = {}

    def mat(self, name):
        if name not in self.mats:
            colour = self.spec.get("colours", {}).get(name)
            if colour is None:
                colour = DEFAULT_COLOURS.get(name, (0.4, 0.35, 0.3))
            roughness = 0.42 if name == "MAT_Eye_Dark" else 0.72
            texture = TEXTURE_MAP.get(name)
            normal = NORMAL_MAP.get(texture) if texture else None
            self.mats[name] = material(name, colour, roughness=roughness,
                                       texture=texture,
                                       alpha=(name == "MAT_Wing_Butterfly"),
                                       normal=normal)
        return self.mats[name]

    def add(self, obj, bones, rigid=None):
        self.meshes.append((obj, bones, rigid))
        return obj

    def loft(self, name, points, rx, rz, sides, mat, bones, rigid=None):
        obj = loft(name, points, rx, rz, sides, self.mat(mat))
        return self.add(obj, bones, rigid)

    def tube(self, name, points, radii, sides, mat, bones, rigid=None):
        obj = tube(name, points, radii, sides, self.mat(mat))
        return self.add(obj, bones, rigid)

    def sphere(self, name, center, radius, mat, bones, rigid=None, scale=(1, 1, 1),
               segments=10, rings=6):
        obj = sphere(name, center, radius, self.mat(mat), scale, segments, rings)
        return self.add(obj, bones, rigid)

    def cone(self, name, base, tip, r0, r1, sides, mat, bones, rigid=None):
        obj = cone(name, base, tip, r0, r1, sides, self.mat(mat))
        return self.add(obj, bones, rigid)

    def card(self, name, center, w, h, yaw, tilt, mat, bones, rigid=None):
        obj = card(name, center, w, h, yaw, tilt, self.mat(mat))
        return self.add(obj, bones, rigid)

    def finish_lod(self, lod):
        for obj, bones, rigid in self.meshes:
            obj.name = f"{self.spec['name']}_LOD{lod}_{obj.name}"
            skin(obj, self.arm, bones, rigid)
        self.meshes = []


def quad_bones(spec):
    body_z = spec["body_z"]
    hip = spec["hip_y"]
    shoulder = spec["shoulder_y"]
    head_y = spec["head_y"]
    head_z = spec["head_z"]
    leg_x = spec["leg_x"]
    knee = spec["knee_z"]
    foot = spec["foot_z"]
    bones = [
        {"name": "Root", "head": (0, 0, 0), "tail": (0, 0, 0.2)},
        {"name": "Spine", "head": (0, hip, body_z), "tail": (0, shoulder, body_z + 0.04), "parent": "Root"},
        {"name": "Neck", "head": (0, shoulder, body_z + 0.04), "tail": (0, head_y + 0.14, head_z), "parent": "Spine"},
        {"name": "Head", "head": (0, head_y + 0.14, head_z), "tail": (0, head_y - 0.16, head_z), "parent": "Neck"},
        {"name": "Jaw", "head": (0, head_y - 0.02, head_z - 0.05), "tail": (0, head_y - 0.18, head_z - 0.08), "parent": "Head"},
        {"name": "Tail1", "head": (0, hip, body_z), "tail": (0, hip + spec.get("tail_len", 0.7) * 0.45, body_z + 0.02), "parent": "Spine"},
        {"name": "Tail2", "head": (0, hip + spec.get("tail_len", 0.7) * 0.45, body_z + 0.02),
         "tail": (0, hip + spec.get("tail_len", 0.7), body_z - 0.04), "parent": "Tail1"},
    ]
    for side, sx in (("L", -1), ("R", 1)):
        bones += [
            {"name": f"LegF{side}_Upper", "head": (sx * leg_x, shoulder, body_z - 0.04),
             "tail": (sx * leg_x, shoulder - 0.02, knee), "parent": "Spine"},
            {"name": f"LegF{side}_Lower", "head": (sx * leg_x, shoulder - 0.02, knee),
             "tail": (sx * leg_x, shoulder + 0.01, foot + 0.06), "parent": f"LegF{side}_Upper"},
            {"name": f"LegF{side}_Foot", "head": (sx * leg_x, shoulder + 0.01, foot + 0.06),
             "tail": (sx * leg_x, shoulder - 0.13, foot), "parent": f"LegF{side}_Lower"},
            {"name": f"LegH{side}_Upper", "head": (sx * leg_x, hip, body_z - 0.04),
             "tail": (sx * leg_x, hip + 0.02, knee), "parent": "Spine"},
            {"name": f"LegH{side}_Lower", "head": (sx * leg_x, hip + 0.02, knee),
             "tail": (sx * leg_x, hip - 0.01, foot + 0.06), "parent": f"LegH{side}_Upper"},
            {"name": f"LegH{side}_Foot", "head": (sx * leg_x, hip - 0.01, foot + 0.06),
             "tail": (sx * leg_x, hip + 0.13, foot), "parent": f"LegH{side}_Lower"},
        ]
    for side, sx in (("L", -1), ("R", 1)):
        if spec.get("arms"):
            bones.append({"name": f"Arm{side}_Upper", "head": (sx * spec["arm_x"], shoulder, body_z),
                          "tail": (sx * spec["arm_x"], shoulder - 0.10, body_z - 0.18), "parent": "Spine"})
            bones.append({"name": f"Arm{side}_Lower", "head": (sx * spec["arm_x"], shoulder - 0.10, body_z - 0.18),
                          "tail": (sx * spec["arm_x"], shoulder - 0.18, body_z - 0.34), "parent": f"Arm{side}_Upper"})
            bones.append({"name": f"Arm{side}_Hand", "head": (sx * spec["arm_x"], shoulder - 0.18, body_z - 0.34),
                          "tail": (sx * spec["arm_x"], shoulder - 0.24, body_z - 0.42), "parent": f"Arm{side}_Lower"})
    return bones


def build_quadruped(c, spec, lod):
    detail = (10, 8, 7) if lod == 0 else ((7, 6, 5) if lod == 1 else (5, 4, 4))
    sides, rings, leg_sides = detail
    body_z = spec["body_z"]
    hip, shoulder = spec["hip_y"], spec["shoulder_y"]
    body_mat = spec["body_mat"]
    pts = []
    rx, rz = [], []
    for i in range(rings):
        t = i / (rings - 1)
        y = hip + (shoulder - hip) * t
        pts.append((0, y, body_z + 0.03 * math.sin(math.pi * t)))
        belly = 0.85 + 0.20 * math.sin(math.pi * t)
        rx.append(spec["body_w"] * belly)
        rz.append(spec["body_h"] * belly)
    c.loft(spec["name"] + "_Body", pts, rx, rz, sides, body_mat,
           ["Spine", "Neck"])
    # Neck and head.
    c.loft(spec["name"] + "_Neck",
           [(0, shoulder, body_z + 0.03),
            (0, shoulder + (spec["head_y"] - shoulder) * 0.45, body_z + (spec["head_z"] - body_z) * 0.55),
            (0, spec["head_y"] + 0.12, spec["head_z"] - 0.02)],
           [spec["neck_w"], spec["neck_w"] * 0.9, spec["neck_w"] * 0.8],
           [spec["neck_h"], spec["neck_h"] * 0.9, spec["neck_h"] * 0.8],
           6 if lod == 0 else 5, body_mat, ["Neck", "Head"])
    head_pts = [(0, spec["head_y"] + 0.16, spec["head_z"]),
                (0, spec["head_y"], spec["head_z"] - 0.01),
                (0, spec["head_y"] - spec.get("snout", 0.16), spec["head_z"] - 0.03)]
    c.loft(spec["name"] + "_Head", head_pts,
           [spec["head_w"], spec["head_w"] * 0.95, spec["head_w"] * 0.55],
           [spec["head_h"], spec["head_h"] * 0.9, spec["head_h"] * 0.55],
           7 if lod == 0 else 5, body_mat, ["Head"], rigid="Head")
    # Eyes and ears.
    for sx in (-1, 1):
        c.sphere(spec["name"] + "_Eye", (sx * spec["head_w"] * 0.62,
                                         spec["head_y"] - spec.get("snout", 0.16) * 0.45,
                                         spec["head_z"] + spec["head_h"] * 0.22),
                 spec.get("eye", 0.035), "MAT_Eye_Dark", ["Head"], rigid="Head",
                 segments=7, rings=4)
    if spec.get("round_ears"):
        for sx in (-1, 1):
            c.sphere(spec["name"] + "_Ear", (sx * spec["head_w"] * 0.78,
                                             spec["head_y"] + 0.01,
                                             spec["head_z"] + spec["head_h"] * 0.38),
                     spec["head_w"] * 0.42, body_mat, ["Head"], rigid="Head",
                     scale=(0.45, 0.75, 1.0), segments=7, rings=5)
    else:
        for sx in (-1, 1):
            c.cone(spec["name"] + "_Ear", (sx * spec["head_w"] * 0.62, spec["head_y"] + 0.02, spec["head_z"] + spec["head_h"] * 0.45),
                   (sx * spec["head_w"] * 0.95, spec["head_y"] + 0.05, spec["head_z"] + spec["head_h"] * 0.85),
                   spec["head_w"] * 0.22, 0.01, 5, body_mat, ["Head"], rigid="Head")
    if spec.get("face_patch"):
        c.sphere(spec["name"] + "_Face", (0, spec["head_y"] - spec.get("snout", 0.16) * 0.82,
                                          spec["head_z"] - spec["head_h"] * 0.08),
                 spec["head_w"] * 0.66, "MAT_Face_Macaque", ["Head"], rigid="Head",
                 scale=(0.82, 0.42, 0.72), segments=8, rings=5)
        c.sphere(spec["name"] + "_Toque", (0, spec["head_y"] + 0.03,
                                           spec["head_z"] + spec["head_h"] * 0.78),
                 spec["head_w"] * 0.82, body_mat, ["Head"], rigid="Head",
                 scale=(1.0, 0.92, 0.46), segments=8, rings=5)
    if spec.get("snout_disc"):
        c.sphere(spec["name"] + "_Snout", (0, spec["head_y"] - spec.get("snout", 0.18),
                                           spec["head_z"] - spec["head_h"] * 0.28),
                 spec["head_w"] * 0.42, "MAT_Face_Macaque", ["Head"], rigid="Head",
                 scale=(1.0, 0.38, 0.85), segments=7, rings=5)
    # Legs and feet.
    for side, sx in (("L", -1), ("R", 1)):
        for prefix, y in (("F", shoulder), ("H", hip)):
            c.tube(spec["name"] + f"_Leg{prefix}{side}",
                   [(sx * spec["leg_x"], y, body_z - 0.02),
                    (sx * spec["leg_x"], y - 0.02, spec["knee_z"]),
                    (sx * spec["leg_x"], y + 0.01, spec["foot_z"] + 0.06)],
                   [spec["leg_r"], spec["leg_r"] * 0.72, spec["leg_r"] * 0.55],
                   leg_sides, body_mat, [f"Leg{prefix}{side}_Upper", f"Leg{prefix}{side}_Lower"])
            c.tube(spec["name"] + f"_Foot{prefix}{side}",
                   [(sx * spec["leg_x"], y + 0.01, spec["foot_z"] + 0.06),
                    (sx * spec["leg_x"], y - 0.13, spec["foot_z"])],
                   [spec["leg_r"] * 0.62, spec["leg_r"] * 0.48],
                   leg_sides, "MAT_Claw", [f"Leg{prefix}{side}_Foot"], rigid=f"Leg{prefix}{side}_Foot")
    # Tail.
    c.tube(spec["name"] + "_Tail",
           [(0, hip, body_z), (0, hip + spec.get("tail_len", 0.7) * 0.5, body_z + 0.02),
            (0, hip + spec.get("tail_len", 0.7), body_z - 0.04)],
           [spec.get("tail_r", 0.05), spec.get("tail_r", 0.05) * 0.7, 0.015],
           5 if lod == 0 else 4, body_mat, ["Tail1", "Tail2"])

    if spec.get("arms"):
        for side, sx in (("L", -1), ("R", 1)):
            c.tube(spec["name"] + f"_Arm{side}",
                   [(sx * spec["arm_x"], shoulder, body_z),
                    (sx * spec["arm_x"], shoulder - 0.10, body_z - 0.18),
                    (sx * spec["arm_x"], shoulder - 0.18, body_z - 0.34)],
                   [spec["arm_r"], spec["arm_r"] * 0.8, spec["arm_r"] * 0.6],
                   leg_sides, body_mat, [f"Arm{side}_Upper", f"Arm{side}_Lower"])
            c.sphere(spec["name"] + f"_Hand{side}",
                     (sx * spec["arm_x"], shoulder - 0.22, body_z - 0.38),
                     0.055, body_mat, [f"Arm{side}_Hand"], rigid=f"Arm{side}_Hand",
                     segments=6, rings=4)

    if spec.get("tusks"):
        for sx in (-1, 1):
            c.cone(spec["name"] + "_Tusk",
                   (sx * spec["head_w"] * 0.45, spec["head_y"] - 0.12, spec["head_z"] - 0.08),
                   (sx * spec["head_w"] * 0.65, spec["head_y"] - 0.22, spec["head_z"] + 0.12),
                   0.028, 0.008, 5, "MAT_Horn", ["Head"], rigid="Head")
    if spec.get("antlers"):
        for sx in (-1, 1):
            base = (sx * spec["head_w"] * 0.35, spec["head_y"] + 0.02, spec["head_z"] + spec["head_h"] * 0.55)
            mid = (sx * spec["head_w"] * 0.55, spec["head_y"] + 0.02, spec["head_z"] + spec["head_h"] * 1.15)
            tip = (sx * spec["head_w"] * 0.75, spec["head_y"] - 0.06, spec["head_z"] + spec["head_h"] * 1.65)
            c.tube(spec["name"] + "_Antler", [base, mid, tip],
                   [0.035, 0.022, 0.008], 5, "MAT_Antler", ["Head"], rigid="Head")
            c.tube(spec["name"] + "_AntlerTine", [mid, (sx * spec["head_w"] * 1.05,
                                                       spec["head_y"] + 0.10,
                                                       spec["head_z"] + spec["head_h"] * 1.35)],
                   [0.018, 0.006], 4, "MAT_Antler", ["Head"], rigid="Head")
    if spec.get("horns"):
        # Short, backward-curving goat horns rather than deer antlers.
        for sx in (-1, 1):
            base = (sx * spec["head_w"] * 0.42, spec["head_y"] + 0.01,
                    spec["head_z"] + spec["head_h"] * 0.55)
            mid = (sx * spec["head_w"] * 0.55, spec["head_y"] + 0.10,
                   spec["head_z"] + spec["head_h"] * 1.05)
            tip = (sx * spec["head_w"] * 0.48, spec["head_y"] + 0.24,
                   spec["head_z"] + spec["head_h"] * 1.30)
            c.tube(spec["name"] + "_Horn", [base, mid, tip],
                   [0.030, 0.020, 0.007], 5, "MAT_Horn", ["Head"], rigid="Head")
    if spec.get("mane"):
        hump = spec["body_h"] * 0.18
        c.sphere(spec["name"] + "_ShoulderHump",
                 (0, shoulder + 0.06, body_z + spec["body_h"] * 0.62),
                 spec["body_h"] * 0.72, body_mat, ["Spine"], rigid="Spine",
                 scale=(0.75, 1.15, 0.65), segments=8, rings=5)
        for i in range(11 if lod == 0 else 5):
            y = shoulder + (hip - shoulder) * (i / 10)
            height = spec["body_h"] * (1.10 + 0.18 * math.sin(math.pi * i / 10))
            c.cone(spec["name"] + "_Mane", (0, y, body_z + spec["body_h"] * 0.72 + hump * 0.3),
                   (0, y + 0.10, body_z + height),
                   0.055, 0.004, 4, "MAT_Fur_Boar", ["Spine"], rigid="Spine")
    if spec.get("spots"):
        pass  # texture handles deer spotting


def build_monitor(c, spec, lod):
    sides = 10 if lod == 0 else (7 if lod == 1 else 5)
    body_z = spec["body_z"]
    pts = [(0, spec["hip_y"] + i * (spec["shoulder_y"] - spec["hip_y"]) / 7, body_z)
           for i in range(8)]
    rx = [spec["body_w"] * (0.55 + 0.45 * math.sin(math.pi * i / 7)) for i in range(8)]
    rz = [spec["body_h"] * (0.55 + 0.45 * math.sin(math.pi * i / 7)) for i in range(8)]
    c.loft(spec["name"] + "_Body", pts, rx, rz, sides, "MAT_Skin_Lizard", ["Spine", "Neck"])
    c.loft(spec["name"] + "_Neck",
           [(0, spec["shoulder_y"], body_z), (0, spec["head_y"] + 0.12, body_z + 0.03)],
           [spec["neck_w"], spec["neck_w"] * 0.8], [spec["neck_h"], spec["neck_h"] * 0.8],
           6, "MAT_Skin_Lizard", ["Neck", "Head"])
    c.loft(spec["name"] + "_Head",
           [(0, spec["head_y"] + 0.14, body_z + 0.03), (0, spec["head_y"], body_z + 0.02),
            (0, spec["head_y"] - 0.16, body_z - 0.01)],
           [spec["head_w"], spec["head_w"] * 0.9, spec["head_w"] * 0.55],
           [spec["head_h"], spec["head_h"] * 0.8, spec["head_h"] * 0.45],
           7 if lod == 0 else 5, "MAT_Skin_Lizard", ["Head"], rigid="Head")
    for sx in (-1, 1):
        c.sphere(spec["name"] + "_Eye", (sx * spec["head_w"] * 0.55,
                                         spec["head_y"] - 0.1, body_z + spec["head_h"] * 0.35),
                 0.024, "MAT_Eye_Dark", ["Head"], rigid="Head", segments=6, rings=4)
    # Forked tongue, driven by its own bone.
    c.tube(spec["name"] + "_Tongue", [(0, spec["head_y"] - 0.14, body_z - 0.02),
                                      (0, spec["head_y"] - 0.36, body_z - 0.02)],
           [0.008, 0.004], 4, "MAT_Tongue", ["Tongue"], rigid="Tongue")
    for sx in (-1, 1):
        c.tube(spec["name"] + "_TongueFork",
               [(0, spec["head_y"] - 0.36, body_z - 0.02),
                (sx * 0.03, spec["head_y"] - 0.43, body_z - 0.02)],
               [0.004, 0.002], 3, "MAT_Tongue", ["Tongue"], rigid="Tongue")
    # Splayed legs.
    for side, sx in (("L", -1), ("R", 1)):
        for prefix, y in (("F", spec["shoulder_y"]), ("H", spec["hip_y"])):
            c.tube(spec["name"] + f"_Leg{prefix}{side}",
                   [(sx * spec["leg_x"], y, body_z),
                    (sx * (spec["leg_x"] + 0.14), y + 0.02, body_z * 0.55),
                    (sx * (spec["leg_x"] + 0.22), y - 0.02, 0.01)],
                   [spec["leg_r"], spec["leg_r"] * 0.7, spec["leg_r"] * 0.45],
                   5, "MAT_Skin_Lizard", [f"Leg{prefix}{side}_Upper", f"Leg{prefix}{side}_Lower"])
            c.tube(spec["name"] + f"_Foot{prefix}{side}",
                   [(sx * (spec["leg_x"] + 0.22), y - 0.02, 0.01),
                    (sx * (spec["leg_x"] + 0.18), y - 0.16, 0.005)],
                   [0.03, 0.02], 4, "MAT_Claw", [f"Leg{prefix}{side}_Foot"], rigid=f"Leg{prefix}{side}_Foot")
    # Long tail.
    c.tube(spec["name"] + "_Tail",
           [(0, spec["hip_y"], body_z), (0, spec["hip_y"] + 0.45, body_z - 0.01),
            (0, spec["hip_y"] + 0.95, body_z - 0.05), (0, spec["hip_y"] + 1.5, body_z - 0.02)],
           [0.09, 0.07, 0.045, 0.01], 6 if lod == 0 else 4,
           "MAT_Skin_Lizard", ["Tail1", "Tail2", "Tail3"])


def build_bird(c, spec, lod):
    sides = 8 if lod == 0 else (6 if lod == 1 else 5)
    body_mat = spec["body_mat"]
    c.loft(spec["name"] + "_Body",
           [(0, 0.18, spec["body_z"]), (0, 0.05, spec["body_z"] + 0.04),
            (0, -0.12, spec["body_z"] + 0.02), (0, -0.18, spec["body_z"] - 0.02)],
           [spec["body_w"] * 0.55, spec["body_w"], spec["body_w"] * 0.9, spec["body_w"] * 0.6],
           [spec["body_h"] * 0.6, spec["body_h"], spec["body_h"] * 0.92, spec["body_h"] * 0.6],
           sides, body_mat, ["Body", "Neck"])
    c.loft(spec["name"] + "_Neck",
           [(0, -0.16, spec["body_z"] + 0.02), (0, -0.22, spec["head_z"] - 0.04)],
           [spec["neck_w"], spec["neck_w"] * 0.8], [spec["neck_w"], spec["neck_w"] * 0.8],
           6, body_mat, ["Neck", "Head"])
    c.sphere(spec["name"] + "_Head", (0, -0.26, spec["head_z"]), spec["head_r"],
             body_mat, ["Head"], rigid="Head", scale=(1.0, 1.15, 1.0),
             segments=8, rings=5)
    c.cone(spec["name"] + "_Beak", (0, -0.30, spec["head_z"] + 0.01),
           (0, -0.30 - spec["beak_len"], spec["head_z"] - 0.02),
           spec["beak_r"], 0.008, 5, "MAT_Beak", ["Head"], rigid="Head")
    for sx in (-1, 1):
        c.sphere(spec["name"] + "_Eye", (sx * spec["head_r"] * 0.55, -0.33, spec["head_z"] + 0.04),
                 0.018, "MAT_Eye_Dark", ["Head"], rigid="Head", segments=6, rings=4)
    if spec.get("comb"):
        for i in range(3):
            y = -0.29 + i * 0.035
            c.cone(spec["name"] + "_Comb", (0, y, spec["head_z"] + 0.05),
                   (0, y - 0.01, spec["head_z"] + 0.10 + 0.018 * (i % 2)),
                   0.022, 0.004, 4, "MAT_Crest_Junglefowl", ["Head"], rigid="Head")
        c.sphere(spec["name"] + "_Wattle", (0, -0.32, spec["head_z"] - 0.055),
                 0.018, "MAT_Crest_Junglefowl", ["Head"], rigid="Head",
                 scale=(0.7, 0.8, 1.2), segments=5, rings=4)
    if spec.get("casque"):
        c.cone(spec["name"] + "_Casque", (0, -0.29, spec["head_z"] + 0.035),
               (0, -0.38, spec["head_z"] + 0.055),
               spec["beak_r"] * 0.8, 0.006, 5, "MAT_Horn", ["Head"], rigid="Head")
    # Folded wings lie along the body as vertical side panels. A second,
    # slightly offset panel gives the folded wing volume without more bones.
    for side, sx in (("L", -1), ("R", 1)):
        c.card(spec["name"] + f"_Wing{side}",
               (sx * spec["body_w"] * 0.68, -0.04, spec["body_z"] + 0.02),
               spec["wing_w"], spec["wing_h"],
               deg(90), deg(0), body_mat, [f"Wing{side}1", f"Wing{side}2"])
        c.card(spec["name"] + f"_WingTip{side}",
               (sx * spec["body_w"] * 0.72, 0.12, spec["body_z"] - 0.01),
               spec["wing_w"] * 0.55, spec["wing_h"] * 0.72,
               deg(90), deg(-6), body_mat, [f"Wing{side}2"], rigid=f"Wing{side}2")
    # Tail fan: width across X, length sloping back along +Y.
    c.card(spec["name"] + "_Tail", (0, 0.16, spec["body_z"] + 0.03),
           spec["tail_w"], spec["tail_len"], deg(0), deg(-72),
           body_mat, ["Tail"])
    c.card(spec["name"] + "_TailMid", (0, 0.17, spec["body_z"] + 0.02),
           spec["tail_w"] * 0.8, spec["tail_len"] * 0.8, deg(0), deg(-64),
           body_mat, ["Tail"])
    # Legs.
    for side, sx in (("L", -1), ("R", 1)):
        c.tube(spec["name"] + f"_Leg{side}",
               [(sx * spec["leg_x"], 0.0, spec["body_z"] - 0.04),
                (sx * spec["leg_x"], 0.0, spec["foot_z"] + 0.10),
                (sx * spec["leg_x"], 0.0, spec["foot_z"])],
               [spec["leg_r"], spec["leg_r"] * 0.75, spec["leg_r"] * 0.55],
               5, "MAT_Claw", [f"Leg{side}"], rigid=f"Leg{side}")
        c.tube(spec["name"] + f"_Foot{side}",
               [(sx * spec["leg_x"], 0.0, spec["foot_z"]),
                (sx * spec["leg_x"], -0.10, spec["foot_z"])],
               [spec["leg_r"] * 0.55, 0.008], 4, "MAT_Claw", [f"Leg{side}"], rigid=f"Leg{side}")


def build_crab(c, spec, lod):
    sides = 9 if lod == 0 else (6 if lod == 1 else 5)
    c.loft(spec["name"] + "_Carapace",
           [(0, -0.10, 0.12), (0, 0, 0.16), (0, 0.10, 0.12)],
           [spec["body_w"] * 0.55, spec["body_w"], spec["body_w"] * 0.65],
           [0.03, 0.06, 0.03], sides, "MAT_Shell_Crab", ["Body"], rigid="Body")
    for sx in (-1, 1):
        c.sphere(spec["name"] + "_EyeStalk", (sx * 0.06, -0.10, 0.22), 0.02,
                 "MAT_Shell_Crab", ["EyeL" if sx < 0 else "EyeR"],
                 rigid="EyeL" if sx < 0 else "EyeR", segments=5, rings=4)
    for side, sx in (("L", -1), ("R", 1)):
        for i in range(4):
            y = -0.08 + i * 0.06
            c.tube(spec["name"] + f"_Leg{side}{i}",
                   [(sx * spec["body_w"] * 0.6, y, 0.13),
                    (sx * (spec["body_w"] + 0.12), y - 0.02, 0.10),
                    (sx * (spec["body_w"] + 0.22), y - 0.05, 0.01)],
                   [0.022, 0.016, 0.008], 4, "MAT_Shell_Crab",
                   [f"Leg{side}{i}_Upper", f"Leg{side}{i}_Lower"])
        # Claw.
        c.tube(spec["name"] + f"_Claw{side}",
               [(sx * spec["body_w"] * 0.7, -0.06, 0.14),
                (sx * (spec["body_w"] + 0.14), -0.14, 0.13)],
               [0.035, 0.025], 5, "MAT_Shell_Crab", [f"Claw{side}"], rigid=f"Claw{side}")
        c.sphere(spec["name"] + f"_ClawTip{side}",
                 (sx * (spec["body_w"] + 0.19), -0.17, 0.13), 0.045,
                 "MAT_Shell_Crab", [f"Claw{side}"], rigid=f"Claw{side}",
                 scale=(1.2, 1.0, 0.7), segments=6, rings=4)


def build_butterfly(c, spec, lod):
    sides = 5 if lod == 0 else (4 if lod == 1 else 3)
    c.tube(spec["name"] + "_Body", [(0, 0.05, 0.10), (0, -0.05, 0.10)],
           [0.012, 0.008], sides, "MAT_Eye_Dark", ["Body"], rigid="Body")
    for i, sx in enumerate((-1, 1)):
        side = "L" if sx < 0 else "R"
        # Fore and hind wing cards, textured by the butterfly atlas.
        c.card(spec["name"] + f"_ForeWing{side}",
               (sx * 0.02, 0.0, 0.105), 0.11, 0.08,
               deg(90) if sx < 0 else deg(-90), deg(-88),
               "MAT_Wing_Butterfly", [f"Wing{side}1"], rigid=f"Wing{side}1")
        if lod < 2:
            c.card(spec["name"] + f"_HindWing{side}",
                   (sx * 0.02, 0.04, 0.102), 0.085, 0.065,
                   deg(90) if sx < 0 else deg(-90), deg(-88),
                   "MAT_Wing_Butterfly", [f"Wing{side}2"], rigid=f"Wing{side}2")
        if lod == 0:
            c.tube(spec["name"] + f"_Antenna{side}",
                   [(sx * 0.01, -0.04, 0.11), (sx * 0.05, -0.10, 0.15)],
                   [0.003, 0.001], 3, "MAT_Eye_Dark", ["Body"], rigid="Body")


# --------------------------------------------------------------- definitions

SPECS = [
    {
        "name": "ANI_ToqueMacaque_A", "kind": "quad", "scientific_name": "Macaca sinica",
        "common_names": "Toque macaque; rilewa", "origin": "Sri Lanka",
        "habitat": "canopy of lowland and montane wet forest",
        "body_z": 0.52, "hip_y": 0.28, "shoulder_y": -0.26, "head_y": -0.48,
        "head_z": 0.68, "leg_x": 0.16, "arm_x": 0.19, "knee_z": 0.30, "foot_z": 0.04,
        "body_w": 0.18, "body_h": 0.18, "head_w": 0.095, "head_h": 0.10,
        "neck_w": 0.075, "neck_h": 0.075, "leg_r": 0.052, "arm_r": 0.045,
        "tail_len": 1.05, "tail_r": 0.032, "eye": 0.017, "arms": True,
        "face_patch": True, "round_ears": True, "snout": 0.10,
        "body_mat": "MAT_Fur_Macaque", "colours": {"MAT_Fur_Macaque": (0.30, 0.22, 0.14)},
        "animations": ["Idle", "Walk", "Run", "Look", "Eat", "Flee", "Climb"],
        "provenance": "Original LAST SIGNAL procedural interpretation of Macaca sinica; not a scan",
    },
    {
        "name": "ANI_WildBoar_A", "kind": "quad", "scientific_name": "Sus scrofa",
        "common_names": "Wild boar; wild pig", "origin": "Eurasia; introduced across Sri Lanka",
        "habitat": "forest floor, scrub and village margins",
        "body_z": 0.54, "hip_y": 0.42, "shoulder_y": -0.38, "head_y": -0.70,
        "head_z": 0.60, "leg_x": 0.22, "knee_z": 0.27, "foot_z": 0.05,
        "body_w": 0.30, "body_h": 0.30, "head_w": 0.15, "head_h": 0.16,
        "neck_w": 0.16, "neck_h": 0.16, "leg_r": 0.082, "tail_len": 0.40,
        "tail_r": 0.032, "eye": 0.018, "tusks": True, "mane": True, "snout": 0.18,
        "snout_disc": True,
        "body_mat": "MAT_Fur_Boar", "colours": {"MAT_Fur_Boar": (0.19, 0.16, 0.13)},
        "animations": ["Idle", "Walk", "Run", "Graze", "Flee"],
        "provenance": "Original LAST SIGNAL procedural interpretation of Sus scrofa; not a scan",
    },
    {
        "name": "ANI_AxisDeer_A", "kind": "quad", "scientific_name": "Axis axis",
        "common_names": "Chital; spotted deer", "origin": "Indian subcontinent; introduced to Sri Lanka",
        "habitat": "forest edge, grassland and riverine clearings",
        "body_z": 0.76, "hip_y": 0.46, "shoulder_y": -0.40, "head_y": -0.64,
        "head_z": 1.00, "leg_x": 0.20, "knee_z": 0.38, "foot_z": 0.05,
        "body_w": 0.23, "body_h": 0.24, "head_w": 0.098, "head_h": 0.115,
        "neck_w": 0.085, "neck_h": 0.10, "leg_r": 0.055, "tail_len": 0.38,
        "tail_r": 0.03, "eye": 0.019, "antlers": True, "snout": 0.15,
        "body_mat": "MAT_Fur_Deer", "colours": {"MAT_Fur_Deer": (0.48, 0.31, 0.19)},
        "animations": ["Idle", "Walk", "Run", "Graze", "Look", "Flee"],
        "provenance": "Original LAST SIGNAL procedural interpretation of Axis axis; not a scan",
    },
    {
        "name": "ANI_MonitorLizard_A", "kind": "monitor", "scientific_name": "Varanus salvator",
        "common_names": "Water monitor; kabaragoya", "origin": "South and Southeast Asia",
        "habitat": "stream banks, mangrove and forest floor",
        "body_z": 0.16, "hip_y": 0.55, "shoulder_y": -0.45, "head_y": -0.95,
        "head_z": 0.22, "leg_x": 0.16, "knee_z": 0.10, "foot_z": 0.01,
        "body_w": 0.11, "body_h": 0.09, "head_w": 0.075, "head_h": 0.055,
        "neck_w": 0.07, "neck_h": 0.06, "leg_r": 0.035,
        "body_mat": "MAT_Skin_Lizard", "colours": {"MAT_Skin_Lizard": (0.17, 0.20, 0.12)},
        "animations": ["Idle", "Walk", "Run", "Swim", "TongueFlick", "Flee"],
        "provenance": "Original LAST SIGNAL procedural interpretation of Varanus salvator; not a scan",
    },
    {
        "name": "ANI_Junglefowl_A", "kind": "bird", "scientific_name": "Gallus lafayettii",
        "common_names": "Sri Lanka junglefowl", "origin": "Sri Lanka",
        "habitat": "forest floor and scrub",
        "body_z": 0.27, "head_z": 0.45, "body_w": 0.12, "body_h": 0.15,
        "head_r": 0.055, "neck_w": 0.045, "beak_len": 0.055, "beak_r": 0.018,
        "wing_w": 0.22, "wing_h": 0.15, "tail_w": 0.12, "tail_len": 0.30,
        "leg_x": 0.05, "foot_z": 0.02, "leg_r": 0.014, "comb": True,
        "body_mat": "MAT_Feather_Junglefowl", "colours": {"MAT_Feather_Junglefowl": (0.33, 0.18, 0.11)},
        "animations": ["Idle", "Walk", "Run", "Peck", "Flap", "Call"],
        "provenance": "Original LAST SIGNAL procedural interpretation of Gallus lafayettii; not a scan",
    },
    {
        "name": "ANI_GreyHornbill_A", "kind": "bird", "scientific_name": "Ocyceros gingalensis",
        "common_names": "Sri Lanka grey hornbill", "origin": "Sri Lanka",
        "habitat": "canopy of dry and wet forest",
        "body_z": 0.29, "head_z": 0.44, "body_w": 0.095, "body_h": 0.13,
        "head_r": 0.05, "neck_w": 0.04, "beak_len": 0.11, "beak_r": 0.022,
        "wing_w": 0.26, "wing_h": 0.16, "tail_w": 0.10, "tail_len": 0.28,
        "leg_x": 0.045, "foot_z": 0.02, "leg_r": 0.012, "casque": True,
        "body_mat": "MAT_Feather_Hornbill", "colours": {"MAT_Feather_Hornbill": (0.38, 0.37, 0.34)},
        "animations": ["PerchIdle", "Look", "Call", "Fly"],
        "provenance": "Original LAST SIGNAL procedural interpretation of Ocyceros gingalensis; not a scan",
    },
    {
        "name": "ANI_LandCrab_A", "kind": "crab", "scientific_name": "Cardisoma carnifex",
        "common_names": "Land crab", "origin": "Indo-Pacific",
        "habitat": "beach fringe, mangrove and damp forest floor",
        "body_w": 0.16, "body_h": 0.06,
        "body_mat": "MAT_Shell_Crab", "colours": {"MAT_Shell_Crab": (0.55, 0.25, 0.14)},
        "animations": ["Idle", "Scuttle", "Claw", "Flee"],
        "provenance": "Original LAST SIGNAL procedural interpretation of Cardisoma carnifex; not a scan",
    },
    {
        "name": "ANI_BirdwingButterfly_A", "kind": "butterfly", "scientific_name": "Troides darsius",
        "common_names": "Sri Lanka birdwing", "origin": "Sri Lanka",
        "habitat": "flowering forest edges and gardens",
        "body_mat": "MAT_Wing_Butterfly", "colours": {"MAT_Wing_Butterfly": (0.75, 0.58, 0.25)},
        "animations": ["Flutter", "Rest"],
        "provenance": "Original LAST SIGNAL procedural interpretation of Troides darsius; not a scan",
    },
]


def bone_spec_for(spec):
    kind = spec["kind"]
    if kind == "quad":
        bones = quad_bones(spec)
        return bones
    if kind == "monitor":
        bones = quad_bones(spec)
        # Add a third tail bone and a tongue.
        tail2 = next(b for b in bones if b["name"] == "Tail2")
        bones.append({"name": "Tail3", "head": tail2["tail"],
                      "tail": (0, spec["hip_y"] + 2.0, spec["body_z"] - 0.02),
                      "parent": "Tail2"})
        bones.append({"name": "Tongue", "head": (0, spec["head_y"] - 0.12, spec["body_z"] - 0.02),
                      "tail": (0, spec["head_y"] - 0.42, spec["body_z"] - 0.02),
                      "parent": "Head"})
        return bones
    if kind == "bird":
        bones = [
            {"name": "Root", "head": (0, 0, 0), "tail": (0, 0, 0.12)},
            {"name": "Body", "head": (0, 0.18, spec["body_z"]), "tail": (0, -0.16, spec["body_z"] + 0.02), "parent": "Root"},
            {"name": "Neck", "head": (0, -0.16, spec["body_z"] + 0.02), "tail": (0, -0.22, spec["head_z"] - 0.04), "parent": "Body"},
            {"name": "Head", "head": (0, -0.22, spec["head_z"] - 0.04), "tail": (0, -0.30, spec["head_z"]), "parent": "Neck"},
            {"name": "Beak", "head": (0, -0.30, spec["head_z"] + 0.01), "tail": (0, -0.30 - spec["beak_len"], spec["head_z"] - 0.02), "parent": "Head"},
            {"name": "Tail", "head": (0, 0.18, spec["body_z"] + 0.03), "tail": (0, 0.18 + spec["tail_len"], spec["body_z"] - 0.02), "parent": "Body"},
        ]
        for side, sx in (("L", -1), ("R", 1)):
            bones += [
                {"name": f"Wing{side}1", "head": (sx * spec["body_w"] * 0.55, -0.06, spec["body_z"] + 0.06),
                 "tail": (sx * (spec["body_w"] * 0.55 + spec["wing_w"] * 0.55), -0.04, spec["body_z"] + 0.05), "parent": "Body"},
                {"name": f"Wing{side}2", "head": (sx * (spec["body_w"] * 0.55 + spec["wing_w"] * 0.55), -0.04, spec["body_z"] + 0.05),
                 "tail": (sx * (spec["body_w"] * 0.55 + spec["wing_w"]), -0.02, spec["body_z"] + 0.02), "parent": f"Wing{side}1"},
                {"name": f"Leg{side}", "head": (sx * spec["leg_x"], 0.0, spec["body_z"] - 0.02),
                 "tail": (sx * spec["leg_x"], 0.0, spec["foot_z"]), "parent": "Body"},
            ]
        return bones
    if kind == "crab":
        bones = [
            {"name": "Root", "head": (0, 0, 0), "tail": (0, 0, 0.08)},
            {"name": "Body", "head": (0, 0, 0.12), "tail": (0, 0, 0.17), "parent": "Root"},
        ]
        for side, sx in (("L", -1), ("R", 1)):
            for i in range(4):
                y = -0.08 + i * 0.06
                bones += [
                    {"name": f"Leg{side}{i}_Upper", "head": (sx * spec["body_w"] * 0.6, y, 0.13),
                     "tail": (sx * (spec["body_w"] + 0.12), y - 0.02, 0.08), "parent": "Body"},
                    {"name": f"Leg{side}{i}_Lower", "head": (sx * (spec["body_w"] + 0.12), y - 0.02, 0.08),
                     "tail": (sx * (spec["body_w"] + 0.22), y - 0.05, 0.01), "parent": f"Leg{side}{i}_Upper"},
                ]
            bones += [
                {"name": f"Claw{side}", "head": (sx * spec["body_w"] * 0.7, -0.06, 0.14),
                 "tail": (sx * (spec["body_w"] + 0.16), -0.16, 0.13), "parent": "Body"},
                {"name": f"Eye{'L' if sx < 0 else 'R'}", "head": (sx * 0.05, -0.10, 0.17),
                 "tail": (sx * 0.06, -0.10, 0.24), "parent": "Body"},
            ]
        return bones
    if kind == "butterfly":
        return [
            {"name": "Root", "head": (0, 0, 0), "tail": (0, 0, 0.08)},
            {"name": "Body", "head": (0, -0.05, 0.10), "tail": (0, 0.05, 0.10), "parent": "Root"},
            {"name": "WingL1", "head": (0, 0, 0.10), "tail": (-0.11, -0.01, 0.10), "parent": "Body"},
            {"name": "WingL2", "head": (0, 0.04, 0.10), "tail": (-0.085, 0.05, 0.10), "parent": "Body"},
            {"name": "WingR1", "head": (0, 0, 0.10), "tail": (0.11, -0.01, 0.10), "parent": "Body"},
            {"name": "WingR2", "head": (0, 0.04, 0.10), "tail": (0.085, 0.05, 0.10), "parent": "Body"},
        ]
    raise ValueError(kind)


def build_lod(c, spec, lod):
    kind = spec["kind"]
    if kind == "quad":
        build_quadruped(c, spec, lod)
    elif kind == "monitor":
        build_monitor(c, spec, lod)
    elif kind == "bird":
        build_bird(c, spec, lod)
    elif kind == "crab":
        build_crab(c, spec, lod)
    elif kind == "butterfly":
        build_butterfly(c, spec, lod)
    c.finish_lod(lod)


def stats_for_meshes(prefix):
    tris, xs, ys, zs = 0, [], [], []
    for obj in bpy.context.scene.objects:
        if obj.type != "MESH" or not obj.name.startswith(prefix):
            continue
        for poly in obj.data.polygons:
            tris += max(0, len(poly.vertices) - 2)
        for v in obj.data.vertices:
            co = obj.matrix_world @ v.co
            xs.append(co.x)
            ys.append(co.y)
            zs.append(co.z)
    if not xs:
        return 0, 0, 0, 0
    return tris, max(xs) - min(xs), max(ys) - min(ys), max(zs) - min(zs)


def export_fbx(path, spec):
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


def preview(spec, path):
    scene = bpy.context.scene
    # Hide LOD1/2 in the render.
    for obj in scene.objects:
        if obj.type == "MESH" and not "_LOD0" in obj.name:
            obj.hide_render = True
    ground = material("PreviewGround", (0.24, 0.25, 0.19), roughness=0.95)
    mesh_object("PreviewGround", [(-5, -5, 0), (5, -5, 0), (5, 5, 0), (-5, 5, 0)],
                [(0, 1, 2, 3)], ground)
    sun_data = bpy.data.lights.new("Sun", "SUN")
    sun_data.energy = 3.0
    sun = bpy.data.objects.new("Sun", sun_data)
    bpy.context.collection.objects.link(sun)
    sun.rotation_euler = (deg(48), 0, deg(-35))
    fill_data = bpy.data.lights.new("Fill", "AREA")
    fill_data.energy = 250
    fill_data.size = 4
    fill = bpy.data.objects.new("Fill", fill_data)
    bpy.context.collection.objects.link(fill)
    fill.location = (-2.5, -2.5, 2.5)
    fill.rotation_euler = (deg(55), 0, deg(-135))
    cam_data = bpy.data.cameras.new("Camera")
    cam_data.lens = 55
    cam = bpy.data.objects.new("Camera", cam_data)
    bpy.context.collection.objects.link(cam)
    scene.camera = cam
    bounds = scene_bounds(f"{spec['name']}_LOD0_")
    if bounds:
        lo, hi = bounds
        target = Vector(((lo[0] + hi[0]) * 0.5,
                         (lo[1] + hi[1]) * 0.5,
                         (lo[2] + hi[2]) * 0.5))
        span = max(hi[0] - lo[0], hi[1] - lo[1], hi[2] - lo[2], 0.25)
    else:
        target = Vector((0, 0, max(spec.get("body_z", 0.4), 0.2)))
        span = max(spec.get("body_w", 0.3) * 2, 0.8)
    cam.location = (target.x + span * 1.15,
                    target.y - span * 1.55,
                    target.z + span * 0.62)
    cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
    world = bpy.data.worlds.new("PreviewWorld")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.30, 0.38, 0.48, 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 0.6
    scene.world = world
    scene.render.filepath = str(path)
    scene.render.resolution_x = 800
    scene.render.resolution_y = 800
    scene.render.resolution_percentage = 100
    bpy.ops.render.render(write_still=True)


def fix_mesh_normals():
    for obj in bpy.context.scene.objects:
        if obj.type == "MESH":
            bpy.context.view_layer.objects.active = obj
            obj.select_set(True)
            bpy.ops.object.mode_set(mode="EDIT")
            bpy.ops.mesh.select_all(action="SELECT")
            bpy.ops.mesh.normals_make_consistent(inside=False)
            bpy.ops.object.mode_set(mode="OBJECT")
            obj.select_set(False)


def ensure_uvs():
    """Every lofted piece needs a real UV layout or the PBR maps never show.

    Cards already carry authored UVs; procedural body parts get a Smart UV
    Project with a small island margin. This is done once per mesh, before
    export, and is deterministic for a given mesh topology.
    """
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
        # Tile the detail: one packed island otherwise stretches a whole
        # 1K fur/feather map across a single limb.
        uv_layer = obj.data.uv_layers.active
        for datum in uv_layer.data:
            datum.uv = (datum.uv[0] * 2.5, datum.uv[1] * 2.5)
        obj.select_set(False)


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


def join_lods(name):
    """Join per-part meshes into one skinned mesh per LOD.

    The first pass exported 50-80 renderers per animal. One mesh per LOD keeps
    the same silhouette and skin weights but gives Unity a sane draw-call and
    LOD-switch contract.
    """
    joined = []
    for lod in (0, 1, 2):
        prefix = f"{name}_LOD{lod}"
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
        joined.append(result)
        bpy.ops.object.select_all(action="DESELECT")
    return joined


def build_one(spec):
    reset_scene()
    bones = bone_spec_for(spec)
    arm = make_armature(spec["name"], bones)
    c = Creature(spec)
    stats = {}
    for lod in (0, 1, 2):
        c.arm = arm
        c.materials = {}
        build_lod(c, spec, lod)
        stats[lod] = stats_for_meshes(f"{spec['name']}_LOD{lod}")
        fix_mesh_normals()
    # Actions.
    if spec["kind"] in ("quad", "monitor"):
        quadruped_actions(arm, spec["name"], arms=spec.get("arms", False),
                          climbing=spec.get("arms", False))
    elif spec["kind"] == "bird":
        bird_actions(arm)
    elif spec["kind"] == "crab":
        crab_actions(arm)
    elif spec["kind"] == "butterfly":
        butterfly_actions(arm)
    if spec["kind"] == "monitor":
        monitor_actions(arm)
    ensure_uvs()
    fix_mesh_normals()
    join_lods(spec["name"])
    export_fbx(FBX_DIR / f"{spec['name']}.fbx", spec)
    BLEND_DIR.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_DIR / f"{spec['name']}.blend"))
    preview(spec, EVIDENCE / f"{spec['name']}.png")
    actions = sorted(a.name for a in bpy.data.actions)
    return stats, actions, len(arm.data.bones)


def validate(records):
    lines = ["LAST SIGNAL PHASE 5 WILDLIFE VALIDATION", ""]
    failures = 0
    for record in records:
        path = ROOT / record["fbx"]
        ok = path.exists() and path.stat().st_size > 1024
        lines.append(("PASS  " if ok else "FAIL  ") + f"{record['name']} FBX: {path}")
        if not ok:
            failures += 1
        if record["triangles"] <= record["lod1_triangles"]:
            lines.append(f"FAIL  {record['name']} LOD1 is not lower")
            failures += 1
        if record["lod1_triangles"] <= record["lod2_triangles"]:
            lines.append(f"FAIL  {record['name']} LOD2 is not lower")
            failures += 1
        if record["bones"] < 6 or len(record["animations"]) < 2:
            lines.append(f"FAIL  {record['name']} rig/action inventory too small")
            failures += 1
    lines.append("")
    lines.append(f"SUMMARY: {failures} failures")
    lines.append("RESULT: " + ("PASS" if failures == 0 else "FAIL"))
    VALIDATION.write_text("\n".join(lines) + "\n")
    return failures


def main():
    FBX_DIR.mkdir(parents=True, exist_ok=True)
    BLEND_DIR.mkdir(parents=True, exist_ok=True)
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    records = []
    for spec in SPECS:
        print(f"[PHASE5] building {spec['name']}")
        stats, actions, bone_count = build_one(spec)
        record = {
            "name": spec["name"], "category": "Wildlife", "rig": "Generic",
            "scientific_name": spec["scientific_name"],
            "common_names": spec["common_names"], "origin": spec["origin"],
            "habitat": spec["habitat"],
            "blend": str((BLEND_DIR / f"{spec['name']}.blend").relative_to(ROOT)),
            "fbx": str((FBX_DIR / f"{spec['name']}.fbx").relative_to(ROOT)),
            "lod1_fbx": str((FBX_DIR / f"{spec['name']}.fbx").relative_to(ROOT)),
            "lod2_fbx": str((FBX_DIR / f"{spec['name']}.fbx").relative_to(ROOT)),
            "combined_lods": True,
            "bones": bone_count,
            "animations": actions,
            "width_m": round(stats[0][1], 3), "depth_m": round(stats[0][2], 3),
            "height_m": round(stats[0][3], 3),
            "triangles": stats[0][0], "lod1_triangles": stats[1][0],
            "lod2_triangles": stats[2][0],
            "materials": sorted(set(m for m in TEXTURE_MAP)),
            "provenance": spec["provenance"],
        }
        records.append(record)
        print(f"[PHASE5] {spec['name']}: {stats[0][0]} / {stats[1][0]} / {stats[2][0]} tris, "
              f"{bone_count} bones, {len(actions)} actions {actions}")
    REGISTER.parent.mkdir(parents=True, exist_ok=True)
    REGISTER.write_text(json.dumps({
        "generated_by": "UnityProject/Tools/Phase5/generate_phase5_wildlife.py",
        "blender": "4.5.17 LTS", "units": "meters",
        "licence": "Original LAST SIGNAL procedural assets (project-owned)",
        "assets": records,
    }, indent=2))
    failures = validate(records)
    print(f"[PHASE5] wildlife validation failures: {failures}")
    if failures:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
