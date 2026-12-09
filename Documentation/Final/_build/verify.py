#!/usr/bin/env python3
"""Verify a generated PDF: page count, blank pages, overflow, text parity."""
import sys
import re
import fitz


def verify(pdf_path, md_path=None):
    doc = fitz.open(pdf_path)
    n = doc.page_count
    blank = []
    overflow = []
    chars = 0
    for i, page in enumerate(doc):
        text = page.get_text().strip()
        chars += len(text)
        drawings = page.get_drawings()
        images = page.get_images()
        if not text and not drawings and not images:
            blank.append(i + 1)
        # overflow: any text/drawing outside the printable area
        w, h = page.rect.width, page.rect.height
        left, right = 10, w - 10
        for b in page.get_text("blocks"):
            x0, y0, x1, y1 = b[:4]
            if x1 > right + 1 or x0 < left - 1:
                overflow.append((i + 1, round(x0, 1), round(x1, 1)))
                break
    md_chars = None
    if md_path:
        md_chars = len(open(md_path, encoding="utf-8").read())
    print(f"file       : {pdf_path}")
    print(f"pages      : {n}")
    print(f"text chars : {chars}")
    if md_chars:
        print(f"md chars   : {md_chars}  (pdf/md ratio {chars / md_chars:.3f})")
    print(f"blank pages: {blank if blank else 'none'}")
    print(f"overflow   : {len(overflow)} page(s) {overflow[:6]}")
    # heading presence sample
    first = doc[0].get_text().strip().split("\n")[:6]
    last = doc[-1].get_text().strip().split("\n")[-4:]
    print(f"first page : {first}")
    print(f"last page  : {last}")
    doc.close()
    return n, blank, overflow, chars


if __name__ == "__main__":
    verify(sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else None)
