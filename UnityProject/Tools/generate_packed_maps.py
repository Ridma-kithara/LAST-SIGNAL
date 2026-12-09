#!/usr/bin/env python3
"""Generate URP metallic-gloss maps for the LAST SIGNAL official assets.

URP Lit's `_MetallicGlossMap` reads metallic from the red channel and
smoothness from the alpha channel. The source packages ship separate maps with
different channel layouts, so this script packs them without touching the
originals.

Inputs are read from Assets_External/GAMORA_Official (the untouched staging
copies). Outputs are written to the Unity project's project-authored texture
folder. Re-running is deterministic.
"""

from __future__ import annotations

import json
import os

import numpy as np
from PIL import Image

PROJECT = "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
STAGING = os.path.join(PROJECT, "Assets_External/GAMORA_Official")
OUT = os.path.join(PROJECT, "UnityProject/Assets/_Project/Art/Textures/Generated")


def load_gray(path: str) -> np.ndarray:
    """Load an image as float 0..255, normalising 16-bit grayscale."""
    image = Image.open(path)
    array = np.asarray(image)
    if array.ndim == 3:
        # Rec. 709 luminance; the source maps are effectively grayscale anyway.
        array = (
            array[..., 0] * 0.2126
            + array[..., 1] * 0.7152
            + array[..., 2] * 0.0722
        )
    array = array.astype(np.float64)
    if array.max() > 255.0:
        array = array / 65535.0 * 255.0
    return array


def load_rgb(path: str) -> np.ndarray:
    return np.asarray(Image.open(path).convert("RGB")).astype(np.float64)


def resize_to(array: np.ndarray, size: tuple[int, int]) -> np.ndarray:
    if array.shape[::-1] == size:
        return array
    image = Image.fromarray(np.clip(array, 0, 255).astype(np.uint8), "L")
    return np.asarray(image.resize(size, Image.LANCZOS)).astype(np.float64)


def pack(metallic: np.ndarray, smoothness: np.ndarray, path: str) -> None:
    height, width = smoothness.shape
    metallic = resize_to(metallic, (width, height))
    rgba = np.zeros((height, width, 4), dtype=np.uint8)
    rgba[..., 0] = np.clip(metallic, 0, 255).astype(np.uint8)
    rgba[..., 3] = np.clip(smoothness, 0, 255).astype(np.uint8)
    Image.fromarray(rgba, "RGBA").save(path)
    print(f"wrote {path} ({width}x{height})")


def main() -> None:
    os.makedirs(OUT, exist_ok=True)

    crate = os.path.join(STAGING, "Wooden_Crate/Extracted/source/FBX/Crate/textures")
    crate_metal = load_gray(os.path.join(crate, "Crate_Metalness.png"))
    crate_rough = load_gray(os.path.join(crate, "Crate_Roughness.png"))
    pack(crate_metal, 255.0 - crate_rough, os.path.join(OUT, "TEX_Crate_MetallicGloss_512.png"))

    cable = os.path.join(STAGING, "Power_Cable/Extracted")
    cable_gloss = load_gray(os.path.join(cable, "Power_Cable_vgyiea1aw_Mid_2K_Gloss.jpg"))
    # Quixel supplies no metalness map for this surface; the sheathing is a
    # dielectric. Metallic is therefore constant zero and smoothness comes from
    # the supplied gloss map.
    pack(np.zeros_like(cable_gloss), cable_gloss,
         os.path.join(OUT, "TEX_Cable_Power_MetallicGloss_2K.png"))

    bridge = os.path.join(STAGING, "Bridge/Extracted")
    bucket_metal = load_gray(os.path.join(bridge, "Bucket_Metallic.jpg"))
    bucket_smooth = np.full_like(bucket_metal, 128.0)
    pack(bucket_metal, bucket_smooth,
         os.path.join(OUT, "TEX_Bucket_Metal_MetallicGloss_2K.png"))

    radio = os.path.join(
        STAGING,
        "Military_Radio/Alternative_PolyHaven_Vintage_Radio_Transceiver/Original/textures",
    )
    radio_metal = load_gray(os.path.join(radio, "vintage_radio_transceiver_metal_2k.png"))
    radio_rough = load_gray(os.path.join(radio, "vintage_radio_transceiver_rough_2k.png"))
    pack(radio_metal, 255.0 - radio_rough,
         os.path.join(OUT, "TEX_Radio_Vintage_MetallicGloss_2K.png"))

    acc_metal = load_gray(os.path.join(radio, "vintage_radio_transceiver_accessories_metal_2k.png"))
    acc_rough = load_gray(os.path.join(radio, "vintage_radio_transceiver_accessories_rough_2k.png"))
    pack(acc_metal, 255.0 - acc_rough,
         os.path.join(OUT, "TEX_Radio_Accessories_MetallicGloss_2K.png"))

    # Average albedo colour for the radio LOD1 impostor box.
    albedo = Image.open(os.path.join(radio, "vintage_radio_transceiver_diff_2k.jpg")).convert("RGB")
    albedo_small = albedo.resize((64, 64), Image.LANCZOS)
    mean = np.asarray(albedo_small).reshape(-1, 3).mean(axis=0) / 255.0
    data = {"linear_srgb": [round(float(v), 6) for v in mean]}
    with open(os.path.join(OUT, "radio_lod_color.json"), "w", encoding="utf-8") as handle:
        json.dump(data, handle, indent=2)
    print("radio average sRGB:", data["linear_srgb"])


if __name__ == "__main__":
    main()
