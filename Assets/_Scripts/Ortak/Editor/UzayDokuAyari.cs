using UnityEditor;
using UnityEngine;

/// <summary>
/// Assets/_Art/Leveller/Uzay altındaki üretilmiş görseller yumuşak gradyan içerir; blok sıkıştırma (DXT/ASTC)
/// güneş parıltısında kare kare bantlanma yapar. Bu klasörde sıkıştırma kapatılır (küçük dosyalar, ~3 MB).
/// </summary>
public class UzayDokuAyari : AssetPostprocessor
{
    public override uint GetVersion() { return 1; }

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(UzaySpriteUretici.UzayKlasoru)) return;
        TextureImporter ti = (TextureImporter)assetImporter;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
    }
}
