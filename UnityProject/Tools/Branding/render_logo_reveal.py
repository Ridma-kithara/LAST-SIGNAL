"""
LAST SIGNAL - logo reveal exporter.

Renders a parameterised logo sting to a PNG frame sequence plus an animated
GIF preview. It accepts ANY logo image, so the same command produces the
RK VANTAGE GAMES and NEXUS FORGE stings when the owner supplies those files.

Usage:
    python3 render_logo_reveal.py \
        --logo ../../Logos/Game_LastSignal/Exports/LAST_SIGNAL_Logo_Transparent.png \
        --out ../../Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal \
        --name LAST_SIGNAL_LogoReveal

Options:
    --plate solid|transparent   Background plate (default: solid)
    --fade 0.9 --hold 1.6 --out-fade 0.7   Timing in seconds
    --fps 30 --width 1280 --height 720
"""

import argparse
import json
import math
import os

import numpy as np
from PIL import Image, ImageDraw, ImageFilter


def log(message):
    print("[REVEAL] " + message, flush=True)


def trim(image):
    box = image.split()[3].getbbox()
    return image.crop(box) if box else image


def plate(size, top=(12, 34, 44), bottom=(4, 11, 15)):
    w, h = size
    y = np.linspace(0.0, 1.0, h)[:, None]
    x = np.linspace(0.0, 1.0, w)[None, :]
    arr = np.zeros((h, w, 3), dtype=np.float32)
    for c in range(3):
        arr[:, :, c] = top[c] * (1.0 - y) + bottom[c] * y
    cx, cy = 0.5, 0.44
    d = np.sqrt((x - cx) ** 2 * (w / h) ** 2 + (y - cy) ** 2)
    glow = np.clip(1.0 - d / 0.9, 0.0, 1.0) ** 2
    for c in range(3):
        arr[:, :, c] += glow * (30.0 if c == 2 else 18.0)
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGB").convert("RGBA")


def fit(image, max_width, max_height):
    ratio = min(max_width / image.width, max_height / image.height)
    return image.resize((max(1, int(image.width * ratio)),
                         max(1, int(image.height * ratio))), Image.LANCZOS)


def glow_layer(logo, radius, strength):
    arr = np.asarray(logo).astype(np.float32)
    alpha = arr[:, :, 3:4] / 255.0
    bright = arr[:, :, :3] * alpha * strength
    glow = Image.fromarray(np.clip(bright, 0, 255).astype(np.uint8), "RGB")
    glow = glow.filter(ImageFilter.GaussianBlur(radius))
    mask = logo.split()[3].filter(ImageFilter.GaussianBlur(radius * 0.7))
    out = glow.convert("RGBA")
    out.putalpha(mask)
    return out


def ease_out_cubic(t):
    return 1.0 - (1.0 - t) ** 3


def frame_at(base, logo, t, cfg):
    """Compose one frame at normalised time t (0..1)."""
    fade_in, hold, fade_out = cfg["fade"], cfg["hold"], cfg["out_fade"]
    total = fade_in + hold + fade_out
    seconds = t * total

    if seconds < fade_in:
        p = seconds / fade_in
        alpha = ease_out_cubic(p)
        scale = cfg["start_scale"] + (cfg["end_scale"] - cfg["start_scale"]) * alpha
        glow = cfg["glow"] * (1.0 - alpha) + 0.10
    elif seconds < fade_in + hold:
        p = (seconds - fade_in) / hold
        alpha = 1.0
        scale = cfg["end_scale"]
        glow = 0.10 + cfg["glow"] * (0.5 + 0.5 * math.sin(p * math.pi * 2.0))
    else:
        p = (seconds - fade_in - hold) / fade_out
        alpha = 1.0 - p
        scale = cfg["end_scale"]
        glow = cfg["glow"] * (1.0 - p)

    width = max(1, int(logo.width * scale))
    height = max(1, int(logo.height * scale))
    scaled = logo.resize((width, height), Image.LANCZOS)
    x = (base.width - width) // 2
    y = (base.height - height) // 2

    frame = base.copy()
    if base.mode == "RGBA" and cfg["plate"] == "transparent":
        frame = Image.new("RGBA", base.size, (0, 0, 0, 0))

    halo = glow_layer(scaled, max(6, int(base.width * 0.012)),
                      max(0.0, glow * 1.8))
    halo.putalpha(halo.split()[3].point(lambda v: int(v * alpha)))
    frame.alpha_composite(halo, (x, y))

    body = scaled.copy()
    body.putalpha(body.split()[3].point(lambda v: int(v * alpha)))
    frame.alpha_composite(body, (x, y))
    return frame


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--logo", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--name", default="LogoReveal")
    parser.add_argument("--plate", choices=["solid", "transparent"], default="solid")
    parser.add_argument("--fade", type=float, default=0.9)
    parser.add_argument("--hold", type=float, default=1.6)
    parser.add_argument("--out-fade", type=float, default=0.7)
    parser.add_argument("--fps", type=int, default=30)
    parser.add_argument("--width", type=int, default=1280)
    parser.add_argument("--height", type=int, default=720)
    parser.add_argument("--start-scale", type=float, default=1.06)
    parser.add_argument("--end-scale", type=float, default=1.0)
    parser.add_argument("--glow", type=float, default=0.55)
    parser.add_argument("--gif-width", type=int, default=640)
    args = parser.parse_args()

    cfg = {
        "fade": args.fade,
        "hold": args.hold,
        "out_fade": args.out_fade,
        "start_scale": args.start_scale,
        "end_scale": args.end_scale,
        "glow": args.glow,
        "plate": args.plate,
    }

    logo = trim(Image.open(args.logo).convert("RGBA"))
    logo = fit(logo, int(args.width * 0.66), int(args.height * 0.62))

    os.makedirs(args.out, exist_ok=True)
    frames_dir = os.path.join(args.out, "frames")
    os.makedirs(frames_dir, exist_ok=True)

    base = plate((args.width, args.height)) if args.plate == "solid" \
        else Image.new("RGBA", (args.width, args.height), (0, 0, 0, 0))

    total_seconds = args.fade + args.hold + args.out_fade
    frame_count = max(2, int(round(total_seconds * args.fps)))
    preview = []

    for index in range(frame_count):
        t = index / (frame_count - 1)
        frame = frame_at(base, logo, t, cfg)
        frame.save(os.path.join(frames_dir, "%s_%04d.png" % (args.name, index)),
                   optimize=True)
        preview.append(frame.convert("RGB").resize(
            (args.gif_width, int(args.gif_width * args.height / args.width)),
            Image.LANCZOS))
        if index % 10 == 0:
            log("frame %d/%d" % (index + 1, frame_count))

    gif_path = os.path.join(args.out, args.name + ".gif")
    preview[0].save(gif_path, save_all=True, append_images=preview[1:],
                    duration=int(1000 / args.fps), loop=0, optimize=True)
    log("gif -> " + gif_path)

    manifest = {
        "name": args.name,
        "sourceLogo": os.path.abspath(args.logo),
        "frameCount": frame_count,
        "fps": args.fps,
        "resolution": [args.width, args.height],
        "durationSeconds": round(total_seconds, 3),
        "timing": {"fadeIn": args.fade, "hold": args.hold, "fadeOut": args.out_fade},
        "motion": {"startScale": args.start_scale, "endScale": args.end_scale,
                   "glow": args.glow},
        "plate": args.plate,
        "framesDirectory": "frames",
        "gif": os.path.basename(gif_path),
        "note": "Parameterised pipeline. Re-run with --logo <path> for any "
                "studio or technology mark once the owner supplies it."
    }
    with open(os.path.join(args.out, "reveal_manifest.json"), "w",
              encoding="utf-8") as handle:
        json.dump(manifest, handle, indent=2)
    log("manifest written")
    log("done")


if __name__ == "__main__":
    main()
