# PROGRESS

Son güncelleme: 2026-12-16 · Dal: `claude/denetim-20261216` (merge'i sen yaparsın; hiçbir şey push edilmedi)

## Durum
- Denetim tamamlandı: bulgular `docs/AUDIT.md` içinde. P0 yok.
- Yapıldı: açılış öğreticisi (L1/L2), havuzlu UI efektleri (doğru/yanlış/bitiş), tuval ölçekleme düzeltmesi, I/İ ses eşleşmesi, ~760 satır ölü kod silindi, performans ayarları (60 FPS, URP sadeleştirme), lisanssız derleme kontrolü.
- **Doğrulanmadı:** Unity editörü bu ortamda çalıştırılamadı ve UnityMCP bağlı değildi. Çalışma zamanı kodu `tools/gece/derle-kontrol.sh` ile temiz derlendi; Editor kodu, testler ve Play davranışı denenmedi.
- **Yapılamadı:** çalışma zamanı kurulan nesnelerin sahneye taşınması ve ölü sahne nesnelerinin temizliği (ARC-1/ARC-2). Canlı Unity gerektirir; ayrıntı AUDIT.md "Bake haritası".

## Sıradaki adım
1. `tools/gece/unity-run.sh all` çalıştır (editör kapalıyken, sandbox dışında); sonuç ve `OgreticiTesti` raporda yeşil olmalı. Yeni dosyaların `.meta`'ları üretildi ve commit'lendi.
2. Aşağıdaki "Sabah gözle kontrol" listesini oyna.
3. UnityMCP'yi bağla (`Window → MCP for Unity → Start Server`, Claude Code'da `/mcp` ile yeniden bağlan) ve yeni oturumda `/iyilestir` ile ARC-1/ARC-2/ARC-4'ü canlı editörle yap. Sıra: HarfSecme → Sepet → Level → Avatar.

## Sabah gözle kontrol (yeni özellikler)
- [ ] **Öğretici L1:** sahne açılır → "Hangisinin baş harfi" sesi → harf + objeler gelir, sayaç 60'ta bekler → el doğru objeden balona kayıp bırakır (halka) → ≤ 3 tur sonra ya da dokunuşla biter → sayaç başlar. Yeniden Başla'da tekrarlanmaz.
- [ ] **Öğretici L2:** balonlar yükselir → el doğru balona iki kez ileri-geri dokunur → sayaç başlar. Öğretici boyunca balonlar tıklanmaz.
- [ ] El görseli doğru yerde ve boyutta (260 px, parmak ucu hedefte). İlk açılışta Unity `el_imleci.png`'yi Sprite olarak içe aktarmalı (`OgreticiDokuAyari`); `OgreticiTesti.ElSprite_ResourcesTanYuklenir` bunu doğrular.
- [ ] **Efektler:** doğru cevapta tik üzerinde yıldız patlaması + halka; yanlışta gri-mavi toz (altın değil); bitişte yıldızlar sırayla büyür, 2+ yıldızda konfeti. Efektler butonların/panellerin ÜSTÜNDE görünmeli.
- [ ] **Tuval:** HarfSecme'de 20:9 (ör. 2400×1080) ve 4:3'te "Hangisinin baş harfi" bandı ve büyük harf kırpılmıyor; 16:9 değişmedi.
- [ ] **URP sadeleştirmesi:** Avatar menüsü (Light2D) ve tüm sahnelerde renk/aydınlatma öncekiyle aynı görünüyor (HDR kapalı).
- [ ] **L1 bırakma payı:** balonun hemen kenarına bırakılan doğru obje artık kabul ediliyor; yanlış obje yine "yanlış" sayılıyor.
- [ ] **I / İ:** Level 1 ve 2'de `I` ve `İ` harfleri doğru ses çalıyor.
- [x] Yeni dosyaların `.meta`'ları üretildi ve commit'lendi (el_imleci.png: Sprite, tek, mipmap yok).
- [ ] Yıldızların pivotu 0.5 mi (bitiş ekranı efekt konumu) ve El hedefi balon/obje merkezinde mi: Play'de bak (doğrulayıcı notu).

## Onay bekleyenler
Onay kapısı 2026-12-16'da soruldu; yanıtlar:
- **ONAYLANDI — ARC-1/ARC-2:** Kodla kurulan UI sahneye taşınacak, ölü sahne nesneleri silinecek. **Koşul: UnityMCP bağlı olmalı.** Sıra: HarfSecme → Sepet → Level → Avatar. Yeni oturumda `/iyilestir`.
- **ONAYLANDI — ARC-4 + ARC-5 (+ARC-6 ön hazırlık):** Önce ölü kod (`SolPaneliKur`, 4 eski seçici betik; sahne bağları ARC-2 ile birlikte), sonra `MiniOyunTaban`. Sahne adları, prefab adları ve `Yildiz_Seviye_N` anahtarı korunur; `docs/gece/baseline.json` güncellenir.
- **ONAYLANDI — SEC-1/SEC-2 (paket/izin):** `manifest.json` temizliği + MCP paketini commit'e sabitleme + release'ten çıkarma. Unity Package Manager çözümlemesi ve derleme gerektiği için Unity açıkken yapılacak (burada doğrulanamaz). INTERNET izni ve diğer ProjectSettings adımları senin Unity'den yapacağın listede.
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
- `Packages/manifest.json` temizliği ve MCP sabitleme (AUDIT.md SEC-1/SEC-2) — onayına bağlı.
- `.gitattributes`: `*.ttf *.otf *.mp4 *.scenetemplate filter=lfs diff=lfs merge=lfs -text` ekle; geçmişi yeniden yazan `git lfs migrate` yalnız bilinçli kararla.
- `TMP Settings` varsayılan fontunu `OyunFontu` yap (Window → TextMeshPro).
- Repo kökündeki build çöplerini sil (`android.apk`, `linux_Data`, `UnityPlayer.so`, `mono_crash*`); build çıktısını `Builds/` altına yönlendir. `Assets/_Recovery/0.unity` Unity içinden silinebilir (baseline.json'dan da çıkar: `python3 tools/gece/baseline.py`).
- `Assets/_Art/Bolum1/Objeler/I/isik,.png` → `isik.png` (yalnız Unity içinden, `.meta` ile).
- **Yayın (Play Families / KVKK):** gizlilik politikası URL'si, hedef yaş grubu beyanı, IARC derecelendirmesi, Veri Güvenliği formu ("veri toplanmıyor"), veli iletişim e-postası.
- `.claude/settings.json` izin listesi çok geniş (`Bash(python3 *)`, `cp`, `find`, `WebFetch`); daraltmak istersen sen karar ver.
- Bu oturumda UnityMCP araçları bağlanmadı: Unity'de Window → MCP for Unity → Start Server, sonra Claude Code'da `/mcp`.

## Yol haritası (öğretici ve efektler)
- Öğretici: yeni seviyede `docs/OGRETICI.md` "Yeni seviye için öğretici planlama". Planlı: UX-11 (8 sn boşta el ipucu), harita için "kaydır" eli, hece eşleştirme (Bölüm 2).
- Efekt: menü ortam tozu, harita gezegen tozu, düğme basma dalgası, sayaçta son 10 sn kıvılcım, balon patlama konfetisi (`EfektYoneticisi.Patlat`'a yeni `EfektTuru` eklenir).

## Oturum günlüğü
- **2026-12-16 denetim:** öğretici (9b754fa, ac94290), efektler (fff37b7) [UX-1/5/6/10], tuval ölçeği (c8b15b6) [UX-2], performans (7a94a33), derle-kontrol (85660dd) [TST-1], ölü kod (db2532a) [ARC-3], I/İ sesi (992ab1d) [UX-14], ikon geri alma (1d31404) [ARC-7], bırakma payı (7434dc7) [UX-4], belgeler (75fb9d1, 85f2f9e). Onay: sahneye taşıma, MiniOyunTaban, paket temizliği; LFS reddedildi.
- Bilinen küçük artık: `SepetDemoKurucu.turuncuDaireSprite` alanı kullanılmıyor; öğretici `Oynat` çağrısı try/catch'siz (istisna olursa süre başlamaz, pratikte olası değil).
- **İlk iş (yeni oturum):** UnityMCP bağlıyken `/iyilestir`: HarfSecmeSahneKurucu'nun BitisPaneli çocuklarını silmesini kaldır, sahnede kur, `BitisRefleriniBagla` ile bağla (AUDIT.md "Bake haritası").
