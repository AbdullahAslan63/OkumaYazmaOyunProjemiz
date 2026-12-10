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

## Bilinen sorunlar
- Bitiş panelindeki tebrik/skor metinlerinin kontrastı otomatik test edilmiyor (arka plan rengi koda gömülü değil); sabah gözle bak.

## Tamamlanan görevler
- T1 koruma testleri: 5 EditMode testi (build sahne listesi, ToplamSeviye=10, oynanabilir=2, baseline dışı yeni sahne yok, build sahneleri dosyada var). `unity-run.sh all` geçti. Bilinçli değişiklikte `python3 tools/gece/baseline.py` ile baseline yenilenmeli.
- T2 yıldız/ilerleme: Hesapla(0)=0; 0 yıldız kayıt yazmaz, sonraki seviye açılmaz; Seviye 2 kartı Seviye 1 tamamlanınca açılır; bitiş panelinde 0 yıldızda Sonraki yok. `IlerlemeTesti.cs` 13 test (0/N, 1/N, tümü doğru, zaman aşımı L1+L2, kilit). `unity-run.sh all`: 19 geçti, 1 atlandı (Explicit ekran görüntüsü).
- T3 tek font: `FontTesti.cs` 10 test (Türkçe glifler, TMP varsayılanı, sahne+prefab taraması: font/italik/min punto 24/harf aralığı, kaynak taraması, WCAG kontrast ≥4.5 Seviye ekranı + Avatar menüsü). `unity-run.sh all`: 29 geçti, 1 atlandı. Yakalamalar: docs/gece/capture/t3_{level,harf,sepet,menu}.png (sabah gözle bak).

## Notlar
- Tam Unity logları: docs/gece/logs/unity-*.log. Özet için `tools/gece/unity-run.sh [compile|edit|all]`.
- Ekran görüntüsü: `tools/gece/unity-capture.sh <sahne> <cikti.png> [bekleme] [GxY]`; durum art_capabilities.md'de.
- Python: `tools/gece/.venv/bin/python` (Pillow, numpy, fonttools). rsvg-convert var.
