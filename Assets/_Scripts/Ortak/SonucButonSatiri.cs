using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Sonuç / seviye sonu / duraklat panellerinin ortak buton düzeni.
/// Soldan sağa SIRA her yerde aynı: Ana Menü | Yeniden Başla | Devam (Sonraki Seviye).
/// İki mini oyunun bitiş kartı satırı buradan kurulur; duraklatma menüsü aynı sırayı
/// <see cref="Diz"/> ile uygular.
/// </summary>
public static class SonucButonSatiri
{
    /// <summary>Bitiş kartında butonlar arası yatay uzaklık.</summary>
    public const float SonucAralik = 235f;

    /// <summary>Duraklatma menüsünde butonlar arası yatay uzaklık.</summary>
    public const float DuraklatAralik = 240f;

    // Yan butonlar büyük ve renkli, Yeniden Başla en büyük (küçük parmak / tahta için)
    const float YanBoy = 150f;
    const float TekrarBoy = 178f;
    // Butonların beyaz dış halkasının kalınlığı
    const float HalkaKalinligi = 9f;

    static readonly Color AnaMenuRengi = new Color(0.23f, 0.52f, 1f, 1f);
    static readonly Color TekrarRengi = new Color(1f, 0.5f, 0.15f, 1f);
    static readonly Color SonrakiRengi = new Color(0.22f, 0.76f, 0.27f, 1f);

    /// <summary>Kurulan satırın üç butonu.</summary>
    public struct Dugmeler
    {
        public Button anaMenu;
        public Button tekrar;
        public Button sonraki;
    }

    /// <summary>
    /// Üç butonu aynı yatay hizada Ana Menü (sol) | Yeniden Başla (orta) | Devam/Sonraki (sağ)
    /// olacak şekilde yerleştirir. Y konumuna dokunmaz.
    /// </summary>
    public static void Diz(Transform anaMenu, Transform tekrar, Transform ileri, float aralik)
    {
        XYaz(anaMenu, -aralik);
        XYaz(tekrar, 0f);
        XYaz(ileri, aralik);
    }

    /// <summary>
    /// Bitiş kartı altında "ButonSatiri" kurar (Ana Menü | Yeniden Başla | Sonraki Seviye).
    /// Eylemler null olabilir (yönetici kendisi bağlıyorsa).
    /// </summary>
    public static Dugmeler Kur(
        Transform kart,
        Sprite tekrarSprite,
        Sprite sonrakiSprite,
        UnityAction anaMenuEylemi,
        UnityAction tekrarEylemi,
        UnityAction sonrakiEylemi)
    {
        GameObject satir = new GameObject("ButonSatiri", typeof(RectTransform));
        satir.transform.SetParent(kart, false);
        RectTransform rt = satir.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, -180f);
        rt.sizeDelta = new Vector2(720f, 190f);

        Dugmeler d;
        d.anaMenu = IkonButonu(satir.transform, "AnaMenu", AnaMenuRengi, EvSpriteAl(), null, YanBoy, anaMenuEylemi);
        d.tekrar = IkonButonu(satir.transform, "TekrarDene", TekrarRengi, tekrarSprite, null, TekrarBoy, tekrarEylemi);
        d.sonraki = IkonButonu(satir.transform, "SonrakiLevel", SonrakiRengi, sonrakiSprite, "›", YanBoy, sonrakiEylemi);
        Diz(d.anaMenu.transform, d.tekrar.transform, d.sonraki.transform, SonucAralik);
        return d;
    }

    static Sprite evSprite;

    /// <summary>
    /// Ana Menü ikonu: kodla çizilmiş beyaz ev (OyunFontu'nda ev glifi yok, metin olarak kullanılmaz).
    /// </summary>
    public static Sprite EvSpriteAl()
    {
        if (evSprite == null)
            evSprite = Resources.Load<Sprite>(UiSekilleri.ResourcesKlasoru + EvIkonuAdi);
        if (evSprite == null)
            evSprite = EvCiz(false);
        return evSprite;
    }

    public const string EvIkonuAdi = "EvIkonu";

    /// <summary>Ev ikonunu kodla çizer; <paramref name="okunabilir"/> Editor bake aracı içindir.</summary>
    public static Sprite EvCiz(bool okunabilir)
    {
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
                        float nx = (x + (sx + 0.5f) / ss) / n;
                        float ny = (y + (sy + 0.5f) / ss) / n;
                        if (EvIcindeMi(nx, ny))
                        {
                            dolu++;
                        }
                    }
                }

                px[y * n + x] = new Color(1f, 1f, 1f, dolu / (float)(ss * ss));
            }
        }

        tex.SetPixels(px);
        tex.Apply(false, !okunabilir);
        Sprite sp = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        sp.name = EvIkonuAdi;
        return sp;
    }

    // Normalize (0..1, y yukarı): çatı üçgeni + gövde, kapı oyuk
    static bool EvIcindeMi(float x, float y)
    {
        // Çatı: tepe (0.5, 0.86), taban y=0.50, x 0.10..0.90
        if (y >= 0.50f && y <= 0.86f)
        {
            float yari = 0.40f * (0.86f - y) / 0.36f;
            return Mathf.Abs(x - 0.5f) <= yari;
        }

        // Gövde
        if (x >= 0.22f && x <= 0.78f && y >= 0.14f && y < 0.50f)
        {
            bool kapi = x >= 0.43f && x <= 0.57f && y <= 0.36f;
            return !kapi;
        }

        return false;
    }

    static void XYaz(Transform t, float x)
    {
        if (t == null)
        {
            return;
        }

        RectTransform rt = t as RectTransform;
        if (rt != null)
        {
            rt.anchoredPosition = new Vector2(x, rt.anchoredPosition.y);
        }
    }

    /// <summary>
    /// Beyaz halkalı, dolu renkli yuvarlak buton. Yeniden Başla için hazır daire PNG varsa dolgu odur;
    /// diğerlerinde renkli daire + beyaz ikon (sprite yoksa glif yedeği).
    /// </summary>
    static Button IkonButonu(
        Transform parent,
        string ad,
        Color daireRenk,
        Sprite ikonSprite,
        string glyphYedek,
        float boy,
        UnityAction eylem)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(boy, boy);

        // Kök: beyaz halka (dokunma alanı da budur)
        Image halka = go.GetComponent<Image>();
        halka.sprite = UiSekilleri.DaireAl();
        halka.type = Image.Type.Simple;
        halka.color = Color.white;

        // İç dolgu: renkli daire ya da Yeniden Başla PNG'si
        bool pngDolgu = ikonSprite != null && ad == "TekrarDene";
        GameObject dolguGo = new GameObject("Dolgu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        dolguGo.transform.SetParent(go.transform, false);
        RectTransform dRt = dolguGo.GetComponent<RectTransform>();
        dRt.anchorMin = dRt.anchorMax = dRt.pivot = new Vector2(0.5f, 0.5f);
        dRt.anchoredPosition = Vector2.zero;
        float ic = boy - HalkaKalinligi * 2f;
        dRt.sizeDelta = new Vector2(ic, ic);
        Image dolgu = dolguGo.GetComponent<Image>();
        dolgu.sprite = pngDolgu ? ikonSprite : UiSekilleri.DaireAl();
        dolgu.preserveAspect = true;
        dolgu.color = pngDolgu ? Color.white : daireRenk;
        dolgu.raycastTarget = false;

        Button btn = go.GetComponent<Button>();
        // Basılı/pasif renk tonu dolguya uygulanır
        btn.targetGraphic = dolgu;

        if (!pngDolgu)
        {
            // Üst yarıda parlak şerit: şeker buton görünümü
            GameObject parlakGo = new GameObject("Parlama", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            parlakGo.transform.SetParent(go.transform, false);
            RectTransform pRt = parlakGo.GetComponent<RectTransform>();
            pRt.anchorMin = pRt.anchorMax = pRt.pivot = new Vector2(0.5f, 0.5f);
            pRt.anchoredPosition = new Vector2(0f, ic * 0.22f);
            pRt.sizeDelta = new Vector2(ic * 0.66f, ic * 0.30f);
            Image parlak = parlakGo.GetComponent<Image>();
            parlak.sprite = YumusakPariltiYardimcisi.ElipsSpriteAl();
            parlak.color = new Color(1f, 1f, 1f, 0.35f);
            parlak.raycastTarget = false;

            if (ikonSprite != null)
            {
                GameObject ikonGo = new GameObject("Ikon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                ikonGo.transform.SetParent(go.transform, false);
                RectTransform iRt = ikonGo.GetComponent<RectTransform>();
                iRt.anchorMin = iRt.anchorMax = iRt.pivot = new Vector2(0.5f, 0.5f);
                iRt.anchoredPosition = Vector2.zero;
                iRt.sizeDelta = new Vector2(ic * 0.56f, ic * 0.56f);
                Image iImg = ikonGo.GetComponent<Image>();
                iImg.sprite = ikonSprite;
                iImg.preserveAspect = true;
                iImg.color = Color.white;
                iImg.raycastTarget = false;
            }
            else if (!string.IsNullOrEmpty(glyphYedek))
            {
                GameObject yaziGo = new GameObject("Yazi", typeof(RectTransform));
                yaziGo.transform.SetParent(go.transform, false);
                TextMeshProUGUI yazi = yaziGo.AddComponent<TextMeshProUGUI>();
                OyunFontu.Uygula(yazi);
                yazi.text = glyphYedek;
                yazi.fontSize = ic * 0.6f;
                yazi.alignment = TextAlignmentOptions.Center;
                yazi.fontStyle = FontStyles.Bold;
                yazi.color = Color.white;
                yazi.raycastTarget = false;
                RectTransform yRt = yazi.rectTransform;
                yRt.anchorMin = yRt.anchorMax = yRt.pivot = new Vector2(0.5f, 0.5f);
                yRt.anchoredPosition = Vector2.zero;
                yRt.sizeDelta = new Vector2(ic, ic);
                OyunFontu.Kontur(yazi, 0.2f, new Color32(20, 60, 20, 255));
            }
        }

        go.AddComponent<ButonTiklamaSesi>();
        if (eylem != null)
        {
            btn.onClick.AddListener(eylem);
        }

        return btn;
    }
}
