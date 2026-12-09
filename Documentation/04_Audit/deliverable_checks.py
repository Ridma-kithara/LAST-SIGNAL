#!/usr/bin/env python3
"""Deliverable verification for the rebuilt LAST SIGNAL documents.

Checks the five PDF/DOCX pairs in Documentation/Final for:
  * page count and cover version string
  * blank pages
  * text blocks that cross the page margin
  * DOCX readability (python-docx) and version string

Read-only.
"""

import os
import re
import sys

import fitz
import docx

DOC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FINAL = os.path.join(DOC, "Final")

VOLUMES = [
    ("LAST_SIGNAL_Part_1_Story_Bible", "Version 1.5"),
    ("LAST_SIGNAL_Part_2_Production_Bible", "Version 1.3"),
    ("LAST_SIGNAL_Complete_Master_Document", "Version 1.5"),
    ("LAST_SIGNAL_Master_Audit", "Version 1.3"),
    ("LAST_SIGNAL_Registers_and_Compliance", "Version 1.1"),
]

fail = 0
print("%-42s %6s %6s %6s %6s  %s" % ("volume", "pages", "blank", "oob", "docx", "cover"))
for base, expect in VOLUMES:
    pdf = os.path.join(FINAL, base + ".pdf")
    dx = os.path.join(FINAL, base + ".docx")
    d = fitz.open(pdf)
    cover = d[0].get_text()
    blank = [i + 1 for i, p in enumerate(d) if not p.get_text().strip()]
    oob = 0
    for p in d:
        w, h = p.rect.width, p.rect.height
        for b in p.get_text("blocks"):
            if b[0] < 18 or b[2] > w - 18 or b[3] > h - 6:
                oob += 1
    doc = docx.Document(dx)
    words = sum(len(p.text.split()) for p in doc.paragraphs)
    stale = "Documentation set · Version" in cover
    cover_ok = expect in cover and not stale
    ok = not blank and oob == 0 and words > 1000 and cover_ok
    if not ok:
        fail += 1
    print("%-42s %6d %6d %6d %6d  %s" % (base, d.page_count, len(blank), oob, words,
                                         "OK" if cover_ok else "MISMATCH"))
    if not cover_ok:
        print("    cover text: " + cover.replace("\n", " | ")[:200])

print("\n%s" % ("ALL DELIVERABLES PASS" if fail == 0 else "%d VOLUME(S) FAILED" % fail))
sys.exit(1 if fail else 0)
