#if UNITY_EDITOR
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    public void SahnedenBagla_KurulanKartaBaglanir_EksikParcadaReddeder()
    {
        GameObject panel = new GameObject("BitisPaneli", typeof(RectTransform));
        olusturulanlar.Add(panel);
        SonucKarti.Kur(panel, null, null, null, null, null, null);
        SonucKarti.Parcalar p;
        Assert.IsTrue(SonucKarti.SahnedenBagla(panel, out p));
        Assert.IsNotNull(p.dugmeler.tekrar);

        Object.DestroyImmediate(panel.transform.Find("BitisKart/Kurdele").gameObject);
        Assert.IsFalse(SonucKarti.SahnedenBagla(panel, out p), "Kurdelesi silinmiş kart yeniden kurulmalı");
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

    [Test]
    public void Sekiller_BakeEdilmisPngdenGelir_SahneyeKaydedilebilir()
    {
        Sprite[] sekiller =
        {
            UiSekilleri.YuvarlakDortgenAl(), UiSekilleri.DaireAl(), UiSekilleri.IsinlarAl(), UiSekilleri.DuzBeyazAl(),
            SonucButonSatiri.EvSpriteAl(), YumusakPariltiYardimcisi.ElipsSpriteAl()
        };
        foreach (Sprite sp in sekiller)
            Assert.IsTrue(EditorUtility.IsPersistent(sp), sp.name + " asset değil (Oyun → UI Sekillerini PNG Olarak Yaz)");
        Assert.AreEqual(new Vector4(48f, 48f, 48f, 48f), UiSekilleri.YuvarlakDortgenAl().border, "9 dilim kenarı");
        Assert.AreEqual(128f, YumusakPariltiYardimcisi.ElipsSpriteAl().pixelsPerUnit, "Elips dünya boyutu 1 birim kalmalı");
    }

    [TestCase("Assets/Scenes/SepetOyunu.unity")]
    [TestCase("Assets/Scenes/HarfSecmeOyunu.unity")]
    public void GunesSayaci_SahnedeGecerli_SaydamPngKullanir(string yol)
    {
        Scene sahne = EditorSceneManager.OpenScene(yol, OpenSceneMode.Additive);
        try
        {
            GunesSayac sayac = null;
            foreach (GameObject kok in sahne.GetRootGameObjects())
            {
                if (sayac == null) sayac = kok.GetComponentInChildren<GunesSayac>(true);
            }
            Assert.IsNotNull(sayac, "Sahnede GunesSayac yok: Oyun → Gunes Sayacini Sahnede Kur");
            Assert.IsTrue(GunesSayacKurucu.GecerliMi(sayac), "Sayaç eksik (güneş/15 ışın)");
            Assert.AreEqual(60f, sayac.isinSuresi * sayac.isinlar.Length, 0.01f, "Tur 60 sn olmalı");
            Assert.AreEqual(GunesSayacKurucu.GunesAdi, sayac.gunesGorsel.sprite.name, "Ham JPEG değil saydam PNG (PERF-3)");
            foreach (Image isin in sayac.isinlar)
            {
                Assert.AreEqual(GunesSayacKurucu.IsinAdi, isin.sprite.name);
                Assert.IsTrue(EditorUtility.IsPersistent(isin.sprite));
            }
        }
        finally
        {
            EditorSceneManager.CloseScene(sahne, true);
        }
    }

    [Test]
    public void GunesSayaci_BulVeyaKur_GecerliyiKullanir_BozuguYeniler()
    {
        GameObject canvas = new GameObject("TestTuval", typeof(RectTransform));
        olusturulanlar.Add(canvas);
        Sprite sp = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
        GunesSayac ilk = GunesSayacKurucu.Kur(canvas.transform, sp, sp);

        Assert.AreSame(ilk, GunesSayacKurucu.BulVeyaKur(canvas.transform, null), "Geçerli sayaç yeniden kullanılmalı");
        Assert.AreEqual(1, canvas.transform.childCount, "İkinci sayaç kurulmamalı");

        ilk.isinlar[3].sprite = null;
        GunesSayac yeni = GunesSayacKurucu.BulVeyaKur(canvas.transform, ad => sp);
        Assert.AreNotSame(ilk, yeni);
        Assert.AreEqual(1, canvas.transform.childCount, "Bozuk sayaç silinip yenisi kurulmalı");
        Assert.AreEqual(GunesSayacKurucu.IsinAdet, yeni.isinlar.Length);
    }

    [Test]
    public void GunesSayaci_SiyahlikSeffaf_ParlakKalir()
    {
        Texture2D ham = new Texture2D(3, 1, TextureFormat.RGBA32, false);
        ham.SetPixels(new[] { Color.black, new Color(0.25f, 0.25f, 0.25f, 1f), new Color(1f, 0.8f, 0.1f, 1f) });
        ham.Apply();
        Texture2D seffaf = GunesSayacKurucu.SiyahligiSeffafYap(ham);
        Color[] px = seffaf.GetPixels();
        Object.DestroyImmediate(ham);
        Object.DestroyImmediate(seffaf);
        Assert.AreEqual(0f, px[0].a, 0.001f, "Siyah zemin saydam");
        Assert.That(px[1].a, Is.InRange(0.01f, 0.99f), "Koyu kenar yarı saydam (yumuşak)");
        Assert.AreEqual(1f, px[2].a, 0.001f, "Sarı güneş opak");
    }

    [Test]
    public void SepetSahnesi_CanvasVeBitisKartiSahnede_BaglanirVeAssetKullanir()
    {
        Scene sahne = EditorSceneManager.OpenScene("Assets/Scenes/SepetOyunu.unity", OpenSceneMode.Additive);
        try
        {
            Canvas canvas = null;
            int eventSystem = 0;
            foreach (GameObject kok in sahne.GetRootGameObjects())
            {
                if (canvas == null) canvas = kok.GetComponentInChildren<Canvas>(true);
                eventSystem += kok.GetComponentsInChildren<UnityEngine.EventSystems.EventSystem>(true).Length;
                Assert.AreNotEqual("Balon", kok.name, "Ölü sahne balonu silinmiş olmalı (kuyruk kendi balonlarını kurar)");
            }
            Assert.IsNotNull(canvas, "SepetCanvas sahnede yok");
            Assert.AreEqual(1, eventSystem, "Tek EventSystem");
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            Assert.AreEqual(new Vector2(1920f, 1080f), scaler.referenceResolution);
            Assert.AreEqual(0.5f, scaler.matchWidthOrHeight);

            Transform panelT = canvas.transform.Find("BitisPaneli");
            Assert.IsNotNull(panelT, "BitisPaneli yok: Oyun → Bitis Kartini Sahnede Kur (Sepet)");
            Assert.IsFalse(panelT.gameObject.activeSelf, "Bitiş paneli pasif başlamalı");
            SonucKarti.Parcalar p;
            Assert.IsTrue(SonucKarti.SahnedenBagla(panelT.gameObject, out p), "Kart adları bağlamayla uyuşmuyor");
            Assert.IsNotNull(canvas.GetComponent<GraphicRaycaster>(), "Tuvalde GraphicRaycaster yok (dokunuş çalışmaz)");

            foreach (Image im in panelT.GetComponentsInChildren<Image>(true))
            {
                Assert.IsNotNull(im.sprite, im.name + " sprite'ı boş");
                Assert.IsTrue(EditorUtility.IsPersistent(im.sprite), im.name + " asset olmayan sprite'a başvuruyor");
            }
            foreach (TMPro.TMP_Text yazi in panelT.GetComponentsInChildren<TMPro.TMP_Text>(true))
            {
                Assert.IsTrue(EditorUtility.IsPersistent(yazi.fontSharedMaterial), yazi.name + " sahneye gömülü malzeme");
                Object onbellek = new SerializedObject(yazi).FindProperty("m_fontMaterial").objectReferenceValue;
                Assert.IsTrue(onbellek == null || EditorUtility.IsPersistent(onbellek), yazi.name + " örnek malzemesi kaydedilmiş");
            }
        }
        finally
        {
            EditorSceneManager.CloseScene(sahne, true);
        }
    }

    [Test]
    public void HarfSecmeSahnesi_BitisKartiSahnede_SpritelarAsset_RefsBagli()
    {
        Scene sahne = EditorSceneManager.OpenScene("Assets/Scenes/HarfSecmeOyunu.unity", OpenSceneMode.Additive);
        try
        {
            HarfSecmeYoneticisi y = null;
            foreach (GameObject kok in sahne.GetRootGameObjects())
            {
                y = kok.GetComponentInChildren<HarfSecmeYoneticisi>(true);
                if (y != null) break;
            }
            Assert.IsNotNull(y, "HarfSecmeYoneticisi yok");
            Assert.IsNotNull(y.bitisPaneli, "bitisPaneli atanmamış");
            Assert.IsFalse(y.bitisPaneli.activeSelf, "Bitiş paneli pasif başlamalı");

            MethodInfo gecerli = typeof(HarfSecmeSahneKurucu).GetMethod("BitisKartGecerliMi", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.IsTrue((bool)gecerli.Invoke(null, new object[] { y.bitisPaneli }), "Sahnedeki kart eksik: Oyun → Bitis Kartini Sahnede Kur");
            Assert.AreEqual(1, y.bitisPaneli.GetComponentsInChildren<SonucEkraniAnimasyonu>(true).Length, "Tek animasyon bileşeni");

            // Play'deki bağlama yolu: adlar BitisRefleriniBagla ile de tutmalı, yoksa kart sessizce yeniden kurulur
            int cocuk = y.bitisPaneli.transform.childCount;
            HarfSecmeSahneKurucu kurucu = y.gameObject.AddComponent<HarfSecmeSahneKurucu>();
            try
            {
                kurucu.yonetici = y;
                MethodInfo bagla = typeof(HarfSecmeSahneKurucu).GetMethod("BitisRefleriniBagla", BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.IsTrue((bool)bagla.Invoke(kurucu, new object[] { y.bitisPaneli }), "BitisRefleriniBagla sahnedeki karta bağlanamadı");
                Assert.AreEqual(cocuk, y.bitisPaneli.transform.childCount, "Bağlama kartı değiştirmemeli");
            }
            finally
            {
                Object.DestroyImmediate(kurucu);
            }

            foreach (TMPro.TMP_Text yazi in y.bitisPaneli.GetComponentsInChildren<TMPro.TMP_Text>(true))
            {
                Assert.IsTrue(EditorUtility.IsPersistent(yazi.fontSharedMaterial), yazi.name + " sahneye gömülü malzeme kullanıyor");
                Object onbellek = new SerializedObject(yazi).FindProperty("m_fontMaterial").objectReferenceValue;
                Assert.IsTrue(onbellek == null || EditorUtility.IsPersistent(onbellek), yazi.name + " örnek malzemesi sahneye kaydedilmiş");
            }

            foreach (Image im in y.bitisPaneli.GetComponentsInChildren<Image>(true))
            {
                Assert.IsNotNull(im.sprite, im.name + " sprite'ı boş (kayıtta kaybolmuş olabilir)");
                Assert.IsTrue(EditorUtility.IsPersistent(im.sprite), im.name + " asset olmayan sprite'a başvuruyor");
            }

            Assert.IsNotNull(y.bitisTebrikYazisi);
            Assert.IsNotNull(y.bitisSkorYazisi);
            Assert.IsNotNull(y.tekrarDeneButonu);
            Assert.IsNotNull(y.anaMenuButonu);
            Assert.IsNotNull(y.sonrakiLevelButonu);
            Assert.AreEqual(3, y.bitisYildizlari.Length);
            foreach (Image yildiz in y.bitisYildizlari)
                Assert.IsNotNull(yildiz);
        }
        finally
        {
            EditorSceneManager.CloseScene(sahne, true);
        }
    }
}
#endif
