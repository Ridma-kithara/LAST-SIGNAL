# D24 → D25 Regression and Improvement Register

**Record date:** 10 December 2026
**Baseline:** D24 release candidate, commit `35e2148` (preserved; sources and builds untouched)
**Current:** D25 master production, this polish pass
**Method:** source diff, shipped-player verification logs, and a fresh audit of the
menu, loading, combat, audio and branding paths. Every row states what was actually
inspected, not what was intended.

---

## 1. What D24 actually contained

| Area | D24 state | Evidence |
|---|---|---|
| Startup | Three ordered MP4 idents (RK VANTAGE → NEXUS FORGE → LAST SIGNAL), per-stage stings, static-mark fallback, skip after a grace period | `StartupSequence.cs`, `D24_STARTUP_AND_MENU_REPORT_v1.0.md` |
| Menu | Runtime-built menu with NEW GAME, CONTINUE, LOAD GAME, SETTINGS, CREDITS, QUIT; 3D island diorama, rain/fog, six-shot camera | `MainMenuController.cs`, `MenuCinematic.cs`, `MenuShotDirector.cs` |
| Loading | None. `SceneManager.LoadScene(islandScene)` was synchronous; the menu disappeared and the player waited through scene activation and synchronous world construction with no feedback | D24 `MainMenuController.LoadIsland` |
| Player combat | No player attack. `WardenPatrolAgent` could spot, pursue and fire; `PlayerSurvival` had health, stamina and hazards | `WardenPatrolAgent.cs`, `PlayerSurvival.cs` |
| Enemy health | `EnemyDefinition` data asset only; patrol agents had no health pool, hit reaction or defeat state | `Data/EnemyDefinition.cs` |
| Audio | 69 original WAVs, music/UI/Foley/ambience/radio sources; one master volume; combat clips existed but were labelled placeholders and unused | `AudioDirector.cs`, `SettingsService.cs`, `generate_d18_audio.py` |
| Controls reference | None in the menu; the HUD showed vitals and objectives only | `MainMenuController.cs`, `Phase6UI.cs` |
| Settings | Master volume, quality, resolution, sensitivity, fullscreen, invert Y, skip intros, graphics, accessibility | `D24_STARTUP_AND_MENU_REPORT_v1.0.md` §B |
| Branding | Three separate identities, owner-supplied masters | `Logos/`, `Resources/Branding/` |

D24 was better than D25 in one specific respect: the ident sequence reliably appeared
on a fresh profile. D25 kept the same code and assets, but the verification harnesses
persisted `SkipIntros = true` in `PlayerPrefs`; a later launch therefore skipped all
three logos. That is a real D25 regression, not a missing asset.

---

## 2. Regressions found in D25 and fixed in this pass

| ID | Finding | Root cause | Fix | Status |
|---|---|---|---|---|
| R-D25-01 | Studio/game logos absent on launch of the installed D25 app | `SettingsService.SetSkipIntros(true)` persisted by `-verifyD25`/`-verifyD24`/`-verifyStartup` and by older test runs | Added a non-persistent session override; all verification harnesses now use it. A build stamp (`D25R2`) forces the idents once after an update even if an old skip is stored | **FIXED** — session-only skip, new build stamp |
| R-D25-02 | New Game / Continue / Load froze with no feedback | Synchronous `SceneManager.LoadScene` plus synchronous world construction | Persistent loading screen with asynchronous activation, real milestones (`scene progress`, `D20WorldBootstrap.HasBuiltScene`, player bound, `MissionService`, HUD), input gate | **FIXED** — `LoadingScreen`, `GameInput` |
| R-D25-03 | Clicking New Game repeatedly could queue scene loads | No in-flight guard | `LoadingScreen.BeginLoad` refuses a second load and the menu is made non-interactive | **FIXED** |
| R-D25-04 | Menu lacked a controls/combat reference | Never built | `CONTROLS` menu page and an in-game F1 card | **FIXED** |
| R-D25-05 | Audio had only one volume control | No mixer buses | Master / Music / SFX / Ambience buses persisted and applied by `AudioDirector`; dedicated Audio Options page | **FIXED** |
| R-D25-06 | Combat sounds existed but were unused placeholders | No combat system | Six new project-generated clips (light/heavy swing, guard impact, dodge, player hurt, enemy alert) wired to the new combat path | **FIXED** — 75 original WAVs total in Resources |
| R-D25-07 | Warden patrols could not be fought | No health/reaction layer | `CombatEnemy` component; non-lethal "driven off" defeat that cannot block a mission | **FIXED** |
| R-D25-08 | No player attack | No combat controller | `PlayerCombat`: light/heavy/chain, guard, dodge with i-frames, stamina prices, hit detection, hit marker, target bar | **FIXED** |
| R-D25-09 | Game fell silent after leaving the menu | Island scenes had no `AudioListener` | `AudioListenerGuard` + director re-assert; 44 further original cues; movement/interaction/environment/combat/cinematic wiring | **FIXED** — 119 original WAVs, 39/39 runtime audio checks |

---

## 3. Improvements carried from D24 (not regressed)

| Area | D24 behaviour | D25 state in this pass |
|---|---|---|
| Three idents | RK → NEXUS → LAST SIGNAL with stings | Unchanged; runs after the build stamp clears the stale skip |
| Menu diorama and camera | 3D island, rain, fog, six shots | Unchanged |
| Save/load | Three slots, autosave, restore, corruption handling | Unchanged; loading screen wraps the same restore path |
| Missions and canon | M1–M30 + D12, four endings and precedence | Unchanged; no combat state is written into campaign flags |
| Cinematics | C01 opening, C02/C15, C11–C14 endings | Unchanged |
| Accessibility | UI scale, subtitles, high contrast, reduced motion | Unchanged; audio buses added alongside |

---

## 4. D24 features that were weak and are improved rather than restored

| Feature | Weakness | Improvement |
|---|---|---|
| Loading | Blank wait | Milestone-driven loading presentation with the LAST SIGNAL mark |
| Audio | Master only; combat silent | Four buses; new combat set; footsteps already surface-aware |
| Warden encounters | Could only be avoided or suffered | Can be guarded, staggered and driven off; mission triggers remain safe |
| Settings | Generic list | Separate Audio, Graphics, Accessibility and Controls pages |
| Menu navigation | Click sound only | Hover and click cues on every button, scaled by the SFX bus |

---

## 5. Verification of this register

- `-verifyD25Play` exercises the loading screen, the six combat clips, the audio bus
  maths, a real light and heavy hit on a Warden, guard damage reduction, dodge
  i-frames and stamina refusal. It writes `D25_PLAY_VERIFY.log` and screenshots.
- `-verifyD25`, `-verifyD23`, `-verifyD24` and `-verifyStartup` are re-run to prove
  the campaign, saves, menus and openings were not regressed.
- The start-up skip is now session-scoped, so the next manual launch of
  `/Applications/LAST SIGNAL.app` shows all three logos.

**Result:** the D24 baseline remains intact in the archive and history. The D25
regressions listed above are fixed in source and are verified in the rebuilt player;
any row not re-verified in the final build is marked in the D25 production matrix.
