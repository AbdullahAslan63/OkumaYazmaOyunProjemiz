# Karakter brief'leri (sabah elle üretim için)

Kurallar: `docs/gece/ART_RULES.md`. Üretim aracı gecede yoktu; bu dosya, sabah kendi görsel üretim aracınıza **yapıştırılacak** prompt'ları ve dosya adlarını içerir.

## Akış (her karakter için)
1. **Önce `*_normal.png`** üretilir (referans: orijinal normal). Beğenilen normal, o karakterin "yeni kıyafet referansı" olur.
2. **Sonra `*_mutlu.png` ve `*_uzgun.png`**: iki referans yüklenir: (1) orijinal mutlu/üzgün dosya (poz + ifade), (2) yeni normal (kıyafet).
3. **Son olarak profil** (`Profiller/<karakter>.png`, yalnızca baş): referans = orijinal profil + yeni normal.
4. Çıktıyı **orijinalle birebir aynı adla** `docs/gece/art/gelen/` altına kaydedin (düz klasör olabilir; aynı ad birden çok yerdeyse `Avatar/Karakterler/kedi_normal.png` gibi alt yolu koruyun).
5. `tools/gece/.venv/bin/python tools/gece/art-install.py` (doğrulama, değişiklik yok) → sorun yoksa `--apply`. Zemin şeffaf değilse `--zemin beyaz` veya `--zemin yesil`. Ay-yıldız yönü hatalıysa `--ay-yildiz dosya.png:X,Y,G` ile kodla yerleştirilir (aşağıda).

Orijinaller her zaman `docs/gece/orijinaller/` altında duruyor.

## Ortak prompt kalıbı (her prompt bunun üstüne kurulur)
> Edit the attached character image. Keep the **same pose, same art style, same face, same proportions, same line weight, same colors for everything not mentioned**. Change **only the clothing/accessory** as described. Flat transparent-looking background (pure solid {white|chroma green #00FF00} if transparency is not supported), no text, no signature, no watermark, no extra limbs, no distorted hands or paws, no shadows on the ground. Canvas must keep the exact same width:height ratio as the input ({W}×{H}). Kid-friendly, modest, high contrast, clean thick dark outline like the reference.

Bayrak detayı (her karakterde zorunlu, yalnızca ÜST bölgede): "a small white **crescent and five-pointed star** on **red (#E30A17)**; the crescent is shaped like a letter C opening to the RIGHT, and the star sits to the RIGHT of the crescent, inside the opening; star has one point facing up. Never on shoes or lower garments."

Ayrıca her prompt'a eklenecek yasak satırı: "No miniskirt, no crop top, no tight or revealing clothes; arms and legs are covered by everyday or regional clothing."

Boyutlar (orijinal): kedi 450×512, kuş 385×512, rakun 620×512, tavşan 295×512; profiller kedi 301×284, kuş 299×263, rakun 318×272, tavşan 287×350.

---

## 1. Kedi (turuncu, kız)
Şu an: mavi kısa kollu üst (kalp), **mor mini etek**, pembe fiyonk. 
Öneri + gerekçe: açık mavi **uzun kollu** tunik (kalp korunur, tanıdık kalır) + **bilek boyu** pilili lavanta etek (mini etek kuralı); pembe fiyonk **kırmızı fiyonk** olur ve düğümünde küçük beyaz ay-yıldız taşır (üst bölge, bayrak detayı; kalp/renk kimliği korunur).

| Dosya (kaydet) | Referans(lar) | Prompt |
|---|---|---|
| `kedi_normal.png` | orijinal `kedi_normal.png` | *Ortak kalıp* + "Replace the short sleeves with **long sleeves** in the same light blue, keep the red-pink heart on the chest. Replace the short purple pleated skirt with an **ankle-length pleated lavender skirt** (same purple, same pleat lines) that covers the legs down to the ankles; keep the paws/shoes visible at the bottom. Replace the small pink hair bow with a **red (#E30A17) bow** with a tiny white crescent-and-star on its knot (crescent opens to the right, star on the right)." |
| `kedi_mutlu.png` | orijinal `kedi_mutlu.png` + yeni `kedi_normal.png` | *Ortak kalıp* + "Keep the happy expression and pose of image 1 exactly. Apply the outfit of image 2 (long light-blue sleeves with heart, ankle-length lavender pleated skirt, red bow with tiny white crescent-and-star)." |
| `kedi_uzgun.png` | orijinal `kedi_uzgun.png` + yeni `kedi_normal.png` | aynı, "sad expression and pose of image 1" |
| `Profiller/kedi.png` (301×284) | orijinal profil + yeni normal | "Head-only icon. Same head, same expression. Only change: the pink bow becomes the red bow with the tiny white crescent-and-star." |

## 2. Kuş (mavi)
Şu an: **kırmızı baş örtüsü (kapüşon)** + kırmızı pelerin/yaka, sarı fiyonk.
Kural: kuşta baş örtüsü yok. Öneri + gerekçe: baş **açık**, tepede küçük mavi tüy tutamı; gövdede **kırmızı işlemeli yöresel yelek** (mevcut kırmızı + beyaz dalgalı kenar korunur → renk kimliği aynı), sarı fiyonk kalır; bayrak detayı yeleğin sol göğsünde küçük beyaz ay-yıldız (üst bölge).

| Dosya | Referans(lar) | Prompt |
|---|---|---|
| `kus_normal.png` | orijinal `kus_normal.png` | *Ortak kalıp* + "**Remove the red hood/headscarf completely**: the head is bare blue feathers with a small tuft of three blue feathers on top, same face, same eyes, same beak. Turn the red cape-like garment into a **red folk-style waistcoat (yelek)** that covers the shoulders and chest, keep the white scalloped edge and the yellow bow at the collar. Add a small white crescent-and-star (crescent opens to the right, star to its right) embroidered on the upper left chest of the waistcoat." |
| `kus_mutlu.png` | orijinal `kus_mutlu.png` + yeni `kus_normal.png` | "Keep the happy expression/pose of image 1; outfit and bare head of image 2." |
| `kus_uzgun.png` | orijinal `kus_uzgun.png` + yeni `kus_normal.png` | aynı, sad |
| `Profiller/kus.png` (299×263) | orijinal profil + yeni normal | "Head-only icon, same face, **no hood**: bare blue head with a small feather tuft; show the top of the red waistcoat collar at the bottom edge." |

## 3. Rakun (gri)
Şu an: gömlek + deri ceket + kot pantolon (korunacak). Görev: **ay-yıldız işlemeli bere**.
Gerekçe: giysi zaten örtülü ve şık; yalnızca üst bölgeye bayrak detayı eklenir. Dikkat: tuval 512 px yüksekliğe dayalı, kulak uçları y=0'a değiyor; bere **kulakların arasında alçak** (slouchy, kulak uçlarını geçmeyen) olmalı yoksa tuval/oran bozulur.

| Dosya | Referans(lar) | Prompt |
|---|---|---|
| `rakun_normal.png` | orijinal `rakun_normal.png` | *Ortak kalıp* + "Keep the brown leather jacket, white shirt and blue jeans exactly. Add a **red (#E30A17) knitted beanie** sitting low on the head **between the ears**, ears stay fully visible and unchanged, the beanie must not rise above the ear tips (keep the original canvas and character scale). On the front of the beanie, a white embroidered crescent (opening to the RIGHT like a letter C) with a five-pointed star to the right of it, inside the crescent's opening. Fold of the beanie in white/cream." |
| `rakun_mutlu.png` | orijinal `rakun_mutlu.png` + yeni `rakun_normal.png` | "Keep expression/pose of image 1; add the beanie from image 2." |
| `rakun_uzgun.png` | orijinal `rakun_uzgun.png` + yeni `rakun_normal.png` | aynı, sad |
| `Profiller/rakun.png` (318×272) | orijinal profil + yeni normal | "Head-only icon, same face, add the red beanie with white crescent-and-star between the ears; fully transparent corners (the original has opaque corners)." |

## 4. Tavşan (kahverengi-krem)
Şu an: **smokin + fötr şapka**, uzun kulaklar. Kural: smokin/fötr yok; kulak uzunluğu mevcudun **~yarısı**; boy **~%20-25 uzun**.
Öneri + gerekçe: uzun kollu krem gömlek + **koyu kahverengi yelek** + uzun pantolon (örtülü kol/bacak); boyun atkısı **kırmızı** ve düğüm yanında küçük beyaz ay-yıldız (üst bölge, şapka yok → bayrak detayı atkıda). Kulak kısalması toplam yüksekliği ~%15 azaltır, gövde uzaması ~%20-25 ekler → **tuval 295×512 aynı kalabilir** (karakter tuvali dikey olarak doldurur); araç oran uyuşmazlığı verirse uyarır.

| Dosya | Referans(lar) | Prompt |
|---|---|---|
| `tavsan_normal.png` | orijinal `tavsan_normal.png` | *Ortak kalıp* + "**Remove the black fedora hat and the tuxedo with bow tie.** Make the **ears about half as long** as in the reference (still upright, pink inner ear kept, same width). Make the body/torso and legs **about 20–25 % taller** (more slender proportions) so that the full figure still fills the same canvas height. Outfit: cream long-sleeved shirt, **dark brown waistcoat (yelek)**, long dark trousers down to the feet, plain brown shoes/paws visible. Add a **red (#E30A17) neckerchief** with a small white crescent-and-star near the knot (crescent opens right, star right of it). Same face, same eyes." |
| `tavsan_mutlu.png` | orijinal `tavsan_mutlu.png` + yeni `tavsan_normal.png` | "Keep expression/pose of image 1, new proportions and outfit of image 2." |
| `tavsan_uzgun.png` | orijinal `tavsan_uzgun.png` + yeni `tavsan_normal.png` | aynı, sad |
| `Profiller/tavsan.png` (287×350) | orijinal profil + yeni normal | "Head-only icon, **no hat**, ears half as long (head+shorter ears should fit the same canvas; the head becomes larger in the frame), same face." |

---

## Dikkat / bilinen riskler
- **Aksesuarlar** (`Avatar/Aksesuar/<karakter>/*.png`, 44 dosya) baş şeklinin üstüne biner. Tavşanın kısa kulağı ve rakunun beresi aksesuar konumlarını (şapka, gözlük) etkiler; bu görev aksesuarlara dokunmaz. Sabah Play'de tavşan/rakunda aksesuar oturuşunu gözle kontrol edin.
- Kedi `kedi_normal.png` kuyruk/ayak konumları değişmemeli (aynı tuval).
- Ay-yıldız yönü model çıktısında sık yanlış gelir: yön yanlışsa motifi üretime **bırakmayın**, `art-install.py --ay-yildiz` ile kodla yerleştirin (ör. `--ay-yildiz kedi_normal.png:225,60,38` = merkez X,Y piksel ve genişlik).
- Doğrulama listesi: ART_RULES "Doğrulama kontrol listesi" 1-7; araç 1-3'ü otomatik kontrol eder, 4-5 gözle bakılır (kontak sayfası `docs/gece/RAPOR/karakterler.png`).
