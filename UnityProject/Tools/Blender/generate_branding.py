"""
LAST SIGNAL - original brand identity generator.

Builds the game's title logo and icon glyph from scratch in Blender so every
pixel is project-owned artwork. Nothing here touches the RK VANTAGE or NEXUS
FORGE marks; those are separate owner-supplied studio assets.

Renders (transparent PNG, composited later by compose_branding.py):
    Logos/Game_LastSignal/Exports/LAST_SIGNAL_Logo_Transparent.png     3840 x 1920
    Logos/Game_LastSignal/Exports/LAST_SIGNAL_Glyph_Transparent.png    2048 x 2048
    Logos/Game_LastSignal/Source/LAST_SIGNAL_Branding.blend

Run headless:
    Blender --background --python generate_branding.py
"""

import math
import os
import sys

import bpy
import bmesh
from mathutils import Vector

REPO_ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
LOGOS = os.path.join(REPO_ROOT, "Logos")
SOURCE = os.path.join(LOGOS, "Game_LastSignal", "Source")
EXPORTS = os.path.join(LOGOS, "Game_LastSignal", "Exports")

FONT_CANDIDATES = [
    os.path.join(REPO_ROOT, "Logos", "Fonts", "LastSignalDisplay-Bold.ttf"),
]

INK = (0.020, 0.030, 0.038, 1.0)
SIGNAL = (0.22, 0.82, 1.00, 1.0)
EMBER = (1.00, 0.40, 0.14, 1.0)
MIST = (0.70, 0.82, 0.88, 1.0)


def log(message):
    print("[BRANDING] " + message)
    sys.stdout.flush()


def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.device = "CPU"
    scene.cycles.seed = 7
    scene.cycles.use_denoising = True
    try:
        scene.cycles.denoiser = "OPENIMAGEDENOISE"
    except TypeError:
        pass
    scene.render.film_transparent = True
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGBA"
    scene.render.image_settings.color_depth = "8"
    scene.view_settings.view_transform = "AgX"
    scene.view_settings.look = "AgX - Medium High Contrast"
    return scene


def new_collection(name):
    coll = bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(coll)
    return coll


def principled(name, base, metallic=0.0, roughness=0.4, emission=None, strength=0.0):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = base
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    if emission is not None:
        bsdf.inputs["Emission Color"].default_value = emission
        bsdf.inputs["Emission Strength"].default_value = strength
    return mat


# ------------------------------------------------------------ emblem geometry

def annular_sector(name, r_in, r_out, a0, a1, segments, mat, depth=0.035):
    """Flat ring segment in the XZ plane, extruded along Y."""
    mesh = bpy.data.meshes.new(name)
    obj = bpy.data.objects.new(name, mesh)
    bm = bmesh.new()

    rings = []
    for i in range(segments + 1):
        t = a0 + (a1 - a0) * (i / segments)
        c, s = math.cos(t), math.sin(t)
        outer = bm.verts.new((r_out * c, -depth * 0.5, r_out * s))
        inner = bm.verts.new((r_in * c, -depth * 0.5, r_in * s))
        rings.append((outer, inner))

    for i in range(segments):
        o0, i0 = rings[i]
        o1, i1 = rings[i + 1]
        bm.faces.new((i0, o0, o1, i1))

    bmesh.ops.solidify(bm, geom=bm.faces[:], thickness=depth)
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(mat)
    return obj


def disc(name, radius, mat, depth=0.05, location=(0.0, 0.0, 0.0), vertices=48):
    bpy.ops.mesh.primitive_cylinder_add(
        vertices=vertices, radius=radius, depth=depth,
        location=location, rotation=(math.radians(90), 0, 0))
    obj = bpy.context.active_object
    obj.name = name
    obj.data.materials.append(mat)
    return obj


def centre_x(objects):
    """Shift a group so its combined X bounds are centred on the origin."""
    bpy.context.view_layer.update()
    low = min((obj.matrix_world @ Vector(c)).x for obj in objects for c in obj.bound_box)
    high = max((obj.matrix_world @ Vector(c)).x for obj in objects for c in obj.bound_box)
    shift = -(low + high) * 0.5
    for obj in objects:
        obj.location.x += shift


def build_emblem(coll, scale=1.0, z=0.0, y=0.0, mat_signal=None, mat_ember=None):
    """Concentric signal arcs, the outer one broken, anchored on an ember dot."""
    parts = []
    arcs = [
        (0.150, 0.218, -50, 50),
        (0.305, 0.373, -50, 50),
        (0.460, 0.528, -62, -20),
        (0.460, 0.528, 18, 62),
    ]
    for idx, (ri, ro, a0, a1) in enumerate(arcs):
        seg = max(8, int((a1 - a0) / 3))
        parts.append(annular_sector(
            "EMBLEM_Arc_%d" % idx, ri * scale, ro * scale,
            math.radians(a0), math.radians(a1), seg, mat_signal,
            depth=0.03 * scale))
    parts.append(disc("EMBLEM_Dot", 0.060 * scale, mat_ember,
                      depth=0.06 * scale, location=(0.0, 0.0, 0.0)))
    for part in parts:
        part.location.z += z
        part.location.y += y
        coll.objects.link(part)
    centre_x(parts)
    return parts


# ------------------------------------------------------------------- wordmark

def load_font():
    for path in FONT_CANDIDATES:
        if os.path.exists(path):
            try:
                return bpy.data.fonts.load(path), path
            except RuntimeError:
                continue
    return None, None


def make_text(name, body, size, coll, mat, extrude=0.05, tracking=1.10):
    curve = bpy.data.curves.new(name, "FONT")
    curve.body = body
    curve.size = size
    curve.align_x = "CENTER"
    curve.align_y = "CENTER"
    curve.extrude = extrude
    curve.bevel_depth = 0.005
    curve.bevel_resolution = 2
    curve.space_character = tracking
    curve.resolution_u = 5
    font, path = load_font()
    if font is not None:
        curve.font = font
        if font.packed_file is None:
            font.pack()
        log("wordmark font (packed): " + path)
    obj = bpy.data.objects.new(name, curve)
    coll.objects.link(obj)
    obj.data.materials.append(mat)
    # Text curves are authored in the XY plane; stand the mark up to face -Y.
    obj.rotation_euler = (math.radians(90.0), 0.0, 0.0)
    return obj


def box(name, sx, sy, sz, mat, location=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=location)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = (sx, sy, sz)
    obj.data.materials.append(mat)
    return obj


# -------------------------------------------------------------------- lighting

def setup_lights(coll, energy_scale=1.0):
    def area(name, loc, rot, energy, color, size):
        data = bpy.data.lights.new(name, "AREA")
        data.energy = energy * energy_scale
        data.color = color
        data.shape = "DISK"
        data.size = size
        obj = bpy.data.objects.new(name, data)
        obj.location = loc
        obj.rotation_euler = rot
        coll.objects.link(obj)
        return obj

    area("LIGHT_Key", (-3.4, -4.2, 4.6),
         (math.radians(52), 0, math.radians(-36)), 1400, (0.80, 0.92, 1.0), 4.0)
    area("LIGHT_Rim", (4.2, -1.6, 1.4),
         (math.radians(82), 0, math.radians(74)), 1100, (0.30, 0.85, 1.0), 2.6)
    area("LIGHT_Ember", (-3.0, -2.4, -1.4),
         (math.radians(104), 0, math.radians(-52)), 420, (1.0, 0.45, 0.18), 3.0)


def add_camera(coll, ortho_scale, location, look_at):
    data = bpy.data.cameras.new("CAM_Brand")
    data.type = "ORTHO"
    data.ortho_scale = ortho_scale
    obj = bpy.data.objects.new("CAM_Brand", data)
    obj.location = location
    coll.objects.link(obj)
    obj.rotation_euler = (Vector(look_at) - Vector(location)).to_track_quat("-Z", "Y").to_euler()
    bpy.context.scene.camera = obj
    return obj


def render_to(path, width, height, samples):
    scene = bpy.context.scene
    scene.render.resolution_x = width
    scene.render.resolution_y = height
    scene.render.resolution_percentage = 100
    scene.render.film_transparent = True
    scene.cycles.samples = samples
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    log("wrote " + path)


# ----------------------------------------------------------------------- main

def main():
    for folder in (SOURCE, EXPORTS):
        os.makedirs(folder, exist_ok=True)

    reset_scene()

    mat_face = principled("MAT_LogoFace", (0.46, 0.50, 0.55, 1.0),
                          metallic=0.92, roughness=0.20)
    mat_signal = principled("MAT_LogoSignal", SIGNAL, roughness=0.28,
                            emission=SIGNAL, strength=2.6)
    mat_ember = principled("MAT_LogoEmber", EMBER, roughness=0.28,
                           emission=EMBER, strength=4.0)
    mat_mist = principled("MAT_LogoMist", MIST, roughness=0.5,
                          emission=MIST, strength=0.7)

    logo_coll = new_collection("BRAND_Logo")
    light_coll = new_collection("BRAND_Lights")

    build_emblem(logo_coll, scale=0.94, z=0.72,
                 mat_signal=mat_signal, mat_ember=mat_ember)

    word = make_text("WORDMARK", "LAST SIGNAL", 0.52, logo_coll, mat_face,
                     extrude=0.050, tracking=1.02)
    word.location = (0.0, 0.0, -0.52)

    rule = box("RULE", 3.70, 0.04, 0.013, mat_mist, location=(0.0, 0, -0.96))
    logo_coll.objects.link(rule)
    tick = box("RULE_TICK", 0.18, 0.04, 0.028, mat_ember, location=(1.98, 0, -0.96))
    logo_coll.objects.link(tick)

    setup_lights(light_coll)
    world = bpy.data.worlds.new("W_Brand")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.004, 0.006, 0.008, 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 1.0
    bpy.context.scene.world = world

    add_camera(bpy.context.scene.collection, 5.1, (0, -12, 0.08), (0, 0, 0.14))
    render_to(os.path.join(EXPORTS, "LAST_SIGNAL_Logo_Transparent.png"),
              3840, 1920, 48)

    # Glyph-only render for the application icon compositor.
    word.hide_render = True
    rule.hide_render = True
    tick.hide_render = True
    for obj in bpy.context.scene.objects:
        if obj.type == "CAMERA":
            obj.data.ortho_scale = 1.30
            obj.location = (0.0, -12.0, 0.72)
            obj.rotation_euler = (math.radians(90), 0, 0)
    render_to(os.path.join(EXPORTS, "LAST_SIGNAL_Glyph_Transparent.png"),
              2048, 2048, 48)

    blend_path = os.path.join(SOURCE, "LAST_SIGNAL_Branding.blend")
    bpy.ops.wm.save_as_mainfile(filepath=blend_path)
    log("saved " + blend_path)
    log("done")


if __name__ == "__main__":
    main()
