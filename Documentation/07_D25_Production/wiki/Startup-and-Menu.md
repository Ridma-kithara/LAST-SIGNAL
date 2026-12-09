# Startup and menu

## Startup order

1. **RK VANTAGE** ident — 5.0 s, 1920×1080 H.264, no audio, owner-supplied.
2. **NEXUS FORGE** ident — 5.0 s, silent, owner-supplied.
3. **LAST SIGNAL** ident — 3.2 s, silent, owner-supplied.
4. Cinematic transition into the animated main menu.

Each ident is accompanied by a project-owned sting (`Resources/Boot/`). Any ident, or the
whole sequence, can be skipped with `Esc`, `Space`, right mouse or gamepad A. Returning to
the menu from the campaign goes straight to the menu: **the idents never replay**.

If a video file is missing, the stage falls back to a static mark rather than a black
screen.

## The menu

The main menu is a **realtime 3D island diorama** rendered by a dedicated camera behind
the UI:

- 128×128 mesh generated from the same `IslandLayout.Height` field as the game, with
  menu-only relief of 2.4× so the ridge silhouette reads.
- 4,450 generated conifers and scrub clumps across interior, flank and bowl scatter passes.
- Lit URP ocean with a dedicated `MenuWater` shader: scrolling procedural normals, tight
  specular, fresnel and distance haze.
- World-aligned storm-sky cylinder (radius 900) with seam-free procedural cloud noise.
- Gulls, rain and menu-only lightning; captures are taken with the flash suppressed.
- **Six-shot camera choreography** — waterline approach, ridge glide, close pass, island
  reveal, high drift, descent — over a 59 s cycle with 2 s dolly blends.

**Honest scope:** this is a purpose-built low-cost diorama, not the playable island. It
exists to give the menu a composition and an atmosphere, and it is labelled that way in
the report and the deck.

## Options

New Game · Continue · Load · Settings (Graphics, Audio, Controls) · Credits · Exit.
Mouse, keyboard and controller are all supported; the menu is keyboard-navigable and
readable at 1280×720 and above.

## Controls

| Action | Keyboard / mouse | Gamepad |
|---|---|---|
| Move | `W A S D` | Left stick |
| Look | Mouse | Right stick |
| Sprint | `Shift` | Left stick click |
| Jump | `Space` | A / Cross |
| Interact | `E` | X / Square |
| Cycle target | `Q` | Bumpers |
| Radio | `Tab` | D-pad |
| Map / Journal / Crafting | `M` / `J` / `C` | Menu |
| Pause | `Esc` | Start |
| Skip cutscene | `Esc` / `Space` / right mouse | A / Cross |

There is no full key-rebinding screen; look sensitivity and Y-inversion are configurable in
Settings → Controls. That is recorded as a limitation, not presented as a feature.
