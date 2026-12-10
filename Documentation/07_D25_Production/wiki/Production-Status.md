# Production status — D25

**Verdict: MASTER PRODUCTION BUILD.** Complete and playable on macOS Intel end to end,
installed at `/Applications/LAST SIGNAL.app`; not a finished commercial release.

## Delivered and verified in the built player

- Startup and menu: RK VANTAGE → NEXUS FORGE → LAST SIGNAL idents, then the emblem →
  title → main-menu sequence; skippable, never replayed when returning to the menu.
- Main menu: realtime 3D island diorama with six-shot camera choreography, ocean, storm
  sky, forest passes, gulls and rain; mouse, keyboard and controller navigation.
- Loading: asynchronous island transition behind a full-screen LAST SIGNAL loading screen,
  with real milestone captions, a blocked input gate, a no-double-load guard and a visible
  error path if the scene cannot open.
- Campaign entry: New Game → opening cinematic → M1 with the wound objective and cockpit
  prompt live; Continue and Load work and use the same asynchronous loading path.
- Campaign chain: M1–M30 plus the Act IV D12 gate, 31/31 in the built-player walkthrough.
- D12: the Quiet Window (Story Bible v1.5 §H.5) between M28 and M29, driven through its
  real charger, frame console, Counterweight panel and final PSN message.
- Endings: four in-engine presentations (C11 Clear Sky, C12 Black Box, C13 Open Channel,
  C14 Standing Watch), each with a title card and credit roll, resolved by precedence.
- Characters: 14 canonical characters resolve; 13 cast prefabs plus Rowan's live rig.
- Wildlife: 4 species, 51 animals.
- Cinematics: 14-clip library (C01-A, C02, C03–C10, C15–C18); C01-A and C10 are
  library-only with no automatic trigger.
- Combat: light/heavy strikes with a three-hit chain, guard, stamina-priced dodge with
  i-frames, hit detection, Warden health bars, stagger and a non-lethal "driven off"
  defeat that cannot block a mission. Controls page in the menu and an F1 card in play.
- Audio: 119 project-owned WAV files covering menu, island, weather, wildlife, movement,
  interaction, combat and cinematic cues; three ident stings, four persisted mixer buses
  (Master/Music/Sound Effects/Ambience), one listener enforced in every scene. The
  post-startup silence defect is fixed and verified (43/43 new clips, 39/39 runtime checks).
- Camera/combat feedback: an unseen Warden that damages the player now pulls the camera
  onto the attacker (mouse input cancels the assist) and raises the target bar.

## Built and statically verified, not runtime-verified

- **Windows x64** — built, packaged and manifest-verified. Never launched: no Windows
  host was available.
- **macOS Apple Silicon** — built and manifest-verified. Never launched: the release host
  is Intel.

## Not delivered

| Gap | Consequence |
|---|---|
| Voice cast and performances | Dialogue is subtitle-led; no spoken line exists |
| Original score and final mix | Four procedural music beds, no composed score |
| Lip-sync takes | Shape keys exist but are not driven by performance |
| Character performance inside cinematics | Clips are camera/subtitle presentations |
| `GOV-09` Military Radio | Paid organiser asset never purchased; in-house prop only |
| Unique character sculpts | Shared P01 topology; identity by garment/hair/colour/proportion |
| Signed/notarised macOS builds | Gatekeeper warns on a fresh machine |

Full record: [`D25_PRODUCTION_MATRIX.md`](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/07_D25_Production/D25_PRODUCTION_MATRIX.md)
and [`D25_INSTALLATION_AND_PLAYTEST.md`](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/07_D25_Production/D25_INSTALLATION_AND_PLAYTEST.md).
