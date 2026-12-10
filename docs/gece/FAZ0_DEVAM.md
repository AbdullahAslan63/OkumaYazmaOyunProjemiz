# Faz 0 – durum (yeni oturum için)

Dal: `gece-calismasi` (tag `gece-oncesi` var). Faz 0 commit'leri atıldı (`gece: Faz 0 hazırlık`, `gece: run.sh çalıştırılabilir yapıldı`, `gece: Faz 0 sertleştirme`).

## Başlatma (YALNIZCA kullanıcı, sandbox dışı kendi terminalinde)
```
cd ~/Github/OkumaYazmaOyunProjemiz && tools/gece/baslat.sh
```
Ön kontroller (dal, Unity kapalı, systemd-inhibit, gerçek `claude -p` smoke testi, test_limit + sahte claude kuru koşu, temiz git) geçerse tmux `gece` oturumunda `run.sh` başlar. Ön kontrol: `tools/gece/baslat.sh --kontrol-only`.
İzle: `tmux attach -t gece` / `tail -f docs/gece/logs/runner.log`. Durdur: `touch docs/gece/DURDUR`. Sabah: `docs/gece/RAPOR.md`.
Sabah: `.claude/settings.json` içinde `enabledMcpjsonServers` boş → `["UnityMCP"]` yap.

## Doğrulananlar
- Git LFS sandbox içinde çalışıyor (PNG deneme dosyası pointer olarak index/commit'e girdi, geri alındı). Yeniden başlatma GEREKMEDİ.
- Sandbox'ta `.wav` dosyaları "modified" görünür: `**/*.wav` okuma yasağı onları `/dev/null` aygıtıyla maskeler (`git` hash'leyemez). Gerçek değişiklik değil; sandbox dışında temiz olmalı. İterasyonlar `git add -A` kullanmamalı (ITERATION_PROMPT'ta yasak).
- Sandbox yer tutucuları (.bashrc, .gitconfig, .idea, .claude/{agents,hooks,...}, Temp) `.git/info/exclude`'da (yerel); `__pycache__`, `docs/gece/{capture,state}` `.gitignore`'da.
- run.sh başarısız görev akışı: görev başında `durum.py snap`, 3. başarısızlıkta yalnızca YENİ kirlenen yollar stash'lenir; önceden kirli dosyalara dokunulmaz. Sahte repoda test edildi.
- limit.py: weekly/7-day/week + limit yakınlığı → haftalık (bekleme yok); "limit" içeren tanınmayan mesaj → 30 dk (üst üste 6 kez olursa runner biter). 13 birim testi geçti.
- Runner sahte claude ile test edildi (başarı, limit, geçici hata, 3 başarısız, haftalık, tanınmayan limit).

## Henüz yapılmayan
- Gerçek `claude -p` kuru koşusu ve systemd-inhibit denemesi sandbox'ta yapılamaz; `baslat.sh` (normal mod) bunları kullanıcının terminalinde yapar.
- Unity editörü kapalı olmalı (UnityConnectSettings stash'te; editör açılırsa tekrar kirlenir).
