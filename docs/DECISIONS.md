# Kararlar

Biçim: tarih · karar · neden · sonuç.

## 2026-12-16 (denetim)
- **Efektler `ParticleSystem` değil UI `Image` havuzu.** Overlay (ScreenSpaceOverlay) tuvalinin altındaki `ParticleSystem` dünya uzayında (piksel koordinatında) çizilir, ortografik kameranın dışında kalır; üstelik Overlay UI her zaman kamera çıktısının üstüne biner. Denetçinin önerdiği "ScreenSpace-Camera tuvaline taşı" çözümü de işe yaramaz (Overlay yine üstte kalır). `EfektYoneticisi` en fazla 80 `Image` havuzlar, `unscaledDeltaTime` kullanır. Eski `parlıltıEfekti` dokunulmadan bırakıldı. Sonuç: efektler her zaman en üstte ve ekran boyutundan bağımsız.
- **Öğretici metinsiz, el hareketiyle; her sahne açılışında bir kez, Yeniden Başla'da yok.** Çocuklar okuyamaz. Kalıcı "görüldü" bayrağı yok: tahtada her oturumda farklı çocuk olabilir. Herhangi bir dokunuş atlatır, en fazla 3 tur oynar, süre mutlaka başlar. Veri tabanlı (`OgreticiAdimi`), yeni seviye yalnızca adım listesi verir.
- **El görseli `Resources/Ogretici` altında, `GorselKatalogu` dışında.** Oyuncu derlemesinde `Resources` doğrudan yüklenir; katalog güncelleyicisine klasör eklemek gerekmez. Import ayarı `AssetPostprocessor` ile verilir (`.meta` elle yazılmadı).
- **`ProjectSettings/` bu denetimde düzenlenmedi.** Depo kuralı (CLAUDE.md) ve izin ayarı bunu engeller; ayarları bir Editor script'iyle dolaşmak yerine değerler PROGRESS.md'ye yazıldı. Kod tarafından yapılabilenler (`targetFrameRate`, VSync) `PerformansAyari` ile eklendi; `Assets/Settings/UniversalRP.asset` (Assets altında) sadeleştirildi.
- **`Physics2D.simulationMode = Script` yapılmadı.** Denetçi öneriyordu, ama `ObjeSurukleme` `OverlapPoint` ile sorgular ve sürüklenen collider'ların fizik dünyasındaki konumu simülasyon adımında eşitlenir; mod kapatılırsa sürükle-bırak bozulabilir.
- **Çalışma zamanı UI'ının sahneye taşınması ertelendi.** Sebep: canlı Unity yok (sandbox lisans/UPM soketini engelliyor, UnityMCP bağlı değildi). Elle sahne YAML'ı düzenlemek ya da doğrulanamayan bir Editor aracı yazmak bozuk sahne riski taşır. Yöntem ve harita AUDIT.md'de; MCP bağlıyken yapılacak.
- **Lisanssız derleme kontrolü eklendi (`tools/gece/derle-kontrol.sh`).** Unity'nin kendi Roslyn'i ve kurulumdaki 2D şablon önbelleğindeki uGUI/TMP/InputSystem DLL'leri kullanılır. Yalnızca çalışma zamanı kodunu derler; Editor kodu, asmdef/paket sürüm farkı ve Play davranışı resmi `unity-run.sh all` ile doğrulanır.
- **Ölü kod silme ölçütü:** tüm `Assets` taramasında (`.cs/.unity/.prefab`, Editor dahil) başvuru yok + derleme temiz. Derleyici iki yanlış varsayımı yakaladı (`MerkezeOturt`, `HarfPariltisi` canlı çıktı) ve bunlar korundu.
- **Eski Cursor-dönemi belgeler** zaten `docs/_archive/` altında; yeniden taşınmadı.

## 2026-12-16 (onay kapısı)
- Kullanıcı onayı: sahneye taşıma + ölü sahne nesneleri (MCP bağlıyken), eski menü kataloğu silme + `MiniOyunTaban`, paket/izin temizliği + MCP sabitleme (Unity açıkken). LFS kuralı reddedildi. Ayrıntı ve sıra: PROGRESS.md "Onay bekleyenler".

## Önceki
Gece çalışması kararları (tek font ailesi, uzay haritası, buton düzeni, ayarlar menüsü, ikon seti) için `docs/gece/PROGRESS.md` ve `docs/gece/RAPOR.md`.
