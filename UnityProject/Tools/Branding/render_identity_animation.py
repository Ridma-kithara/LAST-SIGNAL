#!/usr/bin/env python3
"""
LAST SIGNAL - 3D identity reveal renderer.

Imports one of the generated SVG identities, gives it beveled metal geometry,
animates a cinematic reveal, renders a 1920x1080 PNG sequence, encodes an MP4
through Blender's sequencer, writes a GIF preview, and renders a 4K still.

Run:
  Blender --background --python render_identity_animation.py -- \
    --svg Logos/Studio_RK_Vantage/Source/STUDIO_RK_VANTAGE_Logo_dark.svg \
    --identity rk \
    --name RK_VANTAGE_LogoReveal \
    --out-blend Logos/Studio_RK_Vantage/Animations/RK_VANTAGE_LogoReveal.blend \
    --frames /tmp/rk_frames --mp4 Logos/Studio_RK_Vantage/Animations/RK_VANTAGE_LogoReveal.mp4 \
    --still Logos/Studio_RK_Vantage/Exports/RK_VANTAGE_Cinematic_Still_4K.png
"""

import argparse
import math
import os
import shutil
import sys

import bpy
from mathutils import Matrix, Vector


def log(message):
    print("[IDENTITY-RENDER] " + message, flush=True)
    sys.stdout.flush()


def parse_args():
    argv = sys.argv
    argv = argv[argv.index("--") + 1:] if "--" in argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--svg", required=True)
    parser.add_argument("--identity", choices=["rk", "nx"], required=True)
    parser.add_argument("--name", required=True)
    parser.add_argument("--out-blend", required=True)
    parser.add_argument("--frames", required=True)
    parser.add_argument("--mp4", required=True)
    parser.add_argument("--still", required=True)
    parser.add_argument("--frames-count", type=int, default=120)
    parser.add_argument("--fps", type=int, default=24)
    return parser.parse_args(argv)


def make_principled(name, base, metallic, roughness, emission=None, strength=0.0):
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    nodes = material.node_tree.nodes
    links = material.node_tree.links
    for node in list(nodes):
        nodes.remove(node)
    output = nodes.new("ShaderNodeOutputMaterial")
    principled = nodes.new("ShaderNodeBsdfPrincipled")
    principled.inputs["Base Color"].default_value = (*base, 1.0)
    principled.inputs["Metallic"].default_value = metallic
    principled.inputs["Roughness"].default_value = roughness
    if emission:
        principled.inputs["Emission Color"].default_value = (*emission, 1.0)
        principled.inputs["Emission Strength"].default_value = strength
    links.new(principled.outputs["BSDF"], output.inputs["Surface"])
    material.diffuse_color = (*base, 1.0)
    return material, principled


def material_for(name, identity):
    if identity == "rk":
        if name.startswith("MARK_beacon_core"):
            return "ivory"
        if name.startswith("WORD_rk_games") or name.startswith("MARK_beacon") or name.startswith("RULE_rk"):
            return "gold"
        if name.startswith("MARK_spine") or name.startswith("MARK_horizon") or name.startswith("WORD_rk") or name.startswith("SUB_rk"):
            return "ivory"
        return "gold"
    if name.startswith("MARK_spark_core"):
        return "orange"
    if name.startswith("MARK_spark"):
        return "spark"
    if name.startswith("MARK_n_chisel"):
        return "ivory"
    if name.startswith("WORD_nx_forge") or name.startswith("MARK_n_") or name.startswith("MARK_ember"):
        return "orange"
    if name.startswith("MARK_frame") or name.startswith("MARK_bed") or name.startswith("MARK_foot") or name.startswith("RULE_nx") or name.startswith("SUB_nx"):
        return "cyan"
    if name.startswith("MARK_spark") or name.startswith("WORD_nx"):
        return "ivory"
    return "orange"


def stroke_radius(name):
    if "hex_outer" in name:
        return 0.0016
    if "hex_inner" in name or "horizon" in name:
        return 0.00055
    if "spine" in name:
        return 0.0010
    if "frame" in name:
        return 0.0013
    if "bed" in name:
        return 0.0012
    if "foot" in name or "chisel" in name:
        return 0.00085
    if "RULE" in name:
        return 0.0006
    return 0.0007


def configure_curve(obj):
    data = obj.data
    data.resolution_u = 14
    data.render_resolution_u = 14
    if data.dimensions == "2D":
        data.extrude = 0.0018
        data.bevel_depth = 0.00042
        data.bevel_resolution = 2
    else:
        data.bevel_depth = stroke_radius(obj.name)
        data.bevel_resolution = 3
        data.extrude = 0.0


def group_of(name):
    if name.startswith(("MARK_beacon", "MARK_spark", "MARK_ember")):
        return "accent"
    if name.startswith(("MARK_",)):
        return "mark"
    return "word"


def import_and_build(args):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    bpy.ops.import_curve.svg(filepath=os.path.abspath(args.svg))

    curves = [o for o in scene.objects if o.type == "CURVE"]
    if not curves:
        raise RuntimeError("No curves imported from " + args.svg)

    if args.identity == "rk":
        materials = {
            "gold": make_principled("MAT_RK_Gold", (0.72, 0.50, 0.16), 0.92, 0.24,
                                    (0.95, 0.70, 0.30), 0.0)[0],
            "ivory": make_principled("MAT_RK_Ivory", (0.86, 0.82, 0.72), 0.25, 0.32,
                                     (0.95, 0.92, 0.84), 0.0)[0],
            "muted": make_principled("MAT_RK_Muted", (0.38, 0.42, 0.44), 0.1, 0.5)[0],
        }
    else:
        materials = {
            "orange": make_principled("MAT_NX_Orange", (0.90, 0.24, 0.05), 0.55, 0.26,
                                      (1.0, 0.32, 0.06), 0.0)[0],
            "cyan": make_principled("MAT_NX_Cyan", (0.10, 0.56, 0.64), 0.55, 0.22,
                                    (0.18, 0.72, 0.82), 0.0)[0],
            "ivory": make_principled("MAT_NX_Ivory", (0.86, 0.82, 0.72), 0.2, 0.3,
                                     (0.95, 0.92, 0.84), 0.0)[0],
            "spark": make_principled("MAT_NX_Spark", (1.0, 0.96, 0.86), 0.05, 0.18,
                                     (1.0, 0.90, 0.70), 2.4)[0],
        }

    for obj in curves:
        obj.data.materials.clear()
        obj.data.materials.append(materials[material_for(obj.name, args.identity)])
        configure_curve(obj)

    bpy.ops.object.select_all(action="DESELECT")
    for obj in curves:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = curves[0]
    bpy.ops.object.convert(target="MESH")

    meshes = [o for o in scene.objects if o.type == "MESH"]
    buckets = {"mark": [], "accent": [], "word": []}
    for obj in meshes:
        buckets[group_of(obj.name)].append(obj)

    groups = []
    for key, objects in buckets.items():
        if not objects:
            continue
        bpy.ops.object.select_all(action="DESELECT")
        for obj in objects:
            obj.select_set(True)
        bpy.context.view_layer.objects.active = objects[0]
        if len(objects) > 1:
            bpy.ops.object.join()
        joined = bpy.context.view_layer.objects.active
        joined.name = "LOGO_" + key.capitalize()
        groups.append(joined)

    # Bake world transforms into vertices.
    for obj in groups:
        matrix = obj.matrix_world.copy()
        for vertex in obj.data.vertices:
            vertex.co = matrix @ vertex.co
        obj.matrix_world = Matrix.Identity(4)

    # Global normalisation.
    low = Vector((1e9, 1e9, 1e9))
    high = Vector((-1e9, -1e9, -1e9))
    for obj in groups:
        for vertex in obj.data.vertices:
            for i in range(3):
                low[i] = min(low[i], vertex.co[i])
                high[i] = max(high[i], vertex.co[i])
    center = (low + high) * 0.5
    size = high - low
    target_width = 12.0
    scale = target_width / max(size.x, 1e-6)

    for obj in groups:
        group_low = Vector((1e9, 1e9, 1e9))
        group_high = Vector((-1e9, -1e9, -1e9))
        for vertex in obj.data.vertices:
            for i in range(3):
                group_low[i] = min(group_low[i], vertex.co[i])
                group_high[i] = max(group_high[i], vertex.co[i])
        group_center = (group_low + group_high) * 0.5
        for vertex in obj.data.vertices:
            vertex.co = (vertex.co - group_center) * scale
        obj.location = (group_center - center) * scale
        obj.rotation_euler = (0, 0, 0)
        obj.scale = (1, 1, 1)

    # Subtle bevel shading on the joined meshes.
    for obj in groups:
        bevel = obj.modifiers.new("Bevel", "BEVEL")
        bevel.width = 0.012
        bevel.segments = 2
        bevel.limit_method = "ANGLE"
        bevel.angle_limit = math.radians(40)
        if hasattr(obj.data, "use_auto_smooth"):
            obj.data.use_auto_smooth = True
        for polygon in obj.data.polygons:
            polygon.use_smooth = True

    return groups, materials


def setup_world(scene, identity):
    world = bpy.data.worlds.new("W_Identity")
    world.use_nodes = True
    background = world.node_tree.nodes["Background"]
    if identity == "rk":
        background.inputs[0].default_value = (0.004, 0.010, 0.016, 1)
        background.inputs[1].default_value = 0.35
    else:
        background.inputs[0].default_value = (0.006, 0.008, 0.010, 1)
        background.inputs[1].default_value = 0.3
    scene.world = world

    # Backdrop plane with a vertical gradient and a soft central glow.
    bpy.ops.mesh.primitive_plane_add(size=1, location=(0, 0, -1.6))
    plane = bpy.context.active_object
    plane.name = "BACKDROP"
    plane.scale = (34, 22, 1)

    material = bpy.data.materials.new("MAT_Backdrop")
    material.use_nodes = True
    nodes = material.node_tree.nodes
    links = material.node_tree.links
    for node in list(nodes):
        nodes.remove(node)
    output = nodes.new("ShaderNodeOutputMaterial")
    principled = nodes.new("ShaderNodeBsdfPrincipled")
    principled.inputs["Roughness"].default_value = 0.72
    principled.inputs["Metallic"].default_value = 0.0
    tex = nodes.new("ShaderNodeTexCoord")
    sep = nodes.new("ShaderNodeSeparateXYZ")
    ramp = nodes.new("ShaderNodeValToRGB")
    links.new(tex.outputs["Object"], sep.inputs["Vector"])
    links.new(sep.outputs["Y"], ramp.inputs["Fac"])
    if identity == "rk":
        ramp.color_ramp.elements[0].color = (0.004, 0.010, 0.016, 1)
        ramp.color_ramp.elements[1].color = (0.035, 0.070, 0.090, 1)
    else:
        ramp.color_ramp.elements[0].color = (0.004, 0.005, 0.007, 1)
        ramp.color_ramp.elements[1].color = (0.030, 0.038, 0.045, 1)
    ramp.color_ramp.elements[0].position = 0.15
    ramp.color_ramp.elements[1].position = 0.92
    links.new(ramp.outputs["Color"], principled.inputs["Base Color"])
    links.new(principled.outputs["BSDF"], output.inputs["Surface"])
    plane.data.materials.append(material)

    glow = bpy.data.lights.new("LGT_BackdropGlow", "POINT")
    glow.energy = 900
    glow.color = (0.95, 0.66, 0.30) if identity == "rk" else (0.25, 0.70, 0.85)
    glow.shadow_soft_size = 3.0
    glow_object = bpy.data.objects.new("LGT_BackdropGlow", glow)
    glow_object.location = (0, 0, -0.9)
    scene.collection.objects.link(glow_object)


def setup_lights(scene, identity):
    key_data = bpy.data.lights.new("LGT_Key", "AREA")
    key_data.energy = 1200
    key_data.size = 5.0
    key_data.color = (1.0, 0.90, 0.76) if identity == "rk" else (1.0, 0.72, 0.55)
    key = bpy.data.objects.new("LGT_Key", key_data)
    key.location = (-5.0, 4.5, 8.0)
    key.rotation_euler = (math.radians(32), 0, math.radians(-28))
    scene.collection.objects.link(key)

    rim_data = bpy.data.lights.new("LGT_Rim", "AREA")
    rim_data.energy = 900
    rim_data.size = 4.0
    rim_data.color = (0.55, 0.80, 0.95) if identity == "rk" else (1.0, 0.38, 0.12)
    rim = bpy.data.objects.new("LGT_Rim", rim_data)
    rim.location = (6.0, -3.0, 5.0)
    rim.rotation_euler = (math.radians(62), 0, math.radians(64))
    scene.collection.objects.link(rim)

    fill_data = bpy.data.lights.new("LGT_Fill", "AREA")
    fill_data.energy = 260
    fill_data.size = 8.0
    fill_data.color = (0.85, 0.90, 1.0)
    fill = bpy.data.objects.new("LGT_Fill", fill_data)
    fill.location = (0, -4.0, 9.0)
    fill.rotation_euler = (math.radians(72), 0, 0)
    scene.collection.objects.link(fill)
    return key


def setup_camera(scene):
    camera_data = bpy.data.cameras.new("CAM_Identity")
    camera_data.type = "ORTHO"
    camera_data.ortho_scale = 14.6
    camera = bpy.data.objects.new("CAM_Identity", camera_data)
    camera.location = (0, 0, 18)
    camera.rotation_euler = (0, 0, 0)
    scene.collection.objects.link(camera)
    scene.camera = camera
    return camera


def animate(scene, groups, materials, key, camera, frames):
    mark = next((g for g in groups if g.name == "LOGO_Mark"), None)
    word = next((g for g in groups if g.name == "LOGO_Word"), None)
    accent = next((g for g in groups if g.name == "LOGO_Accent"), None)

    def key_loc(obj, frame, value):
        obj.location = value
        obj.keyframe_insert("location", frame=frame)

    def key_scale(obj, frame, value):
        obj.scale = (value, value, value)
        obj.keyframe_insert("scale", frame=frame)

    if mark:
        rest = mark.location.copy()
        key_scale(mark, 1, 0.001)
        key_scale(mark, 16, 0.001)
        key_scale(mark, 38, 1.035)
        key_scale(mark, 50, 1.0)
        mark.rotation_euler = (0, 0, math.radians(-7))
        mark.keyframe_insert("rotation_euler", frame=16)
        mark.rotation_euler = (0, 0, math.radians(1.2))
        mark.keyframe_insert("rotation_euler", frame=38)
        mark.rotation_euler = (0, 0, 0)
        mark.keyframe_insert("rotation_euler", frame=50)
        key_loc(mark, 16, rest + Vector((0, 0, -0.5)))
        key_loc(mark, 38, rest + Vector((0, 0, 0.06)))
        key_loc(mark, 50, rest)

    if word:
        rest = word.location.copy()
        key_scale(word, 1, 0.001)
        key_scale(word, 26, 0.001)
        key_scale(word, 52, 1.012)
        key_scale(word, 62, 1.0)
        key_loc(word, 26, rest + Vector((1.4, 0, 0)))
        key_loc(word, 52, rest + Vector((0, 0, 0)))
        key_loc(word, 62, rest)

    if accent:
        rest = accent.location.copy()
        key_scale(accent, 1, 0.001)
        key_scale(accent, 46, 0.001)
        key_scale(accent, 58, 1.12)
        key_scale(accent, 70, 1.0)
        key_scale(accent, 86, 1.06)
        key_scale(accent, 98, 1.0)
        key_loc(accent, 46, rest)
        key_loc(accent, 58, rest)

    # Light sweep across the metal.
    key.location = (-7.0, 5.0, 8.0)
    key.keyframe_insert("location", frame=1)
    key.location = (5.0, 2.5, 8.0)
    key.keyframe_insert("location", frame=70)
    key.location = (7.0, 4.0, 8.0)
    key.keyframe_insert("location", frame=frames)

    # Camera push.
    camera.data.ortho_scale = 14.9
    camera.data.keyframe_insert("ortho_scale", frame=1)
    camera.data.ortho_scale = 14.45
    camera.data.keyframe_insert("ortho_scale", frame=70)
    camera.data.ortho_scale = 14.6
    camera.data.keyframe_insert("ortho_scale", frame=frames)
    camera.location.z = 18.6
    camera.keyframe_insert("location", frame=1)
    camera.location.z = 17.8
    camera.keyframe_insert("location", frame=frames)

    # Fade in and out through exposure, so the backdrop fades too.
    scene.view_settings.exposure = -7.0
    scene.view_settings.keyframe_insert("exposure", frame=1)
    scene.view_settings.exposure = 0.0
    scene.view_settings.keyframe_insert("exposure", frame=18)
    scene.view_settings.exposure = 0.0
    scene.view_settings.keyframe_insert("exposure", frame=frames - 18)
    scene.view_settings.exposure = -7.0
    scene.view_settings.keyframe_insert("exposure", frame=frames)

    # Emission pulse on the accent material.
    for material in materials.values():
        principled = next((n for n in material.node_tree.nodes
                           if n.type == "BSDF_PRINCIPLED"), None)
        if principled is None:
            continue
        strength = principled.inputs["Emission Strength"]
        if material.name in ("MAT_RK_Gold", "MAT_NX_Orange", "MAT_NX_Cyan"):
            strength.default_value = 0.0
            strength.keyframe_insert("default_value", frame=1)
            strength.default_value = 0.35
            strength.keyframe_insert("default_value", frame=58)
            strength.default_value = 0.12
            strength.keyframe_insert("default_value", frame=80)
            strength.default_value = 0.0
            strength.keyframe_insert("default_value", frame=110)


def setup_compositor(scene, identity):
    scene.use_nodes = True
    tree = scene.node_tree
    for node in list(tree.nodes):
        tree.nodes.remove(node)
    layers = tree.nodes.new("CompositorNodeRLayers")
    glare = tree.nodes.new("CompositorNodeGlare")
    glare.glare_type = "FOG_GLOW"
    glare.quality = "HIGH"
    glare.threshold = 0.75
    glare.size = 7
    glare.mix = -0.72
    composite = tree.nodes.new("CompositorNodeComposite")
    tree.links.new(layers.outputs["Image"], glare.inputs["Image"])
    tree.links.new(glare.outputs["Image"], composite.inputs["Image"])


def render_still(scene, path, width=3840, height=2160):
    scene.render.resolution_x = width
    scene.render.resolution_y = height
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGB"
    scene.render.filepath = path
    scene.frame_set(64)
    bpy.ops.render.render(write_still=True)
    log("still -> " + path)


def encode_mp4(frames_dir, mp4_path, fps, frames):
    encode = bpy.data.scenes.new("ENCODE")
    encode.render.resolution_x = 1920
    encode.render.resolution_y = 1080
    encode.render.resolution_percentage = 100
    encode.render.fps = fps
    encode.frame_start = 1
    encode.frame_end = frames
    encode.render.image_settings.file_format = "FFMPEG"
    encode.render.ffmpeg.format = "MPEG4"
    encode.render.ffmpeg.codec = "H264"
    encode.render.ffmpeg.constant_rate_factor = "HIGH"
    encode.render.ffmpeg.ffmpeg_preset = "GOOD"
    encode.render.ffmpeg.audio_codec = "NONE"
    encode.render.filepath = mp4_path

    sequence = encode.sequence_editor_create()
    strip = sequence.sequences.new_image(
        "IDENTITY_FRAMES",
        os.path.join(frames_dir, "0001.png"),
        channel=1, frame_start=1)
    for index in range(2, frames + 1):
        strip.elements.append("%04d.png" % index)
    strip.frame_final_duration = frames
    bpy.context.window.scene = encode
    bpy.ops.render.render(animation=True, scene=encode.name)
    log("mp4 -> " + mp4_path)


def main():
    args = parse_args()
    groups, materials = import_and_build(args)
    scene = bpy.context.scene
    setup_world(scene, args.identity)
    key = setup_lights(scene, args.identity)
    camera = setup_camera(scene)
    animate(scene, groups, materials, key, camera, args.frames_count)
    setup_compositor(scene, args.identity)

    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 1920
    scene.render.resolution_y = 1080
    scene.render.resolution_percentage = 100
    scene.render.fps = args.fps
    scene.frame_start = 1
    scene.frame_end = args.frames_count
    scene.render.film_transparent = False
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGB"
    scene.eevee.taa_render_samples = 24
    scene.view_settings.look = "AgX - Medium High Contrast"

    os.makedirs(os.path.dirname(os.path.abspath(args.out_blend)), exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath(args.out_blend))
    log("blend -> " + args.out_blend)

    os.makedirs(args.frames, exist_ok=True)
    for name in os.listdir(args.frames):
        if name.endswith(".png"):
            os.remove(os.path.join(args.frames, name))
    scene.render.filepath = os.path.join(args.frames, "")
    bpy.ops.render.render(animation=True)
    log("frames rendered")

    os.makedirs(os.path.dirname(os.path.abspath(args.mp4)), exist_ok=True)
    encode_mp4(args.frames, os.path.abspath(args.mp4), args.fps, args.frames_count)

    bpy.context.window.scene = scene
    os.makedirs(os.path.dirname(os.path.abspath(args.still)), exist_ok=True)
    render_still(scene, os.path.abspath(args.still))

    # GIF preview from the rendered frames.
    try:
        from PIL import Image
        gif_path = os.path.splitext(os.path.abspath(args.mp4))[0] + "_preview.gif"
        images = []
        for index in range(1, args.frames_count + 1):
            frame = os.path.join(args.frames, "%04d.png" % index)
            if os.path.exists(frame):
                images.append(Image.open(frame).convert("RGB").resize((640, 360), Image.LANCZOS))
        if images:
            images[0].save(gif_path, save_all=True, append_images=images[1:],
                           duration=int(1000 / args.fps), loop=0, optimize=True)
            log("gif -> " + gif_path)
    except Exception as error:
        log("gif skipped: " + str(error))

    log("done")


if __name__ == "__main__":
    main()
