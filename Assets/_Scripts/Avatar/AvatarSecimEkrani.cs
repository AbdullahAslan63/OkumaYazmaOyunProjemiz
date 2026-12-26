using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Menüdeki tek kıyafet satırı: ok, seçili parçanın simgesi, ok.</summary>
public class GardiropSatiri
{
    public Yuva yuva;
    public GameObject kok;
    public CanvasGroup grup;
    public Button kutu;
    public Image simge;
    public GameObject yok;
    public Button onceki;
    public Button sonraki;
}

/// <summary>
/// Ana menü: karakter seçimi, kıyafet satırları, kaydetme, BAŞLA ve Çıkış.
/// Görünüm AvatarSahneKurucu ile kurulur.
/// </summary>
public class AvatarSecimEkrani : MonoBehaviour
{
    // Görünümü yenilemek için referans
    public AvatarGorunumu avatarGorunumu;

    // Devam butonu hedef sahnesi
    public string sonrakiSahneAdi = "LevelEkranı";

    // Play'de UI bir kez kurulunca tekrar yıkılmasın
    [System.NonSerialized] public bool playDuzeniKuruldu;

    // Kurucunun doldurduğu parçalar
    [System.NonSerialized] public List<GardiropSatiri> satirlar = new List<GardiropSatiri>();
    [System.NonSerialized] public RectTransform solPanel;
    [System.NonSerialized] public RectTransform sagPanel;
    [System.NonSerialized] public KarakterResmi[] portreler;
    [System.NonSerialized] public GameObject[] portreHalkalari;
    [System.NonSerialized] public RectTransform kaydetButon;
    [System.NonSerialized] public RectTransform rafButon;
    [System.NonSerialized] public Transform oynaButon;
    [System.NonSerialized] public KayitRafi raf;
    [System.NonSerialized] public ParcaSecici secici;

    // Ayakların ekran altından yüksekliği ve karakterin en büyük boyu (tuval birimi)
    const float AyakKenari = 178f;
    const float EnBuyukBoy = 640f;

    static readonly Color BosSimge = new Color(0.45f, 0.36f, 0.26f, 0.28f);

    // Karakterin durduğu yer; karakter değişince buraya kayar
    Vector3 karakterTaban;
    bool tabanHazir;
    Coroutine kayma;

    // BAŞLA kutlaması sürerken ikinci tıklama yok
    bool gecisSuruyor;

    static AvatarYoneticisi Yonetici => AvatarYoneticisi.Instance;

    private void Awake()
    {
        AvatarSahneKurucu.MevcutCanvasaDolapUygula(this);
    }

    private void Start()
    {
        // Awake atlanırsa (scene reload kapalı vb.) menü yine kurulsun
        AvatarSahneKurucu.MevcutCanvasaDolapUygula(this);
        if (avatarGorunumu == null)
            avatarGorunumu = Object.FindAnyObjectByType<AvatarGorunumu>();
        KarakteriYerlestir();
        // BAŞLA sonrası menüye dönüşte mutlu/üzgün takılı kalmasın
        if (Yonetici != null)
            Yonetici.IfadeSec(0);
        Yenile();
    }

    /// <summary>Ayakları portre şeridinin üstüne koyar, boyu ekrana göre ayarlar.</summary>
    void KarakteriYerlestir()
    {
        Camera cam = Camera.main;
        if (avatarGorunumu == null || cam == null || !cam.orthographic)
            return;

        Canvas.ForceUpdateCanvases();
        float tuvalBoyu = ((RectTransform)transform).rect.height;
        if (tuvalBoyu < 1f)
            tuvalBoyu = 1080f;
        float birim = cam.orthographicSize * 2f / tuvalBoyu;

        karakterTaban = new Vector3(
            cam.transform.position.x,
            cam.transform.position.y - cam.orthographicSize + AyakKenari * birim,
            0f);
        tabanHazir = true;

        avatarGorunumu.hedefZeminY = 0f;
        avatarGorunumu.hedefGovdeYuksekligi = Mathf.Min(EnBuyukBoy, tuvalBoyu - AyakKenari * 2f) * birim;
        avatarGorunumu.transform.position = karakterTaban;
        avatarGorunumu.Guncelle();
    }

    /// <summary>Satırları ve portreleri seçili karaktere göre tazeler.</summary>
    public void Yenile()
    {
        if (Yonetici == null)
            return;

        int karakter = Yonetici.seciliHayvanIndex;
        Kiyafet kiyafet = Yonetici.GuncelKiyafet;

        int sagSatir = 0;
        foreach (GardiropSatiri satir in satirlar)
        {
            YuvaDurumu durum = Gardirop.Durum(karakter, kiyafet, satir.yuva);
            satir.kok.SetActive(durum != YuvaDurumu.Gizli);
            if (durum == YuvaDurumu.Gizli)
                continue;
            if (satir.kok.transform.parent == sagPanel)
                sagSatir++;

            satir.grup.alpha = durum == YuvaDurumu.Acik ? 1f : 0.35f;
            satir.onceki.interactable = durum != YuvaDurumu.Kapali;
            satir.sonraki.interactable = durum != YuvaDurumu.Kapali;
            satir.kutu.interactable = durum != YuvaDurumu.Kapali;

            string parca = kiyafet.Al(satir.yuva);
            bool bos = parca == "";
            // Boş satır: koyu yuva, ne konacağını gösteren soluk gölge ve "yok" işareti
            if (bos)
                parca = Gardirop.Secenekler(karakter, kiyafet, satir.yuva)[1];
            satir.simge.sprite = Resources.Load<Sprite>(Gardirop.SimgeYolu(satir.yuva, parca));
            satir.simge.color = bos ? BosSimge : Color.white;
            satir.kutu.image.color = bos ? AvatarSahneKurucu.Yuvacik : Color.white;
            satir.yok.SetActive(bos);
        }

        // Elbise satırı olmayan karakterde sağ panel 3 satıra kısalır
        if (sagPanel != null)
            sagPanel.sizeDelta = AvatarSahneKurucu.PanelBoyutu(sagSatir);
        if (secici != null)
            secici.Yenile(karakter, kiyafet);

        if (portreler == null)
            return;
        for (int i = 0; i < portreler.Length; i++)
        {
            portreler[i].Goster(i, Yonetici.Defter.Guncel(i));
            portreHalkalari[i].SetActive(i == karakter);
        }
    }

    public void ParcaDegistir(Yuva yuva, int yon)
    {
        if (Yonetici == null) return;
        Yonetici.ParcaDegistir(yuva, yon);
        Yenile();
    }

    /// <summary>Satırdaki resim: o yuvanın bütün parçalarını panelin yerinde açar.</summary>
    public void SeciciAc(Yuva yuva)
    {
        if (Yonetici == null) return;
        GardiropSatiri satir = satirlar.Find(s => s.yuva == yuva);
        secici.Ac(yuva, (RectTransform)satir.kok.transform.parent);
        secici.Yenile(Yonetici.seciliHayvanIndex, Yonetici.GuncelKiyafet);
    }

    public void ParcaSec(Yuva yuva, string parca)
    {
        if (Yonetici == null) return;
        Yonetici.ParcaGiy(yuva, parca);
        Yenile();
    }

    public void KarakterSec(int karakter)
    {
        if (Yonetici == null || Yonetici.seciliHayvanIndex == karakter) return;
        float yon = karakter > Yonetici.seciliHayvanIndex ? 1f : -1f;
        Yonetici.HayvanSec(karakter);
        Yenile();
        Kaydir(yon);
    }

    /// <summary>Kalp düğmesi: görünümü rafa koyar; raf doluysa yer seçtirir.</summary>
    public void Kaydet()
    {
        if (Yonetici == null) return;
        if (Yonetici.Defter.Ekle(Yonetici.seciliHayvanIndex) < 0)
        {
            RafiGoster(true);
            return;
        }
        Yonetici.Kaydet();
        KayitKutlamasi();
    }

    public void RafiAc()
    {
        RafiGoster(false);
    }

    // Geri tuşu tek pencereyi kapatsın diye seçici açık kalmaz
    void RafiGoster(bool uzerineYaz)
    {
        secici.Kapat();
        raf.Ac(uzerineYaz);
    }

    public void RaftanYukle(int yer)
    {
        if (Yonetici == null || !Yonetici.RaftanYukle(yer)) return;
        raf.Kapat();
        Yenile();
    }

    public void RafUzerineYaz(int yer)
    {
        if (Yonetici == null) return;
        Yonetici.Defter.UzerineYaz(yer, Yonetici.seciliHayvanIndex);
        Yonetici.Kaydet();
        raf.Kapat();
        KayitKutlamasi();
    }

    // Parıltı hem kalpte hem rafta: çocuk kaydın nereye gittiğini görsün
    void KayitKutlamasi()
    {
        if (SesYoneticisi.Instance != null)
            SesYoneticisi.Instance.DogruSesiCal();

        EfektYoneticisi efekt = EfektYoneticisi.GarantiEt();
        if (efekt == null) return;
        efekt.Patlat(EfektYoneticisi.EkranNoktasi(kaydetButon.gameObject), EfektTuru.Yildiz);
        efekt.Patlat(EfektYoneticisi.EkranNoktasi(rafButon.gameObject), EfektTuru.Yildiz);
    }

    /// <summary>Seçimi kaydedip level ekranına eğlenceli geçişle gider.</summary>
    public void DevamEt()
    {
        if (gecisSuruyor)
            return;
        if (string.IsNullOrEmpty(sonrakiSahneAdi))
        {
            Debug.LogWarning("AvatarSecimEkrani: sonrakiSahneAdi boş.");
            return;
        }
        StartCoroutine(OynaGecisi());
    }

    /// <summary>Oyunu kapatır. Editörde Play durur.</summary>
    public void Cikis()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /// <summary>BAŞLA büzülür, karakter mutlu zıplar, sonra sarı daire geçişi.</summary>
    IEnumerator OynaGecisi()
    {
        gecisSuruyor = true;
        CanvasGroup kilit = GetComponent<CanvasGroup>();
        if (kilit == null)
            kilit = gameObject.AddComponent<CanvasGroup>();
        kilit.interactable = false;

        // Kayma ortasındaysa kes; kutlama tabandan başlasın
        if (kayma != null)
        {
            StopCoroutine(kayma);
            kayma = null;
        }
        if (avatarGorunumu != null && tabanHazir)
            avatarGorunumu.transform.position = karakterTaban;

        Transform btn = oynaButon;
        if (btn != null)
        {
            Vector3 olcek = btn.localScale;
            float gecen = 0f;
            const float sure = 0.12f;
            while (gecen < sure)
            {
                gecen += Time.unscaledDeltaTime;
                float oran = Mathf.Clamp01(gecen / sure);
                float k = oran < 0.5f
                    ? Mathf.Lerp(1f, 0.92f, oran * 2f)
                    : Mathf.Lerp(0.92f, 1f, (oran - 0.5f) * 2f);
                btn.localScale = olcek * k;
                yield return null;
            }
            btn.localScale = olcek;
        }

        // Mutlu ifade
        if (Yonetici != null)
            Yonetici.IfadeSec(1);

        if (avatarGorunumu != null)
            yield return AvatarKutlama.Oynat(avatarGorunumu.transform,
                tabanHazir ? karakterTaban : avatarGorunumu.transform.position);

        SahneGecisi.GitEglenceli(sonrakiSahneAdi);
    }

    /// <summary>Yeni karakter yana kayarak gelir. yon: 1 sağdan, -1 soldan.</summary>
    void Kaydir(float yon)
    {
        if (!tabanHazir || avatarGorunumu == null)
            return;
        if (kayma != null)
            StopCoroutine(kayma);
        kayma = StartCoroutine(KaymaOynat(yon));
    }

    IEnumerator KaymaOynat(float yon)
    {
        Transform govde = avatarGorunumu.transform;
        Vector3 bas = karakterTaban + new Vector3(0.45f * yon, 0f, 0f);
        govde.position = bas;
        float gecen = 0f;
        const float sure = 0.2f;
        while (gecen < sure)
        {
            gecen += Time.unscaledDeltaTime;
            float oran = Mathf.Clamp01(gecen / sure);
            float s = oran * oran * (3f - 2f * oran);
            govde.position = Vector3.Lerp(bas, karakterTaban, s);
            yield return null;
        }
        govde.position = karakterTaban;
        kayma = null;
    }
}
