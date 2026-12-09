# D24 — Defect Register (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Status key:** RESOLVED / OPEN / BLOCKED / ACCEPTED

---

## A. Defects resolved in D24

| ID | Severity | Defect | Resolution | Evidence |
|---|---|---|---|---|
| D24-01 | High | Startup used static logo sprites, not the owner's logo animations | Video-first 3-stage sequence with per-stage fallback, prepare timeout and skip grace | `-verifyStartup` 14 PASS; three ident captures |
| D24-02 | High | Main menu was a static backdrop | Realtime 3D island diorama + animated rain/fog/lightning layers | `D24_MAIN_MENU.png`; menu checks in 41/41 |
| D24-03 | High | Cast faces were near-identical and had no facial shape keys | Per-character FACE profiles and Blink/JawOpen/Smile/BrowRaise keys on all 13 prefabs | 13/13 shape-key checks; register JSON |
| D24-04 | Critical | Re-exported characters silently lost animators after import (variant overrides keyed on stale FBX fileIDs) | Pipeline now unpacks model prefabs to plain prefabs and always overwrites the destination FBX | 13/13 rigged in the built player |
| D24-05 | High | Wildlife drifted on fixed radii with no species behaviour | Four species state machines, habitat-aware placement, threat reactions, gull flight | 51 animals, transitions and gull flight observed |
| D24-06 | Medium | Wildlife per-animal scene scans cost frame time | Shared player/camera lookup, distance-throttled ticks, animator culling | `D24Wildlife.cs`; perf bisects |
| D24-07 | Medium | Game-name ident had no sting | New original `STING_LAST_SIGNAL.wav` | Startup verifier loads it |
| D24-08 | Low | Windows ZIP contained `__MACOSX` resource-fork entries | Packaging switched to `ditto --norsrc --noextattr --noacl` | ZIP scan finds 0 `__MACOSX` entries |
| D24-09 | Medium | Multiple obsolete LAST SIGNAL apps appeared in Spotlight | Obsolete bundles archived under `Archive.noindex/`; Apple Silicon bundle in `.noindex` | `mdfind` returns exactly one app |
| D24-10 | Low | Menu/version label still read D23 | Label set to `RELEASE CANDIDATE · D24` | Captured menu |
| D24-11 | Medium | Field Cutter verification raced the 0.38 s swing | Check moved to the trigger frame, rest checked after 0.6 s | 41/41 stable |
| D24-12 | High | First diorama pass read as a flat pancake, then as a bare mesa with a full-height cyan hairlines across the art | Relief tuned to 2.4×, 4,450-tree interior/flank/bowl passes, world-aligned sky cylinder, dedicated water shader with fine wave tiling, divider removed, reveal shot tightened | `D24_MAIN_MENU.png`, `D24_MENU_RIDGE_SHOT.png`, `D24_MENU_REVEAL_SHOT.png` |
| D24-13 | Medium | In-engine cast capture initially photographed the gameplay camera and HUD; a direct `Animator.Play` also threw on several prefabs | Stage now renders through a dedicated off-screen camera; close-ups pose the runtime skeleton directly | `D24_UNITY_CAST_LINEUP.png`; three posed pairs |

## B. Open defects

| ID | Severity | Defect | Impact | Owner action |
|---|---|---|---|---|
| D24-R01 | High | C01-A cockpit prelude and C03–C10/C16–C18 cinematics missing | Story connective scenes are text/station led; opening starts at 0:45 of C01 | Requires cockpit set, performances, voice |
| D24-R02 | High | Character quality is procedural on shared topology | No scanned likeness, unique sculpt or costume sculpt | Art production pass |
| D24-R03 | High | No approved voice, score or final mix | All dialogue is subtitle-led; audio is procedural placeholder | Cast, record, compose, mix |
| D24-R04 | Medium | Windows x64 and Apple Silicon builds are unexecuted | Runtime behaviour on those platforms is unproven | Run the Windows/ARM checklist |
| D24-R05 | Medium | `GOV-09` paid Military Radio asset not acquired | In-house prop used instead | Owner acquisition decision |
| D24-R06 | Medium | Island scene runs ~38–46 fps on the 2019 Intel test host at Low/720p | Below 60 fps target on that hardware | Engine/render optimisation pass |
| D24-R07 | Low | Menu diorama canopy is denser on the rim than the interior and the beach/water line is hard | Cosmetic only; the diorama is not the gameplay island | Optional art pass |
| D24-R08 | Medium | Rowan's live player rig has no D24 facial shape keys | Player-character face cannot blink/speak via keys | Extend rig or accept |
| D24-R09 | Low | Reef eel population is 3 and limited to Wreck Harbor | Sparse marine life | Add eels/habitat if desired |
| D24-R10 | Low | Gull landing snaps to ground height at the landing hand-off | Minor visual pop at close range | Blend a landing clip |

## C. Known non-defects / accepted states

- The macOS Intel build reports **1 warning** (0 errors): an editor-time
  `PlayerSettings.SetIcons` count warning from `BrandingPlayerSettings` ("1 expected
  while 8 specified") for a non-macOS icon slot. It is cosmetic, does not affect the
  player, and the Windows and Apple Silicon builds report 0 warnings.
- `D24_PERFORMANCE_*.json` variance between runs (32.5–45.9 fps) is thermal/scheduling
  variance on the same binary, not a different build. Repeat runs are recorded.
- Spotlight requires a system reindex for `.metadata_never_index` markers to take
  effect without root; D24 resolves the duplicate entries by physically archiving
  the bundles instead, so no root reindex is required.
- The menu uses 2.5D atmospheric layers plus a low-cost 3D diorama; it is not the
  full gameplay island and is not claimed as such.

## D. Verification impact

No open defect invalidates the 41/41 D24, 14/14 startup or 110/110 D23 results. The
open items are quality/production gaps and unexecuted platform runtimes, and are
stated in the consolidated report and owner checklist.
