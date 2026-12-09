#!/usr/bin/env python3
"""Create the editable LAST SIGNAL vector identity and its raster derivatives.

The game mark already existed as Blender-rendered artwork. This script adds the
missing master vector sources (logo and mark, dark and light) and exports the
transparent, 4K, 1080p and 1024 px variants from those vectors. The wordmark is
converted to outlines with fontTools so the SVG has no font dependency.

Run:
    python3 UnityProject/Tools/Branding/generate_game_identity.py
"""
import hashlib
import json
import os
import sys

from fontTools.ttLib import TTFont
from fontTools.pens.svgPathPen import SVGPathPen
from PIL import Image

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
LOGOS = os.path.join(ROOT, "Logos")
GAME = os.path.join(LOGOS, "Game_LastSignal")
SOURCE = os.path.join(GAME, "Source")
EXPORTS = os.path.join(GAME, "Exports")
ANIMATIONS = os.path.join(GAME, "Animations")

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from export_identities import (  # noqa: E402
    fit, gradient, grain, mark_plate, plate, radial_glow, render_svg, sha256,
    vignette,
)

FONT = os.path.join(ROOT, "Logos", "Fonts", "LastSignalDisplay-Bold.ttf")

PALETTES = {
    "dark": {
        "ink": "#F2EDE2",
        "ink_alt": "#D7E1E4",
        "signal": "#F0FEFF",
        "accent": "#FFD9C7",
        "rule": "#9FB6BF",
        "glow": (63, 224, 255),
    },
    "light": {
        "ink": "#0B1A24",
        "ink_alt": "#264552",
        "signal": "#0E7C93",
        "accent": "#D9501B",
        "rule": "#137D92",
        "glow": (19, 125, 146),
    },
}


def log(message):
    print("[GAME-IDENTITY] " + message, flush=True)


def glyph(fill, accent):
    """Three receiving arcs and a beacon dot, all authored as SVG paths."""
    parts = []
    # The arcs are the left side of concentric circles centred to the right of
    # the dot, so they open away from the signal origin.
    for radius, width in ((280, 30), (215, 28), (150, 26)):
        cx, cy = 470.0, 300.0
        upper = (cx + radius * -0.766044, cy + radius * -0.642788)
        lower = (cx + radius * -0.766044, cy + radius * 0.642788)
        parts.append(
            '<path d="M %.3f %.3f A %d %d 0 0 0 %.3f %.3f" fill="none" '
            'stroke="%s" stroke-width="%d" stroke-linecap="round"/>'
            % (upper[0], upper[1], radius, radius, lower[0], lower[1], fill, width))
    parts.append('<circle cx="150" cy="300" r="27" fill="%s"/>' % accent)
    return "".join(parts)


def text_paths(text, size, tracking, x, baseline, fill):
    font = TTFont(FONT)
    upm = font["head"].unitsPerEm
    scale = size / upm
    glyph_set = font.getGlyphSet()
    cmap = font.getBestCmap()
    widths = []
    commands = []
    for character in text:
        name = cmap.get(ord(character))
        if not name:
            widths.append(0)
            commands.append("")
            continue
        pen = SVGPathPen(glyph_set)
        glyph_set[name].draw(pen)
        widths.append(glyph_set[name].width)
        commands.append(pen.getCommands())
    total = sum(width * scale for width in widths) + tracking * size * (len(text) - 1)
    cursor = x - total * 0.5
    pieces = []
    for index, character in enumerate(text):
        if character != " " and commands[index]:
            pieces.append(
                '<g transform="translate(%.3f %.3f) scale(%.7f %.7f)">'
                '<path d="%s"/></g>'
                % (cursor, baseline, scale, -scale, commands[index]))
        cursor += widths[index] * scale + tracking * size
    return '<g fill="%s">%s</g>' % (fill, "".join(pieces)), total


def logo_svg(variant):
    palette = PALETTES[variant]
    wordmark, width = text_paths("LAST SIGNAL", 410, 0.14, 1920, 1320,
                                 palette["ink"])
    # The wordmark picks up the cool signal tint on its right-hand glyphs.
    wordmark_alt = ""
    if width > 0:
        wordmark_alt = (
            '<g clip-path="url(#right_half)">%s</g>'
            % wordmark.replace('fill="%s"' % palette["ink"],
                               'fill="%s"' % palette["ink_alt"]))
    svg = """<svg xmlns="http://www.w3.org/2000/svg" width="1920" height="960"
 viewBox="0 0 3840 1920" role="img" aria-label="LAST SIGNAL">
  <defs>
    <clipPath id="right_half"><rect x="1920" y="0" width="1920" height="1920"/></clipPath>
  </defs>
  <g transform="translate(1484 -220) scale(2.3)">%s</g>
  %s
  %s
  <path d="M 450 1630 L 2965 1630" fill="none" stroke="%s" stroke-width="8"
        stroke-linecap="square"/>
  <path d="M 3025 1630 L 3160 1630" fill="none" stroke="%s" stroke-width="18"
        stroke-linecap="square"/>
</svg>
""" % (glyph(palette["signal"], palette["accent"]), wordmark, wordmark_alt,
       palette["rule"], palette["accent"])
    return svg


def mark_svg(variant):
    palette = PALETTES[variant]
    return """<svg xmlns="http://www.w3.org/2000/svg" width="1024" height="1024"
 viewBox="0 0 1024 1024" role="img" aria-label="LAST SIGNAL mark">
  <g transform="translate(209 32) scale(1.6)">%s</g>
</svg>
""" % glyph(palette["signal"], palette["accent"])


def main():
    os.makedirs(SOURCE, exist_ok=True)
    os.makedirs(EXPORTS, exist_ok=True)
    identity = {
        "label": "LAST SIGNAL",
        "sub": "ORIGINAL GAME IDENTITY",
        "glow": (63, 224, 255),
    }
    exports = []
    for variant in ("dark", "light"):
        logo_path = os.path.join(SOURCE, "LAST_SIGNAL_Logo_%s.svg" % variant)
        mark_path = os.path.join(SOURCE, "LAST_SIGNAL_Mark_%s.svg" % variant)
        with open(logo_path, "w", encoding="utf-8") as handle:
            handle.write(logo_svg(variant))
        with open(mark_path, "w", encoding="utf-8") as handle:
            handle.write(mark_svg(variant))

        logo_png = os.path.join(EXPORTS, "LAST_SIGNAL_Logo_%s_Transparent.png" % variant)
        mark_png = os.path.join(EXPORTS, "LAST_SIGNAL_Mark_%s_Transparent.png" % variant)
        render_svg(logo_path, logo_png, 1920, 960, scale=2)
        render_svg(mark_path, mark_png, 1024, 1024, scale=2)
        exports += [logo_png, mark_png]

        logo = Image.open(logo_png).convert("RGBA")
        mark = Image.open(mark_png).convert("RGBA")
        for width, height, suffix in ((3840, 2160, "4K"), (1920, 1080, "1080p")):
            composed = plate((width, height), logo, variant == "dark", identity)
            path = os.path.join(EXPORTS, "LAST_SIGNAL_Logo_%s_%s.png" % (variant, suffix))
            composed.save(path, optimize=True)
            exports.append(path)
        composed = mark_plate((1024, 1024), mark, variant == "dark", identity)
        path = os.path.join(EXPORTS, "LAST_SIGNAL_Mark_%s_1024.png" % variant)
        composed.save(path, optimize=True)
        exports.append(path)
        log("wrote %s assets" % variant)

    manifest_path = os.path.join(GAME, "identity_manifest.json")
    all_files = []
    for base, _, names in os.walk(GAME):
        for name in sorted(names):
            if name.startswith(".") or name.endswith(".blend1"):
                continue
            if os.path.join(base, name) == manifest_path:
                continue
            all_files.append(os.path.join(base, name))
    all_files.sort()

    exports_all = sorted(
        os.path.join(EXPORTS, name) for name in os.listdir(EXPORTS)
        if not name.startswith("."))
    icons = sorted(
        os.path.join(GAME, "Application_Icon", name)
        for name in os.listdir(os.path.join(GAME, "Application_Icon"))
        if not name.startswith(".") and
        os.path.isfile(os.path.join(GAME, "Application_Icon", name)))
    manifest = {
        "identity": "Game_LastSignal",
        "files": [os.path.relpath(p, ROOT) for p in all_files
                  if p.startswith(SOURCE + os.sep) or p.endswith(".blend")],
        "palettes": {
            "dark": {"ink": PALETTES["dark"]["ink"],
                     "signal": PALETTES["dark"]["signal"],
                     "accent": PALETTES["dark"]["accent"]},
            "light": {"ink": PALETTES["light"]["ink"],
                      "signal": PALETTES["light"]["signal"],
                      "accent": PALETTES["light"]["accent"]},
        },
        "exports": [os.path.relpath(p, ROOT) for p in exports_all],
        "animation": {
            "blend": "Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal.blend",
            "gif": "Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal/LAST_SIGNAL_LogoReveal.gif",
            "video": "Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal.mp4",
            "poster": "Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal_Poster.png",
            "frames": "Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal/frames",
        },
        "applicationIcon": [os.path.relpath(p, ROOT) for p in icons],
        "sha256": {},
    }
    for path in all_files:
        rel = os.path.relpath(path, ROOT)
        manifest["sha256"][rel] = sha256(path)
    with open(manifest_path, "w", encoding="utf-8") as handle:
        json.dump(manifest, handle, indent=2)
        handle.write("\n")
    log("wrote %s with %d hashes" % (manifest_path, len(manifest["sha256"])))


if __name__ == "__main__":
    main()
