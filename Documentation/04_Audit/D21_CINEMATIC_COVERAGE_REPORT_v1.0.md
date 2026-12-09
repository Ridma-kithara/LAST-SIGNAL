# D21 — Cinematic Coverage Report (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Authority:** Story Bible v1.5 §D/§F; Production Bible v1.4 §K.1–§K.12  
**Determination:** **C01 PARTIAL; C02 AND C15 IMPLEMENTED ON A REUSABLE PIPELINE; C03–C14, C16–C18 STILL NOT IMPLEMENTED OR BLOCKED**

---

## 1. What D21 changed

D20 had one bespoke opening script (`D20OpeningCinematic.cs`). D21 adds a
data-driven cinematic runtime so act beats share one tested player:

| Component | File | Purpose |
|---|---|---|
| Clip data | `Scripts/UI/D21CinematicLibrary.cs` | `D21Shot`, `D21CinematicClip`, and the C02/C15 shot lists. |
| Player | `Scripts/UI/D21CinematicPlayer.cs` | Runs any clip on unscaled time with letterbox/subtitle/title, input lock, HUD gate, skip and one restore path. |
| Director | `Scripts/UI/D21CinematicDirector.cs` | Maps M1→C02 and M6→C15, with guards against repeats, save loads and QA harnesses. |

C01 keeps its own verified script so existing behaviour cannot regress. D21 also adds
`D21ContinueTransition`, a three-shot system transition that reuses the same runtime for
the Continue hand-off; it is deliberately **not** recorded as a story cinematic.

### 1.1 New Game and Continue flow (D21)

| Step | New Game | Continue / Load |
|---|---|---|
| Menu | Sets `GameSession.PendingOpeningCinematic = true` and clears any restore/transition request. | Validates the slot, resolves the newest readable record and calls `RequestContinue(position, yaw, slot)`. |
| Context | Four canon-safe cards restate §D.1/§H.1 M1 facts. | No cards. |
| Island entry | C01 plays once after the island loads. | `SYS_CONTINUE` plays: island overview → saved region → third-person hand-off. |
| Control | Locked, HUD hidden, saves blocked for the full C01. | Locked, HUD hidden, saves blocked for the 8.5 s transition. |
| Hand-off | C01 marks itself seen, restores control, starts/keeps M1 active and writes the first save. | The save controller has already restored the world; the runner re-seats the exact saved pose and returns control. |
| C01 replay | First view is not skippable; later views are skippable. | C01 is never played. |
| Bad record | — | Primary corrupt → backup recovery; both corrupt → slot shown as `UNREADABLE RECORD`, load rejected, island not loaded. |

The built verifier for this flow is `D21IntroContinueVerification` (`-verifyIntroContinue`):
52 PASS, 0 FAIL, exit 0. It drives the real menu, the real C01 restore path, the real
Phase 6 save controller and the real transition runtime.

---

## 2. Cinematic inventory and status

| ID | Title | Duration | Trigger | Runtime | Status | Gap |
|---|---|---|---|---|---|---|
| C01 | The Fall | 2:10 | New Game | `D20OpeningCinematic` | PARTIAL | 45 s cockpit crash (C01-A), Maren performance, approved voice, score and final art absent. The in-engine cut now carries Maren's and Rowan's approved M1 lines as subtitles over the approved environment beats. |
| C02 | The Island | 0:45 | M1 end | `D21CinematicPlayer` + `D21CinematicLibrary.C02` | IMPLEMENTED | Four-shot island flyover on canon geography; no character performance required. Mount Vessa reframed from the west at low altitude. Built verifier included. |
| C03 | Tideline | 0:50 | M5 entry | — | NOT_IMPLEMENTED | Village art, NPC performance and crowd animation absent. |
| C04 | The Pulse | 0:40 | M10 mid | — | NOT_IMPLEMENTED | M10 data-only; no pulse VFX. |
| C05 | The Choir | 0:55 | M16 entry | — | NOT_IMPLEMENTED | Hollows, Choir and Cantor assets absent. |
| C06 | The Reunion | 1:40 | M26 entry | — | BLOCKED | No Noor model, rig, facial set or approved voice. |
| C07 | The Ledger | 1:20 | M28 mid | — | BLOCKED | M28, Noor and Ostrander performances absent. |
| C08 | The Window | 0:35 | D12 open | — | NOT_IMPLEMENTED | D12 data-only. |
| C09 | The Long Night | 0:50 | M29 start | — | NOT_IMPLEMENTED | M29 data-only. |
| C10 | The Burst | 1:10 | M30 Part C | — | NOT_IMPLEMENTED | Tower interior/emitter VFX absent. |
| C11 | Clear Sky | 2:00 | Ending | — | NOT_IMPLEMENTED | Ending gate data-only; no ending sequence. |
| C12 | Black Box | 2:00 | Ending | — | NOT_IMPLEMENTED | No ending sequence. |
| C13 | Open Channel | 2:20 | Ending | — | NOT_IMPLEMENTED | No Counterweight/Throat staging. |
| C14 | Standing Watch | 2:20 | Ending | — | NOT_IMPLEMENTED | No oversight staging. |
| C15 | Act I transition | 0:30 | M6 end | `D21CinematicPlayer` + `D21CinematicLibrary.C15` | IMPLEMENTED | Two-shot dawn ridge and village smoke; environmental beat only. |
| C16 | Act II transition | 0:30 | M12 end | — | NOT_IMPLEMENTED | Act II not built. |
| C17 | Act III transition | 0:30 | M18 end | — | NOT_IMPLEMENTED | Act III not built. |
| C18 | Act IV transition | 0:30 | M28 end | — | NOT_IMPLEMENTED | Act IV not built. |

---

## 3. C02 — The Island (0:45)

Canon source: Production Bible v1.4 §K.1 (C02, M1 end, skippable) and Story Bible
v1.5 geography. The beat is a first full look at the island; it does not require a
character performance.

| Shot | Time | Image | Caption |
|---|---|---|---|
| 1 | 0:00–0:12 | Aerial over the south-west coast | THE ISLAND |
| 2 | 0:12–0:24 | Greenroof rainforest canopy | GREENROOF JUNGLE |
| 3 | 0:24–0:36 | Mount Vessa (780 m) | MOUNT VESSA |
| 4 | 0:36–0:45 | Cormorant Tower and the north sea | CORMORANT TOWER |

No dialogue, character or event is invented.

---

## 4. C15 — Act I transition (0:30)

Canon source: Production Bible v1.4 §K.3 (wordless time passage). Shot 1 is dawn
over the ridge above Tideline with village smoke; shot 2 pushes toward the north.
No dialogue.

---

## 5. Timeline / Cinemachine

The project does not currently include the Timeline or Cinemachine editor packages
(`Packages/manifest.json` carries only the director module). D21 therefore builds a
reusable **scripted** pipeline rather than installing packages that are not
verified in this environment. The pipeline is data-driven and testable; replacing
its sampler with Timeline/Cinemachine tracks later does not change the clip data or
the gate/restore contract. D20-V07 / D20-B06 remain open for the package work.

---

## 6. Verification

Built-player verification is run with `-verifyCinematic`, which proves C01, the D21
post-processing profile, and C02 playback, input lock, subtitle, cleanup, control return
and seen-state. The final rebuilt run is **34 PASS, 0 FAIL, exit 0**
(`Evidence/P01/D21_BUILT_CINEMATIC_VERIFY.log`).

The New Game / Continue flow is verified separately with `-verifyIntroContinue`:
**52 PASS, 0 FAIL, exit 0** (`Evidence/P01/D21_BUILT_INTRO_CONTINUE_VERIFY.log`). It
proves the four context cards, the ten-shot C01 prelude + environment cut, first-view
skip lock, locked control/HUD and deferred save, M1 hand-off, the `SYS_CONTINUE`
transition, exact pose/inventory/mission restore, no C01 replay on Continue, backup
recovery from a corrupt primary record, and rejection of a fully unreadable record.

C02 and C15 are not claimed final until a human views the built frames and the
realistic art gap is closed. C15 shares the tested runtime but is still not separately
captured (D21-V13).

---

## 7. Determination

D21 adds **two real, data-driven act cinematics** and one reusable runtime. It does
not add the character-driven cinematics (C03–C14) and cannot, because their
performances and sets remain blocked. The four endings keep their canonical names,
order and meaning and are still not presented.
