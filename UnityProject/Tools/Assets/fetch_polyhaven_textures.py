#!/usr/bin/env python3
"""Fetch CC0 Poly Haven textures for the Phase 4 quality pass.

Poly Haven textures are published under CC0 1.0 Universal. The raw downloads
are kept outside the Unity project as provenance; converted PNGs are written
into the Unity custom texture folder with stable names used by the asset
pipeline.

Run:
    python3 UnityProject/Tools/Assets/fetch_polyhaven_textures.py
"""

from __future__ import annotations

import hashlib
import json
import os
import urllib.request

from PIL import Image, ImageEnhance

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
RAW = os.path.join(ROOT, "Assets_External/PolyHaven/Textures")
UNITY = os.path.join(ROOT, "UnityProject/Assets/_Project/Art/Textures/Custom")
META = os.path.join(ROOT, "Assets_External/PolyHaven")

# target name -> (slug, requested resolution, map key, output suffix)
DOWNLOADS = {
    "TEX_Terrain_Sand_2K": ("coast_sand_01", "2k", "diff", ""),
    "TEX_Terrain_Sand_2K_N": ("coast_sand_01", "2k", "nor_gl", ""),
    "TEX_Terrain_Grass_2K": ("grass_ground", "2k", "diff", ""),
    "TEX_Terrain_Grass_2K_N": ("grass_ground", "2k", "nor_gl", ""),
    "TEX_Terrain_Forest_2K": ("forest_ground_04", "2k", "diff", ""),
    "TEX_Terrain_Forest_2K_N": ("forest_ground_04", "2k", "nor_gl", ""),
    "TEX_Terrain_Rock_2K": ("rock_05", "2k", "diff", ""),
    "TEX_Terrain_Rock_2K_N": ("rock_05", "2k", "nor_gl", ""),
    "TEX_Terrain_Cliff_2K": ("cliff_side", "2k", "diff", ""),
    "TEX_Terrain_Cliff_2K_N": ("cliff_side", "2k", "nor_gl", ""),
    "TEX_Terrain_Mud_2K": ("brown_mud_02", "2k", "diff", ""),
    "TEX_Terrain_Mud_2K_N": ("brown_mud_02", "2k", "nor_gl", ""),
    "TEX_Bark_Palm_2K": ("palm_tree_bark", "2k", "diff", ""),
    "TEX_Bark_Palm_2K_N": ("palm_tree_bark", "2k", "nor_gl", ""),
    "TEX_Bark_Jungle_2K": ("bark_brown_02", "2k", "diff", ""),
    "TEX_Bark_Jungle_2K_N": ("bark_brown_02", "2k", "nor_gl", ""),
    "TEX_Wood_Planks_1K": ("brown_planks_07", "1k", "diff", ""),
    "TEX_Wood_Planks_1K_N": ("brown_planks_07", "1k", "nor_gl", ""),
    "TEX_Metal_Plate_1K": ("metal_plate_02", "1k", "diff", ""),
    "TEX_Metal_Plate_1K_N": ("metal_plate_02", "1k", "nor_gl", ""),
    "TEX_Metal_Rust_1K": ("rusty_metal_02", "1k", "diff", ""),
    "TEX_Metal_Rust_1K_N": ("rusty_metal_02", "1k", "nor_gl", ""),
    "TEX_Concrete_1K": ("concrete_floor_02", "1k", "diff", ""),
    "TEX_Concrete_1K_N": ("concrete_floor_02", "1k", "nor_gl", ""),
}

MAP_KEYS = {
    "diff": ("Diffuse", "diff"),
    "nor_gl": ("nor_gl", "nor_gl"),
    "rough": ("Rough", "rough"),
}


def log(message):
    print("[POLYHAVEN] " + message, flush=True)


def sha256(path):
    digest = hashlib.sha256()
    with open(path, "rb") as handle:
        for chunk in iter(lambda: handle.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest()


HEADERS = {"User-Agent": "LAST-SIGNAL-Phase4/1.0 (+project asset pipeline)"}


def api_json(url):
    request = urllib.request.Request(url, headers=HEADERS)
    with urllib.request.urlopen(request, timeout=60) as response:
        return json.loads(response.read().decode("utf-8"))


def fetch(slug, entry, target):
    files = entry["files"]
    map_key, suffix = MAP_KEYS[entry["map"]]
    if map_key not in files:
        raise RuntimeError("No %s map for %s" % (map_key, slug))
    resolution = files[map_key].get(entry["resolution"])
    if not resolution:
        raise RuntimeError("No %s resolution for %s" % (entry["resolution"], slug))
    url = resolution["jpg"]["url"]
    destination = os.path.join(RAW, slug, os.path.basename(url))
    os.makedirs(os.path.dirname(destination), exist_ok=True)
    if not os.path.exists(destination):
        log("download %s" % url)
        request = urllib.request.Request(url, headers=HEADERS)
        with urllib.request.urlopen(request, timeout=120) as response, \
                open(destination, "wb") as handle:
            handle.write(response.read())
    return destination


def main():
    os.makedirs(RAW, exist_ok=True)
    os.makedirs(UNITY, exist_ok=True)
    os.makedirs(META, exist_ok=True)

    by_slug = {}
    for target, (slug, resolution, map_key, _) in DOWNLOADS.items():
        by_slug.setdefault(slug, []).append(
            {"target": target, "resolution": resolution, "map": map_key})

    assets = api_json("https://api.polyhaven.com/assets?t=textures")
    records = []
    for slug, entries in sorted(by_slug.items()):
        meta = api_json("https://api.polyhaven.com/files/%s" % slug)
        asset = assets.get(slug, {})
        for item in entries:
            source = fetch(slug, {"files": meta, **item}, item["target"])
            image = Image.open(source).convert("RGB")
            out = os.path.join(UNITY, item["target"] + ".png")
            image.save(out, optimize=True)
            records.append({
                "target": item["target"],
                "slug": slug,
                "name": asset.get("name", slug),
                "authors": asset.get("authors", {}),
                "categories": asset.get("categories", []),
                "licence": "CC0 1.0 Universal",
                "licenceUrl": "https://creativecommons.org/publicdomain/zero/1.0/",
                "sourceUrl": "https://polyhaven.com/a/%s" % slug,
                "downloadUrl": meta[MAP_KEYS[item["map"]][0]][item["resolution"]]["jpg"]["url"],
                "rawFile": os.path.relpath(source, ROOT),
                "unityFile": os.path.relpath(out, ROOT),
                "sha256": sha256(out),
                "resolution": list(image.size),
            })
            log("wrote %s" % out)

    # Wet sand is a darkened derivative of the CC0 sand albedo. It stays a
    # project-owned derivative; the source remains CC0.
    sand = Image.open(os.path.join(UNITY, "TEX_Terrain_Sand_2K.png")).convert("RGB")
    wet = ImageEnhance.Brightness(sand).enhance(0.58)
    wet = ImageEnhance.Color(wet).enhance(0.84)
    wet_path = os.path.join(UNITY, "TEX_Terrain_WetSand_2K.png")
    wet.save(wet_path, optimize=True)
    sand_normal = Image.open(os.path.join(UNITY, "TEX_Terrain_Sand_2K_N.png")).convert("RGB")
    wet_normal_path = os.path.join(UNITY, "TEX_Terrain_WetSand_2K_N.png")
    sand_normal.save(wet_normal_path, optimize=True)

    records.append({
        "target": "TEX_Terrain_WetSand_2K",
        "slug": "coast_sand_01",
        "name": "Wet sand derivative",
        "authors": assets.get("coast_sand_01", {}).get("authors", {}),
        "licence": "CC0 1.0 Universal",
        "licenceUrl": "https://creativecommons.org/publicdomain/zero/1.0/",
        "sourceUrl": "https://polyhaven.com/a/coast_sand_01",
        "note": "Project-owned derivative: 58% brightness, 84% saturation of the CC0 sand albedo.",
        "unityFile": os.path.relpath(wet_path, ROOT),
        "sha256": sha256(wet_path),
        "resolution": list(wet.size),
    })
    # Moss is a project-owned derivative of the CC0 forest floor, pushed
    # toward a cool green so the high inland shelf does not read as bare dirt.
    forest = Image.open(os.path.join(UNITY, "TEX_Terrain_Forest_2K.png")).convert("RGB")
    moss = ImageEnhance.Color(forest).enhance(0.72)
    moss = ImageEnhance.Brightness(moss).enhance(0.92)
    green = Image.new("RGB", moss.size, (58, 88, 44))
    moss = Image.blend(moss, green, 0.28)
    moss_path = os.path.join(UNITY, "TEX_Terrain_Moss_2K.png")
    moss.save(moss_path, optimize=True)
    forest_normal = Image.open(os.path.join(UNITY, "TEX_Terrain_Forest_2K_N.png")).convert("RGB")
    moss_normal_path = os.path.join(UNITY, "TEX_Terrain_Moss_2K_N.png")
    forest_normal.save(moss_normal_path, optimize=True)

    records.append({
        "target": "TEX_Terrain_Moss_2K",
        "slug": "forest_ground_04",
        "name": "Moss shelf derivative",
        "authors": assets.get("forest_ground_04", {}).get("authors", {}),
        "licence": "CC0 1.0 Universal",
        "licenceUrl": "https://creativecommons.org/publicdomain/zero/1.0/",
        "sourceUrl": "https://polyhaven.com/a/forest_ground_04",
        "note": "Project-owned derivative: 72% saturation, 92% brightness, 28% blend with a muted green.",
        "unityFile": os.path.relpath(moss_path, ROOT),
        "sha256": sha256(moss_path),
        "resolution": list(moss.size),
    })
    records.append({
        "target": "TEX_Terrain_Moss_2K_N",
        "slug": "forest_ground_04",
        "name": "Moss shelf normal derivative",
        "authors": assets.get("forest_ground_04", {}).get("authors", {}),
        "licence": "CC0 1.0 Universal",
        "licenceUrl": "https://creativecommons.org/publicdomain/zero/1.0/",
        "sourceUrl": "https://polyhaven.com/a/forest_ground_04",
        "note": "Normal map copied from the CC0 forest floor texture.",
        "unityFile": os.path.relpath(moss_normal_path, ROOT),
        "sha256": sha256(moss_normal_path),
        "resolution": list(forest_normal.size),
    })

    records.append({
        "target": "TEX_Terrain_WetSand_2K_N",
        "slug": "coast_sand_01",
        "name": "Wet sand normal derivative",
        "authors": assets.get("coast_sand_01", {}).get("authors", {}),
        "licence": "CC0 1.0 Universal",
        "licenceUrl": "https://creativecommons.org/publicdomain/zero/1.0/",
        "sourceUrl": "https://polyhaven.com/a/coast_sand_01",
        "note": "Normal map copied from the CC0 sand texture.",
        "unityFile": os.path.relpath(wet_normal_path, ROOT),
        "sha256": sha256(wet_normal_path),
        "resolution": list(sand_normal.size),
    })

    manifest = {
        "provider": "Poly Haven",
        "licence": "CC0 1.0 Universal",
        "licenceUrl": "https://creativecommons.org/publicdomain/zero/1.0/",
        "downloaded": records,
    }
    with open(os.path.join(META, "LICENCE_AND_SOURCES.json"), "w", encoding="utf-8") as handle:
        json.dump(manifest, handle, indent=2)
        handle.write("\n")
    with open(os.path.join(UNITY, "POLYHAVEN_SOURCES.json"), "w", encoding="utf-8") as handle:
        json.dump(manifest, handle, indent=2)
        handle.write("\n")
    log("wrote %d records" % len(records))


if __name__ == "__main__":
    main()
