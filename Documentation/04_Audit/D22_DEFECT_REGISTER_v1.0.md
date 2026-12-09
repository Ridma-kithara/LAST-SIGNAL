# D22 — Defect Register (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Scope:** defects, regressions and recorded limitations found during the D22 graphics, ending, build and verification work  
**Determination:** **NO OPEN BLOCKER IN THE macOS INTEL BUILD. ONE FLAKY VERIFICATION PATH WAS MITIGATED AND DID NOT RECUR IN FIVE CONSECUTIVE RUNS. THE REMAINING DEFECTS ARE VISUAL, PERFORMANCE, DISTRIBUTION AND CONTENT GAPS, NOT HIDDEN FAILURES.**

---

## 1. Status vocabulary

| Status | Meaning |
|---|---|
| `FIXED` | Reproduced, corrected and re-verified in the final build. |
| `MITIGATED` | A robustness change reduces the risk, but the original race was not deterministically reproduced; monitoring remains. |
| `OPEN` | Real defect or gap with no fix in D22. |
| `BLOCKED` | Cannot be fixed without external hardware, assets, approval or services. |
| `BY DESIGN` | Expected behaviour, recorded so it is not mistaken for a defect. |

---

## 2. Defect list

| ID | Severity | Area | Defect / limitation | Status | Evidence and resolution |
|---|---|---|---|---|---|
| D22-D01 | High | Continue flow | One run failed the Continue transition checks: the `SYS_CONTINUE` player was not observed within 10 s. The same build passed immediately on rerun. | **MITIGATED** | Added `[D21]` diagnostics around request/gate/start; extended the gate wait to 8 s; verified five consecutive 52/52 intro-continue runs. Root cause was not deterministically reproduced. |
| D22-D02 | High | Save verification | The verifier originally used slot 12 with a 3-slot save service, so writes failed silently. | **FIXED** | Uses slot 3 with backup/restore of the owner's record; built verifier reports no "Could not write the save slot". |
| D22-D03 | High | Save recovery test | An autosave during the Continue transition could leave a stale `.bak`, so the recovery check compared the wrong pose. | **FIXED** | The test writes the restored pose to both primary and backup immediately before corrupting the primary; 52/52 on final build. |
| D22-D04 | Medium | Ending cameras | Early C11/C12/C13/C14 island and outcome cameras framed empty haze or the wrong slope and were not usable as ending evidence. | **FIXED** | Cameras re-staged on the canonical island, relay hut, Throat-side coast and ridge; final captures inspected at 1920×1080. |
| D22-D05 | Medium | Ending interior | The relay-hut interior is dark, tight and visually primitive; the console door reads as a black rectangle. | **OPEN** | Final C11/C12/C14 room captures. Needs a dressed tuning-room set and lighting pass. |
| D22-D06 | Medium | Ending character beats | C11–C14 beat 4 is subtitle-only; no Rowan performance, Ostrander, Vask or Noor appears. | **BLOCKED** | Cast, rigs, facial animation and approved voices do not exist. Recorded in the character register and cinematic report. |
| D22-D07 | Medium | Credits | The 22-second credit roll is automatic and cannot be skipped or accelerated by the player. | **OPEN** | End screen reaches the return button only after the roll. Needs a skip/hold control and an accessibility option. |
| D22-D08 | Medium | Performance | No D22 Profiler capture, GPU trace or soak test exists; the 1080p Medium 60 fps target is unproven. D21 measured 58.7 FPS at Medium. | **OPEN** | `TEC-14`, `TEC-28` and `VIS-20` remain open. Do not claim 60 fps. |
| D22-D09 | Medium | Windows | Windows x64 build exists but was never launched. | **BLOCKED** | No Windows host. Friend-test ZIP provided; runtime parity still `BLOCKED` under `TEC-15`. |
| D22-D10 | Medium | Apple Silicon | arm64 IL2CPP build exists but was never launched. | **BLOCKED** | No Apple Silicon host. Architecture verified only. |
| D22-D11 | Low | SSAO | SSAO is subtle in the long-range island capture and only enabled on High/Ultra. | **BY DESIGN** | Preset cost decision; on/off captures and read-back checks confirm it works. |
| D22-D12 | Low | Review video | The exported review is one 9.5-minute 960×540 capture of all four endings, not four separate clips; it includes the splash and end screens. | **OPEN** | Produced with macOS `screencapture` and `avconvert`. Four per-ending clips would require a second capture/trim pass. |
| D22-D13 | Low | Distribution | macOS builds are ad-hoc signed and not notarized; Windows is unsigned. | **OPEN** | Gatekeeper/SmartScreen warnings are expected. Needs signing certificates and notarization before public distribution. |
| D22-D14 | Low | Installer | No installer or versioned artifact manifest is produced by `BuildAll`. | **OPEN** | Portable app/folder only. ZIP and hashes are produced separately. |
| D22-D15 | Low | Cinematic coverage | C01-A, C03–C10 and C16–C18 remain absent. | **BLOCKED** | No sets, cast, performances or approved audio. |
| D22-D16 | Low | Wildlife | Four canonical species are absent; the two present are proxies; no wildlife appears in the endings. | **BLOCKED** | Animal coverage register; no substitute inserted into an ending. |
| D22-D17 | Low | Graphics UI | Motion blur and depth of field are off by default and are presented as plain toggles without a preview. | **OPEN** | Functional, but the menu does not show the effect before purchase/selection. |
| D22-D18 | Low | Build warning | Intel macOS build emits one Unity deprecation warning for Intel macOS support. | **BY DESIGN** | Build succeeds with 0 errors; recorded for platform-planning purposes. |

---

## 3. Regression status

| Regression area | Final result |
|---|---|
| D21 `-verifyCinematic` | **34 / 34 passed** |
| D21 `-verifyIntroContinue` | **52 / 52 passed** |
| D21 `-verifyStartup` | **10 / 10 passed** |
| D21 `-smokeTest` | **132 / 132 passed** |
| EditMode | **116 / 116 passed** |
| PlayMode | **66 / 66 passed** |

No D21 evidence was overwritten. D22 runs use separate evidence filenames under
`Documentation/04_Audit/Evidence/D22/`.

---

## 4. Determination

**NO OPEN BLOCKER IN THE TESTED BUILD.** The save-slot and backup-test defects were
fixed and re-verified. The Continue-transition race was mitigated and passed five
consecutive runs, but because it was not reproduced deterministically it is not claimed
as a proven fix. The remaining register is a truthful list of visual, performance,
content and distribution gaps.
