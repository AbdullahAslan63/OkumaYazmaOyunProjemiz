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

    static Sprite yuvarlakDortgen;
    static Sprite daire;
    static Sprite isinlar;
    static Sprite duzBeyaz;

    /// <summary>9 dilimli yuvarlak köşeli dörtgen. Image'ı <see cref="YuvarlakKoseUygula"/> ile kullanın.</summary>
    public static Sprite YuvarlakDortgenAl()
    {
        if (yuvarlakDortgen != null)
            return yuvarlakDortgen;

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
        yuvarlakDortgen = Sprite.Create(tex, new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(r, r, r, r));
        yuvarlakDortgen.name = "UiYuvarlakDortgen";
        return yuvarlakDortgen;
    }

    /// <summary>Kenarı yumuşatılmış (anti-alias) dolu daire.</summary>
    public static Sprite DaireAl()
    {
        if (daire != null)
            return daire;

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

        daire = Sprite.Create(DokuOlustur(n, px), new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f);
        daire.name = "UiDaire";
        return daire;
    }

    /// <summary>Merkezden yayılan güneş ışınları (18 ışın, dışa doğru solar). Kutlama arka planı için.</summary>
    public static Sprite IsinlarAl()
    {
        if (isinlar != null)
            return isinlar;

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

        isinlar = Sprite.Create(DokuOlustur(n, px), new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f);
        isinlar.name = "UiIsinlar";
        return isinlar;
    }

    /// <summary>4×4 opak beyaz sprite (tam ekran perde vb.).</summary>
    public static Sprite DuzBeyazAl()
    {
        if (duzBeyaz != null)
            return duzBeyaz;

        const int n = 4;
        Color[] px = new Color[n * n];
        for (int i = 0; i < px.Length; i++)
            px[i] = Color.white;
        duzBeyaz = Sprite.Create(DokuOlustur(n, px), new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f);
        duzBeyaz.name = "UiDuzBeyaz";
        return duzBeyaz;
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
        tex.Apply(false, true);
        return tex;
    }
}
