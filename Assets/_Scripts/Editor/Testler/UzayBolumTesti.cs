#if UNITY_EDITOR
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Bölüm verisi (güneş = Sesli Harfler, Merkür = AN-ET-İL) ve harf/hece renklerinin gövde rengine göre kontrastı.
/// </summary>
public class UzayBolumTesti
{
    [Test]
    public void Gunes_SesliHarfler_Merkur_NTL()
    {
        Bolum g = UzayBolumleri.Al(0);
        Assert.AreEqual("Sesli Harfler", g.baslik);
        CollectionAssert.AreEqual(new[] { "A", "E", "I", "İ", "O", "Ö", "U", "Ü" }, g.ogeler);
        Assert.IsTrue(g.acik);
        Assert.AreEqual(2, g.oyunlar.Length);
        Assert.AreEqual("SepetOyunu", LevelEkraniKurucu.HedefSahne(g.oyunlar[0].seviyeNo));
        Assert.AreEqual("HarfSecmeOyunu", LevelEkraniKurucu.HedefSahne(g.oyunlar[1].seviyeNo));

        Bolum m = UzayBolumleri.Al(1);
        Assert.AreEqual("AN-ET-İL", m.baslik);
        CollectionAssert.AreEquivalent(new[] { "N", "T", "L", "AN", "ET", "İL" }, m.ogeler);
        Assert.IsTrue(m.acik, "2. bölümün tasarımı hazır, yakınlaşılabilir");
        foreach (MiniOyun o in m.oyunlar)
            Assert.AreEqual(0, o.seviyeNo, "2. bölümde henüz mini oyun yok");

        for (int i = 2; i <= 10; i++)
            Assert.IsFalse(UzayBolumleri.Al(i).acik, "Bölüm " + (i + 1) + " kilitli");
        Assert.IsNull(UzayBolumleri.Al(11));
    }

    [Test]
    public void HarfRenkleri_GovdeyeKarsiOkunakli_HerBolumdeVeTohumda()
    {
        for (int d = 0; d < UzayBolumleri.Tum.Length; d++)
        {
            Color govde = UzayBolumleri.Al(d).govdeRengi;
            for (int tohum = 0; tohum < 40; tohum++)
            {
                var renkler = HarfRenkPaleti.Uret(govde, 9, tohum);
                Assert.AreEqual(9, renkler.Length);
                foreach (var r in renkler)
                {
                    Assert.GreaterOrEqual(HarfRenkPaleti.Kontrast(r.yuz, govde), HarfRenkPaleti.MinKontrast,
                        "Durak " + d + " tohum " + tohum + " yüz rengi gövdeyle kontrastlı olmalı");
                    Assert.GreaterOrEqual(HarfRenkPaleti.Kontrast(r.yuz, r.kontur), 3f,
                        "Durak " + d + " yüz/kontur ayrışmalı");
                }
            }
        }
    }

    [Test]
    public void HarfRenkleri_AcikGovdeKoyuHarf_KoyuGovdeAcikHarf()
    {
        var acik = HarfRenkPaleti.Uret(new Color(1f, 0.85f, 0.3f), 4, 1);
        var koyu = HarfRenkPaleti.Uret(new Color(0.1f, 0.15f, 0.4f), 4, 1);
        foreach (var r in acik) Assert.Less(HarfRenkPaleti.Parlaklik(r.yuz), 0.2f, "Sarı güneşte koyu harf");
        foreach (var r in koyu) Assert.Greater(HarfRenkPaleti.Parlaklik(r.yuz), 0.25f, "Koyu gezegende açık harf");
    }

    [Test]
    public void HarfRenkleri_Cesitli()
    {
        var renkler = HarfRenkPaleti.Uret(UzayBolumleri.GunesRengi, 8, 5);
        var set = new System.Collections.Generic.HashSet<Color>();
        foreach (var r in renkler) set.Add(r.yuz);
        Assert.GreaterOrEqual(set.Count, 4, "Harfler tek renk olmamalı");
    }

    [Test]
    public void OdakKatmani_HarfRenkleriGovdeyeGoreSecilmis_ve_Deterministik()
    {
        GameObject canvas = new GameObject("TestCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        try
        {
            ((RectTransform)canvas.transform).sizeDelta = new Vector2(1920f, 1080f);
            canvas.AddComponent<LevelEkraniKurucu>().UiKur(canvas.transform);
            GezegenSecimi gs = canvas.GetComponentInChildren<GezegenSecimi>(true);
            for (int d = 0; d <= 1; d++)
            {
                BolumOdakGorunumu v = gs.OdakGorunumu(d);
                Assert.IsNotNull(v, "Açık bölümün odak katmanı var: " + d);
                Color govde = UzayBolumleri.Al(d).govdeRengi;
                TMP_Text[] yazilar = v.transform.Find("Harfler").GetComponentsInChildren<TMP_Text>(true);
                Assert.AreEqual(UzayBolumleri.Al(d).ogeler.Length, yazilar.Length);
                foreach (TMP_Text y in yazilar)
                    Assert.GreaterOrEqual(HarfRenkPaleti.Kontrast(y.color, govde), HarfRenkPaleti.MinKontrast, y.name);
            }
            Assert.IsNull(gs.OdakGorunumu(5), "Kilitli gezegende odak katmanı yok");

            // Aynı veri → aynı yerleşim (tohumlu)
            GameObject canvas2 = new GameObject("TestCanvas2", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            try
            {
                canvas2.AddComponent<LevelEkraniKurucu>().UiKur(canvas2.transform);
                var a = gs.OdakGorunumu(0).harfler;
                var b = canvas2.GetComponentInChildren<GezegenSecimi>(true).OdakGorunumu(0).harfler;
                for (int i = 0; i < a.Count; i++)
                {
                    Assert.AreEqual(a[i].metin, b[i].metin);
                    Assert.AreEqual(a[i].konum.x, b[i].konum.x, 0.001f);
                }
            }
            finally { Object.DestroyImmediate(canvas2); }
        }
        finally { Object.DestroyImmediate(canvas); }
    }
}
#endif
