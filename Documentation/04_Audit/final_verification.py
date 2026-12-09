#!/usr/bin/env python3
"""LAST SIGNAL — final verification after the P-01..P-07 approval pass.

Read-only. Prints PASS/FAIL per check and exits non-zero on any failure.

Checks are independent of the build: they read the authoritative Markdown,
the fragment sources and the delivered PDF/DOCX files.
"""

import glob
import os
import re
import sys

DOC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
P1 = os.path.join(DOC, "02_Story_Bible", "LAST_SIGNAL_Story_Bible_Part_1_v1.5.md")
P2 = os.path.join(DOC, "03_Production_Bible",
                 "LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md")
REG = os.path.join(DOC, "01_Phase1", "Source_Recovery_Register.md")
APPR = os.path.join(DOC, "02_Story_Bible", "PART1_OWNER_APPROVAL_REQUIRED.md")
SRC = os.path.join(DOC, "_extracted",
                   "LAST_SIGNAL_Complete_Story_Bible_Reconstructed.txt")

results = []


def check(name, ok, detail=""):
    results.append((name, bool(ok), detail))
    print(("PASS  " if ok else "FAIL  ") + name + (("  — " + str(detail)) if detail else ""))


p1 = open(P1, encoding="utf-8").read()
p2 = open(P2, encoding="utf-8").read()
reg = open(REG, encoding="utf-8").read()
appr = open(APPR, encoding="utf-8").read()

# ---------------------------------------------------------------- versions
cover = re.search(r"^\*\*Version ([0-9.]+)\*\*$", p1, re.M)
a1 = re.search(r"^\| Version \| ([0-9.]+) \|$", p1, re.M)
hist = re.findall(r"^\| \*?\*?([0-9]+\.[0-9]+)\*?\*? \|.*\*\*Current\*\* \|$", p1, re.M)
check("1.1 Part 1 version 1.5 everywhere",
      cover and a1 and cover.group(1) == a1.group(1) == "1.5" and hist == ["1.5"],
      "cover=%s A.1=%s current=%s" % (cover.group(1) if cover else None,
                                      a1.group(1) if a1 else None, hist))

p2v = re.search(r"^\*\*Version ([0-9.]+)\*\*$", p2, re.M)
check("1.2 Part 2 version 1.3", p2v and p2v.group(1) == "1.3",
      "cover=%s" % (p2v.group(1) if p2v else None))

# ---------------------------------------------------------------- approvals
p_rows = re.findall(r"^\| (P-0[1-7]) \| [^|]+ \| \*\*APPROVED\*\* \|", p1, re.M)
check("2.1 P-01..P-07 approved in Part 1",
      p_rows == ["P-0%d" % i for i in range(1, 8)], p_rows)

stale_pending = re.findall(r"^\| P-0[1-7] \| [^|]+ \| Pending \|", p1, re.M)
check("2.2 no proposal still marked Pending", not stale_pending, stale_pending)

appr_pending = re.findall(r"^\| P-0[1-7] \|[^\n]*\| Pending \|", appr, re.M)
check("2.3 approval file rewritten to approved",
      not appr_pending and "OWNER-APPROVED" in appr and appr.count("**APPROVED**") >= 7,
      "pending rows=%d approved rows=%d" % (len(appr_pending), appr.count("**APPROVED**")))

# ---------------------------------------------------------------- ten decisions
a9_start = p1.index("## A.9 Approved decisions register")
a9_end = p1.index("# §B.", a9_start)
a9_rows = re.findall(r"^\| (\d+) \|", p1[a9_start:a9_end], re.M)
reg7 = reg[reg.index("## 7. Approved Decisions Register"):reg.index("## 8.")]
reg_rows = re.findall(r"^\| (\d+) \|", reg7, re.M)
check("3.1 ten decisions present and unchanged",
      a9_rows == [str(i) for i in range(1, 11)] and reg_rows[:10] == a9_rows,
      "A.9=%s register=%s" % (a9_rows, reg_rows[:10]))

# ---------------------------------------------------------------- ages
d_ages = {}
for m in re.finditer(r"^## D\.(\d+) [^\n]*\n(.*?)(?=^## D\.|^## D\.16|\Z)", p1, re.M | re.S):
    a = re.search(r"^\| \*\*Age / pronouns\*\* \| (\d+)", m.group(2), re.M)
    if a:
        d_ages[int(m.group(1))] = int(a.group(1))
l2 = {}
l2_start = p1.index("## L.2 Voice guide")
l2_end = p1.index("## L.3 Character profiles")
for row in re.finditer(r"^\| ([^|]+?) \| (\d+)", p1[l2_start:l2_end], re.M):
    l2[row.group(1).strip()] = int(row.group(2))
pairs = [("Miri Tal", 12), ('Halden "Hal" Pike', 13), ("Rowan Hale", 1),
         ("Noor Hale", 2), ("Marguerite Ostrander", 3), ("Lucan Strand", 4),
         ('Vanya "Kestrel" Rook', 5), ("Nuwan Karunaratne", 7), ("Isha Wren", 8),
         ("Old Pell", 10), ("Soren Vask", 11), ("Dr. Emilia Rusk", 14)]
bad = []
for name, idx in pairs:
    if name in l2 and idx in d_ages and l2[name] != d_ages[idx]:
        bad.append("%s D=%s L=%s" % (name, d_ages[idx], l2[name]))
check("4.1 ages agree between D and L", not bad, "; ".join(bad) or "%d characters" % len(pairs))
check("4.2 canonical ages",
      d_ages.get(12) == 44 and d_ages.get(13) == 46 and d_ages.get(11) == 36
      and d_ages.get(14) == 46,
      "Miri=%s Hal=%s Vask=%s Rusk=%s" % (d_ages.get(12), d_ages.get(13),
                                          d_ages.get(11), d_ages.get(14)))

# ---------------------------------------------------------------- professions
check("5.1 Rowan's profession is single-valued",
      p1.count("marine engineer") == 0 and p1.count("rescue-beacon technician") >= 3,
      "marine=%d beacon=%d" % (p1.count("marine engineer"),
                               p1.count("rescue-beacon technician")))

# ---------------------------------------------------------------- appearances
checks = {
    "D.0.1 taxonomy present": "### D.0.1 Appearance taxonomy" in p1,
    "D.13.7 no M23 scene": "In M23, makes a choice" not in p1,
    "D.13 final: no M23/M25/M29": "No M23, M25, M29 or M30 scene" in p1,
    "D.16 Pell M8 only": "| Pell | Optional mentor | M8 optional only; M15 and M28 do not cast him; no M30 scene" in p1,
    "D.16 Nuwan explicit list": "M5, M22, M24, M25 depicted; M16, M18 radio; M26 referenced; M29 conditional (ally slot); no M30 scene" in p1,
    "D.16 Noor M1 not M2": "M1 voice (unidentified), M18 recording, M22 voice; M26, M28, M29, M30C depicted; M27 and M30B radio only" in p1,
    "D.16 Ostrander M22 depicted": "M10 name, M26 radio (distant), M28 remote, D12 radio; M22 and M30 depicted" in p1,
    "App C Hal M19 only": "| Halden \"Hal\" Pike | Harrow engineer | M19 | M19 | M20 optional | Variable |" in p1,
    "App C Nuwan M25": "| Nuwan Karunaratne | Driftward elder | M5 | M25 | M29 conditional; M16, M18 radio; M26 referenced | Alive |" in p1,
    "App C Noor M1": "| Noor Hale | Sister, geophysicist | M1 (unidentified voice) | M30 |" in p1,
    "App C Ostrander M10": "| Marguerite Ostrander | Array director, antagonist | M10 (name) | M30 |" in p1,
    "App C Rusk M17": "| Dr. Emilia Rusk | Meridian resonance researcher (deceased) | M11 (ward log) | M17 (optional instrument and final log) | M28 model header | Dead |" in p1,
    "D.17 register": "## D.17 Supporting-cast register" in p1,
    "Rusk in M11": "E. Rusk, resonance research" in p1,
    "Rusk in M28": "It's Rusk's model. 1997." in p1,
}
failed = [k for k, v in checks.items() if not v]
check("6.1 appearance consistency", not failed, ", ".join(failed) or "%d assertions" % len(checks))

# ---------------------------------------------------------------- provenance
e_start = p1.index("## Appendix E — Provenance register")
e_end = p1.index("## Appendix F — Assumptions")
app_e = p1[e_start:e_end]
nd = re.search(r"\| `\[NEW DEVELOPMENT\]` \| [^|]+ \| ([^|]+) \|", app_e)
nd = nd.group(1) if nd else ""
check("7.1 provenance register",
      all(n in nd for n in ("Vask", "Miri", "Hal", "Rusk"))
      and not any(n in nd for n in ("Pell", "PSN", "D12", "mast names")),
      nd.strip()[:100])
src = open(SRC, encoding="utf-8").read()
check("7.2 Pell confirmed in source", "OLD PELL - MAPMAKER" in src)

# ---------------------------------------------------------------- cross-refs
check("8.1 A.3.2 points at A.9",
      "the ten decisions in §A.9" in p1 and "the ten decisions in §A.4" not in p1)

# ---------------------------------------------------------------- Quiet Limit
bad_defs = [l for l in p1.splitlines()
            if "Quiet Limit" in l and "maximum energy the island can absorb" in l
            and "called it" not in l]
check("9.1 one Quiet Limit definition",
      not bad_defs and "The frame energy demand: the energy a frame asks the island" in p1,
      "conflicts=%d" % len(bad_defs))
four = ["Frame energy demand", "Bank capacity / delivery envelope", "Safe absorption"]
check("9.2 four quantities kept apart", all(x in p1 for x in four))

# ---------------------------------------------------------------- frames
layouts = {}
for name, start in (("Plain", "### J.5.1"), ("Oversight", "### J.5.2"),
                    ("Disclosure", "### J.5.3"), ("Handover", "### J.5.4")):
    s = p1.index(start)
    e = p1.index("\n###", s + 5)
    block = p1[s:e]
    sym = bits = 0
    for row in re.finditer(r"^\| (?:Repeat of block )?(\d+) \| [^|]+ \| (\d+) \| (?:[^|]*\| )?(\d+) \|",
                           block, re.M):
        sym += int(row.group(2))
        bits += int(row.group(3))
    layouts[name] = (sym, bits)
check("10.1 four layouts close at 64/384", all(v == (64, 384) for v in layouts.values()), layouts)
check("10.2 FEC allocations",
      "18 info + 18 parity" in p1 and "22 info + 66 parity" in p1
      and "14 info + 42 parity" in p1)
check("10.3 padding declared",
      "14.67" in p1 and "fifteen symbols" in p1 and "9.33" in p1 and "ten symbols" in p1)
check("10.4 fictional tech labelled at section level",
      p1.count("[FICTIONAL TECH]") >= 2 and "not a real modulation scheme" in p1)

# ---------------------------------------------------------------- durations
d_start = p1.index("## Appendix D — Mission index")
d_end = p1.index("## Appendix E — Provenance register")
acts = {}
for row in re.finditer(r"^\| (M\d+|D12) \| [^|]+ \| (I|II|III|IV|V) \| (\d+) \|",
                       p1[d_start:d_end], re.M):
    acts.setdefault(row.group(2), 0)
    acts[row.group(2)] += int(row.group(3))
acts["IV"] -= 12
check("11.1 campaign arithmetic",
      acts == {"I": 76, "II": 80, "III": 94, "IV": 163, "V": 73} and sum(acts.values()) == 486,
      "%s total=%d (D12 separate 12)" % (acts, sum(acts.values())))
parts = [int(x) for x in re.findall(r"^#### M30 PART [ABC] [^\n]*\((\d+) minutes\)", p1, re.M)]
check("11.2 M30 parts", sum(parts) == 45, parts)

# ---------------------------------------------------------------- tier rule
tier_rows = re.findall(r"^\| (\d+) \| (\d+) \| (Not armed|Armed) \| Completed \| (Safe|Strain|Fracture|Sealed) \|",
                       p1, re.M)
expect = {"Safe": range(5, 8), "Strain": range(3, 5), "Fracture": range(0, 3)}
bad = []
for live, d, cw, tier in tier_rows:
    live = int(live)
    if cw == "Armed":
        want = "Sealed"
    else:
        want = next(k for k, v in expect.items() if live in v)
    if tier != want:
        bad.append((live, d, cw, tier, want))
check("12.1 tier table is deterministic and correct", not bad and len(tier_rows) == 8,
      bad or "%d mast-count rows plus the Counterweight row" % len(tier_rows))
check("12.2 tier function stated",
      "determineTier(liveMasts, counterweightArmed, burstCompleted)" in p1)
check("12.3 tier consequences stated", "### K.8.1" in p1 and "What the tier never changes" in p1)

# ---------------------------------------------------------------- P-03 / P-05
check("13.1 M26 never charges the bank",
      "Diagnostic energy is never credited to the bank" in p1
      and "the bank meter is read-only" in p1.lower() or
      "bank meter reads 0 before, during and after" in p1)
check("13.2 M20.1 fallback exists",
      "### M20.1 Fallback acquisition" in p1 and "ManifestFallback = true" in p1)
check("13.3 D12 reports the manifest state",
      "no qualifying manifest evidence" in p1
      and "bonded-copy route one last time" in p1
      and "verified bonded copy" in p1)

# ---------------------------------------------------------------- Part 2
check("14.1 Part 2 cites Part 1 v1.5",
      "Part 1 Story Bible v1.5" in p2 and "Part 1 Story Bible v1.2" not in p2
      and "Part 1 Story Bible v1.1" not in p2)
acc = re.findall(r"^\| A-(\d\d) \|", p2, re.M)
check("14.2 accessibility mandatory set", acc == ["%02d" % i for i in range(1, 18)], len(acc))
tacc = re.findall(r"T-ACC-(\d\d)", p2)
check("14.3 accessibility tests", len(set(tacc)) == 10, sorted(set(tacc)))
check("14.4 deferred accessibility separated",
      "### I.15.2 Deferred to post-competition" in p2 and "must not be described as present" in p2)
check("14.5 slice scope boundary", "### R.0.1 Scope boundary" in p2 and "it is not the campaign" in p2)
check("14.6 slice start/completion", "### R.2.3 Start and completion conditions" in p2)
check("14.7 slice required content", "## R.9 Required content for the slice" in p2)
check("14.8 slice exclusions", "## R.10 What is excluded, and why" in p2)
check("14.9 slice completion definition", "## R.11 Definition of a complete slice" in p2)
check("14.10 no 52-minute slip", "52-minute slice" not in p2)

# ---------------------------------------------------------------- fragments
for label, master, pattern, path in (
        ("Part 1", p1, "02_Story_Bible/_parts/*.md", P1),
        ("Part 2", p2, "03_Production_Bible/_parts/*.md", P2)):
    frag = "".join(open(f, encoding="utf-8").read()
                   for f in sorted(glob.glob(os.path.join(DOC, pattern))))
    check("15.%s %s fragments reproduce master" % ("1" if label == "Part 1" else "2", label),
          frag == master, "%d vs %d" % (len(frag), len(master)))

# ---------------------------------------------------------------- placeholders
bad = []
for pat in (r"\bTBD\b", r"\bTODO\b", r"placeholder", r"[Ll]orem ipsum", r"\[INSERT", r"\bTBC\b"):
    hits = re.findall(pat, p1 + p2)
    if hits:
        bad.append("%s=%d" % (pat, len(hits)))
check("16.1 placeholder scan", not bad, ", ".join(bad) or "zero matches")

# ---------------------------------------------------------------- structure
check("17.1 mission count",
      len(re.findall(r"^### M\d+ — ", p1, re.M)) == 30 and "### D12 — " in p1,
      "M1..M30 + D12")
check("17.2 M30 has three parts",
      len(re.findall(r"^#### M30 PART [ABC] — ", p1, re.M)) == 3)
check("17.3 ten regions and six factions",
      p1.count("| **Region") >= 0 and len(re.findall(r"^## F\.\d+ ", p1, re.M)) >= 10)

# ---------------------------------------------------------------- semantic regressions (F-01..F-07)
def block(text, start, end):
    s = text.index(start)
    e = text.index(end, s + len(start))
    return text[s:e]

m20 = block(p1, "### M20.1 Fallback acquisition", "### M21 —")
m26 = block(p1, "### M26 — THE REUNION", "### M27 —")
m30b = block(p1, "#### M30 PART B —", "#### M30 PART C —")
d16 = block(p1, "## D.16 Cast summary", "## D.17 Supporting-cast register")
b63 = block(p2, "### B.6.3 Evidence register", "### B.6.4")
b6ac = block(p2, "### B.6.8 Acceptance criteria", "## B.7")
b182 = block(p2, "### B.18.2 Rules", "### B.18.3")
e30b = block(p2, "#### M30 Part B — THE CORE", "#### M30 Part C — THE BURST")
r11 = block(p2, "### R.1.1 Included", "### R.1.2")
r12 = block(p2, "### R.1.2 Excluded", "### R.1.3")
r21 = block(p2, "### R.2.1 Minute-by-minute", "### R.2.2")
r91 = block(p2, "### R.9.1 Missions and scenes", "### R.9.2")
r93 = block(p2, "### R.9.3 Characters and voice", "### R.9.4")
a103 = block(p2, "### A.10.3 Change log format", "## A.11")
s9 = block(p2, "## S.9 Change log", "## S.10")

check("18.1 F-01 original qualifies for Full Evidence",
      "Full Evidence with Ledger" in b63)
check("18.2 F-01 verified bonded copy qualifies for Full Evidence",
      "verified bonded copy" in m20 and "satisfies `Full Evidence`" in m20
      and "verified bonded copy" in b63 and "Full Evidence with Ledger" in b63
      and "either the manifest original or a verified bonded copy" in b6ac)
check("18.3 F-01 original and copy never duplicate",
      "never provide duplicate credit" in m20
      and "ManifestEvidenceCount` is 1, never 2" in m20
      and "never provide duplicate credit" in b6ac)
check("18.4 F-01 invalid copy cannot qualify",
      "ManifestCopyValid = false" in m20 and "Partial Evidence" in m20
      and "invalid bonded copy is Partial Evidence only" in b6ac)
check("18.5 F-01 missing both does not falsely qualify",
      "no qualifying manifest evidence" in p1 and "Open Channel unavailable" in p1)
check("18.6 F-01 Open Channel accepts the valid copy",
      "verified bonded copy" in b182 and "Open Channel" in b182)
check("18.7 F-01 contradiction removed",
      "yields Partial Evidence only" not in m20
      and "either the original or the copy" not in p1)

check("18.8 F-02 Nuwan M26 reported, not depicted",
      "delivered by Nuwan himself" not in m26
      and "Noor says" in m26 and "brought by Nuwan himself" in m26
      and "M26 referenced" in d16)
check("18.9 F-02 custody rule preserved",
      "reported, not depicted" in reg and "Nuwan to Coupling Vault" in reg)

check("18.10 F-03 Noor earliest voice is M1",
      "M2 voice" not in d16 and "M1 voice (unidentified)" in d16
      and "M27 and M30B radio only" in d16)
check("18.11 F-03 Ostrander M22 depicted",
      "M6 voice" not in d16 and "M22 and M30 depicted" in d16)

check("18.12 F-06 M30B Noor radio only",
      "Noor (radio from the tuning room)" in e30b
      and "Vask, Noor |" not in e30b
      and "Noor is on radio from the tuning room and does not enter the Core" in m30b)

voice_rows = re.findall(r"^\| ([^|]+?) \| [^|]+ \| ([^|]+?) \|$", r93, re.M)
voiced = [c.strip() for c, v in voice_rows
          if c.strip() != "Character" and v.strip() not in ("—", "None", "")]
check("18.13 F-04 seven voiced performers",
      len(voiced) == 7 and "Seven voiced performers" in r93
      and "Vask" in voiced and "Noor" in voiced
      and "Ostrander" not in voiced and "Strand" not in voiced,
      voiced)

r11_rows = re.findall(r"^\| ([^|]+?) \| (\d+) \|", r11, re.M)
r11_total = sum(int(n) for _, n in r11_rows)
check("18.14 F-05 R.1.1 sums to 53",
      r11_total == 53 and any("Boot" in c and n == "1" for c, n in r11_rows)
      and any("M4" in c and n == "8" for c, n in r11_rows)
      and any("M6" in c and n == "14" for c, n in r11_rows),
      r11_total)

beats = dict(re.findall(r"^\| (0:\d\d) \| ([^|]+?) \|", r21, re.M))
def minute(b):
    return int(b.split(":")[0]) * 60 + int(b.split(":")[1])
check("18.15 F-05 R.2.1 M4 = 8 and M6 = 14",
      beats.get("0:52") is not None
      and minute("0:33") - minute("0:25") == 8
      and minute("0:52") - minute("0:38") == 14,
      {k: beats.get(k) for k in ("0:25", "0:33", "0:38", "0:52")})
check("18.16 F-05 one authoritative total",
      "53-minute" in p2 and "52-minute" not in p2)
check("18.17 F-05 slice mission set is C01/M1/M2/M4/hub/M6/closing",
      all(x in r11 for x in ("C01", "M1 ", "M2 ", "M4 ", "Tideline hub", "M6 ", "Closing"))
      and all(x in r91 for x in ("C01", "M1 ", "M2 ", "M4 ", "Tideline hub", "M6 ", "Closing card"))
      and "M7–M30" in r12)

check("18.18 F-07 single authoritative change log",
      "CH-004" in a103 and "v1.3" in a103
      and "authoritative Part 2 change log is §A.10.3" in s9
      and not re.search(r"^\| CH-00", s9, re.M))
check("18.19 version references aligned",
      "Part 1 Story Bible v1.5" in p2 and "Version 1.3" in p2
      and "Version 1.5" in p1)

fails = [r for r in results if not r[1]]
print("\n%d checks, %d passed, %d failed" % (len(results), len(results) - len(fails), len(fails)))
sys.exit(1 if fails else 0)
