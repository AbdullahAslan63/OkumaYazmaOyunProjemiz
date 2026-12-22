using UnityEditor;
using UnityEngine;

/// <summary>
/// Assets/_Art/Gardirop/Resources/Gardirop altındaki katman ve simge PNG'leri tek Sprite olarak içe aktarılır.
/// Katmanlar 512×512 hizalı olduğu için merkez pivot korunur. .meta elle yazılmaz.
/// </summary>
public class GardiropDokuAyari : AssetPostprocessor
{
    const string Klasor = "Assets/_Art/Gardirop/Resources/Gardirop/";

    public override uint GetVersion() { return 1; }

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Klasor)) return;

        TextureImporter ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true;
        // Portreler küçültülerek çizilir: mipmap olmadan çizgiler titrer
        ti.mipmapEnabled = true;
        ti.isReadable = false;
        ti.filterMode = FilterMode.Trilinear;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.spritePixelsPerUnit = 100f;
        ti.maxTextureSize = 512;
    }
}
