# PROGRESS

Son güncelleme: 2026-12-26 · Dal: `claude/gardirop` (`gece-calismasi`'ndan; birleştirilmedi)
Eski durum notları, bitmiş planlar ve oturum günlüğü: `docs/progress-arsiv.md`.

## Kullanıcı notu (2026-12-26)
Kıyafetler karakterlere otursun, gardırop menüsü profesyonelleşsin, soru sorulmasın, GitHub'a push'lansın. **`main`'e birleştirme yalnız kullanıcının onayından sonra.**

## Şu an
Kıyafetler 8 karakterin hepsinde Unity'de denendi ve oturtuldu (şapkalar, gözlük, bot). Menü yenilendi: ahşap çerçeveli paneller, sade oklar, resme dokununca açılan parça seçici, portre tepsisi, eşit boy düğmeler, çentik payı. Bulgular `docs/AUDIT.md` "Gardırop turu". Derleme temiz; EditMode 128 test, 127 geçti, 1 Explicit. Bağımsız doğrulayıcının bulduğu hata (seçici ayarlar kartını örtüyordu) düzeltildi. Play'de menü 16:9, 20:9 ve 4:3'te, seçici, raf, ayarlar, seviye ekranı ve iki oyun görüldü. **Cihazda ve parmakla denenmedi.**

## Sıradaki işler
0. Kullanıcı menüye ve kıyafetlere bakar; onaylarsa `claude/gardirop` → `main` birleştirilir.
1. Aşağıdaki "Gözle kontrol (gardırop)" listesi.
2. Öneri (onaylanmadı): menüde sesli yönerge ya da el öğreticisi; çocuk "Kaydet" ve "Karakterlerim" yazılarını okuyamaz.
3. ARC-1 devamı (onaylı): Sepet PuanBari + geri bildirim ikonları sahneye, ardından Level (`AUDIT.md` "Bake haritası"). Sonra ARC-5.

## Gözle kontrol (2026-12-23, gardırop)
- [ ] Parça seçici parmakla: satırdaki resme dokun, birkaç parça dene, X ve Android Geri ile kapat.
- [ ] Çentikli telefonda kenar düğmeleri çentiğin dışında kalıyor mu (`GuvenliAlan`).
- [ ] Editörde logo harflerinin çevresinde ince kesik çizgiler görünebilir: açık editörün bellekteki yazı atlası kirlenmiş (taze atlasta yok). Editörü yeniden açınca sürüyorsa haber ver.
- [ ] Telefonda ok ve portre boyutu; çocuk satır mantığını (ok, parça, ok) anlıyor mu; soluk satırlar anlaşılıyor mu.
- [ ] Parmakla: oklar, portreler, Kaydet, raf, X ve Android Geri tuşu; tık sesleri.
- [ ] BAŞLA zıplaması, karakter değişiminde kayma, kaydetme parıltısı ve sesi.
- [ ] Başörtüsü, elbise, aslan şapkaları, tavşan/rakun kulakları her parçayla göze düzgün mü.
- [ ] L2'de en sağdaki balonun sepeti köşedeki karakterin sol kenarına biniyor (2:1'de görüldü); rahatsız ediyorsa karakteri küçült ya da balonları içeri al.
- [ ] Cihaz derlemesi: gardırop dokuları Android hedefinde içe aktarılmış 128 MB (362 katman ETC2, 38 simge sıkıştırmasız). APK boyutunu ölç; büyükse Crunch ya da mipmap kapatma.

## Gardıroptan kalan
- `_Art/Avatar` eski karakter/aksesuar resimleri artık kullanılmıyor; `GorselKatalogu` hâlâ belleğe alıyor. Unity içinden silinebilir (ok, logo ve UI görselleri kalmalı).
- `SesYoneticisi.HayvanMuziginiCal` / `hayvanMuzikleri` hiçbir yerden çağrılmıyor (bu işten önce de böyleydi).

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
- **ONAYLANDI — ARC-1/ARC-2:** Kodla kurulan UI sahneye taşınacak, ölü sahne nesneleri silinecek. **Koşul: UnityMCP bağlı olmalı.** Kalan: Sepet (PuanBari, ikonlar), Level. Avatar menüsü gardırop işiyle yeniden yazıldı; kodla kuruluyor.
- **ONAYLANDI — ARC-4 + ARC-5 (+ARC-6 ön hazırlık):** Ölü menü kodu ve 4 seçici betik silindi (e820894); kalan `MiniOyunTaban`. Sahne adları, prefab adları ve `Yildiz_Seviye_N` anahtarı korunur; `docs/gece/baseline.json` güncellenir.
- **YAPILDI (2026-12-19) — SEC-1/SEC-2 (paket/izin):** 11 paket + 19 modül çıkarıldı, MCP `81542a7e`'ye sabitlendi (847070c). Kalan: MCP'yi yayın derlemesinden çıkarma ve APK'da INTERNET izni kontrolü (DEP-6).
- **REDDEDİLDİ — LFS:** `.gitattributes` değiştirilmeyecek (yeni ttf/otf/mp4 dosyaları normal git'e gider; kararı sonra yeniden aç).
- **Yanıt verilmedi / sorulmadı:** DEP-PS (ProjectSettings değerleri), SEC-4 (Play Families belgeleri), PERF-6 (`GorselKatalogu`): zaten senin yapacağın ya da profil sonrası karar verilecek maddeler.

## Varsayımlar
- Öğretici her sahne açılışında bir kez gösterilir, Yeniden Başla'da gösterilmez; kalıcı "bir kez gör" bayrağı eklenmedi (tahtada her oturumda yeni çocuk olabilir).
- Overlay tuvalde `ParticleSystem` görünmeyeceği için efektler `Image` havuzuyla yapıldı (`docs/DECISIONS.md`). Eski `parlıltıEfekti` ParticleSystem'i olduğu gibi bırakıldı.
- `Physics2D` simülasyon modu değiştirilmedi (sürükle-bırak `OverlapPoint`'e bağlı).
- Ölü kod silmede ölçüt: tüm `Assets` (`.cs/.unity/.prefab`, Editor dahil) taramasında başvuru yok + derleme temiz. Eski seçici betikler ve `SolPaneliKur` zinciri gardırop işinde sahne bağlarıyla birlikte silindi (e820894).
- Gardırop: `.claude/settings.json`, `OyunFontu.asset` ve `Minik_Gardirop_Tam_Paket_V2/` bilerek commit edilmedi.
- Gardırop (2026-12-26): parça seçici plandaki orta kart yerine yan panelin yerinde açılır; yeni parça çizilmedi, giyim kuralları ve kayıt biçimi değişmedi.
- Gardırop: elbise satırı sağ panelde en altta (erkek karakterde diğer satırlar yerinden oynamasın).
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
- **2026-12-26 gardırop oturtma + menü:** kıyafet ayar tablosu (469f03f), menü ve parça seçici, arka plandaki yazı, belgeler.
- **2026-12-23 gardırop:** sanat + giyim kuralları + kayıt defteri (36c228c); menü, raf, oyun köşesi, seviye portresi, eski avatar sistemi silindi [ARC-2, ARC-4] (e820894); belgeler (1fbdc78). Bağımsız gözden geçirme yapılmadı. Kullanıcı: birleştirme yok, düzeltilecek çok nokta var.
