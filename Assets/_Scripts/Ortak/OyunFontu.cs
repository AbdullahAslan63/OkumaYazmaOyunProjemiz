using TMPro;
using UnityEngine;

/// <summary>
/// Oyunun TEK TMP fontu (Nunito Bold, Assets/Resources/Fonts/OyunFontu.asset).
/// Kodla kurulan her TMP metni fontunu buradan almalı; başka font asset'i atanmaz.
/// </summary>
public static class OyunFontu
{
    public const string ResourceYolu = "Fonts/OyunFontu";

    private static TMP_FontAsset onbellek;

    /// <summary>OyunFontu asset'i; bulunamazsa null (çağıran varsayılanı bırakır).</summary>
    public static TMP_FontAsset Al()
    {
        if (onbellek == null)
            onbellek = Resources.Load<TMP_FontAsset>(ResourceYolu);
        return onbellek;
    }

    /// <summary>
    /// Dış çizgi: genişlik/renk atanır ve gölgelendiricinin OUTLINE_ON anahtarı açılır
    /// (anahtar kapalıyken outlineWidth ekranda çizilmez). Karmaşık arka planda okunabilirlik içindir.
    /// </summary>
    public static void Kontur(TMP_Text yazi, float genislik, Color32 renk)
    {
        if (yazi == null) return;
        try
        {
            yazi.outlineWidth = genislik;
            yazi.outlineColor = renk;
            Material m = yazi.fontMaterial;
            if (m != null && genislik > 0f)
            {
                m.EnableKeyword("OUTLINE_ON");
                yazi.UpdateMeshPadding();
                yazi.SetVerticesDirty();
            }
        }
        catch (System.Exception)
        {
            // Konturlu metin yoksa da kurulum kesilmesin
        }
    }

    /// <summary>Metne OyunFontu'nu atar (font yoksa dokunmaz).</summary>
    public static void Uygula(TMP_Text yazi)
    {
        if (yazi == null) return;
        TMP_FontAsset font = Al();
        if (font != null) yazi.font = font;
    }
}
