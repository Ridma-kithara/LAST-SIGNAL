#!/usr/bin/env python3
"""Generate the original alpha-cut foliage textures used by the HD vegetation.

Everything is drawn from primitives here; no photographed leaf cutout or
third-party alpha atlas is used. The textures are deliberately neutral enough
to accept the per-material green tint in Unity.

Run:
    python3 UnityProject/Tools/Blender/generate_foliage_textures.py
"""

from __future__ import annotations

import math
import os
import random

from PIL import Image, ImageDraw, ImageFilter

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
OUT = os.path.join(ROOT, "UnityProject/Assets/_Project/Art/Textures/Custom")


def leaf_polygon(cx, cy, length, width, angle, droop=0.18):
    """A pointed leaf outline with a slight midrib fold."""
    top = []
    bottom = []
    steps = 14
    for i in range(steps + 1):
        t = i / steps
        x = (t - 0.5) * length
        y = math.sin(t * math.pi) * width * 0.5
        # Bend the leaf along its length so the silhouette is not a plain oval.
        y += math.sin(t * math.pi) * width * 0.16
        y -= droop * (t * t) * width
        top.append((x, y))
        bottom.append((x, -y))
    points = top + bottom[::-1]
    ca, sa = math.cos(angle), math.sin(angle)
    return [(cx + x * ca - y * sa, cy + x * sa + y * ca) for x, y in points]


def draw_leaf(draw, cx, cy, length, width, angle, fill, vein):
    draw.polygon(leaf_polygon(cx, cy, length, width, angle), fill=fill)
    # Midrib, drawn slightly darker than the leaf.
    ca, sa = math.cos(angle), math.sin(angle)
    x0, y0 = cx - length * 0.42 * ca, cy - length * 0.42 * sa
    x1, y1 = cx + length * 0.42 * ca, cy + length * 0.42 * sa
    draw.line((x0, y0, x1, y1), fill=vein, width=max(1, int(length * 0.022)))


def leaf_cluster(seed=7, size=1024, leaves=58, spread=1.0):
    rng = random.Random(seed)
    image = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    palette = [
        (54, 91, 42), (63, 105, 48), (78, 121, 54), (92, 135, 60),
        (109, 151, 70), (69, 112, 57), (83, 126, 51), (121, 157, 78),
    ]
    vein = (39, 73, 35)
    for index in range(leaves):
        angle = rng.uniform(0, math.tau)
        radius = (rng.random() ** 0.55) * size * 0.36 * spread
        cx = size * 0.5 + math.cos(angle) * radius
        cy = size * 0.5 + math.sin(angle) * radius
        length = rng.uniform(0.13, 0.24) * size
        width = length * rng.uniform(0.34, 0.48)
        facing = angle + rng.uniform(-0.9, 0.9)
        draw_leaf(draw, cx, cy, length, width, facing,
                  rng.choice(palette), vein)
    # A few darker leaves behind to fake depth.
    for index in range(leaves // 5):
        angle = rng.uniform(0, math.tau)
        radius = rng.uniform(0.20, 0.39) * size
        cx = size * 0.5 + math.cos(angle) * radius
        cy = size * 0.5 + math.sin(angle) * radius
        length = rng.uniform(0.12, 0.20) * size
        draw_leaf(draw, cx, cy, length, length * 0.4,
                  angle, (35, 64, 31), (26, 49, 24))
    # Soften only the alpha edge a touch; keeping the interior crisp preserves
    # the cutout at gameplay distance.
    alpha = image.getchannel("A").filter(ImageFilter.GaussianBlur(0.6))
    image.putalpha(alpha)
    return image


def palm_frond(size=(1024, 512), seed=11):
    rng = random.Random(seed)
    width, height = size
    image = Image.new("RGBA", size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    cx = width * 0.5
    # Rachis curves from the crown at the bottom to the tip at the top.
    base = (cx, height * 0.97)
    tip = (cx + width * 0.02, height * 0.04)
    draw.line((base[0], base[1], tip[0], tip[1]), fill=(89, 105, 54),
              width=max(3, int(width * 0.008)))
    count = 24
    for i in range(count):
        t = (i + 1) / (count + 1)
        y = base[1] + (tip[1] - base[1]) * t
        taper = math.sin(t * math.pi) ** 0.55
        length = width * 0.30 * (0.45 + taper)
        for side in (-1, 1):
            # Leaflets point up and outward toward the tip, with a slight
            # upward sweep near the base and a flatter angle near the top.
            angle = math.atan2(tip[1] - base[1], tip[0] - base[0])
            angle += side * math.radians(48 + 10 * (1.0 - t))
            leaf_len = length * rng.uniform(0.78, 1.02)
            colour = (
                48 + int(38 * t), 88 + int(45 * t), 42 + int(22 * t), 255)
            draw_leaf(draw, cx + side * width * 0.006, y, leaf_len,
                      leaf_len * 0.075, angle, colour, (38, 74, 35))
    alpha = image.getchannel("A").filter(ImageFilter.GaussianBlur(0.5))
    image.putalpha(alpha)
    return image


def fern_frond(size=(768, 768), seed=21):
    rng = random.Random(seed)
    image = Image.new("RGBA", size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    width, height = size
    cx = width * 0.5
    base = (cx, height * 0.96)
    tip = (cx, height * 0.06)
    draw.line((base[0], base[1], tip[0], tip[1]), fill=(60, 96, 48),
              width=4)
    count = 18
    for i in range(count):
        t = (i + 1) / (count + 1)
        y = base[1] + (tip[1] - base[1]) * t
        taper = math.sin(t * math.pi) ** 0.65
        for side in (-1, 1):
            length = width * 0.28 * (0.45 + taper)
            angle = math.atan2(tip[1] - base[1], tip[0] - base[0])
            angle += side * math.radians(52 + 8 * (1.0 - t))
            colour = (42 + int(30 * t), 82 + int(38 * t), 42, 255)
            draw_leaf(draw, cx + side * 2, y, length, length * 0.09,
                      angle, colour, (34, 67, 34))
    alpha = image.getchannel("A").filter(ImageFilter.GaussianBlur(0.55))
    image.putalpha(alpha)
    return image


def grass_card(size=(512, 512), seed=31):
    rng = random.Random(seed)
    image = Image.new("RGBA", size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    width, height = size
    palette = [(61, 104, 45), (74, 118, 50), (88, 133, 57), (101, 144, 63),
               (54, 92, 41), (80, 126, 53)]
    for i in range(34):
        x = rng.uniform(width * 0.12, width * 0.88)
        h = rng.uniform(height * 0.35, height * 0.92)
        lean = rng.uniform(-0.22, 0.22) * width
        colour = rng.choice(palette)
        points = []
        steps = 8
        for j in range(steps + 1):
            t = j / steps
            px = x + lean * (t ** 1.6)
            py = height - h * t
            points.append((px, py))
        for side in (-1, 1):
            edge = []
            for j in range(steps + 1):
                t = j / steps
                half = width * 0.012 * (1.0 - t * 0.95)
                edge.append((x + lean * (t ** 1.6) + side * half,
                             height - h * t))
            if side < 0:
                points = edge + points[::-1]
            else:
                points = points + edge[::-1]
            break
        draw.polygon(points, fill=colour)
    alpha = image.getchannel("A").filter(ImageFilter.GaussianBlur(0.45))
    image.putalpha(alpha)
    return image


def atlas(images, columns, rows, cell_size):
    width, height = cell_size[0] * columns, cell_size[1] * rows
    sheet = Image.new("RGBA", (width, height), (0, 0, 0, 0))
    for index, image in enumerate(images):
        col, row = index % columns, index // columns
        sheet.alpha_composite(image, (col * cell_size[0], row * cell_size[1]))
    return sheet


def main():
    os.makedirs(OUT, exist_ok=True)
    images = {
        "TEX_Foliage_LeafCluster_1K.png": leaf_cluster(),
        "TEX_Foliage_Bush_1K.png": leaf_cluster(seed=17, leaves=72, spread=1.08),
        "TEX_Foliage_Palm_1K.png": palm_frond(),
        "TEX_Foliage_Fern_1K.png": fern_frond(),
        "TEX_Foliage_Grass_512.png": grass_card(),
    }
    for name, image in images.items():
        path = os.path.join(OUT, name)
        image.save(path, optimize=True)
        print("[FOLIAGE-TEX] wrote", path)

    # Four-cell leaf atlas: canopy cards pick a different cell so a tree does
    # not repeat one silhouette.
    leaf_sheet = atlas(
        [leaf_cluster(seed=s, leaves=52 + s * 3, spread=1.0)
         for s in (7, 19, 31, 43)], 2, 2, (1024, 1024))
    leaf_sheet.save(os.path.join(OUT, "TEX_Foliage_LeafAtlas_2K.png"), optimize=True)

    palm_sheet = atlas(
        [palm_frond(seed=11), palm_frond(seed=23)], 2, 1, (1024, 512))
    palm_sheet.save(os.path.join(OUT, "TEX_Foliage_PalmAtlas_2K.png"), optimize=True)

    fern_sheet = atlas(
        [fern_frond(seed=21), fern_frond(seed=29)], 2, 1, (768, 768))
    fern_sheet.save(os.path.join(OUT, "TEX_Foliage_FernAtlas_1K.png"), optimize=True)
    print("[FOLIAGE-TEX] wrote atlases")


if __name__ == "__main__":
    main()
