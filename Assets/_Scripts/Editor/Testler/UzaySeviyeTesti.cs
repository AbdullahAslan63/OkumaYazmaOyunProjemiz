#if UNITY_EDITOR
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Uzay temalı bölüm seçimi. Animasyon durum makinesi (A→E, atlama), durak/bölüm eşleşmesi (0 = güneş),
/// E durumunda yakınlaşma/uzaklaşma, uydu dokunuşu ve sürükleme/yakalama. UI, editör menüsündeki gibi UiKur ile kurulur (Awake yok).
/// </summary>
public class UzaySeviyeTesti
{
    private GameObject canvas;
    private GezegenSecimi gs;
    private string acilan;
    private string baslik;

    [SetUp]
    public void Kur()
    {
        canvas = new GameObject("TestCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        ((RectTransform)canvas.transform).sizeDelta = new Vector2(1920f, 1080f);
        LevelEkraniKurucu kurucu = canvas.AddComponent<LevelEkraniKurucu>();
        kurucu.UiKur(canvas.transform);
        gs = canvas.GetComponentInChildren<GezegenSecimi>(true);
        Assert.IsNotNull(gs, "GezegenSecimi kurulmadı");
        acilan = null;
        baslik = "?";
        GezegenSecimi.DonusOdakDurak = -1;
        gs.seviyeAcIstegi = h => acilan = h;
        gs.baslikIstegi = m => baslik = m;
    }

    [TearDown]
    public void Temizle()
    {
        GezegenSecimi.DonusOdakDurak = -1;
        if (canvas != null) Object.DestroyImmediate(canvas);
    }

    private static int ToplamSeviye()
    {
        FieldInfo f = typeof(LevelEkraniKurucu).GetField("ToplamSeviye", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        return (int)f.GetRawConstantValue();
    }

    private static void Tikla(GameObject go)
    {
        ExecuteEvents.Execute(go, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
    }

    // ---------- Durum makinesi ----------

    [Test]
    public void DurumMakinesi_AsamalarSiraylaVeSureleriyle()
    {
        var a = new UzayAnimasyonu();
        Assert.AreEqual(UzayAnimasyonu.Asama.Yorunge, a.Durum);
        a.Ilerle(1.49f); Assert.AreEqual(UzayAnimasyonu.Asama.Yorunge, a.Durum);
        a.Ilerle(0.02f); Assert.AreEqual(UzayAnimasyonu.Asama.Dagilma, a.Durum, "A ~1.5 sn");
        a.Ilerle(1.5f); Assert.AreEqual(UzayAnimasyonu.Asama.Zum, a.Durum, "B ~1.5 sn");
        a.Ilerle(1.0f); Assert.AreEqual(UzayAnimasyonu.Asama.Donus, a.Durum, "C ~1 sn");
        a.Ilerle(1.48f); Assert.AreEqual(UzayAnimasyonu.Asama.Donus, a.Durum);
        a.Ilerle(0.02f); Assert.AreEqual(UzayAnimasyonu.Asama.Etkilesim, a.Durum, "D ~1.5 sn");
        a.Ilerle(10f); Assert.AreEqual(UzayAnimasyonu.Asama.Etkilesim, a.Durum, "E son durum");
        Assert.AreEqual(1.5f, UzayAnimasyonu.YorungeSure, 0.001f);
        Assert.AreEqual(1.5f, UzayAnimasyonu.DagilmaSure, 0.001f);
        Assert.AreEqual(1.0f, UzayAnimasyonu.ZumSure, 0.001f);
        Assert.AreEqual(1.5f, UzayAnimasyonu.DonusSure, 0.001f);
    }

    [Test]
    public void DurumMakinesi_BuyukAdimTumAsamalariGecer_AtlaDogrudanE()
    {
        var a = new UzayAnimasyonu();
        a.Ilerle(100f);
        Assert.IsTrue(a.EtkilesimdeMi);

        var b = new UzayAnimasyonu();
        b.Ilerle(0.2f);
        b.Atla();
        Assert.AreEqual(UzayAnimasyonu.Asama.Etkilesim, b.Durum);
    }

    [Test]
    public void Ekran_AnimasyonGorseli_AsamalaraGore()
    {
        var g = gs.gezegenler;
        // A: yörünge, başlıklar gizli, dokunuşlar gezegenlere gitmez
        Assert.AreEqual(UzayAnimasyonu.Asama.Yorunge, gs.Animasyon.Durum);
        Assert.IsFalse(g[0].etiket.gameObject.activeSelf, "A'da başlık gizli");
        Assert.IsFalse(canvas.GetComponentInChildren<CanvasGroup>().blocksRaycasts, "A'da gezegen tıklanmaz");
        Assert.Less(g[0].grup.anchoredPosition.magnitude, GezegenSecimi.SiraX(0), "A'da gezegen güneş yörüngesinde");

        gs.Ilerle(UzayAnimasyonu.YorungeSure + 0.001f);
        Assert.AreEqual(UzayAnimasyonu.Asama.Dagilma, gs.Animasyon.Durum);

        gs.Ilerle(UzayAnimasyonu.DagilmaSure);
        Assert.AreEqual(UzayAnimasyonu.Asama.Zum, gs.Animasyon.Durum);
        for (int i = 0; i < g.Count; i++)
            Assert.AreEqual(GezegenSecimi.SiraX(i), g[i].grup.anchoredPosition.x, 0.5f, "B sonunda düz sıra: " + i);
        Assert.Less(gs.KameraOlcek, 1f, "B sonunda tüm sıra görünür (uzaklaşmış)");

        gs.Ilerle(UzayAnimasyonu.ZumSure);
        Assert.AreEqual(UzayAnimasyonu.Asama.Donus, gs.Animasyon.Durum);
        Assert.AreEqual(GezegenSecimi.DurakX(g.Count), gs.KameraX, 0.5f, "C sonunda en uzak gezegende");
        Assert.AreEqual(1f, gs.KameraOlcek, 0.001f);

        gs.Ilerle(UzayAnimasyonu.DonusSure);
        Assert.IsTrue(gs.Animasyon.EtkilesimdeMi);
        Assert.AreEqual(GezegenSecimi.DurakX(0), gs.KameraX, 0.5f, "D sonunda güneşte");
        Assert.AreEqual(0, gs.SeciliIndex);
        Assert.IsTrue(g[0].etiket.gameObject.activeSelf && g[0].etiket.alpha > 0.99f, "E'de başlık görünür");
        Assert.IsTrue(canvas.GetComponentInChildren<CanvasGroup>().blocksRaycasts, "E'de gezegenler tıklanır");
    }

    [Test]
    public void Dokunus_AnimasyonuAtlar_DogrudanE()
    {
        gs.Ilerle(0.4f);
        Assert.IsFalse(gs.Animasyon.EtkilesimdeMi);
        ExecuteEvents.Execute(gs.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerDownHandler);
        Assert.IsTrue(gs.Animasyon.EtkilesimdeMi, "Dokunuş animasyonu atlamalı");
        Assert.AreEqual(GezegenSecimi.DurakX(0), gs.KameraX, 0.01f);
        Assert.AreEqual(GezegenSecimi.SiraX(0), gs.gezegenler[0].grup.anchoredPosition.x, 0.01f);
        Assert.IsNull(acilan, "Atlama dokunuşu seviye açmaz");
        Assert.IsFalse(gs.OdaktaMi, "Atlama dokunuşu yakınlaşmaz");
    }

    // ---------- Gezegen / bölüm eşleşmesi ----------

    [Test]
    public void Gezegenler_BolumlerleEslesir_GuneseYakinlikSirasi()
    {
        int n = ToplamSeviye();
        Assert.AreEqual(10, n);
        Assert.AreEqual(n, gs.gezegenler.Count, "Gezegen sayısı = ToplamSeviye");
        Assert.AreEqual(n, LevelEkraniKurucu.GezegenAdlari.Length);
        Assert.AreEqual(n + 1, UzayBolumleri.Tum.Length, "Güneş + gezegenler");
        for (int i = 0; i < n; i++)
        {
            var g = gs.gezegenler[i];
            Bolum b = UzayBolumleri.Al(i + 1);
            Assert.AreEqual(i + 1, g.seviyeNo);
            Assert.AreEqual("Gezegen" + (i + 1), g.grup.name);
            Assert.IsNull(g.hedef, "Gezegen sahne açmaz; mini oyunlar uydularda");
            Assert.AreEqual(!b.acik, g.kilitli, "kilit durumu gezegen " + (i + 1));
            Assert.IsTrue(g.buton.interactable, "kilitli gezegene de dokunulur (kilit sesi)");
            Assert.AreEqual(g.kilitli, g.etiket.transform.Find("KilitIkon") != null);
            if (i > 0)
            {
                Assert.Greater(g.yaricap, gs.gezegenler[i - 1].yaricap, "Merkür güneşe en yakın; yörünge sırası");
                Assert.Greater(GezegenSecimi.SiraX(i), GezegenSecimi.SiraX(i - 1));
            }
        }
        Assert.IsFalse(gs.gezegenler[0].kilitli, "Merkür (2. bölüm) tasarım olarak açık");
        Assert.IsTrue(gs.gezegenler[2].kilitli);
        Assert.IsNotNull(gs.gezegenler[6].govde.Find("HalkaArka"), "Satürn halkalı");
        Assert.IsNotNull(gs.gezegenler[6].govde.Find("HalkaOn"));
    }

    [Test]
    public void SeviyeKartlari_Yok_BolumBasliklariVar()
    {
        foreach (Transform t in canvas.GetComponentsInChildren<Transform>(true))
            StringAssert.DoesNotContain("SeviyeKart", t.name, "Gezegen altı seviye kartları kalkmalı");
        foreach (TMP_Text t in canvas.GetComponentsInChildren<TMP_Text>(true))
            StringAssert.DoesNotContain("SEVİYE", t.text, t.name);

        TMP_Text gunes = canvas.transform.Find("UzayAlani/UzayIcerik/Gunes/Etiket/BolumBasligi").GetComponent<TMP_Text>();
        Assert.AreEqual("Sesli Harfler", gunes.text);
        TMP_Text merkur = gs.gezegenler[0].etiket.GetComponentInChildren<TMP_Text>(true);
        Assert.AreEqual("AN-ET-İL", merkur.text);
    }

    [Test]
    public void Cisimler_Buyutuldu()
    {
        RectTransform govde = (RectTransform)canvas.transform.Find("UzayAlani/UzayIcerik/Gunes/GunesGovde");
        Assert.GreaterOrEqual(govde.sizeDelta.x, 450f, "Güneş büyütülmüş olmalı (eski 300)");
        RectTransform jupiter = (RectTransform)gs.gezegenler[5].govde.Find("Jupiter");
        Assert.GreaterOrEqual(jupiter.sizeDelta.x, 350f, "Jüpiter büyütülmüş olmalı (eski 230)");
        RectTransform merkur = (RectTransform)gs.gezegenler[0].govde.Find("Merkur");
        Assert.GreaterOrEqual(merkur.sizeDelta.x, 200f, "Merkür büyütülmüş olmalı (eski 110)");
    }

    [Test]
    public void Metinlerde_Level_Yok_SesliButonYok()
    {
        foreach (TMP_Text t in canvas.GetComponentsInChildren<TMP_Text>(true))
            StringAssert.DoesNotContain("Level", t.text, t.name);
        foreach (Button b in canvas.GetComponentsInChildren<Button>(true))
            Assert.IsNull(b.GetComponent<AudioSource>(), b.name + " sesli buton olmamalı");
        Assert.IsNull(canvas.GetComponentInChildren<ParticleSystem>(true), "Parçacık sistemi yok");
        Assert.IsNull(canvas.GetComponentInChildren<ScrollRect>(true), "Eski kaydırma kartları kalkmalı");
    }

    // ---------- E: yakınlaşma, uydular, sürükleme ----------

    private static float OdakOlcegiBeklenen(GezegenSecimi g, float cap)
    {
        Rect r = ((RectTransform)g.transform).rect;
        float w = r.width > 1f ? r.width : 1920f, h = r.height > 1f ? r.height : 1080f;
        float fs = Mathf.Clamp(Mathf.Min(w / 1500f, h / 1000f), 0.5f, 1f);
        return BolumOdakGorunumu.GovdeCap * fs / cap;
    }

    private void Bitir(float sn)
    {
        for (int i = 0; i < Mathf.CeilToInt(sn * 60f); i++) gs.Ilerle(1f / 60f);
    }

    [Test]
    public void Gunes_Tiklaninca_AnimasyonluYaklasir_HarflerSacilir_UydularBelirir()
    {
        gs.Atla();
        Tikla(canvas.transform.Find("UzayAlani/UzayIcerik/Gunes/DokunmaAlani").gameObject);
        Assert.IsTrue(gs.OdaktaMi);
        Assert.AreEqual(0, gs.OdakDurak);
        Assert.AreEqual("Sesli Harfler", baslik, "Başlık bandı bölüm adını göstermeli");
        Assert.IsNull(acilan, "Güneşe dokunmak oyun açmaz, yaklaşır");

        // Yarı yolda: kamera yakınlaşıyor ama bitmedi
        Bitir(0.4f);
        Assert.Greater(Mathf.Abs(gs.KameraOlcek - 1f), 0.001f, "Kamera yakınlaşmaya başlamış olmalı");
        Assert.Less(gs.OdakIlerleme, 1f);
        Assert.IsFalse(canvas.GetComponentInChildren<CanvasGroup>().blocksRaycasts, "Yakınlaşırken dünya tıklanmaz");

        Bitir(1.0f);
        Assert.AreEqual(1f, gs.OdakIlerleme, 0.001f);
        Assert.AreEqual(OdakOlcegiBeklenen(gs, 480f), gs.KameraOlcek, 0.01f);
        Assert.AreEqual(GezegenSecimi.DurakX(0), gs.KameraX, 0.5f);
        var v = gs.OdakGorunumu(0);
        Assert.IsNotNull(v);
        Assert.IsTrue(v.gameObject.activeSelf);
        Assert.AreEqual(8, v.harfler.Count, "8 sesli harf saçılmış");
        foreach (var h in v.harfler)
        {
            Assert.AreEqual(1f, h.rt.localScale.x, 0.02f, h.metin);
            Assert.Less(h.konum.magnitude, BolumOdakGorunumu.GovdeCap * 0.5f, "Harf gövdenin içinde: " + h.metin);
        }
        Assert.AreEqual(2, v.uydular.Count, "Sepet + Harf Seçme");
        Assert.AreEqual(1f, v.uydular[0].rt.localScale.x, 0.02f);
        Assert.AreEqual("Sepet", v.uydular[0].oyun.ad);
        Assert.AreEqual("Harf Seçme", v.uydular[1].oyun.ad);
    }

    [Test]
    public void Odakta_GeriyeDonus_AnimasyonluUzaklasir()
    {
        gs.Atla();
        Assert.IsTrue(gs.DurakaDokun(0));
        Bitir(1.2f);
        Assert.IsTrue(gs.OdaktanCik());
        Assert.IsNull(baslik, "Başlık bandı varsayılana dönmeli");
        Bitir(0.4f);
        Assert.IsTrue(gs.OdakDurak == 0 && gs.OdakIlerleme < 1f && gs.OdakIlerleme > 0f, "Uzaklaşma sürüyor");
        Bitir(1.0f);
        Assert.AreEqual(-1, gs.OdakDurak);
        Assert.AreEqual(1f, gs.KameraOlcek, 0.001f);
        Assert.IsFalse(gs.OdakGorunumu(0).gameObject.activeSelf);
        Assert.IsTrue(canvas.GetComponentInChildren<CanvasGroup>().blocksRaycasts, "Uzaklaşınca dünya yine tıklanır");
        Assert.IsFalse(gs.OdaktanCik(), "Odakta değilken geri çıkış yok");
    }

    [Test]
    public void Merkur_Yaklasir_NTLHeceleriVar_OyunYuvalariYakinda()
    {
        gs.Atla();
        Assert.IsTrue(gs.GezegeneDokun(0));
        Bitir(1.2f);
        Assert.AreEqual(1, gs.OdakDurak);
        Assert.AreEqual("AN-ET-İL", baslik);
        Assert.AreEqual(OdakOlcegiBeklenen(gs, gs.gezegenler[0].cap), gs.KameraOlcek, 0.01f);
        Assert.AreEqual(GezegenSecimi.SiraX(0), gs.KameraX, 0.5f);

        var v = gs.OdakGorunumu(1);
        var metinler = new List<string>();
        foreach (var h in v.harfler) metinler.Add(h.metin);
        CollectionAssert.AreEquivalent(new[] { "N", "T", "L", "AN", "ET", "İL" }, metinler);
        Assert.AreEqual(2, v.uydular.Count);
        foreach (var u in v.uydular)
        {
            Assert.IsTrue(u.kilitli);
            Assert.IsNull(u.hedef);
        }
        Assert.IsFalse(gs.UyduDokun(1, 0));
        Assert.IsNull(acilan, "Yakında yuvası sahne açmaz");
        Assert.Greater(v.uydular[0].sallanma, 0f, "Yakında yuvası sallanmalı");
    }

    [Test]
    public void Kilitli_Gezegen_Yaklasmaz_Sallanir()
    {
        gs.Atla();
        Assert.IsFalse(gs.GezegeneDokun(2));
        Assert.AreEqual(-1, gs.OdakDurak);
        Assert.IsFalse(gs.OdaktaMi);
        Assert.Greater(gs.gezegenler[2].sallanma, 0f);
        Assert.IsFalse(gs.DurakaDokun(10));
        Assert.IsFalse(gs.DurakaDokun(11), "Geçersiz durak");
        Assert.IsNull(acilan);
    }

    [Test]
    public void Gunes_SepetUydusu_SepetOyunuAcar_DonusteOdakHatirlanir()
    {
        gs.Atla();
        gs.DurakaDokun(0);
        Bitir(1.2f);
        var v = gs.OdakGorunumu(0);
        Assert.IsFalse(v.uydular[0].kilitli, "Sepet açık");
        Assert.AreEqual(LevelEkraniKurucu.KartKilitliMi(2), v.uydular[1].kilitli, "Harf Seçme: Sepet'ten yıldız alınca açılır");
        Assert.IsTrue(gs.UyduDokun(0, 0));
        Assert.AreEqual("SepetOyunu", acilan);
        Assert.AreEqual(0, GezegenSecimi.DonusOdakDurak, "Dönüşte güneşe yakınlaşılacak");

        acilan = null;
        if (v.uydular[1].kilitli)
        {
            Assert.IsFalse(gs.UyduDokun(0, 1));
            Assert.IsNull(acilan);
        }
        else
        {
            Assert.IsTrue(gs.UyduDokun(0, 1));
            Assert.AreEqual("HarfSecmeOyunu", acilan);
        }
    }

    [Test]
    public void Odakta_SurukleVeBaskaDurakDokunusu_Etkisiz()
    {
        gs.Atla();
        gs.DurakaDokun(0);
        Bitir(1.2f);
        gs.SurukleUygula(-800f);
        gs.SurukleBitir();
        Assert.IsFalse(gs.Surukleniyor);
        Assert.AreEqual(0, gs.SeciliIndex);
        Assert.IsFalse(gs.DurakaDokun(1), "Odaktayken başka bölüme geçilmez");
        Assert.AreEqual(0, gs.OdakDurak);
    }

    [Test]
    public void E_YatayKaydirma_EnYakinDuragaYakalar()
    {
        gs.Atla();
        // Yavaş sürükleme: güneşten 780 birim sola → en yakın = 1. durak (Merkür)
        gs.SurukleUygula(-780f);
        gs.SurukleBitir();
        Assert.AreEqual(1, gs.SeciliIndex);
        for (int i = 0; i < 120; i++) gs.Ilerle(1f / 60f);
        Assert.AreEqual(GezegenSecimi.DurakX(1), gs.KameraX, 2f, "Kamera yakalanan durağa oturmalı");

        // Hızlı fiske: kısa ama hızlı sola → bir sonraki durak
        for (int i = 0; i < 6; i++) { gs.SurukleUygula(-30f); gs.Ilerle(1f / 60f); }
        gs.SurukleBitir();
        Assert.AreEqual(2, gs.SeciliIndex, "Hızlı fiske bir sonrakine geçmeli");

        // Sınır: başın ötesine sürükleme güneşte kalır
        gs.SurukleUygula(9000f);
        gs.SurukleBitir();
        Assert.AreEqual(0, gs.SeciliIndex);
        for (int i = 0; i < 240; i++) gs.Ilerle(1f / 60f);
        Assert.AreEqual(GezegenSecimi.DurakX(0), gs.KameraX, 2f);
    }

    [Test]
    public void Surukleme_AnimasyondaBaslarsaAtlar()
    {
        Assert.IsFalse(gs.Animasyon.EtkilesimdeMi);
        gs.SurukleUygula(-10f);
        Assert.IsTrue(gs.Animasyon.EtkilesimdeMi);
        gs.SurukleBitir();
    }
}
#endif
