# LAST SIGNAL — POST-D16 ROADMAP CORRECTION AUDIT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Engine | Unity 6 URP |
| Document ID | GAMORA-AUDIT-CORRECTION-2026-12-04 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **CORRECTION COMPLETE — DOCUMENTATION ONLY — P01 UNAUTHORIZED — STOP FOR OWNER REVIEW** |
| Corrects | `POST_D16_DEPENDENCY_AWARE_PRODUCTION_ROADMAP.md` v1.0 → v1.1 |
| Scope | Governance, dependency, ownership and prompt-boundary corrections to the post-D16 roadmap |
| Authority | No implementation authorization. No canon, Bible, register, dataset or status change. No owner decision is taken by this audit. |
| Classification | Internal competition record |

> **Read-only implementation boundary.** No Unity scene, script, prefab, model,
> material, texture, project setting, asset, save schema or gameplay file was
> modified. No paid asset was purchased, downloaded or imported. No official
> GAMORA asset status changed. No canon value changed. No historical signed
> decision was edited. No implementation prompt was started.

> **Stop state.** P01 and P02–P23 remain **unauthorized**. This report does not
> authorize any prompt. The owner must review the correction and explicitly
> authorize the next action.

---

## 1. Executive summary

The v1.0 roadmap's structure, 329-row register, 23-prompt plan and dependency
ordering were broadly sound, but five statements were wrong or under-specified.
This correction fixes them without changing scope, quality, canon or requirement
statuses:

| # | Defect in v1.0 | Correction |
|---|---|---|
| 1 | `OD-1` asked the owner to choose the island scale, implying A-2 was undecided | A-2 is already the recorded binding policy. `OD-1` now only asks to **record and reconcile** it; the scale is not re-opened |
| 2 | The `TEC-14`/`TEC-15` SCC was split across P22/P23 with no closure rule | Added an explicit P22→P23 handoff and a rule that neither row can close alone |
| 3 | `OD-2` re-asked the S-04 binding question that D4 already settled | D4/S-04 binding preserved; `OD-2` is only the outstanding written-clarification action |
| 4 | `OD-3` re-offered a purchase decision that D5 already settled | D5/custom-radio/3-of-4 preserved; a formal descope is separated as `OD-3a` |
| 5 | The roadmap said O-06's “six cycles” was wrong because the dataset has 35 SCCs | Both counts are correct at different scopes: O-06 counted only SCCs touching Phase 7A (six); the full graph has 35. `GOV-13` is an ordering inversion, not an SCC |

**Verification result:** the corrected roadmap reproduces the v1.4 dataset
exactly (329 rows, 49 verified, 280 outstanding), assigns all 280 outstanding
rows (273 implementation + 3 external verification + 4 owner/external actions),
retains 23 prompts, and has **0 dependency-order violations** after the declared
P12–P15 campaign seam and the P22–P23 external seam. No implementation file
changed.

**Final recommendation:** `ROADMAP CORRECTIONS VERIFIED — READY FOR OWNER REVIEW`.

---

## 2. Baseline evidence and file/hash inventory

### 2.1 Method

The audit re-read the actual files. It did not trust the v1.0 report's prose. The
authoritative input is dataset v1.4 JSON, whose rows were parsed directly. The
graph was rebuilt with Tarjan's strongly-connected-component algorithm over the
`deps` fields. Counts, statuses, phases and dependency edges were recomputed
independently of the roadmap.

Graph convention: an edge `A → B` means **A depends on B**. A cycle is an SCC with
more than one node. No edge was deleted, reversed or re-weighted.

### 2.2 Baseline inventory

| Record / file | Actual path | Version | Verification | SHA-256 | Establishes | Unresolved conflict |
|---|---|---|---|---|---|---|
| Requirement dataset JSON | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` | 1.4 | Parsed; 329 rows, 15 fields | `562f130ab5ccc33cb38d495303ab8623737a9e91da72e9804d70c8efb0a2b27f` | Authoritative requirement state | None |
| Requirement dataset CSV | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.csv` | 1.4 | Byte-identical regeneration; 4,935 parity cells | `7504cb9842280f9a49dcc241feaefc341add4fe6470d5f1e2a2bd3792482e333` | Synchronized export | None |
| Dataset v1.3 archive JSON | `Documentation/04_Audit/Evidence/Master/Archive/REQUIREMENT_DATASET_v1.3_20261204.json` | 1.3 | Hash checked | `6256c0ed1b044f71a58eb62886769ec4e90cac2522191cf9517b46568bff0356` | Pre-D16 baseline | None |
| D16 decision record | `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD_v1.4_D16.md` | 1.4 | Read; signed | `8b581d6bafbcdbd8c653c71f044fdc80a9917ad650a81b14c692da010abcf11d` | GOV-10/GOV-11 reissue authority | None |
| D15 decision record | `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD_v1.3_D15.md` | 1.3 | Read; signed | `99ee115a1e7d2a3323ecf5730abb5d6c900c569282594691ff22e514ca9d6e30` | B3 acceptance/reissue | None |
| D9–D14 decision record | `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD_v1.2_D9-D14.md` | 1.2 | Read; signed | `87dfa76ebc9801789c2aaba003d9c0c2ca673704b935bccda557e2d8d0bff74a` | PB v1.4 / register v1.1 / B3 auth | None |
| D1–D8 decision record | `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD.md` | 1.1 | Read; signed | `0b2da2c0346264cadabe73bbe647db82be820741b083c0941121651c29f1b70e` | **D4 S-04, D5 radio, D6 C-02** | None |
| D1–D6 historical record | `Documentation/04_Audit/_superseded/PHASE_7A_OWNER_DECISION_RECORD_v1.0_D1-D6.md` | 1.0 | Read; preserved | `0d5a6b04ab434b2ebbfda5faa748a3c24fc770c848ba5c535c2bee0b6dfeb87e` | Original D4/D5/D6 wording | Superseded for authority; retained for evidence |
| Gate status | `Documentation/04_Audit/PHASE_7A_GATE_STATUS.md` | 1.5 | Read | `ca4530ee844f759047d4afbd26f746f30738004779f2188869b712feb1ca903d` | **O-01 A-2 binding via §5**; gates | Records A-2 without a standalone signed GOV-13 file |
| Owner decision dossier | `Documentation/04_Audit/OWNER_DECISION_DOSSIER.md` | 1.0 | Read | `5a4018f942cf6930a3f1e80c2aaae8a5ead926166cbc86686cfdf8443f2e153b` | Decision-support record | Still `PENDING` for O-01; pre-D16 for O-02/O-03 |
| GOV-13 analysis | `Documentation/04_Audit/GOV_13_ISLAND_SCALE_DECISION_ANALYSIS.md` | 1.0 | Read | `dfe0f93a04c97e7bb767fc193ddaa7b0d79344f213196603ca80149633a02bba` | A-1/A-2/B analysis | Signature block blank |
| O-06 proposal | `Documentation/04_Audit/PHASE_7A_O06_DEPENDENCY_RESOLUTION_PROPOSAL.md` | 1.0 | Read | `42360be8628b8a13c241ebee017c188f754ad3fba4f74b2a1e9884d29767cbe4` | Six 7A-touching cycles; B1–B7 | Scoped to 7A, not the full graph |
| Implementation handover | `Documentation/04_Audit/PHASE_7A_IMPLEMENTATION_HANDOVER.md` | — | Read | `6f7d78fa139cba2e42ee6728f65964ca255d7a50e04bd9cef390316166c60a34` | Phase 7A work order | Pre-D16 counts |
| Roadmap v1.0 (preserved) | `Documentation/04_Audit/_superseded/POST_D16_DEPENDENCY_AWARE_PRODUCTION_ROADMAP_v1.0.md` | 1.0 | Copied byte-for-byte before edit | `4aae1605df62812ce54b553b29896d79b16f58ec01f446910e16ccd424a637bc` | Pre-correction baseline | None |
| Roadmap v1.1 (corrected) | `Documentation/04_Audit/POST_D16_DEPENDENCY_AWARE_PRODUCTION_ROADMAP.md` | 1.1 | Read/edited | see §13 | Corrected plan | None |
| Story Bible | `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | 1.5 | Hash checked | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | Canon (214/70.3/143.7/780/10) | C-02 height conflict deferred |
| Production Bible v1.3 | `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | 1.3 | Hash checked | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | Preserved | — |
| Production Bible v1.4 | `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md` | 1.4 | Hash checked; read height rows | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` | §A.6.2 correction | Still carries Cinder Ridge 240–480 m and −60…520 m; **not corrected** |
| Asset register v1.0 | `Documentation/Assets/GAMORA_Official_Asset_Register.md` | 1.0 | Hash checked | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` | Preserved | — |
| Asset register v1.1 | `Documentation/Assets/GAMORA_Official_Asset_Register_v1.1.md` | 1.1 | Hash checked | `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` | 3 acquired + 1 not acquired | Radio row remains `PAID_NOT_ACQUIRED` |

### 2.3 What the baseline proves

1. Dataset v1.4 is the sole authoritative requirement state.
2. D4, D5 and D6 are signed and unchanged. They already settle S-04, radio and
   C-02 respectively.
3. O-01 A-2 is recorded as binding in the current gate status, but there is **no
   standalone signed GOV-13 decision file** and the dossier still says `PENDING`.
   The dataset's own `GOV-13` evidence says “No signed scope decision reconciles
   the two.”
4. The Production Bible v1.4 did **not** correct the Mount Vessa height rows; the
   C-02 conflict is still live and remains deferred under D6.
5. No Unity or asset file was touched by this audit.

---

## 3. Correction A — GOV-13 / island scale / OD-1

### 3.1 Finding

- `GOV-13` is `REQUIRES_OWNER_APPROVAL`, phase `OWNER`, priority `P0`.
- Its dataset dependencies are `ENV-01, ENV-02, ENV-03`; all three are
  `NOT_IMPLEMENTED`.
- The three `ENV` rows form a 3-node SCC. `GOV-13` is **not** a node in that SCC.
- A-2 is recorded as approved and binding in `PHASE_7A_GATE_STATUS.md` §5 and in
  the owner brief referenced by the O-06 analysis.
- No standalone signed `GOV-13` decision file exists. `GOV_13_ISLAND_SCALE_DECISION_ANALYSIS.md`
  §9 has a blank signature block; `OWNER_DECISION_DOSSIER.md` §2.5 is `PENDING`.

### 3.2 Corrected position

The scale choice is **already made**: Option A-2 — 214 km² total, 70.3 km²
playable, 143.7 km² scenic/HLOD, approximately 22 × 14 km, Mount Vessa 780 m, ten
regions. It is not re-opened. The gap is the formal record and the inverted
dependency, not the decision.

### 3.3 Corrected treatment

1. `OD-1` no longer offers A-1/A-2/B. It asks the owner to **transcribe/sign the
   existing A-2 decision** or record that the gate status is the decision record
   of standing (`OD-1a`), add the Story/Production Bible change-log entry, and
   correct or formally waive the inverted `GOV-13 → ENV-01/02/03` dependency
   (`OD-4a`).
2. `GOV-13` remains `REQUIRES_OWNER_APPROVAL` until that record exists. This audit
   does not mark it complete and does not edit the dataset.
3. The `ENV-01/02/03` 3-cycle remains a joint seam in P02. Nothing in P02 may be
   closed before the A-2 record is in place.
4. **C-02 remains deferred under D6.** Story Bible 780 m is preserved.
   Production Bible 480/520 m is not silently changed. The A-2 analysis' suggested
   PB height correction is **not executed**; it needs a separate controlled
   correction.

### 3.4 Evidence used

- Dataset v1.4 `GOV-13`, `ENV-01`, `ENV-02`, `ENV-03` rows.
- `PHASE_7A_GATE_STATUS.md` §5 (O-01 A-2 binding).
- `GOV_13_ISLAND_SCALE_DECISION_ANALYSIS.md` §5, §8, §9 (blank signature).
- `OWNER_DECISION_DOSSIER.md` §2.5 and §8 (`PENDING`).
- `PHASE_7A_O06_DEPENDENCY_RESOLUTION_PROPOSAL.md` §1, §8 (owner brief records
  A-2; no signed record found).
- Signed D6 decision (`PHASE_7A_OWNER_DECISION_RECORD.md` §D6).

---

## 4. Correction B — TEC-14 / TEC-15 cross-prompt seam

### 4.1 Finding

Dataset v1.4:

| ID | Status | Phase | Deps | Acceptance |
|---|---|---|---|---|
| `TEC-14` | `PARTIALLY_IMPLEMENTED` | 9 | `TEC-15` | 1080p Medium holds 60 fps on the target envelope with frame-time evidence |
| `TEC-15` | `BLOCKED` | 10 | `TEC-14` | Windows build launches, completes the smoke suite and matches macOS results |
| `TEC-16` | `BLOCKED` | 10 | `TEC-14` | True 4K is measured or explicitly descoped |
| `TEC-24` | `BLOCKED` | 10 | `TEC-07` | A physical controller completes the smoke route |

`TEC-14` and `TEC-15` are SCC #35 (2 nodes). `TEC-16` and `TEC-24` are **not** in
that SCC; they are assigned to P23 because they are external-evidence rows.

### 4.2 Corrected seam rule

- **P22 may implement and measure `TEC-14` on the Mac.** It must record
  `IMPLEMENTED_PENDING_EXTERNAL_VERIFICATION`, not `VERIFIED_COMPLETE`.
- **P22 prepares but does not run `TEC-15`.** It may package the Windows build and
  the parity script; it must record `BLOCKED — awaiting P23 host`.
- **P23 consumes the P22 package, runs Windows, and returns the comparison.**
- **Neither row closes alone.** The owner reissue may mark `TEC-14` and `TEC-15`
  complete in the same decision only after the P23 comparison exists.
- `TEC-16` closes only on 4K evidence or a signed descope. `TEC-24` closes only
  on controller evidence.
- `TEC-21`, `TEC-22`, `TEC-28` and `VIS-20` depend on `TEC-14`. They may be
  implemented and measured in P22 but may not be reissued complete until the
  `TEC-14` dependency closes through P23.
- This preserves the external verification requirement and prevents circular
  acceptance. No Windows, RTX, 4K or controller pass is claimed.

### 4.3 Prompt-count effect

**None.** The correction changes closure order, not the 23-prompt structure or the
row-to-prompt assignment exposed in roadmap §C.8.1.

---

## 5. Correction C — OD-2 / D4 / organiser clarification

### 5.1 Finding

Signed D4 (`PHASE_7A_OWNER_DECISION_RECORD.md` §D4) states:

> S-04 remains binding. `O-05` remains `PARTIALLY VERIFIED — ORGANISER
> CLARIFICATION REQUIRED`. No organiser rule may be invented, inferred or
> silently chosen.

`GOV-12` is `SOURCE_NOT_AVAILABLE`; the organiser brief and judging rubric are
absent. The unresolved conflicts include Top 5 vs Top 6 and the Google Drive
package vs public GitHub/video submission path.

### 5.2 Corrected position

- The S-04 binding decision is **already made by D4**. `OD-2` does not re-ask it.
- The outstanding action is to send the written clarification request and record
  the answer or non-answer.
- No organiser clarification has been obtained. No rule is claimed.
- Any rule change from a response is a **new** decision (`OD-2a`), separate from
  D4.

---

## 6. Correction D — OD-3 / D5 / official radio

### 6.1 Finding

Signed D5 (`PHASE_7A_OWNER_DECISION_RECORD.md` §D5) states:

> The selected path is an original Blender-created custom Military Radio
> replacement. The paid official Fab radio is not purchased. … The official
> Military Radio remains `PAID_NOT_ACQUIRED`; the official asset set remains 3/4.
> A custom asset does not satisfy the official Fab asset requirement.

`GOV-09` is `BLOCKED`; `TUL-23` is `NOT_IMPLEMENTED` and depends on `GOV-09`.
Asset register v1.1 records three acquired and verified assets plus the radio as
`PAID_NOT_ACQUIRED` / `NOT_IMPORTED`.

### 6.2 Corrected position

- The radio path is **already decided by D5**. `OD-3` does not re-ask whether to
  purchase.
- The official asset count remains **3/4**. It is not changed to 4/4.
- The custom field radio remains a project-created replacement, not an official
  GAMORA asset.
- A formal official-asset descope or an organiser-approved alternative is a
  **separate** owner/organiser decision (`OD-3a`). It is not implied by D5.
- No purchase, download, import or false verification is performed.

---

## 7. Correction E — O-06 six cycles vs 35 SCCs

### 7.1 Reproducible graph result

| Item | Result |
|---|---|
| Graph input | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` |
| Input SHA-256 | `562f130ab5ccc33cb38d495303ab8623737a9e91da72e9804d70c8efb0a2b27f` |
| Nodes | 329 requirements |
| Directed dependency edges | 442 |
| Edges to still-open rows | 398 |
| Missing dependency IDs | 0 |
| Self-loops | 0 |
| SCC method | Tarjan, iterative-recursive, edges followed as `row → dep` |
| Multi-node SCCs (full graph) | **35** |
| SCCs containing a Phase 7A row | **6** (sizes 36, 5, 4, 2, 2, 2) |

### 7.2 Why O-06 reported six

O-06 explicitly scoped itself: “**Six strongly connected components (dependency
cycles) touch Phase 7A.**” Recomputing on v1.4 reproduces exactly those six
7A-touching SCCs. The difference is **counting scope**, not a graph error:

- O-06 counted only SCCs that contain or directly involve a Phase 7A row.
- The v1.0 roadmap counted every multi-node SCC in the full 329-row graph.

Both are correct. The v1.0 statement that O-06 “says six cycles; the v1.4 dataset
has 35” wrongly implied an O-06 defect. The corrected roadmap states the scope
difference and preserves O-06's six-cycle result where it applies.

The dataset hash used by O-06 (`fec114d1…`) differs from v1.4, but the six
7A-touching SCCs reproduce identically in v1.4, so no 7A dependency edge changed.

### 7.3 Every multi-node SCC in dataset v1.4

| # | Size | Cycle nodes |
|---:|---:|---|
| 1 | 36 | `TUL-03` (7A) · `MIS-29` (7B) · `TUL-09` (7B) · `STO-11` (7B) · `TUL-10` (7B) · `TUL-08` (7B) · `MIS-30` (7B) · `MIS-31` (7B) · `STO-04` (7B) · `STO-09` (7B) · `TUL-07` (7B) · `MIS-08` (7B) · `MIS-09` (7B) · `MIS-10` (7B) · `MIS-11` (7B) · `MIS-12` (7B) · `MIS-13` (7B) · `MIS-14` (7B) · `MIS-15` (7B) · `MIS-16` (7B) · `MIS-17` (7B) · `MIS-18` (7B) · `MIS-19` (7B) · `MIS-20` (7B) · `MIS-21` (7B) · `MIS-22` (7B) · `MIS-23` (7B) · `MIS-24` (7B) · `MIS-25` (7B) · `MIS-26` (7B) · `MIS-27` (7B) · `MIS-28` (7B) · `TUL-11` (7B) · `ENV-04` (7B) · `MIS-06` (7B) · `MIS-07` (7B) |
| 2 | 5 | `ENV-06` (7B) · `STO-08` (7B) · `MIS-02` (7B) · `CHR-12` (7A) · `MIS-01` (7B) |
| 3 | 4 | `STO-10` (7C) · `STO-07` (7A) · `CHR-22` (7A) · `UAC-11` (7A) |
| 4 | 3 | `UAC-24` (7B) · `UAC-25` (7B) · `STO-17` (7B) |
| 5 | 3 | `CHR-03` (8A) · `CHR-01` (8A) · `CHR-02` (8A) |
| 6 | 3 | `ENV-03` (7B) · `ENV-02` (7B) · `ENV-01` (7B) |
| 7 | 3 | `TEC-10` (7C) · `TEC-17` (7C) · `ENM-01` (7C) |
| 8 | 3 | `ENV-14` (7B) · `ENV-10` (7B) · `ENV-22` (7B) |
| 9 | 3 | `CHR-25` (7C) · `TUL-16` (7C) · `ENM-06` (7C) |
| 10 | 3 | `ENV-17` (7B) · `ENV-25` (7C) · `ENV-26` (7C) |
| 11 | 3 | `UAC-17` (9) · `TEC-11` (9) · `TEC-18` (9) |
| 12 | 3 | `VIS-06` (8B) · `VIS-07` (8B) · `VIS-12` (8B) |
| 13 | 2 | `UAC-05` (7C) · `TUL-02` (7A) |
| 14 | 2 | `STO-05` (7A) · `ENV-07` (7B) |
| 15 | 2 | `UAC-10` (7B) · `TUL-12` (7B) |
| 16 | 2 | `WLD-15` (8A) · `WLD-07` (8A) |
| 17 | 2 | `ENV-05` (7B) · `ENV-15` (7B) |
| 18 | 2 | `ENV-09` (7B) · `ENV-20` (7B) |
| 19 | 2 | `TEC-01` (7A) · `MIS-32` (7A) |
| 20 | 2 | `ENV-12` (7B) · `ENV-19` (7B) |
| 21 | 2 | `ENV-21` (7B) · `ENV-11` (7B) |
| 22 | 2 | `ACC-03` (9) · `UAC-04` (7C) |
| 23 | 2 | `TUL-21` (7C) · `SUR-18` (7C) |
| 24 | 2 | `UAC-03` (7C) · `SUR-23` (9) |
| 25 | 2 | `UAC-29` (7C) · `SUR-28` (7C) |
| 26 | 2 | `VIS-04` (8A) · `VIS-03` (8B) |
| 27 | 2 | `VIS-11` (8A) · `TUL-24` (8A) |
| 28 | 2 | `ACC-16` (9) · `UAC-12` (7B) |
| 29 | 2 | `ACC-08` (9) · `UAC-16` (9) |
| 30 | 2 | `TEC-09` (7B) · `UAC-27` (7B) |
| 31 | 2 | `VIS-14` (8C) · `UAC-30` (8C) |
| 32 | 2 | `ACC-05` (9) · `ACC-04` (9) |
| 33 | 2 | `TEC-07` (9) · `ACC-10` (9) |
| 34 | 2 | `VIS-02` (8B) · `TEC-13` (8B) |
| 35 | 2 | `TEC-15` (10) · `TEC-14` (9) |

### 7.4 Cross-batch / cross-prompt dependencies and deadlocks

| Type | Finding | Treatment |
|---|---|---|
| Cross-batch campaign | SCC #1 spans P12–P15 (36 nodes) | One Campaign Program seam; close only at P15 |
| Cross-batch dialogue | SCC #3 spans P10/P11 | P11 delivers the trust/dialogue seam |
| Cross-prompt external | SCC #35 (`TEC-14`/`TEC-15`) spans P22/P23 | Explicit handoff; joint closure only |
| Cross-batch art | SCC #5 (`CHR-01/02/03`) in P01; SCC #12/#26/#27/#34 in P20/P21 | P01 first; art polish later |
| Governance | `GOV-13` depends on the `ENV-01/02/03` SCC | Ordering inversion; correct/waive `GOV-13` deps (`OD-4a`) |
| External verification | `TEC-15/16/24` | P23; cannot close on Mac |
| Source | `GOV-12` | Pending written organiser clarification; no invented rule |
| Commercial | `GOV-09`/`TUL-23` | D5 preserved; separate formal descope only if sought |

---

## 8. Full 329-row / 280-outstanding reconciliation

### 8.1 Recomputed totals

| Check | Result |
|---|---|
| Dataset version | `datasetVersion: 1.4`; supersedes 1.3; authority D16 |
| Rows | 329 |
| Unique IDs | 329 (0 duplicates) |
| Schema | 15 fields, order `id,domain,title,status,phase,priority,deps,evidence,gap,ac,test,current,target,severity,tags` |
| `VERIFIED_COMPLETE` | 49 |
| Outstanding | 280 |
| `PARTIALLY_IMPLEMENTED` | 89 |
| `NOT_IMPLEMENTED` | 159 |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 |
| `BLOCKED` | 4 |
| `REQUIRES_OWNER_APPROVAL` | 1 |
| `SOURCE_NOT_AVAILABLE` | 1 |
| Sum check | 49 + 280 = 329; status counts sum to 329 |

### 8.2 Phase distribution

| Phase | Total | Verified | Outstanding |
|---|---:|---:|---:|
| 7A | 45 | 11 | 34 |
| 7B | 87 | 0 | 87 |
| 7C | 64 | 0 | 64 |
| 8A | 19 | 0 | 19 |
| 8B | 12 | 0 | 12 |
| 8C | 12 | 0 | 12 |
| 9 | 41 | 0 | 41 |
| 10 | 7 | 0 | 7 |
| OWNER | 5 | 2 | 3 |
| EVIDENCE | 1 | 0 | 1 |
| `—` (legacy verified) | 36 | 36 | 0 |
| **Total** | **329** | **49** | **280** |

### 8.3 The 49 verified rows

`CHR-05`, `CHR-06`, `ENV-23`, `ENV-24`, `ENV-28`, `ENV-29`, `ENV-32`, `EQP-11`,
`GOV-01`, `GOV-02`, `GOV-03`, `GOV-04`, `GOV-05`, `GOV-06`, `GOV-07`, `GOV-08`,
`GOV-10`, `GOV-11`, `MIS-32`, `MIS-33`, `STO-14`, `SUR-01`, `SUR-02`, `SUR-04`,
`SUR-07`, `SUR-17`, `SUR-19`, `SUR-20`, `SUR-27`, `TEC-01`, `TEC-02`, `TEC-04`,
`TEC-05`, `TEC-06`, `TEC-12`, `TUL-01`, `TUL-06`, `TUL-13`, `TUL-14`, `TUL-15`,
`TUL-20`, `TUL-22`, `UAC-06`, `UAC-09`, `UAC-18`, `WLD-12`, `WLD-14`, `WLD-16`,
`WLD-17`.

### 8.4 Allocation of the 280 outstanding rows

| Allocation | Count | IDs / rule |
|---|---:|---|
| Implementation prompts P01–P22 | 273 | Every outstanding row except the four below and the three P23 rows |
| External verification P23 | 3 | `TEC-15`, `TEC-16`, `TEC-24` |
| Owner/external row actions | 4 | `GOV-13` (OD-1), `GOV-12` (OD-2), `GOV-09` and `TUL-23` (OD-3) |
| **Total** | **280** | 273 + 3 + 4 = 280 |

Verification script result:

- assigned to prompts: 276 (273 implementation + 3 external);
- assigned to owner rows: 4;
- missing from assignment: 0;
- duplicated across prompts: 0;
- extra IDs not in the dataset: 0;
- prompt order violations: 0 after declared seams.

The full per-ID register, with status, dependencies, blocker and batch, is in
roadmap §B.3. The per-prompt ID list is in roadmap §C.4. Both were regenerated
from dataset v1.4 and each of the 329 IDs appears exactly once.

### 8.5 Classification integrity

- Owner actions are not treated as implementation prompts.
- External verification is not represented as completed implementation.
- D4, D5 and A-2 are not re-opened.
- No status was changed to make totals match.
- Phase 7A remains 11/45; 7B–10 remain at 0 verified; the four `BLOCKED` and one
  `SOURCE_NOT_AVAILABLE` rows remain as recorded.

---

## 9. Corrected P01–P23 assignment and dependency map

### 9.1 Count and assignment

The corrected plan is still **23 prompts**:

- 22 implementation prompts (`P01`–`P22`);
- 1 external verification prompt (`P23`);
- 4 owner/external row actions (`OD-1`–`OD-3`) plus 4 governance reconciliation
  items (`OD-1a`–`OD-4a`) that are not requirement rows.

No row was added, removed or moved between prompts. The prompt sizes are:

| Prompt | Rows | Prompt | Rows |
|---|---:|---|---:|
| P01 | 5 | P13 | 8 |
| P02 | 8 | P14 | 7 |
| P03 | 3 | P15 | 21 |
| P04 | 21 | P16 | 12 |
| P05 | 14 | P17 | 22 |
| P06 | 6 | P18 | 12 |
| P07 | 12 | P19 | 8 |
| P08 | 15 | P20 | 13 |
| P09 | 14 | P21 | 15 |
| P10 | 18 | P22 | 9 |
| P11 | 13 | P23 | 3 |
| P12 | 17 | **Total** | **276** |

### 9.2 Why 23 is still the minimum safe count

The correction does not merge or split work, so it does not create a cheaper safe
plan. Reducing below 23 would require one of the following unsafe mergers:

- splitting the 36-node campaign SCC across unrelated prompts;
- closing `TEC-14` without `TEC-15` (circular acceptance);
- merging the dialogue/trust SCC with UI or with the campaign;
- merging external verification into implementation (false pass on the Mac);
- merging owner/governance actions into implementation prompts (false authority).

Each would reduce verifiability or create a circular dependency. The 23 count is
therefore retained with evidence, not assumed.

### 9.3 Ordering evidence

The dependency-order check assigns each open row to a prompt and verifies that
every dependency is either `VERIFIED_COMPLETE`, in the same prompt seam, in the
declared P12–P15 campaign group, or in the declared P22–P23 external seam. Result:
**0 violations**. The check's source is the v1.4 dataset; the assignment table is
roadmap §C.4.

### 9.4 P01 status

`P01` remains **unauthorized**. The corrected roadmap describes its scope and
entry gate only. It is still the recommended first prompt because it closes the
`CHR-01/CHR-02/CHR-03` 3-cycle and unblocks the 7A cast and 8A art line. It does
not require `GOV-13` or the world-scale work. Authorization requires `OD-4` and
explicit owner instruction.

---

## 10. Corrected owner-action register

### 10.1 Already decided — do not re-ask

| Item | Decision | Authority | State |
|---|---|---|---|
| S-04 binding | S-04 remains binding until written clarification | D4 | Signed |
| Military Radio | Custom Blender replacement; no purchase; official set 3/4 | D5 | Signed |
| Mount Vessa height conflict | C-02 deferred; 780 m canon preserved | D6 | Signed |
| Island scale | Option A-2 | Gate status §5 + owner brief | Recorded as policy; formal standalone signature absent |

### 10.2 Outstanding owner actions

| ID | Action | Not the same as | Required evidence |
|---|---|---|---|
| `OD-1` | Record/reconcile existing A-2; do not re-choose scale | A new scale decision | Signed A-2 transcription/record; Bible change-log entry |
| `OD-1a` | Formally transcribe/sign A-2, or confirm the gate status is the standing record | Re-opening A-1/B | Signed record or recorded confirmation |
| `OD-2` | Send written GAMORA clarification; record answer/non-answer | Re-deciding S-04 binding | Request, response, `GOV-12` disposition |
| `OD-2a` | Any rule change from a clarification response | D4 itself | Separate signed decision |
| `OD-3` | Preserve D5 path and 3/4 status | Re-deciding purchase | `GOV-09`/`TUL-23` disposition |
| `OD-3a` | Formal 3/4 descope or organiser-approved alternative, only if sought | D5 itself | Signed descope/organiser approval |
| `OD-4` | Approve corrected 23-prompt order, re-base O-06, authorize P01 only | Authorizing P02–P23 | Signed sequencing decision |
| `OD-4a` | Correct or waive the inverted `GOV-13 → ENV-01/02/03` dependency | Changing canon or marking GOV-13 complete | Signed dependency disposition |

### 10.3 No-go list

The owner is **not** being asked to approve: a purchase/licence; a canon or Bible
edit; a dataset edit; B4/B5/B6/B7 or Phase 7B–11 starts; a lowered 4K/photoreal
target; or a claim that the current slice meets canon scale.

---

## 11. Unresolved issues requiring owner review

All are marked **OWNER REVIEW REQUIRED**. None blocks the correction's validity;
each blocks the relevant downstream work.

1. **A-2 signed-record gap.** No standalone signed `GOV-13` file exists. The
   policy is recorded in the gate status and owner brief, but `GOV-13` remains
   `REQUIRES_OWNER_APPROVAL` and the dossier says `PENDING`.
2. **`GOV-13` dependency inversion.** `GOV-13` depends on `ENV-01/02/03`, which
   the A-2 decision must precede. The row must be corrected or formally waived.
   This is not an SCC and no edge was edited.
3. **C-02 height conflict.** Production Bible v1.4 still carries 240–480 m / −60…520
   m while canon is 780 m. D6 defers resolution. No edit was made.
4. **`TEC-14`/`TEC-15` external closure.** Windows parity, 4K and controller
   evidence do not exist. P22 cannot close `TEC-14` alone; P23 is external.
5. **`GOV-09`/`TUL-23`.** Radio remains `PAID_NOT_ACQUIRED`; official set 3/4. A
   formal descope is a separate decision (`OD-3a`).
6. **`GOV-12`.** Organiser brief/rubric absent; S-04 binding under D4; no rule is
   invented.
7. **Documentation currency.** The future-phase register (36/293), dossier
   (O-01 `PENDING`, O-02/O-03 open) and handover (six cycles, pre-D16 counts) are
   stale. O-06's six is correct at its 7A scope.
8. **No version control.** The project has no Git repository; rollback relies on
   archives, manifests and hashes.
9. **`Final.zip` unavailable.** Current approved records govern.

---

## 12. Exact list of files changed

| Action | Path | Notes |
|---|---|---|
| Created (new report) | `Documentation/04_Audit/POST_D16_ROADMAP_CORRECTION_AUDIT.md` | This correction report |
| Preserved copy (new) | `Documentation/04_Audit/_superseded/POST_D16_DEPENDENCY_AWARE_PRODUCTION_ROADMAP_v1.0.md` | Byte-for-byte copy of the pre-correction roadmap |
| Edited (corrected) | `Documentation/04_Audit/POST_D16_DEPENDENCY_AWARE_PRODUCTION_ROADMAP.md` | v1.0 → v1.1; governance/dependency/closure wording only |

**Not changed:** the requirement dataset JSON/CSV, all decision records, the
Story Bible, both Production Bibles, both asset registers, the dossier, the O-06
proposal, the handover, `UnityProject/`, `Assets/`, `Assets_Custom/`,
`Assets_External/`, `Builds/`, `ProjectSettings/`, any scene/prefab/script/asset/
material/texture/save schema, and any historical signed record.

---

## 13. Before/after hashes for every changed file

| File | Before | After |
|---|---|---|
| `POST_D16_DEPENDENCY_AWARE_PRODUCTION_ROADMAP.md` | `4aae1605df62812ce54b553b29896d79b16f58ec01f446910e16ccd424a637bc` (v1.0) | `0b3026ca0d37a2f35b4940b903b577de8e1b7b87e32c3bb56e19cc3f5dd49153` (v1.1) |
| `_superseded/POST_D16_DEPENDENCY_AWARE_PRODUCTION_ROADMAP_v1.0.md` | n/a (new) | `4aae1605df62812ce54b553b29896d79b16f58ec01f446910e16ccd424a637bc` |
| `POST_D16_ROADMAP_CORRECTION_AUDIT.md` | n/a (new) | self-hash not embedded to avoid a circular reference; recorded in the final validation transcript |

Protected files (unchanged before and after):

| File | SHA-256 |
|---|---|
| Dataset JSON | `562f130ab5ccc33cb38d495303ab8623737a9e91da72e9804d70c8efb0a2b27f` |
| Dataset CSV | `7504cb9842280f9a49dcc241feaefc341add4fe6470d5f1e2a2bd3792482e333` |
| Story Bible v1.5 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |
| Production Bible v1.3 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` |
| Production Bible v1.4 | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` |
| Asset register v1.0 | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` |
| Asset register v1.1 | `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` |

---

## 14. Validation results and limitations

### 14.1 Validation performed

| Check | Result |
|---|---|
| Dataset parsed; 329 unique IDs | PASS |
| Status counts sum to 329 | PASS |
| 49 verified / 280 outstanding | PASS |
| Phase counts (7A 45 / 7B 87 / 7C 64 / 8A 19 / 8B 12 / 8C 12 / 9 41 / 10 7 / OWNER 5 / EVIDENCE 1 / — 36) | PASS |
| Dependency edges 442 total / 398 open | PASS |
| Missing dependency IDs | 0 |
| Multi-node SCCs | 35 |
| 7A-touching SCCs | 6, matching O-06 |
| `GOV-13` in SCC | No (ordering inversion) |
| `TEC-14`/`TEC-15` SCC | 2 nodes |
| 280 rows assigned exactly once | PASS (273 + 3 + 4) |
| Duplicate prompt assignments | 0 |
| Prompt-order violations | 0 after declared seams |
| Prompt count | 23 |
| Unity implementation files changed | 0 |
| Protected hashes unchanged | PASS |
| Historical signed decisions edited | 0 |

### 14.2 Limitations

- No Unity editor, test suite, build or profiler was run. This is a documentation
  audit.
- The last test evidence is B3-time, not a post-D16 re-run.
- The A-2 policy is verified from the gate status and owner brief, not from a
  standalone signed file (none exists).
- `Final.zip` is unavailable; current records govern.
- The visual assessment is a written-target review, not a colour-managed art
  review.
- No purchase, import, licence acceptance or external account action was
  performed.
- The campaign schedule is not a committed estimate; it depends on owner
  funding/schedule decisions.

---

## 15. Final recommendation

The five corrections are applied and revalidated against dataset v1.4. The
329-row register, 280-outstanding reconciliation, 23-prompt plan and dependency
map are consistent. The remaining items are owner actions, not correction
failures. P01 remains unauthorized.

`ROADMAP CORRECTIONS VERIFIED — READY FOR OWNER REVIEW`

**STOP FOR OWNER REVIEW.**

Wait for the owner to inspect this report and the corrected roadmap, decide
`OD-1`/`OD-1a`, `OD-2`, `OD-3`/`OD-3a`, `OD-4`/`OD-4a`, and explicitly authorize
the next action. Do not start P01 or any later prompt.
