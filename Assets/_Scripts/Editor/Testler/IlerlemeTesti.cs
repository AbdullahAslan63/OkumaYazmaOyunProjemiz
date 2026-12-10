#if UNITY_EDITOR
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// T2 regresyon testleri: yıldız hesabı, seviye kilidi ve bitiş paneli butonları.
/// Gerçek PlayerPrefs kayıtları (Yildiz_Seviye_1/2) test öncesi saklanır, sonra geri yazılır.
/// </summary>
public class IlerlemeTesti
{
    private const string OnEk = "Yildiz_Seviye_";
    // Yalnızca testin kullandığı sahte seviye numaraları
    private const int TestSeviyeA = 901;
    private const int TestSeviyeB = 902;

    private readonly Dictionary<string, int?> yedek = new Dictionary<string, int?>();
    private readonly List<GameObject> olusturulanlar = new List<GameObject>();

    [SetUp]
    public void Hazirla()
    {
        yedek.Clear();
        foreach (int s in new[] { 1, 2, TestSeviyeA, TestSeviyeB })
        {
            string k = OnEk + s;
            yedek[k] = PlayerPrefs.HasKey(k) ? PlayerPrefs.GetInt(k) : (int?)null;
            PlayerPrefs.DeleteKey(k);
        }
    }

    [TearDown]
    public void Temizle()
    {
        foreach (var go in olusturulanlar)
            if (go != null) Object.DestroyImmediate(go);
        olusturulanlar.Clear();

        // Mevcut kayıtları aynen geri yaz (silinmez)
        foreach (var kv in yedek)
        {
            if (kv.Value.HasValue) PlayerPrefs.SetInt(kv.Key, kv.Value.Value);
            else PlayerPrefs.DeleteKey(kv.Key);
        }
        PlayerPrefs.Save();
    }

    // ---------- Yıldız hesabı ----------

    [Test]
    public void Hesapla_SifirDogru_SifirYildiz()
    {
        Assert.AreEqual(0, YildizHesaplayici.Hesapla(0));
        Assert.AreEqual(0, YildizHesaplayici.Hesapla(-1));
        Assert.IsFalse(YildizHesaplayici.SeviyeGecildiMi(YildizHesaplayici.Hesapla(0)));
    }

    [Test]
    public void Hesapla_BirDogru_BirYildiz_SeviyeGecilir()
    {
        Assert.AreEqual(1, YildizHesaplayici.Hesapla(1));
        Assert.IsTrue(YildizHesaplayici.SeviyeGecildiMi(1));
    }

    [Test]
    public void Hesapla_Esikler()
    {
        Assert.AreEqual(2, YildizHesaplayici.Hesapla(2));
        Assert.AreEqual(2, YildizHesaplayici.Hesapla(4));
        Assert.AreEqual(3, YildizHesaplayici.Hesapla(5));
    }

    [Test]
    public void Hesapla_TumuDogru_UcYildiz()
    {
        Assert.AreEqual(3, YildizHesaplayici.Hesapla(10));
        Assert.AreEqual(3, YildizHesaplayici.Hesapla(60));
    }

    // ---------- Kayıt / kilit ----------

    [Test]
    public void SifirYildiz_KayitOlusturmaz_SonrakiKilitliKalir()
    {
        SeviyeIlerleme.KaydetYildiz(TestSeviyeA, YildizHesaplayici.Hesapla(0));
        Assert.IsFalse(PlayerPrefs.HasKey(OnEk + TestSeviyeA));
        Assert.IsFalse(SeviyeIlerleme.TamamlandiMi(TestSeviyeA));
        Assert.IsFalse(SeviyeIlerleme.SeviyeAcikMi(TestSeviyeB));
    }

    [Test]
    public void BirYildiz_SonrakiSeviyeyiAcar()
    {
        SeviyeIlerleme.KaydetYildiz(TestSeviyeA, YildizHesaplayici.Hesapla(1));
        Assert.IsTrue(SeviyeIlerleme.TamamlandiMi(TestSeviyeA));
        Assert.IsTrue(SeviyeIlerleme.SeviyeAcikMi(TestSeviyeB));
    }

    [Test]
    public void EnIyiKayitKorunur_SonrakiBasarisizOyunSilmez()
    {
        SeviyeIlerleme.KaydetYildiz(TestSeviyeA, 2);
        SeviyeIlerleme.KaydetYildiz(TestSeviyeA, YildizHesaplayici.Hesapla(0));
        Assert.AreEqual(2, SeviyeIlerleme.YildizOku(TestSeviyeA));
        Assert.IsTrue(SeviyeIlerleme.SeviyeAcikMi(TestSeviyeB));
    }

    [Test]
    public void Seviye1_HepAcik_GecersizSeviyeKapali()
    {
        Assert.IsTrue(SeviyeIlerleme.SeviyeAcikMi(1));
        Assert.IsFalse(SeviyeIlerleme.SeviyeAcikMi(0));
    }

    [Test]
    public void LevelEkrani_Seviye2_Seviye1TamamlanincaAcilir()
    {
        Assert.IsFalse(LevelEkraniKurucu.KartKilitliMi(1));
        Assert.IsTrue(LevelEkraniKurucu.KartKilitliMi(2), "Kayıt yokken Seviye 2 kilitli olmalı");

        SeviyeIlerleme.KaydetYildiz(1, YildizHesaplayici.Hesapla(1));
        Assert.IsFalse(LevelEkraniKurucu.KartKilitliMi(2), "Seviye 1 geçilince Seviye 2 açılmalı");

        for (int s = 3; s <= 10; s++)
            Assert.IsTrue(LevelEkraniKurucu.KartKilitliMi(s), "Seviye " + s + " placeholder kilitli kalmalı");
    }

    // ---------- Bitiş paneli (zaman aşımı yolu = OyunuBitir) ----------

    private Button ButonOlustur(string ad)
    {
        var go = new GameObject(ad, typeof(RectTransform), typeof(Image), typeof(Button));
        olusturulanlar.Add(go);
        return go.GetComponent<Button>();
    }

    private T YoneticiOlustur<T>(out Button tekrar, out Button sonraki) where T : MonoBehaviour
    {
        var go = new GameObject(typeof(T).Name);
        olusturulanlar.Add(go);
        T y = go.AddComponent<T>();
        var panel = new GameObject("BitisPaneli");
        olusturulanlar.Add(panel);
        panel.SetActive(false);
        tekrar = ButonOlustur("TekrarDene");
        sonraki = ButonOlustur("SonrakiLevel");
        typeof(T).GetField("bitisPaneli").SetValue(y, panel);
        typeof(T).GetField("tekrarDeneButonu").SetValue(y, tekrar);
        typeof(T).GetField("sonrakiLevelButonu").SetValue(y, sonraki);
        return y;
    }

    private static void BasarisizPaneliDogrula(Button tekrar, Button sonraki)
    {
        Assert.IsFalse(sonraki.gameObject.activeSelf, "0 doğruda Sonraki görünmemeli");
        Assert.IsTrue(tekrar.gameObject.activeSelf, "Tekrar görünmeli");
        Assert.Greater(tekrar.transform.localScale.x, 1f, "Tekrar öne çıkmalı");
    }

    private static void BasariliPaneliDogrula(Button tekrar, Button sonraki)
    {
        Assert.IsTrue(sonraki.gameObject.activeSelf, "Geçilen seviyede Sonraki görünmeli");
        Assert.IsTrue(sonraki.interactable);
        Assert.AreEqual(1f, tekrar.transform.localScale.x, 0.001f);
    }

    [Test]
    public void Sepet_ZamanAsimi_SifirDogru_SonrakiYok_KayitYok()
    {
        var y = YoneticiOlustur<SepetOyunYoneticisi>(out var tekrar, out var sonraki);
        y.OyunuBitir();

        BasarisizPaneliDogrula(tekrar, sonraki);
        Assert.IsFalse(PlayerPrefs.HasKey(OnEk + 1), "0 doğru Seviye 1'i tamamlanmış saymamalı");
        Assert.IsTrue(LevelEkraniKurucu.KartKilitliMi(2));
    }

    [Test]
    public void Sepet_BirDogru_SonrakiVar_Seviye2Acilir()
    {
        var y = YoneticiOlustur<SepetOyunYoneticisi>(out var tekrar, out var sonraki);
        var skor = y.gameObject.AddComponent<SkorYoneticisi>();
        skor.skor = 1;
        y.skorYoneticisi = skor;
        y.OyunuBitir();

        BasariliPaneliDogrula(tekrar, sonraki);
        Assert.AreEqual(1, SeviyeIlerleme.YildizOku(1));
        Assert.IsFalse(LevelEkraniKurucu.KartKilitliMi(2));
    }

    private static void HarfSecmeBitir(HarfSecmeYoneticisi y, int dogru)
    {
        const BindingFlags f = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(HarfSecmeYoneticisi).GetField("dogruSayisi", f).SetValue(y, dogru);
        typeof(HarfSecmeYoneticisi).GetMethod("OyunuBitir", f).Invoke(y, null);
    }

    [Test]
    public void HarfSecme_ZamanAsimi_SifirDogru_SonrakiYok_KayitYok()
    {
        var y = YoneticiOlustur<HarfSecmeYoneticisi>(out var tekrar, out var sonraki);
        HarfSecmeBitir(y, 0);

        BasarisizPaneliDogrula(tekrar, sonraki);
        Assert.IsFalse(PlayerPrefs.HasKey(OnEk + 2));
    }

    [Test]
    public void HarfSecme_TumuDogru_UcYildiz_SonrakiVar()
    {
        var y = YoneticiOlustur<HarfSecmeYoneticisi>(out var tekrar, out var sonraki);
        HarfSecmeBitir(y, 8);

        BasariliPaneliDogrula(tekrar, sonraki);
        Assert.AreEqual(3, SeviyeIlerleme.YildizOku(2));
    }
}
#endif
