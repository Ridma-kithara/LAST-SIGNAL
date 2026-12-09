#!/usr/bin/env python3
"""
LAST SIGNAL - original studio and team identity generator.

Builds two distinct, original vector identities as SVG (text converted to
outlines with fontTools from the project's own display face, so the files are
true vectors with no system-font dependency), plus palette variants for dark
and light backgrounds.

  RK VANTAGE GAMES  - premium studio mark: gold/ivory V-aperture in a hex
  NEXUS FORGE       - competition team: forged N, open hex, sparks, orange/cyan

No third-party mark is copied, traced or recoloured. Every path is authored
here from primitives and the original LAST SIGNAL Display typeface.

Run:
    python3 UnityProject/Tools/Branding/generate_identities.py
"""

import hashlib
import json
import math
import os
import sys

from fontTools.ttLib import TTFont, TTCollection
from fontTools.pens.svgPathPen import SVGPathPen

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
LOGOS = os.path.join(ROOT, "Logos")

FONT_DISPLAY = os.path.join(ROOT, "Logos", "Fonts",
                            "LastSignalDisplay-Bold.ttf")


def log(message):
    print("[IDENTITY] " + message, flush=True)


def load_font(path, index=0):
    # The build owns its typeface; the index argument is kept so existing
    # call sites stay readable.
    return TTFont(path)


def glyph_commands(font, character):
    cmap = font.getBestCmap()
    name = cmap.get(ord(character))
    if not name:
        return "", 0
    glyph_set = font.getGlyphSet()
    pen = SVGPathPen(glyph_set)
    glyph = glyph_set[name]
    glyph.draw(pen)
    return pen.getCommands(), glyph.width


def measure(font, text, size, tracking):
    upm = font["head"].unitsPerEm
    scale = size / upm
    widths = []
    for character in text:
        if character == " ":
            widths.append(font["hmtx"][font.getBestCmap()[ord(" ")]][0])
        else:
            _, width = glyph_commands(font, character)
            widths.append(width)
    total = sum(w * scale for w in widths) + tracking * size * max(0, len(text) - 1)
    return total, widths, scale


def text_group(font, text, size, tracking, x, y, fill, prefix,
               anchor="start", opacity=None):
    total, widths, scale = measure(font, text, size, tracking)
    if anchor == "middle":
        x -= total * 0.5
    elif anchor == "end":
        x -= total
    pieces = []
    cursor = x
    for index, character in enumerate(text):
        if character != " ":
            commands, _ = glyph_commands(font, character)
            if commands:
                pieces.append(
                    '<g transform="translate(%.3f %.3f) scale(%.6f %.6f)">'
                    '<path id="%s_%d" d="%s"/></g>'
                    % (cursor, y, scale, -scale, prefix, index, commands))
        cursor += widths[index] * scale + tracking * size
    style = ' fill="%s"' % fill
    if opacity is not None:
        style += ' opacity="%.3f"' % opacity
    return '<g%s>%s</g>' % (style, "".join(pieces)), total


def poly(points, fill, ident, stroke=None, stroke_width=0, extra=""):
    path = "M " + " L ".join("%.2f %.2f" % p for p in points) + " Z"
    attrs = 'd="%s" fill="%s"' % (path, fill)
    if stroke:
        attrs += ' stroke="%s" stroke-width="%s"' % (stroke, stroke_width)
    if extra:
        attrs += " " + extra
    return '<path id="%s" %s/>' % (ident, attrs)


def line(x1, y1, x2, y2, color, width, ident, opacity=1.0, cap="butt"):
    return ('<path id="%s" d="M %.2f %.2f L %.2f %.2f" fill="none" '
            'stroke="%s" stroke-width="%.2f" stroke-linecap="%s" '
            'opacity="%.3f"/>'
            % (ident, x1, y1, x2, y2, color, width, cap, opacity))


def diamond(cx, cy, rx, ry, fill, ident):
    return poly([(cx, cy - ry), (cx + rx, cy), (cx, cy + ry), (cx - rx, cy)],
                fill, ident)


def star(cx, cy, outer, inner, points, fill, ident):
    coords = []
    for i in range(points * 2):
        angle = -math.pi / 2 + i * math.pi / points
        radius = outer if i % 2 == 0 else inner
        coords.append((cx + math.cos(angle) * radius,
                       cy + math.sin(angle) * radius))
    return poly(coords, fill, ident)


def rk_mark(palette, prefix="MARK"):
    gold = palette["metal"]
    light = palette["light"]
    deep = palette["deep"]
    accent = palette["accent"]

    # Hex aperture: double ring, open centre.
    hex_outer = [(270, 108), (456, 205), (456, 415), (270, 512), (84, 415), (84, 205)]
    hex_inner = [(270, 146), (423, 228), (423, 392), (270, 474), (117, 392), (117, 228)]
    parts = [
        poly(hex_outer, "none", prefix + "_hex_outer", stroke=gold, stroke_width=11),
        poly(hex_inner, "none", prefix + "_hex_inner", stroke=gold, stroke_width=3,
             extra='opacity="0.72"'),
        # Horizon / signal baseline behind the V.
        line(132, 352, 408, 352, light, 3, prefix + "_horizon", opacity=0.65),
        # The V-aperture: two blades converging into a signal point.
        poly([(158, 214), (214, 214), (270, 348), (326, 214), (382, 214),
              (300, 452), (270, 492), (240, 452)],
             gold, prefix + "_v"),
        # Vertical signal spine and beacon at the crown of the aperture.
        line(270, 206, 270, 330, light, 7, prefix + "_spine"),
        diamond(270, 176, 14, 23, accent, prefix + "_beacon"),
        diamond(270, 176, 5, 10, light, prefix + "_beacon_core"),
    ]
    return "".join(parts)


def nexus_mark(palette, prefix="MARK"):
    orange = palette["metal"]
    cyan = palette["light"]
    ivory = palette["light2"]
    deep = palette["deep"]

    # Open hex frame, broken at top and bottom so it reads as a forge aperture.
    frame = [
        line(270, 112, 452, 208, cyan, 9, prefix + "_frame_tr"),
        line(452, 208, 452, 412, cyan, 9, prefix + "_frame_r"),
        line(452, 412, 270, 508, cyan, 9, prefix + "_frame_br"),
        line(270, 508, 88, 412, cyan, 9, prefix + "_frame_bl"),
        line(88, 412, 88, 208, cyan, 9, prefix + "_frame_l"),
        line(88, 208, 270, 112, cyan, 9, prefix + "_frame_tl"),
    ]
    # Forged N: two uprights and a diagonal, chisel-cut.
    n_parts = [
        poly([(150, 190), (204, 190), (204, 430), (150, 430)], orange,
             prefix + "_n_left"),
        poly([(336, 190), (390, 190), (390, 430), (336, 430)], orange,
             prefix + "_n_right"),
        poly([(204, 190), (258, 190), (390, 402), (390, 430), (336, 430),
              (204, 218)], orange, prefix + "_n_diag"),
        # Chisel highlight along the diagonal.
        line(230, 232, 360, 424, ivory, 4, prefix + "_n_chisel", opacity=0.55),
        # Forge bed.
        line(150, 458, 390, 458, cyan, 8, prefix + "_bed"),
        line(170, 458, 150, 486, cyan, 6, prefix + "_foot_l"),
        line(370, 458, 390, 486, cyan, 6, prefix + "_foot_r"),
    ]
    # Central spark: four long points, four short, plus embers.
    spark = [star(286, 300, 50, 13, 4, ivory, prefix + "_spark"),
             star(286, 300, 23, 7, 4, orange, prefix + "_spark_core")]
    embers = []
    ember_specs = [(348, 170, 6), (382, 214, 4), (330, 132, 4),
                   (410, 260, 3), (196, 150, 4), (166, 196, 3)]
    for index, (x, y, r) in enumerate(ember_specs):
        embers.append('<circle id="%s_ember_%d" cx="%d" cy="%d" r="%d" '
                      'fill="%s" opacity="0.9"/>'
                      % (prefix, index, x, y, r, orange))
    return "".join(frame + n_parts + spark + embers)


def rk_wordmark(palette):
    futura = load_font(FONT_DISPLAY)       # LAST SIGNAL Display Bold
    din = load_font(FONT_DISPLAY)
    light = palette["light"]
    metal = palette["metal"]
    muted = palette["muted"]

    parts = []
    parts.append(line(560, 206, 620, 206, metal, 4, "RULE_rk_top"))
    parts.append(line(560, 206, 560, 186, metal, 4, "RULE_rk_top_v"))
    body, width = text_group(futura, "RK VANTAGE", 112, 0.115, 560, 306,
                             light, "WORD_rk")
    parts.append(body)
    parts.append(line(560, 338, 560 + width, 338, metal, 2.5,
                      "RULE_rk_mid", opacity=0.8))
    games, games_width = text_group(din, "GAMES", 96, 0.34, 562, 432,
                                    metal, "WORD_rk_games")
    parts.append(games)
    sub, _ = text_group(din, "INTERACTIVE ENTERTAINMENT", 28, 0.30, 566, 486,
                        muted, "SUB_rk")
    parts.append(sub)
    return "".join(parts), width


def nexus_wordmark(palette):
    futura_bold = load_font(FONT_DISPLAY)   # LAST SIGNAL Display Bold
    din_alt = load_font(FONT_DISPLAY)
    light = palette["light2"]
    orange = palette["metal"]
    cyan = palette["light"]

    parts = []
    parts.append(line(560, 198, 610, 198, cyan, 4, "RULE_nx_top"))
    parts.append(line(560, 198, 560, 178, cyan, 4, "RULE_nx_top_v"))
    body, width = text_group(futura_bold, "NEXUS", 132, 0.055, 560, 300,
                             light, "WORD_nx")
    parts.append(body)
    forge, forge_width = text_group(din_alt, "FORGE", 132, 0.13, 562, 432,
                                    orange, "WORD_nx_forge")
    parts.append(forge)
    parts.append(line(562, 338, 562 + max(width, forge_width), 338, cyan, 2.5,
                      "RULE_nx_mid", opacity=0.8))
    sub, _ = text_group(din_alt, "COMPETITION TEAM", 27, 0.32, 566, 486,
                        cyan, "SUB_nx")
    parts.append(sub)
    return "".join(parts), max(width, forge_width)


def build_svg(identity, palette, mark_only=False):
    if identity == "rk":
        mark = rk_mark(palette)
        word, width = rk_wordmark(palette)
        title = "RK VANTAGE GAMES"
        mark_gradient = "rkgold"
        defs = '''
  <linearGradient id="rkgold" x1="0" y1="0" x2="0.15" y2="1">
    <stop offset="0" stop-color="%(hi)s"/><stop offset="0.42" stop-color="%(metal)s"/>
    <stop offset="1" stop-color="%(lo)s"/>
  </linearGradient>''' % {"hi": palette["metal_hi"], "metal": palette["metal"],
                            "lo": palette["metal_lo"]}
    else:
        mark = nexus_mark(palette)
        word, width = nexus_wordmark(palette)
        title = "NEXUS FORGE"
        mark_gradient = "nxorange"
        defs = '''
  <linearGradient id="nxorange" x1="0" y1="0" x2="0.3" y2="1">
    <stop offset="0" stop-color="%(hi)s"/><stop offset="0.5" stop-color="%(metal)s"/>
    <stop offset="1" stop-color="%(lo)s"/>
  </linearGradient>''' % {"hi": palette["metal_hi"], "metal": palette["metal"],
                            "lo": palette["metal_lo"]}

    # Replace the palette metal token used in the mark with the gradient id.
    mark = mark.replace('fill="%s"' % palette["metal"], 'fill="url(#%s)"' % mark_gradient)
    mark = mark.replace('stroke="%s"' % palette["metal"], 'stroke="url(#%s)"' % mark_gradient)
    word = word.replace('fill="%s"' % palette["metal"], 'fill="url(#%s)"' % mark_gradient)

    width_px = 700 if mark_only else 1600
    height_px = 620
    view = "70 90 400 440" if mark_only else "0 0 1600 620"
    body = mark if mark_only else (mark + word)
    return '''<?xml version="1.0" encoding="UTF-8"?>
<svg xmlns="http://www.w3.org/2000/svg" width="%(w)d" height="%(h)d"
     viewBox="%(view)s" role="img" aria-label="%(title)s">
  <title>%(title)s</title>
  <desc>Original LAST SIGNAL %(title)s identity. Vector source.</desc>
  <defs>%(defs)s
  </defs>
  %(body)s
</svg>
''' % {"w": width_px, "h": height_px, "view": view, "title": title,
       "defs": defs, "body": body}


RK_DARK = {
    "metal": "#C8A24A", "metal_hi": "#F2D891", "metal_lo": "#8A6722",
    "light": "#F2EDE2", "light2": "#F2EDE2", "accent": "#E8C46A",
    "deep": "#0B1A24", "muted": "#9FA9AC",
}
RK_LIGHT = {
    "metal": "#A67C1E", "metal_hi": "#D8B25A", "metal_lo": "#6F4E12",
    "light": "#0B1A24", "light2": "#0B1A24", "accent": "#8A6722",
    "deep": "#F2EDE2", "muted": "#4A5A63",
}
NX_DARK = {
    "metal": "#FF6B2C", "metal_hi": "#FFB26B", "metal_lo": "#B33A0E",
    "light": "#59C7D8", "light2": "#F2EDE2", "accent": "#FF6B2C",
    "deep": "#12161A", "muted": "#9FB0B6",
}
NX_LIGHT = {
    "metal": "#D9501B", "metal_hi": "#F08A4A", "metal_lo": "#8F2E08",
    "light": "#137D92", "light2": "#12161A", "accent": "#D9501B",
    "deep": "#F2EDE2", "muted": "#46545A",
}


def files_under(folder):
    for base, _, names in os.walk(folder):
        for name in sorted(names):
            if name.startswith(".") or name.endswith(".blend1"):
                continue
            yield os.path.join(base, name)


def sha256_file(path):
    digest = hashlib.sha256()
    with open(path, "rb") as handle:
        for chunk in iter(lambda: handle.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest()


def write_identity(identity, name, palettes):
    base = os.path.join(LOGOS, name)
    source = os.path.join(base, "Source")
    exports = os.path.join(base, "Exports")
    os.makedirs(source, exist_ok=True)
    os.makedirs(exports, exist_ok=True)
    manifest = {"identity": name, "files": [], "palettes": {}}

    for variant, palette in palettes.items():
        full = build_svg(identity, palette, mark_only=False)
        mark = build_svg(identity, palette, mark_only=True)
        for kind, text in (("Logo", full), ("Mark", mark)):
            path = os.path.join(source, "%s_%s_%s.svg" % (
                name.upper().replace(" ", "_"), kind, variant))
            with open(path, "w", encoding="utf-8") as handle:
                handle.write(text)
            manifest["files"].append(os.path.relpath(path, ROOT))
            log("wrote " + path)
        manifest["palettes"][variant] = palette
    manifest["sha256"] = {}
    for path in sorted(files_under(base)):
        if os.path.basename(path) == "identity_manifest.json":
            continue
        manifest["sha256"][os.path.relpath(path, ROOT).replace(os.sep, "/")] = \
            sha256_file(path)
    with open(os.path.join(base, "identity_manifest.json"), "w", encoding="utf-8") as handle:
        json.dump(manifest, handle, indent=2)
        handle.write("\n")
    return manifest


def main():
    write_identity("rk", "Studio_RK_Vantage",
                   {"dark": RK_DARK, "light": RK_LIGHT})
    write_identity("nx", "Team_Nexus_Forge",
                   {"dark": NX_DARK, "light": NX_LIGHT})
    log("done")


if __name__ == "__main__":
    main()
