using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// İki oyunun sol üst güneş sayacı (güneş + 15 ışın). Sahnede geçerli sayaç varsa onu kullanır [ARC-1],
/// yoksa kurar. Görseller Editor'da bir kez saydam PNG'ye yazılır (Resources/UI/Sekiller), çalışma
/// zamanında JPEG siyahlığı artık silinmez [PERF-3]. Ortadaki saniye yazısını GunesSayac kendisi kurar.
/// </summary>
public static class GunesSayacKurucu
{
    public const string GunesAdi = "GunesSayac_Gunes";
    public const string IsinAdi = "GunesSayac_Isin";
    public const string GunesJpegYolu = "Assets/_Art/Bolum1/UI/güneş.jpeg";
    public const string IsinJpegYolu = "Assets/_Art/Bolum1/UI/ışın.jpeg";
    public const int IsinAdet = 15;
    const string KokAdi = "GunesSayac";

    /// <summary>
    /// Tuvaldeki "GunesSayac"ı kullanır (geçerliyse), yoksa kurar. artYukle: PNG yoksa ham JPEG yedeği için.
    /// </summary>
    public static GunesSayac BulVeyaKur(Transform canvas, System.Func<string, Sprite> artYukle)
    {
        Transform mevcut = canvas.Find(KokAdi);
        GunesSayac sayac = mevcut != null ? mevcut.GetComponent<GunesSayac>() : null;
        if (GecerliMi(sayac))
        {
            SolaAl(sayac.GetComponent<RectTransform>());
            return sayac;
        }

        if (mevcut != null)
            Object.DestroyImmediate(mevcut.gameObject);

        return Kur(canvas, SpriteAl(GunesAdi, GunesJpegYolu, artYukle), SpriteAl(IsinAdi, IsinJpegYolu, artYukle));
    }

    /// <summary>Güneş görseli ve tüm ışınları bağlı, sprite'ları dolu mu.</summary>
    public static bool GecerliMi(GunesSayac sayac)
    {
        if (sayac == null || sayac.gunesGorsel == null || sayac.gunesGorsel.sprite == null)
            return false;
        if (sayac.isinlar == null || sayac.isinlar.Length != IsinAdet)
            return false;
        for (int i = 0; i < sayac.isinlar.Length; i++)
        {
            if (sayac.isinlar[i] == null || sayac.isinlar[i].sprite == null)
                return false;
        }

        return true;
    }

    /// <summary>Saydam PNG (Resources) önce; yoksa uyarı + ham JPEG (siyah zeminli).</summary>
    public static Sprite SpriteAl(string pngAdi, string jpegYolu, System.Func<string, Sprite> artYukle)
    {
        Sprite sp = Resources.Load<Sprite>(UiSekilleri.ResourcesKlasoru + pngAdi);
        if (sp != null)
            return sp;

        Debug.LogWarning("GunesSayacKurucu: " + pngAdi + ".png yok (Oyun → UI Sekillerini PNG Olarak Yaz); ham JPEG kullanılıyor.");
        return artYukle != null ? artYukle(jpegYolu) : null;
    }

    /// <summary>Sol üst köşe, kenardan biraz içeride.</summary>
    public static void SolaAl(RectTransform kokRt)
    {
        if (kokRt == null)
            return;

        kokRt.anchorMin = new Vector2(0f, 1f);
        kokRt.anchorMax = new Vector2(0f, 1f);
        kokRt.pivot = new Vector2(0f, 1f);
        kokRt.anchoredPosition = new Vector2(28f, -12f);
    }

    /// <summary>Güneş (120 px) ve çevresinde eşit aralıklı 15 ışın; tur 60 sn.</summary>
    public static GunesSayac Kur(Transform canvas, Sprite gunesSp, Sprite isinSp)
    {
        GameObject kok = new GameObject(KokAdi, typeof(RectTransform));
        kok.transform.SetParent(canvas, false);
        RectTransform kokRt = kok.GetComponent<RectTransform>();
        SolaAl(kokRt);
        kokRt.sizeDelta = new Vector2(320f, 320f);

        GunesSayac sayac = kok.AddComponent<GunesSayac>();

        GameObject gunesGo = new GameObject("Gunes", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        gunesGo.transform.SetParent(kok.transform, false);
        RectTransform gRt = gunesGo.GetComponent<RectTransform>();
        gRt.anchorMin = gRt.anchorMax = gRt.pivot = new Vector2(0.5f, 0.5f);
        gRt.anchoredPosition = Vector2.zero;
        gRt.sizeDelta = new Vector2(120f, 120f);
        Image gImg = gunesGo.GetComponent<Image>();
        gImg.sprite = gunesSp;
        gImg.preserveAspect = true;
        gImg.color = Color.white;
        sayac.gunesGorsel = gImg;

        Image[] isinlar = new Image[IsinAdet];
        // Güneş kenarı ile ışın tabanı arası
        const float icYaricap = 70f;
        float aciAdim = 360f / IsinAdet;
        for (int i = 0; i < IsinAdet; i++)
        {
            GameObject isinGo = new GameObject("Isin_" + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            isinGo.transform.SetParent(kok.transform, false);
            RectTransform iRt = isinGo.GetComponent<RectTransform>();
            iRt.anchorMin = iRt.anchorMax = new Vector2(0.5f, 0.5f);
            // Pivot alt orta: ışın güneşten dışarı uzansın
            iRt.pivot = new Vector2(0.5f, 0f);
            iRt.sizeDelta = new Vector2(28f, 48f);
            float aci = i * aciAdim;
            float rad = aci * Mathf.Deg2Rad;
            iRt.anchoredPosition = new Vector2(Mathf.Sin(rad) * icYaricap, Mathf.Cos(rad) * icYaricap);
            iRt.localRotation = Quaternion.Euler(0f, 0f, -aci);
            Image iImg = isinGo.GetComponent<Image>();
            iImg.sprite = isinSp;
            iImg.preserveAspect = true;
            iImg.raycastTarget = false;
            iImg.color = Color.white;
            isinlar[i] = iImg;
        }

        sayac.isinlar = isinlar;
        // 15 ışın × 4 sn = 60 sn
        sayac.isinSuresi = 60f / IsinAdet;
        // Güneş ışınların üstünde
        gunesGo.transform.SetAsLastSibling();
        return sayac;
    }

    /// <summary>
    /// JPEG'in siyah zeminini saydam yapar (yumuşak kenar). Editor bake'i kullanır; okunabilir doku ister.
    /// </summary>
    public static Texture2D SiyahligiSeffafYap(Texture2D okunabilir)
    {
        Color[] px = okunabilir.GetPixels();
        for (int i = 0; i < px.Length; i++)
        {
            float parlak = (px[i].r + px[i].g + px[i].b) / 3f;
            if (parlak < 0.18f)
                px[i].a = 0f;
            else if (parlak < 0.32f)
                px[i].a = Mathf.Clamp01((parlak - 0.18f) / 0.14f);
        }

        Texture2D yeni = new Texture2D(okunabilir.width, okunabilir.height, TextureFormat.RGBA32, false);
        yeni.SetPixels(px);
        yeni.Apply();
        return yeni;
    }
}
