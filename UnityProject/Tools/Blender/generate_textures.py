#!/usr/bin/env python3
"""Generate the LAST SIGNAL Phase 4 custom texture library.

Deterministic, seamless, 512x512 base-colour and tangent-space normal maps.
Outputs two copies:
  Assets_Custom/Blender/Materials/Textures   (source of truth for Blender)
  UnityProject/Assets/_Project/Art/Textures/Custom  (Unity import copy)

No external assets are used. Everything is generated from seeded noise.
"""

from __future__ import annotations

import os
import shutil

import numpy as np
from PIL import Image

PROJECT = "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
SOURCE = os.path.join(PROJECT, "Assets_Custom/Blender/Materials/Textures")
UNITY = os.path.join(PROJECT, "UnityProject/Assets/_Project/Art/Textures/Custom")
SIZE = 512


def fbm(seed: int, beta: float = 1.1, stretch: tuple[float, float] = (1.0, 1.0),
        octaves: int = 5) -> np.ndarray:
    """Seamless fractal noise via filtered white noise in frequency space."""
    rng = np.random.default_rng(seed)
    total = np.zeros((SIZE, SIZE), dtype=np.float64)
    amplitude = 1.0
    norm = 0.0
    for octave in range(octaves):
        white = rng.normal(size=(SIZE, SIZE))
        spectrum = np.fft.fft2(white)
        fx = np.fft.fftfreq(SIZE)[None, :] * stretch[0] * (2 ** octave)
        fy = np.fft.fftfreq(SIZE)[:, None] * stretch[1] * (2 ** octave)
        radius = np.sqrt(fx * fx + fy * fy)
        radius[0, 0] = 1.0
        spectrum = spectrum / (radius ** beta)
        layer = np.real(np.fft.ifft2(spectrum))
        layer -= layer.min()
        peak = layer.max()
        if peak > 1e-9:
            layer /= peak
        total += layer * amplitude
        norm += amplitude
        amplitude *= 0.5
    total /= max(norm, 1e-9)
    total -= total.min()
    peak = total.max()
    if peak > 1e-9:
        total /= peak
    return total


def mix(a: np.ndarray, b: np.ndarray, t: np.ndarray) -> np.ndarray:
    t = np.clip(t, 0.0, 1.0)[..., None]
    return a * (1.0 - t) + b * t


def stretch(gray: np.ndarray, gamma: float = 1.0) -> np.ndarray:
    """Spread the bulk of the noise across the full tonal range.

    Filtered fractal noise clusters tightly around its mean, which reads as a
    flat painted colour on large surfaces. Percentile stretching restores
    contrast without clipping the highlights.
    """
    low = np.percentile(gray, 3.0)
    high = np.percentile(gray, 97.0)
    out = np.clip((gray - low) / max(high - low, 1e-6), 0.0, 1.0)
    return out ** gamma


def colorize(gray: np.ndarray, dark: tuple[float, float, float],
             light: tuple[float, float, float]) -> np.ndarray:
    return mix(np.array(dark), np.array(light), stretch(gray))


def normal_from_height(height: np.ndarray, strength: float = 2.0) -> np.ndarray:
    dx = np.roll(height, -1, axis=1) - np.roll(height, 1, axis=1)
    dy = np.roll(height, -1, axis=0) - np.roll(height, 1, axis=0)
    nx = -dx * strength
    ny = -dy * strength
    nz = np.ones_like(height)
    length = np.sqrt(nx * nx + ny * ny + nz * nz)
    nx /= length
    ny /= length
    nz /= length
    return np.stack([nx * 0.5 + 0.5, ny * 0.5 + 0.5, nz * 0.5 + 0.5], axis=-1)


def save(name: str, rgb: np.ndarray, height: np.ndarray, normal_strength: float) -> None:
    for folder in (SOURCE, UNITY):
        os.makedirs(folder, exist_ok=True)
    base = (np.clip(rgb, 0.0, 1.0) * 255).astype(np.uint8)
    Image.fromarray(np.ascontiguousarray(base)).save(os.path.join(SOURCE, name + ".png"))
    normal = (np.clip(normal_from_height(height, normal_strength), 0.0, 1.0) * 255).astype(np.uint8)
    Image.fromarray(np.ascontiguousarray(normal)).save(os.path.join(SOURCE, name + "_N.png"))
    print("generated", name)


def make_bark() -> None:
    n = fbm(101, beta=1.0, stretch=(1.0, 7.0), octaves=5)
    detail = fbm(102, beta=0.4, stretch=(2.0, 18.0), octaves=3)
    h = np.clip(n * 0.75 + detail * 0.25, 0, 1)
    rgb = colorize(h, (0.16, 0.11, 0.07), (0.42, 0.31, 0.20))
    rgb = mix(rgb, np.array([0.55, 0.47, 0.34]), np.clip((detail - 0.7) * 2.0, 0, 0.35))
    save("TEX_Custom_Bark_512", rgb, h, 2.2)


def make_leaf() -> None:
    n = fbm(201, beta=1.2, octaves=5)
    blotch = fbm(202, beta=0.7, octaves=4)
    h = np.clip(n * 0.6 + blotch * 0.4, 0, 1)
    rgb = colorize(h, (0.07, 0.17, 0.05), (0.27, 0.46, 0.14))
    rgb = mix(rgb, np.array([0.42, 0.53, 0.18]), np.clip((blotch - 0.72) * 2.5, 0, 0.4))
    save("TEX_Custom_Leaf_512", rgb, h, 1.6)


def make_rock() -> None:
    n = fbm(301, beta=0.9, octaves=6)
    crack = np.abs(fbm(302, beta=0.5, octaves=4) - 0.5) * 2.0
    h = np.clip(n * 0.8 + (1.0 - crack) * 0.2, 0, 1)
    rgb = colorize(h, (0.075, 0.085, 0.088), (0.42, 0.43, 0.41))
    rgb = mix(rgb, np.array([0.15, 0.17, 0.15]), np.clip((crack - 0.6) * 2.0, 0, 0.65))
    save("TEX_Custom_Rock_512", rgb, h, 3.0)


def make_wood() -> None:
    plank = ((np.arange(SIZE)[:, None] // 64) % 2).astype(np.float64) * np.ones((1, SIZE))
    grain = fbm(401, beta=0.9, stretch=(1.0, 10.0), octaves=4)
    h = np.clip(grain * 0.8 + plank * 0.12, 0, 1)
    rgb = colorize(h, (0.22, 0.15, 0.09), (0.55, 0.42, 0.27))
    rgb = mix(rgb, np.array([0.30, 0.22, 0.14]), plank * 0.18)
    seam = (np.arange(SIZE)[:, None] % 64) < 2
    rgb[seam[:, 0]] *= 0.55
    save("TEX_Custom_Wood_512", rgb, h, 1.8)


def make_concrete() -> None:
    n = fbm(501, beta=1.0, octaves=5)
    stain = fbm(502, beta=0.6, octaves=4)
    h = np.clip(n * 0.7 + stain * 0.3, 0, 1)
    rgb = colorize(h, (0.34, 0.34, 0.31), (0.64, 0.64, 0.58))
    rgb = mix(rgb, np.array([0.27, 0.29, 0.25]), np.clip((stain - 0.7) * 2.0, 0, 0.45))
    save("TEX_Custom_Concrete_512", rgb, h, 1.4)


def make_metal() -> None:
    n = fbm(601, beta=0.7, octaves=5)
    scratch = np.abs(fbm(602, beta=0.25, stretch=(8.0, 1.0), octaves=3) - 0.5) * 2.0
    h = np.clip(n * 0.5 + (1.0 - scratch) * 0.5, 0, 1)
    rgb = colorize(h, (0.19, 0.21, 0.22), (0.48, 0.51, 0.53))
    save("TEX_Custom_Metal_512", rgb, h, 1.2)


def make_rust() -> None:
    n = fbm(701, beta=0.8, octaves=5)
    patch = fbm(702, beta=1.4, octaves=3)
    h = np.clip(n * 0.6 + patch * 0.4, 0, 1)
    rgb = colorize(h, (0.24, 0.10, 0.05), (0.63, 0.31, 0.12))
    rgb = mix(rgb, np.array([0.18, 0.20, 0.19]), np.clip((patch - 0.75) * 3.0, 0, 0.35))
    save("TEX_Custom_Rust_512", rgb, h, 2.0)


def make_sand() -> None:
    grain = fbm(801, beta=0.35, octaves=4)
    dune = fbm(802, beta=1.3, octaves=3)
    ripple = 0.5 + 0.5 * np.sin(np.linspace(0, 34 * np.pi, SIZE))[None, :]
    h = np.clip(grain * 0.45 + dune * 0.35 + ripple * 0.20, 0, 1)
    rgb = colorize(h, (0.50, 0.42, 0.28), (0.86, 0.78, 0.58))
    rgb = mix(rgb, np.array([0.92, 0.88, 0.76]), np.clip((grain - 0.82) * 3.0, 0, 0.25))
    save("TEX_Custom_Sand_512", rgb, h, 0.6)


def make_grass() -> None:
    blade = fbm(901, beta=0.45, stretch=(7.0, 1.0), octaves=4)
    blade2 = fbm(903, beta=0.35, stretch=(11.0, 1.4), octaves=3)
    n = fbm(902, beta=1.0, octaves=4)
    patch = fbm(904, beta=1.5, octaves=3)
    h = np.clip(blade * 0.42 + blade2 * 0.26 + n * 0.22 + patch * 0.10, 0, 1)
    rgb = colorize(h, (0.075, 0.16, 0.05), (0.36, 0.54, 0.17))
    # Sun-bleached blades and darker clumps.
    rgb = mix(rgb, np.array([0.44, 0.48, 0.21]), np.clip((blade2 - 0.74) * 2.4, 0, 0.14))
    rgb = mix(rgb, np.array([0.05, 0.12, 0.04]), np.clip((0.34 - patch) * 2.2, 0, 0.34))
    save("TEX_Custom_Grass_512", rgb, h, 1.4)


def make_dirt() -> None:
    n = fbm(1001, beta=1.0, octaves=5)
    pebble = fbm(1002, beta=0.3, octaves=3)
    h = np.clip(n * 0.65 + pebble * 0.35, 0, 1)
    rgb = colorize(h, (0.18, 0.14, 0.09), (0.44, 0.35, 0.23))
    save("TEX_Custom_Dirt_512", rgb, h, 2.0)


def make_water() -> None:
    swell = fbm(1201, beta=1.35, stretch=(1.0, 2.2), octaves=3)
    chop = fbm(1202, beta=0.75, octaves=4)
    h = np.clip(swell * 0.65 + chop * 0.35, 0, 1)
    rgb = colorize(h, (0.035, 0.115, 0.125), (0.09, 0.25, 0.27))
    rgb = mix(rgb, np.array([0.30, 0.52, 0.50]), np.clip((h - 0.82) * 3.2, 0, 0.35))
    save("TEX_Custom_Water_512", rgb, h, 1.1)


def make_foam() -> None:
    streak = fbm(1301, beta=0.55, stretch=(4.0, 1.0), octaves=4)
    holes = fbm(1302, beta=1.6, octaves=3)
    h = np.clip(streak * 0.8 + holes * 0.2, 0, 1)
    rgb = colorize(h, (0.35, 0.42, 0.40), (0.95, 0.97, 0.94))
    save("TEX_Custom_Foam_512", rgb, h, 0.7)


def make_thatch() -> None:
    straw = fbm(1101, beta=0.5, stretch=(1.0, 12.0), octaves=4)
    n = fbm(1102, beta=1.0, octaves=3)
    h = np.clip(straw * 0.7 + n * 0.3, 0, 1)
    rgb = colorize(h, (0.36, 0.26, 0.13), (0.70, 0.57, 0.32))
    save("TEX_Custom_Thatch_512", rgb, h, 2.2)


def main() -> None:
    os.makedirs(SOURCE, exist_ok=True)
    os.makedirs(UNITY, exist_ok=True)
    make_bark()
    make_leaf()
    make_rock()
    make_wood()
    make_concrete()
    make_metal()
    make_rust()
    make_sand()
    make_grass()
    make_dirt()
    make_thatch()
    make_water()
    make_foam()
    for name in sorted(os.listdir(SOURCE)):
        if name.endswith(".png"):
            shutil.copy2(os.path.join(SOURCE, name), os.path.join(UNITY, name))
    print("copied", len([n for n in os.listdir(UNITY) if n.endswith('.png')]), "textures to Unity")


if __name__ == "__main__":
    main()
