#if UNITY_EDITOR
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Oyunun TEK TMP fontu: Nunito Bold (OFL, yuvarlak hatlı, Türkçe tam).
/// Çıktı: Assets/Resources/Fonts/OyunFontu.asset (SoruFontu ile aynı klasör).
/// Menü: Oyun > Oyun Fontunu Olustur (TMP). Batchmode: -executeMethod TmpOyunFontuKurulum.FontuOlustur
/// </summary>
public static class TmpOyunFontuKurulum
{
    public const string KaynakFont = "Assets/_Art/Fonts/Nunito-Bold.ttf";
    public const string CiktiKlasor = "Assets/Resources/Fonts";
    public const string CiktiAsset = "Assets/Resources/Fonts/OyunFontu.asset";

    private static string KarakterSeti()
    {
        var sb = new StringBuilder();
        for (char c = (char)32; c <= 126; c++) sb.Append(c);
        sb.Append("ÇçĞğİıÖöŞşÜüÂâÎîÛû«»‘’“”–—…•×÷°");
        return sb.ToString();
    }

    [MenuItem("Oyun/Oyun Fontunu Olustur (TMP)")]
    public static void FontuOlustur()
    {
        if (!AssetDatabase.IsValidFolder(CiktiKlasor))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
            AssetDatabase.CreateFolder("Assets/Resources", "Fonts");
        }
        if (File.Exists(CiktiAsset)) AssetDatabase.DeleteAsset(CiktiAsset);

        Font kaynak = AssetDatabase.LoadAssetAtPath<Font>(KaynakFont);
        if (kaynak == null) { Debug.LogError("Nunito-Bold.ttf bulunamadı: " + KaynakFont); return; }

        TMP_FontAsset fa = TMP_FontAsset.CreateFontAsset(kaynak, 90, 9,
            UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic);
        if (fa == null) { Debug.LogError("TMP_FontAsset oluşturulamadı."); return; }
        fa.name = "OyunFontu";
        fa.TryAddCharacters(KarakterSeti(), out string eksik);
        if (!string.IsNullOrEmpty(eksik)) Debug.LogWarning("Fonta eklenemeyen karakterler: " + eksik);

        AssetDatabase.CreateAsset(fa, CiktiAsset);
        fa.material.name = "OyunFontu Material";
        AssetDatabase.AddObjectToAsset(fa.material, fa);
        for (int i = 0; i < fa.atlasTextures.Length; i++)
        {
            fa.atlasTextures[i].name = "OyunFontu Atlas " + i;
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[i], fa);
        }
        EditorUtility.SetDirty(fa);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("OYUNFONTU_HAZIR " + CiktiAsset + " glif=" + fa.characterTable.Count);
    }
}
#endif
