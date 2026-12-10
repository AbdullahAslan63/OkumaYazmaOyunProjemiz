#if UNITY_EDITOR
using System.IO;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// T11: İkon seti tutarlılığı. Yeniden başla ikonları (Turuncu/Mavi) aynı biçimde, ses ikonları
/// referans ikonlar gibi krem dolgu + koyu kahve dış çizgide; dosya adı ve boyutlar korunur.
/// </summary>
public class IkonSetiTesti
{
    const string Turuncu = "Assets/_Art/Bolum1/UI/Tekrar_Dene_Turuncu.png";
    const string Mavi = "Assets/_Art/Bolum2/UI/Tekrar_Dene_Mavi.png";
    const string MaviKopya = "Assets/Resources/UI/Tekrar_Dene_Mavi.png";
    const string SesAcik = "Assets/volume-on.png";
    const string SesKapali = "Assets/volume-off.png";

    static Texture2D Oku(string yol)
    {
        Assert.IsTrue(File.Exists(yol), yol + " yok");
        Texture2D t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        Assert.IsTrue(t.LoadImage(File.ReadAllBytes(yol)), yol + " okunamadı");
        return t;
    }

    [Test]
    public void BoyutlarKorunmus()
    {
        foreach (string y in new[] { Turuncu, Mavi, MaviKopya })
        {
            Texture2D t = Oku(y);
            Assert.AreEqual(512, t.width, y);
            Assert.AreEqual(512, t.height, y);
        }

        foreach (string y in new[] { SesAcik, SesKapali })
        {
            Texture2D t = Oku(y);
            Assert.AreEqual(192, t.width, y);
            Assert.AreEqual(192, t.height, y);
        }
    }

    [Test]
    public void MaviVeTuruncuAyniBicimde()
    {
        Texture2D a = Oku(Turuncu);
        Texture2D b = Oku(Mavi);
        Color32[] pa = a.GetPixels32();
        Color32[] pb = b.GetPixels32();
        int fark = 0;
        for (int i = 0; i < pa.Length; i++)
        {
            if (Mathf.Abs(pa[i].a - pb[i].a) > 8) fark++;
        }

        Assert.AreEqual(0, fark, "Alfa maskesi (biçim) Turuncu ile aynı olmalı");

        // Mavi gerçekten mavi: merkezden uzak, düz dolgu bölgesinde mavi > kırmızı
        Color32 c = b.GetPixel(100, 256);
        Assert.Greater(c.b, c.r + 40, "Mavi ikonun gövdesi mavi tonda olmalı");
        Color32 o = a.GetPixel(100, 256);
        Assert.Greater(o.r, o.b + 40, "Turuncu ikon dokunulmamış olmalı");
    }

    [Test]
    public void MaviKopyaAsilIleBirebirAyni()
    {
        CollectionAssert.AreEqual(File.ReadAllBytes(Mavi), File.ReadAllBytes(MaviKopya));
    }

    static void SesIkonuKontrol(string yol)
    {
        Texture2D t = Oku(yol);
        Color32[] p = t.GetPixels32();
        int krem = 0, kahve = 0, siyah = 0;
        foreach (Color32 c in p)
        {
            if (c.a < 200) continue;
            if (c.r > 230 && c.g > 220 && c.b > 190) krem++;
            else if (c.r > 80 && c.r < 140 && c.g > 40 && c.g < 90 && c.b < 60) kahve++;
            else if (c.r < 30 && c.g < 30 && c.b < 30) siyah++;
        }

        Assert.Greater(krem, 800, yol + ": krem dolgu yok");
        Assert.Greater(kahve, 800, yol + ": koyu kahve dış çizgi yok");
        Assert.AreEqual(0, siyah, yol + ": eski düz siyah çizgi kalmış");
        // Köşeler şeffaf
        Assert.AreEqual(0, t.GetPixel(0, 0).a, 0.01f, yol + " köşe şeffaf değil");
    }

    [Test]
    public void SesIkonlariReferansStildeKremKahve()
    {
        SesIkonuKontrol(SesAcik);
        SesIkonuKontrol(SesKapali);
    }

    [Test]
    public void SesAcikVeKapaliFarkli()
    {
        CollectionAssert.AreNotEqual(File.ReadAllBytes(SesAcik), File.ReadAllBytes(SesKapali));
    }
}
#endif
