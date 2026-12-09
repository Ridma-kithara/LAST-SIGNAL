#!/usr/bin/env python3
"""LAST SIGNAL P01 - Rowan realistic character texture set.

Generates the P01 PBR texture family used by the Rowan upgrade:

  * TEX_Rowan_Head_4K_{Albedo,Normal,Roughness}.png
  * TEX_Rowan_Body_2K_{Albedo,Normal,Roughness}.png
  * TEX_Rowan_Gear_1K_{Albedo,Normal,Roughness}.png
  * TEX_Rowan_Hair_2K_{Albedo,Normal,Roughness}.png

All maps are original procedural work. No scanned or downloaded likeness,
portrait or third-party texture is used. The UV atlas layout exported to
P01_UV_LAYOUT.json is shared with the Blender generator so mesh UVs and
texture regions stay in sync.

Run with the system Python (PIL + numpy):
  python3 UnityProject/Tools/P01/generate_p01_textures.py
"""

from __future__ import annotations

import json
import math
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = Path("/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
OUT = ROOT / "UnityProject/Assets/_Project/Art/Textures/P01/Character"
LAYOUT_PATH = ROOT / "Assets_Custom/Exports/P01_UV_LAYOUT.json"

# UV atlas rectangles are (u0, v0, u1, v1) with v measured from the bottom,
# matching Blender's UV convention. PIL rows run top-down, so v is flipped
# when painting.
HEAD_ATLAS = {
    "head": (0.02, 0.30, 0.98, 0.98),
    "eye_L": (0.02, 0.02, 0.22, 0.27),
    "eye_R": (0.23, 0.02, 0.43, 0.27),
    "ear": (0.45, 0.02, 0.60, 0.27),
    "lip": (0.62, 0.02, 0.80, 0.16),
    "brow": (0.62, 0.17, 0.80, 0.27),
    "detail": (0.82, 0.02, 0.98, 0.27),
}
BODY_ATLAS = {
    "skin": (0.00, 0.28, 1.00, 1.00),
    "nail": (0.00, 0.02, 0.12, 0.16),
    "hand": (0.13, 0.02, 0.55, 0.16),
    "neck": (0.56, 0.02, 0.78, 0.16),
    "scar": (0.79, 0.02, 0.90, 0.16),
    "detail": (0.91, 0.02, 1.00, 0.16),
}
GEAR_ATLAS = {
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
HAIR_ATLAS = {"hair": (0.0, 0.0, 1.0, 1.0)}


def fbm(shape, scale, octaves=5, seed=0, persistence=0.55):
    """Deterministic fractal value noise in [0, 1]."""
    rng = np.random.default_rng(seed)
    h, w = shape
    total = np.zeros((h, w), dtype=np.float64)
    amp = 1.0
    norm = 0.0
    for octave in range(octaves):
        grid = max(2, int(scale * (2 ** octave)))
        base = rng.random((grid, grid))
        # Bilinear upsample to full size.
        ys = np.linspace(0, grid - 1, h)
        xs = np.linspace(0, grid - 1, w)
        y0 = np.floor(ys).astype(int).clip(0, grid - 1)
        x0 = np.floor(xs).astype(int).clip(0, grid - 1)
        y1 = np.minimum(y0 + 1, grid - 1)
        x1 = np.minimum(x0 + 1, grid - 1)
        fy = (ys - y0)[:, None]
        fx = (xs - x0)[None, :]
        top = base[y0][:, x0] * (1 - fx) + base[y0][:, x1] * fx
        bottom = base[y1][:, x0] * (1 - fx) + base[y1][:, x1] * fx
        total += amp * (top * (1 - fy) + bottom * fy)
        norm += amp
        amp *= persistence
    return total / max(norm, 1e-9)


def smoothstep(a, b, x):
    t = np.clip((x - a) / max(b - a, 1e-9), 0.0, 1.0)
    return t * t * (3.0 - 2.0 * t)


def normal_from_height(height, strength=2.0):
    h = height.astype(np.float64)
    dx = np.gradient(h, axis=1)
    dy = np.gradient(h, axis=0)
    nx = -dx * strength
    ny = dy * strength
    nz = np.ones_like(h)
    length = np.sqrt(nx * nx + ny * ny + nz * nz)
    nx /= length
    ny /= length
    nz /= length
    rgb = np.stack((nx * 0.5 + 0.5, ny * 0.5 + 0.5, nz * 0.5 + 0.5), axis=-1)
    return (rgb * 255.0).clip(0, 255).astype(np.uint8)


def save_set(stem, albedo, normal, roughness):
    OUT.mkdir(parents=True, exist_ok=True)
    Image.fromarray(albedo, "RGB").save(OUT / f"{stem}_Albedo.png", optimize=True)
    Image.fromarray(normal, "RGB").save(OUT / f"{stem}_Normal.png", optimize=True)
    rough = Image.fromarray(roughness, "L")
    rough.save(OUT / f"{stem}_Roughness.png", optimize=True)


def uv_to_px(rect, width, height):
    u0, v0, u1, v1 = rect
    return (
        int(round(u0 * width)),
        int(round((1.0 - v1) * height)),
        int(round(u1 * width)),
        int(round((1.0 - v0) * height)),
    )


def paint_radial(arr, cx, cy, radius, color, strength, rect=None):
    h, w = arr.shape[:2]
    y0, y1 = 0, h
    x0, x1 = 0, w
    if rect is not None:
        x0, y0, x1, y1 = uv_to_px(rect, w, h)
    ys, xs = np.mgrid[y0:y1, x0:x1]
    d = np.sqrt((xs - cx) ** 2 + (ys - cy) ** 2) / max(radius, 1.0)
    weight = np.clip(1.0 - d, 0.0, 1.0) * strength
    region = arr[y0:y1, x0:x1].astype(np.float64)
    target = np.array(color, dtype=np.float64)
    region = region * (1.0 - weight[..., None]) + target * weight[..., None]
    arr[y0:y1, x0:x1] = region.clip(0, 255).astype(np.uint8)


def paint_ellipse(mask, rect, cx, cy, rx, ry, value):
    h, w = mask.shape
    x0, y0, x1, y1 = uv_to_px(rect, w, h)
    ys, xs = np.mgrid[y0:y1, x0:x1]
    d = ((xs - cx) / max(rx, 1.0)) ** 2 + ((ys - cy) / max(ry, 1.0)) ** 2
    inside = d <= 1.0
    mask[y0:y1, x0:x1][inside] = value


def draw_polyline_uv(arr, rect, pts, color, alpha, width=1.0):
    """Draw a soft polyline in atlas-relative UV space."""
    h, w = arr.shape[:2]
    x0, y0, x1, y1 = uv_to_px(rect, w, h)
    px = [(x0 + u * (x1 - x0), y0 + (1.0 - v) * (y1 - y0)) for u, v in pts]
    for i in range(len(px) - 1):
        ax, ay = px[i]
        bx, by = px[i + 1]
        steps = max(2, int(max(abs(bx - ax), abs(by - ay))))
        for step in range(steps + 1):
            t = step / steps
            x = ax + (bx - ax) * t
            y = ay + (by - ay) * t
            r = max(1.0, width)
            xa = max(0, int(x - r))
            xb = min(w, int(x + r + 1))
            ya = max(0, int(y - r))
            yb = min(h, int(y + r + 1))
            if xa >= xb or ya >= yb:
                continue
            ys, xs = np.mgrid[ya:yb, xa:xb]
            d = np.sqrt((xs - x) ** 2 + (ys - y) ** 2)
            wt = np.clip(1.0 - d / max(r, 1e-6), 0.0, 1.0) * alpha
            region = arr[ya:yb, xa:xb].astype(np.float64)
            target = np.array(color, dtype=np.float64)
            arr[ya:yb, xa:xb] = (
                region * (1.0 - wt[..., None]) + target * wt[..., None]
            ).clip(0, 255).astype(np.uint8)


def head_textures(size=4096):
    h = w = size
    skin = np.array([188, 146, 116], dtype=np.float64)
    grain = fbm((h, w), 8, 6, seed=11)
    pores = fbm((h, w), 140, 4, seed=12, persistence=0.5)
    albedo = np.zeros((h, w, 3), dtype=np.float64)
    albedo[..., 0] = skin[0] + (grain - 0.5) * 13 + (pores - 0.5) * 5
    albedo[..., 1] = skin[1] + (grain - 0.5) * 11 + (pores - 0.5) * 4
    albedo[..., 2] = skin[2] + (grain - 0.5) * 9 + (pores - 0.5) * 4

    # Face region. Pixel positions are derived from the shared UV rectangle so
    # the same layout drives the mesh UVs. The face is centred on u = 0.5 and
    # v maps linearly to the head's polar angle.
    head_rect = HEAD_ATLAS["head"]
    hx0, hy0, hx1, hy1 = uv_to_px(head_rect, w, h)
    def face_px(u, v):
        # u,v are within the head rect in [0,1].
        return hx0 + u * (hx1 - hx0), hy0 + (1.0 - v) * (hy1 - hy0)

    # Warmth on cheeks, nose and ears.
    for u, v, rx, ry, color, s in (
        (0.435, 0.445, 0.075, 0.045, (196, 132, 116), 0.30),
        (0.565, 0.445, 0.075, 0.045, (196, 132, 116), 0.30),
        (0.500, 0.405, 0.045, 0.030, (198, 132, 112), 0.26),
        (0.500, 0.330, 0.030, 0.018, (172, 116, 96), 0.14),
    ):
        cx, cy = face_px(u, v)
        paint_radial(albedo, cx, cy, rx * (hx1 - hx0), color, s, rect=head_rect)

    # Eye sockets: a soft cool shadow under the brow.
    for u in (0.435, 0.565):
        cx, cy = face_px(u, 0.505)
        paint_radial(albedo, cx, cy, 0.060 * (hx1 - hx0), (150, 112, 96), 0.18,
                     rect=head_rect)

    # A few faint freckles across the nose and cheeks.
    rng = np.random.default_rng(21)
    for _ in range(700):
        u = rng.normal(0.5, 0.08)
        v = rng.normal(0.42, 0.035)
        if abs(u - 0.5) > 0.006 or v > 0.40:
            cx, cy = face_px(u, v)
            r = rng.uniform(0.6, 1.9)
            paint_radial(albedo, cx, cy, r, (138, 92, 70), rng.uniform(0.08, 0.22),
                         rect=head_rect)

    # Age and expression detail: forehead creases, crow's feet, under-eye
    # shadow, nasolabial folds, eyelid creases, nostrils and the mouth line.
    wrinkle = (150, 106, 88)
    for v0, amp in ((0.635, 0.0016), (0.612, 0.0022), (0.590, 0.0012)):
        pts = [(u, v0 + amp * math.sin((u - 0.44) * 34.0))
               for u in np.linspace(0.437, 0.563, 13)]
        draw_polyline_uv(albedo, head_rect, pts, wrinkle, 0.22, 1.4)
    for sx, u in ((-1, 0.432), (1, 0.568)):
        for k in range(3):
            pts = [(u - sx * 0.004 * k, 0.505 + 0.004 * k + 0.010 * j / 4.0)
                   for j in range(5)]
            draw_polyline_uv(albedo, head_rect, pts, wrinkle, 0.18, 1.1)
        # Under-eye shadow.
        cx, cy = face_px(u, 0.470)
        paint_radial(albedo, cx, cy, 0.035 * (hx1 - hx0), (146, 108, 98), 0.16,
                     rect=head_rect)
        # Eyelid crease.
        pts = [(u - 0.020 + 0.040 * j / 8.0,
                0.517 + 0.0035 * math.sin(math.pi * j / 8.0))
               for j in range(9)]
        draw_polyline_uv(albedo, head_rect, pts, wrinkle, 0.28, 1.2)
        # Nasolabial fold.
        pts = [(u - sx * 0.006, 0.420 - 0.070 * j / 8.0)
               for j in range(9)]
        draw_polyline_uv(albedo, head_rect, pts, wrinkle, 0.18, 1.3)
        # Nostril shadow.
        cx, cy = face_px(0.5 + sx * 0.030, 0.402)
        paint_radial(albedo, cx, cy, 0.012 * (hx1 - hx0), (92, 62, 54), 0.38,
                     rect=head_rect)
    # Philtrum and mouth line.
    draw_polyline_uv(albedo, head_rect,
                     [(0.500, 0.375 - 0.035 * j / 6.0) for j in range(7)],
                     (138, 94, 82), 0.16, 1.1)
    draw_polyline_uv(albedo, head_rect,
                     [(0.441 + 0.118 * j / 14.0,
                       0.320 + 0.0022 * math.sin(math.pi * j / 14.0))
                      for j in range(15)],
                     (96, 56, 52), 0.34, 1.4)
    # Warmth on the nose and a cool shadow under the jaw.
    cx, cy = face_px(0.500, 0.418)
    paint_radial(albedo, cx, cy, 0.030 * (hx1 - hx0), (200, 140, 118), 0.18,
                 rect=head_rect)

    # Ear region base.
    ear_rect = HEAD_ATLAS["ear"]
    ex0, ey0, ex1, ey1 = uv_to_px(ear_rect, w, h)
    albedo[ey0:ey1, ex0:ex1] *= np.array([1.0, 0.94, 0.92])

    # Eye patches: sclera, iris, pupil, limbal ring, catchlight, veins.
    for key, iris_rgb in (("eye_L", (92, 112, 74)), ("eye_R", (86, 106, 70))):
        rect = HEAD_ATLAS[key]
        paint_eye(albedo, rect, iris_rgb, rng)

    # Brow/lip/ear/detail regions get usable base colour so any stray island
    # samples a plausible value.
    for key, tint in (("brow", (52, 38, 30)), ("lip", (150, 82, 78)),
                      ("detail", (196, 154, 126))):
        x0, y0, x1, y1 = uv_to_px(HEAD_ATLAS[key], w, h)
        albedo[y0:y1, x0:x1] = albedo[y0:y1, x0:x1] * 0.35 + np.array(tint) * 0.65

    albedo = np.clip(albedo, 0, 255).astype(np.uint8)

    height = fbm((h, w), 60, 5, seed=31, persistence=0.5) * 0.32
    height += fbm((h, w), 240, 3, seed=32, persistence=0.5) * 0.24
    height += fbm((h, w), 900, 2, seed=33, persistence=0.5) * 0.10
    normal = normal_from_height(height, strength=0.85)

    rough = 0.53 + (pores - 0.5) * 0.08 + (grain - 0.5) * 0.04
    # Lips slightly glossier, eyes wet.
    for key, value in (("lip", 0.32), ("eye_L", 0.08), ("eye_R", 0.08)):
        x0, y0, x1, y1 = uv_to_px(HEAD_ATLAS[key], w, h)
        rough[y0:y1, x0:x1] = value
    rough = (np.clip(rough, 0.08, 0.9) * 255).astype(np.uint8)
    return albedo, normal, rough


def draw_line_soft(arr, cx, cy, dx, dy, color, alpha):
    h, w = arr.shape[:2]
    steps = max(2, int(max(abs(dx), abs(dy))))
    for i in range(steps + 1):
        t = i / steps
        x = int(cx + dx * (t - 0.5))
        y = int(cy + dy * (t - 0.5))
        if 0 <= x < w and 0 <= y < h:
            arr[y, x] = arr[y, x] * (1 - alpha) + np.array(color) * alpha


def paint_lips(albedo, face_px, head_w, head_h):
    cx, cy = face_px(0.5, 0.525)
    rx = head_w * 0.075
    ry = head_h * 0.030
    ys, xs = np.mgrid[0:albedo.shape[0], 0:albedo.shape[1]]
    d = ((xs - cx) / rx) ** 2 + ((ys - cy) / ry) ** 2
    inside = d <= 1.0
    # Upper lip slightly darker, lower lip warmer.
    shade = np.clip(1.0 - d, 0, 1)
    lip = np.zeros_like(albedo, dtype=np.float64)
    lip[..., 0] = 142 + shade * 34
    lip[..., 1] = 76 + shade * 22
    lip[..., 2] = 72 + shade * 20
    blend = inside[..., None] * 0.88
    albedo[:] = albedo * (1 - blend) + lip * blend
    # Vermilion border.
    border = (d > 0.78) & (d <= 1.0)
    albedo[border] *= 0.82


def apply_lip_relief(height, atlas, face_px):
    h, w = height.shape
    cx, cy = face_px(0.5, 0.525)
    ys, xs = np.mgrid[0:h, 0:w]
    d = np.sqrt(((xs - cx) / (w * 0.000018)) ** 2 + ((ys - cy) / (h * 0.000011)) ** 2)
    height += np.clip(1.0 - d, 0, 1) * 0.35
    return height


def paint_eye(albedo, rect, iris_rgb, rng):
    h, w = albedo.shape[:2]
    x0, y0, x1, y1 = uv_to_px(rect, w, h)
    cw, ch = x1 - x0, y1 - y0
    ys, xs = np.mgrid[0:h, 0:w]
    cx, cy = x0 + cw / 2.0, y0 + ch / 2.0
    # Sclera.
    albedo[y0:y1, x0:x1] = np.array([214, 208, 199])
    # Veins.
    for _ in range(16):
        angle = rng.uniform(0, math.tau)
        length = rng.uniform(0.25, 0.5) * min(cw, ch)
        draw_line_soft(albedo, cx, cy, math.cos(angle) * length,
                       math.sin(angle) * length, (196, 132, 128), 0.16)
    # Iris.
    iris_r = min(cw, ch) * 0.40
    d = np.sqrt((xs - cx) ** 2 + (ys - cy) ** 2)
    iris = d <= iris_r
    fibers = fbm((h, w), 180, 3, seed=41, persistence=0.5)
    for i, channel in enumerate(iris_rgb):
        channel_arr = np.full((h, w), channel, dtype=np.float64)
        albedo[..., i][iris] = channel_arr[iris] * (0.62 + fibers[iris] * 0.72)
    # Limbal ring.
    limbal = (d > iris_r * 0.90) & (d <= iris_r)
    albedo[limbal] *= 0.45
    # Pupil.
    pupil = d <= iris_r * 0.42
    albedo[pupil] = np.array([8, 7, 6])
    # Catchlight.
    paint_radial(albedo, cx - iris_r * 0.35, cy - iris_r * 0.35,
                 iris_r * 0.20, (255, 255, 255), 0.95, rect=rect)
    paint_radial(albedo, cx + iris_r * 0.30, cy + iris_r * 0.28,
                 iris_r * 0.10, (235, 240, 240), 0.55, rect=rect)


def body_textures(size=2048):
    h = w = size
    base = np.array([184, 141, 112], dtype=np.float64)
    grain = fbm((h, w), 8, 6, seed=101)
    pores = fbm((h, w), 160, 4, seed=102, persistence=0.5)
    albedo = np.zeros((h, w, 3), dtype=np.float64)
    albedo[..., 0] = base[0] + (grain - 0.5) * 12 + (pores - 0.5) * 5
    albedo[..., 1] = base[1] + (grain - 0.5) * 10 + (pores - 0.5) * 4
    albedo[..., 2] = base[2] + (grain - 0.5) * 8 + (pores - 0.5) * 3

    # Hands and neck get slightly warmer skin; nails are painted pale.
    for key, tint in (("hand", (196, 150, 120)), ("neck", (188, 144, 114)),
                      ("scar", (196, 170, 152))):
        x0, y0, x1, y1 = uv_to_px(BODY_ATLAS[key], w, h)
        albedo[y0:y1, x0:x1] = albedo[y0:y1, x0:x1] * 0.5 + np.array(tint) * 0.5

    nails = BODY_ATLAS["nail"]
    x0, y0, x1, y1 = uv_to_px(nails, w, h)
    albedo[y0:y1, x0:x1] = np.array([214, 182, 168])

    # Hand creases, knuckle lines and wrist crease.
    hand = BODY_ATLAS["hand"]
    for j in range(3):
        pts = [(0.10 + 0.35 * k / 12.0, 0.28 + 0.16 * j + 0.012 * math.sin(k))
               for k in range(13)]
        draw_polyline_uv(albedo, hand, pts, (150, 104, 86), 0.20, 1.2)
    for k in range(4):
        pts = [(0.14 + 0.07 * k, 0.30 + 0.34 * j / 10.0) for j in range(11)]
        draw_polyline_uv(albedo, hand, pts, (152, 108, 90), 0.18, 1.1)
    pts = [(0.10 + 0.38 * k / 12.0, 0.620 + 0.004 * math.sin(k))
           for k in range(13)]
    draw_polyline_uv(albedo, hand, pts, (148, 102, 86), 0.24, 1.3)
    # Nail beds are slightly pink with a pale lunula.
    x0, y0, x1, y1 = uv_to_px(BODY_ATLAS["nail"], w, h)
    albedo[y0:y1, x0:x1] = np.array([216, 182, 172])
    albedo[y0:y0 + (y1 - y0) // 5, x0:x1] = np.array([232, 214, 206])

    albedo = np.clip(albedo, 0, 255).astype(np.uint8)
    height = fbm((h, w), 70, 5, seed=111) * 0.45 + fbm((h, w), 260, 3, seed=112) * 0.25
    height += fbm((h, w), 780, 2, seed=113) * 0.12
    normal = normal_from_height(height, strength=0.75)
    rough = (np.clip(0.55 + (pores - 0.5) * 0.10, 0.2, 0.9) * 255).astype(np.uint8)
    return albedo, normal, rough


def gear_textures(size=1024):
    h = w = size
    albedo = np.zeros((h, w, 3), dtype=np.float64)

    # Shirt: olive field canvas with a visible weave and worn seams.
    shirt = GEAR_ATLAS["shirt"]
    x0, y0, x1, y1 = uv_to_px(shirt, w, h)
    weave = fbm((h, w), 240, 3, seed=201, persistence=0.5)
    dirt = fbm((h, w), 14, 4, seed=202)
    albedo[y0:y1, x0:x1, 0] = 92 + (weave[y0:y1, x0:x1] - 0.5) * 20 + dirt[y0:y1, x0:x1] * 14
    albedo[y0:y1, x0:x1, 1] = 102 + (weave[y0:y1, x0:x1] - 0.5) * 20 + dirt[y0:y1, x0:x1] * 12
    albedo[y0:y1, x0:x1, 2] = 72 + (weave[y0:y1, x0:x1] - 0.5) * 16 + dirt[y0:y1, x0:x1] * 9

    # Trousers: dark canvas with cargo-pocket panels and knee wear.
    trouser = GEAR_ATLAS["trousers"]
    x0, y0, x1, y1 = uv_to_px(trouser, w, h)
    weave2 = fbm((h, w), 200, 3, seed=211, persistence=0.5)
    albedo[y0:y1, x0:x1, 0] = 66 + (weave2[y0:y1, x0:x1] - 0.5) * 16
    albedo[y0:y1, x0:x1, 1] = 64 + (weave2[y0:y1, x0:x1] - 0.5) * 15
    albedo[y0:y1, x0:x1, 2] = 58 + (weave2[y0:y1, x0:x1] - 0.5) * 14
    # Pocket rectangle.
    px0, py0, px1, py1 = uv_to_px((trouser[0] + 0.08, trouser[1] + 0.10,
                                   trouser[0] + 0.22, trouser[1] + 0.30), w, h)
    albedo[py0:py1, px0:px1] *= 0.78

    # Boots: dark oiled leather.
    boots = GEAR_ATLAS["boots"]
    x0, y0, x1, y1 = uv_to_px(boots, w, h)
    grain = fbm((h, w), 90, 5, seed=221)
    albedo[y0:y1, x0:x1, 0] = 58 + (grain[y0:y1, x0:x1] - 0.5) * 26
    albedo[y0:y1, x0:x1, 1] = 44 + (grain[y0:y1, x0:x1] - 0.5) * 20
    albedo[y0:y1, x0:x1, 2] = 34 + (grain[y0:y1, x0:x1] - 0.5) * 16

    # Sole: dark rubber.
    x0, y0, x1, y1 = uv_to_px(GEAR_ATLAS["sole"], w, h)
    albedo[y0:y1, x0:x1] = np.array([34, 32, 29])

    # Pack: waxed canvas, buckles and pockets.
    pack = GEAR_ATLAS["pack"]
    x0, y0, x1, y1 = uv_to_px(pack, w, h)
    pack_noise = fbm((h, w), 40, 5, seed=231)
    albedo[y0:y1, x0:x1, 0] = 88 + (pack_noise[y0:y1, x0:x1] - 0.5) * 22
    albedo[y0:y1, x0:x1, 1] = 78 + (pack_noise[y0:y1, x0:x1] - 0.5) * 20
    albedo[y0:y1, x0:x1, 2] = 52 + (pack_noise[y0:y1, x0:x1] - 0.5) * 16

    # Straps: woven webbing.
    x0, y0, x1, y1 = uv_to_px(GEAR_ATLAS["straps"], w, h)
    albedo[y0:y1, x0:x1] = np.array([70, 74, 52])

    # Metal: dark anodised steel with scratches.
    x0, y0, x1, y1 = uv_to_px(GEAR_ATLAS["metal"], w, h)
    metal = fbm((h, w), 30, 4, seed=241)
    albedo[y0:y1, x0:x1, 0] = 52 + metal[y0:y1, x0:x1] * 30
    albedo[y0:y1, x0:x1, 1] = 56 + metal[y0:y1, x0:x1] * 30
    albedo[y0:y1, x0:x1, 2] = 60 + metal[y0:y1, x0:x1] * 30

    # Watch glass: dark blue-grey with a faint teal rim. No bright emissive
    # fill, so edge filtering cannot bleed a cyan patch onto nearby gear.
    x0, y0, x1, y1 = uv_to_px(GEAR_ATLAS["screen"], w, h)
    albedo[y0:y1, x0:x1] = np.array([20, 34, 38])
    rim = max(2, min(x1 - x0, y1 - y0) // 12)
    albedo[y0:y0 + rim, x0:x1] = np.array([30, 62, 64])
    albedo[y1 - rim:y1, x0:x1] = np.array([30, 62, 64])
    albedo[y0:y1, x0:x0 + rim] = np.array([30, 62, 64])
    albedo[y0:y1, x1 - rim:x1] = np.array([30, 62, 64])
    # Brace: matte composite.
    x0, y0, x1, y1 = uv_to_px(GEAR_ATLAS["brace"], w, h)
    albedo[y0:y1, x0:x1] = np.array([38, 41, 43])
    x0, y0, x1, y1 = uv_to_px(GEAR_ATLAS["buckle"], w, h)
    albedo[y0:y1, x0:x1] = np.array([96, 88, 70])
    x0, y0, x1, y1 = uv_to_px(GEAR_ATLAS["collar"], w, h)
    albedo[y0:y1, x0:x1] = np.array([78, 88, 62])
    x0, y0, x1, y1 = uv_to_px(GEAR_ATLAS["pocket"], w, h)
    albedo[y0:y1, x0:x1] = np.array([82, 92, 66])

    # Stitching, seams, pocket edges and edge wear.
    for rect, color, alpha, inset in (
            (GEAR_ATLAS["shirt"], (156, 158, 128), 0.32, 0.012),
            (GEAR_ATLAS["trousers"], (128, 126, 110), 0.30, 0.012),
            (GEAR_ATLAS["pack"], (150, 138, 108), 0.30, 0.012),
            (GEAR_ATLAS["straps"], (140, 142, 112), 0.28, 0.012)):
        u0, v0, u1, v1 = rect
        pts = [(u0 + inset, v0 + inset), (u1 - inset, v0 + inset),
               (u1 - inset, v1 - inset), (u0 + inset, v1 - inset),
               (u0 + inset, v0 + inset)]
        draw_polyline_uv(albedo, rect, [(u, v) for u, v in pts], color,
                         alpha, 1.1)
    # Trouser pocket outline and knee wear.
    trouser = GEAR_ATLAS["trousers"]
    draw_polyline_uv(albedo, trouser,
                     [(0.10, 0.62), (0.34, 0.62), (0.34, 0.78), (0.10, 0.78)],
                     (120, 116, 100), 0.30, 1.2)
    for u, v, rad, strength in ((0.25, 0.28, 0.10, 0.22), (0.75, 0.28, 0.10, 0.22),
                                (0.25, 0.82, 0.08, 0.18), (0.75, 0.82, 0.08, 0.18)):
        cx, cy = uv_to_px(trouser, w, h)[0] + u * (uv_to_px(trouser, w, h)[2] - uv_to_px(trouser, w, h)[0]), uv_to_px(trouser, w, h)[1] + (1.0 - v) * (uv_to_px(trouser, w, h)[3] - uv_to_px(trouser, w, h)[1])
        paint_radial(albedo, cx, cy, rad * w, (122, 116, 98), strength,
                     rect=trouser)
    # Boot welt and leather creases.
    boots = GEAR_ATLAS["boots"]
    draw_polyline_uv(albedo, boots,
                     [(0.06, 0.70), (0.94, 0.70)], (110, 88, 68), 0.35, 1.3)
    for j in range(4):
        pts = [(0.10 + 0.80 * k / 10.0, 0.24 + 0.10 * j + 0.02 * math.sin(k))
               for k in range(11)]
        draw_polyline_uv(albedo, boots, pts, (40, 30, 24), 0.22, 1.1)

    albedo = np.clip(albedo, 0, 255).astype(np.uint8)
    height = fbm((h, w), 90, 5, seed=251) * 0.35 + fbm((h, w), 300, 3, seed=252) * 0.25
    height += fbm((h, w), 1000, 2, seed=253) * 0.12
    normal = normal_from_height(height, strength=1.05)
    rough = np.full((h, w), 0.68, dtype=np.float64)
    x0, y0, x1, y1 = uv_to_px(GEAR_ATLAS["metal"], w, h)
    rough[y0:y1, x0:x1] = 0.34
    x0, y0, x1, y1 = uv_to_px(GEAR_ATLAS["screen"], w, h)
    rough[y0:y1, x0:x1] = 0.08
    x0, y0, x1, y1 = uv_to_px(GEAR_ATLAS["boots"], w, h)
    rough[y0:y1, x0:x1] = 0.45
    rough = (np.clip(rough + (height - 0.5) * 0.06, 0.05, 0.95) * 255).astype(np.uint8)
    return albedo, normal, rough


def hair_textures(size=2048):
    h = w = size
    base = np.array([44, 31, 24], dtype=np.float64)
    streaks = fbm((h * 1, w), 12, 5, seed=301)
    fine = fbm((h, w), 220, 4, seed=302, persistence=0.5)
    albedo = np.zeros((h, w, 3), dtype=np.float64)
    albedo[..., 0] = base[0] + (streaks - 0.5) * 30 + (fine - 0.5) * 14
    albedo[..., 1] = base[1] + (streaks - 0.5) * 24 + (fine - 0.5) * 12
    albedo[..., 2] = base[2] + (streaks - 0.5) * 20 + (fine - 0.5) * 10
    # Directional highlights running down the strands.
    ys = np.linspace(0, 1, h)[:, None]
    highlight = (np.sin((np.linspace(0, 1, w)[None, :] * 70 + ys * 3) * math.pi) * 0.5 + 0.5)
    albedo[..., 0] += highlight * 18
    albedo[..., 1] += highlight * 13
    albedo[..., 2] += highlight * 9
    albedo = np.clip(albedo, 0, 255).astype(np.uint8)

    height = np.zeros((h, w), dtype=np.float64)
    for i in range(90):
        rng = np.random.default_rng(400 + i)
        x = rng.uniform(0, w)
        amp = rng.uniform(2, 7)
        phase = rng.uniform(0, math.tau)
        width = rng.uniform(1.5, 5.0)
        xs = (np.arange(w)[None, :] - x)
        strand = np.exp(-(xs ** 2) / (2 * width ** 2))
        height += strand * (np.sin(np.arange(h)[:, None] * rng.uniform(0.02, 0.08) + phase) * amp)
    height = (height - height.min()) / max(height.max() - height.min(), 1e-9)
    normal = normal_from_height(height, strength=1.15)
    rough = (np.clip(0.66 + (fine - 0.5) * 0.20, 0.30, 0.92) * 255).astype(np.uint8)
    return albedo, normal, rough


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    print("P01 textures ->", OUT)
    albedo, normal, rough = head_textures(4096)
    save_set("TEX_Rowan_Head_4K", albedo, normal, rough)
    print("  head 4K done")
    albedo, normal, rough = body_textures(2048)
    save_set("TEX_Rowan_Body_2K", albedo, normal, rough)
    print("  body 2K done")
    albedo, normal, rough = gear_textures(1024)
    save_set("TEX_Rowan_Gear_1K", albedo, normal, rough)
    print("  gear 1K done")
    albedo, normal, rough = hair_textures(2048)
    save_set("TEX_Rowan_Hair_2K", albedo, normal, rough)
    print("  hair 2K done")
    LAYOUT_PATH.parent.mkdir(parents=True, exist_ok=True)
    LAYOUT_PATH.write_text(json.dumps({
        "generated_by": "UnityProject/Tools/P01/generate_p01_textures.py",
        "note": "Rectangles are (u0,v0,u1,v1) in Blender UV space.",
        "head": HEAD_ATLAS,
        "body": BODY_ATLAS,
        "gear": GEAR_ATLAS,
        "hair": HAIR_ATLAS,
    }, indent=2))
    print("layout ->", LAYOUT_PATH)


if __name__ == "__main__":
    main()
