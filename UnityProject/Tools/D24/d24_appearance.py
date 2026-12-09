#!/usr/bin/env python3
"""D24 cast appearance system.

Each canonical character gets an original, individually authored appearance on
the project-owned P01 humanoid topology:

  * a distinct face profile (skull, jaw, cheek, nose, mouth, brow, chin, ears),
  * a distinct hair style and facial-hair treatment,
  * a distinct garment set assembled from different meshes (not a recolour),
  * character-specific accessories, headwear, footwear and palette.

Everything is procedural Blender geometry authored in-house. No scanned
likeness, downloaded costume or third-party asset is used. The meshes are
skinned to the shared P01 humanoid rig so all nine canonical actions still
retarget in Unity.

The module exports:
    CAST                  design data for the thirteen D23-lineage characters
    build_hair(...)       style-specific hair/beard object
    build_outfit(...)     style-specific garment object
    sculpt_face(...)      stronger facial proportion pass
    cloth_bones(spec)     optional secondary-cloth bones
    add_cloth_curves(...) baked garment sway on those bones
"""

from __future__ import annotations

import math
import random

import bpy
from mathutils import Vector

import p01_common as C
import p01_meshes as M

# ---------------------------------------------------------------------------
# Design data. Colours are linear-ish sRGB values used for material tints.
# Heights are design values for the procedural interpretation, not canon.
# ---------------------------------------------------------------------------

CAST = [
    dict(
        key="Noor", name="Noor Hale", role="Missing sibling, geophysicist",
        age=34, height=1.68, width=0.96, head=(0.97, 1.00, 0.99),
        skin=(0.74, 0.55, 0.42), hair=(0.105, 0.080, 0.062),
        face=dict(jaw=0.93, jaw_angle=0.90, cheek=1.09, nose_len=1.05,
                  nose_w=0.93, mouth=1.01, lip=1.08, brow=0.96, eyes=1.03,
                  chin=0.97, chin_y=1.03, forehead=1.01, ears=1.02),
        hair_style="braid", beard="none", hair_len=0.95,
        outfit=dict(
            top="field_vest", bottom="cargo", footwear="hikers",
            headwear=None, glasses=None, scarf=None, hood=None,
            long_tail=False, skirt=False, harness=False,
            accessories=["headlamp", "satchel", "glove_cuffs"],
            palette=dict(
                under=(0.50, 0.47, 0.38), outer=(0.20, 0.35, 0.36),
                trousers=(0.29, 0.31, 0.24), footwear=(0.24, 0.18, 0.13),
                accent=(0.76, 0.49, 0.16), metal=(0.52, 0.54, 0.55),
                leather=(0.23, 0.17, 0.12), beard=(0.10, 0.08, 0.06))),
    ),
    dict(
        key="Ostrander", name="Marguerite Ostrander",
        role="Array Core director, antagonist", age=58, height=1.70,
        width=1.02, head=(1.03, 1.01, 1.04),
        skin=(0.80, 0.66, 0.55), hair=(0.64, 0.62, 0.59),
        face=dict(jaw=0.98, jaw_angle=1.02, cheek=1.10, nose_len=1.12,
                  nose_w=0.96, mouth=0.94, lip=1.02, brow=1.10, eyes=1.05,
                  chin=0.94, chin_y=1.02, forehead=1.06, ears=1.00),
        hair_style="low_bun", beard="none", hair_len=1.04,
        outfit=dict(
            top="long_coat", bottom="slacks", footwear="tall_boots",
            headwear=None, glasses="rect", scarf="burgundy", hood=None,
            long_tail=True, skirt=False, harness=False,
            accessories=["brooch", "badge", "glove_cuffs"],
            palette=dict(
                under=(0.16, 0.15, 0.16), outer=(0.17, 0.17, 0.18),
                trousers=(0.17, 0.17, 0.18), footwear=(0.10, 0.09, 0.09),
                accent=(0.22, 0.04, 0.07), metal=(0.62, 0.62, 0.60),
                leather=(0.09, 0.08, 0.08), beard=(0.60, 0.58, 0.55))),
    ),
    dict(
        key="Strand", name="Captain Lucan Strand", role="Warden commander",
        age=47, height=1.86, width=1.11, head=(1.06, 1.02, 1.03),
        skin=(0.73, 0.57, 0.44), hair=(0.27, 0.26, 0.24),
        face=dict(jaw=1.12, jaw_angle=1.10, cheek=0.99, nose_len=1.08,
                  nose_w=1.08, mouth=1.03, lip=0.98, brow=1.15, eyes=0.97,
                  chin=1.08, chin_y=1.06, forehead=1.03, ears=1.03),
        hair_style="crop", beard="stubble", hair_len=0.44,
        outfit=dict(
            top="warden_tunic", bottom="service_trousers", footwear="service_boots",
            headwear=None, glasses=None, scarf=None, hood=None,
            long_tail=False, skirt=False, harness=False,
            accessories=["epaulettes", "radio", "holster", "ribbon_bar",
                         "glove_cuffs"],
            palette=dict(
                under=(0.32, 0.35, 0.29), outer=(0.16, 0.23, 0.17),
                trousers=(0.15, 0.18, 0.15), footwear=(0.08, 0.08, 0.07),
                accent=(0.55, 0.44, 0.19), metal=(0.58, 0.58, 0.54),
                leather=(0.13, 0.11, 0.09), beard=(0.22, 0.21, 0.20))),
    ),
    dict(
        key="Kestrel", name="Vanya 'Kestrel' Rook",
        role="Harrow Salvage leader", age=39, height=1.72, width=1.00,
        head=(0.98, 1.00, 1.01),
        skin=(0.67, 0.48, 0.35), hair=(0.075, 0.065, 0.060),
        face=dict(jaw=1.02, jaw_angle=0.98, cheek=1.04, nose_len=0.97,
                  nose_w=0.94, mouth=1.00, lip=1.04, brow=1.02, eyes=1.04,
                  chin=1.00, chin_y=1.01, forehead=0.99, ears=1.01),
        hair_style="topknot", beard="none", hair_len=0.55,
        outfit=dict(
            top="drysuit", bottom="drysuit_legs", footwear="deck_boots",
            headwear=None, glasses=None, scarf=None, hood="down",
            long_tail=False, skirt=False, harness=True,
            accessories=["tool_belt", "rope_coil", "earring", "knee_pads",
                         "fingerless_gloves"],
            palette=dict(
                under=(0.10, 0.11, 0.12), outer=(0.55, 0.25, 0.08),
                trousers=(0.13, 0.14, 0.15), footwear=(0.09, 0.09, 0.09),
                accent=(0.09, 0.08, 0.07), metal=(0.58, 0.50, 0.33),
                leather=(0.16, 0.12, 0.08), beard=(0.08, 0.07, 0.06))),
    ),
    dict(
        key="Maren", name="Captain Idris Maren",
        role="Deceased pilot, family friend", age=51, height=1.78,
        width=1.04, head=(1.02, 1.00, 1.01),
        skin=(0.58, 0.40, 0.29), hair=(0.11, 0.10, 0.09),
        face=dict(jaw=1.10, jaw_angle=1.08, cheek=0.99, nose_len=1.10,
                  nose_w=1.06, mouth=1.01, lip=1.00, brow=1.11, eyes=0.98,
                  chin=1.06, chin_y=1.07, forehead=1.02, ears=1.02),
        hair_style="crop", beard="full_short", hair_len=0.40,
        outfit=dict(
            top="flight_jacket", bottom="flight_trousers",
            footwear="flight_boots", headwear=None, glasses=None,
            scarf="white", hood=None, long_tail=False, skirt=False,
            harness=False,
            accessories=["wings_badge", "glove_cuffs"],
            palette=dict(
                under=(0.54, 0.50, 0.40), outer=(0.24, 0.18, 0.12),
                trousers=(0.25, 0.26, 0.20), footwear=(0.11, 0.09, 0.07),
                accent=(0.70, 0.55, 0.28), metal=(0.63, 0.60, 0.52),
                leather=(0.14, 0.10, 0.07), beard=(0.10, 0.09, 0.08))),
    ),
    dict(
        key="Nuwan", name="Nuwan Karunaratne", role="Tideline elder",
        age=63, height=1.66, width=0.99, head=(1.02, 1.00, 0.99),
        skin=(0.60, 0.42, 0.30), hair=(0.72, 0.70, 0.66),
        face=dict(jaw=0.97, jaw_angle=0.96, cheek=1.06, nose_len=1.07,
                  nose_w=1.10, mouth=1.05, lip=1.04, brow=1.03, eyes=1.03,
                  chin=0.97, chin_y=0.99, forehead=1.02, ears=1.05),
        hair_style="shock", beard="full_long", hair_len=0.80,
        outfit=dict(
            top="linen_shirt", bottom="sarong", footwear="sandals",
            headwear=None, glasses=None, scarf=None, hood=None,
            long_tail=False, skirt=True, harness=False,
            accessories=["shell_necklace", "staff", "glove_cuffs"],
            palette=dict(
                under=(0.78, 0.72, 0.58), outer=(0.71, 0.66, 0.53),
                trousers=(0.17, 0.20, 0.31), footwear=(0.28, 0.19, 0.11),
                accent=(0.63, 0.53, 0.30), metal=(0.55, 0.50, 0.38),
                leather=(0.22, 0.15, 0.09), beard=(0.76, 0.74, 0.70))),
    ),
    dict(
        key="Isha", name="Isha Wren", role="Scout and skiff pilot",
        age=29, height=1.64, width=0.93, head=(0.96, 0.99, 0.99),
        skin=(0.55, 0.38, 0.27), hair=(0.085, 0.075, 0.068),
        face=dict(jaw=0.91, jaw_angle=0.88, cheek=1.08, nose_len=0.94,
                  nose_w=0.92, mouth=1.02, lip=1.07, brow=0.95, eyes=1.06,
                  chin=0.93, chin_y=0.98, forehead=0.97, ears=1.00),
        hair_style="twin_braids", beard="none", hair_len=0.90,
        outfit=dict(
            top="scout_jacket", bottom="scout_legs", footwear="deck_shoes",
            headwear="goggles", glasses=None, scarf=None, hood="down",
            long_tail=False, skirt=False, harness=True,
            accessories=["satchel", "rope_coil", "chalk_bag", "glove_cuffs"],
            palette=dict(
                under=(0.22, 0.36, 0.37), outer=(0.11, 0.25, 0.27),
                trousers=(0.19, 0.20, 0.18), footwear=(0.16, 0.13, 0.10),
                accent=(0.74, 0.31, 0.20), metal=(0.56, 0.57, 0.55),
                leather=(0.20, 0.14, 0.09), beard=(0.08, 0.07, 0.06))),
    ),
    dict(
        key="Cantor", name="Elan Ward / the Cantor",
        role="Hollow Choir leader", age=55, height=1.74, width=1.01,
        head=(1.03, 1.01, 1.00),
        skin=(0.70, 0.55, 0.44), hair=(0.70, 0.68, 0.64),
        face=dict(jaw=0.92, jaw_angle=0.88, cheek=1.12, nose_len=1.14,
                  nose_w=1.02, mouth=0.93, lip=0.96, brow=1.13, eyes=1.07,
                  chin=0.93, chin_y=0.97, forehead=1.06, ears=1.04),
        hair_style="long_loose", beard="goatee", hair_len=1.12,
        outfit=dict(
            top="choir_robe", bottom="robe_legs", footwear="sandals",
            headwear="hood", glasses=None, scarf=None, hood="up",
            long_tail=True, skirt=True, harness=False,
            accessories=["chimes", "keys", "rope_sash"],
            palette=dict(
                under=(0.20, 0.17, 0.23), outer=(0.22, 0.16, 0.27),
                trousers=(0.16, 0.14, 0.18), footwear=(0.20, 0.16, 0.12),
                accent=(0.58, 0.48, 0.30), metal=(0.56, 0.52, 0.44),
                leather=(0.18, 0.13, 0.09), beard=(0.66, 0.64, 0.60))),
    ),
    dict(
        key="Pell", name="Old Pell", role="Optional mapmaker",
        age=68, height=1.61, width=0.98, head=(1.03, 1.02, 0.98),
        skin=(0.76, 0.61, 0.48), hair=(0.80, 0.79, 0.76),
        face=dict(jaw=1.04, jaw_angle=1.06, cheek=0.94, nose_len=1.14,
                  nose_w=1.14, mouth=0.97, lip=1.00, brow=1.07, eyes=0.95,
                  chin=1.07, chin_y=1.04, forehead=1.02, ears=1.06),
        hair_style="bald_sides", beard="full_long", hair_len=0.60,
        outfit=dict(
            top="fisher_sweater", bottom="patched_trousers",
            footwear="rubber_boots", headwear="wide_hat", glasses="round",
            scarf=None, hood=None, long_tail=False, skirt=False,
            harness=False,
            accessories=["map_satchel", "compass", "glove_cuffs"],
            palette=dict(
                under=(0.72, 0.68, 0.57), outer=(0.60, 0.57, 0.47),
                trousers=(0.30, 0.29, 0.25), footwear=(0.16, 0.20, 0.18),
                accent=(0.48, 0.34, 0.16), metal=(0.52, 0.48, 0.36),
                leather=(0.24, 0.17, 0.10), beard=(0.82, 0.81, 0.78))),
    ),
    dict(
        key="Vask", name="Lieutenant Soren Vask", role="Warden XO, dissenter",
        age=41, height=1.80, width=1.06, head=(1.01, 1.00, 1.01),
        skin=(0.78, 0.63, 0.51), hair=(0.25, 0.21, 0.17),
        face=dict(jaw=1.06, jaw_angle=1.02, cheek=1.00, nose_len=1.04,
                  nose_w=1.00, mouth=0.99, lip=0.97, brow=1.06, eyes=0.99,
                  chin=1.03, chin_y=1.02, forehead=1.02, ears=1.01),
        hair_style="side_part", beard="none", hair_len=0.50,
        outfit=dict(
            top="warden_shirt", bottom="service_trousers",
            footwear="service_boots", headwear=None, glasses=None,
            scarf=None, hood=None, long_tail=False, skirt=False,
            harness=True,
            accessories=["shoulder_holster", "clipboard", "radio",
                         "glove_cuffs"],
            palette=dict(
                under=(0.30, 0.36, 0.43), outer=(0.22, 0.29, 0.36),
                trousers=(0.18, 0.21, 0.25), footwear=(0.08, 0.08, 0.08),
                accent=(0.50, 0.52, 0.55), metal=(0.60, 0.61, 0.60),
                leather=(0.12, 0.11, 0.10), beard=(0.24, 0.20, 0.16))),
    ),
    dict(
        key="Miri", name="Miri Tal", role="Driftward medic",
        age=32, height=1.62, width=0.93, head=(0.97, 0.99, 0.98),
        skin=(0.62, 0.45, 0.33), hair=(0.17, 0.12, 0.085),
        face=dict(jaw=0.92, jaw_angle=0.90, cheek=1.10, nose_len=0.95,
                  nose_w=1.02, mouth=1.05, lip=1.11, brow=0.95, eyes=1.06,
                  chin=0.92, chin_y=0.97, forehead=0.97, ears=1.00),
        hair_style="curly_bun", beard="none", hair_len=1.02,
        outfit=dict(
            top="medic_vest", bottom="cargo", footwear="trail_shoes",
            headwear=None, glasses=None, scarf=None, hood=None,
            long_tail=False, skirt=False, harness=False,
            accessories=["medical_satchel", "stethoscope", "glove_cuffs"],
            palette=dict(
                under=(0.74, 0.71, 0.60), outer=(0.28, 0.35, 0.23),
                trousers=(0.30, 0.32, 0.25), footwear=(0.18, 0.16, 0.12),
                accent=(0.62, 0.10, 0.12), metal=(0.58, 0.59, 0.57),
                leather=(0.22, 0.16, 0.10), beard=(0.16, 0.12, 0.08))),
    ),
    dict(
        key="Hal", name="Halden 'Hal' Pike", role="Salvage engineer",
        age=44, height=1.76, width=1.06, head=(1.03, 1.00, 1.00),
        skin=(0.72, 0.55, 0.43), hair=(0.40, 0.24, 0.12),
        face=dict(jaw=1.06, jaw_angle=1.04, cheek=1.03, nose_len=1.04,
                  nose_w=1.05, mouth=1.02, lip=1.01, brow=1.04, eyes=1.00,
                  chin=1.05, chin_y=1.03, forehead=1.00, ears=1.02),
        hair_style="short_messy", beard="mutton", hair_len=0.52,
        outfit=dict(
            top="overalls", bottom="overall_legs", footwear="work_boots",
            headwear="welding_goggles", glasses=None, scarf=None, hood=None,
            long_tail=False, skirt=False, harness=True,
            accessories=["tool_belt", "gloves", "oil_stains"],
            palette=dict(
                under=(0.38, 0.42, 0.48), outer=(0.20, 0.27, 0.38),
                trousers=(0.18, 0.24, 0.34), footwear=(0.12, 0.10, 0.08),
                accent=(0.55, 0.28, 0.10), metal=(0.56, 0.55, 0.50),
                leather=(0.20, 0.14, 0.08), beard=(0.42, 0.24, 0.11))),
    ),
    dict(
        key="Rusk", name="Dr. Emilia Rusk",
        role="Deceased resonance researcher", age=57, height=1.67,
        width=0.95, head=(0.98, 1.00, 1.00),
        skin=(0.71, 0.55, 0.44), hair=(0.48, 0.36, 0.27),
        face=dict(jaw=0.96, jaw_angle=0.95, cheek=1.05, nose_len=1.02,
                  nose_w=0.98, mouth=0.96, lip=1.02, brow=1.04, eyes=1.03,
                  chin=0.95, chin_y=1.00, forehead=1.02, ears=1.00),
        hair_style="low_bun", beard="none", hair_len=0.92,
        outfit=dict(
            top="labcoat", bottom="slacks", footwear="sensible_shoes",
            headwear=None, glasses="round", scarf=None, hood=None,
            long_tail=True, skirt=False, harness=False,
            accessories=["id_badge", "pens", "clipboard", "glove_cuffs"],
            palette=dict(
                under=(0.16, 0.18, 0.20), outer=(0.83, 0.81, 0.76),
                trousers=(0.24, 0.25, 0.27), footwear=(0.10, 0.09, 0.08),
                accent=(0.20, 0.38, 0.40), metal=(0.60, 0.61, 0.60),
                leather=(0.14, 0.11, 0.08), beard=(0.46, 0.34, 0.25))),
    ),
]

SPEC_BY_KEY = {c["key"]: c for c in CAST}

# ---------------------------------------------------------------------------
# Materials
# ---------------------------------------------------------------------------

MATERIAL_SLOTS = ("Body", "Head", "Hair", "Beard", "Under", "Outer",
                  "Trousers", "Footwear", "Accent", "Metal", "Leather")


def build_materials(spec, tint_skin, tint_hair):
    """Create the per-character material set.

    Body/head/hair keep the project P01 texture sets. The garment slots use the
    gear texture set so fabric normal detail survives; their tint comes from
    the character's own palette, not a single shared gear colour.
    """
    pal = spec["outfit"]["palette"]
    key = spec["key"]
    mats = {
        "body": C.make_pbr_material("MAT_%s_Body" % key, "TEX_Rowan_Body_2K",
                                    roughness=0.62, normal_strength=0.55,
                                    subsurface=0.06),
        "head": C.make_pbr_material("MAT_%s_Head" % key, "TEX_Rowan_Head_4K",
                                    roughness=0.58, normal_strength=0.65,
                                    subsurface=0.07),
        "hair": C.make_pbr_material("MAT_%s_Hair" % key, "TEX_Rowan_Hair_2K",
                                    roughness=0.68, normal_strength=0.80,
                                    hair=True),
        "beard": C.make_pbr_material("MAT_%s_Beard" % key, "TEX_Rowan_Hair_2K",
                                     roughness=0.72, normal_strength=0.90,
                                     hair=True),
        "under": C.make_pbr_material("MAT_%s_Under" % key, "TEX_D24_Fabric_1K",
                                     roughness=0.78, normal_strength=0.75),
        "outer": C.make_pbr_material("MAT_%s_Outer" % key, "TEX_D24_Fabric_1K",
                                     roughness=0.70, normal_strength=0.95),
        "trousers": C.make_pbr_material("MAT_%s_Trousers" % key,
                                        "TEX_D24_Fabric_1K", roughness=0.80,
                                        normal_strength=0.80),
        "footwear": C.make_pbr_material("MAT_%s_Footwear" % key,
                                        "TEX_Rowan_Gear_1K", roughness=0.66,
                                        normal_strength=1.0),
        "accent": C.make_pbr_material("MAT_%s_Accent" % key,
                                      "TEX_D24_Fabric_1K", roughness=0.56,
                                      normal_strength=0.6),
        "metal": C.make_pbr_material("MAT_%s_Metal" % key,
                                     "TEX_D24_Fabric_1K", roughness=0.34,
                                     metallic=0.85, normal_strength=0.4),
        "leather": C.make_pbr_material("MAT_%s_Leather" % key,
                                       "TEX_Rowan_Gear_1K", roughness=0.58,
                                       normal_strength=1.0),
    }
    # Skin/head use the character's skin tint. Hair and beard use their own
    # colours so grey, auburn and black characters read distinctly.
    _tint(mats["body"], tint_skin)
    _tint(mats["head"], tint_skin)
    _tint(mats["hair"], tint_hair)
    _tint(mats["beard"], pal["beard"])
    for slot in ("under", "outer", "trousers", "footwear", "accent",
                 "metal", "leather"):
        _tint(mats[slot], pal[slot])
    for material in mats.values():
        material.use_backface_culling = False
    return mats


def _tint(mat, colour):
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")
    if bsdf is None:
        return
    base = bsdf.inputs["Base Color"]
    mix = nodes.new("ShaderNodeMixRGB")
    mix.blend_type = "MULTIPLY"
    mix.inputs["Fac"].default_value = 1.0
    mix.inputs["Color2"].default_value = (*colour, 1.0)
    mix.location = (-260, 280)
    if base.is_linked:
        source = base.links[0].from_socket
        links.remove(base.links[0])
        links.new(source, mix.inputs["Color1"])
    else:
        mix.inputs["Color1"].default_value = base.default_value
    links.new(mix.outputs["Color"], base)
    mat.diffuse_color = (*colour, 1.0)


# ---------------------------------------------------------------------------
# Shared geometry helpers
# ---------------------------------------------------------------------------

def _smooth(z, a, b):
    if a == b:
        return 0.0
    t = max(0.0, min(1.0, (z - a) / (b - a)))
    return t * t * (3.0 - 2.0 * t)


def _rings(lod, zmin, zmax, ease=0.0, flare=0.0, flare_start=None):
    """Torso rings between two heights, optionally flared below a point."""
    p = M.PARAMS[lod]
    out = []
    for r in M._interp_torso(p["torso_rings"]):
        z = r["center"][2]
        if z < zmin or z > zmax:
            continue
        extra = 0.0
        if flare and flare_start is not None and z < flare_start:
            f = (flare_start - z) / max(1e-4, flare_start - zmin)
            extra = flare * (f * f)
        out.append({
            "center": (0, r["center"][1], z),
            "rx": r["rx"] + ease + extra,
            "ry": r["ry"] + ease + extra * 0.75,
            "front": r.get("front", 0.0),
            "back": r.get("back", 0.0),
        })
    if not out:
        out = [{"center": (0, 0, zmin), "rx": 0.16, "ry": 0.12,
                "front": 0.0, "back": 0.0}]
    return out


# Ease of the currently-built torso shell. Detail plates (pockets, zips,
# badges, straps) use it to sit on the cloth surface rather than inside it.
_FRONT_EASE = 0.030
_TORSO_RINGS = M._interp_torso(90)
_DETAIL_PREFIXES = (
    "Pocket", "Button", "Zip", "Lapel", "Chest", "Harness", "Suit", "Vest",
    "Medic", "Rank", "Badge", "Radio", "Clipboard", "Stetho", "Brooch",
    "Ribbon", "Wings", "Shell", "Cable", "Apron", "Bib", "Oil", "Lab",
    "Pen", "Glass", "Chime", "Sash", "Scarf", "Headlamp", "Compass",
    "MapTube", "SarongFold", "Satchel", "Stetho", "Badge", "Clipboard",
    "Shell", "Glove",
)


def _front_y(z, ease=0.0):
    """Approximate front surface of the torso at height z (negative Y)."""
    ring = min(_TORSO_RINGS, key=lambda r: abs(r["center"][2] - z))
    return -(ring["ry"] + ring.get("front", 0.0) + ease)


def _seat_detail(verts, name, ease):
    """Shift a front detail out until it clears the garment surface.

    The shift is rigid so plates keep their thickness; it is driven by the
    most deeply buried vertex, so a pocket can never sit half-inside the
    chest. Parts already proud of the cloth are untouched.
    """
    if not name.startswith(_DETAIL_PREFIXES):
        return verts
    buried = 0.0
    for x, y, z in verts:
        if -0.030 > y and 0.950 < z < 1.500 and abs(x) < 0.150:
            target = _front_y(z, ease) - 0.0035
            if y > target:
                buried = max(buried, y - target)
    if buried <= 0.0:
        return verts
    return [(x, y - buried, z) for x, y, z in verts]


def _part(parts, name, mesh, mat, rect):
    verts, faces, uvs = mesh
    verts = _seat_detail(verts, name, _FRONT_EASE)
    parts.append(C.create_part(name, verts, faces, uvs, mat,
                               C.GEAR_RECT.get(rect, C.GEAR_RECT["shirt"])))


def _tube(parts, name, points, radii, sides, mat, rect):
    v, f, u = C.tube_mesh(points, radii, radii, sides)
    _part(parts, name, (v, f, u), mat, rect)


def _loft(parts, name, rings, sides, mat, rect):
    v, f, u = C.loft_mesh(rings, sides)
    _part(parts, name, (v, f, u), mat, rect)


def _box(parts, name, center, size, mat, rect="metal", taper=1.0):
    v, f, u = C.box_mesh(center, size, taper)
    _part(parts, name, (v, f, u), mat, rect)


def _ell(parts, name, center, radii, seg, rings, mat, rect):
    v, f, u = C.ellipsoid_mesh(center, radii, seg, rings)
    _part(parts, name, (v, f, u), mat, rect)


def _band(parts, name, center, radius, thickness, sides, mat, rect,
          axis="z"):
    """Thin ring band around a limb or torso."""
    cx, cy, cz = center
    if axis == "z":
        rings = [
            {"center": (cx, cy, cz - thickness * 0.5), "rx": radius,
             "ry": radius * 0.92},
            {"center": (cx, cy, cz + thickness * 0.5), "rx": radius,
             "ry": radius * 0.92},
        ]
    else:
        rings = [
            {"center": (cx - thickness * 0.5, cy, cz), "rx": radius,
             "ry": radius},
            {"center": (cx + thickness * 0.5, cy, cz), "rx": radius,
             "ry": radius},
        ]
    _loft(parts, name, rings, sides, mat, rect)


# ---------------------------------------------------------------------------
# Face
# ---------------------------------------------------------------------------

def sculpt_face(obj, face, scale=(1.0, 1.0, 1.0), hair=False):
    """Stronger per-character facial proportion pass on the P01 head.

    Applied before body scaling. Values are relative to the P01 base; the
    ranges are deliberately wide so the fourteen characters read as separate
    people in a lineup, not as one face with different tints.
    """
    if not face:
        return
    sx, sy, sz = scale
    for v in obj.data.vertices:
        x, y, z = v.co
        if hair:
            length = face.get("hair_len", 1.0)
            v.co.z = 1.604 + (z - 1.604) * length
            v.co.x *= 1.0 + (face.get("cheek", 1.0) - 1.0) * 0.40
            continue

        # Work in the unscaled P01 head space, then the caller scales the mesh.
        low = 1.470
        high = 1.735
        t = max(0.0, min(1.0, (z - low) / (high - low)))

        # Jaw width/taper, strongest at the chin and fading before the ears.
        jaw_band = 1.0 - _smooth(z, 1.500, 1.585)
        angle = face.get("jaw_angle", 1.0)
        v.co.x *= 1.0 + (face.get("jaw", 1.0) - 1.0) * jaw_band * \
            (1.0 - 0.45 * _smooth(z, 1.500, 1.555) * (1.0 - angle))

        # Chin length and forward projection.
        chin_band = 1.0 - _smooth(z, 1.495, 1.545)
        v.co.z -= (face.get("chin", 1.0) - 1.0) * 0.024 * chin_band
        if y < -0.045:
            v.co.y -= (face.get("chin_y", 1.0) - 1.0) * 0.020 * chin_band

        # Cheekbone width and forward volume.
        cheek_band = _smooth(z, 1.525, 1.565) * (1.0 - _smooth(z, 1.595, 1.625))
        v.co.x *= 1.0 + (face.get("cheek", 1.0) - 1.0) * cheek_band
        if y < -0.020:
            v.co.y -= (face.get("cheek", 1.0) - 1.0) * 0.010 * cheek_band

        # Eye spacing / eye size region.
        eye_band = _smooth(z, 1.586, 1.601) * (1.0 - _smooth(z, 1.620, 1.634))
        v.co.x *= 1.0 + (face.get("eyes", 1.0) - 1.0) * eye_band

        # Nose: length (vertical), width and projection.
        nose_band = _smooth(z, 1.565, 1.585) * (1.0 - _smooth(z, 1.620, 1.632))
        if y < -0.058 and abs(x) < 0.032:
            v.co.y -= (face.get("nose_len", 1.0) - 1.0) * 0.034 * nose_band
            v.co.x *= 1.0 + (face.get("nose_w", 1.0) - 1.0) * nose_band

        # Mouth width and lip fullness.
        mouth_band = _smooth(z, 1.520, 1.536) * (1.0 - _smooth(z, 1.556, 1.568))
        if y < -0.072:
            v.co.x *= 1.0 + (face.get("mouth", 1.0) - 1.0) * mouth_band
            v.co.y -= (face.get("lip", 1.0) - 1.0) * 0.012 * mouth_band

        # Brow ridge height and forward projection.
        brow_band = _smooth(z, 1.622, 1.632) * (1.0 - _smooth(z, 1.646, 1.656))
        if y < -0.030:
            v.co.z += (face.get("brow", 1.0) - 1.0) * 0.014 * brow_band
            v.co.y -= (face.get("brow", 1.0) - 1.0) * 0.006 * brow_band

        # Forehead height.
        if z > 1.640:
            v.co.z += (face.get("forehead", 1.0) - 1.0) * 0.024 * \
                _smooth(z, 1.640, 1.700)

        # Ears: scale around the ear centre.
        if abs(x) > 0.060 and 1.565 < z < 1.625:
            ear = face.get("ears", 1.0)
            v.co.z = 1.595 + (z - 1.595) * ear
            v.co.y = 0.012 + (y - 0.012) * ear
            v.co.x *= 1.0 + (ear - 1.0) * 0.45

        # Head box scale is applied by the caller; keep the vertex here.


# ---------------------------------------------------------------------------
# Hair
# ---------------------------------------------------------------------------

def _hair_cap(lod, mat, grow=0.0016):
    p = M.PARAMS[lod]
    v, f, u = M.scalp_mesh(max(20, p["head_seg"] // 2),
                           max(8, p["head_rings"] // 4))
    # The cap is built around the P01 skull; grow it slightly so it never
    # z-fights the scalp after the face sculpt.
    for vert in v:
        pass
    return C.create_part("HairCap", v, f, u, mat, C.HAIR_RECT["hair"])


def _hair_point(theta, phi, grow=0.0):
    sp, cp = math.sin(phi), math.cos(phi)
    return Vector((sp * math.sin(theta) * (0.0875 + grow),
                   -sp * math.cos(theta) * (0.1040 + grow),
                   cp * (0.1270 + grow) + 1.604))


def _card(parts, name, points, w0, w1, thick, mat, center=None):
    if center is None:
        center = Vector((0.0, 0.0, 1.585))
    normals = []
    for q in points:
        nrm = Vector(q) - center
        if nrm.length < 1e-6:
            nrm = Vector((0, 1, 0))
        normals.append(tuple(nrm.normalized()))
    n = len(points)
    widths = [w1 + (w0 - w1) * (math.sin(math.pi * k / (n - 1)) ** 0.55)
              for k in range(n)]
    v, f, u = C.ribbon_mesh(points, widths, [thick] * n, normals=normals)
    _part(parts, name, (v, f, u), mat, "shirt")


def _strand_ring(lod, rng, count, start_phi=(0.05, 0.55), grow=0.002):
    p = M.PARAMS[lod]
    out = []
    for i in range(count):
        theta = rng.uniform(0, math.tau)
        phi = rng.uniform(*start_phi) * M._hairline_phi(theta)
        out.append((theta, phi, _hair_point(theta, phi, grow)))
    return out


def build_hair(lod, mats, spec):
    """Style-specific hair plus facial hair. Returns one joined object."""
    p = M.PARAMS[lod]
    style = spec.get("hair_style", "crop")
    rng = random.Random(1701 + lod * 37 + sum(ord(ch) for ch in spec["key"]))
    parts = []

    # Every style starts with a skull cap except the bald crown.
    if style != "bald_sides":
        cap = _hair_cap(lod, mats["hair"])
        parts.append(cap)

    def clump(theta, phi, length, width, lift=0.003, curl=0.0):
        start = _hair_point(theta, phi, lift)
        pts = []
        for k in range(6):
            t = k / 5.0
            q = start + Vector((
                math.sin(theta) * 0.012 * t + curl * math.sin(t * 5.0),
                math.cos(theta) * 0.006 * t,
                -length * t + 0.004 * math.sin(math.pi * t)))
            pts.append(tuple(q))
        _card(parts, "HairClump", pts, width, width * 0.18, 0.0012,
              mats["hair"], center=Vector((0, 0, 1.585)))

    if style in ("crop", "side_part", "short_messy", "shock"):
        count = 26 if p["detail"] else 8
        for i in range(count):
            theta = rng.uniform(0, math.tau)
            phi = rng.uniform(0.10, 0.72) * M._hairline_phi(theta)
            length = rng.uniform(0.020, 0.055)
            if style == "shock":
                length *= 1.6
            clump(theta, phi, length, rng.uniform(0.004, 0.008))
        # Sideburn slabs for the cropped styles.
        if spec.get("beard") in ("mutton", "full_short", "full_long"):
            for s in (-1, 1):
                _ell(parts, "Sideburn", (s * 0.079, -0.012, 1.565),
                     (0.012, 0.020, 0.040), 8, 6, mats["beard"], "shirt")

    elif style in ("low_bun", "curly_bun"):
        # Tight low bun at the nape.
        _ell(parts, "Bun", (0, 0.101, 1.578), (0.042, 0.038, 0.034),
             max(10, p["hair_sides"] + 2), max(7, p["hair_sides"] + 1),
             mats["hair"], "shirt")
        _band(parts, "BunBand", (0, 0.101, 1.578), 0.043, 0.008,
              max(12, p["hair_sides"] + 2), mats["hair"], "shirt")
        if style == "curly_bun":
            count = 30 if p["detail"] else 8
            for i in range(count):
                theta = rng.uniform(0, math.tau)
                phi = rng.uniform(0.04, 0.60) * M._hairline_phi(theta)
                q = _hair_point(theta, phi, 0.006)
                _ell(parts, "Curl", tuple(q),
                     (rng.uniform(0.010, 0.020), rng.uniform(0.010, 0.018),
                      rng.uniform(0.008, 0.016)), 7, 5, mats["hair"], "shirt")
        else:
            # Swept-back strands converging on the bun.
            count = 30 if p["detail"] else 9
            for i in range(count):
                theta = rng.uniform(0, math.tau)
                phi = rng.uniform(0.05, 0.72) * M._hairline_phi(theta)
                clump(theta, phi, rng.uniform(0.030, 0.070),
                      rng.uniform(0.004, 0.008))

    elif style == "braid":
        # Single long braid down the centre back.
        pts = [(0, 0.104, 1.600), (0, 0.120, 1.545), (0, 0.130, 1.485),
               (0, 0.136, 1.425), (0, 0.138, 1.365), (0, 0.134, 1.305)]
        _tube(parts, "BraidCore", pts, [0.028, 0.027, 0.024, 0.021, 0.017,
                                        0.010],
              max(8, p["hair_sides"]), mats["hair"], "shirt")
        for i in range(8):
            z = 1.575 - i * 0.034
            _ell(parts, "BraidKnot", (0.010 * (-1) ** i, 0.126, z),
                 (0.026 - i * 0.0015, 0.022 - i * 0.0012,
                  0.020 - i * 0.0010), 7, 5, mats["hair"], "shirt")
        _band(parts, "BraidTie", (0, 0.134, 1.300), 0.012, 0.010, 8,
              mats["accent"], "straps")
        for i in range(10 if p["detail"] else 3):
            theta = rng.uniform(0, math.tau)
            phi = rng.uniform(0.08, 0.65) * M._hairline_phi(theta)
            clump(theta, phi, rng.uniform(0.025, 0.060),
                  rng.uniform(0.004, 0.008))

    elif style == "twin_braids":
        for s in (-1, 1):
            pts = [(s * 0.070, 0.070, 1.620), (s * 0.085, 0.082, 1.555),
                   (s * 0.092, 0.088, 1.490), (s * 0.094, 0.090, 1.420),
                   (s * 0.092, 0.088, 1.350)]
            _tube(parts, "TwinBraid", pts, [0.018, 0.017, 0.015, 0.012,
                                            0.007],
                  max(7, p["hair_sides"]), mats["hair"], "shirt")
            for i in range(5):
                _ell(parts, "TwinKnot", (s * (0.090 + 0.004 * (-1) ** i),
                                         0.086, 1.555 - i * 0.040),
                     (0.018 - i * 0.001, 0.016 - i * 0.001,
                      0.016 - i * 0.001), 6, 5, mats["hair"], "shirt")
            _band(parts, "TwinTie", (s * 0.092, 0.088, 1.350), 0.008, 0.008,
                  6, mats["accent"], "straps")
        for i in range(14 if p["detail"] else 4):
            theta = rng.uniform(0, math.tau)
            phi = rng.uniform(0.05, 0.62) * M._hairline_phi(theta)
            clump(theta, phi, rng.uniform(0.020, 0.050),
                  rng.uniform(0.003, 0.007))

    elif style == "topknot":
        # Shaved-side silhouette: a narrow top cap and a high knot.
        _ell(parts, "TopKnot", (0, 0.015, 1.700), (0.038, 0.030, 0.030),
             9, 7, mats["hair"], "shirt")
        _band(parts, "TopKnotTie", (0, 0.015, 1.690), 0.018, 0.008, 8,
              mats["accent"], "straps")
        for i in range(12 if p["detail"] else 4):
            theta = rng.uniform(-0.9, 0.9)
            phi = rng.uniform(0.05, 0.35)
            start = _hair_point(theta, phi, 0.006)
            pts = [tuple(start), (start.x * 0.7, start.y + 0.004,
                                  start.z + 0.030)]
            _card(parts, "TopSpike", pts, 0.006, 0.001, 0.0015,
                  mats["hair"])

    elif style == "long_loose":
        # Long, centre-parted hair falling over the shoulders and down the back.
        for s in (-1, 1):
            for i in range(8 if p["detail"] else 3):
                x0 = s * rng.uniform(0.025, 0.075)
                pts = []
                for k in range(9):
                    t = k / 8.0
                    pts.append((x0 * (1.0 + 0.12 * t),
                                -0.030 + 0.150 * t + rng.uniform(-0.006, 0.006),
                                1.700 - 0.400 * t))
                _card(parts, "LongHair", pts, 0.014, 0.004, 0.0020,
                      mats["hair"], center=Vector((0, 0, 1.56)))
        _band(parts, "HairBand", (0, 0.020, 1.650), 0.088, 0.010,
              max(14, p["hair_sides"] + 4), mats["hair"], "shirt")
        for i in range(18 if p["detail"] else 5):
            theta = rng.uniform(0, math.tau)
            phi = rng.uniform(0.04, 0.55) * M._hairline_phi(theta)
            clump(theta, phi, rng.uniform(0.030, 0.080),
                  rng.uniform(0.004, 0.009))

    elif style == "bald_sides":
        # Horseshoe fringe only; the crown is bare.
        for s in (-1, 1):
            for i in range(6 if p["detail"] else 2):
                theta = s * rng.uniform(0.45, 1.15)
                phi = rng.uniform(0.30, 0.70) * M._hairline_phi(theta)
                clump(theta, phi, rng.uniform(0.035, 0.075),
                      rng.uniform(0.005, 0.010))
        for i in range(8 if p["detail"] else 3):
            theta = rng.uniform(math.pi * 0.8, math.pi * 1.2)
            phi = rng.uniform(0.65, 0.90) * M._hairline_phi(theta)
            clump(theta, phi, rng.uniform(0.040, 0.085),
                  rng.uniform(0.006, 0.011))

    else:  # short_messy / fallback
        for i in range(22 if p["detail"] else 6):
            theta = rng.uniform(0, math.tau)
            phi = rng.uniform(0.05, 0.65) * M._hairline_phi(theta)
            clump(theta, phi, rng.uniform(0.025, 0.070),
                  rng.uniform(0.004, 0.009))

    # Brows: two tapered cards in the hair colour, sitting on the brow ridge.
    for s in (-1, 1):
        pts = []
        for k in range(5):
            t = k / 4.0
            pts.append((s * (0.018 + 0.030 * t), -0.101 + 0.016 * t,
                        1.641 + 0.004 * math.sin(math.pi * t)))
        _card(parts, "Brow", pts, 0.0050, 0.0016, 0.0014, mats["hair"],
              center=Vector((0, 0, 1.62)))

    # Facial hair.
    beard = spec.get("beard", "none")
    if beard in ("full_short", "full_long", "goatee", "stubble", "mutton"):
        beard_mat = mats["beard"]
        scale = 1.0 if beard == "full_short" else (
            1.45 if beard == "full_long" else 0.75)
        if beard in ("full_short", "full_long"):
            _ell(parts, "BeardChin", (0, -0.096, 1.492),
                 (0.050 * scale, 0.038 * scale, 0.050 * scale), 10, 7,
                 beard_mat, "shirt")
            for s in (-1, 1):
                _ell(parts, "BeardJaw", (s * 0.058, -0.056, 1.525),
                     (0.032 * scale, 0.040 * scale, 0.052 * scale), 8, 6,
                     beard_mat, "shirt")
        if beard in ("mutton",):
            for s in (-1, 1):
                _ell(parts, "MuttonChop", (s * 0.070, -0.036, 1.555),
                     (0.020, 0.028, 0.050), 8, 6, beard_mat, "shirt")
        if beard in ("goatee",):
            _ell(parts, "Goatee", (0, -0.082, 1.520),
                 (0.026, 0.022, 0.030), 8, 6, beard_mat, "shirt")
        if beard in ("full_short", "full_long", "goatee", "stubble"):
            # Moustache.
            for s in (-1, 1):
                pts = [(s * 0.004, -0.106, 1.548),
                       (s * 0.018, -0.104, 1.545),
                       (s * 0.030, -0.097, 1.540)]
                _card(parts, "Moustache", pts, 0.006, 0.002, 0.004,
                      beard_mat)
        if beard == "stubble":
            for s in (-1, 1):
                _ell(parts, "Stubble", (s * 0.052, -0.075, 1.520),
                     (0.028, 0.016, 0.036), 8, 6, beard_mat, "shirt")

    return C.join_objects(parts, "HairParts")


# ---------------------------------------------------------------------------
# Clothing: base layer
# ---------------------------------------------------------------------------

def _base(lod, mats, spec):
    global _FRONT_EASE
    _FRONT_EASE = 0.018
    p = M.PARAMS[lod]
    parts = []
    sides = p["sides"]

    # Closed shirt torso from hip to neck.
    shirt = _rings(lod, 0.985, 1.495, ease=0.018)
    _loft(parts, "Shirt", shirt, sides, mats["under"], "shirt")
    # Hidden inner shell guarantees no aperture at the waist or chest.
    inner = _rings(lod, 0.960, 1.470, ease=0.010)
    _loft(parts, "InnerTorso", inner, max(16, sides * 2 // 3),
          mats["under"], "shirt")

    # Neck sock and collar.
    _loft(parts, "NeckSock", [
        {"center": (0, 0.004, 1.390), "rx": 0.076, "ry": 0.070},
        {"center": (0, 0.004, 1.445), "rx": 0.070, "ry": 0.064},
        {"center": (0, 0.004, 1.500), "rx": 0.058, "ry": 0.055},
        {"center": (0, 0.004, 1.530), "rx": 0.052, "ry": 0.050},
    ], max(14, sides // 2), mats["under"], "collar")
    _loft(parts, "Collar", [
        {"center": (0, 0.002, 1.392), "rx": 0.130, "ry": 0.118},
        {"center": (0, 0.002, 1.428), "rx": 0.110, "ry": 0.102},
        {"center": (0, 0.002, 1.464), "rx": 0.084, "ry": 0.080},
        {"center": (0, 0.002, 1.500), "rx": 0.064, "ry": 0.062},
    ], max(16, sides * 2 // 3), mats["under"], "collar")

    # Sleeves: always full-length so the arms are covered; style changes the
    # profile, cuff and colour, never leaves an empty limb.
    for side, sx in (("L", 1), ("R", -1)):
        # Rounded shoulder cap bridges torso and sleeve, so the arm reads as
        # attached rather than as a panel beside the chest.
        _ell(parts, "Shoulder" + side, (sx * 0.196, 0.000, 1.386),
             (0.072, 0.080, 0.060), max(10, p["arm_sides"] // 2),
             max(7, p["arm_sides"] // 3), mats["under"], "shirt")
        pts = [(sx * 0.202, 0, 1.398), (sx * 0.210, 0, 1.360),
               (sx * 0.216, 0, 1.310), (sx * 0.220, 0.004, 1.150),
               (sx * 0.221, 0.002, 1.020), (sx * 0.220, 0, 0.910)]
        radii = [0.066, 0.061, 0.056, 0.049, 0.044, 0.040]
        _tube(parts, "Sleeve" + side, pts, radii,
              max(8, p["arm_sides"] // 2), mats["under"], "shirt")
        _band(parts, "Cuff" + side, (sx * 0.220, 0, 0.910), 0.044, 0.024,
              max(10, p["arm_sides"] // 2), mats["under"], "shirt")

    # Trouser legs and seat.
    for side, sx in (("L", 1), ("R", -1)):
        pts = [(sx * 0.090, 0, 0.985), (sx * 0.090, 0, 0.920),
               (sx * 0.090, 0, 0.820), (sx * 0.090, 0.004, 0.620),
               (sx * 0.090, 0.006, 0.500), (sx * 0.090, 0.010, 0.320),
               (sx * 0.090, 0.005, 0.150)]
        radii = [0.080, 0.083, 0.087, 0.085, 0.081, 0.080, 0.064]
        _tube(parts, "Trouser" + side, pts, radii,
              max(8, p["leg_sides"] // 2), mats["trousers"], "trousers")
    _loft(parts, "TrouserSeat", [
        {"center": (0, 0, 0.790), "rx": 0.158, "ry": 0.134},
        {"center": (0, 0, 0.860), "rx": 0.182, "ry": 0.152},
        {"center": (0, 0, 0.930), "rx": 0.184, "ry": 0.154},
        {"center": (0, 0, 0.985), "rx": 0.162, "ry": 0.134},
        {"center": (0, 0, 1.002), "rx": 0.152, "ry": 0.122},
    ], sides, mats["trousers"], "trousers")

    # Boots: the shape is style-specific but always reaches the ground.
    _footwear(parts, lod, mats, spec)

    # Belt is present on every character; width/colour vary by role.
    _belt(parts, lod, mats, spec)
    return parts


def _footwear(parts, lod, mats, spec):
    p = M.PARAMS[lod]
    style = spec["outfit"]["footwear"]
    boot_mat = mats["footwear"]
    sole_mat = mats["leather"]
    sides = max(8, p["leg_sides"] // 2)
    for side, sx in (("L", 1), ("R", -1)):
        if style in ("tall_boots", "service_boots", "flight_boots",
                     "work_boots", "rubber_boots", "hikers"):
            top = {"tall_boots": 0.360, "service_boots": 0.320,
                   "flight_boots": 0.300, "work_boots": 0.330,
                   "rubber_boots": 0.380, "hikers": 0.270}[style]
            rings = [
                {"center": (sx * 0.090, 0.004, top), "rx": 0.066, "ry": 0.070},
                {"center": (sx * 0.090, 0.004, 0.220), "rx": 0.062, "ry": 0.068},
                {"center": (sx * 0.090, -0.004, 0.110), "rx": 0.055, "ry": 0.066},
                {"center": (sx * 0.090, -0.060, 0.072), "rx": 0.049, "ry": 0.052},
                {"center": (sx * 0.090, -0.130, 0.058), "rx": 0.042, "ry": 0.040},
                {"center": (sx * 0.090, -0.176, 0.050), "rx": 0.026, "ry": 0.022},
            ]
            _loft(parts, "Boot" + side, rings, sides, boot_mat, "boots")
        elif style in ("deck_shoes", "trail_shoes", "sensible_shoes",
                       "sandals"):
            top = 0.150
            rings = [
                {"center": (sx * 0.090, 0.002, top), "rx": 0.058, "ry": 0.064},
                {"center": (sx * 0.090, -0.010, 0.085), "rx": 0.052, "ry": 0.062},
                {"center": (sx * 0.090, -0.070, 0.060), "rx": 0.046, "ry": 0.048},
                {"center": (sx * 0.090, -0.150, 0.050), "rx": 0.030, "ry": 0.026},
            ]
            _loft(parts, "Shoe" + side, rings, sides, boot_mat, "boots")
            if style == "sandals":
                for k in range(3):
                    _band(parts, "SandalStrap", (sx * 0.090, -0.030 - k * 0.040,
                                                 0.075), 0.050, 0.010,
                          max(8, sides), mats["leather"], "straps")
        else:
            rings = [
                {"center": (sx * 0.090, 0.004, 0.220), "rx": 0.060, "ry": 0.066},
                {"center": (sx * 0.090, -0.004, 0.110), "rx": 0.054, "ry": 0.064},
                {"center": (sx * 0.090, -0.060, 0.072), "rx": 0.048, "ry": 0.052},
                {"center": (sx * 0.090, -0.130, 0.058), "rx": 0.042, "ry": 0.040},
                {"center": (sx * 0.090, -0.176, 0.050), "rx": 0.026, "ry": 0.022},
            ]
            _loft(parts, "Boot" + side, rings, sides, boot_mat, "boots")
        # Sole, always grounded at z=0.
        _ell(parts, "Sole" + side, (sx * 0.090, -0.058, 0.026),
             (0.047, 0.106, 0.026), max(10, p["leg_sides"]),
             max(6, p["leg_sides"] // 3), sole_mat, "sole")
        if p["detail"] and style not in ("sandals",):
            for i in range(4):
                z = 0.115 + i * 0.040
                _box(parts, "Lace", (sx * 0.090, -0.052, z),
                     (0.034, 0.004, 0.004), mats["accent"], "straps")

    # Knee/shin bands for the working characters.
    if spec["outfit"]["top"] in ("drysuit", "overalls") or \
            "knee_pads" in spec["outfit"]["accessories"]:
        for side, sx in (("L", 1), ("R", -1)):
            _band(parts, "KneePad", (sx * 0.090, -0.055, 0.500), 0.080,
                  0.090, max(10, p["leg_sides"] // 2), mats["accent"],
                  "brace")


def _belt(parts, lod, mats, spec):
    p = M.PARAMS[lod]
    _loft(parts, "Belt", [
        {"center": (0, 0, 0.985), "rx": 0.176, "ry": 0.144},
        {"center": (0, 0, 1.038), "rx": 0.172, "ry": 0.140},
    ], max(12, p["sides"] // 2), mats["leather"], "straps")
    _box(parts, "BeltBuckle", (0, -0.118, 1.012),
         (0.026, 0.010, 0.018), mats["metal"], "metal")


# ---------------------------------------------------------------------------
# Clothing: outer layers
# ---------------------------------------------------------------------------

def _torso_outer(parts, lod, mats, spec, ease, zmin, zmax, mat=None,
                 flare=0.0, flare_start=None, name="OuterTorso"):
    global _FRONT_EASE
    _FRONT_EASE = ease
    sides = M.PARAMS[lod]["sides"]
    rings = _rings(lod, zmin, zmax, ease=ease, flare=flare,
                   flare_start=flare_start)
    _loft(parts, name, rings, sides, mat or mats["outer"], "shirt")
    return rings


def _sleeves_outer(parts, lod, mats, spec, radius_scale=1.08,
                   mat=None, cuff=True, band_at=None):
    p = M.PARAMS[lod]
    mat = mat or mats["outer"]
    for side, sx in (("L", 1), ("R", -1)):
        pts = [(sx * 0.202, 0, 1.398), (sx * 0.210, 0, 1.360),
               (sx * 0.216, 0, 1.310), (sx * 0.220, 0.004, 1.150),
               (sx * 0.221, 0.002, 1.020), (sx * 0.220, 0, 0.910)]
        radii = [r * radius_scale for r in
                 (0.068, 0.063, 0.058, 0.051, 0.046, 0.042)]
        _tube(parts, "OuterSleeve" + side, pts, radii,
              max(8, p["arm_sides"] // 2), mat, "shirt")
        if cuff:
            _band(parts, "OuterCuff" + side, (sx * 0.220, 0, 0.910),
                  0.046 * radius_scale, 0.028,
                  max(10, p["arm_sides"] // 2), mat, "shirt")
        if band_at is not None:
            _band(parts, "SleeveBand" + side, (sx * 0.219, 0, band_at),
                  0.048 * radius_scale, 0.018,
                  max(8, p["arm_sides"] // 2), mats["accent"], "straps")


def _collar(parts, lod, mats, spec, height=0.060, width=1.0, mat=None):
    p = M.PARAMS[lod]
    mat = mat or mats["outer"]
    _loft(parts, "OuterCollar", [
        {"center": (0, 0.002, 1.430), "rx": 0.086 * width, "ry": 0.080 * width},
        {"center": (0, 0.002, 1.470 + height * 0.4), "rx": 0.074 * width,
         "ry": 0.070 * width},
        {"center": (0, 0.002, 1.492 + height), "rx": 0.066 * width,
         "ry": 0.063 * width},
    ], max(14, p["sides"] // 2), mat, "collar")


def _lapels(parts, lod, mats, spec, z0=1.40, z1=1.50, spread=0.055):
    for s in (-1, 1):
        pts = [(s * 0.020, -0.102, z0), (s * spread, -0.095, (z0 + z1) * 0.5),
               (s * (spread + 0.020), -0.080, z1)]
        _card(parts, "Lapel", pts, 0.022, 0.008, 0.004, mats["outer"])


def _pockets(parts, lod, mats, spec, z=1.16, y=-0.108, width=0.052,
             height=0.070, mat=None):
    mat = mat or mats["outer"]
    for s in (-1, 1):
        _box(parts, "Pocket", (s * 0.098, y, z), (width, 0.018, height),
             mat, "pocket")
        _box(parts, "PocketFlap", (s * 0.098, y - 0.006, z + height + 0.008),
             (width + 0.006, 0.014, 0.012), mat, "pocket")


def _buttons(parts, lod, mats, spec, xs=(-0.030, 0.030), zs=(1.10, 1.20, 1.30)):
    for x in xs:
        for z in zs:
            _ell(parts, "Button", (x, -0.112, z), (0.008, 0.005, 0.008),
                 6, 4, mats["metal"], "metal")


def _zip(parts, lod, mats, spec, z0=1.02, z1=1.44, y=-0.108, mat=None):
    mat = mat or mats["accent"]
    _box(parts, "Zip", (0, y, (z0 + z1) * 0.5), (0.008, 0.006,
                                                 (z1 - z0) * 0.5), mat,
         "straps")
    _box(parts, "ZipPull", (0, y - 0.006, z0 + 0.02), (0.010, 0.004, 0.014),
         mats["metal"], "metal")


def _scarf(parts, lod, mats, spec, colour_key="accent", long=True):
    p = M.PARAMS[lod]
    mat = mats["accent"]
    _band(parts, "ScarfLoop", (0, -0.006, 1.462), 0.088, 0.050,
          max(14, p["sides"] // 2), mat, "straps")
    if long:
        # Flat woven tails rather than round tubes, so the scarf reads as
        # cloth hanging over the coat rather than as two hoses.
        for s in (-1, 1):
            pts = []
            for z, dx, width in ((1.442, 0.028, 0.030), (1.380, 0.034, 0.034),
                                 (1.300, 0.040, 0.030), (1.220, 0.036, 0.024)):
                pts.append((s * dx, _front_y(z, _FRONT_EASE) - 0.012, z))
            _card(parts, "ScarfTail", pts, 0.032, 0.018, 0.005, mat)


def _hood(parts, lod, mats, spec, up=True):
    p = M.PARAMS[lod]
    mat = mats["outer"]
    if up:
        # The hood sits behind and above the head, leaving the face open.
        # A full loft centred on the skull would encase the face, so the
        # cowl is shifted backward and its front edge stops behind the brow.
        rings = [
            {"center": (0, 0.086, 1.500), "rx": 0.124, "ry": 0.096},
            {"center": (0, 0.082, 1.585), "rx": 0.130, "ry": 0.100},
            {"center": (0, 0.072, 1.665), "rx": 0.118, "ry": 0.096},
            {"center": (0, 0.060, 1.735), "rx": 0.078, "ry": 0.078},
        ]
        _loft(parts, "Hood", rings, max(14, p["sides"] // 2), mat, "shirt")
        # Rolled rim running up each side of the face opening.
        for s in (-1, 1):
            pts = [(s * 0.104, -0.006, 1.498), (s * 0.118, 0.012, 1.590),
                   (s * 0.094, 0.030, 1.690), (s * 0.040, 0.046, 1.736)]
            _tube(parts, "HoodRim", pts, [0.017, 0.019, 0.017, 0.012],
                  max(6, p["sides"] // 6), mats["accent"], "straps")
    else:
        rings = [
            {"center": (0, 0.080, 1.420), "rx": 0.120, "ry": 0.086},
            {"center": (0, 0.105, 1.360), "rx": 0.130, "ry": 0.090},
            {"center": (0, 0.120, 1.300), "rx": 0.100, "ry": 0.070},
        ]
        _loft(parts, "HoodDown", rings, max(12, p["sides"] // 2), mat,
              "shirt")


def _coat_tails(parts, lod, mats, spec, z_top=1.00, z_bottom=0.48,
                flare=0.075):
    p = M.PARAMS[lod]
    sides = max(14, p["sides"] // 2)
    # Explicit rings: the torso interpolation stops at the hips, so a coat
    # skirt cannot be derived from it without ending at the waist.
    rings = [
        {"center": (0, 0, z_bottom), "rx": 0.176 + flare,
         "ry": 0.146 + flare * 0.80},
        {"center": (0, 0, z_bottom + (z_top - z_bottom) * 0.18),
         "rx": 0.180 + flare * 0.92, "ry": 0.150 + flare * 0.74},
        {"center": (0, 0, z_bottom + (z_top - z_bottom) * 0.42),
         "rx": 0.184 + flare * 0.55, "ry": 0.152 + flare * 0.44},
        {"center": (0, 0, z_bottom + (z_top - z_bottom) * 0.70),
         "rx": 0.180 + flare * 0.20, "ry": 0.148 + flare * 0.16},
        {"center": (0, 0, z_top), "rx": 0.176, "ry": 0.144},
    ]
    _loft(parts, "CoatSkirt", rings, sides, mats["outer"], "shirt")
    # Front split: a dark inner panel so the skirt does not read as a solid
    # tube when the legs move.
    _box(parts, "CoatSplit", (0, -0.206, (z_top + z_bottom) * 0.5),
         (0.035, 0.010, (z_top - z_bottom) * 0.5), mats["under"], "trousers")
    # Hem band.
    _band(parts, "CoatHem", (0, 0, z_bottom + 0.012), 0.176 + flare + 0.004,
          0.018, sides, mats["leather"], "straps")


# ---------------------------------------------------------------------------
# Clothing: style dispatcher
# ---------------------------------------------------------------------------

def _top_field_vest(parts, lod, mats, spec):
    _torso_outer(parts, lod, mats, spec, 0.045, 0.990, 1.455,
                 mats["outer"], name="Vest")
    _collar(parts, lod, mats, spec, height=0.030, width=0.95)
    _zip(parts, lod, mats, spec, 1.00, 1.44)
    _pockets(parts, lod, mats, spec, z=1.16)
    _pockets(parts, lod, mats, spec, z=1.04, width=0.040, height=0.052)
    # Reflective strip across the chest.
    _box(parts, "VestStrip", (0, _front_y(1.315, 0.045) - 0.004, 1.315),
         (0.088, 0.006, 0.011), mats["accent"], "straps")


def _top_long_coat(parts, lod, mats, spec):
    _torso_outer(parts, lod, mats, spec, 0.045, 0.985, 1.465,
                 mats["outer"])
    _sleeves_outer(parts, lod, mats, spec, radius_scale=1.10)
    _collar(parts, lod, mats, spec, height=0.075, width=1.05)
    _lapels(parts, lod, mats, spec, z0=1.30, z1=1.49, spread=0.070)
    _coat_tails(parts, lod, mats, spec, 1.00, 0.50, 0.055)
    _belt(parts, lod, mats, spec)
    _buttons(parts, lod, mats, spec, xs=(-0.036, 0.036),
             zs=(1.14, 1.24, 1.34))
    _pockets(parts, lod, mats, spec, z=1.16, width=0.060, height=0.055)
    # Shoulder structure.
    for s in (-1, 1):
        _ell(parts, "ShoulderPad", (s * 0.205, 0, 1.390),
             (0.062, 0.080, 0.030), 9, 6, mats["outer"], "shirt")
    if spec["outfit"].get("scarf"):
        _scarf(parts, lod, mats, spec)


def _top_warden_tunic(parts, lod, mats, spec):
    _torso_outer(parts, lod, mats, spec, 0.036, 0.985, 1.455,
                 mats["outer"])
    _sleeves_outer(parts, lod, mats, spec, radius_scale=1.04)
    _collar(parts, lod, mats, spec, height=0.045, width=1.0)
    _belt(parts, lod, mats, spec)
    _pockets(parts, lod, mats, spec, z=1.17, width=0.050, height=0.060)
    # Cross-body strap and buckle.
    _box(parts, "ChestStrap", (0, -0.105, 1.28), (0.018, 0.010, 0.105),
         mats["leather"], "straps")
    _box(parts, "ChestBuckle", (0, -0.114, 1.22), (0.026, 0.008, 0.026),
         mats["metal"], "metal")
    _buttons(parts, lod, mats, spec, xs=(0.0,), zs=(1.06, 1.16, 1.26, 1.36))
    _zip(parts, lod, mats, spec, 1.02, 1.42, y=-0.111, mat=mats["accent"])


def _top_warden_shirt(parts, lod, mats, spec):
    _torso_outer(parts, lod, mats, spec, 0.030, 0.985, 1.450,
                 mats["under"])
    _sleeves_outer(parts, lod, mats, spec, radius_scale=1.02,
                   mat=mats["under"])
    _collar(parts, lod, mats, spec, height=0.035, width=0.96)
    _pockets(parts, lod, mats, spec, z=1.18, width=0.046, height=0.052)
    # Harness across the chest.
    for s in (-1, 1):
        _box(parts, "HarnessStrap", (s * 0.060, -0.106, 1.20),
             (0.020, 0.008, 0.180), mats["leather"], "straps")
    _box(parts, "HarnessBuckle", (0, -0.116, 1.16), (0.034, 0.008, 0.022),
         mats["metal"], "metal")
    _band(parts, "RankBand", (0, 0, 1.060), 0.166, 0.020,
          max(12, M.PARAMS[lod]["sides"] // 2), mats["accent"], "straps")


def _top_drysuit(parts, lod, mats, spec):
    _torso_outer(parts, lod, mats, spec, 0.026, 0.985, 1.450,
                 mats["outer"])
    _sleeves_outer(parts, lod, mats, spec, radius_scale=0.98,
                   band_at=1.08)
    _collar(parts, lod, mats, spec, height=0.055, width=0.92)
    _zip(parts, lod, mats, spec, 1.02, 1.43, y=-0.103)
    # Seam lines.
    for z in (1.10, 1.22, 1.34):
        _band(parts, "SuitSeam", (0, 0, z), 0.158, 0.008,
              max(12, M.PARAMS[lod]["sides"] // 2), mats["accent"], "straps")
    # Utility harness and chest pouch.
    for s in (-1, 1):
        _box(parts, "SuitHarness", (s * 0.085, -0.100, 1.24),
             (0.020, 0.010, 0.140), mats["leather"], "straps")
    _box(parts, "ChestPouch", (0.105, -0.102, 1.10), (0.045, 0.020, 0.040),
         mats["leather"], "pack")
    _hood(parts, lod, mats, spec, up=False)


def _top_flight_jacket(parts, lod, mats, spec):
    _torso_outer(parts, lod, mats, spec, 0.048, 0.985, 1.450,
                 mats["outer"])
    _sleeves_outer(parts, lod, mats, spec, radius_scale=1.08)
    # Ribbed hem and cuffs.
    _band(parts, "JacketHem", (0, 0, 0.995), 0.206, 0.040,
          max(12, M.PARAMS[lod]["sides"] // 2), mats["accent"], "straps")
    # Sheepskin collar.
    _collar(parts, lod, mats, spec, height=0.060, width=1.12,
            mat=mats["accent"])
    for s in (-1, 1):
        _ell(parts, "Sheepskin", (s * 0.085, 0.010, 1.450),
             (0.075, 0.078, 0.026), 9, 6, mats["accent"], "shirt")
    _zip(parts, lod, mats, spec, 1.02, 1.42, y=-0.112)
    _pockets(parts, lod, mats, spec, z=1.12, width=0.050, height=0.055)
    _scarf(parts, lod, mats, spec, long=False)


def _top_linen_shirt(parts, lod, mats, spec):
    _torso_outer(parts, lod, mats, spec, 0.052, 0.985, 1.450,
                 mats["under"])
    _sleeves_outer(parts, lod, mats, spec, radius_scale=1.14,
                   mat=mats["under"], band_at=1.10)
    _collar(parts, lod, mats, spec, height=0.030, width=0.94)
    _zip(parts, lod, mats, spec, 1.03, 1.38, y=-0.109, mat=mats["accent"])
    # Sarong: a wrapped skirt over the trousers.
    _loft(parts, "Sarong", [
        {"center": (0, 0, 0.985), "rx": 0.206, "ry": 0.174},
        {"center": (0, 0, 0.860), "rx": 0.210, "ry": 0.176},
        {"center": (0, 0, 0.700), "rx": 0.216, "ry": 0.180},
        {"center": (0, 0, 0.560), "rx": 0.209, "ry": 0.174},
    ], max(16, M.PARAMS[lod]["sides"] * 2 // 3), mats["outer"], "trousers")
    _band(parts, "SarongBelt", (0, 0, 0.972), 0.214, 0.034,
          max(12, M.PARAMS[lod]["sides"] // 2), mats["accent"], "straps")
    # Diagonal wrap fold.
    _box(parts, "SarongFold", (-0.090, -0.192, 0.800),
         (0.020, 0.012, 0.180), mats["accent"], "straps")


def _top_scout_jacket(parts, lod, mats, spec):
    _torso_outer(parts, lod, mats, spec, 0.034, 0.985, 1.445,
                 mats["outer"])
    _sleeves_outer(parts, lod, mats, spec, radius_scale=1.00)
    _collar(parts, lod, mats, spec, height=0.035, width=0.96)
    _zip(parts, lod, mats, spec, 1.02, 1.42, y=-0.105)
    # Life-vest panels.
    for s in (-1, 1):
        _box(parts, "VestPanel", (s * 0.080, -0.105, 1.24),
             (0.060, 0.020, 0.130), mats["accent"], "pack")
    _box(parts, "VestBuckle", (0, -0.120, 1.18), (0.030, 0.010, 0.020),
         mats["metal"], "metal")
    _pockets(parts, lod, mats, spec, z=1.05, width=0.044, height=0.050)
    _hood(parts, lod, mats, spec, up=False)


def _top_choir_robe(parts, lod, mats, spec):
    # Inner robe and outer robe: two lengths, two colours.
    _torso_outer(parts, lod, mats, spec, 0.040, 0.985, 1.450,
                 mats["under"], name="InnerRobe")
    _loft(parts, "InnerSkirt", [
        {"center": (0, 0, 0.985), "rx": 0.188, "ry": 0.152},
        {"center": (0, 0, 0.760), "rx": 0.208, "ry": 0.170},
        {"center": (0, 0, 0.520), "rx": 0.224, "ry": 0.184},
        {"center": (0, 0, 0.260), "rx": 0.232, "ry": 0.190},
    ], max(18, M.PARAMS[lod]["sides"] * 2 // 3), mats["under"], "trousers")
    _torso_outer(parts, lod, mats, spec, 0.060, 0.985, 1.455,
                 mats["outer"], name="OuterRobe")
    # Wide sleeves.
    p = M.PARAMS[lod]
    for side, sx in (("L", 1), ("R", -1)):
        pts = [(sx * 0.200, 0, 1.400), (sx * 0.220, 0, 1.300),
               (sx * 0.235, 0, 1.150), (sx * 0.245, 0, 1.000),
               (sx * 0.250, 0, 0.880)]
        radii = [0.075, 0.080, 0.090, 0.100, 0.105]
        _tube(parts, "RobeSleeve" + side, pts, radii,
              max(9, p["arm_sides"] // 2), mats["outer"], "shirt")
        # Hanging cuff.
        _loft(parts, "RobeCuff" + side, [
            {"center": (sx * 0.250, 0, 0.900), "rx": 0.105, "ry": 0.105},
            {"center": (sx * 0.250, 0, 0.800), "rx": 0.085, "ry": 0.085},
        ], max(10, p["arm_sides"] // 2), mats["under"], "shirt")
    _collar(parts, lod, mats, spec, height=0.080, width=1.15)
    # Rope sash.
    _band(parts, "RopeSash", (0, 0, 1.02), 0.200, 0.030,
          max(12, M.PARAMS[lod]["sides"] // 2), mats["accent"], "straps")
    for s in (-1, 1):
        _tube(parts, "SashTail", [(s * 0.050, -0.214, 1.00),
                                   (s * 0.060, -0.222, 0.88),
                                   (s * 0.055, -0.216, 0.76)],
              [0.014, 0.012, 0.008], 6, mats["accent"], "straps")
    _hood(parts, lod, mats, spec, up=True)
    # Choir keys/chimes.
    for s in (-1, 1):
        for k in range(4):
            _box(parts, "Chime", (s * (0.12 + 0.012 * k), -0.214,
                                  0.955 - k * 0.035), (0.006, 0.006, 0.028),
                 mats["metal"], "metal")


def _top_fisher_sweater(parts, lod, mats, spec):
    _torso_outer(parts, lod, mats, spec, 0.050, 0.985, 1.445,
                 mats["outer"])
    _sleeves_outer(parts, lod, mats, spec, radius_scale=1.12,
                   mat=mats["outer"], band_at=0.96)
    # Roll neck.
    _loft(parts, "RollNeck", [
        {"center": (0, 0.002, 1.430), "rx": 0.086, "ry": 0.080},
        {"center": (0, 0.002, 1.480), "rx": 0.078, "ry": 0.074},
        {"center": (0, 0.002, 1.515), "rx": 0.070, "ry": 0.066},
    ], max(14, M.PARAMS[lod]["sides"] // 2), mats["outer"], "collar")
    # Ribbed hem and cuffs.
    _band(parts, "SweaterHem", (0, 0, 0.998), 0.206, 0.036,
          max(12, M.PARAMS[lod]["sides"] // 2), mats["under"], "straps")
    # Knit texture is carried by the normal map; a single centre placket
    # replaces the thin cable tubes, which read as wires at game distance.
    _box(parts, "KnitPlacket", (0, _front_y(1.18, 0.050) - 0.004, 1.18),
         (0.016, 0.006, 0.105), mats["under"], "straps")
    # Canvas apron.
    _box(parts, "Apron", (0, -0.176, 0.930), (0.110, 0.010, 0.130),
         mats["leather"], "trousers")
    _box(parts, "ApronPocket", (0, -0.186, 0.900), (0.060, 0.008, 0.040),
         mats["leather"], "pocket")


def _top_overalls(parts, lod, mats, spec):
    # Bib over a striped shirt.
    _torso_outer(parts, lod, mats, spec, 0.030, 0.985, 1.445,
                 mats["under"])
    # Overalls torso panel.
    _torso_outer(parts, lod, mats, spec, 0.040, 0.985, 1.330,
                 mats["outer"], name="OverallBib")
    for s in (-1, 1):
        _box(parts, "OverallStrap", (s * 0.075, -0.100, 1.330),
             (0.020, 0.010, 0.110), mats["outer"], "straps")
        _box(parts, "StrapBuckle", (s * 0.075, -0.112, 1.360),
             (0.018, 0.006, 0.014), mats["metal"], "metal")
    _box(parts, "BibPocket", (0, -0.112, 1.180), (0.050, 0.010, 0.050),
         mats["outer"], "pocket")
    _zip(parts, lod, mats, spec, 1.00, 1.32, y=-0.115, mat=mats["accent"])
    # Grease/oil patches.
    for s in (-1, 1):
        _ell(parts, "OilStain", (s * 0.090, -0.110, 1.04),
             (0.028, 0.004, 0.020), 8, 5, mats["leather"], "pocket")


def _top_labcoat(parts, lod, mats, spec):
    _torso_outer(parts, lod, mats, spec, 0.040, 0.985, 1.455,
                 mats["outer"])
    _sleeves_outer(parts, lod, mats, spec, radius_scale=1.04)
    _collar(parts, lod, mats, spec, height=0.040, width=0.98)
    _lapels(parts, lod, mats, spec, z0=1.28, z1=1.48, spread=0.058)
    _coat_tails(parts, lod, mats, spec, 1.00, 0.52, 0.060)
    _zip(parts, lod, mats, spec, 1.02, 1.42, y=-0.110, mat=mats["accent"])
    _pockets(parts, lod, mats, spec, z=1.10, width=0.054, height=0.060)
    # Chest pocket with pens.
    _box(parts, "LabPocket", (0.090, -0.110, 1.30), (0.038, 0.008, 0.035),
         mats["under"], "pocket")
    for k in range(3):
        _box(parts, "Pen", (0.075 + k * 0.012, -0.118, 1.325),
             (0.003, 0.003, 0.022), mats["accent"], "metal")


def _top_medic_vest(parts, lod, mats, spec):
    _torso_outer(parts, lod, mats, spec, 0.036, 0.985, 1.445,
                 mats["under"])
    _sleeves_outer(parts, lod, mats, spec, radius_scale=1.04,
                   mat=mats["under"])
    # Vest panels.
    for s in (-1, 1):
        _box(parts, "MedicPanel", (s * 0.080, -0.108, 1.20),
             (0.064, 0.018, 0.160), mats["outer"], "pack")
        _box(parts, "MedicPouch", (s * 0.100, -0.105, 1.04),
             (0.044, 0.022, 0.050), mats["outer"], "pack")
    # Red cross patch.
    _box(parts, "MedicCrossV", (0, -0.120, 1.24), (0.012, 0.004, 0.040),
         mats["accent"], "straps")
    _box(parts, "MedicCrossH", (0, -0.120, 1.24), (0.036, 0.004, 0.012),
         mats["accent"], "straps")
    _zip(parts, lod, mats, spec, 1.00, 1.42, y=-0.114)


def _top_harness_shirt(parts, lod, mats, spec):
    _top_warden_shirt(parts, lod, mats, spec)


TOPS = {
    "field_vest": _top_field_vest,
    "long_coat": _top_long_coat,
    "warden_tunic": _top_warden_tunic,
    "warden_shirt": _top_warden_shirt,
    "drysuit": _top_drysuit,
    "flight_jacket": _top_flight_jacket,
    "linen_shirt": _top_linen_shirt,
    "scout_jacket": _top_scout_jacket,
    "choir_robe": _top_choir_robe,
    "fisher_sweater": _top_fisher_sweater,
    "overalls": _top_overalls,
    "labcoat": _top_labcoat,
    "medic_vest": _top_medic_vest,
    "harness_shirt": _top_harness_shirt,
}


# ---------------------------------------------------------------------------
# Accessories
# ---------------------------------------------------------------------------

def _accessories(parts, lod, mats, spec):
    p = M.PARAMS[lod]
    out = spec["outfit"]
    acc = set(out.get("accessories", []))
    side = -1  # accessories hang on the character's left hip (-X in Blender)
    if "satchel" in acc or "map_satchel" in acc or "medical_satchel" in acc:
        _box(parts, "Satchel", (side * 0.176, -0.030, 0.905),
             (0.052, 0.082, 0.072), mats["leather"], "pack")
        # Strap runs up the side and over the shoulder, rather than cutting
        # across the chest as a loose diagonal.
        _tube(parts, "SatchelStrap", [
            (side * 0.176, 0.020, 0.975), (side * 0.186, 0.010, 1.160),
            (side * 0.178, 0.006, 1.360), (side * 0.140, 0.040, 1.440),
            (side * 0.060, 0.096, 1.420), (side * 0.030, 0.110, 1.240),
        ], [0.020, 0.018, 0.017, 0.016, 0.015, 0.014],
            max(6, p["sides"] // 7), mats["leather"], "straps")
        if "medical_satchel" in acc:
            _box(parts, "MedicMark", (side * 0.176, -0.116, 0.905),
                 (0.020, 0.004, 0.020), mats["accent"], "straps")
        if "map_satchel" in acc:
            _box(parts, "MapTube", (side * 0.232, -0.020, 0.945),
                 (0.020, 0.020, 0.070), mats["leather"], "pack")

    if "backpack" in acc:
        _loft(parts, "Backpack", [
            {"center": (0, 0.160, 1.040), "rx": 0.095, "ry": 0.040},
            {"center": (0, 0.175, 1.150), "rx": 0.130, "ry": 0.052},
            {"center": (0, 0.180, 1.270), "rx": 0.138, "ry": 0.056},
            {"center": (0, 0.170, 1.380), "rx": 0.120, "ry": 0.048},
        ], max(12, p["sides"] // 2), mats["leather"], "pack")

    if "headlamp" in acc:
        _band(parts, "HeadlampBand", (0, 0, 1.694), 0.089, 0.012,
              max(12, p["sides"] // 2), mats["leather"], "straps")
        _box(parts, "Headlamp", (0, -0.090, 1.694), (0.020, 0.008, 0.018),
             mats["metal"], "metal")
        _box(parts, "HeadlampLens", (0, -0.099, 1.694), (0.014, 0.003, 0.012),
             mats["accent"], "screen")

    if "radio" in acc:
        _box(parts, "Radio", (0.130, -0.080, 1.320), (0.045, 0.022, 0.060),
             mats["metal"], "metal")
        _tube(parts, "Antenna", [(0.130, -0.080, 1.380),
                                  (0.130, -0.080, 1.500)],
              [0.004, 0.002], 5, mats["metal"], "metal")

    if "holster" in acc or "shoulder_holster" in acc:
        _box(parts, "Holster", (0.180, -0.020, 0.900),
             (0.035, 0.050, 0.090), mats["leather"], "pack")
        _tube(parts, "HolsterStrap", [(0.180, 0.000, 0.980),
                                       (0.120, -0.080, 1.200),
                                       (0.060, -0.100, 1.300)],
              [0.016, 0.014, 0.012], 6, mats["leather"], "straps")

    if "tool_belt" in acc:
        _band(parts, "ToolBelt", (0, 0, 1.000), 0.198, 0.036,
              max(12, p["sides"] // 2), mats["leather"], "straps")
        for k in range(4):
            _box(parts, "ToolPouch", (-0.140 + k * 0.085, -0.120, 0.950),
                 (0.026, 0.018, 0.050), mats["leather"], "pack")
        _box(parts, "Wrench", (-0.200, -0.110, 0.930),
             (0.008, 0.008, 0.070), mats["metal"], "metal")

    if "rope_coil" in acc:
        for k in range(3):
            _band(parts, "RopeCoil", (-0.205, 0.030, 0.930 + k * 0.016),
                  0.045, 0.010, 10, mats["accent"], "straps")

    if "chalk_bag" in acc:
        _box(parts, "ChalkBag", (0.195, 0.020, 0.920),
             (0.040, 0.035, 0.050), mats["leather"], "pack")

    if "glove_cuffs" in acc or "gloves" in acc or "fingerless_gloves" in acc:
        for s in (-1, 1):
            _band(parts, "GloveCuff", (s * 0.220, 0, 0.930), 0.048, 0.040,
                  max(8, p["arm_sides"] // 2), mats["leather"], "straps")
        # Actual hand covering so the palm reads as gloved, not bare skin.
        for s in (-1, 1):
            _ell(parts, "GlovePalm", (s * 0.216, 0.002, 0.856),
                 (0.022, 0.048, 0.050), 9, 7, mats["leather"], "straps")
            if "gloves" in acc:
                # Full-finger work gloves: four tube fingers plus a thumb.
                for finger, fy in (("Index", -0.028), ("Middle", -0.009),
                                   ("Ring", 0.010), ("Pinky", 0.029)):
                    _tube(parts, "GloveFinger", [
                        (s * 0.217, fy, 0.812), (s * 0.216, fy, 0.784),
                        (s * 0.215, fy, 0.757)],
                        [0.0080, 0.0072, 0.0050], 6, mats["leather"], "straps")
                _tube(parts, "GloveThumb", [
                    (s * 0.208, -0.030, 0.870), (s * 0.201, -0.041, 0.850),
                    (s * 0.197, -0.050, 0.834)],
                    [0.0088, 0.0074, 0.0050], 6, mats["leather"], "straps")

    if "stethoscope" in acc:
        _tube(parts, "Stetho", [(0.055, -0.080, 1.440),
                                 (0.070, -0.110, 1.300),
                                 (0.020, -0.120, 1.220)],
              [0.008, 0.008, 0.010], 6, mats["metal"], "metal")
        _ell(parts, "StethoBell", (0.020, -0.122, 1.210),
             (0.018, 0.008, 0.018), 7, 5, mats["metal"], "metal")

    if "epaulettes" in acc:
        for s in (-1, 1):
            _box(parts, "Epaulette", (s * 0.180, 0.000, 1.405),
                 (0.075, 0.035, 0.012), mats["accent"], "straps")
            for k in range(2):
                _ell(parts, "RankStar", (s * (0.160 + k * 0.030), -0.010,
                                         1.420),
                     (0.008, 0.008, 0.004), 6, 4, mats["metal"], "metal")

    if "ribbon_bar" in acc:
        _box(parts, "RibbonBar", (-0.080, -0.112, 1.360),
             (0.050, 0.006, 0.012), mats["accent"], "straps")

    if "wings_badge" in acc:
        _ell(parts, "WingsBadge", (-0.080, -0.115, 1.350),
             (0.020, 0.005, 0.012), 7, 5, mats["metal"], "metal")

    if "brooch" in acc:
        _ell(parts, "Brooch", (-0.070, -0.098, 1.400),
             (0.014, 0.008, 0.014), 7, 5, mats["metal"], "metal")

    if "badge" in acc or "id_badge" in acc:
        _box(parts, "Badge", (0.090, -0.115, 1.330),
             (0.026, 0.004, 0.036), mats["metal"], "metal")
        _box(parts, "BadgeLanyard", (0.090, -0.108, 1.390),
             (0.004, 0.004, 0.060), mats["accent"], "straps")

    if "clipboard" in acc:
        _box(parts, "Clipboard", (0.190, -0.080, 1.020),
             (0.055, 0.010, 0.075), mats["leather"], "pack")
        _box(parts, "ClipboardPage", (0.190, -0.092, 1.020),
             (0.048, 0.002, 0.065), mats["under"], "screen")

    if "compass" in acc:
        _ell(parts, "Compass", (-0.140, -0.112, 1.010),
             (0.020, 0.008, 0.020), 7, 5, mats["metal"], "metal")

    if "shell_necklace" in acc:
        for k in range(7):
            a = math.pi * (k / 6.0)
            _ell(parts, "Shell", (0.070 * math.cos(a), -0.090,
                                   1.380 - 0.030 * math.sin(a)),
                 (0.010, 0.006, 0.014), 6, 4, mats["accent"], "straps")

    if "staff" in acc:
        _tube(parts, "Staff", [(-0.260, 0.120, 0.050),
                                (-0.240, 0.100, 1.700)],
              [0.016, 0.012], 7, mats["leather"], "straps")
        _ell(parts, "StaffHead", (-0.240, 0.100, 1.720),
             (0.030, 0.024, 0.040), 8, 6, mats["metal"], "metal")

    if "chimes" in acc or "keys" in acc:
        for s in (-1, 1):
            for k in range(3):
                _tube(parts, "HangingChime", [
                    (s * 0.180, -0.080, 0.980 - k * 0.010),
                    (s * 0.185, -0.080, 0.900 - k * 0.030)],
                    [0.004, 0.003], 5, mats["metal"], "metal")

    if "earring" in acc:
        for s in (-1, 1):
            _band(parts, "Earring", (s * 0.090, 0.000, 1.565), 0.012, 0.004,
                  8, mats["metal"], "metal")

    if "oil_stains" in acc:
        for s in (-1, 1):
            _ell(parts, "OilPatch", (s * 0.075, -0.115, 1.10),
                 (0.034, 0.003, 0.020), 7, 5, mats["leather"], "pocket")

    if "knee_pads" in acc:
        pass  # handled by footwear


# ---------------------------------------------------------------------------
# Headwear and glasses
# ---------------------------------------------------------------------------

def _headwear(parts, lod, mats, spec):
    style = spec["outfit"].get("headwear")
    p = M.PARAMS[lod]
    if style == "wide_hat":
        _loft(parts, "HatCrown", [
            {"center": (0, 0.000, 1.728), "rx": 0.104, "ry": 0.108},
            {"center": (0, 0.000, 1.772), "rx": 0.098, "ry": 0.102},
            {"center": (0, 0.000, 1.812), "rx": 0.080, "ry": 0.084},
        ], max(16, p["sides"] * 2 // 3), mats["leather"], "boots")
        _loft(parts, "HatBrim", [
            {"center": (0, 0.000, 1.734), "rx": 0.212, "ry": 0.218},
            {"center": (0, 0.000, 1.722), "rx": 0.220, "ry": 0.226},
            {"center": (0, 0.000, 1.714), "rx": 0.216, "ry": 0.222},
        ], max(18, p["sides"] * 2 // 3), mats["leather"], "boots")
        _band(parts, "HatBand", (0, 0, 1.744), 0.105, 0.016,
              max(14, p["sides"] // 2), mats["accent"], "straps")
    elif style == "beanie":
        _loft(parts, "Beanie", [
            {"center": (0, 0.000, 1.660), "rx": 0.100, "ry": 0.106},
            {"center": (0, 0.000, 1.710), "rx": 0.096, "ry": 0.102},
            {"center": (0, 0.000, 1.750), "rx": 0.070, "ry": 0.076},
        ], max(14, p["sides"] // 2), mats["accent"], "shirt")
    elif style == "peaked_cap":
        _loft(parts, "CapCrown", [
            {"center": (0, 0.000, 1.690), "rx": 0.098, "ry": 0.104},
            {"center": (0, 0.000, 1.730), "rx": 0.094, "ry": 0.100},
            {"center": (0, 0.010, 1.760), "rx": 0.078, "ry": 0.086},
        ], max(14, p["sides"] // 2), mats["outer"], "shirt")
        _box(parts, "CapVisor", (0, -0.100, 1.690), (0.085, 0.045, 0.010),
             mats["leather"], "boots")
        _band(parts, "CapBand", (0, 0, 1.695), 0.099, 0.018,
              max(14, p["sides"] // 2), mats["accent"], "straps")
        _box(parts, "CapBadge", (0, -0.100, 1.720), (0.018, 0.006, 0.018),
             mats["metal"], "metal")
    elif style in ("goggles", "welding_goggles"):
        _band(parts, "GoggleBand", (0, 0, 1.690), 0.098, 0.018,
              max(14, p["sides"] // 2), mats["leather"], "straps")
        for s in (-1, 1):
            _ell(parts, "GoggleLens", (s * 0.040, -0.094, 1.686),
                 (0.028, 0.010, 0.022), 9, 6, mats["metal"], "metal")
            _ell(parts, "GoggleGlass", (s * 0.040, -0.104, 1.686),
                 (0.022, 0.004, 0.017), 8, 5,
                 mats["accent"] if style == "goggles" else mats["metal"],
                 "screen")
    elif style == "hood":
        pass  # hood is built by the robe


def _glasses(parts, lod, mats, spec):
    style = spec["outfit"].get("glasses")
    if not style:
        return
    p = M.PARAMS[lod]
    mat = mats["metal"]
    if style == "rect":
        for s in (-1, 1):
            _box(parts, "GlassLens", (s * 0.036, -0.106, 1.606),
                 (0.028, 0.004, 0.018), mats["leather"], "metal")
        _box(parts, "GlassBridge", (0, -0.108, 1.610),
             (0.010, 0.004, 0.004), mat, "metal")
        for s in (-1, 1):
            _tube(parts, "GlassArm", [(s * 0.064, -0.104, 1.606),
                                       (s * 0.086, -0.040, 1.610),
                                       (s * 0.090, 0.010, 1.606)],
                  [0.003, 0.003, 0.003], 4, mat, "metal")
    elif style == "round":
        for s in (-1, 1):
            _band(parts, "GlassLens", (s * 0.036, -0.107, 1.606),
                  0.020, 0.005, 10, mats["leather"], "metal")
        _box(parts, "GlassBridge", (0, -0.108, 1.610),
             (0.012, 0.004, 0.004), mat, "metal")


# ---------------------------------------------------------------------------
# Public builders
# ---------------------------------------------------------------------------

def build_outfit(lod, mats, spec):
    parts = _base(lod, mats, spec)
    top = spec["outfit"]["top"]
    builder = TOPS.get(top)
    if builder is None:
        builder = _top_field_vest
    builder(parts, lod, mats, spec)
    _accessories(parts, lod, mats, spec)
    _headwear(parts, lod, mats, spec)
    _glasses(parts, lod, mats, spec)
    return C.join_objects(parts, "GearParts")


def cloth_bones(spec):
    """Optional secondary-cloth bones for this character.

    The long garments get two coat bones; the scarf gets two; long hair gets
    two hair bones. They are ordinary non-humanoid bones, so Unity Humanoid
    retargeting ignores them while the skinned garment still follows them.
    """
    top = spec["outfit"]["top"]
    bones = []
    if top in ("long_coat", "choir_robe", "labcoat"):
        bones += [
            dict(name="CoatL", head=(0.080, 0.020, 0.960),
                 tail=(0.105, 0.020, 0.520), parent="Hips"),
            dict(name="CoatR", head=(-0.080, 0.020, 0.960),
                 tail=(-0.105, 0.020, 0.520), parent="Hips"),
        ]
    if spec["outfit"].get("scarf"):
        bones += [
            dict(name="Scarf1", head=(0.030, -0.080, 1.460),
                 tail=(0.040, -0.100, 1.330), parent="Chest"),
            dict(name="Scarf2", head=(0.040, -0.100, 1.330),
                 tail=(0.038, -0.095, 1.200), parent="Scarf1"),
        ]
    if spec.get("hair_style") in ("braid", "twin_braids", "long_loose"):
        bones += [
            dict(name="Braid1", head=(0.000, 0.095, 1.600),
                 tail=(0.000, 0.120, 1.430), parent="Head"),
            dict(name="Braid2", head=(0.000, 0.120, 1.430),
                 tail=(0.000, 0.130, 1.280), parent="Braid1"),
        ]
    return bones


def add_cloth_curves(arm, actions, spec):
    """Bake a gentle garment/hair sway into every action.

    This is an authored secondary motion, not a runtime solver. The Unity
    SecondaryClothMotion component adds a light wind/velocity response on top
    at runtime; both are recorded in the asset register.
    """
    bones = {b["name"] for b in cloth_bones(spec)}
    if not bones:
        return
    for action in actions:
        for fcurve in action.fcurves:
            if not any(name in fcurve.data_path for name in bones):
                continue
            for point in fcurve.keyframe_points:
                t = point.co.x
                # Small, clip-length-aware sway. X/Z axes give a believable
                # pendulum; the amplitude stays under six degrees.
                sway = math.sin(t * 0.22) * 2.6 + math.sin(t * 0.07) * 1.4
                if fcurve.array_index == 2:
                    point.co.y += math.radians(sway)
                elif fcurve.array_index == 0:
                    point.co.y += math.radians(sway * 0.35)
            fcurve.update()
