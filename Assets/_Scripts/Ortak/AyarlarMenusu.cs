using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Ortak ayarlar: sol üstte dişli ikon butonu; tıklanınca açılan küçük panelde yalnızca müzik aç/kapa.
/// Durum SesYoneticisi üzerinden PlayerPrefs "SesKapali" anahtarında kalıcıdır.
/// Avatarın göründüğü ekranlar (Seviye seçimi, ana menü) aynı bileşeni <see cref="Kur"/> ile kurar.
/// </summary>
public class AyarlarMenusu : MonoBehaviour
{
    public const string KokAdi = "AyarlarMenusu";
    public const string ButonAdi = "AyarlarButon";
    public const string PanelAdi = "AyarlarPaneli";
    public const string MuzikButonAdi = "MuzikButon";

    private const string VolumeAcikDosya = "volume-on.png";
    private const string VolumeKapaliDosya = "volume-off.png";
    private const string VolumeAcikYol = "Assets/volume-on.png";
    private const string VolumeKapaliYol = "Assets/volume-off.png";

    private static readonly Color Sari = new Color(1f, 0.85f, 0.15f, 1f);
    private static readonly Color Krem = new Color(1f, 0.96f, 0.88f, 1f);
    private static readonly Color Ahsap = new Color(0.72f, 0.44f, 0.22f, 1f);
    private static readonly Color Kahve = new Color(0.35f, 0.20f, 0.10f, 1f);

    // Açık panel (kapalıyken null/pasif)
    private GameObject panel;

    static Sprite disliSprite;

    /// <summary>Panel şu an görünür mü?</summary>
    public bool PanelAcikMi => panel != null && panel.activeSelf;

    /// <summary>
    /// Canvas'ın sol üstüne dişli butonu ve ayar panelini kurar. Varsa mevcut olanı döner.
    /// konum: sol üst köşeye göre dişli merkezi (x sağa +, y aşağı −).
    /// </summary>
    public static AyarlarMenusu Kur(Transform canvas, Vector2 konum)
    {
        if (canvas == null) return null;

        Transform mevcut = canvas.Find(KokAdi);
        if (mevcut != null)
        {
            AyarlarMenusu var = mevcut.GetComponent<AyarlarMenusu>();
            if (var != null) return var;
            Object.DestroyImmediate(mevcut.gameObject);
        }

        GameObject kok = new GameObject(KokAdi, typeof(RectTransform));
        kok.transform.SetParent(canvas, false);
        RectTransform kokRt = kok.GetComponent<RectTransform>();
        kokRt.anchorMin = Vector2.zero;
        kokRt.anchorMax = Vector2.one;
        kokRt.offsetMin = Vector2.zero;
        kokRt.offsetMax = Vector2.zero;
        AyarlarMenusu menu = kok.AddComponent<AyarlarMenusu>();
        menu.ArayuzuKur(konum);
        kok.transform.SetAsLastSibling();
        return menu;
    }

    /// <summary>Paneli açar/kapatır (dişli tıklaması).</summary>
    public void PaneliDegistir()
    {
        if (panel == null) return;
        bool ac = !panel.activeSelf;
        panel.SetActive(ac);
        if (ac)
        {
            SesAcKapaButonu acKapa = panel.GetComponentInChildren<SesAcKapaButonu>(true);
            if (acKapa != null) acKapa.GorunumuGuncelle();
        }
    }

    /// <summary>Paneli kapatır.</summary>
    public void PaneliKapat()
    {
        if (panel != null) panel.SetActive(false);
    }

    void ArayuzuKur(Vector2 konum)
    {
        // Dişli buton (sol üst, kök tam ekran olduğundan köşeye sabitlenir)
        Button disli = ButonOlustur(transform, ButonAdi, Vector2.zero, new Vector2(96f, 96f));
        RectTransform disliRt = (RectTransform)disli.transform;
        disliRt.anchorMin = new Vector2(0f, 1f);
        disliRt.anchorMax = new Vector2(0f, 1f);
        disliRt.pivot = new Vector2(0.5f, 0.5f);
        disliRt.anchoredPosition = konum;
        disli.GetComponent<Image>().sprite = UiSekilleri.DaireAl();
        disli.GetComponent<Image>().color = Sari;

        Image ikon = ImageOlustur(disli.transform, "DisliIkon", new Vector2(72f, 72f));
        ikon.sprite = DisliSpriteAl();
        ikon.preserveAspect = true;
        ikon.color = Kahve;
        ikon.raycastTarget = false;

        disli.onClick.AddListener(PaneliDegistir);
        disli.gameObject.AddComponent<ButonTiklamaSesi>();

        PaneliKur(konum);
    }

    void PaneliKur(Vector2 disliKonum)
    {
        panel = new GameObject(PanelAdi, typeof(RectTransform));
        panel.transform.SetParent(transform, false);
        RectTransform panelRt = (RectTransform)panel.transform;
        panelRt.anchorMin = Vector2.zero;
        panelRt.anchorMax = Vector2.one;
        panelRt.offsetMin = Vector2.zero;
        panelRt.offsetMax = Vector2.zero;

        // Şeffaf arka plan: dışarı dokunmak paneli kapatır
        GameObject perde = new GameObject("Perde", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        perde.transform.SetParent(panel.transform, false);
        RectTransform perdeRt = (RectTransform)perde.transform;
        perdeRt.anchorMin = Vector2.zero;
        perdeRt.anchorMax = Vector2.one;
        // Kök güvenli alanın içinde olabilir; perde yine ekran kenarına ulaşsın
        perdeRt.offsetMin = new Vector2(-400f, -400f);
        perdeRt.offsetMax = new Vector2(400f, 400f);
        perde.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.35f);
        perde.GetComponent<Button>().onClick.AddListener(PaneliKapat);

        // Kart: dişlinin hemen altında
        GameObject kart = new GameObject("Kart", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        kart.transform.SetParent(panel.transform, false);
        RectTransform kartRt = (RectTransform)kart.transform;
        kartRt.anchorMin = new Vector2(0f, 1f);
        kartRt.anchorMax = new Vector2(0f, 1f);
        kartRt.pivot = new Vector2(0f, 1f);
        kartRt.sizeDelta = new Vector2(420f, 190f);
        kartRt.anchoredPosition = new Vector2(disliKonum.x - 48f, disliKonum.y - 48f - 16f);
        Image kartImg = kart.GetComponent<Image>();
        kartImg.color = Ahsap;
        UiSekilleri.YuvarlakKoseUygula(kartImg, 40f);
        Image zemin = ImageOlustur(kart.transform, "Zemin", new Vector2(404f, 174f));
        zemin.color = Krem;
        zemin.raycastTarget = false;
        UiSekilleri.YuvarlakKoseUygula(zemin, 32f);

        TextMeshProUGUI baslik = YaziOlustur(kart.transform, "Baslik", "Ayarlar", 40f, new Vector2(0f, 60f), new Vector2(380f, 56f));
        baslik.fontStyle = FontStyles.Bold;

        TextMeshProUGUI etiket = YaziOlustur(kart.transform, "MuzikYazi", "Müzik", 36f, new Vector2(-60f, -30f), new Vector2(220f, 56f));
        etiket.alignment = TextAlignmentOptions.MidlineLeft;

        Button muzik = ButonOlustur(kart.transform, MuzikButonAdi, new Vector2(120f, -30f), new Vector2(100f, 100f));
        muzik.GetComponent<Image>().sprite = UiSekilleri.DaireAl();
        muzik.GetComponent<Image>().color = Sari;
        Image muzikIkon = ImageOlustur(muzik.transform, "SesIkon", new Vector2(76f, 76f));
        muzikIkon.preserveAspect = true;
        muzikIkon.raycastTarget = false;
        Sprite acik = VolumeSpriteYukle(VolumeAcikYol, VolumeAcikDosya);
        Sprite kapali = VolumeSpriteYukle(VolumeKapaliYol, VolumeKapaliDosya);
        SesAcKapaButonu acKapa = muzik.gameObject.AddComponent<SesAcKapaButonu>();
        acKapa.ikonGorseli = muzikIkon;
        acKapa.volumeAcik = acik;
        acKapa.volumeKapali = kapali;
        acKapa.GorunumuGuncelle();
        muzik.gameObject.AddComponent<ButonTiklamaSesi>();

        panel.SetActive(false);
    }

    // ---- yardımcılar ----

    static Button ButonOlustur(Transform parent, string ad, Vector2 pos, Vector2 boyut)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = boyut;
        return go.GetComponent<Button>();
    }

    static Image ImageOlustur(Transform parent, string ad, Vector2 boyut)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = boyut;
        return go.GetComponent<Image>();
    }

    static TextMeshProUGUI YaziOlustur(Transform parent, string ad, string metin, float punto, Vector2 pos, Vector2 kutu)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        OyunFontu.Uygula(tmp);
        tmp.text = metin;
        tmp.fontSize = punto;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Kahve;
        tmp.raycastTarget = false;
        RectTransform rt = tmp.rectTransform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = kutu;
        return tmp;
    }

    /// <summary>
    /// volume-on/off tam kare sprite. Multiple dilimde AssetDatabase yalnız ilk parçayı verdiği için
    /// önce dosyadan tüm doku okunur; build'de katalogdaki tam doku kullanılır.
    /// </summary>
    public static Sprite VolumeSpriteYukle(string assetYolu, string dosyaAdi)
    {
        string tamYol = System.IO.Path.Combine(Application.dataPath, dosyaAdi);
        if (System.IO.File.Exists(tamYol))
        {
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (tex.LoadImage(System.IO.File.ReadAllBytes(tamYol)))
            {
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            }
        }

        return GorselKatalogu.TamSpriteBul(assetYolu);
    }

    /// <summary>Kodla çizilmiş beyaz dişli (8 diş, ortası oyuk).</summary>
    public static Sprite DisliSpriteAl()
    {
        if (disliSprite != null) return disliSprite;

        const int n = 128;
        const int ss = 3;
        Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                int dolu = 0;
                for (int sy = 0; sy < ss; sy++)
                {
                    for (int sx = 0; sx < ss; sx++)
                    {
                        float nx = (x + (sx + 0.5f) / ss) / n - 0.5f;
                        float ny = (y + (sy + 0.5f) / ss) / n - 0.5f;
                        if (DisliIcindeMi(nx, ny)) dolu++;
                    }
                }

                px[y * n + x] = new Color(1f, 1f, 1f, dolu / (float)(ss * ss));
            }
        }

        tex.SetPixels(px);
        tex.Apply();
        disliSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        disliSprite.name = "DisliIkonu";
        return disliSprite;
    }

    // Merkeze göre (-0.5..0.5): gövde yarıçapı 0.30, diş ucu 0.45, delik 0.13
    static bool DisliIcindeMi(float x, float y)
    {
        float r = Mathf.Sqrt(x * x + y * y);
        if (r < 0.13f || r > 0.45f) return false;
        if (r <= 0.31f) return true;
        // Diş: 8 adet, her biri ~22° genişlik
        float aci = Mathf.Atan2(y, x);
        float dilim = 2f * Mathf.PI / 8f;
        float fark = Mathf.Abs(Mathf.Repeat(aci + dilim * 0.5f, dilim) - dilim * 0.5f);
        return fark <= 0.19f;
    }
}
