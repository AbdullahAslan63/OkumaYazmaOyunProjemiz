#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// Sahne açmadan çalışan oyun mantığı testleri: Level 2 seçenek üretimi, balon havuzu kenar durumları,
/// soru seçici, yıldız sınırları; ayrıca sahne bütünlüğü (eksik script, çift dinleyici / EventSystem).
/// </summary>
public class OyunMantigiTesti
{
    private const BindingFlags Ozel = BindingFlags.NonPublic | BindingFlags.Instance;
    private readonly List<Object> olusturulanlar = new List<Object>();

    [TearDown]
    public void Temizle()
    {
        foreach (var o in olusturulanlar)
            if (o != null) Object.DestroyImmediate(o);
        olusturulanlar.Clear();
    }

    private Sprite SahteSprite(string ad)
    {
        Texture2D t = new Texture2D(4, 4);
        olusturulanlar.Add(t);
        Sprite s = Sprite.Create(t, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
        s.name = ad;
        olusturulanlar.Add(s);
        return s;
    }

    private HarfObjeVerisi Harf(char h, int objeSayisi)
    {
        HarfObjeVerisi v = ScriptableObject.CreateInstance<HarfObjeVerisi>();
        olusturulanlar.Add(v);
        v.harf = h;
        v.dogruObjeler = new Sprite[objeSayisi];
        for (int i = 0; i < objeSayisi; i++)
            v.dogruObjeler[i] = SahteSprite(h + "_" + i);
        return v;
    }

    // Edit modunda Awake çalışmaz: sahne kurucu tetiklenmez
    private HarfSecmeYoneticisi Yonetici(HarfObjeVerisi[] harfler, HarfObjeVerisi aktif)
    {
        GameObject go = new GameObject("Yonetici");
        olusturulanlar.Add(go);
        HarfSecmeYoneticisi y = go.AddComponent<HarfSecmeYoneticisi>();
        y.soruSecici = go.AddComponent<SoruSecici>();
        y.soruSecici.tumHarfler = harfler;
        typeof(HarfSecmeYoneticisi).GetField("aktifHarf", Ozel).SetValue(y, aktif);
        return y;
    }

    // SecenekVerisi özel struct: alanları yansıma ile okunur
    private static List<char> SecenekHarfleri(HarfSecmeYoneticisi y)
    {
        IList liste = (IList)typeof(HarfSecmeYoneticisi).GetMethod("SecenekListesiOlustur", Ozel).Invoke(y, null);
        var harfler = new List<char>();
        foreach (object s in liste)
        {
            harfler.Add((char)s.GetType().GetField("harf").GetValue(s));
            Assert.IsNotNull(s.GetType().GetField("resim").GetValue(s), "Seçenek resmi boş olmamalı");
        }
        return harfler;
    }

    [Test]
    public void SecenekListesi_BirDogru_UcFarkliCeldirici()
    {
        HarfObjeVerisi[] harfler = { Harf('A', 3), Harf('E', 2), Harf('I', 1), Harf('O', 2), Harf('U', 1), Harf('Ü', 2) };
        HarfSecmeYoneticisi y = Yonetici(harfler, harfler[0]);
        for (int deneme = 0; deneme < 50; deneme++)
        {
            List<char> s = SecenekHarfleri(y);
            Assert.AreEqual(4, s.Count);
            Assert.AreEqual('A', s[0], "İlk seçenek doğru harf (karıştırma sonra yapılır)");
            Assert.AreEqual(4, new HashSet<char>(s).Count, "Çeldiriciler birbirinden ve doğrudan farklı");
        }
    }

    [Test]
    public void SecenekListesi_CeldiriciYetersiz_KisaListe_IstisnaYok()
    {
        HarfObjeVerisi[] harfler = { Harf('A', 1), Harf('E', 1), Harf('I', 0) };
        HarfSecmeYoneticisi y = Yonetici(harfler, harfler[0]);
        List<char> s = SecenekHarfleri(y);
        Assert.AreEqual(new List<char> { 'A', 'E' }, s, "Objesiz harf çeldirici olmaz");
    }

    [Test]
    public void SecenekListesi_AktifHarfinObjesiYok_BosListe()
    {
        HarfObjeVerisi bos = Harf('A', 0);
        HarfSecmeYoneticisi y = Yonetici(new[] { bos, Harf('E', 1) }, bos);
        LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("dogruObjeler listesi boş"));
        Assert.AreEqual(0, SecenekHarfleri(y).Count);
    }

    [Test]
    public void BalonHavuzu_KucukVeKirliHavuz_NullYok_HavuzdanGelir()
    {
        HarfSecmeYoneticisi y = Yonetici(new HarfObjeVerisi[0], null);
        Sprite a = SahteSprite("a");
        Sprite b = SahteSprite("b");
        y.balonGorselleri = new[] { a, null, a, b };
        MethodInfo m = typeof(HarfSecmeYoneticisi).GetMethod("RastgeleBalonlar", Ozel);
        List<Sprite> secim = (List<Sprite>)m.Invoke(y, new object[] { 4 });
        Assert.AreEqual(4, secim.Count, "Havuz küçükse tekrar ederek doldurur");
        foreach (Sprite s in secim)
            Assert.IsTrue(s == a || s == b, "Yalnızca havuzdaki dolu balonlar");
        CollectionAssert.Contains(secim, a);
        CollectionAssert.Contains(secim, b);
    }

    [Test]
    public void BalonHavuzu_Bos_VarsayilanBalonlariYukler()
    {
        HarfSecmeYoneticisi y = Yonetici(new HarfObjeVerisi[0], null);
        MethodInfo m = typeof(HarfSecmeYoneticisi).GetMethod("RastgeleBalonlar", Ozel);
        List<Sprite> secim = (List<Sprite>)m.Invoke(y, new object[] { 4 });
        Assert.AreEqual(4, new HashSet<Sprite>(secim).Count, "8 varsayılan balondan 4 farklı");
        Assert.GreaterOrEqual(y.balonGorselleri.Length, 4);
    }

    [Test]
    public void SoruSecici_ArdisikAyniHarfVermez()
    {
        GameObject go = new GameObject("Secici");
        olusturulanlar.Add(go);
        SoruSecici s = go.AddComponent<SoruSecici>();
        s.tumHarfler = new[] { Harf('A', 1), Harf('E', 1), Harf('I', 1) };
        HarfObjeVerisi onceki = null;
        for (int i = 0; i < 200; i++)
        {
            HarfObjeVerisi h = s.YeniHarfSec();
            Assert.IsNotNull(h);
            Assert.AreNotSame(onceki, h, "Aynı harf art arda gelmemeli");
            onceki = h;
        }
    }

    [Test]
    public void SoruSecici_BosListe_NullVeUyari_TekKart_HepOdur()
    {
        GameObject go = new GameObject("Secici");
        olusturulanlar.Add(go);
        SoruSecici s = go.AddComponent<SoruSecici>();
        s.tumHarfler = new HarfObjeVerisi[0];
        LogAssert.Expect(LogType.Warning, "SoruSecici: tumHarfler boş.");
        Assert.IsNull(s.YeniHarfSec());

        HarfObjeVerisi tek = Harf('A', 1);
        s.tumHarfler = new[] { tek };
        Assert.AreSame(tek, s.YeniHarfSec());
        Assert.AreSame(tek, s.YeniHarfSec());
    }

    [Test]
    public void Yildiz_SinirDegerleri()
    {
        Assert.AreEqual(2, YildizHesaplayici.Hesapla(3));
        Assert.AreEqual(3, YildizHesaplayici.Hesapla(6));
        Assert.AreEqual(3, YildizHesaplayici.Hesapla(99));
        Assert.IsFalse(YildizHesaplayici.SeviyeGecildiMi(0));
        Assert.IsTrue(YildizHesaplayici.SeviyeGecildiMi(1));
    }

    // ---------- Sahne bütünlüğü ----------

    private static IEnumerable<string> SahneYollari()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" }))
            yield return AssetDatabase.GUIDToAssetPath(guid);
    }

    [Test]
    public void Sahneler_EksikScriptYok_EnFazlaBirDinleyiciVeEventSystem()
    {
        var hatalar = new List<string>();
        int sahneSayisi = 0;
        foreach (string yol in SahneYollari())
        {
            Scene sahne = EditorSceneManager.OpenScene(yol, OpenSceneMode.Additive);
            try
            {
                sahneSayisi++;
                int dinleyici = 0, eventSystem = 0;
                foreach (GameObject kok in sahne.GetRootGameObjects())
                {
                    foreach (Transform t in kok.GetComponentsInChildren<Transform>(true))
                    {
                        int eksik = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                        if (eksik > 0)
                            hatalar.Add(yol + " :: " + t.name + " eksik script: " + eksik);
                    }
                    dinleyici += kok.GetComponentsInChildren<AudioListener>(true).Length;
                    eventSystem += kok.GetComponentsInChildren<EventSystem>(true).Length;
                }
                if (dinleyici > 1) hatalar.Add(yol + " :: " + dinleyici + " AudioListener");
                if (eventSystem > 1) hatalar.Add(yol + " :: " + eventSystem + " EventSystem");
            }
            finally
            {
                EditorSceneManager.CloseScene(sahne, true);
            }
        }
        Assert.Greater(sahneSayisi, 0, "Hiç sahne taranmadı.");
        Assert.IsEmpty(hatalar, string.Join("\n", hatalar));
    }
}
#endif
