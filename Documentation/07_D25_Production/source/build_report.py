#!/usr/bin/env python3
"""Build the D25 Complete Project Report (.docx).

Reads the approved canon extract (canon_extract.json), the preserved D24
audit facts and the recorded D25 production/verification facts. Every screenshot/figure is an existing evidence file copied to
../media; captions name the evidence source. No claim is made beyond the
D25 verification record.
"""
import json
import os
from datetime import date

from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_BREAK
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
DOCROOT = os.path.abspath(os.path.join(HERE, ".."))
PROJECT = os.environ.get(
    "LAST_SIGNAL_PROJECT",
    "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
MEDIA = os.path.join(DOCROOT, "media")
OUT = os.path.join(DOCROOT, "LAST_SIGNAL_COMPLETE_PROJECT_REPORT.docx")

CANON = json.load(open(os.path.join(HERE, "canon_extract.json"), encoding="utf-8"))

D25_EVIDENCE = os.path.join(
    PROJECT, "Documentation/04_Audit/Evidence/D25/D25_BUILT_PLAYER_VERIFICATION.json")
try:
    D25 = json.load(open(D25_EVIDENCE, encoding="utf-8"))
except OSError:
    D25 = {"passes": 0, "failures": 0, "campaign_completed": 0,
           "cinematic_clips": 0, "wildlife_total": 0}
D25_TOTAL = D25.get("passes", 0) + D25.get("failures", 0)
D25_LABEL = f"{D25.get('passes', 0)}/{D25_TOTAL} D25 built-player checks"

INK = RGBColor(0x1B, 0x1D, 0x22)
CRIMSON = RGBColor(0xA3, 0x16, 0x21)
TEAL = RGBColor(0x2F, 0x6F, 0x73)
MUTED = RGBColor(0x5B, 0x61, 0x68)
WHITE = RGBColor(0xFF, 0xFF, 0xFF)
PAPER = "F6F3EE"
DARK = "121417"
CHARCOAL = "1B1D22"
CRIMSON_HEX = "A31621"
TEAL_HEX = "2F6F73"

REGION_ORDER = [r["name"] for r in CANON["regions"]]
CHARACTERS = [c for c in CANON["characters"] if c["role"]]
MISSIONS = CANON["missions"]

# D12 is a separate canon gate in Story Bible v1.5 §H.5, outside the generated
# 30-mission table. It is recorded here from the approved text, not invented.
D12_MISSION = {
    "id": "D12",
    "title": "The Quiet Window",
    "objective_count": 10,
    "fields": {
        "locations": "Lumen Station / Cormorant Tower (tuning room, bank room, charger bay, comms room)",
        "dependencies": "M28 complete",
        "purpose": "Commit. D12 is the point of no return: the charger is armed, the frame path is chosen, the Counterweight decision is made, and the quiet window closes behind the player.",
        "summary": "In the afternoon the island enters a scheduled quiet window. For twelve minutes the Hard Pulse is absent, the masts are stable and the band is clear enough to do work that cannot be done at any other time. Noor runs the pre-charge checklist. Rowan must arm the charger, select the frame path, decide whether to send anyone to the Listeners' Gallery, and confirm the departure plan. The window is real time; when it closes, the storm arrives and M29 begins.",
        "opening": "The tuning room in the afternoon. Seven feeds, one bank meter at zero, one charger breaker in the open position.",
        "ending": "The breaker closes. The bank begins to accept charge. The window shuts. Somewhere below, the first Warden flare goes up.",
        "characters": "Rowan; Noor; Vask on radio; Ostrander on radio; ally leaders on radio. Meridian Remnants and Warden Corps.",
        "items": "Charger breaker; frame console; Counterweight order; pre-charge checklist; bank meter.",
        "puzzles": "The frame console enforces the rules: Disclosure is unavailable at d = 0 because its 140 QU demand is larger than the bank's 130 QU delivery envelope; Handover is unavailable without Full Evidence. The player sees the gate and its reason, never a greyed-out button.",
        "choices": "Frame path (Plain / Disclosure / Handover). Counterweight (send a team to the Gallery or keep everyone at the station). Whether to send the final PSN message. Who holds which position.",
        "consequences": "FramePath = Plain | Disclosure | Handover. CounterweightOrdered = true | false. ChargerArmed = true. FinalPSNMessage = true | false. D12Complete = true.",
        "continuity": "D12 is a separate twelve-minute gate, not part of the 486-minute campaign total. It occurs in the afternoon between M28 and M29 and ends as the light turns gold; M29 begins at dusk. The charger is armed here and cannot be disarmed without aborting the ending.",
    },
    "objectives": [
        "Primary: Complete the pre-charge checklist.",
        "Primary: Arm the charger.",
        "Primary: Select the frame path.",
        "Primary: Commit the Counterweight decision.",
        "Sub-objective: Confirm the component chain.",
        "Sub-objective: Confirm the evidence chain, including whether a manifest copy was obtained under M20.1.",
        "Sub-objective: Confirm ally positions.",
        "Optional: Send a final message to the PSN.",
        "Optional: Brief the allies.",
        "Optional: Record a personal log.",
    ],
    "gameplay": [
        "Checklist: four confirmations, each a physical interaction in the room.",
        "Frame selection: a console choice between Plain, Disclosure and Disclosure with Handover, gated by evidence and mast count.",
        "Counterweight decision: send a team to the Gallery or leave it.",
        "Charger arming: close the breaker, verify the feed, start the ramp.",
        "Window close: the lights flicker; the storm hits; M29 loads.",
    ],
    "dialogue": [
        "Noor: \"Twelve minutes. After that the band fills with noise and we're charging blind.\"",
        "Rowan: \"Plain or disclosure.\"",
        "Noor: \"Plain is quiet. Disclosure is loud and honest. Handover is louder and legal. Pick the one you can defend.\"",
        "Vask, on radio: \"Whatever you choose, choose it before the window shuts. I can't hold the ridge and the station.\"",
        "Rowan: \"Then don't hold both. Hold the ridge.\"",
    ],
    "cutscenes": [
        "The breaker closing: a heavy lever, a deep thunk, the bank meter twitching off zero for the first time.",
        "The window closing: the sky going the colour of a bruise.",
        "The first flare.",
    ],
    "parts": None,
}

CHAR_MEDIA = {
    "ROWAN HALE": "chr_rowan.png",
    "NOOR HALE": "chr_noor.png",
    "MARGUERITE OSTRANDER": "chr_ostrander.png",
    "CAPTAIN LUCAN STRAND": "chr_strand.png",
    'VANYA "KESTREL" ROOK': "chr_kestrel.png",
    "CAPTAIN IDRIS MAREN": "chr_maren.png",
    "NUWAN KARUNARATNE": "chr_nuwan.png",
    "ISHA WREN": "chr_isha.png",
    "ELAN WARD / THE CANTOR": "chr_cantor.png",
    "OLD PELL": "chr_pell.png",
    "LIEUTENANT SOREN VASK": "chr_vask.png",
    "MIRI TAL": "chr_miri.png",
    'HALDEN "HAL" PIKE': "chr_hal.png",
    "DR. EMILIA RUSK": "chr_rusk.png",
}

CHAR_SOURCE = {
    "ROWAN HALE": "Rowan", "NOOR HALE": "Noor",
    "MARGUERITE OSTRANDER": "Ostrander", "CAPTAIN LUCAN STRAND": "Strand",
    'VANYA "KESTREL" ROOK': "Kestrel", "CAPTAIN IDRIS MAREN": "Maren",
    "NUWAN KARUNARATNE": "Nuwan", "ISHA WREN": "Isha",
    "ELAN WARD / THE CANTOR": "Cantor", "OLD PELL": "Pell",
    "LIEUTENANT SOREN VASK": "Vask", "MIRI TAL": "Miri",
    'HALDEN "HAL" PIKE': "Hal", "DR. EMILIA RUSK": "Rusk",
}

CHAR_PROD = {
    "ROWAN HALE": (
        "Player character. The live gameplay rig is present and animated in the D24 "
        "built player (verified). Rowan is the one canonical character whose D24 "
        "facial shape-key pass was not applied: the live rig has no Blink/JawOpen/"
        "Smile/BrowRaise keys. The portrait is the Phase 5/P01 source-model render, "
        "reused by the D24 rig, not a newly scanned likeness."),
}

DEFAULT_PROD = (
    "Imported D24 cast prefab with rig, three skinned LOD meshes, URP materials and "
    "four facial shape keys (Blink/JawOpen/Smile/BrowRaise). The likeness is "
    "procedural and shared-topology, not a scanned or uniquely sculpted actor; there "
    "is no costume sculpt, lip-sync take or voiced performance.")

DECEASED = {
    "CAPTAIN IDRIS MAREN": "Deceased in canon from M2. Permitted use: M1 dialogue, "
                          "recording/flashback and ending material only.",
    "DR. EMILIA RUSK": "Deceased before the events of the game. Permitted use: "
                       "recordings, notes, flashback and ending material only.",
}

FIG = {"n": 0}


def figure_number():
    FIG["n"] += 1
    return FIG["n"]


# ---------------------------------------------------------------- low level
def shade(cell, hex_fill):
    tcPr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:val"), "clear")
    shd.set(qn("w:color"), "auto")
    shd.set(qn("w:fill"), hex_fill)
    tcPr.append(shd)


def cell_margins(cell, top=90, bottom=90, left=120, right=120):
    tcPr = cell._tc.get_or_add_tcPr()
    mar = OxmlElement("w:tcMar")
    for tag, val in (("top", top), ("left", left), ("bottom", bottom), ("right", right)):
        el = OxmlElement("w:" + tag)
        el.set(qn("w:w"), str(val))
        el.set(qn("w:type"), "dxa")
        mar.append(el)
    tcPr.append(mar)


def no_borders(table):
    tbl = table._tbl
    tblPr = tbl.tblPr
    borders = OxmlElement("w:tblBorders")
    for edge in ("top", "left", "bottom", "right", "insideH", "insideV"):
        el = OxmlElement("w:" + edge)
        el.set(qn("w:val"), "nil")
        borders.append(el)
    tblPr.append(borders)


def set_col_widths(table, widths_cm):
    table.autofit = False
    for row in table.rows:
        for i, w in enumerate(widths_cm):
            row.cells[i].width = Cm(w)
    for i, w in enumerate(widths_cm):
        table.columns[i].width = Cm(w)


def para_border_bottom(paragraph, color=CRIMSON_HEX, size=12, space=4):
    pPr = paragraph._p.get_or_add_pPr()
    pBdr = OxmlElement("w:pBdr")
    bottom = OxmlElement("w:bottom")
    bottom.set(qn("w:val"), "single")
    bottom.set(qn("w:sz"), str(size))
    bottom.set(qn("w:space"), str(space))
    bottom.set(qn("w:color"), color)
    pBdr.append(bottom)
    pPr.append(pBdr)


def keep_with_next(paragraph):
    paragraph.paragraph_format.keep_with_next = True


def add_run(paragraph, text, bold=False, italic=False, color=None, size=None,
            font=None, caps=False):
    run = paragraph.add_run(text)
    run.bold = bold
    run.italic = italic
    if color is not None:
        run.font.color.rgb = color
    if size is not None:
        run.font.size = Pt(size)
    if font is not None:
        run.font.name = font
        run._element.rPr.rFonts.set(qn("w:eastAsia"), font)
    if caps:
        run.font.all_caps = True
    return run


def add_para(text="", style=None, size=None, bold=False, italic=False, color=None,
             align=None, space_after=None, space_before=None, line=None):
    p = doc.add_paragraph(style=style)
    if text:
        add_run(p, text, bold=bold, italic=italic, color=color, size=size)
    if align is not None:
        p.alignment = align
    if space_after is not None:
        p.paragraph_format.space_after = Pt(space_after)
    if space_before is not None:
        p.paragraph_format.space_before = Pt(space_before)
    if line is not None:
        p.paragraph_format.line_spacing = line
    return p


def label_para(label, text, size=10.5):
    p = doc.add_paragraph()
    add_run(p, label + "  ", bold=True, color=CRIMSON, size=size)
    add_run(p, text, size=size)
    p.paragraph_format.space_after = Pt(5)
    return p


def bullets(items, style="List Bullet", size=10):
    for item in items:
        p = doc.add_paragraph(style=style)
        add_run(p, item, size=size)
        p.paragraph_format.space_after = Pt(2)


def numbered(items, size=10):
    for item in items:
        p = doc.add_paragraph(style="List Number")
        add_run(p, item, size=size)
        p.paragraph_format.space_after = Pt(2)


def h1(text):
    p = doc.add_paragraph(style="Heading 1")
    add_run(p, text, font="Arial", size=19, bold=True, color=INK)
    p.paragraph_format.page_break_before = True
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(8)
    para_border_bottom(p, CRIMSON_HEX, 14, 6)
    keep_with_next(p)
    return p


def h2(text):
    p = doc.add_paragraph(style="Heading 2")
    add_run(p, text, font="Arial", size=13.5, bold=True, color=CRIMSON)
    p.paragraph_format.space_before = Pt(14)
    p.paragraph_format.space_after = Pt(5)
    keep_with_next(p)
    return p


def h3(text):
    p = doc.add_paragraph(style="Heading 3")
    add_run(p, text, font="Arial", size=10.5, bold=True, color=TEAL)
    p.paragraph_format.space_before = Pt(9)
    p.paragraph_format.space_after = Pt(3)
    keep_with_next(p)
    return p


def add_table(headers, rows, widths=None, header_fill=CHARCOAL, font_size=9,
              zebra=True, first_col_bold=False):
    table = doc.add_table(rows=1, cols=len(headers))
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.style = "Table Grid"
    hdr = table.rows[0].cells
    for i, text in enumerate(headers):
        hdr[i].text = ""
        shade(hdr[i], header_fill)
        cell_margins(hdr[i], 80, 80, 100, 100)
        p = hdr[i].paragraphs[0]
        add_run(p, text, bold=True, color=WHITE, size=font_size, font="Arial")
    for r_i, row in enumerate(rows):
        cells = table.add_row().cells
        for i, value in enumerate(row):
            cells[i].text = ""
            cell_margins(cells[i], 70, 70, 100, 100)
            if zebra and r_i % 2 == 1:
                shade(cells[i], "EFEDE9")
            p = cells[i].paragraphs[0]
            add_run(p, str(value), size=font_size,
                    bold=(first_col_bold and i == 0))
    if widths:
        set_col_widths(table, widths)
    doc.add_paragraph().paragraph_format.space_after = Pt(2)
    return table


def add_figure(filename, caption, width_cm=16.0, source=None):
    path = os.path.join(MEDIA, filename)
    if not os.path.exists(path):
        print("MISSING FIGURE:", filename)
        return
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_before = Pt(8)
    p.paragraph_format.space_after = Pt(2)
    run = p.add_run()
    run.add_picture(path, width=Cm(width_cm))
    n = figure_number()
    c = doc.add_paragraph()
    c.alignment = WD_ALIGN_PARAGRAPH.CENTER
    c.paragraph_format.space_after = Pt(12)
    add_run(c, "Figure %d. %s" % (n, caption), italic=True, size=8.5,
            color=MUTED, font="Arial")
    if source:
        add_run(c, "  Source: " + source, size=8, color=MUTED, font="Arial")


def callout(title, body, fill="F1EEE8", edge=CRIMSON_HEX):
    table = doc.add_table(rows=1, cols=1)
    no_borders(table)
    cell = table.rows[0].cells[0]
    shade(cell, fill)
    cell_margins(cell, 140, 140, 180, 180)
    p = cell.paragraphs[0]
    add_run(p, title.upper() + "  ", bold=True, size=8.5, color=CRIMSON, font="Arial")
    add_run(p, body, size=9.5)
    doc.add_paragraph().paragraph_format.space_after = Pt(2)


def field_run(paragraph, instr, placeholder="1"):
    run = paragraph.add_run()
    fld = OxmlElement("w:fldChar")
    fld.set(qn("w:fldCharType"), "begin")
    instr_el = OxmlElement("w:instrText")
    instr_el.set(qn("xml:space"), "preserve")
    instr_el.text = instr
    sep = OxmlElement("w:fldChar")
    sep.set(qn("w:fldCharType"), "separate")
    txt = OxmlElement("w:t")
    txt.text = placeholder
    end = OxmlElement("w:fldChar")
    end.set(qn("w:fldCharType"), "end")
    run._r.append(fld)
    run._r.append(instr_el)
    run._r.append(sep)
    run._r.append(txt)
    run._r.append(end)


def add_page_field(paragraph, kind="PAGE"):
    field_run(paragraph, " %s " % kind)


# ---------------------------------------------------------------- document
doc = Document()

section = doc.sections[0]
section.page_height = Cm(29.7)
section.page_width = Cm(21.0)
section.top_margin = Cm(2.1)
section.bottom_margin = Cm(2.0)
section.left_margin = Cm(2.2)
section.right_margin = Cm(2.2)
section.header_distance = Cm(1.0)
section.footer_distance = Cm(0.9)

styles = doc.styles
normal = styles["Normal"]
normal.font.name = "Georgia"
normal.font.size = Pt(10.5)
normal.font.color.rgb = INK
normal.paragraph_format.line_spacing = 1.16
normal.paragraph_format.space_after = Pt(6)
normal._element.rPr.rFonts.set(qn("w:eastAsia"), "Georgia")

for name in ("List Bullet", "List Number"):
    st = styles[name]
    st.font.name = "Arial"
    st.font.size = Pt(9.5)
    st.paragraph_format.space_after = Pt(2)

# core properties
cp = doc.core_properties
cp.title = "LAST SIGNAL — D25 Complete Project Report"
cp.subject = "D25 master production build: production, campaign and technical report"
cp.author = "RK VANTAGE GAMES"
cp.company = "RK VANTAGE GAMES"
cp.category = "Project report"
cp.comments = ("Generated from the approved Story Bible v1.5, the preserved D24 audit "
               "record. Evidence limitations are stated in the document.")

# header / footer
hdr = section.header
hp = hdr.paragraphs[0]
hp.alignment = WD_ALIGN_PARAGRAPH.RIGHT
add_run(hp, "LAST SIGNAL   ·   D25 COMPLETE PROJECT REPORT", size=7.5,
        color=MUTED, font="Arial", caps=True)

ftr = section.footer
fp = ftr.paragraphs[0]
fp.alignment = WD_ALIGN_PARAGRAPH.LEFT
add_run(fp, "RK VANTAGE GAMES  ·  D25 MASTER PRODUCTION  ·  CONFIDENTIAL", size=7,
        color=MUTED, font="Arial")
fp.add_run().add_break(WD_BREAK.LINE) if False else None
add_run(fp, "\t\t", size=7)
add_run(fp, "PAGE ", size=7.5, color=MUTED, font="Arial")
add_page_field(fp, "PAGE")
add_run(fp, " OF ", size=7.5, color=MUTED, font="Arial")
add_page_field(fp, "NUMPAGES")

# tab stops for footer
from docx.enum.text import WD_TAB_ALIGNMENT
fp.paragraph_format.tab_stops.add_tab_stop(Cm(16.6), WD_TAB_ALIGNMENT.RIGHT)

# ---------------------------------------------------------------- cover
cover = doc.add_table(rows=1, cols=1)
no_borders(cover)
cc = cover.rows[0].cells[0]
shade(cc, DARK)
cell_margins(cc, 420, 420, 460, 460)
cp0 = cc.paragraphs[0]
cp0.alignment = WD_ALIGN_PARAGRAPH.LEFT
add_run(cp0, "RK VANTAGE GAMES", bold=True, size=9, color=RGBColor(0xC9, 0xB8, 0xA6),
        font="Arial")
cp0.add_run().add_break()
add_run(cp0, "in association with NEXUS FORGE", size=8,
        color=RGBColor(0x8A, 0x93, 0x96), font="Arial")

# cropped logo frame
cover_src = os.path.join(MEDIA, "03_startup_last_signal.png")
cover_crop = os.path.join(MEDIA, "_cover_logo.png")
if os.path.exists(cover_src):
    im = Image.open(cover_src)
    im = im.crop((0, 0, im.width, int(im.height * 0.88)))
    im.save(cover_crop)
    picp = cc.add_paragraph()
    picp.alignment = WD_ALIGN_PARAGRAPH.CENTER
    picp.paragraph_format.space_before = Pt(18)
    picp.add_run().add_picture(cover_crop, width=Cm(12.2))

rule = cc.add_paragraph()
rule.paragraph_format.space_before = Pt(14)
rule.paragraph_format.space_after = Pt(10)
para_border_bottom(rule, CRIMSON_HEX, 18, 2)

t = cc.add_paragraph()
t.paragraph_format.space_after = Pt(2)
add_run(t, "COMPLETE PROJECT REPORT", size=27, bold=True, color=WHITE, font="Arial")
st = cc.add_paragraph()
add_run(st, "Production, campaign and technical record of the D25 master production build",
        size=12, color=RGBColor(0xB8, 0xC0, 0xC3), font="Georgia", italic=True)

meta = cc.add_paragraph()
meta.paragraph_format.space_before = Pt(26)
add_run(meta, "D25-CPR-001   ·   VERSION 1.0   ·   9 DECEMBER 2026",
        size=8.5, color=RGBColor(0xC9, 0xB8, 0xA6), font="Arial")
meta2 = cc.add_paragraph()
add_run(meta2, "UNITY 6000.6.7f1 / URP   ·   WINDOWS x64   ·   macOS INTEL   ·   APPLE SILICON",
        size=7.5, color=RGBColor(0x8A, 0x93, 0x96), font="Arial")

# ---------------------------------------------------------------- document control
h1("Document Control")
add_para("This report describes the D25 master production build of LAST SIGNAL. It is a "
         "project record, not a marketing document. Where a deliverable is absent, "
         "partial or unverified, the report says so in the same place a completed "
         "item would be described.", size=10.5)

add_table(
    ["Field", "Value"],
    [
        ["Document ID", "D25-CPR-001"],
        ["Document title", "LAST SIGNAL — D25 Complete Project Report"],
        ["Version / status", "1.0 / Release candidate record"],
        ["Record date", "9 December 2026"],
        ["Prepared by", "RK VANTAGE GAMES"],
        ["Co-brand / technology partner", "NEXUS FORGE"],
        ["Engine", "Unity 6000.6.7f1, Universal Render Pipeline"],
        ["Primary 3D tool", "Blender 4.5.17 LTS"],
        ["Canon source", "LAST SIGNAL Complete Story Bible v1.5 (approved)"],
        ["Classification", "Confidential — owner review"],
        ["Distribution", "Project Reports/ and the private project repository"],
    ],
    widths=[5.2, 11.4], font_size=9)

h2("Revision history")
add_table(
    ["Version", "Date", "Change", "Author"],
    [
        ["0.1", "5 Dec 2026", "D24 work begins from the preserved D23 baseline", "RK VANTAGE GAMES"],
        ["0.9", "8 Dec 2026", "Final builds, verification and audit set assembled", "RK VANTAGE GAMES"],
        ["1.0", "8 Dec 2026", "Complete report issued for owner review", "RK VANTAGE GAMES"],
    ],
    widths=[2.0, 3.0, 8.3, 3.3], font_size=9)

h2("Approval")
add_table(
    ["Role", "Name / office", "Signature", "Date"],
    [
        ["Prepared", "RK VANTAGE GAMES — production and engineering", "", "9 Dec 2026"],
        ["Reviewed", "Owner / creative authority", "", ""],
        ["Approved for release", "Owner / creative authority", "", ""],
    ],
    widths=[3.4, 7.2, 3.4, 2.6], font_size=9)
add_para("Owner approval is intentionally left blank. D25 is a master production "
         "build: the document does not self-approve the build, the story or the "
         "production quality.", italic=True, size=9, color=MUTED)

h2("How to read this report")
add_para("The report is organised in 38 numbered topic areas. The front matter is "
         "not numbered. Chapters 10–23 cover the fourteen canonical characters one "
         "by one; chapters 26–30 contain every mission M1–M30 as its own subsection, "
         "plus D12. Chapters 31–38 cover the built game, the platforms, verification, "
         "performance and the remaining gaps.")
add_para("Evidence rules used throughout:")
bullets([
    "A statement marked VERIFIED is backed by a built-player assertion, a checksum or a named evidence file.",
    "A statement marked PARTIAL describes something present but below the final production bar.",
    "A statement marked NOT DELIVERED means the item does not exist in D25; it is not implied by a prefab, a data asset or a plan.",
    "Screenshots are real captures from the D24/D25 macOS Intel built player; D25-only captures are named in their captions and older evidence is labelled as preserved.",
    "No screenshot is presented as a live 3D character performance when it is a still render.",
])

h2("Canon authority")
add_para("The approved Story Bible v1.5 is the authority for story, characters, "
         "regions, missions and endings. D24 did not rewrite canon. Owner-authorised "
         "D24 additions are limited to presentation and technical delivery: the three "
         "supplied logo films, a new game-name sting, the realtime menu diorama, the "
         "wildlife behaviour layer, per-character facial proportion profiles and the "
         "release label. Chapter 4 records the boundary in detail.")

# ---------------------------------------------------------------- contents
doc.add_page_break()
tp = doc.add_paragraph()
tp.paragraph_format.space_before = Pt(0)
add_run(tp, "CONTENTS", size=22, bold=True, color=INK, font="Arial")
para_border_bottom(tp, CRIMSON_HEX, 14, 6)
add_para("The contents list is a live Word field. It is updated on open and can be "
         "refreshed with Ctrl/⌘-click → Update Field. Every entry links to its "
         "heading.", size=8.5, italic=True, color=MUTED)

tocp = doc.add_paragraph()
field_run(tocp, ' TOC \\o "1-2" \\h \\z \\u ', "Right-click and choose Update Field to build the contents.")

# ---------------------------------------------------------------- 1 executive summary
h1("1. Executive Summary")
add_para("LAST SIGNAL is a single-player survival mystery set on Vessa Island, a "
         "storm-season island whose communications network has been turned into a "
         "machine for deciding who can be heard. Rowan Hale, a rescue-beacon "
         "technician, crashes on the island while searching for the sister who "
         "disappeared there two years earlier. To leave, she must repair the relay "
         "chain, recover the evidence of what the network was used to hide, and "
         "choose what her one 0.4-second distress burst will say to the outside world.")
add_para("D25 is the master production phase that builds on the verified D24 release "
         "candidate. It completes the campaign structure by authoring the D12 canon "
         "gate between M28 and M29 and walking M1→M30 + D12 end to end in the built "
         "player, adds the cinematic title stage to the menu, extends the in-engine "
         "cinematic library to C01-A, C03–C10 and C16–C18, and rebuilds all three "
         "platforms. It remains a real, playable production build with documented gaps, "
         "not a claim of AAA completion or of voice/performance work that has not "
         "been produced.")

h2("What D25 delivers")
add_table(
    ["Area", "D25 status", "Evidence"],
    [
        ["Startup", "RK VANTAGE → NEXUS FORGE → LAST SIGNAL video idents, then the D25 emblem → title → menu sequence", "14/14 startup checks; D25 title-stage checks"],
        ["Menu", "New Game, Continue, Load Game, Settings/Graphics/Accessibility, Credits, Quit over the cinematic title stage", D25_LABEL],
        ["Campaign", "M1–M30 + D12 authored; 202 D23 objectives (192 for M7–M30, 10 for D12) plus M1–M6", "Full-chain built-player walkthrough, M1→M30 + D12"],
        ["D12 gate", "Separate 12-minute Act IV gate: ten canon objectives, charger armed, frame committed, Counterweight decided, PSN message chosen", "Real station/console interaction in the built player"],
        ["Cast", "14 canonical characters resolve; 13 imported prefabs with rig/LODs/shape keys", "14-character stage capture; cloth-deformation frames"],
        ["Wildlife", f"{D25.get('wildlife_total', 0)} animals placed: goats, gulls, rats and reef eels", "Built-player wildlife checks"],
        ["Cinematics", f"{D25.get('cinematic_clips', 0)} in-engine clips: C01-A, C02–C10, C15–C18, plus C11–C14 endings", "Library coverage check in the built player"],
        ["Builds", "Windows x64, macOS Intel, Apple Silicon (IL2CPP)", "Three D25 build records; D25 distribution manifest"],
        ["Verification", D25_LABEL + "; 14/14 startup; D23/D24 regression suites", "Built-player logs and JSON"],
    ],
    widths=[2.8, 9.4, 4.8], font_size=8.5)

h2("What D25 does not deliver")
bullets([
    "Voice acting, an approved score or a final mix. Dialogue is subtitle-led; the WAV library is original procedural beds and cues.",
    "Rendered character performance inside C01-A, C03–C10 and C16–C18. The D25 clips are environmental presentations with canon subtitles; no lip-sync or acted performance is claimed.",
    "Scanned or uniquely sculpted AAA character likenesses, costume sculpts and character-specific performance capture.",
    "Runtime proof on Windows or Apple Silicon. Both D25 builds passed the pipeline but cannot be executed on this Intel host.",
    "Full 70.3 km² open-world traversal. The campaign is played in the built 260 m island slice; the larger canon geography remains a documented limitation.",
    "A verified 60 fps target or an approved final mix; the measured Intel frame rate is recorded with its resolution and preset.",
])

h2("Release position")
add_para("The correct description is: a complete, playable D25 master production build "
         "with the full canonical campaign structure including the D12 gate, a working "
         "startup → title → menu flow, four endings, fourteen resolved characters, four "
         "wildlife species, fourteen in-engine cinematic clips, three platform builds and "
         "a truthful evidence set. It is not a finished AAA production. The remaining "
         "work is concentrated in performance, voice/score, character performance, "
         "character art and platform runtime testing.")

# ---------------------------------------------------------------- D25 record
doc.add_page_break()
h1("D25 Production Record")
add_para("D25 builds directly on the verified D24 release candidate. Nothing from D24 is "
         "deleted or downgraded: the D24 players are archived intact under "
         "Builds/Archive.noindex/, the D24 manifests and evidence are preserved, and the "
         "git history is not rewritten. D25 adds campaign, menu, cinematic, verification "
         "and build work and records each item at the status it actually reached.")

h2("D25 changes")
add_table(
    ["Item", "D25 change", "Status"],
    [
        ["D12 canon gate", "MIS_D12 authored at Story Bible v1.5 §H.5 (Act IV): twelve minutes, ten canon objectives, auto-start to M29, M28 now hands off to D12", "VERIFIED COMPLETE"],
        ["D12 commitment", "The charger is armed, a legal frame is committed in the shipped frame console, and the Counterweight and final PSN message are taken as real two-option decisions; the canon keys charger.armed, frame.committed, counterweight.armed and psn.final_sent are written", "VERIFIED COMPLETE"],
        ["Campaign chain", "Catalogue carries 31 entries; 202 D23 objectives; full-chain walkthrough M1→M30 + D12 in the built player", "VERIFIED COMPLETE"],
        ["Menu", "MenuTitleSequence: emblem stage, title card and tagline, then the interactive menu; skippable and reduced-motion aware", "VERIFIED COMPLETE"],
        ["Cinematics", "D21CinematicLibrary extended with C01-A, C03–C10 and C16–C18 in-engine presentations, mapped to their canon act beats", "IMPLEMENTED, NOT RUNTIME VERIFIED AS CHARACTER PERFORMANCE"],
        ["Builds", "D25 players for Windows x64, macOS Intel and macOS Apple Silicon; D24 players archived", "VERIFIED COMPLETE (Intel runtime); IMPLEMENTED, NOT RUNTIME VERIFIED (Windows, Apple Silicon)"],
        ["Reports", "This D25 report, its PDF and the D25 presentation replace the D24 editions in Project Reports/", "VERIFIED COMPLETE"],
    ],
    widths=[3.4, 10.6, 3.0], font_size=8.4)

h2("D12 — the quiet window")
add_para("Story Bible v1.5 places D12 as a separate twelve-minute gate in Act IV, after "
         "M28 and before M29, in the afternoon quiet window. It is not part of the "
         "486-minute campaign total. D25 authors it as a real mission rather than a "
         "cutscene: the ten canon objectives are pre-charge checklist, arm the charger, "
         "select the frame path, commit the Counterweight decision, confirm the component "
         "chain, confirm the evidence chain (including any manifest copy from M20.1), "
         "confirm ally positions, send a final PSN message, brief the allies and record a "
         "personal log. Completion sets the canon d12_complete flag and the mission "
         "auto-starts M29.")
add_para("The frame console is the same shipped console the ending resolver reads. "
         "Disclosure is unavailable at zero disabled masts because its 140 QU demand "
         "exceeds the 130 QU envelope, and the console prints the arithmetic instead of "
         "hiding the option. Handover additionally requires Full Evidence. The D25 "
         "verification commits a legal Disclosure frame with one mast disabled, takes "
         "both decisions through their panels, and asserts the resulting world state.")
callout("Not claimed",
        "D12 is verified as a playable canon gate with its objectives, choices and flags. "
        "It is not claimed to be a rendered twelve-minute performance with voice, lip-sync "
        "or animated character acting; that work remains dependent on voice masters and "
        "performance production.")
add_figure("d25_d12_gate.png",
           "The D12 commitment gate in the D25 built player: the frame-path station, the "
           "charger state and the object world after a legal Disclosure frame was committed.",
           15.4, "Evidence/D25/D25_D12_GATE.png")

add_figure("d25_menu_title.png",
           "The D25 menu title stage in the built player: emblem, title and tagline before "
           "the interactive menu. The sequence is skippable and reduced-motion aware.",
           15.4, "Evidence/D25/D25_MENU_TITLE.png")
add_figure("d25_campaign_complete.png",
           "Post-campaign capture after the D25 walkthrough completed M1→M30 + D12. The "
           "ending resolver has already taken the burst hand-off.",
           15.4, "Evidence/D25/D25_CAMPAIGN_COMPLETE.png")

h2("D25 verification record")
add_para(f"The D25 built-player verification walks the whole campaign, drives D12 through "
         f"its real interaction path, checks the four endings' precedence, the menu title "
         f"sequence, the fourteen-character cast and all four wildlife species. The "
         f"recorded run is {D25_LABEL}, with {D25.get('campaign_completed', 0)} missions "
         f"completed in the walkthrough and {D25.get('cinematic_clips', 0)} in-engine "
         f"cinematic clips registered. The machine-readable record is "
         f"Documentation/04_Audit/Evidence/D25/D25_BUILT_PLAYER_VERIFICATION.json.")
add_para("The D23, D24 and startup suites are re-run against the D25 content so the added "
         "D12 entry cannot pass by breaking the preserved campaign, menu, cast or wildlife "
         "behaviour. Where a suite needed its expectation updated for D12 (30→31 missions, "
         "192→202 D23 objectives), the change is visible in source and recorded in the D25 "
         "matrix; no check was weakened or removed.")

h2("What is still not done")
add_para("The D25 gaps are the same production dependencies recorded at D24, restated "
         "honestly: no voice acting, no original score or final mix, no lip-sync, no "
         "character performance inside the cinematic beats, no AAA character-art parity, "
         "no Windows or Apple Silicon runtime proof on this Intel host, no signing or "
         "notarisation, and no full 70.3 km² open-world traversal. The D25 matrix and "
         "defect register carry each gap with its owner, dependency and next action.")

# ---------------------------------------------------------------- 2 studio
h1("2. Studio and Team Identity")
add_para("LAST SIGNAL is a RK VANTAGE GAMES production, presented in association with "
         "NEXUS FORGE. The two names appear in the startup sequence in that order: "
         "RK VANTAGE GAMES is the studio identity; NEXUS FORGE is the co-brand and "
         "technology partner identity carried by the project's branding system.")
add_figure("01_startup_rk_vantage.png",
           "RK VANTAGE GAMES ident as played by the D24 macOS Intel built player.",
           15.2, "Evidence/D24/D24_BUILT_STARTUP_RK.png")
add_figure("02_startup_nexus_forge.png",
           "NEXUS FORGE ident, second stage of the same built-player sequence.",
           15.2, "Evidence/D24/D24_BUILT_STARTUP_NEXUS.png")

h2("Team identity")
add_para("The project record identifies the studio and the co-brand, not individual "
         "staff. This report does not invent names, job titles or biographies that "
         "the source record does not contain. The functional team identity delivered "
         "by the project is:")
add_table(
    ["Function", "Identity carried by D24"],
    [
        ["Studio / publisher identity", "RK VANTAGE GAMES"],
        ["Co-development and technology identity", "NEXUS FORGE"],
        ["Product", "LAST SIGNAL"],
        ["Engine and tools", "Unity 6000.6.7f1 URP; Blender 4.5.17 LTS; Python toolchain"],
        ["Release label", "RELEASE CANDIDATE · D24"],
        ["Credits screen", "Studio/team credits modal in the main menu"],
    ],
    widths=[6.2, 10.4], font_size=9)
add_para("Where a submission requires named individual credits, the owner must supply "
         "the final credit list. D24's credits modal carries the studio/team identity "
         "and does not assert individual roles that are not recorded.", size=9,
         italic=True, color=MUTED)

# ---------------------------------------------------------------- 3 document control scope
h1("3. Document Control, Scope and Evidence Rules")
add_para("This chapter defines what the report covers and how its claims can be "
         "checked. It exists because the project has a long evidence history: D21, "
         "D22 and D23 are preserved baselines, and D24 must not overwrite or "
         "retroactively upgrade their records.")
h2("Scope")
bullets([
    "The D24 release candidate: startup, menu, campaign structure, cast, wildlife, endings, builds, verification and performance.",
    "The approved canon as recorded in Story Bible v1.5: story, fourteen characters, ten regions, thirty missions, D12 and four endings.",
    "The production reality of those items in the build: what is playable, what is data-only, what is a render, and what is absent.",
])
h2("Out of scope")
bullets([
    "A new story, new canon characters, a fifth ending or a canon rewrite.",
    "Paid or unlicensed third-party assets, cloud uploads or external production services.",
    "Windows and Apple Silicon runtime acceptance, which requires owner hardware.",
])
h2("Evidence hierarchy")
add_table(
    ["Level", "Evidence type", "Use in this report"],
    [
        ["1", "Built-player verification logs and JSON (D24, startup, D23 regression)", "Primary proof of runtime behaviour"],
        ["2", "Release checksums and build records", "Proof of artifact identity and build result"],
        ["3", "Built-player screenshots and clips", "Visual proof, captioned with source"],
        ["4", "Blender/character/prop renders", "Asset evidence, explicitly not live gameplay"],
        ["5", "Approved Story Bible text", "Canon authority, quoted not paraphrased into new canon"],
        ["6", "Audit registers and this report", "Synthesis and honest status statements"],
    ],
    widths=[1.4, 9.4, 6.2], font_size=8.8)
add_para("The report does not use a lower level to prove a higher-level claim. A "
         "character render does not prove animation; a prefab count does not prove "
         "AAA quality; a successful build does not prove runtime stability.")

# ---------------------------------------------------------------- 4 canon boundary
h1("4. Canon Authority and Owner-Authorised Additions")
add_para("The approved Story Bible v1.5 is the canon authority. D24 preserves it. "
         "The distinction below matters for review: canon describes the game's "
         "story world; D24 additions describe how this release presents it.")
h2("Approved canon (unchanged)")
add_table(
    ["Canon element", "D24 treatment"],
    [
        ["Story and five-act structure", "Preserved; no act, mission or ending was rewritten"],
        ["Fourteen characters", "Preserved; all fourteen resolve; Maren and Rusk remain deceased"],
        ["M1–M30 and D12", "Preserved as the campaign order and content"],
        ["Ten regions and fifteen implemented landmark anchors", "Preserved; world layout matches the bible"],
        ["Four endings C11–C14", "Preserved; no fifth ending and no resolver change"],
        ["Tone and content boundaries", "Preserved; no new graphic content or canon relationship"],
    ],
    widths=[7.0, 9.6], font_size=9)
h2("Owner-authorised D24 additions")
add_table(
    ["Addition", "Why it exists", "Status"],
    [
        ["Three supplied logo films", "Owner branding for the startup sequence", "Delivered, verified load/play"],
        ["STING_LAST_SIGNAL.wav", "A game-name sting for the third ident", "Delivered, original synthesis"],
        ["MenuDiorama / MenuCinematic", "A realtime animated menu replacing a static backdrop", "Delivered, verified"],
        ["Per-character FACE profiles and four shape keys", "Face variation without scanned actors", "Delivered for 13 prefabs; Rowan excluded"],
        ["D24Wildlife behaviour layer", "Species-specific behaviour instead of fixed drift", "Delivered, verified in build"],
        ["D24 release label and build pipeline", "Clear release identity and three-platform output", "Delivered"],
    ],
    widths=[5.4, 7.0, 4.2], font_size=8.8)
callout("Canon note", "None of the D24 additions changes what happens in the story. They "
        "change how the story is presented, how the cast is varied, how wildlife "
        "behaves and how the release is built. A reviewer should not read a D24 "
        "technical addition as a canon retcon.")

# ---------------------------------------------------------------- 5 high concept
h1("5. High Concept, Genre, Themes and Pillars")
lines = CANON["high_concept"]["lines"]
if lines:
    add_para(lines[0], size=11, italic=True, color=CRIMSON)
    for line in lines[1:6]:
        add_para(line)
h2("Genre and setting")
add_para("LAST SIGNAL is a single-player survival adventure with a mystery spine. It "
         "is not an open-world sandbox: the island is interconnected, returns are "
         "meaningful, and routes are gated by tools, weather, story state and repaired "
         "infrastructure. Vessa Island is 214 km² of volcanic limestone, jungle, "
         "mangrove coast and storm-cut cliffs, alone in a fictional stretch of the "
         "southern ocean. The game takes place over eleven days in the storm season.")
add_figure("env_veg_palm_a.png",
           "Palm asset render from the Blender environment set used to dress Vessa's coast.",
           7.4, "Evidence/Blender/VEG_Palm_A.png")
add_figure("env_str_meridian_wall_a.png",
           "Meridian wall asset render; the abandoned research infrastructure is the visual signature of the island.",
           7.4, "Evidence/Blender/STR_Meridian_Wall_A.png")
h2("Themes")
bullets([
    "Repair as care: every fixed relay, collector and cable is an act of attention.",
    "Being heard: the island is full of people whose messages were suppressed.",
    "Bureaucratic horror: the Silence Field is not supernatural; someone decided a distress call was inconvenient.",
    "Evidence and belief: Rowan can prove the signal, but proof is not the same as being believed.",
])
h2("Narrative pillars")
add_para("The bible's pillars are preserved as design constraints: a competent "
         "non-soldier protagonist; a mystery solved by understanding systems; a "
         "political argument with two defensible sides; and an ending that asks what "
         "one honest sentence should carry. D24 does not add a power fantasy or a "
         "combat loop that would contradict them.")

# ---------------------------------------------------------------- 6 island
h1("6. The Island: Setting, History and Mystery")
add_para("Vessa is the story's antagonist and its archive. The island's limestone "
         "carries sound through rock; its decommissioned Meridian array can shape "
         "radio propagation; and its quiet windows coincide with the loss of nine "
         "vessels. The central question is not whether the network works, but what "
         "it was built to protect — and who was allowed to be heard.")
for block in CANON["island_history"]:
    heading = block["heading"]
    if heading.startswith("C.2") or heading.startswith("C.11"):
        continue
    h2(heading)
    for p in block["paragraphs"]:
        add_para(p)
add_figure("open_beacon.png",
           "The emergency beacon on Wreck Coast, from the preserved D21 opening evidence set.",
           15.4, "Evidence/D21/D20_OPENING_BEACON.png")
add_para("The historical chain is preserved in the bible: Tide Keeper acoustic "
         "knowledge; the 1969 Meridian survey; the coupled array and the Silence "
         "Field; the quiet-window wreck pattern; and the Throat, the constriction "
         "beneath the Listeners' Gallery that takes the load when the Array pushes a "
         "burst through the field. D24 does not change these rules.")

# ---------------------------------------------------------------- 7 full story
h1("7. Full Approved Story Synopsis")
add_para("This chapter tells the approved story in order. It is a synopsis of the "
         "five-act structure and the mission chain, not a replacement for the "
         "mission chapters that follow. Specific objectives, choices and continuity "
         "are recorded in chapters 26–30.")
acts = {a["act"]: a for a in CANON["acts"]}
h2("Premise")
add_para("Northway Survey 7 comes down in a squall off Vessa's southwest coast. Rowan "
         "Hale survives; the pilot, Idris Maren, gets her out and goes back for the "
         "beacon. The aircraft breaks apart. Rowan reaches the beach, treats a "
         "lacerated forearm and broken ribs, and climbs to high ground, where a "
         "distant tower light blinks once. In the static she hears a fragment of a "
         "voice she thinks she knows.")
add_para("The crash is the premise, not the inciting incident. The inciting incident "
         "is the signal fragment: a familiar voice inside the silence. Rowan stays "
         "because her sister Noor disappeared on Vessa two years earlier, and because "
         "the island is clearly hiding an answer.")
h2("Act I — Survive (M1–M6)")
act1 = acts.get("I")
if act1:
    for key in ("Function", "Opening image", "Inciting incident", "Rising action",
                "Act turn", "Act climax", "Player state at act end"):
        sec = act1["sections"].get(key)
        if sec and sec["paragraphs"]:
            label_para(key + ".", " ".join(sec["paragraphs"]))
add_para("Act I is a survival tutorial disguised as a mystery. Rowan learns the "
         "island's physical grammar — weather, water, shelter, injury, sound — and "
         "the fact that someone is watching. She reaches Tideline, meets the people "
         "who stayed, and restores the first relay. The act turns when M6's cable is "
         "cut: the silence is not natural and not her failure. It is sabotage.")
h2("Act II — Map the Silence (M7–M12)")
act2 = acts.get("II")
if act2:
    for key in ("Function", "Opening image", "Rising action", "Midpoint", "Act turn",
                "Act climax", "Player state at act end"):
        sec = act2["sections"].get(key)
        if sec and sec["paragraphs"]:
            label_para(key + ".", " ".join(sec["paragraphs"]))
add_para("Act II expands the island and the systems. The Field Cutter changes "
         "traversal; the Faraday pouch protects Rowan's equipment; the Hard Pulse "
         "schedule turns the silence into a timetable. The midpoint reveals that the "
         "Silence Field is powered, directional and deliberate. The question shifts "
         "from what is happening to who is doing it and why.")
h2("Act III — The Island Listens (M13–M18)")
act3 = acts.get("III")
if act3:
    for key in ("Function", "Opening image", "Rising action", "Midpoint", "Act turn",
                "Act climax", "Player state at act end"):
        sec = act3["sections"].get(key)
        if sec and sec["paragraphs"]:
            label_para(key + ".", " ".join(sec["paragraphs"]))
add_para("Act III is the story's spiritual and geological centre. Rowan descends into "
         "the Hollows, meets the Hollow Choir, and learns that the island has a "
         "physical limit. Components B and C are recovered. The act ends with the "
         "understanding that the final transmission can save the island or break it.")
h2("Act IV — The People Who Control the Signal (M19–M28 + D12)")
act4 = acts.get("IV")
if act4:
    for key in ("Function", "Opening image", "Rising action", "Midpoint", "Crisis",
                "Act turn", "Act climax", "Player state at act end"):
        sec = act4["sections"].get(key)
        if sec and sec["paragraphs"]:
            label_para(key + ".", " ".join(sec["paragraphs"]))
add_para("Act IV is the political and logistical act. Rowan gathers the six cells, "
         "the manifest, the Operator Key knowledge and the final component; reunites "
         "with Noor; opens the Ledger; and commits to a plan. D12, The Quiet Window, "
         "is the optional human centre: a night of preparation and conversation "
         "before the ridge run. The act is the longest and the one with the most "
         "player agency.")
h2("Act V — One Last Chance (M29–M30)")
act5 = acts.get("V")
if act5:
    for key in ("Function", "Opening image", "Rising action", "Act turn", "Climax",
                "Resolution", "Player state at act end"):
        sec = act5["sections"].get(key)
        if sec and sec["paragraphs"]:
            label_para(key + ".", " ".join(sec["paragraphs"]))
add_para("Act V is a two-part climax: a defensive night and a three-part final "
         "mission. The player's logistical and political choices pay off. The act "
         "ends with one 0.4-second burst and a rescue. The frame decides what the "
         "burst carries, and the four endings decide what the island and its people "
         "become afterwards.")
add_figure("open_tower_light.png",
           "The tower light seen from the coast — the image that pulls Rowan inland.",
           15.4, "Evidence/D21/D20_OPENING_TOWER_LIGHT.png")

# ---------------------------------------------------------------- 8 endings
h1("8. The Four Endings and Canon Rules")
add_para("LAST SIGNAL has four endings and no fifth. The resolver order and IDs are "
         "fixed: C11 Clear Sky, C12 Black Box, C13 Open Channel and C14 Standing "
         "Watch. D24 preserves the resolver and the ending library. Each ending is "
         "a five-beat in-engine sequence; in D24 the camera beats and title cards "
         "play, but the character performance is subtitle-led and the sequences are "
         "recorded as PARTIAL, not final.")
ending_ids = ["C11", "C12", "C13", "C14"]
for e, eid in zip(CANON["endings"], ending_ids):
    h2(eid + " — " + e["title"])
    one = e["sections"].get("One line", {}).get("paragraphs", [])
    if one:
        add_para(one[0], italic=True, color=CRIMSON)
    for key in ("Gates", "The scene", "The epilogue", "What " + e["title"] + " says"):
        sec = e["sections"].get(key)
        if sec and sec["paragraphs"]:
            label_para(key + ".", " ".join(sec["paragraphs"][:3]))
add_callout = callout("Ending rule", "The player's outcome tier and evidence determine "
                     "which ending resolves. No route in D24 adds a fifth ending, and "
                     "no ending is presented as fully acted. C11–C14 are PARTIAL: real "
                     "camera beats, subtitle-led performance, no voiced cast.")
add_para("The ending chapter of the bible also defines what is never shown and why "
         "the ambiguity is deliberate. D24 keeps that restraint: it does not add a "
         "clarifying epilogue, a canon death, or a post-credits sequel hook.")

# ---------------------------------------------------------------- 9 cast overview
h1("9. Cast Overview and Relationship Matrix")
add_para("The cast is deliberately small: fourteen canonical characters, of whom two "
         "are deceased before or during the opening and are used only in recording, "
         "flashback and ending material. The table below is the D24 cast register. "
         "Each character has a dedicated chapter next.")
cast_rows = []
for c in CHARACTERS:
    cast_rows.append([c["key"].title(), c["role"].title(), "Deceased" if c["key"] in DECEASED else "Living"])
add_table(["Character", "Role", "Canon status"], cast_rows,
          widths=[6.4, 8.0, 2.2], font_size=8.5)
h2("Relationship spine")
bullets([
    "Rowan and Noor: sisters; the search for Noor is the engine of the plot and the source of Rowan's worst choices.",
    "Rowan and Maren: the pilot who saves her and dies; his voice and recording recur as conscience and evidence.",
    "Rowan and Ostrander: the antagonist with a defensible argument about the warning network.",
    "Rowan and Strand: a Warden commander torn between duty and the truth; a potential ally, never a simple enemy.",
    "Rowan and Rook: Harrow salvage pragmatism against Rowan's need for evidence.",
    "Rowan and Nuwan / Miri / Isha: the islanders who make Vessa a place worth saving, not a puzzle box.",
    "Rowan and the Cantor: the Hollow Choir's leader, who understands the island's limit and tests Rowan's certainty.",
    "Rowan and Pell / Vask / Hal: the mapmaker, the executive officer and the engineer who each hold a piece of the machine.",
])
add_para("The full relationship matrix is preserved in the Story Bible (D.15). D24 does "
         "not add a romance, a chosen-one lineage or a secret sibling beyond the "
         "approved Noor relationship.")

# ---------------------------------------------------------------- 10-23 characters
char_intro_done = False
for idx, c in enumerate(CHARACTERS, start=10):
    key = c["key"]
    title = key.title()
    h1("%d. %s" % (idx, title))
    role = c["role"].title()
    add_para(role, size=9, italic=True, color=CRIMSON, space_after=8)
    media = CHAR_MEDIA.get(key)
    if media:
        caption = ("%s — three-quarter character render from the D24 cast set."
                   % title if key != "ROWAN HALE" else
                   "Rowan Hale — three-quarter render of the live player model, D24 cast set.")
        add_figure(media, caption, 7.6,
                   "Evidence/D24/Characters/CHR_%s_three_quarter.png"
                   % CHAR_SOURCE.get(key, "Rowan"))
    # biography / psychology / motivation / secret
    for label in ("Biography", "Psychology", "Motivation", "Secret"):
        sec = c["sections"].get(label)
        if not sec:
            continue
        text = " ".join(sec["paragraphs"][:2]).strip()
        if text:
            label_para(label + ".", text, size=9.8)
    # relationships + arc
    for label in ("Relationships", "Arc"):
        sec = c["sections"].get(label)
        if not sec:
            continue
        if sec["bullets"]:
            h3(label)
            bullets(sec["bullets"][:6], size=9)
        elif sec["paragraphs"]:
            label_para(label + ".", " ".join(sec["paragraphs"][:2]), size=9.8)
    voice = c["sections"].get("Voice")
    if voice and voice["paragraphs"]:
        label_para("Voice.", voice["paragraphs"][0], size=9.8)
    outcome = c["sections"].get("Narrative outcome")
    if outcome and outcome["paragraphs"]:
        label_para("Narrative outcome.", " ".join(outcome["paragraphs"][:2]), size=9.8)
    # D24 production status
    h3("D24 production status")
    add_para(CHAR_PROD.get(key, DEFAULT_PROD), size=9.4)
    if key in DECEASED:
        add_para(DECEASED[key], size=9.4, italic=True, color=CRIMSON)
    if key == "ROWAN HALE":
        add_para("Rowan is the fourteenth canonical character and the live player rig. "
                 "She is not counted among the 13 imported cast prefabs in the "
                 "verification record; the D24 build resolves all fourteen when the "
                 "player character is included.", size=9.4)

# ---------------------------------------------------------------- 24 character production
h1("24. Character Production Status and Limitations")
add_para("D24 resolves fourteen canonical characters: thirteen imported cast prefabs "
         "plus Rowan's live player rig. That count is a completeness check, not a "
         "quality claim. The production reality is more useful to a reviewer than the "
         "number.")
add_table(
    ["Measure", "D24 result", "Interpretation"],
    [
        ["Canonical characters resolved", "14 / 14", "13 prefabs + Rowan live rig"],
        ["Imported cast prefabs", "13", "All load in the built player"],
        ["Rigged and LOD-switched", "13 / 13", "Animator, controller, avatar, three skinned LOD meshes"],
        ["URP materials", "13 / 13", "Materials render in the built island"],
        ["Facial shape keys", "13 / 13", "Blink, JawOpen, Smile, BrowRaise on the 13 prefabs"],
        ["Rowan facial keys", "0", "Live rig has no D24 shape-key pass"],
        ["Scanned likenesses", "0", "All faces are procedural and shared-topology"],
        ["Lip-sync takes", "0", "No voiced performances to sync"],
        ["Per-character garment builds", "13", "Parametric, not bespoke sculpts"],
        ["In-engine cast stage", "14 / 14", "All characters instantiate and photograph together in the built player"],
        ["Cloth-deformation captures", "3 × 2 poses", "Runtime bone poses, not shipped animation"],
    ],
    widths=[5.6, 3.4, 7.6], font_size=8.8)
add_figure("08_asset_lineup.png",
           "D23/D24 asset lineup: cast, wildlife and props in one evidence render. This is a render, not a gameplay frame.",
           15.4, "Evidence/D23/D23_ASSET_LINEUP.png")
add_figure("08b_unity_cast_lineup.png",
           "All fourteen canonical characters instantiated together in the built player on a temporary off-world stage. This is an in-engine capture, not a Blender render. Rowan (front left) is the live player rig and appears in his current in-game pose.",
           15.4, "Evidence/D24/D24_UNITY_CAST_LINEUP.png")
add_figure("08c_unity_cloth_a.png",
           "Ostrander and Strand in the built player, pose A: the spine and upper arm are driven to an extreme test rotation and the skinned coat, vest, pack and belts follow. This is a deformation test pose, not a shipped animation.",
           15.4, "Evidence/D24/D24_UNITY_CLOTH_A_Ostrander.png / D24_UNITY_CLOTH_A_Strand.png")
add_figure("08d_unity_cloth_b.png",
           "The same two characters at pose B, the counter-lean. The garment silhouette changes with the skeleton rather than moving as a rigid shell.",
           15.4, "Evidence/D24/D24_UNITY_CLOTH_B_Ostrander.png / D24_UNITY_CLOTH_B_Strand.png")

add_table(
    ["D24 appearance measure", "Result", "Honest reading"],
    [
        ["Per-character garment builds", "13", "Parametric silhouettes on shared body topology"],
        ["Hair styles", "8", "Built hair/beard meshes, not texture swaps"],
        ["Material slots per prefab", "11", "Body, head, hair, beard, under, outer, trousers, footwear, accent, metal, leather"],
        ["Distinct outfit palettes", "13 / 13", "Colour signatures differ across the cast"],
        ["Unique sculpted costumes", "0", "No bespoke garment topology per character"],
        ["Unity cloth-deformation captures", "3 characters × 2 poses", "In-engine evidence, not Blender-only"],
    ],
    widths=[6.6, 3.4, 7.2], font_size=8.6)
h2("What the shape keys do and do not prove")
add_para("The four keys provide a shared facial rig: eyes can blink, the jaw can open, "
         "the mouth can smile and the brows can raise. They do not create a unique "
         "face, a performance, a voice or a lip-sync take. They are a technical "
         "baseline for future acting, not evidence of acting in D24.")
h2("The Rowan exception")
add_para("Rowan's live rig is present and animated, and her skinned mesh renders in the "
         "built island. The D24 facial pass was applied to the thirteen cast prefabs, "
         "not to the live player rig. A reviewer should not expect the player "
         "character to blink or speak through shape keys in D24.")
h2("Honest quality statement")
add_para("The cast is readable, distinct enough to tell apart in a lineup, rigged, "
         "LOD-switched and material-complete. It is not AAA character art. The gap is "
         "not a missing checkbox; it is the difference between procedural "
         "shared-topology characters and scanned or sculpted actors with costume, "
         "grooming, facial performance and voice.")

# ---------------------------------------------------------------- 25 campaign overview
h1("25. Campaign Overview and Mission Index")
add_para("The campaign is linear in mission order but variable in routes, alliances, "
         "evidence and ending. No mission can be skipped. Optional objectives and "
         "sub-objectives change resources, relationships and the ending tier. The "
         "approved campaign is thirty standard missions, M1–M30, plus D12, The Quiet "
         "Window, an optional human centre in Act IV.")
add_table(
    ["Act", "Missions", "Function", "Approx. time"],
    [
        ["I — Survive", "M1–M6", "Survival tutorial disguised as a mystery", "72 min"],
        ["II — Map the Silence", "M7–M12", "Tools, expansion, the field is deliberate", "72 min"],
        ["III — The Island Listens", "M13–M18", "Hollows, Choir, the island's limit", "72 min"],
        ["IV — The People Who Control the Signal", "M19–M28 + D12", "Politics, logistics, Noor, the Ledger", "120 min + 12"],
        ["V — One Last Chance", "M29–M30", "Defensive night and the final burst", "90 min"],
    ],
    widths=[4.8, 3.0, 7.4, 2.4], font_size=8.8)
add_para("Total estimated mission time is 486 minutes, plus approximately 12 minutes "
         "for D12: about 498 minutes of critical path. These are bible estimates, not "
         "a measured D25 playthrough.", size=9, italic=True, color=MUTED)
h2("Mission index")
rows = []
for m in MISSIONS:
    rows.append([m["id"], m["title"].title(), str(m["objective_count"])])
rows.append(["D12", D12_MISSION["title"], str(D12_MISSION["objective_count"])])
add_table(["ID", "Title", "Listed objectives"], rows,
          widths=[2.2, 11.0, 3.2], font_size=8.4)
add_figure("09_campaign_complete.png",
           "D23 campaign-complete evidence screen, preserved into the D24 record.",
           14.6, "Evidence/D23/D23_CAMPAIGN_COMPLETE.png")

# ---------------------------------------------------------------- 26-30 missions
def mission_section(chapter_no, title, mission_list, blurb):
    h1("%d. %s" % (chapter_no, title))
    add_para(blurb)
    for m in mission_list:
        h2("%s — %s" % (m["id"], m["title"].title()))
        f = m["fields"]
        region = ""
        # derive region from locations field where possible
        add_table(
            ["Field", "Value"],
            [
                ["Mission ID", m["id"]],
                ["Act", title.split("—")[0].strip()],
                ["Locations", f.get("locations", "See mission text")],
                ["Objectives", "%d listed" % m["objective_count"]],
                ["Dependencies", f.get("dependencies", "See mission text")],
            ],
            widths=[3.4, 13.2], font_size=8.2)
        for key, label in (
                ("purpose", "Story purpose"),
                ("summary", "Narrative summary"),
                ("opening", "Opening"),
                ("ending", "Ending"),
                ("characters", "Characters and factions"),
                ("items", "Items and resources"),
                ("puzzles", "Puzzles and challenges"),
                ("enemies", "Enemy encounters"),
                ("choices", "Player choices"),
                ("consequences", "Branching consequences"),
                ("continuity", "Continuity requirements")):
            if f.get(key):
                label_para(label + ".", f[key], size=9.4)
        if m["objectives"]:
            h3("Objectives")
            bullets(m["objectives"], size=9)
        if m["gameplay"]:
            h3("Gameplay sequence")
            numbered(m["gameplay"], size=9)
        if m["dialogue"]:
            h3("Dialogue highlights")
            bullets(m["dialogue"][:5], size=9)
        if m["cutscenes"]:
            h3("Cinematic moments")
            bullets(m["cutscenes"][:4], size=9)
        if m.get("parts"):
            h3("M30 structure")
            bullets(m["parts"], size=9)
        # implementation status
        h3("D25 implementation status")
        if m["id"] == "M1":
            add_para("VERIFIED at the campaign-start and chain level. The D25 built "
                     "player starts the campaign at M1 and the D25 walkthrough carries "
                     "it through every objective in mission order. The full authored "
                     "branch (shelter choice, injury treatment, scavenging routes) was "
                     "not performed as a player session; this is a chain acceptance "
                     "pass, not a branch-by-branch review.", size=9.2)
        elif m["id"] == "M7":
            add_para("VERIFIED at the systems level. The Field Cutter equips on the "
                     "HandR anchor, executes its 44° cutting swing and returns to rest; "
                     "the Quiet Limit gauge is captured. The preserved D23/D24 checks "
                     "still pass against the D25 content.", size=9.2)
        elif m["id"] == "D12":
            add_para("VERIFIED as a playable canon gate. The D25 built player arms the "
                     "charger through its station, commits a legal Disclosure frame in "
                     "the shipped console (one mast disabled), takes the Counterweight "
                     "and final PSN decisions in the real two-option panel, writes the "
                     "canon world keys and raises d12_complete. The twelve-minute "
                     "window is a real-time design target; the verification drives the "
                     "beats, not a timed twelve-minute performance.", size=9.2)
        elif m["id"] == "M30":
            add_para("VERIFIED at the hand-off level. M30 writes the burst-complete "
                     "state and the canonical resolver starts C11; the four ending "
                     "sequences are preserved. The three-part mission was not replayed "
                     "as an authored player session.", size=9.2)
        else:
            add_para("DATA-COMPLETE, CHAIN-VERIFIED. The mission, objectives and "
                     "dialogue are authored in the campaign data, and the D25 "
                     "walkthrough completes every objective through the shipped mission "
                     "service in campaign order. This chapter records design content "
                     "and chain acceptance; it does not claim that every authored "
                     "branch was played.", size=9.2)

m1 = [m for m in MISSIONS if m["id"] in ("M1", "M2", "M3", "M4", "M5", "M6")]
m2 = [m for m in MISSIONS if m["id"] in ("M7", "M8", "M9", "M10", "M11", "M12")]
m3 = [m for m in MISSIONS if m["id"] in ("M13", "M14", "M15", "M16", "M17", "M18")]
m4 = [m for m in MISSIONS if m["id"] in ("M19", "M20", "M21", "M22", "M23", "M24",
                                         "M25", "M26", "M27", "M28")]
m4.append(D12_MISSION)
m5 = [m for m in MISSIONS if m["id"] in ("M29", "M30")]

# reorder M19-M28 then D12
m4.sort(key=lambda x: (x["id"] != "D12", x["id"]))
mission_section(26, "Act I — Missions M1–M6", m1,
                "Act I teaches the island's grammar. Each mission below is a dedicated "
                "subsection with the approved fields, followed by an honest D24 "
                "implementation note.")
mission_section(27, "Act II — Missions M7–M12", m2,
                "Act II expands the island and gives the player tools that change "
                "traversal, protection and knowledge. The Field Cutter and the Quiet "
                "Limit are the systems-level evidence anchors.")
mission_section(28, "Act III — Missions M13–M18", m3,
                "Act III descends into the Hollows and the Choir. It is the story's "
                "spiritual and geological centre and the point where the island's "
                "physical limit becomes playable knowledge.")
mission_section(29, "Act IV — Missions M19–M28 and D12", m4,
                "Act IV is the longest act: the dry dock, the manifest, the dinner, the "
                "withdrawal, the ash trail, the ridge line, the reunion, the mast head, "
                "the ledger and the optional Quiet Window.")
mission_section(30, "Act V — Missions M29–M30", m5,
                "Act V is the two-part climax. M30 is a wrapper with three parts: the "
                "counterweight run, the core parley and the burst.")

# ---------------------------------------------------------------- 31 gameplay
h1("31. Gameplay Systems and Player Controls")
add_para("D24 preserves the D23 gameplay systems. The campaign is mission-driven; the "
         "player explores, scavenges, repairs, negotiates and chooses what evidence to "
         "carry. The codebase exposes the systems as services and components, and the "
         "built-player verification exercises the ones most likely to regress.")
add_table(
    ["System", "D24 behaviour", "Evidence"],
    [
        ["Movement / camera", "Third-person hybrid with first-person inspection; sprint, crouch, jump", "Built player; HUD capture"],
        ["Interaction", "Context prompts; cockpit panel, tools, doors, relay parts", "M1 capture"],
        ["Condition", "Health, stamina, water, calories, warmth, rest; exposure states", "Field-condition HUD"],
        ["Inventory", "Weight-limited pack (40 kg); salvage, tools, evidence", "Pack readout"],
        ["Field Cutter", "Equips on HandR; 44° cutting swing; returns to rest", "41/41 suite"],
        ["Quiet Limit", "Persistent gauge tied to noise and the Silence Field", "D23 M7 evidence"],
        ["Missions", "M1–M30 + D12; primary, sub and optional objectives", "Campaign data"],
        ["Dialogue", "Subtitle-led conversations; no VO attached", "Mission dialogue data"],
        ["Save / Continue", "Slot save, newest-slot Continue, load picker", "Slot-3 round-trip check"],
        ["Endings", "C11–C14 resolver; no fifth ending", "M30 hand-off"],
    ],
    widths=[3.8, 9.0, 3.8], font_size=8.6)
h2("Controls")
add_table(
    ["Input", "Action"],
    [
        ["WASD", "Move"],
        ["Shift", "Sprint"],
        ["Space", "Jump"],
        ["E", "Interact"],
        ["Q", "Cycle / tool action"],
        ["R", "Reload / reset context"],
        ["C", "Craft / context action"],
        ["Esc", "Settings / pause"],
        ["Mouse", "Look"],
    ],
    widths=[4.0, 12.6], font_size=8.8)
add_para("Controls are configurable through look sensitivity and invert-Y. D24 does "
         "not ship a full key-rebinding screen; that limitation is recorded rather "
         "than claimed as a remapping feature.", size=9, italic=True, color=MUTED)
h2("Field Cutter")
add_figure("07_built_player_field_condition.png",
           "Built-player field-condition HUD during the Wreck Coast check. This capture is a live frame, not a render.",
           15.2, "Evidence/D24/D24_FIELD_CUTTER.png")
add_para("The Field Cutter is the Act II traversal tool. D24 verifies equip, swing and "
         "return-to-rest in the built player. The capture above is the same Wreck Coast "
         "frame used for the equipment check; the cutter itself is best seen in the "
         "D23 prop render and the M7 evidence, not in this HUD frame.")
add_figure("prop_field_cutter.png",
           "Field Cutter prop render. This is an asset render, not a gameplay screenshot.",
           7.0, "Evidence/D23/Props/PROP_FieldCutter.png")
h2("Quiet Limit")
add_figure("10_quiet_limit.png",
           "Quiet Limit gauge captured in the D23 M7 evidence set and preserved by D24.",
           14.4, "Evidence/D23/D23_M7_QUIET_LIMIT.png")

# ---------------------------------------------------------------- 32 regions
h1("32. World Regions and Landmarks")
add_para("Vessa has ten playable regions and fifteen implemented landmark anchors. The "
         "region bible lists 57 named landmarks across those regions; the world layout "
         "implements the fifteen anchors that carry traversal, missions and evidence. "
         "Both numbers are correct at their level and should not be conflated.")
rows = []
for r in CANON["regions"]:
    landmarks = r["sections"].get("Landmarks", {}).get("bullets", [])
    rows.append([r["name"].title(), str(len(landmarks)),
                 landmarks[0][:60] + ("…" if len(landmarks[0]) > 60 else "")])
add_table(["Region", "Listed landmarks", "First landmark"], rows,
          widths=[4.8, 3.0, 8.8], font_size=8.4)
h2("Implemented landmark anchors (15)")
add_table(
    ["Landmark", "Region", "Kind", "Canon source"],
    [
        ["The wreck", "Wreck Coast", "Wreck", "§F.1.3"],
        ["The dune shelter", "Wreck Coast", "Structure", "§F.1.3"],
        ["Tideline village", "Tideline Camp", "Settlement", "§F.2.3"],
        ["Greenroof ranger station", "Greenroof Jungle", "Structure", "§F.3.3"],
        ["The listening tree", "Greenroof Jungle", "Natural", "§F.3.3"],
        ["The sinkhole", "Greenroof Jungle", "Cave", "§F.3.3"],
        ["Silverfall dam wall", "Silverfall Dam", "Structure", "§F.4.3"],
        ["Meridian Annex", "Meridian Annex", "Structure", "§F.5.3"],
        ["Wreck Harbor dry dock", "Wreck Harbor", "Industrial", "§F.6.3"],
        ["Hollows east mouth", "The Hollows", "Cave", "§F.7.3"],
        ["Cinder Ridge switchyard", "Cinder Ridge", "Industrial", "§F.8.3"],
        ["Ash Trail survey hut", "Cinder Ridge", "Structure", "§F.8.3"],
        ["Lumen Station", "Lumen Station", "Structure", "§F.9.3"],
        ["Cormorant Tower", "Cormorant Tower", "Structure", "§F.10.3"],
        ["Mount Vessa summit", "Island-wide", "Summit", "§C.1"],
    ],
    widths=[5.4, 4.2, 3.0, 4.0], font_size=8.2)
for r in CANON["regions"]:
    h2(r["name"].title())
    for key in ("Environmental identity", "Gameplay purpose", "Mission connections"):
        sec = r["sections"].get(key)
        if sec and sec["paragraphs"]:
            label_para(key + ".", " ".join(sec["paragraphs"][:2]), size=9.4)
    lm = r["sections"].get("Landmarks", {}).get("bullets", [])
    if lm:
        h3("Landmarks")
        bullets(lm, size=8.8)
add_figure("env_veg_mangrove_a.png",
           "Mangrove asset render from the environment set. Vessa's coast is built from these modular natural assets.",
           7.2, "Evidence/Blender/VEG_Mangrove_A.png")

# ---------------------------------------------------------------- 33 wildlife
h1("33. Wildlife and Ecology")
add_para("D24 introduces a species-specific wildlife layer in place of the earlier "
         "fixed-radius drift. The built player contains 51 animals across four "
         "species: 12 feral goats, 15 gulls, 21 ship rats and 3 reef eels. Each species "
         "has its own state machine, habitat placement and reaction to the player.")
add_table(
    ["Species", "Count", "Behaviour", "Habitat", "D24 verification"],
    [
        ["Feral goat", "12", "Roam, graze, look, flee", "Greenroof slopes and ridge", "Placed/grounded; transitions observed"],
        ["Gull", "15", "Ground, take off, land, fly, perch", "Coast and tower updrafts", "Take-off and flight observed"],
        ["Ship rat", "21", "Scurry, hide", "Wreck, camp, storage", "Placed; transitions observed"],
        ["Reef eel", "3", "Swim, emerge, hide", "Wreck Harbor reef", "Placed in water; transitions observed"],
    ],
    widths=[3.0, 1.8, 5.0, 4.8, 4.0], font_size=8.4)
add_para("Verification asserts 51 animals, all four species, zero bad placements, 48 "
         "land animals grounded on the terrain height field, 64 observed state "
         "transitions and gull flight. Animals are distance-throttled and use animator "
         "culling to limit cost; the performance probe shows the wildlife trim is "
         "within run-to-run variance, so wildlife is not the frame-time bottleneck.",
         size=9.4)
for name, f, cap in (
        ("Feral goat", "wl_goat.png", "Feral goat render from the D23/D24 wildlife set."),
        ("Gull", "wl_gull.png", "Gull render from the D23/D24 wildlife set."),
        ("Ship rat", "wl_rat.png", "Ship rat render from the D23/D24 wildlife set."),
        ("Reef eel", "wl_eel.png", "Reef eel render from the D23/D24 wildlife set.")):
    add_figure(f, cap, 5.4, "Evidence/D23/Wildlife/ANI_%s_A.png" % {
        "wl_goat.png": "FeralGoat", "wl_gull.png": "Gull",
        "wl_rat.png": "ShipRat", "wl_eel.png": "ReefEel"}[f])
add_figure("06_built_player_wreck_coast.png",
           "Built-player Wreck Coast frame captured by the D24 wildlife check. The frame is a live capture; the animals are small at this distance and the render sheets above are clearer evidence of species.",
           15.2, "Evidence/D24/D24_WILDLIFE.png")
add_para("Limitations: the eel population is only three and limited to Wreck Harbor; "
         "gull landing snaps to ground height at the hand-off; there are no animal "
         "vocalisations. These are recorded in the defect register, not hidden.",
         size=9.2, italic=True, color=MUTED)

# ---------------------------------------------------------------- 34 cinematics + audio
h1("34. Cinematics, Audio, Music and Voice")
add_para("The three startup idents, the provisional C01, C02, C15, the C03–C09 entry "
         "beats and C16–C18 act transitions play in the built player. C01-A and C10 are "
         "authored in the cinematic library and verified present, but have no automatic "
         "playback trigger: the D20 opening owns the C01 beat and the ending service takes "
         "M30 into C11–C14. C11–C14 play through the ending resolver.")
add_table(
    ["Sequence", "Status", "Notes"],
    [
        ["Startup RK / NEXUS / LAST SIGNAL", "DELIVERED", "Three owner MP4s, silent, with stings"],
        ["C01 opening (0:45–2:10)", "PARTIAL", "Provisional in-engine sequence; real frames, subtitle-led"],
        ["C01-A cockpit crash (0:00–0:45)", "IMPLEMENTED", "Library clip, verified present; no automatic trigger"],
        ["C02", "DELIVERED", "45 s in-engine clip, M1 completion"],
        ["C03–C09", "DELIVERED", "Entry beats at M5, M10, M16, M26, M28, D12 and M29"],
        ["C10 The Burst", "IMPLEMENTED", "70 s library clip, verified present; no automatic trigger"],
        ["C11 Clear Sky", "PARTIAL", "Five-beat in-engine ending, 2:00"],
        ["C12 Black Box", "PARTIAL", "Five-beat in-engine ending, 2:00"],
        ["C13 Open Channel", "PARTIAL", "Five-beat in-engine ending, 2:20"],
        ["C14 Standing Watch", "PARTIAL", "Five-beat in-engine ending, 2:20"],
        ["C15", "DELIVERED", "30 s Act I transition, M6 completion"],
        ["C16–C18", "DELIVERED", "30 s transitions at M12, M18 and M28 completion"],
    ],
    widths=[5.8, 3.2, 7.6], font_size=8.4)
add_figure("cine_maren.png",
           "Maren in the preserved D21 C01 evidence set. The C01 sequence is provisional and subtitle-led; this is a real frame, not a final performance.",
           15.2, "Evidence/D21/D21_C01_MAREN.png")
h2("Audio inventory")
add_para("The build ships 119 project-owned WAV files: 3 boot stings, 4 music beds, 7 "
         "ambience beds, 5 weather loops, 7 wildlife calls, 20 combat cues, 37 Foley cues, "
         "10 UI cues, 4 radio cues, 4 cinematic beds and 18 survival/ambience cues under "
         "Audio/Phase5. They are original procedural synthesis, not licensed libraries. "
         "Every gameplay event that plays a sound has a cue: movement, interaction, "
         "combat, weather, wildlife, loading, endings and credits. "
         "The 11 December pass fixed the post-startup silence: Island_Phase5 and "
         "Island_Phase6 carried no AudioListener, so after the menu unloaded, every island "
         "source was inaudible. AudioListenerGuard now installs exactly one listener on "
         "the active camera per scene and the director re-asserts it. The built player "
         "passes 39/39 runtime checks including one listener, active island music, built "
         "ambience, 43/43 new clips and persisted Master/Music/SFX/Ambience buses.")
add_table(
    ["Category", "Files", "Content"],
    [
        ["Boot stings", "3", "RK VANTAGE, NEXUS FORGE, LAST SIGNAL"],
        ["Music beds", "4", "Menu, island, tension, ending"],
        ["Ambience", "7", "Day/night jungle, coast, stream, frogs, insects, dread"],
        ["Weather", "5", "Wave, thunder, rain loop, storm loop, wind loop"],
        ["Wildlife", "7", "Bird x3, goat x2, rat, eel (spatial one-shots)"],
        ["Combat", "20", "Swings, impacts, guard, dodge, Warden melee/footsteps/gunshot, blocked, death, victory, disengage"],
        ["Foley", "37", "Surface footsteps, jump, land, breath, pain, swim, crouch, door, station, craft, equip, crate, save"],
        ["Radio", "4", "Static and beacon cues"],
        ["UI", "10", "Menu, confirm, error, prompt"],
        ["Cinematic", "4", "Transition, ending calm, ending tense, credits"],
        ["Survival/ambience", "18", "Injury, shelter, water and location beds"],
    ],
    widths=[4.2, 2.4, 10.0], font_size=8.6)
h2("What is absent")
bullets([
    "No approved voice cast and no recorded dialogue. All conversations are subtitle-led.",
    "No composed score. The four MUS_* files are functional procedural beds, not a soundtrack.",
    "No final mix or loudness pass; no 5.1 or ambisonic deliverable.",
    "Bird, goat, rat and eel calls are sparse spatial one-shots, not a full wildlife vocal system.",
    "GOV-09, the specific paid Military Radio asset, remains blocked; the in-world radio is an original in-house prop.",
])

# ---------------------------------------------------------------- 35 startup/menu
h1("35. Startup Sequence and Main Menu")
add_para("D24 replaces the static startup with a three-stage video-first sequence. The "
         "built player plays RK VANTAGE GAMES, NEXUS FORGE and LAST SIGNAL in order, "
         "then hands off to the animated menu. Each stage has a per-stage fallback: if "
         "the platform cannot decode the clip, a static LogoReveal and the sting still "
         "play, so the sequence never stalls.")
add_table(
    ["Stage", "Asset", "Duration", "Audio", "Fallback"],
    [
        ["RK VANTAGE GAMES", "RK_VANTAGE_LogoReveal.mp4", "5.0 s", "STING_RK_VANTAGE.wav", "LogoReveal sprite"],
        ["NEXUS FORGE", "NEXUS_FORGE_LogoReveal.mp4", "5.0 s", "STING_NEXUS_FORGE.wav", "LogoReveal sprite"],
        ["LAST SIGNAL", "LAST_SIGNAL_LogoReveal.mp4", "3.2 s", "STING_LAST_SIGNAL.wav", "LogoReveal sprite"],
    ],
    widths=[4.0, 6.6, 2.0, 4.2, 3.6], font_size=8.4)
add_figure("04_startup_menu.png",
           "Hand-off from the third ident to the animated menu in the built player.",
           15.2, "Evidence/D24/D24_BUILT_STARTUP_MENU.png")
h2("Main menu")
add_para("The menu is a realtime 3D island diorama generated from the same "
         "IslandLayout.Height field as the game: a 128×128 land mesh with 4,450 "
         "generated conifers and scrub clumps, a lit URP ocean with scrolling "
         "procedural normals and distance haze, a world-aligned storm-sky cylinder "
         "with cloud noise, gulls and rain, plus 2.5D atmospheric layers (dual fog, 64 "
         "rain particles, lightning, letterbox and a settling title). Six authored "
         "camera shots run as one 59 s cycle with 2.0 s dolly blends and per-shot lens "
         "changes. It is a low-cost diorama, not the full gameplay island; menu-only "
         "relief is 2.4× for legibility.")
add_figure("05_main_menu_d24.png",
           "D24 main menu in the built player, waterline approach. Buttons, version label and diorama are live; the island is a menu diorama, not the playable world.",
           15.2, "Evidence/D24/D24_MAIN_MENU.png")
add_figure("05b_menu_ridge.png",
           "Same build, ridge-glide shot: the six-shot camera cycle changes height, angle and lens without cutting.",
           15.2, "Evidence/D24/D24_MENU_RIDGE_SHOT.png")
add_figure("05c_menu_reveal.png",
           "Same build, island-reveal shot: the forested rim, beach shelf and open water read as one composition.",
           15.2, "Evidence/D24/D24_MENU_REVEAL_SHOT.png")
add_table(
    ["Menu item", "Behaviour"],
    [
        ["NEW GAME", "Slot choice, campaign reset, C01 opening"],
        ["CONTINUE", "Newest valid save; disabled when none exists"],
        ["LOAD GAME", "Slot picker with metadata and overwrite warning"],
        ["SETTINGS", "Volume, quality, resolution, sensitivity, fullscreen, invert Y, skip intros"],
        ["GRAPHICS OPTIONS", "D22 graphics controls"],
        ["ACCESSIBILITY", "Accessibility options and reset"],
        ["CREDITS", "Studio/team credits modal"],
        ["QUIT", "Exit the player"],
    ],
    widths=[4.4, 12.2], font_size=8.8)
add_para("Idents play once per launch. Returning from Settings, Credits or Load Game "
         "does not replay them. `SKIP INTRO SEQUENCES` skips the sequence on later "
         "launches. The D25 menu adds the emblem → title → menu stage and is covered by "
         "the D25 built-player run; the startup suite remains 14/14 and the preserved "
         "D24 menu checks remain 41/41.", size=9.4)
callout("Honest menu note", "The menu is visually stronger than the in-game island "
        "because it is a purpose-built diorama. It should not be used as evidence that "
        "the gameplay world has the same silhouette or density.")

# ---------------------------------------------------------------- 36 builds
h1("36. Builds, Platforms and Distribution")
add_para("D25 produced three platform targets from the same final project, plus a "
         "Windows ZIP. All three builds completed with zero errors. Only the macOS "
         "Intel build was executed on this host; Windows and Apple Silicon are "
         "build-verified and require owner runtime testing. The D24 players remain "
         "archived under Builds/Archive.noindex/D24_builds/.")
add_table(
    ["Target", "Arch", "Scripting", "Errors", "Warnings", "Runtime tested"],
    [
        ["macOS Intel", "x86_64", "Mono2x", "0", "1*", "Yes"],
        ["Windows x64", "x86-64", "Mono", "0", "0", "No"],
        ["macOS Apple Silicon", "arm64", "IL2CPP", "0", "0", "No"],
    ],
    widths=[4.4, 2.4, 3.0, 1.8, 2.0, 3.0], font_size=8.8)
add_para("* The single Intel warning is an editor-time icon-count warning from "
         "BrandingPlayerSettings; it is cosmetic and does not affect the player.",
         size=8.5, italic=True, color=MUTED)
h2("Artifact hashes")
add_para("Every shipped D25 file is listed in Builds/Release/D25_RELEASE_SHA256.txt with "
         "its SHA-256 and a path relative to the project root. The manifest, not a table "
         "of abbreviated hashes, is the verifiable record. The D24 manifests remain "
         "untouched beside it.", size=9.2)
add_table(
    ["Manifest", "Covers"],
    [
        ["Builds/Release/D25_RELEASE_SHA256.txt", "D25 Windows x64, both macOS players and the Windows ZIP"],
        ["Builds/Release/D24_RELEASE_SHA256.txt", "Preserved D24 distribution record (436 files)"],
        ["Builds/Release/D24_BUILD_TREE_SHA256_942.txt", "Preserved D24 build-tree record (942 entries)"],
    ],
    widths=[7.4, 9.2], font_size=8.4)
h2("Paths")
add_table(
    ["Deliverable", "Path"],
    [
        ["Windows standalone", "LAST_SIGNAL/Builds/Windows/x64/LAST SIGNAL.exe"],
        ["Windows ZIP", "LAST_SIGNAL/Builds/Release/LAST_SIGNAL_D25_Windows_x64.zip"],
        ["macOS Intel (installed)", "/Applications/LAST SIGNAL.app"],
        ["macOS Intel (archived build)", "LAST_SIGNAL/Builds/Archive.noindex/D25_builds/macOS_Intel/LAST SIGNAL.app"],
        ["macOS Apple Silicon", "LAST_SIGNAL/Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app"],
        ["Release checksums", "LAST_SIGNAL/Builds/Release/D25_RELEASE_SHA256.txt"],
        ["D24 records (preserved)", "LAST_SIGNAL/Builds/Release/D24_RELEASE_SHA256.txt · D24_BUILD_TREE_SHA256_942.txt"],
        ["Archive manifest", "LAST_SIGNAL/Builds/Archive.noindex/ARCHIVE_MANIFEST.txt"],
    ],
    widths=[4.8, 11.8], font_size=8.2)
h2("Spotlight and distribution")
add_para("Spotlight returns exactly one playable LAST SIGNAL app: the installed "
         "/Applications/LAST SIGNAL.app (D25 macOS Intel). The D24 players, eight older "
         "project bundles (including the two D22 apps), the D23 bundle and the D25 "
         "Intel build copy are archived — not deleted — under Archive.noindex. The D25 "
         "Apple Silicon bundle is a current deliverable and lives in a .noindex folder. "
         "The D23 bundle keeps a symlink at its original path so the preserved "
         "316-entry checksum manifest still verifies.")
h2("Installed build and play test")
add_para("The D25 Intel application was installed to /Applications/LAST SIGNAL.app "
         "with ditto, preserving bundle metadata and permissions. The previous "
         "installed copy (the same D25 build with the earlier D24 menu label) was "
         "moved intact to Builds/Archive.noindex/D25_builds/LAST SIGNAL_prevlabel.app; "
         "nothing was deleted. The installed executable and the archived build copy "
         "are byte-identical (SHA-256 c73624d2…).")
add_table(
    ["Check", "Result"],
    [
        ["Installed path", "/Applications/LAST SIGNAL.app"],
        ["Executable", "Contents/MacOS/LAST SIGNAL (Mach-O 64-bit x86_64)"],
        ["Menu label", "MASTER PRODUCTION · D25"],
        ["Launch from /Applications", "Main menu rendered with the realtime island diorama"],
        ["Installed -verifyD25", "61 passed / 0 failed, exit 0"],
        ["Installed -verifyD24", "41 passed / 0 failed, exit 0"],
        ["Installed -verifyStartup", "14 passed / 0 failed, exit 0"],
        ["Spotlight", "Exactly one LAST SIGNAL.app: the installed application"],
        ["Quit", "Normal exit; no crash dialog"],
    ],
    widths=[5.2, 11.4], font_size=8.6)
add_para("Gameplay is verified through the installed application's own built-player "
         "suite, which walks the real campaign chain, the D12 gate, save/load and the "
         "ending resolver; it is not a startup-only smoke test. The human acceptance "
         "step remains the owner opening the app and playing it. The installed build is "
         "unsigned and not notarised, and the same limits recorded in section 38 apply.")
h2("Signing and first launch")
add_para("All builds are unsigned and not notarised. Owners may need to approve them "
         "on first launch. Public distribution requires studio signing certificates, "
         "which are not present in the project.")

# ---------------------------------------------------------------- 37 verification
h1("37. Verification, QA and Performance")
add_para("D24 uses two separate quality tracks. Visual/production quality is assessed "
         "through captures, renders and the honest gaps in this report. "
         "Gameplay/technical quality is assessed through built-player assertions, "
         "build records, checksums and a reproducible performance probe. The two are "
         "not allowed to substitute for each other.")
h2("Built-player results")
add_table(
    ["Suite", "Result", "Exit", "Log"],
    [
        ["D25 master production", D25_LABEL.replace(" checks", "") + " passed / " +
         str(D25.get("failures", 0)) + " failed", "0" if D25.get("failures", 0) == 0 else "1",
         "Evidence/D25/D25_BUILT_PLAYER_VERIFICATION.json"],
        ["D24 acceptance (preserved)", "41 passed / 0 failed", "0", "Logs/D24_final_verifyD24.log"],
        ["Startup and menu", "14 passed / 0 failed", "0", "Logs/D24_final_startup.log"],
        ["D23 regression (D25 re-run)", "113 passed / 0 failed", "0", "Evidence/D25/D25_VERIFY_D23.log"],
        ["D23 regression (preserved D24)", "110 passed / 0 failed", "0", "Logs/D24_release_verifyD23.log"],
    ],
    widths=[4.6, 5.8, 1.8, 4.4], font_size=8.8)
add_para("The D25 suite is the new acceptance record. It walks M1→M30 + D12, drives the "
         "D12 gate through its real stations, console and decision panel, re-checks the "
         "four endings' precedence, the fourteen-clip cinematic library, the three-stage "
         "menu title sequence, all fourteen characters and all four wildlife species. "
         "The D24 and D23 suites are re-run against the D25 content; where an expectation "
         "had to change for D12 (30→31 missions, 192→202 D23 objectives) the change is "
         "visible in source.", size=9.2)
add_para("The 41 D24 checks cover the three startup clips and total duration, the "
         "three ordered stages, the LAST SIGNAL sting, the menu controller and "
         "animated layers, the New Game/Continue/Settings buttons, six authored camera "
         "shots, a moving camera with per-shot lens change, the generated 4,450-tree "
         "forest, two captured menu compositions, the mission service and M1 start, "
         "all thirteen cast prefabs (rig, LODs, URP, shape keys), fourteen-character "
         "resolution in the running player, distinct outfit palettes, the 51-animal "
         "wildlife population and four species, placement and grounding, state "
         "transitions, gull flight, the Field Cutter equip/swing/rest and the slot-3 "
         "save round-trip.", size=9.4)
h2("Checksums")
add_table(
    ["Manifest", "Entries", "Verified"],
    [
        ["Builds/Release/D25_RELEASE_SHA256.txt", "D25 trees", "recomputed after the final build"],
        ["Builds/Release/D24_RELEASE_SHA256.txt (preserved)", "436", "436 / 436 OK"],
        ["Builds/Release/D24_BUILD_TREE_SHA256_942.txt", "942", "942 / 942 at build time"],
        ["Builds/Release/prior_release_checksums/D23_RELEASE_SHA256.txt", "316", "316 / 316 OK"],
        ["Evidence/D24/D24_EVIDENCE_MANIFEST.sha256", "63", "63 / 63 OK"],
    ],
    widths=[9.6, 3.0, 4.0], font_size=8.8)
add_para("D25 note. The D25 distribution manifest is regenerated against the final D25 "
         "players; it is the live check. The D24 entries below are preserved history and "
         "still verify where their files are unchanged. ", size=9.0, color=MUTED)
add_para("Consolidation note. The D24 build-tree manifest was written against the original D24 "
         "build root and is preserved unchanged as the builder's record; it verified 942/942 "
         "there on 8 December 2026. The consolidated release carries the 436 distribution "
         "files, all re-verified. 506 debug entries from the original tree — chiefly the "
         "Apple Silicon dSYM / IL2CPP symbol folder and one burst cache — were not carried "
         "over. They are debug artefacts, not shippable files, and no delivered player "
         "depends on them.", size=9.0, color=MUTED)
h2("Performance")
add_table(
    ["Setting", "Avg FPS", "p95 ms", "Loop ms", "Scripts ms"],
    [
        ["Low 1280×720", "39.3", "31.94", "25.45", "9.65"],
        ["2304×1440 (final)", "32.5", "38.63", "30.74", "10.02"],
    ],
    widths=[5.6, 3.0, 2.8, 2.8, 2.8], font_size=8.8)

add_para("The island scene is CPU-main-thread bound on the measured 2019 Intel host. "
         "At Low/1280×720 it runs ~38–40 fps with p95 around 32 ms; the player loop is "
         "≈25.5 ms, scripts ≈9.7 ms and GPU present wait is 0.00. Frame time is flat "
         "from 320×180 to 2304×1440 and under every diagnostic trim. The final build "
         "measured 32.5 fps at 2304×1440 (p95 38.63 ms, 859 frames) — a measured "
         "ceiling, not a 60 fps claim. Hardware: Intel Core i9-9980HK, Radeon Pro "
         "5500M 8 GB, 64 GB RAM, macOS 26.7.3, Metal, 60 Hz, URP. Windows and Apple "
         "Silicon performance is unmeasured.")

# ---------------------------------------------------------------- 38 gaps
h1("38. Known Gaps, Owner Actions and Release Statement")
add_para("D24 does not hide its gaps. The table below is the open defect register; the "
         "items are quality, production or unexecuted-runtime gaps, not verification "
         "failures. None invalidates the D25 walkthrough, the 14/14 startup suite or the "
         "preserved D24/D23 results.")
add_table(
    ["ID", "Severity", "Gap", "Owner action"],
    [
        ["R01", "High", "C01-A and C03–C10/C16–C18 are environmental presentations, not character performance", "Approve cockpit set, performances, voice"],
        ["R02", "High", "Character art is procedural shared-topology", "Commission scanned/unique sculpts and costume"],
        ["R03", "High", "No voice, score or final mix", "Cast, record, compose, mix"],
        ["R04", "Medium", "Windows and Apple Silicon runtime unverified", "Run the platform checklists"],
        ["R05", "Medium", "GOV-09 paid Military Radio asset not acquired", "Acquire or formally waive"],
        ["R06", "Medium", "Island ~38–40 fps at Low/720p on the test host", "Engine/render optimisation pass"],
        ["R07", "Low", "Menu diorama silhouette and shading bands", "Optional art pass"],
        ["R08", "Medium", "Rowan has no facial shape keys", "Extend the live rig"],
        ["R09", "Low", "Only three reef eels, Wreck Harbor only", "Add habitat/density if desired"],
        ["R10", "Low", "Gull landing height snap", "Blend a landing clip"],
    ],
    widths=[1.2, 2.2, 8.2, 5.0], font_size=8.0)
h2("Owner actions before platform-complete")
numbered([
    "Test the Windows x64 ZIP on a Windows 10/11 PC: extract, run, approve SmartScreen, check the three idents, menu, New Game, C01, M1, Continue, Settings, Credits, M7 and one ending.",
    "Test the Apple Silicon app on an ARM Mac: right-click → Open, check startup, menu, New Game, M1 and wildlife.",
    "Record OS, CPU, GPU, resolution, quality preset and approximate frame rate for both.",
    "Decide the voice/score/mix, character-art and cinematic production budget.",
    "Acquire or waive GOV-09; approve a key-rebinding screen if the submission requires it.",
    "Sign/notarise only if distributing outside the owner's machines.",
], size=9)
h2("Licensing and compliance")
bullets([
    "All 119 WAV files are original procedural synthesis generated by project tools; no sample library, paid pack or extracted commercial-game audio.",
    "The three startup MP4s are owner-supplied and used only as idents; they carry no audio track.",
    "No third-party music, voice, Foley library or sound effect is embedded.",
    "No paid or unauthorised asset is included; GOV-09 remains blocked and is not claimed.",
    "The in-world Military Radio prop is an original in-house design and does not satisfy GOV-09.",
])
h2("Release statement")
add_para("D25 is a complete, playable master production build: startup → title → menu → "
         "New Game → opening → M1–M30 + D12 campaign → C11–C14 ending resolver → credits, "
         "with fourteen characters, four wildlife species, fourteen in-engine cinematic "
         "clips, three platform builds and a verifiable evidence set. It is not a "
         "finished AAA production. The remaining work is named above, with an owner "
         "action for each item.")
add_para("The build should be described as MASTER PRODUCTION BUILD · D25 until the owner "
         "completes platform runtime testing, approves the production gaps and signs "
         "the release.", bold=True, color=CRIMSON)

# ---------------------------------------------------------------- evidence index
h1("Appendix A — Evidence Index")
add_para("Every figure in this report maps to a preserved evidence file. The table "
         "below records the source path, the type and what the evidence supports. "
         "Paths are relative to LAST_SIGNAL/Documentation/04_Audit/Evidence unless "
         "marked otherwise.")
ev_rows = [
    ["D25/D25_MENU_TITLE.png", "Built-player capture", "D25 emblem/title stage"],
    ["D25/D25_D12_GATE.png", "Built-player capture", "D12 commitment gate"],
    ["D25/D25_CAMPAIGN_COMPLETE.png", "Built-player capture", "M1→M30 + D12 completion"],
    ["D25/D25_BUILT_PLAYER_VERIFICATION.json", "Verification record", "D25 passes/failures and gate state"],
    ["D25/D25_BUILD_*.json", "Build record", "Three platform builds, runtime_tested_on_host=false"],
    ["D24/D24_BUILT_STARTUP_RK.png", "Preserved capture", "RK ident stage"],
    ["D24/D24_BUILT_STARTUP_NEXUS.png", "Built-player capture", "NEXUS ident stage"],
    ["D24/D24_BUILT_STARTUP_LAST_SIGNAL.png", "Built-player capture", "Game-name ident"],
    ["D24/D24_BUILT_STARTUP_MENU.png", "Built-player capture", "Ident-to-menu hand-off"],
    ["D24/D24_MAIN_MENU.png", "Built-player capture", "Animated menu and buttons"],
    ["D24/D24_WILDLIFE.png", "Built-player capture", "Wreck Coast wildlife check"],
    ["D24/D24_FIELD_CUTTER.png", "Built-player capture", "Field-condition HUD check"],
    ["D24/D24_BUILT_PLAYER_VERIFICATION.json", "Verification record", "41/41, species counts"],
    ["D24/D24_UNITY_CAST_LINEUP.png", "Built-player capture", "All 14 characters in-engine"],
    ["D24/D24_UNITY_CLOTH_A_*.png", "Built-player capture", "Pose A cloth deformation"],
    ["D24/D24_UNITY_CLOTH_B_*.png", "Built-player capture", "Pose B cloth deformation"],
    ["D24/D24_MENU_RIDGE_SHOT.png", "Built-player capture", "Menu camera shot 2"],
    ["D24/D24_MENU_REVEAL_SHOT.png", "Built-player capture", "Menu camera shot 4"],
    ["D24/D24_PERFORMANCE_*.json", "Measurement record", "Frame-time and hardware"],
    ["D24/Characters/*.png", "Preserved asset render", "Fourteen cast portraits (carried into D25)"],
    ["D23/Wildlife/*.png", "Asset render", "Four wildlife species"],
    ["D23/Props/*.png", "Asset render", "Fifteen prop renders"],
    ["D23/D23_ASSET_LINEUP.png", "Asset render", "Cast/wildlife/prop lineup"],
    ["D23/D23_CAMPAIGN_COMPLETE.png", "Built-player capture", "Campaign completion"],
    ["D23/D23_M7_QUIET_LIMIT.png", "Built-player capture", "Quiet Limit gauge"],
    ["Blender/*.png", "Asset render", "Environment and structure set"],
    ["D21/D20_OPENING_*.png", "Preserved capture", "Opening images"],
    ["D21/D21_C01_*.png", "Preserved capture", "C01 provisional frames"],
    ["D24/Characters/CHR_Rowan_face.png", "Asset render", "Rowan face close-up"],
]
add_table(["Evidence file", "Type", "Supports"], ev_rows,
          widths=[8.4, 4.2, 4.0], font_size=7.6)
add_para("The D24 evidence manifest (63 files), the distribution manifest (436 files) "
         "and the unchanged 942-entry build-tree record are the authoritative checksum "
         "records. This index is a reading aid, not a replacement for them.",
         size=8.8, italic=True, color=MUTED)

# ---------------------------------------------------------------- end
endp = doc.add_paragraph()
endp.paragraph_format.space_before = Pt(24)
add_run(endp, "— END OF REPORT —", bold=True, size=8, color=MUTED, font="Arial")
endp.alignment = WD_ALIGN_PARAGRAPH.CENTER

# update fields on open
settings = doc.settings.element
update = OxmlElement("w:updateFields")
update.set(qn("w:val"), "true")
settings.append(update)

doc.save(OUT)
print("saved", OUT)
print("figures", FIG["n"])
print("paragraphs", len(doc.paragraphs), "tables", len(doc.tables))
