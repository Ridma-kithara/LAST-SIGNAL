#!/usr/bin/env python3
"""P01 Rowan mesh construction.

Four skinned groups share the armature and the four P01 materials:

  Body  -> MAT_Rowan_Body  (2K skin)
  Head  -> MAT_Rowan_Head  (4K face / eyes / ears / brows)
  Hair  -> MAT_Rowan_Hair  (2K hair)
  Gear  -> MAT_Rowan_Gear  (1K clothing, boots, pack, watch, brace)

Each builder returns one joined Blender object per LOD. UVs are authored
directly into the shared atlas rectangles from p01_common.py.
"""

from __future__ import annotations

import math
import random

import bpy
from mathutils import Euler, Matrix, Vector

from p01_common import (
    BODY_RECT, GEAR_RECT, HAIR_RECT, HEAD_RECT,
    add_vertex_group, create_part, ellipsoid_mesh, gaussian, join_objects,
    loft_mesh, smoothstep, strand_mesh, ribbon_mesh, tube_mesh,
)

PARAMS = {
    0: dict(sides=54, arm_sides=28, hand_sides=14, finger_sides=12,
            finger_rings=4, head_seg=104, head_rings=80, hair_strands=240,
            hair_sides=8, torso_rings=29, leg_sides=30, detail=True),
    1: dict(sides=38, arm_sides=20, hand_sides=11, finger_sides=9,
            finger_rings=3, head_seg=68, head_rings=52, hair_strands=130,
            hair_sides=7, torso_rings=22, leg_sides=24, detail=True),
    2: dict(sides=26, arm_sides=14, hand_sides=8, finger_sides=6,
            finger_rings=3, head_seg=46, head_rings=36, hair_strands=36,
            hair_sides=5, torso_rings=14, leg_sides=16, detail=False),
    3: dict(sides=8, arm_sides=4, hand_sides=3, finger_sides=3,
            finger_rings=2, head_seg=12, head_rings=10, hair_strands=1,
            hair_sides=3, torso_rings=5, leg_sides=5, detail=False),
}

FINGERS = (
    ("Index", -0.028, 0.076),
    ("Middle", -0.009, 0.082),
    ("Ring", 0.010, 0.075),
    ("Pinky", 0.029, 0.062),
)

TORSO = [
    (0.780, 0.130, 0.095, 0.000, 0.010),
    (0.840, 0.155, 0.112, 0.000, 0.020),
    (0.900, 0.165, 0.118, 0.000, 0.025),
    (0.960, 0.158, 0.110, 0.000, 0.015),
    (1.020, 0.140, 0.100, 0.000, 0.005),
    (1.080, 0.128, 0.090, 0.000, 0.000),
    (1.140, 0.134, 0.094, 0.004, 0.000),
    (1.200, 0.148, 0.103, 0.008, 0.000),
    (1.260, 0.162, 0.112, 0.010, 0.000),
    (1.310, 0.172, 0.118, 0.013, 0.000),
    (1.360, 0.176, 0.110, 0.008, 0.000),
    (1.400, 0.172, 0.100, 0.004, 0.000),
    (1.430, 0.150, 0.090, 0.000, 0.000),
    (1.460, 0.100, 0.075, 0.000, 0.000),
    (1.490, 0.070, 0.060, 0.000, 0.000),
]


def _interp_torso(count):
    out = []
    for i in range(count):
        t = i / (count - 1) * (len(TORSO) - 1)
        a = min(int(t), len(TORSO) - 2)
        f = t - a
        row = [TORSO[a][j] * (1 - f) + TORSO[a + 1][j] * f for j in range(5)]
        out.append({"center": (0, 0, row[0]), "rx": row[1], "ry": row[2],
                    "front": row[3], "back": row[4]})
    return out


def _interp_path(points, radii, count):
    pts, rs = [], []
    for i in range(count):
        t = i / (count - 1) * (len(points) - 1)
        a = min(int(t), len(points) - 2)
        f = t - a
        p = tuple(points[a][j] * (1 - f) + points[a + 1][j] * f for j in range(3))
        r = radii[a] * (1 - f) + radii[a + 1] * f
        pts.append(p)
        rs.append(r)
    return pts, rs


# ------------------------------------------------------------------- body
def build_body(lod, mat):
    p = PARAMS[lod]
    parts = []

    # Torso, hips and neck.
    # The torso is fully covered by the shirt, trousers and belt. No hidden
    # skin is exported: this prevents body/cloth skinning differences from
    # punching skin through the garment in Unity.
    neck_pts, neck_r = _interp_path(
        [(0, 0.002, 1.440), (0, 0.004, 1.480), (0, 0.006, 1.525)],
        [0.058, 0.052, 0.048], 6)
    verts, faces, uvs = tube_mesh(neck_pts, neck_r, neck_r,
                                  max(12, p["sides"] // 2))
    parts.append(create_part("Neck", verts, faces, uvs, mat, BODY_RECT["neck"]))

    for side, sx in (("L", 1), ("R", -1)):
        # Wrist connector hidden inside the cuff, so the hand never separates
        # from the sleeve during animation.
        wrist, wr = _interp_path(
            [(sx * 0.216, 0, 0.952), (sx * 0.216, 0, 0.930),
             (sx * 0.215, 0, 0.906)], [0.020, 0.019, 0.018], 4)
        v, f, u = tube_mesh(wrist, wr, wr, max(8, p["hand_sides"]))
        parts.append(create_part(f"Wrist{side}", v, f, u, mat, BODY_RECT["hand"]))

        # Palm: tapered at the wrist, wider and flatter at the knuckles.
        palm = [
            {"center": (sx * 0.215, 0.000, 0.906), "rx": 0.015, "ry": 0.030},
            {"center": (sx * 0.216, 0.002, 0.880), "rx": 0.017, "ry": 0.036},
            {"center": (sx * 0.217, 0.003, 0.855), "rx": 0.018, "ry": 0.041},
            {"center": (sx * 0.217, 0.003, 0.830), "rx": 0.018, "ry": 0.044},
            {"center": (sx * 0.216, 0.001, 0.812), "rx": 0.016, "ry": 0.042},
        ]
        v, f, u = loft_mesh(palm, p["hand_sides"])
        parts.append(create_part(f"PalmMesh{side}", v, f, u, mat, BODY_RECT["hand"]))

        # Thenar / hypothenar masses.
        for name, y, rr in (("Thenar", -0.020, (0.012, 0.014, 0.020)),
                            ("Hypothenar", 0.024, (0.010, 0.013, 0.018))):
            v, f, u = ellipsoid_mesh((sx * 0.208, y, 0.866), rr,
                                     max(8, p["hand_sides"]),
                                     max(6, p["hand_sides"] // 2))
            parts.append(create_part(f"{name}{side}", v, f, u, mat,
                                     BODY_RECT["hand"]))

        # Fingers: three phalanges with knuckle bulges. Index is toward the
        # front (-Y) and the pinky toward the back (+Y).
        for finger, y, length in FINGERS:
            base_z = 0.814
            seg = length / 3.0
            pts, radii = [], []
            for i in range(3):
                z0 = base_z - seg * i
                z1 = z0 - seg
                # Knuckle at the start of each phalanx, narrower shaft.
                pts.append((sx * 0.217, y, z0 - 0.0015))
                radii.append(0.0077 - i * 0.00055)
                pts.append((sx * 0.216, y, (z0 + z1) / 2))
                radii.append(0.0064 - i * 0.00045)
            pts.append((sx * 0.215, y, base_z - length))
            radii.append(0.0046)
            dense_pts, dense_r = _interp_path(pts, radii,
                                              max(6, p["finger_rings"] * 3))
            v, f, u = tube_mesh(dense_pts, dense_r, dense_r, p["finger_sides"])
            parts.append(create_part(f"Finger{side}_{finger}", v, f, u, mat,
                                     BODY_RECT["hand"]))
            if p["detail"]:
                # Nail on the dorsal (outward) side of the fingertip.
                tip = (sx * 0.2210, y, base_z - length + 0.006)
                v, f, u = ellipsoid_mesh(tip, (0.0012, 0.0028, 0.0036),
                                         max(6, p["finger_sides"]),
                                         max(4, p["finger_sides"] // 2))
                parts.append(create_part(f"Nail{side}_{finger}", v, f, u, mat,
                                         BODY_RECT["nail"]))

        # Thumb: a connected thenar base and a forward-angled phalanx.
        thumb_pts = [(sx * 0.208, -0.024, 0.874), (sx * 0.203, -0.033, 0.860),
                     (sx * 0.198, -0.041, 0.844), (sx * 0.196, -0.048, 0.832)]
        thumb_r = [0.0094, 0.0084, 0.0070, 0.0050]
        v, f, u = tube_mesh(thumb_pts, thumb_r, thumb_r, p["finger_sides"])
        parts.append(create_part(f"Thumb{side}", v, f, u, mat, BODY_RECT["hand"]))
        if p["detail"]:
            v, f, u = ellipsoid_mesh((sx * 0.1945, -0.0505, 0.8290),
                                     (0.0012, 0.0026, 0.0032), 6, 4)
            parts.append(create_part(f"NailThumb{side}", v, f, u, mat,
                                     BODY_RECT["nail"]))

    obj = join_objects(parts, "BodyParts")
    return obj


# ------------------------------------------------------------------- head
def _head_deform(unit, rx=0.080, ry=0.096, rz=0.118, cz=1.604):
    x = unit[0] * rx
    y = unit[1] * ry
    z = unit[2] * rz + cz
    t = unit[2]
    # Jaw taper and cranium shape.
    if t < 0.02:
        j = min(1.0, max(0.0, (0.02 - t) / 1.02))
        x *= 1.0 - 0.42 * j
        if y > 0:
            y *= 1.0 - 0.06 * j
    if t > 0.35:
        x *= 1.0 - 0.12 * (t - 0.35)
        y *= 1.0 - 0.10 * (t - 0.35)
    p = Vector((x, y, z))
    # Flatten the face plane slightly, keeping the cranium round.
    if p.y < 0:
        p.y *= 0.94
        p.y -= 0.003
    for sx in (-1, 1):
        # Temple hollow.
        w = gaussian(p, (sx * 0.060, -0.050, 1.635), (0.022, 0.030, 0.030))
        p.x -= sx * 0.0015 * w
        # Brow ridge.
        w = gaussian(p, (sx * 0.034, -0.086, 1.640), (0.032, 0.020, 0.012))
        p.y -= 0.0055 * w
        # Glabella.
        w = gaussian(p, (0, -0.090, 1.638), (0.018, 0.020, 0.014))
        p.y -= 0.0020 * w
        # Eye socket: deep elongated recess so the eyeball sits in a socket.
        w = gaussian(p, (sx * 0.032, -0.086, 1.604), (0.030, 0.022, 0.020))
        p.y += 0.0125 * w
        # Infraorbital support under the lower lid.
        w = gaussian(p, (sx * 0.032, -0.084, 1.592), (0.024, 0.018, 0.010))
        p.y -= 0.0015 * w
        # Cheekbone.
        w = gaussian(p, (sx * 0.056, -0.062, 1.578), (0.030, 0.030, 0.026))
        p.x += sx * 0.0035 * w
        p.y -= 0.0030 * w
        # Cheek hollow.
        w = gaussian(p, (sx * 0.050, -0.070, 1.552), (0.026, 0.024, 0.024))
        p.y += 0.0018 * w
        # Jaw corner.
        w = gaussian(p, (sx * 0.052, -0.038, 1.528), (0.028, 0.032, 0.032))
        p.x += sx * 0.0020 * w
        # Nose wing.
        w = gaussian(p, (sx * 0.015, -0.102, 1.566), (0.011, 0.012, 0.012))
        p.x += sx * 0.0026 * w
        p.y -= 0.0030 * w
        # Nasolabial crease.
        w = gaussian(p, (sx * 0.036, -0.090, 1.558), (0.010, 0.014, 0.022))
        p.y += 0.0012 * w
        # Ear root.
        w = gaussian(p, (sx * 0.072, -0.005, 1.598), (0.014, 0.020, 0.024))
        p.x += sx * 0.0020 * w
    # Nose bridge and tip, less bulbous than the previous pass.
    w = gaussian(p, (0, -0.094, 1.604), (0.012, 0.020, 0.040))
    p.y -= 0.0085 * w
    w = gaussian(p, (0, -0.102, 1.574), (0.016, 0.017, 0.015))
    p.y -= 0.0125 * w
    w = gaussian(p, (0, -0.098, 1.558), (0.018, 0.014, 0.008))
    p.y -= 0.0035 * w
    # Philtrum groove.
    w = gaussian(p, (0, -0.096, 1.552), (0.006, 0.012, 0.012))
    p.y += 0.0012 * w
    # Subtle lip base relief (lips are separate cards).
    w = gaussian(p, (0, -0.098, 1.545), (0.030, 0.014, 0.010))
    p.y -= 0.0020 * w
    w = gaussian(p, (0, -0.097, 1.534), (0.028, 0.014, 0.010))
    p.y -= 0.0014 * w
    # Chin projection.
    w = gaussian(p, (0, -0.091, 1.500), (0.030, 0.020, 0.024))
    p.y -= 0.0075 * w
    return p


def _eye_aperture(p, sx):
    """Almond opening for one eye, in world space on the front of the face."""
    if p[1] > -0.060:
        return False
    dx = (p[0] - sx * 0.0315) / 0.0122
    dz = (p[2] - 1.6045 + 0.0018 * (p[0] - sx * 0.0315)) / 0.0062
    return dx * dx + dz * dz <= 1.0


def head_surface(segments, rings):
    verts, uvs = [], []
    top = _head_deform((0, 0, 1))
    verts.append(tuple(top))
    uvs.append((0.5, 1.0))
    for r in range(1, rings):
        phi = math.pi * r / rings
        sp, cp = math.sin(phi), math.cos(phi)
        for s in range(segments + 1):
            # Seam at the back; the face samples the centre of the atlas.
            theta = math.tau * s / segments + math.pi
            unit = (sp * math.sin(theta), -sp * math.cos(theta), cp)
            verts.append(tuple(_head_deform(unit)))
            uvs.append((s / segments, 1.0 - r / rings))
    bottom = _head_deform((0, 0, -1))
    bottom_index = len(verts)
    verts.append(tuple(bottom))
    uvs.append((0.5, 0.0))
    faces = []
    for s in range(segments):
        faces.append((0, 1 + s, 1 + s + 1))
    for r in range(rings - 2):
        row = 1 + r * (segments + 1)
        nxt = row + (segments + 1)
        for s in range(segments):
            faces.append((row + s, nxt + s, nxt + s + 1, row + s + 1))
    row = 1 + (rings - 2) * (segments + 1)
    for s in range(segments):
        faces.append((bottom_index, row + s + 1, row + s))

    # Remove the skin over each eye so the eyeball reads through a real
    # almond aperture instead of being buried behind the face.
    kept = []
    for face in faces:
        cx = sum(verts[i][0] for i in face) / len(face)
        cy = sum(verts[i][1] for i in face) / len(face)
        cz = sum(verts[i][2] for i in face) / len(face)
        if _eye_aperture((cx, cy, cz), 1) or _eye_aperture((cx, cy, cz), -1):
            continue
        kept.append(face)
    return verts, kept, uvs


def _arc_points(a, b, lift, steps):
    a, b = Vector(a), Vector(b)
    mid = (a + b) * 0.5 + Vector(lift)
    pts = []
    for i in range(steps):
        t = i / (steps - 1)
        pts.append(tuple(a * (1 - t) ** 2 + mid * (2 * (1 - t) * t) + b * (t ** 2)))
    return pts


def build_head(lod, mat):
    p = PARAMS[lod]
    parts = []

    v, f, u = head_surface(p["head_seg"], p["head_rings"])
    parts.append(create_part("HeadSurface", v, f, u, mat, HEAD_RECT["head"]))

    # Ears: shell, helix rim, concha and lobe instead of a flat crescent.
    for side, sx in (("L", 1), ("R", -1)):
        rot = Euler((0, math.radians(sx * 8), math.radians(-sx * 6)), "XYZ").to_matrix()
        v, f, u = ellipsoid_mesh((sx * 0.0785, 0.004, 1.594),
                                 (0.0090, 0.0225, 0.0330),
                                 max(12, p["head_seg"] // 5),
                                 max(8, p["head_rings"] // 5), rot=rot)
        parts.append(create_part(f"Ear{side}", v, f, u, mat, HEAD_RECT["ear"]))
        if p["detail"]:
            # Helix rim.
            helix = []
            for k in range(11):
                a = math.radians(-70 + k * 27)
                helix.append((sx * (0.0795 + 0.0030 * math.cos(a)),
                              0.004 + 0.020 * math.sin(a),
                              1.594 + 0.030 * math.cos(a * 0.9)))
            v, f, u = tube_mesh(helix, [0.0018] * len(helix),
                                [0.0018] * len(helix), 6)
            parts.append(create_part(f"EarHelix{side}", v, f, u, mat,
                                     HEAD_RECT["ear"]))
            # Concha bowl.
            v, f, u = ellipsoid_mesh((sx * 0.0810, -0.006, 1.592),
                                     (0.0032, 0.0105, 0.0150), 10, 7)
            parts.append(create_part(f"EarConcha{side}", v, f, u, mat,
                                     HEAD_RECT["detail"]))
            # Lobe.
            v, f, u = ellipsoid_mesh((sx * 0.0790, 0.004, 1.567),
                                     (0.0060, 0.0110, 0.0100), 9, 6)
            parts.append(create_part(f"EarLobe{side}", v, f, u, mat,
                                     HEAD_RECT["ear"]))
        else:
            v, f, u = ellipsoid_mesh((sx * 0.0805, -0.002, 1.594),
                                     (0.0035, 0.0150, 0.0220), 8, 6)
            parts.append(create_part(f"EarFold{side}", v, f, u, mat,
                                     HEAD_RECT["detail"]))

    # Eyes seated in the carved sockets.
    for side, sx in (("L", 1), ("R", -1)):
        # Skin-toned socket backing so the aperture never reads as a black
        # hole around the eyeball.
        # Backing sits well behind the eyeball equator so it can never
        # occlude the sclera/iris through the almond aperture.
        v, f, u = ellipsoid_mesh((sx * 0.0315, -0.0485, 1.6045),
                                 (0.0170, 0.0115, 0.0130),
                                 max(12, p["head_seg"] // 5),
                                 max(8, p["head_rings"] // 6))
        parts.append(create_part(f"EyeSocket{side}", v, f, u, mat,
                                 HEAD_RECT["detail"]))
        eye_cy = -0.0704
        eye = eye_mesh((sx * 0.0315, eye_cy, 1.6045), 0.0100,
                       HEAD_RECT[f"eye_{side}"],
                       max(12, p["head_seg"] // 5),
                       max(8, p["head_rings"] // 5), side)
        ev, ef, eu = eye
        ev = [(x, eye_cy + (y - eye_cy) * 0.98, z) for (x, y, z) in ev]
        obj = create_part(f"Eye{side}", ev, ef, eu, mat,
                          HEAD_RECT[f"eye_{side}"])
        add_vertex_group(obj, f"EYE_{side}")
        parts.append(obj)
        if p["detail"]:
            # Authored iris and pupil caps: a single flat texel from the eye
            # atlas, sitting just in front of the eyeball so gaze reads
            # correctly in-engine regardless of sphere orientation.
            eye_front = eye_cy - 0.0102
            v, f = flat_disc((sx * 0.0315, eye_front, 1.6045), 0.0052, 20)
            parts.append(create_part(f"Iris{side}", v, f,
                                     [(0.5, 0.64)] * len(v), mat,
                                     HEAD_RECT[f"eye_{side}"]))
            v, f = flat_disc((sx * 0.0315, eye_front - 0.0004, 1.6045),
                             0.0024, 12)
            parts.append(create_part(f"Pupil{side}", v, f,
                                     [(0.5, 0.50)] * len(v), mat,
                                     HEAD_RECT[f"eye_{side}"]))

        inner = (sx * 0.0180, -0.0736, 1.6045)
        outer = (sx * 0.0455, -0.0708, 1.6045)
        steps = 11 if p["detail"] else 6
        # Upper and lower lids as flat tapered bands that cover the aperture
        # edge without closing the opening.
        for lid, lift, w0, w1, group in (
            ("Upper", (0, 0.0000, 0.0078), 0.0020, 0.0008, f"LID_Upper_{side}"),
            ("Lower", (0, 0.0000, -0.0068), 0.0017, 0.0007, f"LID_Lower_{side}")):
            pts = _arc_points(inner, outer, lift, steps)
            widths = [w1 + (w0 - w1) * math.sin(math.pi * (k / (steps - 1)))
                      for k in range(steps)]
            v, f, u = ribbon_mesh(pts, widths, [0.0010] * steps,
                                  normal_hint=(0, -1, 0))
            obj = create_part(f"Lid{lid}{side}", v, f, u, mat,
                              HEAD_RECT["detail"])
            add_vertex_group(obj, group)
            parts.append(obj)
        if p["detail"]:
            # Upper lid crease.
            pts = _arc_points((sx * 0.0195, -0.0744, 1.6135),
                              (sx * 0.0450, -0.0712, 1.6120),
                              (0, 0.0005, 0.0040), steps)
            widths = [0.0012 * math.sin(math.pi * k / (steps - 1))
                      for k in range(steps)]
            v, f, u = ribbon_mesh(pts, widths, [0.0006] * steps,
                                  normal_hint=(0, -1, 0))
            parts.append(create_part(f"LidCrease{side}", v, f, u, mat,
                                     HEAD_RECT["detail"]))
            # Caruncle at the inner corner.
            v, f, u = ellipsoid_mesh((sx * 0.0185, -0.0738, 1.6035),
                                     (0.0020, 0.0022, 0.0024), 8, 6)
            parts.append(create_part(f"Caruncle{side}", v, f, u, mat,
                                     HEAD_RECT["lip"]))

        # Eyebrow: flat tapered hair card following the brow ridge.
        pts = []
        for k in range(9 if p["detail"] else 5):
            t = k / (8 if p["detail"] else 4)
            x = sx * (0.0105 + 0.0475 * t)
            y = -0.0838 + 0.0046 * t * t
            z = 1.6255 + 0.0042 * math.sin(math.pi * t) - 0.0026 * t
            pts.append((x, y, z))
        widths = []
        for k in range(len(pts)):
            t = k / (len(pts) - 1)
            widths.append(0.0026 * (1.0 - 0.80 * t) * (0.55 + 0.45 * math.sin(math.pi * t)))
        v, f, u = ribbon_mesh(pts, widths, [0.0010] * len(pts),
                              normal_hint=(0, -1, 0))
        obj = create_part(f"Brow{side}", v, f, u, mat, HEAD_RECT["brow"])
        add_vertex_group(obj, f"BROW_{side}")
        parts.append(obj)

    # Lips: tapered vermilion ribbons, not stacked ellipsoids.
    def lip_points(z0, y0, bow, steps=13):
        pts = []
        for k in range(steps):
            t = k / (steps - 1)
            x = -0.0255 + 0.0510 * t
            edge = abs(2.0 * t - 1.0)
            y = y0 + 0.0040 * edge * edge
            z = z0 + bow * (1.0 - edge) - 0.0016 * edge
            pts.append((x, y, z))
        return pts
    steps = 15 if p["detail"] else 7
    upper = lip_points(1.5468, -0.0906, 0.0016, steps)
    lower = lip_points(1.5384, -0.0842, 0.0022, steps)
    for name, pts, thick in (("LipUpper", upper, 0.0016),
                             ("LipLower", lower, 0.0019)):
        widths = [0.0010 + 0.0032 * math.sin(math.pi * (k / (len(pts) - 1)))
                  for k in range(len(pts))]
        v, f, u = ribbon_mesh(pts, widths, [thick] * len(pts),
                              normal_hint=(0, -1, 0))
        parts.append(create_part(name, v, f, u, mat, HEAD_RECT["lip"]))
    # Mouth line and lower-lip shadow.
    pts = []
    for k in range(steps):
        t = k / (steps - 1)
        x = -0.0255 + 0.0510 * t
        edge = abs(2.0 * t - 1.0)
        pts.append((x, -0.0876 + 0.0032 * edge * edge,
                    1.5416 - 0.0006 * (1.0 - edge)))
    v, f, u = ribbon_mesh(pts, [0.0007] * len(pts), [0.0006] * len(pts),
                          normal_hint=(0, -1, 0))
    parts.append(create_part("MouthLine", v, f, u, mat, HEAD_RECT["brow"]))

    # Tongue: inside the closed mouth; visemes drive it.
    v, f, u = ellipsoid_mesh((0, -0.070, 1.531), (0.018, 0.018, 0.006), 12, 7)
    tongue = create_part("Tongue", v, f, u, mat, HEAD_RECT["detail"])
    add_vertex_group(tongue, "TONGUE")
    parts.append(tongue)

    return join_objects(parts, "HeadParts")


def _arc_tube(a, b, lift, sides, steps=7):
    a, b = Vector(a), Vector(b)
    mid = (a + b) * 0.5 + Vector(lift)
    pts = []
    for i in range(steps):
        t = i / (steps - 1)
        p = (a * (1 - t) ** 2 + mid * (2 * (1 - t) * t) + b * (t ** 2))
        pts.append(tuple(p))
    return pts


def flat_disc(center, radius, segments=18, normal=(0, -1, 0)):
    """Flat disc used for the authored iris/pupil caps.

    Mapping the iris to explicit geometry keeps the gaze readable even if the
    engine-side eyeball sphere is re-oriented by rig retargeting.
    """
    cx, cy, cz = center
    n = Vector(normal).normalized()
    # Build an orthonormal frame on the disc plane.
    up = Vector((0, 0, 1))
    if abs(n.dot(up)) > 0.9:
        up = Vector((0, 1, 0))
    side = n.cross(up).normalized()
    up = side.cross(n).normalized()
    verts = [(cx, cy, cz)]
    for k in range(segments):
        a = math.tau * k / segments
        p = Vector((cx, cy, cz)) + side * (math.cos(a) * radius) + up * (math.sin(a) * radius)
        verts.append(tuple(p))
    faces = [(0, 1 + (k + 1) % segments, 1 + k) for k in range(segments)]
    return verts, faces


def eye_mesh(center, radius, eye_rect, segments, rings, side):
    cx, cy, cz = center
    verts, uvs = [], []
    # Front pole (-Y) is the centre of the eye atlas rectangle.
    verts.append((cx, cy - radius, cz))
    uvs.append((0.5, 0.5))
    for r in range(1, rings):
        phi = math.pi * r / rings
        sp, cp = math.sin(phi), math.cos(phi)
        for s in range(segments + 1):
            theta = math.tau * s / segments
            x = sp * math.sin(theta) * radius
            z = sp * math.cos(theta) * radius
            y = -cp * radius
            verts.append((cx + x, cy + y, cz + z))
            # Planar projection for the front face, folded around the back.
            if y < 0:
                u = 0.5 + (x / (radius * 2.0)) * 0.92
                v = 0.5 + (z / (radius * 2.0)) * 0.92
            else:
                u = 0.5 + 0.46 * (1 if x >= 0 else -1)
                v = 0.5 + 0.46 * (1 if z >= 0 else -1)
            uvs.append((u, v))
    bottom = len(verts)
    verts.append((cx, cy + radius, cz))
    uvs.append((0.5, 0.5))
    faces = []
    for s in range(segments):
        # front fan uses reversed winding so normals face -Y
        faces.append((0, 1 + s + 1, 1 + s))
    for r in range(rings - 2):
        row = 1 + r * (segments + 1)
        nxt = row + (segments + 1)
        for s in range(segments):
            faces.append((row + s, nxt + s, nxt + s + 1, row + s + 1))
    row = 1 + (rings - 2) * (segments + 1)
    for s in range(segments):
        faces.append((bottom, row + s, row + s + 1))
    return verts, faces, uvs


# ------------------------------------------------------------------- hair
def _hairline_phi(theta, cz=1.604, rz=0.118):
    z = 1.580 + 0.085 * math.cos(theta)
    c = max(-1.0, min(1.0, (z - cz) / rz))
    return math.acos(c)


def scalp_mesh(segments, rings):
    verts, uvs = [], []
    cz, rz = 1.604, 0.118
    verts.append((0, 0.0, 1.724))
    uvs.append((0.5, 1.0))
    for r in range(1, rings + 1):
        for s in range(segments + 1):
            theta = math.tau * s / segments
            phimax = _hairline_phi(theta)
            phi = phimax * (r / rings)
            sp, cp = math.sin(phi), math.cos(phi)
            x = sp * math.sin(theta) * 0.0835
            y = -sp * math.cos(theta) * 0.1005
            z = cp * 0.123 + cz
            verts.append((x, y, z))
            uvs.append((s / segments, 1.0 - r / (rings + 1)))
    faces = []
    for s in range(segments):
        faces.append((0, 1 + s, 1 + s + 1))
    for r in range(rings - 1):
        row = 1 + r * (segments + 1)
        nxt = row + (segments + 1)
        for s in range(segments):
            faces.append((row + s, nxt + s, nxt + s + 1, row + s + 1))
    return verts, faces, uvs


def build_hair(lod, mat):
    p = PARAMS[lod]
    parts = []
    v, f, u = scalp_mesh(max(24, p["head_seg"] // 2),
                         max(9, p["head_rings"] // 4))
    parts.append(create_part("Scalp", v, f, u, mat, HAIR_RECT["hair"]))

    rng = random.Random(17 + lod)
    head_center = Vector((0.0, 0.0, 1.585))

    def scalp_point(theta, phi, grow=0.0):
        sp, cp = math.sin(phi), math.cos(phi)
        return Vector((sp * math.sin(theta) * (0.0865 + grow),
                       -sp * math.cos(theta) * (0.1030 + grow),
                       cp * (0.1260 + grow) + 1.604))

    def card(points, w0, w1, thick=0.0012):
        n = len(points)
        widths = [w1 + (w0 - w1) * (math.sin(math.pi * k / (n - 1)) ** 0.6)
                  for k in range(n)]
        normals = []
        for q in points:
            nrm = Vector(q) - head_center
            if nrm.length < 1e-6:
                nrm = Vector((0, 1, 0))
            normals.append(tuple(nrm.normalized()))
        v, f, u = ribbon_mesh(points, widths, [thick] * n, normals=normals)
        return v, f, u

    # Bun and wrap band.
    v, f, u = ellipsoid_mesh((0, 0.104, 1.598), (0.041, 0.036, 0.031),
                             max(10, p["hair_sides"] + 3),
                             max(7, p["hair_sides"] + 1))
    parts.append(create_part("Bun", v, f, u, mat, HAIR_RECT["hair"]))
    band = []
    for k in range(17):
        a = math.tau * k / 16
        band.append((0.043 * math.sin(a), 0.104 + 0.036 * math.cos(a), 1.598))
    v, f, u = tube_mesh(band, [0.0024] * len(band), [0.0024] * len(band), 6)
    parts.append(create_part("BunBand", v, f, u, mat, HAIR_RECT["hair"]))

    # Ponytail: a tapered clump plus layered surface cards.
    pony = [(0, 0.112, 1.596), (0, 0.138, 1.556), (0, 0.154, 1.508),
            (0, 0.160, 1.462), (0, 0.156, 1.422)]
    v, f, u = tube_mesh(pony, [0.026, 0.023, 0.018, 0.012, 0.006],
                        [0.030, 0.026, 0.020, 0.013, 0.006],
                        max(8, p["hair_sides"]))
    parts.append(create_part("Ponytail", v, f, u, mat, HAIR_RECT["hair"]))
    pony_cards = 9 if p["detail"] else (2 if lod < 3 else 1)
    for i in range(pony_cards):
        a = math.tau * i / pony_cards
        offset = Vector((0.022 * math.sin(a), 0.018 * math.cos(a), 0.0))
        pts = []
        for k in range(7):
            t = k / 6.0
            base = Vector((0, 0.112 + 0.048 * t, 1.596 - 0.174 * t))
            pts.append(tuple(base + offset * (1.0 - 0.45 * t)))
        v, f, u = card(pts, 0.0065, 0.0008, 0.0010)
        parts.append(create_part(f"PonyCard{i}", v, f, u, mat, HAIR_RECT["hair"]))

    # Swept-back scalp cards converging on the bun.
    for i in range(p["hair_strands"]):
        theta0 = rng.uniform(0, math.tau)
        phimax = _hairline_phi(theta0)
        phi0 = rng.uniform(0.04, 0.80) * phimax
        start = scalp_point(theta0, phi0, 0.0020)
        # Mid point slides around the back of the skull.
        theta_mid = theta0 + (math.pi - theta0) * rng.uniform(0.45, 0.80)
        phi_mid = min(phimax * 1.05, max(phi0, phimax * rng.uniform(0.82, 1.02)))
        mid = scalp_point(theta_mid, phi_mid, 0.0040)
        end = Vector((rng.uniform(-0.026, 0.026),
                      0.100 + rng.uniform(-0.006, 0.010),
                      1.600 + rng.uniform(-0.014, 0.014)))
        pts = []
        for k in range(8):
            t = k / 7.0
            q = (start * (1 - t) ** 2 + mid * (2 * (1 - t) * t) +
                 end * (t ** 2))
            # Slight lift and wave so cards do not z-fight the scalp.
            q = q + Vector((0.0012 * math.sin(t * 9 + i),
                            0.0010 * math.cos(t * 7 + i), 0.0))
            pts.append(tuple(q))
        w0 = rng.uniform(0.0045, 0.0085)
        v, f, u = card(pts, w0, 0.0006, 0.0011)
        parts.append(create_part(f"Strand{i}", v, f, u, mat, HAIR_RECT["hair"]))

    # Fringe: narrow strands that hang from the hairline and follow the
    # forehead instead of sweeping across the face as flat flaps.
    fringe_count = 22 if p["detail"] else (5 if lod < 3 else 2)
    for i in range(fringe_count):
        t = (i + 0.5) / fringe_count
        x0 = -0.058 + 0.116 * t
        side = 1 if x0 >= 0 else -1
        pts = []
        for k in range(7):
            u = k / 6.0
            x = x0 * (1.0 - 0.18 * u) + side * 0.0055 * math.sin(math.pi * u)
            y = -0.060 - 0.031 * u + 0.005 * u * u
            z = 1.702 - 0.061 * u - 0.005 * math.sin(math.pi * u)
            pts.append((x, y, z))
        v, f, u = card(pts, 0.0042 if p["detail"] else 0.0058, 0.0007, 0.0010)
        parts.append(create_part(f"Fringe{i}", v, f, u, mat, HAIR_RECT["hair"]))

    # A few short flyaways that read as broken strands rather than antennae.
    fly_count = 6 if p["detail"] else (1 if lod < 3 else 0)
    for i in range(fly_count):
        theta0 = rng.uniform(0, math.tau)
        phi0 = rng.uniform(0.08, 0.32)
        start = scalp_point(theta0, phi0, 0.0025)
        pts = [tuple(start)]
        for k in range(1, 5):
            t = k / 4.0
            pts.append((start.x + 0.008 * t * math.sin(theta0 + i),
                        start.y + 0.008 * t * math.cos(theta0 + i),
                        start.z + 0.007 * t - 0.004 * t * t))
        v, f, u = card(pts, 0.0011, 0.0002, 0.0004)
        parts.append(create_part(f"Fly{i}", v, f, u, mat, HAIR_RECT["hair"]))

    return join_objects(parts, "HairParts")


# ------------------------------------------------------------------- gear
def build_gear(lod, mat):
    p = PARAMS[lod]
    parts = []

    # Shirt: torso overlay with a little cloth ease.
    rings = _interp_torso(p["torso_rings"])
    shirt = []
    for r in rings:
        if 1.000 <= r["center"][2] <= 1.495:
            shirt.append({
                "center": (0, r["center"][1], r["center"][2]),
                "rx": r["rx"] + 0.024, "ry": r["ry"] + 0.024,
                "front": r["front"] + 0.008, "back": r["back"] + 0.008,
            })
    # Continue the shirt to the neck base so the shoulder and neckline are a
    # single continuous surface, not a stack of shells that can gap.
    shirt.append({"center": (0, 0, 1.510), "rx": 0.072, "ry": 0.066,
                  "front": 0.0, "back": 0.0})
    v, f, u = loft_mesh(shirt, p["sides"])
    parts.append(create_part("Shirt", v, f, u, mat, GEAR_RECT["shirt"]))

    # Closed inner torso shell. The body hides under the shirt, so this shell
    # guarantees no aperture can ever show the background through a seam.
    inner = []
    for r in rings:
        if 0.960 <= r["center"][2] <= 1.475:
            inner.append({
                "center": (0, r["center"][1], r["center"][2]),
                "rx": r["rx"] + 0.014, "ry": r["ry"] + 0.014,
                "front": r["front"] + 0.002, "back": r["back"] + 0.002,
            })
    inner += [
        {"center": (0, 0, 1.485), "rx": 0.086, "ry": 0.080},
        {"center": (0, 0, 1.500), "rx": 0.062, "ry": 0.058},
    ]
    v, f, u = loft_mesh(inner, max(18, p["sides"] * 2 // 3))
    parts.append(create_part("InnerTorso", v, f, u, mat, GEAR_RECT["shirt"]))

    # Neck-base and armhole plugs close the ring between the shirt top, the
    # shoulder yoke and the collar so no background can show through.
    if p["detail"]:
        v, f, u = loft_mesh([
            {"center": (0, 0.002, 1.408), "rx": 0.176, "ry": 0.106},
            {"center": (0, 0.002, 1.432), "rx": 0.158, "ry": 0.098},
            {"center": (0, 0.002, 1.456), "rx": 0.124, "ry": 0.088},
            {"center": (0, 0.002, 1.480), "rx": 0.092, "ry": 0.074},
            {"center": (0, 0.002, 1.498), "rx": 0.068, "ry": 0.062},
        ], max(16, p["sides"] * 2 // 3))
        parts.append(create_part("NeckBasePlug", v, f, u, mat,
                                 GEAR_RECT["shirt"]))
        # Inner collar fill: closes the collar-to-neck ring so no seam shows
        # the background between the garment and the skin.
        v, f, u = loft_mesh([
            {"center": (0, 0.003, 1.440), "rx": 0.104, "ry": 0.096},
            {"center": (0, 0.003, 1.466), "rx": 0.082, "ry": 0.077},
            {"center": (0, 0.003, 1.492), "rx": 0.064, "ry": 0.061},
            {"center": (0, 0.003, 1.512), "rx": 0.056, "ry": 0.054},
        ], max(14, p["sides"] // 2))
        parts.append(create_part("CollarFill", v, f, u, mat,
                                 GEAR_RECT["collar"]))
        # Neck sock: a closed collar-coloured tube around the neck that
        # overlaps the collar, the shirt and the skin. Under animation this
        # guarantees the neckline cannot gap open.
        v, f, u = loft_mesh([
            {"center": (0, 0.004, 1.400), "rx": 0.078, "ry": 0.072},
            {"center": (0, 0.004, 1.445), "rx": 0.072, "ry": 0.066},
            {"center": (0, 0.004, 1.490), "rx": 0.062, "ry": 0.058},
            {"center": (0, 0.004, 1.525), "rx": 0.055, "ry": 0.052},
        ], max(14, p["sides"] // 2))
        parts.append(create_part("NeckSock", v, f, u, mat,
                                 GEAR_RECT["collar"]))
        for sx in (-1, 1):
            v, f, u = ellipsoid_mesh((sx * 0.190, 0.0, 1.392),
                                     (0.056, 0.076, 0.054),
                                     max(10, p["arm_sides"]),
                                     max(7, p["arm_sides"] // 2))
            parts.append(create_part("ArmholePlug%d" % sx, v, f, u, mat,
                                     GEAR_RECT["shirt"]))

    # Collar and continuous shoulder yoke close the neckline and meet the
    # sleeves without the floating spherical caps of the previous pass.
    v, f, u = loft_mesh([
        {"center": (0, 0.002, 1.382), "rx": 0.136, "ry": 0.124},
        {"center": (0, 0.002, 1.418), "rx": 0.118, "ry": 0.108},
        {"center": (0, 0.002, 1.455), "rx": 0.090, "ry": 0.084},
        {"center": (0, 0.002, 1.492), "rx": 0.070, "ry": 0.066},
    ], max(18, p["sides"] * 2 // 3))
    parts.append(create_part("Collar", v, f, u, mat, GEAR_RECT["collar"]))
    v, f, u = loft_mesh([
        {"center": (0, 0.000, 1.360), "rx": 0.204, "ry": 0.112},
        {"center": (0, 0.000, 1.394), "rx": 0.229, "ry": 0.102},
        {"center": (0, 0.000, 1.424), "rx": 0.206, "ry": 0.094},
        {"center": (0, 0.000, 1.448), "rx": 0.160, "ry": 0.084},
    ], max(18, p["sides"] * 3 // 4))
    parts.append(create_part("ShoulderYoke", v, f, u, mat, GEAR_RECT["shirt"]))

    # Shirt placket is painted into the texture; no raised geometry.

    for side, sx in (("L", 1), ("R", -1)):
        # Sleeves start under the yoke and overlap it, closing the armhole.
        pts, radii = _interp_path(
            [(sx * 0.196, 0, 1.398), (sx * 0.204, 0, 1.362),
             (sx * 0.211, 0, 1.320), (sx * 0.216, 0.004, 1.150),
             (sx * 0.218, 0.002, 1.020), (sx * 0.218, 0, 0.910)],
            [0.060, 0.058, 0.054, 0.048, 0.044, 0.040],
            max(8, p["arm_sides"] // 2))
        v, f, u = tube_mesh(pts, radii, radii, p["arm_sides"])
        parts.append(create_part(f"Sleeve{side}", v, f, u, mat, GEAR_RECT["shirt"]))
        # Cuff, slightly tighter than the sleeve and overlapping the wrist.
        v, f, u = loft_mesh([
            {"center": (sx * 0.218, 0, 0.918), "rx": 0.047, "ry": 0.047},
            {"center": (sx * 0.218, 0, 0.898), "rx": 0.049, "ry": 0.049},
        ], max(8, p["arm_sides"] // 2))
        parts.append(create_part(f"Cuff{side}", v, f, u, mat, GEAR_RECT["shirt"]))

        # Trouser leg.
        pts, radii = _interp_path(
            [(sx * 0.090, 0, 0.980), (sx * 0.090, 0, 0.920),
             (sx * 0.090, 0, 0.820), (sx * 0.090, 0.004, 0.620),
             (sx * 0.090, 0.006, 0.500), (sx * 0.090, 0.010, 0.320),
             (sx * 0.090, 0.005, 0.150)],
            [0.078, 0.082, 0.086, 0.084, 0.080, 0.080, 0.064],
            max(8, p["leg_sides"] // 2))
        v, f, u = tube_mesh(pts, radii, radii, p["leg_sides"])
        parts.append(create_part(f"Trouser{side}", v, f, u, mat,
                                 GEAR_RECT["trousers"]))
        # Boots.
        boot = [
            {"center": (sx * 0.090, 0.004, 0.300), "rx": 0.070, "ry": 0.074},
            {"center": (sx * 0.090, 0.004, 0.180), "rx": 0.064, "ry": 0.068},
            {"center": (sx * 0.090, -0.006, 0.100), "rx": 0.054, "ry": 0.066},
            {"center": (sx * 0.090, -0.060, 0.070), "rx": 0.049, "ry": 0.052},
            {"center": (sx * 0.090, -0.130, 0.058), "rx": 0.042, "ry": 0.040},
            {"center": (sx * 0.090, -0.176, 0.050), "rx": 0.026, "ry": 0.022},
        ]
        v, f, u = loft_mesh(boot, max(8, p["leg_sides"] // 2))
        parts.append(create_part(f"Boot{side}", v, f, u, mat, GEAR_RECT["boots"]))
        # Sole: a flattened footbed so the ground contact is exactly z = 0.
        v, f, u = ellipsoid_mesh((sx * 0.090, -0.058, 0.026),
                                 (0.046, 0.104, 0.026),
                                 max(12, p["leg_sides"]),
                                 max(6, p["leg_sides"] // 3))
        parts.append(create_part(f"Sole{side}", v, f, u, mat, GEAR_RECT["sole"]))
        if p["detail"]:
            # Laces and eyelets.
            for i in range(5):
                z = 0.120 + i * 0.035
                v, f, u = tube_mesh([(sx * 0.060, -0.045, z),
                                     (sx * 0.120, -0.045, z)],
                                    [0.003, 0.003], [0.003, 0.003], 4)
                parts.append(create_part(f"Lace{side}{i}", v, f, u, mat,
                                         GEAR_RECT["straps"]))

    # Pelvis/trouser seat.
    v, f, u = loft_mesh([
        {"center": (0, 0, 0.790), "rx": 0.156, "ry": 0.132},
        {"center": (0, 0, 0.860), "rx": 0.180, "ry": 0.150},
        {"center": (0, 0, 0.930), "rx": 0.182, "ry": 0.152},
        {"center": (0, 0, 0.985), "rx": 0.160, "ry": 0.132},
        {"center": (0, 0, 1.002), "rx": 0.150, "ry": 0.120},
    ], p["sides"])
    parts.append(create_part("TrouserSeat", v, f, u, mat, GEAR_RECT["trousers"]))

    # Belt.
    v, f, u = loft_mesh([
        {"center": (0, 0, 0.985), "rx": 0.182, "ry": 0.148},
        {"center": (0, 0, 1.034), "rx": 0.178, "ry": 0.144},
    ], max(12, p["sides"] // 2))
    parts.append(create_part("Belt", v, f, u, mat, GEAR_RECT["straps"]))
    if p["detail"]:
        v, f, u = create_box_data((0, -0.118, 1.014), (0.024, 0.010, 0.016))
        parts.append(create_part("BeltBuckle", v, f, u, mat, GEAR_RECT["buckle"]))

    # Shirt placket is painted into the texture; no raised hardware.

    # Left knee brace.
    for z, rx in ((0.552, 0.072), (0.508, 0.074), (0.460, 0.070)):
        v, f, u = loft_mesh([
            {"center": (0.090, 0, z - 0.010), "rx": rx, "ry": rx},
            {"center": (0.090, 0, z + 0.010), "rx": rx, "ry": rx},
        ], max(10, p["leg_sides"] // 2))
        parts.append(create_part(f"BraceRing{z}", v, f, u, mat, GEAR_RECT["brace"]))
    v, f, u = ellipsoid_mesh((0.090, -0.066, 0.508), (0.040, 0.016, 0.050),
                             12, 8)
    parts.append(create_part("BracePad", v, f, u, mat, GEAR_RECT["brace"]))

    # Tidewatch on the left wrist.
    v, f, u = loft_mesh([
        {"center": (0.218, 0, 0.922), "rx": 0.036, "ry": 0.036},
        {"center": (0.218, 0, 0.902), "rx": 0.036, "ry": 0.036},
    ], max(10, p["arm_sides"] // 2))
    parts.append(create_part("WatchStrap", v, f, u, mat, GEAR_RECT["straps"]))
    v, f, u = create_box_data((0.248, -0.004, 0.912), (0.006, 0.017, 0.012))
    parts.append(create_part("WatchCase", v, f, u, mat, GEAR_RECT["metal"]))
    # The 3 mm emissive screen was unreadable at gameplay distance and its
    # bright teal texels bled onto the shoulder through mip/edge filtering,
    # so the watch is finished as a dark glass face set into the case.
    v, f, u = create_box_data((0.253, -0.004, 0.912), (0.0015, 0.013, 0.008))
    parts.append(create_part("WatchGlass", v, f, u, mat, GEAR_RECT["screen"]))

    # Pack: sits against the back, with a top roll and real attachment.
    pack = [
        {"center": (0, 0.148, 1.045), "rx": 0.092, "ry": 0.038},
        {"center": (0, 0.162, 1.145), "rx": 0.128, "ry": 0.048},
        {"center": (0, 0.168, 1.255), "rx": 0.138, "ry": 0.052},
        {"center": (0, 0.160, 1.355), "rx": 0.124, "ry": 0.046},
        {"center": (0, 0.142, 1.420), "rx": 0.088, "ry": 0.034},
    ]
    v, f, u = loft_mesh(pack, max(12, p["sides"] // 2))
    parts.append(create_part("PackBody", v, f, u, mat, GEAR_RECT["pack"]))
    # Top roll.
    if p["detail"]:
        v, f, u = tube_mesh([(-0.082, 0.150, 1.438), (0, 0.152, 1.446),
                             (0.082, 0.150, 1.438)],
                            [0.030, 0.032, 0.030], [0.030, 0.032, 0.030],
                            max(10, p["sides"] // 3))
        parts.append(create_part("PackRoll", v, f, u, mat, GEAR_RECT["pack"]))
    v, f, u = loft_mesh([
        {"center": (0, 0.150, 1.418), "rx": 0.092, "ry": 0.036},
        {"center": (0, 0.140, 1.462), "rx": 0.070, "ry": 0.028},
    ], max(10, p["sides"] // 3))
    parts.append(create_part("PackLid", v, f, u, mat, GEAR_RECT["pack"]))
    for sx in (-1, 1):
        if p["detail"]:
            v, f, u = create_box_data((sx * 0.126, 0.176, 1.185),
                                      (0.020, 0.018, 0.044))
            parts.append(create_part("PackPocket%d" % sx, v, f, u, mat,
                                     GEAR_RECT["pack"]))
        # Short over-shoulder strap that ties the pack to the yoke. It stays
        # on the shoulder so it never floats across the chest.
        v, f, u = tube_mesh(
            [(sx * 0.082, 0.148, 1.440), (sx * 0.090, 0.070, 1.466),
             (sx * 0.088, -0.010, 1.452), (sx * 0.084, -0.062, 1.408)],
            [0.015, 0.016, 0.016, 0.014],
            [0.0030, 0.0034, 0.0034, 0.0030],
            max(6, p["arm_sides"] // 3))
        parts.append(create_part("Strap%d" % sx, v, f, u, mat,
                                 GEAR_RECT["straps"]))

    return join_objects(parts, "GearParts")


def create_box_data(center, size):
    from p01_common import box_mesh
    return box_mesh(center, size)
