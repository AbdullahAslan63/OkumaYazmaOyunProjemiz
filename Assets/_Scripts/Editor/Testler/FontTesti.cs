#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// T3: tek font ailesi (OyunFontu) ve okunabilirlik kuralları.
/// Sahne/prefab taraması serileştirilmiş TMP metinlerine bakar; kodla kurulan metinler için
/// kaynak taraması (eski font adı yok) ve TMP varsayılan fontu kontrol edilir.
/// </summary>
public class FontTesti
{
    private const string FontYolu = "Assets/Resources/Fonts/OyunFontu.asset";
    private const string TurkceHarfler = "ıİşŞğĞçÇöÖüÜ";
    private const float MinPunto = 24f;       // serileştirilmiş sabit punto alt sınırı
    private const float MinOtomatikPunto = 18f; // otomatik boyutta en küçük punto alt sınırı
    private const float MaksHarfAraligi = 10f;
    private const float MinKontrast = 4.5f;

    private static TMP_FontAsset OyunFontuAsset()
    {
        var f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontYolu);
        Assert.IsNotNull(f, "OyunFontu asset'i yok: " + FontYolu);
        return f;
    }

    // ---------- Font / Türkçe glif ----------

    [Test]
    public void OyunFontu_TurkceGliflerVar()
    {
        TMP_FontAsset font = OyunFontuAsset();
        // Paylaşılan dinamik asset'in editördeki atlas durumu (önceki Play/testlerden kalan dolu alan) sonucu
        // etkilemesin ve asset değişmesin diye aynı kaynak fontla geçici bir kopya oluşturulur.
        TMP_FontAsset kopya = TMP_FontAsset.CreateFontAsset(font.sourceFontFile, (int)font.faceInfo.pointSize,
            font.atlasPadding, font.atlasRenderMode, 1024, 1024, AtlasPopulationMode.Dynamic, true);
        try
        {
            Assert.IsNotNull(kopya, "Kaynak fontla geçici font asset'i oluşturulamadı");
            kopya.TryAddCharacters(TurkceHarfler, out string eksik);
            Assert.IsTrue(string.IsNullOrEmpty(eksik), "OyunFontu kaynak fontunda eksik Türkçe glifler: " + eksik);
        }
        finally
        {
            if (kopya != null)
            {
                if (kopya.material != null) Object.DestroyImmediate(kopya.material);
                foreach (Texture2D t in kopya.atlasTextures) if (t != null) Object.DestroyImmediate(t);
                Object.DestroyImmediate(kopya);
            }
        }
        foreach (char c in TurkceHarfler)
            Assert.IsTrue(font.sourceFontFile != null && font.sourceFontFile.HasCharacter(c), "Kaynak fontta glif yok: " + c);
    }

    [Test]
    public void OyunFontu_ResourcesUzerindenYuklenir_VeAyniAssettir()
    {
        Assert.AreSame(OyunFontuAsset(), OyunFontu.Al());
    }

    [Test]
    public void TmpVarsayilanFontu_OyunFontudur()
    {
        Assert.AreSame(OyunFontuAsset(), TMP_Settings.defaultFontAsset,
            "TMP Settings varsayılan fontu OyunFontu olmalı (fontu atanmamış metinler buna düşer).");
    }

    [Test]
    public void OyunFontu_ItalikVeDarDegil()
    {
        TMP_FontAsset font = OyunFontuAsset();
        string ad = font.sourceFontFile != null ? font.sourceFontFile.name : "";
        StringAssert.DoesNotContain("Italic", ad);
        StringAssert.DoesNotContain("Condensed", ad);
        StringAssert.DoesNotContain("Narrow", ad);
    }

    // ---------- Sahne ve prefab taraması ----------

    private static IEnumerable<string> SahneYollari()
    {
        // _Recovery (Unity otomatik yedek) ve şablon sahneleri oyun metni içermez; oyun sahneleri taranır.
        foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" }))
            yield return AssetDatabase.GUIDToAssetPath(guid);
    }

    private static void MetinleriDenetle(GameObject kok, string kaynak, List<string> hatalar)
    {
        TMP_FontAsset beklenen = OyunFontuAsset();
        foreach (TMP_Text t in kok.GetComponentsInChildren<TMP_Text>(true))
        {
            string ad = kaynak + " :: " + t.name;
            if (t.font != beklenen)
                hatalar.Add(ad + " yanlış font: " + (t.font != null ? t.font.name : "null"));
            if ((t.fontStyle & FontStyles.Italic) != 0)
                hatalar.Add(ad + " italik");
            if (t.enableAutoSizing)
            {
                if (t.fontSizeMin < MinOtomatikPunto) hatalar.Add(ad + " otomatik punto alt sınırı " + t.fontSizeMin);
            }
            else if (t.fontSize < MinPunto)
            {
                hatalar.Add(ad + " punto çok küçük: " + t.fontSize);
            }
            if (t.characterSpacing < 0f || t.characterSpacing > MaksHarfAraligi)
                hatalar.Add(ad + " harf aralığı sınır dışı: " + t.characterSpacing);
        }
    }

    [Test]
    public void Sahnelerdeki_TumTmpMetinleri_OyunFontudur()
    {
        var hatalar = new List<string>();
        int sahneSayisi = 0;
        foreach (string yol in SahneYollari())
        {
            Scene sahne = EditorSceneManager.OpenScene(yol, OpenSceneMode.Additive);
            try
            {
                sahneSayisi++;
                foreach (GameObject kok in sahne.GetRootGameObjects())
                    MetinleriDenetle(kok, yol, hatalar);
            }
            finally
            {
                EditorSceneManager.CloseScene(sahne, true);
            }
        }
        Assert.Greater(sahneSayisi, 0, "Hiç sahne taranmadı.");
        Assert.IsEmpty(hatalar, string.Join("\n", hatalar));
    }

    [Test]
    public void Prefablardaki_TumTmpMetinleri_OyunFontudur()
    {
        var hatalar = new List<string>();
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string yol = AssetDatabase.GUIDToAssetPath(guid);
            if (yol.StartsWith("Assets/TextMesh Pro/")) continue; // paket örnekleri
            GameObject kok = PrefabUtility.LoadPrefabContents(yol);
            try { MetinleriDenetle(kok, yol, hatalar); }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
        }
        Assert.IsEmpty(hatalar, string.Join("\n", hatalar));
    }

    // ---------- Kodla kurulan metinler ----------

    [Test]
    public void Scriptlerde_EskiFontAdiVeItalikYok()
    {
        string[] yasak =
        {
            "LiberationSans", "Fonts/SoruFontu", "SoruFontu.asset", "TMP_Settings.defaultFontAsset", "FontStyles.Italic",
        };
        var hatalar = new List<string>();
        foreach (string dosya in Directory.GetFiles("Assets/_Scripts", "*.cs", SearchOption.AllDirectories))
        {
            string norm = dosya.Replace('\\', '/');
            if (norm.Contains("/Editor/")) continue; // editör araçları (eski font üretici menüleri) hariç
            string kaynak = File.ReadAllText(dosya);
            foreach (string y in yasak)
                if (kaynak.Contains(y)) hatalar.Add(norm + " içinde: " + y);
            // Dış çizgi yalnızca OyunFontu.Kontur ile: doğrudan outlineWidth atamasında OUTLINE_ON açılmaz, çizgi görünmez
            if (!norm.EndsWith("/Ortak/OyunFontu.cs") && System.Text.RegularExpressions.Regex.IsMatch(kaynak, @"\.outlineWidth\s*="))
                hatalar.Add(norm + " doğrudan outlineWidth atıyor; OyunFontu.Kontur kullan");
        }
        Assert.IsEmpty(hatalar, string.Join("\n", hatalar));
    }

    // ---------- Kontrast (WCAG) ----------

    private static float Parlaklik(Color c)
    {
        float Dogrusal(float v) => v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
        return 0.2126f * Dogrusal(c.r) + 0.7152f * Dogrusal(c.g) + 0.0722f * Dogrusal(c.b);
    }

    private static float Kontrast(Color a, Color b)
    {
        float la = Parlaklik(a), lb = Parlaklik(b);
        return (Mathf.Max(la, lb) + 0.05f) / (Mathf.Min(la, lb) + 0.05f);
    }

    private static Color RenkAl(System.Type tip, string ad)
    {
        FieldInfo f = tip.GetField(ad, BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(f, tip.Name + "." + ad + " bulunamadı");
        return (Color)f.GetValue(null);
    }

    [Test]
    public void Kontrast_Hesabi_BilinenDegerler()
    {
        Assert.AreEqual(21f, Kontrast(Color.black, Color.white), 0.01f);
        Assert.AreEqual(1f, Kontrast(Color.white, Color.white), 0.001f);
    }

    [Test]
    public void SeviyeEkrani_YaziKontrasti_En45()
    {
        var t = typeof(LevelEkraniKurucu);
        Assert.GreaterOrEqual(Kontrast(Color.white, RenkAl(t, "BannerMor")), MinKontrast, "banner yazısı / banner");
    }

    [Test]
    public void AvatarMenusu_ButonYaziKontrasti_En45()
    {
        var t = typeof(AvatarSahneKurucu);
        Color yazi = RenkAl(t, "YaziKahve");
        Assert.GreaterOrEqual(Kontrast(yazi, RenkAl(t, "SariOyna")), MinKontrast, "BAŞLA");
        Assert.GreaterOrEqual(Kontrast(yazi, RenkAl(t, "KremCikis")), MinKontrast, "Çıkış");
    }
}
#endif
