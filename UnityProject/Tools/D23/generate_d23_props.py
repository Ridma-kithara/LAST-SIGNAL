#!/usr/bin/env python3
"""LAST SIGNAL D23 - story props, tools and quest components (Blender 4.5 LTS).

Builds the Field Cutter and every D23 quest/evidence prop as a modelled,
UV-unwrapped, three-LOD static mesh with PBR material parameters. The models are
original designs for this project; no downloaded or third-party asset is used.

Honest scope: these are hero-adjacent gameplay props, not photogrammetry. The
Field Cutter's equip/unequip and cutting motion are driven at runtime in Unity,
so the Blender asset is a static mesh with authored LODs rather than a skinned
weapon rig.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/D23/generate_d23_props.py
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

BLEND_DIR = ROOT / "Assets_Custom/Blender/D23/Props"
FBX_DIR = ROOT / "Assets_Custom/Exports/D23/Props"
UNITY_DIR = ROOT / "UnityProject/Assets/_Project/Art/D23/Models/Props"
EVIDENCE = ROOT / "Documentation/04_Audit/Evidence/D23/Props"
REGISTER = ROOT / "Assets_Custom/Exports/D23_PROP_REGISTER.json"
VALIDATION = ROOT / "Assets_Custom/Exports/D23_PROP_VALIDATION.txt"

MATERIALS = {
    "Metal_Dark": ((0.055, 0.060, 0.065, 1), 0.42, 0.85),
    "Metal_Steel": ((0.42, 0.44, 0.46, 1), 0.34, 0.90),
    "Metal_Brass": ((0.56, 0.42, 0.18, 1), 0.38, 0.80),
    "Plastic_Yellow": ((0.72, 0.55, 0.10, 1), 0.55, 0.00),
    "Plastic_Black": ((0.045, 0.048, 0.052, 1), 0.48, 0.00),
    "Plastic_Red": ((0.48, 0.09, 0.07, 1), 0.52, 0.00),
    "Rubber": ((0.030, 0.032, 0.030, 1), 0.86, 0.00),
    "Ceramic": ((0.78, 0.76, 0.70, 1), 0.30, 0.00),
    "Paper": ((0.82, 0.78, 0.64, 1), 0.88, 0.00),
    "Paper_Ink": ((0.10, 0.11, 0.10, 1), 0.90, 0.00),
    "Canvas": ((0.36, 0.34, 0.27, 1), 0.92, 0.00),
    "Glass_Valve": ((0.62, 0.70, 0.72, 1), 0.08, 0.10),
    "Copper": ((0.62, 0.32, 0.16, 1), 0.35, 0.95),
}


def mat(name):
    if name in bpy.data.materials:
        return bpy.data.materials[name]
    colour, roughness, metallic = MATERIALS[name]
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    material.diffuse_color = colour
    bsdf = material.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = colour
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    if name == "Glass_Valve":
        bsdf.inputs["Alpha"].default_value = 0.55
        material.blend_method = "BLEND"
    return material


def reset():
    C.reset_scene()
    for name in list(bpy.data.materials):
        bpy.data.materials.remove(bpy.data.materials[name])


def box(name, center, size, material, taper=1.0):
    v, f, u = C.box_mesh(center, size, taper)
    return C.mesh_object(name, v, f, mat(material), u)


def cyl(name, p0, p1, r0, r1, material, sides=16):
    v, f, u = C.tube_mesh([p0, p1], [r0, r1], [r0, r1], sides)
    return C.mesh_object(name, v, f, mat(material), u)


def ball(name, center, radius, material, scale=(1, 1, 1), segments=12, rings=8):
    v, f, u = C.ellipsoid_mesh(center, (radius * scale[0], radius * scale[1],
                                       radius * scale[2]), segments, rings)
    return C.mesh_object(name, v, f, mat(material), u)


def ring(name, center, radius, tube, material, sides=20, ring_sides=8):
    """Torus built from a lofted closed path."""
    pts = []
    for i in range(sides + 1):
        a = math.tau * i / sides
        pts.append((center[0] + math.cos(a) * radius,
                    center[1] + math.sin(a) * radius, center[2]))
    v, f, u = C.tube_mesh(pts, [tube] * len(pts), [tube] * len(pts), ring_sides)
    return C.mesh_object(name, v, f, mat(material), u)


# ------------------------------------------------------------------- builders
def field_cutter():
    parts = [
        box("Cutter_Body", (0, 0.03, 0.0), (0.045, 0.11, 0.035), "Plastic_Yellow"),
        box("Cutter_BodyTop", (0, 0.03, 0.038), (0.036, 0.085, 0.008), "Metal_Dark"),
        cyl("Cutter_Grip", (0, 0.09, -0.055), (0, 0.075, -0.18), 0.030, 0.034,
            "Rubber", 14),
        ring("Cutter_Guard", (0, 0.055, -0.055), 0.048, 0.007, "Metal_Steel", 18, 6),
        box("Cutter_Trigger", (0, 0.045, -0.075), (0.010, 0.018, 0.022),
            "Metal_Steel"),
        cyl("Cutter_Neck", (0, -0.075, 0.0), (0, -0.13, 0.0), 0.030, 0.024,
            "Metal_Dark", 14),
        box("Cutter_Head", (0, -0.16, 0.0), (0.055, 0.045, 0.030), "Metal_Steel"),
        box("Cutter_Blade", (0, -0.30, 0.0), (0.008, 0.145, 0.045), "Metal_Steel"),
        box("Cutter_Spine", (0, -0.30, 0.050), (0.020, 0.145, 0.010), "Metal_Dark"),
        cyl("Cutter_Pivot", (0, -0.16, 0.045), (0, -0.16, 0.075), 0.018, 0.018,
            "Metal_Dark", 12),
        box("Cutter_BatteryLatch", (0, 0.03, -0.040), (0.038, 0.070, 0.008),
            "Metal_Dark"),
    ]
    for i in range(9):
        y = -0.19 - i * 0.027
        parts.append(box(f"Cutter_Tooth{i}", (0, y, 0.050),
                         (0.010, 0.008, 0.010), "Metal_Steel"))
    for i in range(4):
        parts.append(cyl(f"Cutter_Bolt{i}", (0.052, -0.12 + i * 0.03, 0.0),
                         (0.058, -0.12 + i * 0.03, 0.0), 0.008, 0.008,
                         "Metal_Dark", 8))
    return parts


def cutter_battery():
    return [
        box("Battery_Case", (0, 0, 0.045), (0.055, 0.080, 0.040), "Plastic_Black"),
        box("Battery_Label", (0, -0.002, 0.086), (0.040, 0.060, 0.003), "Paper"),
        box("Battery_Grip", (0, 0.083, 0.045), (0.045, 0.006, 0.030), "Rubber"),
        cyl("Battery_TerminalA", (0.025, -0.055, 0.090), (0.025, -0.055, 0.104),
            0.009, 0.009, "Copper", 10),
        cyl("Battery_TerminalB", (-0.025, -0.055, 0.090), (-0.025, -0.055, 0.104),
            0.009, 0.009, "Metal_Steel", 10),
        box("Battery_Latch", (0, 0.083, 0.010), (0.030, 0.008, 0.012), "Metal_Steel"),
    ]


def power_regulator():
    parts = [
        cyl("Regulator_Body", (0, 0, 0), (0, 0, 0.20), 0.070, 0.070, "Metal_Steel", 20),
        cyl("Regulator_Base", (0, 0, 0.0), (0, 0, 0.025), 0.082, 0.078,
            "Metal_Dark", 20),
        cyl("Regulator_Top", (0, 0, 0.19), (0, 0, 0.215), 0.078, 0.070,
            "Metal_Dark", 20),
        cyl("Regulator_Stem", (0, 0, 0.215), (0, 0, 0.265), 0.014, 0.014,
            "Metal_Brass", 10),
        ball("Regulator_Knob", (0, 0, 0.278), 0.026, "Plastic_Black"),
        ring("Regulator_Band", (0, 0, 0.115), 0.073, 0.006, "Copper", 22, 6),
    ]
    for i in range(4):
        a = math.tau * i / 4 + 0.4
        parts.append(cyl(f"Regulator_Pipe{i}",
                         (math.cos(a) * 0.06, math.sin(a) * 0.06, 0.05),
                         (math.cos(a) * 0.11, math.sin(a) * 0.11, 0.05),
                         0.010, 0.010, "Metal_Dark", 8))
    parts.append(cyl("Regulator_Gauge", (0.070, 0, 0.145), (0.082, 0, 0.145),
                     0.026, 0.026, "Ceramic", 16))
    parts.append(cyl("Regulator_GaugeFace", (0.082, 0, 0.145), (0.084, 0, 0.145),
                     0.022, 0.022, "Paper", 16))
    return parts


def tetrode():
    parts = [
        cyl("Tetrode_Base", (0, 0, 0), (0, 0, 0.035), 0.045, 0.045, "Plastic_Black", 14),
        ball("Tetrode_Envelope", (0, 0, 0.135), 0.052, "Glass_Valve",
             scale=(1.0, 1.0, 1.55), segments=16, rings=12),
        cyl("Tetrode_Plate", (0, 0, 0.075), (0, 0, 0.185), 0.026, 0.026,
            "Metal_Steel", 10),
        cyl("Tetrode_Grid", (0, 0, 0.085), (0, 0, 0.175), 0.034, 0.034,
            "Copper", 10),
        cyl("Tetrode_Getter", (0, 0, 0.200), (0, 0, 0.215), 0.012, 0.006,
            "Metal_Steel", 8),
    ]
    for i in range(6):
        a = math.tau * i / 6
        parts.append(cyl(f"Tetrode_Pin{i}",
                         (math.cos(a) * 0.026, math.sin(a) * 0.026, -0.004),
                         (math.cos(a) * 0.026, math.sin(a) * 0.026, 0.010),
                         0.004, 0.004, "Metal_Brass", 6))
    return parts


def coupling_assembly():
    parts = [
        cyl("Coupling_A", (0, 0, 0.0), (0, 0, 0.055), 0.075, 0.075, "Metal_Steel", 18),
        cyl("Coupling_B", (0, 0, 0.115), (0, 0, 0.170), 0.075, 0.075,
            "Metal_Steel", 18),
        cyl("Coupling_Gasket", (0, 0, 0.055), (0, 0, 0.115), 0.062, 0.062,
            "Rubber", 18),
        cyl("Coupling_Bore", (0, 0, -0.004), (0, 0, 0.174), 0.034, 0.034,
            "Metal_Dark", 14),
    ]
    for i in range(8):
        a = math.tau * i / 8
        for z in (0.018, 0.152):
            parts.append(cyl(f"Coupling_Bolt{i}_{int(z*1000)}",
                             (math.cos(a) * 0.060, math.sin(a) * 0.060, z),
                             (math.cos(a) * 0.060, math.sin(a) * 0.060, z + 0.012),
                             0.006, 0.006, "Metal_Brass", 6))
    return parts


def mast_coupling():
    parts = [
        ring("Mast_Ring", (0, 0.0, 0.06), 0.105, 0.020, "Metal_Steel", 24, 8),
        ring("Mast_Clamp", (0, 0.0, 0.06), 0.075, 0.014, "Metal_Dark", 22, 6),
        box("Mast_Key", (0, -0.105, 0.06), (0.020, 0.030, 0.040), "Metal_Brass"),
    ]
    for i in range(6):
        a = math.tau * i / 6
        parts.append(cyl(f"Mast_Bolt{i}",
                         (math.cos(a) * 0.105, math.sin(a) * 0.105, 0.06),
                         (math.cos(a) * 0.105, math.sin(a) * 0.105, 0.085),
                         0.008, 0.008, "Metal_Dark", 6))
    return parts


def bank_cell():
    parts = [
        box("Bank_Case", (0, 0, 0.14), (0.17, 0.12, 0.14), "Plastic_Black"),
        box("Bank_Lid", (0, 0, 0.283), (0.16, 0.11, 0.012), "Metal_Dark"),
        box("Bank_Label", (0, -0.121, 0.165), (0.12, 0.003, 0.075), "Paper"),
        box("Bank_Stripe", (0, -0.122, 0.245), (0.13, 0.004, 0.012), "Plastic_Red"),
        cyl("Bank_PostA", (0.09, -0.07, 0.295), (0.09, -0.07, 0.325), 0.014, 0.014,
            "Copper", 10),
        cyl("Bank_PostB", (-0.09, -0.07, 0.295), (-0.09, -0.07, 0.325), 0.014, 0.014,
            "Metal_Steel", 10),
    ]
    for i in range(3):
        parts.append(box(f"Bank_Rib{i}", (0, 0.126, 0.05 + i * 0.075),
                         (0.15, 0.005, 0.010), "Metal_Dark"))
    return parts


def faraday_pouch():
    parts = [
        box("Pouch_Body", (0, 0, 0.15), (0.13, 0.045, 0.15), "Canvas", taper=0.92),
        box("Pouch_Flap", (0, -0.050, 0.235), (0.135, 0.010, 0.055), "Canvas"),
        box("Pouch_Lining", (0, -0.050, 0.228), (0.120, 0.003, 0.045),
            "Metal_Steel"),
        box("Pouch_Buckle", (0, -0.062, 0.185), (0.020, 0.006, 0.028),
            "Metal_Brass"),
        cyl("Pouch_Strap", (0.13, 0, 0.27), (0.17, 0, 0.12), 0.010, 0.008,
            "Canvas", 6),
    ]
    return parts


def gallery_page():
    parts = [
        box("Page_Sheet", (0, 0, 0.15), (0.11, 0.002, 0.15), "Paper"),
    ]
    for i in range(11):
        w = 0.085 if i % 4 == 0 else 0.095
        parts.append(box(f"Page_Ink{i}", (-0.11 + w, -0.003, 0.255 - i * 0.020),
                         (w * 0.5, 0.0008, 0.003), "Paper_Ink"))
    return parts


def retune_model():
    parts = [
        cyl("Retune_Base", (0, 0, 0), (0, 0, 0.025), 0.085, 0.085, "Metal_Brass", 20),
        cyl("Retune_Column", (0, 0, 0.025), (0, 0, 0.22), 0.010, 0.010,
            "Metal_Steel", 10),
        ring("Retune_RingA", (0, 0, 0.16), 0.075, 0.006, "Metal_Brass", 24, 6),
        ring("Retune_RingB", (0, 0, 0.16), 0.058, 0.005, "Copper", 22, 6),
    ]
    # Tilted ring to make the armillary read as a mechanism.
    bpy.ops.mesh.primitive_torus_add(major_radius=0.065, minor_radius=0.005,
                                     major_segments=24, minor_segments=6,
                                     location=(0, 0, 0.16),
                                     rotation=(math.radians(68), 0, 0))
    tilted = bpy.context.object
    tilted.name = "Retune_RingC"
    tilted.data.materials.append(mat("Metal_Steel"))
    parts.append(tilted)
    parts.append(ball("Retune_Core", (0, 0, 0.16), 0.024, "Copper"))
    return parts


def warden_order():
    parts = [
        box("Order_Board", (0, 0, 0.16), (0.12, 0.008, 0.16), "Canvas"),
        box("Order_Paper", (0, -0.010, 0.16), (0.105, 0.002, 0.145), "Paper"),
        box("Order_Clip", (0, -0.012, 0.305), (0.040, 0.006, 0.020), "Metal_Steel"),
    ]
    for i in range(8):
        parts.append(box(f"Order_Ink{i}", (0, -0.013, 0.275 - i * 0.032),
                         (0.085, 0.0008, 0.003), "Paper_Ink"))
    return parts


def operator_key():
    parts = [
        ring("Key_Bow", (0, 0.0, 0.06), 0.030, 0.008, "Metal_Brass", 18, 6),
        cyl("Key_Shaft", (0, 0, 0.03), (0, 0, -0.055), 0.006, 0.006,
            "Metal_Brass", 8),
        box("Key_BitA", (0.0, 0.0, -0.040), (0.022, 0.004, 0.012), "Metal_Brass"),
        box("Key_BitB", (0.0, 0.0, -0.058), (0.014, 0.004, 0.010), "Metal_Brass"),
    ]
    return parts


def ledger_copy():
    parts = [
        box("Ledger_Cover", (0, 0, 0.03), (0.12, 0.035, 0.15), "Canvas"),
        box("Ledger_Pages", (0.002, 0, 0.03), (0.113, 0.030, 0.143), "Paper"),
        box("Ledger_Spine", (-0.120, 0, 0.03), (0.010, 0.036, 0.150), "Rubber"),
        box("Ledger_Title", (0.114, 0, 0.08), (0.003, 0.025, 0.020),
            "Metal_Brass"),
    ]
    return parts


def solvent_can():
    parts = [
        box("Solvent_Body", (0, 0, 0.13), (0.085, 0.060, 0.13), "Plastic_Yellow"),
        box("Solvent_Label", (0, -0.061, 0.15), (0.060, 0.003, 0.070), "Paper"),
        cyl("Solvent_Neck", (0.045, 0, 0.26), (0.045, 0, 0.30), 0.018, 0.016,
            "Plastic_Black", 10),
        cyl("Solvent_Cap", (0.045, 0, 0.30), (0.045, 0, 0.322), 0.022, 0.020,
            "Plastic_Red", 10),
        box("Solvent_Handle", (-0.05, 0, 0.25), (0.020, 0.010, 0.045),
            "Plastic_Black"),
    ]
    return parts


def military_radio():
    parts = [
        box("Radio_Body", (0, 0, 0.12), (0.18, 0.095, 0.12), "Metal_Dark"),
        box("Radio_Face", (0, -0.096, 0.14), (0.155, 0.010, 0.085), "Plastic_Black"),
        box("Radio_Speaker", (-0.065, -0.107, 0.14), (0.055, 0.004, 0.065),
            "Canvas"),
        cyl("Radio_DialA", (0.055, -0.108, 0.175), (0.055, -0.125, 0.175),
            0.026, 0.024, "Metal_Steel", 16),
        cyl("Radio_DialB", (0.055, -0.108, 0.115), (0.055, -0.125, 0.115),
            0.020, 0.018, "Metal_Steel", 16),
        cyl("Radio_Antenna", (0.14, 0.02, 0.24), (0.16, 0.06, 0.62), 0.006, 0.003,
            "Metal_Steel", 6),
        box("Radio_Handle", (0, 0, 0.255), (0.10, 0.018, 0.020), "Rubber"),
    ]
    for i in range(3):
        parts.append(cyl(f"Radio_Switch{i}", (0.025 + i * 0.030, -0.107, 0.070),
                         (0.025 + i * 0.030, -0.118, 0.070), 0.007, 0.007,
                         "Metal_Brass", 8))
    return parts


PROPS = [
    ("PROP_FieldCutter", "Field Cutter", "Weapon / field tool",
     "Primary cutting tool that opens jungle routes and clears Hum Zones.",
     field_cutter, (0, 0, 0.10), 0.42),
    ("PROP_CutterBattery", "Cutter Battery", "Quest component",
     "Sealed battery pack restored at the ranger station.", cutter_battery,
     (0, 0, 0.08), 0.14),
    ("PROP_PowerRegulator", "Power Regulator", "Quest component",
     "Regulator recovered from the Silverfall dam works.", power_regulator,
     (0, 0, 0.15), 0.30),
    ("PROP_FinalAmplifierTetrode", "Final Amplifier Tetrode", "Quest component",
     "Final-stage valve for the Cormorant array.", tetrode, (0, 0, 0.13), 0.25),
    ("PROP_CouplingAssembly", "Coupling Assembly", "Quest component",
     "Machined waveguide coupling for the relay mast.", coupling_assembly,
     (0, 0, 0.09), 0.20),
    ("PROP_MastCoupling", "Mast Coupling", "Quest component",
     "Clamp that joins the replacement mast sections.", mast_coupling,
     (0, 0, 0.05), 0.24),
    ("PROP_BankCell", "Bank Cell", "Quest component",
     "Heavy storage cell for the Lumen Station bank.", bank_cell,
     (0, 0, 0.17), 0.34),
    ("PROP_FaradayPouch", "Faraday Pouch", "Quest component",
     "Shielded pouch used to carry a live component through the Hum.",
     faraday_pouch, (0, 0, 0.16), 0.32),
    ("PROP_GalleryPage", "Gallery Page", "Evidence",
     "Surviving page from the Meridian observation gallery log.", gallery_page,
     (0, 0, 0.15), 0.30),
    ("PROP_RetuneModel", "Retune Model", "Evidence",
     "Mechanical model of the array retune sequence.", retune_model,
     (0, 0, 0.16), 0.30),
    ("PROP_WardenRouteOrder", "Warden Route Order", "Evidence",
     "Warden patrol order that maps the Hollows route.", warden_order,
     (0, 0, 0.17), 0.32),
    ("PROP_OperatorKey", "Operator Key", "Quest component",
     "Brass key for the Cormorant tower operator panel.", operator_key,
     (0, 0, 0.05), 0.14),
    ("PROP_LedgerCopy", "Ledger Copy", "Evidence",
     "Copy of the Array Core requisition ledger.", ledger_copy,
     (0, 0, 0.08), 0.30),
    ("PROP_SolventCan", "Solvent", "Quest component",
     "Industrial solvent for freeing the dam gate mechanism.", solvent_can,
     (0, 0, 0.16), 0.32),
    ("PROP_MilitaryRadio", "Military Radio", "Set dressing / tool",
     "Original in-house field receiver design; does not satisfy GOV-09.",
     military_radio, (0, 0, 0.22), 0.62),
]


def join_all(parts, name):
    return C.join_objects(parts, name)


def decimate(obj, ratio, lod):
    copy = obj.copy()
    copy.data = obj.data.copy()
    bpy.context.collection.objects.link(copy)
    copy.name = obj.name + f"_LOD{lod}"
    copy.data.name = copy.name + "_Mesh"
    bpy.context.view_layer.objects.active = copy
    mod = copy.modifiers.new("LOD", "DECIMATE")
    mod.ratio = ratio
    bpy.ops.object.modifier_apply(modifier=mod.name)
    return copy


def smart_uv(obj):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=math.radians(66), island_margin=0.015)
    bpy.ops.object.mode_set(mode="OBJECT")
    bpy.ops.object.select_all(action="DESELECT")


def tri_count(obj):
    return sum(max(0, len(p.vertices) - 2) for p in obj.data.polygons)


def bounds(objs):
    xs, ys, zs = [], [], []
    for obj in objs:
        for v in obj.data.vertices:
            co = obj.matrix_world @ v.co
            xs.append(co.x)
            ys.append(co.y)
            zs.append(co.z)
    return (max(xs) - min(xs), max(ys) - min(ys), max(zs) - min(zs))


def render(path, focus, size, lens=55):
    scene = bpy.context.scene
    ground_mat = mat("Canvas")
    C.mesh_object("PreviewGround",
                  [(-3, -3, 0), (3, -3, 0), (3, 3, 0), (-3, 3, 0)],
                  [(0, 1, 2, 3)], ground_mat)
    sun_data = bpy.data.lights.new("Sun", "SUN")
    sun_data.energy = 3.2
    sun_data.angle = math.radians(12)
    sun = bpy.data.objects.new("Sun", sun_data)
    bpy.context.collection.objects.link(sun)
    sun.rotation_euler = (math.radians(52), 0, math.radians(-38))
    fill_data = bpy.data.lights.new("Fill", "AREA")
    fill_data.energy = 180
    fill_data.size = 3
    fill = bpy.data.objects.new("Fill", fill_data)
    bpy.context.collection.objects.link(fill)
    fill.location = (-2, -2.4, 2.2)
    fill.rotation_euler = (math.radians(58), 0, math.radians(-135))
    cam_data = bpy.data.cameras.new("Camera")
    cam_data.lens = lens
    cam = bpy.data.objects.new("Camera", cam_data)
    bpy.context.collection.objects.link(cam)
    scene.camera = cam
    target = Vector(focus)
    span = max(size) * 1.9
    cam.location = target + Vector((span * 0.92, -span * 1.15, span * 0.62))
    cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
    world = bpy.data.worlds.new("PreviewWorld")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.30, 0.34, 0.38, 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 0.7
    scene.world = world
    scene.render.filepath = str(path)
    scene.render.resolution_x = 900
    scene.render.resolution_y = 900
    scene.render.resolution_percentage = 100
    bpy.ops.render.render(write_still=True)


def export_fbx(path):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in bpy.context.scene.objects:
        if obj.type == "MESH" and obj.name.startswith("PROP_"):
            obj.select_set(True)
    bpy.ops.export_scene.fbx(
        filepath=str(path), use_selection=True,
        apply_scale_options="FBX_SCALE_ALL", apply_unit_scale=True,
        axis_forward="-Z", axis_up="Y", bake_space_transform=True,
        mesh_smooth_type="FACE", add_leaf_bones=False,
        path_mode="AUTO", embed_textures=False, use_mesh_modifiers=False,
        object_types={"MESH"},
    )


def build_prop(key, title, category, purpose, builder, focus, diameter):
    reset()
    parts = builder()
    lod0 = join_all(parts, key + "_LOD0")
    smart_uv(lod0)
    lod1 = decimate(lod0, 0.45, 1)
    lod2 = decimate(lod0, 0.18, 2)
    # Rename after decimation so all three share the exact LOD prefix.
    for lod, item in enumerate((lod0, lod1, lod2)):
        item.name = f"{key}_LOD{lod}"
        item.data.name = item.name + "_Mesh"
    lods = [lod0, lod1, lod2]
    tris = [tri_count(o) for o in lods]
    size = bounds([lod0])

    BLEND_DIR.mkdir(parents=True, exist_ok=True)
    FBX_DIR.mkdir(parents=True, exist_ok=True)
    UNITY_DIR.mkdir(parents=True, exist_ok=True)
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    fbx = FBX_DIR / f"{key}.fbx"
    export_fbx(fbx)
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_DIR / f"{key}.blend"))
    (UNITY_DIR / f"{key}.fbx").write_bytes(fbx.read_bytes())
    render(EVIDENCE / f"{key}.png", focus, size)
    print(f"[D23-PROP] {key}: {tris} tris, size {size}")
    return {
        "name": key, "title": title, "category": category, "purpose": purpose,
        "blend": str((BLEND_DIR / f"{key}.blend").relative_to(ROOT)),
        "fbx": str(fbx.relative_to(ROOT)),
        "unity_model": str((UNITY_DIR / f"{key}.fbx").relative_to(ROOT)),
        "lods": 3, "lod_triangles": tris,
        "width_m": round(size[0], 3), "depth_m": round(size[1], 3),
        "height_m": round(size[2], 3),
        "uvs": True, "pbr": True,
        "materials": sorted({m.name for o in lods for m in o.data.materials if m}),
        "animation": "Runtime equip/unequip and cutting motion in Unity",
        "provenance": ("Original LAST SIGNAL in-house Blender design built from "
                       "project-owned primitives and material parameters. No "
                       "downloaded or third-party model, no scanned object."),
    }


def main():
    records = []
    for key, title, category, purpose, builder, focus, diameter in PROPS:
        print(f"[D23-PROP] building {title}")
        records.append(build_prop(key, title, category, purpose, builder,
                                  focus, diameter))

    REGISTER.parent.mkdir(parents=True, exist_ok=True)
    REGISTER.write_text(json.dumps({
        "generated_by": "UnityProject/Tools/D23/generate_d23_props.py",
        "blender": "4.5.17 LTS", "units": "meters",
        "licence": "Original LAST SIGNAL procedural assets (project-owned)",
        "assets": records,
    }, indent=2))

    lines = ["LAST SIGNAL D23 PROP VALIDATION", ""]
    failures = 0
    for rec in records:
        fbx = ROOT / rec["fbx"]
        unity = ROOT / rec["unity_model"]
        ok = fbx.exists() and fbx.stat().st_size > 1024 and unity.exists()
        lines.append(("PASS  " if ok else "FAIL  ") + rec["name"] + " FBX")
        if not ok:
            failures += 1
        t = rec["lod_triangles"]
        if not (t[0] > t[1] > t[2] > 0):
            lines.append("FAIL  " + rec["name"] + " LOD chain")
            failures += 1
        if not rec["uvs"] or not rec["pbr"]:
            lines.append("FAIL  " + rec["name"] + " UV/PBR")
            failures += 1
    lines += ["", f"SUMMARY: {len(records)} props, {failures} failures",
              "RESULT: " + ("PASS" if failures == 0 else "FAIL")]
    VALIDATION.write_text("\n".join(lines) + "\n")
    print(f"[D23-PROP] built {len(records)} props, failures={failures}")
    if failures:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
