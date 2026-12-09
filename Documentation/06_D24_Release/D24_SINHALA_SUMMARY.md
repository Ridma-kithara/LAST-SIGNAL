# LAST SIGNAL — D24 සිංහල සාරාංශය

**නිකුතුව:** D24 Release Candidate · 2026 දෙසැම්බර් 8  
**තත්ත්වය:** ක්‍රීඩා කළ හැකි, අත්සන් නොකළ release candidate එකක්. සම්පූර්ණ වාණිජ නිකුතුවක් නොවේ.

## ලබා දුන් දේ

- **ක්‍රීඩා ප්‍රවාහය:** RK VANTAGE → NEXUS FORGE → LAST SIGNAL ලාංඡන තිර තුන → නව, චිත්‍රපටිමය දූපත් මෙනුව → New Game → සිනමාටික් ආරම්භය → M1–M30 මෙහෙයුම් → නිවැරදි අවසානය → credits. D23 සිට මෙනුවට ආපසු යාමේදී ලාංඡන නැවත නොවැටේ.
- **මෙනුව:** සැබෑ කාලීන 3D දූපත් diorama එකක් — වනාන්තර පසුබිම්, සාගරය, අහස, වර්ෂාව සහ කැමරා රූප රාමු හයක්. මෙය ක්‍රීඩාවේ සම්පූර්ණ දූපත නොව, මෙනුව සඳහා තැනූ අඩු වියදම් දර්ශනයකි.
- **චරිත 14:** Blender 4.5.17 LTS හි නැවත ගොඩනගා Unity වෙත ආයාත කරන ලදී. 13ක් prefab; Rowan සජීවී rig එකෙන්. Maren සහ Rusk කතාවේ මියගොස් සිටින අය — භාවිතය flashback/recording/ending පමණි. හැම චරිතයකටම වෙනස් ඇඳුම්, කොණ්ඩය, සන්නිවේදන රේඛාව; නමුත් හැමෝම එකම P01 ශරීර ව්‍යුහය බෙදාගනී. මෙය AAA තත්ත්වයේ පිටපත් නොවේ.
- **Build තුන:** Windows x64 (ZIP සමඟ), macOS Intel, Apple Silicon. තුනම නිර්මාණය වූ අතර දෝෂ 0යි.

## සත්‍යාපනය

| පරීක්ෂණය | ප්‍රතිඵලය |
|---|---|
| D24 built-player checks | **41 / 41** |
| Startup සහ මෙනු පරීක්ෂණ | **14 / 14** |
| D23 පසුගාමී පරීක්ෂණ | **110 / 110** |
| D24 release ගොනු checksums (බෙදාහැරීම) | **436 / 436** |
| D24 build-tree checksums (build time) | **942 / 942** |
| D23 මූලික checksums | **316 / 316** |
| D24 සාක්ෂි ගොනු | **63 / 63** |
| කාර්ය සාධනය (2304×1440) | 32.5 fps, p95 38.63 ms, රාමු 859 |

## ලේඛන

- **වාර්තාව:** `Project Reports/LAST_SIGNAL_COMPLETE_PROJECT_REPORT.docx` — පිටු 111, වචන 36,306,රූප 39, වගු 64, සජීවී TOC. සම්පූර්ණ කතාව, චරිත 14, M1–M30 උප ඡේද, ප්‍රදේශ 10 සහ සලකුණු 15, සාක්ෂි ඡායාරූප සහිතව.
- **ඉදිරිපත් කිරීම:** `Project Reports/LAST_SIGNAL_COMPLETE_PROJECT_PRESENTATION.pptx` — ස්ලයිඩ 33, අඳුරු සිනමා ශෛලිය, සැබෑ රූප.
- **සාක්ෂි දර්ශක:** `D24_REPORT_EVIDENCE_INDEX.md`, `D24_PRESENTATION_MEDIA_INDEX.md`.
- **ලේඛන QA:** `D24_DOCUMENT_QA_REPORT.md` — සොයාගත් දෝෂ 13ක් සහ ඒවා නිවැරදි කළ ආකාරය.

## නොමැති දේ සහ සීමා

- හඬ නළු කණ්ඩායම, සංගීත පටිගත කිරීම සහ අවසන් ශ්‍රව්‍ය මිශ්‍රණය නොමැත. සංවාද උපසිරැසි සහිතයි.
- C01-A cockpit prelude සහ C03–C10/C16–C18 සිනමාටික් නොමැත.
- GOV-09 Military Radio ගෙවන ලද asset එක ලබා දී නැත.
- Windows සහ Apple Silicon ධාවනය මෙම Intel Mac මත පරීක්ෂා කළ නොහැක; build සහ ගොනු අඛණ්ඩතාව පමණක් තහවුරු කර ඇත.
- Spotlight එකේ දැන් ක්‍රීඩා කළ හැකි LAST SIGNAL app එකක් පමණි: `Builds/macOS/Intel/LAST SIGNAL.app`. පැරණි builds `Builds/Archive.noindex/` තුළ ආරක්ෂිතව ඇත; කිසිදු project/source/සාක්ෂි ගොනුවක් මකා නැත.

## GitHub

Private repository එක: `https://github.com/Ridma-kithara/LAST-SIGNAL` — owner `Ridma-kithara`, branch `main`. Source, Blender සහ Unity project, audit ලේඛන සහ tests Git LFS සමඟ push කර ඇත.

Wiki පිටු 57ක් (`Documentation/06_D24_Release/wiki/`) සූදානම්. Free plan private repository සඳහා GitHub wiki ලබා නොදෙන බැවින් (`has_wiki=false`) ඒවා publish කළ නොහැක; owner කළ යුතු පියවර `wiki/WIKI_PUBLISHING.md` හි ඇත.

**අවසන් වචනය:** D24 යනු සම්පූර්ණයෙන් ක්‍රීඩා කළ හැකි, සත්‍යාපිත, සත්‍යවශයෙන් ලේඛනගත කළ release candidate එකකි. ඉහත නොමැති කරුණු සම්පූර්ණ කළ විට පමණක් එය වාණිජ නිකුතුවක් ලෙස හැඳින්විය හැක.
