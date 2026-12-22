# CONTEXT

## Ürün
"Okuma Yazma Oyunu": henüz okuma bilmeyen ilkokul çocukları için Türkçe harf öğretimi oyunu. Telefon/tablet ve Windows akıllı tahta (beyaz tahta) hedeflenir. Tek geliştirici; kod ve varlık adları Türkçe.

## Kullanıcılar
- **Çocuk (5-8 yaş):** okuyamaz; yönergeyi sesten ve hareketten alır. Büyük hedefler, sade şekiller, her geri bildirim sesli/görsel (renk tek başına yetmez).
- **Öğretmen/veli:** tahtada sınıfla oynatır; oyun hızlı açılmalı, yanlışlıkla çıkış/geri yok olmalı.

## Sözlük
| Terim | Anlamı |
|---|---|
| Bölüm | Seviye haritasındaki bir gök cismi (güneş = "Sesli Harfler" A E I İ O Ö U Ü; Merkür = "AN-ET-İL") |
| Mini oyun / Level | Bir bölümün oyunu: Sepet (L1, sürükle-bırak), Harf Seçme (L2, dokun) |
| Kurucu | `*Kurucu` betikleri: UI'ı çalışma zamanında kodla kurar |
| Güneş sayacı | 60 sn'lik süre göstergesi, 15 ışın × 4 sn (`GunesSayac`) |
| Öğretici | Süre başlamadan önce oynayan el imleci animasyonu (`docs/OGRETICI.md`) |
| Balon | L1'de harfi gösteren hedef; L2'de nesne taşıyan seçenek |
| Karakter | 8 hayvan çocuktan biri; cinsiyeti sabittir (Kedi, Kuş, Penguen kız; diğerleri erkek) |
| Yuva | Giyim kategorisi: başlık, gözlük, atkı, eldiven, üst, alt, elbise, ayakkabı |
| Karakterlerim | Kaydedilen karakter + kıyafetlerin 8 yerlik rafı |

## İş kuralları
Oyun kuralları (süre, puan, yıldız eşikleri, kilit açma, bitiş ekranı) `docs/GAME_DESIGN.md` içindedir. Kısaca: 60 sn; 0 doğru = 0 yıldız, 1 = 1, 2-4 = 2, 5+ = 3; bir seviye öncekinde ≥ 1 yıldız varsa açılır; ilerleme `PlayerPrefs` (`Yildiz_Seviye_N`).

## Gizlilik duruşu
Çevrimdışı; kişisel veri toplanmaz (PlayerPrefs: seçilen karakter, kıyafetler, kayıtlı karakterler, yıldızlar, ses tercihi). Reklam/analitik yok. Mağaza yayını için gizlilik politikası ve Play Families beyanları gerekir (PROGRESS.md).
