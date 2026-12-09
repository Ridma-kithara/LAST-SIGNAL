#!/usr/bin/env python3
"""LAST SIGNAL D24 - per-character appearance rebuild (Blender 4.5 LTS).

The D23 cast shared one head/garment pattern and differed mainly by scale and
tint. D24 rebuilds the thirteen named characters with individually authored
appearances:

  * per-character skull/jaw/cheek/nose/mouth/brow/chin/ear proportions,
  * eight distinct hair styles plus facial-hair treatments,
  * thirteen distinct garment sets assembled from different meshes,
  * role-specific headwear, eyewear, footwear, gloves and accessories,
  * an eleven-slot material palette per character.

All geometry remains original in-house procedural work on the project-owned
P01 humanoid skeleton and texture set. No scanned likeness, downloaded
costume, or third-party character asset is used.

Run:
  /Applications/Blender.app/Contents/MacOS/Blender -b \
      -P UnityProject/Tools/D24/generate_d24_cast.py
"""

from __future__ import annotations

import json
import sys
from pathlib import Path

import bpy

ROOT = Path("/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
P01 = ROOT / "UnityProject/Tools/P01"
D23 = ROOT / "UnityProject/Tools/D23"
D24 = ROOT / "UnityProject/Tools/D24"
for path in (P01, D23, D24):
    if str(path) not in sys.path:
        sys.path.insert(0, str(path))

import p01_common as C  # noqa: E402
import p01_meshes as M  # noqa: E402
import p01_anim as A  # noqa: E402
import p01_bones as B  # noqa: E402
import generate_p01_rowan as R  # noqa: E402
import generate_d23_characters as G  # noqa: E402
import d24_appearance as DA  # noqa: E402

BLEND_DIR = ROOT / "Assets_Custom/Blender/D24/Characters"
FBX_DIR = ROOT / "Assets_Custom/Exports/D24/Characters"
EVIDENCE = ROOT / "Documentation/04_Audit/Evidence/D24/Characters"
REGISTER = ROOT / "Assets_Custom/Exports/D24_CHARACTER_REGISTER.json"
VALIDATION = ROOT / "Assets_Custom/Exports/D24_CHARACTER_VALIDATION.txt"


def palette_fields(spec):
    pal = spec["outfit"]["palette"]
    out = {}
    for key in ("under", "outer", "trousers", "footwear", "accent", "metal",
                "leather", "beard"):
        out[key + "_tint"] = list(pal[key])
    return out


def build_one(spec):
    G.reset()
    R.NAME = "CHR_" + spec["key"]
    bones, sx, sy, sz = G.scaled_bones(spec)
    arm = R.make_armature(bones)
    arm.name = R.NAME + "_Rig"

    mats = DA.build_materials(spec, spec["skin"], spec["hair"])
    materials = [mat.name for mat in mats.values()]

    sets = R.bone_name_sets(B.humanoid_bones())
    stats = {}
    all_objs = []

    for index, lod in enumerate((1, 2, 3)):
        body = M.build_body(lod, mats["body"])
        head = M.build_head(lod, mats["head"])
        hair = DA.build_hair(lod, mats, spec)
        gear = DA.build_outfit(lod, mats, spec)
        group_objs = []
        for group, obj in (("Body", body), ("Head", head), ("Hair", hair),
                           ("Gear", gear)):
            obj.name = f"{R.NAME}_{group}_LOD{index}"
            obj.data.name = obj.name + "_Mesh"
            if group == "Head":
                hx, hy, hz = spec["head"]
                DA.sculpt_face(obj, spec["face"])
                G.scale_mesh(obj, hx, hy, hz, pivot=(0.0, -0.005, 1.604))
                G.scale_mesh(obj, sx, sy, sz)
            elif group == "Hair":
                hx, hy, hz = spec["head"]
                G.scale_mesh(obj, hx, hy, hz, pivot=(0.0, -0.005, 1.604))
                G.scale_mesh(obj, sx, sy, sz)
            else:
                G.scale_mesh(obj, sx, sy, sz)
            group_objs.append(obj)

        body, head, hair, gear = group_objs
        R.skin_distance(body, arm, sets["body"])
        G.skin_head_scaled(head, arm, sx, sy, sz)
        R.skin_distance(hair, arm, sets["hair"])
        R.skin_distance(gear, arm, sets["gear"])
        G.add_face_shape_keys(head)
        stats[index] = sum(R.tri_count(o) for o in group_objs)
        all_objs.extend(group_objs)
        print(f"[D24-CHR] {spec['key']} LOD{index}: {stats[index]} tris, "
              f"hair={spec['hair_style']}, top={spec['outfit']['top']}")

    actions = A.build_actions(arm)
    lo, hi = R.lod_bounds([o for o in all_objs if "_LOD0" in o.name])
    height = hi[2] - lo[2]

    FBX_DIR.mkdir(parents=True, exist_ok=True)
    BLEND_DIR.mkdir(parents=True, exist_ok=True)
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    fbx_path = FBX_DIR / f"{R.NAME}.fbx"
    R.export_fbx(fbx_path)
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_DIR / f"{R.NAME}.blend"))

    R.add_preview_lighting()
    R.render_view(EVIDENCE / f"{R.NAME}_three_quarter.png",
                  (2.35, -3.05, 1.30), (0, 0, 0.95), 60, 0)

    shape_keys = ["Basis"]
    for obj in all_objs:
        if obj.data.shape_keys is not None:
            for key in obj.data.shape_keys.key_blocks:
                if key.name not in shape_keys:
                    shape_keys.append(key.name)

    record = {
        "name": R.NAME,
        "character": spec["name"],
        "role": spec["role"],
        "canon_age": spec["age"],
        "height_m": round(height, 3),
        "blend": str((BLEND_DIR / f"{R.NAME}.blend").relative_to(ROOT)),
        "fbx": str(fbx_path.relative_to(ROOT)),
        "unity_resources": ("UnityProject/Assets/_Project/Resources/D24/"
                            f"Characters/{R.NAME}.prefab"),
        "combined_lods": True,
        "lod_count": 3,
        "lod_triangles": [stats[0], stats[1], stats[2]],
        "bones": len(arm.data.bones),
        "fingers_per_hand": 5,
        "actions": actions,
        "materials": materials,
        "material_slots": len(materials),
        "face_profile": spec["face"],
        "shape_keys": shape_keys,
        "hair_style": spec["hair_style"],
        "beard_style": spec["beard"],
        "outfit": {
            "top": spec["outfit"]["top"],
            "bottom": spec["outfit"]["bottom"],
            "footwear": spec["outfit"]["footwear"],
            "headwear": spec["outfit"].get("headwear"),
            "glasses": spec["outfit"].get("glasses"),
            "scarf": spec["outfit"].get("scarf"),
            "hood": spec["outfit"].get("hood"),
            "accessories": list(spec["outfit"].get("accessories", [])),
        },
        "design_notes": spec.get("notes", ""),
        "skin_tint": list(spec["skin"]),
        "hair_tint": list(spec["hair"]),
        **palette_fields(spec),
        "provenance": ("Original LAST SIGNAL procedural character on the project-owned "
                       "P01 humanoid skeleton and texture set. D24 authored a distinct "
                       "face profile, hairstyle, garment set, accessories and eleven-slot "
                       "palette per named role. No scanned likeness, downloaded costume or "
                       "third-party character asset."),
        "limitations": [
            "Shares the project-owned P01 humanoid topology; silhouette, hair and "
            "garments are individually authored per character",
            "Facial blend shapes authored (Blink/JawOpen/Smile/BrowRaise); no lip-sync takes",
            "Procedural likeness, not a scanned performance",
            "No approved voice or performance",
        ],
    }
    return record


def main():
    records = []
    for spec in DA.CAST:
        print(f"[D24-CHR] building {spec['name']}")
        records.append(build_one(spec))

    REGISTER.parent.mkdir(parents=True, exist_ok=True)
    REGISTER.write_text(json.dumps({
        "generated_by": "UnityProject/Tools/D24/generate_d24_cast.py",
        "blender": "4.5.17 LTS",
        "units": "meters",
        "licence": "Original LAST SIGNAL procedural assets (project-owned)",
        "topology_source": "P01 project-owned rigged humanoid",
        "lineage": "D24 appearance rebuild of the D23 canonical cast",
        "assets": records,
    }, indent=2))

    lines = ["LAST SIGNAL D24 CHARACTER VALIDATION", ""]
    failures = 0
    styles = set()
    tops = set()
    for record in records:
        fbx = ROOT / record["fbx"]
        ok = fbx.exists() and fbx.stat().st_size > 4096
        lines.append(("PASS  " if ok else "FAIL  ") + record["name"] + " FBX")
        styles.add(record["hair_style"])
        tops.add(record["outfit"]["top"])
        if "Blink" not in record.get("shape_keys", []):
            lines.append("FAIL  " + record["name"] + " facial shape keys missing")
            failures += 1
        if not ok:
            failures += 1
        if record["bones"] < 60 or len(record["actions"]) < 5:
            lines.append("FAIL  " + record["name"] + " rig/action inventory too small")
            failures += 1
        if record["material_slots"] < 8:
            lines.append("FAIL  " + record["name"] + " palette has fewer than 8 slots")
            failures += 1
        if not (record["lod_triangles"][0] > record["lod_triangles"][1] >
                record["lod_triangles"][2]):
            lines.append("FAIL  " + record["name"] + " LOD chain is not descending")
            failures += 1
    if len(styles) < 7:
        lines.append(f"FAIL  only {len(styles)} distinct hair styles")
        failures += 1
    if len(tops) < 10:
        lines.append(f"FAIL  only {len(tops)} distinct garment tops")
        failures += 1
    lines += ["", f"hair styles: {len(styles)} ({', '.join(sorted(styles))})",
              f"garment tops: {len(tops)} ({', '.join(sorted(tops))})",
              f"SUMMARY: {len(records)} characters, {failures} failures",
              "RESULT: " + ("PASS" if failures == 0 else "FAIL")]
    VALIDATION.write_text("\n".join(lines) + "\n")
    print(f"[D24-CHR] built {len(records)} characters, failures={failures}")
    if failures:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
