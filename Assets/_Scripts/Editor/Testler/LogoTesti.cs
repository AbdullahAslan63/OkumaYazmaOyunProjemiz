#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>
/// T10: Ana menü logosu. Yazı OyunFontu + gradyan + dış çizgi + yay; yanında amblem PNG'si
/// (kitap + kalem + ay-yıldız). Oyun adı değişmez.
/// </summary>
public class LogoTesti
{
    private GameObject canvas;

    [TearDown]
    public void Temizle()
    {
        if (canvas != null) Object.DestroyImmediate(canvas);
    }

    private static Texture2D AmblemOku()
    {
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        Assert.IsTrue(tex.LoadImage(File.ReadAllBytes(OyunLogosu.AmblemYolu)), "PNG okunamadı");
        return tex;
    }

    // Üstten sayarak satır/sütun; (x, y) sol-üst orijinli piksel
    private static Color32 Piksel(Texture2D t, int x, int y)
    {
        return t.GetPixel(x, t.height - 1 - y);
    }

    private static bool KirmiziMi(Color32 c)
    {
        return c.a > 200 && c.r > 200 && c.g < 60 && c.b < 70;
    }

    [Test]
    public void OyunAdi_Degismedi()
    {
        Assert.AreEqual("Okuma Yazma Oyunu", OyunLogosu.OyunAdi);
    }

    [Test]
    public void Amblem_PngVar_Kare_KoselerSeffaf()
    {
        Assert.IsTrue(File.Exists(OyunLogosu.AmblemYolu));
        Texture2D t = AmblemOku();
        Assert.AreEqual(t.width, t.height, "Kare olmalı");
        Assert.GreaterOrEqual(t.width, 256);
        Assert.AreEqual(0, Piksel(t, 2, 2).a, "Sol üst köşe şeffaf");
        Assert.AreEqual(0, Piksel(t, t.width - 3, 2).a, "Sağ üst köşe şeffaf");
        Assert.AreEqual(0, Piksel(t, 2, t.height - 3).a, "Sol alt köşe şeffaf");
        Assert.AreEqual(0, Piksel(t, t.width - 3, t.height - 3).a, "Sağ alt köşe şeffaf");
        Assert.Greater(Piksel(t, t.width / 2, t.height / 2).a, 250, "Orta opak");
        Object.DestroyImmediate(t);
    }

    [Test]
    public void Amblem_AyYildiz_HilalSagaAcik_YildizSagda()
    {
        Texture2D t = AmblemOku();
        // Motif merkezi (236,128), dış yarıçap 44 (512 px tuvalde; başka boyutta ölçeklenir)
        float k = t.width / 512f;
        int cy = Mathf.RoundToInt(128 * k);
        int cx = Mathf.RoundToInt(236 * k);
        int b = Mathf.RoundToInt(44 * k);

        bool SatirdaKirmizi(int x0, int x1)
        {
            for (int x = x0; x <= x1; x++)
                if (KirmiziMi(Piksel(t, x, cy))) return true;
            return false;
        }

        Assert.IsTrue(SatirdaKirmizi(cx - b, cx - Mathf.RoundToInt(0.6f * b)), "Hilalin kalın yanı solda");
        Assert.IsFalse(SatirdaKirmizi(cx - Mathf.RoundToInt(0.4f * b), cx + Mathf.RoundToInt(0.4f * b)), "Hilalin ağzı ortada boş");
        Assert.IsTrue(SatirdaKirmizi(cx + Mathf.RoundToInt(0.7f * b), cx + Mathf.RoundToInt(1.2f * b)), "Yıldız hilalin SAĞINDA");

        // Motif üst bölgede
        bool ustte = false, altta = false;
        for (int y = 0; y < t.height; y++)
            for (int x = 0; x < t.width; x += 2)
                if (KirmiziMi(Piksel(t, x, y)))
                {
                    if (y < t.height * 0.4f) ustte = true;
                    else if (y > t.height * 0.6f) altta = true;
                }
        Assert.IsTrue(ustte, "Ay-yıldız üstte");
        Assert.IsFalse(altta, "Alt bölgede bayrak rengi yok");
        Object.DestroyImmediate(t);
    }

    [Test]
    public void Amblem_KatalogunTaradigiKlasordedir()
    {
        FieldInfo f = typeof(GorselKataloguGuncelleyici).GetField("Klasorler", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.IsNotNull(f, "Güncelleyicide Klasorler yok");
        string[] klasorler = (string[])f.GetValue(null);
        bool icinde = false;
        foreach (string k in klasorler)
            if (OyunLogosu.AmblemYolu.StartsWith(k + "/")) icinde = true;
        Assert.IsTrue(icinde, "Amblem GorselKatalogu klasörlerinden birinde olmalı");
    }

    [Test]
    public void AnaMenu_LogoyuOyunLogosundenKurar_EskiHarfKoduYok()
    {
        string kod = File.ReadAllText("Assets/_Scripts/Avatar/AvatarSahneKurucu.cs");
        StringAssert.Contains("OyunLogosu.Kur(", kod);
        StringAssert.DoesNotContain("HarfTmpEkle", kod);
        StringAssert.DoesNotContain("HarfRenkleri", kod);
    }

    [UnityTest]
    public IEnumerator Logo_YaziOzellikleri_AmblemSolda_YayliDizilim()
    {
        yield return new EnterPlayMode();
        canvas = new GameObject("TestCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        GameObject kok = OyunLogosu.Kur(canvas.transform);
        Assert.AreEqual(OyunLogosu.KokAdi, kok.name);

        Transform yaziT = kok.transform.Find(OyunLogosu.YaziAdi);
        Transform amblemT = kok.transform.Find(OyunLogosu.AmblemAdi);
        Assert.IsNotNull(yaziT, "Yazı nesnesi");
        Assert.IsNotNull(amblemT, "Amblem nesnesi");

        TextMeshProUGUI tmp = yaziT.GetComponent<TextMeshProUGUI>();
        Assert.AreEqual("Okuma Yazma Oyunu", tmp.text);
        Assert.AreSame(OyunFontu.Al(), tmp.font, "Font OyunFontu olmalı");
        Assert.IsTrue(tmp.enableVertexGradient, "Gradyan");
        Assert.Greater(tmp.outlineWidth, 0f, "Dış çizgi");
        Assert.IsTrue(tmp.fontMaterial.IsKeywordEnabled("OUTLINE_ON"), "Dış çizgi anahtarı açık");
        Assert.IsTrue(tmp.fontMaterial.IsKeywordEnabled("UNDERLAY_ON"), "Gölge (underlay)");
        Assert.GreaterOrEqual(tmp.fontSize, 24f);
        Assert.IsNotNull(yaziT.GetComponent<YayliYazi>(), "Yay bileşeni");

        Image amblem = amblemT.GetComponent<Image>();
        Assert.IsNotNull(amblem.sprite, "Amblem sprite'ı");
        Assert.Less(amblemT.GetSiblingIndex(), yaziT.GetSiblingIndex(), "Amblem yazının solunda (önce gelir)");

        // Yerleşim ve yay bir-iki kare sonra oturur
        yield return null;
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)kok.transform);
        // yield her zaman oyun karesi ilerletmez (açık sahne ağırsa); yay LateUpdate'te kurulur
        int hedefKare = Time.frameCount + 3;
        while (Time.frameCount < hedefKare)
            yield return null;

        Assert.Less(((RectTransform)amblemT).anchoredPosition.x, ((RectTransform)yaziT).anchoredPosition.x, "Amblem solda");

        TMP_TextInfo bilgi = tmp.textInfo;
        TMP_CharacterInfo ilk = bilgi.characterInfo[0];
        TMP_CharacterInfo orta = bilgi.characterInfo[8];
        float ilkAlt = bilgi.meshInfo[ilk.materialReferenceIndex].vertices[ilk.vertexIndex].y;
        float ortaAlt = bilgi.meshInfo[orta.materialReferenceIndex].vertices[orta.vertexIndex].y;
        Assert.Greater(ortaAlt - ilkAlt, 10f, "Orta yukarıda, uç aşağıda (yay)");

        yield return new ExitPlayMode();
    }
}
#endif
