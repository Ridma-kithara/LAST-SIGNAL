#!/usr/bin/env python3
"""Render evidence previews directly from the Phase 4 .blend sources.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/Blender/render_asset_previews.py
"""

from __future__ import annotations

import math
import os
import sys

import bpy
from mathutils import Vector

PROJECT = "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
BLEND_ROOT = os.path.join(PROJECT, "Assets_Custom/Blender")
OUT = os.path.join(PROJECT, "Documentation/04_Audit/Evidence/Blender")

ASSETS = [
    "Vegetation/VEG_Palm_A",
    "Vegetation/VEG_Palm_B",
    "Vegetation/VEG_Banyan_A",
    "Vegetation/VEG_FernTree_A",
    "Vegetation/VEG_Mangrove_A",
    "Rocks/ROCK_Basalt_B",
    "Rocks/CLIFF_Basalt_A",
    "Props/PROP_Driftwood_Log_A",
    "Structures/STR_Timber_Stilt_A",
    "Structures/STR_Timber_WaterTower_A",
    "Structures/STR_Meridian_Wall_A",
    "Communication/COM_Relay_Mast_A",
    "Communication/COM_Cable_Spool_A",
    "Communication/COM_Antenna_Dish_A",
]


def mesh_bounds():
    points = []
    for obj in bpy.context.scene.objects:
        if obj.type != "MESH":
            continue
        for corner in obj.bound_box:
            points.append(obj.matrix_world @ Vector(corner))
    if not points:
        return Vector((0, 0, 0)), 1.0
    low = Vector((min(p.x for p in points), min(p.y for p in points), min(p.z for p in points)))
    high = Vector((max(p.x for p in points), max(p.y for p in points), max(p.z for p in points)))
    center = (low + high) * 0.5
    radius = max((high - low).length * 0.5, 0.5)
    return center, radius


def setup_world():
    world = bpy.data.worlds.new("PreviewWorld")
    world.use_nodes = True
    bg = world.node_tree.nodes.get("Background")
    bg.inputs["Color"].default_value = (0.055, 0.065, 0.075, 1.0)
    bg.inputs["Strength"].default_value = 0.8
    bpy.context.scene.world = world


def add_lights(center: Vector, radius: float):
    sun_data = bpy.data.lights.new("PreviewSun", "SUN")
    sun_data.energy = 3.2
    sun_data.angle = math.radians(6)
    sun = bpy.data.objects.new("PreviewSun", sun_data)
    bpy.context.collection.objects.link(sun)
    sun.rotation_euler = (math.radians(52), math.radians(8), math.radians(35))

    area_data = bpy.data.lights.new("PreviewFill", "AREA")
    area_data.energy = 240.0 * max(radius, 1.0)
    area_data.size = radius * 2.2
    area = bpy.data.objects.new("PreviewFill", area_data)
    bpy.context.collection.objects.link(area)
    area.location = center + Vector((-radius * 2.0, -radius * 2.2, radius * 1.8))
    area.rotation_euler = (math.radians(55), 0, math.radians(-40))


def add_ground(center: Vector, radius: float):
    bpy.ops.mesh.primitive_plane_add(size=radius * 8, location=(center.x, center.y, 0))
    plane = bpy.context.object
    mat = bpy.data.materials.new("PreviewGround")
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (0.12, 0.13, 0.12, 1)
    bsdf.inputs["Roughness"].default_value = 0.95
    plane.data.materials.append(mat)


def render(path: str, out_file: str) -> None:
    bpy.ops.wm.open_mainfile(filepath=path)
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.device = "CPU"
    scene.cycles.samples = 24
    scene.cycles.use_denoising = True
    scene.render.resolution_x = 640
    scene.render.resolution_y = 480
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.film_transparent = False

    center, radius = mesh_bounds()
    setup_world()
    add_ground(center, radius)
    add_lights(center, radius)

    camera_data = bpy.data.cameras.new("PreviewCamera")
    camera_data.lens = 50
    camera_data.sensor_fit = "VERTICAL"
    camera = bpy.data.objects.new("PreviewCamera", camera_data)
    bpy.context.collection.objects.link(camera)
    # Frame the whole silhouette from the bounding sphere so tall trees are
    # never cropped.
    aim = Vector((center.x, center.y, center.z))
    half_fov = math.atan((camera_data.sensor_height * 0.5) / camera_data.lens)
    distance = (radius / math.tan(half_fov)) * 1.18
    direction = Vector((0.62, -0.72, 0.31)).normalized()
    camera.location = aim + direction * distance
    camera.rotation_euler = (aim - camera.location).to_track_quat("-Z", "Y").to_euler()
    scene.camera = camera

    os.makedirs(os.path.dirname(out_file), exist_ok=True)
    scene.render.filepath = out_file
    bpy.ops.render.render(write_still=True)
    print("RENDERED", out_file)


def main() -> None:
    only = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    for relative in ASSETS:
        if only and relative.split("/")[-1] not in only:
            continue
        path = os.path.join(BLEND_ROOT, relative + ".blend")
        if not os.path.exists(path):
            print("MISSING", path)
            continue
        out = os.path.join(OUT, relative.split("/")[-1] + ".png")
        render(path, out)


if __name__ == "__main__":
    main()
