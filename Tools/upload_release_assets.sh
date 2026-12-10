#!/bin/zsh
# Upload the three D25 packages to the D25 GitHub release, one at a time.
# Resumable by re-running: GitHub rejects a duplicate asset name, so delete the
# partial asset in the web UI (or via API) before retrying that package.
set -u

ROOT="/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
OWNER="Ridma-kithara"; REPO="LAST-SIGNAL"; TAG="D25"
TOKEN="$(security find-internet-password -s github.com -w)"
[ -n "$TOKEN" ] || { echo "No GitHub token in Keychain"; exit 1; }

REL=$(/usr/bin/curl -sS -m 30 -H "Authorization: Bearer $TOKEN" \
      "https://api.github.com/repos/$OWNER/$REPO/releases/tags/$TAG" \
      | /usr/bin/python3 -c "import json,sys;print(json.load(sys.stdin).get('id',''))")
[ -n "$REL" ] || { echo "Cannot resolve release $TAG"; exit 1; }
echo "release id: $REL"

upload() {
  local file="$1"
  local name="$(basename "$file")"
  local size=$(stat -f%z "$file")
  echo "== $name ($size bytes)"
  /usr/bin/curl --fail --show-error --silent --retry 5 --retry-delay 10 \
    --retry-all-errors --max-time 21600 \
    -X POST \
    -H "Authorization: Bearer $TOKEN" \
    -H "Content-Type: application/zip" \
    -H "Accept: application/vnd.github+json" \
    --data-binary "@$file" \
    "https://uploads.github.com/repos/$OWNER/$REPO/releases/$REL/assets?name=$name" \
    -o /tmp/upload_$name.json -w "  HTTP %{http_code} uploaded %{size_upload} bytes in %{time_total}s\n" \
    && echo "  ok: $(/usr/bin/python3 -c "import json;d=json.load(open('/tmp/upload_$name.json'));print(d.get('state'),d.get('size'),d.get('digest'))" 2>/dev/null)" \
    || echo "  FAILED (see /tmp/upload_$name.json)"
}

cd "$ROOT/Builds/Release"
for f in LAST_SIGNAL_D25_macOS_Intel.zip \
         LAST_SIGNAL_D25_macOS_AppleSilicon.zip \
         LAST_SIGNAL_D25_Windows_x64.zip \
         D25_RELEASE_ASSETS_SHA256.txt \
         BUILD_NOTES_D25.md; do
  [ -f "$f" ] || { echo "missing $f"; continue; }
  upload "$f"
done
