using UnityEditor;
using UnityEngine;

/// <summary>
/// Assets/_Art/Ortak/Resources/Ogretici altındaki PNG'ler (el imleci) tek Sprite olarak içe aktarılır.
/// .meta dosyasını elle yazmak yerine ilk içe aktarmada ayarlar burada verilir.
/// </summary>
public class OgreticiDokuAyari : AssetPostprocessor
{
    const string Klasor = "Assets/_Art/Ortak/Resources/Ogretici/";

    public override uint GetVersion() { return 1; }

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Klasor)) return;

        TextureImporter ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.isReadable = false;
        ti.filterMode = FilterMode.Bilinear;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.spritePixelsPerUnit = 100f;
    }
}
