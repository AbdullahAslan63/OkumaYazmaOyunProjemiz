# Sanat/görsel yetenekler (gece çalışması)

## Üretim araçları (var)
- `rsvg-convert` 2.63 (SVG → PNG). Vektörü kodla çiz, PNG'ye çevir.
- Python venv: `tools/gece/.venv/bin/python` → Pillow 13, numpy 2.5, fontTools 4.69 (raster/gradyan/gölge/kontak sayfası, font işleme).
- Metin: Nunito (OFL) `Assets/_Art/Fonts/`, TMP asset `Assets/Resources/Fonts/OyunFontu.asset`.
- Ağ yok (WebSearch yalnızca T9). Görsel üreten model/servis YOK: yalnızca kodla (SVG/Pillow) üretim.

## Görsel doğrulama: KISITLI
`tools/gece/unity-capture.sh <sahne> <cikti.png> [bekleme] [GxY]` çalışıyor: sahneyi Play modunda açar, Overlay canvas'ları kameraya bağlayıp RenderTexture'a çizer, PNG yazar; `Read` ile bakılabilir. Ekran gerekir (`DISPLAY=:0`), Unity editörü kapalı olmalı, sandbox dışında çalışır (excludedCommands).

Bilinen kısıtlar (doğrulanmış örnek: `docs/gece/capture/test_menu.png`, AvatarOlusturmaEkrani):
- **Başlık harf aralığı**: ana başlık ("Okuma Yazma Oyunu") harfleri çok geniş aralıklı ve 1920 px genişlikten taşıyor. Yakalama bu görünümü olduğu gibi gösterir; düzeltme yapmadan "güzel" demeyin.
- **16:9 uyumsuzluğu**: mevcut arka planlar 16:9 değil; 1920x1080 yakalamada yanlarda boş bantlar var. Yeni arka plan üretirken oran mevcut arka planlardan alınmalı, çıktı 16:9 ekranda bantlı görünebilir.
- Yakalama gerçek cihaz oranlarını (mobil dar/geniş) ve gerçek GPU render'ını birebir temsil etmez; safe-area, bildirim çentiği, dokunma hedefi boyutu doğrulanamaz.
- Animasyon/hareket doğrulanamaz (tek kare). Zamanlama testleri EditMode testiyle yapılmalı.
- Sahne yükleme sırasında oyun içi `*Kurucu` scriptleri çalışır; `bekleme` süresi kısa kalırsa UI yarım görünebilir (varsayılan 2 sn, gerekirse 3-4).

## Sonuç
Görsel görevlerde (T6, T8–T12) yapısal doğrulama (EditMode testi, boyut/alfa/kontrast hesabı, Pillow ile kontak sayfası) + yakalama PNG'si ile kaba kontrol yapılır. **Estetik ve oran/taşma kararı sabah gözle incelemeye bağlıdır**; RAPOR.md "sabah gözle kontrol edilecekler" bölümüne her görsel görev için yakalama dosya yolu yazılmalı.
