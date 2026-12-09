using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Resources/GorselKatalogu.asset'i, runtime kodun dosya yoluyla yüklediği görsel klasörlerinden doldurur.
/// Her build öncesi otomatik çalışır; böylece katalog eskimez.
/// </summary>
public class GorselKataloguGuncelleyici : IPreprocessBuildWithReport
{
    const string KatalogYolu = "Assets/Resources/" + GorselKatalogu.ResourcesAdi + ".asset";

    // Runtime kodun yol ile yüklediği klasörler ve dosyalar
    static readonly string[] Klasorler =
    {
        "Assets/_Art/Avatar",
        "Assets/_Art/Bolum1",
        "Assets/_Art/Bolum2",
        "Assets/_Art/Leveller",
    };
    static readonly string[] TekDosyalar =
    {
        "Assets/volume-on.png",
        "Assets/volume-off.png",
    };

    public int callbackOrder { get { return 0; } }

    public void OnPreprocessBuild(BuildReport report)
    {
        Guncelle();
    }

    [MenuItem("Oyun/Görsel Kataloğunu Güncelle")]
    public static void Guncelle()
    {
        GorselKatalogu katalog = AssetDatabase.LoadAssetAtPath<GorselKatalogu>(KatalogYolu);
        if (katalog == null)
        {
            katalog = ScriptableObject.CreateInstance<GorselKatalogu>();
            AssetDatabase.CreateAsset(katalog, KatalogYolu);
        }

        SortedSet<string> yollar = new SortedSet<string>(System.StringComparer.Ordinal);
        string[] guidler = AssetDatabase.FindAssets("t:Texture2D", Klasorler);
        for (int i = 0; i < guidler.Length; i++)
            yollar.Add(AssetDatabase.GUIDToAssetPath(guidler[i]));
        for (int i = 0; i < TekDosyalar.Length; i++)
            yollar.Add(TekDosyalar[i]);

        katalog.kayitlar.Clear();
        foreach (string yol in yollar)
        {
            Sprite[] spritelar = GorselKatalogu.SpritelariBul(yol);
            Texture2D doku = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
            if (spritelar == null && doku == null)
                continue;

            katalog.kayitlar.Add(new GorselKatalogu.Kayit
            {
                yol = GorselKatalogu.YoluNormallestir(yol),
                spritelar = spritelar ?? new Sprite[0],
                doku = doku
            });
        }

        EditorUtility.SetDirty(katalog);
        AssetDatabase.SaveAssets();
        Debug.Log("GorselKatalogu: " + katalog.kayitlar.Count + " görsel kaydedildi.");
    }
}
