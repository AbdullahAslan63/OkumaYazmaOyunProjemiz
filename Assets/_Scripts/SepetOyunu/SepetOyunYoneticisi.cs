using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mini Oyun 1 beyni: süre, harf, 4 obje, bırakma değerlendirmesi, skor.
/// </summary>
public class SepetOyunYoneticisi : MonoBehaviour
{
    // Tek kopya — ObjeSurukleme buradan çağırır
    public static SepetOyunYoneticisi Instance;

    // Harf seçici (Paket 3)
    public SoruSecici soruSecici;

    // Skor sayacı (Paket 3)
    public SkorYoneticisi skorYoneticisi;

    // Doğru/yanlış ikon + ses (Paket 3)
    public GeriBildirimYoneticisi geriBildirim;

    // 4 balon kuyruğu (doğru cevapta geçiş animasyonu)
    public BalonKuyrugu balonKuyrugu;

    // Güneş + 12 ışın sayacı
    public GunesSayac gunesSayac;

    // Spawn şablonu (SpriteRenderer + Collider + ObjeSurukleme)
    public GameObject objePrefab;

    // Alt sıradaki 4 sabit slot
    public Transform[] objePozisyonlari;

    // Balondaki harf yazısı (dünya uzayı TMP) — kuyruk yoksa kullanılır
    public TextMeshPro harfRozeti;

    // Süre yazısı (UI) — güneş sayacı varken gizli kalabilir
    public TextMeshProUGUI sureYazisi;

    // Üst ortadaki puan yazısı (UI bar)
    public TextMeshProUGUI skorYazisi;

    // Bitiş paneli
    public GameObject bitisPaneli;

    // Yıldızların üstündeki tebrik yazısı
    public TextMeshProUGUI bitisTebrikYazisi;

    // Bitişte "Doğru: N" satırı (ortak sözleşme)
    public TextMeshProUGUI bitisSkorYazisi;

    // 3 yıldız Image (sarı / soluk)
    public Image[] bitisYildizlari;

    // Tekrar Dene butonu
    public Button tekrarDeneButonu;

    // Level ekranına dönen buton
    public Button anaMenuButonu;

    // Sonraki seviyeye giden buton
    public Button sonrakiLevelButonu;

    // Bitiş sonrası dönüş sahnesi
    public string anaMenuSahneAdi = "LevelEkranı";

    // Sonraki seviye sahnesi (L1 → HarfSecmeOyunu)
    public string sonrakiSahneAdi = "HarfSecmeOyunu";

    // Geri sayım (saniye) — 15 ışın × 4 sn = 60
    public float kalanSure = 60f;

    // Her doğru cevapta eklenecek puan
    public int dogruPuan = 1;

    // Prompt ile harf sesi arası nefes (sn) — Level 2 ile aynı
    public float sesArasiBosluk = 0.85f;

    // Bu turdaki soru kartı
    private HarfObjeVerisi aktifHarf;

    // Sahnedeki canlı objeler
    private readonly List<GameObject> aktifObjeler = new List<GameObject>();

    // Süre bitince false olur
    private bool oyunAktif = true;

    // Doğru sonrası yeni tur hazırlanırken çift bırakmayı engelle
    private bool islemKilitli;

    // Açılış öğreticisi bu sahne yüklemesinde gösterildi mi (Tekrar'da tekrarlanmaz)
    private bool ogreticiGosterildi;

    // Singleton ata
    private void Awake()
    {
        // İkinci kopya varsa yok et
        if (Instance != null && Instance != this)
        {
            // Fazla yönetici
            Destroy(gameObject);
            // Çık
            return;
        }

        // Tek örneği kaydet
        Instance = this;
    }

    // Yok olunca singleton temizle
    private void OnDestroy()
    {
        // Bu kopya aktifse temizle
        if (Instance == this)
        {
            // Referansı bırak
            Instance = null;
        }
    }

    // İlk turu başlat
    private void Start()
    {
        // Level 1 fon müziği (clip'li yönetici + loop)
        SesYoneticisi ses = SesYoneticisi.GarantiEt();
        if (ses != null)
        {
            ses.SahneMuziginiAyarla("SepetOyunu");
        }

        // Bitiş paneli kapalı
        if (bitisPaneli != null)
        {
            bitisPaneli.SetActive(false);
        }

        // Tekrar Dene bağla
        if (tekrarDeneButonu != null)
        {
            tekrarDeneButonu.onClick.RemoveListener(TekrarOyna);
            tekrarDeneButonu.onClick.AddListener(TekrarOyna);
        }

        // Ana menü (Level ekranı) bağla
        if (anaMenuButonu != null)
        {
            anaMenuButonu.onClick.RemoveListener(AnaMenuyeDon);
            anaMenuButonu.onClick.AddListener(AnaMenuyeDon);
        }

        // Sonraki level bağla
        if (sonrakiLevelButonu != null)
        {
            sonrakiLevelButonu.onClick.RemoveListener(SonrakiSeviyeyeGit);
            sonrakiLevelButonu.onClick.AddListener(SonrakiSeviyeyeGit);
        }

        // Güneş sayacı: callback bağla; Baslat prompt sonrası (OyunBaslat)
        if (gunesSayac != null)
        {
            gunesSayac.SureBitti = OyunuBitir;
        }

        // Skoru sıfırla
        if (skorYoneticisi != null)
        {
            skorYoneticisi.SkoruSifirla();
        }

        // Puan yazısını 0 yap
        SkorYazisiniGuncelle();
        // Süre yazısını doldur
        SureYazisiniGuncelle();
        // Prompt + ilk tur
        StartCoroutine(OyunBaslat());
    }

    /// <summary>Açılış / Tekrar: Hangisinin prompt → nefes → ilk tur (+ güneş).</summary>
    private IEnumerator OyunBaslat()
    {
        islemKilitli = true;
        oyunAktif = true;

        if (OyunKarakteri.Instance != null)
        {
            OyunKarakteri.Instance.NormalPoz();
        }

        SesYoneticisi ses = SesYoneticisi.GarantiEt();
        float promptSure = 0f;
        if (ses != null)
        {
            promptSure = ses.SoruPromptSesiCal();
        }

        if (promptSure <= 0f)
        {
            promptSure = 1.2f;
        }

        yield return new WaitForSeconds(promptSure);
        yield return new WaitForSeconds(sesArasiBosluk);

        // İlk tur: harf + objeler gelir, süre henüz 60'ta bekler
        YeniTurBaslat();

        // Öğretici: sahne açılışında bir kez (Tekrar'da gösterilmez); süre ondan sonra başlar
        if (!ogreticiGosterildi)
        {
            ogreticiGosterildi = true;
            OgreticiAdimi adim;
            if (OgreticiAdimiHazirla(out adim))
            {
                islemKilitli = true;
                yield return OgreticiYoneticisi.GarantiEt().Oynat(adim);
                islemKilitli = false;
            }
        }

        // Süre öğretici bitince başlar (Level 2 parity)
        if (gunesSayac != null)
        {
            gunesSayac.SureBitti = OyunuBitir;
            gunesSayac.Baslat();
        }
    }

    /// <summary>Öğretici adımı: doğru objeden balona sürükle-bırak. Obje veya balon yoksa false.</summary>
    private bool OgreticiAdimiHazirla(out OgreticiAdimi adim)
    {
        adim = default(OgreticiAdimi);
        GameObject balon = GameObject.FindGameObjectWithTag("Balon");
        if (balon == null || aktifHarf == null)
        {
            return false;
        }

        for (int i = 0; i < aktifObjeler.Count; i++)
        {
            GameObject nesne = aktifObjeler[i];
            if (nesne == null)
            {
                continue;
            }

            ObjeSurukleme surukle = nesne.GetComponent<ObjeSurukleme>();
            if (surukle != null && surukle.dogruHarf == aktifHarf.harf)
            {
                adim = OgreticiAdimi.Surukle(
                    OgreticiYoneticisi.EkranNoktasi(nesne),
                    OgreticiYoneticisi.EkranNoktasi(balon));
                return true;
            }
        }

        return false;
    }

    // Her karede süre say (güneş yoksa yedek)
    private void Update()
    {
        if (!oyunAktif)
        {
            return;
        }

        // Güneş sayacı varsa o yönetir
        if (gunesSayac != null)
        {
            return;
        }

        kalanSure -= Time.deltaTime;
        SureYazisiniGuncelle();
        if (kalanSure <= 0f)
        {
            kalanSure = 0f;
            OyunuBitir();
        }
    }

    /// <summary>Tekrar Dene: skoru sıfırlayıp prompt + yeni tur.</summary>
    public void TekrarOyna()
    {
        if (bitisPaneli != null)
        {
            bitisPaneli.SetActive(false);
        }

        DuraklatmaMenusu.ButonuGoster();
        // Oyun HUD'unu geri aç
        OyunHudunuAyarla(true);

        if (skorYoneticisi != null)
        {
            skorYoneticisi.SkoruSifirla();
        }

        SkorYazisiniGuncelle();
        kalanSure = 60f;
        oyunAktif = true;
        islemKilitli = false;

        // Güneş prompt bitince OyunBaslat içinde Baslatılır
        if (gunesSayac != null)
        {
            gunesSayac.SureBitti = OyunuBitir;
            gunesSayac.Durdur();
        }

        SureYazisiniGuncelle();
        if (OyunKarakteri.Instance != null)
        {
            OyunKarakteri.Instance.NormalPoz();
        }

        StopAllCoroutines();
        if (OgreticiYoneticisi.Instance != null) OgreticiYoneticisi.Instance.Durdur();
        StartCoroutine(OyunBaslat());
    }

    /// <summary>Level ekranına döner.</summary>
    public void AnaMenuyeDon()
    {
        // Hedef boşsa dokunma
        if (string.IsNullOrEmpty(anaMenuSahneAdi))
        {
            return;
        }

        // Level seçim sahnesini perdeyle aç
        SahneGecisi.Git(anaMenuSahneAdi);
    }

    /// <summary>Sonraki seviye sahnesini açar.</summary>
    public void SonrakiSeviyeyeGit()
    {
        // Hedef boşsa dokunma
        if (string.IsNullOrEmpty(sonrakiSahneAdi))
        {
            return;
        }

        // Sonraki mini oyun / level ekranı perdeyle
        SahneGecisi.Git(sonrakiSahneAdi);
    }

    /// <summary>Yeni harf seçer, objeleri yeniden dizer (ilk tur / animasyonsuz).</summary>
    public void YeniTurBaslat()
    {
        // Oyun bittiyse tur açma
        if (!oyunAktif)
        {
            // Çık
            return;
        }

        // Köşe karakteri normal poz
        if (OyunKarakteri.Instance != null)
        {
            OyunKarakteri.Instance.NormalPoz();
        }

        // Kilidi aç (yeni turda bırakmaya izin)
        islemKilitli = false;
        // Harf seçici yoksa uyarı
        if (soruSecici == null)
        {
            // Eksik bağ
            Debug.LogWarning("SepetOyunYoneticisi: soruSecici yok.");
            // Çık
            return;
        }

        // Rastgele (mümkünse farklı) harf
        aktifHarf = soruSecici.YeniHarfSec();
        // Kart gelmediyse çık
        if (aktifHarf == null)
        {
            // Veri yok
            Debug.LogWarning("SepetOyunYoneticisi: harf seçilemedi.");
            // Çık
            return;
        }

        // Harfi ana balona yaz
        HarfiBalonaYaz(aktifHarf.harf);
        // Eski objeleri sil
        ObjeleriTemizle();
        // Yeni 4 objeyi üret
        ObjeleriOlustur();
        // Harfi seslendir
        HarfSesiniCal();
    }

    // Harfi kuyruk veya rozete yazar
    private void HarfiBalonaYaz(char harf)
    {
        // Kuyruk varsa onun API'si
        if (balonKuyrugu != null)
        {
            balonKuyrugu.HarfiAyarla(harf);
            // Referansı güncel tut
            harfRozeti = balonKuyrugu.HarfRozeti;
            return;
        }

        // Eski tek rozet yolu
        if (harfRozeti != null)
        {
            harfRozeti.text = harf.ToString();
            harfRozeti.ForceMeshUpdate();
        }
    }

    // Doğru cevap: balon geçişi + yeni objeler
    private IEnumerator DogruTurGecisi()
    {
        // Objeleri hemen kaldır (balon animasyonu sırasında sürüklenmesin)
        ObjeleriTemizle();
        // Yeni harf seç
        if (soruSecici != null)
        {
            aktifHarf = soruSecici.YeniHarfSec();
        }

        // Harf yoksa yine de kilidi aç
        if (aktifHarf == null)
        {
            islemKilitli = false;
            yield break;
        }

        // Kuyruk animasyonu
        if (balonKuyrugu != null)
        {
            yield return balonKuyrugu.DogruSonrasiGecis(aktifHarf.harf);
            harfRozeti = balonKuyrugu.HarfRozeti;
        }
        else
        {
            // Animasyonsuz harf
            HarfiBalonaYaz(aktifHarf.harf);
        }

        // Yeni tur objeleri
        ObjeleriOlustur();
        // Yeni harfi seslendir
        HarfSesiniCal();
        // Bırakmaya izin
        islemKilitli = false;
    }

    /// <summary>
    /// Ana balona dokununca harf sesini yeniden çalar (UX-3). Öğretici, geri bildirim ya da
    /// oyun sonu sırasında kabul etmez.
    /// </summary>
    public bool SoruyuTekrarla()
    {
        if (!oyunAktif || islemKilitli || aktifHarf == null)
        {
            return false;
        }

        if (SesYoneticisi.Instance != null && SesYoneticisi.Instance.HarfSesiCaliyor)
        {
            return false;
        }

        HarfSesiniCal();
        return true;
    }

    /// <summary>Aktif harfi bir kez seslendirir (null-safe).</summary>
    private void HarfSesiniCal()
    {
        if (aktifHarf == null)
        {
            return;
        }

        if (SesYoneticisi.Instance != null)
        {
            SesYoneticisi.Instance.HarfSesiCal(aktifHarf.harf);
        }
    }

    /// <summary>1 doğru + 3 çeldiriciyi karıştırıp slotlara koyar.</summary>
    public void ObjeleriOlustur()
    {
        // Prefab veya harf yoksa üretme
        if (objePrefab == null || aktifHarf == null)
        {
            // Eksik
            Debug.LogWarning("SepetOyunYoneticisi: prefab veya aktif harf yok.");
            // Çık
            return;
        }

        // Slot dizisi yoksa çık
        if (objePozisyonlari == null || objePozisyonlari.Length == 0)
        {
            // Pozisyon eksik
            Debug.LogWarning("SepetOyunYoneticisi: objePozisyonlari boş.");
            // Çık
            return;
        }

        // Bu turda seçilecek sprite + harf
        List<ObjeSecimi> secimler = new List<ObjeSecimi>(4);
        // Doğru harften bir sprite
        Sprite dogruSprite = RastgeleSprite(aktifHarf, secimler);
        // Doğru sprite varsa ekle
        if (dogruSprite != null)
        {
            // Doğru seçenek
            secimler.Add(new ObjeSecimi { sprite = dogruSprite, harf = aktifHarf.harf, ad = dogruSprite.name });
        }

        // Diğer harflerden çeldirici topla
        if (soruSecici.tumHarfler != null)
        {
            // Aday harf listesi
            List<HarfObjeVerisi> diger = new List<HarfObjeVerisi>();
            // Tüm kartları dolaş
            for (int i = 0; i < soruSecici.tumHarfler.Length; i++)
            {
                // Boş veya aktif kartı atla
                HarfObjeVerisi kart = soruSecici.tumHarfler[i];
                if (kart == null || kart == aktifHarf)
                {
                    // Sonraki
                    continue;
                }

                // Çeldirici adayı
                diger.Add(kart);
            }

            // Çeldirici sırasını karıştır
            Karistir(diger);
            // 4 slot dolana kadar ekle
            for (int i = 0; i < diger.Count && secimler.Count < 4; i++)
            {
                // Bu harften kullanılmamış sprite
                Sprite celdirici = RastgeleSprite(diger[i], secimler);
                // Yoksa atla
                if (celdirici == null)
                {
                    // Sonraki harf
                    continue;
                }

                // Çeldiriciyi ekle
                secimler.Add(new ObjeSecimi { sprite = celdirici, harf = diger[i].harf, ad = celdirici.name });
            }
        }

        // Slot sırasını karıştır (doğru hep aynı yerde olmasın)
        Karistir(secimler);
        // Her seçimi bir slota koy
        for (int i = 0; i < secimler.Count && i < objePozisyonlari.Length; i++)
        {
            // Slot boşsa atla
            Transform slot = objePozisyonlari[i];
            if (slot == null)
            {
                // Sonraki slot
                continue;
            }

            // Prefab'tan örnek
            GameObject go = Instantiate(objePrefab, slot.position, Quaternion.identity);
            // Aktif olsun
            go.SetActive(true);
            // İsim = sprite adı
            go.name = secimler[i].ad;
            // Çiziciyi bul
            SpriteRenderer cizici = go.GetComponent<SpriteRenderer>();
            // Sprite ata
            if (cizici != null)
            {
                // Görsel
                cizici.sprite = secimler[i].sprite;
                // Balonun üstünde çiz
                cizici.sortingOrder = 5;
            }

            // Collider'ı sprite'a oturt
            BoxCollider2D kutu = go.GetComponent<BoxCollider2D>();
            if (kutu != null && secimler[i].sprite != null)
            {
                // Trigger değil
                kutu.isTrigger = false;
                // Boyut
                kutu.size = secimler[i].sprite.bounds.size;
                // Pivot kayması
                kutu.offset = secimler[i].sprite.bounds.center;
            }

            // Sürükleme bileşeni
            ObjeSurukleme suruk = go.GetComponent<ObjeSurukleme>();
            // Yoksa ekle
            if (suruk == null)
            {
                // Sürükleme
                suruk = go.AddComponent<ObjeSurukleme>();
            }

            // Obje adı
            suruk.objeAdi = secimler[i].ad;
            // Baş harf
            suruk.dogruHarf = secimler[i].harf;
            // Slot ölçeğine göre görseli sığdır
            if (cizici != null && cizici.sprite != null)
            {
                // Hedef dünya boyutu (slot scale veya sabit)
                float hedef = slot.localScale.x > 0.01f ? slot.localScale.x : 1.6f;
                // Sprite'ın en uzun kenarı
                float uzun = Mathf.Max(cizici.sprite.bounds.size.x, cizici.sprite.bounds.size.y);
                // Ölçek
                float olcek = uzun > 0.001f ? hedef / uzun : 1f;
                // Uygula
                go.transform.localScale = new Vector3(olcek, olcek, 1f);
                // Merkezi slota oturt
                Vector3 kayma = Vector3.Scale(cizici.sprite.bounds.center, go.transform.localScale);
                Vector3 konum = slot.position - kayma;
                konum.z = 0f;
                go.transform.position = konum;
            }

            // Başlangıç konumunu şimdi kaydet (Start'tan önce de güvenli)
            suruk.BaslangiciKaydet();

            // Beyaz soft halo — sprite'ı tam çevreler
            int objeOrder = cizici != null ? cizici.sortingOrder : 5;
            YumusakPariltiYardimcisi.ObjeHalosuEkle(cizici, "ObjePariltisi", 1.32f, Color.white);
            // Obje çevresinde hafif sparkle
            float sparkleR = 0.45f;
            if (cizici != null && cizici.sprite != null)
            {
                Bounds sb = cizici.sprite.bounds;
                sparkleR = Mathf.Max(sb.size.x, sb.size.y) * 0.55f;
            }

            OrtamPariltilari.GarantiEt(
                go.transform,
                "ObjeOrtamPariltilari",
                sparkleR,
                2.5f,
                objeOrder + 1,
                false);

            // Listeye ekle
            aktifObjeler.Add(go);
        }
    }

    /// <summary>Balona bırakılan objeyi değerlendirir.</summary>
    public void ObjeBirakildi(ObjeSurukleme obje)
    {
        // Boş referans
        if (obje == null)
        {
            // Çık
            return;
        }

        // Oyun bitti veya işlem kilitliyse yok say
        if (!oyunAktif || islemKilitli || aktifHarf == null)
        {
            // Objeyi yuvasına gönder
            obje.BaslangicaDon();
            // Çık
            return;
        }

        // Harf birebir eşleşiyor mu (İ / I ayrı kalsın)
        bool dogru = obje.dogruHarf == aktifHarf.harf;

        // Doğru cevap
        if (dogru)
        {
            // Çift tetiklemeyi kes
            islemKilitli = true;
            // Puan ekle
            if (skorYoneticisi != null)
            {
                // dogruPuan kadar (varsayılan 1)
                skorYoneticisi.SkorEkle(dogruPuan);
            }

            // Puan yazısını güncelle
            SkorYazisiniGuncelle();
            // Tik animasyonu + ses
            if (geriBildirim != null)
            {
                // correct_check
                geriBildirim.DogruGoster();
            }

            // Mutlu poz + zıpla
            if (OyunKarakteri.Instance != null)
            {
                OyunKarakteri.Instance.DogruTepki();
            }

            // Obje adı sesi + süre duraklatma, sonra yeni tur
            Sprite objeSprite = ObjeSpriteAl(obje);
            StartCoroutine(DogruCevapSureci(objeSprite));
        }
        else
        {
            // Yanlışta da kısa süre duraklat
            StartCoroutine(YanlisCevapSureci(obje));
        }
    }

    /// <summary>Doğru: obje sesi bitene kadar güneş durur, sonra balon geçişi.</summary>
    private IEnumerator DogruCevapSureci(Sprite objeSprite)
    {
        if (gunesSayac != null)
        {
            gunesSayac.Duraklat();
        }

        float objeSure = 0f;
        if (SesYoneticisi.Instance != null)
        {
            objeSure = SesYoneticisi.Instance.ObjeSesiCal(objeSprite);
        }

        float geriSure = 1.5f;
        if (geriBildirim != null)
        {
            geriSure = geriBildirim.gosterimSuresi;
        }

        yield return new WaitForSeconds(Mathf.Max(objeSure, geriSure, 1.2f));

        // Geri bildirim bitti: normal poz
        if (OyunKarakteri.Instance != null)
        {
            OyunKarakteri.Instance.NormalPoz();
        }

        // Balon geçişi bitene kadar güneş duraklatık kalsın
        yield return DogruTurGecisi();

        if (gunesSayac != null && oyunAktif)
        {
            gunesSayac.DevamEt();
        }
    }

    /// <summary>Yanlış: çarpı + süre duraklat; obje yuvaya döner.</summary>
    private IEnumerator YanlisCevapSureci(ObjeSurukleme obje)
    {
        islemKilitli = true;
        if (gunesSayac != null)
        {
            gunesSayac.Duraklat();
        }

        if (geriBildirim != null)
        {
            geriBildirim.YanlisGoster();
        }

        // Üzgün poz
        if (OyunKarakteri.Instance != null)
        {
            OyunKarakteri.Instance.YanlisTepki();
        }

        if (obje != null)
        {
            obje.BaslangicaDon();
        }

        float geriSure = 0.6f;
        if (geriBildirim != null)
        {
            geriSure = Mathf.Max(0.6f, geriBildirim.gosterimSuresi);
        }

        yield return new WaitForSeconds(geriSure);

        if (OyunKarakteri.Instance != null)
        {
            OyunKarakteri.Instance.NormalPoz();
        }

        if (gunesSayac != null && oyunAktif)
        {
            gunesSayac.DevamEt();
        }

        islemKilitli = false;
    }

    /// <summary>Objenin SpriteRenderer sprite'ını alır.</summary>
    private static Sprite ObjeSpriteAl(ObjeSurukleme obje)
    {
        if (obje == null)
        {
            return null;
        }

        SpriteRenderer sr = obje.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            return sr.sprite;
        }

        sr = obje.GetComponentInChildren<SpriteRenderer>();
        return sr != null ? sr.sprite : null;
    }

    /// <summary>Süreyi durdurur, objeleri temizler, bitiş panelini açar.</summary>
    public void OyunuBitir()
    {
        // Zaten bittiyse tekrar etme
        if (!oyunAktif)
        {
            return;
        }

        oyunAktif = false;
        islemKilitli = true;
        kalanSure = 0f;
        DuraklatmaMenusu.OyunuKapatti();
        SureYazisiniGuncelle();

        if (gunesSayac != null)
        {
            gunesSayac.Durdur();
        }

        ObjeleriTemizle();
        BitisPaneliniGoster();

        // Game over panelinde Level 1 fon müziği loop ile çalmaya devam etsin
        if (SesYoneticisi.Instance != null)
        {
            SesYoneticisi.Instance.OyunMuziginiSurdur();
        }

        Debug.Log("SepetOyunu bitti. Skor: " + (skorYoneticisi != null ? skorYoneticisi.skor : 0));
    }

    // Yıldızlar + tebrik yazısı + Tekrar Dene paneli
    private void BitisPaneliniGoster()
    {
        // Sol üst puan / güneş HUD bitişte gizlensin
        OyunHudunuAyarla(false);

        if (bitisPaneli != null)
        {
            bitisPaneli.SetActive(true);
            bitisPaneli.transform.SetAsLastSibling();
        }

        int puan = skorYoneticisi != null ? skorYoneticisi.skor : 0;

        // Kısa, çocuk dostu tebrik (düz metin)
        if (bitisTebrikYazisi != null)
        {
            bitisTebrikYazisi.text = TebrikMetni(puan);
            bitisTebrikYazisi.gameObject.SetActive(true);
            // Eski eğri yazı bileşeni varsa kapat
            EgimliYazi egim = bitisTebrikYazisi.GetComponent<EgimliYazi>();
            if (egim != null)
                egim.enabled = false;
        }

        // Ortak sözleşme: Doğru: N
        if (bitisSkorYazisi != null)
        {
            bitisSkorYazisi.text = "Doğru: " + puan;
            bitisSkorYazisi.gameObject.SetActive(true);
        }

        // Ortak yıldız tablosu (0→0, 1→1, 2–4→2, ≥5→3)
        int sariYildiz = YildizHesaplayici.Hesapla(puan);

        // Seviye 1 (Sepet) en iyi yıldızını kalıcı kaydet (0 yıldız kayıt değiştirmez)
        SeviyeIlerleme.KaydetYildiz(1, sariYildiz);

        // 0 yıldız: Sonraki gizli, Tekrar öne çıkar
        SonucButonlari.Ayarla(tekrarDeneButonu, sonrakiLevelButonu,
            YildizHesaplayici.SeviyeGecildiMi(sariYildiz));

        // ≥2 yıldızda kutlama zıplaması; aksi halde nötr poz
        if (OyunKarakteri.Instance != null)
        {
            if (sariYildiz >= 2)
                OyunKarakteri.Instance.DogruTepki();
            else
                OyunKarakteri.Instance.NormalPoz();
        }


        if (bitisYildizlari == null)
        {
            return;
        }

        // Yanan: kendi renkleri; sönük: küçük koyu siluet (yalnız renge bağlı değil) [UX-20]
        SonucKarti.YildizlariBoya(bitisYildizlari, sariYildiz);
        // Konturlar gösterirken: sahnedeki kartta font ataması önceki konturu sıfırlayabiliyor
        SonucKarti.KonturlariUygula(bitisTebrikYazisi, bitisSkorYazisi);

        // Yıldızlar sırayla büyür, her birinde patlama; 2+ yıldızda konfeti
        EfektYoneticisi efekt = EfektYoneticisi.GarantiEt();
        if (efekt != null)
        {
            efekt.YildizKutlamasi(bitisYildizlari, sariYildiz);
        }
    }

    /// <summary>Skora göre kısa tebrik (0 doğru → teşvik).</summary>
    private static string TebrikMetni(int puan)
    {
        if (puan <= 0) return "Tekrar dene!";
        int y = YildizHesaplayici.Hesapla(puan);
        if (y >= 3) return "Süper!";
        if (y == 2) return "Aferin!";
        return "Güzel!";
    }

    /// <summary>Puan barı / güneş gibi oyun HUD'unu aç-kapa.</summary>
    private void OyunHudunuAyarla(bool acik)
    {
        if (skorYazisi != null)
        {
            Transform bar = skorYazisi.transform.parent;
            if (bar != null && bar.name == "PuanBari")
                bar.gameObject.SetActive(acik);
            else
                skorYazisi.gameObject.SetActive(acik);
        }

        if (gunesSayac != null)
            gunesSayac.gameObject.SetActive(acik);
    }

    // Canlı objeleri yok et
    private void ObjeleriTemizle()
    {
        // Listedeki her obje
        for (int i = 0; i < aktifObjeler.Count; i++)
        {
            // Null değilse sil
            if (aktifObjeler[i] != null)
            {
                // Yok et
                Destroy(aktifObjeler[i]);
            }
        }

        // Listeyi boşalt
        aktifObjeler.Clear();
    }

    // Süre yazısını mm:ss veya sn olarak yaz
    private void SureYazisiniGuncelle()
    {
        // Yazı yoksa çık
        if (sureYazisi == null)
        {
            // UI yok
            return;
        }

        // Kalan saniye (aşağı yuvarla, negatif olmasın)
        int sn = Mathf.Max(0, Mathf.CeilToInt(kalanSure));
        // Dakika
        int dk = sn / 60;
        // Saniye
        int kalan = sn % 60;
        // 01:00 biçimi
        sureYazisi.text = dk.ToString("00") + ":" + kalan.ToString("00");
    }

    // Üst bar ve geri bildirim skor yazısını güncelle
    private void SkorYazisiniGuncelle()
    {
        // Güncel skor
        int skor = skorYoneticisi != null ? skorYoneticisi.skor : 0;
        // Üst orta bar
        if (skorYazisi != null)
        {
            // Doğru: N (Level 2 ve bitiş kartıyla aynı terim) [UX-15]
            skorYazisi.text = "Doğru: " + skor;
        }

        // Geri bildirimdeki yazı (varsa)
        if (geriBildirim != null)
        {
            // Doğru: N
            geriBildirim.SkorYazisiniGuncelle(skor);
        }
    }

    // Karttan listede olmayan rastgele sprite
    private Sprite RastgeleSprite(HarfObjeVerisi kart, List<ObjeSecimi> kullanilan)
    {
        // Kart boşsa
        if (kart == null || kart.dogruObjeler == null)
        {
            // Yok
            return null;
        }

        // Adaylar
        List<Sprite> adaylar = new List<Sprite>();
        // Diziyi dolaş
        for (int i = 0; i < kart.dogruObjeler.Length; i++)
        {
            // Sprite
            Sprite s = kart.dogruObjeler[i];
            // Boşsa atla
            if (s == null)
            {
                // Sonraki
                continue;
            }

            // Daha önce seçildiyse atla
            if (ListedeVar(kullanilan, s))
            {
                // Tekrar yok
                continue;
            }

            // Aday
            adaylar.Add(s);
        }

        // Aday yoksa
        if (adaylar.Count == 0)
        {
            // Null
            return null;
        }

        // Rastgele biri
        return adaylar[Random.Range(0, adaylar.Count)];
    }

    // Sprite listede var mı
    private bool ListedeVar(List<ObjeSecimi> liste, Sprite sprite)
    {
        // Dolaş
        for (int i = 0; i < liste.Count; i++)
        {
            // Aynı görsel
            if (liste[i].sprite == sprite)
            {
                // Var
                return true;
            }
        }

        // Yok
        return false;
    }

    // Fisher-Yates karıştırma
    private void Karistir<T>(List<T> liste)
    {
        // Sondan başa
        for (int i = liste.Count - 1; i > 0; i--)
        {
            // Rastgele indeks
            int j = Random.Range(0, i + 1);
            // Takas
            T gecici = liste[i];
            liste[i] = liste[j];
            liste[j] = gecici;
        }
    }

    // Spawn seçimi
    private struct ObjeSecimi
    {
        // Görsel
        public Sprite sprite;
        // Baş harf
        public char harf;
        // Obje adı
        public string ad;
    }
}
