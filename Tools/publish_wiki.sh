#!/bin/zsh
# Publish the 55 prepared LAST SIGNAL wiki pages to the GitHub wiki.
#
# PREREQUISITE (one manual step, once): GitHub creates the wiki git repository
# lazily, the first time a *logged-in browser session* saves a page. A PAT can
# create git data but cannot create the wiki repo, and there is no REST/GraphQL
# wiki endpoint. So:
#
#   1. Signed in as Ridma-kithara, open
#      https://github.com/Ridma-kithara/LAST-SIGNAL/wiki
#   2. Click "Create the first page", title "Home", content can be a single
#      word, and click "Save Page".
#
# After that, this script publishes all pages, sidebar and footer.
set -euo pipefail

ROOT="/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
SRC="$ROOT/Documentation/07_D25_Production/wiki"
OWNER="Ridma-kithara"
REPO="LAST-SIGNAL"
WORK="/private/var/folders/43/y5krjqg950s10t6ms9qph6rr0000gn/T/opencode/wiki_publish"

TOKEN="$(security find-internet-password -s github.com -w)"
[ -n "$TOKEN" ] || { echo "No GitHub token in Keychain"; exit 1; }

rm -rf "$WORK"
git clone --depth 1 "https://x-access-token:${TOKEN}@github.com/${OWNER}/${REPO}.wiki.git" "$WORK" || {
  echo "Wiki repository does not exist yet. Create the first page in the browser, then rerun."
  exit 2
}

cd "$WORK"
# Replace tracked pages with the prepared set, preserving nothing stale.
find . -maxdepth 1 -name "*.md" -delete
cp "$SRC"/*.md .
# WIKI_PUBLISHING.md is internal notes, not a public page.
rm -f WIKI_PUBLISHING.md

git -c user.name="Ridma-kithara" \
    -c user.email="176436815+Ridma-kithara@users.noreply.github.com" \
    add -A
if git diff --cached --quiet; then
  echo "Wiki already up to date."
else
  git -c user.name="Ridma-kithara" \
      -c user.email="176436815+Ridma-kithara@users.noreply.github.com" \
      commit -m "docs(wiki): publish D25 project wiki (55 pages, 11 Dec 2026)"
  git -c http.version=HTTP/1.1 push origin HEAD:master
fi

echo "Published. Verifying anonymously:"
for page in Home Production-Status Verification Audio-and-Licence; do
  code=$(/usr/bin/curl -sS -o /dev/null -w "%{http_code}" -m 20 "https://github.com/${OWNER}/${REPO}/wiki/${page}")
  echo "  ${page} -> HTTP ${code}"
done
