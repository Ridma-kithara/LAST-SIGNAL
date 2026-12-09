# LAST SIGNAL — Brand Identity System

This folder holds three distinct, original identities:

| Identity | Role | Folder |
|---|---|---|
| **RK VANTAGE GAMES** | Studio | `Studio_RK_Vantage/` |
| **NEXUS FORGE** | Competition team / technology group | `Team_Nexus_Forge/` |
| **LAST SIGNAL** | The game | `Game_LastSignal/` |

They are separate marks with separate palettes, construction logic and
animation scenes. The game identity is not reused for the studio or the team.

## Status

| Item | State |
|---|---|
| RK VANTAGE GAMES vector logo + mark, dark/light | Original, complete |
| NEXUS FORGE vector logo + mark, dark/light | Original, complete |
| Transparent PNG exports | Complete, 2× rasterised from vector |
| 4K and 1080p presentation plates | Complete, dark and light |
| Animated reveals (`.blend` + MP4 + GIF) | Complete for all three identities |
| LAST SIGNAL vector logo + mark, dark/light | Original, complete |
| LAST SIGNAL title logo, icon and sting | Original, complete |
| Official owner-supplied studio/team marks | **Still not supplied** |
| Story opening cinematic | 28 s canon-safe teaser delivered; final C01 scheduled |

The studio and team identities in this folder are **original designs created
for this project**. They are not copies or reconstructions of any owner-supplied
file, and they are not described as the official registered trademarks of those
organisations. If the owners later provide their real marks, replace the files
in `Source/` and re-run the export and animation commands. The game does not
currently display either identity as an official trademark.

## Folder layout

```
Logos/
  Studio_RK_Vantage/
    Source/     4 SVG sources (logo/mark, dark/light)
    Exports/    transparent PNGs, 4K + 1080p plates, 1024 mark plates
    Animations/ editable .blend, 1080p MP4, GIF, poster
    identity_manifest.json
  Team_Nexus_Forge/
    Source/  Exports/  Animations/  identity_manifest.json
  Game_LastSignal/
    Source/     4 SVG sources (logo/mark, dark/light) + editable .blend
    Exports/    transparent PNGs, 4K + 1080p plates, 1024 mark plates
    Application_Icon/ .ico, .icns and multi-size PNG icons
    Animations/ editable .blend, 1080p MP4, GIF, poster, frames
    identity_manifest.json
  branding_manifest.json
```

## Provenance

Every mark is drawn from scratch by project scripts. No stock image, AI image,
downloaded logo or third-party icon is used.

| Script | Produces |
|---|---|
| `UnityProject/Tools/Branding/generate_identities.py` | the 8 SVG sources and identity manifests |
| `UnityProject/Tools/Branding/export_identities.py` | Chrome-rasterised transparent PNGs, presentation plates, GIFs, hashes |
| `UnityProject/Tools/Branding/render_identity_animation.py` | 3D reveal `.blend`, 120-frame 1080p MP4, 4K still |
| `UnityProject/Tools/Blender/generate_branding.py` | LAST SIGNAL title logo and glyph |
| `UnityProject/Tools/Branding/generate_game_identity.py` | LAST SIGNAL vector SVG masters, dark/light raster variants and identity manifest |
| `UnityProject/Tools/Branding/compose_branding.py` | LAST SIGNAL presentation art, icons, `.ico`, `.icns`, Unity Resources |
| `UnityProject/Tools/Branding/render_logo_reveal.py` | LAST SIGNAL reveal frames and GIF |
| `UnityProject/Tools/Branding/render_logo_video.py` | LAST SIGNAL 1080p H.264 reveal MP4 from the frames |
| `UnityProject/Tools/Blender/logo_reveal_scene.py` | LAST SIGNAL editable reveal scene |

Re-run order for the studio and team identities:

```sh
python3 UnityProject/Tools/Branding/generate_identities.py
python3 UnityProject/Tools/Branding/export_identities.py

/Applications/Blender.app/Contents/MacOS/Blender --background \
  --python UnityProject/Tools/Branding/render_identity_animation.py -- \
  --svg Logos/Studio_RK_Vantage/Source/STUDIO_RK_VANTAGE_Logo_dark.svg \
  --identity rk --name RK_VANTAGE_LogoReveal \
  --out-blend Logos/Studio_RK_Vantage/Animations/RK_VANTAGE_LogoReveal.blend \
  --frames /tmp/rk_frames \
  --mp4 Logos/Studio_RK_Vantage/Animations/RK_VANTAGE_LogoReveal.mp4 \
  --still Logos/Studio_RK_Vantage/Exports/RK_VANTAGE_Cinematic_Still_4K.png

/Applications/Blender.app/Contents/MacOS/Blender --background \
  --python UnityProject/Tools/Branding/render_identity_animation.py -- \
  --svg Logos/Team_Nexus_Forge/Source/TEAM_NEXUS_FORGE_Logo_dark.svg \
  --identity nx --name NEXUS_FORGE_LogoReveal \
  --out-blend Logos/Team_Nexus_Forge/Animations/NEXUS_FORGE_LogoReveal.blend \
  --frames /tmp/nx_frames \
  --mp4 Logos/Team_Nexus_Forge/Animations/NEXUS_FORGE_LogoReveal.mp4 \
  --still Logos/Team_Nexus_Forge/Exports/NEXUS_FORGE_Cinematic_Still_4K.png
```

Re-run order for LAST SIGNAL:

```sh
/Applications/Blender.app/Contents/MacOS/Blender --background \
  --python UnityProject/Tools/Blender/generate_branding.py
python3 UnityProject/Tools/Branding/compose_branding.py
python3 UnityProject/Tools/Branding/generate_game_identity.py
python3 UnityProject/Tools/Branding/render_logo_reveal.py \
  --logo Logos/Game_LastSignal/Exports/LAST_SIGNAL_Logo_Transparent.png \
  --out Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal \
  --name LAST_SIGNAL_LogoReveal
/Applications/Blender.app/Contents/MacOS/Blender --background \
  --python UnityProject/Tools/Branding/render_logo_video.py -- \
  --frames Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal/frames \
  --out Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal \
  --poster Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal_Poster.png
/Applications/Blender.app/Contents/MacOS/Blender --background \
  --python UnityProject/Tools/Blender/logo_reveal_scene.py -- \
  --logo Logos/Game_LastSignal/Exports/LAST_SIGNAL_Logo_Transparent.png \
  --out Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal.blend
```

## Design notes

- **RK VANTAGE GAMES** — gold aperture/beacon mark with an ivory spine and a
  horizon rule. Dark field: gold `#C8A24A` on ivory `#F2EDE2`. Light field:
  gold `#A67C1E` on navy `#0B1A24`.
- **NEXUS FORGE** — interlocking N-frame with a cyan bed, orange ember and a
  white-hot spark. Dark field: orange `#FF6B2C`, cyan `#59C7D8`. Light field:
  orange `#D9501B`, cyan `#137D92`.
- **LAST SIGNAL** — signal-wave glyph and condensed wordmark; the existing
  game identity is unchanged.

The wordmarks are set in **LAST SIGNAL Display Bold**, an original typeface
built for this project by `UnityProject/Tools/Branding/custom_type.py` and
shipped as `Logos/Fonts/LastSignalDisplay-Bold.ttf` under
`Logos/Fonts/LAST_SIGNAL_Display_LICENSE.txt`. No system or third-party font is
embedded in the SVG, PNG, plate or animation masters, so there is no
font-licensing gate on the identities. The SVG geometry remains the master; the
PNG and video files are derivatives. `Logos/branding_manifest.json` records the
typeface provenance and SHA-256 hashes for every identity deliverable.

## Unity configuration

`UnityProject/Assets/Editor/BrandingPlayerSettings.cs`
(`LAST SIGNAL ▸ Branding ▸ Apply Player Settings`) imports the LAST SIGNAL icon
set and writes product name, company and window settings. The studio and team
marks are not written into Player Settings: the game ships under the LAST SIGNAL
icon, with RK VANTAGE GAMES as the company name.

## Cinematic

The story opening cinematic C01 remains scheduled, not finished. The approved
Story Bible fixes the premise, the 2:10 structure and the 45-second cockpit
opening, but not the shot list, lens choices or cut rhythm.

Delivered in this follow-up:

- `Documentation/03_Production/Cinematic/PHASE4_FOLLOWUP_STORYBOARD.md` — canon
  table, final C01 beat structure, and a shot-by-shot teaser board with every
  unspecified choice marked as a proposal.
- `Documentation/03_Production/Cinematic/Exports/LAST_SIGNAL_Prologue_Teaser_1080p.mp4`
  — 28 s, 1920x1080, 24 fps, H.264 + AAC, assembled from shipped island stills.
- `Documentation/03_Production/Cinematic/Exports/LAST_SIGNAL_Prologue_Teaser_Poster.png`
  — 1920x1080 poster frame.
- `Documentation/03_Production/Cinematic/Audio/PROLOGUE_AMBIENCE.wav` — original
  synthesised ocean/drone ambience, no library recording.

The teaser depicts no crash, character, tower light or voice, because those are
not built or approved. A final voiced/score cinematic still needs an approved
shot list, cockpit and character assets, casting and music.

## Remaining blockers

1. **Owner-supplied marks.** The real RK VANTAGE GAMES and NEXUS FORGE files
   have not been supplied. The original identities here are project-created
   stand-ins for presentation and are labelled as such. Owner action: supply
   the registered files and replace `Source/` if required.
2. **Built-player icon check.** Icons are configured and read back in the
   Editor. The follow-up build verification records whether a launched player
   shows the icon.
3. **Font licensing.** See the note above.
