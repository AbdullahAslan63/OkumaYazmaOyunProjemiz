using UnityEngine;

/// <summary>
/// Bu hayvanda tek bir aksesuarın duracağı yer.
/// Şapka ve gözlük ayrı ayarlanır; birbirini ezmez.
/// </summary>
[System.Serializable]
public class HayvanAksesuarAyari
{
    // Inspector'da hangi aksesuar olduğu görünsün
    public string aksesuarAdi;

    // Bu hayvana özel sprite (Aksesuar/kedi|kus|tavsan|rakun/)
    public Sprite sprite;

    // Bu hayvanda bu aksesuarın yerel konumu (şapka kafa, gözlük yüz)
    public Vector2 ofset;

    // Bu hayvanda bu aksesuarın boyutu (1 = normal, 0.7 küçük, 1.4 büyük)
    public float olcekCarpani = 1f;
}

/// <summary>
/// Tek bir hayvanın Inspector'da doldurulan sprite seti ve ince ayarları.
/// </summary>
[System.Serializable]
public class HayvanGorseli
{
    public string hayvanAdi;
    public Sprite normalPoz;
    public Sprite mutluPoz;
    public Sprite uzgunPoz;

    // Hedef yüksekliğe ek çarpan (1 = olduğu gibi)
    public float govdeOlcekCarpani = 1f;

    // Varsayılan kafa noktası — yeni aksesuar satırı eklenince buradan doldurulur
    public Vector2 aksesuarOfset = new Vector2(0f, 1.8f);

    // Her aksesuar için bu hayvana özel konum (aksesuarlar dizisi ile aynı sıra)
    public HayvanAksesuarAyari[] aksesuarAyarlari;
}

/// <summary>
/// Tek bir aksesuarın sprite'ı ile ölçek / konum ayarı.
/// </summary>
[System.Serializable]
public class AksesuarGorseli
{
    public Sprite sprite;

    // Gövde ölçeğine göre çarpan (şapka ~0.45, gözlük ~0.28)
    public float olcek = 0.45f;

    // Hayvan aksesuarOfset'ine eklenen ince kaydırma
    public Vector2 yerelOfset = Vector2.zero;
}

/// <summary>
/// AvatarYoneticisi'ndeki seçime göre gövde ve aksesuar sprite'larını gösterir.
/// Farklı sprite rect'leri hedef yüksekliğe normalize eder.
/// </summary>
public class AvatarGorunumu : MonoBehaviour
{
    // 4 hayvan: Kedi, Tavşan, Kuş, Rakun — Inspector'dan doldurulur
    public HayvanGorseli[] hayvanlar;

    // Aksesuar index → sprite + ölçek/ofset — Inspector'dan doldurulur
    public AksesuarGorseli[] aksesuarlar;

    public SpriteRenderer govdeRenderer;
    public SpriteRenderer aksesuarRenderer;

    // Ayak altı zemin gölgesi (yoksa Play'de otomatik oluşur)
    public SpriteRenderer golgeRenderer;

    // Tüm hayvanlar bu yüksekliğe (dünya birimi) çekilir
    public float hedefGovdeYuksekligi = 4.5f;

    // Gövde alt kenarının hizalanacağı Y (ayaklar UI'dan uzak)
    public float hedefZeminY = -1.5f;

    // Gölge: gövde genişliğine oran ve yassılık
    const float GolgeGenislikOrani = 0.70f;
    const float GolgeYassilik = 0.28f;
    static readonly Color GolgeRenk = new Color(0.10f, 0.06f, 0.04f, 0.32f);

    // Karakter ekranından doldurulur; SepetOyunu balon karakteri için yaşar
    public static HayvanGorseli[] SablonHayvanlar;
    public static AksesuarGorseli[] SablonAksesuarlar;

    // Awake içinde ZeminGolge yaratmak SendMessage uyarısı verir
    bool basladi;

    /// <summary>Şablon sprite listeleri hazır mı?</summary>
    public static bool SablonHazir
    {
        get { return SablonHayvanlar != null && SablonHayvanlar.Length > 0; }
    }

    /// <summary>Bu görünümün listelerini statik şablona yazar (sahne değişince kaybolmasın).</summary>
    public void SablonOlarakKaydet()
    {
        if (hayvanlar == null || hayvanlar.Length == 0)
            return;
        SablonHayvanlar = hayvanlar;
        SablonAksesuarlar = aksesuarlar;
    }

    private void Awake()
    {
        // Inspector boş kaldıysa child isimlerinden otomatik bul
        RendererlariOtomatikBul();
        // Her hayvana tüm aksesuar satırlarını ekle (eksikse)
        AksesuarAyarlariniSenkronizeEt();
        // Sepet / diğer sahneler için şablon
        SablonOlarakKaydet();
    }

    /// <summary>
    /// Inspector'da değer değişince aksesuar listesini hayvanlara yazar.
    /// </summary>
    private void OnValidate()
    {
        AksesuarAyarlariniSenkronizeEt();
        if (Application.isPlaying)
            Guncelle();
    }

    private void Start()
    {
        basladi = true;
        // Şablon güncel kalsın
        SablonOlarakKaydet();
        // Sahne açılınca seçili görünüme göre çiz (+ zemin gölgesi)
        Guncelle();
    }

    /// <summary>
    /// Aktif seçimlere göre gövde sprite/renk ve aksesuarı yeniler.
    /// Seçim ekranı veya geri bildirimden dışarıdan çağrılabilir.
    /// </summary>
    public void Guncelle()
    {
        RendererlariOtomatikBul();

        // Yönetici yoksa sahnede ara (unutulmuş obje / sıralama sorunları için)
        AvatarYoneticisi yonetici = AvatarYoneticisi.Instance;
        if (yonetici == null)
        {
            // Instance yoksa sahnede herhangi bir yönetici ara
            yonetici = Object.FindAnyObjectByType<AvatarYoneticisi>();
            if (yonetici == null)
            {
                Debug.LogWarning(
                    "AvatarGorunumu: Sahnede AvatarYoneticisi yok. " +
                    "Hierarchy'de boş bir obje oluşturup AvatarYoneticisi scriptini ekle.");
                return;
            }
        }

        if (govdeRenderer == null)
        {
            Debug.LogWarning(
                "AvatarGorunumu: govdeRenderer atanmamış. " +
                "Govde child'ına SpriteRenderer ekle ve bu alana sürükle.");
            return;
        }
        int hayvanIndex = yonetici.seciliHayvanIndex;

        if (hayvanlar == null || hayvanlar.Length == 0)
        {
            Debug.LogWarning(
                "AvatarGorunumu: hayvanlar listesi boş. " +
                "Inspector'da Size = 4 yapıp her hayvana normal/mutlu/üzgün sprite ata. " +
                "PNG'yi Project'te genişletmeden doğrudan Sprite alanına sürükle.");
            return;
        }

        if (hayvanIndex < 0 || hayvanIndex >= hayvanlar.Length)
        {
            Debug.LogWarning(
                $"AvatarGorunumu: Geçersiz hayvan index ({hayvanIndex}). " +
                $"hayvanlar uzunluğu = {hayvanlar.Length}.");
            return;
        }

        HayvanGorseli hayvan = hayvanlar[hayvanIndex];

        // İfadeye göre doğru sprite'ı seç
        Sprite govdeSprite = hayvan.normalPoz;
        switch (yonetici.seciliIfadeIndex)
        {
            case 1:
                govdeSprite = hayvan.mutluPoz != null ? hayvan.mutluPoz : hayvan.normalPoz;
                break;
            case 2:
                govdeSprite = hayvan.uzgunPoz != null ? hayvan.uzgunPoz : hayvan.normalPoz;
                break;
            default:
                govdeSprite = hayvan.normalPoz;
                break;
        }

        if (govdeSprite == null)
        {
            Debug.LogWarning(
                $"AvatarGorunumu: hayvanlar[{hayvanIndex}] ({hayvan.hayvanAdi}) için sprite yok. " +
                "Normal Poz alanına sprite sürüklediğinden emin ol. " +
                "Project'te PNG'nin yanındaki oka tıklayıp altındaki sprite'ı da deneyebilirsin.");
            return;
        }

        govdeRenderer.enabled = true;
        govdeRenderer.sprite = govdeSprite;
        govdeRenderer.color = yonetici.seciliRenk;

        // Farklı rect'leri aynı hedef yüksekliğe çek
        float govdeOlcek = GovdeyiNormalizeEt(govdeSprite, hayvan.govdeOlcekCarpani);

        // Ayak altında hafif elips gölge (zeminde durduğu belli olsun)
        ZeminGolgesiniGuncelle(govdeSprite, govdeOlcek);

        // Aksesuar katmanı
        if (aksesuarRenderer == null)
            return;

        int aksesuarIndex = yonetici.seciliAksesuarIndex;
        // Önce bu hayvana özel sprite; yoksa katalog (UI) sprite'ına düş
        Sprite aksSprite = AksesuarSpriteAl(hayvan, aksesuarIndex);
        bool aksesuarVar = aksSprite != null;

        if (aksesuarVar)
        {
            AksesuarGorseli aks = AksesuarKatalogSatiriAl(aksesuarIndex);
            aksesuarRenderer.sprite = aksSprite;
            aksesuarRenderer.enabled = true;

            // Art karaktere göre boyutlu; katalog olcek genelde 1
            float katalogOlcek = aks != null ? aks.olcek : 1f;
            if (katalogOlcek <= 0.001f)
                katalogOlcek = 1f;
            float karakterOlcek = AksesuarOlcekCarpaniniAl(hayvan, aksesuarIndex);
            float aksOlcek = govdeOlcek * katalogOlcek * karakterOlcek;
            aksesuarRenderer.transform.localScale = new Vector3(aksOlcek, aksOlcek, 1f);

            // Bu hayvana özel şapka/gözlük konumu
            Vector2 pos = AksesuarPozisyonunuAl(hayvan, aks, aksesuarIndex);
            aksesuarRenderer.transform.localPosition = new Vector3(pos.x, pos.y, 0f);
        }
        else
        {
            aksesuarRenderer.sprite = null;
            aksesuarRenderer.enabled = false;
        }
    }

    /// <summary>
    /// Gövdeyi hedef yüksekliğe ölçekler ve alt kenarı hedefZeminY'ye hizalar.
    /// Dönen değer uygulanan yerel ölçek (aksesuar için).
    /// </summary>
    private float GovdeyiNormalizeEt(Sprite govdeSprite, float carpani)
    {
        Transform govdeT = govdeRenderer.transform;

        // Ham sprite yüksekliği (ölçeksiz yerel bounds)
        float hamYukseklik = govdeSprite.bounds.size.y;
        if (hamYukseklik < 0.001f)
            hamYukseklik = 0.001f;

        // Hedef boyuta çek; hayvan çarpanı ince ayar
        float olcek = hedefGovdeYuksekligi / hamYukseklik * carpani;
        govdeT.localScale = new Vector3(olcek, olcek, 1f);

        // Alt kenar hedef zemine gelsin (ayak hizası)
        Vector3 yerelPos = govdeT.localPosition;
        yerelPos.x = 0f;
        yerelPos.y = hedefZeminY - govdeSprite.bounds.min.y * olcek;
        govdeT.localPosition = yerelPos;

        return olcek;
    }

    /// <summary>Ayak hizasında yumuşak koyu elips; hayvan genişliğine göre ölçeklenir.</summary>
    private void ZeminGolgesiniGuncelle(Sprite govdeSprite, float govdeOlcek)
    {
        // Awake/OnValidate sırasında child yaratma → SendMessage uyarısı
        if (!Application.isPlaying || !basladi)
            return;

        ZeminGolgesiniGarantiEt();
        if (golgeRenderer == null || govdeSprite == null)
            return;

        golgeRenderer.enabled = true;
        golgeRenderer.sprite = YumusakPariltiYardimcisi.ElipsSpriteAl();
        golgeRenderer.color = GolgeRenk;

        // Gövdenin altında kalsın
        int govdeSira = govdeRenderer != null ? govdeRenderer.sortingOrder : 10;
        golgeRenderer.sortingOrder = govdeSira - 1;

        // Ayak çizgisinde ortala
        golgeRenderer.transform.localPosition = new Vector3(0f, hedefZeminY, 0f);

        float govdeGenislik = Mathf.Abs(govdeSprite.bounds.size.x) * govdeOlcek;
        float hedefW = Mathf.Max(0.4f, govdeGenislik * GolgeGenislikOrani);
        float hedefH = hedefW * GolgeYassilik;

        Sprite elips = golgeRenderer.sprite;
        float sprW = Mathf.Max(0.001f, elips.bounds.size.x);
        float sprH = Mathf.Max(0.001f, elips.bounds.size.y);
        golgeRenderer.transform.localScale = new Vector3(hedefW / sprW, hedefH / sprH, 1f);
    }

    /// <summary>ZeminGolge child'ı yoksa oluşturur.</summary>
    private void ZeminGolgesiniGarantiEt()
    {
        if (golgeRenderer != null)
            return;

        Transform mevcut = transform.Find("ZeminGolge");
        if (mevcut != null)
        {
            golgeRenderer = mevcut.GetComponent<SpriteRenderer>();
            if (golgeRenderer != null)
                return;
        }

        GameObject go = new GameObject("ZeminGolge");
        go.transform.SetParent(transform, false);
        golgeRenderer = go.AddComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Seçili hayvana özel aksesuar sprite'ını döndürür; yoksa katalog sprite'ı.
    /// </summary>
    private Sprite AksesuarSpriteAl(HayvanGorseli hayvan, int aksesuarIndex)
    {
        if (aksesuarIndex < 0)
            return null;

        if (hayvan != null &&
            hayvan.aksesuarAyarlari != null &&
            aksesuarIndex < hayvan.aksesuarAyarlari.Length &&
            hayvan.aksesuarAyarlari[aksesuarIndex] != null &&
            hayvan.aksesuarAyarlari[aksesuarIndex].sprite != null)
        {
            return hayvan.aksesuarAyarlari[aksesuarIndex].sprite;
        }

        AksesuarGorseli katalog = AksesuarKatalogSatiriAl(aksesuarIndex);
        return katalog != null ? katalog.sprite : null;
    }

    /// <summary>UI katalog satırını güvenli döndürür.</summary>
    private AksesuarGorseli AksesuarKatalogSatiriAl(int aksesuarIndex)
    {
        if (aksesuarlar == null || aksesuarIndex < 0 || aksesuarIndex >= aksesuarlar.Length)
            return null;
        return aksesuarlar[aksesuarIndex];
    }

    /// <summary>
    /// Bu hayvanda bu aksesuarın yerini döndürür.
    /// Karakter-aksesuar satırı varsa onu kullanır; yoksa eski ortak ofset.
    /// </summary>
    private Vector2 AksesuarPozisyonunuAl(HayvanGorseli hayvan, AksesuarGorseli aks, int aksesuarIndex)
    {
        if (hayvan.aksesuarAyarlari != null &&
            aksesuarIndex >= 0 &&
            aksesuarIndex < hayvan.aksesuarAyarlari.Length &&
            hayvan.aksesuarAyarlari[aksesuarIndex] != null)
        {
            return hayvan.aksesuarAyarlari[aksesuarIndex].ofset;
        }

        Vector2 yerel = aks != null ? aks.yerelOfset : Vector2.zero;
        return hayvan.aksesuarOfset + yerel;
    }

    /// <summary>
    /// Bu hayvanda bu aksesuarın boyut çarpanını döndürür (1 = olduğu gibi).
    /// Eski kayıtlarda 0 gelirse 1 kabul edilir.
    /// </summary>
    private float AksesuarOlcekCarpaniniAl(HayvanGorseli hayvan, int aksesuarIndex)
    {
        if (hayvan.aksesuarAyarlari != null &&
            aksesuarIndex >= 0 &&
            aksesuarIndex < hayvan.aksesuarAyarlari.Length &&
            hayvan.aksesuarAyarlari[aksesuarIndex] != null)
        {
            float carpani = hayvan.aksesuarAyarlari[aksesuarIndex].olcekCarpani;
            if (carpani > 0.001f)
                return carpani;
        }

        return 1f;
    }

    /// <summary>
    /// Her karaktere aksesuarlar listesindeki TÜM aksesuarlar için satır açar.
    /// Şapka ve gözlük yerleri böyle ayrı ayrı düzenlenir. Mevcut ofsetleri silmez.
    /// </summary>
    public void AksesuarAyarlariniSenkronizeEt()
    {
        if (hayvanlar == null || aksesuarlar == null)
            return;

        int aksSayi = aksesuarlar.Length;
        for (int h = 0; h < hayvanlar.Length; h++)
        {
            HayvanGorseli hayvan = hayvanlar[h];
            if (hayvan == null)
                continue;

            HayvanAksesuarAyari[] eski = hayvan.aksesuarAyarlari;
            bool uzunlukAyni = eski != null && eski.Length == aksSayi;
            HayvanAksesuarAyari[] hedef = uzunlukAyni ? eski : new HayvanAksesuarAyari[aksSayi];

            for (int i = 0; i < aksSayi; i++)
            {
                string ad = AksesuarAdiAl(i);
                HayvanAksesuarAyari kayit = (eski != null && i < eski.Length) ? eski[i] : null;

                if (kayit == null)
                    kayit = new HayvanAksesuarAyari();

                kayit.aksesuarAdi = ad;

                // Yeni satırsa mevcut kafa + aksesuar ofsetini varsayılan yap
                bool yeniSatir = eski == null || i >= eski.Length || eski[i] == null;
                if (yeniSatir)
                {
                    Vector2 varsayilan = hayvan.aksesuarOfset;
                    if (aksesuarlar[i] != null)
                        varsayilan += aksesuarlar[i].yerelOfset;
                    kayit.ofset = varsayilan;
                    kayit.olcekCarpani = 1f;
                    // Sprite editor yükleyici / Inspector doldurur; burada ezme
                }

                // Eski satırda boyut alanı 0 kaldıysa (yeni alandı) 1 yap
                if (kayit.olcekCarpani <= 0.001f)
                    kayit.olcekCarpani = 1f;

                // Uzunluk değişirken eski sprite referansını koru
                if (!yeniSatir && eski != null && i < eski.Length && eski[i] != null && kayit.sprite == null)
                    kayit.sprite = eski[i].sprite;

                hedef[i] = kayit;
            }

            hayvan.aksesuarAyarlari = hedef;
        }
    }

    /// <summary>Aksesuar dizisinden okunabilir ad üretir.</summary>
    private string AksesuarAdiAl(int index)
    {
        if (aksesuarlar == null || index < 0 || index >= aksesuarlar.Length || aksesuarlar[index] == null)
            return "Aksesuar " + index;
        if (aksesuarlar[index].sprite != null)
            return aksesuarlar[index].sprite.name;
        return "Aksesuar " + index;
    }

    /// <summary>govdeRenderer / aksesuarRenderer boşsa child'lardan bulur.</summary>
    private void RendererlariOtomatikBul()
    {
        if (govdeRenderer == null)
        {
            Transform govde = transform.Find("Govde");
            if (govde != null)
                govdeRenderer = govde.GetComponent<SpriteRenderer>();
        }

        if (aksesuarRenderer == null)
        {
            Transform aksesuar = transform.Find("Aksesuar");
            if (aksesuar != null)
                aksesuarRenderer = aksesuar.GetComponent<SpriteRenderer>();
        }

        if (golgeRenderer == null)
        {
            Transform golge = transform.Find("ZeminGolge");
            if (golge != null)
                golgeRenderer = golge.GetComponent<SpriteRenderer>();
        }
    }
}
