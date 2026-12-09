#!/usr/bin/env python3
"""LAST SIGNAL P01 - Rowan realistic character upgrade.

Builds the P01 editable source, FBX export, register, validation and evidence
renders. The asset is an original, project-owned procedural interpretation of
Rowan Hale; no scanned or downloaded likeness is used.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/P01/generate_p01_rowan.py -- [--stats]
"""

from __future__ import annotations

import json
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

HERE = Path(__file__).resolve().parent
if str(HERE) not in sys.path:
    sys.path.insert(0, str(HERE))

from p01_common import (  # noqa: E402
    BLEND_DIR, EVIDENCE, FBX_DIR, FPS, HEAD_RECT, HEIGHT, NAME,
    P01_REGISTER, P01_VALIDATION, ROOT, TEX,
    add_vertex_group, gaussian, make_pbr_material, mesh_object, reset_scene,
    smoothstep,
)
from p01_bones import humanoid_bones, verify_bone_count  # noqa: E402
from p01_meshes import PARAMS, build_body, build_gear, build_hair, build_head  # noqa: E402
from p01_shapes import SHAPE_NAMES, add_shape_keys  # noqa: E402
from p01_anim import build_actions  # noqa: E402

STATS_ONLY = "--stats" in sys.argv

BONE_GROUPS = None


def make_armature(bones):
    data = bpy.data.armatures.new(NAME + "_Armature")
    arm = bpy.data.objects.new(NAME + "_Rig", data)
    bpy.context.collection.objects.link(arm)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.mode_set(mode="EDIT")
    created = {}
    for spec in bones:
        bone = data.edit_bones.new(spec["name"])
        bone.head = spec["head"]
        bone.tail = spec["tail"]
        bone.roll = 0.0
        bone.use_deform = True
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


def bone_name_sets(bones):
    names = [b["name"] for b in bones]
    core = {"Root", "Hips", "Spine", "Spine1", "Chest", "UpperChest",
            "Neck", "Neck1", "Head"}
    face_prefixes = ("Brow", "Cheek", "Nose", "Lip", "Eyelid", "Ear", "Chin",
                     "Forehead", "Temple", "Masseter", "Nasolabial", "EyeSocket",
                     "Jaw", "Tongue", "Eye")
    hair_prefixes = ("Hair", "Ponytail")
    cloth_prefixes = ("Collar", "Coat", "Sleeve", "Trouser", "Belt")
    gear_prefixes = ("Pack", "Strap", "Watch", "Brace")
    hit_prefixes = ("Hit",)
    helper_prefixes = ("RootIK", "HandIK", "FootIK", "Elbow", "Knee", "Wrist",
                       "Ankle", "HandTwist", "HeadIK", "ChestIK", "PelvisIK",
                       "NeckIK", "EyeTarget")
    body = [n for n in names if n not in face_prefixes and
            not n.startswith(face_prefixes + hair_prefixes + cloth_prefixes +
                             gear_prefixes + hit_prefixes + helper_prefixes)]
    head = [n for n in names if n in core or n.startswith(face_prefixes)]
    hair = [n for n in names if n in core or n.startswith(hair_prefixes)]
    gear = [n for n in names if n in core or n.startswith(
        face_prefixes[:0] + cloth_prefixes + gear_prefixes)]
    return {"body": body, "head": head, "hair": hair, "gear": gear}


def ensure_vgroup(obj, name):
    return obj.vertex_groups.get(name) or obj.vertex_groups.new(name=name)


def skin_distance(obj, arm, bone_names, max_influences=3):
    groups = {name: ensure_vgroup(obj, name) for name in bone_names}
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
        chosen = distances[:max_influences]
        weights = [(1.0 / (d * d + 0.0015), name) for d, name in chosen]
        total = sum(w for w, _ in weights)
        for w, name in weights:
            groups[name].add([vertex.index], w / total, "REPLACE")
    modifier = obj.modifiers.new("Armature", "ARMATURE")
    modifier.object = arm
    obj.parent = arm
    obj.matrix_parent_inverse = arm.matrix_world.inverted()
    return obj


def rigid_bind_watch(obj, arm):
    """Bind the tidewatch rigidly to its own bone.

    Distance weighting pulled the watch toward the sleeve and trouser bones
    because they pass close to the wrist; in the Unity Humanoid pose that
    dragged the bright screen up onto the shoulder. A rigid bind keeps the
    watch, and its emissive screen, locked to the wrist at every LOD.
    """
    watch = ensure_vgroup(obj, "Watch")
    moved = 0
    for vertex in obj.data.vertices:
        p = obj.matrix_world @ vertex.co
        if p.x > 0.205 and 0.875 < p.z < 0.950 and abs(p.y) < 0.075:
            for group in list(vertex.groups):
                obj.vertex_groups[group.group].remove([vertex.index])
            watch.add([vertex.index], 1.0, "REPLACE")
            moved += 1
    print(f"[P01] watch verts rigidly bound: {moved}")
    return moved


def skin_head(obj, arm):
    head_group = ensure_vgroup(obj, "Head")
    jaw_group = ensure_vgroup(obj, "Jaw")
    eye_l = ensure_vgroup(obj, "EyeL")
    eye_r = ensure_vgroup(obj, "EyeR")
    tongue = ensure_vgroup(obj, "Tongue1")
    eye_l_id = obj.vertex_groups["EYE_L"].index if obj.vertex_groups.get("EYE_L") else -1
    eye_r_id = obj.vertex_groups["EYE_R"].index if obj.vertex_groups.get("EYE_R") else -1
    tongue_id = obj.vertex_groups["TONGUE"].index if obj.vertex_groups.get("TONGUE") else -1
    for vertex in obj.data.vertices:
        p = vertex.co
        is_eye_l = any(g.group == eye_l_id and g.weight > 0.5 for g in vertex.groups)
        is_eye_r = any(g.group == eye_r_id and g.weight > 0.5 for g in vertex.groups)
        is_tongue = any(g.group == tongue_id and g.weight > 0.5 for g in vertex.groups)
        if is_eye_l or is_eye_r:
            # Bind the eyeballs to the Head bone, not the Eye bones. Unity's
            # Humanoid retarget rebuilds the eye-bone rest orientation, which
            # spun the authored iris sideways and showed sclera. Head binding
            # keeps the gaze geometry fixed; EyeLook blend shapes still animate
            # gaze because they were baked before skinning.
            for group in (eye_l, eye_r):
                group.remove([vertex.index])
            head_group.add([vertex.index], 1.0, "REPLACE")
            continue
        if is_tongue:
            tongue.add([vertex.index], 1.0, "REPLACE")
            continue
        jaw = 0.0
        if p.z < 1.575:
            jaw = smoothstep(1.575, 1.470, p.z) * 0.75
            jaw *= smoothstep(0.035, -0.060, p.y) * 0.35 + 0.65
        head_group.add([vertex.index], 1.0 - jaw, "REPLACE")
        if jaw > 0:
            jaw_group.add([vertex.index], jaw, "REPLACE")
    modifier = obj.modifiers.new("Armature", "ARMATURE")
    modifier.object = arm
    obj.parent = arm
    obj.matrix_parent_inverse = arm.matrix_world.inverted()
    return obj


def tri_count(obj):
    return sum(max(0, len(p.vertices) - 2) for p in obj.data.polygons)


def lod_bounds(objs):
    xs, ys, zs = [], [], []
    for obj in objs:
        for vertex in obj.data.vertices:
            co = obj.matrix_world @ vertex.co
            xs.append(co.x)
            ys.append(co.y)
            zs.append(co.z)
    return (min(xs), min(ys), min(zs)), (max(xs), max(ys), max(zs))


def build_character(arm):
    materials = {
        "body": make_pbr_material("MAT_Rowan_Body", "TEX_Rowan_Body_2K",
                                  roughness=0.62, normal_strength=0.55,
                                  subsurface=0.06),
        "head": make_pbr_material("MAT_Rowan_Head", "TEX_Rowan_Head_4K",
                                  roughness=0.58, normal_strength=0.65,
                                  subsurface=0.07),
        "hair": make_pbr_material("MAT_Rowan_Hair", "TEX_Rowan_Hair_2K",
                                  roughness=0.66, normal_strength=0.8, hair=True),
        "gear": make_pbr_material("MAT_Rowan_Gear", "TEX_Rowan_Gear_1K",
                                  roughness=0.68, normal_strength=0.9),
    }
    for mat in materials.values():
        mat.use_backface_culling = False

    sets = bone_name_sets(humanoid_bones())
    stats = {}
    all_objs = []
    for lod in range(4):
        builders = (
            ("Body", build_body, "body"),
            ("Head", build_head, "head"),
            ("Hair", build_hair, "hair"),
            ("Gear", build_gear, "gear"),
        )
        group_objs = []
        for group, builder, mat_key in builders:
            obj = builder(lod, materials[mat_key])
            obj.name = f"{NAME}_{group}_LOD{lod}"
            obj.data.name = obj.name + "_Mesh"
            group_objs.append(obj)
        head = next(o for o in group_objs if "Head" in o.name)
        if lod == 0:
            created = add_shape_keys(head)
            if len(created) != 40:
                raise ValueError(f"Expected 40 shape keys, got {len(created)}")
        if not STATS_ONLY:
            skin_distance(group_objs[0], arm, sets["body"])
            skin_head(head, arm)
            skin_distance(group_objs[2], arm, sets["hair"])
            skin_distance(group_objs[3], arm, sets["gear"])
            rigid_bind_watch(group_objs[3], arm)
        stats[lod] = sum(tri_count(o) for o in group_objs)
        all_objs.extend(group_objs)
        print(f"[P01] LOD{lod} triangles: {stats[lod]} (" +
              ", ".join(f"{o.name.split('_')[-2]}={tri_count(o)}" for o in group_objs) + ")")
    return materials, stats, all_objs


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
        armature_nodetype="NULL", use_armature_deform_only=False,
        bake_anim=True, bake_anim_use_all_actions=True,
        bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True,
        bake_anim_use_all_bones=True, bake_anim_step=1,
        path_mode="AUTO", embed_textures=False, use_mesh_modifiers=False,
        object_types={"ARMATURE", "MESH"},
    )


# ------------------------------------------------------------------ render
def add_preview_lighting():
    scene = bpy.context.scene
    ground_mat = make_pbr_material("PreviewGround", "TEX_Rowan_Gear_1K",
                                   roughness=0.95)
    ground_mat.name = "PreviewGround"
    mesh_object("PreviewGround",
                [(-4, -4, 0), (4, -4, 0), (4, 4, 0), (-4, 4, 0)],
                [(0, 1, 2, 3)], ground_mat)
    sun_data = bpy.data.lights.new("Sun", "SUN")
    sun_data.energy = 3.6
    sun_data.color = (1.0, 0.95, 0.88)
    sun_data.angle = math.radians(8)
    sun = bpy.data.objects.new("Sun", sun_data)
    bpy.context.collection.objects.link(sun)
    sun.rotation_euler = (math.radians(52), 0, math.radians(-36))
    fill_data = bpy.data.lights.new("Fill", "AREA")
    fill_data.energy = 120
    fill_data.color = (0.78, 0.86, 1.0)
    fill_data.size = 3.0
    fill = bpy.data.objects.new("Fill", fill_data)
    bpy.context.collection.objects.link(fill)
    fill.location = (-2.6, -2.4, 2.8)
    fill.rotation_euler = (math.radians(58), 0, math.radians(-135))
    rim_data = bpy.data.lights.new("Rim", "AREA")
    rim_data.energy = 140
    rim_data.color = (0.9, 0.95, 1.0)
    rim_data.size = 2.0
    rim = bpy.data.objects.new("Rim", rim_data)
    bpy.context.collection.objects.link(rim)
    rim.location = (2.2, 2.4, 2.2)
    rim.rotation_euler = (math.radians(60), 0, math.radians(45))
    world = bpy.data.worlds.new("PreviewWorld")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.22, 0.28, 0.36, 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 0.55
    scene.world = world


def set_lod_visibility(lod):
    for obj in bpy.context.scene.objects:
        if obj.type == "MESH" and "_LOD" in obj.name:
            obj.hide_render = not obj.name.endswith(f"_LOD{lod}")


def render_view(path, camera_location, target, lens=60, lod=0):
    set_lod_visibility(lod)
    scene = bpy.context.scene
    cam = bpy.data.objects.get("P01Camera")
    if cam is None:
        cam_data = bpy.data.cameras.new("P01Camera")
        cam = bpy.data.objects.new("P01Camera", cam_data)
        bpy.context.collection.objects.link(cam)
    cam.data.lens = lens
    scene.camera = cam
    cam.location = camera_location
    cam.rotation_euler = (Vector(target) - Vector(camera_location)).to_track_quat(
        "-Z", "Y").to_euler()
    scene.render.filepath = str(path)
    scene.render.resolution_x = 1100
    scene.render.resolution_y = 1100
    scene.render.resolution_percentage = 100
    bpy.ops.render.render(write_still=True)


def render_evidence():
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    add_preview_lighting()
    views = (
        ("front", (0.0, -3.3, 1.05), (0, 0, 0.95), 62),
        ("three_quarter", (2.35, -3.0, 1.30), (0, 0, 0.95), 60),
        ("side", (3.4, 0.0, 1.05), (0, 0, 0.95), 62),
        ("back", (0.0, 3.4, 1.05), (0, 0, 0.95), 62),
        ("face", (0.62, -0.86, 1.635), (0, -0.01, 1.585), 85),
        ("hand", (0.55, -0.62, 0.93), (0.215, 0, 0.86), 95),
    )
    for name, loc, target, lens in views:
        render_view(EVIDENCE / f"CHR_Rowan_P01_{name}.png", loc, target, lens, 0)
    for lod in range(4):
        render_view(EVIDENCE / f"CHR_Rowan_P01_LOD{lod}.png",
                    (2.35, -3.0, 1.30), (0, 0, 0.95), 60, lod)


def main():
    reset_scene()
    BLEND_DIR.mkdir(parents=True, exist_ok=True)
    FBX_DIR.mkdir(parents=True, exist_ok=True)
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    bones = humanoid_bones()
    verify_bone_count(bones)
    arm = make_armature(bones)
    materials, stats, all_objs = build_character(arm)
    lo, hi = lod_bounds([o for o in all_objs if "_LOD0" in o.name])
    height = hi[2] - lo[2]
    if STATS_ONLY:
        for obj in all_objs:
            if "_LOD0" not in obj.name:
                continue
            mz = max((obj.matrix_world @ v.co).z for v in obj.data.vertices)
            mn = min((obj.matrix_world @ v.co).z for v in obj.data.vertices)
            print(f"[P01] bounds {obj.name}: z {mn:.4f}..{mz:.4f}")
    print(f"[P01] height {height:.4f} m")
    if STATS_ONLY:
        print("[P01] stats-only complete")
        return
    actions = build_actions(arm)
    export_fbx(FBX_DIR / f"{NAME}.fbx")
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_DIR / f"{NAME}.blend"))
    render_evidence()

    finger_bones = sum(1 for b in arm.data.bones if any(
        b.name.startswith(f) for f in ("Index", "Middle", "Ring", "Pinky", "Thumb")))
    shape_names = [k.name for k in
                   next(o for o in all_objs if "_Head_LOD0" in o.name
                        ).data.shape_keys.key_blocks[1:]]
    textures = {}
    for stem, size in (("TEX_Rowan_Head_4K", 4096), ("TEX_Rowan_Body_2K", 2048),
                       ("TEX_Rowan_Gear_1K", 1024), ("TEX_Rowan_Hair_2K", 2048)):
        textures[stem] = {}
        for kind in ("Albedo", "Normal", "Roughness"):
            path = TEX / f"{stem}_{kind}.png"
            textures[stem][kind] = path.exists()
    record = {
        "name": NAME,
        "p01_version": "1.0",
        "category": "Character",
        "role": "Rowan Hale, player character",
        "height_m": round(height, 3),
        "blend": str((BLEND_DIR / f"{NAME}.blend").relative_to(ROOT)),
        "fbx": str((FBX_DIR / f"{NAME}.fbx").relative_to(ROOT)),
        "combined_lods": True,
        "lod_count": 4,
        "lod_triangles": [stats[0], stats[1], stats[2], stats[3]],
        "bones": len(arm.data.bones),
        "finger_bones": finger_bones,
        "fingers_per_hand": 5,
        "hit_volumes": 6,
        "actions": actions,
        "materials": [m.name for m in materials.values()],
        "shape_keys": shape_names,
        "shape_key_count": len(shape_names),
        "textures": textures,
        "provenance": ("Original LAST SIGNAL procedural visual interpretation of "
                       "Rowan Hale. No scanned likeness, downloaded portrait or "
                       "third-party character asset; no story canon added."),
    }
    P01_REGISTER.write_text(json.dumps({
        "generated_by": "UnityProject/Tools/P01/generate_p01_rowan.py",
        "blender": "4.5.17 LTS",
        "units": "meters",
        "licence": "Original LAST SIGNAL procedural asset (project-owned)",
        "assets": [record],
    }, indent=2))

    lines = ["LAST SIGNAL P01 ROWAN CHARACTER VALIDATION", ""]
    failures = 0
    def check(ok, message):
        nonlocal failures
        lines.append(("PASS  " if ok else "FAIL  ") + message)
        if not ok:
            failures += 1

    check(1.70 <= height <= 1.75, f"height {height:.3f} m within 1.70-1.75 m")
    check(len(arm.data.bones) == 180, f"bone count {len(arm.data.bones)} (target 180)")
    check(finger_bones == 30, f"finger bones {finger_bones} (5 x 3 x 2)")
    check(len(shape_names) == 40, f"facial blend shapes {len(shape_names)} (target 40)")
    check(len(actions) == 9, f"canonical actions {len(actions)}")
    check(len(materials) == 4, f"materials {len(materials)} (target 4)")
    check(stats[0] <= 60000, f"LOD0 {stats[0]} triangles <= 60,000")
    check(stats[0] >= 50000, f"LOD0 {stats[0]} triangles realistic class")
    check(stats[3] <= 6200, f"LOD3 {stats[3]} triangles <= 6,200")
    check(stats[0] > stats[1] > stats[2] > stats[3],
          f"LOD triangles descend {stats[0]}/{stats[1]}/{stats[2]}/{stats[3]}")
    for lod in range(4):
        lines.append(f"INFO  LOD{lod} {stats[lod]} triangles")
    check(all(all(v.values()) for v in textures.values()),
          "4K head / 2K body / 1K gear / 2K hair PBR maps present")
    lines.append("")
    lines.append(f"SUMMARY: {failures} failures")
    lines.append("RESULT: " + ("PASS" if failures == 0 else "FAIL"))
    P01_VALIDATION.write_text("\n".join(lines) + "\n")
    print("\n".join(lines))
    if failures:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
