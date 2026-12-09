#!/usr/bin/env python3
"""Render D24 cast portraits from the existing .blend files (no FBX changes).

This does not regenerate or overwrite any asset. It opens each saved character
blend, adds the project preview lighting, and renders three views to
Documentation/04_Audit/Evidence/D24/Characters/.
"""
import os
import sys
from pathlib import Path

import bpy

ROOT = Path("/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
P01 = ROOT / "UnityProject/Tools/P01"
if str(P01) not in sys.path:
    sys.path.insert(0, str(P01))

import generate_p01_rowan as R  # noqa: E402

OUT = ROOT / "Documentation/04_Audit/Evidence/D24/Characters"
OUT.mkdir(parents=True, exist_ok=True)

CHARS = [
    ("CHR_Noor", "Noor"),
    ("CHR_Ostrander", "Ostrander"),
    ("CHR_Strand", "Strand"),
    ("CHR_Kestrel", "Kestrel"),
    ("CHR_Maren", "Maren"),
    ("CHR_Nuwan", "Nuwan"),
    ("CHR_Isha", "Isha"),
    ("CHR_Cantor", "Cantor"),
    ("CHR_Pell", "Pell"),
    ("CHR_Vask", "Vask"),
    ("CHR_Miri", "Miri"),
    ("CHR_Hal", "Hal"),
    ("CHR_Rusk", "Rusk"),
]

VIEWS = [
    ("three_quarter", (2.35, -3.0, 1.30), (0, 0, 0.95), 60),
    ("face", (0.62, -0.86, 1.635), (0, -0.01, 1.585), 85),
]


def render_one(blend_path, slug):
    bpy.ops.wm.open_mainfile(filepath=str(blend_path))
    scene = bpy.context.scene
    try:
        scene.render.engine = "BLENDER_EEVEE_NEXT"
    except Exception:
        scene.render.engine = "BLENDER_EEVEE"
    try:
        scene.eevee.taa_render_samples = 24
    except Exception:
        pass
    scene.render.resolution_x = 900
    scene.render.resolution_y = 900
    scene.render.resolution_percentage = 100
    scene.render.film_transparent = False
    R.add_preview_lighting()
    for view, loc, target, lens in VIEWS:
        path = OUT / f"CHR_{slug}_{view}.png"
        R.render_view(path, loc, target, lens, 0)
        print("[D24-CAST] rendered", path)


def main():
    for blend, slug in CHARS:
        path = ROOT / f"Assets_Custom/Blender/D24/Characters/{blend}.blend"
        if not path.exists():
            print("[D24-CAST] missing", path)
            continue
        render_one(path, slug)
    rowan = ROOT / "Assets_Custom/Blender/Phase5/Character/CHR_Rowan_Phase5.blend"
    if rowan.exists():
        render_one(rowan, "Rowan")


if __name__ == "__main__":
    main()
