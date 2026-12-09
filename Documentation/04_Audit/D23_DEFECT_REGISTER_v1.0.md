# D23 — Defect Register (v1.0)

**Record date:** 7 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Scope:** defects found and resolved during the D23 Blender asset, campaign, import,
build and built-player verification work, plus recorded content and platform gaps
**Determination:** **NO OPEN BLOCKER IN THE macOS INTEL D23 PLAYER. SIX PIPELINE
DEFECTS WERE FOUND AND FIXED AND RE-VERIFIED. REMAINING ITEMS ARE CONTENT,
PERFORMANCE, DISTRIBUTION AND CROSS-PLATFORM GAPS, NOT HIDDEN FAILURES.**

---

## 1. Status vocabulary

| Status | Meaning |
|---|---|
| `FIXED` | Reproduced, corrected and re-verified in the final build. |
| `OPEN` | Real defect or gap with no fix in D23. |
| `BLOCKED` | Cannot be fixed without external hardware, assets, approval or services. |
| `BY DESIGN` | Expected behaviour, recorded so it is not mistaken for a defect. |

---

## 2. Defect list

| ID | Severity | Area | Defect / limitation | Status | Evidence and resolution |
|---|---|---|---|---|---|
| D23-D01 | High | Asset import | The first two `BuildAll` runs failed all 13 characters and 4 animals with `FileNotFoundException: No importer`. A folder created with `System.IO.Directory.CreateDirectory` was not registered with the AssetDatabase in batch `executeMethod`, so `ImportAsset` reported the new FBX as missing. | **FIXED** | `EnsureFolder` creates each segment via `AssetDatabase.CreateFolder` before the copy/import; the final run imported 32/32 with 0 failures. |
| D23-D02 | High | Materials | Character materials logged missing textures because the P01 root was prefixed twice (`.../Character/Assets/_Project/...`). | **FIXED** | `EnsureCharacterMaterial` now takes the texture stem only and resolves it against the P01 root; `MAT_*` assets carry real `_BaseMap`/`_BumpMap` references. |
| D23-D03 | High | Props | Every prop failed with `NullReferenceException` after the material folder was created outside the AssetDatabase. | **FIXED** | The prop material path now uses `EnsureFolder`; all 15 props imported and built. |
| D23-D04 | High | Resources | The generators had copied raw FBX into `Resources/D23`, which would duplicate the prefab path for `Resources.Load`. | **FIXED** | The pipeline builds the prefab, then deletes the staging FBX and its meta; exactly one prefab remains per asset. Registers record the retained import path and the shipped prefab. |
| D23-D05 | Medium | Verification | The quest-prop check ran before any M7 station existed, so it always reported 0. | **FIXED** | The check moved into the M7 station block and now also asserts the Field Cutter prop instance; final result passes. |
| D23-D06 | Medium | Item coverage | `solvent` was never granted because no objective text contains the word; the solvent prop was therefore unused. | **FIXED** | `ResolveGrant` maps the M9 gallery-gate objective to `solvent`; the built player verifies the solvent can on the M9 gate objective. |
| D23-D07 | High | Cast art | Cast is procedural on shared P01 head topology and garment pattern; no unique sculpt, no scanned likeness, no facial blendshapes, no lip-sync. | **OPEN** | Character register and per-asset limitations. Needs a face/costume art pass and blendshape set. |
| D23-D08 | High | Audio | No approved voice cast, score or final mix exists for M7–M30 or C11–C14. | **BLOCKED** | Awaiting approved assets. No placeholder voice is claimed. |
| D23-D09 | Medium | Cinematics | M7–M30 set pieces are provisional runtime geometry; no hero-quality cinematic coverage for the middle campaign. | **OPEN** | D23 host uses D19-style runtime sets. C01-A, C03–C10 and C16–C18 remain absent from the wider project. |
| D23-D10 | Medium | Wildlife | Wildlife uses ambient home-radius wander only; no flee/graze/attack behaviour tree, no gull flight navigation. | **OPEN** | Wildlife register. Suitable for ambience, not systemic ecology. |
| D23-D11 | Medium | Acquisition | `GOV-09` military radio remains `BLOCKED / PAID_NOT_ACQUIRED`; the in-house radio does not close it. | **BLOCKED** | Asset and licence register. |
| D23-D12 | Medium | Windows | Windows x64 D23 build not produced; no host to run it. | **BLOCKED** | D22 Windows build is preserved but does not contain D23 assets. |
| D23-D13 | Medium | Apple Silicon | Apple Silicon D23 build not produced; no host to run it. | **BLOCKED** | D22 arm64 build is preserved but does not contain D23 assets. |
| D23-D14 | Medium | Performance | No D23 Profiler capture or soak test; 60 fps is unproven with the added cast, wildlife and props. | **OPEN** | Do not claim 60 fps. The build completed and the verifier ran without crash. |
| D23-D15 | Low | Cast behaviour | Cast prefabs are placed with a marker and an idle/ambient animator; there is no dialogue behaviour tree or conversation camera. | **OPEN** | Mission dialogue remains catalogue/UI-driven. |
| D23-D16 | Low | Distribution | macOS build is ad-hoc signed and not notarized; no installer. | **OPEN** | Portable app only. Needs signing/notarization before distribution. |
| D23-D17 | Low | Build warnings | The Intel build reports 1 non-fatal warning (Unity Intel macOS deprecation). | **BY DESIGN** | 0 errors; recorded for platform planning. |

---

## 3. Verification after fixes

| Run | Result |
|---|---|
| Final `-verifyD23` | **110 / 110 passed, 0 failed**, exit 0 |
| Asset import | characters=13, wildlife=4, props=15, failures=0 |
| Blender validation | 13 + 4 + 15 assets, 0 failures |
| Intel build | Success, 0 errors, 1 warning |

The final run was repeated after the last code change (solvent mapping, set
dressing, prop checks) and passed cleanly. No failure was suppressed: the failed
checks from earlier runs are listed above with their fixes.

---

## 4. Regression status

D23 does not modify the approved opening/ending content or the D21/D22 evidence.
The D22 built-player suite was re-run on the D23 Intel build and passed **96 / 96**
with 0 failures (`Evidence/D23/D23_REGRESSION_D22.log`). The D22 evidence directory
was restored byte-for-byte from a backup after the run so the preserved D22 records
are unchanged.

---

## 5. Limitations not treated as defects

- The cast is original procedural work, not celebrity likeness.
- The reef eel is a custom species mesh, not a reskinned fish.
- The in-house radio is deliberately not a `GOV-09` substitute.
- Maren and Rusk exist as assets but are not spawned because canon kills them.
