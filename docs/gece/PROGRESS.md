# PROGRESS

## Kararlar
- Faz 0: Font ailesi = **Nunito** (OFL, yuvarlak, Türkçe glifleri tam, b/d/p/q ve ı/i net). Static Regular/Bold/ExtraBold `Assets/_Art/Fonts/Nunito-*.ttf`; TMP asset `Assets/Resources/Fonts/OyunFontu.asset` (Nunito Bold). Tüm metinler OyunFontu'na geçecek (T3). Eski SoruFontu (Andika) T3'te OyunFontu'na taşınır.
- Faz 0: Unity testleri `Assets/_Scripts/Editor/Testler/` altında, asmdef'siz (Assembly-CSharp-Editor). "Oyun modu" davranışı EditMode içinde `[UnityTest]` + `EnterPlayMode` ile test edilir.
- Faz 0: Seviye kartı sayısı (LevelEkraniKurucu.ToplamSeviye) = 10, oynanabilir = 2 (Seviye 1 SepetOyunu, Seviye 2 HarfSecmeOyunu). Gezegen sayısı = 10 (8 gezegen + 2 cüce gezegen, T6).
- Faz 0: `ProjectSettings/UnityConnectSettings.asset` editör kaynaklı kirli değişikliği `git stash` içine alındı ("gece-oncesi UnityConnectSettings"); geri gelmesi gerekmez.
- T1: `KorumaTesti.cs` baseline.json'u JsonUtility ile okur. Oynanabilir seviye sayısı, kodda sabit olmadığı için LevelEkraniKurucu.cs içindeki `hedef = "..."` atamalarından regex ile sayılır (en tutucu, oyun kodunu değiştirmez). ToplamSeviye private const olduğundan reflection (GetRawConstantValue) ile okunur.

## Bilinen sorunlar
- (yok)

## Tamamlanan görevler
- T1 koruma testleri: 5 EditMode testi (build sahne listesi, ToplamSeviye=10, oynanabilir=2, baseline dışı yeni sahne yok, build sahneleri dosyada var). `unity-run.sh all` geçti. Bilinçli değişiklikte `python3 tools/gece/baseline.py` ile baseline yenilenmeli.

## Notlar
- Tam Unity logları: docs/gece/logs/unity-*.log. Özet için `tools/gece/unity-run.sh [compile|edit|all]`.
- Ekran görüntüsü: `tools/gece/unity-capture.sh <sahne> <cikti.png> [bekleme] [GxY]`; durum art_capabilities.md'de.
- Python: `tools/gece/.venv/bin/python` (Pillow, numpy, fonttools). rsvg-convert var.
