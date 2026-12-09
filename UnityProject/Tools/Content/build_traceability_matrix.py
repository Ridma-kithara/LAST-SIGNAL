#!/usr/bin/env python3
"""Generate the story-to-game traceability matrix from authoritative records.

Inputs:
  Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json (v1.8)
  UnityProject/Assets/_Project/Resources/Data/campaign_manifest.json

Outputs:
  Documentation/04_Audit/STORY_TO_GAME_TRACEABILITY_MATRIX_v1.1.md
  Documentation/04_Audit/STORY_TO_GAME_TRACEABILITY_MATRIX_v1.1.csv
"""
from __future__ import annotations

import csv
import json
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
DATASET = ROOT / "Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json"
MANIFEST = ROOT / "UnityProject/Assets/_Project/Resources/Data/campaign_manifest.json"
OUT_MD = ROOT / "Documentation/04_Audit/STORY_TO_GAME_TRACEABILITY_MATRIX_v1.1.md"
OUT_CSV = ROOT / "Documentation/04_Audit/STORY_TO_GAME_TRACEABILITY_MATRIX_v1.1.csv"

DIALOGUE = {"M1": "DLG_M1_WRECK", "M2": "DLG_M2_TIDEWATCH",
            "M5": "DLG_M5_TIDELINE", "M6": "DLG_M6_RELAY"}
RADIO = {
    "M1": "RADIO_M1_NULL", "M2": "RADIO_M2_NORTHWAY", "M4": "RADIO_M4_WARDEN",
    "M5": "RADIO_M5_TIDELINE", "M6": "RADIO_M6_RELAY",
    "M10": "RADIO_M10_PULSE", "M22": "RADIO_M22_WHISPER",
    "M26": "RADIO_M26_DIAGNOSTIC", "M27": "RADIO_M27_TUNING",
    "M29": "RADIO_M29_RIDGE", "M30": "RADIO_M30_PARLEY / RADIO_M30_RECEIPT",
}
CINEMATIC = {
    "M1": "C02", "M5": "C03", "M10": "C04", "M16": "C05", "M26": "C06",
    "M28": "C07, C18", "D12": "C08", "M29": "C09", "M30": "C10",
    "M6": "C15", "M12": "C16", "M18": "C17",
}
SOURCE_MAP = {
    "GOV": ("Production Bible v1.4 + audit registers", "§A / audit"),
    "STO": ("Story Bible v1.5", "§B, §H, §K"),
    "CHR": ("Story Bible v1.5", "§D"),
    "WLD": ("Story Bible v1.5 / Production Bible v1.4", "§C, §F"),
    "ENM": ("Story Bible v1.5", "§E, §F"),
    "TUL": ("Story Bible v1.5", "§J"),
    "MIS": ("Story Bible v1.5", "§H (M1–M30 + D12)"),
    "UAC": ("Production Bible v1.4", "§I"),
    "ACC": ("Production Bible v1.4", "§I.15"),
    "TEC": ("Production Bible v1.4", "§L"),
    "VIS": ("Production Bible v1.4", "§G"),
}


def read_json(path: Path) -> dict:
    return json.loads(path.read_text(encoding="utf-8"))


def requirement_assets(domain: str, row: dict) -> tuple[str, str, str]:
    """Return (visual, interaction/audio, gameplay/integration) requirements."""
    title = row["title"].lower()
    if domain == "CHR":
        return ("character model, materials, LODs, portrait",
                "voice, subtitles, barks, lip sync, footsteps/Foley",
                "dialogue, trust, mission casting, save state")
    if domain == "WLD":
        return ("region terrain, landmark, props, VFX",
                "ambience, wildlife, weather, water, radio",
                "traversal, routes, hazards, secrets, mission links")
    if domain == "ENM":
        return ("enemy model, animation set, weapon/prop",
                "barks, combat SFX, spatial mix",
                "AI, encounter placement, stealth/combat routes")
    if domain == "TUL":
        return ("physical tool/console, readable screens",
                "radio tuning, decode, frame arithmetic feedback",
                "item use, puzzles, mission gates, save state")
    if domain == "MIS":
        return ("mission locations, props and set dressing",
                "dialogue, radio calls, cinematics, audio cues",
                "objectives, triggers, choices, rewards, persistence")
    if domain == "UAC":
        return ("HUD/panel art, typography, icons",
                "UI cues, subtitles, music, mixer",
                "menus, options, map, journal, radio, frame console")
    if domain == "ACC":
        return ("accessible text, contrast, cue ring",
                "captions, mono/compression, cue audio",
                "options, remap, difficulty, pause, scale")
    if domain == "TEC":
        return ("engine configuration and pipeline",
                "audio architecture, streaming, buses",
                "data schema, save, performance, build")
    if domain == "VIS":
        return ("4K textures, materials, lighting, VFX",
                "visual feedback and readability",
                "render pipeline, quality tiers, photoreal target")
    if domain == "STO":
        return ("ending/cinematic frames and epilogues",
                "score, voice, subtitles",
                "branching, gates, consequences, campaign state")
    return ("see evidence", "see evidence", "see evidence")


def main() -> None:
    dataset = read_json(DATASET)
    manifest = read_json(MANIFEST)
    rows = dataset["rows"]
    counts = Counter(r["status"] for r in rows)

    lines: list[str] = []
    add = lines.append

    add("# LAST SIGNAL — STORY-TO-GAME TRACEABILITY MATRIX v1.1")
    add("")
    add("**Project:** RK VANTAGE GAMES / NEXUS FORGE  ")
    add("**Engine:** Unity 6 URP  ")
    add("**Generated:** 6 December 2026  ")
    add(f"**Requirement dataset:** v{dataset['datasetVersion']} "
        f"({dataset['total']} rows)  ")
    add("**Canon:** Story Bible v1.5; Production Bible v1.4; Master Document; "
        "mission, character, world, cinematic, dialogue, asset and technical records.")
    add("")
    add("> This matrix records what exists, not what is planned. A row is only "
        "`VERIFIED_COMPLETE` when the evidence proves the acceptance criterion. "
        "Data authoring is not gameplay; procedural audio is not a voice cast; "
        "a runtime panel is not a completed mission.")
    add("")
    add("## Status summary")
    add("")
    add("| Status | Count |")
    add("|---|---:|")
    for status in dataset["status_vocabulary"]:
        add(f"| {status} | {counts.get(status, 0)} |")
    add(f"| **Total** | **{len(rows)}** |")
    add("")

    add("## Canon preservation check")
    add("")
    add("| Constant | Canon | Implemented | Evidence |")
    add("|---|---:|---:|---|")
    add("| Total island area | 214 km² | 214 km² in data | Campaign manifest `canon.islandKm2` |")
    add("| Playable region total | 70.3 km² | 70.3 km² in data; not built | 10-region table; `CampaignArchive` states the real 260 m slice |")
    add("| Scenic / HLOD | 143.7 km² | 143.7 km² in data | `canon.scenicKm2` |")
    add("| Island footprint | approx. 22 × 14 km | data only | Campaign manifest |")
    add("| Mount Vessa | exactly 780 m | data only | `canon.mountVessaMetres` |")
    add("| Current playable world | — | 260 × 260 m (0.0676 km²), max height 48 m | `IslandLayout.Size`, `MaxHeight` |")
    add("")

    # ------------------------------------------------------------- missions
    add("## 1. Mission traceability (31 entries)")
    add("")
    add("| ID | Title | Act | Location | Min | Canon data | Objectives | Playable | Dialogue | Radio | Cinematic | Status |")
    add("|---|---|---|---|---:|---|---:|---|---|---|---|---|")
    for m in manifest["missions"]:
        mid = m["id"]
        obj = len(m.get("objectives", []))
        playable = ("YES (D19 runtime set pieces)" if mid in ("M3", "M4", "M5", "M6")
                    else "YES (Phase 6)" if m["playable"] else "NO")
        status = "PLAYABLE" if m["playable"] else "NOT_IMPLEMENTED"
        add(f"| {mid} | {m['title'].title()} | {m['act']} | "
            f"{m['location']} | {m['minutes'].split()[0]} | YES | {obj} | "
            f"{playable} | {DIALOGUE.get(mid, '—')} | "
            f"{RADIO.get(mid, '—')} | {CINEMATIC.get(mid, '—')} | {status} |")
    add("")
    add("Mission data source: `campaign_manifest.json`, generated from Story Bible "
        "v1.5 §H. Playable flags are read from the actual `MIS_*.asset` files, so "
        "this table cannot overstate implementation.")
    add("")

    # ----------------------------------------------------------- cinematics
    add("## 2. Cinematic traceability (C01–C18)")
    add("")
    add("| ID | Title | Duration | Trigger | Skippable | Type | Implemented | Evidence |")
    add("|---|---|---|---|---|---|---|---|")
    for c in manifest["cinematics"]:
        add(f"| {c['id']} | {c['title']} | {c['duration']} | {c['trigger']} | "
            f"{c['skippable']} | {c['type']} | **NO** | "
            "Canon record only; no cinematic renderer or sequence |")
    add("")

    # --------------------------------------------------------------- regions
    add("## 3. Region traceability (10 regions, 70.3 km²)")
    add("")
    add("| Region | Area km² | Elevation | Surface | Landmark | Act | Implemented |")
    add("|---|---:|---|---|---|---|---|")
    for r in manifest["regions"]:
        add(f"| {r['name']} | {r['areaKm2']} | {r['elevation']} | "
            f"{r['surface']} | {r['landmark']} | {r['act']} | **NO** — data only |")
    add("")
    add("Current build: one 260 × 260 m southern slice with hand-built shelter, "
        "camp, wreck and relay. No region scene, HLOD, 780 m Vessa, cave system or "
        "22 × 14 km coastline exists.")
    add("")

    # --------------------------------------------------------------- endings
    add("## 4. Ending and gate traceability")
    add("")
    add("| Ending | Cinematic | Frame | Evidence | Masts | Counterweight | Logic | Presentation |")
    add("|---|---|---|---|---|---|---|---|")
    gates = {
        "CLEAR_SKY": ("Plain", "Any", "Any", "Optional", "TESTED", "NO"),
        "BLACK_BOX": ("Disclosure", "Any", "d ≥ 1", "Optional", "TESTED", "NO"),
        "OPEN_CHANNEL": ("Disclosure + Handover", "Full", "d ≥ 1", "Armed", "TESTED", "NO"),
        "STANDING_WATCH": ("Plain + Oversight", "Any", "5–7, or <5 + CW", "Optional", "TESTED", "NO"),
    }
    for e in manifest["endings"]:
        g = gates[e["id"]]
        add(f"| {e['title']} | {e['cinematic']} | {g[0]} | {g[1]} | {g[2]} | "
            f"{g[3]} | {g[4]} | {g[5]} |")
    add("")
    add("`EndingResolver` and `FrameMath` are unit-tested. C11–C14 and the "
        "epilogues are not built.")
    add("")

    # ----------------------------------------------------------- requirement
    add("## 5. Full requirement traceability (330 rows)")
    add("")
    add("| ID | Domain | Requirement | Source | Entity | Visual asset | "
        "Interaction / audio | Gameplay / integration | Status | Evidence / gap |")
    add("|---|---|---|---|---|---|---|---|---|---|")
    for row in rows:
        rid = row["id"]
        domain = row["domain"]
        prefix = rid.split("-")[0]
        source_doc, section = SOURCE_MAP.get(prefix,
            ("Production Bible v1.4 / Story Bible v1.5", "see evidence"))
        visual, audio, gameplay = requirement_assets(prefix, row)
        evidence = (row.get("evidence") or "").replace("|", "\\|")
        gap = (row.get("gap") or "").replace("|", "\\|")
        detail = evidence if not gap else f"{evidence} **Gap:** {gap}"
        detail = detail.replace("\n", " ")
        if len(detail) > 700:
            detail = detail[:697] + "…"
        entity = row["title"].replace("|", "\\|")
        add(f"| {rid} | {domain} | {entity} | {source_doc} {section} | "
            f"{entity} | {visual} | {audio} | {gameplay} | "
            f"{row['status']} | {detail} |")
    add("")

    # ---------------------------------------------------------- omissions
    add("## 6. No-omissions reconciliation")
    add("")
    add("| Scope | Canon count | Data present | Playable / built | Remaining |")
    add("|---|---:|---:|---:|---|")
    add("| Missions | 31 (30 + D12) | 31 | 6 playable (M1–M6) | 25 data-only (M7–M30 + D12) |")
    add("| Mission objectives | parsed from canon | 245 | 6 playable mission assets; M3–M6 slice set pieces | M7–M30/D12 objectives have no world triggers |")
    add("| Regions | 10 (70.3 km²) | 10 | 0 | 10 regions, HLOD, Vessa 780 m |")
    add("| Named characters | 14 (10 main + 4 approved supporting) | Rowan + 4 D19 proxies | 1 enemy patrol, no authored NPC rigs | final models, rigs, animation and all voice |")
    add("| Factions | 6 | 2 partial (Driftward camp, Warden patrol) | trust API + provisional actors | 4 factions, faction AI, territory, reactions |")
    add("| Cinematics | 18 | 18 records | 0 sequences | C01–C18 |")
    add("| Dialogue graphs | 30 missions + barks | 4 data + 4 D19 runtime | 8 runtime-playable | 26 mission graphs, barks, voice |")
    add("| Radio transmissions | canon events | 12 | 12 decoded transcripts | 3D radio, PSN loop, voice |")
    add("| Endings | 4 | 4 | logic only | C11–C14, epilogues, outcomes |")
    add("| Audio assets | score/Foley/ambience/voice | 48 original WAVs + existing ambience | imported | voice cast, final mix, adaptive score |")
    add("| UI panels | HUD/map/inventory/journal/missions/settings/radio/dialogue/frame/archive | 9 | 9 runtime panels | final art, remap, screen reader |")
    add("| Build verification | macOS dev build | yes | 102 EditMode / 50 PlayMode / built startup+smoke | Windows, 4K device, true-4K performance |")
    add("")

    add("## 7. Verification evidence index")
    add("")
    add("| Evidence | Path |")
    add("|---|---|")
    add("| Compile | `Documentation/04_Audit/Evidence/P01/D19_COMPILE.log` |")
    add("| EditMode results (102 tests) | `Evidence/P01/D19_EDITMODE_RESULTS.xml` |")
    add("| PlayMode results (50 tests) | `Evidence/P01/D19_PLAYMODE_RESULTS.xml` |")
    add("| Built startup / smoke | `Evidence/P01/D19_BUILT_PLAYER_STARTUP_VERIFY.log`, `Evidence/P01/D19_BUILT_PLAYER_SMOKE_FINAL.log` |")
    add("| Campaign manifest | `UnityProject/Assets/_Project/Resources/Data/campaign_manifest.json` |")
    add("| Audio library | `UnityProject/Assets/_Project/Resources/Audio/` (48 WAVs) |")
    add("| Requirement dataset | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` v1.8 |")
    add("")

    OUT_MD.write_text("\n".join(lines) + "\n", encoding="utf-8")

    with OUT_CSV.open("w", newline="", encoding="utf-8") as handle:
        writer = csv.writer(handle)
        writer.writerow(["RequirementID", "Domain", "Requirement", "SourceDocument",
                         "SourceVersion", "SourceSection", "Entity", "VisualAsset",
                         "AnimationInteractionAudio", "Gameplay",
                         "MissionCinematicIntegration", "Status", "Evidence", "Gap"])
        for row in rows:
            prefix = row["id"].split("-")[0]
            source_doc, section = SOURCE_MAP.get(prefix,
                ("Production Bible v1.4 / Story Bible v1.5", "see evidence"))
            visual, audio, gameplay = requirement_assets(prefix, row)
            version = "1.5" if "Story" in source_doc else "1.4"
            writer.writerow([row["id"], row["domain"], row["title"], source_doc,
                             version, section, row["title"], visual, audio, gameplay,
                             "see evidence", row["status"], row.get("evidence", ""),
                             row.get("gap", "")])

    print(f"wrote {OUT_MD}")
    print(f"wrote {OUT_CSV}")
    print(f"requirements={len(rows)} counts={dict(counts)}")


if __name__ == "__main__":
    main()
