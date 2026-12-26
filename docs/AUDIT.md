# Gardırop turu (2026-12-26)

Kapsam yalnız gardırop: her karakterde her parça Unity'de giydirilip bakıldı, menü yerleşimi gözden geçirildi. Dal `claude/gardirop`.

| ID | Önem | Bulgu | Durum |
|---|---|---|---|
| UX-30 | P2 | Bere, ponpon ve kep kuş, tavşan, penguen, maymunda (hafifçe rakunda) kafadan taşıyordu; kedi ve kaplanda küçüktü; aslanın fesi büyük ve havadaydı | çözüldü (`Gardirop.ayarlar` tablosu) |
| UX-31 | P2 | Kuş ve penguen gözlüğü göz hizasının 4–5 px altındaydı | çözüldü (aynı tablo) |
| UX-32 | P2 | Botun konçu dar pantolonun altında kayboluyordu | çözüldü (katman sırası + 1,08 ölçek) |
| UX-33 | P2 | 9 üst için oka 8 kez basmak gerekiyordu; bütün seçenekler bir arada görünmüyordu | çözüldü (`ParcaSecici`) |
| UX-34 | P2 | Boş satırdaki soluk gölge giyili parça sanılıyordu | çözüldü (koyu yuva + "yok" işareti) |
| UX-35 | P2 | 16 parlak ok ile BAŞLA yarışıyordu; düğmelerin boyu, hizası ve köşeleri farklıydı; Kaydet zeminsizdi | çözüldü (tek palet, ortak ölçüler) |
| UX-8 | P2 | Çentikli telefonda kenar düğmeleri çentiğin altında kalabilir | ana menüde çözüldü (`GuvenliAlan`), cihazda denenmedi; seviye ekranı ve oyunlar açık |
| UX-36 | P3 | Arka plan resminde "Try On" yazısı kalmıştı | çözüldü (yazı boyandı; orijinali `docs/gece/orijinaller`) |

---

# Proje denetimi (2026-12-19, ikinci tur)

Kapsam: bu turda değişen alanlar (Level 2 rastgele balonlar, büyük soru bandı, ortak bitiş kartı `SonucKarti`) + 2026-12-16 denetiminden açık kalanlar. Beş denetçi (mimari/performans, UX, bağımlılık, test, güvenlik) çalıştı; P1'ler kodda doğrulandı. Bu turda **UnityMCP bağlıydı**: değişiklikler derlendi, EditMode testleri koşuldu (94 test: 93 geçti, 1 Explicit atlandı) ve Play'de MCP ile denendi.

Onay kapısı: kullanıcı "soru sorma, tam yetki" dedi. 2026-12-16'da onaylanan köklü maddeler (paket temizliği, sahneye taşıma, ölü kod) bu onayla yürütüldü; yeni köklü madde açılmadı. Ayrıntı `docs/DECISIONS.md`.

## Özet (2026-12-19)
| Önem | Yeni/yeniden doğrulanan | Bu turda çözüldü | Açık |
|---|---|---|---|
| P0 | 0 | – | – |
| P1 | 8 | UX-3, TST-2, TST-3 (seçenek üretimi), DEP-1, DEP-3/SEC-2, UX-27 (bitiş sesi) | PERF-1, PERF-2, PERF-3, PERF-5, SEC-4 (yayın belgeleri), TST-4 (`GunesSayac`) |
| P2 | ~20 | ARC-1 (çift kart), ARC-8, UX-7, UX-20, DEP-2, SEC-5, SEC-8 | UX-8, UX-11, UX-12/13, UX-18, ARC-13 (HUD yerleşimi 3 yerde), ARC-14 (kart grafikleri Awake'te), PERF-4/7/9, SEC-3, DEP-6 |
| P3 | ~15 | ARC-2 (ölü yardımcılar), UX-15, UX-19, UX-28 (rozet-buton boşluğu), DEP-5, TST-1 (balon havuzu kenar durumları) | ARC-15, ARC-16, UX-17, UX-21, UX-26, UX-29, DEP-4, DEP-7, DEP-8, DEP-9 |

P0 yok: depoda ve geçmişte sır yok (`git log --all -S'PRIVATE KEY'` boş), yeni kodda ağ, kalıcı dosya yazımı ya da kişisel veri yok.

## Çözüldü (2026-12-19)
| ID | Konu | Commit |
|---|---|---|
| UX-3 | Büyük harfe (L2) / ana balona (L1) dokununca harf sesi yeniden çalar (`DokununcaTekrarla`, 1 sn bekleme, öğretici/duraklat/geri bildirimde kapalı) | 1102970 |
| SEC-5, SEC-8 | `.gitignore`: keystore, `.jks`, `.p12`, `.pem`, `key.properties`, `.env*`, servis hesabı JSON'ları, `.claude/settings.local.json` | 1f5d936 |
| TST-1/2/3/5 | `OyunMantigiTesti`: seçenek üretimi (1 doğru + 3 farklı çeldirici, kısa liste, boş liste), balon havuzu kenar durumları, `SoruSecici`, yıldız sınırları, sahne bütünlüğü (eksik script, ≤1 AudioListener, ≤1 EventSystem) | 49fe8aa |
| ARC-8 | Doğru cevaptan sonra `islemYapiliyor` balonlar yükselirken kalkıyordu (sıra düzeltildi; Play'de doğrulandı) | 11fc541 |
| ARC-1, ARC-2 | L2 bitiş kartı iki kez kuruluyordu; `DoluBeyazSprite`, `Panel`, `KonturUygula`, `turuncuDaireSprite` silindi. `BitisRefleriniBagla`/`BitisKartGecerliMi` sahneye taşıma için bırakıldı | edad4fb |
| UX-7, UX-19 | Android Geri / Escape: oyunda duraklat, menüde devam, haritada geri (`GeriTusu`). Duraklatınca `AudioListener.pause` | 826c669 |
| UX-20, UX-27, UX-28, UX-15 | Yanan yıldız kendi renginde (sarı çarpımı yüzü bozuyordu), sönük küçük koyu siluet ve sallanmıyor; yıldız başına çınlama; kart 40 birim uzadı (rozet-buton boşluğu); L1 "Puan" → "Doğru" | 7b95ee4 |
| ARC-1, ARC-2 (HarfSecme) | Bitiş kartı HarfSecmeOyunu sahnesinde; Play'de silinip yeniden kurulmuyor, sahnedeki karta bağlanıyor (yoksa kodla kurar). Eski, her Play'de silinen BitisPaneli çocukları kaldırıldı | çözüldü (7b9dcc8, doğrulayıcı düzeltmeleri 71c1b1b) |
| ARC-1, ARC-2 (Sepet adım 1) | SepetCanvas + EventSystem + bitiş kartı sahnede (yoksa kodla kurulur); ölü sahne `Balon`'u silindi | çözüldü (1bb2aaa) |
| ARC-1 + PERF-3 (güneş sayacı) | İki oyunda sayaç sahnede (`GunesSayacKurucu.BulVeyaKur`), güneş/ışın saydam PNG; çalışma zamanı Blit+ReadPixels kalktı | çözüldü (9b3c9bb) |
| ARC-2 (Avatar), ARC-4 | Eski menü kataloğu (`SolPaneliKur`), 4 seçici betik, 2 editör aracı ve sahnedeki `SolPanel` ağacı silindi (gardırop işi, `claude/gardirop` dalında) | çözüldü (e820894) |
| ARC-14 (kısmen) | Kart/buton şekilleri PNG asset (`Resources/UI/Sekiller`); açılışta CPU'da doku çizimi yok. Kartın ilk bitişe ertelenmesi gerekmedi (HarfSecme'de sahnede hazır) | çözüldü (b9eb289) |
| DEP-1, DEP-2, DEP-3, DEP-5 (= SEC-1/SEC-2) | 11 kullanılmayan paket + 19 modül (`unityanalytics`, `unitywebrequest*` dahil) çıkarıldı; MCP paketi `81542a7e` commit'ine sabitlendi; URP 17.5.0 | 847070c |

## Açık (2026-12-19, yeni ya da değişmiş)
**P1**
- **TST-4** `GunesSayac` geri sayımı testsiz; `Ilerle(float dt)` ayıklanıp test edilmeli. M.
- PERF-1, PERF-2, PERF-5: hâlâ geçerli (PERF-3 çözüldü, 9b3c9bb) (aşağıdaki 2026-12-16 listesi). PERF-5 rastgele balon dokuları ve balon başına `Mask` ile biraz ağırlaştı.
- SEC-4: yayın belgeleri, Android paket kimliği, hedef SDK (Unity/Play Console işi).

**P2**
- **ARC-13** Soru başlığı/büyük harf/sayaç yerleşimi üç yerde: `HarfSecmeYoneticisi.SoruUiHazirla`, `HarfSecmeSahneKurucu` ve `Bolum1KurulumEditor`. Yönetici kurucunun değerlerini eziyor. Tek `HudKur()`a topla. M.
- ~~ARC-14~~ şekiller PNG'ye bake edildi (b9eb289). Kalan: Sepet'te kart hâlâ `Awake`'te kodla kuruluyor (ARC-1 Sepet adımıyla kalkar).
- **DEP-6** INTERNET izni: MCP `unitywebrequest`'e bağlı olduğu sürece APK'ya girebilir. Android derlemesinde `aapt dump permissions` ile bak; gerekirse yayın derlemesinde MCP'yi çıkar. M.
- UX-8 (safeArea), UX-11 (boşta ipucu), UX-12/13 (küçük çıkış/duraklat düğmeleri, onaysız yıkıcı eylemler), UX-18 (veri yoksa boş ekran), PERF-4/7/9, SEC-3: değişmedi.

**P3**
- **ARC-15** `SonucEkraniAnimasyonu.Update` kart açık kaldıkça her kare canvas'ı kirletiyor; 1700² ışın quad'ı fill-rate yer. Canlı parçaları alt `Canvas`'a al ya da açılıştan sonra yavaşlat. S.
- **ARC-16** Kaynak metni grep'leyen testler (`ButonDuzeniTesti`) ve adla dal seçimi (`ad == "TekrarDene"`, `satir.name != "ButonSatiri"`). S.
- **UX-29** 20:9'da "Doğru: N" ile soru bandı yatayda ≈20 birim yakın (hesap; Play'de bak). S.
- UX-17 (hareketi azalt), UX-21, UX-26 (L2'de ev ve "›" aynı yere gider), DEP-4 (rider 3.1.3, visualstudio 2.0.30, inputsystem 1.20.2: Play ile dene), DEP-7 (`LiberationSans SDF` hâlâ `Resources`'ta, 2.3 MB; varsayılan font artık OyunFontu), DEP-8 (uzay sprite'ları sıkıştırmasız, büyük arka planlarda platform override yok), DEP-9 (CI yok; 6000.5 yama sürümü doğrulanamadı).
- **Kapandı:** UX-9 (L1 harf artık beyaz + koyu kontur), UX-16 (balon aralığı görselde yeterli), DEP-tmp (varsayılan font).

---

# Proje denetimi (2026-12-16, birinci tur)

Kapsam: Unity 6000.5.3f1, 4 sahne, ~16 bin satır C#. Altı denetçi (mimari/performans, UX/erişilebilirlik, bağımlılık/ayarlar, test, güvenlik, envanter) çalıştı; P0/P1 bulgular kodda tek tek doğrulandı.

**Ortam kısıtı (önemli):** Bu denetim sırasında Unity editörü çalıştırılamadı (sandbox lisans ve UPM soketlerini engelliyor) ve UnityMCP araçları oturuma bağlanmadı. Bu yüzden: (1) hiçbir değişiklik Play'de gözle doğrulanmadı; (2) çalışma zamanı kodu `tools/gece/derle-kontrol.sh` ile derlendi (temiz), Editor kodu ve testler derlenmedi/çalıştırılmadı; (3) sahneye taşıma işi yapılamadı (ARC-1).

## Özet
| Önem | Toplam | Çözüldü | Onay bekliyor | Açık |
|---|---|---|---|---|
| P0 | 0 | – | – | – |
| P1 | 20 | 7 (UX-1, UX-2, UX-4, UX-5, ARC-3, TST-1, TST-3) | 7 (ARC-1, ARC-5, PERF-6, SEC-1, SEC-2, SEC-4, DEP-PS) | 6 (UX-3, PERF-1, PERF-2, PERF-3, PERF-5, TST-2) |
| P2 / P3 | 50+ | UX-6, UX-10, UX-14, ARC-7, PERF-8 (kısmen), DEP-URP | ARC-2, ARC-4, ARC-6 | aşağıdaki "Açık" listesi |

P0 yok: depoda sır, keystore, ağ çağrısı, çocuk verisi toplayan kod bulunmadı.

## Çözüldü
| ID | Konu | Commit |
|---|---|---|
| UX-1 | Her mini oyunda açılış öğreticisi (el imleci): L1 sürükle-bırak, L2 dokun; süre sonra başlar | 9b754fa |
| UX-2 | L1/L2 tuvali `MatchWidthOrHeight` 0.5 (geniş telefonda başlık/harf ekran dışına taşıyordu) | c8b15b6 |
| UX-4 | L1 bırakma payı 0 → 0.5 birim | 7434dc7 |
| UX-5 | Doğru-cevap efekti Overlay tuvalde kamera dışında kalıyordu → havuzlu UI efekti (`EfektYoneticisi`) | fff37b7 |
| UX-6 | Yanlış cevapta altın kutlama burst'ü → nazik gri-mavi toz | fff37b7 |
| UX-10 | Bitiş ekranı: yıldızlar sırayla büyür + patlama + konfeti (sesli yıldız çınlaması hâlâ yok) | fff37b7 |
| UX-14 | I / İ harf sesi `ToLowerInvariant` çakışma riski → ordinal birebir eşleşme | 992ab1d |
| ARC-3 | `SepetDemoKurucu` ~760 satır ölü kod silindi (1803 → 1050 satır) | db2532a |
| ARC-7 | Balonlar silinirken tik/çarpı ikonu onlarla birlikte yok oluyordu | 1d31404 |
| PERF-8 (kısmen) | `Application.targetFrameRate=60`, VSync kapalı (`PerformansAyari`); `Screen.sleepTimeout` yapılmadı | 7a94a33 |
| DEP-URP | URP asset: HDR, gölge, ışık çerezi, lens flare, adaptive performance kapatıldı | 7a94a33 |
| TST-1 | Sandbox'ta çalışan lisanssız derleme kontrolü `tools/gece/derle-kontrol.sh` | 85660dd |
| TST-3 | `OgreticiTesti` yazıldı (çalıştırılmadı) | 9b754fa |

## Onay bekleyen (Köklü: evet)
### ARC-1 — Kurucular sahne nesnelerini her Play'de silip yeniden kuruyor (P1)
- **Durum (2026-12-19):** HarfSecme adımı çözüldü (b9eb289, 7b9dcc8). Sepet adım 1 çözüldü (1bb2aaa): tuval, EventSystem, bitiş kartı sahnede; ölü `Balon` silindi. Güneş sayacı iki oyunda sahnede, saydam PNG'den (9b3c9bb; PERF-3 ile). Kalan: Sepet PuanBari/geri bildirim/yönetici, sonra Level → Avatar.
- **Konum:** `AvatarSahneKurucu.cs:162-167`, `LevelEkraniKurucu.cs:84-85`, `HarfSecmeSahneKurucu.cs:334-335,645-649`, `SepetDemoKurucu.cs` (`CanvasUiKur`, koruma yok)
- **Sorun:** Çalışma zamanında kodla kurulan UI Edit modda düzenlenemiyor; sahnedeki karşılıkları Play'de ezilir. İstenen: kurulumu sahneye taşı.
- **Öneri:** Tek desen "Inspector'da atanmışsa dokunma, yoksa bul, yoksa yarat". Sıra: HarfSecme (zaten büyük ölçüde sahnede; `BitisRefleriniBagla`/`BitisKartGecerliMi` hazır ama çağrılmıyor) → Sepet → Level → Avatar. Ortak parçalar (GunesSayac, BitisPaneli, OyunKarakteri) prefab olsun. Ekrana bağlı yerleşim (`SlotlariEkranaGoreAyarla`, `KonumlariHesapla`) kodda kalır. Ayrıntılı harita: aşağıdaki "Bake haritası".
- **Neden yapılmadı:** Canlı Unity gerekir (Play karşılaştırması, çift nesne denetimi). Elle sahne YAML'ı düzenlemek veya doğrulanamayan bir Editor aracı yazmak bozuk sahne riski taşıyor. **Efor:** L.

### ARC-2 — Sahnede yüklenip anında silinen ölü nesneler (P2)
- **Durum (2026-12-23):** `AvatarOlusturmaEkrani` temizlendi (e820894, `claude/gardirop`). Kalan: `LevelEkranı`.
`AvatarOlusturmaEkrani`: SolPanel/KarakterPaneli/RenkPaneli/AksesuarPaneli/Karakter0-3/Renk0-3/Aksesuar0-10/SekmeCubugu/DevamButon/Scrollbar (≈60 nesne, `MevcutCanvasaDolapUygula` Play'de hepsini `DestroyImmediate` eder). `LevelEkranı`: SeviyeKart1-3, KartSatiri, Nokta1-3, Yildizlar vb. (`UiKur` siler). `HarfSecmeOyunu`: BitisPaneli çocukları. `SepetOyunu`: `Balon`. **Öneri:** ARC-1'den sonra (yeniden kurma buna bağlı) sahnelerden sil. Sahne boyutu ve yükleme süresi düşer. **Efor:** M.

### ARC-4 — Ölü menü kataloğu ve 4 eski seçici betik (P2)
- **Durum (2026-12-23):** çözüldü (e820894, `claude/gardirop`).
`AvatarSahneKurucu.cs:598-1160` (~560 satır, `SolPaneliKur` zinciri hiçbir yerden çağrılmıyor; Editor'daki `Bolum1KurulumEditor` çağırıyor), `HayvanSecici/RenkSecici/AksesuarSecici/SecimVurgusu` (+`.meta`, yalnızca bu sahnede). **Öneri:** ARC-2 sonrası, Unity içinden sil. **Efor:** M.

### ARC-5 / ARC-6 — İki mini oyunda kopya mantık; Level 3+ ekleme maliyeti (P1/P2)
Zamanlayıcı, bitiş ekranı, geri bildirim, duraklat, gezinti iki yerde; yeni mini oyun ≥ 8 dosyaya dokunur. **Öneri:** `MiniOyunTaban` + ortak prefab'lar; veri güdümlü `MiniOyunKaydi` ScriptableObject (sahne adı, müzik, kapak, sonraki). Sözleşmeler korunmalı (sahne adları, `Yildiz_Seviye_N`). `KorumaTesti` baseline'ı güncellenir. **Efor:** L / M.

### PERF-6 — `GorselKatalogu` ilk çağrıda tüm sanatı belleğe çeker (P1)
Katalog tüm Avatar/Bolum1/Bolum2/Leveller sprite ve dokularına referans tutar, statik tablo hiç boşalmaz. Önce Memory Profiler ile ölç; sonra sahne bazlı Resources alt klasörleri veya Addressables. **Efor:** L.

### SEC-1 / SEC-2 — INTERNET izni, ağ/analitik modülleri, kayan MCP paketi (P1)
APK manifestinde `INTERNET` var, modül listesinde analytics/webrequest/multiplayer görünüyor; `com.coplaydev.unity-mcp` `#main` dalına bağlı ve runtime DLL'i (`MCPForUnity.Runtime.dll`) APK'ya giriyor. **Öneri:** Internet Access = Require → Auto değil; kullanılmayan modülleri/paketleri (`timeline`, `visualscripting`, `collab-proxy`, `multiplayer.center`, `spriteshape`, `tilemap*`, `aseprite`, `psdimporter`, `sdk/toolchain.linux-x86_64`, modüller `ai, cloth, director, terrain, terrainphysics, umbra, vehicles, wind, xr, unityanalytics, adaptiveperformance, accessibility, video, vectorgraphics`) kaldır; MCP'yi commit SHA'ya sabitle ve release build'den çıkar. `aapt dump permissions` ile doğrula. **Efor:** M.

### SEC-4 — Play Families / KVKK yayın belgeleri (P1, yayın öncesi)
Kodda çocuk verisi toplanmıyor (PlayerPrefs: hayvan, renk, aksesuar, yıldız, ses). Eksik: gizlilik politikası URL'si, hedef yaş beyanı, IARC derecelendirmesi, Veri Güvenliği formu. **Sen yapmalısın** (bkz. PROGRESS.md).

### DEP-PS — ProjectSettings/Kalite/Grafik ayarları (P1/P2) — *bu depoda ProjectSettings düzenlemesi engelli*
Değerler PROGRESS.md "Senin yapman gerekenler" bölümünde: Android `applicationIdentifier` tanımsız (varsayılan `com.DefaultCompany.2D-URP`), hedef SDK otomatik, Windows build profili yok (Standalone IL2CPP + Medium stripping önerildi), Android grafik API listesi Auto (Vulkan+GLES3 çift shader), 6 kalite seviyesi → 2 (Mobil/Masaüstü: gölge/ışık/yansıma/AA/anisotropic kapalı), AAB + minify + `AndroidTargetSdkVersion` sabitleme, mp4/ttf/otf için LFS kuralı. **Efor:** S-M.

## Açık (Köklü: hayır) — öncelik sırasıyla
**P1**
- **PERF-1** `GezegenSecimi.Update` boştayken bile her kare `Yerlestir` + canvas yeniden batch (`GezegenSecimi.cs:188,438-573`). Kirli bayrağı + güneş nabzını ayrı alt canvas'a al. M.
- **PERF-2** `YayliYazi.LateUpdate` ana menüde her kare `ForceMeshUpdate` (`YayliYazi.cs:21`). Yalnızca mesh yenilenince uygula. S. *(Yorum "canvas yeniden çizimi yayı bozmasın" diyor: Play'de doğrulayarak yapılmalı.)*
- **PERF-3** — **çözüldü (9b3c9bb)**: PNG'ler Editor'da bir kez yazılıyor, ortak `GunesSayacKurucu`. Eski: Her oyun açılışında güneş/ışın JPEG'i için `Blit+ReadPixels+SetPixels` ve yeni `Texture2D` (iki kopya, farklı eşik): `SepetDemoKurucu.SiyahligiSeffafYap`, `HarfSecmeSahneKurucu.cs:800-840`. Bir kez alfa kanallı PNG'ye çevir. M.
- **PERF-5** `SecenekBalonu` 4 balonda `PariltiNabzi` her karede `Image.color/scale` yazıyor (tüm canvas rebuild) + 5 kez `ForceUpdateCanvases`. M.
- **UX-3** Soruyu tekrar dinletme yolu yok (balona/büyük harfe dokununca `HarfSesiCal`). S.

**P2**
- UX-7 Android Geri/Escape işlenmiyor (duraklat / haritadan çık / onaylı çıkış). S.
- UX-8 `Screen.safeArea` kullanılmıyor; HUD köşede çentiğe girebilir. M.
- UX-9 Seviye 1 balon harfi 4 renkli gradyan, FaceDilate 0.42, kontur 0.55 (kırmızı-yeşil, İ/Ö/Ü noktaları birleşebilir). *Canlı yol `BalonKuyrugu.cs:476`; `SepetDemoKurucu`'daki eski kopya silindi.* Play'de bakılmalı. S.
- UX-11 Boşta ipucu yok: 8 sn girdi yoksa öğretici elini bir tur yeniden oynat. S (öğretici hazır).
- UX-12/13 Çıkış düğmesi 78 px/34 pt; duraklat/dişli/geri 96-110 px ve uzak köşede; yıkıcı eylemler (Çıkış, Ana Menü, Tekrar) onaysız. Hedef ≥ 128 px, aralık ≥ 48 px, basılı-tut onayı. S.
- UX-16 L2 balonlar arası ~17 px; 4:3'te 4. balon avatarla çakışıyor. S.
- UX-17 Seviye haritasında dönen uydular (~150 px/sn hareketli hedef), "kaydır" ipucu yok, "hareketi azalt" yok. M.
- UX-18 Veri eksikse sessiz boş sahne (hata kartı yok). S.
- PERF-4 6 ayrı "yumuşak disk" üreticisi, `SetPixel` döngüleri; PNG'ye bake et. M.
- PERF-7 Tur başına 4 nesne/balon Instantiate+Destroy ve yeni `ParticleSystem`; havuz + prefab. M.
- PERF-9 `IfadeSec` her turda `Find*`. S.
- ARC-8 `HarfSecmeYoneticisi.cs:774` `islemYapiliyor` yarışı. S.
- ARC-11 Sanat yolları dağınık; `File.ReadAllBytes(dataPath…)` yolu mobilde çalışmaz (katalog yolu çalışır). M.
- DEP-tex Arkaplan/kapak PNG'leri (3.7 MB) için Android ASTC / Windows BC7 override, 14 dosya sıkıştırmasız. M.
- DEP-tmp `TMP Settings` varsayılan font LiberationSans (Resources, 2.3 MB) → OyunFontu. S.
- TST-2 Sahne bütünlüğü testi (eksik script, çift EventSystem/AudioListener) yok. S.
- TST-4 Çalışma zamanı kurulan metinlerin punto alt sınırı testi yok. M.
- TST-5 Performans regresyon testi (Update tahsisi, doku sızıntısı) yok. M.
- TST-6 `GunesSayac`, seçenek üretimi, yıldız sınır değerleri testsiz. M.
- TST-7 `baseline.py` `oynanabilir_seviye_sayisi` sabit; `_Recovery/0.unity` baseline'da. S.
- UX-20 Boş yıldız yalnız renkle ayrışıyor (konturlu boş yıldız). S.
- SEC-3 `.claude/settings.json` izin listesi geniş (`Bash(python3 *)`, `cp`, `find`, `WebFetch`); gece runner `dontAsk`. *Bu denetimde ayar dosyasına dokunulmadı.* S.
- SEC-5 İmzalama (keystore) yok, paket kimliği/şirket adı tutarsız; keystore, `.jks`, `key.properties` için `.gitignore` kuralı yok. S.

**P3**
PERF-10 (saniye değişmedikçe yazıyı güncelleme, tek sürükleme yöneticisi, ölü yedek zaman yolları, dekoratif TMP `raycastTarget=false`), ARC-9 (hata yutan `try/catch`), ARC-10 (OyunCanvasiniBul kırılganlığı), ARC-12 (`Debug.Log`, tekrar eden müzik çağrıları, `EgimliYazi`), UX-15 (L2 HUD zemini, "Puan"/"Doğru" terimi), UX-19 (duraklatınca konuşma sürüyor), UX-21 (`◀` glifi, legacy `Text`), UX-22 (küçük harf gösterimi gelecekte gerekecek), UX-23, UX-24 (`isik,.png` dosya adı), UX-25 (GAME_DESIGN "Oyna" ↔ kod "BAŞLA"; belge düzeltildi), UX-26 ("Ana Menü" ikonu haritaya dönüyor), SEC-6/7, TST-8/9, DEP (docs/gece/orijinaller 60 MB, `_Recovery/0.unity`, kök dizin build çöpü, AAB/LTO/splash, CI yok, sürüm doğrulama), `Physics2D` simülasyon modu (**yapılmaması önerilir**: `OverlapPoint` sorgusu sürüklenen collider'ların konumunu simülasyon adımında eşitler).

## Bake haritası (ARC-1 için)
**BAKE** = sahneye/prefab'a konabilir; **DYN** = tur başına kodda doğar (prefab+havuz); **KOD** = ekran boyutuna/veriye bağlı, kodda kalır.
- **SepetDemoKurucu:** `OyunYoneticisi` (+SepetOyunYoneticisi, SoruSecici, SkorYoneticisi, GeriBildirimYoneticisi, AudioSource) BAKE; `SepetCanvas`, `PuanBari/SkorYazisi` BAKE; `GunesSayac`+15 ışın BAKE (iki oyunda ortak prefab); `BitisPaneli` (+ButonSatiri) BAKE (ortak prefab); `Dogru/YanlisGeriBildirim` BAKE; `ParlıltıEfekti` BAKE; `DuraklatmaMenusu` BAKE; `BalonKuyrugu`+`Balon_01..04` BAKE (konum/ölçek `KonumlariHesapla` KOD); `ObjePozisyon1-4` BAKE nesne, konum KOD; `IsikKonisi` BAKE, konum KOD; `ObjeSablon` gerçek prefab; tur objeleri ×4 DYN; `OyunKarakteri` BAKE (ortak prefab), köşe konumu KOD; `SureYazisi` ölü; sahnedeki `Balon` silinecek.
- **HarfSecme:** canvas, BuyukHarf, SoruBaslik, SureYazisi, SecenekPozisyon1-4, BitisPaneli, DogruGeriBildirim/YanlisGeriBildirim, ParlıltıEfekti sahnede; GunesSayac sahnede **yok** (BAKE); BitisPaneli çocukları her Play siliniyor (BAKE, silmeyi kaldır); `Mask/ObjeArkaPlan/PariltiNabzi` → `SecenekBalonu` prefab'ına; `Secenek_0..3` DYN (havuz).
- **Avatar:** AvatarCanvas, DolapSahne, OynaButon/CikisButon, SolOk/SagOk, OyunLogosu, AyarlarMenusu BAKE; ok yatay konumu KOD; SolPanel ağacı ÖLÜ.
- **Level:** Arkaplan, YildizAlani, UzayAlani, Yorunge1-10, Gunes, Gezegen1-10, GeriButon, BaslikBanner BAKE; `BolumOdak` harfleri DYN.
- **Ortak:** SahneGecisi (DDOL) BAKE (ilk sahneye prefab), SesYoneticisi zaten prefab.
- **Kural:** `alan = atanmış ?? transform.Find(ad) ?? yarat`. Sil-yeniden-kur yapanlar: `AvatarSahneKurucu:162-167`, `LevelEkraniKurucu:84-85`, `HarfSecmeSahneKurucu:334-335, 645-649`, `SepetDemoKurucu.CanvasUiKur`.
