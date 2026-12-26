using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Kodla çizilen keskin kenarlı UI şekilleri: yuvarlak köşeli dörtgen (9 dilim), daire, güneş ışınları.
/// Şekiller beyaz çizilir, rengi Image.color verir. Her doku bir kez üretilip önbellekte tutulur.
/// (YumusakPariltiYardimcisi'nin şekilleri yumuşak kenarlı parıltılardır; bunlar net kenarlı kart/buton içindir.)
/// </summary>
public static class UiSekilleri
{
    // Yuvarlak dörtgen dokusunun köşe yarıçapı (piksel = UI birimi, ppu 100)
    public const float KoseYaricapi = 48f;

    // Bake edilmiş PNG'ler (Assets/_Art/Ortak/Resources/UI/Sekiller); sahneye kaydedilebilmeleri için
    // önce bunlar yüklenir, yoksa doku kodla çizilir.
    public const string ResourcesKlasoru = "UI/Sekiller/";
    public const string YuvarlakDortgenAdi = "UiYuvarlakDortgen";
    public const string DaireAdi = "UiDaire";
    public const string IsinlarAdi = "UiIsinlar";
    public const string DuzBeyazAdi = "UiDuzBeyaz";

    static Sprite yuvarlakDortgen;
    static Sprite daire;
    static Sprite isinlar;
    static Sprite duzBeyaz;
    static Sprite kalp;
    static Sprite ok;
    static Sprite yok;

    // Editor bake aracı okunabilir doku ister; normalde GPU'ya yüklenip CPU kopyası bırakılır
    static bool okunabilirUret;

    static Sprite AssettenYukle(string ad)
    {
        return Resources.Load<Sprite>(ResourcesKlasoru + ad);
    }

    /// <summary>Editor bake aracı için: şeklin önbelleksiz, okunabilir dokusu.</summary>
    public static Texture2D BakeIcinDoku(string ad)
    {
        okunabilirUret = true;
        try
        {
            switch (ad)
            {
                case YuvarlakDortgenAdi: return YuvarlakDortgenCiz().texture;
                case DaireAdi: return DaireCiz().texture;
                case IsinlarAdi: return IsinlarCiz().texture;
                case DuzBeyazAdi: return DuzBeyazCiz().texture;
                default: return null;
            }
        }
        finally
        {
            okunabilirUret = false;
        }
    }

    /// <summary>9 dilimli yuvarlak köşeli dörtgen. Image'ı <see cref="YuvarlakKoseUygula"/> ile kullanın.</summary>
    public static Sprite YuvarlakDortgenAl()
    {
        if (yuvarlakDortgen == null) yuvarlakDortgen = AssettenYukle(YuvarlakDortgenAdi);
        if (yuvarlakDortgen == null) yuvarlakDortgen = YuvarlakDortgenCiz();
        return yuvarlakDortgen;
    }

    static Sprite YuvarlakDortgenCiz()
    {
        const int n = 128;
        float r = KoseYaricapi;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                // En yakın iç dörtgen noktasına uzaklık: köşede yay, kenarda düz
                float px0 = x + 0.5f;
                float py0 = y + 0.5f;
                float cx = Mathf.Clamp(px0, r, n - r);
                float cy = Mathf.Clamp(py0, r, n - r);
                float d = Vector2.Distance(new Vector2(px0, py0), new Vector2(cx, cy));
                px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(r - d + 0.5f));
            }
        }

        Texture2D tex = DokuOlustur(n, px);
        Sprite sp = Sprite.Create(tex, new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(r, r, r, r));
        sp.name = YuvarlakDortgenAdi;
        return sp;
    }

    /// <summary>Kenarı yumuşatılmış (anti-alias) dolu daire.</summary>
    public static Sprite DaireAl()
    {
        if (daire == null) daire = AssettenYukle(DaireAdi);
        if (daire == null) daire = DaireCiz();
        return daire;
    }

    static Sprite DaireCiz()
    {
        const int n = 256;
        float yari = n * 0.5f;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(yari, yari));
                px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(yari - 1f - d + 0.5f));
            }
        }

        Sprite sp = Sprite.Create(DokuOlustur(n, px), new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f);
        sp.name = DaireAdi;
        return sp;
    }

    /// <summary>Merkezden yayılan güneş ışınları (18 ışın, dışa doğru solar). Kutlama arka planı için.</summary>
    public static Sprite IsinlarAl()
    {
        if (isinlar == null) isinlar = AssettenYukle(IsinlarAdi);
        if (isinlar == null) isinlar = IsinlarCiz();
        return isinlar;
    }

    static Sprite IsinlarCiz()
    {
        const int n = 512;
        const int isinSayisi = 18;
        float yari = n * 0.5f;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                float dx = x + 0.5f - yari;
                float dy = y + 0.5f - yari;
                float r = Mathf.Sqrt(dx * dx + dy * dy) / yari;
                if (r >= 1f)
                {
                    px[y * n + x] = Color.clear;
                    continue;
                }

                float aci = Mathf.Atan2(dy, dx);
                // Kama maskesi: cos > 0 olan yarı ışın, kenarı biraz yumuşak
                float kama = Mathf.Clamp01(Mathf.Cos(aci * isinSayisi) * 3f + 0.5f);
                // Dışa doğru solma, merkezde de hafif boşluk
                float dis = Mathf.Pow(1f - r, 1.3f);
                float ic = Mathf.Clamp01(r * 6f);
                px[y * n + x] = new Color(1f, 1f, 1f, kama * dis * ic);
            }
        }

        Sprite sp = Sprite.Create(DokuOlustur(n, px), new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f);
        sp.name = IsinlarAdi;
        return sp;
    }

    /// <summary>4×4 opak beyaz sprite (tam ekran perde vb.).</summary>
    public static Sprite DuzBeyazAl()
    {
        if (duzBeyaz == null) duzBeyaz = AssettenYukle(DuzBeyazAdi);
        if (duzBeyaz == null) duzBeyaz = DuzBeyazCiz();
        return duzBeyaz;
    }

    static Sprite DuzBeyazCiz()
    {
        const int n = 4;
        Color[] px = new Color[n * n];
        for (int i = 0; i < px.Length; i++)
            px[i] = Color.white;
        Sprite sp = Sprite.Create(DokuOlustur(n, px), new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f);
        sp.name = DuzBeyazAdi;
        return sp;
    }

    /// <summary>Kenarı yumuşatılmış dolu kalp (kaydet düğmesi ve raf).</summary>
    public static Sprite KalpAl()
    {
        if (kalp != null) return kalp;

        const int n = 128;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                // (x²+y²−1)³ ≤ x²y³ eğrisinin içi; 4×4 örnekle yumuşatılır
                int icinde = 0;
                for (int s = 0; s < 16; s++)
                {
                    float u = ((x + (s % 4 + 0.5f) / 4f) / n - 0.5f) * 2.5f;
                    float v = ((y + (s / 4 + 0.5f) / 4f) / n - 0.5f) * 2.5f + 0.12f;
                    float a = u * u + v * v - 1f;
                    if (a * a * a - u * u * v * v * v <= 0f)
                        icinde++;
                }
                px[y * n + x] = new Color(1f, 1f, 1f, icinde / 16f);
            }
        }

        kalp = Sprite.Create(DokuOlustur(n, px), new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f);
        kalp.name = "UiKalp";
        return kalp;
    }

    /// <summary>Sağa bakan, ucu yuvarlak sade ok (sola için ölçeği çevirin).</summary>
    public static Sprite OkAl()
    {
        if (ok == null)
            ok = MesafeCiz("UiOk", (x, y) => Mathf.Min(
                ParcayaUzaklik(x, y, -0.13f, 0.27f, 0.14f, 0f),
                ParcayaUzaklik(x, y, -0.13f, -0.27f, 0.14f, 0f)) - 0.095f);
        return ok;
    }

    /// <summary>"Yok" işareti: içinden çizgi geçen halka.</summary>
    public static Sprite YokAl()
    {
        if (yok == null)
            yok = MesafeCiz("UiYok", (x, y) => Mathf.Min(
                Mathf.Abs(Mathf.Sqrt(x * x + y * y) - 0.4f) - 0.06f,
                ParcayaUzaklik(x, y, -0.28f, -0.28f, 0.28f, 0.28f) - 0.06f));
        return yok;
    }

    // Merkeze göre (-0.5..0.5) işaretli uzaklık: eksi değer şeklin içi, kenar bir pikselde yumuşar
    static Sprite MesafeCiz(string ad, System.Func<float, float, float> uzaklik)
    {
        const int n = 128;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(
                    0.5f - n * uzaklik((x + 0.5f) / n - 0.5f, (y + 0.5f) / n - 0.5f)));
        Sprite sp = Sprite.Create(DokuOlustur(n, px), new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f);
        sp.name = ad;
        return sp;
    }

    static float ParcayaUzaklik(float x, float y, float ax, float ay, float bx, float by)
    {
        Vector2 a = new Vector2(ax, ay);
        Vector2 ab = new Vector2(bx, by) - a;
        Vector2 ap = new Vector2(x, y) - a;
        return (ap - ab * Mathf.Clamp01(Vector2.Dot(ap, ab) / ab.sqrMagnitude)).magnitude;
    }

    /// <summary>
    /// Image'a yuvarlak dörtgen sprite'ını 9 dilimli verir; köşe yarıçapı UI birimi olarak ayarlanır
    /// (kısa kenarın yarısından büyükse hap şekli olur).
    /// </summary>
    public static void YuvarlakKoseUygula(Image img, float yaricap)
    {
        if (img == null)
            return;

        img.sprite = YuvarlakDortgenAl();
        img.type = Image.Type.Sliced;
        img.fillCenter = true;
        img.pixelsPerUnitMultiplier = KoseYaricapi / Mathf.Max(1f, yaricap);
    }

    static Texture2D DokuOlustur(int n, Color[] px)
    {
        Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.SetPixels(px);
        tex.Apply(false, !okunabilirUret);
        return tex;
    }
}
