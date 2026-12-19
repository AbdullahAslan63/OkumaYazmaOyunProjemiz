using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// LevelEkranı UI'sini kurar: uzay arka planı (paralaks yıldızlar), güneş + 10 gezegen (her biri bir bölüm; bkz. UzayBolumleri),
/// bölümlere yakınlaşınca görünen harf/uydu katmanları (BolumOdakGorunumu), banner, geri/profil ve ayarlar.
/// Animasyon/sürükleme/yakınlaşma GezegenSecimi'nde.
/// Play'de stub sahneyi doldurur; Editor menüsü aynı kurucuyu kullanır.
/// </summary>
[DefaultExecutionOrder(-40)]
public class LevelEkraniKurucu : MonoBehaviour
{
    public const string Kapak1Yol = "Assets/_Art/Leveller/seviye1_kapak.png";
    public const string Kapak2Yol = "Assets/_Art/Leveller/seviye2_kapak.png";
    public const string KilitYol = "Assets/_Art/Leveller/kilit_sari.png";
    public const string YildizYol = "Assets/_Art/Bolum2/UI/Dogru_Yildiz.png";
    public const string ArkaplanYol = "Assets/_Art/Bolum1/Arkaplan/arkaplan_adiyaman.png";
    // Geri / profil butonu: seçili hayvan kafası
    public const string ProfilKlasor = "Assets/_Art/Avatar/Profiller";
    // 0=Kedi, 1=Tavşan, 2=Kuş, 3=Rakun (AvatarYoneticisi ile aynı)
    public static readonly string[] ProfilDosyaAdlari = { "kedi", "tavsan", "kus", "rakun" };
    public const string FontYol = "Assets/Resources/Fonts/OyunFontu.asset";
    public const string VolumeAcikYol = "Assets/volume-on.png";
    public const string VolumeKapaliYol = "Assets/volume-off.png";

    // Toplam seviye (gezegen) sayısı: 8 gezegen + 2 cüce gezegen; 3–10 kilitli placeholder
    private const int ToplamSeviye = 10;

    private static readonly Color BannerMor = new Color(0.35f, 0.18f, 0.48f, 1f);
    private static readonly Color SariSecili = new Color(1f, 0.85f, 0.15f, 1f);
    private static readonly Color KilitliKarartma = new Color(0.45f, 0.45f, 0.52f, 1f);

    // Güneşe yakınlık sırası (seviye 1 = en yakın): 8 gezegen + 2 cüce (Ceres kuşakta, Plüton en dışta).
    // Görseller: Assets/_Art/Leveller/Uzay (tools/gece/uzay-uret.py); dosya yoksa kodla çizilen geçici küreler.
    public static readonly string[] GezegenAdlari =
        { "Merkur", "Venus", "Dunya", "Mars", "Ceres", "Jupiter", "Saturn", "Uranus", "Neptun", "Pluton" };
    public static readonly Color[] GezegenRenkleri =
    {
        new Color(0.70f, 0.67f, 0.64f), new Color(0.95f, 0.80f, 0.52f), new Color(0.30f, 0.58f, 0.95f),
        new Color(0.90f, 0.42f, 0.25f), new Color(0.62f, 0.60f, 0.58f), new Color(0.90f, 0.70f, 0.48f),
        new Color(0.95f, 0.84f, 0.58f), new Color(0.58f, 0.88f, 0.90f), new Color(0.32f, 0.46f, 0.95f),
        new Color(0.82f, 0.74f, 0.66f),
    };
    private static readonly float[] GezegenCaplari = { 220f, 250f, 255f, 225f, 150f, 400f, 330f, 290f, 280f, 140f };
    private const int HalkaliIndex = 6; // Satürn
    private const float GunesCap = 480f;
    private const float GunesParilti = 980f;
    // Konu adları (GAME_DESIGN): 1 Sepet, 2 Harf Seçme, 3–10 henüz yok
    private static readonly string[] KonuAdlari = { "Sepet", "Harf Seçme" };
    private const string YakindaKonu = "Yakında";

    // Play'de bir kez kurulsun
    [System.NonSerialized] public bool kuruldu;

    void Awake()
    {
        // Önce UI — ses hatası eski kilidi ekranda bırakmasın
        UiKur(transform);
        kuruldu = true;
        SesYoneticisi.GarantiEt();
        // Prefs'ten gelen sessiz duruma göre buton yazısını yenile
        SesAcKapaButonu sesBtn = GetComponentInChildren<SesAcKapaButonu>(true);
        if (sesBtn != null)
            sesBtn.GorunumuGuncelle();
    }

    void Start()
    {
        // Eski sahnede KilitGovde/KilitYazi kaldıysa zorla yenile
        if (GameObject.Find("KilitGovde") != null || GameObject.Find("KilitYazi") != null)
            UiKur(transform);
    }

    /// <summary>Bu Canvas üzerinde seviye seçim UI'sini kurar (mevcut çocukları siler).</summary>
    public void UiKur(Transform canvasRoot)
    {
        if (canvasRoot == null) return;

        // Stub / eski çocukları temizle
        for (int i = canvasRoot.childCount - 1; i >= 0; i--)
            DestroySafe(canvasRoot.GetChild(i).gameObject);

        CanvasScaler scaler = canvasRoot.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        SeviyeSecimEkrani secim = canvasRoot.GetComponent<SeviyeSecimEkrani>();
        if (secim == null)
            secim = canvasRoot.gameObject.AddComponent<SeviyeSecimEkrani>();
        secim.geriSahneAdi = "AvatarOlusturmaEkrani";

        // Hazır PNG asset (kodla çizilmez)
        Sprite kilitSprite = KilitSpriteDosyadanYukle();
        Sprite yildiz = SpriteYukle(YildizYol);
        // Geri butonu: seçili hayvanın profil kafası
        Sprite profilSprite = SeciliProfilSpriteYukle();
        TMP_FontAsset font = FontYukle();

        // Arka plan: koyu uzay gradyanı + 3 katman paralaks yıldız (tekrarlanan doku, parçacık yok)
        RawImageOlustur(canvasRoot, "Arkaplan", UzaySpriteUretici.ArkaGradyan());
        Sprite yildizAlani = UzaySpriteUretici.Dosya("yildiz_alani");
        if (yildizAlani != null)
            RawImageOlustur(canvasRoot, "YildizAlani", yildizAlani.texture);
        RawImage[] katmanlar = new RawImage[3];
        for (int k = 0; k < katmanlar.Length; k++)
            katmanlar[k] = RawImageOlustur(canvasRoot, "YildizKatmani" + (k + 1), UzaySpriteUretici.YildizKatmani(k));

        // Uzay alanı: tam ekran sürükleme/atlama yüzeyi + kamera ile kayan içerik
        UzayKur(canvasRoot, katmanlar, kilitSprite, yildiz, font, secim);

        // Geri butonu (ana menü / avatar seçime dönüş — profil kafası)
        Button geri = ButonOlustur(canvasRoot, "GeriButon", new Vector2(100f, -90f), new Vector2(96f, 96f));
        RectTransform geriRt = geri.GetComponent<RectTransform>();
        geriRt.anchorMin = new Vector2(0f, 1f);
        geriRt.anchorMax = new Vector2(0f, 1f);
        geriRt.pivot = new Vector2(0.5f, 0.5f);
        geriRt.anchoredPosition = new Vector2(100f, -90f);
        geri.GetComponent<Image>().color = SariSecili;
        if (profilSprite != null)
        {
            Image ikonImg = ImageOlustur(geri.transform, "ProfilIkon", Vector2.zero, new Vector2(80f, 80f));
            ikonImg.sprite = profilSprite;
            ikonImg.preserveAspect = true;
            ikonImg.color = Color.white;
            ikonImg.raycastTarget = false;
        }
        else
        {
            TextMeshProUGUI okYazi = TmpOlustur(geri.transform, "OkYazi", "◀", 42f, Vector2.zero, new Vector2(80f, 80f));
            okYazi.color = new Color(0.35f, 0.18f, 0.35f, 1f);
            if (font != null) okYazi.font = font;
        }
        GezegenSecimi gs = canvasRoot.GetComponentInChildren<GezegenSecimi>(true);
        // Bölüme yakınlaşılmışken geri = uzaklaş; değilse önceki ekrana dön
        geri.onClick.AddListener(() =>
        {
            if (gs != null && gs.OdaktaMi) gs.OdaktanCik();
            else secim.GeriDon();
        });
        TiklamaSesiEkle(geri.gameObject);
        // Android Geri / Escape: yakınlaşmışsa uzaklaş, değilse önceki ekran [UX-7]
        GeriTusu.Ekle(geri.gameObject);

        // Banner
        Image banner = ImageOlustur(canvasRoot, "BaslikBanner", new Vector2(0f, -90f), new Vector2(420f, 88f));
        RectTransform bannerRt = banner.rectTransform;
        bannerRt.anchorMin = new Vector2(0.5f, 1f);
        bannerRt.anchorMax = new Vector2(0.5f, 1f);
        bannerRt.pivot = new Vector2(0.5f, 0.5f);
        bannerRt.anchoredPosition = new Vector2(0f, -90f);
        banner.color = BannerMor;
        TextMeshProUGUI baslik = TmpOlustur(banner.transform, "BaslikYazi", "Bölüm Seç", 48f, Vector2.zero, new Vector2(400f, 80f));
        baslik.color = Color.white;
        baslik.fontStyle = FontStyles.Bold;
        if (font != null) baslik.font = font;
        if (gs != null)
            gs.baslikIstegi = metin => baslik.text = string.IsNullOrEmpty(metin) ? "Bölüm Seç" : metin;

        // Avatar kafasının sağında ayarlar (müzik aç/kapa)
        AyarlarMenusu.Kur(canvasRoot, new Vector2(230f, -90f));
    }

    /// <summary>Hedef sahne: yalnızca 1 ve 2 oynanabilir (KorumaTesti `hedef = "..."` atamalarını sayar).</summary>
    public static string HedefSahne(int seviyeNo)
    {
        string hedef = null;
        if (seviyeNo == 1)
            hedef = "SepetOyunu";
        else if (seviyeNo == 2)
            hedef = "HarfSecmeOyunu";
        return hedef;
    }

    /// <summary>Seviyenin konu adı (kartta "SEVİYE N" altında).</summary>
    public static string KonuAdi(int seviyeNo)
    {
        return seviyeNo >= 1 && seviyeNo <= KonuAdlari.Length ? KonuAdlari[seviyeNo - 1] : YakindaKonu;
    }

    /// <summary>Uzay alanını, güneşi, yörüngeleri ve 10 gezegeni (kartlarıyla) kurar.</summary>
    private static GezegenSecimi UzayKur(Transform canvasRoot, RawImage[] katmanlar, Sprite kilitSprite,
        Sprite yildizSprite, TMP_FontAsset font, SeviyeSecimEkrani secim)
    {
        // Tam ekran saydam yüzey: animasyonda dokunuş = atla, etkileşimde yatay sürükleme
        Image alanImg = ImageOlustur(canvasRoot, "UzayAlani", Vector2.zero, Vector2.zero);
        RectTransform alanRt = alanImg.rectTransform;
        alanRt.anchorMin = Vector2.zero;
        alanRt.anchorMax = Vector2.one;
        alanRt.offsetMin = Vector2.zero;
        alanRt.offsetMax = Vector2.zero;
        alanImg.color = new Color(1f, 1f, 1f, 0f);
        alanImg.raycastTarget = true;
        GezegenSecimi gs = alanImg.gameObject.AddComponent<GezegenSecimi>();
        gs.seviyeAcIstegi = secim.SeviyeAc;

        // Kamera ile kayan/ölçeklenen dünya (ekran merkezine bağlı)
        GameObject icerikGo = new GameObject("UzayIcerik", typeof(RectTransform), typeof(CanvasGroup));
        icerikGo.transform.SetParent(alanRt, false);
        RectTransform icerik = icerikGo.GetComponent<RectTransform>();
        icerik.sizeDelta = Vector2.zero;
        CanvasGroup icerikGrubu = icerikGo.GetComponent<CanvasGroup>();

        Sprite kure = UzaySpriteUretici.Kure();

        // Yörünge çizgileri (güneş merkezli elipsler)
        GameObject yorKok = new GameObject("Yorungeler", typeof(RectTransform));
        yorKok.transform.SetParent(icerik, false);
        for (int i = 0; i < ToplamSeviye; i++)
        {
            Image y = ImageOlustur(yorKok.transform, "Yorunge" + (i + 1),
                new Vector2(0f, GezegenSecimi.GovdeY), GezegenSecimi.YorungeBoyutu(i));
            y.sprite = UzaySpriteUretici.Yorunge();
            y.color = new Color(0.75f, 0.82f, 1f, 0.22f);
            y.raycastTarget = false;
            gs.YorungeEkle(y);
        }

        // Güneş: ışıma + gövde (dünya merkezinde)
        GameObject gunesGo = new GameObject("Gunes", typeof(RectTransform));
        gunesGo.transform.SetParent(icerik, false);
        RectTransform gunes = gunesGo.GetComponent<RectTransform>();
        gunes.anchoredPosition = new Vector2(0f, GezegenSecimi.GovdeY);
        Image parilti = ImageOlustur(gunes, "GunesParilti", Vector2.zero, new Vector2(GunesParilti, GunesParilti));
        Sprite gunesParilti = UzaySpriteUretici.Dosya("gunes_parilti");
        parilti.sprite = gunesParilti != null ? gunesParilti : UzaySpriteUretici.Parilti();
        parilti.color = gunesParilti != null ? new Color(1f, 1f, 1f, 0.9f) : new Color(1f, 0.78f, 0.30f, 0.55f);
        parilti.raycastTarget = false;
        Image gunesGovde = ImageOlustur(gunes, "GunesGovde", Vector2.zero, new Vector2(GunesCap, GunesCap));
        Sprite gunesSprite = UzaySpriteUretici.Dosya("gunes");
        gunesGovde.sprite = gunesSprite != null ? gunesSprite : kure;
        gunesGovde.color = gunesSprite != null ? Color.white : new Color(1f, 0.82f, 0.25f, 1f);
        gunesGovde.raycastTarget = false;

        // Güneş = 1. bölüm: dokunma alanı + gövde üstünde bölüm başlığı
        Bolum gunesBolum = UzayBolumleri.Al(0);
        Image gunesVurus = ImageOlustur(gunes, "DokunmaAlani", Vector2.zero, new Vector2(GunesCap, GunesCap));
        gunesVurus.sprite = kure;
        gunesVurus.color = new Color(1f, 1f, 1f, 0f);
        Button gunesButon = gunesVurus.gameObject.AddComponent<Button>();
        gunesButon.targetGraphic = gunesVurus;
        gunesButon.transition = Selectable.Transition.None;
        TiklamaSesiEkle(gunesButon.gameObject);
        CanvasGroup gunesEtiket = EtiketOlustur(gunes, gunesBolum, 60f, new Vector2(GunesCap * 0.8f, 160f), 1);
        gs.GunesAyarla(gunesButon, gunesEtiket, GunesCap);
        gs.OdakEkle(0, BolumOdakGorunumu.Kur(alanRt, 0, gunesBolum, gs, yildizSprite, kilitSprite));

        // Seviye 1 açık; 2 ancak 1 tamamlanınca (≥1 yıldız) açılır; 3–10 placeholder kilitli
        for (int s = 1; s <= ToplamSeviye; s++)
        {
            int i = s - 1;
            Bolum bolum = UzayBolumleri.Al(s);
            bool kilitli = !bolum.acik;
            GezegenOlustur(icerik, gs, s, i, bolum, kilitli, kure, kilitSprite);
            if (bolum.acik)
                gs.OdakEkle(s, BolumOdakGorunumu.Kur(alanRt, s, bolum, gs, yildizSprite, kilitSprite));
        }

        katmanlar[0].color = new Color(1f, 1f, 1f, 0.7f);
        gs.Hazirla(icerik, icerikGrubu, gunes, parilti.rectTransform, katmanlar, new[] { 0.04f, 0.10f, 0.20f });
        return gs;
    }

    /// <summary>Bir gezegen = bir bölüm: dokunma alanı (Button) + gövde (küre, Satürn'de halka) + bölüm başlığı/kilit.</summary>
    private static void GezegenOlustur(Transform icerik, GezegenSecimi gs, int seviyeNo, int i, Bolum bolum,
        bool kilitli, Sprite kure, Sprite kilitSprite)
    {
        float cap = GezegenCaplari[i % GezegenCaplari.Length];

        // Kök: saydam dokunma alanı gövdeyi kapsar, komşularla çakışmaz (cap + 80 < Aralık)
        GameObject kok = new GameObject("Gezegen" + seviyeNo, typeof(RectTransform), typeof(Button));
        kok.transform.SetParent(icerik, false);
        RectTransform kokRt = kok.GetComponent<RectTransform>();
        kokRt.sizeDelta = Vector2.zero;
        Image vurus = ImageOlustur(kok.transform, "DokunmaAlani", new Vector2(0f, GezegenSecimi.GovdeY),
            new Vector2(cap + 80f, cap + 80f));
        vurus.color = new Color(1f, 1f, 1f, 0f);
        Button buton = kok.GetComponent<Button>();
        buton.targetGraphic = vurus;
        buton.transition = Selectable.Transition.None;
        // Kilitli gezegene de dokunulabilir: kilit sesi + sallanma (GezegenSecimi.DurakaDokun)
        TiklamaSesiEkle(kok);

        // Gövde (ölçek animasyonu bu düğüme uygulanır)
        GameObject govdeGo = new GameObject("Govde", typeof(RectTransform));
        govdeGo.transform.SetParent(kok.transform, false);
        RectTransform govde = govdeGo.GetComponent<RectTransform>();
        govde.anchoredPosition = new Vector2(0f, GezegenSecimi.GovdeY);

        string gezegenAdi = GezegenAdlari[i % GezegenAdlari.Length];
        // T12: stilize sprite varsa kendi renkleriyle (beyaz çarpan); yoksa tek renkli geçici küre
        Sprite gezegenSprite = UzaySpriteUretici.Gezegen(gezegenAdi);
        Color renk = gezegenSprite != null ? Color.white : GezegenRenkleri[i % GezegenRenkleri.Length];
        if (kilitli) renk *= KilitliKarartma;
        renk.a = 1f;
        bool halkali = i == HalkaliIndex;
        bool halkaDosya = UzaySpriteUretici.Dosya("halka") != null;
        Color halkaRenk = (halkaDosya ? Color.white : new Color(0.93f, 0.85f, 0.65f, 1f))
            * (kilitli ? KilitliKarartma : Color.white);
        if (halkali) HalkaOlustur(govde, "HalkaArka", cap, halkaRenk, false);
        Image kureImg = ImageOlustur(govde, "Kure", Vector2.zero, new Vector2(cap, cap));
        kureImg.sprite = gezegenSprite != null ? gezegenSprite : kure;
        kureImg.color = renk;
        kureImg.raycastTarget = false;
        kureImg.name = gezegenAdi;
        if (halkali) HalkaOlustur(govde, "HalkaOn", cap, halkaRenk, true);

        CanvasGroup etiket;
        if (kilitli)
        {
            // Henüz açılmamış bölüm: gövde üstünde küçük kilit
            GameObject etGo = new GameObject("Etiket", typeof(RectTransform), typeof(CanvasGroup));
            etGo.transform.SetParent(govde, false);
            etiket = etGo.GetComponent<CanvasGroup>();
            float k = cap * 0.28f;
            Image kilitIkon = ImageOlustur(etGo.transform, "KilitIkon", Vector2.zero, new Vector2(k, k * 1.12f));
            if (kilitSprite != null)
            {
                kilitIkon.sprite = kilitSprite;
                kilitIkon.preserveAspect = true;
                kilitIkon.color = Color.white;
            }
            else
            {
                kilitIkon.color = SariSecili;
            }
            kilitIkon.raycastTarget = false;
        }
        else
        {
            etiket = EtiketOlustur(govde, bolum, Mathf.Clamp(cap * 0.16f, 28f, 60f), new Vector2(cap * 0.92f, cap * 0.5f), seviyeNo);
        }

        gs.GezegenEkle(seviyeNo, null, kilitli, kokRt, govde, etiket, buton, cap);
    }

    /// <summary>Gövde üstündeki bölüm başlığı: renk ve kontur, gövde rengine göre kontrastlı seçilir.</summary>
    private static CanvasGroup EtiketOlustur(RectTransform govde, Bolum bolum, float punto, Vector2 kutu, int tohum)
    {
        GameObject go = new GameObject("Etiket", typeof(RectTransform), typeof(CanvasGroup));
        go.transform.SetParent(govde, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = kutu;
        TextMeshProUGUI yazi = TmpOlustur(go.transform, "BolumBasligi", bolum.baslik ?? string.Empty, punto, Vector2.zero, kutu);
        yazi.fontStyle = FontStyles.Bold;
        yazi.textWrappingMode = TextWrappingModes.Normal;
        yazi.enableAutoSizing = false;
        HarfRenkPaleti.Takim renk = HarfRenkPaleti.Uret(bolum.govdeRengi, 1, tohum)[0];
        yazi.color = renk.yuz;
        OyunFontu.Kontur(yazi, 0.2f, renk.kontur);
        return go.GetComponent<CanvasGroup>();
    }

    /// <summary>Satürn halkası: eğik elips; arka tam halka gövdenin arkasında, ön yarı (alt yarı) önünde.</summary>
    private static void HalkaOlustur(RectTransform govde, string ad, float cap, Color renk, bool onYari)
    {
        Image h = ImageOlustur(govde, ad, Vector2.zero, new Vector2(cap * 2.1f, cap * 0.62f));
        h.sprite = UzaySpriteUretici.Halka();
        h.color = renk;
        h.raycastTarget = false;
        h.rectTransform.localEulerAngles = new Vector3(0f, 0f, -14f);
        if (onYari)
        {
            h.type = Image.Type.Filled;
            h.fillMethod = Image.FillMethod.Vertical;
            h.fillOrigin = (int)Image.OriginVertical.Bottom;
            h.fillAmount = 0.5f;
        }
    }

    private static RawImage RawImageOlustur(Transform parent, string ad, Texture doku)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        RawImage r = go.GetComponent<RawImage>();
        r.texture = doku;
        r.raycastTarget = false;
        return r;
    }

    /// <summary>Kart kilitli mi: 3+ henüz yok; 2 ise Seviye 1 tamamlanmadıysa kilitli.</summary>
    public static bool KartKilitliMi(int seviyeNo)
    {
        if (seviyeNo >= 3) return true;
        return !SeviyeIlerleme.SeviyeAcikMi(seviyeNo);
    }

    private static Sprite SpriteYukle(string path)
    {
        // Editor: AssetDatabase, build: Resources/GorselKatalogu
        return GorselKatalogu.SpriteBul(path);
    }

    /// <summary>kilit_sari.png dosyasını Application.dataPath üzerinden yükler.</summary>
    private static Sprite KilitSpriteDosyadanYukle()
    {
        string fullPath = System.IO.Path.Combine(Application.dataPath, "_Art/Leveller/kilit_sari.png");
        if (System.IO.File.Exists(fullPath))
        {
            byte[] bytes = System.IO.File.ReadAllBytes(fullPath);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (tex.LoadImage(bytes))
            {
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                return Sprite.Create(
                    tex,
                    new Rect(0f, 0f, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
            }
        }

        // Build: katalogdaki tam doku
        return GorselKatalogu.TamSpriteBul(KilitYol);
    }

    /// <summary>Seçili hayvanın Profiller/{kedi|tavsan|kus|rakun}.png kafası.</summary>
    private static Sprite SeciliProfilSpriteYukle()
    {
        int index = 0;
        if (AvatarYoneticisi.Instance != null)
            index = AvatarYoneticisi.Instance.seciliHayvanIndex;
        else
            index = PlayerPrefs.GetInt("Avatar_Hayvan", 0);

        index = Mathf.Clamp(index, 0, ProfilDosyaAdlari.Length - 1);
        return ProfilSpriteYukle(ProfilDosyaAdlari[index]);
    }

    /// <summary>Profiller klasöründen hayvan kafası sprite'ı yükler.</summary>
    public static Sprite ProfilSpriteYukle(string dosyaAdi)
    {
        if (string.IsNullOrEmpty(dosyaAdi))
            return null;

        string fullPath = System.IO.Path.Combine(
            Application.dataPath, "_Art/Avatar/Profiller", dosyaAdi + ".png");
        if (System.IO.File.Exists(fullPath))
        {
            byte[] bytes = System.IO.File.ReadAllBytes(fullPath);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (tex.LoadImage(bytes))
            {
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                return Sprite.Create(
                    tex,
                    new Rect(0f, 0f, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
            }
        }

        // Build: katalogdaki tam doku
        return GorselKatalogu.TamSpriteBul(ProfilKlasor + "/" + dosyaAdi + ".png");
    }

    private static TMP_FontAsset FontYukle()
    {
        return OyunFontu.Al();
    }

    internal static Image ImageOlustur(Transform parent, string ad, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return go.GetComponent<Image>();
    }

    private static Button ButonOlustur(Transform parent, string ad, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        go.GetComponent<Image>().color = Color.white;
        return go.GetComponent<Button>();
    }

    internal static TextMeshProUGUI TmpOlustur(
        Transform parent, string ad, string metin, float size, Vector2 pos, Vector2 kutu)
    {
        GameObject go = new GameObject(ad);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        OyunFontu.Uygula(tmp);
        tmp.text = metin;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        RectTransform rt = tmp.rectTransform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = kutu;
        return tmp;
    }

    internal static void TiklamaSesiEkle(GameObject go)
    {
        if (go.GetComponent<ButonTiklamaSesi>() == null)
            go.AddComponent<ButonTiklamaSesi>();
    }

    private static void DestroySafe(GameObject go)
    {
        if (go == null) return;
        // Awake içinde yeniden kurarken ertelenmiş Destroy yetmez
        Object.DestroyImmediate(go);
    }
}
