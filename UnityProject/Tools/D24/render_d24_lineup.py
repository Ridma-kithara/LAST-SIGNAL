#!/usr/bin/env python3
"""Render the D24 fourteen-character comparison and silhouette sheets.

Every figure is the final exported D24 blend (Rowan from the Phase 5 blend),
appended at LOD0 only. The two images are evidence for the D24 master
directive: a colour comparison and a form silhouette comparison.
"""

from __future__ import annotations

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

CAST = [
    ("CHR_Rowan_Phase5", "Assets_Custom/Blender/Phase5/Character"),
    ("CHR_Noor", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Ostrander", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Strand", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Kestrel", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Maren", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Nuwan", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Isha", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Cantor", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Pell", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Vask", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Miri", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Hal", "Assets_Custom/Blender/D24/Characters"),
    ("CHR_Rusk", "Assets_Custom/Blender/D24/Characters"),
]


def append_character(name, folder, offset):
    path = ROOT / folder / (name + ".blend")
    if not path.exists():
        print("[D24-LINEUP] missing", path)
        return []
    with bpy.data.libraries.load(str(path), link=False) as (src, dst):
        dst.objects = list(src.objects)
    linked = []
    armature = None
    for obj in dst.objects:
        if obj.type == "ARMATURE":
            bpy.context.scene.collection.objects.link(obj)
            armature = obj
        elif obj.type == "MESH" and (("_LOD0" in obj.name) or ("_LOD" not in obj.name)):
            bpy.context.scene.collection.objects.link(obj)
            linked.append(obj)
    if armature is not None:
        armature.location.x = offset
        armature.location.y = 0.0
        armature.location.z = 0.0
    print("[D24-LINEUP] placed", name, "meshes", len(linked))
    return linked


def main():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    try:
        scene.eevee.taa_render_samples = 32
    except Exception:
        pass
    spacing = 0.74
    start = -spacing * (len(CAST) - 1) * 0.5
    meshes = []
    for index, (name, folder) in enumerate(CAST):
        meshes += append_character(name, folder, start + index * spacing)

    R.add_preview_lighting()
    ground = bpy.data.objects.get("PreviewGround")
    if ground is not None:
        ground.scale = (6.0, 6.0, 1.0)
    scene.render.resolution_x = 2400
    scene.render.resolution_y = 640
    scene.render.resolution_percentage = 100
    scene.render.film_transparent = False

    cam = bpy.data.objects.get("P01Camera")
    if cam is None:
        cam_data = bpy.data.cameras.new("P01Camera")
        cam = bpy.data.objects.new("P01Camera", cam_data)
        scene.collection.objects.link(cam)
    cam.data.lens = 52
    scene.camera = cam
    from mathutils import Vector
    cam.location = (0.0, -16.5, 1.02)
    cam.rotation_euler = (Vector((0.0, 0.0, 0.93)) -
                          Vector(cam.location)).to_track_quat("-Z", "Y").to_euler()
    scene.render.filepath = str(OUT / "D24_CAST_LINEUP.png")
    bpy.ops.render.render(write_still=True)
    print("[D24-LINEUP] rendered", scene.render.filepath)

    # Silhouette pass: flat black cloth, white world, no ground.
    if ground is not None:
        ground.hide_render = True
    black = bpy.data.materials.new("SilhouetteBlack")
    black.use_nodes = True
    bsdf = black.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (0.004, 0.004, 0.004, 1.0)
    bsdf.inputs["Roughness"].default_value = 1.0
    for obj in meshes:
        obj.data.materials.clear()
        obj.data.materials.append(black)
    world = scene.world
    if world is not None and world.use_nodes:
        bg = world.node_tree.nodes.get("Background")
        if bg is not None:
            bg.inputs[0].default_value = (0.92, 0.92, 0.92, 1.0)
            bg.inputs[1].default_value = 1.0
    scene.render.filepath = str(OUT / "D24_CAST_SILHOUETTE.png")
    bpy.ops.render.render(write_still=True)
    print("[D24-LINEUP] rendered", scene.render.filepath)


if __name__ == "__main__":
    main()
