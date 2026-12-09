#!/usr/bin/env python3
"""Import every Phase 5 wildlife FBX and assert rig/skin/clip content.

This validates the exported file, not the Blender source scene: armature,
skinned meshes, named actions and LOD mesh counts must all survive the FBX
round-trip that Unity will perform.
"""

from __future__ import annotations

import json
import sys
from pathlib import Path

import bpy

ROOT = Path("/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
REGISTER = ROOT / "Assets_Custom/Exports/PHASE5_WILDLIFE_REGISTER.json"
OUT = ROOT / "Assets_Custom/Exports/PHASE5_WILDLIFE_FBX_VALIDATION.txt"


def main():
    data = json.loads(REGISTER.read_text())
    lines = ["LAST SIGNAL PHASE 5 WILDLIFE FBX ROUND-TRIP VALIDATION", ""]
    failures = 0
    for record in data["assets"]:
        bpy.ops.wm.read_factory_settings(use_empty=True)
        path = ROOT / record["fbx"]
        bpy.ops.import_scene.fbx(filepath=str(path))
        armatures = [o for o in bpy.context.scene.objects if o.type == "ARMATURE"]
        meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
        actions = sorted(a.name for a in bpy.data.actions)
        skinned = [o for o in meshes if any(m.type == "ARMATURE" for m in o.modifiers)]
        lods = sorted({part for o in meshes for part in o.name.split("_")
                       if part.startswith("LOD")})
        bones = len(armatures[0].data.bones) if armatures else 0
        expected_actions = set(record["animations"])
        found_actions = {a.split("|")[-1] for a in actions}
        ok = (len(armatures) == 1 and bones >= 6 and len(skinned) == 3
              and len(meshes) == 3 and len(actions) >= 2
              and expected_actions.issubset(found_actions))
        lines.append(("PASS  " if ok else "FAIL  ") + record["name"])
        lines.append(f"      armatures={len(armatures)} bones={bones} "
                     f"meshes={len(meshes)} skinned={len(skinned)} "
                     f"lods={lods}")
        lines.append(f"      actions={actions}")
        if not expected_actions.issubset(found_actions):
            missing = sorted(expected_actions - found_actions)
            lines.append(f"      MISSING ACTIONS: {missing}")
        if not ok:
            failures += 1
    lines.append("")
    lines.append(f"SUMMARY: {failures} failures")
    lines.append("RESULT: " + ("PASS" if failures == 0 else "FAIL"))
    OUT.write_text("\n".join(lines) + "\n")
    print("\n".join(lines))
    return 0 if failures == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
