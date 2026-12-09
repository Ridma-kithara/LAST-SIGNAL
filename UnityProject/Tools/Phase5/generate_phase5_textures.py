#!/usr/bin/env python3
"""LAST SIGNAL Phase 5 - original procedural PBR texture set.

Generates tileable albedo/normal pairs for the Phase 5 wildlife and the Rowan
character. Everything is synthesised from periodic noise and analytic patterns,
so the output is project-owned and has no external provenance. No downloaded
images are used.

Run:
  python3 UnityProject/Tools/Phase5/generate_phase5_textures.py
"""

from __future__ import annotations

import hashlib
import json
import math
import os
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parents[3]
OUT_CREATURES = ROOT / "UnityProject/Assets/_Project/Art/Textures/Phase5/Creatures"
OUT_CHARACTER = ROOT / "UnityProject/Assets/_Project/Art/Textures/Phase5/Character"
REGISTER = ROOT / "UnityProject/Assets/_Project/Art/Textures/Phase5/PHASE5_TEXTURE_REGISTER.json"

SIZE = 1024


def ensure(path: Path) -> None:
    path.mkdir(parents=True, exist_ok=True)


def periodic_noise(size: int, octaves: int, seed: int, base: float = 2.0,
                   gain: float = 0.5) -> np.ndarray:
    """Tileable value noise built from integer-frequency sine bands."""
    rng = np.random.default_rng(seed)
    yy, xx = np.mgrid[0:size, 0:size].astype(np.float32) / size
    field = np.zeros((size, size), np.float32)
    amplitude = 1.0
    total = 0.0
    for octave in range(octaves):
        freq = base * (2.0 ** octave)
        for _ in range(3):
            fx = int(max(1, round(freq * rng.uniform(0.7, 1.3))))
            fy = int(max(1, round(freq * rng.uniform(0.7, 1.3))))
            phase = rng.uniform(0, math.tau)
            field += amplitude * np.sin(math.tau * (fx * xx + fy * yy) + phase)
        total += amplitude * 3.0
        amplitude *= gain
    field /= max(total, 1e-6)
    return (field - field.min()) / max(field.max() - field.min(), 1e-6)


def normalize01(a: np.ndarray) -> np.ndarray:
    lo, hi = float(a.min()), float(a.max())
    return (a - lo) / max(hi - lo, 1e-6)


def height_to_normal(height: np.ndarray, strength: float = 1.8) -> np.ndarray:
    dx = np.roll(height, -1, axis=1) - np.roll(height, 1, axis=1)
    dy = np.roll(height, -1, axis=0) - np.roll(height, 1, axis=0)
    nx = -dx * strength
    ny = -dy * strength
    nz = np.ones_like(height)
    length = np.sqrt(nx * nx + ny * ny + nz * nz)
    normal = np.stack([nx / length, ny / length, nz / length], axis=-1)
    return ((normal * 0.5 + 0.5) * 255).clip(0, 255).astype(np.uint8)


def colorize(height: np.ndarray, dark: tuple[float, float, float],
             light: tuple[float, float, float], contrast: float = 1.0) -> np.ndarray:
    h = np.clip((height - 0.5) * contrast + 0.5, 0, 1)[..., None]
    dark_a = np.array(dark, np.float32) / 255.0
    light_a = np.array(light, np.float32) / 255.0
    rgb = dark_a * (1 - h) + light_a * h
    return (rgb * 255).clip(0, 255).astype(np.uint8)


def save_pair(folder: Path, stem: str, albedo: np.ndarray,
              height: np.ndarray, normal_strength: float = 1.8) -> list[dict]:
    ensure(folder)
    a_path = folder / f"{stem}_Albedo.png"
    n_path = folder / f"{stem}_Normal.png"
    Image.fromarray(albedo, "RGB").save(a_path)
    Image.fromarray(height_to_normal(height, normal_strength), "RGB").save(n_path)
    records = []
    for path in (a_path, n_path):
        records.append({
            "file": str(path.relative_to(ROOT)),
            "width": SIZE,
            "height": SIZE,
            "bytes": path.stat().st_size,
            "sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
            "generator": "UnityProject/Tools/Phase5/generate_phase5_textures.py",
            "licence": "Original LAST SIGNAL procedural texture (project-owned)",
        })
    return records


def fur(size: int, seed: int, base: tuple[float, float, float],
        tip: tuple[float, float, float], streak: float = 18.0,
        contrast: float = 1.0, spots: bool = False) -> tuple[np.ndarray, np.ndarray]:
    fine = periodic_noise(size, 8, seed, base=14.0, gain=0.64)
    clump = periodic_noise(size, 5, seed + 3, base=5.0, gain=0.58)
    yy, xx = np.mgrid[0:size, 0:size].astype(np.float32) / size
    # Fine directional strands, but low amplitude: the previous pass produced
    # zebra stripes because the sinusoid dominated the height field.
    rng = np.random.default_rng(seed + 17)
    strands = np.zeros((size, size), np.float32)
    for _ in range(5):
        fx = rng.uniform(85.0, 165.0)
        phase = rng.uniform(0, math.tau)
        strands += np.sin(math.tau * (fx * xx + 0.05 * yy) + phase)
    strands = normalize01(strands)
    h = normalize01(fine * 0.52 + clump * 0.34 + strands * 0.14)
    rgb = colorize(h, base, tip, contrast)
    if spots:
        # Axis deer pelage: warm ground colour with clear pale spots.
        cell = 44.0
        row = np.floor(yy * size / cell)
        offset = (row % 2) * cell * 0.5
        gx = np.mod(xx * size + offset, cell) - cell * 0.5
        gy = np.mod(yy * size, cell) - cell * 0.5
        d = np.sqrt(gx * gx + gy * gy)
        mask = np.clip((cell * 0.22 - d) / (cell * 0.08), 0, 1)[..., None]
        spot = np.array([222, 201, 158], np.float32)
        rgb = (rgb.astype(np.float32) * (1 - mask * 0.72) + spot * mask * 0.72)
        rgb = rgb.clip(0, 255).astype(np.uint8)
    return rgb, h


def feather(size: int, seed: int, base: tuple[float, float, float],
            tip: tuple[float, float, float], stripe: tuple[float, float, float],
            stripe_freq: float = 9.0) -> tuple[np.ndarray, np.ndarray]:
    yy, xx = np.mgrid[0:size, 0:size].astype(np.float32) / size
    # Overlapping scalloped feather rows rather than vertical bands.
    scallop = 0.5 + 0.5 * np.sin(math.tau * (yy * stripe_freq * 2.0
                                             + 0.12 * np.sin(math.tau * xx * 12)))
    barb = 0.5 + 0.5 * np.sin(math.tau * (xx * 64 + 0.12 * np.sin(math.tau * yy * 5)))
    noise = periodic_noise(size, 7, seed, base=8.0, gain=0.62)
    h = normalize01(0.38 * scallop + 0.34 * noise + 0.18 * barb)
    rgb = colorize(h, base, tip, 0.95)
    # Only the deepest scallop valleys darken, and only slightly.
    stripe_mask = (scallop < 0.14)[..., None].astype(np.float32)
    s = np.array(stripe, np.float32)
    rgb = (rgb.astype(np.float32) * (1 - stripe_mask * 0.30) + s * stripe_mask * 0.30)
    return rgb.clip(0, 255).astype(np.uint8), h


def scales(size: int, seed: int, base: tuple[float, float, float],
           ridge: tuple[float, float, float]) -> tuple[np.ndarray, np.ndarray]:
    yy, xx = np.mgrid[0:size, 0:size].astype(np.float32)
    cell = 34.0
    row = np.floor(yy / (cell * 0.72))
    xoff = (row % 2) * cell * 0.5
    gx = np.mod(xx + xoff, cell) / cell - 0.5
    gy = np.mod(yy, cell * 0.72) / (cell * 0.72) - 0.5
    r = np.sqrt(gx * gx + gy * gy * 1.4)
    dome = np.clip(1.0 - r * 1.9, 0, 1) ** 0.6
    noise = periodic_noise(size, 6, seed, base=4.0, gain=0.6)
    h = normalize01(dome * 0.7 + noise * 0.3)
    rgb = colorize(h, base, ridge, 1.2)
    # Dark seams between scales.
    seam = (dome < 0.14)[..., None]
    rgb = (rgb.astype(np.float32) * (1 - seam * 0.55)).clip(0, 255).astype(np.uint8)
    return rgb, h


def skin(size: int, seed: int, base: tuple[float, float, float],
         mid: tuple[float, float, float]) -> tuple[np.ndarray, np.ndarray]:
    mottle = periodic_noise(size, 6, seed, base=3.0, gain=0.58)
    pores = periodic_noise(size, 4, seed + 9, base=28.0, gain=0.5)
    h = normalize01(mottle * 0.55 + pores * 0.45)
    rgb = colorize(h, base, mid, 0.9)
    # Subtle warm/cool mottling.
    rng = np.random.default_rng(seed + 5)
    tint = periodic_noise(size, 3, seed + 11, base=5.0, gain=0.5) - 0.5
    rgb = rgb.astype(np.float32)
    rgb[..., 0] += tint * 8 * rng.uniform(0.5, 1.0)
    rgb[..., 1] += tint * 3
    rgb[..., 2] -= tint * 5
    return rgb.clip(0, 255).astype(np.uint8), h


def cloth(size: int, seed: int, base: tuple[float, float, float],
          light: tuple[float, float, float], weave: float = 96.0) -> tuple[np.ndarray, np.ndarray]:
    yy, xx = np.mgrid[0:size, 0:size].astype(np.float32) / size
    warp = 0.5 + 0.5 * np.sin(math.tau * xx * weave)
    weft = 0.5 + 0.5 * np.sin(math.tau * yy * weave)
    dirt = periodic_noise(size, 6, seed, base=4.0, gain=0.6)
    h = normalize01((warp * weft) * 0.5 + dirt * 0.5)
    rgb = colorize(h, base, light, 1.1)
    return rgb, h


def leather(size: int, seed: int, base: tuple[float, float, float],
            light: tuple[float, float, float]) -> tuple[np.ndarray, np.ndarray]:
    yy, xx = np.mgrid[0:size, 0:size].astype(np.float32) / size
    cells = 0.0
    rng = np.random.default_rng(seed)
    for _ in range(5):
        fx, fy = rng.uniform(5, 14), rng.uniform(5, 14)
        cells += np.sin(math.tau * (fx * xx + fy * yy) + rng.uniform(0, math.tau))
    cells = normalize01(cells)
    grain = periodic_noise(size, 7, seed + 4, base=16.0, gain=0.58)
    crack = 1.0 - np.abs(cells - 0.5) * 2.0
    h = normalize01(grain * 0.65 + (1 - crack) * 0.35)
    rgb = colorize(h, base, light, 1.0)
    dark = (crack > 0.82)[..., None]
    rgb = (rgb.astype(np.float32) * (1 - dark * 0.35)).clip(0, 255).astype(np.uint8)
    return rgb, h


def hair_alpha(size: int, seed: int) -> list[dict]:
    ensure(OUT_CHARACTER)
    rng = np.random.default_rng(seed)
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)
    for _ in range(900):
        x = rng.uniform(0, size)
        y = rng.uniform(0, size)
        length = rng.uniform(size * 0.08, size * 0.32)
        curve = rng.uniform(-0.35, 0.35)
        shade = int(rng.uniform(22, 62))
        width = int(rng.uniform(1, 3))
        points = []
        for step in range(9):
            t = step / 8.0
            points.append((x + math.sin(t * math.pi) * curve * 40,
                           y + t * length))
        draw.line(points, fill=(shade, shade - 4, shade - 8, int(rng.uniform(120, 235))),
                  width=width, joint="curve")
    img = img.filter(ImageFilter.GaussianBlur(0.4))
    path = OUT_CHARACTER / "TEX_Hair_Rowan_1K_Albedo.png"
    img.save(path)
    records = [{
        "file": str(path.relative_to(ROOT)),
        "width": size, "height": size, "bytes": path.stat().st_size,
        "sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
        "generator": "UnityProject/Tools/Phase5/generate_phase5_textures.py",
        "licence": "Original LAST SIGNAL procedural texture (project-owned)",
        "alpha": True,
    }]
    return records


def butterfly(size: int, seed: int) -> list[dict]:
    ensure(OUT_CREATURES)
    yy, xx = np.mgrid[0:size, 0:size].astype(np.float32) / size
    # Symmetric wing pattern: dark border, warm cream/gold interior, black veins.
    dx = np.abs(xx - 0.5) * 2
    dy = np.abs(yy - 0.5) * 2
    radial = np.sqrt(dx * dx * 0.7 + dy * dy * 0.3)
    vein = np.abs(np.sin(math.tau * (xx * 9 + 0.4 * np.sin(yy * 17))))
    spot = (np.abs(np.sin(math.tau * xx * 7) * np.sin(math.tau * yy * 9)) > 0.93)
    rgb = np.zeros((size, size, 3), np.float32)
    rgb[..., 0] = 236 - radial * 60
    rgb[..., 1] = 196 - radial * 80
    rgb[..., 2] = 92 - radial * 40
    rgb *= (0.72 + 0.28 * (1 - vein))[..., None]
    rgb[spot] = np.array([30, 22, 16], np.float32)
    edge = radial > 0.86
    rgb[edge] = np.array([24, 18, 14], np.float32)
    alpha = np.where(radial < 0.98, 255, 0).astype(np.uint8)
    rgba = np.dstack([rgb.clip(0, 255).astype(np.uint8), alpha])
    a_path = OUT_CREATURES / "TEX_Wing_Butterfly_1K_Albedo.png"
    Image.fromarray(rgba, "RGBA").save(a_path)
    # Normal from the vein/spot pattern.
    h = normalize01(0.55 + 0.25 * (1 - vein) + 0.2 * spot.astype(np.float32))
    n_path = OUT_CREATURES / "TEX_Wing_Butterfly_1K_Normal.png"
    Image.fromarray(height_to_normal(h, 2.0), "RGB").save(n_path)
    return [{
        "file": str(p.relative_to(ROOT)), "width": size, "height": size,
        "bytes": p.stat().st_size, "sha256": hashlib.sha256(p.read_bytes()).hexdigest(),
        "generator": "UnityProject/Tools/Phase5/generate_phase5_textures.py",
        "licence": "Original LAST SIGNAL procedural texture (project-owned)",
        "alpha": p.name.endswith("Albedo.png"),
    } for p in (a_path, n_path)]


def main() -> int:
    ensure(OUT_CREATURES)
    ensure(OUT_CHARACTER)
    records: list[dict] = []

    records += save_pair(OUT_CREATURES, "TEX_Fur_Macaque_1K",
                         *fur(SIZE, 11, (54, 43, 32), (150, 128, 100), 20, 1.0), 2.0)
    records += save_pair(OUT_CREATURES, "TEX_Fur_Boar_1K",
                         *fur(SIZE, 21, (32, 29, 25), (82, 70, 54), 14, 0.95), 2.2)
    records += save_pair(OUT_CREATURES, "TEX_Fur_Deer_1K",
                         *fur(SIZE, 31, (104, 72, 46), (184, 152, 112), 26, 1.0,
                              spots=True), 1.8)
    records += save_pair(OUT_CREATURES, "TEX_Skin_Lizard_1K",
                         *scales(SIZE, 41, (28, 36, 22), (96, 108, 62)), 2.6)
    records += save_pair(OUT_CREATURES, "TEX_Feather_Junglefowl_1K",
                         *feather(SIZE, 51, (44, 25, 18), (136, 68, 40), (20, 14, 10), 9), 2.0)
    records += save_pair(OUT_CREATURES, "TEX_Feather_Hornbill_1K",
                         *feather(SIZE, 61, (80, 80, 76), (178, 176, 166), (48, 46, 42), 7), 1.8)
    records += save_pair(OUT_CREATURES, "TEX_Shell_Crab_1K",
                         *scales(SIZE, 71, (96, 42, 30), (176, 88, 52)), 2.4)
    records += butterfly(SIZE, 81)

    records += save_pair(OUT_CHARACTER, "TEX_Skin_Rowan_1K",
                         *skin(SIZE, 91, (116, 76, 58), (196, 148, 122)), 1.4)
    records += save_pair(OUT_CHARACTER, "TEX_Shirt_Rowan_1K",
                         *cloth(SIZE, 101, (56, 62, 44), (92, 100, 72), 110), 1.4)
    records += save_pair(OUT_CHARACTER, "TEX_Trousers_Rowan_1K",
                         *cloth(SIZE, 111, (48, 46, 40), (84, 80, 68), 150), 1.6)
    records += save_pair(OUT_CHARACTER, "TEX_Boots_Rowan_1K",
                         *leather(SIZE, 121, (38, 30, 24), (96, 74, 52)), 2.0)
    records += save_pair(OUT_CHARACTER, "TEX_Pack_Rowan_1K",
                         *cloth(SIZE, 131, (58, 48, 34), (104, 88, 60), 120), 1.5)
    records += hair_alpha(1024, 141)

    REGISTER.parent.mkdir(parents=True, exist_ok=True)
    REGISTER.write_text(json.dumps({
        "generated_by": "UnityProject/Tools/Phase5/generate_phase5_textures.py",
        "licence": "Original LAST SIGNAL procedural textures (project-owned)",
        "textures": records,
    }, indent=2))
    print(f"Wrote {len(records)} texture maps")
    for record in records:
        print(f"  {record['file']} {record['bytes']} B")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
