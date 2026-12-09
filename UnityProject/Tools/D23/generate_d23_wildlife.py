#!/usr/bin/env python3
"""LAST SIGNAL D23 - missing canonical wildlife (Blender 4.5 LTS).

Adds the four canonical animals D22 recorded as absent - feral goat, reef eel,
ship rat (rat swarm representative) and gull flock representative - using the
project's own Phase 5 rigged-wildlife pipeline. Each animal ships three game
LODs, a generic rig and an action set in one FBX, exactly like the Phase 5
library.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/D23/generate_d23_wildlife.py
"""

from __future__ import annotations

import json
import math
import sys
from pathlib import Path

import bpy
from mathutils import Euler, Vector

ROOT = Path("/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
PHASE5 = ROOT / "UnityProject/Tools/Phase5"
if str(PHASE5) not in sys.path:
    sys.path.insert(0, str(PHASE5))

import generate_phase5_wildlife as p5  # noqa: E402

BLEND_DIR = ROOT / "Assets_Custom/Blender/D23/Wildlife"
FBX_DIR = ROOT / "Assets_Custom/Exports/D23/Wildlife"
UNITY_DIR = ROOT / "UnityProject/Assets/_Project/Resources/D23/Wildlife"
EVIDENCE = ROOT / "Documentation/04_Audit/Evidence/D23/Wildlife"
REGISTER = ROOT / "Assets_Custom/Exports/D23_WILDLIFE_REGISTER.json"
VALIDATION = ROOT / "Assets_Custom/Exports/D23_WILDLIFE_VALIDATION.txt"

# Route the Phase 5 builders at the D23 output folders.
p5.BLEND_DIR = BLEND_DIR
p5.FBX_DIR = FBX_DIR
p5.EVIDENCE = EVIDENCE

SPECS = [
    {
        "name": "ANI_FeralGoat_A", "kind": "quad", "scientific_name": "Capra hircus",
        "common_names": "Feral goat", "origin": "Domesticated stock; feral island population",
        "habitat": "scrub, ridge grass and abandoned terraces",
        "body_z": 0.62, "hip_y": 0.42, "shoulder_y": -0.36, "head_y": -0.62,
        "head_z": 0.92, "leg_x": 0.19, "knee_z": 0.32, "foot_z": 0.05,
        "body_w": 0.20, "body_h": 0.22, "head_w": 0.085, "head_h": 0.090,
        "neck_w": 0.075, "neck_h": 0.090, "leg_r": 0.050, "tail_len": 0.16,
        "tail_r": 0.030, "eye": 0.017, "horns": True, "snout": 0.14,
        "body_mat": "MAT_Fur_Goat",
        "colours": {"MAT_Fur_Goat": (0.42, 0.37, 0.30)},
        "animations": ["Idle", "Walk", "Run", "Graze", "Look", "Flee"],
        "provenance": "Original LAST SIGNAL procedural interpretation of Capra hircus; not a scan",
    },
    {
        "name": "ANI_Gull_A", "kind": "bird", "scientific_name": "Larus sp.",
        "common_names": "Island gull", "origin": "Coastal Indo-Pacific",
        "habitat": "cliff faces, harbour and tide line",
        "body_z": 0.26, "head_z": 0.40, "body_w": 0.105, "body_h": 0.130,
        "head_r": 0.048, "neck_w": 0.038, "beak_len": 0.062, "beak_r": 0.015,
        "wing_w": 0.34, "wing_h": 0.19, "tail_w": 0.14, "tail_len": 0.22,
        "leg_x": 0.042, "foot_z": 0.02, "leg_r": 0.011,
        "body_mat": "MAT_Feather_Gull",
        "colours": {"MAT_Feather_Gull": (0.80, 0.80, 0.77)},
        "animations": ["PerchIdle", "Idle", "Look", "Call", "Fly"],
        "provenance": "Original LAST SIGNAL procedural interpretation of a coastal Larus gull; not a scan",
    },
    {
        "name": "ANI_ShipRat_A", "kind": "quad", "scientific_name": "Rattus rattus",
        "common_names": "Ship rat; black rat", "origin": "Commensal, worldwide",
        "habitat": "stores, wrecks, drains and camp margins",
        "body_z": 0.062, "hip_y": 0.10, "shoulder_y": -0.08, "head_y": -0.16,
        "head_z": 0.105, "leg_x": 0.048, "knee_z": 0.038, "foot_z": 0.006,
        "body_w": 0.045, "body_h": 0.042, "head_w": 0.028, "head_h": 0.026,
        "neck_w": 0.022, "neck_h": 0.022, "leg_r": 0.009, "tail_len": 0.30,
        "tail_r": 0.006, "eye": 0.006, "round_ears": True, "snout": 0.050,
        "body_mat": "MAT_Fur_Rat",
        "colours": {"MAT_Fur_Rat": (0.24, 0.21, 0.18)},
        "animations": ["Idle", "Walk", "Run", "Sniff", "Flee"],
        "provenance": "Original LAST SIGNAL procedural interpretation of Rattus rattus; not a scan",
    },
]


def eel_bones(spec):
    bones = [{"name": "Root", "head": (0, 0, 0), "tail": (0, 0, 0.08)}]
    count = 6
    head_y, tail_y, z = -0.42, 0.78, 0.15
    for i in range(count):
        y0 = head_y + (tail_y - head_y) * (i / count)
        y1 = head_y + (tail_y - head_y) * ((i + 1) / count)
        bones.append({"name": f"Body{i + 1}", "head": (0, y0, z),
                      "tail": (0, y1, z),
                      "parent": "Root" if i == 0 else f"Body{i}"})
    bones.append({"name": "Head", "head": (0, -0.52, z), "tail": (0, -0.64, z),
                  "parent": "Body1"})
    bones.append({"name": "Jaw", "head": (0, -0.58, z - 0.01),
                  "tail": (0, -0.70, z - 0.03), "parent": "Head"})
    return bones


def build_eel_lod(c, spec, lod):
    sides = 10 if lod == 0 else (7 if lod == 1 else 5)
    z = 0.15
    points = []
    for i in range(9):
        t = i / 8
        points.append((0.02 * math.sin(t * math.pi * 2.4), -0.64 + 1.52 * t,
                       z + 0.015 * math.sin(t * math.pi * 3)))
    radii = [0.032, 0.052, 0.058, 0.050, 0.040, 0.030, 0.021, 0.013, 0.006]
    c.tube(spec["name"] + "_Body", points, radii, sides, "MAT_Skin_Eel",
           ["Body1", "Body2", "Body3", "Body4", "Body5", "Body6"])
    # Head and jaw.
    c.tube(spec["name"] + "_Head",
           [(0, -0.50, z + 0.01), (0, -0.60, z), (0, -0.68, z - 0.01)],
           [0.050, 0.042, 0.020], sides, "MAT_Skin_Eel", ["Head"], rigid="Head")
    c.tube(spec["name"] + "_Jaw",
           [(0, -0.56, z - 0.025), (0, -0.69, z - 0.028)],
           [0.030, 0.012], 5, "MAT_Skin_Eel", ["Jaw"], rigid="Jaw")
    for sx in (-1, 1):
        c.sphere(spec["name"] + "_Eye", (sx * 0.032, -0.58, z + 0.035),
                 0.011, "MAT_Eye_Dark", ["Head"], rigid="Head", segments=6, rings=4)
    # Continuous dorsal fin.
    fin_points = [(0, -0.30 + 0.18 * i, z + 0.050 + 0.020 * math.sin(i * 0.9) + 0.018 * i)
                  for i in range(7)]
    c.loft(spec["name"] + "_DorsalFin", fin_points,
           [0.006] * 7, [0.030, 0.040, 0.045, 0.042, 0.035, 0.026, 0.012],
           4, "MAT_Fin_Eel", ["Body2", "Body3", "Body4", "Body5", "Body6"])
    # Pectoral fins.
    for side, sx in (("L", -1), ("R", 1)):
        c.card(spec["name"] + f"_Pectoral{side}",
               (sx * 0.055, -0.44, z - 0.01), 0.075, 0.055,
               p5.deg(sx * 70), p5.deg(-12), "MAT_Fin_Eel", ["Body1"], rigid="Body1")
    c.finish_lod(lod)


def eel_actions(arm, name):
    idle = []
    for frame, phase in ((1, 0.0), (31, math.pi), (61, math.pi * 2)):
        rot = {}
        for i in range(1, 7):
            rot[f"Body{i}"] = (0, 0, p5.deg(3.0 * math.sin(phase + i * 0.6)))
        rot["Head"] = (0, 0, p5.deg(-2.0 * math.sin(phase)))
        idle.append((frame, rot, {}))
    p5.make_action(arm, "Idle", idle)
    swim = []
    for frame in range(1, 25, 4):
        phase = (frame - 1) / 24 * math.pi * 2
        rot = {}
        for i in range(1, 7):
            rot[f"Body{i}"] = (0, 0, p5.deg(18.0 * math.sin(phase - i * 0.75)))
        rot["Head"] = (0, 0, p5.deg(-8.0 * math.sin(phase)))
        swim.append((frame, rot, {"Root": (0, 0, 0.01 * math.sin(phase))}))
    p5.make_action(arm, "Swim", swim)
    flee = [(frame, {f"Body{i}": (0, 0, p5.deg(26.0 * math.sin(phase - i * 0.8)))
                     for i in range(1, 7)}, {})
            for frame, phase in ((1, 0.0), (7, 1.4), (13, 2.8), (19, 4.2))]
    p5.make_action(arm, "Flee", flee)
    p5.make_action(arm, "Look", [
        (1, {"Head": (0, p5.deg(12), 0)}, {}),
        (21, {"Head": (0, p5.deg(-12), 0)}, {}),
        (41, {"Head": (0, p5.deg(12), 0)}, {}),
    ])


def build_eel(spec):
    p5.reset_scene()
    arm = p5.make_armature(spec["name"], eel_bones(spec))
    c = p5.Creature(spec)
    stats = {}
    for lod in (0, 1, 2):
        c.arm = arm
        c.materials = {}
        build_eel_lod(c, spec, lod)
        stats[lod] = p5.stats_for_meshes(f"{spec['name']}_LOD{lod}")
        p5.fix_mesh_normals()
    eel_actions(arm, spec["name"])
    p5.ensure_uvs()
    p5.fix_mesh_normals()
    p5.join_lods(spec["name"])
    p5.export_fbx(FBX_DIR / f"{spec['name']}.fbx", spec)
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_DIR / f"{spec['name']}.blend"))
    p5.preview(spec, EVIDENCE / f"{spec['name']}.png")
    actions = sorted(a.name for a in bpy.data.actions)
    # Copy the FBX into Unity Resources.
    (UNITY_DIR / f"{spec['name']}.fbx").write_bytes(
        (FBX_DIR / f"{spec['name']}.fbx").read_bytes())
    return stats, actions, len(arm.data.bones)


EEL_SPEC = {
    "name": "ANI_ReefEel_A", "kind": "eel", "scientific_name": "Gymnothorax sp.",
    "common_names": "Reef eel; moray", "origin": "Indo-Pacific reef",
    "habitat": "reef crevices, harbour pilings and flooded tunnels",
    "body_mat": "MAT_Skin_Eel",
    "colours": {"MAT_Skin_Eel": (0.34, 0.31, 0.20),
                "MAT_Fin_Eel": (0.42, 0.36, 0.22)},
    "animations": ["Idle", "Swim", "Flee", "Look"],
    "provenance": "Original LAST SIGNAL procedural interpretation of a reef moray; not a scan",
}


def main():
    BLEND_DIR.mkdir(parents=True, exist_ok=True)
    FBX_DIR.mkdir(parents=True, exist_ok=True)
    UNITY_DIR.mkdir(parents=True, exist_ok=True)
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    records = []

    for spec in SPECS:
        print(f"[D23-WILD] building {spec['name']}")
        stats, actions, bone_count = p5.build_one(spec)
        (UNITY_DIR / f"{spec['name']}.fbx").write_bytes(
            (FBX_DIR / f"{spec['name']}.fbx").read_bytes())
        records.append(record(spec, stats, actions, bone_count))

    print(f"[D23-WILD] building {EEL_SPEC['name']}")
    stats, actions, bone_count = build_eel(EEL_SPEC)
    records.append(record(EEL_SPEC, stats, actions, bone_count))

    REGISTER.write_text(json.dumps({
        "generated_by": "UnityProject/Tools/D23/generate_d23_wildlife.py",
        "blender": "4.5.17 LTS", "units": "meters",
        "licence": "Original LAST SIGNAL procedural assets (project-owned)",
        "assets": records,
    }, indent=2))

    lines = ["LAST SIGNAL D23 WILDLIFE VALIDATION", ""]
    failures = 0
    for rec in records:
        fbx = ROOT / rec["fbx"]
        unity = ROOT / rec["unity_resources"]
        ok = fbx.exists() and fbx.stat().st_size > 1024 and unity.exists()
        lines.append(("PASS  " if ok else "FAIL  ") + rec["name"] + " FBX")
        if not ok:
            failures += 1
        if rec["triangles"] <= rec["lod1_triangles"] <= rec["lod2_triangles"]:
            lines.append("FAIL  " + rec["name"] + " LOD chain")
            failures += 1
        if rec["bones"] < 6 or len(rec["animations"]) < 2:
            lines.append("FAIL  " + rec["name"] + " rig/actions")
            failures += 1
    lines += ["", f"SUMMARY: {len(records)} animals, {failures} failures",
              "RESULT: " + ("PASS" if failures == 0 else "FAIL")]
    VALIDATION.write_text("\n".join(lines) + "\n")
    print(f"[D23-WILD] built {len(records)} animals, failures={failures}")
    if failures:
        raise SystemExit(1)


def record(spec, stats, actions, bone_count):
    return {
        "name": spec["name"], "category": "Wildlife", "rig": "Generic",
        "scientific_name": spec["scientific_name"],
        "common_names": spec["common_names"], "origin": spec["origin"],
        "habitat": spec["habitat"],
        "blend": str((BLEND_DIR / f"{spec['name']}.blend").relative_to(ROOT)),
        "fbx": str((FBX_DIR / f"{spec['name']}.fbx").relative_to(ROOT)),
        "unity_resources": str((UNITY_DIR / f"{spec['name']}.fbx").relative_to(ROOT)),
        "combined_lods": True,
        "bones": bone_count, "animations": actions,
        "width_m": round(stats[0][1], 3), "depth_m": round(stats[0][2], 3),
        "height_m": round(stats[0][3], 3),
        "triangles": stats[0][0], "lod1_triangles": stats[1][0],
        "lod2_triangles": stats[2][0],
        "provenance": spec["provenance"],
    }


if __name__ == "__main__":
    main()
