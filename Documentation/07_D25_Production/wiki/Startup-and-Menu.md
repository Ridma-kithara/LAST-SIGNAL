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

## Loading between menu and island

New Game, Continue and Load no longer swap scenes synchronously. A persistent loading
screen (`SYSTEM_LoadingScreen`) stays above the transition while the island scene is
loaded asynchronously with `allowSceneActivation = false`. The bar and the caption are
driven by real milestones, not a timer:

| Stage | Milestone |
|---|---|
| OPENING THE SIGNAL LOG | scene request accepted |
| LOADING ISLAND GEOMETRY | `AsyncOperation.progress` to 0.9 |
| INITIALISING WORLD | activation begins, world builders run |
| SHAPING TERRAIN AND STRUCTURES | `D20WorldBootstrap.HasBuiltScene` |
| PREPARING PLAYER | `ThirdPersonController` resolves |
| PREPARING MISSION | `MissionService` resolves |
| SIGNAL ACQUIRED | hand-off, overlay fades |

Gameplay input is gated with `GameInput.Blocked` until the overlay has faded, so a key
pressed during the wait cannot move or fight. A second click cannot queue a second load.
If the scene fails to open, the overlay says so and returns to the menu instead of hanging.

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

New Game · Continue · Load Game · Settings · Controls · Credits · Quit.

Settings is split into **Settings** (resolution, quality, sensitivity, fullscreen, invert,
skip idents, subtitles), **Audio Options** (Master, Music, Sound Effects, Ambience),
**Graphics Options** (texture, shadow, anti-aliasing, vsync, post-processing, motion blur,
depth of field) and **Accessibility** (UI scale, high contrast, reduced motion).
**Controls** is a first-class menu page, not a tooltip.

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
| Light strike | `LMB` / `F` | Right trigger |
| Heavy strike | `RMB` | Right bumper |
| Guard (hold) | `Ctrl` | Left trigger |
| Dodge | `Alt` | B / Circle |
| Toggle controls card | `F1` | — |

## Close-quarters combat

Rowan fights with the pry bar and field cutter already in the survival kit. There are no
superpowers and no firearms for the player: every engagement is a Warden patrol met at
close range, and every action is paid for from the stamina bar.

- **Light strike** — 16 base damage, 0.42 s recovery, chains up to three times with a
  14 % per-step bonus inside a 1.15 s window.
- **Heavy strike** — 31 base damage, 0.9 s recovery, larger stagger and knockback.
- **Guard** — cuts incoming damage to 25 %, slows movement to 55 %, drains stamina while
  held; a break staggers the camera and drops the guard.
- **Dodge** — 18 stamina, 0.24 s of immunity and a burst of movement.
- A field cutter in the inventory adds 25 % damage. Wardens stagger, flash, telegraph a
  baton strike and are **driven off** rather than killed. Defeat never clears a mission
  flag, so the canonical chain and endings are unchanged.

The HUD adds a centre hit marker, a Warden health bar with live numbers, and a controls
card that appears on arrival and returns on `F1`.

There is no full key-rebinding screen; look sensitivity and Y-inversion are configurable in
Settings → Controls. That is recorded as a limitation, not presented as a feature.
