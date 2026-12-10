# SANAT KURALLARI (ART_RULES)

Higgsfield / raster üretim aracı YOK. Görseller yalnızca (a) kodla/SVG ile (rsvg-convert, Pillow) üretilir ya da (b) kullanıcının sabah elle üreteceği brief'lerle tarif edilir.

## Kurallar
- Üsturuplu ve şık; mini etek, crop, dar/ten gösteren kesim yok; her karakterde kolları ve bacakları örten günlük/yöresel kıyafet.
- Her karakterde en az bir Türk bayrağı detayı: ay-yıldız motifi veya kırmızı-beyaz bayrak detayı; şapka, yaka, yelek, aksesuar gibi ÜST bölgelerde; ayakkabı ve alt giyimde ASLA.
- Bayrak doğru ve saygılı: hilal "C" gibi SAĞA açık, yıldız hilalin SAĞINDA, kırmızı #E30A17 civarı, beyaz. Üretimde yön hatalıysa motif kodla (Pillow, doğru geometri) yerleştirilir.
- Tavşan: kulak uzunluğu mevcudun ~yarısı, boy ~%20-25 uzun; smokin/fötr yok. Kuş: baş örtüsü yok; yöresel/günlük kıyafet. Rakun: mevcut gömlek+ceket+pantolon korunur, ay-yıldız işlemeli bere eklenir. Kedi (varsa) aynı kurallar.
- Stil mevcut oyun görselleriyle aynı; şeffaf arka plan (alfa kanalı doğrula); yazı/imza/filigran yok; ekstra uzuv/bozuk el yok.
- Asset'leri taşıma/silme/yeniden adlandırma; yalnızca aynı dosya adının içeriğini değiştir veya yeni dosya ekle. .meta'ya dokunma.
- Okunabilirlik: okuma güçlüğü olabilecek çocuklar için sade, yüksek kontrast, b/d/p/q ve ı/i ayrışabilir.

## Doğrulama kontrol listesi (her görsel iş sonunda)
1. Boyut ve en-boy oranı orijinalle aynı mı? (PIL ile ölç)
2. Alfa kanalı var mı, köşe pikselleri şeffaf mı?
3. Dosya adı orijinalle birebir aynı mı?
4. Ay-yıldız yönü doğru mu (hilal sağa açık, yıldız sağda)? Konum üst bölgede mi?
5. Kıyafet kuralları (örtülü kol/bacak, teşhirci yok) sağlandı mı?
6. Görsel doğrulama varsa PNG'yi Read ile bak; yoksa görevi "sabah incelemesi gerekli" işaretle (bkz. art_capabilities.md).
7. Üretimi `docs/gece/art_log.md`'ye yaz (araç, komut, çıktı yolu).
