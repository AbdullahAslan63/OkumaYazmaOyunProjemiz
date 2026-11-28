# MUSTAFA_UZ_MINI_OYUN_2.md — Mustafa Üz · Mini Oyun 2 (Hangisinin Baş Harfi)

Bu dosya **sadece Mustafa Üz** için faz kapılı çalışma planıdır. Kod yazmadan önce proje kökündeki `AGENTS.md` dosyasını okuyun. Genel görev özeti: `DETAYLI GÖREV DAĞILIMI VE KILAVUZ.md` → Paket 5.

**Branch:** `mustafauz/level2`

---

## Katı kurallar

1. Bir fazın **Tamamlandı kontrol listesi** tamamen işaretlenmeden sonraki faza geçme.
2. Kod üretildikten sonra o fazın **Unity Editor** bölümünü bitirmeden fazı kapatma.
3. Paket 3 (Mustafa Yiğit Avan) bitmeden **Faz 7’ye** (ortak sistem entegrasyonu) geçme — skor/soru/geri bildirim alanları sahnede varsa checkpoint’i erken yeşile çekebilirsin; `SesYoneticisi` Yiğit kapısından sonra gelir.
4. Başkasının paket klasörüne (`Ortak/`, `Avatar/`, `SepetOyunu/`) script ekleme.
5. Ses clip üretimi / TTS / `SesYoneticisi` gövdesi **Paket 3**; partikül+ses asset bağlama finali **Paket 6**. Senin işin: sahnende UI/animasyon ve çağrı kancalarının hazır olması.
6. Cursor’a bir seferde tek script / tek odak ver; yöneticide büyük değişiklik için önce Plan Mode.
7. Bu planda “şimdilik kod/sahne kilidi” yok — yeni işe `AGENTS.md` + bu dosyadaki mevcut fazdan devam et.
8. Checklist’i çocuğun tek başına doldurmasını bekleme — `AGENTS.md` → **İlerleme takibi**: sık durum bildir, olgu sor, onaylara göre bu dosyadaki `[ ]` kutularını agent günceller.
9. “Ne durumdayım?” sorusuna `AGENTS.md` → **yönlendirici cevap** şablonuyla yanıt ver; karar aldırma, plandaki sıradaki **tek işi** yaptır.
10. Her faz çıkışında agent **commit + push** hatırlatır (`AGENTS.md`). Branch: `mustafauz/level2`.

---



## Onaylanmış kararlar


| Konu               | Karar                                                                                                                          |
| ------------------ | ------------------------------------------------------------------------------------------------------------------------------ |
| Branch             | `mustafauz/level2`                                                                                                             |
| Mekanik            | Büyük harf sorulur; ekranda **4 seçenek**; 1 doğru + 3 çeldirici; tıklayarak seçim                                             |
| Scriptler          | `HarfSecmeYoneticisi.cs` + `SecenekBalonu.cs`                                                                                  |
| Sahne (güncel yol) | `Assets/Scenes/HarfSecmeOyunu.unity`                                                                                           |
| Giriş              | Fare + touch/parmak (`Input System`)                                                                                           |
| Yanlış cevap       | Geri bildirim; **aynı soru kalır**                                                                                             |
| Doğru cevap        | Tıklanan balonun üstünde `correct_check.png`; sonra yeni soru                                                                  |
| Yanlış ikon        | Tıklanan balonun üstünde `wrong_x.png` (`Assets/_Art/Bolum2/UI/`)                                                               |
| Ses                | Üz ses çalmaz. Yalnızca null-safe çağrı bırakır; yanlış SFX ve obje klibi **Paket 3**                                          |
| Süre               | Varsayılan **60** sn; görsel `GunesSayac` (`Ortak/`, Bolum1 güneş art) — dijital `mm:ss` gizlenir                              |
| Skor / yıldız      | `dogruPuan=1`; `YildizHesaplayici` (0–1→1, 2–4→2, ≥5→3)                                                                      |
| Bitiş ekranı       | Sade: tebrik + 1–3 yıldız + `Doğru: N` + üç ikon: Ana Menü \| **Yeniden Dene** (`Tekrar_Dene_Mavi.png`) \| Sonraki Level — harf rapor yok |
| Tema               | Arka plan, yazı renkleri, yazı boyut/konum **Inspector’dan değiştirilebilir**; runtime hardcode ezmesin                        |
| Hedef cihazlar     | **Mobil** ve **Windows akıllı tahta** (büyük ekran) — UI ölçeği kritik                                                         |
| Balon girişi       | Anında belirme yok; **aşağıdan yukarı** yükseliş; hızlar hafif rastgele farklarla                                              |
| Seslendirme        | Çocuklar okumadığı için soru + obje adı sesleri gerekir → clip/API **Paket 3**; Paket 5 yalnızca güvenli çağrı noktası bırakır |
| Paket 3            | Bitmeden ortak skor / soru seçici / geri bildirim yöneticisine tam bağlanılmaz                                                 |


---



## Mevcut durum özeti (2026-11-19)

- `HarfSecmeYoneticisi` + `SecenekBalonu`: Canvas UI prefab, `HarfObjeVerisi` / `SoruSecici` / skor / geri bildirim
- `AutoDoldur` / isim araması **yok** (kod başlığında da belirtilir)
- Prefab: `Assets/_Prefabs/HarfSecmeOyunu/SecenekBalonu.prefab` **mevcut**
- **Parite:** `GunesSayac` 60 sn (runtime bootstrap), `TekrarOyna` + Mavi, ses kancaları, `dogruPuan=1`
- **Köşe karakter:** `OyunKarakteri` sağ alt
- Ana Menü hedefi: `LevelEkranı`; Sonraki Level (geçici): `LevelEkranı` (L3 gelince güncellenir)
- **UI/feedback (2026-11-19, kod):** glow yalnız objede; beyaz harf + koyu panel; tik/çarpı tıklanan objede + partikül; `BitisKart` L1 paritesi.
- **Bitiş + Doğru HUD (2026-11-20, kod):** `BitisPaneliniPariteKur` L1 kart (yıldız / `Doğru: N` / üç ikon); `OyunuBitir` çocukları `SetActive`; oyun içi `sureYazisi` artık `SoruFontu` kullanmıyor (Türkçe `ğ` okunur).
- **Bitiş üç ikon (2026-11-21, kod):** Ana Menü \| Yeniden Dene \| Sonraki Level — L1 ile aynı hiza; `SonrakiSeviyeyeGit()`.
- **Bitiş zorla L1 (2026-11-28, kod):** Eski sahne paneli her Play’de L1 kartına çevriliyor. `SetOutlineThickness` NRE kartı yarıda bırakıyordu → outline try/catch + ref’ler önce yazılıyor. **Play teyidi bekleniyor.**

**Eksik / sonraki:**

- Play: “Play’de L2 bitiş + Doğru sayacı OK” yaz
- Faz 4 UI polish + runtime hardcode kaldırma (tema Inspector)
- Play smoke: `SMOKE_TEST_AVATAR_HARF.md`
- Ses clip final bağlama Paket 6

---



## Faz akışı

```
Faz 0–3, 5–7  [kod büyük ölçüde tamam — ses kancaları + TekrarOyna + GunesSayac 2026-11-14]
Faz 4 / 4b tema Inspector polish          ← sıradaki odak
Faz 4c balon-üstü tik/çarpı               [kod: obje üstü + sprite fix — Play teyidi]
Faz 8 Play + teslim
```

---



# Faz 0 — Hazırlık

**Amaç:** Ortam ve asset’leri kontrol et; klasörleri doğrula.

## Yapılacaklar

1. `AGENTS.md` dosyasını baştan sona oku.
2. Bu dosyayı (`MUSTAFA_UZ_MINI_OYUN_2.md`) oku.
3. Asset envanteri:
  - Arkaplan (Kapadokya / balon teması)
  - 8 harf soru görseli (A E Ö Ü I İ O U)
  - 8 seçenek balonu sprite’ı
  - Doğru / yanlış feedback görselleri
4. Klasörler:
  - `Assets/_Scripts/HarfSecmeOyunu/`
  - `Assets/_Art/HarfSecmeOyunu/`
  - `Assets/_Prefabs/HarfSecmeOyunu/` (şu an boş olabilir — not et)
  - Sahne: `Assets/Scenes/HarfSecmeOyunu.unity`



## Tamamlandı kontrol listesi

- [x] `AGENTS.md` okundu
- [x] Script klasörü var
- [x] Art klasörü + temel sprite’lar var
- [x] Sahne dosyası var
- [ ] Prefab klasöründe en az bir seçenek şablonu (isteğe bağlı; world-sprite modelinde zorunlu değil — boşsa not düş)
- [x] Asset envanteri bu dosyaya işlendi (yukarıdaki madde 3)
- [ ] Commit + push yapıldı (`mustafauz/level2` — önceki işler `main`’deyse ilk push notu)

**Çıkış:** Hazırlık net. → Faz 1

---



# Faz 1 — Sahne + art iskeleti (kod yok)

**Amaç:** Oynanabilir sahne görselleri yerinde. Bu fazda yeni C# yazılmaz.

## Mevcut sahne kontrolü (Unity Editor)

1. `HarfSecmeOyunu` sahnesini aç.
2. Arkaplan, 8 balon, 8 soru harfi GO, tik/çarpı feedback’ler Hierarchy’de mi bak.
3. Main Camera Orthographic mi kontrol et.
4. Play olmadan Scene/Game view’da dört slot bölgesinin ekranı kapladığını not et (mobil/tahta için Faz 4’te yeniden ölçeklenecek).



## Tamamlandı kontrol listesi

- [x] `Assets/Scenes/HarfSecmeOyunu.unity` kayıtlı
- [x] Arkaplan sahnede
- [x] Seçenek balon sprite’ları sahnede
- [x] Soru harfi görselleri sahnede
- [x] Doğru/yanlış feedback görselleri (çoğu) sahnede
- [ ] Dört sabit slot için boş `Transform` referans objeleri (`SecenekPozisyon1`…`4`) Hierarchy’de net isimlendirildi (yoksa Faz 4’te ekle)
- [ ] Commit + push yapıldı

**Çıkış:** Sahne art iskeleti. → Faz 2

---



# Faz 2 — SecenekBalonu.cs

**Amaç:** Tek seçenek; tıklanınca doğru/yanlış sonucunu yöneticiye bildirir.

**Dosya:** `Assets/_Scripts/HarfSecmeOyunu/SecenekBalonu.cs`

## Public / beklenen API


| Alan / fonksiyon             | Not                                                |
| ---------------------------- | -------------------------------------------------- |
| `objeAdi`                    | string                                             |
| `objeResmi`                  | `Image` (kılavuz; UI yolu kullanılırsa)            |
| `Ayarla(...)`                | Kimlik + harf + feedback + slot                    |
| `Ayarla(Sprite, char, char)` | Kılavuz imzası                                     |
| `SoruHarfiniGuncelle(char)`  | Aktif soru harfi                                   |
| `Tiklandi()`                 | `HarfSecmeYoneticisi.Instance.SecenekSecildi(...)` |
| `TiklanabilirYap()`          | Collider                                           |
| `NoktaSpriteIcinde`          | Collider kaçırırsa yedek isabet                    |




## Tamamlandı kontrol listesi

- [x] `SecenekBalonu.cs` compile oluyor
- [x] Tıklanınca yöneticiye sonuç bildiriliyor
- [x] World-space sprite + collider yolu çalışıyor
- [x] `objeResmi` alanı tanımlı (UI’ye geçilirse kullanılacak)
- [ ] Commit + push yapıldı

**Çıkış:** Seçenek birimi hazır. → Faz 3

---



# Faz 3 — HarfSecmeYoneticisi temel akış + bitiş ekranı

**Amaç:** Soru seç, 4 seçenek yerleştir, süre, doğru/yanlış süreçleri, sade bitiş.

**Dosya:** `Assets/_Scripts/HarfSecmeOyunu/HarfSecmeYoneticisi.cs`

## Temel davranış (mevcut)

- Singleton `Instance`
- `YeniSoru()` — desteden harf; 1 doğru + 3 çeldirici; Fisher-Yates; 4 slot
- `SecenekSecildi(bool)` + `SecenekSecildi(bool, SecenekBalonu)`
- Süre `kalanSure`; bitince `OyunuBitir`
- Bitiş: tebrik + 1–3 yıldız + `Doğru: N` + Ana Menü \| TekrarOyna \| Sonraki Level (harf rapor listesi yok)
- Paket 3 olmadan yerel skor sayacı kullanılabilir



## Tamamlandı kontrol listesi

- [x] Temel soru / seçenek / tıklama akışı Play’de çalışıyor
- [x] 60 sn süre ve süre yazısı (geçici UI kabul)
- [x] Doğru → uçuş + yeni soru; yanlış → aynı soru
- [x] Bitiş ekranı sade (rapor listesi kaldırıldı)
- [x] Ana Menü sahne yüklemesi bağlı
- [x] Build Settings’te `HarfSecmeOyunu` var
- [ ] `codes` / yönetici objesinde Inspector alanları mümkün olduğunca elle dolu (`AutoDoldur` yedek kalsın)
- [ ] Commit + push yapıldı

**Çıkış:** Oynanabilir çekirdek. → Faz 4

---



# Faz 4 — UI okunabilirlik + ölçekleme (mobil / akıllı tahta)

**Amaç:** “Hangisinin baş harfi” sorusu ve üst UI, meşgul arka plan üzerinde **net okunur**; punto/renk/layout **çocuklara canlı**; hem **küçük mobil** hem **büyük Windows tahta** ekranında bozulmaz.

**Paket sınırı:** Font asset üretimi / proje geneli font standardı Paket 6 ile netleşir; bu fazda sahnende okunabilirlik ve Canvas ölçeğini sen çözersin (geçici font da olur).

## 4.A — Tasarım hedefleri

1. Soru harfi (veya “Hangisinin baş harfi?” başlığı) arka plandan **ayrışır**: panel/çerçeve, gölge, daha büyük punto, yüksek kontrast.
2. Süre ve `Doğru` yazıları büyük, kalın, canlı renk; ince gri “sistem yazısı” hissi olmasın.
3. Canvas Scaler: **Scale With Screen Size**; Reference Resolution örn. **1920×1080**; Match değerini hem telefon hem tahta için Play Mode + mümkünse Device Simulator / farklı Game view çözünürlükleriyle dene.
4. Bitiş ekranı aynı ölçek/renk diline yaklaşsın (tebrik büyük, buton tok, yıldızlar gerçekçi veya canlı sprite).



## 4.B — Unity Editor (önce)

1. Hierarchy’de kalıcı **Canvas** oluştur (runtime’da her seferinde üretme hedefi).
2. Canvas Scaler ayarla (yukarıdaki gibi).
3. `SureYazisi`, skor/`Doğru` metni, isteğe bağlı başlık için TMP veya mevcut Text — **arkaplan üstünde panelli**.
4. Soru harfi sprite’ının arkasına yarı saydam / beyaz bubbly çerçeve (art ekibinden çerçeve varsa onu kullan; yoksa geçici Image panel).
5. Game view’da en az iki en-boy oranı dene: dar mobil (ör. 1080×1920) ve geniş tahta (ör. 1920×1080 veya daha geniş).



## 4.C — Kod (gerekirse)

- `sureYazisi` Inspector’dan atansın; runtime Canvas üretimini kaldır veya yalnızca yedek bırak.
- Renk / punto sabitlerini abartılı “sistem UI”den uzak tut; sahnedeki Canvas’a bırakmayı tercih et.
- `SoruUiHazirla` / `YeniSoru` içinde hardcoded `color` / `fontSize` / `anchoredPosition` varsa **kaldır veya public alanlara taşı** (Faz 4b ile birlikte).
- Plan Mode: yalnızca yönetici UI bağları değişecekse kısa plan + onay.



## Tamamlandı kontrol listesi

- [ ] Soru harfi / başlık arka plan üzerinde rahat okunuyor (ekip içi göz kontrolü)
- [ ] Süre + Doğru yazıları büyük, canlı, panelli veya yüksek kontrastlı
- [ ] Canvas Scaler ayarlı; en az bir mobil + bir geniş çözünürlükte kontrol edildi
- [ ] Runtime’a bağımlı süre yazısı yerine (mümkünse) sahne Canvas referansı kullanılıyor
- [ ] Bitiş ekranı aynı dilde (büyük tebrik, net buton)
- [ ] Sahne kayıtlı
- [ ] Commit + push yapıldı

**Çıkış:** Okunabilir, ölçeklenen UI. → Faz 4b

---



# Faz 4b — Tema (arka plan / yazı) + Yeniden Dene

**Amaç:** Sahne teması Inspector’dan değiştirilebilir olsun; bitiş ekranında oyunu yeniden başlat.

**Branch işi:** `mustafauz/level2`

## 4b.A — Değiştirilebilir arka plan

1. `HarfSecmeYoneticisi` (veya sahne helper) üzerinde `Image` / `SpriteRenderer` / `Sprite` public alanı (örn. `arkaplanGorseli` veya mevcut `Arkaplan` referansı).
2. Inspector’dan sprite değiştirince Play’de yeni arka plan görünsün.
3. Runtime’da sabit sprite ataması varsa kaldır.

## 4b.B — Yazı renkleri / boyutları / konumları

1. Soru harfi, başlık, süre, bitiş metinleri için public `Color`, punto (`float` / TMP font size), `Vector2` anchored position **veya** tamamen Inspector TMP ayarına bırak (kod ezmesin).
2. Hardcoded runtime layout yazımlarını kaldır.
3. Play’de Inspector değeri değiştir → görünüm güncellenir (veya yeniden Play).

## 4b.C — Yeniden Dene butonu

1. Bitiş panelinde Ana Menü yanına **Yeniden Dene** Button.
2. Buton görseli: `Assets/_Art/Bolum2/UI/Tekrar_Dene_Mavi.png` (yedek: `Tekrar_Dene_Turuncu.png`).
3. Public metot: `TekrarOyna()` — `oyunBitti` temizle, skoru sıfırla (`SkoruSifirla` varsa), süreyi resetle, bitiş panelini kapat, `YeniSoru()` çağır.
4. Button OnClick → `TekrarOyna`.
5. Play: süre bitir → Yeniden Dene → oyun yeniden başlar.

## Tamamlandı kontrol listesi

- [ ] Arka plan Inspector’dan değiştirilebiliyor
- [ ] Yazı renkleri değiştirilebiliyor (kod ezmiyor)
- [ ] Yazı boyut / konum Inspector veya public alanlarla ayarlanabiliyor
- [x] `TekrarOyna()` var ve bitiş butonuna bağlı (Mavi sprite; kurucu + editor)
- [ ] Play: Yeniden Dene akışı çalışıyor (Play teyidi)
- [ ] Commit + push yapıldı

**Çıkış:** Tema + yeniden dene hazır. → Faz 4c

---



# Faz 4c — Balon üstü tik / çarpı

**Amaç:** Doğru ve yanlış ikon tıklanan balonun üstünde görünsün. Ses çalma bu fazda yok.

**Dosyalar:** `HarfSecmeYoneticisi.cs` (`DogruCevapSureci` / `YanlisCevapSureci`), `SecenekBalonu.cs`

Şu an geri bildirim ekran ortasındaki `GeriBildirimYoneticisi` panelidir. Bu fazda ikon, tıklanan `SecenekBalonu` üzerine gelir.

## 4c.A — Görseller

1. Yanlış balon: `Assets/_Art/Bolum2/UI/wrong_x.png`
2. Doğru balon: `Assets/_Art/Bolum2/UI/correct_check.png`
3. İkon kısa süre görünüp gizlenir. Yanlışta aynı soru kalır; doğruda yeni soru (mevcut akış).

## 4c.B — Ses (yalnızca kanca)

1. `geriBildirim` null değilse `YanlisGoster()` / doğru tarafta obje sesi için Paket 3 API’sine null-safe çağrı bırak.
2. Clip üretme, `PlayOneShot` gövdesi yazma, `SesYoneticisi` doldurma. Bunlar Mustafa Yiğit (Paket 3).
3. Clip yokken Console’da kırmızı hata olmasın.

## Tamamlandı kontrol listesi

- [ ] Yanlış tıklamada çarpı, tıklanan balonun üstünde
- [ ] Doğru tıklamada tik, tıklanan balonun üstünde
- [ ] Ses dosyası bu fazda bağlanmadı; çağrı null-safe
- [ ] Play: yanlışta soru aynı kalıyor, doğruda yeni soru geliyor
- [ ] Commit + push yapıldı

**Çıkış:** Tik / çarpı balonun üstünde. → Faz 5

---



# Faz 5 — Balon (şık) giriş animasyonu

**Amaç:** Yeni turda seçenekler birden belirmez; **ekranın altından** hedef slot pozisyonuna yükselir. Hızlar **hafif rastgele** farklarla (çok uçurmadan) daha doğal görünür.

## 5.A — Davranış

1. `YeniSoru` seçenekleri yerleştirirken: başlangıç Y = slot Y − ofset (ekran altı).
2. Her balon kendi hızıyla (ör. baz hız ± küçük `Random.Range`) slot Y’ye çıkar.
3. Yükseliş bitene kadar tıklama kilidi (`islemYapiliyor` veya ayrı `girisAnimasyonu`) — animasyon ortasında yanlış tıklama olmasın.
4. Animasyon bitince tıklama açılır.



## 5.B — Cursor (Plan Mode önerilir)

> `HarfSecmeYoneticisi` içinde yeni soru seçeneklerini anında teleport etmek yerine aşağıdan yukarı coroutine/lerp ile yükselt. Her balona hafif rastgele hız farkı ver. Animasyon süresince tıklamayı kilitle. AGENTS.md + MUSTAFA_UZ planına uy. Kod yazmadan önce kısa plan anlat / onay sonrası uygula.



## Tamamlandı kontrol listesi

- [ ] Yeni turda balonlar aşağıdan yükseliyor
- [ ] Hızlar arasında hafif rastgele fark var (aşırı dağınık değil)
- [ ] Yükseliş bitmeden tıklama işlenmiyor
- [ ] Doğru cevap sonrası yeni tur animasyonu da tutarlı
- [ ] Play’de mobil/tahta ölçeğinde ofset abartılı kaçmıyor
- [ ] Commit + push yapıldı

**Çıkış:** Doğal giriş animasyonu. → Faz 6

---



# Faz 6 — Paket 3 checkpoint (kod yazma yok)

**Amaç:** Ortak sistemler gelmeden entegrasyon fazına geçme. **Bu fazda yeni oyun kodu yazılmaz.**

Sorumlu: **Mustafa Yiğit Avan**. Sen checklist doldurursun; eksikse bekle / hatırlat.

## Kontrol edilecekler



### 6.1 Veri

- [ ] `HarfObjeVerisi` ScriptableObject var
- [ ] Harf asset’leri (hedef: A, E, I, İ, O, Ö, U, Ü) ve `dogruObjeler` listeleri



### 6.2 Script API’leri (isimler kılavuza uymalı)

- [ ] `SoruSecici` — `tumHarfler`, `YeniHarfSec()`
- [ ] `SkorYoneticisi` — `SkorEkle(int)`
- [ ] `GeriBildirimYoneticisi` — `DogruGoster()`, `YanlisGoster()` (ikon + **partikül** + **ses** alanları)
- [ ] `SesYoneticisi` — fon müzik; ayrıca soru/obje seslendirme için **ileride** kullanılacak public API’nin varlığı / taslak imza mutabakatı



### 6.3 Mutabakat

- [ ] Yiğit ile “API kilitlendi” notu **veya** tüm kutular dolu



## Tamamlandı kontrol listesi

- [ ] Yukarıdakiler yeşil **veya** yazılı mutabakat var
- [ ] Eksikler bu dosyaya not edildi
- [ ] Commit + push (not commit’i) yapıldı

**Çıkış şartı:** Yeşil olmadan Faz 7’ye geçme. → Faz 7

---



# Faz 7 — Ortak entegrasyon + ses kancaları

**Amaç:** Paket 3 bileşenlerine bağlan; ses/partikül için **null-safe çağrı noktaları** bırak. Clip üretmek / Inspector’a ses dosyası doldurmak senin final işin değil (Paket 3 + 6).

## 7.A — Yöneticiye eklenecek / bağlanacak alanlar (hedef isimler)


| Alan             | Tip                      | Not                                                                             |
| ---------------- | ------------------------ | ------------------------------------------------------------------------------- |
| `soruSecici`     | `SoruSecici`             | Hardcode deste yerine                                                           |
| `skorYoneticisi` | `SkorYoneticisi`         | Yerel `dogruSayisi` yerine veya yanında                                         |
| `geriBildirim`   | `GeriBildirimYoneticisi` | Tik/çarpı GO’larına ek / yerine `DogruGoster` / `YanlisGoster`                  |
| `sesYoneticisi`  | `SesYoneticisi`          | Soru değişince + (isteğe) seçenek tıklanınca — **Instance/alan null ise no-op** |




## 7.B — Ses kancası sözleşmesi (Paket 5 tarafı)

Çocuklar okumadığı için:

1. `YeniSoru` sonrası: soru sesi tetikle (ör. “Hangisinin baş harfi …?” / harf adı) — `sesYoneticisi != null` iken.
2. İsteğe bağlı: seçenek tıklanınca obje adı sesi — geri bildirimden önce veya birlikte; Yiğit’in API’sine uy.
3. Gerçek AI TTS clip dosyalarını **sen üretme**; sadece çağrıyı hazır tut.



## 7.C — Geri bildirim

- Doğru/yanlışta `geriBildirim.DogruGoster()` / `YanlisGoster()` çağır (null kontrolü).
- Sahne içi tik/çarpı ile çakışmayı planda seç: ya ortaka devret ya da ikisini kısa süre birlikte kullan (tercihen tek kaynak).



## 7.D — Cursor

Önce Plan Mode (yönetici büyük değişiklik). Onay sonrası tek oturumda entegrasyon.

## Unity Editor

1. Sahneye Paket 3 objelerini ekle / referansları sürükle.
2. Play: skor artıyor; doğru/yanlışta partikül+ses (clip’ler doluysa); clip boşsa hata fırlatmadan çalışıyor olmalı.



## Tamamlandı kontrol listesi

- [ ] Plan Mode onaylandı
- [ ] Inspector’da `soruSecici` / `skorYoneticisi` / `geriBildirim` / `sesYoneticisi` bağları var (veya bilinçli geçici null + log)
- [ ] Hardcode harf listesi yalnızca yedek veya kaldırıldı
- [ ] `YeniSoru` ses kancası null-safe
- [ ] Doğru/yanlışta `GeriBildirimYoneticisi` null-safe çağrılıyor
- [ ] Clip yokken Console’da kırmızı error yok
- [ ] Commit + push yapıldı

**Çıkış:** Ortak sistemlere bağlı oynanış. → Faz 8

---



# Faz 8 — Teslim (Paket 6’ya)

**Amaç:** Süleyman Öz’e entegrasyon notunu bırak; kendi checkbox’larını kapat.

## Teslim notu (kopyala-yapıştır)

```
Mini Oyun 2 (Mustafa Üz) teslim
- Branch: mustafauz/level2 → main PR
- Sahne: Assets/Scenes/HarfSecmeOyunu.unity
- Scriptler: HarfSecmeYoneticisi.cs, SecenekBalonu.cs
- Mekanik: 4 şık, 1 doğru + 3 çeldirici, 60 sn
- UI: mobil + akıllı tahta ölçeği hedeflendi
- Tema: arka plan + yazı renk/boyut/konum Inspector’dan
- Balon giriş: aşağıdan yükseliş
- Bitiş: sade (tebrik + yıldız + Doğru + Ana Menü \| Yeniden Dene \| Sonraki Level)
- Seslendirme: çağrı kancaları hazır; clip’ler Paket 3/6

Paket 6’dan beklenenler:
- [ ] Proje fontunun süre / skor / bitiş / başlık metinlerine uygulanması
- [ ] Ses clip’lerinin SesYoneticisi / GeriBildirim alanlarına bağlanması
- [ ] Avatar / menüden HarfSecmeOyunu’na SahneGecisi
- [ ] Build Settings son kontrolü (HarfSecmeOyunu + menü)
- [ ] Mobil + tahta çözünürlük smoke test
```



## Tamamlandı kontrol listesi

- [x] Sağ alt `OyunKarakteri` + doğru/yanlış tepki (kod)
- [ ] Play: sağ alt karakter; doğru mutlu+zıpla; yanlış üzgün
- [ ] Faz 0–7 ilgili maddeler bu dosyada işaretli
- [ ] Teslim notu Süleyman’a iletildi
- [ ] Commit + push + `main` PR açıldı
- [ ] Bilinen bug’lar aşağıdaki bölüme yazıldı

**Bilinen sorunlar:**

- (yoksa “yok” yaz)

---



## Hızlı referans — dosya yolları


| Ne             | Yol                                                     |
| -------------- | ------------------------------------------------------- |
| Yönetici       | `Assets/_Scripts/HarfSecmeOyunu/HarfSecmeYoneticisi.cs` |
| Seçenek        | `Assets/_Scripts/HarfSecmeOyunu/SecenekBalonu.cs`       |
| Sahne          | `Assets/Scenes/HarfSecmeOyunu.unity`                    |
| Art            | `Assets/_Art/HarfSecmeOyunu/`                           |
| Prefab (hedef) | `Assets/_Prefabs/HarfSecmeOyunu/`                       |
| Branch         | `mustafauz/level2`                                      |
| Ekip kuralları | `AGENTS.md`                                             |
| Bu plan        | `MUSTAFA_UZ_MINI_OYUN_2.md`                             |


---



## Kapsam dışı (bu pakette yapılmaz)


| İş                                                                   | Sahip paket                       |
| -------------------------------------------------------------------- | --------------------------------- |
| `HarfObjeVerisi` / `SoruSecici` / `SkorYoneticisi` script gövdesi    | Paket 3                           |
| AI ile soru/obje ses dosyası üretimi + `SesYoneticisi` çalma mantığı | Paket 3                           |
| Yanlış cevap SFX ve doğru objenin klibini çalma (`_Audio/Objeler/`)  | Paket 3 (Mustafa Yiğit)           |
| `GeriBildirimYoneticisi` partikül/ses component gövdesi              | Paket 3                           |
| Proje genel font atlas / tüm sahnelerde font unify                   | Paket 6                           |
| Menü ↔ oyun `SahneGecisi` buton ağı finali                           | Paket 6                           |
| Sağ alt köşe karakter (`OyunKarakteri`) + doğru/yanlış tepki         | Ortak + bu yönetici (bağlı)       |


> Plan notu (paket planı yazılırken): Paket 3’e “harf sorusu + obje adı seslendirme API’si”; Paket 6’ya “clip bağlama + çoklu çözünürlük smoke test” maddeleri eklenmeli.

