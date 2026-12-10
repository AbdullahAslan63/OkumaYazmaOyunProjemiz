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
    public const float SonucAralik = 190f;

    /// <summary>Duraklatma menüsünde butonlar arası yatay uzaklık.</summary>
    public const float DuraklatAralik = 240f;

    // Yan ikonlar soft, Yeniden Başla dominant
    const float YanBoy = 110f;
    const float TekrarBoy = 140f;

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
        rt.sizeDelta = new Vector2(700f, 150f);

        Color turuncuTok = new Color(1f, 0.5f, 0.22f, 1f);
        Color turuncuSoft = new Color(1f, 0.62f, 0.38f, 1f);

        Dugmeler d;
        d.anaMenu = IkonButonu(satir.transform, "AnaMenu", turuncuSoft, EvSpriteAl(), null, YanBoy, anaMenuEylemi);
        d.tekrar = IkonButonu(satir.transform, "TekrarDene", turuncuTok, tekrarSprite, null, TekrarBoy, tekrarEylemi);
        d.sonraki = IkonButonu(satir.transform, "SonrakiLevel", turuncuSoft, sonrakiSprite, "›", YanBoy, sonrakiEylemi);
        Diz(d.anaMenu.transform, d.tekrar.transform, d.sonraki.transform, SonucAralik);
        return d;
    }

    static Sprite evSprite;

    /// <summary>
    /// Ana Menü ikonu: kodla çizilmiş beyaz ev (OyunFontu'nda ev glifi yok, metin olarak kullanılmaz).
    /// </summary>
    public static Sprite EvSpriteAl()
    {
        if (evSprite != null)
        {
            return evSprite;
        }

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
        tex.Apply();
        evSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        evSprite.name = "EvIkonu";
        return evSprite;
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

        Image img = go.GetComponent<Image>();
        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;

        // Yeniden Başla: tam daire PNG varsa doğrudan kullanılır
        if (ikonSprite != null && ad == "TekrarDene")
        {
            img.sprite = ikonSprite;
            img.preserveAspect = true;
            img.color = Color.white;
        }
        else
        {
            img.sprite = YumusakPariltiYardimcisi.ElipsSpriteAl();
            img.type = Image.Type.Simple;
            img.color = daireRenk;

            if (ikonSprite != null)
            {
                GameObject ikonGo = new GameObject("Ikon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                ikonGo.transform.SetParent(go.transform, false);
                RectTransform iRt = ikonGo.GetComponent<RectTransform>();
                iRt.anchorMin = iRt.anchorMax = iRt.pivot = new Vector2(0.5f, 0.5f);
                iRt.anchoredPosition = Vector2.zero;
                iRt.sizeDelta = new Vector2(64f, 64f);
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
                yazi.fontSize = 56f;
                yazi.alignment = TextAlignmentOptions.Center;
                yazi.fontStyle = FontStyles.Bold;
                yazi.color = Color.white;
                yazi.raycastTarget = false;
                RectTransform yRt = yazi.rectTransform;
                yRt.anchorMin = yRt.anchorMax = yRt.pivot = new Vector2(0.5f, 0.5f);
                yRt.anchoredPosition = Vector2.zero;
                yRt.sizeDelta = new Vector2(100f, 100f);
                OyunFontu.Kontur(yazi, 0.2f, new Color32(90, 30, 10, 255));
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
