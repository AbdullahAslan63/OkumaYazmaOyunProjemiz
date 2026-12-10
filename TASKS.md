# TASKS (gece çalışması)
Sıra önemlidir. Etiket yoksa model sonnet. `[ ]` yapılacak, `[x]` bitti, `[!]` bloke. Ortak kurallar: tools/gece/ITERATION_PROMPT.md, docs/gece/ART_RULES.md.
YAPILMAYACAK: yeni seviye, soru içeriği, ses/müzik dosyaları, oyun akışı (karakter seç → seviye seç → açılış sahnesi).

- [x] T1 [model: sonnet] Koruma testleri
  Kabul: EditMode testi docs/gece/baseline.json ile karşılaştırır: build sahne listesi, LevelEkraniKurucu.ToplamSeviye (10), oynanabilir seviye sayısı (2), Build'de olmayan yeni sahne yok. Tüm sonraki commit'lerde `unity-run.sh all` geçmeli.

- [x] T2 [model: opus] Yıldız/ilerleme hatası
  Kök neden: YildizHesaplayici.Hesapla(0) = 1 yıldız dönüyor (zaman aşımı, atlanan, yanlış sorular dahil). Kural (docs/GAME_DESIGN.md'de farklısı yoksa): 0 doğru = 0 yıldız, seviye tamamlanmış sayılmaz, sonraki seviye açılmaz; sonuç ekranında "Sonraki" yok/pasif, "Yeniden başla" öne çıkar. Mevcut kayıtları silme. Seviye kilit/ilerleme mantığındaki benzer hataları tara ve düzelt (SepetOyunYoneticisi, HarfSecmeYoneticisi, SeviyeIlerleme, LevelEkraniKurucu).
  Kabul: regresyon testleri (0/N, 1/N, tüm doğru, zaman aşımı, kilit açılma).

- [x] T3 [model: sonnet] Tek font ailesi
  Tüm TMP metinleri Assets/Resources/Fonts/OyunFontu.asset'e geçsin (Kurucu scriptler + sahneler + prefab'lar; SoruFontu dahil). Okunabilirlik: kontrast >= 4.5:1 (karmaşık arka planda dış çizgi/gölge), minimum punto, harf aralığı, italik/dar font yok.
  Kabul: sahne ve prefab'ları tarayan EditMode testi (yanlış font = hata), Türkçe glif testi (ı İ ş Ş ğ Ğ ç Ç ö Ö ü Ü).

- [x] T4 [model: sonnet] Buton düzeni + ikon denetimi
  Sonuç/duraklat/seviye sonu panellerinde soldan sağa: Ana Menü | Yeniden Başla | Devam/Sonraki Seviye; tek paylaşılan bileşen. Mevcut ikon setini listele, tutarsızlıkları (stil, çizgi, boyut, renk) docs/gece/ikon_envanteri.md'ye yaz.
  Kabul: layout testi (X sırası) ve ikon envanteri.

- [x] T5 [model: sonnet] Ayarlar
  Sol alttaki müzik butonu kaldırılsın; avatarın sağında ayarlar ikonu, tıklayınca açılan menüde müzik aç/kapa (kalıcı, PlayerPrefs). Avatarın göründüğü her ekranda tutarlı. Sadece müzik; yeni özellik yok.
  Kabul: durum kalıcılığı testi, eski buton kalmadı.

- [x] T6 [model: opus] Uzay temalı seviye seçimi
  Kodla üretilen geçici gezegenler (gradyanlı daire sprite, Satürn halkası, ortada güneş). Sıra güneşe yakınlığa göre: seviye 1 en yakın. Gezegen sayısı = 10 (ToplamSeviye; 8 gezegen + 2 cüce, kararı PROGRESS'e yaz). Animasyon: (A) yörüngede dönüş ~1.5 sn → (B) düz sıraya dağılma ~1.5 sn → (C) en uzak gezegene zum ~1 sn → (D) hızlı kayarak ilk gezegene dönüş ~1.5 sn → (E) etkileşimli: yatay sürükleme + yakalama. Dokunuşla animasyon atlanır (doğrudan E). Kartlarda "SEVİYE N", konu adı, yıldız, kilit durumu; gezegene dokunmak seviyeyi açar. "Level" değil "Seviye"; sesli buton yok; yeni paket yok; mobil için hafif (parçacık sistemi yok, sprite/shader), unscaled time. Arka plan: 2-3 katmanlı hafif paralaks yıldız alanı.
  Kabul: animasyon durum makinesi testi, gezegen/seviye eşleşme testi, E durumunda tıklama testi.

- [x] T7 [model: sonnet] Sanat envanteri
  Tüm karakter varyantları, arka plan ve ikon dosyaları, boyutları, import ayarları (PPU, pivot, slice) → docs/gece/sanat_envanteri.md. Orijinalleri docs/gece/orijinaller/ altına kopyala (Assets dışında, aynı alt klasör yapısı).

- [x] T8 [model: sonnet] Karakter brief'leri + yerleştirme aracı
  a) docs/gece/art/brief/karakterler.md: her karakter ve her varyant için ART_RULES'a uygun, İngilizce, yapıştırılabilir düzenleme prompt'u ("aynı poz, aynı stil, aynı yüz; yalnızca kıyafet değişsin: ..."), hangi dosya referans yüklenecek, çıktı hangi adla kaydedilecek. Her karakter için kıyafet önerisi + gerekçe.
  b) tools/gece/art-install.py: docs/gece/art/gelen/ altındaki PNG'leri (orijinalle AYNI ad) doğrula: alfa var mı (yoksa beyaz/yeşil zemin anahtarlama seçeneği), boyut/en-boy uyumu. `--apply` ile Assets'teki aynı dosyanın üzerine yaz (.meta'ya dokunma; boyut farklıysa uyarı + import ayarı önerisi), önce/sonra kontak sayfası docs/gece/RAPOR/karakterler.png üret. Ayrıca doğru geometriyle ay-yıldız PNG'si üretip koordinata yerleştiren fonksiyon (hilal sağa açık, yıldız sağda).
  c) Aracı sahte test görselleriyle test et.

- [x] T9 [model: sonnet] Arka plan brief'leri
  Ana menü sınıfı (Türk bayrağı detaylı, gerçek sınıf havası), Seviye 1 Dörtyol narenciye bahçesi, Seviye 2 İlk Kurşun Müzesi (WebSearch ile doğrulanabilir mimari özellikleri topla, uydurma; kaynak linkleri brief'e). Her biri için: oran/çözünürlük (mevcut arka planlardan), UI güvenli alan haritası, mevcut arka planı stil referansı olarak kullanma talimatı, İngilizce hazır prompt. Yerleştirme aracı arka planları da desteklesin. Seviye kapaklarını şablonla (ekran görüntüsü + koyu mor-gri panel "SEVİYE N" + konu) yeniden üretecek script yaz (arka planlar gelince tek komut).

- [ ] T10 [model: sonnet] Logo
  Metin "Okuma Yazma Oyunu" TMP ile (OyunFontu, gradyan/dış çizgi/gölge, hafif yay) ana menüde kurulsun; yanına SVG ile kodla çizilmiş sade düz amblem (açık kitap + kalem + küçük ay-yıldız) rsvg-convert ile PNG'ye çevrilip ana menüye yerleştirilsin. Oyun adını DEĞİŞTİRME. Yeni PNG'yi GorselKatalogu güncelleyicisinin taradığı bir klasöre koy.

- [ ] T11 [model: sonnet] İkon seti
  T4 envanterine göre tutarsızsa tek stilde SVG çiz (ev, yeniden başla, sonraki, ayarlar, ses açık/kapalı, kapat, yıldız dolu/boş, kilit), PNG'ye çevir, mevcut ikonlarla AYNI dosya adı ve boyutta yerleştir. Tutarlıysa dokunma, nedenini yaz.

- [ ] T12 [model: sonnet] Uzay görselleri
  T6'daki geçici gezegenleri SVG/Pillow ile üretilmiş stilize sprite'larla değiştir (bantlı Jüpiter, halkalı Satürn, kraterli Merkür/Mars, güneş parlaması) ve hafif yıldız alanı dokusu üret. Başarısızsa geçici olanlar kalsın.

- [ ] T13 [model: sonnet] Entegrasyon
  Tüm testler, derleme, T1 koruma testi; PROGRESS ve docs/gece/RAPOR.md (görev durumu, kararlar, sabah gözle kontrol edilecekler, bilinen sorunlar). docs/ARCHITECTURE.md'yi güncelle.
