#!/usr/bin/env bash
# Runner testleri için sahte `claude`: çalışma dizinindeki TASKS.md'nin ilk [ ] görevini [x] yapar, geçerli JSON basar.
t=$(grep -oE '^- \[ \] T[0-9]+' TASKS.md 2>/dev/null | head -1 | grep -oE 'T[0-9]+')
[ -n "$t" ] && sed -i -E "s/^- \[ \] ($t)\b/- [x] \1/" TASKS.md
echo "{\"is_error\":false,\"result\":\"sahte: ${t:-yok} tamam\"}"
