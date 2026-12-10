# Gece çalışması raporu

Son doğrulama: `tools/gece/unity-run.sh all` → derleme temiz, EditMode 63 toplam, 62 geçti, 0 kaldı, 1 atlandı (Explicit ekran görüntüsü testi). T1 koruma testi (5 test) dahil geçti.

## Görev durumu
| Görev | Durum | Özet |
|---|---|---|
| T1 | bitti | Koruma testleri (`KorumaTesti`, baseline.json) |
| T2 | bitti | Yıldız/ilerleme hatası: 0 doğru = 0 yıldız, Seviye 2 kilidi |
| T3 | bitti | Tek font: Nunito (`OyunFontu`), kontur ve kontrast testleri |
| T4 | bitti | Buton sırası Ana Menü \| Yeniden Başla \| Devam/Sonraki, ortak `SonucButonSatiri` |
| T5 | bitti | Ayarlar: dişli + müzik paneli (`AyarlarMenusu`) |
| T6 | bitti | Uzay temalı seviye seçimi (10 gezegen, açılış animasyonu, sürükle-yakala) |
| T7 | bitti | Sanat envanteri (`sanat_envanteri.md`, orijinaller `docs/gece/orijinaller/`) |
| T8 | bitti | Karakter brief'leri + `art-install.py` (görsel üretilmedi, brief hazır) |
| T9 | bitti | Arka plan brief'leri + kapak şablonu (görsel üretilmedi, brief hazır) |
| T10 | bitti | Logo: amblem + yaylı, gradyanlı başlık |
| T11 | bitti | İkon seti (Mavi yeniden başla, ses ikonları) |
| T12 | bitti | Uzay görselleri (gezegen/güneş/halka/yıldız alanı PNG) |
| T13 | bitti | Entegrasyon: bu rapor, ARCHITECTURE.md, tam test |

## Önemli kararlar
Ayrıntı ve gerekçeler `docs/gece/PROGRESS.md` "Kararlar" bölümünde. Özet:
- 0 doğru artık 0 yıldız (GAME_DESIGN güncellendi); Seviye 2, Seviye 1'de ≥1 yıldız olmadan kilitli. Eski kayıtlara dokunulmadı.
- Font Nunito; `SoruFontu.asset` silinmedi (asset silme yasağı), kullanılmıyor.
- 10 gezegen = Merkür, Venüs, Dünya, Mars, Ceres, Jüpiter, Satürn, Uranüs, Neptün, Plüton. Yalnız 1 ve 2 oynanabilir.
- Yeni AI görseli (karakter, arka plan) ÜRETİLMEDİ; yalnız brief ve yerleştirme araçları var. Uzay, logo ve ikon görselleri kodla/Python ile üretildi.
- Ana menü arka planı yeni 16:9 dosya gelirse Unity'de elle yeniden dilimlenmeli (araç uyarır).

## Sabah gözle kontrol edilecekler
Ekran yakalama (X ekranı) her görev için mümkün olmadı; aşağıdakiler testle doğrulandı ama gözle görülmedi:
1. Ana menü: logonun yerleşimi, yay ve gradyan, dişli ile çakışma, başlığın altındaki karakterle örtüşme (T10).
2. Seviye ekranı: açılış animasyonunun akıcılığı (aşamalar gerçek zamanda 1.5/1.5/1/1.5 sn), Satürn/Jüpiter/Neptün'ü kaydırarak gör (yakalamada yalnız ilk 3 gezegen var) (T6, T12).
3. Yıldız alanı bulutsusu fazla belirginse `tools/gece/uzay-uret.py` içinde `a = np.clip(morlar * 0.16 + maviler * 0.10` katsayılarını düşür (T12).
4. Ayarlar paneli AÇIK hali (dişliye dokun) ve yeni krem+kahve ses ikonları (T5, T11).
5. HarfSecme duraklatma menüsündeki mavi Yeniden Başla ikonu (T11).
6. Bitiş panelindeki tebrik/skor metin kontrastı (otomatik test yok) (T3).
7. Avatar aksesuar oturuşu (tavşan/rakun) yeni görünümler gelirse (T8).
8. Kapak şablonu önizlemeleri: `docs/gece/RAPOR/kapaklar/` (T9).
9. Android: yatay açılış cihazda kontrol edilmeli (ARCHITECTURE "Known issues").

## Bilinen sorunlar
- `Assets/Resources/Fonts/OyunFontu.asset` Unity her çalışmada yeniden yazar (dinamik atlas); commit'lenmedi, `git restore` ile atılabilir. `ProjectSettings/TimeManager.asset` ve `.wav` "modified" satırları editör/sandbox kalıntısıdır, commit'lenmedi.
- `_Recovery/0.unity` (Unity otomatik yedeği) dokunulmadı.
- Eski `UnityEngine.UI.Text` yedekleri (SecimVurgusu ✓, TextEkle) TMP değil; dokunulmadı.
- Kodla çizilen ev/dişli/duraklat/devam ikonlarının dosyası yok (T11'de bilerek bırakıldı).
- `SesAcKapaButonu.cs` ve `SoruFontu.asset` artık ana yolda değil/kullanılmıyor ama silinmedi.

## Nasıl devam edilir
- Test: `tools/gece/unity-run.sh all` (editör kapalıyken).
- Bilinçli sahne/seviye değişikliğinde `python3 tools/gece/baseline.py`.
- Yeni AI görselleri: `docs/gece/art/brief/` içindeki prompt'lar, sonra `tools/gece/art-install.py` (önce doğrulama, sonra `--apply`).
- Belgeler: `docs/ARCHITECTURE.md` güncellendi (testler, yeni bileşenler, araçlar).
