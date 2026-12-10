# PROGRESS

## Kararlar
- Faz 0: Font ailesi = **Nunito** (OFL, yuvarlak, Türkçe glifleri tam, b/d/p/q ve ı/i net). Static Regular/Bold/ExtraBold `Assets/_Art/Fonts/Nunito-*.ttf`; TMP asset `Assets/Resources/Fonts/OyunFontu.asset` (Nunito Bold). Tüm metinler OyunFontu'na geçecek (T3). Eski SoruFontu (Andika) T3'te OyunFontu'na taşınır.
- Faz 0: Unity testleri `Assets/_Scripts/Editor/Testler/` altında, asmdef'siz (Assembly-CSharp-Editor). "Oyun modu" davranışı EditMode içinde `[UnityTest]` + `EnterPlayMode` ile test edilir.
- Faz 0: Seviye kartı sayısı (LevelEkraniKurucu.ToplamSeviye) = 10, oynanabilir = 2 (Seviye 1 SepetOyunu, Seviye 2 HarfSecmeOyunu). Gezegen sayısı = 10 (8 gezegen + 2 cüce gezegen, T6).
- Faz 0: `ProjectSettings/UnityConnectSettings.asset` editör kaynaklı kirli değişikliği `git stash` içine alındı ("gece-oncesi UnityConnectSettings"); geri gelmesi gerekmez.
- T1: `KorumaTesti.cs` baseline.json'u JsonUtility ile okur. Oynanabilir seviye sayısı, kodda sabit olmadığı için LevelEkraniKurucu.cs içindeki `hedef = "..."` atamalarından regex ile sayılır (en tutucu, oyun kodunu değiştirmez). ToplamSeviye private const olduğundan reflection (GetRawConstantValue) ile okunur.

- T2: GAME_DESIGN "0–1 doğru = 1 yıldız" diyordu; görev bunu açıkça kök hata olarak tanımladığı için görev kuralı uygulandı (0 doğru = 0 yıldız) ve GAME_DESIGN güncellendi. Seviye 2 artık Seviye 1'de ≥1 yıldız yoksa kilitli (`SeviyeIlerleme.SeviyeAcikMi`). Mevcut kayıtlar silinmedi/değiştirilmedi (eski hatalı 1 yıldızlar ayırt edilemez, olduğu gibi kalır). 0 yıldızda Sonraki gizlenir, Tekrar 1.15x büyür (`SonucButonlari`; T4 ortak panel bunu devralmalı).
- T3: Tek font = OyunFontu. Kodla kurulan metinler `OyunFontu.Al()/Uygula()` (Ortak/OyunFontu.cs); TMP Settings varsayılan fontu da OyunFontu (atanmamış metinler buna düşer). Sahnelerde Liberation/SoruFontu GUID'leri OyunFontu'ya çevrildi (malzeme dahil); `SoruFontu.asset` silinmedi (kural: asset silme), kullanılmıyor; `TmpSoruFontKurulum` menüsü kaldı. `_Recovery/0.unity` (Unity otomatik yedeği) bilerek dokunulmadı, test dışı. Eski `UnityEngine.UI.Text` yedekleri (SecimVurgusu ✓, TextEkle) TMP değil; dokunulmadı.
- T3: Dış çizgi, malzemede OUTLINE_ON açık değilse çizilmiyordu (OyunFontu ile fark edildi). Tüm kontur atamaları `OyunFontu.Kontur()`; testte doğrudan `.outlineWidth =` yasak (Editor hariç). Ana menü başlığında `childControlWidth=true` (harf aralığı) + koyu kahve kontur.
- T3: Unity, `OyunFontu.asset` (dinamik atlas) dosyasını her çalışmada glif eklenmiş haliyle yeniden yazar (1.5 MB diff). Commit'e EKLENMEDİ; çalışma ağacında kirli kalabilir, `git restore` ile atılabilir.
- T4: Sıra her panelde Ana Menü | Yeniden Başla | Devam/Sonraki. Bitiş kartı zaten bu sıradaydı; duraklatma menüsü ters (Devam solda) idi, düzeltildi. İki kurucudaki kopya `BitisIkonButonuKur` silinip tek bileşene (`Ortak/SonucButonSatiri`, `Kur` + `Diz`) taşındı; nesne adları (AnaMenu/TekrarDene/SonrakiLevel/ButonSatiri) korundu. Ana Menü `⌂` glifi Nunito'da yok (T3 sonrası boş görünürdü) → kodla çizilen ev sprite'ı (`EvSpriteAl`). Sonuç/duraklat renk ve ikon farkları (mavi/turuncu tekrar ikonu vb.) T11'e bırakıldı, `ikon_envanteri.md`.
- T5: Ayarlar tek bileşen `Ortak/AyarlarMenusu` (dişli + müzik paneli); durum eskisi gibi `SesYoneticisi` → PlayerPrefs `SesKapali` (yeni anahtar yok). Avatarın UI olarak göründüğü yerler: Seviye ekranı (profil kafasının sağı, (230,-90)) ve ana menü (sol üst; avatar büyük sahne karakteri). Oyun sahnelerinde avatar dünya-uzayı karakteri, sol üst güneş sayacı/sağ üst duraklat dolu olduğundan dişli EKLENMEDİ (tek satır: `AyarlarMenusu.Kur(canvas, konum)`). Eski `SesAcKapaButonu.cs` silinmedi (asset silme yasağı), panel içindeki müzik düğmesi olarak yeniden kullanılıyor; `SesButonunuKur` kodu silindi.

## Bilinen sorunlar
- Bitiş panelindeki tebrik/skor metinlerinin kontrastı otomatik test edilmiyor (arka plan rengi koda gömülü değil); sabah gözle bak.

## Tamamlanan görevler
- T1 koruma testleri: 5 EditMode testi (build sahne listesi, ToplamSeviye=10, oynanabilir=2, baseline dışı yeni sahne yok, build sahneleri dosyada var). `unity-run.sh all` geçti. Bilinçli değişiklikte `python3 tools/gece/baseline.py` ile baseline yenilenmeli.
- T2 yıldız/ilerleme: Hesapla(0)=0; 0 yıldız kayıt yazmaz, sonraki seviye açılmaz; Seviye 2 kartı Seviye 1 tamamlanınca açılır; bitiş panelinde 0 yıldızda Sonraki yok. `IlerlemeTesti.cs` 13 test (0/N, 1/N, tümü doğru, zaman aşımı L1+L2, kilit). `unity-run.sh all`: 19 geçti, 1 atlandı (Explicit ekran görüntüsü).
- T3 tek font: `FontTesti.cs` 10 test (Türkçe glifler, TMP varsayılanı, sahne+prefab taraması: font/italik/min punto 24/harf aralığı, kaynak taraması, WCAG kontrast ≥4.5 Seviye ekranı + Avatar menüsü). `unity-run.sh all`: 29 geçti, 1 atlandı. Yakalamalar: docs/gece/capture/t3_{level,harf,sepet,menu}.png (sabah gözle bak).
- T4 buton düzeni: `ButonDuzeniTesti.cs` 6 test (bitiş ve duraklat X sırası, eylem bağlama/adlar, ev ikonu sprite, kopya builder yok). `unity-run.sh all`: 35 geçti, 1 atlandı. İkon envanteri: docs/gece/ikon_envanteri.md (kontak sayfası docs/gece/capture/t4_ikonlar.png, gitignore'da).
- T5 ayarlar: `AyarlarTesti.cs` 3 test (kalıcılık/yeniden başlatma, eski buton yok + dişli avatarın sağında, kaynak taraması). `unity-run.sh all`: 39 geçti, 1 atlandı. Yakalama: docs/gece/capture/t5_{level,menu}.png (panel AÇIK hali yakalanmadı; sabah dişliye dokunup bak).

## Notlar
- Tam Unity logları: docs/gece/logs/unity-*.log. Özet için `tools/gece/unity-run.sh [compile|edit|all]`.
- Ekran görüntüsü: `tools/gece/unity-capture.sh <sahne> <cikti.png> [bekleme] [GxY]`; durum art_capabilities.md'de.
- Python: `tools/gece/.venv/bin/python` (Pillow, numpy, fonttools). rsvg-convert var.
