#!/usr/bin/env python3
"""Build the runtime campaign manifest from the authoritative story bible.

The manifest is data only: it records what canon says each mission, region,
cinematic and ending contains. It does not claim that a mission is playable.
`playable` is derived from the existing MissionDefinition asset flag, so the
archive UI cannot overstate implementation.
"""
from __future__ import annotations

import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
STORY = ROOT / "Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md"
PROD = ROOT / "Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md"
MISSIONS_DIR = ROOT / "UnityProject/Assets/_Project/Data/Missions"
OUT = ROOT / "UnityProject/Assets/_Project/Resources/Data/campaign_manifest.json"


def read(path: Path) -> str:
    return path.read_text(encoding="utf-8")


def table_field(block: str, name: str) -> str:
    m = re.search(rf"\|\s*\*\*{re.escape(name)}\*\*\s*\|\s*(.*?)\s*\|", block)
    return m.group(1).strip() if m else ""


def bold_field(block: str, name: str) -> str:
    m = re.search(rf"\*\*{re.escape(name)}\.\*\*\s*(.*?)(?=\n\*\*|\n###|\n##|\Z)",
                  block, re.S)
    return re.sub(r"\s+", " ", m.group(1)).strip() if m else ""


def bullet_block(block: str, name: str) -> list[str]:
    m = re.search(rf"\*\*{re.escape(name)}\.\*\*\s*(.*?)(?=\n\*\*|\n###|\n##|\Z)",
                  block, re.S)
    if not m:
        return []
    out = []
    for line in m.group(1).splitlines():
        line = line.strip()
        if line.startswith("- "):
            out.append(line[2:].strip())
    return out


def asset_playable(mission_id: str) -> bool:
    path = MISSIONS_DIR / f"MIS_{mission_id}.asset"
    if not path.exists():
        return False
    m = re.search(r"^  playable: (\d+)$", read(path), re.M)
    return bool(m and m.group(1) == "1")


def parse_missions(text: str) -> list[dict]:
    header = re.compile(r"^### (M\d{1,2}|D12) — (.+)$", re.M)
    matches = list(header.finditer(text))
    missions = []
    for i, match in enumerate(matches):
        start = match.end()
        end = matches[i + 1].start() if i + 1 < len(matches) else len(text)
        block = text[start:end]
        # Stop at the next major section if no mission follows.
        cut = re.search(r"^## [A-Z]", block, re.M)
        if cut:
            block = block[:cut.start()]
        mission_id = match.group(1)
        title = match.group(2).strip().title()
        objectives = []
        for line in bullet_block(block, "Objectives"):
            kind = "primary"
            text_value = line
            for prefix, key in (("Primary:", "primary"),
                                ("Sub-objective:", "sub"),
                                ("Optional:", "optional")):
                if line.startswith(prefix):
                    kind = key
                    text_value = line[len(prefix):].strip()
                    break
            objectives.append({"kind": kind, "text": text_value})
        missions.append({
            "id": mission_id,
            "title": match.group(2).strip(),
            "act": table_field(block, "Act"),
            "location": table_field(block, "Location"),
            "minutes": table_field(block, "Estimated duration"),
            "components": table_field(block, "Components"),
            "characters": table_field(block, "Primary characters"),
            "factions": table_field(block, "Factions"),
            "purpose": bold_field(block, "Story purpose"),
            "summary": bold_field(block, "Narrative summary"),
            "objectives": objectives,
            "playable": asset_playable(mission_id),
            "canonSource": f"Story Bible v1.5 §H mission {mission_id}",
        })
    order = {f"M{i}": i for i in range(1, 31)}
    order["D12"] = 28  # chronology gate between M28 and M29
    missions.sort(key=lambda m: (order.get(m["id"], 99), m["id"]))
    return missions


def parse_regions(text: str) -> list[dict]:
    m = re.search(r"### F\.1\.2 Region table(.*?)(?=\n### )", text, re.S)
    if not m:
        return []
    regions = []
    for line in m.group(1).splitlines():
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        if len(cells) != 6 or not cells[0] or cells[0] in ("Region", "---") \
                or cells[0].startswith("**"):
            continue
        regions.append({
            "name": cells[0],
            "areaKm2": cells[1],
            "elevation": cells[2],
            "surface": cells[3],
            "landmark": cells[4],
            "act": cells[5],
        })
    return regions


def parse_cinematics(text: str) -> list[dict]:
    m = re.search(r"## K\.1 Cinematic inventory(.*?)(?=\n## )", text, re.S)
    if not m:
        return []
    out = []
    for line in m.group(1).splitlines():
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        if len(cells) != 6 or not re.match(r"^C\d\d$", cells[0]):
            continue
        out.append({
            "id": cells[0], "title": cells[1], "duration": cells[2],
            "trigger": cells[3], "skippable": cells[4], "type": cells[5],
        })
    return out


def endings() -> list[dict]:
    return [
        {
            "id": "CLEAR_SKY", "title": "Clear Sky", "cinematic": "C11",
            "oneLine": "Rowan transmits alone, on her own authority, and the island "
                       "is left to whatever she has done to it.",
            "gates": ["Mode: Hostile / own authority", "Frame: Plain"],
            "island": "Player's tier",
        },
        {
            "id": "BLACK_BOX", "title": "Black Box", "cinematic": "C12",
            "oneLine": "Rowan transmits the full disclosure on her own authority, and "
                       "the record goes out with no one's permission.",
            "gates": ["Mode: Hostile / own authority", "Frame: Disclosure",
                      "d >= 1"],
            "island": "Player's tier",
        },
        {
            "id": "OPEN_CHANNEL", "title": "Open Channel", "cinematic": "C13",
            "oneLine": "Rowan hands the signal over lawfully, with the evidence "
                       "attached and the Throat sealed behind her.",
            "gates": ["Mode: Open Mode", "Frame: Disclosure + Handover",
                      "Full Evidence", "d >= 1", "Counterweight armed"],
            "island": "Sealed",
        },
        {
            "id": "STANDING_WATCH", "title": "Standing Watch", "cinematic": "C14",
            "oneLine": "Rowan transmits under supervision, with the Array intact and "
                       "the island still speaking.",
            "gates": ["Mode: Terms", "Frame: Plain + Oversight",
                      "5-7 live masts, or fewer with the Counterweight"],
            "island": "Safe or Strain, or Sealed with fewer than five masts",
        },
    ]


def main() -> None:
    story = read(STORY)
    production = read(PROD)
    missions = parse_missions(story)
    regions = parse_regions(production)
    cinematics = parse_cinematics(production)
    manifest = {
        "schema": "last-signal.campaign-manifest/1",
        "generatedFrom": {
            "storyBible": "LAST_SIGNAL_Story_Bible_Part_1_v1.5.md",
            "productionBible": "LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md",
        },
        "canon": {
            "islandKm2": 214.0,
            "playableKm2": 70.3,
            "scenicKm2": 143.7,
            "mountVessaMetres": 780,
            "campaignMinutes": 486,
            "d12Minutes": 12,
        },
        "missions": missions,
        "regions": regions,
        "cinematics": cinematics,
        "endings": endings(),
    }
    OUT.parent.mkdir(parents=True, exist_ok=True)
    OUT.write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
    playable = sum(1 for m in missions if m["playable"])
    print(f"wrote {OUT}")
    print(f"missions={len(missions)} playable={playable} "
          f"regions={len(regions)} cinematics={len(cinematics)}")


if __name__ == "__main__":
    main()
