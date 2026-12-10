# Arka plan brief'leri (sabah elle üretim için)

Kurallar: `docs/gece/ART_RULES.md`. Gecede görsel üretim aracı yoktu; bu dosya, kendi görsel üretim aracınıza **yapıştırılacak** İngilizce prompt'ları, güvenli alan haritalarını, doğrulanmış gerçekleri ve dosya adlarını içerir. Karakter brief'leri: `karakterler.md`.

## Ortak teknik şartlar (3 arka plan için)
- **Oran/çözünürlük:** 16:9, **1920×1080 px**, PNG, **opak** (alfa gerekmez; şeffaf piksel bırakmayın). Mevcut arka planlar (`arkaplan_adiyaman.png`, `arkaplan_canakkale.png`) 1920×1080, ~3,6 MB. Oyun kamerayı kaplayacak şekilde ölçekler (en-boy korunur, taşan kenar kırpılır): **kenarlardan ~%4 önemsiz bırakın**, önemli ayrıntıyı tam kenara koymayın.
- **Stil referansı:** her üretimde mevcut arka planı **yalnızca stil referansı** olarak yükleyin (`Assets/_Art/Bolum1/Arkaplan/arkaplan_adiyaman.png` veya `Bolum2/Arkaplan/arkaplan_canakkale.png`; özgün kopyalar `docs/gece/orijinaller/_Art/...`). Referans cümlesi (her prompt'ta var): *"Use the attached image ONLY as a style reference (same painterly, semi-realistic children's-game illustration, warm golden-hour palette, soft clean shapes, light outlines). Do NOT copy its composition, objects or landmarks."*
- **Yasaklar (her prompt'ta var):** yazı/tabela/imza/filigran yok; insan yüzü/figürü yok; silah, savaş sahnesi, şiddet yok; çocuk dostu, sakin, sıcak.
- **Okunabilirlik:** oyun öğeleri (balonlar, harfler, sayaçlar) üstte durur → arka plan orta/alt bölgelerde **düşük kontrast, yumuşak, az ayrıntılı** olmalı; ayrıntı/odak noktaları aşağıdaki "serbest bölge"lerde.
- **Bayrak kuralı (ana menü + isteğe bağlı müze avlusu):** Türk bayrağı 3:2 oran, kırmızı #E30A17, beyaz hilal harfi "C" gibi **SAĞA açık**, beş köşeli yıldız hilalin **sağında** (ağzında), bir ucu yukarı. **Gönder (direk) bayrağın SOL kenarında** olmalı; direk bayrağın sağında kalırsa bayrağın arka (ayna) yüzü görünür ve hilal sola bakar → hatalı. Hatalı çıkarsa yeniden üretin (araç ayna düzeltmez).
- **Yerleştirme:** çıktıyı **orijinalle birebir aynı adla** `docs/gece/art/gelen/` altına koyun → `tools/gece/.venv/bin/python tools/gece/art-install.py` (doğrulama, 16:9 ve opaklık kontrolü; değişiklik yapmaz) → sorun yoksa `--apply` → `tools/gece/.venv/bin/python tools/gece/kapak-uret.py --apply` (seviye kapakları). `--zemin` arka planlarda kullanılmaz.

## Gerçekler ve kaynaklar (uydurma yok)
Aşağıdaki maddeler web aramasıyla doğrulandı; **doğrulanamayanlar açıkça belirtildi** ve prompt'a özel ayrıntı olarak konmadı.

**Dörtyol / narenciye (Seviye 1)**
- Dörtyol (Hatay), Hatay'ın narenciye üretim merkezlerindendir; Hatay portakal üretiminin büyük kısmı Dörtyol ve Erzin'de yoğunlaşır, yöreye ait "Dörtyol yerlisi" portakal çeşidi anılır. [dergipark 1366655](https://dergipark.org.tr/en/download/article-file/1366655)
- İlçede yaklaşık 600 bin ton narenciye üretildiği, bunun yaklaşık %70'inin **satsuma mandalina** olduğu belirtilir (Dörtyol Narenciye Üreticileri Birliği başkanı). [dunya.com](https://www.dunya.com/sektorler/tarim/erkenci-mandalina-rusya-pazarinda-haberi-335653)
- Narenciye hasat sezonu Dörtyol'da resmî olarak açılır (bakanın hasat sezonunu açtığı haber); mevsimi "sonbahar" seçmek genel bilgiye dayanır, kaynakta ay belirtilmedi. [istiklal.com.tr](https://www.istiklal.com.tr/ekonomi/bakan-yumakli-dortyolda-narenciye-hasat-sezonunu-acti-852487h)
- **Doğrulanmadı (arama sonucunda doğrudan yok):** Dörtyol'un İskenderun Körfezi kıyısında ve Amanos (Nur) Dağları eteğinde olduğu genel coğrafi bilgidir; kaynaklarla bu aramada teyit edilmedi. Prompt'ta "dağ silüeti, uzakta deniz" **yumuşak ve genel** bırakıldı; yerel bir yer adı/yapı çizilmesi istenmedi.

**İlk Kurşun Müzesi ve Atatürk Evi (Seviye 2)**
- Dörtyol'da Milli Mücadele'nin "ilk kurşunu" 19 Aralık 1918'de atıldı (Karakese Mahallesi, Kara Mehmet / Mehmet Çavuş); bu "ilk kurşun" iddiası için başka kaynaklarda farklı anlatımlar da vardır (tartışmalı) → görselde/yazıda **iddialı ifade kullanılmayacak**, müze yalnızca bir bina olarak çizilir. [istiklal.com.tr](https://www.istiklal.com.tr/kultur-sanat/hatayda-depremde-zarar-goren-ilk-kursun-muzesi-yeniden-ziyarete-acildi-798057h), [Bilkent](https://repository.bilkent.edu.tr/items/8ca0bed8-000f-48e0-b195-77ec30ac2553)
- Müze Dörtyol **Özerli Mahallesi**'ndeki **üç katlı tarihi bir konak**tadır; yapının **1920–1930 arası** yapıldığı tahmin edilir; belediye kamulaştırdı (2005), restore etti ve müze olarak **9 Ocak 2014**'te açtı (ilk müze 1997'de belediye binasında tek odaydı; kaynaklarda küçük tarih tutarsızlıkları var). Yapı için "Anadolu Türk evi"/dönemin ve yörenin mimari özellikleri ifadesi kullanılır. [Dörtyol'a İlk Kurşun Müzesi ve Atatürk Evi (İskenderun Gazetesi)](https://www.iskenderungazetesi.com/dortyola-ilk-kursun-muzesi-ve-ataturk-evi/), [Hatay Yaşam](https://www.hatayyasam.com/ilk-kursun-muzesi-ve-ataturk-evi-dortyolun-kurtulus-yildonumunde-acildi/), [İskenderun Manşet](https://www.iskenderunmanset.com/2019/01/12/dortyol-ilk-kursun-muzesi-ve-ataturk-evi/)
- 2023 depremlerinde hafif hasar gördü (balmumu figürler), onarılıp yeniden açıldı. [istiklal.com.tr](https://www.istiklal.com.tr/kultur-sanat/hatayda-depremde-zarar-goren-ilk-kursun-muzesi-yeniden-ziyarete-acildi-798057h)
- **Doğrulanamadı:** cephe malzemesi (taş/sıva), renk, çatı biçimi, pencere düzeni, bahçe. Kaynaklarda yok → prompt "genel Anadolu Türk evi" der, bu binanın birebir kopyası olduğu **iddia edilmez**. Birebir benzerlik istenirse Dörtyol Belediyesi/Hatay İl Kültür ve Turizm Müdürlüğü fotoğrafları referans olarak yüklenmeli (telif/izin sizde).

**Türk bayrağı ve sınıf (Ana menü)**
- Oran 2:3 (genişlik:uzunluk = 2:3). Hilal ve yıldız ölçüleri (G = bayrak genişliği/yüksekliği): hilalin dış daire çapı 1/2 G, iç daire çapı 2/5 G, iç-dış merkez farkı 1/16 G, yıldızı çevreleyen daire çapı 1/4 G. Bunlar `art-install.py`'deki motif geometrisiyle uyumlu (dış r=1, iç r=0,8, merkez kayması 0,25). [Wikipedia: Flag of Turkey](https://en.wikipedia.org/wiki/Flag_of_Turkey), [FOTW](https://crwflags.com/fotw/flags/tr.html) (ikincil kaynaklar; resmî metin mevzuat.gov.tr'de aranmalı).
- Sınıflarda bayrak, Atatürk portresi/köşesi ve İstiklal Marşı bulunması MEB müfredatındaki yaygın uygulamadır; sınıf yerleşimini sabitleyen tek bir yönerge bulunamadı → yerleşim **genel** tutuldu. [MEB Hayat Bilgisi](https://tymm.meb.gov.tr/hayat-bilgisi-dersi/unite/117), [egitim.net.tr](https://www.egitim.net.tr/amp/soru-cevap/sinifinizdaki-seref-kosesinde-neler-bulunmaktadir-8412h)
- **Karar:** Atatürk portresi çizdirilmez (tanınır yüz üretmek yanlış/saygısız çıkma riski taşır). Duvarda yalnızca ayrıntısız, uzaktan görünen boş bir çerçeve/küçük pano olabilir; gerçek portre sonradan elle eklenebilir.

---

## 1. Ana menü sınıfı → `Assets/_Art/Avatar/Resources/dolap_arkaplan.png`
Şu an: 515×512 (1:1) giyinme odası; ana menü ekranı bunu kamerayı kaplayacak biçimde ölçekler. Yeni dosya **1920×1080 (16:9)** olur (aynı ad; ad "dolap" kalır, taşıma/yeniden adlandırma yasak). **Dikkat:** meta "Sprite Mode Multiple" ve dilim eski boyutta (515×512) → `--apply` sonrası Unity'de dosyayı seçip **Sprite Editor > Slice** ile yeniden dilimleyin (veya Sprite Mode = Single yapın); aksi halde yalnızca sol-alt parça görünür. `art-install.py` bunu uyarı olarak yazar.

**Güvenli alan haritası (1920×1080, piksel; ana menü yakalamalarından ölçüldü: `docs/gece/capture/t5_menu.png`)**

| Bölge | x | y | İçerik | Arka plan kuralı |
|---|---|---|---|---|
| Logo/başlık | 380–1540 | 20–210 | oyun adı (T10'da yeni logo) | gökyüzü/duvar: düz, açık veya orta ton, ayrıntısız |
| Ayarlar dişlisi | 30–170 | 30–150 | sarı kare buton | düz |
| Avatar (sahne karakteri) | 640–1280 | 460–990 | seçilen hayvan (rakun en geniş) | zemin/koridor **boş ve sade**, yüksek kontrast sağlamak için duvar–zemin ayrımı belirgin |
| Sol ok | 440–590 | 680–830 | ok butonu | sade |
| Sağ ok | 1330–1480 | 680–830 | ok butonu | sade |
| BAŞLA | 1410–1890 | 780–950 | büyük sarı buton | sade, koyu/orta ton |
| Çıkış | 1630–1890 | 960–1050 | krem buton | sade |
| **Serbest (odak ayrıntı)** | 0–420 × 220–1000 (sol: sıralar, pano, pencere); 1500–1900 × 150–700 (sağ-arka: **bayrak direği**) | | | burada ayrıntı serbest |

Kompozisyon önerisi: sınıf, öğrenci gözüyle öne bakar; tahta arka duvarda (yumuşak, yazısız, logonun altında orta kısım), sol yanda pencereden ışık, sağ arka köşede zemine oturan **bayrak direği + Türk bayrağı** (gönder solda, bayrak sağa doğru sarkar; ~x 1480–1800, y 170–620), öğretmen masasında küçük masa bayrağı (gönder solda), duvarda çerçeve (ayrıntısız), pano, çocuk boyu sıralar, rengârenk harf/rakam posterleri (okunur yazı yok, soyut şekiller), ahşap parke zemin; ortada avatar için geniş boş zemin.

**Prompt (yapıştırın):**
> Use the attached image ONLY as a style reference (same painterly, semi-realistic children's-game illustration, warm golden-hour palette, soft clean shapes, light outlines). Do NOT copy its composition or objects.
> Create a 16:9 background, 1920×1080, fully opaque, no characters: the interior of a bright, cozy Turkish primary-school classroom seen from the students' point of view, looking at the front of the room. Warm afternoon sunlight comes through a window on the left. Wooden parquet floor with a large empty open area in the center and lower-center (keep it calm, evenly lit, low detail, this is where a game character will stand). Child-sized wooden desks and chairs along the left edge, a corkboard with colorful abstract shapes (no readable text), a large clean green chalkboard centered on the back wall with no writing, soft and slightly blurred. In the back-right corner a tall floor-standing **Turkish flag on a pole**: flag aspect ratio 3:2, red #E30A17, white crescent shaped like the letter C opening to the RIGHT, with a white five-pointed star to the RIGHT of the crescent inside its opening, one star point facing up; the flagpole is at the LEFT edge of the flag and the flag hangs and ripples slightly to the right so the front side is visible, the crescent must NOT be mirrored. A small desk flag on the teacher's desk follows the same orientation (pole at its left). On the wall a plain empty picture frame without any picture detail. Colorful abstract alphabet-block shapes and paper stars as decoration, no readable letters or text. Keep the top-center band (y 20–210) and the bottom-right corner low contrast and calm for UI. Kid-friendly, modest, high contrast between wall and floor, no people, no text, no signature, no watermark.

---

## 2. Seviye 1 – Dörtyol narenciye bahçesi → `Assets/_Art/Bolum1/Arkaplan/arkaplan_adiyaman.png`
Aynı adla **içerik değişir** (dosya adı yanıltıcı kalır; yeniden adlandırma yasak). 1920×1080, mevcut dilim (0,0–1920,1080) aynı → yeniden dilimlemeye gerek yok. Oyun: **Sepet** (balonlar düşer, sepete harfli objeler).

**Güvenli alan haritası (ölçüldü: `docs/gece/capture/t3_sepet.png`)**

| Bölge | x | y | İçerik | Kural |
|---|---|---|---|---|
| Güneş sayacı | 60–310 | 50–290 | sarı güneş | sade gökyüzü |
| "Doğru" sayacı | 350–650 | 20–100 | koyu şerit | sade |
| Duraklat | 1770–1905 | 20–145 | turuncu daire | sade |
| Sıra balonlar (sol) | 20–620 | 270–480 | 3 küçük balon | düşük kontrast |
| **Ana balon (düşen)** | 680–1240 | 0–700 | büyük balon + harf | orta sütun düşük kontrast, ayrıntısız |
| Avatar | 1490–1720 | 680–1020 | sağ alt karakter | sade zemin |
| Obje sırası | 610–1310 | 890–1070 | 4 obje (sepet hizası) | yüksek kontrast ayrımı için zemin **mat, orta ton** |
| **Serbest (odak ayrıntı)** | 0–640 × 480–1000 (sol-alt: ön plan ağaçları, kasalar); 1720–1920 × 150–700 (sağ: ağaç gövdeleri) | | | ayrıntı serbest |

Kompozisyon: gün batımına yakın altın saat; ön planda sıra sıra turuncu portakal ve satsuma mandalina ağaçları (meyveli, koyu yeşil yaprak), ağaç aralarında toprak patika, ahşap meyve kasaları (yazısız), uzakta yumuşak dağ silüeti ve sisli deniz hissi (genel, yer adı yok), gökyüzü sıcak turuncu-mor. Mevcut arka plana benzer sıcak palet; ortası açık ve sakin.

**Prompt:**
> Use the attached image ONLY as a style reference (same painterly, semi-realistic children's-game illustration, warm golden-hour palette, soft clean shapes, light outlines). Do NOT copy its composition, objects or landmarks (no stone heads, no mountains of that picture).
> Create a 16:9 background, 1920×1080, fully opaque: a Mediterranean **citrus orchard** in southern Turkey (Dörtyol, Hatay) at golden hour, in autumn harvest season. Rows of orange and satsuma mandarin trees heavy with bright orange fruit and dark glossy green leaves, a few lemon trees, a dirt path between the rows, empty wooden fruit crates (no text) near the trees at the left foreground, soft hazy mountains and a faint calm sea far in the distance, warm orange-pink-purple sky with a few soft clouds. Composition: the main detail sits in the LEFT-LOWER area and at the RIGHT edge (tree trunks); keep the whole center column, the top-left corner, the top-right corner and the bottom center calm, softly blurred, low contrast and low detail with a mid-tone matte ground, because game balloons, letters and counters will be drawn there. No people, no animals, no buildings with text, no signs, no text, no signature, no watermark. Child-friendly, clean, high readability.

---

## 3. Seviye 2 – İlk Kurşun Müzesi → `Assets/_Art/Bolum2/Arkaplan/arkaplan_canakkale.png`
Aynı adla içerik değişir; 1920×1080, dilim aynı. Oyun: **Harf Seçme** (4 büyük balon yatay sıralı).

**Güvenli alan haritası (ölçüldü: `docs/gece/capture/t3_harf.png`)**

| Bölge | x | y | İçerik | Kural |
|---|---|---|---|---|
| Güneş sayacı / "Doğru" | 60–640 | 20–290 | sayaçlar | sade gökyüzü |
| Soru başlığı + harf | 670–1250 | 50–280 | "Hangisinin baş harfi" + büyük harf (koyu lacivert, kontürlü) | **açık, düz gökyüzü** (kontrast için) |
| Duraklat | 1770–1905 | 20–145 | mavi daire | sade |
| **4 balon bandı** | 100–1830 | 360–890 | merkezleri x≈270, 730, 1190, 1650; her biri ~320 px | tüm bant **düşük kontrast, yumuşak, orta ton**; ayrıntı yok |
| Avatar | 1490–1720 | 680–1020 | sağ alt | sade |
| **Serbest** | 0–1920 × 0–340 dış kenarlar (yan gökyüzü/çatı ucu); 0–1920 × 890–1080 (alt: ön plan bitki/yol) | | | ayrıntı serbest |

Kompozisyon: yatay bir sahne; müze binası orta mesafede, **balon bandının arkasında hafif odak dışı** (derinlik bulanıklığı), çatı çizgisi y≈250–340'ta görünür; ön planda taş döşeli avlu/patika, narenciye ağaçları ve çiçek tarhları (Dörtyol bağlantısı), isteğe bağlı bahçede gönder solda Türk bayrağı (yukarıdaki yön kuralı). Palet mevcut Çanakkale arka planı gibi sıcak gün batımı.

**Prompt:**
> Use the attached image ONLY as a style reference (same painterly, semi-realistic children's-game illustration, warm golden-hour palette, soft clean shapes, light outlines). Do NOT copy its composition, ruins, Trojan horse or landmarks.
> Create a 16:9 background, 1920×1080, fully opaque: a small **historic three-storey Anatolian Turkish-style townhouse (konak) from the 1920s, now a small museum**, in a quiet southern-Turkish town garden at golden hour. Generic late-Ottoman / early-Republic Anatolian Turkish house features: symmetrical front, tall wooden-framed windows with plain shutters, a hipped roof with terracotta tiles, a modest wooden entrance door with two steps, a small paved courtyard with a low garden wall and a few orange and mandarin trees and flower beds. Do not claim an exact real building; keep the architecture plain and generic, no signboard, no readable text. Optionally a Turkish flag on a pole in the garden: ratio 3:2, red #E30A17, white crescent like the letter C opening to the RIGHT, white five-pointed star to the RIGHT of the crescent, pole at the LEFT edge of the flag so the front side shows, not mirrored. Composition: the house is in the middle distance, slightly out of focus and softly desaturated (depth of field), centered-left and spanning the middle band; the horizontal middle band of the picture (about y 360–890) must stay calm, mid-tone and low in detail with no strong edges, because four large game balloons and letters will cover it; the top-center must be clear soft sky; most detailed foliage and cobblestones in the lower foreground strip (y 890–1080) and the outer top corners. Warm orange-pink-blue sunset sky. No people, no weapons, no soldiers, no battle scenes, no animals, no text, no signature, no watermark. Child-friendly and peaceful.

---

## Kapakları yeniden üretme (arka planlar gelince tek komut)
Seviye kartlarında kapak görselleri artık kullanılmıyor (T6), ama dosyalar duruyor. Şablon: kaynak görsel + sağ üst koyu mor-gri panel ("SEVİYE N" beyaz, konu sarı; Nunito, WCAG ≥ 4,5:1).

```
# 1) (isteğe bağlı) oyun ekran görüntüsü: Unity editörü kapalıyken
tools/gece/unity-capture.sh SepetOyunu docs/gece/art/ekran/seviye1.png 3
tools/gece/unity-capture.sh HarfSecmeOyunu docs/gece/art/ekran/seviye2.png 3
# 2) önizleme (Assets'e yazmaz): docs/gece/RAPOR/kapaklar/
tools/gece/.venv/bin/python tools/gece/kapak-uret.py
# 3) beğendiyseniz Assets/_Art/Leveller/seviyeN_kapak.png üzerine yaz (orijinal yedeği alınır, .meta'ya dokunulmaz)
tools/gece/.venv/bin/python tools/gece/kapak-uret.py --apply
```
Ekran görüntüsü yoksa kaynak olarak (yeni) arka plan kullanılır. Konu adı varsayılanı mevcut kapaklardaki gibi "Sesli Harfler"; değiştirmek için `--konu "1=Sepet"`. Kaynak 16:9 değilse hata verir.
