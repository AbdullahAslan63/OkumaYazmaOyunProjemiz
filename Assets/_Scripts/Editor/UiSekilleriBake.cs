using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Kodla çizilen kart/buton şekillerini (UiSekilleri + ev ikonu) PNG asset'e yazar, böylece sahneye
/// kaydedilen UI gerçek sprite'lara başvurur. Ayrıca HarfSecme bitiş kartını sahnede kurar. [ARC-1]
/// </summary>
public static class UiSekilleriBake
{
    public const string Klasor = "Assets/_Art/Ortak/Resources/UI/Sekiller/";

    [MenuItem("Oyun/UI Sekillerini PNG Olarak Yaz")]
    public static void PngleriYaz()
    {
        Directory.CreateDirectory(Klasor);
        string[] adlar =
        {
            UiSekilleri.YuvarlakDortgenAdi, UiSekilleri.DaireAdi, UiSekilleri.IsinlarAdi, UiSekilleri.DuzBeyazAdi
        };
        foreach (string ad in adlar)
            Yaz(ad, UiSekilleri.BakeIcinDoku(ad));
        Yaz(SonucButonSatiri.EvIkonuAdi, SonucButonSatiri.EvCiz(true).texture);
        Yaz(YumusakPariltiYardimcisi.ElipsAdi, YumusakPariltiYardimcisi.ElipsBakeDokusu());
        AssetDatabase.Refresh();
    }

    static void Yaz(string ad, Texture2D tex)
    {
        if (tex == null) return;
        string yol = Klasor + ad + ".png";
        File.WriteAllBytes(yol, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceUpdate);
    }

    [MenuItem("Oyun/Bitis Kartini Sahnede Kur (HarfSecme)")]
    public static void HarfSecmeKartiniKur()
    {
        HarfSecmeYoneticisi y = Object.FindAnyObjectByType<HarfSecmeYoneticisi>(FindObjectsInactive.Include);
        if (y == null || Application.isPlaying)
        {
            Debug.LogWarning("UiSekilleriBake: HarfSecmeOyunu sahnesini Edit modda açın.");
            return;
        }

        // Kurucu sahnede durmaz (yönetici Awake'te ekler); geçici eklenip kaldırılır
        HarfSecmeSahneKurucu kurucu = y.GetComponent<HarfSecmeSahneKurucu>();
        bool gecici = kurucu == null;
        if (gecici) kurucu = y.gameObject.AddComponent<HarfSecmeSahneKurucu>();
        GameObject panel;
        try
        {
            kurucu.yonetici = y;
            panel = kurucu.BitisKartiniSahnedeKur();
        }
        finally
        {
            if (gecici) Object.DestroyImmediate(kurucu);
        }

        if (panel == null)
        {
            Debug.LogWarning("UiSekilleriBake: BitisPaneli bulunamadı.");
            return;
        }

        EditorUtility.SetDirty(y);
        EditorUtility.SetDirty(panel);
        EditorSceneManager.MarkSceneDirty(y.gameObject.scene);
    }
}

public static class SepetKartiBake
{
    [MenuItem("Oyun/Bitis Kartini Sahnede Kur (Sepet)")]
    public static void SepetKartiniKur()
    {
        SepetDemoKurucu kurucu = Object.FindAnyObjectByType<SepetDemoKurucu>(FindObjectsInactive.Include);
        if (kurucu == null || Application.isPlaying)
        {
            Debug.LogWarning("SepetKartiBake: SepetOyunu sahnesini Edit modda açın.");
            return;
        }

        GameObject panel = kurucu.BitisKartiniSahnedeKur();
        EditorUtility.SetDirty(panel);
        EditorSceneManager.MarkSceneDirty(kurucu.gameObject.scene);
    }
}

/// <summary>Sekiller klasöründeki PNG'ler: tek Sprite, mipmap yok, sıkıştırmasız; yuvarlak dörtgen 9 dilimli.</summary>
public class UiSekilleriDokuAyari : AssetPostprocessor
{
    public override uint GetVersion() { return 1; }

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(UiSekilleriBake.Klasor)) return;

        TextureImporter ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.isReadable = false;
        ti.filterMode = FilterMode.Bilinear;
        ti.wrapMode = TextureWrapMode.Clamp;
        // Elips dünya sprite'ı olarak da kullanılır: kodla çizilen hali 1 birim (128 ppu)
        string ad = Path.GetFileNameWithoutExtension(assetPath);
        ti.spritePixelsPerUnit = ad == YumusakPariltiYardimcisi.ElipsAdi ? 128f : 100f;
        ti.textureCompression = TextureImporterCompression.Uncompressed;

        TextureImporterSettings ayar = new TextureImporterSettings();
        ti.ReadTextureSettings(ayar);
        ayar.spriteMeshType = SpriteMeshType.FullRect;
        ayar.spriteAlignment = (int)SpriteAlignment.Center;
        ti.SetTextureSettings(ayar);

        float kenar = ad == UiSekilleri.YuvarlakDortgenAdi
            ? UiSekilleri.KoseYaricapi
            : 0f;
        ti.spriteBorder = new Vector4(kenar, kenar, kenar, kenar);
    }
}
