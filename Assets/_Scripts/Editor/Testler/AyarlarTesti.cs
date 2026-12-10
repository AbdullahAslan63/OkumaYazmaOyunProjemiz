#if UNITY_EDITOR
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>
/// T5: Sol alttaki müzik butonu kalktı; avatarın yanında ayarlar dişlisi, açılan panelde müzik aç/kapa.
/// Durum PlayerPrefs "SesKapali" ile kalıcıdır. Play modunda çalışır (Awake / DDOL gerekir).
/// </summary>
public class AyarlarTesti
{
    private const string Pref = "SesKapali";
    private int? yedek;
    private GameObject canvas;

    [SetUp]
    public void Hazirla()
    {
        yedek = PlayerPrefs.HasKey(Pref) ? PlayerPrefs.GetInt(Pref) : (int?)null;
    }

    [TearDown]
    public void Temizle()
    {
        if (canvas != null) Object.DestroyImmediate(canvas);
        if (SesYoneticisi.Instance != null) Object.DestroyImmediate(SesYoneticisi.Instance.gameObject);
        SesYoneticisi.Instance = null;
        if (yedek.HasValue) PlayerPrefs.SetInt(Pref, yedek.Value);
        else PlayerPrefs.DeleteKey(Pref);
        PlayerPrefs.Save();
    }

    private GameObject CanvasKur()
    {
        canvas = new GameObject("TestCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        return canvas;
    }

    private static Transform Bul(Transform kok, string ad)
    {
        foreach (Transform t in kok.GetComponentsInChildren<Transform>(true))
            if (t.name == ad) return t;
        return null;
    }

    [UnityTest]
    public IEnumerator MuzikDurumu_Kalici_PlayerPrefs()
    {
        yield return new EnterPlayMode();
        PlayerPrefs.SetInt(Pref, 0);

        SesYoneticisi.GarantiEt();
        GameObject kok = CanvasKur();
        AyarlarMenusu menu = AyarlarMenusu.Kur(kok.transform, new Vector2(230f, -90f));
        Assert.IsNotNull(menu);
        Assert.IsFalse(SesYoneticisi.Instance.SesKapaliMi);

        // Dişli paneli açar, müzik düğmesi kapatır
        Button disli = Bul(menu.transform, AyarlarMenusu.ButonAdi).GetComponent<Button>();
        Assert.IsFalse(menu.PanelAcikMi);
        disli.onClick.Invoke();
        Assert.IsTrue(menu.PanelAcikMi, "Dişliye dokunmak paneli açmalı");

        Button muzik = Bul(menu.transform, AyarlarMenusu.MuzikButonAdi).GetComponent<Button>();
        muzik.onClick.Invoke();
        Assert.IsTrue(SesYoneticisi.Instance.SesKapaliMi);
        Assert.AreEqual(1, PlayerPrefs.GetInt(Pref), "Kapatma PlayerPrefs'e yazılmalı");

        // Oyunu yeniden başlatmış gibi: yönetici yok olur, yenisi tercihi okur
        Object.DestroyImmediate(SesYoneticisi.Instance.gameObject);
        SesYoneticisi.Instance = null;
        SesYoneticisi yeni = SesYoneticisi.GarantiEt();
        Assert.IsTrue(yeni.SesKapaliMi, "Müzik kapalı tercihi yeniden başlatmada korunmalı");

        // Tekrar aç
        Object.DestroyImmediate(menu.gameObject);
        AyarlarMenusu menu2 = AyarlarMenusu.Kur(kok.transform, new Vector2(230f, -90f));
        Bul(menu2.transform, AyarlarMenusu.MuzikButonAdi).GetComponent<Button>().onClick.Invoke();
        Assert.IsFalse(SesYoneticisi.Instance.SesKapaliMi);
        Assert.AreEqual(0, PlayerPrefs.GetInt(Pref));

        // Perde panelin dışına dokununca kapatır
        disli = Bul(menu2.transform, AyarlarMenusu.ButonAdi).GetComponent<Button>();
        disli.onClick.Invoke();
        Assert.IsTrue(menu2.PanelAcikMi);
        Bul(menu2.transform, "Perde").GetComponent<Button>().onClick.Invoke();
        Assert.IsFalse(menu2.PanelAcikMi);

        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator SeviyeEkrani_EskiMuzikButonuYok_DisliAvatarinSaginda()
    {
        yield return new EnterPlayMode();
        GameObject kok = CanvasKur();
        kok.AddComponent<LevelEkraniKurucu>(); // Awake UI'yi kurar

        Assert.IsNull(Bul(kok.transform, "SesButon"), "Sol alttaki eski müzik butonu kalmamalı");
        Transform geri = Bul(kok.transform, "GeriButon");
        Transform disli = Bul(kok.transform, AyarlarMenusu.ButonAdi);
        Assert.IsNotNull(geri, "Avatar (profil) butonu");
        Assert.IsNotNull(disli, "Ayarlar dişlisi");
        RectTransform g = (RectTransform)geri;
        RectTransform d = (RectTransform)disli;
        Assert.Greater(d.anchoredPosition.x, g.anchoredPosition.x + g.sizeDelta.x * 0.5f, "Dişli avatarın sağında olmalı");
        Assert.AreEqual(g.anchoredPosition.y, d.anchoredPosition.y, 0.01f, "Aynı hizada");
        Assert.AreEqual(g.anchorMin, d.anchorMin, "Aynı köşeye bağlı");

        // Ayarlar en üstte (kartların üzerinde)
        Assert.AreEqual(kok.transform.childCount - 1, Bul(kok.transform, AyarlarMenusu.KokAdi).GetSiblingIndex());
        yield return new ExitPlayMode();
    }

    [Test]
    public void AvatarMenusu_AyniBilesenKullanir_EskiButonKodu_Silindi()
    {
        StringAssert.Contains("AyarlarMenusu.Kur(", File.ReadAllText("Assets/_Scripts/Avatar/AvatarSahneKurucu.cs"));
        string seviye = File.ReadAllText("Assets/_Scripts/Ortak/LevelEkraniKurucu.cs");
        StringAssert.Contains("AyarlarMenusu.Kur(", seviye);
        StringAssert.DoesNotContain("SesButonunuKur", seviye);
        StringAssert.DoesNotContain("\"SesButon\"", seviye);
    }
}
#endif
