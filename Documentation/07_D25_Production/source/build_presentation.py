#!/usr/bin/env python3
"""Build the D25 Complete Project Presentation (.pptx).

Dark cinematic deck built from the preserved D24 media set, the D25 evidence set and the approved canon extract.
All images are real evidence files; each slide states what it shows. Slide
transitions and a simple fade entrance are written as OOXML so they survive in
PowerPoint rather than being described only in the notes.
"""
import json
import os
from datetime import date

from PIL import Image
from pptx import Presentation
from pptx.dml.color import RGBColor
from pptx.enum.shapes import MSO_SHAPE
from pptx.enum.text import MSO_ANCHOR, PP_ALIGN
from pptx.oxml.ns import qn
from pptx.util import Emu, Inches, Pt
from lxml import etree

HERE = os.path.dirname(os.path.abspath(__file__))
DOCROOT = os.path.abspath(os.path.join(HERE, ".."))
PROJECT = os.environ.get(
    "LAST_SIGNAL_PROJECT",
    "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
MEDIA = os.path.join(DOCROOT, "media")
OUT = os.path.join(DOCROOT, "LAST_SIGNAL_COMPLETE_PROJECT_PRESENTATION.pptx")

CANON = json.load(open(os.path.join(HERE, "canon_extract.json"), encoding="utf-8"))

D25_EVIDENCE = os.path.join(
    PROJECT, "Documentation/04_Audit/Evidence/D25/D25_BUILT_PLAYER_VERIFICATION.json")
try:
    D25 = json.load(open(D25_EVIDENCE, encoding="utf-8"))
except OSError:
    D25 = {"passes": 0, "failures": 0, "campaign_completed": 0,
           "cinematic_clips": 0, "wildlife_total": 0}
D25_TOTAL = D25.get("passes", 0) + D25.get("failures", 0)
D25_LABEL = f"{D25.get('passes', 0)}/{D25_TOTAL}"
CHARACTERS = [c for c in CANON["characters"] if c["role"]]
MISSIONS = CANON["missions"]

BLACK = RGBColor(0x0A, 0x0C, 0x0D)
CHARCOAL = RGBColor(0x16, 0x19, 0x1C)
PANEL = RGBColor(0x20, 0x24, 0x27)
CRIMSON = RGBColor(0xA3, 0x16, 0x21)
TEAL = RGBColor(0x2F, 0x6F, 0x73)
BONE = RGBColor(0xEC, 0xE6, 0xDA)
MUTED = RGBColor(0x9A, 0xA2, 0xA6)
WHITE = RGBColor(0xFF, 0xFF, 0xFF)

W, H = 13.333, 7.5
FONT = "Arial"
SERIF = "Georgia"

prs = Presentation()
prs.slide_width = Inches(W)
prs.slide_height = Inches(H)


def emu(inches):
    return Inches(inches)


def set_bg(slide, color=BLACK):
    fill = slide.background.fill
    fill.solid()
    fill.fore_color.rgb = color


def add_rect(slide, x, y, w, h, fill=None, line=None, line_w=0.75, shape=MSO_SHAPE.RECTANGLE):
    s = slide.shapes.add_shape(shape, emu(x), emu(y), emu(w), emu(h))
    if fill is None:
        s.fill.background()
    else:
        s.fill.solid()
        s.fill.fore_color.rgb = fill
    if line is None:
        s.line.fill.background()
    else:
        s.line.color.rgb = line
        s.line.width = Pt(line_w)
    s.shadow.inherit = False
    return s


def add_text(slide, text, x, y, w, h, size=18, color=BONE, bold=False,
             font=FONT, align=PP_ALIGN.LEFT, anchor=MSO_ANCHOR.TOP,
             line_spacing=1.0, italic=False, margins=(0, 0, 0, 0), caps=False,
             spacing=None):
    box = slide.shapes.add_textbox(emu(x), emu(y), emu(w), emu(h))
    tf = box.text_frame
    tf.word_wrap = True
    tf.margin_left = emu(margins[0] / 96.0)
    tf.margin_top = emu(margins[1] / 96.0)
    tf.margin_right = emu(margins[2] / 96.0)
    tf.margin_bottom = emu(margins[3] / 96.0)
    tf.vertical_anchor = anchor
    lines = text.split("\n")
    for i, line in enumerate(lines):
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.alignment = align
        p.line_spacing = line_spacing
        r = p.add_run()
        r.text = line
        f = r.font
        f.name = font
        f.size = Pt(size)
        f.bold = bold
        f.italic = italic
        f.color.rgb = color
        if caps:
            f.all_caps = True
        if spacing is not None:
            r.font._element.set("spc", str(int(spacing * 100)))
    return box


def add_line(slide, x1, y1, x2, y2, color=CRIMSON, width=1.5):
    from pptx.enum.shapes import MSO_CONNECTOR
    line = slide.shapes.add_connector(MSO_CONNECTOR.STRAIGHT, emu(x1), emu(y1),
                                      emu(x2), emu(y2))
    line.line.color.rgb = color
    line.line.width = Pt(width)
    return line


def add_picture_fill(slide, path, x, y, w, h, brightness=None):
    if not os.path.exists(path):
        print("missing", path)
        return None
    iw, ih = Image.open(path).size
    target = w / h
    src = iw / ih
    pic = slide.shapes.add_picture(path, emu(x), emu(y), emu(w), emu(h))
    if src > target:
        crop = (1 - target / src) / 2
        pic.crop_left = crop
        pic.crop_right = crop
    elif src < target:
        crop = (1 - src / target) / 2
        pic.crop_top = crop
        pic.crop_bottom = crop
    return pic


def add_picture_fit(slide, path, x, y, w, h):
    if not os.path.exists(path):
        print("missing", path)
        return None
    pic = slide.shapes.add_picture(path, emu(x), emu(y), emu(w), emu(h))
    return pic


def add_picture_contain(slide, path, x, y, w, h):
    """Place the image inside the box without distorting it, centred."""
    if not os.path.exists(path):
        print("missing", path)
        return None
    iw, ih = Image.open(path).size
    scale = min(w / iw, h / ih)
    pw, ph = iw * scale, ih * scale
    return slide.shapes.add_picture(path, emu(x + (w - pw) / 2), emu(y + (h - ph) / 2),
                                    emu(pw), emu(ph))


def overlay(slide, x, y, w, h, color=BLACK, alpha=60):
    s = add_rect(slide, x, y, w, h, fill=color)
    s.fill.transparency = alpha  # not supported; set XML
    return s


def dark_overlay(slide, x, y, w, h, alpha=55):
    s = add_rect(slide, x, y, w, h, fill=BLACK)
    srgb = s.fill.fore_color
    # python-pptx transparency: set alpha on solidFill
    solidFill = s.fill._xPr.find(qn("a:solidFill"))
    if solidFill is not None:
        srgbClr = solidFill.find(qn("a:srgbClr"))
        if srgbClr is not None:
            alpha_el = etree.SubElement(srgbClr, qn("a:alpha"))
            alpha_el.set("val", str(int((100 - alpha) * 1000)))
    return s


def footer(slide, number, label="LAST SIGNAL   ·   D25 COMPLETE PROJECT PRESENTATION"):
    add_rect(slide, 0, H - 0.02, W, 0.035, fill=CRIMSON)
    add_text(slide, label, 0.55, H - 0.38, 9.4, 0.25, size=7, color=MUTED,
             font=FONT, caps=True, spacing=1.1)
    add_text(slide, "%02d" % number, W - 0.9, H - 0.4, 0.5, 0.25, size=8,
             color=BONE, font=FONT, align=PP_ALIGN.RIGHT)


def slide_title(slide, kicker, title, y=0.55, size=34, color=BONE, width=11.9):
    add_text(slide, kicker.upper(), 0.62, y, 10.8, 0.25, size=8.5, color=CRIMSON,
             font=FONT, bold=True, caps=True, spacing=2.2)
    add_text(slide, title, 0.58, y + 0.26, width, 1.0, size=size, color=color,
             font=FONT, bold=True, line_spacing=0.95)
    rule_y = y + 1.06 + (0.62 if "\n" in title else 0.0)
    add_rect(slide, 0.62, rule_y, 1.15, 0.045, fill=CRIMSON)


def bullets(slide, items, x, y, w, h, size=13, color=BONE, gap=0.34, bullet_color=CRIMSON):
    for i, item in enumerate(items):
        yy = y + i * gap
        add_rect(slide, x, yy + 0.09, 0.08, 0.08, fill=bullet_color, shape=MSO_SHAPE.OVAL)
        add_text(slide, item, x + 0.2, yy, w - 0.2, gap, size=size, color=color,
                 font=FONT, line_spacing=1.05)


def chip(slide, label, x, y, w, h, fill=PANEL, color=BONE, size=9, accent=None):
    s = add_rect(slide, x, y, w, h, fill=fill)
    add_text(slide, label, x + 0.08, y + 0.04, w - 0.16, h - 0.08, size=size,
             color=color, font=FONT, bold=True, align=PP_ALIGN.CENTER,
             anchor=MSO_ANCHOR.MIDDLE, caps=True, spacing=0.8)
    if accent:
        add_rect(slide, x, y, 0.05, h, fill=accent)


def kpi(slide, value, label, x, y, w=2.3, h=1.05, color=CRIMSON):
    add_text(slide, value, x, y, w, 0.55, size=30, color=color, font=FONT, bold=True)
    add_text(slide, label, x, y + 0.52, w, 0.45, size=8.5, color=MUTED, font=FONT,
             caps=True, spacing=1.2)


def table(slide, headers, rows, x, y, w, h, col_widths, font_size=9,
          header_fill=CRIMSON, row_fill=PANEL, alt_fill=CHARCOAL):
    shape = slide.shapes.add_table(len(rows) + 1, len(headers), emu(x), emu(y),
                                   emu(w), emu(h))
    tbl = shape.table
    tbl.first_row = False
    tbl.horz_banding = False
    for i, cw in enumerate(col_widths):
        tbl.columns[i].width = emu(cw)
    for j, htxt in enumerate(headers):
        cell = tbl.cell(0, j)
        cell.fill.solid()
        cell.fill.fore_color.rgb = header_fill
        cell.margin_left = emu(0.06)
        cell.margin_right = emu(0.06)
        cell.margin_top = emu(0.03)
        cell.margin_bottom = emu(0.03)
        p = cell.text_frame.paragraphs[0]
        r = p.add_run()
        r.text = htxt
        r.font.name = FONT
        r.font.size = Pt(font_size)
        r.font.bold = True
        r.font.color.rgb = WHITE
    for i, row in enumerate(rows):
        for j, val in enumerate(row):
            cell = tbl.cell(i + 1, j)
            cell.fill.solid()
            cell.fill.fore_color.rgb = row_fill if i % 2 == 0 else alt_fill
            cell.margin_left = emu(0.06)
            cell.margin_right = emu(0.06)
            cell.margin_top = emu(0.03)
            cell.margin_bottom = emu(0.03)
            p = cell.text_frame.paragraphs[0]
            r = p.add_run()
            r.text = str(val)
            r.font.name = FONT
            r.font.size = Pt(font_size)
            r.font.color.rgb = BONE
    return tbl


# ---------------------------------------------------------------- animation
def add_transition(slide, kind="fade", speed="med"):
    sld = slide.element
    # remove existing
    for el in sld.findall(qn("p:transition")):
        sld.remove(el)
    trans = etree.SubElement(sld, qn("p:transition"))
    trans.set("spd", speed)
    etree.SubElement(trans, qn("p:" + kind))


def add_fade_animation(slide, shape_ids, duration=700):
    """Add a click-triggered fade for the first shape and withEffect for the rest."""
    if not shape_ids:
        return
    sld = slide.element
    for el in sld.findall(qn("p:timing")):
        sld.remove(el)
    timing = etree.SubElement(sld, qn("p:timing"))
    tnLst = etree.SubElement(timing, qn("p:tnLst"))
    par = etree.SubElement(tnLst, qn("p:par"))
    cTn = etree.SubElement(par, qn("p:cTn"))
    cTn.set("id", "1")
    cTn.set("dur", "indefinite")
    cTn.set("restart", "never")
    cTn.set("nodeType", "tmRoot")
    child = etree.SubElement(cTn, qn("p:childTnLst"))
    seq = etree.SubElement(child, qn("p:seq"))
    seq.set("concurrent", "1")
    seq.set("nextAc", "seek")
    cTn2 = etree.SubElement(seq, qn("p:cTn"))
    cTn2.set("id", "2")
    cTn2.set("dur", "indefinite")
    cTn2.set("nodeType", "mainSeq")
    child2 = etree.SubElement(cTn2, qn("p:childTnLst"))
    par2 = etree.SubElement(child2, qn("p:par"))
    cTn3 = etree.SubElement(par2, qn("p:cTn"))
    cTn3.set("id", "3")
    cTn3.set("fill", "hold")
    st3 = etree.SubElement(cTn3, qn("p:stCondLst"))
    cond3 = etree.SubElement(st3, qn("p:cond"))
    cond3.set("delay", "indefinite")
    child3 = etree.SubElement(cTn3, qn("p:childTnLst"))
    par4 = etree.SubElement(child3, qn("p:par"))
    cTn4 = etree.SubElement(par4, qn("p:cTn"))
    cTn4.set("id", "4")
    cTn4.set("fill", "hold")
    st4 = etree.SubElement(cTn4, qn("p:stCondLst"))
    cond4 = etree.SubElement(st4, qn("p:cond"))
    cond4.set("delay", "0")
    child4 = etree.SubElement(cTn4, qn("p:childTnLst"))

    next_id = 5
    for index, spid in enumerate(shape_ids):
        par5 = etree.SubElement(child4, qn("p:par"))
        cTn5 = etree.SubElement(par5, qn("p:cTn"))
        cTn5.set("id", str(next_id))
        cTn5.set("presetID", "10")
        cTn5.set("presetClass", "entr")
        cTn5.set("presetSubtype", "0")
        cTn5.set("fill", "hold")
        cTn5.set("grpId", "0")
        cTn5.set("nodeType", "clickEffect" if index == 0 else "withEffect")
        st5 = etree.SubElement(cTn5, qn("p:stCondLst"))
        cond5 = etree.SubElement(st5, qn("p:cond"))
        cond5.set("delay", "0" if index == 0 else "250")
        child5 = etree.SubElement(cTn5, qn("p:childTnLst"))
        set_el = etree.SubElement(child5, qn("p:set"))
        cBhvr = etree.SubElement(set_el, qn("p:cBhvr"))
        cTn6 = etree.SubElement(cBhvr, qn("p:cTn"))
        cTn6.set("id", str(next_id + 1))
        cTn6.set("dur", "1")
        cTn6.set("fill", "hold")
        st6 = etree.SubElement(cTn6, qn("p:stCondLst"))
        cond6 = etree.SubElement(st6, qn("p:cond"))
        cond6.set("delay", "0")
        tgt = etree.SubElement(cBhvr, qn("p:tgtEl"))
        spTgt = etree.SubElement(tgt, qn("p:spTgt"))
        spTgt.set("spid", str(spid))
        attrs = etree.SubElement(cBhvr, qn("p:attrNameLst"))
        an = etree.SubElement(attrs, qn("p:attrName"))
        an.text = "style.visibility"
        to_el = etree.SubElement(set_el, qn("p:to"))
        strval = etree.SubElement(to_el, qn("p:strVal"))
        strval.set("val", "visible")
        anim = etree.SubElement(child5, qn("p:animEffect"))
        anim.set("transition", "in")
        anim.set("filter", "fade")
        cb2 = etree.SubElement(anim, qn("p:cBhvr"))
        cTn7 = etree.SubElement(cb2, qn("p:cTn"))
        cTn7.set("id", str(next_id + 2))
        cTn7.set("dur", str(duration))
        tgt2 = etree.SubElement(cb2, qn("p:tgtEl"))
        sp2 = etree.SubElement(tgt2, qn("p:spTgt"))
        sp2.set("spid", str(spid))
        next_id += 3

    prev = etree.SubElement(seq, qn("p:prevCondLst"))
    c1 = etree.SubElement(prev, qn("p:cond"))
    c1.set("evt", "onPrev")
    c1.set("delay", "0")
    t1 = etree.SubElement(c1, qn("p:tgtEl"))
    etree.SubElement(t1, qn("p:sldTgt"))
    nxt = etree.SubElement(seq, qn("p:nextCondLst"))
    c2 = etree.SubElement(nxt, qn("p:cond"))
    c2.set("evt", "onNext")
    c2.set("delay", "0")
    t2 = etree.SubElement(c2, qn("p:tgtEl"))
    etree.SubElement(t2, qn("p:sldTgt"))


def finish(slide, number, animate_ids=None):
    footer(slide, number)
    add_transition(slide)
    add_fade_animation(slide, [slide.shapes[0].shape_id])


# ---------------------------------------------------------------- slide 1 title
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
add_picture_fill(s, os.path.join(MEDIA, "05d_menu_island_only.png"), 0, 0, W, H)
dark_overlay(s, 0, 0, W, H, 46)
add_text(s, "RK VANTAGE GAMES   ·   IN ASSOCIATION WITH NEXUS FORGE",
         0.72, 0.62, 10.8, 0.3, size=8.5, color=BONE, font=FONT, caps=True, spacing=2.0)
add_text(s, "LAST SIGNAL", 0.68, 2.15, 12.0, 1.25, size=58, color=WHITE, font=FONT, bold=True)
add_rect(s, 0.72, 3.42, 2.2, 0.06, fill=CRIMSON)
add_text(s, "D25 COMPLETE PROJECT PRESENTATION", 0.72, 3.65, 11.5, 0.5,
         size=19, color=BONE, font=FONT, bold=True, caps=True, spacing=2.4)
add_text(s, "A playable master production build — production, campaign and technical record",
         0.72, 4.22, 11.0, 0.45, size=13, color=MUTED, font=SERIF, italic=True)
add_text(s, "D25 MASTER PRODUCTION  ·  9 DECEMBER 2026  ·  DOCUMENT D25-CPP-001",
         0.72, 6.55, 11.0, 0.35, size=8.5, color=BONE, font=FONT, caps=True, spacing=1.4)
add_text(s, "Windows x64   ·   macOS Intel   ·   Apple Silicon", 0.72, 6.86, 10.8, 0.3,
         size=8, color=MUTED, font=FONT)
add_transition(s)
# animate title only
add_fade_animation(s, [s.shapes[2].shape_id])

# ---------------------------------------------------------------- slide 2 studio
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "studio identity", "Two marks. One island.")
add_text(s, "RK VANTAGE GAMES is the studio identity. NEXUS FORGE is the co-brand and "
            "technology partner carried by the project's branding system. The startup "
            "sequence plays them in that order, every launch.",
         0.62, 1.95, 6.0, 2.2, size=13, color=BONE, font=SERIF, line_spacing=1.25)
add_picture_fit(s, os.path.join(MEDIA, "01_startup_rk_vantage.png"), 0.62, 4.25, 5.9, 2.5)
add_picture_fit(s, os.path.join(MEDIA, "02_startup_nexus_forge.png"), 6.75, 2.0, 5.95, 2.5)
add_text(s, "RK VANTAGE GAMES  ·  first ident", 0.62, 6.78, 5.8, 0.22, size=7.5,
         color=MUTED, font=FONT, caps=True, spacing=0.8)
add_text(s, "NEXUS FORGE  ·  second ident", 6.75, 4.55, 5.8, 0.22, size=7.5,
         color=MUTED, font=FONT, caps=True, spacing=0.8)
finish(s, 2, [s.shapes[-2].shape_id])

# ---------------------------------------------------------------- slide 3 snapshot
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "project snapshot", "D25 in numbers")
kpis = [
    ("14", "canonical characters", 0.7, 2.0),
    ("31", "campaign entries (M1–M30 + D12)", 3.2, 2.0),
    ("51", "wildlife animals", 5.7, 2.0),
    ("4", "canonical endings", 8.2, 2.0),
    ("238", "campaign objectives", 10.7, 2.0),
    ("3", "platform builds", 0.7, 4.0),
    ("119", "original WAV cues", 3.2, 4.0),
    (D25_LABEL, "D25 built-player checks", 5.7, 4.0),
    (str(D25.get("cinematic_clips", 0)), "in-engine cinematic clips", 8.2, 4.0),
    ("~39", "fps, Low 720p, test host", 10.7, 4.0),
]
for value, label, x, y in kpis:
    kpi(s, value, label, x, y, 2.35, 1.25)
add_text(s, "A complete master production build: startup → title → menu → campaign → ending → credits, with the gaps stated openly.",
         0.7, 6.0, 11.9, 0.6, size=12, color=MUTED, font=SERIF, italic=True)
finish(s, 3, [s.shapes[-2].shape_id])

# ---------------------------------------------------------------- slide 3b D25 changes
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "what D25 added", "The campaign closes its gate")
rows = [
    ["D12 canon gate", "Act IV, §H.5: 12 minutes, ten canon objectives, M28→D12→M29"],
    ["Commitment", "Charger armed · frame committed in the shipped console · Counterweight and PSN decisions"],
    ["Menu", "Emblem → title card → interactive menu, skippable and reduced-motion aware"],
    ["Cinematics", "C01-A, C03–C10 and C16–C18 in the clip library; C11–C14 endings preserved"],
    ["Verification", f"{D25_LABEL} checks; {D25.get('campaign_completed', 0)} missions completed in the built-player walkthrough"],
    ["Builds", "Fresh Windows x64, macOS Intel and macOS Apple Silicon players; D24 archived"],
]
table(s, ["Item", "D25 change"], rows, 0.62, 1.95, 12.1, 4.3,
      [2.9, 9.2], font_size=10.5)
add_text(s, "Everything D24 delivered is preserved. The D12 gate is the one structural "
            "change to the campaign; the rest is presentation and verification.",
         0.62, 6.55, 12.0, 0.5, size=10.5, color=MUTED, font=SERIF, italic=True)
finish(s, 4, [s.shapes[-2].shape_id])

# ---------------------------------------------------------------- slide 4 island
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
add_picture_fill(s, os.path.join(MEDIA, "05d_menu_island_only.png"), 0, 0, W, H)
dark_overlay(s, 0, 0, W, H, 52)
add_text(s, "VESSA ISLAND  ·  214 KM²  ·  STORM SEASON  ·  ELEVEN DAYS",
         0.62, 0.55, 11.8, 0.3, size=8.5, color=CRIMSON, font=FONT, bold=True, caps=True, spacing=2.2)
add_text(s, "An island that decides\nwho can be heard.", 0.62, 1.3, 8.6, 2.1,
         size=40, color=WHITE, font=FONT, bold=True, line_spacing=0.95)
add_text(s, "Volcanic limestone. A decommissioned Meridian array. A cave system that "
            "carries sound through rock. Nine lost vessels and a field of quiet windows.",
         0.62, 3.75, 6.5, 1.7, size=12.5, color=BONE, font=SERIF, line_spacing=1.2)
add_text(s, "Menu diorama capture, preserved D24 built player. The menu island is a purpose-built "
            "diorama, not the playable world.",
         0.62, 6.55, 7.4, 0.5, size=7.5, color=MUTED, font=FONT, italic=True)
finish(s, 5, [s.shapes[1].shape_id, s.shapes[2].shape_id])

# ---------------------------------------------------------------- slide 5 premise
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
add_picture_fill(s, os.path.join(MEDIA, "open_wreck_clean.png"), 7.3, 0, 6.05, H)
dark_overlay(s, 7.3, 0, 6.05, H, 45)
slide_title(s, "premise", "The crash is not\nthe inciting incident.", size=30)
add_text(s, "Northway Survey 7 goes down off Wreck Coast. Rowan Hale survives with broken "
            "ribs and a lacerated forearm. The pilot, Idris Maren, gets her out and goes "
            "back for the beacon. The aircraft breaks apart.",
         0.62, 2.55, 6.1, 2.0, size=12.5, color=BONE, font=SERIF, line_spacing=1.2)
add_text(s, "The inciting incident is a voice in the static — a fragment Rowan thinks she "
            "knows. Her sister Noor disappeared on Vessa two years earlier.",
         0.62, 4.55, 6.1, 1.45, size=12.5, color=CRIMSON, font=SERIF, italic=True, line_spacing=1.2)
add_text(s, "Opening evidence, preserved D21 set.", 7.55, 6.8, 4.6, 0.25, size=7,
         color=MUTED, font=FONT, italic=True)
finish(s, 6, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 6 five acts
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "structure", "Five acts. One signal.")
acts = [
    ("I", "SURVIVE", "M1–M6", "Learn the island. Prove the silence is deliberate."),
    ("II", "MAP THE SILENCE", "M7–M12", "Tools, expansion, the field is powered."),
    ("III", "THE ISLAND LISTENS", "M13–M18", "Hollows, Choir, the island's limit."),
    ("IV", "WHO CONTROLS THE SIGNAL", "M19–M28 + D12", "Politics, logistics, Noor, the Ledger."),
    ("V", "ONE LAST CHANCE", "M29–M30", "A defensive night and the 0.4-second burst."),
]
for i, (num, name, ids, desc) in enumerate(acts):
    x = 0.62 + i * 2.48
    add_rect(s, x, 2.15, 2.2, 3.7, fill=PANEL)
    add_rect(s, x, 2.15, 2.2, 0.06, fill=CRIMSON if i < 4 else TEAL)
    add_text(s, num, x + 0.18, 2.35, 0.8, 0.7, size=30, color=CRIMSON, font=FONT, bold=True)
    add_text(s, name, x + 0.18, 3.15, 1.9, 0.95, size=11.5, color=BONE, font=FONT, bold=True, line_spacing=1.0)
    add_text(s, ids, x + 0.18, 4.18, 1.9, 0.3, size=8.5, color=TEAL, font=FONT, bold=True, caps=True)
    add_text(s, desc, x + 0.18, 4.58, 1.88, 1.1, size=8.5, color=MUTED, font=SERIF, line_spacing=1.08)
add_text(s, "486 minutes of mission time, plus 12 for D12. Linear order; variable routes, alliances, evidence and ending.",
         0.62, 6.28, 11.9, 0.4, size=10.5, color=MUTED, font=SERIF, italic=True)
finish(s, 7, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slides 7-11 acts
act_slides = [
    ("I", "SURVIVE", "M1–M6", "open_aftermath_clean.png",
     ["The crash, the wound, the dune shelter, the first tower light.",
      "Tideline Camp: the people who stayed, and the first relay.",
      "The act turns when the M6 cable is cut — the silence is sabotage.",
      "Player state: injured, trusted by some islanders, in possession of Tidewatch."]),
    ("II", "MAP THE SILENCE", "M7–M12", "env_str_timber_watertower_a.png",
     ["The Field Cutter changes traversal; the Faraday pouch protects equipment.",
      "The Hard Pulse schedule turns the silence into a timetable.",
      "Midpoint: the field is powered, directional and deliberate.",
      "Player state: mobile, informed, exposed to Warden and Harrow pressure."]),
    ("III", "THE ISLAND LISTENS", "M13–M18", "env_str_meridian_wall_a.png",
     ["Vault 9, the Quiet Wardens, the Listeners' Path.",
      "The Hollow Choir and the Cantor's terms.",
      "Components B and C recovered; the Throat becomes the story's physical limit.",
      "Player state: the final transmission can save the island or break it."]),
    ("IV", "WHO CONTROLS THE SIGNAL", "M19–M28 + D12", "env_com_relay_mast_a.png",
     ["The dry dock, the manifest, the dinner, the withdrawal, the ash trail.",
      "The ridge line, the reunion with Noor, the mast head, the ledger.",
      "D12 The Quiet Window is the optional human centre before the run.",
      "Player state: a plan, six cells, the Operator Key knowledge, and a choice."]),
    ("V", "ONE LAST CHANCE", "M29–M30", "cine_island_clean.png",
     ["A defensive night on the ridge.",
      "M30: the counterweight run, the core parley, the burst.",
      "One 0.4-second transmission. The frame decides what it carries.",
      "Player state: committed. The ending resolver takes over."]),
]
for i, (num, name, ids, img, points) in enumerate(act_slides, start=7):
    s = prs.slides.add_slide(prs.slide_layouts[6])
    set_bg(s)
    add_rect(s, 7.2, 0, 6.15, H, fill=CHARCOAL)
    add_picture_fill(s, os.path.join(MEDIA, img), 7.2, 0.55, 6.15, 5.9)
    dark_overlay(s, 7.2, 0.55, 6.15, 5.9, 55)
    add_text(s, "ACT " + num, 0.62, 0.55, 2.0, 0.28, size=9, color=CRIMSON, font=FONT, bold=True, caps=True, spacing=2.2)
    add_text(s, name, 0.58, 0.9, 6.3, 1.2, size=32, color=BONE, font=FONT, bold=True, line_spacing=0.95)
    add_text(s, ids, 0.62, 2.05, 4.0, 0.3, size=9.5, color=TEAL, font=FONT, bold=True, caps=True, spacing=1.5)
    bullets(s, points, 0.62, 2.62, 6.1, 3.5, size=12.5, gap=0.78)
    add_text(s, "Illustrative environment/evidence frame, not a claim of final acted cinematics.",
             7.45, 6.62, 5.6, 0.5, size=7, color=MUTED, font=FONT, italic=True)
    finish(s, i, [s.shapes[-2].shape_id])

# ---------------------------------------------------------------- slide 12 Rowan
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
add_picture_fill(s, os.path.join(MEDIA, "chr_rowan.png"), 0, 0, 5.4, H)
dark_overlay(s, 0, 0, 5.4, H, 55)
add_text(s, "10  ·  PLAYER CHARACTER", 6.05, 0.62, 6.6, 0.28, size=8.5, color=CRIMSON,
         font=FONT, bold=True, caps=True, spacing=2.0)
add_text(s, "Rowan Hale", 5.98, 0.98, 6.9, 1.0, size=42, color=BONE, font=FONT, bold=True)
add_text(s, "A rescue-beacon technician who fixes things when no one else can.",
         6.02, 2.0, 6.5, 0.6, size=13, color=TEAL, font=SERIF, italic=True)
add_text(s, "Competent, observant and uncomfortable with being seen. Her flaw is control: "
            "she believes if she works hard enough and alone enough, she can fix anything, "
            "including her sister.",
         6.02, 2.72, 6.55, 1.65, size=12, color=BONE, font=SERIF, line_spacing=1.2)
add_text(s, "She took the Northway contract because the route passed within forty kilometres "
            "of Vessa. She put herself on the flight. She did not put Maren on it.",
         6.02, 4.55, 6.55, 1.3, size=12, color=CRIMSON, font=SERIF, italic=True, line_spacing=1.18)
add_text(s, "D25: live rig verified · no facial shape keys · procedural likeness",
         6.02, 6.35, 6.7, 0.35, size=8, color=MUTED, font=FONT, caps=True, spacing=0.8)
finish(s, 13, [s.shapes[-2].shape_id])

# ---------------------------------------------------------------- slide 13 cast grid
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "canonical cast", "Fourteen characters. Two are dead.", size=30)
files = [
    ("ROWAN HALE", "chr_rowan.png"), ("NOOR HALE", "chr_noor.png"),
    ("MARGUERITE OSTRANDER", "chr_ostrander.png"), ("CAPTAIN LUCAN STRAND", "chr_strand.png"),
    ("VANYA ROOK", "chr_kestrel.png"), ("CAPTAIN IDRIS MAREN", "chr_maren.png"),
    ("NUWAN KARUNARATNE", "chr_nuwan.png"), ("ISHA WREN", "chr_isha.png"),
    ("ELAN WARD / CANTOR", "chr_cantor.png"), ("OLD PELL", "chr_pell.png"),
    ("LIEUTENANT SOREN VASK", "chr_vask.png"), ("MIRI TAL", "chr_miri.png"),
    ("HALDEN PIKE", "chr_hal.png"), ("DR. EMILIA RUSK", "chr_rusk.png"),
]
for i, (name, f) in enumerate(files):
    col = i % 7
    row = i // 7
    x = 0.62 + col * 1.77
    y = 1.95 + row * 2.55
    add_picture_fit(s, os.path.join(MEDIA, f), x, y, 1.55, 1.55)
    add_text(s, name, x - 0.05, y + 1.58, 1.66, 0.4, size=6.2, color=BONE,
             font=FONT, bold=True, align=PP_ALIGN.CENTER, line_spacing=0.9)
add_text(s, "Maren and Rusk are deceased in canon: flashback, recording and ending use only.",
         0.62, 6.86, 11.9, 0.25, size=8, color=CRIMSON, font=FONT, italic=True)
finish(s, 14, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 14 production reality
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "character production", "The count is not the quality.")
add_text(s, "D25 resolves 14 characters. That is a completeness check. The production "
            "reality is procedural, shared-topology and unvoiced.",
         0.62, 1.95, 8.6, 0.9, size=13, color=BONE, font=SERIF, line_spacing=1.2)
stats = [("14 / 14", "canonical characters resolved"),
         ("13 / 13", "cast prefabs rigged + LOD"),
         ("13 / 13", "with four facial shape keys"),
         ("0", "scanned likenesses"),
         ("0", "lip-sync takes"),
         ("0", "voiced performances")]
for i, (v, l) in enumerate(stats):
    x = 0.62 + (i % 3) * 4.05
    y = 3.25 + (i // 3) * 1.45
    add_text(s, v, x, y, 2.6, 0.6, size=26, color=CRIMSON if i > 1 else BONE, font=FONT, bold=True)
    add_text(s, l, x, y + 0.58, 3.4, 0.45, size=8.5, color=MUTED, font=FONT, caps=True, spacing=0.8)
add_text(s, "Rowan's live rig is verified but carries no facial shape keys. Thirteen cast "
            "prefabs have Blink, JawOpen, Smile and BrowRaise — a baseline for acting, "
            "not evidence of acting.",
         0.62, 6.1, 11.9, 0.7, size=9.5, color=MUTED, font=SERIF, italic=True)
finish(s, 15, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 15 campaign index
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "campaign", "Every mission has a page in the report.")
CHIPS = [(m["id"], m["title"]) for m in MISSIONS] + [("D12", "The Quiet Window")]
for i, (mid, mtitle) in enumerate(CHIPS):
    col = i % 8
    row = i // 8
    x = 0.62 + col * 1.55
    y = 1.95 + row * 0.82
    chip(s, "%s  %s" % (mid, mtitle), x, y, 1.47, 0.72,
         fill=PANEL, color=BONE, size=6.0,
         accent=CRIMSON if mid in ("M1", "M7", "M30", "D12") else TEAL)
add_text(s, "31 campaign entries (M1–M30 + D12)  ·  238 objectives  ·  no skippable mission  ·  optional objectives change resources, relationships and the ending tier.",
         0.62, 6.55, 11.9, 0.3, size=8, color=MUTED, font=FONT, caps=True, spacing=0.6)
finish(s, 16, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 16 M1
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
add_picture_fill(s, os.path.join(MEDIA, "open_aftermath_clean.png"), 0, 0, W, H)
dark_overlay(s, 0, 0, W, H, 55)
dark_overlay(s, 0, 0, 6.5, H, 22)
add_text(s, "MISSION 01  ·  ACT I", 0.62, 0.62, 5.0, 0.3, size=8.5, color=CRIMSON, font=FONT, bold=True, caps=True, spacing=2.0)
add_text(s, "DEAD AIR", 0.58, 1.0, 6.5, 0.85, size=40, color=WHITE, font=FONT, bold=True)
add_text(s, "Escape the cockpit. Reach the beach. Treat the wound. Find shelter before nightfall.",
         0.62, 1.95, 5.9, 1.0, size=12, color=BONE, font=SERIF, line_spacing=1.2)
bullets(s, ["The cockpit door is jammed: wedge the flotation seat and pull the release.",
            "Shelter choice: the flooded fuselage or the dune hut.",
            "The tower light blinks once. The radio carries Noor's voice, unidentified."],
        0.62, 3.1, 5.6, 2.4, size=10.5, gap=1.0)
add_text(s, "VERIFIED at campaign-start level: M1 loads, wound objective and cockpit prompt "
            "appear. Full branch not replayed end-to-end.",
         0.62, 5.55, 5.55, 0.85, size=8.5, color=BONE, font=FONT, italic=True)
add_text(s, "Preserved built-player capture, D24 macOS Intel.", 0.62, 6.5, 5.55, 0.25,
         size=7, color=MUTED, font=FONT, italic=True)
finish(s, 17, [s.shapes[-2].shape_id])

# ---------------------------------------------------------------- slide 17 M7
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "mission 07  ·  act ii", "The Field Cutter")
add_picture_fit(s, os.path.join(MEDIA, "prop_field_cutter.png"), 0.62, 1.9, 4.9, 4.9)
add_picture_fit(s, os.path.join(MEDIA, "10_quiet_limit.png"), 5.9, 1.9, 6.8, 3.8)
add_text(s, "Equip on HandR  ·  44° cutting swing  ·  returns to rest",
         5.95, 5.9, 6.7, 0.35, size=11, color=TEAL, font=FONT, bold=True, caps=True, spacing=0.8)
add_text(s, "The cutter is the Act II traversal tool. The Quiet Limit gauge turns noise into "
            "a persistent interface element. Both are verified in the built player; the "
            "full M7 route is not replayed.",
         5.95, 6.3, 6.7, 0.75, size=9, color=MUTED, font=SERIF, italic=True)
add_text(s, "Asset render (left) and D23 M7 evidence (right).", 0.62, 6.85, 5.0, 0.25,
         size=7, color=MUTED, font=FONT, italic=True)
finish(s, 18, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 18 M30
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
add_picture_fill(s, os.path.join(MEDIA, "open_tower_clean.png"), 0, 0, W, H)
dark_overlay(s, 0, 0, W, H, 52)
add_text(s, "MISSION 30  ·  ACT V", 0.62, 0.62, 5.0, 0.3, size=8.5, color=CRIMSON, font=FONT, bold=True, caps=True, spacing=2.0)
add_text(s, "ONE LAST CHANCE", 0.58, 1.0, 7.0, 0.9, size=36, color=WHITE, font=FONT, bold=True)
parts = [("A", "THE COUNTERWEIGHT RUN", "10 min"),
         ("B", "THE CORE PARLEY", "8 min"),
         ("C", "THE BURST", "27 min")]
for i, (p, name, mins) in enumerate(parts):
    x = 0.62 + i * 3.9
    add_rect(s, x, 2.35, 3.55, 1.85, fill=CHARCOAL)
    add_rect(s, x, 2.35, 3.55, 0.05, fill=CRIMSON)
    add_text(s, p, x + 0.2, 2.52, 0.5, 0.5, size=22, color=CRIMSON, font=FONT, bold=True)
    add_text(s, name, x + 0.68, 2.6, 2.65, 0.55, size=10.5, color=BONE, font=FONT, bold=True)
    add_text(s, mins, x + 0.68, 3.2, 2.5, 0.3, size=9, color=TEAL, font=FONT, caps=True)
    add_text(s, "M30 writes burst.completed; the canonical resolver starts C11.",
             x + 0.2, 3.6, 3.0, 0.45, size=8, color=MUTED, font=SERIF)
add_text(s, "Hand-off verified. The three-part mission was not replayed as an authored session.",
         0.62, 4.7, 11.8, 0.35, size=9, color=BONE, font=FONT, italic=True)
add_text(s, "Preserved C01 tower frame, D21 evidence set.", 0.62, 6.8, 6.0, 0.25,
         size=7, color=MUTED, font=FONT, italic=True)
finish(s, 19, [s.shapes[-2].shape_id])

# ---------------------------------------------------------------- slide 19 gameplay systems
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "systems", "Survival, repair, evidence, choice.")
systems = [
    ("CONDITION", "Health, stamina, water, calories, warmth, rest."),
    ("INVENTORY", "40 kg pack: salvage, tools, evidence, batteries."),
    ("FIELD CUTTER", "Equip, 44° swing, clear routes."),
    ("QUIET LIMIT", "Noise as a persistent risk gauge."),
    ("MISSIONS", "M1–M30 + D12; primary, sub, optional."),
    ("SAVE / CONTINUE", "Slot save, newest-slot Continue, load picker."),
    ("DIALOGUE", "Subtitle-led; no VO attached."),
    ("ENDINGS", "C11–C14; no fifth ending."),
]
for i, (name, desc) in enumerate(systems):
    col = i % 4
    row = i // 4
    x = 0.62 + col * 3.05
    y = 1.9 + row * 2.15
    add_rect(s, x, y, 2.85, 1.85, fill=PANEL)
    add_rect(s, x, y, 0.05, 1.85, fill=CRIMSON if row == 0 else TEAL)
    add_text(s, name, x + 0.22, y + 0.18, 2.45, 0.35, size=10.5, color=BONE, font=FONT, bold=True, caps=True, spacing=1.2)
    add_text(s, desc, x + 0.22, y + 0.68, 2.45, 1.0, size=9, color=MUTED, font=SERIF, line_spacing=1.15)
add_text(s, "No full key-rebinding screen. Controls are configurable through sensitivity and invert-Y only.",
         0.62, 6.55, 11.9, 0.3, size=8.5, color=MUTED, font=FONT, italic=True)
finish(s, 20, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 20 regions
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "world", "Ten regions. Fifteen landmark anchors.")
regions = ["Wreck Coast", "Tideline Camp", "Greenroof Jungle", "Silverfall Dam",
           "Meridian Annex", "Wreck Harbor", "The Hollows", "Cinder Ridge",
           "Lumen Station", "Cormorant Tower"]
for i, r in enumerate(regions):
    col = i % 5
    row = i // 5
    x = 0.62 + col * 2.42
    y = 1.95 + row * 0.78
    chip(s, r, x, y, 2.28, 0.62, fill=PANEL, color=BONE, size=9, accent=CRIMSON if i < 2 else TEAL)
add_text(s, "15 implemented landmark anchors", 0.62, 4.0, 4.6, 0.35, size=12, color=CRIMSON, font=FONT, bold=True, caps=True, spacing=1.4)
landmarks = ["The wreck", "The dune shelter", "Tideline village", "Greenroof ranger station",
             "The listening tree", "The sinkhole", "Silverfall dam wall", "Meridian Annex",
             "Wreck Harbor dry dock", "Hollows east mouth", "Cinder Ridge switchyard",
             "Ash Trail survey hut", "Lumen Station", "Cormorant Tower", "Mount Vessa summit"]
for i, l in enumerate(landmarks):
    col = i % 3
    row = i // 3
    add_text(s, "—  " + l, 0.62 + col * 4.05, 4.45 + row * 0.42, 3.9, 0.32,
             size=8.2, color=MUTED, font=FONT)
add_text(s, "The region bible lists 57 named landmarks; the world layout implements the fifteen anchors that carry traversal, missions and evidence.",
         0.62, 6.75, 11.9, 0.35, size=8, color=MUTED, font=SERIF, italic=True)
finish(s, 21, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 21 wildlife
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "wildlife and ecology", "Four species. Fifty-one animals.")
wild = [("FERAL GOAT", "12", "wl_goat.png", "Roam · graze · look · flee"),
        ("GULL", "15", "wl_gull.png", "Ground · take off · land · fly · perch"),
        ("SHIP RAT", "21", "wl_rat.png", "Scurry · hide"),
        ("REEF EEL", "3", "wl_eel.png", "Swim · emerge · hide")]
for i, (name, count, img, beh) in enumerate(wild):
    x = 0.62 + i * 3.12
    add_picture_fit(s, os.path.join(MEDIA, img), x, 1.85, 2.8, 2.8)
    add_text(s, count, x, 4.72, 1.0, 0.55, size=28, color=CRIMSON, font=FONT, bold=True)
    add_text(s, name, x + 0.85, 4.78, 2.0, 0.3, size=10, color=BONE, font=FONT, bold=True, caps=True, spacing=1.0)
    add_text(s, beh, x, 5.28, 2.85, 0.6, size=8, color=MUTED, font=SERIF)
add_text(s, "Built-player checks: 0 bad placements · 48 land animals grounded · 64 state transitions · gulls take off and navigate in flight.",
         0.62, 6.25, 11.9, 0.35, size=9, color=TEAL, font=FONT, bold=True)
add_text(s, "Asset renders, D23/D24 wildlife set. Wildlife is distance-throttled and not the frame-time bottleneck.",
         0.62, 6.7, 11.9, 0.3, size=7.5, color=MUTED, font=FONT, italic=True)
finish(s, 22, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 22 cinematics
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "cinematics", "Delivered at the front. Honest in the middle.")
rows = [
    ["Startup RK / NEXUS / LAST SIGNAL", "DELIVERED", "Three owner MP4s + stings"],
    ["C01 opening", "PARTIAL", "0:45–2:10, subtitle-led"],
    ["C01-A cockpit crash", "IMPLEMENTED", "Library clip; no auto trigger"],
    ["C02 / C15", "DELIVERED", "45 s / 30 s in-engine"],
    ["C03–C09", "DELIVERED", "Entry beats, M5–M29"],
    ["C10 The Burst", "IMPLEMENTED", "70 s library clip; no auto trigger"],
    ["C16–C18", "DELIVERED", "Act transitions, M12/M18/M28"],
    ["C11–C14 endings", "PARTIAL", "Real camera beats, no VO"],
]
table(s, ["Sequence", "Status", "Note"], rows, 0.62, 1.95, 7.6, 4.0,
      [3.6, 1.7, 2.3], font_size=8.6)
add_picture_fit(s, os.path.join(MEDIA, "cine_maren_clean.png"), 8.55, 1.95, 4.15, 2.55)
add_text(s, "C01 opening frame, D21 preserved evidence. Subtitle-led and provisional, not a final acted performance.",
         8.55, 4.62, 4.15, 0.6, size=7.2, color=MUTED, font=FONT, italic=True)
add_text(s, "No fifth ending. The resolver and C11–C14 are unchanged.",
         0.62, 6.45, 11.9, 0.35, size=10, color=CRIMSON, font=FONT, bold=True)
finish(s, 23, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 23 audio
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "audio", "119 original cues. No voice. No score.")
cats = [("3", "BOOT STINGS"), ("4", "MUSIC BEDS"), ("7", "AMBIENCE"),
        ("5", "WEATHER"), ("7", "WILDLIFE"), ("20", "COMBAT"), ("37", "FOLEY"), ("10", "UI")]
for i, (n, label) in enumerate(cats):
    x = 0.62 + i * 1.55
    add_text(s, n, x, 2.0, 0.95, 0.6, size=26, color=BONE, font=FONT, bold=True)
    add_text(s, label, x, 2.62, 1.4, 0.5, size=6.6, color=MUTED, font=FONT, caps=True, spacing=0.6)
add_text(s, "Original procedural synthesis, project-owned. No sample library, no paid pack. "
            "Plus 4 radio cues, 4 cinematic beds and 18 survival beds. The post-startup silence "
            "is fixed: one AudioListener per scene, 43/43 new clips and persisted buses verified 39/39.",
         0.62, 3.45, 7.1, 1.05, size=11, color=BONE, font=SERIF, line_spacing=1.16)
add_text(s, "ABSENT", 0.62, 4.75, 1.2, 0.3, size=9, color=CRIMSON, font=FONT, bold=True, caps=True, spacing=2.0)
bullets(s, ["Approved voice cast and recorded dialogue",
            "Composed score and final mix / loudness pass",
            "Full wildlife vocal system (only sparse calls exist)",
            "GOV-09 paid Military Radio asset (blocked)"],
        0.62, 5.12, 6.5, 1.7, size=9.5, gap=0.4)
add_picture_fit(s, os.path.join(MEDIA, "03_startup_last_signal.png"), 8.15, 2.0, 4.55, 2.85)
add_text(s, "Game-name ident frame. The MP4 is silent; the sting supplies the audio.",
         8.15, 4.95, 4.55, 0.5, size=7.2, color=MUTED, font=FONT, italic=True)
finish(s, 24, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 24 startup
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "startup", "Three idents. Then the island.", size=30)
for i, (f, label) in enumerate([("01_startup_rk_vantage.png", "RK VANTAGE GAMES"),
                                 ("02_startup_nexus_forge.png", "NEXUS FORGE"),
                                 ("03_startup_last_signal.png", "LAST SIGNAL")]):
    add_picture_fit(s, os.path.join(MEDIA, f), 0.62 + i * 4.12, 1.95, 3.85, 2.4)
    add_text(s, label, 0.62 + i * 4.12, 4.42, 3.85, 0.3, size=8.5, color=BONE,
             font=FONT, bold=True, caps=True, spacing=1.4)
    add_text(s, ["5.0 s · STING_RK", "5.0 s · STING_NEXUS", "3.2 s · STING_LAST_SIGNAL"][i],
             0.62 + i * 4.12, 4.72, 3.85, 0.28, size=7.5, color=MUTED, font=FONT)
add_text(s, "Per-stage fallback to a static LogoReveal if a platform cannot decode the clip. "
            "Idents play once per launch; returning from Settings or Credits does not replay them.",
         0.62, 5.55, 11.9, 0.8, size=9.5, color=BONE, font=SERIF)
finish(s, 25, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 25 menu
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
add_picture_fill(s, os.path.join(MEDIA, "05_main_menu_d24.png"), 0, 0.94, 9.0, 5.63)
add_rect(s, 9.0, 0, 4.333, H, fill=CHARCOAL)
add_text(s, "THE MENU", 9.35, 0.65, 3.6, 0.3, size=8.5, color=CRIMSON, font=FONT, bold=True, caps=True, spacing=2.2)
add_text(s, "A realtime island diorama,\nnot the playable world.", 9.32, 1.0, 3.65, 1.4,
         size=20, color=BONE, font=FONT, bold=True, line_spacing=0.98)
items = ["NEW GAME", "CONTINUE", "LOAD GAME", "SETTINGS", "CREDITS", "QUIT"]
for i, it in enumerate(items):
    add_text(s, it, 9.35, 2.62 + i * 0.44, 3.4, 0.32, size=9.5, color=BONE, font=FONT, bold=True, caps=True, spacing=1.2)
add_text(s, "Live built-player capture, waterline shot. Diorama relief exaggerated 2.4×; 4,450 generated trees.",
         9.35, 5.55, 3.5, 0.8, size=7, color=MUTED, font=FONT, italic=True)
add_text(s, "14/14 startup · 3-stage title · D25 walkthrough", 9.35, 6.55, 3.5, 0.3, size=7.6, color=TEAL, font=FONT, bold=True)
finish(s, 26, [s.shapes[2].shape_id])

# ---------------------------------------------------------------- slide 26 asset pipeline
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "art and pipeline", "Built in Blender. Delivered into Unity.")
add_picture_fit(s, os.path.join(MEDIA, "08b_unity_cast_lineup.png"), 0.62, 1.9, 7.4, 4.16)
add_text(s, "All fourteen characters instantiated together in the built player. An in-engine capture, not a render.",
         0.62, 6.15, 7.4, 0.35, size=7, color=MUTED, font=FONT, italic=True)
pipeline = [
    ("BLENDER 4.5.17 LTS", "Procedural character, wildlife, prop and environment generation."),
    ("FBX + PBR", "UVs, LOD meshes, URP materials, shape keys."),
    ("UNITY 6000.6.7f1", "Prefab unpack, animator/avatar rebuild, built-player verification."),
    ("EVIDENCE", "Renders, captures, JSON records, checksums."),
]
for i, (name, desc) in enumerate(pipeline):
    y = 1.9 + i * 1.18
    add_rect(s, 8.3, y, 4.4, 1.0, fill=PANEL)
    add_rect(s, 8.3, y, 0.05, 1.0, fill=CRIMSON if i == 0 else TEAL)
    add_text(s, name, 8.52, y + 0.1, 4.0, 0.28, size=8.5, color=BONE, font=FONT, bold=True, caps=True, spacing=1.0)
    add_text(s, desc, 8.52, y + 0.4, 4.0, 0.55, size=7.2, color=MUTED, font=SERIF, line_spacing=1.0)
finish(s, 27, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 27 architecture
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "technical", "A verified build, not a demo scene.")
rows = [
    ["Engine", "Unity 6000.6.7f1 · URP"],
    ["Scenes", "MainMenu · Island_Phase6 · AssetVerification"],
    ["Cast", "13 prefabs + Rowan live rig"],
    ["Wildlife", "D24Wildlife · 51 animals · four state machines"],
    ["Campaign", "M1–M30 + D12 · 238 objectives"],
    ["Save", "Slot service · newest-slot Continue"],
    ["Menu", "StartupSequence · MenuDiorama · MenuCinematic"],
    ["Verification", "D25 built-player walk · D24 / Startup / D23 regression suites"],
]
table(s, ["Layer", "D25 implementation"], rows, 0.62, 1.95, 7.4, 4.1,
      [2.4, 5.0], font_size=8.8)
add_text(s, "The build is the deliverable. The verification hooks run inside the "
            "player and assert the systems that matter; they are not editor-only tests.",
         8.3, 2.0, 4.4, 1.6, size=11, color=BONE, font=SERIF, line_spacing=1.2)
add_text(s, "3", 8.3, 3.85, 1.0, 0.6, size=32, color=CRIMSON, font=FONT, bold=True)
add_text(s, "platform targets\n0 build errors", 9.0, 3.95, 3.6, 0.7, size=9, color=MUTED, font=FONT, caps=True, spacing=1.0)
finish(s, 28, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 28 builds
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "builds and platforms", "Three targets. One project.")
builds = [
    ("macOS INTEL", "x86_64 · Mono2x", "0 errors · 1 cosmetic warning", "RUNTIME VERIFIED"),
    ("WINDOWS x64", "x86-64 · Mono", "0 errors · 0 warnings", "BUILD VERIFIED"),
    ("APPLE SILICON", "arm64 · IL2CPP", "0 errors · 0 warnings", "BUILD VERIFIED"),
]
for i, (name, arch, result, status) in enumerate(builds):
    x = 0.62 + i * 4.12
    add_rect(s, x, 1.95, 3.85, 3.5, fill=PANEL)
    add_rect(s, x, 1.95, 3.85, 0.06, fill=CRIMSON if i == 0 else TEAL)
    add_text(s, name, x + 0.25, 2.18, 3.4, 0.4, size=12, color=BONE, font=FONT, bold=True, caps=True, spacing=1.2)
    add_text(s, arch, x + 0.25, 2.62, 3.4, 0.35, size=9, color=TEAL, font=FONT)
    add_text(s, result, x + 0.25, 3.1, 3.4, 0.7, size=9, color=MUTED, font=SERIF)
    add_text(s, status, x + 0.25, 4.55, 3.4, 0.3, size=8.5, color=CRIMSON if i > 0 else BONE, font=FONT, bold=True, caps=True, spacing=1.2)
add_text(s, "Windows ZIP 417 MB · 0 __MACOSX entries · 436/436 release checksums · unsigned builds",
         0.62, 5.75, 11.9, 0.35, size=9, color=BONE, font=FONT)
add_text(s, "Windows and Apple Silicon runtime remains unverified on this Intel host. Owner testing is mandatory before platform-complete.",
         0.62, 6.2, 11.9, 0.4, size=9, color=CRIMSON, font=FONT, bold=True)
finish(s, 29, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 29 verification
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "verification", "Proof, not adjectives.")
numbers = [(D25_LABEL, "D25 built-player checks"), ("14/14", "startup and menu checks"),
           ("D23", "regression suite re-run"), ("D25", "release file manifest"),
           ("316/316", "D23 preserved files"), ("D24", "evidence set preserved")]
for i, (v, l) in enumerate(numbers):
    col = i % 3
    row = i // 3
    x = 0.62 + col * 4.1
    y = 2.0 + row * 1.75
    add_text(s, v, x, y, 3.1, 0.7, size=34, color=CRIMSON, font=FONT, bold=True)
    add_text(s, l, x, y + 0.68, 3.4, 0.4, size=8.5, color=MUTED, font=FONT, caps=True, spacing=1.0)
add_text(s, "Visual/production quality and gameplay/technical quality are assessed separately. "
            "A prefab count is not used as proof of AAA art, and a successful build is not used as proof of runtime stability.",
         0.62, 5.7, 11.9, 0.9, size=9.5, color=BONE, font=SERIF)
finish(s, 30, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 30 performance
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "performance", "Measured, not promised.")
perf = [("LOW 1280×720", 39.3, 31.94, 25.45),
        ("LOW 1280×720 (repeat)", 38.8, 32.92, 25.8),
        ("HIGH 1920×1080", 31.9, 39.91, 31.32),
        ("2304×1440 (final)", 32.5, 38.63, 30.74)]
for i, (label, fps, p95, loop) in enumerate(perf):
    y = 1.95 + i * 1.15
    add_text(s, label, 0.62, y, 3.4, 0.3, size=8.5, color=BONE, font=FONT, bold=True, caps=True)
    bar_w = (fps / 60.0) * 3.7
    add_rect(s, 4.2, y + 0.02, 3.7, 0.22, fill=PANEL)
    add_rect(s, 4.2, y + 0.02, bar_w, 0.22, fill=CRIMSON if i == 0 else TEAL)
    add_text(s, "%.1f fps" % fps, 8.05, y - 0.03, 1.1, 0.3, size=9, color=BONE, font=FONT, bold=True)
    add_text(s, "p95 %.1f ms" % p95, 9.25, y - 0.03, 1.2, 0.3, size=8.5, color=MUTED, font=FONT)
    add_text(s, "loop %.1f ms" % loop, 10.55, y - 0.03, 1.4, 0.3, size=8.5, color=MUTED, font=FONT)
add_text(s, "CPU-BOUND", 0.62, 5.55, 1.6, 0.3, size=9, color=CRIMSON, font=FONT, bold=True, caps=True, spacing=2.0)
add_text(s, "Frame time is flat from 320×180 to 2304×1440 and flat under every trim. "
            "Player loop ≈ frame time; GPU present wait 0.00; scripts ≈9.7 ms. No 60 fps claim.",
         0.62, 5.95, 11.9, 0.8, size=10.5, color=BONE, font=SERIF)
add_text(s, "Intel Core i9-9980HK · Radeon Pro 5500M 8 GB · 64 GB · macOS 26.7.3 · Metal · 60 Hz",
         0.62, 6.85, 11.9, 0.28, size=7.2, color=MUTED, font=FONT, caps=True, spacing=0.5)
finish(s, 31, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 31 gaps
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "gaps", "What D25 does not claim.")
cols = [
    ("HIGH", CRIMSON, ["Character performance in C01-A/C03–C10/C16–C18",
                       "AAA character art and lip-sync",
                       "Voice cast, score and final mix"]),
    ("MEDIUM", TEAL, ["Windows / Apple Silicon runtime unverified",
                      "GOV-09 Military Radio asset blocked",
                      "~39 fps at Low/720p on the test host",
                      "Rowan has no facial shape keys"]),
    ("LOW", MUTED, ["Menu diorama silhouette / bands",
                    "Three reef eels, Wreck Harbor only",
                    "Gull landing height snap"]),
]
for i, (title, color, items) in enumerate(cols):
    x = 0.62 + i * 4.12
    add_rect(s, x, 1.95, 3.85, 3.95, fill=PANEL)
    add_rect(s, x, 1.95, 3.85, 0.05, fill=color)
    add_text(s, title, x + 0.25, 2.18, 3.4, 0.35, size=10, color=color, font=FONT, bold=True, caps=True, spacing=1.8)
    bullets(s, items, x + 0.25, 2.7, 3.35, 3.0, size=8.8, gap=0.78, bullet_color=color)
add_text(s, "None of these invalidates the D25 walkthrough, the 14/14 startup suite or the preserved D23/D24 checks. They are production and unexecuted-runtime gaps, with an owner action for each.",
         0.62, 6.2, 11.9, 0.5, size=9, color=BONE, font=SERIF, italic=True)
finish(s, 32, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 32 roadmap
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
slide_title(s, "owner actions", "The shortest path to platform-complete.")
steps = [
    ("01", "Run the Windows ZIP on Windows 10/11.", "Idents → menu → New Game → C01 → M1 → Continue → Settings → M7 → one ending."),
    ("02", "Run the Apple Silicon app on an ARM Mac.", "Right-click → Open; check startup, menu, M1, wildlife, audio."),
    ("03", "Decide the production budget.", "Voice/score/mix, character art, missing cinematics."),
    ("04", "Acquire or waive GOV-09.", "In-house radio does not satisfy the paid-asset item."),
    ("05", "Sign/notarise only for external distribution.", "No signing material exists in the project."),
]
for i, (n, head, body) in enumerate(steps):
    y = 1.95 + i * 0.96
    add_text(s, n, 0.62, y, 0.7, 0.45, size=16, color=CRIMSON, font=FONT, bold=True)
    add_text(s, head, 1.3, y - 0.03, 5.2, 0.35, size=11.5, color=BONE, font=FONT, bold=True)
    add_text(s, body, 6.55, y - 0.03, 6.1, 0.6, size=8.8, color=MUTED, font=SERIF)
add_text(s, "Until then, the correct label is MASTER PRODUCTION BUILD · D25.",
         0.62, 6.75, 11.9, 0.35, size=10, color=CRIMSON, font=FONT, bold=True, caps=True, spacing=1.2)
finish(s, 33, [s.shapes[1].shape_id])

# ---------------------------------------------------------------- slide 33 closing
s = prs.slides.add_slide(prs.slide_layouts[6])
set_bg(s)
add_rect(s, 0, 0, 6.35, H, fill=CHARCOAL)
add_picture_contain(s, os.path.join(MEDIA, "_cover_logo.png"), 6.35, 1.55, 6.98, 4.4)
add_text(s, "RK VANTAGE GAMES", 0.72, 0.7, 5.3, 0.3, size=8.5, color=BONE, font=FONT, caps=True, spacing=2.2)
add_text(s, "A complete release\ncandidate.\nA documented road\nto final.", 0.68, 1.65, 5.3, 2.9,
         size=30, color=WHITE, font=FONT, bold=True, line_spacing=1.0)
add_rect(s, 0.72, 4.72, 2.1, 0.05, fill=CRIMSON)
add_text(s, "LAST SIGNAL  ·  D25  ·  9 DECEMBER 2026", 0.72, 4.98, 5.3, 0.5,
         size=8.5, color=BONE, font=FONT, caps=True, spacing=1.6)
add_text(s, "Windows x64  ·  macOS Intel  ·  Apple Silicon", 0.72, 5.45, 5.3, 0.3,
         size=8, color=MUTED, font=FONT)
add_text(s, "Thank you.", 0.72, 6.25, 4.0, 0.55, size=20, color=CRIMSON, font=SERIF, italic=True)
add_transition(s)
add_fade_animation(s, [s.shapes[2].shape_id])

# ---------------------------------------------------------------- save
prs.save(OUT)
print("saved", OUT)
print("slides", len(prs.slides))
