#!/usr/bin/env python3
"""LAST SIGNAL Phase 4 quality pass - HD alpha-card vegetation.

Builds six original, editable vegetation assets for the island upgrade:

  VEG_JungleTree_HD_A / _B   broadleaf canopy trees
  VEG_Palm_HD_A              coconut palm with curved alpha fronds
  VEG_Mangrove_HD_A          stilt-root mangrove
  VEG_Bush_HD_A              broadleaf understory bush
  VEG_Fern_HD_A              tree-fern style ground fern
  VEG_GrassClump_HD_A        three-card grass clump

All leaf cards use project-owned alpha textures from
UnityProject/Tools/Blender/generate_foliage_textures.py. Trunks use the CC0
Poly Haven bark scans. The script appends to the existing Phase 4 register and
never removes the earlier assets.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/Blender/generate_foliage_assets.py
"""

from __future__ import annotations

import json
import math
import os
import random

import bpy
from mathutils import Euler, Matrix, Vector

PROJECT = "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
SRC = os.path.join(PROJECT, "Assets_Custom/Blender")
EXPORTS = os.path.join(PROJECT, "Assets_Custom/Exports")
TEXTURES = os.path.join(
    PROJECT, "UnityProject/Assets/_Project/Art/Textures/Custom")
REGISTER = os.path.join(EXPORTS, "PHASE4_CUSTOM_ASSET_REGISTER.json")


def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 640
    scene.render.resolution_y = 640


def load_image(name):
    path = os.path.join(TEXTURES, name)
    if not os.path.exists(path):
        raise FileNotFoundError(path)
    return bpy.data.images.load(path, check_existing=True)


def foliage_material(name, texture, tint=(0.55, 0.72, 0.38, 1.0)):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    mat.diffuse_color = tint
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")
    image = nodes.new("ShaderNodeTexImage")
    image.image = load_image(texture)
    image.interpolation = "Linear"
    image.location = (-520, 260)
    links.new(image.outputs["Color"], bsdf.inputs["Base Color"])
    links.new(image.outputs["Alpha"], bsdf.inputs["Alpha"])
    bsdf.inputs["Roughness"].default_value = 0.70
    bsdf.inputs["Metallic"].default_value = 0.0
    bsdf.inputs["Alpha"].default_value = 1.0
    try:
        mat.surface_render_method = "DITHERED"
    except Exception:
        pass
    try:
        mat.blend_method = "CLIP"
    except Exception:
        pass
    return mat


def bark_material(name, texture):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")
    base = nodes.new("ShaderNodeTexImage")
    base.image = load_image(texture)
    base.location = (-520, 240)
    links.new(base.outputs["Color"], bsdf.inputs["Base Color"])
    normal = nodes.new("ShaderNodeTexImage")
    normal.image = load_image(texture.replace(".png", "_N.png"))
    normal.image.colorspace_settings.name = "Non-Color"
    normal.location = (-520, -20)
    nrm = nodes.new("ShaderNodeNormalMap")
    nrm.location = (-220, -20)
    nrm.inputs["Strength"].default_value = 0.75
    links.new(normal.outputs["Color"], nrm.inputs["Color"])
    links.new(nrm.outputs["Normal"], bsdf.inputs["Normal"])
    bsdf.inputs["Roughness"].default_value = 0.86
    return mat


def assign(obj, material):
    obj.data.materials.append(material)


def quad(name, center, size, rotation, material, uv_cell=(0, 0, 1, 1)):
    cx, cy, cz = center
    sx, sy = size
    # Cards are vertical quads in the local XZ plane; the rotation then tilts
    # them into the canopy. A horizontal quad would read as a floating pancake
    # and collapse to zero height once the asset is seated on the ground.
    local = [(-sx * 0.5, 0, 0), (sx * 0.5, 0, 0),
             (sx * 0.5, 0, sy), (-sx * 0.5, 0, sy)]
    matrix = Euler(rotation, "XYZ").to_matrix()
    verts = [tuple(matrix @ Vector(v) + Vector((cx, cy, cz))) for v in local]
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], [(0, 1, 2, 3)])
    mesh.update()
    uv_layer = mesh.uv_layers.new(name="UVMap")
    u0, v0, u1, v1 = uv_cell
    coords = [(u0, v0), (u1, v0), (u1, v1), (u0, v1)]
    for loop, uv in zip(mesh.loops, coords):
        uv_layer.data[loop.index].uv = uv
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    assign(obj, material)
    return obj


def strip(name, base, length, width, yaw, pitch, droop, material,
          uv_cell=(0, 0, 1, 1), segments=4, curl=0.0):
    verts, faces = [], []
    for i in range(segments + 1):
        t = i / segments
        # Build in local +Y, then rotate around the crown.
        x = 0.0
        y = t * length
        z = -droop * (t ** 2.1) - curl * math.sin(t * math.pi) * 0.25
        half = width * (0.5 - 0.22 * t)
        verts.append((-half, y, z))
        verts.append((half, y, z))
        if i < segments:
            a = i * 2
            faces.append((a, a + 1, a + 3, a + 2))
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    uv_layer = mesh.uv_layers.new(name="UVMap")
    u0, v0, u1, v1 = uv_cell
    for poly in mesh.polygons:
        for loop_index in poly.loop_indices:
            vert_index = mesh.loops[loop_index].vertex_index
            row = vert_index // 2
            col = vert_index % 2
            uv_layer.data[loop_index].uv = (
                u0 + (u1 - u0) * col, v0 + (v1 - v0) * row / segments)
    matrix = Euler((pitch, 0.0, yaw), "XYZ").to_matrix()
    offset = Vector(base)
    for v in mesh.vertices:
        v.co = matrix @ v.co + offset
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    assign(obj, material)
    return obj


def cone(name, loc, r1, r2, depth, material, rot=(0, 0, 0), verts=9,
         smooth=True):
    bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=r1, radius2=r2,
                                    depth=depth, location=loc, rotation=rot)
    obj = bpy.context.object
    obj.name = name
    assign(obj, material)
    if smooth:
        for poly in obj.data.polygons:
            poly.use_smooth = True
    return obj


def beam(name, p1, p2, radius1, radius2, material, verts=7):
    a, b = Vector(p1), Vector(p2)
    direction = b - a
    length = direction.length
    mid = (a + b) * 0.5
    rot = Vector((0, 0, 1)).rotation_difference(direction.normalized()).to_euler()
    return cone(name, mid, radius1, radius2, length, material, rot=rot,
                verts=verts)


def join(objs, name, smooth=None):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    obj = bpy.context.object
    obj.name = name
    obj.data.name = name + "_Mesh"
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    minimum = min(v.co.z for v in obj.data.vertices)
    for vertex in obj.data.vertices:
        vertex.co.z -= minimum
    if smooth is not None:
        for poly in obj.data.polygons:
            poly.use_smooth = smooth
    return obj


def uv_unwrap(obj):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=math.radians(66.0),
                             island_margin=0.02)
    bpy.ops.object.mode_set(mode="OBJECT")


def triangle_count(obj):
    obj.data.calc_loop_triangles()
    return len(obj.data.loop_triangles)


def export_fbx(obj, path):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.export_scene.fbx(
        filepath=path,
        use_selection=True,
        apply_scale_options="FBX_SCALE_ALL",
        apply_unit_scale=True,
        axis_forward="-Z",
        axis_up="Y",
        bake_space_transform=True,
        mesh_smooth_type="FACE",
        add_leaf_bones=False,
        path_mode="AUTO",
        embed_textures=False,
        object_types={"MESH"},
    )


def card_cluster(prefix, center, radius, count, min_size, max_size, material,
                 rng, flatten=0.75):
    cards = []
    for i in range(count):
        # A point in an ellipsoid, biased toward the outside so the canopy has
        # a readable silhouette instead of a solid centre.
        theta = rng.uniform(0, math.tau)
        phi = math.acos(rng.uniform(-1, 1))
        r = radius * (0.35 + 0.65 * (rng.random() ** 0.45))
        point = Vector((
            center[0] + r * math.sin(phi) * math.cos(theta),
            center[1] + r * math.sin(phi) * math.sin(theta) * flatten,
            center[2] + r * math.cos(phi) * 0.85,
        ))
        size = rng.uniform(min_size, max_size)
        rotation = (rng.uniform(-0.7, 0.7), rng.uniform(-0.7, 0.7),
                    rng.uniform(0, math.tau))
        cell_index = (i * 7 + 3) % 4
        col, row = cell_index % 2, cell_index // 2
        uv = (col * 0.5 + 0.02, (1 - row) * 0.5 + 0.02,
              (col + 1) * 0.5 - 0.02, (2 - row) * 0.5 - 0.02)
        cards.append(quad("%s_card_%d" % (prefix, i), point,
                          (size, size * rng.uniform(0.8, 1.2)), rotation,
                          material, uv))
    return cards


def build_jungle_tree(name, seed, detail=0):
    rng = random.Random(seed)
    bark = bark_material("MAT_Bark_Jungle", "TEX_Bark_Jungle_2K.png")
    leaf = foliage_material("MAT_Foliage_Leaf",
                            "TEX_Foliage_LeafAtlas_2K.png")
    height = rng.uniform(8.2, 10.8)
    parts = []
    # Three trunk segments with a slight lean.
    lean = rng.uniform(-0.6, 0.6)
    segments = (3, 2, 1)[detail]
    for i in range(segments):
        t0, t1 = i / segments, (i + 1) / segments
        x0, x1 = lean * t0 * t0, lean * t1 * t1
        r0 = 0.42 * (1.0 - 0.36 * t0)
        r1 = 0.42 * (1.0 - 0.36 * t1)
        parts.append(cone("%s_trunk_%d" % (name, i),
                          ((x0 + x1) * 0.5, 0, (t0 + t1) * height * 0.5),
                          r0, r1, height / segments + 0.05, bark,
                          rot=(0, math.atan2(x1 - x0, height / segments), 0),
                          verts=9 if detail == 0 else 7))
    # Root flares.
    for i in range((4, 2, 0)[detail]):
        angle = math.tau * i / 4 + rng.uniform(-0.2, 0.2)
        parts.append(beam("%s_root_%d" % (name, i),
                          (0, 0, 1.2),
                          (math.cos(angle) * 0.65, math.sin(angle) * 0.65, 0),
                          0.16, 0.04, bark))
    # Branches and canopy clusters.
    top = lean
    cluster_centres = [
        (top, 0, height * 0.88, 3.0),
        (top + 2.8, 1.2, height * 0.78, 2.6),
        (top - 2.6, 1.4, height * 0.74, 2.5),
        (top + 1.0, -2.7, height * 0.68, 2.4),
        (top - 1.4, -2.4, height * 0.59, 2.1),
    ]
    cards = (18, 8, 2)[detail]
    for i, (cx, cy, cz, radius) in enumerate(cluster_centres):
        if detail < 2:
            parts.append(beam("%s_branch_%d" % (name, i),
                              (lean * 0.5, 0, height * 0.55),
                              (cx * 0.72, cy * 0.72, cz), 0.16, 0.06, bark))
        parts.extend(card_cluster("%s_cluster_%d" % (name, i),
                                  (cx, cy, cz), radius * (1.0 + detail * 0.12),
                                  cards, 1.55 * (1.0 + detail * 0.22),
                                  2.55 * (1.0 + detail * 0.22), leaf, rng))
    obj = join(parts, name, smooth=False)
    for poly in obj.data.polygons:
        if len(poly.vertices) == 4:
            poly.use_smooth = False
    return obj


def build_palm(name, seed, detail=0):
    rng = random.Random(seed)
    bark = bark_material("MAT_Bark_Palm", "TEX_Bark_Palm_2K.png")
    palm = foliage_material("MAT_Foliage_Palm",
                            "TEX_Foliage_PalmAtlas_2K.png")
    dead = foliage_material("MAT_Foliage_PalmDead",
                            "TEX_Foliage_PalmAtlas_2K.png",
                            tint=(0.38, 0.30, 0.18, 1.0))
    height = rng.uniform(7.4, 9.4)
    bend = rng.uniform(0.5, 1.4)
    parts = []
    segments = (9, 5, 2)[detail]
    for i in range(segments):
        t0, t1 = i / segments, (i + 1) / segments
        x0, x1 = bend * t0 * t0, bend * t1 * t1
        r0 = 0.23 * (1.0 - 0.42 * t0)
        r1 = 0.23 * (1.0 - 0.42 * t1)
        parts.append(cone("%s_trunk_%d" % (name, i),
                          ((x0 + x1) * 0.5, 0, (t0 + t1) * height * 0.5),
                          r0, r1, height / segments + 0.02, bark,
                          rot=(0, math.atan2(x1 - x0, height / segments), 0),
                          verts=8 if detail == 0 else 6))
    crown = (bend, 0, height)
    fronds = (18, 10, 4)[detail]
    for i in range(fronds):
        yaw = math.tau * i / fronds + rng.uniform(-0.10, 0.10)
        pitch = math.radians(rng.uniform(-34, -16))
        length = rng.uniform(3.4, 4.4)
        if detail == 2:
            length *= 1.12
        cell = i % 2
        uv = (cell * 0.5 + 0.01, 0.02, (cell + 1) * 0.5 - 0.01, 0.98)
        parts.append(strip("%s_frond_%d" % (name, i), crown, length, 2.50,
                           yaw, pitch, rng.uniform(0.90, 1.35), palm,
                           uv_cell=uv, segments=4 if detail == 0 else 2,
                           curl=rng.uniform(0.1, 0.35)))
    dead_count = (4, 2, 1)[detail]
    for i in range(dead_count):
        yaw = math.tau * i / max(dead_count, 1) + 0.4
        pitch = math.radians(rng.uniform(-72, -58))
        length = rng.uniform(1.8, 2.4)
        uv = (0.02, 0.02, 0.48, 0.98)
        parts.append(strip("%s_dead_%d" % (name, i), crown, length, 1.0,
                           yaw, pitch, 0.35, dead, uv_cell=uv, segments=2))
    # Coconut cluster.
    for i in range(3 if detail < 2 else 0):
        angle = math.tau * i / 3
        parts.append(cone("%s_nut_%d" % (name, i),
                          (crown[0] + math.cos(angle) * 0.24,
                           math.sin(angle) * 0.24, height - 0.28),
                          0.15, 0.12, 0.30, bark, verts=6))
    obj = join(parts, name, smooth=False)
    return obj


def build_mangrove(name, seed, detail=0):
    rng = random.Random(seed)
    bark = bark_material("MAT_Bark_Jungle", "TEX_Bark_Jungle_2K.png")
    leaf = foliage_material("MAT_Foliage_Leaf",
                            "TEX_Foliage_LeafAtlas_2K.png")
    parts = [
        cone(name + "_trunk", (0, 0, 1.7), 0.30, 0.18, 3.4, bark,
             verts=9 if detail == 0 else 6)
    ]
    roots = (7, 4, 3)[detail]
    for i in range(roots):
        angle = math.tau * i / roots + 0.2
        parts.append(beam("%s_root_%d" % (name, i),
                          (0, 0, 1.5),
                          (math.cos(angle) * 1.8, math.sin(angle) * 1.8, 0),
                          0.10, 0.035, bark))
    cards = (12, 6, 2)[detail]
    for i in range(3):
        angle = math.tau * i / 3
        centre = (math.cos(angle) * 1.0, math.sin(angle) * 1.0,
                  3.7 + 0.2 * (i % 2))
        if detail < 2:
            parts.append(beam("%s_branch_%d" % (name, i), (0, 0, 3.0),
                              (centre[0] * 0.8, centre[1] * 0.8, centre[2]),
                              0.12, 0.05, bark))
        parts.extend(card_cluster("%s_cluster_%d" % (name, i), centre,
                                  1.35 * (1.0 + detail * 0.15), cards,
                                  0.9 * (1.0 + detail * 0.2),
                                  1.5 * (1.0 + detail * 0.2), leaf, rng,
                                  flatten=0.85))
    obj = join(parts, name, smooth=False)
    return obj


def build_bush(name, seed, detail=0):
    rng = random.Random(seed)
    leaf = foliage_material("MAT_Foliage_Bush",
                            "TEX_Foliage_LeafAtlas_2K.png")
    parts = []
    cards = (26, 11, 3)[detail]
    for i in range(cards):
        angle = rng.uniform(0, math.tau)
        radius = rng.uniform(0.15, 0.85)
        point = (math.cos(angle) * radius, math.sin(angle) * radius,
                 rng.uniform(0.35, 1.45))
        size = rng.uniform(0.70, 1.20) * (1.0 + detail * 0.12)
        cell = i % 4
        col, row = cell % 2, cell // 2
        uv = (col * 0.5 + 0.02, (1 - row) * 0.5 + 0.02,
              (col + 1) * 0.5 - 0.02, (2 - row) * 0.5 - 0.02)
        parts.append(quad("%s_card_%d" % (name, i), point, (size, size),
                          (rng.uniform(-0.6, 0.6), rng.uniform(-0.6, 0.6),
                           rng.uniform(0, math.tau)), leaf, uv))
    obj = join(parts, name, smooth=False)
    return obj


def build_fern(name, seed, detail=0):
    rng = random.Random(seed)
    fern = foliage_material("MAT_Foliage_Fern",
                            "TEX_Foliage_FernAtlas_1K.png")
    parts = []
    fronds = (11, 6, 3)[detail]
    for i in range(fronds):
        yaw = math.tau * i / fronds + rng.uniform(-0.12, 0.12)
        pitch = math.radians(rng.uniform(-52, -22))
        length = rng.uniform(0.65, 1.05) * (1.0 + detail * 0.08)
        cell = i % 2
        uv = (cell * 0.5 + 0.01, 0.02, (cell + 1) * 0.5 - 0.01, 0.98)
        parts.append(strip("%s_frond_%d" % (name, i), (0, 0, 0.03),
                           length, 0.50, yaw, pitch,
                           rng.uniform(0.08, 0.22), fern, uv_cell=uv,
                           segments=3 if detail == 0 else 2))
    obj = join(parts, name, smooth=False)
    return obj


def build_grass(name, seed, detail=0):
    rng = random.Random(seed)
    grass = foliage_material("MAT_Foliage_Grass",
                             "TEX_Foliage_Grass_512.png")
    parts = []
    cards = (6, 4, 1)[detail]
    for i in range(cards):
        yaw = math.tau * i / cards + rng.uniform(-0.15, 0.15)
        parts.append(quad("%s_card_%d" % (name, i), (0, 0, 0.46),
                          (1.12, 0.90), (0, 0, yaw), grass))
    obj = join(parts, name, smooth=False)
    return obj


def process(name, builder, seed):
    export_dir = os.path.join(EXPORTS, "Vegetation")
    blend_dir = os.path.join(SRC, "Vegetation")
    os.makedirs(blend_dir, exist_ok=True)
    os.makedirs(export_dir, exist_ok=True)
    record = None
    for detail in (0, 1, 2):
        reset_scene()
        suffix = "" if detail == 0 else "_LOD%d" % detail
        obj = builder(name, seed, detail)
        obj.name = name + suffix
        width, depth, height = obj.dimensions
        triangles = triangle_count(obj)
        if detail == 0:
            blend_path = os.path.join(blend_dir, name + ".blend")
            bpy.ops.wm.save_as_mainfile(filepath=blend_path)
            record = {
                "name": name,
                "category": "Vegetation",
                "blend": os.path.relpath(blend_path, PROJECT),
                "fbx": os.path.relpath(
                    os.path.join(export_dir, name + ".fbx"), PROJECT),
                "lod1_fbx": os.path.relpath(
                    os.path.join(export_dir, name + "_LOD1.fbx"), PROJECT),
                "lod2_fbx": os.path.relpath(
                    os.path.join(export_dir, name + "_LOD2.fbx"), PROJECT),
                "width_m": round(width, 3),
                "depth_m": round(depth, 3),
                "height_m": round(height, 3),
                "triangles": triangles,
                "lod1_triangles": 0,
                "lod2_triangles": 0,
                "materials": [m.name for m in obj.data.materials if m],
            }
        elif detail == 1:
            record["lod1_triangles"] = triangles
        else:
            record["lod2_triangles"] = triangles
        export_fbx(obj, os.path.join(export_dir, name + suffix + ".fbx"))
        print("BUILT", name + suffix, "tris", triangles)
    print("RECORD", record["name"], record["triangles"],
          record["lod1_triangles"], record["lod2_triangles"])
    return record


def main():
    print("LAST SIGNAL HD foliage generation")
    specs = [
        ("VEG_JungleTree_HD_A", build_jungle_tree, 101),
        ("VEG_JungleTree_HD_B", build_jungle_tree, 202),
        ("VEG_Palm_HD_A", build_palm, 303),
        ("VEG_Mangrove_HD_A", build_mangrove, 404),
        ("VEG_Bush_HD_A", build_bush, 505),
        ("VEG_Fern_HD_A", build_fern, 606),
        ("VEG_GrassClump_HD_A", build_grass, 707),
    ]
    records = [process(name, builder, seed) for name, builder, seed in specs]

    with open(REGISTER, encoding="utf-8") as handle:
        data = json.load(handle)
    names = {record["name"] for record in records}
    data["assets"] = [asset for asset in data["assets"]
                      if asset.get("name") not in names] + records
    data["quality_pass"] = "PHASE4_FINAL_QUALITY_UPGRADE"
    with open(REGISTER, "w", encoding="utf-8") as handle:
        json.dump(data, handle, indent=2)
        handle.write("\n")
    print("WROTE", REGISTER, "assets", len(data["assets"]))


if __name__ == "__main__":
    main()
