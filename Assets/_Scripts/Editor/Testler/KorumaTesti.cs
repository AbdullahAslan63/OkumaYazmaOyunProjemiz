#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Koruma testleri (gece çalışması): docs/gece/baseline.json ile mevcut proje durumunu karşılaştırır.
/// Sahne listesi, seviye kartı sayısı, oynanabilir seviye sayısı ve beklenmeyen yeni sahne varsa kırılır.
/// Bilinçli bir değişiklik yapıldıysa baseline'ı `python3 tools/gece/baseline.py` ile yeniden üret.
/// </summary>
public class KorumaTesti
{
    [Serializable]
    private class Baseline
    {
        public int kart_sayisi_ToplamSeviye;
        public int oynanabilir_seviye_sayisi;
        public string[] build_sahneleri;
        public string[] sahne_dosyalari;
    }

    private const string KurucuYol = "Assets/_Scripts/Ortak/LevelEkraniKurucu.cs";

    private static string ProjeKoku
    {
        get { return Path.GetFullPath(Path.Combine(Application.dataPath, "..")); }
    }

    private static Baseline Yukle()
    {
        string yol = Path.Combine(ProjeKoku, "docs/gece/baseline.json");
        Assert.IsTrue(File.Exists(yol), "baseline.json yok: " + yol);
        var b = JsonUtility.FromJson<Baseline>(File.ReadAllText(yol));
        Assert.IsNotNull(b, "baseline.json okunamadı");
        Assert.IsNotNull(b.build_sahneleri, "baseline.build_sahneleri yok");
        Assert.IsNotNull(b.sahne_dosyalari, "baseline.sahne_dosyalari yok");
        return b;
    }

    private static string[] BuildSahneleri()
    {
        return EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
    }

    /// <summary>LevelEkraniKurucu kaynağındaki `hedef = "Sahne";` atamaları = oynanabilir seviyeler.</summary>
    private static List<string> OynanabilirHedefler()
    {
        string kaynak = File.ReadAllText(Path.Combine(ProjeKoku, KurucuYol));
        return Regex.Matches(kaynak, "hedef\\s*=\\s*\"([^\"]+)\"\\s*;")
            .Cast<Match>().Select(m => m.Groups[1].Value).Distinct().ToList();
    }

    [Test]
    public void BuildSahneListesi_BaselineIleAyni()
    {
        var b = Yukle();
        CollectionAssert.AreEqual(b.build_sahneleri, BuildSahneleri(),
            "Build sahne listesi baseline'dan farklı (sıra dahil).");
    }

    [Test]
    public void ToplamSeviye_BaselineIleAyni()
    {
        var b = Yukle();
        FieldInfo alan = typeof(LevelEkraniKurucu).GetField("ToplamSeviye",
            BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(alan, "LevelEkraniKurucu.ToplamSeviye bulunamadı");
        Assert.AreEqual(b.kart_sayisi_ToplamSeviye, (int)alan.GetRawConstantValue(),
            "Seviye kartı sayısı (ToplamSeviye) değişti.");
    }

    [Test]
    public void OynanabilirSeviyeSayisi_BaselineIleAyni()
    {
        var b = Yukle();
        var hedefler = OynanabilirHedefler();
        Assert.AreEqual(b.oynanabilir_seviye_sayisi, hedefler.Count,
            "Oynanabilir seviye sayısı değişti: " + string.Join(", ", hedefler));

        // Her oynanabilir seviyenin sahnesi Build'de olmalı
        var build = BuildSahneleri().Select(Path.GetFileNameWithoutExtension).ToList();
        foreach (string h in hedefler)
            Assert.Contains(h, build, "Oynanabilir seviye sahnesi Build'de yok: " + h);
    }

    [Test]
    public void BaselineDisiYeniSahneYok()
    {
        var b = Yukle();
        var mevcut = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" })
            .Select(AssetDatabase.GUIDToAssetPath).ToList();
        var yeni = mevcut.Except(b.sahne_dosyalari).ToList();
        Assert.IsEmpty(yeni, "Baseline'da olmayan yeni sahne(ler): " + string.Join(", ", yeni));

        // Baseline'daki sahneler silinmiş/taşınmış olmamalı
        var kayip = b.sahne_dosyalari.Except(mevcut).ToList();
        Assert.IsEmpty(kayip, "Baseline'daki sahne(ler) kayıp: " + string.Join(", ", kayip));
    }

    [Test]
    public void BuildSahneleri_ProjedeVar()
    {
        foreach (string yol in BuildSahneleri())
            Assert.IsTrue(File.Exists(Path.Combine(ProjeKoku, yol)), "Build sahnesi dosyada yok: " + yol);
    }
}
#endif
