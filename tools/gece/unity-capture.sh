#!/usr/bin/env bash
# Kullanım: tools/gece/unity-capture.sh <sahne.unity> <cikti.png> [bekleme_sn=2] [GENxYUK=1920x1080]
# Sahneyi Play modunda açar, ekran görüntüsünü PNG'ye yazar. Sonra Read aracıyla PNG'ye bakılabilir.
set -u
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"; cd "$ROOT"
UNITY="${UNITY_BIN:-$HOME/Unity/Hub/Editor/6000.5.3f1/Editor/Unity}"
SAHNE="${1:?sahne}"; CIKTI="${2:?cikti.png}"; BEKLE="${3:-2}"; RES="${4:-1920x1080}"
W="${RES%x*}"; H="${RES#*x}"
LOG="$ROOT/docs/gece/logs/unity-capture.log"; mkdir -p "$ROOT/docs/gece/logs" "$(dirname "$CIKTI")"
rm -f "$CIKTI" "$ROOT/docs/gece/logs/testresults-capture.xml"
export GECE_GEN="$W" GECE_YUK="$H" GECE_SAHNE="$SAHNE" GECE_CIKTI="$ROOT/$CIKTI" GECE_BEKLE="$BEKLE"
case "$CIKTI" in /*) export GECE_CIKTI="$CIKTI";; esac
GFX=()
if [ -n "${GECE_XVFB:-}" ] && command -v xvfb-run >/dev/null; then PRE=(xvfb-run -a -s "-screen 0 ${W}x${H}x24"); else PRE=(); fi
timeout 900 "${PRE[@]}" "$UNITY" -batchmode -projectPath "$ROOT" -logFile "$LOG" \
  -screen-width "$W" -screen-height "$H" \
  -runTests -testPlatform EditMode -testFilter "GeceEkranGoruntusu" \
  -testResults "$ROOT/docs/gece/logs/testresults-capture.xml" >/dev/null 2>&1
E=$(grep -E "error CS[0-9]+" "$LOG" | sort -u | head -10)
[ -n "$E" ] && { echo "DERLEME HATALARI:"; echo "$E"; exit 1; }
if [ -s "$GECE_CIKTI" ]; then echo "TAMAM: $CIKTI ($(grep -o 'GECE_YAKALANDI.*' "$LOG" | tail -1))"; else
  echo "BAŞARISIZ: PNG üretilmedi. Log: docs/gece/logs/unity-capture.log"; grep -iE "exception|assert|display|vulkan|gfx" "$LOG" | head -8; exit 1; fi
