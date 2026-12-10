#!/bin/zsh
# LAST SIGNAL — repeatable project health check.
# Read-only. Prints PASS/FAIL per check and exits non-zero if any fail.
set -uo pipefail

ROOT="/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
APP="/Applications/LAST SIGNAL.app"
FAIL=0

pass() { printf "PASS  %s\n" "$1"; }
fail() { printf "FAIL  %s\n" "$1"; FAIL=$((FAIL+1)); }
check_dir()  { [ -d "$1" ] && pass "dir  $2" || fail "dir  $2 ($1)"; }
check_file() { [ -f "$1" ] && pass "file $2" || fail "file $2 ($1)"; }

echo "LAST SIGNAL health check — $(date -u +%Y-%m-%dT%H:%M:%SZ)"
echo "root: $ROOT"

echo "-- protected trees"
check_dir "$ROOT/UnityProject/Assets"                 "Unity assets"
check_dir "$ROOT/UnityProject/ProjectSettings"        "Unity project settings"
check_dir "$ROOT/Assets_Custom/Blender"               "Blender sources"
check_dir "$ROOT/Assets_Custom/Exports"               "asset exports"
check_dir "$ROOT/Documentation/Final"                 "final documentation"
check_dir "$ROOT/Documentation/04_Audit/Evidence/D25" "D25 evidence"
check_dir "$ROOT/Documentation/04_Audit/Evidence/D24" "D24 evidence"
check_dir "$ROOT/Builds/Archive.noindex/D24_builds"   "D24 build archive"
check_file "$ROOT/Builds/Release/D25_RELEASE_SHA256.txt" "D25 checksum manifest"
check_file "$ROOT/NOTICE.md"                          "licence notice"
check_file "$ROOT/Documentation/05_Registers/AUDIO_REGISTER_D25.md" "audio register"

echo "-- installed application"
if [ -d "$APP" ]; then
  pass "installed app present"
  printf "      binary sha256: %s\n" "$(shasum -a 256 "$APP/Contents/MacOS/LAST SIGNAL" | cut -d' ' -f1)"
else
  fail "installed app missing"
fi

echo "-- git"
if git -C "$ROOT" rev-parse --git-dir >/dev/null 2>&1; then
  pass "git repository"
  printf "      HEAD: %s\n" "$(git -C "$ROOT" rev-parse --short HEAD)"
  [ -z "$(git -C "$ROOT" status --porcelain)" ] && pass "git worktree clean" || fail "git worktree dirty"
  git -C "$ROOT" fsck --no-progress --no-dangling >/dev/null 2>&1 && pass "git fsck" || fail "git fsck"
  git -C "$ROOT" lfs fsck >/dev/null 2>&1 && pass "git lfs fsck" || fail "git lfs fsck"
else
  fail "git repository missing"
fi

echo "-- checksums"
if [ -f "$ROOT/Builds/Release/D25_RELEASE_SHA256.txt" ]; then
  ( cd "$ROOT" && shasum -a 256 -c Builds/Release/D25_RELEASE_SHA256.txt 2>/dev/null ) \
    | grep -q "FAILED" && fail "D25 build tree checksum mismatch" || pass "D25 build tree checksums"
fi
if [ -f "$ROOT/Builds/Release/D25_RELEASE_ASSETS_SHA256.txt" ]; then
  ( cd "$ROOT/Builds/Release" && shasum -a 256 -c D25_RELEASE_ASSETS_SHA256.txt >/dev/null 2>&1 ) \
    && pass "release package checksums" || fail "release package checksum mismatch"
fi

echo "-- audio library"
WAVS=$(find "$ROOT/UnityProject/Assets/_Project/Resources/Audio" "$ROOT/UnityProject/Assets/_Project/Audio/Phase5" "$ROOT/UnityProject/Assets/_Project/Resources/Boot" -name "*.wav" 2>/dev/null | wc -l | tr -d ' ')
[ "$WAVS" -ge 119 ] && pass "audio files present ($WAVS)" || fail "audio files missing ($WAVS < 119)"

echo "-- storage"
printf "      project: %s\n" "$(du -sh "$ROOT" | cut -f1)"
printf "      free:    %s\n" "$(df -h "$ROOT" | tail -1 | awk '{print $4}')"

echo
[ "$FAIL" -eq 0 ] && echo "RESULT: healthy" || echo "RESULT: $FAIL check(s) failed"
exit $([ "$FAIL" -eq 0 ] && echo 0 || echo 1)
