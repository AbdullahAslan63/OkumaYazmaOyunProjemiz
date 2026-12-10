# İkon envanteri (T4)

Ölçüm: Pillow (alfa > 40 sayılan piksel), import ayarı `.meta`'dan. Görsel: `docs/gece/capture/t4_ikonlar.png` (kontak sayfası), `docs/gece/capture/t4_ev_ikonu.png` (yeni kodla çizilen ev). Tümü PPU 100, mipmap kapalı, filtre Bilinear.

## A. Dosya ikonları

| Dosya | Boyut | Alfa | Stil / renk | Nerede |
|---|---|---|---|---|
| `_Art/Bolum1/UI/Tekrar_Dene_Turuncu.png` (= Bolum2 kopyası) | 512² | var | parlak çizgi film, turuncu **daire**, krem **geri-dön (undo) oku**, beyaz dış hat | Sepet: bitiş + duraklat. HarfSecme: bitiş |
| `_Art/Bolum2/UI/Tekrar_Dene_Mavi.png` (= `Resources/UI` kopyası) | 512² | var | parlak çizgi film, mavi **yuvarlak kare**, krem **döngü (refresh) oku** | HarfSecme: yalnızca duraklat |
| `_Art/Avatar/UI/ui_icon_sag_ok.png` | 512² (içerik 483×380, ortalanmamış) | var | parlak turuncu-sarı kontur, krem **sağ ok**, kıvılcım detayı | Bitiş "Sonraki Seviye" (64 px ikon, turuncu daire üstünde) |
| `volume-on.png` / `volume-off.png` (Assets kökü) | 192² | var | **düz siyah ince çizgi**, parlak stile uymuyor | Seviye ekranı ses butonu (T5'te kalkacak) |
| `_Art/Leveller/kilit_sari.png` | 492×512 | var | parlak sarı asma kilit | Seviye ekranı kilit |
| `_Art/Leveller/kilit_sari2.png` | 1024² | **yok (opak)** | kart zemini görünümlü, kullanılmıyor | — |
| `_Art/Bolum2/UI/Dogru_Yildiz.png` (= `Resources/UI` kopyası) | 512² | var | yüzlü sarı yıldız, kıvılcımlı | Bitiş yıldızları |
| `_Art/Bolum1/UI/yıldız.jpeg` | 512² | **yok (opak)** | siyah zeminli güneş çizimi (ad "yıldız" ama içerik güneş) | kullanılmıyor görünüyor |
| `_Art/Bolum1/UI/güneş.jpeg`, `ışın.jpeg` | 320², 64×128 | **yok** | siyah zemin, kodda zemin silinerek kullanılıyor | Güneş sayacı |
| `Bolum1/UI` ve `Bolum2/UI` `correct_check.png`, `wrong_x.png` | 512² | var | parlak yeşil tik / kırmızı çarpı, beyaz dış hat; iki klasörde birebir aynı | Doğru/yanlış geri bildirimi |
| `_Art/Avatar/UI/ui_buton_devam_et.png`, `ui_buton_renk_secili.png` | 512² | var | yeşil "ONAYLA" pili (içerik ince şerit 482×173), mavi-altın çerçeve | Avatar ekranı |

## B. Kodla çizilen ikonlar (dosyası yok)

| İkon | Yer | Durum |
|---|---|---|
| Duraklat (iki beyaz dikey çubuk, renkli daire) | `DuraklatmaMenusu.Cubuk` | düz beyaz, parlak stile uymuyor |
| Devam (beyaz üçgen) | `DuraklatmaMenusu.UcgenSpriteAl` | düz beyaz; bitişte aynı rol için parlak ok PNG kullanılıyor |
| Ana Menü (beyaz ev) | `SonucButonSatiri.EvSpriteAl` | **T4'te eklendi** (aşağı bak), düz beyaz |

## C. Tutarsızlıklar

1. **Yeniden başla ikonu iki ayrı tasarım**: turuncu daire + geri-dön oku ile mavi yuvarlak kare + döngü oku. HarfSecme sahnesinde bitiş turuncu, duraklat mavi (aynı sahnede iki farklı "yeniden başla"). Biçim (daire/kare), ok metaforu ve renk farklı.
2. **Stil karışımı**: yeniden başla / ok / kilit / yıldız / tik / çarpı parlak çizgi film; ses ikonları düz siyah ince çizgi; duraklat, devam, ev düz beyaz kodla çizim.
3. **Aynı rol, farklı ikon**: "ilerle" bitişte parlak sağ ok PNG, duraklatmada beyaz üçgen.
4. **Renk**: yan butonlar turuncu daire (bitiş) / sahneye göre mavi ya da turuncu daire (duraklat, `renk` parametresi); ses ikonları siyah.
5. **Boyut**: bitiş yan buton 110, orta 140; duraklat menüsü 160 (üçü eşit); sağ üst duraklat 110. Bitişte orta buton vurgulu, duraklatmada vurgu yok. Dosya boyutları 512² / 192² / 492×512 karışık; `ui_icon_sag_ok` içeriği ortalı değil, `kilit_sari` 492 genişlikte.
6. **Çizgi kalınlığı**: siyah ses ikonu ince çizgi, diğerleri kalın beyaz dış hatlı.
7. **Yinelenen dosyalar**: `Resources/UI` ve `Bolum2/UI` ile `Bolum1/UI`/`Bolum2/UI` içinde birebir aynı PNG'ler (taşıma/silme yasak, yalnız bilgi).
8. **Ölü glif (düzeltildi)**: Ana Menü butonları `⌂` metin glifiyle çiziliyordu; OyunFontu'nda (Nunito) bu glif yok, T3'ten sonra buton boş/kare görünürdü. Artık sprite (`EvSpriteAl`). `›` yedeği yalnız sağ ok PNG'si yüklenemezse devreye girer (glif Nunito'da var).
9. **Opak görseller**: `yıldız.jpeg`, `güneş.jpeg`, `ışın.jpeg`, `kilit_sari2.png` alfa kanalsız (siyah/krem zemin).

## D. T11'e öneri

Tutarsızlık var (madde 1–3): yeniden başla, devam/sonraki, ev, ayarlar, ses açık/kapalı, kapat, yıldız dolu/boş, kilit tek stilde çizilmeli. Dosya adı ve boyutlar korunmalı; `Tekrar_Dene_Mavi` ve `Turuncu` aynı biçime getirilmeli. Ev ve duraklat/devam kodla çizilen sprite'lar PNG'ye taşınabilir ancak yeni dosya adıyla (kurucular şu an prosedürel kullanıyor).

## E. T11 kararı (uygulandı)

Araç: `tools/gece/ikon-uret.py` (Pillow ton kaydırma + SVG→rsvg-convert). Test: `IkonSetiTesti.cs` (5 test). Önizleme: `docs/gece/capture/t11_onizleme.png`. Orijinaller `docs/gece/orijinaller/` altında duruyor (T7).

**Değiştirildi (aynı ad, aynı boyut, .meta'ya dokunulmadı):**
- `Tekrar_Dene_Mavi.png` (Bolum2/UI + Resources/UI kopyası): Turuncu ikonun tonu maviye kaydırıldı; böylece biçim (daire), ok metaforu (geri-dön) ve dış çizgi Turuncu ile birebir aynı, yalnızca renk farklı (madde C1 çözüldü). SVG ile sıfırdan çizmek mevcut parlak çizgi film kalitesinin altında kalacağı için bilinçli olarak türetildi.
- `volume-on.png` / `volume-off.png` (192²): düz siyah ince çizgi yerine krem dolgu + koyu kahve dış çizgi (referans ok/yeniden başla ikonlarının dili); kapalıda kırmızı çarpı. Sarı düğme üstünde okunur (madde C2, C6 çözüldü).

**Dokunulmadı (neden):** `Tekrar_Dene_Turuncu` (referans), `ui_icon_sag_ok`, `kilit_sari`, `Dogru_Yildiz`, `correct_check`, `wrong_x`: hepsi aynı parlak çizgi film stilinde, tutarlı; yeniden çizim kaliteyi düşürürdü. Kodla çizilen ev, dişli, duraklat, devam: düz krem/beyaz glif, renkli düğme üstünde; dosyaları yok, yeni dosya + kod değişikliği (kurucular) görsel doğrulama olmadan risk (T4/T5 testleri bu sprite'lara bağlı) → bırakıldı. Boş yıldız ve kapat ikonu: kodda yok (boş yıldız `Dogru_Yildiz` gri tonlanarak gösteriliyor), eklenmedi.
**Açık kalan (sabah gözle):** sağ ok/kilit ile yeni ses ikonu yan yana duruşu; ev/dişli/duraklat düz glifleri parlak ikonlara göre sade kalıyor (madde C3 kısmen açık: bitişte ok PNG, duraklatmada beyaz üçgen).
