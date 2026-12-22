# PROGRESS

Son güncelleme: 2026-12-23 · Dal: `claude/gardirop` (`gece-calismasi`'ndan; birleştirilmedi, push yok)

## Durum
- **2026-12-23 gardırop:** 8 karakter + giydirme menüsü + "Karakterlerim" rafı; seçim oyun köşesine ve seviye ekranına taşınıyor. Eski 4 hayvanlık sistem silindi [ARC-2, ARC-4 avatar kısmı]. EditMode 120 test, 119 geçti, 1 Explicit. Play'de menü (2:1, 20:9, 4:3), raf, Play yeniden başlatınca kayıt, seviye ekranı ve iki oyun köşesi görüldü. **Cihazda denenmedi.**
- 2026-12-16 öğretici/efekt işi `gece-calismasi`'na birleştirildi (628d1e6); Play'de iki seviyede doğrulandı.
- 2026-12-19: Level 2 rastgele balonlar + büyük soru bandı + canlı ortak bitiş kartı (7c81415); ikinci denetim (AUDIT.md en üst bölüm) ve güvenli düzeltmeler. P0 yok.
- **Doğrulandı (UnityMCP bağlıyken):** derleme temiz; EditMode 94 test, 93 geçti, 1 Explicit atlandı; L1/L2 soru tekrarı, ARC-8 kilidi, duraklat + ses duraklatma, bitiş kartı 0 ve 2 yıldızla Play'de denendi.
- **Paket temizliği (847070c) doğrulandı:** MCP köprüsü yeniden kurulumdan ~25 dk sonra kendiliğinden bağlandı; derleme hatasız, 94 test (93 geçti, 1 Explicit). Yeniden içe aktarma 3 eski uyarıyı gösterdi: `Assets/_Art/Avatar/Profiller/{kus,kedi,tavsan}.png` sprite dikdörtgeni dokunun dışında (Sprite Editor'dan düzelt). Kullanılmayan `Assets/Videolar/Level1/level1-tavşan.mp4` video modülü kalktığı için artık içe aktarılmıyor; Unity içinden silinebilir.
- **Denenmedi:** Geri tuşunun gerçek klavye/Android tuşuyla tetiklenmesi (buton yolu denendi).
- **Bilinen:** 11fc541, edad4fb, 826c669 ara commit'leri tek başına derlenmez (`SonucKarti.YildizlariBoya` 7b95ee4'te geliyor); bisect yaparken bu üçünü atla. Geçmiş yeniden yazılmadı.
- **/iyilestir (2026-12-19):** ARC-1/ARC-2 HarfSecme adımı yapıldı: bitiş kartı sahnede, Play'de silinip yeniden kurulmuyor. Kart şekilleri PNG asset oldu (ARC-14 kısmen). EditMode 96 test, 95 geçti, 1 Explicit; L1 ve L2 bitiş kartı Play'de görüldü. Sepet/Level/Avatar ve ARC-4/ARC-5 bekliyor.

## Sıradaki adım
0. **ARC-1 sonraki adım (onaylı):** Sepet PuanBari (Doğru: N bandı) ve geri bildirim ikonları sahneye, ardından Level, Avatar. Sonra ARC-4/ARC-5.
1. Aşağıdaki "Gözle kontrol" listesini oyna (özellikle yeni bitiş kartı ve Geri tuşu).
2. `/iyilestir` çalıştır: ARC-1/ARC-2 (sahneye taşıma, sıra HarfSecme → Sepet → Level → Avatar), sonra ARC-4/ARC-5.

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

## Gözle kontrol (2026-12-23, gardırop)
- [ ] Telefonda ok ve portre boyutu; çocuk satır mantığını (ok, parça, ok) anlıyor mu; soluk satırlar anlaşılıyor mu.
- [ ] Parmakla: oklar, portreler, Kaydet, raf, X ve Android Geri tuşu; tık sesleri.
- [ ] BAŞLA zıplaması, karakter değişiminde kayma, kaydetme parıltısı ve sesi.
- [ ] Başörtüsü, elbise, aslan şapkaları, tavşan/rakun kulakları her parçayla göze düzgün mü.
- [ ] L2'de en sağdaki balonun sepeti köşedeki karakterin sol kenarına biniyor (2:1'de görüldü); rahatsız ediyorsa karakteri küçült ya da balonları içeri al.
- [ ] Cihaz derlemesi: gardırop dokuları Android hedefinde içe aktarılmış 128 MB (362 katman ETC2, 38 simge sıkıştırmasız). APK boyutunu ölç; büyükse Crunch ya da mipmap kapatma.

## Gardıroptan kalan
- `_Art/Avatar` eski karakter/aksesuar resimleri artık kullanılmıyor; `GorselKatalogu` hâlâ belleğe alıyor. Unity içinden silinebilir (ok, logo ve UI görselleri kalmalı).
- `SesYoneticisi.HayvanMuziginiCal` / `hayvanMuzikleri` hiçbir yerden çağrılmıyor (bu işten önce de böyleydi).
- `.claude/skills` içinde eski anlatım kaldı: build-and-test "Arrows switch the animal; menu music changes per animal", ui-canvas-rules "10 / 11 Avatar body / accessory" (artık tek `SortingGroup`: menü 10, oyun 7).

## Gözle kontrol (2026-12-19)
- [ ] **L2 balonlar:** her soruda 4 farklı renkli balon; obje plakası balonun içinde.
- [ ] **L2 soru bandı:** "Hangisinin baş harfi" turuncu çerçeveli krem hap içinde, büyük ve koyu; 20:9'da "Doğru: N" ile çakışmıyor (UX-29).
- [ ] **Soru tekrarı:** L2'de büyük harfe, L1'de ortadaki ana balona dokununca harf sesi; öğretici, geri bildirim ve duraklat sırasında çalmıyor; balon zıplamıyor (L1), harf hafif zıplıyor (L2).
- [ ] **Bitiş kartı:** ışınlar döner, kurdele ve "Süper!/Aferin!/Güzel!/Tekrar dene!" süzülür; yanan yıldızlar kendi renginde ve her biri çınlar; sönükler küçük, koyu, sallanmıyor; 0 yıldızda iki buton ortada.
- [ ] **Geri tuşu (Android / Escape):** oyunda duraklatır, menüde devam ettirir, haritada önce uzaklaşır sonra geri gider. Avatar ekranında Android varsayılanı (çıkış).
- [ ] **Duraklatınca** konuşma/müzik durur, Devam'da kaldığı yerden sürer; düğme tık sesi duyulur (ayrı kaynak, `ignoreListenerPause`).
- [ ] L1 sayaç yazısı artık "Doğru: N".
- [ ] **L1 bitiş kartı ve tuval sahneden geliyor:** Edit modda SepetOyunu → SepetCanvas/BitisPaneli görünür; Play'de HUD (güneş, Doğru, duraklat) ve kart öncekiyle aynı.
- [ ] **Güneş sayacı:** iki oyunda sol üstte, siyah zemin yok, 60'tan sayar, 4 sn'de bir ışın söner; L2'de güneş kenarı önceki kadar keskin (artık L1'in yumuşak kenar eşiği).
- [ ] **L2 bitiş kartı sahneden geliyor:** Edit modda HarfSecmeOyunu → HarfCanvas/BitisPaneli altında kart görünür ve düzenlenebilir (panel pasif; Inspector'da aç-kapat). Play'de görünüm öncekiyle aynı, konturlar var.
- [ ] `Assets/Resources/Fonts/OyunFontu.asset` Unity'nin dinamik atlas yeniden yazımıyla değişmiş görünüyor (commit'lenmedi); istersen Unity'de bırak ya da `git checkout`'la geri al.

## Gözle kontrol (2026-12-16'dan kalan)
- [x] **Öğretici L1:** (2026-12-19 Play'de doğrulandı) sahne açılır → "Hangisinin baş harfi" sesi → harf + objeler gelir, sayaç 60'ta bekler → el doğru objeden balona kayıp bırakır (halka) → ≤ 3 tur sonra ya da dokunuşla biter → sayaç başlar. Yeniden Başla'da tekrarlanmaz.
- [x] **Öğretici L2:** (2026-12-19 Play'de doğrulandı) balonlar yükselir → el doğru balona iki kez ileri-geri dokunur → sayaç başlar. Öğretici boyunca balonlar tıklanmaz.
- [ ] El görseli doğru yerde ve boyutta (260 px, parmak ucu hedefte). İlk açılışta Unity `el_imleci.png`'yi Sprite olarak içe aktarmalı (`OgreticiDokuAyari`); `OgreticiTesti.ElSprite_ResourcesTanYuklenir` bunu doğrular.
- [ ] **Efektler:** doğru cevapta tik üzerinde yıldız patlaması + halka; yanlışta gri-mavi toz (altın değil); bitişte yıldızlar sırayla büyür, 2+ yıldızda konfeti. Efektler butonların/panellerin ÜSTÜNDE görünmeli.
- [ ] **Tuval:** HarfSecme'de 20:9 (ör. 2400×1080) ve 4:3'te "Hangisinin baş harfi" bandı ve büyük harf kırpılmıyor; 16:9 değişmedi.
- [ ] **URP sadeleştirmesi:** Avatar menüsü (Light2D) ve tüm sahnelerde renk/aydınlatma öncekiyle aynı görünüyor (HDR kapalı).
- [ ] **L1 bırakma payı:** balonun hemen kenarına bırakılan doğru obje artık kabul ediliyor; yanlış obje yine "yanlış" sayılıyor.
- [ ] **I / İ:** Level 1 ve 2'de `I` ve `İ` harfleri doğru ses çalıyor.
- [x] Yeni dosyaların `.meta`'ları üretildi ve commit'lendi (el_imleci.png: Sprite, tek, mipmap yok).
- [ ] Yıldızların pivotu 0.5 mi (bitiş ekranı efekt konumu) ve El hedefi balon/obje merkezinde mi: Play'de bak (doğrulayıcı notu).

## Onay bekleyenler
Onay kapısı 2026-12-16'da soruldu; 2026-12-19 turunda soru sorulmadı (kullanıcı "tam yetki, soru sorma" dedi), yeni köklü madde açılmadı. Yanıtlar:
- **ONAYLANDI — ARC-1/ARC-2:** Kodla kurulan UI sahneye taşınacak, ölü sahne nesneleri silinecek. **Koşul: UnityMCP bağlı olmalı.** Sıra: HarfSecme → Sepet → Level → Avatar. Yeni oturumda `/iyilestir`.
- **ONAYLANDI — ARC-4 + ARC-5 (+ARC-6 ön hazırlık):** Önce ölü kod (`SolPaneliKur`, 4 eski seçici betik; sahne bağları ARC-2 ile birlikte), sonra `MiniOyunTaban`. Sahne adları, prefab adları ve `Yildiz_Seviye_N` anahtarı korunur; `docs/gece/baseline.json` güncellenir.
- **YAPILDI (2026-12-19) — SEC-1/SEC-2 (paket/izin):** 11 paket + 19 modül çıkarıldı, MCP `81542a7e`'ye sabitlendi (847070c). Kalan: MCP'yi yayın derlemesinden çıkarma ve APK'da INTERNET izni kontrolü (DEP-6).
- **REDDEDİLDİ — LFS:** `.gitattributes` değiştirilmeyecek (yeni ttf/otf/mp4 dosyaları normal git'e gider; kararı sonra yeniden aç).
- **Yanıt verilmedi / sorulmadı:** DEP-PS (ProjectSettings değerleri), SEC-4 (Play Families belgeleri), PERF-6 (`GorselKatalogu`): zaten senin yapacağın ya da profil sonrası karar verilecek maddeler.

## Varsayımlar
- Öğretici her sahne açılışında bir kez gösterilir, Yeniden Başla'da gösterilmez; kalıcı "bir kez gör" bayrağı eklenmedi (tahtada her oturumda yeni çocuk olabilir).
- Overlay tuvalde `ParticleSystem` görünmeyeceği için efektler `Image` havuzuyla yapıldı (`docs/DECISIONS.md`). Eski `parlıltıEfekti` ParticleSystem'i olduğu gibi bırakıldı.
- `Physics2D` simülasyon modu değiştirilmedi (sürükle-bırak `OverlapPoint`'e bağlı).
- Ölü kod silmede ölçüt: tüm `Assets` (`.cs/.unity/.prefab`, Editor dahil) taramasında başvuru yok + derleme temiz. Eski seçici betikler ve `SolPaneliKur` zinciri sahne bağlarına dokunduğu için silinmedi (ARC-4, onay).
- `.wav` dosyalarının 62 "değişmiş" görünmesi sandbox kaynaklı (okuma yasağı yüzünden git hash'leyemiyor); gerçek değişiklik değil, commit'lere alınmadı.

## Senin yapman gerekenler
**Ayar dosyaları (bu depoda `ProjectSettings/` düzenlemesi engelli; Unity içinden yap):**
- Android `applicationIdentifier` ve `companyName` belirle (yayından sonra değişmez); `AndroidTargetSdkVersion` sabitle (Play'in güncel şartı); release için keystore üret (repo dışında), `AndroidBundleVersionCode` artır, AAB aç, `AndroidMinifyRelease` 1.
- Kalite: 6 seviyeyi 2'ye indir (Mobil/Masaüstü). İkisinde: `pixelLightCount 0`, gölge kapalı, `realtimeReflectionProbes` kapalı, `skinWeights 1`, `anisotropicTextures` kapalı, `antiAliasing 0`, `softParticles` kapalı, `particleRaycastBudget 4`. Android → Mobil, Standalone → Masaüstü. (VSync/FPS artık kodda: `PerformansAyari`.)
- Grafik API: Android'de Auto'yu kapat → `OpenGLES3` + `Vulkan` (ya da yalnız modern cihaz hedefliyorsan Vulkan); Windows → `Direct3D11`. Windows Build Profile ekle (`StandaloneWindows64`, IL2CPP + Managed Stripping Medium; Windows'ta "Desktop development with C++" gerekir, yoksa Mono + Low). Android: `SetManagedStrippingLevel(Medium)`.
- Paket temizliğinden sonra Android derlemesinde `aapt dump permissions` ile INTERNET iznine bak (DEP-6). Güvenli sürüm yükseltmeleri (DEP-4: rider 3.1.3, visualstudio 2.0.30, inputsystem 1.20.2) Play ile denenerek yapılabilir.
- `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF*` artık kullanılmıyor (varsayılan font OyunFontu); Unity içinden silinebilir (DEP-7, 2.3 MB).
- Repo kökündeki build çöplerini sil (`android.apk`, `linux_Data`, `UnityPlayer.so`, `mono_crash*`); build çıktısını `Builds/` altına yönlendir. `Assets/_Recovery/0.unity` Unity içinden silinebilir (baseline.json'dan da çıkar: `python3 tools/gece/baseline.py`).
- `Assets/_Art/Bolum1/Objeler/I/isik,.png` → `isik.png` (yalnız Unity içinden, `.meta` ile).
- **Yayın (Play Families / KVKK):** gizlilik politikası URL'si, hedef yaş grubu beyanı, IARC derecelendirmesi, Veri Güvenliği formu ("veri toplanmıyor"), veli iletişim e-postası.
- `.claude/settings.json` izin listesi çok geniş (`Bash(python3 *)`, `cp`, `find`, `WebFetch`); daraltmak istersen sen karar ver (SEC-3).

## Yol haritası (öğretici ve efektler)
- Öğretici: yeni seviyede `docs/OGRETICI.md` "Yeni seviye için öğretici planlama". Planlı: UX-11 (8 sn boşta el ipucu), harita için "kaydır" eli, hece eşleştirme (Bölüm 2).
- Efekt: menü ortam tozu, harita gezegen tozu, düğme basma dalgası, sayaçta son 10 sn kıvılcım, balon patlama konfetisi (`EfektYoneticisi.Patlat`'a yeni `EfektTuru` eklenir).

## Oturum günlüğü
- **2026-12-16 denetim:** öğretici (9b754fa, ac94290), efektler (fff37b7) [UX-1/5/6/10], tuval ölçeği (c8b15b6) [UX-2], performans (7a94a33), derle-kontrol (85660dd) [TST-1], ölü kod (db2532a) [ARC-3], I/İ sesi (992ab1d) [UX-14], ikon geri alma (1d31404) [ARC-7], bırakma payı (7434dc7) [UX-4], belgeler (75fb9d1, 85f2f9e). Onay: sahneye taşıma, MiniOyunTaban, paket temizliği; LFS reddedildi.
- Bilinen küçük artık: öğretici `Oynat` çağrısı try/catch'siz (istisna olursa süre başlamaz, pratikte olası değil).
- **2026-12-19:** birleştirme 628d1e6; Level 2 balon/soru/bitiş kartı 7c81415; denetim: UX-3 (1102970), SEC-5/8 (1f5d936), testler (49fe8aa), ARC-8 (11fc541), ARC-1/2 çift kart + ölü kod (edad4fb), UX-7/19 Geri + ses duraklatma (826c669), UX-15/20/27/28 yıldızlar + çınlama (7b95ee4), paket temizliği (847070c), doğrulayıcı düzeltmeleri: tık sesi ayrı kaynak, harf sesi sürerken tekrar yok, sahne geçişinde ses duraklatma sıfırlanır.
- **2026-12-19 /iyilestir:** şekil PNG'leri + yükleme (b9eb289) [ARC-14 kısmen], HarfSecme bitiş kartı sahnede (7b9dcc8, 71c1b1b) [ARC-1, ARC-2]; doğrulayıcı onayladı (P3 notları düzeltildi).
- **2026-12-19 /iyilestir (2):** Sepet tuvali + EventSystem + bitiş kartı sahnede, ölü `Balon` silindi (1bb2aaa) [ARC-1, ARC-2].
- **2026-12-19 /iyilestir (3):** güneş sayacı iki oyunda sahnede, saydam PNG'den, ortak `GunesSayacKurucu` (9b3c9bb) [ARC-1, PERF-3].
- **İlk iş (yeni oturum):** MCP bağlıyken `/iyilestir`: ARC-1 Sepet PuanBari + geri bildirim ikonları. AUDIT.md "Bake haritası".
