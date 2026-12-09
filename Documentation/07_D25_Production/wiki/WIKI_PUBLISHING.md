# Publishing this wiki

These files are the complete LAST SIGNAL project wiki: a home page, sidebar, footer,
**14 character pages**, **30 mission pages** and nine system pages. They are generated
by `source/build_wiki.py` from `canon_extract.json` and the D24 register data, so they
cannot drift from the approved canon.

## Why they are not live yet

The repository `Ridma-kithara/LAST-SIGNAL` is **private**, on a **GitHub Free** account.
GitHub only offers wikis on private repositories to paid plans (Pro, Team, Enterprise).
The API confirms the state:

```
$ PATCH /repos/Ridma-kithara/LAST-SIGNAL  {"has_wiki": true}
200 OK   has_wiki: false
```

The request is accepted and the value is not applied — an account-level restriction, not
a mistake in the request. No wiki was created, and no claim is made that one exists.

## Enable and publish (the exact steps)

Once the repository has wiki access (upgrade the account, or make the repository public
with the owner's explicit approval):

1. Open **https://github.com/Ridma-kithara/LAST-SIGNAL/wiki** in a browser and click
   **Create the first page**. Save any placeholder text — this initialises the wiki
   repository.
2. Clone it:

   ```bash
   git clone https://github.com/Ridma-kithara/LAST-SIGNAL.wiki.git
   ```

3. Copy the contents of this folder into the clone (the `_Sidebar.md` and `_Footer.md`
   files are picked up automatically by GitHub; `WIKI_PUBLISHING.md` is this note):

   ```bash
   cp Documentation/06_D24_Release/wiki/*.md LAST-SIGNAL.wiki/
   cd LAST-SIGNAL.wiki
   git add -A
   git commit -m "wiki: D24 character, mission and systems pages"
   git push origin master
   ```

4. Verify: the home page renders, the sidebar lists all 44 pages, and
   `Mission-M30-One-Last-Chance` and `Character-Idris-Maren` open.

## Page inventory

| Group | Pages |
|---|---|
| Front | `Home`, `_Sidebar`, `_Footer` |
| Systems | `Production-Status`, `Verification`, `Canonical-Cast`, `Character-Production-Status`, `Startup-and-Menu`, `Campaign-Structure`, `Audio-and-Licence`, `Builds-and-Platforms`, `Defects-and-Gaps` |
| Characters | 14 × `Character-<Name>` |
| Missions | 30 × `Mission-M##-<Title>` |

## Regenerating

```bash
cd Documentation/06_D24_Release/source
python3 build_wiki.py
```

It rewrites every page in `../wiki/`. Edit the canon extract or the register tables, not
the generated pages, if the content must change.
