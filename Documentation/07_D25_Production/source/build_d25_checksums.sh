#!/bin/zsh
# D25 distribution manifest. Run from LAST_SIGNAL/ after D25Build.BuildAll.
# Writes Builds/Release/D25_RELEASE_SHA256.txt covering every shipped file in
# the three players and the Windows ZIP, with paths relative to the project
# root, so `shasum -a 256 -c Builds/Release/D25_RELEASE_SHA256.txt` reproduces it.
set -euo pipefail
cd "$(dirname "$0")/../../.."

OUT="Builds/Release/D25_RELEASE_SHA256.txt"
TMP="$(mktemp)"
: > "$TMP"

emit() {
  local root="$1"
  if [ ! -e "$root" ]; then
    echo "missing: $root" >&2
    exit 1
  fi
  find "$root" -type f \
    ! -name '.DS_Store' \
    ! -name '.metadata_never_index' \
    -print0 | sort -z | while IFS= read -r -d '' f; do
      shasum -a 256 "$f"
    done >> "$TMP"
}

emit "Builds/Windows/x64"
emit "Builds/macOS/Intel/LAST SIGNAL.app"
emit "Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app"
emit "Builds/Release/LAST_SIGNAL_D25_Windows_x64.zip"

mv "$TMP" "$OUT"
echo "wrote $OUT ($(wc -l < "$OUT" | tr -d ' ') entries)"
