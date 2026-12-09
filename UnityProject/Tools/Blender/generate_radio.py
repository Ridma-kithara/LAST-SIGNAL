#!/usr/bin/env python3
"""LAST SIGNAL - original field radio generator (Blender 4.5 LTS).

Builds a believable, original military field receiver: beveled housing, rubber
corner bumpers, carry handle, telescoping whip antenna, BNC and side connectors,
inset LCD, knobs, toggles, keypad, speaker grille, battery hatch, screws and
stencilled labels. Uses the 4K radio PBR texture set, smart UVs, three LODs and
exports Unity-ready FBX files plus an editable .blend.

This asset is original work created for LAST SIGNAL. It is NOT the GAMORA Fab
Military Radio asset and must never be presented as such.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/Blender/generate_radio.py
"""

from __future__ import annotations

import json
import math
import os

import bpy
from mathutils import Euler, Vector

PROJECT = "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
SRC = os.path.join(PROJECT, "Assets_Custom/Blender")
EXPORTS = os.path.join(PROJECT, "Assets_Custom/Exports")
TEXTURES = os.path.join(SRC, "Materials/Textures")
PREVIEWS = os.path.join(PROJECT, "Assets_Custom/Previews")
NAME = "PROP_Radio_FieldReceiver_A"
CATEGORY = "Communication"


# --------------------------------------------------------------------- helpers

def reset_scene() -> None:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 1600
    scene.render.resolution_y = 1200
    scene.render.resolution_percentage = 100


def load_image(name: str):
    path = os.path.join(TEXTURES, name)
    if not os.path.exists(path):
        raise FileNotFoundError(path)
    return bpy.data.images.load(path, check_existing=True)


def make_material(name: str, texture: str, roughness: float, metallic: float,
                  tile: float = 1.0, tint=(1, 1, 1, 1),
                  emission=None, emission_strength: float = 0.0):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")

    base = nodes.new("ShaderNodeTexImage")
    base.image = load_image(texture)
    base.location = (-620, 320)
    uv = nodes.new("ShaderNodeUVMap")
    uv.uv_map = "UVMap"
    uv.location = (-1020, 160)
    mapping = nodes.new("ShaderNodeMapping")
    mapping.location = (-840, 160)
    mapping.inputs["Scale"].default_value = (tile, tile, 1.0)
    links.new(uv.outputs["UV"], mapping.inputs["Vector"])
    links.new(mapping.outputs["Vector"], base.inputs["Vector"])
    multiply = nodes.new("ShaderNodeMixRGB")
    multiply.blend_type = "MULTIPLY"
    multiply.inputs["Fac"].default_value = 1.0
    multiply.inputs["Color2"].default_value = tint
    multiply.location = (-360, 320)
    links.new(base.outputs["Color"], multiply.inputs["Color1"])
    links.new(multiply.outputs["Color"], bsdf.inputs["Base Color"])

    nrm = nodes.new("ShaderNodeTexImage")
    nrm.image = load_image(os.path.splitext(texture)[0] + "_N.png")
    nrm.image.colorspace_settings.name = "Non-Color"
    nrm.location = (-620, 20)
    nrm_map = nodes.new("ShaderNodeMapping")
    nrm_map.location = (-840, 20)
    nrm_map.inputs["Scale"].default_value = (tile, tile, 1.0)
    nrm_node = nodes.new("ShaderNodeNormalMap")
    nrm_node.location = (-340, 20)
    nrm_node.inputs["Strength"].default_value = 0.75
    links.new(uv.outputs["UV"], nrm_map.inputs["Vector"])
    links.new(nrm_map.outputs["Vector"], nrm.inputs["Vector"])
    links.new(nrm.outputs["Color"], nrm_node.inputs["Color"])
    links.new(nrm_node.outputs["Normal"], bsdf.inputs["Normal"])

    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Base Color"].default_value = tint
    if emission is not None:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = emission_strength
    mat.diffuse_color = tint
    return mat


def make_plain(name: str, base, roughness: float, metallic: float,
               emission=None, emission_strength: float = 0.0):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*base, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    if emission is not None:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = emission_strength
    mat.diffuse_color = (*base, 1.0)
    return mat


def materials() -> dict:
    return {
        "paint": make_material("MAT_Radio_Paint_4K", "TEX_Radio_Paint_4K.png",
                               0.58, 0.18, tile=1.4, tint=(0.92, 0.95, 0.86, 1)),
        "metal": make_material("MAT_Radio_Metal_4K", "TEX_Radio_Metal_4K.png",
                               0.34, 0.88, tile=1.8),
        "rubber": make_material("MAT_Radio_Rubber_4K", "TEX_Radio_Rubber_4K.png",
                                0.90, 0.0, tile=2.2, tint=(0.85, 0.85, 0.82, 1)),
        "label": make_material("MAT_Radio_Label_4K", "TEX_Radio_Label_4K.png",
                               0.62, 0.0, tile=1.0, tint=(0.72, 0.70, 0.60, 1)),
        "screen": make_plain("MAT_Radio_Screen", (0.012, 0.030, 0.018),
                             0.42, 0.0, (0.04, 0.18, 0.08), 0.6),
        "ink": make_plain("MAT_Radio_DisplayInk", (0.20, 0.60, 0.30),
                          0.30, 0.0, (0.42, 1.0, 0.58), 8.0),
        "dark": make_material("MAT_Radio_DarkPlastic", "TEX_Radio_Rubber_4K.png",
                              0.78, 0.05, tile=2.0, tint=(0.55, 0.55, 0.52, 1)),
    }


def assign(obj, mat) -> None:
    obj.data.materials.append(mat)


def apply_bevel(obj, width: float, segments: int = 2) -> None:
    mod = obj.modifiers.new("Bevel", "BEVEL")
    mod.width = width
    mod.segments = segments
    mod.limit_method = "ANGLE"
    mod.angle_limit = math.radians(40)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=mod.name)


def box(name: str, loc, size, mat, rot=(0, 0, 0), bevel: float = 0.0,
        segments: int = 2):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot)
    obj = bpy.context.object
    obj.name = name
    obj.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel > 0:
        apply_bevel(obj, bevel, segments)
    assign(obj, mat)
    return obj


def cylinder(name: str, loc, radius: float, depth: float, mat,
             rot=(0, 0, 0), verts: int = 24, bevel: float = 0.0):
    bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=radius,
                                        depth=depth, location=loc, rotation=rot)
    obj = bpy.context.object
    obj.name = name
    if bevel > 0:
        apply_bevel(obj, bevel, 2)
    assign(obj, mat)
    return obj


def sphere(name: str, loc, radius: float, mat, segments: int = 16,
           rings: int = 8):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings,
                                         radius=radius, location=loc)
    obj = bpy.context.object
    obj.name = name
    assign(obj, mat)
    for poly in obj.data.polygons:
        poly.use_smooth = True
    return obj


def torus(name: str, loc, major: float, minor: float, mat, rot=(0, 0, 0),
          major_segments: int = 24, minor_segments: int = 6):
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor,
                                     major_segments=major_segments,
                                     minor_segments=minor_segments,
                                     location=loc, rotation=rot)
    obj = bpy.context.object
    obj.name = name
    assign(obj, mat)
    return obj


def beam(name: str, p1, p2, r1: float, r2: float, mat, verts: int = 12):
    a, b = Vector(p1), Vector(p2)
    direction = b - a
    length = direction.length
    mid = (a + b) * 0.5
    rot = Vector((0, 0, 1)).rotation_difference(direction.normalized()).to_euler()
    bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=r1, radius2=r2,
                                    depth=length, location=mid, rotation=rot)
    obj = bpy.context.object
    obj.name = name
    assign(obj, mat)
    return obj


def text(name: str, body: str, loc, size: float, mat, align: str = "CENTER",
         extrude: float = 0.0004):
    bpy.ops.object.text_add(location=loc)
    obj = bpy.context.object
    obj.name = name
    obj.data.body = body
    obj.data.size = size
    obj.data.align_x = align
    obj.data.align_y = "CENTER"
    obj.data.extrude = extrude
    obj.data.resolution_u = 3
    obj.rotation_euler = (math.radians(90), 0, 0)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.convert(target="MESH")
    obj = bpy.context.object
    assign(obj, mat)
    return obj


def join(objs, name: str):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    obj = bpy.context.object
    obj.name = name
    obj.data.name = name + "_Mesh"
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    return obj


def uv_unwrap(obj) -> None:
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=math.radians(66.0), island_margin=0.012)
    bpy.ops.object.mode_set(mode="OBJECT")


def smooth(obj, angle_degrees: float = 36.0) -> None:
    for poly in obj.data.polygons:
        poly.use_smooth = True
    if hasattr(obj.data, "use_auto_smooth"):
        obj.data.use_auto_smooth = True
        obj.data.auto_smooth_angle = math.radians(angle_degrees)


# ------------------------------------------------------------------ geometry

def build_radio() -> bpy.types.Object:
    m = materials()
    parts = []

    # Chassis and front panel.
    parts.append(box("housing", (0, 0, 0.094), (0.360, 0.240, 0.164),
                     m["paint"], bevel=0.007, segments=3))
    parts.append(box("front_panel", (0, -0.122, 0.094),
                     (0.332, 0.014, 0.148), m["paint"], bevel=0.003, segments=2))
    parts.append(box("panel_recess", (0, -0.131, 0.094),
                     (0.306, 0.004, 0.126), m["dark"], bevel=0.002))

    # Rubber corner bumpers and feet.
    for sx in (-1, 1):
        for sy in (-1, 1):
            parts.append(box("bumper_%d_%d" % (sx, sy),
                             (sx * 0.181, sy * 0.121, 0.094),
                             (0.024, 0.024, 0.168), m["rubber"],
                             bevel=0.007, segments=2))
            parts.append(box("foot_%d_%d" % (sx, sy),
                             (sx * 0.135, sy * 0.088, 0.006),
                             (0.052, 0.052, 0.012), m["rubber"],
                             bevel=0.005, segments=2))

    # Carry handle.
    for sx in (-1, 1):
        parts.append(box("handle_post_%d" % sx, (sx * 0.102, 0.020, 0.205),
                         (0.018, 0.026, 0.062), m["metal"], bevel=0.004))
    parts.append(beam("handle_bar", (-0.112, 0.020, 0.234), (0.112, 0.020, 0.234),
                      0.009, 0.009, m["rubber"], verts=16))
    for sx in (-1, 1):
        parts.append(cylinder("handle_collar_%d" % sx,
                              (sx * 0.106, 0.020, 0.234), 0.012, 0.010,
                              m["metal"], rot=(0, math.radians(90), 0), verts=16))

    # Display bezel, screen, scan bars.
    parts.append(box("display_bezel", (-0.073, -0.134, 0.132),
                     (0.118, 0.010, 0.058), m["metal"], bevel=0.003))
    parts.append(box("display_glass", (-0.073, -0.1395, 0.132),
                     (0.100, 0.002, 0.040), m["screen"], bevel=0.001))
    for i in range(3):
        parts.append(box("display_bar_%d" % i,
                         (-0.106 + i * 0.023, -0.1412, 0.120),
                         (0.016, 0.001, 0.004), m["ink"]))
    parts.append(text("display_text", "RX-7", (-0.073, -0.1415, 0.141),
                      0.0125, m["ink"]))
    parts.append(text("display_sub", "VESSA RELAY", (-0.073, -0.1415, 0.1285),
                      0.0042, m["ink"]))

    # Rotary knobs with knurled rings, pointers and labels.
    knobs = (("volume", -0.112, 0.052, 0.023, "VOL"),
             ("tuning", -0.040, 0.052, 0.027, "TUNE"),
             ("squelch", 0.032, 0.052, 0.017, "SQL"))
    for name, x, z, radius, label in knobs:
        parts.append(cylinder("knob_" + name, (x, -0.144, z), radius, 0.020,
                              m["dark"], rot=(math.radians(90), 0, 0), verts=32))
        parts.append(torus("knob_ring_" + name, (x, -0.1525, z),
                           radius * 0.94, 0.0032, m["metal"],
                           rot=(math.radians(90), 0, 0), major_segments=28))
        parts.append(box("knob_pointer_" + name, (x, -0.1545, z + radius * 0.45),
                         (0.0035, 0.003, radius * 0.55), m["label"]))
        for tick in range(7):
            angle = math.radians(-150 + tick * 50)
            tx = x + math.sin(angle) * (radius + 0.006)
            tz = z + math.cos(angle) * (radius + 0.006)
            parts.append(box("knob_tick_%s_%d" % (name, tick),
                             (tx, -0.1362, tz), (0.0022, 0.0012, 0.0038),
                             m["label"], rot=(0, angle, 0)))

    # Toggle switches on the top face.
    for i, x in enumerate((-0.070, -0.010)):
        parts.append(box("toggle_base_%d" % i, (x, 0.012, 0.180),
                         (0.034, 0.030, 0.010), m["metal"], bevel=0.002))
        parts.append(cylinder("toggle_nut_%d" % i, (x, 0.012, 0.187),
                              0.009, 0.008, m["metal"], verts=6))
        parts.append(beam("toggle_lever_%d" % i,
                          (x, 0.012, 0.190), (x + 0.010, 0.012, 0.210),
                          0.0035, 0.0025, m["metal"], verts=8))
        parts.append(sphere("toggle_tip_%d" % i, (x + 0.010, 0.012, 0.210),
                            0.005, m["rubber"], segments=12, rings=6))

    # Keypad: six beveled buttons with recessed wells.
    for row in range(2):
        for col in range(3):
            x = 0.072 + col * 0.035
            z = 0.104 + row * 0.030
            parts.append(box("button_well_%d_%d" % (row, col),
                             (x, -0.134, z), (0.030, 0.006, 0.024),
                             m["dark"], bevel=0.002))
            parts.append(box("button_%d_%d" % (row, col),
                             (x, -0.138, z), (0.024, 0.008, 0.018),
                             m["paint"], bevel=0.003, segments=2))

    # Speaker grille slots.
    for i in range(7):
        parts.append(box("grille_%d" % i, (0.104, -0.1345, 0.032 + i * 0.0085),
                         (0.078, 0.004, 0.0042), m["dark"]))

    # Front label plate and screws.
    parts.append(box("label_plate", (-0.070, -0.134, 0.091),
                     (0.120, 0.005, 0.015), m["label"], bevel=0.0015))
    parts.append(text("label_main", "FIELD RX-7", (-0.070, -0.1372, 0.091),
                      0.0068, m["dark"]))
    for sx in (-1, 1):
        for sz in (-1, 1):
            x = sx * 0.145
            z = 0.094 + sz * 0.062
            parts.append(cylinder("screw_%d_%d" % (sx, sz), (x, -0.1335, z),
                                  0.0048, 0.005, m["metal"],
                                  rot=(math.radians(90), 0, 0), verts=12))
            parts.append(box("screw_slot_%d_%d" % (sx, sz),
                             (x, -0.1363, z), (0.006, 0.0012, 0.0012),
                             m["dark"]))

    # Antenna: BNC mount, swivel, three telescoping sections, ball tip.
    base = Vector((0.132, 0.072, 0.176))
    parts.append(cylinder("antenna_mount", (base.x, base.y, 0.180),
                          0.016, 0.016, m["metal"], verts=20))
    parts.append(torus("antenna_ring", (base.x, base.y, 0.188),
                       0.013, 0.0035, m["metal"], major_segments=20))
    parts.append(sphere("antenna_swivel", (base.x, base.y, 0.196),
                        0.011, m["metal"], segments=16, rings=8))
    tip_dir = Vector((0.0, 0.16, 0.987)).normalized()
    p0 = Vector((base.x, base.y, 0.198))
    p1 = p0 + tip_dir * 0.36
    p2 = p1 + tip_dir * 0.30
    p3 = p2 + tip_dir * 0.24
    parts.append(beam("antenna_lower", p0, p1, 0.0060, 0.0048, m["metal"], verts=12))
    parts.append(beam("antenna_mid", p1, p2, 0.0046, 0.0036, m["metal"], verts=12))
    parts.append(beam("antenna_upper", p2, p3, 0.0034, 0.0026, m["metal"], verts=10))
    for i, p in enumerate((p1, p2)):
        parts.append(cylinder("antenna_collar_%d" % i, (p.x, p.y, p.z),
                              0.0062, 0.010, m["dark"],
                              rot=Vector((0, 0, 1)).rotation_difference(tip_dir).to_euler(),
                              verts=12))
    parts.append(sphere("antenna_tip", (p3.x, p3.y, p3.z), 0.0055,
                        m["rubber"], segments=12, rings=6))

    # Side connectors: 3.5 mm jack and a circular data port.
    parts.append(cylinder("jack_body", (-0.184, -0.030, 0.070), 0.010, 0.014,
                          m["metal"], rot=(0, math.radians(90), 0), verts=18))
    parts.append(cylinder("jack_hole", (-0.191, -0.030, 0.070), 0.0045, 0.006,
                          m["dark"], rot=(0, math.radians(90), 0), verts=12))
    parts.append(cylinder("data_port", (-0.184, 0.030, 0.070), 0.014, 0.012,
                          m["metal"], rot=(0, math.radians(90), 0), verts=18))
    for i in range(4):
        angle = math.tau * i / 4
        parts.append(cylinder("data_pin_%d" % i,
                              (-0.1905, 0.030 + math.cos(angle) * 0.006,
                               0.070 + math.sin(angle) * 0.006),
                              0.0016, 0.006, m["dark"],
                              rot=(0, math.radians(90), 0), verts=8))

    # Rear battery hatch, power port, vents and serial plate.
    parts.append(box("battery_hatch", (0, 0.123, 0.075),
                     (0.180, 0.010, 0.098), m["paint"], bevel=0.003))
    parts.append(box("battery_latch", (0, 0.129, 0.120),
                     (0.060, 0.006, 0.014), m["metal"], bevel=0.002))
    parts.append(cylinder("power_port", (-0.090, 0.130, 0.050), 0.011, 0.012,
                          m["metal"], rot=(math.radians(90), 0, 0), verts=16))
    parts.append(cylinder("power_pin", (-0.090, 0.1365, 0.050), 0.0035, 0.004,
                          m["dark"], rot=(math.radians(90), 0, 0), verts=10))
    for i in range(5):
        parts.append(box("vent_%d" % i, (0.055, 0.1285, 0.036 + i * 0.012),
                         (0.080, 0.003, 0.005), m["dark"]))
    parts.append(box("serial_plate", (0.072, 0.1285, 0.112),
                     (0.070, 0.003, 0.020), m["label"], bevel=0.001))
    parts.append(text("serial_text", "SN 04-117", (0.072, 0.1312, 0.112),
                      0.0058, m["dark"]))

    # Power indicator and antenna warning stencil.
    parts.append(cylinder("power_led", (0.058, -0.136, 0.148), 0.0035, 0.003,
                          m["ink"], rot=(math.radians(90), 0, 0), verts=12))
    parts.append(text("warning_text", "ANT", (-0.142, -0.1365, 0.148),
                      0.0045, m["label"]))

    obj = join(parts, NAME)
    uv_unwrap(obj)
    smooth(obj)
    return obj


# ---------------------------------------------------------------------- LODs

def make_lod(source, ratio: float, suffix: str):
    lod = source.copy()
    lod.data = source.data.copy()
    lod.name = source.name + suffix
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


# ------------------------------------------------------------------- preview

def render_preview(obj) -> str:
    os.makedirs(PREVIEWS, exist_ok=True)
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.eevee.taa_render_samples = 48
    scene.render.film_transparent = False
    scene.view_settings.look = "AgX - Medium High Contrast"

    world = bpy.data.worlds.new("W_RadioPreview")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.012, 0.016, 0.018, 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 0.55
    scene.world = world

    bpy.ops.mesh.primitive_plane_add(size=6, location=(0, 0, -0.002))
    floor = bpy.context.object
    floor.name = "PREVIEW_FLOOR"
    floor_mat = bpy.data.materials.new("MAT_PreviewFloor")
    floor_mat.use_nodes = True
    bsdf = floor_mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (0.055, 0.060, 0.058, 1)
    bsdf.inputs["Roughness"].default_value = 0.55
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

    area("KEY", (-0.75, -0.85, 1.05), (math.radians(38), 0, math.radians(-38)),
         220, 0.7, (1.0, 0.92, 0.80))
    area("RIM", (0.85, 0.55, 0.75), (math.radians(58), 0, math.radians(126)),
         160, 0.5, (0.55, 0.78, 0.95))
    area("FILL", (0.0, -0.55, 0.45), (math.radians(78), 0, 0),
         55, 1.0, (0.80, 0.86, 0.92))

    camera_data = bpy.data.cameras.new("PREVIEW_CAM")
    camera_data.lens = 62
    camera = bpy.data.objects.new("PREVIEW_CAM", camera_data)
    camera.location = (0.58, -0.72, 0.42)
    target = Vector((0.02, 0.0, 0.16))
    direction = target - camera.location
    camera.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    scene.collection.objects.link(camera)
    scene.camera = camera

    path = os.path.join(PREVIEWS, NAME + ".png")
    scene.render.image_settings.file_format = "PNG"
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    return path


# ---------------------------------------------------------------------- main

def main() -> None:
    reset_scene()
    radio = build_radio()
    lod1 = make_lod(radio, 0.38, "_LOD1")
    lod2 = make_lod(radio, 0.14, "_LOD2")
    preview = render_preview(radio)

    width, depth, height = radio.dimensions
    triangles = triangle_count(radio)
    lod1_triangles = triangle_count(lod1)
    lod2_triangles = triangle_count(lod2)

    blend_dir = os.path.join(SRC, CATEGORY)
    os.makedirs(blend_dir, exist_ok=True)
    blend_path = os.path.join(blend_dir, NAME + ".blend")
    bpy.ops.wm.save_as_mainfile(filepath=blend_path)

    export_dir = os.path.join(EXPORTS, CATEGORY)
    export_fbx(radio, os.path.join(export_dir, NAME + ".fbx"))
    export_fbx(lod1, os.path.join(export_dir, NAME + "_LOD1.fbx"))
    export_fbx(lod2, os.path.join(export_dir, NAME + "_LOD2.fbx"))

    record = {
        "name": NAME,
        "category": CATEGORY,
        "blend": os.path.relpath(blend_path, PROJECT),
        "fbx": os.path.relpath(os.path.join(export_dir, NAME + ".fbx"), PROJECT),
        "lod1_fbx": os.path.relpath(os.path.join(export_dir, NAME + "_LOD1.fbx"), PROJECT),
        "lod2_fbx": os.path.relpath(os.path.join(export_dir, NAME + "_LOD2.fbx"), PROJECT),
        "width_m": round(width, 3),
        "depth_m": round(depth, 3),
        "height_m": round(height, 3),
        "triangles": triangles,
        "lod1_triangles": lod1_triangles,
        "lod2_triangles": lod2_triangles,
        "materials": [mat.name for mat in radio.data.materials if mat],
        "preview": os.path.relpath(preview, PROJECT),
        "origin": "Original LAST SIGNAL procedural asset (not the GAMORA Fab Military Radio)",
    }
    with open(os.path.join(blend_dir, NAME + "_record.json"), "w", encoding="utf-8") as handle:
        json.dump(record, handle, indent=2)

    provenance = {
        "asset": NAME,
        "display_name": "Field Receiver RX-7",
        "author": "LAST SIGNAL internal art pipeline",
        "method": "Procedural Blender geometry and generated PBR textures",
        "original_work": True,
        "official_fab_asset": False,
        "official_asset_status": "PAID_NOT_ACQUIRED",
        "note": ("Original equipment design created for LAST SIGNAL environmental "
                 "storytelling. It is not the GAMORA-mandated Fab Military Radio and "
                 "must never be labelled or delivered as that asset."),
        "textures": [
            "TEX_Radio_Paint_4K", "TEX_Radio_Metal_4K",
            "TEX_Radio_Rubber_4K", "TEX_Radio_Label_4K",
        ],
    }
    with open(os.path.join(blend_dir, NAME + "_provenance.json"), "w", encoding="utf-8") as handle:
        json.dump(provenance, handle, indent=2)

    # Merge into the Phase 4 register so the Unity pipeline imports it.
    register_path = os.path.join(EXPORTS, "PHASE4_CUSTOM_ASSET_REGISTER.json")
    register = json.load(open(register_path, encoding="utf-8"))
    register["assets"] = [a for a in register["assets"] if a.get("name") != NAME]
    register["assets"].append(record)
    with open(register_path, "w", encoding="utf-8") as handle:
        json.dump(register, handle, indent=2)

    print("BUILT", NAME, round(width, 3), round(depth, 3), round(height, 3),
          "tris", triangles, "lod1", lod1_triangles, "lod2", lod2_triangles)
    print("BLEND", blend_path)
    print("PREVIEW", preview)


if __name__ == "__main__":
    main()
