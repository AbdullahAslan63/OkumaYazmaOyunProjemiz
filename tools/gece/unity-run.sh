#!/usr/bin/env bash
# Kullanım: tools/gece/unity-run.sh [compile|edit|play|all] [test-filtresi]
# all = compile + edit. Oyun-modu testleri de EditMode içinde [UnityTest] + EnterPlayMode ile yazılır
# (asmdef yok; oyun koduna yalnızca Assembly-CSharp-Editor üzerinden erişilir).
# Derleme hataları, başarısız testler ve özet dışında HİÇBİR ŞEY basmaz. Tam log: docs/gece/logs/unity-*.log
set -u
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
UNITY="${UNITY_BIN:-$HOME/Unity/Hub/Editor/6000.5.3f1/Editor/Unity}"
MODE="${1:-all}"
FILTER="${2:-}"
LOGDIR="$ROOT/docs/gece/logs"; mkdir -p "$LOGDIR"
cd "$ROOT"

if pgrep -f "Editor/Unity .*(-projectPath|-projectpath) $ROOT" >/dev/null 2>&1 || pgrep -fx "$UNITY.*" >/dev/null 2>&1; then
  echo "HATA: Unity editörü bu proje için açık görünüyor; batchmode çalıştırılamaz."; exit 2
fi

run_unity() { # $1=etiket, kalan=ek argümanlar
  local tag="$1"; shift
  local log="$LOGDIR/unity-$tag.log"
  timeout 1500 "$UNITY" -batchmode -nographics -quit -projectPath "$ROOT" -logFile "$log" "$@" >/dev/null 2>&1
  echo $?
}

errors() { # log dosyasından yalnızca derleme hataları
  grep -E "error CS[0-9]+" "$1" 2>/dev/null | sed -E 's/^\s+//' | sort -u | head -30
}

RC=0
if [ "$MODE" = "compile" ] || [ "$MODE" = "all" ]; then
  code=$(run_unity compile)
  E=$(errors "$LOGDIR/unity-compile.log")
  if [ -n "$E" ]; then echo "DERLEME HATALARI:"; echo "$E"; RC=1
  elif [ "$code" != "0" ]; then echo "UNITY ÇIKIŞ KODU $code (derleme hatası yok; log: docs/gece/logs/unity-compile.log, son satırlar:)"; tail -n 8 "$LOGDIR/unity-compile.log"; RC=1
  else echo "DERLEME: temiz"; fi
  [ $RC -ne 0 ] && exit $RC
fi

run_tests() { # $1=EditMode|PlayMode
  local plat="$1" xml="$LOGDIR/testresults-$1.xml"
  rm -f "$xml"
  local args=(-runTests -testPlatform "$plat" -testResults "$xml")
  [ -n "$FILTER" ] && args+=(-testFilter "$FILTER")
  # -quit -runTests ile birlikte kullanılmaz
  timeout 1500 "$UNITY" -batchmode -nographics -projectPath "$ROOT" -logFile "$LOGDIR/unity-$plat.log" "${args[@]}" >/dev/null 2>&1
  local code=$?
  local E; E=$(errors "$LOGDIR/unity-$plat.log")
  if [ -n "$E" ]; then echo "DERLEME HATALARI ($plat):"; echo "$E"; return 1; fi
  if [ ! -f "$xml" ]; then echo "$plat: sonuç XML yok (çıkış $code). Log sonu:"; tail -n 8 "$LOGDIR/unity-$plat.log"; return 1; fi
  python3 -I - "$xml" "$plat" <<'PY'
import sys, xml.etree.ElementTree as ET
r = ET.parse(sys.argv[1]).getroot()
bad = [c for c in r.iter("test-case") if c.get("result") in ("Failed", "Error")]
for c in bad:
    msg = (c.findtext("failure/message") or "").strip().splitlines()
    print("BAŞARISIZ:", c.get("fullname"), "|", (msg[0] if msg else "")[:300])
print("%s: %s toplam=%s geçti=%s kaldı=%s atlandı=%s" % (sys.argv[2], r.get("result"), r.get("total"), r.get("passed"), r.get("failed"), r.get("skipped")))
sys.exit(1 if bad or r.get("failed") not in ("0", None) else 0)
PY
}

if [ "$MODE" = "edit" ] || [ "$MODE" = "all" ]; then run_tests EditMode || RC=1; fi
if [ "$MODE" = "play" ]; then run_tests PlayMode || RC=1; fi
exit $RC
