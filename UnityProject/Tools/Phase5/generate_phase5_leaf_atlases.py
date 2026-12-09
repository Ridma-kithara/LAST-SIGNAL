#!/usr/bin/env python3
"""LAST SIGNAL Phase 5 - species-specific leaf atlases.

Each 1024x1024 RGBA atlas contains four 512x512 variants of a leaf cluster,
frond or flowering sprig. The Blender vegetation builder maps one cluster card
to one cell, so the same atlas gives four silhouette variants per species.

Original project artwork; no downloaded photographs or textures.
"""

from __future__ import annotations

import hashlib
import json
import math
import random
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / "UnityProject/Assets/_Project/Art/Textures/Phase5/Vegetation"
REGISTER = OUT / "PHASE5_LEAF_ATLAS_REGISTER.json"
CELL = 512
ATLAS = 1024


def rgba(hex_color: str, alpha: int = 255) -> tuple[int, int, int, int]:
    hex_color = hex_color.lstrip("#")
    return (int(hex_color[0:2], 16), int(hex_color[2:4], 16),
            int(hex_color[4:6], 16), alpha)


def mix(a, b, t):
    return tuple(int(a[i] * (1 - t) + b[i] * t) for i in range(4))


def leaf_points(cx, cy, length, width, angle, shape="ovate", curve=0.0):
    pts = []
    steps = 26
    for i in range(steps + 1):
        t = i / steps
        if shape == "lanceolate":
            half = width * (math.sin(math.pi * t) ** 0.65) * (1 - 0.30 * t)
        elif shape == "obovate":
            half = width * (math.sin(math.pi * t) ** 0.55) * (0.55 + 0.75 * t)
        elif shape == "heart":
            half = width * (math.sin(math.pi * t) ** 0.5) * (1.0 + 0.30 * math.sin(math.pi * t))
        elif shape == "fishtail":
            half = width * (0.35 + 0.65 * abs(math.sin(math.pi * 3.0 * t))) * math.sin(math.pi * t) ** 0.5
        else:
            half = width * (math.sin(math.pi * t) ** 0.55)
        x = length * t
        y = -half
        # gentle midrib curve
        y += curve * math.sin(math.pi * t)
        ca, sa = math.cos(angle), math.sin(angle)
        pts.append((cx + x * ca - y * sa, cy + x * sa + y * ca))
    for i in range(steps, -1, -1):
        t = i / steps
        if shape == "lanceolate":
            half = width * (math.sin(math.pi * t) ** 0.65) * (1 - 0.30 * t)
        elif shape == "obovate":
            half = width * (math.sin(math.pi * t) ** 0.55) * (0.55 + 0.75 * t)
        elif shape == "heart":
            half = width * (math.sin(math.pi * t) ** 0.5) * (1.0 + 0.30 * math.sin(math.pi * t))
        elif shape == "fishtail":
            half = width * (0.35 + 0.65 * abs(math.sin(math.pi * 3.0 * t))) * math.sin(math.pi * t) ** 0.5
        else:
            half = width * (math.sin(math.pi * t) ** 0.55)
        x = length * t
        y = half
        y += curve * math.sin(math.pi * t)
        ca, sa = math.cos(angle), math.sin(angle)
        pts.append((cx + x * ca - y * sa, cy + x * sa + y * ca))
    return pts


def draw_leaf(draw: ImageDraw.ImageDraw, cx, cy, length, width, angle,
              color, shape="ovate", curve=0.0, veins=True):
    pts = leaf_points(cx, cy, length, width, angle, shape, curve)
    draw.polygon(pts, fill=color)
    edge = mix(color, rgba("10220f"), 0.45)
    draw.line(pts + [pts[0]], fill=edge, width=1)
    if veins:
        ca, sa = math.cos(angle), math.sin(angle)
        mid = mix(color, rgba("dfe8c0", 150), 0.28)
        # midrib
        p0 = (cx, cy)
        p1 = (cx + length * ca, cy + length * sa)
        draw.line([p0, p1], fill=mid, width=2)
        for i in range(1, 8):
            t = i / 8.0
            base = (cx + length * t * ca, cy + length * t * sa)
            span = width * math.sin(math.pi * t) * 0.72
            for side in (-1, 1):
                tip = (base[0] - span * sa * side + length * 0.10 * ca,
                       base[1] + span * ca * side + length * 0.10 * sa)
                draw.line([base, tip], fill=mix(mid, color, 0.35), width=1)


def draw_palm_frond(draw, cx, cy, length, width, angle, color, fishtail=False):
    ca, sa = math.cos(angle), math.sin(angle)
    rachis = []
    for i in range(20):
        t = i / 19
        bend = math.sin(math.pi * t) * width * 0.55
        rachis.append((cx + length * t * ca - bend * sa,
                       cy + length * t * sa + bend * ca))
    draw.line(rachis, fill=mix(color, rgba("25351b"), 0.35), width=4)
    for i in range(1, 19):
        t = i / 19
        x, y = rachis[i]
        leaf_len = length * (0.23 + 0.15 * math.sin(math.pi * t))
        for side in (-1, 1):
            a = angle + side * (0.95 + 0.18 * math.sin(math.pi * t))
            if fishtail:
                pts = []
                for k in range(7):
                    tt = k / 6
                    hw = leaf_len * 0.10 * (1 + 0.5 * (k % 2))
                    px = x + leaf_len * tt * math.cos(a) - hw * math.sin(a)
                    py = y + leaf_len * tt * math.sin(a) + hw * math.cos(a)
                    pts.append((px, py))
                    pts.append((px + leaf_len * 0.12 * math.cos(a + side * 0.7),
                                py + leaf_len * 0.12 * math.sin(a + side * 0.7)))
                draw.polygon(pts, fill=mix(color, rgba("6c8a3a"), 0.25))
            else:
                draw_leaf(draw, x, y, leaf_len, leaf_len * 0.13, a, color,
                          "lanceolate", 0.0, veins=False)


def draw_cluster(draw, rng, cell_x, cell_y, style, palette):
    cx = cell_x + CELL * 0.5
    cy = cell_y + CELL * 0.55
    base = rgba(palette[0])
    light = rgba(palette[1])
    dark = rgba(palette[2])

    if style == "single_frond":
        # One complete frond per cell, rooted at the bottom of the cell and
        # growing to the top. The card's base then sits on the plant, not in
        # the middle of a transparent square.
        draw_palm_frond(draw, cell_x + CELL * 0.5, cell_y + CELL * 0.95,
                        CELL * 0.88, 105, -math.pi * 0.5 + rng.uniform(-0.08, 0.08),
                        mix(base, light, 0.18), fishtail=False)
        return

    if style in ("palm", "fishtail", "treefern"):
        for i in range(3):
            angle = -0.9 + i * 0.9 + rng.uniform(-0.2, 0.2)
            color = mix(base, light if i % 2 == 0 else dark, rng.uniform(0.0, 0.45))
            draw_palm_frond(draw, cx, cy + 30, 230, 58, angle, color,
                            fishtail=(style == "fishtail"))
        return

    if style == "compound":
        # Palmate kapok leaf: five leaflets from one petiole.
        for i in range(5):
            angle = -1.15 + i * 0.575 + rng.uniform(-0.08, 0.08)
            draw_leaf(draw, cx, cy + 40, rng.uniform(185, 230), 46, angle,
                      mix(base, light, rng.uniform(0.0, 0.35)), "obovate", 0.0)
        draw.line([(cx, cy + 40), (cx, cy - 10)], fill=rgba("4b3a25"), width=4)
        return

    if style == "liana":
        # Pinnate compound leaves along a hanging stem.
        draw.line([(cx, cy - 170), (cx + 15, cy + 150)], fill=rgba("4b3a25"), width=5)
        for i in range(5):
            y = cy - 120 + i * 62
            for side in (-1, 1):
                draw_leaf(draw, cx + 10, y, 110, 28,
                          side * (0.85 + rng.uniform(-0.1, 0.1)),
                          mix(base, light, rng.uniform(0.0, 0.3)), "ovate", 0.0)
        return

    # Broadleaf sprig: 3-6 leaves on a twig.
    twig_end = (cx + rng.uniform(-25, 25), cy - 150)
    draw.line([(cx, cy + 160), twig_end], fill=rgba("4b3a25"), width=5)
    count = 5 if style != "simple" else 3
    for i in range(count):
        t = i / max(count - 1, 1)
        bx = cx + (twig_end[0] - cx) * t
        by = cy + 150 - 300 * t
        angle = -1.2 + 2.4 * ((i + 0.5) / count) + rng.uniform(-0.25, 0.25)
        color = mix(base, light if i % 2 else dark, rng.uniform(0.05, 0.4))
        shape = "lanceolate" if style == "lance" else ("heart" if style == "heart" else "ovate")
        draw_leaf(draw, bx, by, rng.uniform(120, 180), rng.uniform(30, 48),
                  angle, color, shape, 0.0)

    if style == "flower":
        for i in range(3):
            fx = cx + rng.uniform(-120, 120)
            fy = cy + rng.uniform(-80, 100)
            petal = rgba("f2d36a")
            for p in range(5):
                a = p * math.tau / 5
                draw.ellipse([fx + math.cos(a) * 12 - 13, fy + math.sin(a) * 12 - 13,
                              fx + math.cos(a) * 12 + 13, fy + math.sin(a) * 12 + 13],
                             fill=petal)
            draw.ellipse([fx - 8, fy - 8, fx + 8, fy + 8], fill=rgba("8a3a1e"))

    if style == "berry":
        for i in range(7):
            bx = cx + rng.uniform(-150, 150)
            by = cy + rng.uniform(-160, 120)
            draw.ellipse([bx - 7, by - 7, bx + 7, by + 7], fill=rgba("8f1f1a"))


def build_atlas(name, style, palette, seed):
    img = Image.new("RGBA", (ATLAS, ATLAS), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)
    rng = random.Random(seed)
    for row in range(2):
        for col in range(2):
            draw_cluster(draw, rng, col * CELL, row * CELL, style, palette)
    # A very light blur removes hard pixel stairs without softening the silhouette.
    alpha = img.getchannel("A").filter(ImageFilter.GaussianBlur(0.6))
    img.putalpha(alpha)
    OUT.mkdir(parents=True, exist_ok=True)
    path = OUT / f"{name}.png"
    img.save(path)
    return {
        "file": str(path.relative_to(ROOT)),
        "width": ATLAS,
        "height": ATLAS,
        "cells": "2x2",
        "style": style,
        "bytes": path.stat().st_size,
        "sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
        "generator": "UnityProject/Tools/Phase5/generate_phase5_leaf_atlases.py",
        "licence": "Original LAST SIGNAL procedural artwork (project-owned)",
    }


SPECIES = [
    ("TEX_Leaf_Hora_1K", "simple", ("2f5a2a", "6f9440", "1e3d1d"), 11),
    ("TEX_Leaf_Na_1K", "lance", ("244a2c", "5c8a4a", "14301b"), 21),
    ("TEX_Leaf_Jakfruit_1K", "simple", ("2b5527", "5f8a37", "173317"), 31),
    ("TEX_Leaf_Coconut_1K", "palm", ("2d5c2e", "6e9a44", "1b3a1b"), 41),
    ("TEX_Leaf_FishtailPalm_1K", "fishtail", ("24502b", "5f9145", "132f18"), 51),
    ("TEX_Leaf_Kapok_1K", "compound", ("315c2c", "749b4c", "1b391b"), 61),
    ("TEX_Leaf_Mangrove_1K", "lance", ("2a5132", "68924d", "17301d"), 71),
    ("TEX_Leaf_TreeFern_1K", "single_frond", ("2b5a2d", "6d9947", "183619"), 81),
    ("TEX_Leaf_Understory_1K", "simple", ("2e612f", "79a44c", "1b3c1c"), 91),
    ("TEX_Leaf_KingFern_1K", "single_frond", ("2d5f31", "77a04b", "1a3a1c"), 101),
    ("TEX_Leaf_SeaHibiscus_1K", "heart", ("315f2e", "79a44e", "1c3c1c"), 111),
    ("TEX_Leaf_Liana_1K", "liana", ("2f5c2c", "6f9745", "1b381c"), 121),
]


def main():
    records = [build_atlas(name, style, palette, seed)
               for name, style, palette, seed in SPECIES]
    REGISTER.write_text(json.dumps({
        "generated_by": "UnityProject/Tools/Phase5/generate_phase5_leaf_atlases.py",
        "licence": "Original LAST SIGNAL procedural artwork (project-owned)",
        "atlases": records,
    }, indent=2))
    print(f"Wrote {len(records)} leaf atlases")
    for record in records:
        print(f"  {record['file']} {record['bytes']} B")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
