#!/usr/bin/env python3
"""LAST SIGNAL Phase 5 - species-informed procedural vegetation library.

Builds twelve distinct assets with authored trunk/root/branch/crown structure
and species-specific leaf atlases. Each asset is exported at LOD0/1/2 and
rendered for evidence. Geometry is original; the botanical reference record is
in Documentation/05_Production/PHASE_5_BOTANICAL_RESEARCH.md.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/Phase5/generate_phase5_vegetation.py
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
BLEND_DIR = ROOT / "Assets_Custom/Blender/Phase5/Vegetation"
FBX_DIR = ROOT / "Assets_Custom/Exports/Phase5/Vegetation"
EVIDENCE = ROOT / "Documentation/04_Audit/Evidence/Phase5/vegetation"
ATLAS_DIR = ROOT / "UnityProject/Assets/_Project/Art/Textures/Phase5/Vegetation"
BARK_DIR = ROOT / "UnityProject/Assets/_Project/Art/Textures/Custom"
REGISTER = ROOT / "Assets_Custom/Exports/PHASE5_VEGETATION_REGISTER.json"
VALIDATION = ROOT / "Assets_Custom/Exports/PHASE5_VEGETATION_VALIDATION.txt"

INSET = 0.012


# --------------------------------------------------------------------- scene

def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 800
    scene.render.resolution_y = 800
    scene.render.film_transparent = False
    scene.render.image_settings.file_format = "PNG"
    scene.view_settings.view_transform = "AgX"
    scene.view_settings.look = "AgX - Medium High Contrast"


def material(name, color, texture=None, normal=None, roughness=0.8,
             alpha=False, emission=None):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    mat.diffuse_color = (*color, 1.0)
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = 0.0
    if texture:
        image = bpy.data.images.load(str(texture), check_existing=True)
        tex = nodes.new("ShaderNodeTexImage")
        tex.image = image
        tex.interpolation = "Linear"
        tex.location = (-520, 260)
        links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
        if alpha:
            links.new(tex.outputs["Alpha"], bsdf.inputs["Alpha"])
    else:
        bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    if normal and Path(normal).exists():
        nimage = bpy.data.images.load(str(normal), check_existing=True)
        nimage.colorspace_settings.name = "Non-Color"
        ntex = nodes.new("ShaderNodeTexImage")
        ntex.image = nimage
        ntex.location = (-520, -20)
        nrm = nodes.new("ShaderNodeNormalMap")
        nrm.location = (-220, -20)
        nrm.inputs["Strength"].default_value = 0.8
        links.new(ntex.outputs["Color"], nrm.inputs["Color"])
        links.new(nrm.outputs["Normal"], bsdf.inputs["Normal"])
    if alpha:
        bsdf.inputs["Alpha"].default_value = 1.0
        try:
            mat.surface_render_method = "DITHERED"
        except Exception:
            pass
        try:
            mat.use_transparency_overlap = False
        except Exception:
            pass
    if emission:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = 1.5
    return mat


def assign(obj, mat):
    obj.data.materials.append(mat)


def mesh_object(name, verts, faces, mat, uvs=None):
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    assign(obj, mat)
    if uvs:
        layer = mesh.uv_layers.new(name="UVMap")
        for poly in mesh.polygons:
            for loop_index in poly.loop_indices:
                layer.data[loop_index].uv = uvs[mesh.loops[loop_index].vertex_index]
    return obj


def add_tube(name, points, radii, sides, mat, cap=True):
    points = [Vector(p) for p in points]
    verts, faces = [], []
    rings = []
    for i, p in enumerate(points):
        if i == 0:
            direction = (points[1] - points[0])
        elif i == len(points) - 1:
            direction = (points[-1] - points[-2])
        else:
            direction = (points[i + 1] - points[i - 1])
        direction = direction.normalized() if direction.length > 1e-8 else Vector((0, 0, 1))
        ref = Vector((0, 0, 1)) if abs(direction.z) < 0.92 else Vector((1, 0, 0))
        side = direction.cross(ref)
        if side.length < 1e-5:
            side = direction.cross(Vector((0, 1, 0)))
        side.normalize()
        other = direction.cross(side).normalized()
        ring = []
        for k in range(sides):
            angle = math.tau * k / sides
            offset = side * (math.cos(angle) * radii[i]) + other * (math.sin(angle) * radii[i])
            ring.append(len(verts))
            verts.append(tuple(p + offset))
        rings.append(ring)
    for i in range(len(rings) - 1):
        for k in range(sides):
            a = rings[i][k]
            b = rings[i][(k + 1) % sides]
            c = rings[i + 1][(k + 1) % sides]
            d = rings[i + 1][k]
            faces.append((a, b, c, d))
    if cap:
        faces.append(tuple(reversed(rings[0])))
        faces.append(tuple(rings[-1]))
    return mesh_object(name, verts, faces, mat)


def add_card(name, center, width, height, yaw, tilt, uv_cell, mat):
    # Vertical plane with its base at the local origin, then tilted outward.
    verts = [(-width * 0.5, 0, 0), (width * 0.5, 0, 0),
             (width * 0.5, 0, height), (-width * 0.5, 0, height)]
    rot = Euler((tilt, 0.0, yaw), "XYZ").to_matrix()
    verts = [tuple(rot @ Vector(v) + Vector(center)) for v in verts]
    u0, v0, u1, v1 = uv_cell
    uvs = {0: (u0, v0), 1: (u1, v0), 2: (u1, v1), 3: (u0, v1)}
    return mesh_object(name, verts, [(0, 1, 2, 3)], mat, uvs)


def uv_cell(index):
    col, row = index % 2, index // 2
    u0 = col * 0.5 + INSET
    v0 = (1 - row) * 0.5 + INSET
    return (u0, v0, u0 + 0.5 - 2 * INSET, v0 + 0.5 - 2 * INSET)


def add_uv_sphere(name, center, radius, mat, segments=8, rings=5, scale=(1, 1, 1)):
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


# ------------------------------------------------------------------ builders

class Builder:
    def __init__(self, spec, lod):
        self.spec = spec
        self.lod = lod
        self.rng = random.Random(spec["seed"] + lod * 1000)
        self.bark = material(spec["bark_mat"], spec["bark_color"],
                             BARK_DIR / spec.get("bark_texture", "TEX_Bark_Jungle_2K.png"),
                             BARK_DIR / spec.get("bark_normal", "TEX_Bark_Jungle_2K_N.png"),
                             roughness=0.88)
        self.leaf = material(spec["leaf_mat"], (0.20, 0.42, 0.18),
                             ATLAS_DIR / spec["atlas"], roughness=0.68, alpha=True)
        self.flower = material("MAT_Flower", (0.86, 0.72, 0.24), roughness=0.55)
        self.fruit = material("MAT_Fruit", (0.36, 0.28, 0.12), roughness=0.6)
        self.objects = []
        self.cluster_index = 0

    def keep(self, obj):
        self.objects.append(obj)
        return obj

    def trunk(self, height, base_radius, top_radius, bend, lean_y=0.0):
        segments = 7 if self.lod == 0 else (5 if self.lod == 1 else 3)
        points, radii = [], []
        for i in range(segments + 1):
            t = i / segments
            x = bend * (t ** 1.7)
            y = lean_y * (t ** 1.5)
            z = height * t
            points.append((x, y, z))
            radii.append(base_radius * (1 - t) + top_radius * t)
        self.keep(add_tube(self.spec["name"] + "_Trunk", points, radii,
                           8 if self.lod == 0 else (6 if self.lod == 1 else 4),
                           self.bark))
        return points, radii

    def trunk_point(self, points, t):
        f = t * (len(points) - 1)
        i = min(int(f), len(points) - 2)
        a = f - i
        return Vector(points[i]).lerp(Vector(points[i + 1]), a)

    def branch(self, start, direction, length, radius, mat=None, taper=0.42,
               sides=6, segments=2):
        mat = mat or self.bark
        start = Vector(start)
        direction = Vector(direction).normalized()
        points, radii = [start], [radius]
        for i in range(1, segments + 1):
            t = i / segments
            p = start + direction * (length * t)
            p.z += -0.10 * length * t * t
            points.append(p)
            radii.append(radius * (1 - (1 - taper) * t))
        self.keep(add_tube(self.spec["name"] + "_Branch", points, radii,
                           sides if self.lod == 0 else max(4, sides - 2), mat))

    def leaf_cluster(self, center, size, count=None, tilt_range=(0.18, 0.62),
                     outward=None):
        if count is None:
            count = 3 if self.lod == 0 else (2 if self.lod == 1 else 1)
        size *= (1.0 if self.lod == 0 else (1.25 if self.lod == 1 else 1.65))
        for i in range(count):
            if outward is not None:
                # A card only reads as a leaf mass when its normal points away
                # from the crown centre. Random yaw left many cards edge-on.
                base = math.atan2(center[1] - outward[1],
                                  center[0] - outward[0]) - math.pi * 0.5
                yaw = base + self.rng.uniform(-0.65, 0.65)
            else:
                yaw = self.rng.uniform(0, math.tau)
            tilt = self.rng.uniform(*tilt_range)
            cell = self.rng.randrange(4)
            self.cluster_index += 1
            self.keep(add_card(self.spec["name"] + "_Leaf" + str(self.cluster_index),
                              center, size * self.rng.uniform(0.8, 1.25),
                              size * self.rng.uniform(0.8, 1.25),
                              yaw, tilt, uv_cell(cell), self.leaf))

    def crown_fill(self, center, radius_xy, radius_z, count, size):
        mult = 1.0 if self.lod == 0 else (0.58 if self.lod == 1 else 0.24)
        count = max(8, int(count * mult))
        for _ in range(count):
            theta = self.rng.uniform(0, math.tau)
            phi = math.acos(self.rng.uniform(-1, 1))
            r = radius_xy * (0.38 + 0.62 * self.rng.random() ** 0.45)
            point = Vector((center[0] + r * math.sin(phi) * math.cos(theta),
                            center[1] + r * math.sin(phi) * math.sin(theta),
                            center[2] + radius_z * math.cos(phi) * 0.9))
            self.leaf_cluster(point, size, 3 if self.lod == 0 else 1,
                              outward=center)
        # A dense outer shell gives the silhouette its species shape. Cards
        # face outward, with a second horizontal layer to fill the crown when
        # seen from above or from the gameplay camera.
        shell = max(18, int(count * 0.45))
        for _ in range(shell):
            theta = self.rng.uniform(0, math.tau)
            band = self.rng.uniform(-0.55, 0.85)
            point = Vector((center[0] + radius_xy * 0.94 * math.cos(theta),
                            center[1] + radius_xy * 0.94 * math.sin(theta),
                            center[2] + radius_z * band))
            self.leaf_cluster(point, size * 1.02, 2 if self.lod == 0 else 1,
                              tilt_range=(0.12, 0.48), outward=center)
        for _ in range(max(5, int(shell * 0.18))):
            point = Vector((center[0] + self.rng.uniform(-radius_xy, radius_xy) * 0.55,
                            center[1] + self.rng.uniform(-radius_xy, radius_xy) * 0.55,
                            center[2] + radius_z * 0.75))
            self.leaf_cluster(point, size * 1.15, 1,
                              tilt_range=(0.75, 1.15), outward=center)

    def buttress(self, count, reach, height):
        for i in range(count):
            angle = math.tau * i / count + self.rng.uniform(-0.15, 0.15)
            outer = Vector((math.cos(angle) * reach, math.sin(angle) * reach, 0.05))
            inner = Vector((math.cos(angle) * 0.25, math.sin(angle) * 0.25, height))
            mid = inner.lerp(outer, 0.55)
            mid.z = height * 0.42
            self.keep(add_tube(self.spec["name"] + "_Buttress",
                               [inner, mid, outer],
                               [0.34, 0.24, 0.10], 4 if self.lod else 5, self.bark))

    def prop_roots(self, count, reach, start_height):
        for i in range(count):
            angle = math.tau * i / count + self.rng.uniform(-0.2, 0.2)
            start = Vector((math.cos(angle) * 0.15, math.sin(angle) * 0.15, start_height))
            out = Vector((math.cos(angle) * reach, math.sin(angle) * reach, 0.02))
            mid = start.lerp(out, 0.55)
            mid.z = start_height * 0.55
            self.keep(add_tube(self.spec["name"] + "_PropRoot",
                               [start, mid, out], [0.12, 0.09, 0.05], 5, self.bark))

    def palm_crown(self, top, height, frond_count, frond_length, frond_width):
        mult = 1.0 if self.lod == 0 else (0.6 if self.lod == 1 else 0.3)
        count = max(5, int(frond_count * mult))
        for i in range(count):
            yaw = math.tau * i / count + self.rng.uniform(-0.12, 0.12)
            droop = self.rng.uniform(1.05, 1.55)
            base = Vector((top.x, top.y, top.z - self.rng.uniform(0, 0.25)))
            for v in range(2 if self.lod == 0 else 1):
                card_yaw = yaw + (0.10 if v == 0 else -0.10)
                card = add_card(self.spec["name"] + "_Frond", base,
                                frond_width, frond_length, card_yaw, droop,
                                uv_cell(self.rng.randrange(4)), self.leaf)
                self.keep(card)
        if self.lod == 0:
            # Upright inner fronds stop the crown reading as a flat umbrella.
            for i in range(max(4, count // 3)):
                yaw = math.tau * i / max(4, count // 3)
                base = Vector((top.x, top.y, top.z + 0.12))
                self.keep(add_card(self.spec["name"] + "_FrondInner", base,
                                   frond_width * 0.85, frond_length * 0.78,
                                   yaw, self.rng.uniform(0.65, 0.95),
                                   uv_cell(self.rng.randrange(4)), self.leaf))
        if self.spec.get("fruit") == "coconut":
            for i in range(4):
                a = math.tau * i / 4 + 0.4
                self.keep(add_uv_sphere(self.spec["name"] + "_Coconut",
                                        (top.x + math.cos(a) * 0.42,
                                         top.y + math.sin(a) * 0.42,
                                         top.z - 0.35),
                                        0.20, self.fruit, 7, 4, (1, 1, 0.9)))

    def flowers(self, center, count, radius, color_mat):
        for i in range(count):
            a = self.rng.uniform(0, math.tau)
            r = self.rng.uniform(0, radius)
            self.keep(add_uv_sphere(self.spec["name"] + "_Flower",
                                    (center[0] + math.cos(a) * r,
                                     center[1] + math.sin(a) * r,
                                     center[2] + self.rng.uniform(-0.5, 0.5)),
                                    0.10, color_mat, 5, 3))

    def build(self):
        s = self.spec
        h = s["height"]
        lod_scale = 1.0 if self.lod == 0 else (1.0 if self.lod == 1 else 0.95)
        if s["form"] == "palm":
            bend = s.get("bend", 1.2)
            points, radii = self.trunk(h, s["base_radius"], s["top_radius"], bend)
            top = Vector(points[-1])
            self.palm_crown(top, h, s["fronds"], s["frond_length"], s["frond_width"])
            return
        if s["form"] == "rosette":
            self.rosette(s)
            return
        if s["form"] == "liana":
            self.liana(s)
            return
        if s["form"] == "shrub":
            self.shrub(s)
            return

        points, radii = self.trunk(h, s["base_radius"], s["top_radius"],
                                   s.get("bend", 0.4), s.get("lean_y", 0.0))
        if s.get("buttress"):
            self.buttress(s["buttress"], s["buttress_reach"], s["buttress_height"])
        if s.get("prop_roots"):
            self.prop_roots(s["prop_roots"], s.get("prop_reach", 1.6), 1.2)

        crown_base = h * s.get("crown_base", 0.55)
        crown_height = h * s.get("crown_height", 0.40)
        crown_radius = s.get("crown_radius", 4.0)
        branch_levels = s.get("branch_levels", 3)
        primaries = s.get("primaries", 5)
        for level in range(branch_levels):
            lt = level / max(branch_levels - 1, 1)
            z = crown_base + crown_height * (0.12 + 0.78 * lt)
            count = max(2, primaries - level)
            if self.lod == 2:
                count = max(2, count // 2)
            for i in range(count):
                angle = math.tau * i / count + level * 1.2 + self.rng.uniform(-0.3, 0.3)
                start = self.trunk_point(points, min(0.98, z / h))
                spread = 0.55 + 0.65 * (1 - lt)
                direction = Vector((math.cos(angle) * spread,
                                    math.sin(angle) * spread,
                                    0.55 + 0.25 * lt))
                length = crown_radius * self.rng.uniform(0.55, 0.95)
                self.branch(start, direction, length,
                            max(0.05, s["top_radius"] * (0.9 - 0.15 * level)),
                            segments=2 if self.lod == 0 else 1)
                tip = start + direction.normalized() * length
                tip.z -= 0.10 * length
                self.leaf_cluster(tip, s["leaf_size"], 3 if self.lod == 0 else 1,
                                  outward=(0, 0, tip.z))
                if self.lod == 0 and level < branch_levels - 1:
                    for k in range(2):
                        sub = start + direction.normalized() * (length * (0.45 + 0.2 * k))
                        a2 = angle + (0.9 if k == 0 else -0.9)
                        d2 = Vector((math.cos(a2) * 0.7, math.sin(a2) * 0.7, 0.55))
                        self.branch(sub, d2, length * 0.55,
                                    max(0.035, s["top_radius"] * 0.45), segments=1)
                        self.leaf_cluster(sub + d2.normalized() * length * 0.55,
                                          s["leaf_size"] * 0.9, 2,
                                          outward=(0, 0, sub.z))

        center = (0, 0, crown_base + crown_height * 0.5)
        self.crown_fill(center, crown_radius, crown_height * 0.6,
                        s.get("crown_clusters", 90), s["leaf_size"])
        # Cap the upper branches so the silhouette does not sprout isolated
        # leaf cards above the canopy.
        self.crown_fill((0, 0, h * 0.93), crown_radius * 0.55, h * 0.055,
                        max(24, s.get("crown_clusters", 90) // 4),
                        s["leaf_size"] * 0.92)

        if s.get("fruit") == "jackfruit":
            for i in range(5):
                z = h * self.rng.uniform(0.22, 0.48)
                a = self.rng.uniform(0, math.tau)
                p = self.trunk_point(points, z / h)
                self.keep(add_uv_sphere(self.spec["name"] + "_Jackfruit",
                                        (p.x + math.cos(a) * 0.32, p.y + math.sin(a) * 0.32, z),
                                        0.32, self.fruit, 8, 5, (1.0, 0.8, 1.35)))
        if s.get("fruit") == "kapok_pod":
            for i in range(7):
                p = self.trunk_point(points, self.rng.uniform(0.55, 0.85))
                a = self.rng.uniform(0, math.tau)
                self.keep(add_uv_sphere(self.spec["name"] + "_Pod",
                                        (p.x + math.cos(a) * 1.5, p.y + math.sin(a) * 1.5,
                                         p.z + self.rng.uniform(-1, 1)),
                                        0.22, self.fruit, 6, 4, (0.8, 0.8, 1.8)))
        if s.get("flowers"):
            self.flowers((0, 0, crown_base + crown_height * 0.7),
                         14 if self.lod == 0 else 4, crown_radius * 0.7, self.flower)
        if s.get("winged_fruit"):
            for i in range(10):
                p = self.trunk_point(points, self.rng.uniform(0.7, 0.95))
                self.keep(add_uv_sphere(self.spec["name"] + "_WingedFruit",
                                        (p.x + self.rng.uniform(-2, 2),
                                         p.y + self.rng.uniform(-2, 2),
                                         p.z + self.rng.uniform(-2, 2)),
                                        0.13, self.fruit, 5, 3, (1.6, 0.3, 0.8)))

    def rosette(self, s):
        crown_z = s.get("crown_z", 0.35)
        if crown_z > 0.45:
            # Tree ferns have a real fibrous trunk; the first pass placed the
            # crown in mid-air. Taper it into a small root flare at the ground.
            points = [(0, 0, 0), (0.05, 0, crown_z * 0.45), (0.10, 0, crown_z)]
            self.keep(add_tube(s["name"] + "_Caulderon", points,
                               [s.get("trunk_radius", 0.16) * 1.35,
                                s.get("trunk_radius", 0.16),
                                s.get("trunk_radius", 0.16) * 0.85],
                               6 if self.lod == 0 else 4, self.bark))
            for i in range(6):
                a = math.tau * i / 6
                self.keep(add_tube(s["name"] + "_Root",
                                   [(0, 0, crown_z * 0.12),
                                    (math.cos(a) * 0.28, math.sin(a) * 0.28, 0.06),
                                    (math.cos(a) * 0.55, math.sin(a) * 0.55, 0.01)],
                                   [0.07, 0.05, 0.02], 4, self.bark))
        else:
            # King ferns sit on a short woody crown, not on nothing.
            self.keep(add_uv_sphere(s["name"] + "_CrownBase",
                                    (0, 0, crown_z * 0.8), 0.28, self.bark,
                                    7, 4, (1.3, 1.3, 0.7)))
        if self.lod == 0:
            count = s["fronds"]
        elif self.lod == 1:
            count = max(4, s["fronds"] // 2)
        else:
            count = max(3, s["fronds"] // 4)
        for i in range(count):
            yaw = math.tau * i / count + self.rng.uniform(-0.2, 0.2)
            tilt = self.rng.uniform(0.65, 1.25)
            base = (0, 0, crown_z)
            self.keep(add_card(s["name"] + "_Frond", base,
                               s["frond_width"], s["frond_length"], yaw, tilt,
                               uv_cell(self.rng.randrange(4)), self.leaf))
            if self.lod == 0 and i % 2 == 0:
                # A crossed second card gives the rosette volume from the side.
                self.keep(add_card(s["name"] + "_FrondCross", base,
                                   s["frond_width"] * 0.85, s["frond_length"] * 0.9,
                                   yaw + 0.35, tilt - 0.18,
                                   uv_cell(self.rng.randrange(4)), self.leaf))
        if s.get("flowers"):
            self.flowers((0, 0, crown_z + 0.2), 5, 0.5, self.flower)

    def liana(self, s):
        # Twisting helical stem with compound-leaf clusters and hanging pods.
        segments = 26 if self.lod == 0 else (16 if self.lod == 1 else 8)
        points, radii = [], []
        for i in range(segments + 1):
            t = i / segments
            angle = t * math.tau * 1.8
            points.append((math.cos(angle) * 0.38 * (0.4 + t),
                           math.sin(angle) * 0.38 * (0.4 + t),
                           t * s["height"]))
            radii.append(0.10 * (1 - 0.55 * t))
        self.keep(add_tube(s["name"] + "_Stem", points, radii, 5, self.bark))
        count = 28 if self.lod == 0 else (12 if self.lod == 1 else 5)
        for i in range(count):
            t = (i + 0.5) / count
            p = Vector(points[min(len(points) - 1, int(t * len(points)))])
            angle = self.rng.uniform(0, math.tau)
            self.leaf_cluster((p.x + math.cos(angle) * 0.5,
                               p.y + math.sin(angle) * 0.5, p.z),
                              s["leaf_size"], 2 if self.lod == 0 else 1)
        for i in range(4 if self.lod == 0 else 1):
            p = Vector(points[self.rng.randrange(len(points) // 2, len(points))])
            self.keep(add_uv_sphere(s["name"] + "_Pod",
                                    (p.x, p.y, p.z - 0.5), 0.16, self.fruit,
                                    6, 4, (0.7, 0.7, 3.0)))

    def shrub(self, s):
        stems = s.get("stems", 4)
        for i in range(stems):
            angle = math.tau * i / stems + self.rng.uniform(-0.2, 0.2)
            start = Vector((math.cos(angle) * 0.1, math.sin(angle) * 0.1, 0))
            direction = Vector((math.cos(angle) * 0.55, math.sin(angle) * 0.55, 1.0))
            length = s["height"] * self.rng.uniform(0.65, 1.0)
            self.branch(start, direction, length, 0.06, taper=0.35,
                        sides=5, segments=2)
            tip = start + direction.normalized() * length
            self.leaf_cluster(tip, s["leaf_size"], 3 if self.lod == 0 else 1)
        self.crown_fill((0, 0, s["height"] * 0.55), s.get("crown_radius", 1.4),
                        s["height"] * 0.45, s.get("crown_clusters", 35),
                        s["leaf_size"])
        if s.get("berries"):
            for i in range(12 if self.lod == 0 else 3):
                a = self.rng.uniform(0, math.tau)
                r = self.rng.uniform(0.2, s.get("crown_radius", 1.4))
                self.keep(add_uv_sphere(s["name"] + "_Berry",
                                        (math.cos(a) * r, math.sin(a) * r,
                                         self.rng.uniform(0.5, s["height"])),
                                        0.055, self.fruit, 5, 3))
        if s.get("flowers"):
            self.flowers((0, 0, s["height"] * 0.7), 6, 1.0, self.flower)


# ---------------------------------------------------------------- definitions

SPECS = [
    {
        "name": "VEG_Hora_A", "form": "tree", "height": 26.0, "base_radius": 0.62,
        "top_radius": 0.18, "bend": 1.1, "crown_base": 0.58, "crown_height": 0.36,
        "crown_radius": 7.2, "branch_levels": 3, "primaries": 6, "leaf_size": 1.25,
        "crown_clusters": 420, "bark_mat": "MAT_Bark_Hora", "leaf_mat": "MAT_Leaf_Hora",
        "bark_color": (0.30, 0.24, 0.17), "atlas": "TEX_Leaf_Hora_1K.png",
        "buttress": 6, "buttress_reach": 1.7, "buttress_height": 2.4,
        "winged_fruit": True, "seed": 11,
        "scientific_name": "Dipterocarpus zeylanicus", "common_names": "Hora; Sri Lankan rosewood",
        "origin": "Sri Lanka", "habitat": "lowland wet evergreen forest",
        "provenance": "Original LAST SIGNAL procedural interpretation of Dipterocarpus zeylanicus; not a scan",
    },
    {
        "name": "VEG_Na_A", "form": "tree", "height": 16.0, "base_radius": 0.38,
        "top_radius": 0.12, "bend": 0.35, "crown_base": 0.38, "crown_height": 0.56,
        "crown_radius": 4.6, "branch_levels": 4, "primaries": 5, "leaf_size": 0.95,
        "crown_clusters": 480, "bark_mat": "MAT_Bark_Na", "leaf_mat": "MAT_Leaf_Na",
        "bark_color": (0.26, 0.22, 0.18), "atlas": "TEX_Leaf_Na_1K.png",
        "flowers": True, "seed": 21,
        "scientific_name": "Mesua ferrea", "common_names": "Na; Ceylon ironwood",
        "origin": "Sri Lanka, India, Southeast Asia", "habitat": "wet evergreen forest and river banks",
        "provenance": "Original LAST SIGNAL procedural interpretation of Mesua ferrea; not a scan",
    },
    {
        "name": "VEG_Jakfruit_A", "form": "tree", "height": 12.0, "base_radius": 0.42,
        "top_radius": 0.14, "bend": 0.5, "crown_base": 0.35, "crown_height": 0.55,
        "crown_radius": 5.0, "branch_levels": 3, "primaries": 5, "leaf_size": 1.15,
        "crown_clusters": 380, "bark_mat": "MAT_Bark_Jakfruit", "leaf_mat": "MAT_Leaf_Jakfruit",
        "bark_color": (0.34, 0.28, 0.19), "atlas": "TEX_Leaf_Jakfruit_1K.png",
        "fruit": "jackfruit", "seed": 31,
        "scientific_name": "Artocarpus heterophyllus", "common_names": "Jackfruit; Jak",
        "origin": "Western Ghats, India; widely cultivated in Sri Lanka", "habitat": "disturbed lowland forest and village gardens",
        "provenance": "Original LAST SIGNAL procedural interpretation of Artocarpus heterophyllus; not a scan",
    },
    {
        "name": "VEG_Coconut_A", "form": "palm", "height": 14.0, "base_radius": 0.34,
        "top_radius": 0.18, "bend": 2.2, "fronds": 20, "frond_length": 5.2,
        "frond_width": 2.2, "bark_mat": "MAT_Bark_Coconut", "leaf_mat": "MAT_Leaf_Coconut",
        "bark_color": (0.42, 0.35, 0.26), "bark_texture": "TEX_Bark_Palm_2K.png",
        "bark_normal": "TEX_Bark_Palm_2K_N.png", "atlas": "TEX_Leaf_Coconut_1K.png",
        "fruit": "coconut", "seed": 41,
        "scientific_name": "Cocos nucifera", "common_names": "Coconut palm",
        "origin": "Indo-Pacific; widely planted in Sri Lanka", "habitat": "sandy coastal strand and village edges",
        "provenance": "Original LAST SIGNAL procedural interpretation of Cocos nucifera; not a scan",
    },
    {
        "name": "VEG_FishtailPalm_A", "form": "palm", "height": 9.0, "base_radius": 0.24,
        "top_radius": 0.16, "bend": 0.8, "fronds": 14, "frond_length": 3.4,
        "frond_width": 1.5, "bark_mat": "MAT_Bark_FishtailPalm", "leaf_mat": "MAT_Leaf_FishtailPalm",
        "bark_color": (0.16, 0.14, 0.12), "bark_texture": "TEX_Bark_Palm_2K.png",
        "bark_normal": "TEX_Bark_Palm_2K_N.png", "atlas": "TEX_Leaf_FishtailPalm_1K.png",
        "seed": 51,
        "scientific_name": "Caryota urens", "common_names": "Fishtail palm; Kitul",
        "origin": "Sri Lanka and South Asia", "habitat": "wet evergreen forest margins and home gardens",
        "provenance": "Original LAST SIGNAL procedural interpretation of Caryota urens; not a scan",
    },
    {
        "name": "VEG_Kapok_A", "form": "tree", "height": 22.0, "base_radius": 0.72,
        "top_radius": 0.24, "bend": 0.7, "crown_base": 0.52, "crown_height": 0.40,
        "crown_radius": 8.0, "branch_levels": 4, "primaries": 5, "leaf_size": 1.35,
        "crown_clusters": 380, "bark_mat": "MAT_Bark_Kapok", "leaf_mat": "MAT_Leaf_Kapok",
        "bark_color": (0.31, 0.26, 0.20), "atlas": "TEX_Leaf_Kapok_1K.png",
        "buttress": 7, "buttress_reach": 2.4, "buttress_height": 3.4,
        "fruit": "kapok_pod", "seed": 61,
        "scientific_name": "Ceiba pentandra", "common_names": "Kapok; silk-cotton tree",
        "origin": "Neotropics; cultivated across tropical Asia", "habitat": "moist lowland forest and disturbed clearings",
        "provenance": "Original LAST SIGNAL procedural interpretation of Ceiba pentandra; not a scan",
    },
    {
        "name": "VEG_Mangrove_A", "form": "tree", "height": 7.0, "base_radius": 0.30,
        "top_radius": 0.10, "bend": 0.4, "crown_base": 0.35, "crown_height": 0.55,
        "crown_radius": 4.2, "branch_levels": 3, "primaries": 5, "leaf_size": 0.95,
        "crown_clusters": 320, "bark_mat": "MAT_Bark_Mangrove", "leaf_mat": "MAT_Leaf_Mangrove",
        "bark_color": (0.24, 0.21, 0.17), "atlas": "TEX_Leaf_Mangrove_1K.png",
        "prop_roots": 12, "prop_reach": 1.7, "seed": 71,
        "scientific_name": "Rhizophora apiculata", "common_names": "Tall-stilt mangrove",
        "origin": "Indo-Pacific", "habitat": "tidal mudflats and brackish stream mouths",
        "provenance": "Original LAST SIGNAL procedural interpretation of Rhizophora apiculata; not a scan",
    },
    {
        "name": "VEG_TreeFern_A", "form": "rosette", "height": 5.0,
        "fronds": 17, "frond_length": 2.8, "frond_width": 1.3,
        "crown_z": 2.6, "bark_mat": "MAT_Bark_TreeFern", "leaf_mat": "MAT_Leaf_TreeFern",
        "bark_color": (0.19, 0.16, 0.12), "atlas": "TEX_Leaf_TreeFern_1K.png",
        "seed": 81, "trunk_radius": 0.16,
        "scientific_name": "Cyathea gigantea", "common_names": "Giant tree fern",
        "origin": "Sri Lanka, India, Southeast Asia", "habitat": "shaded wet forest ravines",
        "provenance": "Original LAST SIGNAL procedural interpretation of Cyathea gigantea; not a scan",
    },
    {
        "name": "VEG_UnderstoryShrub_A", "form": "shrub", "height": 2.2,
        "leaf_size": 0.55, "crown_radius": 1.3, "crown_clusters": 120, "stems": 4,
        "bark_mat": "MAT_Bark_Na", "leaf_mat": "MAT_Leaf_Understory",
        "bark_color": (0.28, 0.24, 0.18), "atlas": "TEX_Leaf_Understory_1K.png",
        "bark_texture": "TEX_Bark_Jungle_2K.png", "bark_normal": "TEX_Bark_Jungle_2K_N.png",
        "berries": True, "seed": 91,
        "scientific_name": "Psychotria spp.", "common_names": "Wild coffee; understory shrub",
        "origin": "Pantropical", "habitat": "shaded forest understory",
        "provenance": "Original LAST SIGNAL procedural interpretation of Psychotria-type understory shrubs; not a scan",
    },
    {
        "name": "VEG_KingFern_A", "form": "rosette", "height": 1.8,
        "fronds": 16, "frond_length": 2.1, "frond_width": 1.4, "crown_z": 0.25,
        "bark_mat": "MAT_Bark_TreeFern", "leaf_mat": "MAT_Leaf_KingFern",
        "bark_color": (0.22, 0.18, 0.13), "atlas": "TEX_Leaf_KingFern_1K.png",
        "seed": 101,
        "scientific_name": "Angiopteris evecta", "common_names": "King fern; elephant fern",
        "origin": "Sri Lanka, India, Southeast Asia, Pacific", "habitat": "wet shaded ravines and stream banks",
        "provenance": "Original LAST SIGNAL procedural interpretation of Angiopteris evecta; not a scan",
    },
    {
        "name": "VEG_SeaHibiscus_A", "form": "shrub", "height": 3.5,
        "leaf_size": 0.65, "crown_radius": 1.8, "crown_clusters": 140, "stems": 5,
        "bark_mat": "MAT_Bark_Mangrove", "leaf_mat": "MAT_Leaf_SeaHibiscus",
        "bark_color": (0.30, 0.25, 0.19), "atlas": "TEX_Leaf_SeaHibiscus_1K.png",
        "flowers": True, "seed": 111,
        "scientific_name": "Hibiscus tiliaceus", "common_names": "Sea hibiscus; coastal hibiscus",
        "origin": "Indo-Pacific", "habitat": "sandy beach fringe and mangrove margins",
        "provenance": "Original LAST SIGNAL procedural interpretation of Hibiscus tiliaceus; not a scan",
    },
    {
        "name": "VEG_Liana_A", "form": "liana", "height": 9.0, "leaf_size": 1.0,
        "bark_mat": "MAT_Bark_Mangrove", "leaf_mat": "MAT_Leaf_Liana",
        "bark_color": (0.26, 0.21, 0.15), "atlas": "TEX_Leaf_Liana_1K.png",
        "seed": 121,
        "scientific_name": "Entada rheedii", "common_names": "Sea heart; elephant liana",
        "origin": "Tropical Asia, Africa, Australia", "habitat": "forest edges and riverine forest",
        "provenance": "Original LAST SIGNAL procedural interpretation of Entada rheedii; not a scan",
    },
]


# ------------------------------------------------------------------- export

def object_stats():
    tris = 0
    xs, ys, zs = [], [], []
    for obj in bpy.context.scene.objects:
        if obj.type != "MESH":
            continue
        mesh = obj.data
        for poly in mesh.polygons:
            tris += max(0, len(poly.vertices) - 2)
        for v in mesh.vertices:
            co = obj.matrix_world @ v.co
            xs.append(co.x)
            ys.append(co.y)
            zs.append(co.z)
    if not xs:
        return 0, 0, 0, 0
    return tris, max(xs) - min(xs), max(ys) - min(ys), max(zs) - min(zs)


MATERIAL_GROUPS = {
    "MAT_Bark": "BARK",
    "MAT_Leaf": "LEAF",
    "MAT_Fruit": "FRUIT",
    "MAT_Flower": "FLOWER",
}


def join_material_groups(name):
    """Collapse thousands of leaf cards into one mesh per material group.

    Unity would otherwise import one renderer per leaf. Joining preserves the
    per-vertex UVs the foliage shader uses for wind weight, and the object name
    suffix (BARK/LEAF/FRUIT/FLOWER) is what the Unity material binder reads.
    """
    groups = {}
    for obj in list(bpy.context.scene.objects):
        if obj.type != "MESH" or not obj.data.materials:
            continue
        base = obj.data.materials[0].name.split(".")[0]
        group = "OTHER"
        for prefix, label in MATERIAL_GROUPS.items():
            if base.startswith(prefix):
                group = label
                break
        groups.setdefault(group, []).append(obj)

    for group, objects in sorted(groups.items()):
        bpy.ops.object.select_all(action="DESELECT")
        for obj in objects:
            obj.select_set(True)
        bpy.context.view_layer.objects.active = objects[0]
        if len(objects) > 1:
            bpy.ops.object.join()
        joined = bpy.context.view_layer.objects.active
        joined.name = f"{name}_{group}"
        joined.data.name = f"{name}_{group}_Mesh"


def export_fbx(path):
    path.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in bpy.context.scene.objects:
        if obj.type == "MESH":
            obj.select_set(True)
    bpy.ops.export_scene.fbx(
        filepath=str(path), use_selection=True,
        apply_scale_options="FBX_SCALE_ALL", apply_unit_scale=True,
        axis_forward="-Z", axis_up="Y", bake_space_transform=True,
        mesh_smooth_type="FACE", add_leaf_bones=False,
        path_mode="AUTO", embed_textures=False, object_types={"MESH"},
    )


def set_camera_and_light(height, width):
    scene = bpy.context.scene
    # Ground plane
    ground_mat = material("PreviewGround", (0.20, 0.22, 0.17), roughness=0.95)
    mesh_object("PreviewGround", [(-30, -30, 0), (30, -30, 0), (30, 30, 0), (-30, 30, 0)],
                [(0, 1, 2, 3)], ground_mat)
    # Sun
    light_data = bpy.data.lights.new("Sun", "SUN")
    light_data.energy = 3.2
    light_data.angle = math.radians(8)
    light = bpy.data.objects.new("Sun", light_data)
    bpy.context.collection.objects.link(light)
    light.rotation_euler = (math.radians(52), 0, math.radians(-38))
    # Fill
    fill_data = bpy.data.lights.new("Fill", "AREA")
    fill_data.energy = 700
    fill_data.size = 8
    fill = bpy.data.objects.new("Fill", fill_data)
    bpy.context.collection.objects.link(fill)
    fill.location = (-height * 0.8, -height * 0.8, height * 0.7)
    fill.rotation_euler = (math.radians(55), 0, math.radians(-135))
    # Camera
    cam_data = bpy.data.cameras.new("Camera")
    cam_data.lens = 50
    cam = bpy.data.objects.new("Camera", cam_data)
    bpy.context.collection.objects.link(cam)
    scene.camera = cam
    distance = max(height, width) * 1.35
    cam.location = (distance * 0.85, -distance * 0.95, max(height * 0.55, 2.0))
    direction = Vector((0, 0, height * 0.48)) - cam.location
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    # World
    world = bpy.data.worlds.new("PreviewWorld")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.30, 0.38, 0.48, 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 0.65
    scene.world = world
    scene.render.filepath = ""


def render_preview(path, height, width):
    set_camera_and_light(height, width)
    scene = bpy.context.scene
    scene.render.resolution_x = 800
    scene.render.resolution_y = 800
    scene.render.resolution_percentage = 100
    scene.render.filepath = str(path)
    if hasattr(scene, "eevee"):
        try:
            scene.eevee.taa_render_samples = 24
        except Exception:
            pass
    bpy.ops.render.render(write_still=True)


# --------------------------------------------------------------------- main

def build_one(spec):
    stats = {}
    for lod in (0, 1, 2):
        reset_scene()
        builder = Builder(spec, lod)
        builder.build()
        join_material_groups(spec["name"])
        tris, width, depth, height = object_stats()
        stats[lod] = {"triangles": tris, "width": width, "depth": depth, "height": height}
        suffix = "" if lod == 0 else f"_LOD{lod}"
        export_fbx(FBX_DIR / f"{spec['name']}{suffix}.fbx")
        if lod == 0:
            BLEND_DIR.mkdir(parents=True, exist_ok=True)
            bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_DIR / f"{spec['name']}.blend"))
            render_preview(EVIDENCE / f"{spec['name']}.png", height, max(width, depth))
    return stats


def validate(records):
    lines = ["LAST SIGNAL PHASE 5 VEGETATION VALIDATION", ""]
    failures = 0
    for record in records:
        for key in ("fbx", "lod1_fbx", "lod2_fbx", "blend"):
            path = ROOT / record[key]
            ok = path.exists() and path.stat().st_size > 1024
            lines.append(("PASS  " if ok else "FAIL  ") + f"{record['name']} {key}: {path}")
            if not ok:
                failures += 1
        if record["triangles"] <= record["lod1_triangles"]:
            lines.append(f"FAIL  {record['name']} LOD1 triangle count is not lower")
            failures += 1
        if record["lod1_triangles"] <= record["lod2_triangles"]:
            lines.append(f"FAIL  {record['name']} LOD2 triangle count is not lower")
            failures += 1
    lines.append("")
    lines.append(f"SUMMARY: {failures} failures")
    lines.append("RESULT: " + ("PASS" if failures == 0 else "FAIL"))
    VALIDATION.write_text("\n".join(lines) + "\n")
    return failures


def main():
    BLEND_DIR.mkdir(parents=True, exist_ok=True)
    FBX_DIR.mkdir(parents=True, exist_ok=True)
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    records = []
    for spec in SPECS:
        print(f"[PHASE5] building {spec['name']}")
        stats = build_one(spec)
        records.append({
            "name": spec["name"],
            "category": "Vegetation",
            "scientific_name": spec["scientific_name"],
            "common_names": spec["common_names"],
            "origin": spec["origin"],
            "habitat": spec["habitat"],
            "blend": str((BLEND_DIR / f"{spec['name']}.blend").relative_to(ROOT)),
            "fbx": str((FBX_DIR / f"{spec['name']}.fbx").relative_to(ROOT)),
            "lod1_fbx": str((FBX_DIR / f"{spec['name']}_LOD1.fbx").relative_to(ROOT)),
            "lod2_fbx": str((FBX_DIR / f"{spec['name']}_LOD2.fbx").relative_to(ROOT)),
            "width_m": round(stats[0]["width"], 3),
            "depth_m": round(stats[0]["depth"], 3),
            "height_m": round(stats[0]["height"], 3),
            "triangles": stats[0]["triangles"],
            "lod1_triangles": stats[1]["triangles"],
            "lod2_triangles": stats[2]["triangles"],
            "materials": [spec["bark_mat"], spec["leaf_mat"]],
            "provenance": spec["provenance"],
        })
        print(f"[PHASE5] {spec['name']}: {stats[0]['triangles']} / "
              f"{stats[1]['triangles']} / {stats[2]['triangles']} tris")
    REGISTER.parent.mkdir(parents=True, exist_ok=True)
    REGISTER.write_text(json.dumps({
        "generated_by": "UnityProject/Tools/Phase5/generate_phase5_vegetation.py",
        "blender": "4.5.17 LTS",
        "units": "meters",
        "licence": "Original LAST SIGNAL procedural assets (project-owned)",
        "assets": records,
    }, indent=2))
    failures = validate(records)
    print(f"[PHASE5] vegetation validation failures: {failures}")
    if failures:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
