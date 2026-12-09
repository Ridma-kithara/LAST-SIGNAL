#!/usr/bin/env python3
"""LAST SIGNAL - original multitool generator (Blender 4.5 LTS).

Builds the canon TUL-01 multitool: a folding body with pry jaws, a cutting
blade, a screwdriver bit, a lanyard ring, fasteners and a condition lamp.
The mesh is deliberately low-poly and stays under the 2,500-triangle budget.

This is original work created for LAST SIGNAL. It is not a purchased asset.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/Blender/generate_multitool.py
"""

from __future__ import annotations

import json
import math
import os

import bpy
from mathutils import Vector

PROJECT = "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
SRC = os.path.join(PROJECT, "Assets_Custom/Blender")
EXPORTS = os.path.join(PROJECT, "Assets_Custom/Exports")
PREVIEWS = os.path.join(PROJECT, "Assets_Custom/Previews")
NAME = "PROP_Multitool_A"
CATEGORY = "Tools"


def reset_scene() -> None:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 1400
    scene.render.resolution_y = 1000
    scene.render.resolution_percentage = 100


def material(name: str, color, metallic: float, roughness: float,
             emission=None, emission_strength: float = 0.0):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = color
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    if emission is not None:
        bsdf.inputs["Emission Color"].default_value = emission
        bsdf.inputs["Emission Strength"].default_value = emission_strength
    return mat


def assign(obj, mat) -> None:
    obj.data.materials.clear()
    obj.data.materials.append(mat)


def bevel(obj, width: float, segments: int = 2) -> None:
    mod = obj.modifiers.new("EdgeBevel", "BEVEL")
    mod.width = width
    mod.segments = segments
    mod.limit_method = "ANGLE"
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=mod.name)


def cube(name: str, location, scale, mat, bev: float = 0.0):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=location)
    obj = bpy.context.object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    assign(obj, mat)
    if bev > 0:
        bevel(obj, bev)
    return obj


def cylinder(name: str, location, radius: float, depth: float, vertices: int,
             mat, rotation=(0, 0, 0)):
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices, radius=radius,
                                        depth=depth, location=location,
                                        rotation=rotation)
    obj = bpy.context.object
    obj.name = name
    assign(obj, mat)
    return obj


def cone(name: str, location, radius1: float, radius2: float, depth: float,
         vertices: int, mat, rotation=(0, 0, 0)):
    bpy.ops.mesh.primitive_cone_add(vertices=vertices, radius1=radius1,
                                    radius2=radius2, depth=depth,
                                    location=location, rotation=rotation)
    obj = bpy.context.object
    obj.name = name
    assign(obj, mat)
    return obj


def build_multitool():
    body = material("MAT_Multitool_Gunmetal", (0.045, 0.055, 0.060, 1), 0.85, 0.38)
    steel = material("MAT_Multitool_Steel", (0.55, 0.57, 0.58, 1), 1.0, 0.22)
    accent = material("MAT_Multitool_Accent", (0.78, 0.30, 0.075, 1), 0.25, 0.48)
    lamp = material("MAT_Multitool_Condition", (0.15, 0.65, 0.25, 1), 0.0, 0.28,
                    emission=(0.15, 0.85, 0.30, 1), emission_strength=4.0)

    parts = []

    # Folded handle body and side scales.
    parts.append(cube("Handle", (0, 0, 0), (0.036, 0.020, 0.140), body, 0.005))
    parts.append(cube("ScaleLeft", (0.020, 0, 0.005), (0.004, 0.016, 0.100),
                      accent, 0.002))
    parts.append(cube("ScaleRight", (-0.020, 0, 0.005), (0.004, 0.016, 0.100),
                      body, 0.002))

    # Pivot barrel.
    parts.append(cylinder("Pivot", (0, 0, 0.078), 0.013, 0.042, 12, steel,
                          rotation=(0, math.radians(90), 0)))

    # Pry jaws: two short tapered prongs.
    parts.append(cone("PryJawLeft", (0.0085, 0, 0.112), 0.008, 0.0025, 0.055,
                      6, steel, rotation=(0, math.radians(8), 0)))
    parts.append(cone("PryJawRight", (-0.0085, 0, 0.112), 0.008, 0.0025, 0.055,
                      6, steel, rotation=(0, math.radians(-8), 0)))

    # Cutting blade folded against the body.
    parts.append(cube("CutBlade", (0, 0.0125, 0.040), (0.006, 0.0022, 0.085),
                      steel, 0.0015))
    parts.append(cone("BladeTip", (0, 0.0125, 0.095), 0.006, 0.001, 0.030, 4,
                      steel))

    # Screwdriver shaft and tip.
    parts.append(cylinder("ScrewShaft", (0, 0, -0.088), 0.0042, 0.060, 10, steel))
    parts.append(cone("ScrewTip", (0, 0, -0.124), 0.0042, 0.0018, 0.018, 8, steel))

    # Lanyard ring and fasteners.
    bpy.ops.mesh.primitive_torus_add(major_radius=0.010, minor_radius=0.0022,
                                     major_segments=12, minor_segments=4,
                                     location=(0, 0, -0.074))
    ring = bpy.context.object
    ring.name = "LanyardRing"
    assign(ring, steel)
    parts.append(ring)

    for i, z in enumerate((0.048, 0.018, -0.012, -0.042)):
        parts.append(cylinder("Screw" + str(i + 1), (0.0225, 0, z), 0.0032,
                              0.0022, 8, steel,
                              rotation=(0, math.radians(90), 0)))

    # Condition lamp is kept separate so Unity can tint it without changing
    # the metal materials.
    condition = cylinder("Multitool_ConditionLight", (0.0, 0.0115, -0.052),
                         0.0045, 0.0030, 10, lamp,
                         rotation=(math.radians(90), 0, 0))

    bpy.ops.object.select_all(action="DESELECT")
    for part in parts:
        part.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    tool = bpy.context.object
    tool.name = NAME
    tool.data.name = NAME + "_Mesh"

    return tool, condition


def triangle_count(obj) -> int:
    obj.data.calc_loop_triangles()
    return len(obj.data.loop_triangles)


def render_preview(tool, condition) -> str:
    os.makedirs(PREVIEWS, exist_ok=True)
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.eevee.taa_render_samples = 48
    scene.render.film_transparent = False
    scene.view_settings.look = "AgX - Medium High Contrast"

    world = bpy.data.worlds.new("W_MultitoolPreview")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.012, 0.016, 0.018, 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 0.55
    scene.world = world

    bpy.ops.mesh.primitive_plane_add(size=1.2, location=(0, 0, -0.155))
    floor = bpy.context.object
    floor.name = "PREVIEW_FLOOR"
    floor_mat = material("MAT_PreviewFloor", (0.05, 0.06, 0.058, 1), 0.0, 0.55)
    floor.data.materials.append(floor_mat)

    def area(name, loc, rot, energy, size, color):
        data = bpy.data.lights.new(name, "AREA")
        data.energy = energy
        data.size = size
        data.color = color
        light = bpy.data.objects.new(name, data)
        light.location = loc
        light.rotation_euler = rot
        scene.collection.objects.link(light)

    area("KEY", (-0.28, -0.34, 0.30), (math.radians(38), 0, math.radians(-38)),
         90, 0.30, (1.0, 0.92, 0.80))
    area("RIM", (0.32, 0.20, 0.24), (math.radians(58), 0, math.radians(126)),
         70, 0.22, (0.55, 0.78, 0.95))
    area("FILL", (0.0, -0.24, 0.12), (math.radians(78), 0, 0),
         28, 0.40, (0.80, 0.86, 0.92))

    camera_data = bpy.data.cameras.new("PREVIEW_CAM")
    camera_data.lens = 70
    camera = bpy.data.objects.new("PREVIEW_CAM", camera_data)
    camera.location = (0.22, -0.30, 0.14)
    target = Vector((0.0, 0.0, -0.01))
    direction = target - camera.location
    camera.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    scene.collection.objects.link(camera)
    scene.camera = camera

    path = os.path.join(PREVIEWS, NAME + ".png")
    scene.render.image_settings.file_format = "PNG"
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    return path


def export_fbx(objects, path: str) -> None:
    os.makedirs(os.path.dirname(path), exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]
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


def main() -> None:
    reset_scene()
    tool, condition = build_multitool()
    preview = render_preview(tool, condition)
    triangles = triangle_count(tool) + triangle_count(condition)
    if triangles > 2500:
        raise RuntimeError("Multitool triangle budget exceeded: " + str(triangles))

    blend_dir = os.path.join(SRC, CATEGORY)
    os.makedirs(blend_dir, exist_ok=True)
    blend_path = os.path.join(blend_dir, NAME + ".blend")
    bpy.ops.wm.save_as_mainfile(filepath=blend_path)

    export_path = os.path.join(EXPORTS, CATEGORY, NAME + ".fbx")
    export_fbx([tool, condition], export_path)

    record = {
        "name": NAME,
        "category": CATEGORY,
        "blend": os.path.relpath(blend_path, PROJECT),
        "fbx": os.path.relpath(export_path, PROJECT),
        "triangles": triangles,
        "budget": 2500,
        "preview": os.path.relpath(preview, PROJECT),
        "functions": ["pry", "cut", "screw"],
        "condition_lamp": "Multitool_ConditionLight",
        "origin": "Original LAST SIGNAL procedural asset (not a purchased asset)",
        "official_asset_status": "PROJECT_CREATED",
    }
    with open(os.path.join(blend_dir, NAME + "_record.json"), "w",
              encoding="utf-8") as handle:
        json.dump(record, handle, indent=2)

    print("[MULTITOOL] triangles", triangles, "budget", 2500)
    print("[MULTITOOL] blend", blend_path)
    print("[MULTITOOL] fbx", export_path)
    print("[MULTITOOL] preview", preview)


if __name__ == "__main__":
    main()
