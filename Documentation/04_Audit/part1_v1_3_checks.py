#!/usr/bin/env python3
"""Part 1 v1.3 automated verification (historical).

This script checks the archived v1.3 master in 02_Story_Bible/_superseded/.
It is retained so that the v1.3 release remains reproducible. The current
release suite is final_verification.py.

Read-only. Prints PASS/FAIL for each check. Exit code 1 if any check fails.
"""

import os
import re
import sys

DOC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
P1 = os.path.join(DOC, "02_Story_Bible", "_superseded",
                    "LAST_SIGNAL_Story_Bible_Part_1_v1.3.md")
REG = os.path.join(DOC, "01_Phase1", "Source_Recovery_Register.md")
APPR = os.path.join(DOC, "02_Story_Bible", "PART1_OWNER_APPROVAL_REQUIRED.md")

results = []


def check(name, ok, detail=""):
    results.append((name, ok, detail))
    print(("PASS  " if ok else "FAIL  ") + name + (("  — " + detail) if detail else ""))


text = open(P1, encoding="utf-8").read()
lines = text.splitlines()

# ---------------------------------------------------------------- 1 version
cover = re.search(r"^\*\*Version ([0-9.]+)\*\*$", text, re.M)
a1 = re.search(r"^\| Version \| ([0-9.]+) \|$", text, re.M)
hist = re.findall(r"^\| \*?\*?([0-9]+\.[0-9]+)\*?\*? \|.*Current\*\*? \|$", text, re.M)
check("1 version consistency",
      cover and a1 and cover.group(1) == a1.group(1) == "1.3" and hist == ["1.3"],
      "cover=%s A.1=%s current=%s" % (cover.group(1) if cover else None,
                                      a1.group(1) if a1 else None, hist))

# ---------------------------------------------------------------- 2 ages
d_ages = {}
for m in re.finditer(r"^## D\.(\d+) [^\n]*\n(.*?)(?=^## D\.|\Z)", text, re.M | re.S):
    a = re.search(r"^\| \*\*Age / pronouns\*\* \| (\d+)", m.group(2), re.M)
    if a:
        d_ages[int(m.group(1))] = int(a.group(1))
l2 = {}
for row in re.finditer(r"^\| ([A-Z][^|]+?) \| (\d+) \|", text, re.M):
    name, age = row.group(1).strip(), int(row.group(2))
    if 20 < age < 80:
        l2[name] = age
pairs = [("Miri Tal", 12), ("Halden \"Hal\" Pike", 13), ("Rowan Hale", 1), ("Noor Hale", 2),
         ("Marguerite Ostrander", 3), ("Lucan Strand", 4), ("Vanya \"Kestrel\" Rook", 5),
         ("Nuwan Karunaratne", 7), ("Isha Wren", 8), ("Old Pell", 10), ("Soren Vask", 11)]
bad = []
for name, idx in pairs:
    if name in l2 and idx in d_ages and l2[name] != d_ages[idx]:
        bad.append("%s D=%s L=%s" % (name, d_ages[idx], l2[name]))
check("2 character ages", not bad, "; ".join(bad) or "%d characters cross-checked" % len(pairs))

# ---------------------------------------------------------------- 3 profession
marine = text.count("marine engineer")
beacon = text.count("rescue-beacon technician")
check("3 profession consistency", marine == 0 and beacon >= 3,
      "marine engineer=%d, rescue-beacon technician=%d" % (marine, beacon))

# ---------------------------------------------------------------- 4 appearances
checks = {
    "D.4 Strand": "M29, guaranteed" in text and "M30: conditional reference only" in text,
    "D.5 Kestrel": "M19–M20, guaranteed" in text and "No M22, M23 or M30 scene" in text,
    "D.10 Pell M28": re.search(r"^\| \*\*Final appearance\*\* \| Optional, M28 \|$", text, re.M) is not None,
    "D.12 Miri M29": "M29, as a Driftward defender" in text,
    "D.13 Hal": "M19, guaranteed" in text and 'M20, optional ("Hal (if present)")' in text,
    "Appendix C Pell M28": "| Old Pell | Surveyor, optional ally | M8 (optional) | M28 (optional) |" in text,
    "Appendix C Kestrel M20": "M20 (M29 conditional)" in text,
    "Appendix C Miri M29": "| Miri Tal | Driftward medic | M5 | M29 |" in text,
    "Appendix C Hal M19": "M19 (M20/M23 optional; M29 conditional)" in text,
    "Appendix C Strand": "M29 (M30 reference only)" in text,
    "D.16 rows": "M19–M20; M25/M29 conditional" in text and "M5–M23, M29" in text,
}
failed = [k for k, v in checks.items() if not v]
check("4 appearance consistency", not failed, ", ".join(failed) or "%d assertions" % len(checks))

# ---------------------------------------------------------------- 5 provenance
e_start = text.index("## Appendix E — Provenance register")
e_end = text.index("## Appendix F — Assumptions")
app_e = text[e_start:e_end]
newdev = re.search(r"\| `\[NEW DEVELOPMENT\]` \| [^|]+ \| ([^|]+) \|", app_e)
nd = newdev.group(1) if newdev else ""
ok = ("Vask" in nd and "Miri" in nd and "Hal" in nd and "Rusk" in nd
      and "Pell" not in nd and "PSN" not in nd and "D12" not in nd and "mast names" not in nd)
check("5 provenance register", ok, "new development row: " + nd.strip()[:90])
check("5b source confirms Pell",
      "OLD PELL - MAPMAKER" in open(os.path.join(DOC, "_extracted",
            "LAST_SIGNAL_Complete_Story_Bible_Reconstructed.txt"), encoding="utf-8").read())

# ---------------------------------------------------------------- 6 cross-refs
ok = ("A.9 Approved decisions register" in text
      and "the ten decisions in §A.9" in text
      and "the ten decisions in §A.4" not in text)
check("6 cross-reference", ok, "A.3.2 -> A.9")

# ---------------------------------------------------------------- 7 Quiet Limit
bad_defs = [l for l in lines if "Quiet Limit" in l and "maximum energy the island can absorb" in l
            and "called it" not in l]
canon = "The frame energy demand: the energy a frame asks the island to absorb" in text
check("7 Quiet Limit definition", not bad_defs and canon,
      "conflicting definitions=%d" % len(bad_defs))

# ---------------------------------------------------------------- 8 frame arithmetic
layouts = {}
for name, start in (("Plain", "### J.5.1"), ("Oversight", "### J.5.2"),
                    ("Disclosure", "### J.5.3"), ("Handover", "### J.5.4")):
    s = text.index(start)
    e = text.index("\n###", s + 5)
    block = text[s:e]
    sym = bits = 0
    for row in re.finditer(r"^\| (\d+) \| [^|]+ \| (\d+) \| (\d+) \|", block, re.M):
        sym += int(row.group(2))
        bits += int(row.group(3))
    layouts[name] = (sym, bits)
ok = all(v == (64, 384) for v in layouts.values())
check("8 frame arithmetic", ok, str(layouts))

# ---------------------------------------------------------------- 9 durations
d_start = text.index("## Appendix D — Mission index")
d_end = text.index("## Appendix E — Provenance register")
acts = {}
for row in re.finditer(r"^\| (M\d+|D12) \| [^|]+ \| (I|II|III|IV|V) \| (\d+) \|", text[d_start:d_end], re.M):
    acts.setdefault(row.group(2), 0)
    acts[row.group(2)] += int(row.group(3))
# D12 is listed under act IV but is separate
acts["IV"] -= 12
total = sum(acts.values())
ok = (acts == {"I": 76, "II": 80, "III": 94, "IV": 163, "V": 73} and total == 486)
check("9 mission durations", ok, "%s total=%d (D12 separate=12)" % (acts, total))
parts = [int(x) for x in re.findall(r"^#### M30 PART [ABC] [^\n]*\((\d+) minutes\)", text, re.M)]
check("9b M30 parts", sum(parts) == 45, "A+B+C=%s" % parts)

# ---------------------------------------------------------------- 10 ten decisions
reg = open(REG, encoding="utf-8").read()
reg7 = reg[reg.index("## 7. Approved Decisions Register"):reg.index("## 8.")]
decisions = re.findall(r"^\| (\d+) \|", reg7, re.M)
a9_start = text.index("## A.9 Approved decisions register")
a9_end = text.index("# §B.", a9_start)
a9 = re.findall(r"^\| (\d+) \|", text[a9_start:a9_end], re.M)
check("10 ten approved decisions", a9 == [str(i) for i in range(1, 11)] and len(decisions) >= 10,
      "A.9 rows=%s" % a9)

# ---------------------------------------------------------------- 11 seven proposals
appr = open(APPR, encoding="utf-8").read()
pending = re.findall(r"^### (P-0\d)", appr, re.M)
in_doc = re.findall(r"^\| (P-0\d) \|", text, re.M)
check("11 seven proposals pending", pending == ["P-0%d" % i for i in range(1, 8)]
      and in_doc == pending and text.count("| Pending |") >= 7,
      "approval file=%s, master=%s" % (pending, in_doc))

# ---------------------------------------------------------------- 12 placeholders
bad = []
for pat in (r"\bTBD\b", r"\bTODO\b", r"placeholder", r"[Ll]orem ipsum", r"\[INSERT", r"\bTBC\b",
            r"same as above", r"refer to previous", r"see above"):
    hits = re.findall(pat, text)
    if hits:
        bad.append("%s=%d" % (pat, len(hits)))
check("12 placeholder scan", not bad, ", ".join(bad) or "zero matches")

# ---------------------------------------------------------------- summary
fails = [r for r in results if not r[1]]
print("\n%d checks, %d passed, %d failed" % (len(results), len(results) - len(fails), len(fails)))
sys.exit(1 if fails else 0)
