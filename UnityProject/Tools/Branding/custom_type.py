#!/usr/bin/env python3
"""Author the LAST SIGNAL in-house display typeface.

This script draws every glyph from scratch on a 1000-unit em grid and compiles
a real TrueType font. The face is a condensed, square-shouldered technical
display cut with chamfered outer corners: it is used for all three identity
wordmarks and for the presentation plates, so no system or third-party font is
required to rebuild the branding.

The font is project-owned. It is not derived from, traced from, or renamed
from any commercial typeface.

Run:
    python3 UnityProject/Tools/Branding/custom_type.py
"""

import os

from fontTools.fontBuilder import FontBuilder
from fontTools.pens.ttGlyphPen import TTGlyphPen

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
FONT_DIR = os.path.join(ROOT, "Logos", "Fonts")
FONT_PATH = os.path.join(FONT_DIR, "LastSignalDisplay-Bold.ttf")

UPEM = 1000
CAP = 700
STEM = 120
ADVANCE = 500
FAMILY = "LAST SIGNAL Display"
STYLE = "Bold"
PS_NAME = "LastSignalDisplay-Bold"


def rect(x0, y0, x1, y1):
    """Counter-clockwise rectangle contour."""
    return [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]


def chamfer(x0, y0, x1, y1, cut):
    """Rectangle with 45-degree corner cuts; keeps the machined look."""
    return [
        (x0 + cut, y0), (x1 - cut, y0), (x1, y0 + cut),
        (x1, y1 - cut), (x1 - cut, y1), (x0 + cut, y1),
        (x0, y1 - cut), (x0, y0 + cut),
    ]


def hole(points):
    """Reverse a contour so it cuts a counter instead of adding a shape."""
    return list(reversed(points))


def glyph(advance, contours):
    return advance, contours


# Every contour is filled with the non-zero winding rule. Outer shapes are
# counter-clockwise, counters are clockwise, and overlapping outer shapes merge
# into a single silhouette.

GLYPHS = {}

GLYPHS[" "] = glyph(240, [])

# ---------------------------------------------------------------- capitals
GLYPHS["A"] = glyph(500, [
    # Two converging strokes meet at a true apex. The trapezoidal crossbar
    # follows the outer edges; the triangular counter sits above it.
    [(0, 0), (130, 0), (230, 700), (220, 700)],
    [(310, 0), (440, 0), (220, 700), (210, 700)],
    [(81, 260), (358, 260), (321, 380), (119, 380)],
    hole([(184, 380), (256, 380), (220, 630)]),
])

GLYPHS["B"] = glyph(500, [
    rect(0, 0, 120, 700),
    rect(0, 580, 440, 700),
    rect(320, 420, 440, 580),
    rect(0, 300, 400, 420),
    rect(320, 120, 440, 300),
    rect(0, 0, 440, 120),
    hole(rect(120, 420, 320, 580)),
    hole(rect(120, 120, 320, 300)),
])

GLYPHS["C"] = glyph(500, [
    rect(0, 0, 120, 700),
    rect(0, 580, 440, 700),
    rect(0, 0, 440, 120),
])

GLYPHS["D"] = glyph(500, [
    rect(0, 0, 120, 700),
    [(0, 0), (300, 0), (440, 140), (440, 560), (300, 700), (0, 700)],
    hole([(120, 120), (300, 120), (320, 180), (320, 520),
          (300, 580), (120, 580)]),
])

GLYPHS["E"] = glyph(500, [
    rect(0, 0, 120, 700),
    rect(0, 580, 440, 700),
    rect(0, 300, 380, 420),
    rect(0, 0, 440, 120),
])

GLYPHS["F"] = glyph(500, [
    rect(0, 0, 120, 700),
    rect(0, 580, 440, 700),
    rect(0, 300, 360, 420),
])

GLYPHS["G"] = glyph(500, [
    rect(0, 0, 120, 700),
    rect(0, 580, 440, 700),
    rect(0, 0, 440, 120),
    rect(320, 0, 440, 300),
    rect(220, 300, 440, 420),
    hole(rect(120, 120, 320, 300)),
])

GLYPHS["H"] = glyph(500, [
    rect(0, 0, 120, 700),
    rect(320, 0, 440, 700),
    rect(0, 300, 440, 420),
])

GLYPHS["I"] = glyph(220, [rect(0, 0, 120, 700)])

GLYPHS["J"] = glyph(500, [
    [(320, 700), (440, 700), (440, 0), (0, 0),
     (0, 240), (120, 240), (120, 120), (320, 120)],
])

GLYPHS["K"] = glyph(500, [
    rect(0, 0, 120, 700),
    [(120, 390), (230, 390), (440, 700), (330, 700)],
    [(120, 310), (230, 310), (440, 0), (330, 0)],
])

GLYPHS["L"] = glyph(500, [
    rect(0, 0, 120, 700),
    rect(0, 0, 440, 120),
])

GLYPHS["M"] = glyph(540, [
    [(0, 0), (130, 0), (130, 520), (220, 300), (310, 520), (310, 0),
     (440, 0), (440, 700), (310, 700), (220, 470), (130, 700), (0, 700)],
])

GLYPHS["N"] = glyph(500, [
    [(0, 0), (130, 0), (130, 480), (310, 0), (440, 0),
     (440, 700), (310, 700), (310, 220), (130, 700), (0, 700)],
])

GLYPHS["O"] = glyph(500, [
    chamfer(0, 0, 440, 700, 40),
    hole(chamfer(120, 120, 320, 580, 26)),
])

GLYPHS["P"] = glyph(500, [
    rect(0, 0, 120, 700),
    rect(0, 600, 440, 700),
    rect(320, 400, 440, 600),
    rect(0, 300, 440, 400),
    hole(rect(120, 400, 320, 600)),
])

GLYPHS["Q"] = glyph(500, [
    chamfer(0, 0, 440, 700, 40),
    hole(chamfer(120, 120, 320, 580, 26)),
    [(330, 240), (470, 40), (510, 90), (380, 290)],
])

GLYPHS["R"] = glyph(500, [
    rect(0, 0, 120, 700),
    rect(0, 600, 440, 700),
    rect(320, 400, 440, 600),
    rect(0, 300, 440, 400),
    hole(rect(120, 400, 320, 600)),
    [(240, 300), (350, 300), (440, 0), (320, 0)],
])

GLYPHS["S"] = glyph(500, [
    rect(0, 580, 440, 700),
    rect(0, 380, 120, 580),
    rect(0, 380, 440, 500),
    rect(320, 120, 440, 380),
    rect(0, 0, 440, 120),
])

GLYPHS["T"] = glyph(500, [
    rect(0, 580, 440, 700),
    rect(160, 0, 280, 580),
])

GLYPHS["U"] = glyph(500, [
    rect(0, 0, 120, 700),
    rect(320, 0, 440, 700),
    rect(0, 0, 440, 120),
])

GLYPHS["V"] = glyph(500, [
    [(0, 700), (140, 700), (220, 120), (300, 700), (440, 700),
     (280, 0), (160, 0)],
])

GLYPHS["W"] = glyph(540, [
    [(0, 700), (130, 700), (220, 220), (310, 700), (440, 700),
     (320, 0), (220, 90), (120, 0)],
])

GLYPHS["X"] = glyph(500, [
    [(0, 700), (150, 700), (440, 0), (290, 0)],
    [(290, 700), (440, 700), (150, 0), (0, 0)],
])

GLYPHS["Y"] = glyph(500, [
    [(0, 700), (140, 700), (220, 400), (300, 700), (440, 700),
     (280, 240), (280, 0), (160, 0), (160, 240)],
])

GLYPHS["Z"] = glyph(500, [
    [(0, 700), (440, 700), (440, 560), (230, 560), (440, 140),
     (440, 0), (0, 0), (0, 140), (210, 140), (0, 560)],
])

# ------------------------------------------------------------------ digits
GLYPHS["0"] = GLYPHS["O"]
GLYPHS["1"] = glyph(500, [
    rect(160, 0, 280, 580),
    [(160, 580), (280, 700), (280, 580)],
])
GLYPHS["2"] = glyph(500, [
    rect(0, 580, 440, 700),
    rect(320, 420, 440, 580),
    rect(0, 300, 440, 420),
    rect(0, 120, 120, 300),
    rect(0, 0, 440, 120),
])
GLYPHS["3"] = glyph(500, [
    rect(0, 580, 440, 700),
    rect(320, 420, 440, 580),
    rect(0, 300, 440, 420),
    rect(320, 120, 440, 300),
    rect(0, 0, 440, 120),
])
GLYPHS["4"] = glyph(500, [
    rect(0, 280, 120, 700),
    rect(0, 280, 440, 400),
    rect(320, 0, 440, 700),
])
GLYPHS["5"] = glyph(500, [
    [(0, 700), (440, 700), (440, 580), (120, 580), (0, 700)],
    rect(0, 420, 120, 580),
    rect(0, 300, 440, 420),
    rect(320, 120, 440, 300),
    rect(0, 0, 440, 120),
])
GLYPHS["6"] = glyph(500, [
    rect(0, 0, 120, 700),
    rect(0, 580, 440, 700),
    rect(0, 300, 440, 420),
    rect(320, 120, 440, 300),
    rect(0, 0, 440, 120),
    hole(rect(120, 120, 320, 300)),
])
GLYPHS["7"] = glyph(500, [
    rect(0, 580, 440, 700),
    [(300, 580), (440, 580), (220, 0), (80, 0)],
])
GLYPHS["8"] = glyph(500, [
    chamfer(0, 0, 440, 700, 34),
    hole(rect(120, 440, 320, 580)),
    hole(rect(120, 120, 320, 300)),
])
GLYPHS["9"] = glyph(500, [
    rect(0, 580, 440, 700),
    rect(0, 420, 120, 580),
    rect(320, 0, 440, 580),
    rect(0, 300, 440, 420),
    rect(0, 0, 440, 120),
    hole(rect(120, 420, 320, 580)),
])

# ------------------------------------------------------------- punctuation
GLYPHS["."] = glyph(260, [rect(0, 0, 120, 120)])
GLYPHS[","] = glyph(260, [
    rect(0, 0, 120, 120),
    [(0, 0), (120, 0), (120, -110), (40, -170), (0, -120)],
])
GLYPHS["-"] = glyph(380, [rect(0, 280, 300, 380)])
GLYPHS[":"] = glyph(260, [
    rect(0, 400, 120, 520),
    rect(0, 0, 120, 120),
])
GLYPHS["/"] = glyph(460, [[(240, 700), (390, 700), (210, 0), (60, 0)]])
GLYPHS["+"] = glyph(500, [
    rect(0, 280, 440, 380),
    rect(160, 120, 280, 540),
])
GLYPHS["'"] = glyph(220, [rect(0, 520, 120, 700)])
GLYPHS["!"] = glyph(240, [
    rect(0, 220, 120, 700),
    rect(0, 0, 120, 120),
])


def glyph_name(character):
    if character == " ":
        return "space"
    if character == ".":
        return "period"
    if character == ",":
        return "comma"
    if character == "-":
        return "hyphen"
    if character == ":":
        return "colon"
    if character == "/":
        return "slash"
    if character == "+":
        return "plus"
    if character == "'":
        return "quotesingle"
    if character == "!":
        return "exclam"
    return "uni%04X" % ord(character)


def signed_area(contour):
    total = 0.0
    for index, (x0, y0) in enumerate(contour):
        x1, y1 = contour[(index + 1) % len(contour)]
        total += x0 * y1 - x1 * y0
    return total * 0.5


def split_contours(contours):
    outers, holes = [], []
    for contour in contours:
        if len(contour) < 3:
            continue
        if signed_area(contour) < 0:
            holes.append(contour)
        else:
            outers.append(contour)
    return outers, holes


def add_contour(path, contour):
    pen = path.getPen()
    pen.moveTo(contour[0])
    for point in contour[1:]:
        pen.lineTo(point)
    pen.closePath()


def build_shape(outers, holes):
    import pathops

    outer_path = pathops.Path()
    for contour in outers:
        add_contour(outer_path, contour)
    shape = pathops.simplify(outer_path)
    if holes:
        hole_path = pathops.Path()
        for contour in holes:
            add_contour(hole_path, contour)
        cut = pathops.simplify(hole_path)
        result = pathops.Path()
        pathops.difference([shape], [cut], result.getPen())
        shape = result
    return shape


def build_font():
    os.makedirs(FONT_DIR, exist_ok=True)
    order = [".notdef"] + [glyph_name(c) for c in sorted(GLYPHS)]
    metrics = {".notdef": (ADVANCE, 0)}
    glyphs = {".notdef": TTGlyphPen(None).glyph()}

    for character, (advance, contours) in sorted(GLYPHS.items()):
        outers, holes = split_contours(contours)
        shape = build_shape(outers, holes)
        pen = TTGlyphPen(None)
        shape.draw(pen)
        name = glyph_name(character)
        glyphs[name] = pen.glyph()
        xs = [p[0] for contour in contours for p in contour] or [0]
        metrics[name] = (advance, min(xs))

    builder = FontBuilder(UPEM, isTTF=True)
    builder.setupGlyphOrder(order)
    builder.setupCharacterMap({ord(c): glyph_name(c) for c in GLYPHS})
    builder.setupGlyf(glyphs)
    builder.setupHorizontalMetrics(metrics)
    builder.setupHorizontalHeader(ascent=820, descent=-200, lineGap=0)
    builder.setupNameTable({
        "familyName": FAMILY,
        "styleName": STYLE,
        "uniqueFontIdentifier": "%s; 1.000; 2026" % PS_NAME,
        "fullName": FAMILY + " " + STYLE,
        "psName": PS_NAME,
        "version": "Version 1.000",
        "copyright": "Copyright 2026 LAST SIGNAL. Original project-owned typeface.",
        "manufacturer": "LAST SIGNAL",
        "designer": "LAST SIGNAL",
        "description": "Original in-house condensed technical display face.",
    })
    builder.setupOS2(
        sTypoAscender=820, sTypoDescender=-200, sTypoLineGap=0,
        usWinAscent=820, usWinDescent=200, sxHeight=500, sCapHeight=CAP,
        fsType=0, panose=dict(bFamilyType=2, bSerifStyle=11, bWeight=8,
                              bProportion=4, bContrast=6, bStrokeVariation=3,
                              bArmStyle=2, bLetterForm=8, bMidline=2,
                              bXHeight=4),
    )
    builder.setupPost()
    builder.setupMaxp()
    builder.save(FONT_PATH)

    licence_path = os.path.join(FONT_DIR, "LAST_SIGNAL_Display_LICENSE.txt")
    with open(licence_path, "w", encoding="utf-8") as handle:
        handle.write(
            "LAST SIGNAL Display (Bold)\n"
            "Copyright 2026 LAST SIGNAL. All rights reserved.\n\n"
            "This typeface was drawn from scratch by the project's own build\n"
            "script (UnityProject/Tools/Branding/custom_type.py). It is owned by\n"
            "the project and licensed for use in LAST SIGNAL marketing, the game\n"
            "client and the production documentation. It is not derived from any\n"
            "third-party font. Redistribution outside the project requires the\n"
            "owner's permission.\n"
        )
    print("[TYPE] wrote " + FONT_PATH)
    print("[TYPE] glyphs " + str(len(GLYPHS)))
    return FONT_PATH


if __name__ == "__main__":
    build_font()
