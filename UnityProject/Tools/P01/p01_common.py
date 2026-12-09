#!/usr/bin/env python3
"""Shared helpers for the P01 Rowan generator.

Original, project-owned procedural character work. No scanned or downloaded
likeness is used. Blender 4.5 LTS, metric scale in metres, Z up, -Y forward.
"""

from __future__ import annotations

import math
import random
from pathlib import Path

import bpy
from mathutils import Vector

ROOT = Path("/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
BLEND_DIR = ROOT / "Assets_Custom/Blender/Phase5/Character"
FBX_DIR = ROOT / "Assets_Custom/Exports/Phase5/Character"
EVIDENCE = ROOT / "Documentation/04_Audit/Evidence/P01/character"
TEX = ROOT / "UnityProject/Assets/_Project/Art/Textures/P01/Character"
P01_REGISTER = ROOT / "Assets_Custom/Exports/P01_CHARACTER_REGISTER.json"
P01_VALIDATION = ROOT / "Assets_Custom/Exports/P01_CHARACTER_VALIDATION.txt"
UV_LAYOUT = ROOT / "Assets_Custom/Exports/P01_UV_LAYOUT.json"

NAME = "CHR_Rowan_Phase5"
FPS = 30
HEIGHT = 1.72

HEAD_RECT = {
    "head": (0.02, 0.30, 0.98, 0.98),
    "eye_L": (0.02, 0.02, 0.22, 0.27),
    "eye_R": (0.23, 0.02, 0.43, 0.27),
    "ear": (0.45, 0.02, 0.60, 0.27),
    "lip": (0.62, 0.02, 0.80, 0.16),
    "brow": (0.62, 0.17, 0.80, 0.27),
    "detail": (0.82, 0.02, 0.98, 0.27),
}
BODY_RECT = {
    "skin": (0.00, 0.28, 1.00, 1.00),
    "nail": (0.00, 0.02, 0.12, 0.16),
    "hand": (0.13, 0.02, 0.55, 0.16),
    "neck": (0.56, 0.02, 0.78, 0.16),
    "scar": (0.79, 0.02, 0.90, 0.16),
    "detail": (0.91, 0.02, 1.00, 0.16),
}
GEAR_RECT = {
    "shirt": (0.00, 0.50, 0.50, 1.00),
    "trousers": (0.50, 0.50, 1.00, 1.00),
    "boots": (0.00, 0.28, 0.35, 0.48),
    "sole": (0.35, 0.28, 0.50, 0.48),
    "pack": (0.50, 0.28, 0.80, 0.48),
    "straps": (0.80, 0.28, 1.00, 0.48),
    "metal": (0.00, 0.00, 0.20, 0.26),
    "screen": (0.20, 0.00, 0.30, 0.12),
    "brace": (0.30, 0.00, 0.50, 0.12),
    "buckle": (0.50, 0.00, 0.60, 0.12),
    "collar": (0.60, 0.00, 0.80, 0.12),
    "pocket": (0.80, 0.00, 1.00, 0.12),
}
HAIR_RECT = {"hair": (0.0, 0.0, 1.0, 1.0)}


# --------------------------------------------------------------------- scene
def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 900
    scene.render.resolution_y = 900
    scene.render.fps = FPS
    scene.view_settings.view_transform = "AgX"
    scene.view_settings.look = "AgX - Medium High Contrast"


def load_image(path: Path, non_color=False):
    if not path.exists():
        return None
    image = bpy.data.images.load(str(path), check_existing=True)
    if non_color:
        image.colorspace_settings.name = "Non-Color"
    return image


# ----------------------------------------------------------------- materials
def make_pbr_material(name, stem, roughness=0.6, metallic=0.0,
                      normal_strength=1.0, hair=False, subsurface=0.0,
                      subsurface_color=(0.55, 0.30, 0.20, 1.0)):
    """PBR material for one material family.

    `subsurface` adds Principled subsurface scattering for skin (Blender
    units: weight 0..1). Used by the D17 hero-art improvement pass for the
    skin-bearing families (body, head) so the hero reads with translucency
    rather than flat dielectric response. Hair keeps its sheen-only response.
    """
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    mat.diffuse_color = (0.6, 0.45, 0.35, 1.0)
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    if subsurface > 0.0:
        if "Subsurface Weight" in bsdf.inputs:
            bsdf.inputs["Subsurface Weight"].default_value = subsurface
        if "Subsurface IOR" in bsdf.inputs:
            bsdf.inputs["Subsurface IOR"].default_value = 1.45
        if "Subsurface Radius" in bsdf.inputs:
            bsdf.inputs["Subsurface Radius"].default_value = (1.0, 0.35, 0.2)
        if "Subsurface Color" in bsdf.inputs:
            bsdf.inputs["Subsurface Color"].default_value = subsurface_color
    if hair:
        # Blender-side approximation of the shared Unity hair shader.
        for key in ("Sheen Weight", "Sheen Roughness", "Coat Weight"):
            if key in bsdf.inputs:
                bsdf.inputs[key].default_value = 0.10 if "Sheen" in key else 0.04
        if "Anisotropic IOR Level" in bsdf.inputs:
            bsdf.inputs["Anisotropic IOR Level"].default_value = 0.25
    albedo = load_image(TEX / f"{stem}_Albedo.png")
    if albedo:
        tex = nodes.new("ShaderNodeTexImage")
        tex.image = albedo
        tex.location = (-620, 260)
        tex.extension = "EXTEND"
        links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
    normal = load_image(TEX / f"{stem}_Normal.png", non_color=True)
    if normal:
        tex = nodes.new("ShaderNodeTexImage")
        tex.image = normal
        tex.location = (-620, -20)
        tex.extension = "EXTEND"
        nrm = nodes.new("ShaderNodeNormalMap")
        nrm.location = (-300, -20)
        nrm.inputs["Strength"].default_value = normal_strength
        links.new(tex.outputs["Color"], nrm.inputs["Color"])
        links.new(nrm.outputs["Normal"], bsdf.inputs["Normal"])
    rough = load_image(TEX / f"{stem}_Roughness.png", non_color=True)
    if rough:
        tex = nodes.new("ShaderNodeTexImage")
        tex.image = rough
        tex.location = (-620, -300)
        tex.extension = "EXTEND"
        tex.image.colorspace_settings.name = "Non-Color"
        links.new(tex.outputs["Color"], bsdf.inputs["Roughness"])
    return mat


# ------------------------------------------------------------------- meshes
def mesh_object(name, verts, faces, mat, uvs=None, smooth=True):
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(mat)
    if uvs:
        layer = mesh.uv_layers.new(name="UVMap")
        for poly in mesh.polygons:
            for li in poly.loop_indices:
                layer.data[li].uv = uvs[mesh.loops[li].vertex_index]
    if smooth:
        for poly in mesh.polygons:
            poly.use_smooth = True
    return obj


def uv_in_rect(uvs, rect):
    u0, v0, u1, v1 = rect
    return [(u0 + u * (u1 - u0), v0 + v * (v1 - v0)) for u, v in uvs]


def create_part(name, verts, faces, uvs, mat, rect=None, smooth=True):
    if rect is not None and uvs is not None:
        uvs = uv_in_rect(uvs, rect)
    return mesh_object(name, verts, faces, mat, uvs, smooth)


def add_vertex_group(obj, name, weight=1.0):
    group = obj.vertex_groups.get(name) or obj.vertex_groups.new(name=name)
    group.add(list(range(len(obj.data.vertices))), weight, "REPLACE")


def join_objects(objs, name):
    if not objs:
        raise ValueError("join_objects: empty list for " + name)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    result = bpy.context.view_layer.objects.active
    result.name = name
    result.data.name = name + "_Mesh"
    bpy.ops.object.select_all(action="DESELECT")
    return result


# -------------------------------------------------------------- primitives
def _basis(points, i):
    if i == 0:
        d = Vector(points[1]) - Vector(points[0])
    elif i == len(points) - 1:
        d = Vector(points[-1]) - Vector(points[-2])
    else:
        d = Vector(points[i + 1]) - Vector(points[i - 1])
    if d.length < 1e-9:
        d = Vector((0, 0, -1))
    d.normalize()
    ref = Vector((0, 0, 1)) if abs(d.z) < 0.92 else Vector((0, 1, 0))
    side = d.cross(ref).normalized()
    up = d.cross(side).normalized()
    return side, up


def tube_mesh(points, radii_x, radii_y, sides, front=None, back=None):
    """Closed tube along a polyline with seam-duplicated UVs."""
    points = [Vector(p) for p in points]
    n = len(points)
    verts, uvs = [], []
    for i, p in enumerate(points):
        side, up = _basis(points, i)
        for k in range(sides + 1):
            a = math.tau * k / sides
            rx = radii_x[i]
            ry = radii_y[i]
            offset = side * (math.cos(a) * rx) + up * (math.sin(a) * ry)
            if front is not None and front[i] > 0 and math.sin(a) > 0:
                offset += up * (front[i] * (math.sin(a) ** 2))
            if back is not None and back[i] > 0 and math.sin(a) < 0:
                offset -= up * (back[i] * (math.sin(a) ** 2))
            verts.append(tuple(p + offset))
            uvs.append((k / sides, i / (n - 1)))
    faces = []
    for i in range(n - 1):
        for k in range(sides):
            a = i * (sides + 1) + k
            b = i * (sides + 1) + k + 1
            c = (i + 1) * (sides + 1) + k + 1
            d = (i + 1) * (sides + 1) + k
            faces.append((a, b, c, d))
    # Caps with a centre vertex.
    base = len(verts)
    verts.append(tuple(points[0]))
    uvs.append((0.5, 0.0))
    for k in range(sides):
        faces.append((base, k + 1, k))
    base2 = len(verts)
    verts.append(tuple(points[-1]))
    uvs.append((0.5, 1.0))
    ring = (n - 1) * (sides + 1)
    for k in range(sides):
        faces.append((base2, ring + k, ring + k + 1))
    return verts, faces, uvs


def ribbon_mesh(points, widths, thicknesses, normals=None,
                normal_hint=(0, -1, 0)):
    """Flat tapered card/strip along a polyline.

    widths are measured across the card, thicknesses along the surface normal.
    Used for brows, lips and hair cards so they read as flat forms rather than
    round tubes.
    """
    points = [Vector(p) for p in points]
    n = len(points)
    hint = Vector(normal_hint).normalized()
    verts, uvs = [], []
    for i, p in enumerate(points):
        if i == 0:
            tangent = points[1] - points[0]
        elif i == n - 1:
            tangent = points[-1] - points[-2]
        else:
            tangent = points[i + 1] - points[i - 1]
        if tangent.length < 1e-9:
            tangent = Vector((1, 0, 0))
        tangent.normalize()
        normal = Vector(normals[i]).normalized() if normals else hint
        side = tangent.cross(normal)
        if side.length < 1e-9:
            side = tangent.cross(Vector((0, 0, 1)))
        side.normalize()
        w = widths[i]
        t = thicknesses[i]
        ring = (
            p + side * w + normal * t,
            p - side * w + normal * t,
            p - side * w - normal * t,
            p + side * w - normal * t,
        )
        for v in ring:
            verts.append(tuple(v))
        uvs.extend(((0.0, i / (n - 1)), (1.0, i / (n - 1)),
                    (1.0, i / (n - 1)), (0.0, i / (n - 1))))
    faces = []
    for i in range(n - 1):
        a = i * 4
        b = (i + 1) * 4
        faces.append((a + 0, a + 1, b + 1, b + 0))
        faces.append((a + 3, a + 2, b + 2, b + 3))
        faces.append((a + 0, a + 3, b + 3, b + 0))
        faces.append((a + 1, a + 2, b + 2, b + 1))
    # End caps.
    faces.append((0, 3, 2, 1))
    last = (n - 1) * 4
    faces.append((last + 0, last + 1, last + 2, last + 3))
    return verts, faces, uvs


def loft_mesh(rings, sides):
    """rings: list of dict(center, rx, ry, front, back)."""
    points = [r["center"] for r in rings]
    rx = [r["rx"] for r in rings]
    ry = [r["ry"] for r in rings]
    front = [r.get("front", 0.0) for r in rings]
    back = [r.get("back", 0.0) for r in rings]
    return tube_mesh(points, rx, ry, sides, front, back)


def ellipsoid_mesh(center, radii, segments, rings, rot=None):
    """Z-up UV sphere with seam duplication and pole vertices."""
    cx, cy, cz = center
    rx, ry, rz = radii
    verts, uvs = [], []
    # Top pole.
    top = Vector((0, 0, rz))
    bottom = Vector((0, 0, -rz))
    if rot is not None:
        top = rot @ top
        bottom = rot @ bottom
    verts.append((cx + top.x, cy + top.y, cz + top.z))
    uvs.append((0.5, 1.0))
    for r in range(1, rings):
        phi = math.pi * r / rings
        sp, cp = math.sin(phi), math.cos(phi)
        for s in range(segments + 1):
            theta = math.tau * s / segments
            p = Vector((sp * math.sin(theta) * rx,
                        -sp * math.cos(theta) * ry,
                        cp * rz))
            if rot is not None:
                p = rot @ p
            verts.append((cx + p.x, cy + p.y, cz + p.z))
            uvs.append((s / segments, 1.0 - r / rings))
    bottom_index = len(verts)
    verts.append((cx + bottom.x, cy + bottom.y, cz + bottom.z))
    uvs.append((0.5, 0.0))
    faces = []
    # Top fan.
    for s in range(segments):
        faces.append((0, 1 + s, 1 + s + 1))
    # Quads.
    for r in range(rings - 2):
        row = 1 + r * (segments + 1)
        nxt = row + (segments + 1)
        for s in range(segments):
            faces.append((row + s, nxt + s, nxt + s + 1, row + s + 1))
    # Bottom fan.
    row = 1 + (rings - 2) * (segments + 1)
    for s in range(segments):
        faces.append((bottom_index, row + s + 1, row + s))
    return verts, faces, uvs


def box_mesh(center, size, taper=1.0):
    cx, cy, cz = center
    sx, sy, sz = size
    verts = []
    for z in (-1, 1):
        t = taper if z > 0 else 1.0
        for y, x in ((-1, -1), (-1, 1), (1, 1), (1, -1)):
            verts.append((cx + x * sx * t, cy + y * sy * t, cz + z * sz))
    faces = [(0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1),
             (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)]
    uvs = [(0, 0), (1, 0), (1, 1), (0, 1),
           (0, 0), (1, 0), (1, 1), (0, 1)]
    return verts, faces, uvs


def strand_mesh(points, radii, sides=6):
    return tube_mesh(points, radii, radii, sides)


def smoothstep(a, b, x):
    t = max(0.0, min(1.0, (x - a) / (b - a))) if b != a else 0.0
    return t * t * (3.0 - 2.0 * t)


def gaussian(p, centre, sigma):
    dx = (p[0] - centre[0]) / sigma[0]
    dy = (p[1] - centre[1]) / sigma[1]
    dz = (p[2] - centre[2]) / sigma[2]
    return math.exp(-0.5 * (dx * dx + dy * dy + dz * dz))
