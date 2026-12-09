# Production status — D24

**Verdict: RELEASE CANDIDATE.** Complete and playable on macOS Intel end to end; not a
finished commercial release.

## Delivered and verified in the built player

- Startup: RK VANTAGE → NEXUS FORGE → LAST SIGNAL idents, skippable, never replayed
  when returning to the menu.
- Main menu: realtime 3D island diorama with six-shot camera choreography, ocean, storm
  sky, forest passes, gulls and rain; mouse, keyboard and controller navigation.
- Campaign entry: New Game → opening cinematic → M1 with the wound objective and cockpit
  prompt live; Continue and Load work.
- Campaign chain: M1–M30 complete 30/30 in the verification harness and leave no mission
  active.
- Endings: four in-engine presentations (C11 Clear Sky, C12 Black Box, C13 Open Channel,
  C14 Standing Watch), each with a title card and credit roll.
- Characters: 14 canonical characters resolve; 13 cast prefabs plus Rowan's live rig.
- Wildlife: 4 species, 51 animals.
- Audio: 51 project-owned WAV files, three ident stings.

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
| C01-A cockpit prelude, C03–C10, C16–C18 | Connective cinematics absent; transitions carry the story |
| `GOV-09` Military Radio | Paid organiser asset never purchased; CC0 stand-in only |
| Unique character sculpts | Shared P01 topology; identity by garment/hair/colour/proportion |
| Signed/notarised macOS builds | Gatekeeper warns on a fresh machine |

Full record: [`D24_CONSOLIDATED_EXECUTION_REPORT_v1.0.md`](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_CONSOLIDATED_EXECUTION_REPORT_v1.0.md)
