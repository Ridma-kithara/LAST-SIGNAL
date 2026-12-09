"""
LAST SIGNAL - editable logo reveal scene.

Creates a Blender project that animates any supplied logo image: fade-in,
scale settle, emission glow, hold and fade-out. The scene is the editable
counterpart of render_logo_reveal.py (which exports the frame sequence), and
the same file can produce the RK VANTAGE GAMES / NEXUS FORGE stings once the
owner supplies those marks.

Run:
    Blender --background --python logo_reveal_scene.py -- \
        --logo ../../Logos/Game_LastSignal/Exports/LAST_SIGNAL_Logo_Transparent.png \
        --out ../../Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal.blend
"""

import argparse
import math
import os
import sys

import bpy
from mathutils import Vector


def log(message):
    print("[REVEAL-SCENE] " + message, flush=True)
    sys.stdout.flush()


def parse_arguments():
    argv = sys.argv
    argv = argv[argv.index("--") + 1:] if "--" in argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--logo", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--fade", type=float, default=0.9)
    parser.add_argument("--hold", type=float, default=1.6)
    parser.add_argument("--out-fade", type=float, default=0.7)
    parser.add_argument("--fps", type=int, default=30)
    return parser.parse_args(argv)


def main():
    args = parse_arguments()
    total = args.fade + args.hold + args.out_fade
    frames = max(2, int(round(total * args.fps)))

    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.fps = args.fps
    scene.frame_start = 1
    scene.frame_end = frames
    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    scene.render.film_transparent = True

    world = bpy.data.worlds.new("W_Reveal")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.004, 0.01, 0.014, 1)
    scene.world = world

    image = bpy.data.images.load(os.path.abspath(args.logo))
    # Pack the logo so the editable project travels without broken links.
    image.pack()
    width = image.size[0] or 1
    height = image.size[1] or 1
    aspect = width / height
    plane_width = 4.0
    plane_height = plane_width / aspect
    if plane_height > 2.4:
        plane_height = 2.4
        plane_width = plane_height * aspect

    bpy.ops.mesh.primitive_plane_add(size=1.0, location=(0, 0, 0))
    plane = bpy.context.active_object
    plane.name = "LOGO_Plane"
    plane.scale = (plane_width, plane_height, 1.0)

    material = bpy.data.materials.new("MAT_LogoReveal")
    material.use_nodes = True
    material.blend_method = "BLEND"
    nodes = material.node_tree.nodes
    links = material.node_tree.links
    for node in list(nodes):
        nodes.remove(node)

    output = nodes.new("ShaderNodeOutputMaterial")
    emission = nodes.new("ShaderNodeEmission")
    tex = nodes.new("ShaderNodeTexImage")
    transparent = nodes.new("ShaderNodeBsdfTransparent")
    mix = nodes.new("ShaderNodeMixShader")
    tex.image = image
    tex.interpolation = "Linear"
    emission.inputs["Color"].default_value = (1, 1, 1, 1)
    emission.inputs["Strength"].default_value = 1.0

    links.new(tex.outputs["Color"], emission.inputs["Color"])
    links.new(tex.outputs["Alpha"], mix.inputs["Fac"])
    links.new(transparent.outputs["BSDF"], mix.inputs[1])
    links.new(emission.outputs["Emission"], mix.inputs[2])
    links.new(mix.outputs["Shader"], output.inputs["Surface"])
    plane.data.materials.append(material)

    # Fade in, glow pulse, fade out - keyed on emission strength and scale.
    fade_end = max(2, int(round(args.fade * args.fps)))
    hold_end = fade_end + max(1, int(round(args.hold * args.fps)))
    start_scale = (plane_width * 1.06, plane_height * 1.06, 1.0)
    end_scale = (plane_width, plane_height, 1.0)

    plane.scale = start_scale
    plane.keyframe_insert("scale", frame=1)
    plane.scale = end_scale
    plane.keyframe_insert("scale", frame=fade_end)

    strength = emission.inputs["Strength"]
    for frame, value in ((1, 0.0), (fade_end, 1.35), (hold_end, 0.9),
                         (frames, 0.0)):
        strength.default_value = value
        strength.keyframe_insert("default_value", frame=frame)

    camera_data = bpy.data.cameras.new("CAM_Reveal")
    camera_data.type = "ORTHO"
    camera_data.ortho_scale = 5.6
    camera = bpy.data.objects.new("CAM_Reveal", camera_data)
    camera.location = (0.0, -12.0, 0.0)
    camera.rotation_euler = (math.radians(90), 0, 0)
    scene.collection.objects.link(camera)
    scene.camera = camera

    light_data = bpy.data.lights.new("LGT_Reveal", "AREA")
    light_data.energy = 900
    light_data.size = 6
    light = bpy.data.objects.new("LGT_Reveal", light_data)
    light.location = (-3.0, -4.0, 4.0)
    light.rotation_euler = (math.radians(52), 0, math.radians(-36))
    scene.collection.objects.link(light)

    os.makedirs(os.path.dirname(os.path.abspath(args.out)), exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath(args.out))
    log("saved " + os.path.abspath(args.out))
    log("frames=" + str(frames) + " fps=" + str(args.fps))


if __name__ == "__main__":
    main()
