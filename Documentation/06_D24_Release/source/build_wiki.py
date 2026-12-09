#!/usr/bin/env python3
"""Generate the LAST SIGNAL project wiki as plain markdown.

Output: Documentation/06_D24_Release/wiki/*.md
Sources: canon_extract.json (approved canon) and the D24 character register.
Nothing here is invented: every paragraph is either canon text or an explicitly
labelled production/verification statement from the D24 audit record.
"""
import json, os, re, unicodedata

HERE = os.path.dirname(os.path.abspath(__file__))
CANON = json.load(open(os.path.join(HERE, "canon_extract.json"), encoding="utf-8"))
OUT = os.path.normpath(os.path.join(HERE, "..", "wiki"))
os.makedirs(OUT, exist_ok=True)

# ----------------------------------------------------------------- characters
# asset, canon role, age, height, status, canon heading prefix
CAST = [
    ("Rowan Hale", None, "Rowan (player)", "canon", "live rig", "living — player character", "D.1"),
    ("Noor Hale", "CHR_Noor", "Missing sibling, geophysicist", 34, "1.683 m", "living — held on the island", "D.2"),
    ("Marguerite Ostrander", "CHR_Ostrander", "Array Core director, antagonist", 58, "1.725 m", "living — antagonist", "D.3"),
    ("Lucan Strand", "CHR_Strand", "Warden commander", 47, "1.879 m", "living", "D.4"),
    ("Vanya Rook", "CHR_Kestrel", "Harrow Salvage leader", 39, "1.737 m", "living", "D.5"),
    ("Idris Maren", "CHR_Maren", "Deceased pilot, family friend", 51, "1.796 m", "**deceased** — flashback, recording and outcome text only", "D.6"),
    ("Nuwan Karunaratne", "CHR_Nuwan", "Tideline elder", 63, "1.674 m", "living", "D.7"),
    ("Isha Wren", "CHR_Isha", "Scout and skiff pilot", 29, "1.653 m", "living", "D.8"),
    ("Elan Ward", "CHR_Cantor", "Hollow Choir leader", 55, "1.756 m", "living", "D.9"),
    ("Old Pell", "CHR_Pell", "Optional mapmaker", 68, "1.622 m", "living — optional, appears in world at M8", "D.10"),
    ("Soren Vask", "CHR_Vask", "Warden XO, dissenter", 41, "1.817 m", "living", "D.11"),
    ("Miri Tal", "CHR_Miri", "Driftward medic", 32, "1.633 m", "living", "D.12"),
    ("Hal Pike", "CHR_Hal", "Salvage engineer", 44, "1.776 m", "living", "D.13"),
    ("Emilia Rusk", "CHR_Rusk", "Deceased resonance researcher", 57, "1.685 m", "**deceased** — evidence and outcome material only", "D.14"),
]


def slug(text):
    text = text.replace('"', "").replace("/", " ")
    text = unicodedata.normalize("NFKD", text).encode("ascii", "ignore").decode()
    text = re.sub(r"[^A-Za-z0-9]+", "-", text).strip("-")
    return text


def para(p):
    return p.strip()


# ------------------------------------------------------------------- missions
ACT_OF = {}
for i in range(1, 31):
    if i <= 6:
        ACT_OF[i] = "I — Survive"
    elif i <= 12:
        ACT_OF[i] = "II — Map the Silence"
    elif i <= 18:
        ACT_OF[i] = "III — The Island Listens"
    elif i <= 28:
        ACT_OF[i] = "IV — Who Controls the Signal"
    else:
        ACT_OF[i] = "V — One Last Chance"

RUNTIME_NOTE = {
    1: "Runtime-checked in D24: the built player loads M1, shows the wound objective and "
       "the cockpit panel prompt. Full M1 branch not replayed end to end.",
    7: "Runtime-checked: `-verifyD23` builds the seven dry stations, completes a real "
       "station objective, equips the Field Cutter and creates the Quiet Limit gauge.",
    30: "Runtime-checked: `-verifyD23` completes M30, writes `burst.completed` and the "
        "resolver starts ending C11. The other three endings are selected by prior choices.",
}

miss_pages = []
for m in CANON["missions"]:
    mid = m["id"]
    num = int(mid[1:])
    f = m["fields"]
    objectives = m.get("objectives") or []
    gameplay = m.get("gameplay") or []
    cutscenes = m.get("cutscenes") or []
    page = "Mission-%s-%s" % (mid, slug(m["title"]))
    miss_pages.append((mid, m["title"], page))

    lines = []
    lines.append("# %s — %s\n" % (mid, m["title"]))
    lines.append("> **Act %s** · %s\n" % (ACT_OF[num], "Canonical mission"))
    lines.append("## Purpose\n")
    lines.append(para(f.get("purpose", "")) + "\n")
    lines.append("## Summary\n")
    lines.append(para(f.get("summary", "")) + "\n")
    if f.get("opening"):
        lines.append("### Opening image\n")
        lines.append("> " + para(f["opening"]).replace("\n", " ") + "\n")
    if f.get("ending"):
        lines.append("### Closing image\n")
        lines.append("> " + para(f["ending"]).replace("\n", " ") + "\n")
    if objectives:
        lines.append("## Objectives\n")
        for o in objectives:
            lines.append("- %s" % o)
        lines.append("")
    if f.get("locations"):
        lines.append("## Locations\n\n%s\n" % para(f["locations"]))
    if f.get("characters"):
        lines.append("## Characters\n\n%s\n" % para(f["characters"]))
    if f.get("items"):
        lines.append("## Items\n\n%s\n" % para(f["items"]))
    if f.get("puzzles"):
        lines.append("## Puzzles and systems\n\n%s\n" % para(f["puzzles"]))
    if f.get("enemies"):
        lines.append("## Threats\n\n%s\n" % para(f["enemies"]))
    if f.get("choices"):
        lines.append("## Choices\n\n%s\n" % para(f["choices"]))
    if f.get("consequences"):
        lines.append("## State changes\n\n```text\n%s\n```\n" % para(f["consequences"]))
    if gameplay:
        lines.append("## Gameplay beats\n")
        for g in gameplay:
            lines.append("- %s" % g)
        lines.append("")
    if cutscenes:
        lines.append("## Cinematic beats\n")
        for c in cutscenes:
            lines.append("- %s" % c)
        lines.append("")
    if f.get("continuity"):
        lines.append("## Continuity that must not break\n\n%s\n" % para(f["continuity"]))

    lines.append("## Production status in D24\n")
    note = RUNTIME_NOTE.get(num,
        "Authored in the campaign data and part of the 30/30 mission chain that "
        "`-verifyD23` drives to completion. Not individually play-tested with a human "
        "in D24; mission variety is delivered through stations, items, events and "
        "dialogue rather than bespoke level geometry per mission.")
    lines.append(note + "\n")
    lines.append("Full mission record: "
                 "[D24 Mission and Campaign Report]"
                 "(https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/"
                 "Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).\n")

    prev_m = miss_pages[-2] if len(miss_pages) > 1 else None
    if prev_m:
        lines.append("---\n\nPrevious: [%s — %s](%s)" % (prev_m[0], prev_m[1].title(), prev_m[2]))
    nxt = CANON["missions"][num] if num < len(CANON["missions"]) else None
    if nxt:
        lines.append(" · Next: [%s — %s](Mission-%s-%s)" % (
            nxt["id"], nxt["title"].title(), nxt["id"], slug(nxt["title"])))
    lines.append("")
    open(os.path.join(OUT, page + ".md"), "w").write("\n".join(lines))

# ---------------------------------------------------------------- characters
by_prefix = {}
for c in CANON["characters"]:
    head = c["heading"]
    mobj = re.match(r"^(D\.\d+)\s", head)
    if mobj:
        by_prefix[mobj.group(1)] = c

char_pages = []
for name, asset, role, age, height, status, prefix in CAST:
    c = by_prefix.get(prefix)
    heading = c["heading"] if c else name.upper()
    page = "Character-" + slug(name)
    char_pages.append((name, page))
    secs = c["sections"] if c else {}
    order = c["section_order"] if c else []

    lines = ["# %s\n" % name]
    lines.append("> %s\n" % (role or heading.split("—")[-1].strip().title()))
    lines.append("| | |")
    lines.append("|---|---|")
    lines.append("| **Canon status** | %s |" % status)
    if age != "canon" and age is not None:
        lines.append("| **Age** | %s |" % age)
    if height:
        lines.append("| **Height** | %s |" % height)
    if asset:
        lines.append("| **D24 asset** | `%s` (prefab in `Resources/D24/Characters`) |" % asset)
    else:
        lines.append("| **D24 asset** | Player rig, built at runtime by the island builder |")
    lines.append("| **Built-player check** | PASS `-verifyD24` |")
    lines.append("")

    def dump(key, title=None):
        if key not in secs:
            return
        ps = [p for p in secs[key].get("paragraphs", []) if p.strip()]
        bs = [b for b in secs[key].get("bullets", []) if b.strip()]
        if not ps and not bs:
            return
        lines.append("## %s\n" % (title or key))
        for p in ps:
            lines.append(para(p) + "\n")
        for b in bs:
            lines.append("- %s" % b)
        if bs:
            lines.append("")

    dump("Biography")
    dump("Psychology")
    dump("Motivation")
    dump("Relationships")
    dump("Arc")
    dump("Behaviour in play")

    # spoiler block
    secret = secs.get("Secret", {})
    sp = [p for p in secret.get("paragraphs", []) if p.strip()]
    if sp:
        lines.append("<details>")
        lines.append("<summary><strong>Spoiler — the secret</strong></summary>\n")
        for p in sp:
            lines.append(para(p) + "\n")
        lines.append("</details>\n")

    dump("Voice")

    # production block
    lines.append("## How this character exists in D24\n")
    if asset:
        lines.append(
            "Rebuilt in Blender 4.5.17 LTS as `%s` and imported into Unity 6000.6.7f1 with "
            "an Animator, a runtime controller, a `LODGroup` with three skinned LOD meshes, "
            "eleven URP PBR materials and four facial shape keys (Blink, JawOpen, Smile, "
            "BrowRaise). Verified in the built player by `-verifyD24` (13/13 cast prefabs).\n" % asset)
    else:
        lines.append(
            "Rowan is the player rig, created at runtime by the island builder rather than "
            "loaded from Resources. The rig is verified live with an Animator, a runtime "
            "controller and a `SkinnedMeshRenderer`; it predates the D24 face pass and "
            "carries no D24 shape keys.\n")
    lines.append(
        "**Honest limit.** The D24 cast shares one P01 head and body topology. Identity comes "
        "from per-character face proportion profiles, garment builds, hair construction, "
        "colour and silhouette — not from unique sculpts, scanned likeness or licensed "
        "likeness rights. No voice performance or lip-sync take exists; dialogue is "
        "subtitle-led.\n")
    if asset:
        lines.append("Source: `Assets_Custom/Blender/D24/Characters/%s.blend` · "
                     "export: `Assets_Custom/Exports/D24/Characters/%s.fbx` · "
                     "render: `Documentation/04_Audit/Evidence/D24/Characters/CHR_%s_three_quarter.png`\n"
                     % (asset.replace("CHR_", ""), asset.replace("CHR_", ""),
                        asset.replace("CHR_", "").replace("Kestrel", "Kestrel").replace("Cantor", "Cantor")))

    lines.append("---\n")
    lines.append("See also: [Canonical cast](Canonical-Cast) · "
                 "[Character production status](Character-Production-Status)\n")
    open(os.path.join(OUT, page + ".md"), "w").write("\n".join(lines))

# --------------------------------------------------------------------- home
home = []
home.append("# LAST SIGNAL — project wiki\n")
home.append("**RK VANTAGE GAMES** · in association with **NEXUS FORGE** · "
            "**D24 release candidate, 8 December 2026**\n")
home.append("A single-player survival-mystery campaign set on a drowned island that "
            "decides who can be heard.\n")
home.append("## Start here\n")
home.append("| Page | What it covers |")
home.append("|---|---|")
home.append("| [Production status](Production-Status) | What is finished, what is not, and why |")
home.append("| [Verification](Verification) | The 41/41, 14/14, 110/110 and checksum results |")
home.append("| [Canonical cast](Canonical-Cast) | All fourteen characters in one table |")
home.append("| [Character production status](Character-Production-Status) | How the cast was built, and its quality boundary |")
home.append("| [Startup and menu](Startup-and-Menu) | Three idents, the realtime island menu, controls |")
home.append("| [Campaign structure](Campaign-Structure) | Five acts, M1–M30, four endings |")
home.append("| [Audio and licence](Audio-and-Licence) | Every shipped sound and every third-party asset |")
home.append("| [Builds and platforms](Builds-and-Platforms) | Windows x64, macOS Intel, Apple Silicon |")
home.append("| [Defects and gaps](Defects-and-Gaps) | Open items and held limitations |")
home.append("")
home.append("## Characters\n")
home.append("| Character | Role | Status | Page |")
home.append("|---|---|---|---|")
for name, asset, role, age, height, status, prefix in CAST:
    st = status.split("—")[0].strip()
    home.append("| %s | %s | %s | [Open](Character-%s) |" % (name, role or "Player character", st, slug(name)))
home.append("")
home.append("## Missions\n")
home.append("| Act | Missions |")
home.append("|---|---|")
for act in ["I — Survive", "II — Map the Silence", "III — The Island Listens",
            "IV — Who Controls the Signal", "V — One Last Chance"]:
    items = ["[%s %s](%s)" % (mid, t.title(), p) for mid, t, p in miss_pages if ACT_OF[int(mid[1:])] == act]
    home.append("| %s | %s |" % (act, " · ".join(items)))
home.append("")
home.append("## Source of truth\n")
home.append("This wiki is generated from `canon_extract.json` (the approved story bible) and "
            "the D24 audit record, so it cannot drift from the documents by accident. "
            "The full repository is at [Ridma-kithara/LAST-SIGNAL]"
            "(https://github.com/Ridma-kithara/LAST-SIGNAL).\n")
open(os.path.join(OUT, "Home.md"), "w").write("\n".join(home))

# ------------------------------------------------------------------ sidebar
sb = ["### LAST SIGNAL\n", "**D24 release candidate**\n"]
sb.append("- [Home](Home)")
sb.append("- [Production status](Production-Status)")
sb.append("- [Verification](Verification)")
sb.append("- [Campaign structure](Campaign-Structure)")
sb.append("- [Startup and menu](Startup-and-Menu)")
sb.append("- [Builds and platforms](Builds-and-Platforms)")
sb.append("- [Audio and licence](Audio-and-Licence)")
sb.append("- [Defects and gaps](Defects-and-Gaps)")
sb.append("")
sb.append("**Characters**")
for name, page in char_pages:
    sb.append("- [%s](%s)" % (name, page))
sb.append("")
sb.append("**Missions**")
for mid, title, page in miss_pages:
    sb.append("- [%s](%s)" % (mid, page))
open(os.path.join(OUT, "_Sidebar.md"), "w").write("\n".join(sb))

open(os.path.join(OUT, "_Footer.md"), "w").write(
    "LAST SIGNAL · RK VANTAGE GAMES / NEXUS FORGE · D24 release candidate · "
    "8 December 2026 · [source](https://github.com/Ridma-kithara/LAST-SIGNAL)\n")

print("characters", len(char_pages), "missions", len(miss_pages))
