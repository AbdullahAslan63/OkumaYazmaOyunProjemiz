#if UNITY_EDITOR
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// T6: uzay temalı seviye seçimi. Animasyon durum makinesi (A→E, atlama), gezegen/seviye eşleşmesi,
/// E durumunda tıklama ve sürükleme/yakalama. UI, editör menüsündeki gibi UiKur ile kurulur (Awake yok).
/// </summary>
public class UzaySeviyeTesti
{
    private GameObject canvas;
    private GezegenSecimi gs;
    private string acilan;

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
        gs.seviyeAcIstegi = h => acilan = h;
    }

    [TearDown]
    public void Temizle()
    {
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
        // A: yörünge, kartlar gizli, dokunuşlar gezegenlere gitmez
        Assert.AreEqual(UzayAnimasyonu.Asama.Yorunge, gs.Animasyon.Durum);
        Assert.IsFalse(g[0].kart.gameObject.activeSelf, "A'da kart gizli");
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
        Assert.AreEqual(GezegenSecimi.SiraX(g.Count - 1), gs.KameraX, 0.5f, "C sonunda en uzak gezegende");
        Assert.AreEqual(1f, gs.KameraOlcek, 0.001f);

        gs.Ilerle(UzayAnimasyonu.DonusSure);
        Assert.IsTrue(gs.Animasyon.EtkilesimdeMi);
        Assert.AreEqual(GezegenSecimi.SiraX(0), gs.KameraX, 0.5f, "D sonunda ilk gezegende");
        Assert.AreEqual(0, gs.SeciliIndex);
        Assert.IsTrue(g[0].kart.gameObject.activeSelf && g[0].kart.alpha > 0.99f, "E'de kart görünür");
        Assert.IsTrue(canvas.GetComponentInChildren<CanvasGroup>().blocksRaycasts, "E'de gezegenler tıklanır");
    }

    [Test]
    public void Dokunus_AnimasyonuAtlar_DogrudanE()
    {
        gs.Ilerle(0.4f);
        Assert.IsFalse(gs.Animasyon.EtkilesimdeMi);
        ExecuteEvents.Execute(gs.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerDownHandler);
        Assert.IsTrue(gs.Animasyon.EtkilesimdeMi, "Dokunuş animasyonu atlamalı");
        Assert.AreEqual(GezegenSecimi.SiraX(0), gs.KameraX, 0.01f);
        Assert.AreEqual(GezegenSecimi.SiraX(0), gs.gezegenler[0].grup.anchoredPosition.x, 0.01f);
        Assert.IsNull(acilan, "Atlama dokunuşu seviye açmaz");
    }

    // ---------- Gezegen / seviye eşleşmesi ----------

    [Test]
    public void Gezegenler_SeviyelerleEslesir_GuneseYakinlikSirasi()
    {
        int n = ToplamSeviye();
        Assert.AreEqual(10, n);
        Assert.AreEqual(n, gs.gezegenler.Count, "Gezegen sayısı = ToplamSeviye");
        Assert.AreEqual(n, LevelEkraniKurucu.GezegenAdlari.Length);
        for (int i = 0; i < n; i++)
        {
            var g = gs.gezegenler[i];
            int s = i + 1;
            Assert.AreEqual(s, g.seviyeNo);
            Assert.AreEqual("Gezegen" + s, g.grup.name);
            Assert.AreEqual(LevelEkraniKurucu.HedefSahne(s), g.hedef);
            Assert.AreEqual(LevelEkraniKurucu.KartKilitliMi(s), g.kilitli, "kilit durumu seviye " + s);
            Assert.AreEqual(!g.kilitli, g.buton.interactable);
            if (i > 0)
            {
                Assert.Greater(g.yaricap, gs.gezegenler[i - 1].yaricap, "Seviye 1 güneşe en yakın; yörünge sırası");
                Assert.Greater(GezegenSecimi.SiraX(i), GezegenSecimi.SiraX(i - 1));
            }
            // Kart: SEVİYE N + konu + yıldız ya da kilit
            var metinler = new List<string>();
            foreach (TMP_Text t in g.kart.GetComponentsInChildren<TMP_Text>(true)) metinler.Add(t.text);
            CollectionAssert.Contains(metinler, "SEVİYE " + s);
            CollectionAssert.Contains(metinler, LevelEkraniKurucu.KonuAdi(s));
            Assert.AreEqual(g.kilitli, g.kart.transform.Find("KilitIkon") != null);
            Assert.AreEqual(!g.kilitli, g.kart.transform.Find("Yildizlar") != null);
        }
        Assert.AreEqual("SepetOyunu", gs.gezegenler[0].hedef);
        Assert.AreEqual("HarfSecmeOyunu", gs.gezegenler[1].hedef);
        Assert.IsNotNull(gs.gezegenler[6].govde.Find("HalkaArka"), "Satürn halkalı");
        Assert.IsNotNull(gs.gezegenler[6].govde.Find("HalkaOn"));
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

    // ---------- E: tıklama, sürükleme, yakalama ----------

    [Test]
    public void E_AcikGezegeneTiklama_SeviyeyiAcar_KilitliAcmaz()
    {
        // Animasyon sırasında gezegen tıklaması açmaz, atlar
        Tikla(gs.gezegenler[0].buton.gameObject);
        Assert.IsNull(acilan, "A'da tıklama seviye açmamalı");

        gs.Atla();
        Tikla(gs.gezegenler[0].buton.gameObject);
        Assert.AreEqual("SepetOyunu", acilan, "E'de Seviye 1 gezegeni SepetOyunu'nu açmalı");

        acilan = null;
        Tikla(gs.gezegenler[2].buton.gameObject);
        Assert.IsNull(acilan, "Kilitli Seviye 3 açılmamalı");
        Assert.IsFalse(gs.GezegeneDokun(9));
        Assert.IsNull(acilan);
    }

    [Test]
    public void E_YatayKaydirma_EnYakinGezegeneYakalar()
    {
        gs.Atla();
        // Yavaş sürükleme: 1.3 aralık sola → en yakın = 2. gezegen
        gs.SurukleUygula(-1.3f * GezegenSecimi.Aralik);
        gs.SurukleBitir();
        Assert.AreEqual(1, gs.SeciliIndex);
        for (int i = 0; i < 120; i++) gs.Ilerle(1f / 60f);
        Assert.AreEqual(GezegenSecimi.SiraX(1), gs.KameraX, 2f, "Kamera yakalanan gezegene oturmalı");

        // Hızlı fiske: kısa (0.43 aralık) ama hızlı sola → bir sonraki gezegen
        for (int i = 0; i < 6; i++) { gs.SurukleUygula(-30f); gs.Ilerle(1f / 60f); }
        gs.SurukleBitir();
        Assert.AreEqual(2, gs.SeciliIndex, "Hızlı fiske bir sonrakine geçmeli");

        // Sınır: başın ötesine sürükleme ilk gezegende kalır
        gs.SurukleUygula(5000f);
        gs.SurukleBitir();
        Assert.AreEqual(0, gs.SeciliIndex);
        for (int i = 0; i < 180; i++) gs.Ilerle(1f / 60f);
        Assert.AreEqual(GezegenSecimi.SiraX(0), gs.KameraX, 2f);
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
