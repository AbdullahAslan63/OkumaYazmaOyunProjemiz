#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>Ana menü: satır okları, portre şeridi, kaydet, raf ve oyun köşe karakteri (Play).</summary>
public class GardiropMenuTesti
{
    const string DefterAnahtari = "Gardirop_Defter";
    const string HayvanAnahtari = "Avatar_Hayvan";
    const string YedekDefter = "GardiropMenuTesti.defter";
    const string YedekHayvan = "GardiropMenuTesti.hayvan";

    [SetUp]
    public void Yedekle()
    {
        // Play'e geçişte domain yenilenebilir; yedek SessionState'te durur
        if (!EditorApplication.isPlaying)
        {
            SessionState.SetString(YedekDefter, PlayerPrefs.GetString(DefterAnahtari, ""));
            SessionState.SetInt(YedekHayvan, PlayerPrefs.GetInt(HayvanAnahtari, -1));
            PlayerPrefs.DeleteKey(DefterAnahtari);
            PlayerPrefs.DeleteKey(HayvanAnahtari);
        }
    }

    [UnityTearDown]
    public IEnumerator GeriYukle()
    {
        if (EditorApplication.isPlaying)
            yield return new ExitPlayMode();
        string defter = SessionState.GetString(YedekDefter, "");
        int hayvan = SessionState.GetInt(YedekHayvan, -1);
        if (defter == "") PlayerPrefs.DeleteKey(DefterAnahtari);
        else PlayerPrefs.SetString(DefterAnahtari, defter);
        if (hayvan < 0) PlayerPrefs.DeleteKey(HayvanAnahtari);
        else PlayerPrefs.SetInt(HayvanAnahtari, hayvan);
        PlayerPrefs.Save();
    }

    static int sendMessageUyarisi;

    static void UyariSay(string mesaj, string iz, LogType tur)
    {
        if (mesaj.StartsWith("SendMessage cannot be called"))
            sendMessageUyarisi++;
    }

    static GardiropDefteri Defter()
    {
        return GardiropDefteri.Oku(PlayerPrefs.GetString(DefterAnahtari, ""));
    }

    static Transform Bul(string ad)
    {
        Canvas tuval = Object.FindObjectsByType<AvatarSecimEkrani>().First().GetComponent<Canvas>();
        Transform t = tuval.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == ad);
        Assert.IsNotNull(t, ad + " bulunamadı");
        return t;
    }

    static void Bas(string ad, string alt = null)
    {
        Transform t = Bul(ad);
        if (alt != null)
        {
            t = t.Find(alt);
            Assert.IsNotNull(t, ad + "/" + alt + " bulunamadı");
        }
        Button b = t.GetComponent<Button>();
        Assert.IsTrue(b.isActiveAndEnabled && b.IsInteractable(), ad + " tıklanabilir değil");
        b.onClick.Invoke();
    }

    static string[] KarakterKatmanlari(Component gorunum)
    {
        return gorunum.GetComponentsInChildren<SpriteRenderer>()
            .Where(s => s.enabled && s.sprite != null).Select(s => s.sprite.name).ToArray();
    }

    [UnityTest]
    public IEnumerator Menu_GiydirKaydetVeRaftanGeriYukle()
    {
        // EnterPlayMode iç içe IEnumerator içinde işlenmez; burada kalmalı
        yield return new EnterPlayMode();
        sendMessageUyarisi = 0;
        Application.logMessageReceived += UyariSay;
        yield return SceneManager.LoadSceneAsync("AvatarOlusturmaEkrani");
        yield return null;
        yield return null;

        foreach (string ad in new[] { "Satir_Bas", "Satir_Gozluk", "Satir_Boyun", "Satir_Eldiven",
                     "Satir_Ust", "Satir_Alt", "Satir_Ayakkabi", "Satir_Elbise",
                     "Portre0", "Portre7", "KaydetButon", "RafButon", "OynaButon", "CikisButon" })
            Bul(ad);

        // Kedi (kız) elbise satırını görür, rakun (erkek) görmez
        Bas("Portre3");
        Assert.AreEqual(3, PlayerPrefs.GetInt(HayvanAnahtari));
        Assert.IsFalse(Bul("Satir_Elbise").gameObject.activeSelf);
        Bas("Portre0");
        Assert.IsTrue(Bul("Satir_Elbise").gameObject.activeSelf);

        AvatarGorunumu gorunum = Object.FindAnyObjectByType<AvatarGorunumu>();
        CollectionAssert.DoesNotContain(KarakterKatmanlari(gorunum), "yuvarlak");
        Bas("Satir_Gozluk", "Sonraki");
        Assert.AreEqual("yuvarlak", Defter().Guncel(0).gozluk);
        CollectionAssert.Contains(KarakterKatmanlari(gorunum), "yuvarlak");

        Bas("KaydetButon");
        Assert.IsNotNull(Defter().Kayit(0));
        Bas("Satir_Gozluk", "Sonraki");
        Assert.AreEqual("kare", Defter().Guncel(0).gozluk);

        Bas("RafButon");
        Assert.IsTrue(Bul("KayitRafi").gameObject.activeSelf);
        Bas("Yer0");
        Assert.IsFalse(Bul("KayitRafi").gameObject.activeSelf);
        Assert.AreEqual("yuvarlak", Defter().Guncel(0).gozluk);
        CollectionAssert.Contains(KarakterKatmanlari(gorunum), "yuvarlak");

        Application.logMessageReceived -= UyariSay;
        Assert.AreEqual(0, sendMessageUyarisi, "OnValidate/Awake içinde nesne kurma uyarısı");
    }

    [UnityTest]
    public IEnumerator ParcaSecici_ResimdenAcilir_Giydirir_VeSatirKalkincaKapanir()
    {
        yield return new EnterPlayMode();
        yield return SceneManager.LoadSceneAsync("AvatarOlusturmaEkrani");
        yield return null;
        yield return null;

        Bas("Portre0");
        Bas("Satir_Elbise", "Kutu");
        ParcaSecici secici = Bul("ParcaSecici").GetComponent<ParcaSecici>();
        Assert.IsTrue(secici.AcikMi);
        Assert.IsTrue(Bul("Parca0").Find("Yok").gameObject.activeSelf, "ilk hücre: yok");
        Bas("Parca1");
        Assert.AreEqual("lale", Defter().Guncel(0).elbise);
        Assert.IsTrue(secici.AcikMi, "çocuk denemeye devam edebilsin");
        Assert.IsFalse(Bul("Parca3").gameObject.activeSelf, "boş hücre görünmez");
        Bas("Parca0");
        Assert.AreEqual("", Defter().Guncel(0).elbise);

        // Erkek karakterde elbise satırı yok: seçici de açık kalmaz
        Bas("Portre3");
        Assert.IsFalse(secici.AcikMi);

        Bas("Satir_Ust", "Kutu");
        Bas("Parca4");
        Assert.AreEqual(Gardirop.Katalog(Yuva.Ust)[4], Defter().Guncel(3).ust);
        Bas("SeciciKapat");
        Assert.IsFalse(secici.AcikMi);

        // Raf açılırken seçici kapanır: Geri tuşu tek pencere görür
        Bas("Satir_Bas", "Kutu");
        Bas("RafButon");
        Assert.IsFalse(secici.AcikMi);
    }

    [UnityTest]
    public IEnumerator SeciciAcikken_AyarlarUstteKalir()
    {
        yield return new EnterPlayMode();
        yield return SceneManager.LoadSceneAsync("AvatarOlusturmaEkrani");
        yield return null;
        yield return null;

        Bas("Satir_Bas", "Kutu");
        Bas(AyarlarMenusu.ButonAdi);
        yield return null;

        var olay = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current)
        {
            position = Bul(AyarlarMenusu.MuzikButonAdi).position
        };
        var degen = new List<UnityEngine.EventSystems.RaycastResult>();
        UnityEngine.EventSystems.EventSystem.current.RaycastAll(olay, degen);
        Assert.IsNotEmpty(degen);
        Assert.AreEqual(AyarlarMenusu.MuzikButonAdi, degen[0].gameObject.GetComponentInParent<Button>().name);
    }

    [UnityTest]
    public IEnumerator OyunKosesi_SeciliKarakteriAyniKiyafetleGosterir()
    {
        var defter = new GardiropDefteri();
        Gardirop.Giy(5, defter.Guncel(5), Yuva.Gozluk, "bal");
        PlayerPrefs.SetString(DefterAnahtari, defter.Yaz());
        PlayerPrefs.SetInt(HayvanAnahtari, 5);

        yield return new EnterPlayMode();
        yield return SceneManager.LoadSceneAsync("SepetOyunu");
        yield return null;
        yield return null;

        OyunKarakteri kose = Object.FindAnyObjectByType<OyunKarakteri>();
        Assert.IsNotNull(kose, "köşe karakteri");
        string[] katmanlar = KarakterKatmanlari(kose);
        foreach (string parca in new[] { "temel", "kaftan", "keten", "fes", "bal", "normal" })
            CollectionAssert.Contains(katmanlar, parca);
    }

    [UnityTest]
    public IEnumerator SeviyeEkrani_ProfildeKiyafetliKafa()
    {
        var defter = new GardiropDefteri();
        Gardirop.Giy(5, defter.Guncel(5), Yuva.Gozluk, "bal");
        PlayerPrefs.SetString(DefterAnahtari, defter.Yaz());
        PlayerPrefs.SetInt(HayvanAnahtari, 5);

        yield return new EnterPlayMode();
        yield return SceneManager.LoadSceneAsync("LevelEkranı");
        yield return null;
        yield return null;

        GameObject ikon = GameObject.Find("ProfilIkon");
        Assert.IsNotNull(ikon, "ProfilIkon");
        string[] katmanlar = ikon.GetComponentsInChildren<Image>()
            .Where(i => i.enabled && i.sprite != null).Select(i => i.sprite.name).ToArray();
        foreach (string parca in new[] { "temel", "fes", "bal", "normal" })
            CollectionAssert.Contains(katmanlar, parca);
    }
}
#endif
