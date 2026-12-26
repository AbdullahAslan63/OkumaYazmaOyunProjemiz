using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// Avatar sahnesini ana menü yapar: üstte logo, ortada karakter, iki yanda kıyafet satırları
/// (ok, seçili parça, ok), altta 8 karakterin portresi, "Karakterlerim" rafı ve BAŞLA.
/// Görünüm dolap gibi: ahşap çerçeveli paneller, satır aralarında raf tahtası.
/// Ölçüler 1920×1080 referans tuvale göredir; 4:3 (~1660×1250) ve 20:9 (~2150×970) da sığar.
/// </summary>
[DefaultExecutionOrder(-50)]
public class AvatarSahneKurucu : MonoBehaviour
{
    public AvatarGorunumu avatarGorunumu;

    // Menü paleti (KayitRafi ve ParcaSecici de kullanır)
    internal static readonly Color Ahsap = new Color(0.72f, 0.44f, 0.22f, 1f);
    internal static readonly Color Krem = new Color(1f, 0.96f, 0.88f, 1f);
    internal static readonly Color Yuvacik = new Color(0.92f, 0.86f, 0.74f, 1f);
    internal static readonly Color Secili = new Color(1f, 0.62f, 0.10f, 1f);
    internal static readonly Color YaziKahve = new Color(0.35f, 0.20f, 0.10f, 1f);
    internal static readonly Color Kirmizi = new Color(0.90f, 0.32f, 0.30f, 1f);
    internal static readonly Color YokRengi = new Color(0.62f, 0.52f, 0.42f, 1f);
    static readonly Color SariOyna = new Color(1f, 0.85f, 0.15f, 1f);
    static readonly Color OkZemini = new Color(0.98f, 0.86f, 0.62f, 1f);
    internal static readonly Color PortreZemini = new Color(0.78f, 0.90f, 0.93f, 1f);
    static readonly Color KalpKirmizi = new Color(0.90f, 0.22f, 0.32f, 1f);
    static readonly Color Golge = new Color(0.35f, 0.20f, 0.10f, 0.35f);

    // Köşe öğelerinin ekran kenarına uzaklığı
    const float Kenar = 24f;
    const float CerceveKalinligi = 10f;
    const float PanelGenislik = 440f;
    const float SatirYukseklik = 150f;
    const float PanelDolgu = 14f;
    const float OkCap = 108f;
    const float SimgeKutu = 128f;
    const float PortreCap = 116f;
    const float PortreAralik = 10f;
    // Alt şerit: raf düğmesi, portre tepsisi ve BAŞLA aynı boyda, aynı hizada
    const float AltBoy = 140f;
    const float UstBoy = 96f;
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
        RectTransform alan = GuvenliAlan.Olustur(tuval);
        LogoyuKur(alan);
        secim.solPanel = PanelKur(alan, "SolPanel", 0f, SolSatirlar, secim);
        secim.sagPanel = PanelKur(alan, "SagPanel", 1f, SagSatirlar, secim);
        PortreSeridiKur(alan, secim);
        DugmeleriKur(alan, secim);
        secim.secici = ParcaSecici.Olustur(alan, secim);
        // Sol üst: ayarlar (müzik aç/kapa); seviye ekranıyla aynı bileşen
        AyarlarMenusu.Kur(alan, new Vector2(Kenar + UstBoy * 0.5f, -Kenar - UstBoy * 0.5f));
        secim.raf = KayitRafi.Olustur(tuval, secim);
        DolapArkaPlaniniKur();
    }

    static void LogoyuKur(Transform tuval)
    {
        // Yan paneller ve köşe düğmeleri sığsın diye küçültülür
        OyunLogosu.Kur(tuval).transform.localScale = new Vector3(0.7f, 0.7f, 1f);
    }

    internal static Vector2 PanelBoyutu(int satir)
    {
        return new Vector2(PanelGenislik, satir * SatirYukseklik + PanelDolgu * 2f);
    }

    // x: 0 = sol kenar, 1 = sağ kenar
    static RectTransform PanelKur(Transform tuval, string ad, float x, Yuva[] yuvalar, AvatarSecimEkrani secim)
    {
        Vector2 boyut = PanelBoyutu(yuvalar.Length);
        RectTransform rt = Cerceve(tuval, ad, boyut, 48f).rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(x, 0.5f);
        rt.pivot = new Vector2(x, 1f);
        // İki panel üstten hizalı; 4 satırlık panel ortalanır
        rt.anchoredPosition = new Vector2(x < 0.5f ? Kenar : -Kenar, PanelKayma + boyut.y * 0.5f);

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
        rt.sizeDelta = new Vector2(PanelGenislik - CerceveKalinligi * 2f, SatirYukseklik);
        rt.anchoredPosition = new Vector2(0f, -PanelDolgu - sira * SatirYukseklik);

        GardiropSatiri satir = new GardiropSatiri { yuva = yuva, kok = kok, grup = kok.GetComponent<CanvasGroup>() };

        if (sira > 0)
        {
            Image tahta = Resim(rt, "RafTahtasi", null, Ahsap);
            tahta.rectTransform.anchorMin = new Vector2(0f, 1f);
            tahta.rectTransform.anchorMax = Vector2.one;
            tahta.rectTransform.sizeDelta = new Vector2(0f, 6f);
        }

        // Resme dokununca bütün parçalar açılır
        Button kutu = Dugme(rt, "Kutu", new Vector2(SimgeKutu, SimgeKutu), Color.white, 32f);
        kutu.onClick.AddListener(() => secim.SeciciAc(yuva));
        satir.kutu = kutu;
        satir.simge = Resim(kutu.transform, "Simge", null, Color.white);
        Yay(satir.simge.rectTransform, new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f));
        Image yok = Resim(kutu.transform, "Yok", UiSekilleri.YokAl(), YokRengi);
        Yay(yok.rectTransform, new Vector2(0.62f, 0.06f), new Vector2(0.94f, 0.38f));
        satir.yok = yok.gameObject;

        float okX = (PanelGenislik - CerceveKalinligi * 2f - OkCap) * 0.5f - 12f;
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

        RectTransform tepsi = Cerceve(tuval, "PortreTepsisi", new Vector2(genislik + 44f, AltBoy), AltBoy * 0.5f).rectTransform;
        tepsi.anchorMin = tepsi.anchorMax = new Vector2(0.5f, 0f);
        tepsi.anchoredPosition = new Vector2(0f, Kenar + AltBoy * 0.5f);

        for (int i = 0; i < n; i++)
        {
            Button dugme = DaireDugme(tepsi, "Portre" + i, PortreCap, Krem);
            ((RectTransform)dugme.transform).anchoredPosition = new Vector2(
                -genislik * 0.5f + PortreCap * 0.5f + i * (PortreCap + PortreAralik), 0f);

            // Seçili karakterin halkası daire zeminin arkasında durur
            Image halka = Resim(dugme.transform, "Halka", UiSekilleri.DaireAl(), Secili);
            Yay(halka.rectTransform, new Vector2(-0.08f, -0.08f), new Vector2(1.08f, 1.08f));
            Image zemin = Resim(dugme.transform, "Zemin", UiSekilleri.DaireAl(), PortreZemini);
            Yay(zemin.rectTransform, new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.98f));
            zemin.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            // Ana Image yalnız dokunma alanı; halka onun üstünde görünmesin diye saydam
            dugme.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);

            secim.portreler[i] = KarakterResmi.Olustur(zemin.transform, true);
            secim.portreHalkalari[i] = halka.gameObject;
            int karakter = i;
            dugme.onClick.AddListener(() => secim.KarakterSec(karakter));
        }
    }

    static void DugmeleriKur(Transform tuval, AvatarSecimEkrani secim)
    {
        // Ekranın tek sarı düğmesi: asıl eylem
        Button oyna = Dugme(tuval, "OynaButon", new Vector2(260f, AltBoy), SariOyna, 56f);
        Kose(oyna, new Vector2(1f, 0f), new Vector2(-Kenar, Kenar));
        Yazi(oyna.transform, "BAŞLA", 58f, YaziKahve);
        oyna.onClick.AddListener(secim.DevamEt);
        secim.oynaButon = oyna.transform;

        Button cikis = Dugme(tuval, "CikisButon", new Vector2(190f, UstBoy), Krem, UstBoy * 0.5f);
        Kose(cikis, new Vector2(1f, 1f), new Vector2(-Kenar, -Kenar));
        Yazi(cikis.transform, "Çıkış", 36f, YaziKahve);
        cikis.onClick.AddListener(secim.Cikis);

        Button raf = KalpliDugme(tuval, "RafButon", new Vector2(260f, AltBoy), "Karakterlerim", 32f);
        Kose(raf, new Vector2(0f, 0f), new Vector2(Kenar, Kenar));
        raf.onClick.AddListener(secim.RafiAc);
        secim.rafButon = (RectTransform)raf.transform;

        // Kaydet: karakterin hemen yanında, baş ile kuyruk arasındaki boşlukta
        Button kaydet = KalpliDugme(tuval, "KaydetButon", new Vector2(140f, AltBoy), "Kaydet", 32f);
        RectTransform rt = (RectTransform)kaydet.transform;
        rt.anchoredPosition = new Vector2(285f, 40f);
        kaydet.onClick.AddListener(secim.Kaydet);
        secim.kaydetButon = rt;
    }

    /// <summary>Üstte kalp, altta yazı: Kaydet ve raf aynı işaretle birbirine bağlanır.</summary>
    static Button KalpliDugme(Transform tuval, string ad, Vector2 boyut, string metin, float punto)
    {
        Button dugme = Dugme(tuval, ad, boyut, Krem, 44f);
        Image kalp = Resim(dugme.transform, "Kalp", UiSekilleri.KalpAl(), KalpKirmizi);
        kalp.preserveAspect = true;
        Yay(kalp.rectTransform, new Vector2(0f, 0.38f), new Vector2(1f, 0.96f));
        TextMeshProUGUI yazi = Yazi(dugme.transform, metin, punto, YaziKahve);
        Yay(yazi.rectTransform, new Vector2(0f, 0.06f), new Vector2(1f, 0.40f));
        return dugme;
    }

    static void Kose(Button dugme, Vector2 kose, Vector2 konum)
    {
        RectTransform rt = (RectTransform)dugme.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = kose;
        rt.anchoredPosition = konum;
    }

    /// <summary>Daire içinde sade ok. Sola bakması için ikon çevrilir.</summary>
    static Button OkButonu(Transform parent, string ad, Vector2 konum, bool sola)
    {
        Button btn = DaireDugme(parent, ad, OkCap, OkZemini);
        ((RectTransform)btn.transform).anchoredPosition = konum;

        Image ikon = Resim(btn.transform, "Ikon", UiSekilleri.OkAl(), YaziKahve);
        Yay(ikon.rectTransform, new Vector2(0.22f, 0.22f), new Vector2(0.78f, 0.78f));
        if (sola)
            ikon.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
        return btn;
    }

    // ---- Ortak küçük yapı taşları (KayitRafi ve ParcaSecici de kullanır) ----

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

    /// <summary>Ahşap çerçeveli krem pano.</summary>
    internal static Image Cerceve(Transform parent, string ad, Vector2 boyut, float yaricap)
    {
        Image dis = Kutu(parent, ad, boyut, Ahsap, yaricap);
        GolgeEkle(dis);
        Image ic = Kutu(dis.transform, "Zemin", Vector2.zero, Krem, yaricap - CerceveKalinligi);
        ic.raycastTarget = false;
        Yay(ic.rectTransform, Vector2.zero, Vector2.one);
        ic.rectTransform.offsetMin = new Vector2(CerceveKalinligi, CerceveKalinligi);
        ic.rectTransform.offsetMax = -ic.rectTransform.offsetMin;
        return dis;
    }

    static void GolgeEkle(Image img)
    {
        Shadow golge = img.gameObject.AddComponent<Shadow>();
        golge.effectColor = Golge;
        golge.effectDistance = new Vector2(0f, -6f);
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
        GolgeEkle(img);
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
