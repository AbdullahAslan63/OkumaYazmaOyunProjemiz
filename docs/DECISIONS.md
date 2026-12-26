# Kararlar

Biçim: tarih · karar · neden · sonuç.

## 2026-12-26 (gardırop düzeni)
- **Kıyafet oturtma tek tabloda.** `Gardirop.ayarlar`: anahtar `karakter/yuva/parça`, yoksa `karakter/yuva`; değer ölçek + kayma. PNG'lere dokunulmadı (paketin kaynak çizimleri yok). Aslana özel 1,25× kuralının yerine geçti. Test, berenin kafadan taşmadığını PNG'lerden ölçer.
- **Bot dar pantolonun üstünde, şalvar, etek ve elbisenin altında.** Konç paçayı kenardan da örtsün diye bot 1,08× çizilir.
- **Parça seçici yan panelin yerinde açılır.** Ortayı kaplayan kart düşünüldü, elendi: çocuk parçayı denerken karakteri görmeli. Dokunuş hemen giydirir, seçici açık kalır.
- **Dolap görünümü.** Ahşap çerçeve, raf tahtası, sade ok; tek sarı düğme BAŞLA (ve küçük ayarlar dişlisi).
- **Güvenli alan boşluğu iki yana eşit verilir.** Ortadaki öğeler kaymaz, telefon ters çevrilince yerleşim değişmez.

## 2026-12-23 (gardırop)
- **Cinsiyet düğmesi yok, cinsiyet karakterin parçası.** 3 kız (Kedi, Kuş, Penguen), 5 erkek. Kullanıcı kararı. Kurallar tek saf sınıfta (`Gardirop`), arayüz yalnız izin verilen parçaları görür.
- **Başörtüsünde etek, şalvar, elbise.** Kullanıcı kararı.
- **İki yan panel + altta portre şeridi.** Kullanıcı kararı; 8 kategori tek panele sığmıyordu, 8 karakter okla gezilirse çocuk aradığını bulamıyor.
- **PNG katmanları çalışma zamanında üst üste.** Paketin atlası + JSON'u (ek ayrıştırma, büyük doku) ve hazır birleşik resimler (kombinasyon sayısı) elendi.
- **Sanat `_Art/Avatar` dışında, `Resources` altında.** `GorselKatalogu` `_Art/Avatar`'ı komple belleğe alıyor; gardırop yalnız giyilen katmanı yükler.
- ~~**Aslanın şapkaları 1,25× büyütülüyor.**~~ 2026-12-26'da genel ayar tablosuna taşındı.

## 2026-12-19 (/iyilestir: ARC-1 HarfSecme)
- **Sahneye taşınan UI yalnız asset'e başvurur.** Kodla çizilen şekiller (yuvarlak dörtgen, daire, ışın, düz beyaz, ev, parıltı elipsi) önce PNG'ye yazıldı (`Assets/_Art/Ortak/Resources/UI/Sekiller`, Editor menüsü + `AssetPostprocessor`). Çalışma zamanında üretilen `Sprite` sahneye kaydedilemez (kayıtta boş kalır); test bunu denetler. Kod yolu yedek olarak durur.
- **"Bağlan, yoksa kur".** `BitisPaneliniPariteKur` sahnedeki kartı adlarından bulup bağlar; kart yoksa ya da eksikse eskisi gibi kodla kurar. Böylece eski sahneler ve testler bozulmaz, sahne Inspector'dan düzenlenebilir.
- **TMP konturları çalışma zamanında yeniden uygulanır.** Kontur örnek malzemesi (`fontMaterial`) sahneye kaydedilmez; `SonucKarti.KonturlariUygula` bağlama sırasında çağrılır.
- **Kurucu bileşeni sahneye eklenmedi.** `HarfSecmeYoneticisi.Awake` onu ekliyor; Editor aracı geçici ekleyip kaldırır, sahnenin bileşen yapısı değişmez.
- **Sepet adım adım sahneye taşınıyor.** Sepet sahnesinde neredeyse her şey koddan geliyordu; önce tuval, EventSystem ve bitiş kartı taşındı (oyun yöneticisi hâlâ çalışma zamanında doğuyor, ref'leri kurucu bağlıyor). Tek seferde tüm HUD'u taşımak Play'de karşılaştırması zor büyük bir değişiklik olurdu.
- **Güneş sayacı ortak kurucuda, tek saydamlık eşiği.** İki oyunun kurucusunda aynı sayaç kodu iki kez vardı ve farklı siyah eşiği kullanıyordu (L1 yumuşak kenar, L2 sert). PNG bir kez yazıldığı için tek eşik seçildi: L1'inki (kenarda siyah hale bırakmıyor). [ARC-1, PERF-3]
- **`OyunFontu.asset` değişikliği commit'lenmedi.** Unity Play/test sırasında dinamik TMP atlasına glif ekleyip dosyayı yeniden yazdı; içerik değişikliği değil.

## 2026-12-19 (ikinci denetim)
- **Onay kapısı sorulmadı.** Kullanıcı "tam yetki, bana asla soru sorma" dedi. Yalnızca 2026-12-16'da onaylanmış köklü işler yapıldı (paket temizliği); yeni köklü madde açılmadı, LFS reddi korundu.
- **Level 2 balonları 8 balonluk havuzdan tekrarsız rastgele.** `GorselKatalogu` zaten 8 balonu içeriyor; yükleme oyuncu derlemesinde de çalışır. Inspector'dan `balonGorselleri` verilirse o kullanılır.
- **Bitiş kartı iki seviyede ortak (`SonucKarti`) ve kodla çiziliyor.** Yuvarlak köşe, daire, ışın şekilleri `UiSekilleri`'nde bir kez üretilip önbellekleniyor; yeni PNG eklenmedi. Bedeli ilk açılışta küçük bir CPU işi (ARC-14, açık).
- **Yanan yıldız sarıyla boyanmıyor.** `Dogru_Yildiz.png` zaten renkli; sarı çarpımı yüzü çamurlaştırıyordu. Sönük yıldız küçük koyu siluet: fark yalnız renge bağlı değil.
- **Soru tekrarı ayrı düğme değil, büyük harfe / ana balona dokunmak.** Çocuk zaten oraya bakıyor; yeni düğme ekranı kalabalıklaştırırdı. 1 sn bekleme, öğretici ve geri bildirim sırasında kapalı.
- **Geri tuşu bir buton bileşeni (`GeriTusu`), merkezî yönetici değil.** Görünür ve tıklanabilir butonun davranışını tekrarlar; yeni ekranlar yalnız butonlarına `GeriTusu.Ekle` der. Avatar ekranında çıkış onayı (UX-12) olmadığından oraya eklenmedi: Android'de Geri varsayılan davranışında kalır.
- **Paket temizliği statik tarama + Unity çözümlemesiyle yapıldı.** Kalan paketlerin bağımlılık kapanışı lock'tan hesaplandı; proje kodu, sahne bileşen sınıf ID'leri ve sabitlenen MCP kaynağı tarandı. MCP köprüsü paket yeniden kurulduktan bir süre sonra döndü; derleme ve testler temiz. Tek commit (847070c): sorun çıkarsa `git revert 847070c`.
- **Buton tık sesi ayrı `AudioSource` (`ignoreListenerPause`).** Duraklatma `AudioListener.pause` ile konuşmayı durdurur; tık sesi aynı kaynakta olsaydı duraklat/devam düğmesi sessiz kalırdı.
- **Ara commit'ler yeniden yazılmadı.** Üç ara commit tek başına derlenmiyor (bkz. PROGRESS.md); push edilmemiş geçmişi bile etkileşimli rebase olmadan düzeltmek riskli, not düşüldü.
- **`/iyilestir` çalıştırılmadı.** Bu komut yalnızca kullanıcı tarafından başlatılabiliyor (model çağıramaz); adımları elle taklit edilmedi.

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
