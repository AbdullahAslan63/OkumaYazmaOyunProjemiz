#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// T4: Sonuç / seviye sonu / duraklat panellerinde buton sırası (soldan sağa):
/// Ana Menü | Yeniden Başla | Devam (Sonraki Seviye). Tek paylaşılan bileşen: SonucButonSatiri.
/// </summary>
public class ButonDuzeniTesti
{
    private readonly List<GameObject> olusturulanlar = new List<GameObject>();

    [TearDown]
    public void Temizle()
    {
        foreach (var go in olusturulanlar)
            if (go != null) Object.DestroyImmediate(go);
        olusturulanlar.Clear();
        Time.timeScale = 1f;
    }

    private static float X(Component c)
    {
        return ((RectTransform)c.transform).anchoredPosition.x;
    }

    private GameObject CanvasOlustur()
    {
        GameObject go = new GameObject("TestCanvas", typeof(RectTransform), typeof(Canvas));
        olusturulanlar.Add(go);
        return go;
    }

    [Test]
    public void BitisSatiri_SolaSagaAnaMenu_Tekrar_Sonraki()
    {
        GameObject kart = CanvasOlustur();
        SonucButonSatiri.Dugmeler d = SonucButonSatiri.Kur(kart.transform, null, null, null, null, null);

        Assert.Less(X(d.anaMenu), X(d.tekrar), "Ana Menü, Yeniden Başla'nın solunda olmalı");
        Assert.Less(X(d.tekrar), X(d.sonraki), "Yeniden Başla, Sonraki Seviye'nin solunda olmalı");
        Assert.AreEqual(0f, X(d.tekrar), 0.01f, "Yeniden Başla ortada olmalı");
        Assert.AreEqual(-X(d.anaMenu), X(d.sonraki), 0.01f, "Yan butonlar merkeze simetrik olmalı");
    }

    [Test]
    public void BitisSatiri_AyniYatayHizada()
    {
        GameObject kart = CanvasOlustur();
        SonucButonSatiri.Dugmeler d = SonucButonSatiri.Kur(kart.transform, null, null, null, null, null);
        float y = ((RectTransform)d.tekrar.transform).anchoredPosition.y;
        Assert.AreEqual(y, ((RectTransform)d.anaMenu.transform).anchoredPosition.y, 0.01f);
        Assert.AreEqual(y, ((RectTransform)d.sonraki.transform).anchoredPosition.y, 0.01f);
    }

    [Test]
    public void BitisSatiri_Eylemler_BaglanirVeAdlarKorunur()
    {
        GameObject kart = CanvasOlustur();
        int ana = 0, tekrar = 0, sonraki = 0;
        SonucButonSatiri.Dugmeler d = SonucButonSatiri.Kur(
            kart.transform, null, null, () => ana++, () => tekrar++, () => sonraki++);
        d.anaMenu.onClick.Invoke();
        d.tekrar.onClick.Invoke();
        d.sonraki.onClick.Invoke();
        Assert.AreEqual(new[] { 1, 1, 1 }, new[] { ana, tekrar, sonraki });
        // Yöneticiler ve kurucular bu adlarla arar
        Assert.AreEqual("AnaMenu", d.anaMenu.name);
        Assert.AreEqual("TekrarDene", d.tekrar.name);
        Assert.AreEqual("SonrakiLevel", d.sonraki.name);
        Assert.AreEqual("ButonSatiri", d.anaMenu.transform.parent.name);
    }

    [Test]
    public void DuraklatmaMenusu_SolaSagaAnaMenu_Tekrar_Devam()
    {
        GameObject canvas = CanvasOlustur();
        DuraklatmaMenusu menu = DuraklatmaMenusu.Kur(canvas.transform, Color.blue, null, () => { }, () => { });
        Assert.IsNotNull(menu);

        Transform panel = menu.transform.Find("Panel");
        Assert.IsNotNull(panel, "Duraklatma paneli");
        Transform ana = panel.Find("AnaMenu");
        Transform tekrar = panel.Find("Tekrar");
        Transform devam = panel.Find("Devam");
        Assert.IsNotNull(ana);
        Assert.IsNotNull(tekrar);
        Assert.IsNotNull(devam);

        Assert.Less(X(ana), X(tekrar), "Ana Menü solda");
        Assert.Less(X(tekrar), X(devam), "Devam sağda");
    }

    [Test]
    public void AnaMenuIkonu_Sprite_GlifDegil()
    {
        // OyunFontu'nda "⌂" yok: ikon sprite olmalı, metin glifi olmamalı
        Sprite ev = SonucButonSatiri.EvSpriteAl();
        Assert.IsNotNull(ev);
        // Çalışma zamanı sprite'ı bake edilmiş (okunamaz) PNG; çizimin kendisi okunabilir kopyada denetlenir
        Sprite cizim = SonucButonSatiri.EvCiz(true);
        Color[] px = cizim.texture.GetPixels();
        Object.DestroyImmediate(cizim.texture);
        Object.DestroyImmediate(cizim);
        int dolu = 0;
        foreach (Color c in px)
            if (c.a > 0.5f) dolu++;
        Assert.Greater(dolu, px.Length / 6, "Ev ikonu boş olmamalı");
        Assert.Less(dolu, px.Length / 2, "Ev ikonu tüm kareyi doldurmamalı");

        GameObject kart = CanvasOlustur();
        SonucButonSatiri.Dugmeler d = SonucButonSatiri.Kur(kart.transform, null, null, null, null, null);
        Assert.IsNull(d.anaMenu.GetComponentInChildren<TMPro.TextMeshProUGUI>(), "Ana Menü'de metin glifi olmamalı");
        Transform ikon = d.anaMenu.transform.Find("Ikon");
        Assert.IsNotNull(ikon);
        Assert.AreSame(ev, ikon.GetComponent<Image>().sprite);

        string kaynak = File.ReadAllText("Assets/_Scripts/Ortak/DuraklatmaMenusu.cs")
            + File.ReadAllText("Assets/_Scripts/Ortak/SonucButonSatiri.cs");
        StringAssert.DoesNotContain("\"\u2302\"", kaynak);
        StringAssert.DoesNotContain("\"⌂\"", kaynak);
    }

    [Test]
    public void Kurucular_OrtakSatirBilesenineGecti_KopyaBuilderYok()
    {
        string[] kurucular =
        {
            "Assets/_Scripts/SepetOyunu/SepetDemoKurucu.cs",
            "Assets/_Scripts/HarfSecmeOyunu/HarfSecmeSahneKurucu.cs",
        };
        foreach (string yol in kurucular)
        {
            string kaynak = File.ReadAllText(yol);
            // Bitiş kartı ortak SonucKarti'dan; buton satırı da onun içinden SonucButonSatiri ile kurulur
            StringAssert.Contains("SonucKarti.Kur(", kaynak, yol);
            StringAssert.DoesNotContain("BitisIkonButonuKur", kaynak, yol + ": kopya buton kurucusu kalmamalı");
            StringAssert.DoesNotContain("new GameObject(\"BitisKart\"", kaynak, yol + ": kopya bitiş kartı kalmamalı");
        }
        StringAssert.Contains("SonucButonSatiri.Kur(", File.ReadAllText("Assets/_Scripts/Ortak/SonucKarti.cs"));

        StringAssert.Contains("SonucButonSatiri.Diz(", File.ReadAllText("Assets/_Scripts/Ortak/DuraklatmaMenusu.cs"));
    }
}
#endif
