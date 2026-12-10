#if UNITY_EDITOR
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// T12: uzay görselleri (tools/gece/uzay-uret.py). PNG'ler Sprite olarak içe aktarılmış, köşeleri şeffaf,
/// içi dolu mu; seviye ekranında gezegenler bu sprite'larla mı kurulmuş.
/// </summary>
public class UzayGorselTesti
{
    private static Color32[] Pikseller(Sprite s)
    {
        // Import ayarından bağımsız: PNG dosyasını doğrudan çöz (sıkıştırma/okunabilirlik etkilemez)
        string yol = UnityEditor.AssetDatabase.GetAssetPath(s.texture);
        Texture2D oku = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        Assert.IsTrue(oku.LoadImage(System.IO.File.ReadAllBytes(yol)), yol);
        Color32[] px = oku.GetPixels32();
        Object.DestroyImmediate(oku);
        return px;
    }

    [Test]
    public void OnGezegenSpriteiVarVeKosesiSeffaf()
    {
        Assert.AreEqual(10, LevelEkraniKurucu.GezegenAdlari.Length);
        foreach (string ad in LevelEkraniKurucu.GezegenAdlari)
        {
            Sprite s = UzaySpriteUretici.Gezegen(ad);
            Assert.IsNotNull(s, "Sprite yok: uzay_" + ad.ToLowerInvariant() + ".png");
            Assert.AreEqual(s.texture.width, s.texture.height, ad + " kare olmalı");
            Color32[] px = Pikseller(s);
            int w = s.texture.width;
            Assert.AreEqual(0, px[0].a, ad + " sol alt köşe şeffaf olmalı");
            Assert.AreEqual(0, px[w - 1].a, ad + " sağ alt köşe şeffaf olmalı");
            Assert.AreEqual(0, px[px.Length - 1].a, ad + " sağ üst köşe şeffaf olmalı");
            Assert.AreEqual(255, px[(w / 2) * w + w / 2].a, ad + " merkezi opak olmalı");
        }
    }

    [Test]
    public void GunesHalkaPariltiYildizAlaniVar()
    {
        foreach (string ad in new[] { "gunes", "gunes_parilti", "halka", "yildiz_alani" })
            Assert.IsNotNull(UzaySpriteUretici.Dosya(ad), "Sprite yok: uzay_" + ad + ".png");
        Color32[] px = Pikseller(UzaySpriteUretici.Dosya("halka"));
        Assert.AreEqual(0, px[px.Length / 2 + 256].a, "Halkanın ortası boş olmalı"); // merkez
    }

    [Test]
    public void GezegenlerBantliKraterliFarkliGorunur()
    {
        // Jüpiter bantlı: aynı sütunda dikey değişim büyük; Merkür yatay+dikey kraterli; ikisi birbirinden farklı
        Color32[] jup = Pikseller(UzaySpriteUretici.Gezegen("Jupiter"));
        Color32[] mer = Pikseller(UzaySpriteUretici.Gezegen("Merkur"));
        int w = (int)Mathf.Sqrt(jup.Length);
        float jupDikey = 0f, merDikey = 0f;
        int x = w / 3; // lekeden uzak sütun
        for (int y = w / 4; y < 3 * w / 4 - 1; y++)
        {
            jupDikey += Mathf.Abs(jup[y * w + x].r - jup[(y + 1) * w + x].r);
            merDikey += Mathf.Abs(mer[y * w + x].r - mer[(y + 1) * w + x].r);
        }
        Assert.Greater(jupDikey, 400f, "Jüpiter bantları belirgin olmalı");
        Assert.Greater(merDikey, 5f, "Merkür yüzeyi düz değil");
        CollectionAssert.AreNotEqual(jup, mer);
    }

    [Test]
    public void SeviyeEkraniGezegenleriStilizeSpriteKullanir()
    {
        GameObject canvas = new GameObject("TestCanvas", typeof(RectTransform), typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler));
        try
        {
            ((RectTransform)canvas.transform).sizeDelta = new Vector2(1920f, 1080f);
            canvas.AddComponent<LevelEkraniKurucu>().UiKur(canvas.transform);
            foreach (string ad in LevelEkraniKurucu.GezegenAdlari)
            {
                Image img = null;
                foreach (Image i in canvas.GetComponentsInChildren<Image>(true))
                    if (i.name == ad) { img = i; break; }
                Assert.IsNotNull(img, ad + " bulunamadı");
                StringAssert.StartsWith("uzay_" + ad.ToLowerInvariant(), img.sprite.name, ad + " stilize sprite kullanmalı");
            }
            Transform gunes = canvas.transform.Find("UzayAlani/UzayIcerik/Gunes/GunesGovde");
            Assert.IsNotNull(gunes);
            StringAssert.StartsWith("uzay_gunes", gunes.GetComponent<Image>().sprite.name);
            Assert.IsNotNull(canvas.transform.Find("YildizAlani"), "yıldız alanı dokusu");
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }
}
#endif
