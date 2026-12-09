#!/usr/bin/env python3
"""Extract approved canon from the Story Bible into structured JSON (v2).

Read-only: reads Documentation/Final/LAST_SIGNAL_Part_1_Story_Bible.docx and
writes canon_extract.json beside this script. No text is invented; fields are
quoted from the approved source. Used by the D24 report/presentation builders.

v2 fixes: list fields stop at the first non-list paragraph; character fields are
read from their Heading 3 subsections; regions are limited to F.1-F.10; endings
are read from K.2-K.5 subsections.
"""
import json
import os
import re

import docx

HERE = os.path.dirname(os.path.abspath(__file__))
PROJECT = os.environ.get(
    "LAST_SIGNAL_PROJECT",
    "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
BIBLE = os.path.join(
    PROJECT, "Documentation/Final/LAST_SIGNAL_Part_1_Story_Bible.docx")

MISSION_LABELS = {
    "Story purpose": "purpose",
    "Narrative summary": "summary",
    "Opening": "opening",
    "Ending": "ending",
    "Locations": "locations",
    "Characters and factions": "characters",
    "Items and resources": "items",
    "Puzzles and challenges": "puzzles",
    "Enemy encounters": "enemies",
    "Player choices": "choices",
    "Branching consequences": "consequences",
    "Dependencies": "dependencies",
    "Continuity requirements": "continuity",
    "Objectives": "objectives",
    "Gameplay sequence": "gameplay",
    "Dialogue and important conversations": "dialogue",
    "Cutscenes and cinematic moments": "cutscenes",
    "Failure states": "failure",
    "Rewards": "rewards",
}


def is_heading(p):
    return p.style.name.startswith("Heading")


def section_range(ps, headings, title_start):
    for i, p in headings:
        if p.text.strip().upper().startswith(title_start):
            nxt = len(ps)
            for j, q in headings:
                if j > i and q.style.name == "Heading 1":
                    nxt = j
                    break
            return i, nxt
    raise SystemExit("missing section " + title_start)


def parse_labeled(block):
    """Split a mission block into labelled prose and list fields."""
    fields, lists = {}, {}
    current, mode = None, None
    for style, text in block:
        if style == "Normal":
            m = re.match(r"^([A-Z][A-Za-z' /]+)\.\s*(.*)$", text)
            if m and m.group(1).strip() in MISSION_LABELS:
                key = MISSION_LABELS[m.group(1).strip()]
                current = key
                if m.group(2).strip():
                    fields[key] = [m.group(2).strip()]
                    mode = "text"
                else:
                    lists[key] = []
                    mode = "list"
                continue
            if current and mode == "text":
                fields[current].append(text)
            else:
                current, mode = None, None
        elif style.startswith("List") and current and mode == "list":
            lists[current].append(text)
    return ({k: " ".join(v).strip() for k, v in fields.items()},
            {k: v for k, v in lists.items()})


def main():
    document = docx.Document(BIBLE)
    ps = document.paragraphs
    headings = [(i, p) for i, p in enumerate(ps) if is_heading(p)]

    data = {"source": os.path.relpath(BIBLE, PROJECT),
            "source_title": "LAST SIGNAL — Complete Story Bible v1.5"}

    # ---------------------------------------------------------------- §B
    b0, b1 = section_range(ps, headings, "§B.")
    bblock = [(p.style.name, p.text.strip()) for p in ps[b0:b1] if p.text.strip()]
    data["high_concept"] = {
        "title": "High Concept, Genre, Themes and Pillars",
        "lines": [t for s, t in bblock if s == "Normal"],
        "subheads": [t for s, t in bblock if s == "Heading 2"],
        "pillars": [t for s, t in bblock if s == "Heading 3"],
    }

    # ---------------------------------------------------------------- §C
    c0, c1 = section_range(ps, headings, "§C.")
    cblock = [(p.style.name, p.text.strip()) for p in ps[c0:c1] if p.text.strip()]
    history, current = [], None
    for style, text in cblock:
        if style == "Heading 2":
            current = {"heading": text, "paragraphs": []}
            history.append(current)
        elif current is not None and style == "Normal":
            if len(current["paragraphs"]) < 3:
                current["paragraphs"].append(text)
    data["island_history"] = history

    # ---------------------------------------------------------------- §D
    d0, d1 = section_range(ps, headings, "§D.")
    dblock = [(p.style.name, p.text.strip()) for p in ps[d0:d1] if p.text.strip()]
    chars, current = [], None
    for style, text in dblock:
        if style == "Heading 2" and re.match(r"D\.\d+ [A-Z]", text):
            m = re.match(r"D\.(\d+) (.*?) — (.*)", text)
            current = {"heading": text,
                       "key": m.group(2).strip() if m else text,
                       "role": m.group(3).strip() if m else "",
                       "sections": {}, "section_order": []}
            chars.append(current)
        elif current is not None and style == "Heading 3":
            label = re.sub(r"^D\.\d+\.\d+\s+", "", text).strip()
            current["sections"][label] = {"paragraphs": [], "bullets": []}
            current["section_order"].append(label)
        elif current is not None and style == "Normal":
            if current["section_order"]:
                current["sections"][current["section_order"][-1]]["paragraphs"].append(text)
        elif current is not None and style.startswith("List"):
            if current["section_order"]:
                current["sections"][current["section_order"][-1]]["bullets"].append(text)
        elif current is not None and style == "Heading 2":
            current = None
    data["characters"] = chars

    # ---------------------------------------------------------------- §G
    g0, g1 = section_range(ps, headings, "§G.")
    gblock = [(p.style.name, p.text.strip()) for p in ps[g0:g1] if p.text.strip()]
    acts, current = [], None
    for style, text in gblock:
        m = re.match(r"G\.([1-5]) Act ([IVX]+) — (.*)$", text)
        if style == "Heading 2" and m:
            current = {"act": m.group(2), "title": m.group(3).strip(),
                       "sections": {}, "section_order": []}
            acts.append(current)
        elif current is not None and style == "Heading 2":
            current = None
        elif current is not None and style == "Heading 3":
            label = re.sub(r"^G\.\d+\.\d+\s+", "", text).strip()
            current["sections"][label] = {"paragraphs": [], "bullets": []}
            current["section_order"].append(label)
        elif current is not None and style == "Normal":
            if current["section_order"]:
                current["sections"][current["section_order"][-1]]["paragraphs"].append(text)
        elif current is not None and style.startswith("List"):
            if current["section_order"]:
                current["sections"][current["section_order"][-1]]["bullets"].append(text)
    data["acts"] = acts

    # ---------------------------------------------------------------- §F
    f0, f1 = section_range(ps, headings, "§F.")
    fblock = [(p.style.name, p.text.strip()) for p in ps[f0:f1] if p.text.strip()]
    regions, current = [], None
    for style, text in fblock:
        m = re.match(r"F\.(\d+) ([A-Z].*)$", text)
        if style == "Heading 2" and m and 1 <= int(m.group(1)) <= 10:
            current = {"heading": text, "number": int(m.group(1)),
                       "name": m.group(2).strip(),
                       "sections": {}, "section_order": []}
            regions.append(current)
        elif current is not None and style == "Heading 2":
            current = None
        elif current is not None and style == "Heading 3":
            label = re.sub(r"^F\.\d+\.\d+\s+", "", text).strip()
            current["sections"][label] = {"paragraphs": [], "bullets": []}
            current["section_order"].append(label)
        elif current is not None and style == "Normal":
            if current["section_order"]:
                current["sections"][current["section_order"][-1]]["paragraphs"].append(text)
        elif current is not None and style.startswith("List"):
            if current["section_order"]:
                current["sections"][current["section_order"][-1]]["bullets"].append(text)
    data["regions"] = regions
    data["landmark_total"] = sum(
        len(r["sections"].get("Landmarks", {}).get("bullets", []))
        for r in regions)

    # ---------------------------------------------------------------- §H
    h0, h1 = section_range(ps, headings, "§H.")
    hblock = [(p.style.name, p.text.strip()) for p in ps[h0:h1] if p.text.strip()]
    missions, current = [], None
    for style, text in hblock:
        m = re.match(r"(M\d+) — (.*)$", text)
        if style == "Heading 3" and m:
            current = {"id": m.group(1), "title": m.group(2).strip(),
                       "block": []}
            missions.append(current)
        elif style == "Heading 2":
            current = None
        elif current is not None:
            current["block"].append((style, text))
    for mission in missions:
        fields, lists = parse_labeled(mission.pop("block"))
        mission["fields"] = fields
        for key in ("objectives", "gameplay", "dialogue", "cutscenes"):
            mission[key] = lists.get(key, [])
        mission["objective_count"] = len(mission["objectives"])
        # M30 has Heading 4 parts; capture their titles.
        mission["parts"] = []
    # M30 parts live as Heading 4 inside the M30 block; re-scan.
    for i, (style, text) in enumerate(hblock):
        if style == "Heading 4" and text.upper().startswith("M30 PART"):
            for mission in missions:
                if mission["id"] == "M30":
                    mission["parts"].append(text)
    # Order D12 before M29 to match the campaign table only if present last.
    data["missions"] = missions

    # ---------------------------------------------------------------- §K
    k0, k1 = section_range(ps, headings, "§K.")
    kblock = [(p.style.name, p.text.strip()) for p in ps[k0:k1] if p.text.strip()]
    endings, current = [], None
    for style, text in kblock:
        m = re.match(r"K\.([2-5]) ([A-Z ]+)$", text)
        if style == "Heading 2" and m:
            current = {"key": "K." + m.group(1), "title": m.group(2).strip().title(),
                       "sections": {}, "section_order": []}
            endings.append(current)
        elif current is not None and style == "Heading 2":
            current = None
        elif current is not None and style == "Heading 3":
            label = re.sub(r"^K\.\d+\.\d+\s+", "", text).strip()
            current["sections"][label] = {"paragraphs": [], "bullets": []}
            current["section_order"].append(label)
        elif current is not None and style == "Normal":
            if current["section_order"]:
                current["sections"][current["section_order"][-1]]["paragraphs"].append(text)
        elif current is not None and style.startswith("List"):
            if current["section_order"]:
                current["sections"][current["section_order"][-1]]["bullets"].append(text)
    data["endings"] = endings

    out = os.path.join(HERE, "canon_extract.json")
    with open(out, "w", encoding="utf-8") as fh:
        json.dump(data, fh, indent=1, ensure_ascii=False)
    print("wrote", out)
    print("characters", len(data["characters"]),
          "missions", len(data["missions"]),
          "regions", len(data["regions"]),
          "landmarks", data["landmark_total"],
          "endings", len(data["endings"]))


if __name__ == "__main__":
    main()
