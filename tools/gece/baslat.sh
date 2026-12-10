#!/usr/bin/env bash
# Gece çalışmasını başlatır. Kendi terminalinden (sandbox DIŞI) çalıştır:
#   cd ~/Github/OkumaYazmaOyunProjemiz && tools/gece/baslat.sh
# --kontrol-only : yalnızca ön kontroller (gerçek claude smoke testi ve tmux başlatma atlanır).
set -u
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"; cd "$ROOT"
KONTROL_ONLY=0; [ "${1:-}" = "--kontrol-only" ] && KONTROL_ONLY=1
G="docs/gece"; STATE="$G/state"; LOGS="$G/logs"; mkdir -p "$STATE" "$LOGS"
KIRMIZI=$'\e[1;97;41m'; YESIL=$'\e[1;30;42m'; SIFIR=$'\e[0m'
dur()  { echo; echo "${KIRMIZI} UYUMA: $* ${SIFIR}"; echo; exit 1; }
tamam(){ echo "  ✔ $*"; }
export TZ="Europe/Istanbul"

echo "== a) ortam =="
for c in git tmux jq flock python3 claude systemd-inhibit; do command -v "$c" >/dev/null || dur "'$c' bulunamadı"; done
[ "$(git rev-parse --abbrev-ref HEAD)" = "gece-calismasi" ] || dur "dal 'gece-calismasi' değil ($(git rev-parse --abbrev-ref HEAD))"
pgrep -f '/Editor/Unity( |$)' >/dev/null && dur "Unity editörü/işçisi çalışıyor (pgrep). Kapat, sonra tekrar çalıştır"
[ -e "$G/DURDUR" ] && dur "$G/DURDUR dosyası var (sil: rm $G/DURDUR)"
tmux has-session -t gece 2>/dev/null && dur "tmux 'gece' oturumu zaten var (tmux kill-session -t gece)"
if [ -e "$STATE/run.lock" ]; then
  if flock -n "$STATE/run.lock" true 2>/dev/null; then rm -f "$STATE/run.lock"; tamam "eski kilit dosyası (tutulmuyordu) silindi"
  else dur "kilit tutuluyor: başka bir runner çalışıyor ($STATE/run.lock)"; fi
fi
rm -f "$STATE"/pre_* "$STATE"/post_* "$STATE"/yeni_* "$STATE"/fail_*   # önceki gecenin görev anlık görüntüleri/sayaçları
tamam "dal gece-calismasi, Unity kapalı, DURDUR/kilit yok, tmux oturumu yok"

echo "== b) systemd-inhibit =="
if timeout 20 systemd-inhibit --what=idle:sleep:handle-lid-switch --why='baslat.sh deneme' true 2>"${TMPDIR:-/tmp}/inhibit.err"; then
  tamam "systemd-inhibit çalışıyor"
elif [ "$KONTROL_ONLY" = 1 ]; then
  echo "  ! UYARI: systemd-inhibit denenemedi (sandbox'ta sistem bus'ı yok olabilir): $(head -c 120 "${TMPDIR:-/tmp}/inhibit.err")"
  echo "    Normal modda bu adım zorunludur."
else
  dur "systemd-inhibit çalışmadı: $(head -c 200 "${TMPDIR:-/tmp}/inhibit.err")"
fi

echo "== c) gerçek claude smoke testi =="
if [ "$KONTROL_ONLY" = 1 ]; then echo "  - atlandı (--kontrol-only)"; else
  J=$(timeout 180 claude -p "Sadece OK yaz" --model sonnet --output-format json --permission-mode dontAsk \
        --strict-mcp-config --mcp-config '{"mcpServers":{}}' 2>"$LOGS/smoke.err") ; RC=$?
  R=$(jq -r '.result // empty' <<<"$J" 2>/dev/null); E=$(jq -r 'if .is_error == false then "false" else "true" end' <<<"$J" 2>/dev/null)
  K=$(printf '%s' "${R:-$(cat "$LOGS/smoke.err")}" | python3 -I tools/gece/limit.py /dev/stdin | jq -r .kind)
  [ "$K" = "none" ] || dur "claude smoke testinde limit mesajı ($K): ${R:0:120}"
  [ "$RC" = 0 ] && [ "$E" = "false" ] && printf '%s' "$R" | grep -q 'OK' || dur "claude smoke testi başarısız (rc=$RC, is_error=$E): ${R:0:120} $(head -c 200 "$LOGS/smoke.err")"
  tamam "claude yanıt verdi: ${R:0:40}"
fi

echo "== d) birim testi + sahte claude kuru koşu =="
python3 tools/gece/test_limit.py >"${TMPDIR:-/tmp}/test_limit.out" 2>&1 || { tail -15 "${TMPDIR:-/tmp}/test_limit.out"; dur "test_limit.py başarısız"; }
tamam "test_limit.py: $(tail -3 "${TMPDIR:-/tmp}/test_limit.out" | tr '\n' ' ')"
T=$(mktemp -d); mkdir -p "$T/tools" "$T/docs/gece"
cp -r tools/gece "$T/tools/gece"; rm -rf "$T/tools/gece/.venv" "$T/tools/gece/__pycache__"; cp "$G/PROGRESS.md" "$T/docs/gece/"
printf -- '- [ ] T1 [model: sonnet] kuru\n' > "$T/TASKS.md"; git -C "$T" init -q 2>/dev/null
( cd "$T" && env GECE_CLAUDE="$T/tools/gece/sahte_claude.sh" GECE_DRY=1 GECE_DRY_PROMPT=x GECE_DEADLINE_EPOCH=$(( $(date +%s)+3600 )) tools/gece/run.sh >"$T/out.txt" 2>&1 )
grep -q 'TAMAM T1' "$T/out.txt" && grep -q 'BİTİŞ: kuru koşu' "$T/out.txt" || { cat "$T/out.txt"; dur "sahte claude kuru koşusu başarısız (çıktı yukarıda)"; }
rm -rf "$T"; tamam "runner sahte claude ile kuru koşuyu tamamladı"

echo "== e) git durumu =="
git log --format=%s | grep -qx 'gece: Faz 0 hazırlık' || dur "'gece: Faz 0 hazırlık' commit'i yok (git log). Faz 0 dosyalarını adıyla ekleyip commit at"
# sandbox içinde .wav dosyaları /dev/null aygıtı olarak maskelenir ve "modified" görünür; yalnızca bunlar süzülür
BEKLENMEYEN=$(git -c core.quotepath=off status --porcelain --untracked-files=all \
  | grep -vE '^\?\? (docs/gece/(logs|state|capture)/|tools/gece/__pycache__/)' \
  | while IFS= read -r l; do p=${l:3}; p=${p#\"}; p=${p%\"}; [ -c "$p" ] && continue; echo "$l"; done)
[ -z "$BEKLENMEYEN" ] || { echo "$BEKLENMEYEN" | head -20; dur "çalışma ağacı temiz değil (yukarıdaki dosyalar). Commit'le veya geri al, sonra tekrar çalıştır"; }
tamam "çalışma ağacı temiz, Faz 0 commit'i mevcut ($(git rev-parse --short HEAD))"

if [ "$KONTROL_ONLY" = 1 ]; then
  echo; echo "${YESIL} KONTROLLER GEÇTİ (--kontrol-only: tmux başlatılmadı, claude smoke atlandı) ${SIFIR}"; exit 0
fi

echo "== f) tmux'ta runner =="
SATIR0=$(wc -l < "$LOGS/runner.log" 2>/dev/null || echo 0)
tmux new -d -s gece "systemd-inhibit --what=idle:sleep:handle-lid-switch --why='Claude gece calismasi' tools/gece/run.sh; echo; echo 'runner bitti — Enter'; read"
echo "  40 sn bekleniyor…"; sleep 40
tmux has-session -t gece 2>/dev/null || dur "tmux 'gece' oturumu 40 sn içinde öldü. Log: tail -20 $LOGS/runner.log"
tail -n +$((SATIR0+1)) "$LOGS/runner.log" 2>/dev/null | grep -q 'İTERASYON 001 görev=T1' \
  || dur "runner.log'da T1 iterasyonu başlamadı (tmux attach -t gece ile bak)"
tamam "tmux oturumu yaşıyor, T1 iterasyonu başladı"

echo; echo "${YESIL} HAZIR: uyuyabilirsin ${SIFIR}"
echo "  Başladı : $(date '+%F %T')   Bitiş saati: 09:00 (Europe/Istanbul)"
echo "  İzle    : tmux attach -t gece        (çık: Ctrl-b d)"
echo "            tail -f docs/gece/logs/runner.log"
echo "  Durdur  : touch docs/gece/DURDUR     (mevcut iterasyon bitince durur)"
echo "  Sabah   : docs/gece/RAPOR.md"
