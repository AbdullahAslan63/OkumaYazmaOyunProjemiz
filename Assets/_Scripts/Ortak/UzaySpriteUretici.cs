using UnityEngine;

/// <summary>
/// Seviye seçimindeki geçici uzay görsellerini kodla üretir (asset yok, parçacık yok).
/// Dokular bir kez üretilip önbelleğe alınır; renk Image.color ile verilir (beyaz gradyan × renk).
/// T12: stilize gezegen/güneş/halka/yıldız alanı PNG'leri (tools/gece/uzay-uret.py) varsa onlar kullanılır;
/// yoksa Dosya/Gezegen null döner ve çağıran, bu sınıftaki kodla çizilen geçici sprite'lara düşer.
/// </summary>
public static class UzaySpriteUretici
{
    private const int KureBoyut = 256;
    public const string UzayKlasoru = "Assets/_Art/Leveller/Uzay/";

    /// <summary>Uzay klasöründeki "uzay_&lt;ad&gt;.png" sprite'ı; dosya/katalog kaydı yoksa null.</summary>
    public static Sprite Dosya(string ad)
    {
        return GorselKatalogu.SpriteBul(UzayKlasoru + "uzay_" + ad + ".png");
    }

    /// <summary>Gezegen gövdesi (ad = LevelEkraniKurucu.GezegenAdlari); yoksa null.</summary>
    public static Sprite Gezegen(string ad)
    {
        return Dosya(ad.ToLowerInvariant());
    }

    static Sprite kure, halka, parilti, yorunge, kart;
    static Texture2D[] yildizKatmanlari;
    static Texture2D arkaGradyan;

    /// <summary>Sol üstten aydınlatılmış beyaz küre (gezegen/güneş gövdesi).</summary>
    public static Sprite Kure()
    {
        if (kure != null) return kure;
        int n = KureBoyut;
        var tex = YeniDoku(n, n, "UzayKure");
        var px = new Color32[n * n];
        float r = n * 0.5f - 1f;
        Vector2 merkez = new Vector2(n * 0.5f, n * 0.5f);
        Vector2 isik = merkez + new Vector2(-0.35f, 0.35f) * r; // güneşe bakan parlak taraf
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                float d = Vector2.Distance(p, merkez);
                float a = Mathf.Clamp01(r - d + 0.5f); // kenar yumuşatma
                float t = Mathf.Clamp01(Vector2.Distance(p, isik) / (r * 1.75f));
                float v = Mathf.Lerp(1f, 0.42f, t * t * (3f - 2f * t));
                // Kenarda ince karanlık hale (hacim hissi)
                v *= Mathf.Lerp(1f, 0.8f, Mathf.Clamp01((d / r - 0.85f) / 0.15f));
                byte b = (byte)(v * 255f);
                px[y * n + x] = new Color32(b, b, b, (byte)(a * 255f));
            }
        tex.SetPixels32(px);
        tex.Apply(false, true);
        kure = SpriteYap(tex);
        return kure;
    }

    /// <summary>Satürn halkası: kalın, iç kenarı saydam beyaz halka (eliptik görünüm RectTransform ile).</summary>
    public static Sprite Halka()
    {
        if (halka != null) return halka;
        halka = Dosya("halka");
        if (halka != null) return halka;
        halka = HalkaUret(256, 0.62f, 0.98f, 0.85f, "UzayHalka");
        return halka;
    }

    /// <summary>Yörünge çizgisi: ince halka.</summary>
    public static Sprite Yorunge()
    {
        if (yorunge != null) return yorunge;
        yorunge = HalkaUret(512, 0.985f, 0.998f, 1f, "UzayYorunge");
        return yorunge;
    }

    /// <summary>Merkezden dışa sönen yumuşak parıltı (güneş ışıması).</summary>
    public static Sprite Parilti()
    {
        if (parilti != null) return parilti;
        int n = 128;
        var tex = YeniDoku(n, n, "UzayParilti");
        var px = new Color32[n * n];
        float r = n * 0.5f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)) / r;
                float a = Mathf.Clamp01(1f - d);
                a = a * a;
                px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        tex.SetPixels32(px);
        tex.Apply(false, true);
        parilti = SpriteYap(tex);
        return parilti;
    }

    /// <summary>Kart zemini: yuvarlak köşeli beyaz dikdörtgen (9-dilim).</summary>
    public static Sprite YuvarlakKart()
    {
        if (kart != null) return kart;
        int n = 64, k = 24;
        var tex = YeniDoku(n, n, "UzayKart");
        var px = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, k, n - k);
                float cy = Mathf.Clamp(y + 0.5f, k, n - k);
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                float a = Mathf.Clamp01(k - d + 0.5f);
                px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        tex.SetPixels32(px);
        tex.Apply(false, true);
        kart = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(k, k, k, k));
        kart.name = "UzayKart";
        return kart;
    }

    /// <summary>Paralaks yıldız katmanı (0 = uzak/küçük/çok, 2 = yakın/büyük/az). Tekrarlanan doku.</summary>
    public static Texture2D YildizKatmani(int katman)
    {
        katman = Mathf.Clamp(katman, 0, 2);
        if (yildizKatmanlari == null) yildizKatmanlari = new Texture2D[3];
        if (yildizKatmanlari[katman] != null) return yildizKatmanlari[katman];

        int n = 512;
        int[] adet = { 220, 70, 22 };
        float[] yaricap = { 1.1f, 1.8f, 2.8f };
        float[] parlak = { 0.55f, 0.8f, 1f };
        var tex = YeniDoku(n, n, "UzayYildiz" + katman);
        tex.wrapMode = TextureWrapMode.Repeat;
        var px = new Color32[n * n];
        var rnd = new System.Random(1234 + katman * 77); // sabit tohum: her açılışta aynı gökyüzü
        for (int i = 0; i < adet[katman]; i++)
        {
            float sx = (float)rnd.NextDouble() * n, sy = (float)rnd.NextDouble() * n;
            float rr = yaricap[katman] * (0.7f + 0.6f * (float)rnd.NextDouble());
            float p = parlak[katman] * (0.6f + 0.4f * (float)rnd.NextDouble());
            // Hafif sıcak/soğuk ton
            float ton = (float)rnd.NextDouble();
            Color renk = ton < 0.2f ? new Color(1f, 0.92f, 0.75f) : ton < 0.4f ? new Color(0.8f, 0.88f, 1f) : Color.white;
            int ri = Mathf.CeilToInt(rr + 1f);
            for (int dy = -ri; dy <= ri; dy++)
                for (int dx = -ri; dx <= ri; dx++)
                {
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d / rr) * p;
                    if (a <= 0f) continue;
                    int x = ((int)sx + dx + n) % n, y = ((int)sy + dy + n) % n; // kenarda sarmal (dikişsiz)
                    Color32 eski = px[y * n + x];
                    byte ya = (byte)Mathf.Max(eski.a, a * 255f);
                    px[y * n + x] = new Color32((byte)(renk.r * 255f), (byte)(renk.g * 255f), (byte)(renk.b * 255f), ya);
                }
        }
        tex.SetPixels32(px);
        tex.Apply(false, true);
        yildizKatmanlari[katman] = tex;
        return tex;
    }

    /// <summary>Koyu lacivertten mora dikey gradyan (arka plan).</summary>
    public static Texture2D ArkaGradyan()
    {
        if (arkaGradyan != null) return arkaGradyan;
        int h = 64;
        var tex = YeniDoku(1, h, "UzayArka");
        Color alt = new Color(0.10f, 0.05f, 0.20f), ust = new Color(0.02f, 0.03f, 0.10f);
        for (int y = 0; y < h; y++)
            tex.SetPixel(0, y, Color.Lerp(alt, ust, y / (h - 1f)));
        tex.Apply(false, true);
        arkaGradyan = tex;
        return tex;
    }

    private static Sprite HalkaUret(int n, float ic, float dis, float maksAlfa, string ad)
    {
        var tex = YeniDoku(n, n, ad);
        var px = new Color32[n * n];
        float r = n * 0.5f;
        float kenar = 1.5f / r;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)) / r;
                float a = Mathf.Clamp01((d - ic) / kenar) * Mathf.Clamp01((dis - d) / kenar);
                // Halkanın içinde hafif bant
                float bant = 0.75f + 0.25f * Mathf.Sin((d - ic) / Mathf.Max(0.001f, dis - ic) * Mathf.PI * 3f);
                byte v = (byte)(255f * (maksAlfa < 1f ? bant : 1f));
                px[y * n + x] = new Color32(v, v, v, (byte)(a * maksAlfa * 255f));
            }
        tex.SetPixels32(px);
        tex.Apply(false, true);
        return SpriteYap(tex);
    }

    private static Texture2D YeniDoku(int w, int h, string ad)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.name = ad;
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.hideFlags = HideFlags.DontSave;
        return tex;
    }

    private static Sprite SpriteYap(Texture2D tex)
    {
        var s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        s.name = tex.name;
        s.hideFlags = HideFlags.DontSave;
        return s;
    }
}
