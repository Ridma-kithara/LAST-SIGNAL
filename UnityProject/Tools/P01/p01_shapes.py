#!/usr/bin/env python3
"""P01 Rowan facial blend shapes: 15 visemes + 25 expression controls.

The shapes are authored on the joined Head mesh (skin, eyes, lids, brows,
tongue) so a single SkinnedMeshRenderer carries all 40 shapes. Vertex groups
created by the mesh builder identify the eyes, lids, brows and tongue.
"""

from __future__ import annotations

import math

from mathutils import Matrix, Vector

from p01_common import gaussian

VISEMES = [
    "Sil", "PP", "FF", "TH", "DD", "kk", "CH", "SS", "nn", "RR",
    "aa", "E", "ih", "oh", "ou",
]
EXPRESSIONS = [
    "BlinkL", "BlinkR", "BrowDownL", "BrowDownR", "BrowUpL", "BrowUpR",
    "SquintL", "SquintR", "SmileL", "SmileR", "FrownL", "FrownR",
    "CheekRaiseL", "CheekRaiseR", "NoseSneerL", "NoseSneerR",
    "LipPucker", "LipFunnel", "JawOpen", "JawLeft", "JawRight",
    "TongueUp", "EyeLookUp", "EyeLookDown", "EyeLookSide",
]
SHAPE_NAMES = VISEMES + EXPRESSIONS


def _weights(obj, group_name):
    group = obj.vertex_groups.get(group_name)
    out = [0.0] * len(obj.data.vertices)
    if group is None:
        return out
    index = group.index
    for vertex in obj.data.vertices:
        for membership in vertex.groups:
            if membership.group == index:
                out[vertex.index] = membership.weight
                break
    return out


def _mouth(p):
    return gaussian(p, (0, -0.094, 1.541), (0.046, 0.024, 0.022))


def _jaw(p):
    if p[2] > 1.575:
        return 0.0
    down = min(1.0, max(0.0, (1.575 - p[2]) / 0.105))
    front = min(1.0, max(0.0, (0.030 - p[1]) / 0.090))
    return down * down * (0.35 + 0.65 * front)


def _brow(p, side):
    sx = 1 if side == "L" else -1
    return gaussian(p, (sx * 0.034, -0.083, 1.627), (0.046, 0.026, 0.020))


def _cheek(p, side):
    sx = 1 if side == "L" else -1
    return gaussian(p, (sx * 0.055, -0.080, 1.560), (0.042, 0.034, 0.034))


def _nose(p):
    return gaussian(p, (0, -0.100, 1.580), (0.028, 0.032, 0.040))


def _corner(p, side):
    sx = 1 if side == "L" else -1
    return gaussian(p, (sx * 0.035, -0.095, 1.536), (0.022, 0.022, 0.018))


def _rot_eye(p, side, axis, degrees):
    sx = 1 if side == "L" else -1
    centre = Vector((sx * 0.0315, -0.0735, 1.6045))
    rel = Vector(p) - centre
    rot = Matrix.Rotation(math.radians(degrees), 3, axis)
    return centre + rot @ rel - Vector(p)


def _build_functions(obj):
    lid_upper = {"L": _weights(obj, "LID_Upper_L"),
                 "R": _weights(obj, "LID_Upper_R")}
    lid_lower = {"L": _weights(obj, "LID_Lower_L"),
                 "R": _weights(obj, "LID_Lower_R")}
    brow_group = {"L": _weights(obj, "BROW_L"), "R": _weights(obj, "BROW_R")}
    eye_group = {"L": _weights(obj, "EYE_L"), "R": _weights(obj, "EYE_R")}
    tongue_group = _weights(obj, "TONGUE")

    def combine(p, mouth=0.0, jaw=0.0, dy=0.0, dz=0.0, dx=0.0,
                spread=0.0, round_lips=0.0, protrude=0.0):
        delta = Vector((0, 0, 0))
        m = _mouth(p)
        j = _jaw(p)
        delta.x += dx * m
        delta.y += dy * m
        delta.z += dz * m
        delta.y += protrude * m
        delta.x += (-p[0] * round_lips) * m
        delta.x += (p[0] * spread) * m
        delta.z += -0.010 * jaw * j
        delta.y += 0.003 * jaw * j
        return delta

    def shape(name):
        def fn(i, p, vg):
            d = Vector((0, 0, 0))
            if name == "Sil":
                d += combine(p, dy=0.0006)
            elif name == "PP":
                d += combine(p, dy=0.0045, dz=-0.0010)
            elif name == "FF":
                d += combine(p, dy=0.0050, dz=-0.0015, jaw=0.10)
            elif name == "TH":
                d += combine(p, dy=0.0015, dz=-0.0020, jaw=0.25)
            elif name == "DD":
                d += combine(p, dz=-0.0010, jaw=0.18)
                d += Vector((0, 0, 0.004)) * tongue_group[i]
            elif name == "kk":
                d += combine(p, dy=0.0010, jaw=0.32)
            elif name == "CH":
                d += combine(p, dy=0.0010, jaw=0.26, round_lips=0.18)
            elif name == "SS":
                d += combine(p, dy=0.0020, jaw=0.12, spread=0.22)
            elif name == "nn":
                d += combine(p, dy=0.0010, jaw=0.16)
            elif name == "RR":
                d += combine(p, dy=-0.0015, jaw=0.14, round_lips=0.16,
                             protrude=0.004)
            elif name == "aa":
                d += combine(p, jaw=1.0, dy=0.0020)
            elif name == "E":
                d += combine(p, jaw=0.48, spread=0.30)
            elif name == "ih":
                d += combine(p, jaw=0.24, spread=0.22)
            elif name == "oh":
                d += combine(p, jaw=0.68, round_lips=0.30, protrude=0.003)
            elif name == "ou":
                d += combine(p, jaw=0.40, round_lips=0.36, protrude=0.005)
            elif name == "BlinkL":
                d += Vector((0, 0, -0.011)) * lid_upper["L"][i]
                d += Vector((0, 0, 0.002)) * lid_lower["L"][i]
            elif name == "BlinkR":
                d += Vector((0, 0, -0.011)) * lid_upper["R"][i]
                d += Vector((0, 0, 0.002)) * lid_lower["R"][i]
            elif name == "BrowDownL":
                d += Vector((0, 0.001, -0.0045)) * vg.get("BROW_L", 0.0)
                d += Vector((0, 0, -0.0035)) * _brow(p, "L")
            elif name == "BrowDownR":
                d += Vector((0, 0.001, -0.0045)) * vg.get("BROW_R", 0.0)
                d += Vector((0, 0, -0.0035)) * _brow(p, "R")
            elif name == "BrowUpL":
                d += Vector((0, 0, 0.0050)) * vg.get("BROW_L", 0.0)
                d += Vector((0, 0, 0.0040)) * _brow(p, "L")
            elif name == "BrowUpR":
                d += Vector((0, 0, 0.0050)) * vg.get("BROW_R", 0.0)
                d += Vector((0, 0, 0.0040)) * _brow(p, "R")
            elif name == "SquintL":
                d += Vector((0, 0, -0.0045)) * lid_upper["L"][i]
                d += Vector((0, 0, 0.0035)) * lid_lower["L"][i]
                d += Vector((0, 0, 0.0025)) * _cheek(p, "L")
            elif name == "SquintR":
                d += Vector((0, 0, -0.0045)) * lid_upper["R"][i]
                d += Vector((0, 0, 0.0035)) * lid_lower["R"][i]
                d += Vector((0, 0, 0.0025)) * _cheek(p, "R")
            elif name == "SmileL":
                c = _corner(p, "L")
                d += Vector((0.004, 0, 0.006)) * c
                d += Vector((0, 0, 0.003)) * _cheek(p, "L")
            elif name == "SmileR":
                c = _corner(p, "R")
                d += Vector((-0.004, 0, 0.006)) * c
                d += Vector((0, 0, 0.003)) * _cheek(p, "R")
            elif name == "FrownL":
                c = _corner(p, "L")
                d += Vector((-0.001, 0, -0.0055)) * c
            elif name == "FrownR":
                c = _corner(p, "R")
                d += Vector((0.001, 0, -0.0055)) * c
            elif name == "CheekRaiseL":
                d += Vector((0, 0, 0.0045)) * _cheek(p, "L")
            elif name == "CheekRaiseR":
                d += Vector((0, 0, 0.0045)) * _cheek(p, "R")
            elif name == "NoseSneerL":
                d += Vector((0, 0, 0.0035)) * _nose(p)
                d += Vector((0.0015, 0, 0.0025)) * _cheek(p, "L")
            elif name == "NoseSneerR":
                d += Vector((0, 0, 0.0035)) * _nose(p)
                d += Vector((-0.0015, 0, 0.0025)) * _cheek(p, "R")
            elif name == "LipPucker":
                d += combine(p, dy=0.0010, round_lips=0.45, protrude=-0.004)
            elif name == "LipFunnel":
                d += combine(p, dy=0.0010, jaw=0.35, round_lips=0.32,
                             protrude=-0.006)
            elif name == "JawOpen":
                d += combine(p, jaw=1.0)
            elif name == "JawLeft":
                d += Vector((0.008, 0, 0)) * _jaw(p)
            elif name == "JawRight":
                d += Vector((-0.008, 0, 0)) * _jaw(p)
            elif name == "TongueUp":
                d += Vector((0, -0.002, 0.006)) * tongue_group[i]
            elif name == "EyeLookUp":
                d += _rot_eye(p, "L", "X", -8.0) * eye_group["L"][i]
                d += _rot_eye(p, "R", "X", -8.0) * eye_group["R"][i]
            elif name == "EyeLookDown":
                d += _rot_eye(p, "L", "X", 8.0) * eye_group["L"][i]
                d += _rot_eye(p, "R", "X", 8.0) * eye_group["R"][i]
            elif name == "EyeLookSide":
                d += _rot_eye(p, "L", "Z", 10.0) * eye_group["L"][i]
                d += _rot_eye(p, "R", "Z", 10.0) * eye_group["R"][i]
            return d
        return fn

    return {name: shape(name) for name in SHAPE_NAMES}


def add_shape_keys(head):
    """Adds a Basis plus 40 named keys. Returns the list of shape names."""
    if head.data.shape_keys:
        head.shape_key_clear()
    head.shape_key_add(name="Basis", from_mix=False)
    functions = _build_functions(head)
    index = {}
    for vertex in head.data.vertices:
        for membership in vertex.groups:
            index.setdefault(membership.group, {})[vertex.index] = membership.weight
    # Map bone-group names once for the brow vertices.
    group_names = {g.index: g.name for g in head.vertex_groups}
    created = []
    for name in SHAPE_NAMES:
        key = head.shape_key_add(name=name, from_mix=False)
        key.value = 0.0
        key.slider_min = 0.0
        key.slider_max = 1.0
        fn = functions[name]
        moved = 0
        for vertex in head.data.vertices:
            vg = {}
            for membership in vertex.groups:
                gname = group_names.get(membership.group, "")
                if gname.startswith("BROW_"):
                    vg[gname] = membership.weight
            p = vertex.co
            delta = fn(vertex.index, p, vg)
            if delta.length > 1e-7:
                moved += 1
            key.data[vertex.index].co = p + delta
        if moved == 0:
            raise ValueError(f"Shape key {name} moved no vertices")
        created.append(name)
    return created
