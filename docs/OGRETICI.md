# Öğretici (tutorial) sistemi

Her mini oyun açılışında, **sesli soru istemi bittikten sonra ve süre (güneş sayacı) başlamadan önce** büyük bir el imleci doğru hareketi gösterir. Çocuklar okuyamadığı için metin yoktur; yalnızca hareket vardır.

## Akış
```
Sahne açılır → "Hangisinin baş harfi" sesi → ilk harf + seçenekler gelir (süre 60'ta bekler)
   → OgreticiYoneticisi.Oynat(...)   ← el animasyonu
   → GunesSayac.Baslat()             ← süre başlar
```
- **Atlatma:** herhangi bir dokunuş / fare tıklaması öğreticiyi kapatır ve süre hemen başlar.
- **Otomatik bitiş:** adım listesi en fazla `tekrarSayisi` (3) kez oynar; çocuk hiç dokunmasa da süre başlar.
- **Tekrar:** "Yeniden Başla" ile öğretici tekrarlanmaz; yalnızca sahne açılışında bir kez oynar (her mini oyun yöneticisinde `ogreticiGosterildi` bayrağı).
- Öğretici sırasında oyun girdisi kilitlidir (Seviye 1: `islemKilitli`, Seviye 2: balonlar `TiklamayiAyarla(false)`).
- Zamanlama `Time.unscaledDeltaTime` ile yapılır; `timeScale` değişse de akar.

## Mevcut öğreticiler
| Seviye | Adım | Davranış | Bağlandığı yer |
|---|---|---|---|
| 1 Sepet | `OgreticiAdimi.Surukle(doğruObje, balon)` | El doğru objenin üstüne iner (basma), balona kayar, bırakır; bırakma yerinde halka | `SepetOyunYoneticisi.OyunBaslat` + `OgreticiAdimiHazirla` |
| 2 Harf Seçme | `OgreticiAdimi.Dokun(doğruBalon)` | El doğru balona iki kez ileri-geri yaklaşıp dokunur; dokunmada halka | `HarfSecmeYoneticisi.SecenekleriYerlestir` (`SecenekBalonu.DogruSecenekMi`) |

## Parçalar (`Assets/_Scripts/Ortak/`)
- `OgreticiAdimi` (struct + `OgreticiAdimTuru`): veri. Konumlar **ekran pikselidir**.
- `OgreticiYoneticisi`: oyun canvas'ının altında durur, `GarantiEt()` yoksa kurar. Sahneye elle `Ogretici` nesnesi (RectTransform + bileşen + `el` / `elGorseli` / `dokunmaHalkasi` bağlı) konursa o kullanılır; kod yalnızca eksikleri doldurur (projenin genel deseni).
- `EkranNoktasi(GameObject)`: dünya uzayı (SpriteRenderer sınırı merkezi) ve UI (RectTransform merkezi) nesneyi ekran noktasına çevirir.
- Görsel: `Assets/_Art/Ortak/Resources/Ogretici/el_imleci.png` (kaynak SVG: `tools/gece/el_imleci.svg`; yeniden üretmek için `rsvg-convert -w 256 -h 256 tools/gece/el_imleci.svg -o Assets/_Art/Ortak/Resources/Ogretici/el_imleci.png`; parmak ucu sprite'ın (0.445, 0.93) noktasıdır). Import ayarı `Editor/OgreticiDokuAyari` ile verilir.

## Yeni seviye için öğretici planlama
1. Mini oyun yöneticisinin açılış coroutine'inde, **ilk tur görünür olduktan sonra, süre başlamadan önce** şunu ekleyin:
   ```csharp
   if (!ogreticiGosterildi)
   {
       ogreticiGosterildi = true;
       yield return OgreticiYoneticisi.GarantiEt().Oynat(
           OgreticiAdimi.Surukle(OgreticiYoneticisi.EkranNoktasi(a), OgreticiYoneticisi.EkranNoktasi(b)));
   }
   ```
2. Girdiyi öğretici boyunca kilitleyin (butonları `interactable=false` ya da yöneticideki kilit bayrağı).
3. Birden çok adım verilebilir: `Oynat(adim1, adim2)` sırayla oynar, liste `tekrarSayisi` kez tekrarlanır.
4. Yeni bir hareket türü gerekirse (ör. "çiz", "basılı tut", "eşleştir"): `OgreticiAdimTuru`'na değer ekleyin, `OgreticiYoneticisi.Oynat` içindeki seçime yeni bir `...Animasyonu()` coroutine'i bağlayın. Dört yardımcı hazırdır: `Ac`, `Kapat`, `Kay`, `Boyutla`.
5. Planlanan: Bölüm 2 (AN-ET-İL hece) için "iki kartı eşleştir" = `Surukle` + `Surukle`; harf çizme seviyesi için `Ciz` (el harfin çizgisini izler).

## Kararlar / varsayımlar
- Her sahne açılışında gösterilir, "Yeniden Başla"da gösterilmez (çocuğu yormamak için). Kalıcı "bir kez gör" PlayerPrefs bayrağı **eklenmedi**: her oturumda yeni çocuk olabilir (tahta kullanımı).
- El sprite'ı Resources altında tutulur (`GorselKatalogu` yerine): oyuncu derlemesinde de yüklenir.
- Metin ve ses eklenmedi; erişilebilirlik için hareket + halka yeterli. İleride "dokun" sesi istenirse `SesYoneticisi.TiklamaSesiCal` kullanılabilir.
