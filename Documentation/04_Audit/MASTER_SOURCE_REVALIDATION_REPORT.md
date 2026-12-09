# LAST SIGNAL — MASTER SOURCE REVALIDATION REPORT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MSR-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | COMPLETE — OWNER DECISIONS REQUIRED |
| Scope | Revalidation of the authoritative source set, the 329-requirement audit, the official asset register, the visual evidence, the GAMORA evidence and Phase 7A readiness. |
| Authority | Audit/planning record. The Story Bible v1.5 and Production Bible v1.3 remain the authoritative canon; this report does not amend them. |
| Purpose | Establish what is true, what is stale, what is missing and what the owner must decide before Phase 7A. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only revalidation boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/`. Phase 7A has
> not been implemented.

## 1. Executive summary

The source set revalidates cleanly at the level of identity and integrity. The
two canonical Markdown sources are byte-identical to the signed Bible text, the
five final PDFs open and paginate at the recorded page counts, and the previous
329-requirement audit reconciles exactly to its dataset and future-phase
register. No project asset, Unity file, frozen scene, Story/Production Bible or
previous audit document was modified.

The revalidation does **not** produce a clean Phase 7A start. It produces a
precise one:

- **Canon authority is confirmed.** Story Bible v1.5 (`_build/part1.md`, SHA-256
  `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5`) and Production Bible v1.3 (`_build/part2.md`, SHA-256
  `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624`) are hash-identical to the frozen Markdown sources.
- **The 329/36/293 audit stands.** 329 requirements; 36 `VERIFIED_COMPLETE`;
  293 outstanding; the phase allocation sums exactly to 293.
- **Phase 7A has 45 requirements, none verified.** 26 `NOT_IMPLEMENTED`, 19
  `PARTIALLY_IMPLEMENTED`; 23 P0, 11 P1, 11 P2.
- **Phase 7A is dependency-inverted.** 33 of 45 have a direct non-7A
  dependency — 31 open, 2 only on already-verified items; 12 have only
  in-phase dependencies; 0 are dependency-free. Six dependency cycles touch
  7A and nine 7A requirements sit inside them.
- **The official asset position is 3 acquired + 1 not acquired.** Crate, cable
  and bridge are acquired, hashed, imported and hardened, but appear only in
  `AssetVerification.unity`, not in a playable scene.
- **Visual quality remains prototype-level.** Import success is not quality
  proof. The realistic/performance-balanced target is unmet.
- **The GAMORA amended brief omits the seven core requirements.** The original
  six-page brief remains the compliance source until written organiser
  clarification.
- **Owner decisions are required before implementation.** GOV-09, GOV-10,
  GOV-11, GOV-13 and the GOV-12 clarification, plus a Phase 7A sequencing
  decision.

### 1.1 Verdict

**MASTER REVALIDATION COMPLETE — OWNER DECISIONS REQUIRED.**

The revalidation is complete as an audit. The project is not complete, Phase 7A
is not implemented, and Phase 7A is not ready to start as a whole until the
owner decisions in `OWNER_DECISION_DOSSIER.md` are signed.

## 2. Method and authority

### 2.1 Evidence classes

| Class | What it proves | What it does not prove |
|---|---|---|
| Direct file evidence | A file exists with a recorded hash and content | That it runs or looks right |
| Execution evidence | A test or built-player run exercised the content | That every route or platform works |
| Visual evidence | A capture shows a stated view | That all views, states or distances meet the target |
| Canon text | The signed source says a thing | That the thing is implemented |
| Derived audit data | A requirement was inventoried and allocated | That the allocation is dependency-correct |
| Unavailable evidence | The gap is named and bounded | That the missing fact can be assumed |

### 2.2 Authority hierarchy

| Rank | Source | Authority | Use |
|---:|---|---|---|
| 1 | `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | Narrative canon | Characters, factions, regions, missions, endings, scale |
| 1 | `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | Production canon; subordinate to Part 1 on story | Budgets, systems, asset rules, architecture |
| 2 | `Documentation/Final/LAST_SIGNAL_Part_1_Story_Bible.pdf` / `.docx` | Signed render of v1.5 | Distribution and page reference |
| 2 | `Documentation/Final/LAST_SIGNAL_Part_2_Production_Bible.pdf` / `.docx` | Signed render of v1.3 | Distribution and page reference |
| 3 | `Documentation/Final/LAST_SIGNAL_Complete_Master_Document.pdf` | Combined reference | Navigation only |
| 3 | `Documentation/Final/LAST_SIGNAL_Registers_and_Compliance.pdf` | Registers/compliance reference | Cross-check only |
| 3 | `Documentation/Final/LAST_SIGNAL_Master_Audit.pdf` | Prior audit reference | Cross-check only |
| 4 | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` | Frozen audit dataset | 329-row status, phase, priority, dependencies |
| 5 | Project files (Unity, Blender, manifests) | Implementation evidence | What actually exists and runs |
| 6 | GAMORA S-04 / S-05 | Competition authority | Seven minimum requirements and source conflict |
| — | `Documentation/Final/FINAL_DELIVERY_REPORT.md` | **Stale, non-authoritative** | Do not use for current versions, pages or hashes |

The Production Bible states its own precedence rule: where it conflicts with
Part 1 on story, character, mission content or ending logic, Part 1 wins; where
it conflicts on implementation detail, Part 2 wins. The scale conflict in §4 is
therefore a real conflict, not something this report may resolve by fiat.

## 3. Source inventory and integrity

### 3.1 `Documentation/Final`

The directory contains **38 files including `.DS_Store`**: five PDFs, five DOCX
files, `FINAL_DELIVERY_REPORT.md`, and the `_build/` working tree. The five PDFs
open and paginate as follows:

| File | Format | Pages / version | Bytes | SHA-256 |
|---|---|---:|---:|---|
| `LAST_SIGNAL_Part_1_Story_Bible.pdf` | PDF | 163 | 5,097,191 | `8df98c334c819aa0c9e3aeee55f4b1e0c21a34d9889e9e0980349a9be8c33954` |
| `LAST_SIGNAL_Part_1_Story_Bible.docx` | DOCX | v1.5 | 262,652 | `532e404e76e5b0fc20614950c4a5f43fb1d6663153a1ffd1ff8da8be79f9ec9c` |
| `LAST_SIGNAL_Part_2_Production_Bible.pdf` | PDF | 196 | 6,742,425 | `4c1d718653283c854ff9e639f532245125eeb71a73e0a4feacbce430a9822147` |
| `LAST_SIGNAL_Part_2_Production_Bible.docx` | DOCX | v1.3 | 277,072 | `f0275368d870fd8bbf02456c0da74f0ef06e1948aaaf179ea399357c50472580` |
| `LAST_SIGNAL_Complete_Master_Document.pdf` | PDF | 360 | 11,573,345 | `b059678acd73e108129962689ea89a6de2e70537d50adad52ded5518c3eb4ab3` |
| `LAST_SIGNAL_Complete_Master_Document.docx` | DOCX | combined | 501,288 | `8a05158c9140a8b9a77faa9af0a7b89eaac1e52ac2d374bba4bc846d92ee2dc6` |
| `LAST_SIGNAL_Master_Audit.pdf` | PDF | 58 | 2,691,238 | `47d1af5127c7c0fccf8775881c95bb7c66393f7aaaee996f6692a16e6963a13e` |
| `LAST_SIGNAL_Master_Audit.docx` | DOCX | audit | 125,917 | `a9204c5b623ebc47f2daa39968572228d1f9bfa682870ac2f5f60dc55e88eabb` |
| `LAST_SIGNAL_Registers_and_Compliance.pdf` | PDF | 53 | 2,164,032 | `cdcc0581cc9db90c0aafbac9e7a2a1b463e6a5423b87361f14664e351ff7f3a6` |
| `LAST_SIGNAL_Registers_and_Compliance.docx` | DOCX | registers | 117,505 | `24b5671e3857b3b9f7c017d9bd02a2d98bea53a6d195f010058d3b9a2f345635` |
| `FINAL_DELIVERY_REPORT.md` | Markdown | stale | 17,946 | `4e5466b76141e2c69614ab8a6f79428eb85f40c0604999dad93fc5aec5a72c9f` |

### 3.2 Canonical identity

| Pair | Result |
|---|---|
| `Documentation/Final/_build/part1.md` vs `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | **Identical** — `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |
| `Documentation/Final/_build/part2.md` vs `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | **Identical** — `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` |
| Story PDF hash | `8df98c334c819aa0c9e3aeee55f4b1e0c21a34d9889e9e0980349a9be8c33954` |
| Production PDF hash | `4c1d718653283c854ff9e639f532245125eeb71a73e0a4feacbce430a9822147` |

The PDF and DOCX builds are dated 30 November 2026 09:18. The Story DOCX
document XML contains “Version 1.5”; the Production DOCX contains “Version
1.3”. The Master and Audit PDFs are 360 and 58 pages respectively; the
Registers PDF is 53 pages.

### 3.3 The delivery report is stale

`Documentation/Final/FINAL_DELIVERY_REPORT.md` is preserved unchanged, but its
metadata does not describe the delivered files:

| Field | Report says | Observed | Evidence |
|---|---|---|---|
| Story Bible version | v1.4 | v1.5 | `_build/part1.md`; DOCX XML |
| Production Bible version | v1.2 | v1.3 | `_build/part2.md`; DOCX XML |
| Story pages | 162 | 163 | PDF page count |
| Production pages | 196 | 196 | PDF page count |
| Master pages | 359 | 360 | PDF page count |
| Master Audit pages | 55 | 58 | PDF page count |
| Registers pages | 52 | 53 | PDF page count |
| Total pages | 824 | 830 | 163+196+360+58+53 |
| Delivered files | 10 | 10 top-level documents + `_build/` | Directory inventory |
| Report hashes | v1.4/v1.2 hashes | Current v1.5/v1.3 hashes | `shasum -a 256` |

The report is **not** an authoritative source for the current delivery. It must
not be edited to force consistency; the discrepancy is recorded here instead.
The current files win because they are the artefacts that exist.

## 4. Canon revalidation

### 4.1 Story Bible v1.5

| Fact | Value | Source |
|---|---|---|
| Island land area | 214 km² | SB §C.1 (PDF p.16) |
| Bounding extent | approximately 22 km N–S × 14 km E–W | SB §C.1 (PDF p.16) |
| Highest peak | Mount Vessa, 780 m | SB §C.1 (PDF p.16) |
| Playable envelope | 70.3 km² across ten regions | SB §M.2.2 (PDF p.155) |
| Non-playable land | 143.7 km² | SB §M.2.2 (PDF p.155) |
| Cormorant Tower | 96 m | SB §B (PDF p.9) |
| Relay masts | Seven | SB §J.1.2 |
| Population | approximately 280 residents | SB §B (PDF p.9) |
| Campaign time | Eleven days | SB §B (PDF p.9) |
| Endings | Four; all transmit a successful signal | SB §K; §M.2.6 |

### 4.2 Production Bible v1.3

| Fact | Value | Source |
|---|---|---|
| Island schematic | 22 km N–S, 14 km E–W, 214 km² total, 70.3 km² playable | PB §F.1.1 (PDF p.72) |
| Region table | Ten regions summing 70.3 km²; highest listed region 480 m | PB §F.1.2 (PDF p.72) |
| Terrain height range | −60 m to 520 m | PB §F.3.1 (PDF p.74) |
| Terrain base | 4096² at 4 m; playable tile 1024² at 1 m | PB §F.3.1 (PDF p.74) |
| Streaming | 2 regions, 9 terrain tiles, 64 foliage sectors, 4 ms budget | PB §F.2 (PDF p.73) |
| Character budgets | Rowan 60,000 LOD0 tris, 180 bones, 40 shapes, 4 materials | PB §G.2.1 (PDF p.83) |
| Named character budgets | 36,000–48,000 tris; 3–4 materials; 3–4 LODs | PB §G.2.2 (PDF p.84) |
| Wildlife roster | Goat, boar, eel, rat, gull, crab | PB §G.4 (PDF p.85) |
| Tool budgets | Multitool 2,500; Tidewatch 4,000; cutter 6,000; lantern 2,000; tuning fork 1,000 | PB §G.6.2 (PDF p.86) |
| Asset rule | A slot is integrated only with file, hash, licence, import, playable scene, credits | PB §H.0 (PDF p.92) |
| Architecture | Data over code; one event bus; scenes are spaces; save everything | PB §L.0 (PDF p.128) |

### 4.3 Conflicts and currency findings

These are surfaced, not silently resolved:

| ID | Conflict | Observed position | Treatment | Evidence |
|---|---|---|---|---|
| C-01 | GAMORA S-04 vs S-05 | The amended five-page brief omits the entire core-requirements page present in the original six-page brief. | Treat S-04 as binding until the organiser clarifies in writing; request written confirmation. | Source Recovery Register C-01 |
| C-02 | Story Bible §C.1 vs Production Bible §F.1.2/§F.3.1 | Story Bible: Mount Vessa rises to 780 m. Production Bible: region table maximum 480 m; terrain height range −60 m to 520 m. | Unresolved canon/production conflict. GOV-13 must decide whether 780 m is a scenic peak outside the playable envelope or a production height correction. | SB §C.1 (PDF p.16); PB §F.1.2 (p.72), §F.3.1 (p.74) |
| C-03 | Production Bible §F.2.1 vs §F.3.1 | Terrain tile is 512 × 512 m, but a 1024² playable tile at 1 m covers 1,024 m; a 4096² base at 4 m covers 16.4 km, less than the 22 km north–south extent. | The terrain scheme cannot implement the written 22 × 14 km island without correction. This is a production-data defect, not a canon change. | PB §F.2.1 (p.73), §F.3.1 (p.74) |
| C-04 | Production Bible §H.0/§H.2–H.5 and register v1.0 vs project evidence | The Bible and register describe all four assets as not downloaded; three are acquired, verified and imported. The radio alone is not acquired. | Historical text retained in v1.3; correction proposed for v1.4 and register v1.1. Do not edit v1.3 in place. | PB §A.6.2 (p.9), §H (pp.92–98); Phase 1 completion report; provenance records |
| C-05 | Asset register/attribution vs captured Fab listing | The captured listing seller name is `TAK0YT0`; the attribution and provenance files use `kakoyto`. The package contains no licence/author file. | Unresolved attribution-name conflict. Record both names and obtain owner/legal confirmation before final credits. | `Documentation/Assets/_evidence/bridge.json`; `PROV_Bridge.asset`; `Bridge/ATTRIBUTION.txt` |
| C-06 | Production Bible §A.6.2/§H.5 vs storefront capture | Embedded listing data shows USD 0.00 Personal and USD 10.99 Professional; the storefront showed `Buy now`, `Add to cart`, `Select a license` and no `Free` badge. | Project status `PAID_NOT_ACQUIRED` is a project decision, not proof that no zero-price tier exists. Owner must resolve before acquisition. | Phase 1 acquisition report §5.2; Phase 1 completion report §4.4 |
| C-07 | Prior audit dataset vs primary evidence | `GOV-10` evidence says v1.3 calls all four assets unacquired; the actual §A.6.2 calls all four free and treats authentication as the blocker. `GOV-12` evidence says no organiser brief was found; S-04/S-05 exist and are registered. | Correct the dataset descriptions in a future audit revision; counts and statuses do not change. | `REQUIREMENT_DATASET.json`; SB/ PB text; Source Recovery Register |
| C-08 | Prior audit dataset dependency graph | `GOV-13` depends on `ENV-01/02/03` (7B), although the owner scale decision must logically precede the 7B world build. | Treat the edges as evidence references, not blocking dependencies; owner can decide GOV-13 now. Do not silently rewrite the dataset. | `REQUIREMENT_DATASET.json`; PB §F.1 |
**Consequence.** C-02 and C-03 are material to GOV-13. C-04 to C-06 are
material to GOV-10/GOV-11. C-07 is an audit-metadata correction, not a count
change. C-08 is a planning-graph correction, not a canon change. None of these
permits an edit to the frozen Bibles or the prior audit.

## 5. Prior audit revalidation

### 5.1 Totals

| Status | Count | Meaning |
|---|---|---|
| `VERIFIED_COMPLETE` | 36 | Implemented and directly verified |
| `PARTIALLY_IMPLEMENTED` | 100 | Some implementation, full requirement not met |
| `NOT_IMPLEMENTED` | 159 | No implementation |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 | Function exists; visual quality below target |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 | Implementation exists; execution evidence missing |
| `BLOCKED` | 4 | Cannot close with available hardware, file, licence or external dependency |
| `REQUIRES_OWNER_APPROVAL` | 3 | Owner decision or authoritative-document correction required |
| `SOURCE_NOT_AVAILABLE` | 1 | Primary source needed to audit is unavailable |
| **Total** | 329 | 36 verified + 293 outstanding |
Check: 36 + 100 + 159 + 24 + 2 + 4 + 3 + 1 = **329**. Outstanding: 100 + 159 +
24 + 2 + 4 + 3 + 1 = **293**.

### 5.2 Phase allocation

| Phase | Outstanding requirements | Purpose |
|---|---|---|
| 7A | 45 | Canon foundation |
| 7B | 87 | Campaign, narrative and cinematics |
| 7C | 64 | Gameplay systems |
| 8A | 19 | Character, wildlife and prop art |
| 8B | 12 | Environment, lighting and VFX |
| 8C | 12 | Animation, audio and cinematic polish |
| 9 | 41 | Technical, performance and accessibility |
| 10 | 7 | Final verification and release |
| OWNER | 5 | Owner decision queue |
| EVIDENCE | 1 | Evidence acquisition queue |
| **Total outstanding** | 293 | Matches 293 |
The allocation sums to **293**. No requirement was moved, re-labelled or
reallocated by this revalidation.

### 5.3 Priority

| Priority | Count | Note |
|---|---:|---|
| P0 | 142 | All outstanding; all 36 verified rows have priority `—` |
| P1 | 116 | |
| P2 | 35 | |
| **Total** | **293** | Matches 293 |

### 5.4 Phase 7A

| Metric | Value |
|---|---:|
| Total 7A requirements | **45** |
| `VERIFIED_COMPLETE` | 0 |
| `PARTIALLY_IMPLEMENTED` | 19 |
| `NOT_IMPLEMENTED` | 26 |
| P0 / P1 / P2 | 23 / 11 / 11 |
| Direct non-7A dependency (total) | 33 |
| — of which open forward/owner dependency | 31 |
| — of which only on an already-verified item | 2 |
| Only in-phase dependencies | 12 |
| Dependency-free | 0 |
| No open non-7A dependency (closed non-7A or in-phase only) | 14 |
| At least one open dependency of any kind | 43 |

The 45 IDs are listed in `PHASE_7A_IMPLEMENTATION_HANDOVER.md`. The dependency
detail is in §9 and in that handover. The two “clean” IDs are `TUL-01` (depends
on verified `TUL-20`) and `TEC-04` (depends on verified `MIS-33`); even they are
not dependency-free in the literal graph.

### 5.5 Dataset-to-register reconciliation

The future-phase register was checked by parsing only table rows whose first
cell is a requirement ID:

| Check | Result |
|---|---|
| Register table rows with an ID in the first cell | 303 |
| Unique IDs in those rows | 293 |
| Intentional repeated rows | 10 (9 IDs) |
| Dataset requirements not in the register | 36 — all `VERIFIED_COMPLETE` |
| Register IDs not in the dataset | 0 |
| Phase counts from the register's unique IDs | 7A 45; 7B 87; 7C 64; 8A 19; 8B 12; 8C 12; 9 41; 10 7; OWNER 5; EVIDENCE 1 |

The 10 repeated rows are `GOV-09` (3), `GOV-10`, `GOV-11`, `GOV-12`, `GOV-13`,
`TEC-15`, `TEC-16`, `TEC-24` and `TUL-23` (2 each). These are cross-listings in
owner/evidence tables, not duplicate requirements. The register contains exactly
the 293 outstanding IDs, with 10 intentional repeats and no extra ID.

### 5.6 Audit-metadata corrections (no count change)

| ID | Dataset description | Primary evidence | Required correction |
|---|---|---|---|
| GOV-10 | Says v1.3 calls all four assets “unacquired” | v1.3 §A.6.2 calls all four free at Personal and treats authentication as the blocker | Correct the description in a future dataset revision; no status change |
| GOV-12 | Says no organiser brief was found | S-04 and S-05 exist at the recorded `/Users/ridma/Downloads/` paths and are registered in `Source_Recovery_Register.md` | Narrow the gap to the missing judging rubric/submission rules; no status change |
| GOV-13 | Depends on `ENV-01/02/03` | The owner decision must precede 7B world work | Treat the edges as evidence references, not blocking dependencies |

## 6. Official asset revalidation

| Asset | Publisher | Licence | Original SHA-256 | Bytes | Acquisition | Unity / scene state |
|---|---|---|---:|---:|---|---|
| Wooden Crate | Max3d | Fab Standard | `67ccbb4bf6212057d51728270794ee43a902d26246b255bec863dec5b91b4061` | 5,900,781 | Acquired, verified, imported | `PRP_Crate_Wooden_A`; only `AssetVerification.unity` |
| Power Cable | Quixel Megascans | Fab Standard | `ae2cd16d3dac8f0f388b263ee0131986911dd6de1b23d4f0d71f79f071cb2281` | 9,406,069 | Acquired, verified, imported | `PRP_Cable_Power_A`; only `AssetVerification.unity` |
| Bridge | TAK0YT0 / kakoyto (conflict) | CC BY 4.0 | `b839323747d363b2d02eedf788a3113425358811bd613da9ab002126478ede4c` | 49,911,707 | Acquired, verified, imported | `STR_Bridge_Kakoyto_A`; only `AssetVerification.unity` |
| Military Radio | DTry | Fab Standard; Personal USD 0.00 / Professional USD 10.99 in payload | None | — | `PAID_NOT_ACQUIRED`; not imported | Official slot empty; Poly Haven CC0 prototype is non-official |
The three acquired assets are `ACQUIRED_AND_VERIFIED` and
`HARDENED_PREFAB_AND_TESTED`. Their wrapper GUIDs appear only in
`AssetVerification.unity`; none appears in `Island_Phase4/5/6`, `MainMenu` or a
runtime script. The Military Radio slot is empty. The Poly Haven radio is
`ALTERNATIVE_FOR_PROTOTYPE_ONLY` and must never be presented as official.

The asset register v1.0 is stale: it records all four as `NOT ACQUIRED`. It must
be reissued or formally superseded under GOV-11. The full evidence is in
`OFFICIAL_ASSET_REGISTER_REVALIDATION.md`.

## 7. Visual quality revalidation

The actual Blender files were opened; import success was not accepted as quality
proof. The measurements are:

| Asset group | Measured now | Authored target | Assessment |
|---|---|---|---|
| Rowan | 4,812 LOD0 tris; 53 bones; 9 actions; 0 shapes; 15 materials; 1K textures; 3 LODs | 60,000 LOD0 tris; 180 bones; 40 facial shapes; 4 materials; 4 LODs; 4K head/2K body | Prototype blockout; not realistic target |
| Wildlife | 8 species; 72–2,748 total tris; 6–25 bones; 2–9 actions each | 6 canon species; 1,200–12,000 LOD0 tris; 2–3 LODs; shared creature shader | Four canon species absent; six non-canon additions |
| Vegetation | 12 species; 104–6,426 LOD0 tris; 1,666 instances in the slice | Final environment palette at canon scale | Readable low-poly; not final density or scale |
| In-house field radio | 9,224 LOD0 / 3,505 LOD1 / 1,291 LOD2 tris; 4K maps; 8 materials | Hero prop 8,000–20,000 tris | Not the official asset; must remain labelled in-house |
| Poly Haven radio prototype | 42,350 LOD0 tris; 16 renderers; LODGroup 2 levels | Prototype only | CC0 but `ALTERNATIVE_FOR_PROTOTYPE_ONLY`; never official |
The result confirms the previous visual audit, including the 24
`REQUIRES_VISUAL_QUALITY_UPGRADE` requirements. The art is a coherent low-poly
blockout, not the realistic, performance-balanced target. This is not a Mac
performance excuse: Ultra is the visual reference, and Mac is development
hardware only. No target was lowered.

## 8. GAMORA competition evidence

| Evidence | Status | Key fact |
|---|---|---|
| Original brief S-04, 6 pages | **Available** | SHA-256 `94a1ebf9667fcdcb94e4face4e7412ea3d244a57ae1b41bf45091262c75fac30`; contains the seven minimum requirements verbatim |
| Amended brief S-05, 5 pages | **Available, structurally incomplete** | SHA-256 `6f6776c26833edf353be5b661c97b1271d2be1203a5e770e117e183918ea4259`; omits the entire core-requirements page |
| Judging rubric | **Unavailable** | No weighting or scoring evidence |
| Submission deadline | **Unavailable** | No date evidence |
| File-size limits | **Unavailable** | No limit evidence |
| Engine restrictions | **Unavailable** | No rule evidence |
| Rating / violence rules | **Unavailable** | No rule evidence |
| Asset licensing / credits rules | **Unavailable** | No rule evidence |
| Presentation format | **Unavailable** | No format evidence |
| Team-size rules | **Unavailable** | No rule evidence |

The original six-page brief remains the compliance source. The amended brief's
omission is conflict C-01; the seven requirements remain binding until the
organiser clarifies in writing. The full mapping is in
`GAMORA_COMPETITION_EVIDENCE_STATUS.md`.

## 9. Phase 7A readiness and dependency inversion

### 9.1 Owner decisions

| Decision | Requirement | Recommendation | Blocks |
|---|---|---|---|
| GOV-13 | Confirm full canon scale or formally descope | Preserve canon, staged world; owner signs | 7B world, TEC-03, faction/world placement |
| GOV-10 | Approve §A.6.2 correction for v1.4 | Approve controlled replacement text | Documentation currency; GOV-11 |
| GOV-11 | Reissue the official asset register | Approve v1.1 with 3 acquired + 1 blocked | GOV-08, TUL-13/14/15, TUL-06 closure |
| GOV-09 | Acquire the official Military Radio or choose a lawful alternative | Authorise Personal-tier acquisition if checkout confirms USD 0.00; no purchase now | Official 4/4 and requirement 7 |
| GOV-12 | Obtain written GAMORA clarification and missing rules | Send the clarification request; keep S-04 binding meanwhile | Final compliance certainty |
| O-06 | Approve a dependency-aware 7A activation order | Start the intra-7A foundation; do not declare 7A complete until all 45 close | Phase 7A start and close |

### 9.2 Dependency facts

| Fact | Count / detail |
|---|---|
| Direct non-7A dependency (total) | 33 of 45 |
| — open forward/owner dependency | 31 of 45 |
| — dependency only on verified items | 2 (`TUL-01`, `TEC-04`) |
| Only in-phase dependencies | 12 of 45 |
| Dependency-free | 0 |
| At least one open dependency of any kind | 43 of 45 |
| Dependency cycles touching 7A | 6 (see handover §5) |
| Requirements with no open dependency and no cycle | 2 (`TUL-01`, `TEC-04`) |

The six cycles are `TUL-02 ↔ UAC-05`, `CHR-12 ↔ MIS-02` (inside a five-node
cycle), `STO-05 ↔ ENV-07`, `MIS-32 ↔ TEC-01`, `CHR-22 ↔ UAC-11` (inside a
four-node cycle with `STO-07`/`STO-10`) and `TUL-03 ↔ MIS-07` (inside a 36-node
mission cycle). A strict phase gate cannot execute 7A before 7B/8A/7C work that
7A itself is supposed to enable.

### 9.3 Readiness statement

**Phase 7A is not ready to start as a whole.** The handover is complete and
precise, but implementation must wait for the owner decisions above and a signed
sequencing decision. The team must not start Phase 7A, Phase 7B or Phase 7C
under this report.

## 10. Integrity statement

- No file under `Documentation/Final/` was modified.
- No Story Bible, Production Bible, Phase 4/5 scene, Phase 6 report or previous
  audit document was modified.
- No Unity scene, script, prefab, material, texture or Blender file was modified.
- No purchase, cart, checkout, payment or EULA acceptance was performed.
- No Phase 7A/7B/7C implementation work was started.
- New files are the ten documents listed in
  `MASTER_SOURCE_REVALIDATION_COMPLETION_REPORT.md`; their SHA-256 hashes are
  embedded in that report. No separate hash-sidecar file was created.

Frozen-file hashes rechecked at the end of this task:

| File | SHA-256 | Result |
|---|---|---|
| Story Bible v1.5 Markdown | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | MATCH |
| Production Bible v1.3 Markdown | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | MATCH |
| `Island_Phase4.unity` | `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b` | MATCH |
| `Island_Phase5.unity` | `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141` | MATCH |
| `Island_Phase6.unity` | `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc` | MATCH |
| `PHASE_6_COMPLETION_REPORT.md` | `97e210f7ca6ac2d6881865e58567787a08ecd477c42432ea9da922aa160a0678` | MATCH |

## 11. Verdict

**MASTER REVALIDATION COMPLETE — OWNER DECISIONS REQUIRED.**

The source set and the prior audit are revalidated. The project is not complete.
Phase 7A is not implemented and is not ready to start as a whole until the owner
signs the decisions in `OWNER_DECISION_DOSSIER.md`.
