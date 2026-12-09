#!/usr/bin/env python3
"""Generate the D23 mission table from the approved Story Bible.

Reads the approved Act II-V mission specifications (Story Bible v1.5 §H.2-H.6,
mirrored in Documentation/02_Story_Bible/_parts) and emits a C# data table that
the Unity content builder turns into real MissionDefinition and
ObjectiveDefinition assets. Nothing is invented here: titles, locations,
durations and objective wording come from the approved document. The generator
only assigns a stable objective id and an event key prefix, which are runtime
plumbing rather than story content.

Run:
  python3 UnityProject/Tools/D23/generate_d23_mission_table.py
"""

from __future__ import annotations

import json
import re
from pathlib import Path

ROOT = Path("/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL")
PARTS = ROOT / "Documentation/02_Story_Bible/_parts"
OUT = ROOT / "UnityProject/Assets/_Project/Scripts/Data/D23MissionTable.cs"
MANIFEST = ROOT / "Assets_Custom/Exports/D23_MISSION_TABLE.json"

FILES = [
    ("p06_H2_M7_M12.md", 2),
    ("p07_H3_M13_M18.md", 3),
    ("p08_H4_M19_M25.md", 4),
    ("p09_H5_M26_M30_D12.md", 5),
]

REGION_RULES = [
    ("greenroof", "greenroof_jungle"),
    ("silverfall", "silverfall_dam"),
    ("dam control", "silverfall_dam"),
    ("silverfall dam", "silverfall_dam"),
    ("meridian", "meridian_annex"),
    ("annex", "meridian_annex"),
    ("vault 9", "meridian_annex"),
    ("harbor", "wreck_harbor"),
    ("cinder", "cinder_ridge"),
    ("ash trail", "cinder_ridge"),
    ("ridge line", "cinder_ridge"),
    ("switchyard", "cinder_ridge"),
    ("lumen", "lumen_station"),
    ("cormorant", "cormorant_tower"),
    ("mast head", "cormorant_tower"),
    ("hollow", "the_hollows"),
    ("choir", "the_hollows"),
    ("tideline", "tideline_camp"),
]

# Region anchor in the 260 m playable slice. These are real, walkable
# positions inside the Phase 6 island, not offshore points; the height is
# sampled at runtime from IslandLayout.Height.
ANCHORS = {
    "wreck_coast": (0.0, -82.0),
    "tideline_camp": (0.0, -58.0),
    "greenroof_jungle": (-72.0, 6.0),
    "silverfall_dam": (70.0, 26.0),
    "meridian_annex": (52.0, -34.0),
    "wreck_harbor": (-58.0, -44.0),
    "the_hollows": (-44.0, 54.0),
    "cinder_ridge": (54.0, 54.0),
    "lumen_station": (4.0, 50.0),
    "cormorant_tower": (0.0, 78.0),
}


def slug(text: str, used: set[str]) -> str:
    clean = re.sub(r"[^a-z0-9]+", "_", text.lower()).strip("_")
    clean = re.sub(r"^(the|a|an)_", "", clean)
    quiet = []
    for word in clean.split("_"):
        if word in {"the", "a", "an", "of", "to", "at", "on", "in", "and", "for",
                    "with", "from", "by", "if", "or", "is", "be", "not"}:
            continue
        quiet.append(word)
    candidate = "_".join(quiet)[:48].strip("_") or "beat"
    base = candidate
    index = 2
    while candidate in used:
        candidate = f"{base}_{index}"
        index += 1
    used.add(candidate)
    return candidate


def region_for(location: str) -> str:
    lowered = location.lower()
    for needle, region in REGION_RULES:
        if needle in lowered:
            return region
    return "tideline_camp"


def parse_mission(mid: str, title: str, body: str, act: int) -> dict:
    location = "Unknown"
    minutes = 12
    loc_match = re.search(r"\*\*Location\*\* \| ([^|\n]+)\|", body)
    if loc_match:
        location = loc_match.group(1).strip()
    minute_match = re.search(r"\*\*Estimated duration\*\* \| (\d+)", body)
    if minute_match:
        minutes = int(minute_match.group(1))

    purpose_match = re.search(r"\*\*Story purpose\.\*\*\s+(.+)", body)
    purpose = purpose_match.group(1).strip() if purpose_match else title
    summary = re.split(r"(?<=[.!?])\s", purpose)[0]

    objectives: list[dict] = []
    section = re.search(r"\*\*Objectives\.\*\*\n(.*?)(?:\n\n|\n\*\*Gameplay)", body, re.S)
    used: set[str] = set()
    if section:
        for line in section.group(1).splitlines():
            match = re.match(r"-\s+(Primary|Sub-objective|Optional):\s*(.+)",
                             line.strip())
            if not match:
                continue
            kind = match.group(1)
            text = match.group(2).strip().rstrip(".")
            objectives.append({
                "id": slug(text, used),
                "text": text,
                "kind": kind,
                "optional": kind != "Primary",
            })

    region = region_for(location)
    anchor = ANCHORS[region]
    return {
        "id": mid,
        "title": title,
        "act": act,
        "regionId": region,
        "minutes": minutes,
        "location": location,
        "summary": summary,
        "anchorX": anchor[0],
        "anchorZ": anchor[1],
        "objectives": objectives,
    }


def main() -> None:
    missions = []
    for filename, act in FILES:
        text = (PARTS / filename).read_text(encoding="utf-8")
        parts = re.split(r"\n### (M\d+(?:\.\d+)?) — ([^\n]+)\n", text)
        for i in range(1, len(parts), 3):
            mid = parts[i]
            # D12, M20.1 and the ending scenes are not numbered campaign
            # missions; only M7-M30 become playable campaign assets here.
            if not re.fullmatch(r"M(?:[7-9]|[12]\d|30)", mid):
                continue
            missions.append(parse_mission(mid, parts[i + 1].strip(), parts[i + 2], act))

    missions.sort(key=lambda m: int(m["id"][1:]))
    ids = [m["id"] for m in missions]
    expected = [f"M{i}" for i in range(7, 31)]
    if ids != expected:
        raise SystemExit(f"mission parse mismatch: {ids}")

    lines = [
        "// AUTO-GENERATED by UnityProject/Tools/D23/generate_d23_mission_table.py",
        "// Source: Story Bible v1.5 §H.2-§H.6 (approved canon). Do not hand-edit.",
        "using System.Collections.Generic;",
        "",
        "namespace LastSignal.Data",
        "{",
        "    public static class D23MissionTable",
        "    {",
        "        public sealed class ObjectiveRow",
        "        {",
        "            public string id;",
        "            public string text;",
        "            public string kind;",
        "            public bool optional;",
        "            public ObjectiveRow(string id, string text, string kind, bool optional)",
        "            {",
        "                this.id = id;",
        "                this.text = text;",
        "                this.kind = kind;",
        "                this.optional = optional;",
        "            }",
        "        }",
        "",
        "        public sealed class MissionRow",
        "        {",
        "            public string id;",
        "            public string title;",
        "            public int act;",
        "            public string regionId;",
        "            public int minutes;",
        "            public string location;",
        "            public string summary;",
        "            public float anchorX;",
        "            public float anchorZ;",
        "            public readonly List<ObjectiveRow> objectives = new List<ObjectiveRow>();",
        "            public MissionRow(string id, string title, int act, string regionId,",
        "                int minutes, string location, string summary, float anchorX,",
        "                float anchorZ)",
        "            {",
        "                this.id = id;",
        "                this.title = title;",
        "                this.act = act;",
        "                this.regionId = regionId;",
        "                this.minutes = minutes;",
        "                this.location = location;",
        "                this.summary = summary;",
        "                this.anchorX = anchorX;",
        "                this.anchorZ = anchorZ;",
        "            }",
        "        }",
        "",
        "        public static readonly List<MissionRow> Missions = Build();",
        "",
        "        private static List<MissionRow> Build()",
        "        {",
        "            var rows = new List<MissionRow>();",
        "            MissionRow mission;",
    ]

    def cs(value: str) -> str:
        return '"' + value.replace("\\", "\\\\").replace('"', '\\"') + '"'

    for mission in missions:
        lines.append("            mission = new MissionRow(")
        lines.append(f"                {cs(mission['id'])}, {cs(mission['title'])}, "
                     f"{mission['act']}, {cs(mission['regionId'])}, {mission['minutes']},")
        lines.append(f"                {cs(mission['location'])}, {cs(mission['summary'])}, "
                     f"{mission['anchorX']}f, {mission['anchorZ']}f);")
        for objective in mission["objectives"]:
            lines.append(f"            mission.objectives.Add(new ObjectiveRow("
                         f"{cs(objective['id'])}, {cs(objective['text'])}, "
                         f"{cs(objective['kind'])}, "
                         f"{'true' if objective['optional'] else 'false'}));")
        lines.append("            rows.Add(mission);")
    lines += [
        "            return rows;",
        "        }",
        "",
        "        public static MissionRow Find(string id)",
        "        {",
        "            for (int i = 0; i < Missions.Count; i++)",
        "                if (Missions[i].id == id) return Missions[i];",
        "            return null;",
        "        }",
        "",
        "        public static string NextMissionId(string id)",
        "        {",
        "            int index = Missions.FindIndex(m => m.id == id);",
        "            if (index < 0 || index + 1 >= Missions.Count) return \"\";",
        "            return Missions[index + 1].id;",
        "        }",
        "    }",
        "}",
    ]
    OUT.write_text("\n".join(lines) + "\n", encoding="utf-8")

    MANIFEST.parent.mkdir(parents=True, exist_ok=True)
    MANIFEST.write_text(json.dumps({
        "generated_from": "Story Bible v1.5 §H.2-§H.6",
        "missions": missions,
        "objective_total": sum(len(m["objectives"]) for m in missions),
    }, indent=2) + "\n", encoding="utf-8")

    total = sum(len(m["objectives"]) for m in missions)
    print(f"D23 mission table: {len(missions)} missions, {total} objectives")
    print(f"wrote {OUT}")
    print(f"wrote {MANIFEST}")


if __name__ == "__main__":
    main()
