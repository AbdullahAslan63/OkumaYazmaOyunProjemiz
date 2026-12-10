# Sanat envanteri

Otomatik üretildi: `tools/gece/.venv/bin/python tools/gece/sanat_envanteri.py` (yalnızca okur; Assets'e yazmaz).
Toplam **138** raster görsel (png/jpg). Orijinal kopyalar: `docs/gece/orijinaller/<Assets'e göre yol>` (var olan kopya asla ezilmez; yeni görsel üretimi önce buradan karşılaştırılır).

## Özet

| Kategori | Dosya | Toplam boyut |
|---|---:|---:|
| Karakter varyantları (duygu) | 12 | 1.6 MB |
| Karakter profil görselleri | 4 | 0.3 MB |
| Karakter aksesuarları | 44 | 2.2 MB |
| Arka planlar | 2 | 7.1 MB |
| UI ve ikonlar | 20 | 2.8 MB |
| Seviye kapakları ve kilit | 4 | 5.8 MB |
| Balonlar | 8 | 1.9 MB |
| Harf nesneleri (Seviye 1) | 40 | 9.8 MB |
| Diğer | 4 | 0.0 MB |

## Dikkat edilecekler

- `_Art/Avatar/Profiller/rakun.png`: alfa var ama köşe pikselleri şeffaf değil
- `_Art/Avatar/Resources/dolap_arkaplan.png`: alfa var ama köşe pikselleri şeffaf değil
- `_Art/Avatar/UI/ui_buton_renk_secili.png`: 2 dilimli sprite sheet
- `_Art/Avatar/UI/ui_icon_sag_ok.png`: 5 dilimli sprite sheet
- `_Art/Bolum1/Objeler/Ü/utu.png`: 2 dilimli sprite sheet
- `_Art/Bolum1/Objeler/Ü/uzum.png`: 2 dilimli sprite sheet
- `_Art/Bolum1/UI/güneş.jpeg`: alfa kanalı yok (RGB)
- `_Art/Bolum1/UI/yıldız.jpeg`: alfa kanalı yok (RGB)
- `_Art/Bolum1/UI/ışın.jpeg`: alfa kanalı yok (RGB)
- `_Art/Leveller/kilit_sari2.png`: alfa var ama köşe pikselleri şeffaf değil
- `_Art/Ortak/Resources/PariltiDaire.png`: texture türü Default (Sprite değil)
- `volume-on.png`: 3 dilimli sprite sheet

## Ayrıntılı liste

Sütunlar: boyut (px), en-boy, alfa (A) ve köşe şeffaflığı (K), içerik sınırı (alfa>8 kutusu), tür/mod (Sprite Single/Multiple), PPU, pivot (alignment), border, dilim sayısı, dosya boyutu.

### Karakter varyantları (duygu) (12)

| Dosya | Boyut | Oran | A/K | İçerik kutusu | Tür | PPU | Pivot | Border | Dilim | KB |
|---|---|---|---|---|---|---|---|---|---|---:|
| Avatar/Karakterler/kedi_mutlu.png | 450×512 | 0.879 | A/K | 5,0–381,500 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 143 |
| Avatar/Karakterler/kedi_normal.png | 450×512 | 0.879 | A/K | 0,0–386,512 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 140 |
| Avatar/Karakterler/kedi_uzgun.png | 450×512 | 0.879 | A/K | 11,1–378,495 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 136 |
| Avatar/Karakterler/kus_mutlu.png | 385×512 | 0.752 | A/K | 0,0–385,512 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 124 |
| Avatar/Karakterler/kus_normal.png | 385×512 | 0.752 | A/K | 0,0–385,512 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 131 |
| Avatar/Karakterler/kus_uzgun.png | 385×512 | 0.752 | A/K | 0,0–385,512 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 130 |
| Avatar/Karakterler/rakun_mutlu.png | 620×512 | 1.211 | A/K | 146,0–620,512 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 152 |
| Avatar/Karakterler/rakun_normal.png | 620×512 | 1.211 | A/K | 146,0–620,512 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 148 |
| Avatar/Karakterler/rakun_uzgun.png | 620×512 | 1.211 | A/K | 146,0–620,512 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 157 |
| Avatar/Karakterler/tavsan_mutlu.png | 295×512 | 0.576 | A/K | 1,0–294,512 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 106 |
| Avatar/Karakterler/tavsan_normal.png | 295×512 | 0.576 | A/K | 1,0–295,512 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 109 |
| Avatar/Karakterler/tavsan_uzgun.png | 295×512 | 0.576 | A/K | 0,0–295,512 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 111 |

### Karakter profil görselleri (4)

| Dosya | Boyut | Oran | A/K | İçerik kutusu | Tür | PPU | Pivot | Border | Dilim | KB |
|---|---|---|---|---|---|---|---|---|---|---:|
| Avatar/Profiller/kedi.png | 301×284 | 1.060 | A/K | 0,0–300,282 | Sprite Multiple | 100 | dilim: x: 0.5, y: 0.5 | - | 1 | 78 |
| Avatar/Profiller/kus.png | 299×263 | 1.137 | A/K | 0,2–299,257 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 69 |
| Avatar/Profiller/rakun.png | 318×272 | 1.169 | A/- | 0,0–318,272 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 74 |
| Avatar/Profiller/tavsan.png | 287×350 | 0.820 | A/K | 0,2–287,350 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 74 |

### Karakter aksesuarları (44)

| Dosya | Boyut | Oran | A/K | İçerik kutusu | Tür | PPU | Pivot | Border | Dilim | KB |
|---|---|---|---|---|---|---|---|---|---|---:|
| Avatar/Aksesuar/kedi/gozluk_kus.png | 259×99 | 2.616 | A/K | 0,0–259,99 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 28 |
| Avatar/Aksesuar/kedi/kaplan_arkadan_takmali_sapka.png | 284×194 | 1.464 | A/K | 0,0–284,194 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 45 |
| Avatar/Aksesuar/kedi/kaplan_gozluk.png | 259×84 | 37:12 | A/K | 0,0–259,84 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 27 |
| Avatar/Aksesuar/kedi/kaplan_gunes_gozlugu.png | 259×82 | 3.159 | A/K | 0,0–259,82 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 24 |
| Avatar/Aksesuar/kedi/kaplan_kova_sapka.png | 284×174 | 1.632 | A/K | 0,0–284,174 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 46 |
| Avatar/Aksesuar/kedi/kaplan_kulakli_sapka.png | 284×205 | 1.385 | A/K | 0,0–284,205 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 71 |
| Avatar/Aksesuar/kedi/kaplan_logolu_sapka.png | 284×226 | 1.257 | A/K | 0,0–284,226 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 67 |
| Avatar/Aksesuar/kedi/kaplan_sapka.png | 284×225 | 1.262 | A/K | 0,0–284,225 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 71 |
| Avatar/Aksesuar/kedi/kaplan_yuvarlak_gozluk.png | 286×122 | 2.344 | A/K | 0,0–286,122 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 35 |
| Avatar/Aksesuar/kedi/kulaklik_maymun.png | 322×214 | 1.505 | A/K | 0,0–322,214 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 48 |
| Avatar/Aksesuar/kedi/sapka_kus.png | 284×124 | 2.290 | A/K | 0,0–284,124 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 53 |
| Avatar/Aksesuar/kus/gozluk_kus.png | 285×109 | 2.615 | A/K | 0,0–285,109 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 33 |
| Avatar/Aksesuar/kus/kaplan_arkadan_takmali_sapka.png | 312×214 | 1.458 | A/K | 0,0–312,214 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 52 |
| Avatar/Aksesuar/kus/kaplan_gozluk.png | 285×92 | 3.098 | A/K | 0,0–285,92 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 32 |
| Avatar/Aksesuar/kus/kaplan_gunes_gozlugu.png | 285×90 | 19:6 | A/K | 0,0–285,90 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 28 |
| Avatar/Aksesuar/kus/kaplan_kova_sapka.png | 312×191 | 1.634 | A/K | 0,0–312,191 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 54 |
| Avatar/Aksesuar/kus/kaplan_kulakli_sapka.png | 312×225 | 1.387 | A/K | 0,0–312,225 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 84 |
| Avatar/Aksesuar/kus/kaplan_logolu_sapka.png | 312×249 | 1.253 | A/K | 0,0–312,249 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 78 |
| Avatar/Aksesuar/kus/kaplan_sapka.png | 312×248 | 39:31 | A/K | 0,0–312,248 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 83 |
| Avatar/Aksesuar/kus/kaplan_yuvarlak_gozluk.png | 315×134 | 2.351 | A/K | 0,0–315,134 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 40 |
| Avatar/Aksesuar/kus/kulaklik_maymun.png | 354×236 | 3:2 | A/K | 0,0–354,236 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 56 |
| Avatar/Aksesuar/kus/sapka_kus.png | 312×136 | 39:17 | A/K | 0,0–312,136 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 61 |
| Avatar/Aksesuar/rakun/gozluk_kus.png | 309×118 | 2.619 | A/K | 0,0–309,118 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 38 |
| Avatar/Aksesuar/rakun/kaplan_arkadan_takmali_sapka.png | 338×231 | 1.463 | A/K | 0,0–338,231 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 59 |
| Avatar/Aksesuar/rakun/kaplan_gozluk.png | 309×100 | 3.090 | A/K | 0,0–309,100 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 36 |
| Avatar/Aksesuar/rakun/kaplan_gunes_gozlugu.png | 309×97 | 3.186 | A/K | 0,0–309,97 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 32 |
| Avatar/Aksesuar/rakun/kaplan_kova_sapka.png | 338×207 | 1.633 | A/K | 0,0–338,207 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 61 |
| Avatar/Aksesuar/rakun/kaplan_kulakli_sapka.png | 338×244 | 1.385 | A/K | 0,0–338,244 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 94 |
| Avatar/Aksesuar/rakun/kaplan_logolu_sapka.png | 338×269 | 1.257 | A/K | 0,0–338,269 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 89 |
| Avatar/Aksesuar/rakun/kaplan_sapka.png | 338×268 | 1.261 | A/K | 0,0–338,268 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 95 |
| Avatar/Aksesuar/rakun/kaplan_yuvarlak_gozluk.png | 341×145 | 2.352 | A/K | 0,0–341,145 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 46 |
| Avatar/Aksesuar/rakun/kulaklik_maymun.png | 383×255 | 1.502 | A/K | 0,0–383,255 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 64 |
| Avatar/Aksesuar/rakun/sapka_kus.png | 338×148 | 2.284 | A/K | 0,0–338,148 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 69 |
| Avatar/Aksesuar/tavsan/gozluk_kus.png | 226×86 | 2.628 | A/K | 0,0–226,86 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 22 |
| Avatar/Aksesuar/tavsan/kaplan_arkadan_takmali_sapka.png | 248×170 | 1.459 | A/K | 0,0–248,170 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 36 |
| Avatar/Aksesuar/tavsan/kaplan_gozluk.png | 226×73 | 3.096 | A/K | 0,0–226,73 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 22 |
| Avatar/Aksesuar/tavsan/kaplan_gunes_gozlugu.png | 226×71 | 3.183 | A/K | 0,0–226,71 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 19 |
| Avatar/Aksesuar/tavsan/kaplan_kova_sapka.png | 248×152 | 31:19 | A/K | 0,0–248,152 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 36 |
| Avatar/Aksesuar/tavsan/kaplan_kulakli_sapka.png | 248×179 | 1.385 | A/K | 0,0–248,179 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 57 |
| Avatar/Aksesuar/tavsan/kaplan_logolu_sapka.png | 248×198 | 1.253 | A/K | 0,0–248,198 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 54 |
| Avatar/Aksesuar/tavsan/kaplan_sapka.png | 248×197 | 1.259 | A/K | 0,0–248,197 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 57 |
| Avatar/Aksesuar/tavsan/kaplan_yuvarlak_gozluk.png | 250×107 | 2.336 | A/K | 0,0–250,107 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 28 |
| Avatar/Aksesuar/tavsan/kulaklik_maymun.png | 281×187 | 1.503 | A/K | 0,0–281,187 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 38 |
| Avatar/Aksesuar/tavsan/sapka_kus.png | 248×108 | 2.296 | A/K | 0,0–248,108 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 43 |

### Arka planlar (2)

| Dosya | Boyut | Oran | A/K | İçerik kutusu | Tür | PPU | Pivot | Border | Dilim | KB |
|---|---|---|---|---|---|---|---|---|---|---:|
| Bolum1/Arkaplan/arkaplan_adiyaman.png | 1920×1080 | 16:9 | A/- | 0,0–1920,1080 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 3605 |
| Bolum2/Arkaplan/arkaplan_canakkale.png | 1920×1080 | 16:9 | A/- | 0,0–1920,1080 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 3621 |

### UI ve ikonlar (20)

| Dosya | Boyut | Oran | A/K | İçerik kutusu | Tür | PPU | Pivot | Border | Dilim | KB |
|---|---|---|---|---|---|---|---|---|---|---:|
| Resources/UI/Dogru_Yildiz.png | 512×512 | 1:1 | A/K | 24,22–496,477 | Sprite Single | 100 | x: 0.5, y: 0.5 (Center) | - | - | 258 |
| Resources/UI/Tekrar_Dene_Mavi.png | 512×512 | 1:1 | A/K | 30,28–490,485 | Sprite Single | 100 | x: 0.5, y: 0.5 (Center) | - | - | 286 |
| Resources/UI/correct_check.png | 512×512 | 1:1 | A/K | 54,100–461,439 | Sprite Single | 100 | x: 0.5, y: 0.5 (Center) | - | - | 50 |
| Resources/UI/wrong_x.png | 512×512 | 1:1 | A/K | 72,78–440,448 | Sprite Single | 100 | x: 0.5, y: 0.5 (Center) | - | - | 36 |
| Avatar/Resources/dolap_arkaplan.png | 515×512 | 1.006 | A/- | 0,0–515,512 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 267 |
| Avatar/UI/ui_buton_devam_et.png | 512×512 | 1:1 | A/K | 14,174–498,348 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 137 |
| Avatar/UI/ui_buton_renk_secili.png | 512×512 | 1:1 | A/K | 41,41–473,469 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 2 | 239 |
| Avatar/UI/ui_icon_sag_ok.png | 512×512 | 1:1 | A/K | 16,59–501,440 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 5 | 193 |
| Bolum1/UI/Tekrar_Dene_Turuncu.png | 512×512 | 1:1 | A/K | 22,12–491,485 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 307 |
| Bolum1/UI/correct_check.png | 512×512 | 1:1 | A/K | 54,100–461,439 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 50 |
| Bolum1/UI/güneş.jpeg | 320×320 | 1:1 | -/- | - | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 6 |
| Bolum1/UI/wrong_x.png | 512×512 | 1:1 | A/K | 72,78–440,448 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 36 |
| Bolum1/UI/yıldız.jpeg | 512×512 | 1:1 | -/- | - | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 23 |
| Bolum1/UI/ışın.jpeg | 64×128 | 1:2 | -/- | - | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 1 |
| Bolum2/UI/Dogru_Yildiz.png | 512×512 | 1:1 | A/K | 24,22–496,477 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 258 |
| Bolum2/UI/Tekrar_Dene_Mavi.png | 512×512 | 1:1 | A/K | 30,28–490,485 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 286 |
| Bolum2/UI/Tekrar_Dene_Turuncu.png | 512×512 | 1:1 | A/K | 22,12–491,485 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 307 |
| Bolum2/UI/correct_check.png | 512×512 | 1:1 | A/K | 54,100–461,439 | Sprite Single | 100 | x: 0.5, y: 0.5 (Center) | - | - | 50 |
| Bolum2/UI/wrong_x.png | 512×512 | 1:1 | A/K | 72,78–440,448 | Sprite Single | 100 | x: 0.5, y: 0.5 (Center) | - | - | 36 |
| Ortak/Resources/PariltiDaire.png | 64×64 | 1:1 | A/K | 6,6–58,58 | Default | 100 | x: 0.5, y: 0.5 (Center) | - | - | 1 |

### Seviye kapakları ve kilit (4)

| Dosya | Boyut | Oran | A/K | İçerik kutusu | Tür | PPU | Pivot | Border | Dilim | KB |
|---|---|---|---|---|---|---|---|---|---|---:|
| Leveller/kilit_sari.png | 492×512 | 0.961 | A/K | 42,1–450,493 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 175 |
| Leveller/kilit_sari2.png | 1024×1024 | 1:1 | A/- | 0,0–1024,1024 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 806 |
| Leveller/seviye1_kapak.png | 1920×1080 | 16:9 | -/- | - | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 2530 |
| Leveller/seviye2_kapak.png | 1920×1080 | 16:9 | -/- | - | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 2390 |

### Balonlar (8)

| Dosya | Boyut | Oran | A/K | İçerik kutusu | Tür | PPU | Pivot | Border | Dilim | KB |
|---|---|---|---|---|---|---|---|---|---|---:|
| Bolum1/Balon/Balon_01.png | 512×512 | 1:1 | A/K | 98,10–422,503 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 269 |
| Bolum1/Balon/Balon_02.png | 512×512 | 1:1 | A/K | 117,23–405,490 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 246 |
| Bolum1/Balon/Balon_03.png | 512×512 | 1:1 | A/K | 111,20–406,491 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 242 |
| Bolum1/Balon/Balon_04.png | 512×512 | 1:1 | A/K | 114,17–412,495 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 241 |
| Bolum2/Balon/Balon_05.png | 512×512 | 1:1 | A/K | 110,18–408,494 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 243 |
| Bolum2/Balon/Balon_06.png | 512×512 | 1:1 | A/K | 104,20–417,498 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 237 |
| Bolum2/Balon/Balon_07.png | 512×512 | 1:1 | A/K | 107,11–411,498 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 268 |
| Bolum2/Balon/Balon_08.png | 512×512 | 1:1 | A/K | 113,18–409,494 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 242 |

### Harf nesneleri (Seviye 1) (40)

| Dosya | Boyut | Oran | A/K | İçerik kutusu | Tür | PPU | Pivot | Border | Dilim | KB |
|---|---|---|---|---|---|---|---|---|---|---:|
| Bolum1/Objeler/A/anahtar.png | 512×512 | 1:1 | A/K | 26,21–486,494 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 172 |
| Bolum1/Objeler/A/araba.png | 512×512 | 1:1 | A/K | 26,67–491,427 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 247 |
| Bolum1/Objeler/A/armut.png | 512×512 | 1:1 | A/K | 86,17–422,506 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 193 |
| Bolum1/Objeler/A/ayakkabi.png | 512×512 | 1:1 | A/K | 21,49–495,457 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 275 |
| Bolum1/Objeler/A/ayna.png | 512×512 | 1:1 | A/K | 150,22–369,494 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 138 |
| Bolum1/Objeler/E/ekmek.png | 512×512 | 1:1 | A/K | 31,67–487,442 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 222 |
| Bolum1/Objeler/E/eldiven.png | 512×512 | 1:1 | A/K | 61,25–466,485 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 233 |
| Bolum1/Objeler/E/elma.png | 512×512 | 1:1 | A/K | 70,30–452,478 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 200 |
| Bolum1/Objeler/E/erik.png | 512×512 | 1:1 | A/K | 80,43–461,466 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 207 |
| Bolum1/Objeler/E/ev.png | 512×512 | 1:1 | A/K | 39,38–480,485 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 282 |
| Bolum1/Objeler/I/ihlamur.png | 512×512 | 1:1 | A/K | 21,22–493,479 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 367 |
| Bolum1/Objeler/I/isik,.png | 512×512 | 1:1 | A/K | 50,17–463,498 | Sprite Multiple | 100 | dilim: x: 0.5, y: 0.5 | - | 1 | 224 |
| Bolum1/Objeler/I/isitici.png | 512×512 | 1:1 | A/K | 50,23–466,491 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 351 |
| Bolum1/Objeler/I/ispanak.png | 512×512 | 1:1 | A/K | 29,28–490,486 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 354 |
| Bolum1/Objeler/I/izgara.png | 512×512 | 1:1 | A/K | 46,15–471,473 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 282 |
| Bolum1/Objeler/O/ocak.png | 512×512 | 1:1 | A/K | 17,72–496,449 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 309 |
| Bolum1/Objeler/O/oje.png | 512×512 | 1:1 | A/K | 114,21–415,489 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 189 |
| Bolum1/Objeler/O/ok.png | 512×512 | 1:1 | A/K | 27,29–492,490 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 125 |
| Bolum1/Objeler/O/oklava.png | 512×512 | 1:1 | A/K | 27,40–497,465 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 135 |
| Bolum1/Objeler/O/otobus.png | 512×512 | 1:1 | A/K | 19,58–502,457 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 312 |
| Bolum1/Objeler/U/ucak.png | 512×512 | 1:1 | A/K | 14,66–499,447 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 239 |
| Bolum1/Objeler/U/ugurbocegi.png | 512×512 | 1:1 | A/K | 36,43–476,474 | Sprite Multiple | 100 | dilim: x: 0.5, y: 0.5 | - | 1 | 271 |
| Bolum1/Objeler/U/un.png | 512×512 | 1:1 | A/K | 30,14–475,486 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 318 |
| Bolum1/Objeler/U/usta.png | 512×512 | 1:1 | A/K | 23,35–496,483 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 243 |
| Bolum1/Objeler/U/uydu.png | 512×512 | 1:1 | A/K | 14,45–498,476 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 267 |
| Bolum1/Objeler/Ö/odul.png | 512×512 | 1:1 | A/K | 37,26–482,491 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 277 |
| Bolum1/Objeler/Ö/onluk.png | 512×512 | 1:1 | A/K | 28,17–488,493 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 279 |
| Bolum1/Objeler/Ö/ordek.png | 512×512 | 1:1 | A/K | 94,17–428,493 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 200 |
| Bolum1/Objeler/Ö/orgu.png | 512×512 | 1:1 | A/K | 28,22–496,489 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 303 |
| Bolum1/Objeler/Ö/ortu.png | 512×512 | 1:1 | A/K | 24,61–491,443 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 292 |
| Bolum1/Objeler/Ü/ucgen.png | 512×512 | 1:1 | A/K | 27,20–507,497 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 193 |
| Bolum1/Objeler/Ü/uflemek.png | 512×512 | 1:1 | A/K | 18,50–496,456 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 239 |
| Bolum1/Objeler/Ü/uniforma.png | 512×512 | 1:1 | A/K | 15,33–488,479 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 311 |
| Bolum1/Objeler/Ü/utu.png | 512×512 | 1:1 | A/K | 15,57–496,450 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 2 | 236 |
| Bolum1/Objeler/Ü/uzum.png | 512×512 | 1:1 | A/K | 61,24–451,496 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 2 | 278 |
| Bolum1/Objeler/İ/icecek.png | 512×512 | 1:1 | A/K | 117,19–463,486 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 221 |
| Bolum1/Objeler/İ/igne.png | 512×512 | 1:1 | A/K | 40,22–485,492 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 163 |
| Bolum1/Objeler/İ/ilac.png | 512×512 | 1:1 | A/K | 82,22–436,482 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 205 |
| Bolum1/Objeler/İ/incir.png | 512×512 | 1:1 | A/K | 35,34–481,474 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 376 |
| Bolum1/Objeler/İ/iplik.png | 512×512 | 1:1 | A/K | 96,25–449,486 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 287 |

### Diğer (4)

| Dosya | Boyut | Oran | A/K | İçerik kutusu | Tür | PPU | Pivot | Border | Dilim | KB |
|---|---|---|---|---|---|---|---|---|---|---:|
| geri.png | 24×24 | 1:1 | A/K | 2,3–21,21 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 0 |
| karakter-sec.png | 192×192 | 1:1 | A/K | 8,8–184,184 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 5 |
| volume-off.png | 192×192 | 1:1 | A/K | 8,8–184,184 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 1 | 3 |
| volume-on.png | 192×192 | 1:1 | A/K | 8,23–184,169 | Sprite Multiple | 100 | dilim: x: 0, y: 0 | - | 3 | 2 |

## Karakter matrisi

Karakter başına varyant dosyaları (`Avatar/Karakterler`, `Avatar/Profiller`, `Avatar/Aksesuar/<karakter>`). Yeni üretimde AYNI dosya adı ve boyut korunmalı (bkz. ART_RULES).

- **kedi**: duygu varyantları `kedi_mutlu` 450×512, `kedi_normal` 450×512, `kedi_uzgun` 450×512; profil 301×284; aksesuar 11 dosya
- **kus**: duygu varyantları `kus_mutlu` 385×512, `kus_normal` 385×512, `kus_uzgun` 385×512; profil 299×263; aksesuar 11 dosya
- **rakun**: duygu varyantları `rakun_mutlu` 620×512, `rakun_normal` 620×512, `rakun_uzgun` 620×512; profil 318×272; aksesuar 11 dosya
- **tavsan**: duygu varyantları `tavsan_mutlu` 295×512, `tavsan_normal` 295×512, `tavsan_uzgun` 295×512; profil 287×350; aksesuar 11 dosya
