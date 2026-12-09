#!/usr/bin/env python3
"""LAST SIGNAL Phase 4 - original environment asset generator (Blender 4.5 LTS).

Builds an editable .blend and Unity-ready .fbx for every asset in the Phase 4
library. Geometry is authored procedurally with deterministic seeds, real-world
metres, base-centre origins, applied transforms, smart UVs and PBR materials
backed by the custom texture library.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/Blender/generate_environment_assets.py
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
TEXTURES = os.path.join(SRC, "Materials/Textures")

ASSET_SPECS = []


# --------------------------------------------------------------------------- utils

def reset_scene() -> None:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 16
    scene.render.resolution_x = 640
    scene.render.resolution_y = 480


def load_image(name: str):
    path = os.path.join(TEXTURES, name)
    if not os.path.exists(path):
        raise FileNotFoundError(path)
    image = bpy.data.images.load(path, check_existing=True)
    return image


def make_material(name: str, texture: str, normal: str, roughness: float,
                  metallic: float, tile: float = 1.0,
                  emission: tuple[float, float, float] | None = None,
                  emission_strength: float = 0.0):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")

    base = nodes.new("ShaderNodeTexImage")
    base.image = load_image(texture)
    base.location = (-600, 300)
    uv = nodes.new("ShaderNodeUVMap")
    uv.uv_map = "UVMap"
    uv.location = (-1000, 150)
    mapping = nodes.new("ShaderNodeMapping")
    mapping.location = (-820, 150)
    mapping.inputs["Scale"].default_value = (tile, tile, 1.0)
    links.new(uv.outputs["UV"], mapping.inputs["Vector"])
    links.new(mapping.outputs["Vector"], base.inputs["Vector"])
    links.new(base.outputs["Color"], bsdf.inputs["Base Color"])

    nrm = nodes.new("ShaderNodeTexImage")
    nrm.image = load_image(normal)
    nrm.image.colorspace_settings.name = "Non-Color"
    nrm.location = (-600, 0)
    nrm_map = nodes.new("ShaderNodeMapping")
    nrm_map.location = (-820, -60)
    nrm_map.inputs["Scale"].default_value = (tile, tile, 1.0)
    nrm_node = nodes.new("ShaderNodeNormalMap")
    nrm_node.location = (-330, 0)
    nrm_node.inputs["Strength"].default_value = 0.8
    links.new(uv.outputs["UV"], nrm_map.inputs["Vector"])
    links.new(nrm_map.outputs["Vector"], nrm.inputs["Vector"])
    links.new(nrm.outputs["Color"], nrm_node.inputs["Color"])
    links.new(nrm_node.outputs["Normal"], bsdf.inputs["Normal"])

    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    if emission is not None:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = emission_strength
    mat.diffuse_color = (*[0.4, 0.3, 0.2], 1.0)
    return mat


def materials_library() -> dict:
    return {
        "bark": make_material("MAT_Bark", "TEX_Custom_Bark_512.png",
                              "TEX_Custom_Bark_512_N.png", 0.88, 0.0, 2.0),
        "leaf": make_material("MAT_Leaf", "TEX_Custom_Leaf_512.png",
                              "TEX_Custom_Leaf_512_N.png", 0.72, 0.0, 1.2),
        "grass": make_material("MAT_Grass", "TEX_Custom_Grass_512.png",
                               "TEX_Custom_Grass_512_N.png", 0.82, 0.0, 1.4),
        "rock": make_material("MAT_Rock_Basalt", "TEX_Custom_Rock_512.png",
                              "TEX_Custom_Rock_512_N.png", 0.92, 0.0, 1.6),
        "sand": make_material("MAT_Sand", "TEX_Custom_Sand_512.png",
                              "TEX_Custom_Sand_512_N.png", 0.96, 0.0, 1.0),
        "wood": make_material("MAT_Wood_Timber", "TEX_Custom_Wood_512.png",
                              "TEX_Custom_Wood_512_N.png", 0.84, 0.0, 1.6),
        "drift": make_material("MAT_Driftwood", "TEX_Custom_Wood_512.png",
                               "TEX_Custom_Wood_512_N.png", 0.9, 0.0, 2.6),
        "concrete": make_material("MAT_Concrete", "TEX_Custom_Concrete_512.png",
                                  "TEX_Custom_Concrete_512_N.png", 0.9, 0.0, 1.1),
        "metal": make_material("MAT_Metal_Painted", "TEX_Custom_Metal_512.png",
                               "TEX_Custom_Metal_512_N.png", 0.5, 0.65, 1.2),
        "rust": make_material("MAT_Metal_Rust", "TEX_Custom_Rust_512.png",
                              "TEX_Custom_Rust_512_N.png", 0.86, 0.2, 1.4),
        "thatch": make_material("MAT_Thatch", "TEX_Custom_Thatch_512.png",
                                "TEX_Custom_Thatch_512_N.png", 0.92, 0.0, 1.8),
        "dirt": make_material("MAT_Dirt", "TEX_Custom_Dirt_512.png",
                              "TEX_Custom_Dirt_512_N.png", 0.97, 0.0, 1.2),
        "light": make_material("MAT_Emissive_Red", "TEX_Custom_Metal_512.png",
                               "TEX_Custom_Metal_512_N.png", 0.4, 0.0, 1.0,
                               emission=(1.0, 0.08, 0.03), emission_strength=8.0),
    }


def assign(obj, mat) -> None:
    obj.data.materials.append(mat)


def cube(name: str, loc, size, mat, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot)
    obj = bpy.context.object
    obj.name = name
    obj.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    assign(obj, mat)
    return obj


def cone(name: str, loc, r1: float, r2: float, depth: float, mat,
         rot=(0, 0, 0), verts: int = 10):
    bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=r1, radius2=r2,
                                    depth=depth, location=loc, rotation=rot)
    obj = bpy.context.object
    obj.name = name
    assign(obj, mat)
    return obj


def ico(name: str, loc, radius: float, mat, scale=(1, 1, 1), subdiv: int = 2,
        smooth: bool = True):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=subdiv, radius=radius,
                                          location=loc)
    obj = bpy.context.object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    assign(obj, mat)
    if smooth:
        for poly in obj.data.polygons:
            poly.use_smooth = True
    return obj


def torus(name: str, loc, major: float, minor: float, mat, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor,
                                     major_segments=18, minor_segments=6,
                                     location=loc, rotation=rot)
    obj = bpy.context.object
    obj.name = name
    assign(obj, mat)
    return obj


def beam(name: str, p1, p2, radius: float, mat, verts: int = 6):
    a, b = Vector(p1), Vector(p2)
    direction = b - a
    length = direction.length
    mid = (a + b) * 0.5
    rot = Vector((0, 0, 1)).rotation_difference(direction.normalized()).to_euler()
    return cone(name, mid, radius, radius, length, mat, rot=rot, verts=verts)


def join(objs, name: str, shift_base: bool = True, smooth: bool | None = None):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    obj = bpy.context.object
    obj.name = name
    obj.data.name = name + "_Mesh"
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    if shift_base:
        minimum = min(v.co.z for v in obj.data.vertices)
        for vertex in obj.data.vertices:
            vertex.co.z -= minimum
    if smooth is not None:
        for poly in obj.data.polygons:
            poly.use_smooth = smooth
    return obj


def uv_unwrap(obj) -> None:
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=math.radians(66.0), island_margin=0.02)
    bpy.ops.object.mode_set(mode="OBJECT")


def frond(name: str, base, length: float, width: float, yaw: float,
          pitch: float, droop: float, mat, segments: int = 8, thickness: float = 0.012):
    verts = []
    for i in range(segments + 1):
        t = i / segments
        # Ribbon grows along +Y, tapers to a point and folds into a shallow V.
        y = t * length
        half = width * math.sin(math.pi * min(t * 1.02, 1.0)) ** 0.55 * (1.0 - 0.55 * t)
        z = -droop * (t ** 2.2)
        fold = half * 0.32
        verts.append((-half, y, z + fold))
        verts.append((half, y, z + fold))
        verts.append((0.0, y, z))
    faces = []
    for i in range(segments):
        a = i * 3
        b = (i + 1) * 3
        faces.append((a, a + 1, b + 1, b))
        faces.append((a + 1, a + 2, b + 2, b + 1))
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], faces)
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    rotation = Euler((pitch, 0.0, yaw), "XYZ").to_matrix().to_4x4()
    obj.data.transform(Matrix.Translation(Vector(base)) @ rotation)
    assign(obj, mat)
    solidify = obj.modifiers.new("Solidify", "SOLIDIFY")
    solidify.thickness = thickness
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=solidify.name)
    for poly in obj.data.polygons:
        poly.use_smooth = True
    return obj


def ring_of_fronds(prefix: str, base, count: int, length: float, width: float,
                   pitch_min: float, pitch_max: float, droop: float, mat,
                   seed: int = 1):
    rng = random.Random(seed)
    pieces = []
    for i in range(count):
        yaw = math.tau * i / count + rng.uniform(-0.12, 0.12)
        pitch = math.radians(rng.uniform(pitch_min, pitch_max))
        l = length * rng.uniform(0.86, 1.12)
        pieces.append(frond(f"{prefix}_{i}", base, l, width, yaw, pitch,
                            droop, mat))
    return pieces


def displace_rock(obj, strength: float, seed: int) -> None:
    rng = random.Random(seed)
    for vertex in obj.data.vertices:
        direction = vertex.co.normalized()
        amount = 1.0 + rng.uniform(-strength, strength)
        vertex.co = direction * (vertex.co.length * amount)
    for poly in obj.data.polygons:
        poly.use_smooth = False


# ----------------------------------------------------------------------- assets

def build_palm(name: str, height: float, fronds: int, spread: float,
               bend: float, mats, seed: int):
    m = mats
    parts = []
    segments = 7
    for i in range(segments):
        t0 = i / segments
        t1 = (i + 1) / segments
        z0, z1 = t0 * height, t1 * height
        x0 = bend * (t0 ** 2)
        x1 = bend * (t1 ** 2)
        r0 = 0.26 * (1.0 - 0.55 * t0)
        r1 = 0.26 * (1.0 - 0.55 * t1)
        seg = cone(f"{name}_trunk_{i}", ((x0 + x1) * 0.5, 0, (z0 + z1) * 0.5),
                   r0, r1, z1 - z0 + 0.04, m["bark"],
                   rot=(0, math.atan2(x1 - x0, z1 - z0), 0), verts=9)
        parts.append(seg)
    top = Vector((bend, 0, height))
    parts.extend(ring_of_fronds(name + "_frond", top, fronds, spread, 0.44,
                                -14, -50, spread * 0.32, m["leaf"], seed))
    # A couple of dead fronds tucked under the crown so the silhouette reads as
    # a live palm rather than a skirt of brown blades.
    parts.extend(ring_of_fronds(name + "_dead", top + Vector((0, 0, -0.22)),
                                max(2, fronds // 6), spread * 0.55, 0.15,
                                -70, -86, spread * 0.26, m["bark"], seed + 7))
    # Coconut cluster.
    for i in range(3):
        angle = math.tau * i / 3
        parts.append(ico(f"{name}_nut_{i}",
                         top + Vector((math.cos(angle) * 0.28,
                                       math.sin(angle) * 0.28, -0.30)),
                         0.16, m["bark"], subdiv=1))
    obj = join(parts, name, smooth=True)
    uv_unwrap(obj)
    return obj


def build_banyan(name: str, mats):
    m = mats
    parts = [
        cone(name + "_trunk", (0, 0, 2.6), 0.55, 0.30, 5.2, m["bark"], verts=12),
    ]
    for i in range(5):
        angle = math.tau * i / 5 + 0.3
        parts.append(beam(f"{name}_root_{i}",
                          (math.cos(angle) * 0.25, math.sin(angle) * 0.25, 2.3),
                          (math.cos(angle) * 1.5, math.sin(angle) * 1.5, 0.0),
                          0.15, m["bark"]))
    offsets = [(0, 0, 8.2, 2.8), (2.4, 1.0, 7.3, 2.1), (-2.3, 1.3, 7.5, 2.0),
               (1.3, -2.2, 7.0, 1.9), (-1.6, -2.0, 7.1, 1.9),
               (0.4, 2.9, 7.8, 2.0), (3.1, -1.0, 6.6, 1.6)]
    for i, (x, y, z, r) in enumerate(offsets):
        parts.append(ico(f"{name}_canopy_{i}", (x, y, z), r, m["leaf"],
                         scale=(1.0, 0.9, 0.7), subdiv=2))
    for i in range(5):
        angle = math.tau * i / 5
        parts.append(beam(f"{name}_branch_{i}",
                          (0, 0, 4.6),
                          (math.cos(angle) * 2.3, math.sin(angle) * 2.3,
                           7.2 + 0.4 * (i % 2)),
                          0.14, m["bark"]))
    obj = join(parts, name, smooth=True)
    uv_unwrap(obj)
    return obj


def build_fern_tree(name: str, mats):
    m = mats
    parts = [cone(name + "_trunk", (0, 0, 1.2), 0.16, 0.10, 2.4, m["bark"], verts=8)]
    parts.extend(ring_of_fronds(name + "_frond", (0, 0, 2.4), 9, 2.0, 0.30,
                                -18, -58, 0.55, m["leaf"], 41))
    obj = join(parts, name, smooth=True)
    uv_unwrap(obj)
    return obj


def build_fern(name: str, mats):
    parts = ring_of_fronds(name + "_frond", (0, 0, 0.03), 11, 0.75, 0.13,
                           -8, -46, 0.18, mats["leaf"], 55)
    obj = join(parts, name, smooth=True)
    uv_unwrap(obj)
    return obj


def build_bush(name: str, mats, seed: int = 70):
    rng = random.Random(seed)
    parts = []
    for i in range(6):
        angle = math.tau * i / 6
        radius = 0.55
        parts.append(ico(f"{name}_{i}",
                         (math.cos(angle) * rng.uniform(0.2, 0.55),
                          math.sin(angle) * rng.uniform(0.2, 0.55),
                          rng.uniform(0.35, 0.65)),
                         rng.uniform(0.45, 0.7), mats["leaf"],
                         scale=(1.0, 0.9, 0.8), subdiv=2))
    obj = join(parts, name, smooth=True)
    uv_unwrap(obj)
    return obj


def build_grass(name: str, mats):
    rng = random.Random(91)
    parts = []
    for i in range(16):
        yaw = rng.uniform(0, math.tau)
        pitch = math.radians(rng.uniform(-32, -8))
        parts.append(frond(f"{name}_{i}", (rng.uniform(-0.18, 0.18),
                                           rng.uniform(-0.18, 0.18), 0.0),
                           rng.uniform(0.34, 0.62), 0.045, yaw, pitch,
                           rng.uniform(0.02, 0.10), mats["grass"],
                           segments=3, thickness=0.004))
    obj = join(parts, name, smooth=True)
    uv_unwrap(obj)
    return obj


def build_mangrove(name: str, mats):
    m = mats
    parts = [cone(name + "_trunk", (0, 0, 1.5), 0.26, 0.16, 3.0, m["bark"], verts=9)]
    for i in range(7):
        angle = math.tau * i / 7 + 0.2
        parts.append(beam(f"{name}_root_{i}",
                          (0, 0, 1.35),
                          (math.cos(angle) * 1.5, math.sin(angle) * 1.5, 0.0),
                          0.075, m["bark"]))
    for i in range(4):
        angle = math.tau * i / 4
        parts.append(ico(f"{name}_canopy_{i}",
                         (math.cos(angle) * 0.8, math.sin(angle) * 0.8,
                          3.4 + 0.3 * (i % 2)),
                         1.15, m["leaf"], scale=(1.2, 1.0, 0.65), subdiv=2))
    obj = join(parts, name, smooth=True)
    uv_unwrap(obj)
    return obj


def build_rock(name: str, radius: float, height: float, seed: int, mats,
               smooth: bool = False):
    rng = random.Random(seed)
    obj = ico(name, (0, 0, 0), radius, mats["rock"],
              scale=(rng.uniform(0.8, 1.3), rng.uniform(0.7, 1.2),
                     height / (2 * radius)), subdiv=2, smooth=smooth)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    displace_rock(obj, 0.22, seed)
    obj = join([obj], name, smooth=smooth)
    uv_unwrap(obj)
    return obj


def build_cliff(name: str, mats, seed: int = 130):
    # Three interlocking displaced blocks form a coastal cliff face.
    rng = random.Random(seed)
    blocks = []
    for i in range(3):
        block = cube(f"{name}_block_{i}",
                     (rng.uniform(-1.2, 1.2), rng.uniform(-0.6, 0.6),
                      2.2 + i * 1.8),
                     (3.6 - i * 0.4, 4.2 - i * 0.3, 3.8), mats["rock"],
                     rot=(0, rng.uniform(-0.2, 0.2), rng.uniform(-0.15, 0.15)))
        subdiv = block.modifiers.new("Subdivide", "SUBSURF")
        subdiv.levels = 1
        subdiv.render_levels = 1
        bpy.context.view_layer.objects.active = block
        bpy.ops.object.modifier_apply(modifier=subdiv.name)
        displace_rock(block, 0.10, seed + i)
        blocks.append(block)
    obj = join(blocks, name, smooth=False)
    uv_unwrap(obj)
    return obj


def build_distant_ridge(name: str, mats):
    nx, ny = 22, 5
    verts, faces = [], []
    for j in range(ny + 1):
        for i in range(nx + 1):
            x = -44.0 + 88.0 * i / nx
            y = -9.0 + 18.0 * j / ny
            edge = 1.0 - abs(i / nx - 0.5) * 1.35
            ridge = max(0.0, 1.0 - abs(j / ny - 0.5) * 1.7)
            height = (8.0 + 11.0 * math.sin(i * 0.55) ** 2
                      + 5.0 * math.sin(i * 1.7 + 1.0)) * edge * ridge
            verts.append((x, y, height))
    for j in range(ny):
        for i in range(nx):
            a = j * (nx + 1) + i
            faces.append((a, a + 1, a + nx + 2, a + nx + 1))
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], faces)
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    assign(obj, mats["rock"])
    solidify = obj.modifiers.new("Solidify", "SOLIDIFY")
    solidify.thickness = 3.0
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=solidify.name)
    for poly in obj.data.polygons:
        poly.use_smooth = False
    obj = join([obj], name, smooth=False)
    uv_unwrap(obj)
    return obj


def build_driftwood(name: str, mats, length: float, seed: int = 160):
    rng = random.Random(seed)
    parts = [cone(name + "_trunk", (0, 0, 0.22), 0.26, 0.12, length,
                  mats["drift"], rot=(0, math.radians(90), 0), verts=9)]
    for i in range(3):
        x = -length * 0.3 + i * length * 0.3
        parts.append(beam(f"{name}_branch_{i}", (x, 0, 0.28),
                          (x + rng.uniform(-0.4, 0.4), rng.uniform(-0.5, 0.5),
                           rng.uniform(0.45, 0.9)), 0.075, mats["drift"]))
    obj = join(parts, name, smooth=True)
    uv_unwrap(obj)
    return obj


def build_beach_marker(name: str, mats):
    """Weathered timber marker post with a cross arm, ring and metal cap."""
    parts = [
        cube(name + "_post", (0, 0, 0.90), (0.16, 0.16, 1.80), mats["drift"],
             rot=(0, 0, math.radians(3.5))),
        cube(name + "_arm", (0, 0, 1.54), (0.56, 0.11, 0.13), mats["drift"]),
        torus(name + "_ring", (0, 0, 1.30), 0.11, 0.026, mats["rust"],
              rot=(math.radians(90), 0, 0)),
        cone(name + "_cap", (0, 0, 1.83), 0.11, 0.03, 0.16, mats["metal"]),
    ]
    obj = join(parts, name, smooth=False)
    uv_unwrap(obj)
    return obj


def build_beach_planks(name: str, mats):
    """Small stack of salvaged deck planks bound with a rusted rope."""
    parts = []
    for i in range(5):
        parts.append(cube(
            f"{name}_plank_{i}",
            (0.03 * (i % 2), 0.02 * (i % 3), 0.045 + i * 0.075),
            (1.70, 0.28, 0.07), mats["drift"],
            rot=(0, 0, math.radians((i - 2) * 1.4))))
    parts.append(beam(name + "_rope", (-0.58, 0, 0.40), (0.58, 0, 0.44),
                      0.022, mats["rust"]))
    obj = join(parts, name, smooth=False)
    uv_unwrap(obj)
    return obj


def build_beach_buoy(name: str, mats):
    """Beached mooring buoy: metal body, rust band, lifting ring."""
    parts = [
        ico(name + "_body", (0, 0, 0.42), 0.34, mats["metal"],
            scale=(1.0, 1.0, 1.15), subdiv=2),
        torus(name + "_band", (0, 0, 0.42), 0.345, 0.045, mats["rust"]),
        cone(name + "_neck", (0, 0, 0.79), 0.11, 0.05, 0.18, mats["rust"]),
        torus(name + "_ring", (0, 0, 0.90), 0.065, 0.016, mats["metal"],
              rot=(math.radians(90), 0, 0)),
    ]
    obj = join(parts, name, smooth=True)
    uv_unwrap(obj)
    return obj


def gable_roof(name: str, mats, ridge_z: float, eave_z: float,
               half_width: float, length: float, thickness: float,
               overhang: float = 0.25):
    """Closed gable prism: two slopes, vertical end triangles, eave fascia."""
    hw = half_width + overhang
    hl = length * 0.5 + overhang
    eave = eave_z
    ridge = ridge_z
    t = thickness
    verts = [
        # front (-Y) top: eave-left, ridge, eave-right
        (-hw, -hl, eave), (0.0, -hl, ridge), (hw, -hl, eave),
        # front bottom
        (-hw, -hl, eave - t), (0.0, -hl, ridge - t), (hw, -hl, eave - t),
        # back (+Y) top
        (-hw, hl, eave), (0.0, hl, ridge), (hw, hl, eave),
        # back bottom
        (-hw, hl, eave - t), (0.0, hl, ridge - t), (hw, hl, eave - t),
    ]
    faces = [
        (0, 1, 7, 6), (1, 2, 8, 7),          # slopes
        (3, 4, 10, 9), (4, 5, 11, 10),        # underside slopes
        (0, 3, 4, 1), (1, 4, 5, 2),           # front gable edge
        (6, 7, 10, 9), (7, 8, 11, 10),        # back gable edge
        (0, 6, 9, 3), (2, 5, 11, 8),          # side fascia
    ]
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], faces)
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    assign(obj, mats["thatch"])
    for poly in obj.data.polygons:
        poly.use_smooth = False
    return obj


def build_stilt_hut(name: str, mats):
    m = mats
    parts = []
    for x in (-1.7, 1.7):
        for y in (-1.25, 1.25):
            parts.append(beam(f"{name}_post_{x}_{y}", (x, y, 0), (x, y, 1.3),
                              0.12, m["wood"]))
            parts.append(beam(f"{name}_upper_{x}_{y}", (x, y, 1.3), (x, y, 3.0),
                              0.09, m["wood"]))
    parts.append(cube(name + "_deck", (0, 0, 1.35), (3.9, 2.9, 0.16), m["wood"]))
    parts.append(cube(name + "_back", (0, 1.35, 2.2), (3.9, 0.14, 1.85), m["wood"]))
    parts.append(cube(name + "_left", (-1.88, 0, 2.2), (0.14, 2.8, 1.85), m["wood"]))
    parts.append(cube(name + "_right", (1.88, 0, 2.2), (0.14, 2.8, 1.85), m["wood"]))
    # Front wall with a 1.0 m door opening.
    parts.append(cube(name + "_front_l", (-1.25, -1.35, 2.2), (1.4, 0.14, 1.85), m["wood"]))
    parts.append(cube(name + "_front_r", (1.25, -1.35, 2.2), (1.4, 0.14, 1.85), m["wood"]))
    parts.append(cube(name + "_lintel", (0, -1.35, 2.9), (1.2, 0.14, 0.45), m["wood"]))
    # Gable roof built as an explicit closed prism so the ridge is unambiguous.
    parts.append(gable_roof(name + "_roof", m, ridge_z=4.32, eave_z=3.05,
                            half_width=2.12, length=3.3, thickness=0.16))
    parts.append(cube(name + "_ridge", (0, 0, 4.38), (0.22, 3.85, 0.16), m["wood"]))
    # Entry ramp from the beach up to the deck.
    parts.append(cube(name + "_step", (0, -2.15, 0.72), (1.15, 1.35, 0.12), m["wood"],
                      rot=(math.radians(-32), 0, 0)))
    # Porch railings flanking the doorway.
    for x in (-1.62, 1.62):
        parts.append(beam(f"{name}_porch_{x}", (x, -1.45, 1.43), (x, -1.45, 2.1),
                          0.05, m["wood"]))
        parts.append(cube(f"{name}_porch_top_{x}", (x, -1.45, 2.1), (0.07, 0.9, 0.07),
                          m["wood"]))
    obj = join(parts, name, smooth=False)
    uv_unwrap(obj)
    return obj


def build_walkway(name: str, mats):
    m = mats
    parts = []
    for x in (-0.55, 0.55):
        parts.append(cube(f"{name}_stringer_{x}", (x, 0, 0.22), (0.14, 4.0, 0.18), m["wood"]))
    for i in range(9):
        y = -1.8 + i * 0.45
        parts.append(cube(f"{name}_plank_{i}", (0, y, 0.33), (1.35, 0.36, 0.08), m["wood"]))
    for x in (-0.66, 0.66):
        for y in (-1.9, 1.9):
            parts.append(beam(f"{name}_rail_{x}_{y}", (x, y, 0.35), (x, y, 1.05),
                              0.05, m["wood"]))
        parts.append(cube(f"{name}_toprail_{x}", (x, 0, 1.05), (0.08, 4.0, 0.08), m["wood"]))
    obj = join(parts, name, smooth=False)
    uv_unwrap(obj)
    return obj


def build_water_tower(name: str, mats):
    m = mats
    parts = []
    for x in (-1, 1):
        for y in (-1, 1):
            parts.append(beam(f"{name}_leg_{x}_{y}", (x * 1.2, y * 1.2, 0),
                              (x * 0.65, y * 0.65, 4.2), 0.11, m["wood"]))
    for z in (1.2, 2.4, 3.4):
        parts.append(beam(f"{name}_brace_a_{z}", (-1.0, -1.0, z), (1.0, -1.0, z + 0.3),
                          0.045, m["wood"]))
        parts.append(beam(f"{name}_brace_b_{z}", (-1.0, 1.0, z), (1.0, 1.0, z + 0.3),
                          0.045, m["wood"]))
    parts.append(cone(name + "_tank", (0, 0, 4.8), 1.15, 1.15, 1.25, m["wood"], verts=14))
    parts.append(cone(name + "_roof", (0, 0, 5.55), 1.3, 0.15, 0.55, m["thatch"], verts=14))
    for i in range(6):
        angle = math.tau * i / 6
        parts.append(beam(f"{name}_hoop_{i}",
                          (math.cos(angle) * 1.16, math.sin(angle) * 1.16, 4.3),
                          (math.cos(angle) * 1.16, math.sin(angle) * 1.16, 5.3),
                          0.025, m["rust"]))
    obj = join(parts, name, smooth=False)
    uv_unwrap(obj)
    return obj


def build_concrete_wall(name: str, mats):
    m = mats
    parts = [
        cube(name + "_left", (-1.42, 0, 1.5), (1.16, 0.3, 3.0), m["concrete"]),
        cube(name + "_right", (1.42, 0, 1.5), (1.16, 0.3, 3.0), m["concrete"]),
        cube(name + "_top", (0, 0, 2.62), (1.7, 0.3, 0.76), m["concrete"]),
        cube(name + "_plinth", (0, 0, 0.12), (4.2, 0.5, 0.24), m["concrete"]),
    ]
    for i in range(3):
        parts.append(cube(f"{name}_crack_{i}", (-0.7 + i * 0.7, -0.16, 1.3 + i * 0.3),
                          (0.06, 0.02, 0.7), m["rust"],
                          rot=(0, 0, math.radians(12 - i * 9))))
    bevel = None
    obj = join(parts, name, smooth=False)
    bevel = obj.modifiers.new("Bevel", "BEVEL")
    bevel.width = 0.025
    bevel.segments = 2
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=bevel.name)
    uv_unwrap(obj)
    return obj


def build_concrete_floor(name: str, mats):
    parts = [cube(name + "_slab", (0, 0, 0.14), (4.0, 4.0, 0.28), mats["concrete"])]
    for i in range(3):
        parts.append(cube(f"{name}_groove_{i}", (-1.3 + i * 1.3, 0, 0.285),
                          (0.04, 4.0, 0.01), mats["rust"]))
    obj = join(parts, name, smooth=False)
    uv_unwrap(obj)
    return obj


def build_relay_mast(name: str, mats):
    m = mats
    top = 11.0
    base_r, top_r = 1.05, 0.28
    parts = []
    legs = []
    for i in range(3):
        angle = math.tau * i / 3 + math.pi / 6
        p0 = (math.cos(angle) * base_r, math.sin(angle) * base_r, 0)
        p1 = (math.cos(angle) * top_r, math.sin(angle) * top_r, top)
        legs.append((p0, p1))
        parts.append(beam(f"{name}_leg_{i}", p0, p1, 0.09, m["metal"], verts=6))
    for level in range(1, 6):
        z = level * 1.8
        t = z / top
        r = base_r * (1 - t) + top_r * t
        ring = []
        for i in range(3):
            angle = math.tau * i / 3 + math.pi / 6
            ring.append((math.cos(angle) * r, math.sin(angle) * r, z))
        for i in range(3):
            parts.append(beam(f"{name}_brace_{level}_{i}", ring[i], ring[(i + 1) % 3],
                              0.035, m["rust"], verts=5))
        if level < 5:
            z2 = (level + 1) * 1.8
            t2 = z2 / top
            r2 = base_r * (1 - t2) + top_r * t2
            for i in range(3):
                angle = math.tau * i / 3 + math.pi / 6
                a = ring[i]
                b = (math.cos(angle) * r2, math.sin(angle) * r2, z2)
                nxt = (math.cos(math.tau * ((i + 1) % 3) / 3 + math.pi / 6) * r2,
                       math.sin(math.tau * ((i + 1) % 3) / 3 + math.pi / 6) * r2, z2)
                parts.append(beam(f"{name}_diag_{level}_{i}", a, nxt, 0.025,
                                  m["rust"], verts=4))
    parts.append(cube(name + "_platform", (0, 0, 8.1), (1.3, 1.3, 0.10), m["metal"]))
    parts.append(cube(name + "_cabinet", (0.3, 0.3, 8.5), (0.5, 0.4, 0.7), m["rust"]))
    # Dish at the top.
    parts.append(beam(name + "_dish_mast", (0, 0, top), (0, 0, top + 1.1), 0.07, m["metal"]))
    parts.append(cone(name + "_dish", (0, 0.35, top + 1.25), 0.85, 0.12, 0.30,
                      m["metal"], rot=(math.radians(-70), 0, 0), verts=18))
    parts.append(beam(name + "_feed", (0, 0.0, top + 1.1), (0, 0.62, top + 1.32),
                      0.03, m["rust"]))
    parts.append(ico(name + "_beacon", (0, 0, top + 1.45), 0.10, m["light"], subdiv=1))
    obj = join(parts, name, smooth=False)
    uv_unwrap(obj)
    return obj


def build_cabinet(name: str, mats):
    m = mats
    parts = [
        cube(name + "_body", (0, 0, 0.85), (1.2, 0.6, 1.6), m["metal"]),
        cube(name + "_door", (0, -0.315, 0.85), (1.02, 0.04, 1.42), m["rust"]),
        cube(name + "_pad", (0, 0, 0.04), (1.4, 0.8, 0.08), m["concrete"]),
    ]
    for i in range(5):
        parts.append(cube(f"{name}_vent_{i}", (0, -0.34, 0.45 + i * 0.16),
                          (0.6, 0.02, 0.04), m["metal"]))
    for x in (-0.45, 0.45):
        for y in (-0.2, 0.2):
            parts.append(cone(f"{name}_foot_{x}_{y}", (x, y, 0.06), 0.04, 0.04, 0.08,
                              m["rust"], verts=6))
    obj = join(parts, name, smooth=False)
    uv_unwrap(obj)
    return obj


def build_cable_spool(name: str, mats):
    m = mats
    parts = []
    for x in (-0.36, 0.36):
        parts.append(cone(f"{name}_disc_{x}", (x, 0, 0.62), 0.62, 0.62, 0.09,
                          m["wood"], rot=(0, math.radians(90), 0), verts=18))
    parts.append(cone(name + "_core", (0, 0, 0.62), 0.24, 0.24, 0.72, m["wood"],
                      rot=(0, math.radians(90), 0), verts=14))
    for i in range(3):
        parts.append(torus(f"{name}_coil_{i}", (i * 0.07 - 0.07, 0, 0.62),
                           0.42, 0.045, m["rust"], rot=(0, math.radians(90), 0)))
    for x in (-0.5, 0.5):
        parts.append(beam(f"{name}_leg_{x}", (x, 0, 0), (x * 0.7, 0, 0.55),
                          0.05, m["wood"]))
    obj = join(parts, name, smooth=False)
    uv_unwrap(obj)
    return obj


def build_dish(name: str, mats):
    m = mats
    parts = [
        cone(name + "_base", (0, 0, 0.08), 0.55, 0.45, 0.16, m["concrete"], verts=12),
        beam(name + "_pole", (0, 0, 0.1), (0, 0, 1.55), 0.08, m["metal"]),
    ]
    parts.append(cone(name + "_dish", (0, 0.25, 1.65), 0.92, 0.10, 0.34,
                      m["metal"], rot=(math.radians(-65), 0, 0), verts=20))
    parts.append(beam(name + "_feed", (0, 0, 1.55), (0, 0.72, 1.82), 0.025, m["rust"]))
    parts.append(ico(name + "_horn", (0, 0.74, 1.83), 0.07, m["rust"], subdiv=1))
    obj = join(parts, name, smooth=False)
    uv_unwrap(obj)
    return obj


# ----------------------------------------------------------------------- pipeline

def add_lod1(source, ratio: float = 0.32):
    lod = source.copy()
    lod.data = source.data.copy()
    lod.name = source.name + "_LOD1"
    lod.data.name = lod.name + "_Mesh"
    bpy.context.collection.objects.link(lod)
    bpy.context.view_layer.objects.active = lod
    bpy.ops.object.select_all(action="DESELECT")
    lod.select_set(True)
    decimate = lod.modifiers.new("Decimate", "DECIMATE")
    decimate.ratio = ratio
    bpy.ops.object.modifier_apply(modifier=decimate.name)
    return lod


def triangle_count(obj) -> int:
    obj.data.calc_loop_triangles()
    return len(obj.data.loop_triangles)


def export_fbx(obj, path: str) -> None:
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


def process(name: str, category: str, builder, lod: bool = False,
            lod_ratio: float = 0.32) -> dict:
    reset_scene()
    mats = materials_library()
    obj = builder(name, mats)
    obj.name = name
    width, depth, height = obj.dimensions
    triangles = triangle_count(obj)
    lod_obj = add_lod1(obj, lod_ratio) if lod else None
    lod_triangles = triangle_count(lod_obj) if lod_obj else 0

    blend_dir = os.path.join(SRC, category)
    os.makedirs(blend_dir, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(blend_dir, name + ".blend"))

    export_dir = os.path.join(EXPORTS, category)
    export_fbx(obj, os.path.join(export_dir, name + ".fbx"))
    if lod_obj is not None:
        export_fbx(lod_obj, os.path.join(export_dir, name + "_LOD1.fbx"))

    record = {
        "name": name,
        "category": category,
        "blend": os.path.relpath(os.path.join(blend_dir, name + ".blend"), PROJECT),
        "fbx": os.path.relpath(os.path.join(export_dir, name + ".fbx"), PROJECT),
        "lod1_fbx": (os.path.relpath(os.path.join(export_dir, name + "_LOD1.fbx"), PROJECT)
                     if lod_obj else None),
        "width_m": round(width, 3),
        "depth_m": round(depth, 3),
        "height_m": round(height, 3),
        "triangles": triangles,
        "lod1_triangles": lod_triangles,
        "materials": [m.name for m in obj.data.materials if m],
    }
    print("BUILT", name, record["width_m"], record["depth_m"], record["height_m"],
          triangles, "lod1", lod_triangles)
    return record


def main() -> None:
    print("LAST SIGNAL Phase 4 asset generation starting")
    print("Blender", bpy.app.version_string)

    specs = [
        ("VEG_Palm_A", "Vegetation",
         lambda n, m: build_palm(n, 7.5, 9, 3.4, 0.85, m, 11), True, 0.35),
        ("VEG_Palm_B", "Vegetation",
         lambda n, m: build_palm(n, 11.5, 11, 4.6, 1.25, m, 12), True, 0.35),
        ("VEG_Banyan_A", "Vegetation",
         lambda n, m: build_banyan(n, m), True, 0.30),
        ("VEG_FernTree_A", "Vegetation",
         lambda n, m: build_fern_tree(n, m), True, 0.35),
        ("VEG_Fern_A", "Vegetation",
         lambda n, m: build_fern(n, m), False),
        ("VEG_Bush_A", "Vegetation",
         lambda n, m: build_bush(n, m), False),
        ("VEG_GrassClump_A", "Vegetation",
         lambda n, m: build_grass(n, m), False),
        ("VEG_Mangrove_A", "Vegetation",
         lambda n, m: build_mangrove(n, m), True, 0.35),
        ("ROCK_Basalt_A", "Rocks",
         lambda n, m: build_rock(n, 1.0, 1.8, 21, m), False),
        ("ROCK_Basalt_B", "Rocks",
         lambda n, m: build_rock(n, 1.8, 3.2, 22, m), False),
        ("ROCK_Coastal_A", "Rocks",
         lambda n, m: build_rock(n, 0.55, 0.9, 23, m, smooth=True), False),
        ("CLIFF_Basalt_A", "Rocks",
         lambda n, m: build_cliff(n, m), False),
        ("ENV_DistantRidge_A", "Environment",
         lambda n, m: build_distant_ridge(n, m), False),
        ("PROP_Driftwood_Log_A", "Props",
         lambda n, m: build_driftwood(n, m, 4.0, 31), False),
        ("PROP_Driftwood_Branch_A", "Props",
         lambda n, m: build_driftwood(n, m, 1.6, 32), False),
        ("PROP_Beach_Marker_A", "BeachProps",
         lambda n, m: build_beach_marker(n, m), False),
        ("PROP_Beach_Planks_A", "BeachProps",
         lambda n, m: build_beach_planks(n, m), False),
        ("PROP_Beach_Buoy_A", "BeachProps",
         lambda n, m: build_beach_buoy(n, m), False),
        ("STR_Timber_Stilt_A", "Structures",
         lambda n, m: build_stilt_hut(n, m), False),
        ("STR_Timber_Walkway_A", "Structures",
         lambda n, m: build_walkway(n, m), False),
        ("STR_Timber_WaterTower_A", "Structures",
         lambda n, m: build_water_tower(n, m), False),
        ("STR_Meridian_Wall_A", "Structures",
         lambda n, m: build_concrete_wall(n, m), False),
        ("STR_Meridian_Floor_A", "Structures",
         lambda n, m: build_concrete_floor(n, m), False),
        ("COM_Relay_Mast_A", "Communication",
         lambda n, m: build_relay_mast(n, m), False),
        ("COM_Equipment_Cabinet_A", "Communication",
         lambda n, m: build_cabinet(n, m), False),
        ("COM_Cable_Spool_A", "Communication",
         lambda n, m: build_cable_spool(n, m), False),
        ("COM_Antenna_Dish_A", "Communication",
         lambda n, m: build_dish(n, m), False),
    ]

    records = []
    for spec in specs:
        name, category, builder, lod = spec[:4]
        ratio = spec[4] if len(spec) > 4 else 0.32
        records.append(process(name, category, builder, lod, ratio))

    manifest_path = os.path.join(EXPORTS, "PHASE4_CUSTOM_ASSET_REGISTER.json")
    os.makedirs(EXPORTS, exist_ok=True)
    with open(manifest_path, "w", encoding="utf-8") as handle:
        json.dump({
            "generated_by": "UnityProject/Tools/Blender/generate_environment_assets.py",
            "blender": bpy.app.version_string,
            "units": "metres",
            "assets": records,
        }, handle, indent=2)
    print("WROTE", manifest_path, "assets", len(records))


if __name__ == "__main__":
    main()
