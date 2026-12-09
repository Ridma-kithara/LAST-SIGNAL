# LAST SIGNAL — D24 Document QA Report

**Documents under test**

| File | Format | Size | Produced |
|---|---|---:|---|
| `LAST_SIGNAL_D24_COMPLETE_PROJECT_REPORT.docx` | Word, editable | 38 MB | 8 Dec 2026 |
| `LAST_SIGNAL_D24_COMPLETE_PROJECT_PRESENTATION.pptx` | PowerPoint, editable | 34 MB | 8 Dec 2026 |

**Method.** Both files were generated from their Python source builders, opened in
Microsoft Word 16 and Microsoft PowerPoint 16 on the build host, saved, exported to PDF,
and inspected page by page as raster images. The Word table of contents is a live field
and was updated twice: once on open and once after a forced repagination. Slide imagery
was compared against the source files in `Documentation/06_D24_Release/media/` and the audit
evidence tree.

## Result summary

| Check | Report | Presentation |
|---|---|---|
| Opens without repair prompt | Yes | Yes |
| Page / slide count | 111 pages | 33 slides |
| Word count | 36,306 | — |
| Numbered figures | 39 | — |
| Tables | 64 | — |
| Table of contents | Live field, page numbers resolved | — |
| Missing-media placeholders | 0 | 0 |
| PDF export | `qa_report_preview.pdf`, 44 MB | `qa_presentation_preview.pdf`, 4.4 MB |
| Editable source retained | `source/build_report.py` | `source/build_presentation.py` |
| Aspect ratio | A4 portrait | 16:9 (13.333 × 7.5 in) |

## Defects found during inspection and their resolution

| ID | Severity | Defect | Resolution |
|---|---|---|---|
| DOC-01 | Critical | All fourteen cast thumbnails in the deck were the same render (Rowan) under fourteen names. Hashes differed only by noise (mean absolute difference 0.7–2.6/255). | Regenerated all fourteen from their own `CHR_*_three_quarter.png` source with a consistent square crop. Verified by contact sheet and slide render. |
| DOC-02 | High | Two-line slide headlines were struck through by the crimson title rule. | Rule position now accounts for wrapped titles. |
| DOC-03 | High | The menu slide was rendered under a 96% black scrim because the overlay helper takes *transparency*, and the call passed 4. The menu was effectively invisible. | Overlay removed from the image area; the menu capture is now shown at full legibility. |
| DOC-04 | High | Full-bleed built-player frames carried the HUD, debug banners and a mirrored world-space "WRECK COAST" sign that collided with slide text. | HUD/letterbox bands cropped into clean derivatives (`open_aftermath_clean.png`, `open_wreck_clean.png`, `open_tower_clean.png`, `cine_island_clean.png`). |
| DOC-05 | High | The cover used a blown-up crop with stray menu buttons and a cyan vertical artefact. | Replaced with a clean island crop (`05d_menu_island_only.png`). |
| DOC-06 | High | Act IV and Act V used the same tower frame; M30 used it a third time. | Act IV now uses the relay-mast render; Act V uses the island cinematic; M30 keeps the tower. |
| DOC-07 | Medium | Mission chips truncated titles at 16 characters (`M2 THE WATCH THAT W`). | Full titles, smaller type, taller chips. |
| DOC-08 | Medium | Campaign footnote overlapped the footer. | Moved clear of the footer band. |
| DOC-09 | Medium | Closing slide placed "Thank you." over the baked ident logo and its "click to skip" prompt. | Rebuilt as a split layout with the logo contained, not cropped. |
| DOC-10 | Medium | Rowan's portrait was under a 92% black scrim and read as a silhouette. | Scrim reduced; the model is now visible. |
| DOC-11 | Low | Cinematics caption described an establishing frame as a "Maren frame". | Caption corrected to "C01 opening frame". |
| DOC-12 | Low | Report source captions derived wrong filenames for titled characters (`CHR_Vanya_…`, `CHR_Dr.…`). | Explicit character-to-source map added. |
| DOC-13 | Low | Performance table left a single orphan row on its own page. | Table consolidated; report paginates to 111 pages with no orphan table. |

## Known limitations

- Report figures 5 and 6 are preserved D21 frames placed at the end of §A–§C; their
  section placement is structural, not narrative.
- Some report evidence figures are raw built-player frames that include the HUD. They are
  captioned as built-player captures and are not presented as press art.
- Slide 22 deliberately retains a burnt-in subtitle to evidence that C01 is subtitle-led.
- The menu diorama is a low-cost purpose-built scene, stated on slides 4 and 25 and in
  report §35. It is not the playable island.
- Windows and Apple Silicon builds were produced and statically verified, but could not
  be launched on this Intel Mac. Both documents state this.

## Sign-off

Both files exist, open, paginate, export, and contain no missing-media placeholders. The
defects above were found by inspection, not assumed absent. No claim is made that the
documents are free of every typographic imperfection; they are free of the known defects
listed here.

**Inspected by:** project build agent  
**Date:** 8 December 2026
