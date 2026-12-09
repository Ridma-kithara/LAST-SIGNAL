#!/usr/bin/env python3
"""
LAST SIGNAL documentation build.

Markdown -> DOCX (python-docx) and Markdown -> HTML -> PDF (Chrome headless + PyMuPDF footer).
No external converters required.
"""

import os
import re
import subprocess
import sys
import html as html_mod

import markdown
import docx
from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_BREAK
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.section import WD_SECTION
from docx.oxml.ns import qn
from docx.oxml import OxmlElement

CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
BUILD = os.path.dirname(os.path.abspath(__file__))

BODY_FONT = "Georgia"
HEAD_FONT = "Arial"
MONO_FONT = "Consolas"
INK = RGBColor(0x1A, 0x1A, 0x1A)
ACCENT = RGBColor(0x0B, 0x3D, 0x4A)
MUTED = RGBColor(0x55, 0x5F, 0x66)


# ----------------------------------------------------------------------------
# inline markdown -> runs
# ----------------------------------------------------------------------------

INLINE_RE = re.compile(r"(\*\*.+?\*\*|`[^`]+`|\*[^*\n]+?\*)")


def add_runs(par, text, base_bold=False, base_italic=False, size=None, color=None, font=None):
    for token in INLINE_RE.split(text):
        if not token:
            continue
        bold = base_bold
        italic = base_italic
        mono = False
        if token.startswith("**") and token.endswith("**") and len(token) > 4:
            token = token[2:-2]
            bold = True
        elif token.startswith("`") and token.endswith("`") and len(token) > 2:
            token = token[1:-1]
            mono = True
        elif token.startswith("*") and token.endswith("*") and len(token) > 2:
            token = token[1:-1]
            italic = True
        run = par.add_run(token)
        run.bold = bold
        run.italic = italic
        if mono:
            run.font.name = MONO_FONT
            run.font.size = Pt((size or 10) - 1)
        else:
            if font:
                run.font.name = font
            if size:
                run.font.size = Pt(size)
        if color is not None:
            run.font.color.rgb = color


# ----------------------------------------------------------------------------
# docx helpers
# ----------------------------------------------------------------------------

def shade(cell, hex_fill):
    tcPr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:val"), "clear")
    shd.set(qn("w:color"), "auto")
    shd.set(qn("w:fill"), hex_fill)
    tcPr.append(shd)


def cell_margins(table, top=30, bottom=30, left=60, right=60):
    tblPr = table._tbl.tblPr
    mar = OxmlElement("w:tblCellMar")
    for tag, val in (("top", top), ("left", left), ("bottom", bottom), ("right", right)):
        el = OxmlElement(f"w:{tag}")
        el.set(qn("w:w"), str(val))
        el.set(qn("w:type"), "dxa")
        mar.append(el)
    tblPr.append(mar)


def bottom_border(par, color="B8C4C9", size=6):
    pPr = par._p.get_or_add_pPr()
    pbdr = OxmlElement("w:pBdr")
    bottom = OxmlElement("w:bottom")
    bottom.set(qn("w:val"), "single")
    bottom.set(qn("w:sz"), str(size))
    bottom.set(qn("w:space"), "4")
    bottom.set(qn("w:color"), color)
    pbdr.append(bottom)
    pPr.append(pbdr)


def add_field(par, instr):
    run = par.add_run()
    fld_begin = OxmlElement("w:fldChar")
    fld_begin.set(qn("w:fldCharType"), "begin")
    run._r.append(fld_begin)
    run2 = par.add_run()
    instr_el = OxmlElement("w:instrText")
    instr_el.set(qn("xml:space"), "preserve")
    instr_el.text = instr
    run2._r.append(instr_el)
    run3 = par.add_run()
    fld_sep = OxmlElement("w:fldChar")
    fld_sep.set(qn("w:fldCharType"), "separate")
    run3._r.append(fld_sep)
    run4 = par.add_run("1")
    run5 = par.add_run()
    fld_end = OxmlElement("w:fldChar")
    fld_end.set(qn("w:fldCharType"), "end")
    run5._r.append(fld_end)
    for r in (run, run2, run3, run4, run5):
        r.font.size = Pt(7.5)
        r.font.name = HEAD_FONT
        r.font.color.rgb = MUTED


def setup_document(title, subtitle):
    doc = Document()
    sec = doc.sections[0]
    sec.page_width = Cm(21.0)
    sec.page_height = Cm(29.7)
    sec.top_margin = Cm(2.0)
    sec.bottom_margin = Cm(2.0)
    sec.left_margin = Cm(2.1)
    sec.right_margin = Cm(2.1)

    styles = doc.styles
    normal = styles["Normal"]
    normal.font.name = BODY_FONT
    normal.font.size = Pt(10)
    normal.font.color.rgb = INK
    pf = normal.paragraph_format
    pf.space_after = Pt(5)
    pf.line_spacing = 1.14

    for name, size, color, before, after, italic in (
        ("Heading 1", 21, ACCENT, 0, 14, False),
        ("Heading 2", 14.5, ACCENT, 14, 6, False),
        ("Heading 3", 11.5, INK, 11, 4, False),
        ("Heading 4", 10.2, INK, 9, 3, True),
    ):
        st = styles[name]
        st.font.name = HEAD_FONT
        st.font.size = Pt(size)
        st.font.bold = True
        st.font.italic = italic
        st.font.color.rgb = color
        st.paragraph_format.space_before = Pt(before)
        st.paragraph_format.space_after = Pt(after)
        st.paragraph_format.keep_with_next = True
        st.paragraph_format.line_spacing = 1.05

    for name in ("List Bullet", "List Number"):
        st = styles[name]
        st.font.name = BODY_FONT
        st.font.size = Pt(10)
        st.paragraph_format.space_after = Pt(2)

    # footer
    footer = sec.footer
    fp = footer.paragraphs[0]
    fp.text = ""
    fp.alignment = WD_ALIGN_PARAGRAPH.LEFT
    r = fp.add_run(f"{title}   ·   {subtitle}   ·   ")
    r.font.size = Pt(7.5)
    r.font.name = HEAD_FONT
    r.font.color.rgb = MUTED
    add_field(fp, "PAGE")
    r2 = fp.add_run(" of ")
    r2.font.size = Pt(7.5)
    r2.font.name = HEAD_FONT
    r2.font.color.rgb = MUTED
    add_field(fp, "NUMPAGES")
    return doc


def add_table(doc, rows, available_cm):
    if not rows:
        return
    ncols = max(len(r) for r in rows)
    rows = [r + [""] * (ncols - len(r)) for r in rows]
    table = doc.add_table(rows=len(rows), cols=ncols)
    table.style = "Table Grid"
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = True
    cell_margins(table)

    # column widths: weight by max text length, clamped
    weights = []
    for c in range(ncols):
        longest = max(len(re.sub(r"[*`]", "", rows[r][c])) for r in range(len(rows)))
        weights.append(max(6, min(longest, 60)))
    total = sum(weights)
    widths = [available_cm * w / total for w in weights]

    for r_i, row in enumerate(rows):
        tr = table.rows[r_i]
        tr.height = None
        for c_i, text in enumerate(row):
            cell = tr.cells[c_i]
            cell.width = Cm(widths[c_i])
            cell.text = ""
            p = cell.paragraphs[0]
            p.paragraph_format.space_before = Pt(1)
            p.paragraph_format.space_after = Pt(1)
            p.paragraph_format.line_spacing = 1.0
            if r_i == 0:
                add_runs(p, text, base_bold=True, size=8, color=RGBColor(0xFF, 0xFF, 0xFF), font=HEAD_FONT)
                shade(cell, "0B3D4A")
            else:
                add_runs(p, text, size=8, font=BODY_FONT)
        if r_i == 0:
            tr.cells[0].paragraphs[0].paragraph_format.keep_with_next = True

    # repeat header row
    trPr = table.rows[0]._tr.get_or_add_trPr()
    tblHeader = OxmlElement("w:tblHeader")
    tblHeader.set(qn("w:val"), "true")
    trPr.append(tblHeader)
    return table


# ----------------------------------------------------------------------------
# markdown -> docx
# ----------------------------------------------------------------------------

def md_to_docx(md_text, out_path, title, subtitle):
    doc = setup_document(title, subtitle)
    available_cm = 21.0 - 2.1 - 2.1

    lines = md_text.split("\n")
    i = 0
    first_h1 = True
    in_code = False
    code_buf = []
    para_buf = []

    def flush_para():
        nonlocal para_buf
        if para_buf:
            text = " ".join(para_buf).strip()
            para_buf = []
            if not text:
                return
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.LEFT
            add_runs(p, text)

    while i < len(lines):
        line = lines[i]
        stripped = line.strip()

        if in_code:
            if stripped.startswith("```"):
                in_code = False
                p = doc.add_paragraph()
                p.paragraph_format.left_indent = Cm(0.4)
                p.paragraph_format.space_before = Pt(4)
                p.paragraph_format.space_after = Pt(6)
                r = p.add_run("\n".join(code_buf))
                r.font.name = MONO_FONT
                r.font.size = Pt(8)
                code_buf = []
            else:
                code_buf.append(line)
            i += 1
            continue

        if stripped.startswith("```"):
            flush_para()
            in_code = True
            code_buf = []
            i += 1
            continue

        # page break marker
        if stripped == "<<<PAGEBREAK>>>":
            flush_para()
            doc.add_page_break()
            i += 1
            continue

        if not stripped:
            flush_para()
            i += 1
            continue

        # table block
        if stripped.startswith("|"):
            flush_para()
            block = []
            while i < len(lines) and lines[i].strip().startswith("|"):
                block.append(lines[i].strip())
                i += 1
            rows = []
            for b in block:
                cells = [c.strip() for c in b.strip("|").split("|")]
                if all(re.fullmatch(r":?-{2,}:?", c) for c in cells if c):
                    continue
                rows.append(cells)
            if rows:
                add_table(doc, rows, available_cm)
                doc.add_paragraph().paragraph_format.space_after = Pt(2)
            continue

        m = re.match(r"^(#{1,4})\s+(.*)$", stripped)
        if m:
            flush_para()
            level = len(m.group(1))
            text = m.group(2).strip()
            if level == 1:
                if not first_h1:
                    doc.add_page_break()
                first_h1 = False
                p = doc.add_paragraph()
                p.style = doc.styles["Heading 1"]
                add_runs(p, text, base_bold=True, size=21, color=ACCENT, font=HEAD_FONT)
                bottom_border(p, "0B3D4A", 8)
            else:
                p = doc.add_paragraph(style=f"Heading {level}")
                size = {2: 14.5, 3: 11.5, 4: 10.2}[level]
                color = ACCENT if level == 2 else INK
                add_runs(p, text, base_bold=True, size=size, color=color,
                         font=HEAD_FONT, base_italic=(level == 4))
            i += 1
            continue

        if re.fullmatch(r"-{3,}|\*{3,}|_{3,}", stripped):
            flush_para()
            p = doc.add_paragraph()
            p.paragraph_format.space_before = Pt(2)
            p.paragraph_format.space_after = Pt(6)
            bottom_border(p)
            i += 1
            continue

        if stripped.startswith("> "):
            flush_para()
            p = doc.add_paragraph()
            p.paragraph_format.left_indent = Cm(0.7)
            p.paragraph_format.right_indent = Cm(0.5)
            add_runs(p, stripped[2:], base_italic=True, color=MUTED)
            i += 1
            continue

        m = re.match(r"^[-*+]\s+(.*)$", stripped)
        if m:
            flush_para()
            p = doc.add_paragraph(style="List Bullet")
            add_runs(p, m.group(1))
            i += 1
            continue

        m = re.match(r"^(\d+)[.)]\s+(.*)$", stripped)
        if m:
            flush_para()
            p = doc.add_paragraph(style="List Number")
            add_runs(p, m.group(2))
            i += 1
            continue

        # continuation of paragraph
        para_buf.append(stripped)
        i += 1

    flush_para()
    if in_code and code_buf:
        p = doc.add_paragraph()
        r = p.add_run("\n".join(code_buf))
        r.font.name = MONO_FONT
        r.font.size = Pt(8)

    doc.core_properties.title = title
    doc.core_properties.subject = subtitle
    doc.core_properties.author = "NEXUS FORGE"
    doc.core_properties.comments = "LAST SIGNAL documentation set, GAMORA 2026"
    doc.save(out_path)
    return out_path


# ----------------------------------------------------------------------------
# markdown -> html -> pdf
# ----------------------------------------------------------------------------

CSS = """
@page { size: A4; margin: 17mm 16mm 18mm 16mm; }
* { box-sizing: border-box; }
html { -webkit-print-color-adjust: exact; print-color-adjust: exact; }
body {
  font-family: Georgia, "Times New Roman", serif;
  font-size: 9.6pt; line-height: 1.38; color: #1a1a1a; margin: 0;
  hyphens: auto;
}
h1, h2, h3, h4 { font-family: Arial, Helvetica, sans-serif; color: #0b3d4a; page-break-after: avoid; }
h1 { font-size: 19pt; margin: 0 0 10pt 0; padding-bottom: 5pt; border-bottom: 1.6pt solid #0b3d4a; page-break-before: always; }
h1:first-of-type { page-break-before: avoid; }
h2 { font-size: 13pt; margin: 14pt 0 5pt 0; }
h3 { font-size: 10.6pt; margin: 11pt 0 4pt 0; color: #1a1a1a; }
h4 { font-size: 9.8pt; margin: 9pt 0 3pt 0; font-style: italic; color: #1a1a1a; }
p { margin: 0 0 5pt 0; orphans: 3; widows: 3; }
ul, ol { margin: 0 0 6pt 0; padding-left: 16pt; }
li { margin: 0 0 2pt 0; }
hr { border: 0; border-top: 0.6pt solid #b8c4c9; margin: 7pt 0 9pt 0; }
blockquote { margin: 6pt 0 8pt 0; padding: 4pt 9pt; border-left: 2.4pt solid #0b3d4a; color: #555f66; font-style: italic; background: #f4f7f8; }
code { font-family: "SF Mono", Consolas, monospace; font-size: 8.3pt; background: #f2f4f5; padding: 0 1.5pt; }
pre { background: #f2f4f5; padding: 6pt 8pt; overflow-wrap: break-word; white-space: pre-wrap; font-size: 8pt; page-break-inside: avoid; }
pre code { background: none; padding: 0; }
table { width: 100%; border-collapse: collapse; margin: 4pt 0 9pt 0; font-size: 7.5pt; table-layout: auto; }
thead { display: table-header-group; }
tr { page-break-inside: avoid; }
th, td { border: 0.5pt solid #9fb0b6; padding: 2.2pt 3pt; vertical-align: top; text-align: left; overflow-wrap: anywhere; word-break: break-word; }
th { background: #0b3d4a; color: #ffffff; font-family: Arial, Helvetica, sans-serif; font-size: 7.4pt; font-weight: bold; }
tbody tr:nth-child(even) td { background: #f5f8f9; }
strong { font-weight: bold; }
.pagebreak { page-break-after: always; }
.cover { page-break-after: always; padding-top: 40mm; }
.cover .kicker { font-family: Arial, Helvetica, sans-serif; font-size: 9pt; letter-spacing: 2.5pt; color: #0b3d4a; text-transform: uppercase; }
.cover .title { font-family: Arial, Helvetica, sans-serif; font-size: 40pt; font-weight: bold; color: #0b3d4a; margin: 8pt 0 6pt 0; line-height: 1.0; }
.cover .sub { font-family: Arial, Helvetica, sans-serif; font-size: 14pt; color: #1a1a1a; margin-bottom: 22pt; }
.cover .meta { font-size: 9.5pt; color: #333; line-height: 1.7; }
.cover .rule { border-top: 2.5pt solid #0b3d4a; width: 60mm; margin: 14pt 0; }
"""


def detect_version(md_text, fallback="1.0"):
    """Read the document's own version from its front matter.

    A volume's cover line is authoritative; the §A.1 identification table is
    the fallback. Nothing is hardcoded, so a rebuilt PDF cannot disagree with
    the Markdown it was built from.
    """
    for pattern in (
        r"^\*\*Version:\s*([0-9][0-9A-Za-z.()/ ]*)\*\*\s*$",
        r"^\*\*Version\s+([0-9][0-9A-Za-z.()/ ]*)\*\*\s*$",
        r"^\|\s*Version\s*\|\s*([0-9][0-9.]*)\s*\|",
    ):
        m = re.search(pattern, md_text, re.M)
        if m:
            return m.group(1).strip()
    return fallback


def md_to_html(md_text, title, subtitle, cover=True, version=None):
    body = markdown.markdown(
        md_text,
        extensions=["tables", "fenced_code", "sane_lists"],
        output_format="html5",
    )
    version = version or detect_version(md_text)
    cover_html = ""
    if cover:
        cover_html = f"""
<div class="cover">
  <div class="kicker">NEXUS FORGE · RK VANTAGE GAMES · GAMORA 2026</div>
  <div class="title">LAST<br>SIGNAL</div>
  <div class="sub">{html_mod.escape(subtitle)}</div>
  <div class="rule"></div>
  <div class="meta">
    Single-player survival adventure<br>
    Unity 6 · Universal Render Pipeline<br>
    Windows PC · macOS<br><br>
    Documentation set · 29 November 2026<br>
    {html_mod.escape(subtitle)} · Version {html_mod.escape(version)}<br>
    Internal production document
  </div>
</div>
"""
    return f"""<!DOCTYPE html>
<html lang="en"><head><meta charset="utf-8">
<title>{html_mod.escape(title)} — {html_mod.escape(subtitle)}</title>
<style>{CSS}</style></head>
<body>{cover_html}{body}</body></html>"""


def html_to_pdf(html_text, html_path, pdf_path):
    with open(html_path, "w", encoding="utf-8") as f:
        f.write(html_text)
    cmd = [
        CHROME,
        "--headless=new",
        "--disable-gpu",
        "--no-sandbox",
        "--no-pdf-header-footer",
        "--run-all-compositor-stages-before-draw",
        "--virtual-time-budget=20000",
        f"--print-to-pdf={os.path.abspath(pdf_path)}",
        __import__("pathlib").Path(html_path).resolve().as_uri(),
    ]
    res = subprocess.run(cmd, capture_output=True, text=True, timeout=900)
    if not os.path.exists(pdf_path):
        raise RuntimeError(f"PDF not created.\nSTDOUT:\n{res.stdout}\nSTDERR:\n{res.stderr}")
    return pdf_path


def stamp_pdf(pdf_path, footer_text):
    import fitz
    doc = fitz.open(pdf_path)
    n = doc.page_count
    for idx, page in enumerate(doc):
        w = page.rect.width
        h = page.rect.height
        text = f"{footer_text}   ·   page {idx + 1} of {n}"
        page.insert_text(
            (16 * 72 / 25.4, h - 8 * 72 / 25.4),
            text,
            fontname="helv",
            fontsize=6.8,
            color=(0.35, 0.39, 0.42),
        )
    doc.saveIncr()
    doc.close()
    return n


# ----------------------------------------------------------------------------
# main
# ----------------------------------------------------------------------------

def build(md_path, out_base, title, subtitle, cover=True, version=None):
    md_text = open(md_path, encoding="utf-8").read()
    docx_path = out_base + ".docx"
    html_path = out_base + ".html"
    pdf_path = out_base + ".pdf"
    print(f"[docx] {docx_path}")
    md_to_docx(md_text, docx_path, title, subtitle)
    print(f"[html] {html_path}")
    html_text = md_to_html(md_text, title, subtitle, cover=cover, version=version)
    print(f"[pdf ] {pdf_path}")
    html_to_pdf(html_text, html_path, pdf_path)
    pages = stamp_pdf(pdf_path, f"LAST SIGNAL · {subtitle}")
    print(f"[done] {out_base}: {pages} pages, version {version or detect_version(md_text)}")
    return docx_path, pdf_path, pages


if __name__ == "__main__":
    args = sys.argv[1:]
    md_path, out_base, title, subtitle = args[:4]
    version = args[4] if len(args) > 4 else None
    build(md_path, out_base, title, subtitle, version=version)
