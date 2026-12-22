using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Avatar sahnesini ana menü yapar: üstte logo, ortada karakter, iki yanda kıyafet satırları
/// (ok, seçili parça, ok), altta 8 karakterin portresi, "Karakterlerim" rafı ve BAŞLA.
/// Ölçüler 1920×1080 referans tuvale göredir; 4:3 (~1660×1250) ve 20:9 (~2150×970) da sığar.
/// </summary>
[DefaultExecutionOrder(-50)]
public class AvatarSahneKurucu : MonoBehaviour
{
    public AvatarGorunumu avatarGorunumu;

    static readonly Color SariOyna = new Color(1f, 0.85f, 0.15f, 1f);
    static readonly Color KremCikis = new Color(0.96f, 0.90f, 0.78f, 1f);
    static readonly Color YaziKahve = new Color(0.35f, 0.20f, 0.10f, 1f);
    static readonly Color Krem = new Color(0.98f, 0.95f, 0.88f, 1f);
    static readonly Color PanelRengi = new Color(1f, 0.97f, 0.90f, 0.82f);
    static readonly Color KalpKirmizi = new Color(0.90f, 0.22f, 0.32f, 1f);
    static readonly Color Golge = new Color(0.35f, 0.20f, 0.10f, 0.28f);

    const float PanelGenislik = 440f;
    const float SatirYukseklik = 150f;
    const float PanelDolgu = 10f;
    const float OkCap = 120f;
    const float SimgeKutu = 134f;
    const float PortreCap = 120f;
    const float PortreAralik = 8f;
    // Panellerin dikey ortası: alttaki şerit ile üstteki logonun arası
    const float PanelKayma = 15f;

    static readonly Yuva[] SolSatirlar = { Yuva.Bas, Yuva.Gozluk, Yuva.Boyun, Yuva.Eldiven };
    // Elbise en altta: erkek karakterde yalnız o satır kalkar, diğerleri yerinden oynamaz
    static readonly Yuva[] SagSatirlar = { Yuva.Ust, Yuva.Alt, Yuva.Ayakkabi, Yuva.Elbise };

    void Awake()
    {
        if (avatarGorunumu == null)
            avatarGorunumu = Object.FindAnyObjectByType<AvatarGorunumu>();

        // Ses yöneticisi yoksa oluştur (clip'ler Inspector / Paket 6)
        SesYoneticisi.GarantiEt();

        EventSystemiGarantiEt();

        AvatarSecimEkrani mevcut = Object.FindAnyObjectByType<AvatarSecimEkrani>();
        if (mevcut != null)
        {
            MevcutCanvasaDolapUygula(mevcut);
            return;
        }

        GameObject canvasGo = new GameObject("AvatarCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();
        // AddComponent Awake menüyü kurar
        AvatarSecimEkrani secim = canvasGo.AddComponent<AvatarSecimEkrani>();
        secim.avatarGorunumu = avatarGorunumu;
    }

    /// <summary>Sahnedeki Canvas'ı ana menüye çevirir (Play başına bir kez).</summary>
    public static void MevcutCanvasaDolapUygula(AvatarSecimEkrani secim)
    {
        if (secim == null || !Application.isPlaying || secim.playDuzeniKuruldu)
            return;
        secim.playDuzeniKuruldu = true;

        EventSystemiGarantiEt();

        CanvasScaler scaler = secim.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            // Mobil + akıllı tahta: genişlik/yükseklik ortası
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        if (secim.avatarGorunumu == null)
            secim.avatarGorunumu = Object.FindAnyObjectByType<AvatarGorunumu>();

        // Sahnede kalan eski çocukları sil
        for (int i = secim.transform.childCount - 1; i >= 0; i--)
        {
            GameObject cocuk = secim.transform.GetChild(i).gameObject;
            cocuk.SetActive(false);
            Object.DestroyImmediate(cocuk);
        }

        Transform tuval = secim.transform;
        LogoyuKur(tuval);
        secim.solPanel = PanelKur(tuval, "SolPanel", 0f, SolSatirlar, secim);
        secim.sagPanel = PanelKur(tuval, "SagPanel", 1f, SagSatirlar, secim);
        PortreSeridiKur(tuval, secim);
        AltDugmeleriKur(tuval, secim);
        // Sol üst: ayarlar (müzik aç/kapa); seviye ekranıyla aynı bileşen
        AyarlarMenusu.Kur(tuval, new Vector2(100f, -90f));
        secim.raf = KayitRafi.Olustur(tuval, secim);
        DolapArkaPlaniniKur();
    }

    static void LogoyuKur(Transform tuval)
    {
        // Yan paneller ve köşe düğmeleri sığsın diye küçültülür
        OyunLogosu.Kur(tuval).transform.localScale = new Vector3(0.7f, 0.7f, 1f);
    }

    // x: 0 = sol kenar, 1 = sağ kenar
    static RectTransform PanelKur(Transform tuval, string ad, float x, Yuva[] yuvalar, AvatarSecimEkrani secim)
    {
        float yukseklik = yuvalar.Length * SatirYukseklik + PanelDolgu * 2f;
        Image panel = Kutu(tuval, ad, new Vector2(PanelGenislik, yukseklik), PanelRengi, 48f);
        RectTransform rt = panel.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(x, 0.5f);
        rt.pivot = new Vector2(x, 1f);
        // İki panel üstten hizalı; 4 satırlık panel ortalanır
        rt.anchoredPosition = new Vector2(x < 0.5f ? 20f : -20f, PanelKayma + yukseklik * 0.5f);

        for (int i = 0; i < yuvalar.Length; i++)
            SatirKur(rt, yuvalar[i], i, secim);
        return rt;
    }

    static void SatirKur(RectTransform panel, Yuva yuva, int sira, AvatarSecimEkrani secim)
    {
        GameObject kok = new GameObject("Satir_" + yuva, typeof(RectTransform), typeof(CanvasGroup));
        kok.transform.SetParent(panel, false);
        RectTransform rt = (RectTransform)kok.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(PanelGenislik - 20f, SatirYukseklik);
        rt.anchoredPosition = new Vector2(0f, -PanelDolgu - sira * SatirYukseklik);

        GardiropSatiri satir = new GardiropSatiri { yuva = yuva, kok = kok, grup = kok.GetComponent<CanvasGroup>() };

        Image kutu = Kutu(rt, "Kutu", new Vector2(SimgeKutu, SimgeKutu), Color.white, 32f);
        kutu.raycastTarget = false;
        satir.simge = Resim(kutu.transform, "Simge", null, Color.white);
        Yay(satir.simge.rectTransform, new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f));

        float okX = (PanelGenislik - 20f - OkCap) * 0.5f;
        satir.onceki = OkButonu(rt, "Onceki", new Vector2(-okX, 0f), true);
        satir.sonraki = OkButonu(rt, "Sonraki", new Vector2(okX, 0f), false);
        satir.onceki.onClick.AddListener(() => secim.ParcaDegistir(yuva, -1));
        satir.sonraki.onClick.AddListener(() => secim.ParcaDegistir(yuva, 1));

        secim.satirlar.Add(satir);
    }

    static void PortreSeridiKur(Transform tuval, AvatarSecimEkrani secim)
    {
        int n = Gardirop.KarakterSayisi;
        secim.portreler = new KarakterResmi[n];
        secim.portreHalkalari = new GameObject[n];
        float genislik = n * PortreCap + (n - 1) * PortreAralik;

        for (int i = 0; i < n; i++)
        {
            Button dugme = DaireDugme(tuval, "Portre" + i, PortreCap, Krem);
            RectTransform rt = (RectTransform)dugme.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(
                -genislik * 0.5f + PortreCap * 0.5f + i * (PortreCap + PortreAralik), 20f + PortreCap * 0.5f);

            // Seçili karakterin halkası daire zeminin arkasında durur
            Image halka = Resim(dugme.transform, "Halka", UiSekilleri.DaireAl(), SariOyna);
            Yay(halka.rectTransform, new Vector2(-0.09f, -0.09f), new Vector2(1.09f, 1.09f));
            Image zemin = Resim(dugme.transform, "Zemin", UiSekilleri.DaireAl(), Krem);
            Yay(zemin.rectTransform, Vector2.zero, Vector2.one);
            zemin.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            // Ana Image yalnız dokunma alanı; halka onun üstünde görünmesin diye saydam
            dugme.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);

            secim.portreler[i] = KarakterResmi.Olustur(zemin.transform, true);
            secim.portreHalkalari[i] = halka.gameObject;
            int karakter = i;
            dugme.onClick.AddListener(() => secim.KarakterSec(karakter));
        }
    }

    static void AltDugmeleriKur(Transform tuval, AvatarSecimEkrani secim)
    {
        Button oyna = Dugme(tuval, "OynaButon", new Vector2(260f, 140f), SariOyna, 70f);
        Kose(oyna, new Vector2(1f, 0f), new Vector2(-24f, 24f));
        Yazi(oyna.transform, "BAŞLA", 56f, YaziKahve);
        oyna.onClick.AddListener(secim.DevamEt);

        Button cikis = Dugme(tuval, "CikisButon", new Vector2(190f, 80f), KremCikis, 40f);
        Kose(cikis, new Vector2(1f, 1f), new Vector2(-40f, -50f));
        Yazi(cikis.transform, "Çıkış", 34f, YaziKahve);
        cikis.onClick.AddListener(secim.Cikis);

        Button raf = Dugme(tuval, "RafButon", new Vector2(260f, 140f), KremCikis, 56f);
        Kose(raf, new Vector2(0f, 0f), new Vector2(20f, 24f));
        Image kalp = Resim(raf.transform, "Kalp", UiSekilleri.KalpAl(), KalpKirmizi);
        Yay(kalp.rectTransform, new Vector2(0.34f, 0.40f), new Vector2(0.66f, 0.96f));
        TextMeshProUGUI rafYazi = Yazi(raf.transform, "Karakterlerim", 32f, YaziKahve);
        Yay(rafYazi.rectTransform, new Vector2(0f, 0.04f), new Vector2(1f, 0.42f));
        raf.onClick.AddListener(secim.RafiAc);
        secim.rafButon = (RectTransform)raf.transform;

        // Kaydet: karakterin hemen yanında, baş ile kuyruk arasındaki boşlukta
        Button kaydet = DaireDugme(tuval, "KaydetButon", 130f, Krem);
        RectTransform rt = (RectTransform)kaydet.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(285f, 40f);
        Image buyukKalp = Resim(kaydet.transform, "Kalp", UiSekilleri.KalpAl(), KalpKirmizi);
        Yay(buyukKalp.rectTransform, new Vector2(0.18f, 0.16f), new Vector2(0.82f, 0.80f));
        TextMeshProUGUI kaydetYazi = Yazi(kaydet.transform, "Kaydet", 34f, Color.white);
        Yay(kaydetYazi.rectTransform, new Vector2(-0.2f, -0.34f), new Vector2(1.2f, 0f));
        OyunFontu.Kontur(kaydetYazi, 0.25f, new Color32(80, 45, 20, 255));
        kaydet.onClick.AddListener(secim.Kaydet);
        secim.kaydetButon = rt;
    }

    static void Kose(Button dugme, Vector2 kose, Vector2 konum)
    {
        RectTransform rt = (RectTransform)dugme.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = kose;
        rt.anchoredPosition = konum;
    }

    /// <summary>Krem daire içinde ok. Sola bakması için ikon çevrilir.</summary>
    static Button OkButonu(Transform parent, string ad, Vector2 konum, bool sola)
    {
        Button btn = DaireDugme(parent, ad, OkCap, Krem);
        ((RectTransform)btn.transform).anchoredPosition = konum;

        Image ikon = Resim(btn.transform, "Ikon", OkSpriteYukle(), Color.white);
        ikon.preserveAspect = true;
        Yay(ikon.rectTransform, new Vector2(0.16f, 0.22f), new Vector2(0.84f, 0.78f));
        if (sola)
            ikon.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
        return btn;
    }

    // ---- Ortak küçük yapı taşları (KayitRafi da kullanır) ----

    internal static Image Resim(Transform parent, string ad, Sprite sprite, Color renk)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = renk;
        img.raycastTarget = false;
        return img;
    }

    internal static void Yay(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    internal static Image Kutu(Transform parent, string ad, Vector2 boyut, Color renk, float yaricap)
    {
        Image img = Resim(parent, ad, null, renk);
        UiSekilleri.YuvarlakKoseUygula(img, yaricap);
        img.rectTransform.sizeDelta = boyut;
        img.raycastTarget = true;
        return img;
    }

    internal static Button Dugme(Transform parent, string ad, Vector2 boyut, Color renk, float yaricap)
    {
        Image img = Kutu(parent, ad, boyut, renk, yaricap);
        return DugmeYap(img);
    }

    internal static Button DaireDugme(Transform parent, string ad, float cap, Color renk)
    {
        Image img = Resim(parent, ad, UiSekilleri.DaireAl(), renk);
        img.rectTransform.sizeDelta = new Vector2(cap, cap);
        img.raycastTarget = true;
        return DugmeYap(img);
    }

    static Button DugmeYap(Image img)
    {
        Button btn = img.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        Shadow golge = img.gameObject.AddComponent<Shadow>();
        golge.effectColor = Golge;
        golge.effectDistance = new Vector2(0f, -6f);
        // Çalışma zamanında doğan düğmeleri SesYoneticisi taramaz
        img.gameObject.AddComponent<ButonTiklamaSesi>();
        return btn;
    }

    internal static TextMeshProUGUI Yazi(Transform parent, string metin, float punto, Color renk)
    {
        GameObject go = new GameObject("Yazi", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Yay((RectTransform)go.transform, Vector2.zero, Vector2.one);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = metin;
        tmp.font = OyunFontu.Al();
        tmp.fontSize = punto;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = renk;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;
        return tmp;
    }

    /// <summary>Giyinme odası görselini tüm kamerayı kaplayan arka plan yapar.</summary>
    static void DolapArkaPlaniniKur()
    {
        GameObject eski = GameObject.Find("DolapSahne");
        if (eski != null)
            Object.DestroyImmediate(eski);

        Camera cam = Camera.main;
        if (cam != null)
            cam.backgroundColor = new Color(0.96f, 0.97f, 0.98f, 1f);

        Sprite dolap = DolapSpriteYukle();
        if (dolap == null)
        {
            Debug.LogWarning("AvatarSahneKurucu: dolap_arkaplan yüklenemedi. Resources/dolap_arkaplan kontrol et.");
            return;
        }

        // Kameranın gördüğü dünya boyutu
        float yukseklik = 10f;
        float genislik = 16f;
        if (cam != null && cam.orthographic)
        {
            yukseklik = cam.orthographicSize * 2f;
            genislik = yukseklik * cam.aspect;
        }

        // En-boy bozulmadan ekranı kapla
        float olcek = Mathf.Max(
            genislik / Mathf.Max(0.001f, dolap.bounds.size.x),
            yukseklik / Mathf.Max(0.001f, dolap.bounds.size.y));

        GameObject go = new GameObject("DolapArkaPlan");
        go.transform.SetParent(new GameObject("DolapSahne").transform, false);
        go.transform.localScale = new Vector3(olcek, olcek, 1f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = dolap;
        sr.sortingOrder = -50;
    }

    /// <summary>Giyinme odası sprite'ını Resources'tan yükler.</summary>
    static Sprite DolapSpriteYukle()
    {
        Sprite sprite = Resources.Load<Sprite>("dolap_arkaplan");
        if (sprite != null)
            return sprite;

        Texture2D tex = Resources.Load<Texture2D>("dolap_arkaplan");
        if (tex == null)
            return null;

        return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
    }

    /// <summary>Okun ana gövdesi. Editörde dilim, build'de dosyadaki aynı dikdörtgen.</summary>
    static Sprite OkSpriteYukle()
    {
#if UNITY_EDITOR
        Object[] hepsi = AssetDatabase.LoadAllAssetsAtPath("Assets/_Art/Avatar/UI/ui_icon_sag_ok.png");
        if (hepsi != null)
        {
            for (int i = 0; i < hepsi.Length; i++)
            {
                Sprite s = hepsi[i] as Sprite;
                if (s != null && s.name == "ui_icon_sag_ok_0")
                    return s;
            }
        }
#endif
        string tam = Path.Combine(Application.dataPath, "_Art/Avatar/UI/ui_icon_sag_ok.png");
        if (!File.Exists(tam))
            // Build: ham dosya yok, katalogdaki aynı dilim
            return GorselKatalogu.SpriteBul("Assets/_Art/Avatar/UI/ui_icon_sag_ok.png", "ui_icon_sag_ok_0");

        byte[] bayt = File.ReadAllBytes(tam);
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!tex.LoadImage(bayt))
            return null;

        // Sprite sheet'teki büyük ok (meta rect)
        const int x = 13;
        const int y = 75;
        const int w = 495;
        const int h = 366;
        if (x + w > tex.width || y + h > tex.height)
            return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);

        return Sprite.Create(tex, new Rect(x, y, w, h), new Vector2(0.5f, 0.5f), 100f);
    }

    static void EventSystemiGarantiEt()
    {
        EventSystem es = Object.FindAnyObjectByType<EventSystem>();
        if (es == null)
        {
            GameObject go = new GameObject("EventSystem");
            es = go.AddComponent<EventSystem>();
        }

#if ENABLE_INPUT_SYSTEM
        if (es.GetComponent<InputSystemUIInputModule>() == null)
            es.gameObject.AddComponent<InputSystemUIInputModule>();
        StandaloneInputModule eski = es.GetComponent<StandaloneInputModule>();
        if (eski != null)
            Object.DestroyImmediate(eski);
#else
        if (es.GetComponent<StandaloneInputModule>() == null)
            es.gameObject.AddComponent<StandaloneInputModule>();
#endif
    }
}
