# LAST SIGNAL — D25 Defect and Dependency Register

**Phase:** D25 — Master Production, Quality Completion & Final Gameplay
**Recorded:** 9 December 2026
**Baseline:** D24 release candidate, `main` @ `23c5778`
**Status vocabulary:** the same five labels used in `D25_PRODUCTION_MATRIX.md`.

This register carries every D25 item that is not VERIFIED COMPLETE. Nothing here is a
hidden failure: each row names the owner action or external dependency that closes it.

---

## 1. Blocked (external dependency)

| ID | Item | Why blocked | Owner / dependency | Next action |
|---|---|---|---|---|
| D25-B01 | Character voice acting | No approved voice masters exist; no cast has been recorded | Owner: casting, studio, performance direction | Record the canonical lines; deliver 48 kHz WAV masters with script IDs |
| D25-B02 | Lip-sync | Depends on B01 | Owner (voice masters) + animation | Build jaw/lip curves from the delivered takes |
| D25-B03 | Original score and final mix | Only procedural beds and cues exist | Owner: composer, mix engineer | Commission the score; deliver stems and a final 5.1/2.0 mix |
| D25-B04 | GOV-09 Military Radio official asset | Paid asset never acquired; no licence in the project | Owner: purchase approval | Buy and licence it, or formally waive it and keep the lawful Blender replacement |
| D25-B05 | Windows x64 runtime proof | D25 Windows build is produced but cannot be launched on this Intel macOS host | Owner: Windows 10/11 machine | Run `LAST SIGNAL.exe`, complete the acceptance script in `BUILD_NOTES_D25.md` |
| D25-B06 | macOS Apple Silicon runtime proof | D25 ARM64 build is produced but cannot be launched on this Intel host | Owner: Apple Silicon Mac | Right-click → Open, run the same acceptance script |
| D25-B07 | Code signing / notarisation | No certificates or notary credentials in the project | Owner: Apple Developer / Windows certificate | Sign and notarise only if external distribution is intended |
| D25-B08 | GitHub Wiki publication | Wiki cannot be enabled on a private repository on the current Free plan | Owner: plan upgrade or public-repo decision | Export the 57-page wiki source as artefacts until the plan changes |

## 2. Partially complete (production gap)

| ID | Item | What exists | What is missing | Next action |
|---|---|---|---|---|
| D25-P01 | C01-A, C03–C10, C16–C18 character performance | In-engine camera/subtitle presentations with canon locations, 2–5 shots each; library coverage verified in the built player | Rendered character acting, facial performance, lip-sync, final audio | Produce performance takes and integrate them into the clip runtime |
| D25-P02 | AAA character parity | 14 distinct characters, 13 multi-material prefabs + Rowan's live rig; 13/13 distinct appearance signatures; facial shape keys on all 13 prefabs | Scanned/sculpted likenesses, costume tailoring, grooming, per-character body proportions beyond the shared P01 rig | Character-art production pass |
| D25-P03 | Animation set | Procedural/Animator-driven motion, nine canonical actions, shared humanoid rig | Authored `.anim` performance clips and unique per-character idles | Animation production pass |
| D25-P04 | Open-world traversal | 260 m playable campaign slice with the canon island shape, structures and wildlife | Full 70.3 km² playable envelope | World streaming and content build-out |
| D25-P05 | Performance | D24 measured 32.5 fps @ 2304×1440 on the Intel host; D25 preserves the measurement and does not claim 60 fps | Approved target frame rate and a GPU/CPU profile pass | Profile the D25 build on target hardware |
| D25-P06 | Audio mix | 119 original WAV assets with complete menu, island, weather, wildlife, movement, interaction, combat and cinematic coverage; one listener enforced; four persisted buses | Final loudness standard, dynamic mix, surround, human audition | Mix pass after B03 |
| D25-P07 | Registers | Character, wildlife, asset, mission, cinematic, audio and defect registers exist | Owner sign-off on the remaining gaps | Review and close each row |
| D25-P08 | C01-A and C10 playback | Both clips are authored in `D21CinematicLibrary` and verified present in the built player | No automatic trigger: the D20 opening owns the C01 beat and the ending service takes M30 into C11–C14 | Decide whether C01-A and C10 should play in the shipped flow |

## 2a. Fixed in the 11 December audio and gameplay pass

| ID | Defect | Root cause | Fix | Evidence |
|---|---|---|---|---|
| D25-F01 | Silence after startup | Island scenes had no `AudioListener`; the menu listener was destroyed on load | `AudioListenerGuard` plus a two-second director re-assert | 39/39 `-verifyD25Play`, one listener, active island music |
| D25-F02 | No island ambience/wildlife | Beds existed but were unheard; wildlife had no cues | Listener fix, bed volume correction, spatial bird/goat/rat/eel calls | ambience built + clips assigned |
| D25-F03 | Silent movement/interaction/combat events | No clips for jump, land, blocked hit, Warden footsteps, doors, stations, crafting, save | 44 new original clips wired to the real gameplay paths | 43/43 library load, live source check |
| D25-F04 | Off-camera Warden attacks | Camera never turned toward an unseen shooter | Damage-aware `ThirdPersonCameraRig.FramePoint` assist; mouse input cancels it | combat runtime checks; manual combat previously proven |
| D25-F05 | Harsh M1 bleed | Bleed drained 0.7 HP/s before the player could bandage | Reduced to 0.45 HP/s; bandage flow unchanged | code + playtest prerequisite |
| D25-F06 | Camera target bar lost after a hit | Target was only refreshed inside locked-cursor input | Threat scan now runs before the input gate | `CurrentTarget` set on damage |

## 3. Canon gap disclosed, not patched

| ID | Item | Observation | Decision |
|---|---|---|---|
| D25-C01 | Manifest bonded-copy route (M20.1) | `evidence_full` / `evidence.level` is read by the shipped ending/frame code, but the M20.1 bonded-copy acquisition does not raise it in normal play. Handover therefore cannot become available from a real bonded copy in the current slice. | Recorded as a canon gap. No silent test-only grant was added. The D12 console states the requirement and the verification does not fake Full Evidence. Owner/content fix required. |

## 4. Environment and evidence limits

| ID | Item | Limit |
|---|---|---|
| D25-E01 | Host | Verification ran on the Intel Mac only (Core i9-9980HK, Radeon Pro 5500M, 64 GB, macOS 26.7.3). |
| D25-E02 | Build JSON | Every D25 build record writes `runtime_tested_on_host: false`. Intel runtime proof is a separate record, `D25_RUNTIME_INTEL.json`, written after a real launch. |
| D25-E03 | Screenshots | D25 captures the menu title stage, the D12 gate and campaign completion. Character, wildlife and prop art evidence remains the preserved D24/D23 render set; no new render is claimed as D25. |
| D25-E04 | PDF | The D25 PDF is exported from the final DOCX; it is a rendering of the report, not a separately authored document. |

---

Every row above is carried into `D25_PRODUCTION_MATRIX.md` §12–§13. A row moves to
VERIFIED COMPLETE only when the named evidence exists in the repository.
| D25-P10 | D24 menu-composition check | `-verifyD24` passed 41/41 on the D24 and rebuilt D25 players | One timing-sensitive failure on the first installed run ("two distinct compositions"); passed on immediate re-run | Make the composition comparison tolerant of frame timing |
