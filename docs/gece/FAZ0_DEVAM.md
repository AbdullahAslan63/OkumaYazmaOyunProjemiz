# Faz 0 – nerede kaldık (yeni oturum için)

Dal: `gece-calismasi` (tag `gece-oncesi` var). Hiçbir şey commit'lenmedi.

## Hazır (test edildi)
- tools/gece/baseline.py → docs/gece/baseline.json
- tools/gece/unity-run.sh (compile|edit|all): derleme hatası + EditMode duman testi kanıtlandı (sandbox dışındayken).
- tools/gece/limit.py + test_limit.py (10 test geçti)
- tools/gece/.venv (Pillow, numpy, fonttools); Nunito static font + Assets/Resources/Fonts/OyunFontu.asset (TMP, 126 glif)
- TASKS.md, docs/gece/{ART_RULES,PROGRESS}.md, tools/gece/ITERATION_PROMPT.md
- .claude/settings.json: sandbox açık, excludedCommands (unity-run/unity-capture), izinler. enabledMcpjsonServers şu an [] (sabah ["UnityMCP"] yap).
- tools/gece/run.sh yazıldı, HENÜZ TEST EDİLMEDİ (sahte claude ile döngü/limit/3-başarısız testi, sonra gerçek kısa `claude -p` kuru koşu).

## Kalan
1. `.claude/settings.json` içindeki `Read(/.git/**)` deny kuralı sandbox'ta git'i kırıyor → kaldır (Edit aracıyla). Ayrıca `Read(/Logs/**)` vb. sandbox denyRead olur; docs/gece/logs etkilenmez.
2. Capture aracı: GeceEkranGoruntusu.cs RenderTexture yöntemine çevrildi, henüz doğrulanmadı (önceki yöntem ScreenCapture batchmode'da başarısız). `tools/gece/unity-capture.sh Assets/Scenes/AvatarOlusturmaEkrani.unity docs/gece/capture/test_menu.png 3`. Ekran gerekiyor (DISPLAY=:0 var, xvfb yok). Çalışmazsa docs/gece/art_capabilities.md'ye "görsel doğrulama yok".
3. docs/gece/art_capabilities.md yaz (rsvg-convert var, Pillow var, venv var, vektör/kod ile üretim: var; görsel doğrulama durumu).
4. Runner testi: sahte `GECE_CLAUDE` ile limit/yeniden deneme/3 başarısız → [!]; sonra gerçek kuru koşu (GECE_DRY=1 GECE_DRY_PROMPT='kısa bir şey söyle').
5. Unity çalışırken `Assets/_Scripts/Editor/Testler.meta`, font .meta'ları vb. oluştu; hepsini tek commit'e ekle: "gece: Faz 0 hazırlık".
6. Başlat: `tmux new -d -s gece "systemd-inhibit --what=idle:sleep:handle-lid-switch --why='Claude gece calismasi' tools/gece/run.sh"` ve kullanıcıya "RUNNER BAŞLADI" mesajı (izleme/durdurma/RAPOR.md).
7. Unity editörü kapalı olmalı (UnityConnectSettings stash'te, kullanıcı bir daha açarsa tekrar kirlenir).
