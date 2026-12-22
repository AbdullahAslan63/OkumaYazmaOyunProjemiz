# PROGRESS arşivi

`PROGRESS.md`'den taşınan eski durum notları, bitmiş planlar ve oturum günlüğü.

## Durum notları (2026-12-19 ve öncesi)
- 2026-12-16 öğretici/efekt işi `gece-calismasi`'na birleştirildi (628d1e6); Play'de iki seviyede doğrulandı.
- 2026-12-19: Level 2 rastgele balonlar + büyük soru bandı + canlı ortak bitiş kartı (7c81415); ikinci denetim (AUDIT.md en üst bölüm) ve güvenli düzeltmeler. P0 yok.
- **Doğrulandı (UnityMCP bağlıyken):** derleme temiz; EditMode 94 test, 93 geçti, 1 Explicit atlandı; L1/L2 soru tekrarı, ARC-8 kilidi, duraklat + ses duraklatma, bitiş kartı 0 ve 2 yıldızla Play'de denendi.
- **Paket temizliği (847070c) doğrulandı:** MCP köprüsü yeniden kurulumdan ~25 dk sonra kendiliğinden bağlandı; derleme hatasız, 94 test (93 geçti, 1 Explicit). Yeniden içe aktarma 3 eski uyarıyı gösterdi: `Assets/_Art/Avatar/Profiller/{kus,kedi,tavsan}.png` sprite dikdörtgeni dokunun dışında (Sprite Editor'dan düzelt). Kullanılmayan `Assets/Videolar/Level1/level1-tavşan.mp4` video modülü kalktığı için artık içe aktarılmıyor; Unity içinden silinebilir.
- **Denenmedi:** Geri tuşunun gerçek klavye/Android tuşuyla tetiklenmesi (buton yolu denendi).
- **Bilinen:** 11fc541, edad4fb, 826c669 ara commit'leri tek başına derlenmez (`SonucKarti.YildizlariBoya` 7b95ee4'te geliyor); bisect yaparken bu üçünü atla. Geçmiş yeniden yazılmadı.
- **/iyilestir (2026-12-19):** ARC-1/ARC-2 HarfSecme adımı yapıldı: bitiş kartı sahnede, Play'de silinip yeniden kurulmuyor. Kart şekilleri PNG asset oldu (ARC-14 kısmen). EditMode 96 test, 95 geçti, 1 Explicit; L1 ve L2 bitiş kartı Play'de görüldü. Sepet/Level/Avatar ve ARC-4/ARC-5 bekliyor.

## Plan: ARC-1/ARC-2 — HarfSecme bitiş kartı sahneye (2026-12-19, /iyilestir) — YAPILDI (b9eb289, 7b9dcc8)
1. Kart şekilleri (yuvarlak dörtgen, daire, ışın, düz beyaz, ev ikonu) PNG olarak `Assets/_Art/Ortak/Resources/UI/Sekiller/` altına yazılır (Editor menüsü + `AssetPostprocessor`, `.meta` elle yazılmaz). `UiSekilleri` önce bunları yükler, yoksa eskisi gibi kodla çizer. Sahneye kaydedilen sprite'lar böylece gerçek asset olur.
2. `SonucEkraniAnimasyonu` taban konumları serileştirilir; konturlar (TMP örnek malzemesi sahneye kaydedilmez) çalışma zamanında yeniden uygulanır.
3. `HarfSecmeSahneKurucu.BitisPaneliniPariteKur`: sahnede geçerli kart varsa bağlar (`BitisKartGecerliMi` + `BitisRefleriniBagla`), silmez; yoksa eskisi gibi kurar (yedek yol).
4. MCP ile Edit modda HarfSecmeOyunu sahnesindeki eski BitisPaneli çocukları (ARC-2: her Play'de siliniyordu) silinir, kart `SonucKarti.Kur` ile sahnede kurulup kaydedilir.
5. Test: sahnedeki kartın tüm sprite'ları asset, adlar yöneticinin aradığı gibi; Play'de görünüm aynı, tek kart.
**Geri alma:** commit'leri `git revert`; sahne dosyası tek commit'te. Yedek yol sayesinde sahnede kart olmasa da oyun çalışır.

## Plan: ARC-1/ARC-2 — Sepet adımı 1 (2026-12-19, /iyilestir) — YAPILDI (1bb2aaa)
Sepet sahnesinde yalnız kamera, arkaplan, ölü `Balon` ve `SepetDemo` var; her şey kodla kuruluyor. Bu adımda:
1. Sahneye `SepetCanvas` (Overlay, 1920×1080, match 0.5, GraphicRaycaster), `EventSystem` (InputSystemUIInputModule) ve `SepetCanvas/BitisPaneli` altında ortak kart konur (Editor menüsü, HarfSecme deseni).
2. `SepetDemoKurucu.BitisPaneliniKur`: canvas altında geçerli kart varsa adlarından bağlar (`SonucKarti.SahnedenBagla`), yoksa eskisi gibi kurar. Canvas ve EventSystem zaten "varsa kullan" ile aranıyor.
3. Ölü `Balon` sahneden silinir (ARC-2; `EskiBalonuGizle` onu her açılışta gizliyordu).
4. Ortak Editor yardımcısı: gömülü TMP malzemesi temizliği `SonucKarti`'ye taşınır (iki sahne de kullanır).
5. Test: Sepet sahnesinde kart geçerli, sprite/malzemeler asset, bağlama başarılı; Play'de görünüm ve butonlar aynı.
Sonraki Sepet adımları (ayrı): PuanBari, GunesSayac (PERF-3), geri bildirim ikonları, yönetici nesnesi.
**Geri alma:** `git revert`; sahnede kart/canvas olmasa da kod eskisi gibi kurar.

## Plan: ARC-1 + PERF-3 — Güneş sayacı sahneye (2026-12-19, /iyilestir) — YAPILDI (9b3c9bb)
1. Güneş ve ışın JPEG'leri bir kez, Editor'da (L1'in yumuşak kenarlı eşiğiyle) saydam PNG'ye yazılır: `Resources/UI/Sekiller/GunesSayac_Gunes.png`, `GunesSayac_Isin.png`. Çalışma zamanındaki `Blit+ReadPixels+SetPixels` (iki kopya) kalkar [PERF-3].
2. İki kurucudaki kopya `GunesSayaciniKur` ortak `GunesSayacKurucu`'ya taşınır: `BulVeyaKur(canvas)` sahnede geçerli sayaç varsa onu kullanır, yoksa kurar.
3. Editor menüsü (Oyun → Gunes Sayacini Sahnede Kur) açık sahnenin tuvaline sayacı kurar; iki sahnede çalıştırılıp kaydedilir. Ortadaki saniye yazısı kodda kalır (GunesSayac kendisi oluşturur).
4. Test: iki sahnede sayaç var, 15 ışın, sprite'lar asset (PNG); PNG'ler saydam köşeli. Play: 60'tan geri sayım, ışınlar söner, görünüm aynı.
**Geri alma:** `git revert`; sahnede sayaç yoksa kod kurar, PNG yoksa ham JPEG ile (siyah zeminli) çalışır ve uyarı yazar.

## Oturum günlüğü (2026-12-19 ve öncesi)
- **2026-12-16 denetim:** öğretici (9b754fa, ac94290), efektler (fff37b7) [UX-1/5/6/10], tuval ölçeği (c8b15b6) [UX-2], performans (7a94a33), derle-kontrol (85660dd) [TST-1], ölü kod (db2532a) [ARC-3], I/İ sesi (992ab1d) [UX-14], ikon geri alma (1d31404) [ARC-7], bırakma payı (7434dc7) [UX-4], belgeler (75fb9d1, 85f2f9e). Onay: sahneye taşıma, MiniOyunTaban, paket temizliği; LFS reddedildi.
- Bilinen küçük artık: öğretici `Oynat` çağrısı try/catch'siz (istisna olursa süre başlamaz, pratikte olası değil).
- **2026-12-19:** birleştirme 628d1e6; Level 2 balon/soru/bitiş kartı 7c81415; denetim: UX-3 (1102970), SEC-5/8 (1f5d936), testler (49fe8aa), ARC-8 (11fc541), ARC-1/2 çift kart + ölü kod (edad4fb), UX-7/19 Geri + ses duraklatma (826c669), UX-15/20/27/28 yıldızlar + çınlama (7b95ee4), paket temizliği (847070c), doğrulayıcı düzeltmeleri: tık sesi ayrı kaynak, harf sesi sürerken tekrar yok, sahne geçişinde ses duraklatma sıfırlanır.
- **2026-12-19 /iyilestir:** şekil PNG'leri + yükleme (b9eb289) [ARC-14 kısmen], HarfSecme bitiş kartı sahnede (7b9dcc8, 71c1b1b) [ARC-1, ARC-2]; doğrulayıcı onayladı (P3 notları düzeltildi).
- **2026-12-19 /iyilestir (2):** Sepet tuvali + EventSystem + bitiş kartı sahnede, ölü `Balon` silindi (1bb2aaa) [ARC-1, ARC-2].
- **2026-12-19 /iyilestir (3):** güneş sayacı iki oyunda sahnede, saydam PNG'den, ortak `GunesSayacKurucu` (9b3c9bb) [ARC-1, PERF-3].
