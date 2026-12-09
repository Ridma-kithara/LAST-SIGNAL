#!/usr/bin/env python3
"""Generate the 4K PBR texture set for the original LAST SIGNAL field radio.

Deterministic, seamless, generated from seeded noise. No external imagery is
used. The hero receiver gets 4096 px base-colour and normal maps; 1024 px
variants are written for LOD1/LOD2 and distant instances.

Outputs:
  Assets_Custom/Blender/Materials/Textures/TEX_Radio_*_4K.png
  Assets_Custom/Blender/Materials/Textures/TEX_Radio_*_4K_N.png
  Assets_Custom/Blender/Materials/Textures/TEX_Radio_*_1K.png
  Assets_Custom/Blender/Materials/Textures/TEX_Radio_*_1K_N.png
  UnityProject/Assets/_Project/Art/Textures/Custom/  (same files)
"""

from __future__ import annotations

import os

import numpy as np
from PIL import Image

PROJECT = "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
SOURCE = os.path.join(PROJECT, "Assets_Custom/Blender/Materials/Textures")
UNITY = os.path.join(PROJECT, "UnityProject/Assets/_Project/Art/Textures/Custom")
HERO = 4096
LOW = 1024


def fbm(seed: int, size: int, beta: float = 1.0,
        stretch: tuple[float, float] = (1.0, 1.0), octaves: int = 5) -> np.ndarray:
    rng = np.random.default_rng(seed)
    total = np.zeros((size, size), dtype=np.float64)
    amplitude = 1.0
    norm = 0.0
    for octave in range(octaves):
        white = rng.normal(size=(size, size))
        spectrum = np.fft.fft2(white)
        fx = np.fft.fftfreq(size)[None, :] * stretch[0] * (2 ** octave)
        fy = np.fft.fftfreq(size)[:, None] * stretch[1] * (2 ** octave)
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


def stretch(gray: np.ndarray, gamma: float = 1.0) -> np.ndarray:
    low = np.percentile(gray, 3.0)
    high = np.percentile(gray, 97.0)
    out = np.clip((gray - low) / max(high - low, 1e-6), 0.0, 1.0)
    return out ** gamma


def mix(a: np.ndarray, b: np.ndarray, t: np.ndarray) -> np.ndarray:
    t = np.clip(t, 0.0, 1.0)[..., None]
    return a * (1.0 - t) + b * t


def colorize(gray, dark, light):
    return mix(np.array(dark), np.array(light), stretch(gray))


def normal_from_height(height: np.ndarray, strength: float) -> np.ndarray:
    dx = np.roll(height, -1, axis=1) - np.roll(height, 1, axis=1)
    dy = np.roll(height, -1, axis=0) - np.roll(height, 1, axis=0)
    nx = -dx * strength
    ny = -dy * strength
    nz = np.ones_like(height)
    length = np.sqrt(nx * nx + ny * ny + nz * nz)
    return np.stack([nx / length * 0.5 + 0.5, ny / length * 0.5 + 0.5,
                     nz / length * 0.5 + 0.5], axis=-1)


def save(name: str, rgb: np.ndarray, height: np.ndarray,
         normal_strength: float) -> None:
    os.makedirs(SOURCE, exist_ok=True)
    os.makedirs(UNITY, exist_ok=True)
    base = Image.fromarray((np.clip(rgb, 0, 1) * 255).astype(np.uint8))
    normal = Image.fromarray(
        (np.clip(normal_from_height(height, normal_strength), 0, 1) * 255).astype(np.uint8))
    for suffix, size in (("_4K", HERO), ("_1K", LOW)):
        b = base if size == HERO else base.resize((size, size), Image.LANCZOS)
        n = normal if size == HERO else normal.resize((size, size), Image.LANCZOS)
        for folder in (SOURCE, UNITY):
            b.save(os.path.join(folder, name + suffix + ".png"), optimize=True)
            n.save(os.path.join(folder, name + suffix + "_N.png"), optimize=True)
    print("generated", name, HERO, LOW)


def make_paint() -> None:
    size = HERO
    n = fbm(7101, size, beta=0.9, octaves=5)
    wear = fbm(7102, size, beta=0.35, stretch=(4.0, 1.4), octaves=4)
    chips = fbm(7103, size, beta=0.25, octaves=3)
    h = np.clip(n * 0.55 + wear * 0.30 + chips * 0.15, 0, 1)
    rgb = colorize(h, (0.085, 0.095, 0.070), (0.255, 0.270, 0.200))
    # Sun-bleached edges and bare-metal chips.
    rgb = mix(rgb, np.array([0.32, 0.33, 0.26]), np.clip((wear - 0.76) * 3.0, 0, 0.30))
    rgb = mix(rgb, np.array([0.42, 0.43, 0.42]), np.clip((chips - 0.88) * 5.0, 0, 0.55))
    save("TEX_Radio_Paint", rgb, h, 1.5)


def make_metal() -> None:
    size = HERO
    n = fbm(7201, size, beta=0.7, octaves=4)
    brush = fbm(7202, size, beta=0.25, stretch=(14.0, 1.0), octaves=3)
    h = np.clip(n * 0.45 + brush * 0.55, 0, 1)
    rgb = colorize(h, (0.14, 0.15, 0.16), (0.44, 0.46, 0.47))
    rgb = mix(rgb, np.array([0.60, 0.61, 0.60]), np.clip((brush - 0.86) * 4.0, 0, 0.35))
    save("TEX_Radio_Metal", rgb, h, 0.9)


def make_rubber() -> None:
    size = HERO
    n = fbm(7301, size, beta=0.5, octaves=4)
    grit = fbm(7302, size, beta=0.2, octaves=3)
    h = np.clip(n * 0.5 + grit * 0.5, 0, 1)
    rgb = colorize(h, (0.028, 0.030, 0.028), (0.085, 0.088, 0.082))
    rgb = mix(rgb, np.array([0.15, 0.15, 0.14]), np.clip((grit - 0.88) * 4.0, 0, 0.30))
    save("TEX_Radio_Rubber", rgb, h, 2.0)


def make_label() -> None:
    size = HERO
    n = fbm(7401, size, beta=1.2, octaves=4)
    grime = fbm(7402, size, beta=0.7, octaves=4)
    h = np.clip(n * 0.4 + grime * 0.6, 0, 1)
    rgb = colorize(h, (0.56, 0.54, 0.46), (0.86, 0.84, 0.74))
    rgb = mix(rgb, np.array([0.30, 0.27, 0.21]), np.clip((grime - 0.80) * 3.2, 0, 0.40))
    save("TEX_Radio_Label", rgb, h, 0.5)


def main() -> None:
    make_paint()
    make_metal()
    make_rubber()
    make_label()
    print("radio texture set complete")


if __name__ == "__main__":
    main()
