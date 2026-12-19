#if UNITY_EDITOR
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Ortak canlı bitiş kartı (SonucKarti) ve Level 2 rastgele balon seçimi.
/// </summary>
public class SonucKartiTesti
{
    private readonly List<Object> olusturulanlar = new List<Object>();

    [TearDown]
    public void Temizle()
    {
        foreach (var o in olusturulanlar)
            if (o != null) Object.DestroyImmediate(o);
        olusturulanlar.Clear();
    }

    private GameObject Panel()
    {
        GameObject canvas = new GameObject("TestCanvas", typeof(RectTransform), typeof(Canvas));
        olusturulanlar.Add(canvas);
        GameObject panel = new GameObject("BitisPaneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        return panel;
    }

    [Test]
    public void Kart_YoneticilerinAradigiAdlarlaKurulur()
    {
        GameObject panel = Panel();
        SonucKarti.Parcalar p = SonucKarti.Kur(panel, null, null, null, null, null, null);

        Transform kart = panel.transform.Find("BitisKart");
        Assert.IsNotNull(kart, "BitisKart");
        Assert.AreSame(p.tebrik.transform, kart.Find("BitisTebrik"));
        Assert.AreSame(p.skor.transform, kart.Find("BitisSkor"));
        Transform yildizlar = kart.Find("Yildizlar");
        Assert.IsNotNull(yildizlar);
        for (int i = 0; i < 3; i++)
            Assert.AreSame(p.yildizlar[i].transform, yildizlar.Find("Yildiz" + (i + 1)));
        Transform satir = kart.Find("ButonSatiri");
        Assert.IsNotNull(satir);
        Assert.IsNotNull(satir.Find("AnaMenu"));
        Assert.IsNotNull(satir.Find("TekrarDene"));
        Assert.IsNotNull(satir.Find("SonrakiLevel"));
        Assert.IsNotNull(panel.GetComponent<SonucEkraniAnimasyonu>(), "Kart canlandırılmalı");
    }

    [Test]
    public void Kart_PerdeDokunusuYakalar_SuslerYakalamaz()
    {
        GameObject panel = Panel();
        SonucKarti.Kur(panel, null, null, null, null, null, null);

        Assert.IsTrue(panel.GetComponent<Image>().raycastTarget, "Perde arkadaki oyuna dokunuşu kesmeli");
        foreach (Image img in panel.GetComponentsInChildren<Image>(true))
        {
            if (img.gameObject == panel) continue;
            bool butonKoku = img.GetComponent<Button>() != null;
            Assert.AreEqual(butonKoku, img.raycastTarget, img.name + ": yalnızca buton kökleri dokunuş almalı");
        }
    }

    [Test]
    public void GecilemeyenSeviye_IkiButonOrtalanir_GecilinceUcluSiraDoner()
    {
        GameObject panel = Panel();
        SonucKarti.Parcalar p = SonucKarti.Kur(panel, null, null, null, null, null, null);
        RectTransform ana = (RectTransform)p.dugmeler.anaMenu.transform;
        RectTransform tekrar = (RectTransform)p.dugmeler.tekrar.transform;

        SonucButonlari.Ayarla(p.dugmeler.tekrar, p.dugmeler.sonraki, false);
        Assert.IsFalse(p.dugmeler.sonraki.gameObject.activeSelf);
        Assert.AreEqual(-ana.anchoredPosition.x, tekrar.anchoredPosition.x, 0.01f, "İki buton merkeze simetrik");
        Assert.Less(ana.anchoredPosition.x, tekrar.anchoredPosition.x, "Ana Menü solda");

        SonucButonlari.Ayarla(p.dugmeler.tekrar, p.dugmeler.sonraki, true);
        Assert.AreEqual(0f, tekrar.anchoredPosition.x, 0.01f, "Üçlü sırada Yeniden Başla ortada");
        Assert.AreEqual(-SonucButonSatiri.SonucAralik, ana.anchoredPosition.x, 0.01f);
    }

    [Test]
    public void Sekiller_GecerliVeOnbellekli()
    {
        Sprite yd = UiSekilleri.YuvarlakDortgenAl();
        Assert.IsNotNull(yd);
        Assert.Greater(yd.border.x, 0f, "9 dilim kenarı olmalı");
        Assert.AreSame(yd, UiSekilleri.YuvarlakDortgenAl());
        Assert.IsNotNull(UiSekilleri.DaireAl());
        Assert.IsNotNull(UiSekilleri.IsinlarAl());
        Assert.IsNotNull(UiSekilleri.DuzBeyazAl());
    }

    [Test]
    public void Yayli_UclardaSifirVeBir()
    {
        Assert.AreEqual(0f, SonucEkraniAnimasyonu.Yayli(0f), 0.001f);
        Assert.AreEqual(1f, SonucEkraniAnimasyonu.Yayli(1f), 0.001f);
        Assert.Greater(SonucEkraniAnimasyonu.Yayli(0.8f), 1f, "Sonda hafif taşma (yaylı)");
    }

    [Test]
    public void Level2_DortSecenek_FarkliRastgeleBalonlar()
    {
        GameObject go = new GameObject("Yonetici");
        olusturulanlar.Add(go);
        // Edit modunda Awake çalışmaz: sahne kurucu tetiklenmez
        HarfSecmeYoneticisi y = go.AddComponent<HarfSecmeYoneticisi>();
        Sprite[] havuz = new Sprite[8];
        for (int i = 0; i < havuz.Length; i++)
        {
            Texture2D t = new Texture2D(4, 4);
            olusturulanlar.Add(t);
            havuz[i] = Sprite.Create(t, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
            havuz[i].name = "Balon" + i;
            olusturulanlar.Add(havuz[i]);
        }
        y.balonGorselleri = havuz;

        MethodInfo m = typeof(HarfSecmeYoneticisi).GetMethod("RastgeleBalonlar", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.IsNotNull(m, "RastgeleBalonlar");

        HashSet<string> gorulenIlk = new HashSet<string>();
        for (int deneme = 0; deneme < 40; deneme++)
        {
            List<Sprite> secim = (List<Sprite>)m.Invoke(y, new object[] { 4 });
            Assert.AreEqual(4, secim.Count);
            Assert.AreEqual(4, new HashSet<Sprite>(secim).Count, "Aynı soruda balonlar birbirinden farklı olmalı");
            gorulenIlk.Add(secim[0].name);
        }
        Assert.Greater(gorulenIlk.Count, 1, "Seçim rastgele olmalı (hep aynı balon değil)");
    }
}
#endif
