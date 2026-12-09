#!/usr/bin/env python3
"""
LAST SIGNAL - identity export compositor.

Rasterises the generated SVG sources with headless Chrome (true alpha), then
composes 4K / 1080p dark and light presentation plates, square mark plates and
GIF previews from the rendered animation frames. Writes a hash manifest.

Run:
    python3 UnityProject/Tools/Branding/export_identities.py
"""

import hashlib
import json
import os
import subprocess
import sys

from PIL import Image, ImageDraw, ImageFilter, ImageFont
import numpy as np

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
LOGOS = os.path.join(ROOT, "Logos")
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
FRAME_ROOT = "/private/var/folders/43/y5krjqg950s10t6ms9qph6rr0000gn/T/opencode"
DIN = os.path.join(ROOT, "Logos", "Fonts", "LastSignalDisplay-Bold.ttf")

IDENTITIES = {
    "Studio_RK_Vantage": {
        "prefix": "STUDIO_RK_VANTAGE",
        "label": "RK VANTAGE GAMES",
        "sub": "ORIGINAL STUDIO IDENTITY",
        "glow": (200, 162, 74),
        "frames": os.path.join(FRAME_ROOT, "rk_frames"),
        "animation": "RK_VANTAGE_LogoReveal",
    },
    "Team_Nexus_Forge": {
        "prefix": "TEAM_NEXUS_FORGE",
        "label": "NEXUS FORGE",
        "sub": "ORIGINAL COMPETITION TEAM IDENTITY",
        "glow": (255, 107, 44),
        "frames": os.path.join(FRAME_ROOT, "nx_frames"),
        "animation": "NEXUS_FORGE_LogoReveal",
    },
}


def log(message):
    print("[IDENTITY-EXPORT] " + message, flush=True)


def sha256(path):
    digest = hashlib.sha256()
    with open(path, "rb") as handle:
        for block in iter(lambda: handle.read(1 << 20), b""):
            digest.update(block)
    return digest.hexdigest()


def render_svg(svg, png, width, height, scale=2):
    subprocess.run([
        CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars",
        "--force-device-scale-factor=%d" % scale,
        "--window-size=%d,%d" % (width, height),
        "--default-background-color=00000000",
        "--screenshot=" + png,
        "file://" + os.path.abspath(svg),
    ], check=True, capture_output=True)
    if not os.path.exists(png):
        raise RuntimeError("Chrome did not write " + png)


def gradient(size, top, bottom):
    width, height = size
    y = np.linspace(0.0, 1.0, height)[:, None]
    arr = np.zeros((height, width, 3), dtype=np.float32)
    for channel in range(3):
        arr[:, :, channel] = top[channel] * (1.0 - y) + bottom[channel] * y
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGB")


def radial_glow(size, color, strength=0.55):
    width, height = size
    x = np.linspace(-1.0, 1.0, width)[None, :]
    y = np.linspace(-1.0, 1.0, height)[:, None]
    distance = np.sqrt(x * x + y * y)
    falloff = np.clip(1.0 - distance / 0.95, 0.0, 1.0) ** 2.2
    arr = np.zeros((height, width, 3), dtype=np.float32)
    for channel in range(3):
        arr[:, :, channel] = color[channel] * falloff * strength
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGB")


def vignette(image, strength=0.55):
    width, height = image.size
    x = np.linspace(-1.0, 1.0, width)[None, :]
    y = np.linspace(-1.0, 1.0, height)[:, None]
    distance = np.sqrt(x * x + y * y) / 1.414
    mask = np.clip(1.0 - strength * distance ** 2.0, 0.0, 1.0)
    arr = np.asarray(image).astype(np.float32) * mask[:, :, None]
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGB")


def grain(image, amount=2.4):
    arr = np.asarray(image).astype(np.float32)
    rng = np.random.default_rng(7)
    noise = rng.normal(0.0, amount, arr.shape[:2])[:, :, None]
    return Image.fromarray(np.clip(arr + noise, 0, 255).astype(np.uint8), "RGB")


def fit(image, max_width, max_height):
    ratio = min(max_width / image.width, max_height / image.height)
    return image.resize((max(1, int(image.width * ratio)),
                         max(1, int(image.height * ratio))), Image.LANCZOS)


def plate(size, logo, dark, identity):
    width, height = size
    if dark:
        background = gradient(size, (9, 22, 30), (2, 6, 9))
    else:
        background = gradient(size, (247, 244, 236), (222, 218, 208))
    glow = radial_glow(size, identity["glow"], 0.22 if dark else 0.12)
    background = Image.fromarray(np.clip(
        np.asarray(background).astype(np.float32) + np.asarray(glow).astype(np.float32),
        0, 255).astype(np.uint8), "RGB")

    target_width = int(width * (0.78 if size[0] >= 3000 else 0.80))
    target_height = int(height * 0.46)
    logo = fit(logo, target_width, target_height)
    x = (width - logo.width) // 2
    y = (height - logo.height) // 2 - int(height * 0.015)
    background = background.convert("RGBA")
    background.alpha_composite(logo, (x, y))

    draw = ImageDraw.Draw(background)
    margin = max(24, width // 60)
    draw.rectangle([margin, margin, width - margin, height - margin],
                   outline=(255, 255, 255, 18) if dark else (10, 20, 26, 20),
                   width=max(1, width // 1200))
    try:
        label_size = max(16, width // 78)
        small_size = max(12, width // 128)
        font = ImageFont.truetype(DIN, label_size)
        small = ImageFont.truetype(DIN, small_size)
    except Exception:
        font = small = None
        label_size = small_size = 0
    if font:
        ink = (235, 230, 218) if dark else (12, 26, 34)
        muted = (150, 160, 164) if dark else (74, 90, 99)
        main_y = height - margin * 2 - label_size - small_size - max(8, width // 240)
        draw.text((margin * 2, main_y), identity["label"], font=font, fill=ink)
        draw.text((margin * 2, height - margin * 2 - small_size),
                  identity["sub"], font=small, fill=muted)
    background = vignette(background.convert("RGB"), 0.40 if dark else 0.18)
    background = grain(background, 2.0 if dark else 1.2)
    return background


def mark_plate(size, mark, dark, identity):
    width, height = size
    background = gradient(size, (9, 22, 30), (2, 6, 9)) if dark else \
        gradient(size, (247, 244, 236), (222, 218, 208))
    glow = radial_glow(size, identity["glow"], 0.30 if dark else 0.14)
    background = Image.fromarray(np.clip(
        np.asarray(background).astype(np.float32) + np.asarray(glow).astype(np.float32),
        0, 255).astype(np.uint8), "RGB").convert("RGBA")
    mark = fit(mark, int(width * 0.72), int(height * 0.72))
    background.alpha_composite(mark, ((width - mark.width) // 2,
                                      (height - mark.height) // 2))
    background = vignette(background.convert("RGB"), 0.35 if dark else 0.15)
    return grain(background, 1.8 if dark else 1.0)


def make_gif(frames, out, fps=24, width=640):
    if not os.path.isdir(frames):
        log("no frames for " + out)
        return
    images = []
    for name in sorted(os.listdir(frames)):
        if not name.endswith(".png"):
            continue
        image = Image.open(os.path.join(frames, name)).convert("RGB")
        image = image.resize((width, int(width * image.height / image.width)),
                             Image.LANCZOS)
        images.append(image)
    if not images:
        return
    images[0].save(out, save_all=True, append_images=images[1:],
                   duration=int(1000 / fps), loop=0, optimize=True)
    log("gif -> " + out)


def main():
    for folder, identity in IDENTITIES.items():
        base = os.path.join(LOGOS, folder)
        source = os.path.join(base, "Source")
        exports = os.path.join(base, "Exports")
        animations = os.path.join(base, "Animations")
        os.makedirs(exports, exist_ok=True)
        os.makedirs(animations, exist_ok=True)

        manifest_path = os.path.join(base, "identity_manifest.json")
        manifest = json.load(open(manifest_path, encoding="utf-8")) \
            if os.path.exists(manifest_path) else {"identity": folder, "files": []}
        manifest["exports"] = []
        manifest["animation"] = {}

        for variant in ("dark", "light"):
            logo_svg = os.path.join(source, "%s_Logo_%s.svg" % (identity["prefix"], variant))
            mark_svg = os.path.join(source, "%s_Mark_%s.svg" % (identity["prefix"], variant))
            logo_png = os.path.join(exports, "%s_Logo_%s_Transparent.png" %
                                    (identity["prefix"], variant))
            mark_png = os.path.join(exports, "%s_Mark_%s_Transparent.png" %
                                    (identity["prefix"], variant))
            render_svg(logo_svg, logo_png, 1600, 620, scale=2)
            render_svg(mark_svg, mark_png, 700, 620, scale=2)
            manifest["exports"].append(os.path.relpath(logo_png, ROOT))
            manifest["exports"].append(os.path.relpath(mark_png, ROOT))

            logo = Image.open(logo_png).convert("RGBA")
            mark = Image.open(mark_png).convert("RGBA")

            # Presentation plates at 4K and 1080p, dark and light.
            for width, height, suffix in ((3840, 2160, "4K"), (1920, 1080, "1080p")):
                composed = plate((width, height), logo, variant == "dark", identity)
                path = os.path.join(exports, "%s_Logo_%s_%s.png" %
                                    (identity["prefix"], variant, suffix))
                composed.save(path, optimize=True)
                manifest["exports"].append(os.path.relpath(path, ROOT))

            # Square mark plates.
            for width, height, suffix in ((1024, 1024, "1024"),):
                composed = mark_plate((width, height), mark, variant == "dark", identity)
                path = os.path.join(exports, "%s_Mark_%s_%s.png" %
                                    (identity["prefix"], variant, suffix))
                composed.save(path, optimize=True)
                manifest["exports"].append(os.path.relpath(path, ROOT))

        # GIF + poster from the rendered frames.
        gif_path = os.path.join(animations, identity["animation"] + "_preview.gif")
        make_gif(identity["frames"], gif_path)
        if os.path.exists(gif_path):
            manifest["animation"]["gif"] = os.path.relpath(gif_path, ROOT)
        poster_source = os.path.join(identity["frames"], "0064.png")
        if os.path.exists(poster_source):
            poster = os.path.join(animations, identity["animation"] + "_Poster.png")
            Image.open(poster_source).convert("RGB").save(poster, optimize=True)
            manifest["animation"]["poster"] = os.path.relpath(poster, ROOT)
        mp4 = os.path.join(animations, identity["animation"] + ".mp4")
        if os.path.exists(mp4):
            manifest["animation"]["video"] = os.path.relpath(mp4, ROOT)
        blend = os.path.join(animations, identity["animation"] + ".blend")
        if os.path.exists(blend):
            manifest["animation"]["blend"] = os.path.relpath(blend, ROOT)

        for path in list(manifest.get("files", [])) + manifest["exports"] + \
                list(manifest.get("animation", {}).values()):
            absolute = os.path.join(ROOT, path) if not os.path.isabs(path) else path
            if os.path.exists(absolute):
                manifest.setdefault("sha256", {})[path] = sha256(absolute)

        with open(manifest_path, "w", encoding="utf-8") as handle:
            json.dump(manifest, handle, indent=2)
        log("manifest -> " + manifest_path)


if __name__ == "__main__":
    main()
