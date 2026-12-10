#!/usr/bin/env bash
# Gece runner: her görev için YENİ bir `claude -p` oturumu. Durum: TASKS.md, PROGRESS.md, git.
# Başlatma: tmux new -d -s gece "systemd-inhibit --what=idle:sleep:handle-lid-switch --why='Claude gece calismasi' tools/gece/run.sh"
# Test için: GECE_CLAUDE=<sahte claude yolu> GECE_DRY=1 tools/gece/run.sh
set -u
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"; cd "$ROOT"
DEADLINE="${DEADLINE:-09:00}"; MAX_ITER="${MAX_ITER:-40}"; MODEL_DEFAULT="${MODEL_DEFAULT:-sonnet}"
CLAUDE="${GECE_CLAUDE:-claude}"
G="$ROOT/docs/gece"; LOGS="$G/logs"; STATE="$G/state"; mkdir -p "$LOGS" "$STATE"
RLOG="$LOGS/runner.log"; LOCK="$STATE/run.lock"; export TZ="Europe/Istanbul"
log() { echo "$(date '+%F %T') $*" | tee -a "$RLOG"; }

# --- kilit (çift çalışmayı engeller) ---
exec 9>"$LOCK"
if ! flock -n 9; then echo "Runner zaten çalışıyor ($LOCK)"; exit 1; fi

# --- bitiş zamanı: bir sonraki DEADLINE ---
DL_EPOCH=$(date -d "today $DEADLINE" +%s); [ "$DL_EPOCH" -le "$(date +%s)" ] && DL_EPOCH=$(date -d "tomorrow $DEADLINE" +%s)
[ -n "${GECE_DEADLINE_EPOCH:-}" ] && DL_EPOCH="$GECE_DEADLINE_EPOCH"

next_task() { # ilk bloke olmayan [ ] görev: "T3 sonnet"
  python3 -I - "$ROOT/TASKS.md" "$MODEL_DEFAULT" <<'PY'
import re, sys
for l in open(sys.argv[1], encoding="utf-8"):
    m = re.match(r"^- \[ \] (T\d+)\b(.*)$", l)
    if m:
        mm = re.search(r"\[model:\s*(\w+)\]", m.group(2))
        print(m.group(1), mm.group(1) if mm else sys.argv[2]); break
PY
}
task_mark() { # $1=Tn $2=x|!
  sed -i -E "s/^- \[ \] ($1)\b/- [$2] \1/" "$ROOT/TASKS.md"
}
task_state() { grep -oE "^- \[(.)\] $1\b" "$ROOT/TASKS.md" | sed -E 's/^- \[(.)\].*/\1/'; }
fails() { cat "$STATE/fail_$1" 2>/dev/null || echo 0; }

sleep_log() { # $1=saniye $2=neden — 10 dk'da bir kalan süreyi yazar
  local left=$1
  log "BEKLE $((left/60)) dk: $2"
  while [ "$left" -gt 0 ]; do
    local s=$(( left > 600 ? 600 : left )); sleep "$s"; left=$((left - s))
    [ "$left" -gt 0 ] && log "  kalan $((left/60)) dk ($2)"
    [ -e "$G/DURDUR" ] && return
  done
}

finish() {
  local why="$1"
  log "BİTİŞ: $why"
  if [ ! -s "$G/RAPOR.md" ] && [ -z "${GECE_DRY:-}" ]; then
    log "RAPOR.md yok/boş: son rapor iterasyonu"
    timeout 1800 "$CLAUDE" -p "Gece çalışması bitti (neden: $why). TASKS.md, docs/gece/PROGRESS.md ve git log'a bakıp docs/gece/RAPOR.md yaz: görev durumları, kararlar, sabah gözle kontrol edilecekler, bilinen sorunlar, ayarlar notu (.claude/settings.json içinde enabledMcpjsonServers boş bırakıldıysa sabah ['UnityMCP'] yap). Sonra tek commit at (gece: rapor). Soru sorma." \
      --model "$MODEL_DEFAULT" --permission-mode dontAsk --max-turns 40 --strict-mcp-config --mcp-config '{"mcpServers":{}}' \
      --output-format json > "$LOGS/iter-rapor.json" 2> "$LOGS/iter-rapor.err"
  fi
  notify-send "Claude gece çalışması bitti" "$why — docs/gece/RAPOR.md" 2>/dev/null || true
  exit 0
}

iter=0; trans=0; unp=0
log "BAŞLADI deadline=$(date -d @$DL_EPOCH '+%F %T') max_iter=$MAX_ITER"
while :; do
  [ -e "$G/DURDUR" ] && finish "DURDUR dosyası"
  [ "$(date +%s)" -ge "$DL_EPOCH" ] && finish "DEADLINE ($DEADLINE) geldi"
  [ "$iter" -ge "$MAX_ITER" ] && finish "MAX_ITER ($MAX_ITER)"
  read -r TID MODEL < <(next_task)
  [ -z "${TID:-}" ] && finish "tüm görevler bitti/bloke"

  iter=$((iter+1)); N=$(printf '%03d' "$iter")
  OUT="$LOGS/iter-$N.json"; ERR="$LOGS/iter-$N.err"
  log "İTERASYON $N görev=$TID model=$MODEL (önceki başarısız: $(fails $TID))"
  PROMPT="$(cat "$ROOT/tools/gece/ITERATION_PROMPT.md")

Bu iterasyonun görevi: $TID (TASKS.md'deki ilk bloke olmayan [ ] görev). Yalnızca onu yap."
  [ -n "${GECE_DRY:-}" ] && PROMPT="$GECE_DRY_PROMPT"
  # görev başına bir kez: çalışma ağacı anlık görüntüsü (başarısız görevde yalnızca YENİ kirlenen yollar stash'lenir)
  [ -e "$STATE/pre_$TID" ] || python3 -I "$ROOT/tools/gece/durum.py" snap > "$STATE/pre_$TID" 2>/dev/null
  timeout 5400 "$CLAUDE" -p "$PROMPT" --model "$MODEL" --output-format json --permission-mode dontAsk \
    --max-turns 250 --strict-mcp-config --mcp-config '{"mcpServers":{}}' > "$OUT" 2> "$ERR"
  RC=$?

  # --- hata/limit analizi ---
  IS_ERR=$(jq -r '.is_error // false' "$OUT" 2>/dev/null || echo true)
  RESULT=$(jq -r '.result // empty' "$OUT" 2>/dev/null)
  if [ "$RC" -ne 0 ] || [ "$IS_ERR" = "true" ]; then
    TEXT="$(cat "$ERR" 2>/dev/null) $RESULT $(head -c 2000 "$OUT")"
    L=$(printf '%s' "$TEXT" | python3 -I "$ROOT/tools/gece/limit.py" /dev/stdin)
    KIND=$(jq -r .kind <<<"$L"); WAIT=$(jq -r '.wait // 0' <<<"$L")
    case "$KIND" in
      limit)    log "LİMİT: ${WAIT}s beklenecek"; sleep_log "$WAIT" "limit reset"
                if [ -e "$G/DURDUR" ]; then continue; fi
                iter=$((iter-1)); continue ;;           # AYNI görevi tekrar dene
      unparsed) unp=$((unp+1)); [ "$unp" -gt 6 ] && finish "tanınmayan limit mesajı 6 kez üst üste (3 saat)"
                log "LİMİT (saat okunamadı, $unp/6): 30 dk"; sleep_log 1800 "limit ayrıştırılamadı"; iter=$((iter-1)); continue ;;
      weekly)   finish "HAFTALIK limit — bekleme yok" ;;
      toolong)  finish "limit beklemesi 6 saatten uzun" ;;
    esac
    if printf '%s' "$TEXT" | grep -qiE "overloaded|529|ECONN|ETIMEDOUT|network|socket|fetch failed|503|502"; then
      trans=$((trans+1)); B=(60 120 300 600 600); [ "$trans" -gt 5 ] && finish "5 geçici hata üst üste"
      log "GEÇİCİ HATA ($trans/5): ${B[$((trans-1))]}s bekle"; sleep_log "${B[$((trans-1))]}" "geçici hata"
      iter=$((iter-1)); continue
    fi
  fi
  trans=0; unp=0

  # --- görev sonucu ---
  S=$(task_state "$TID")
  if [ "$S" = "x" ]; then log "TAMAM $TID"; echo 0 > "$STATE/fail_$TID"
  elif [ "$S" = "!" ]; then log "BLOKE $TID (görev kendini [!] yaptı)"
  else
    f=$(( $(fails "$TID") + 1 )); echo "$f" > "$STATE/fail_$TID"
    log "BAŞARISIZ $TID ($f/3) rc=$RC"
    if [ "$f" -ge 3 ]; then
      # yalnızca bu görev sırasında kirlenen yolları stash'le; önceden kirli olanlara dokunma
      python3 -I "$ROOT/tools/gece/durum.py" snap > "$STATE/post_$TID" 2>/dev/null
      python3 -I "$ROOT/tools/gece/durum.py" yeni "$STATE/pre_$TID" "$STATE/post_$TID" > "$STATE/yeni_$TID" 2>>"$RLOG"
      if [ -s "$STATE/yeni_$TID" ]; then
        GIT_LITERAL_PATHSPECS=1 git stash push -u -m "gece-$TID-basarisiz" --pathspec-from-file="$STATE/yeni_$TID" --pathspec-file-nul >/dev/null 2>&1 \
          && log "STASH: $(tr -cd '\0' < "$STATE/yeni_$TID" | wc -c) yol (gece-$TID-basarisiz)" || log "UYARI: stash başarısız, değişiklikler yerinde kaldı"
      fi
      task_mark "$TID" '!'
      echo "- $TID: 3 iterasyon başarısız, [!] yapıldı (değişiklikler stash: gece-$TID-basarisiz). Log: docs/gece/logs/iter-$N.json" >> "$G/PROGRESS.md"
      git add TASKS.md docs/gece/PROGRESS.md >/dev/null 2>&1; git commit -qm "gece: $TID bloke (3 başarısız iterasyon)" -- TASKS.md docs/gece/PROGRESS.md >/dev/null 2>&1 || true
      log "$TID BLOKE edildi"
    fi
  fi
  [ -n "${GECE_DRY:-}" ] && finish "kuru koşu"
done
