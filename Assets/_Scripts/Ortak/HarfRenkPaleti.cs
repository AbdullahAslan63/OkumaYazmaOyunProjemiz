using UnityEngine;

/// <summary>
/// Gök cisminin rengine göre okunaklı harf renkleri üretir (WCAG kontrast ≥ 4.5).
/// Açık gövde (güneş, Merkür...) → koyu doygun tonlar + krem kontur; koyu gövde → açık tonlar + koyu kontur.
/// </summary>
public static class HarfRenkPaleti
{
    public const float MinKontrast = 4.5f;

    public struct Takim
    {
        public Color yuz;
        public Color kontur;
    }

    // Gövde tonuna göre ton kaydırmaları (çeşitlilik): aynı, komşular, tamamlayıcı...
    private static readonly float[] TonKaymalari = { 0f, 0.07f, -0.07f, 0.5f, 0.14f, -0.14f, 0.43f, 0.57f };

    /// <summary>Göreli parlaklık (WCAG 2.x).</summary>
    public static float Parlaklik(Color c)
    {
        return 0.2126f * Dogrusal(c.r) + 0.7152f * Dogrusal(c.g) + 0.0722f * Dogrusal(c.b);
    }

    /// <summary>İki renk arası kontrast oranı (1–21).</summary>
    public static float Kontrast(Color a, Color b)
    {
        float la = Parlaklik(a), lb = Parlaklik(b);
        float acik = Mathf.Max(la, lb), koyu = Mathf.Min(la, lb);
        return (acik + 0.05f) / (koyu + 0.05f);
    }

    public static Takim[] Uret(Color govde, int adet, int tohum)
    {
        Takim[] sonuc = new Takim[Mathf.Max(0, adet)];
        // Siyah mı beyaz mı daha çok kontrast veriyor: açık gövde → koyu harf
        bool koyuHarf = Kontrast(Color.black, govde) >= Kontrast(Color.white, govde);
        Color kontur = koyuHarf ? new Color(1f, 0.97f, 0.88f, 1f) : new Color(0.12f, 0.07f, 0.20f, 1f);

        float h, s, v;
        Color.RGBToHSV(govde, out h, out s, out v);
        System.Random rng = new System.Random(tohum);
        int baslangic = rng.Next(TonKaymalari.Length);

        for (int i = 0; i < sonuc.Length; i++)
        {
            float ton = Mathf.Repeat(h + TonKaymalari[(baslangic + i) % TonKaymalari.Length], 1f);
            float doygunluk = koyuHarf ? 0.80f + 0.15f * (float)rng.NextDouble() : 0.55f + 0.30f * (float)rng.NextDouble();
            float deger = koyuHarf ? 0.45f : 0.97f;
            Color c = Color.HSVToRGB(ton, doygunluk, deger);

            for (int adim = 0; adim < 24 && Kontrast(c, govde) < MinKontrast; adim++)
            {
                deger += koyuHarf ? -0.04f : 0.03f;
                if (!koyuHarf) doygunluk = Mathf.Max(0.10f, doygunluk - 0.04f);
                deger = Mathf.Clamp01(deger);
                c = Color.HSVToRGB(ton, doygunluk, deger);
            }
            if (Kontrast(c, govde) < MinKontrast)
                c = koyuHarf ? Color.black : Color.white;

            c.a = 1f;
            sonuc[i] = new Takim { yuz = c, kontur = kontur };
        }
        return sonuc;
    }

    private static float Dogrusal(float k)
    {
        return k <= 0.04045f ? k / 12.92f : Mathf.Pow((k + 0.055f) / 1.055f, 2.4f);
    }
}
