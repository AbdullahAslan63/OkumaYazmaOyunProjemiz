using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Ana menü logosu: amblem (açık kitap + kalem + ay-yıldız, tools/gece/logo-uret.py) ve yanında
/// "Okuma Yazma Oyunu" yazısı (OyunFontu, dikey gradyan, koyu dış çizgi, alt gölge, hafif yay).
/// Yerleşim burada kurulur; sahneye elle nesne konmaz.
/// </summary>
public static class OyunLogosu
{
    public const string KokAdi = "OyunBasligi";
    public const string AmblemAdi = "LogoAmblem";
    public const string YaziAdi = "LogoYazi";
    public const string OyunAdi = "Okuma Yazma Oyunu";
    public const string AmblemYolu = "Assets/_Art/Avatar/UI/logo_amblem.png";

    const float AmblemBoyu = 150f;
    const float YaziPuntosu = 88f;

    static readonly Color32 KonturRengi = new Color32(80, 45, 20, 255);
    static readonly Color32 GolgeRengi = new Color32(40, 20, 8, 200);
    static readonly Color32 GradyanUst = new Color32(255, 232, 110, 255);
    static readonly Color32 GradyanAlt = new Color32(255, 140, 30, 255);

    /// <summary>Logoyu canvas'ın üst ortasına kurar ve kökünü döndürür.</summary>
    public static GameObject Kur(Transform canvas)
    {
        GameObject kok = new GameObject(KokAdi, typeof(RectTransform));
        kok.transform.SetParent(canvas, false);
        RectTransform rt = kok.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -20f);
        rt.sizeDelta = new Vector2(1500f, 170f);

        HorizontalLayoutGroup lay = kok.AddComponent<HorizontalLayoutGroup>();
        lay.childAlignment = TextAnchor.MiddleCenter;
        lay.spacing = 24f;
        lay.childControlWidth = true;
        lay.childControlHeight = true;
        lay.childForceExpandWidth = false;
        lay.childForceExpandHeight = false;

        AmblemKur(kok.transform);
        YaziKur(kok.transform);
        return kok;
    }

    static void AmblemKur(Transform ebeveyn)
    {
        Sprite sprite = GorselKatalogu.TamSpriteBul(AmblemYolu);
        if (sprite == null)
            return; // amblem yoksa yalnız yazı görünür

        GameObject go = new GameObject(AmblemAdi, typeof(RectTransform));
        go.transform.SetParent(ebeveyn, false);
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        LayoutElement le = go.AddComponent<LayoutElement>();
        le.preferredWidth = AmblemBoyu;
        le.preferredHeight = AmblemBoyu;
    }

    static void YaziKur(Transform ebeveyn)
    {
        GameObject go = new GameObject(YaziAdi, typeof(RectTransform));
        go.transform.SetParent(ebeveyn, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        OyunFontu.Uygula(tmp);
        tmp.text = OyunAdi;
        tmp.fontSize = YaziPuntosu;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.raycastTarget = false;

        // Beyaz taban rengi + dikey gradyan (üst açık sarı, alt turuncu)
        tmp.color = Color.white;
        tmp.enableVertexGradient = true;
        tmp.colorGradient = new VertexGradient(GradyanUst, GradyanUst, GradyanAlt, GradyanAlt);

        OyunFontu.Kontur(tmp, 0.24f, KonturRengi);
        GolgeEkle(tmp);

        go.AddComponent<YayliYazi>();
    }

    /// <summary>TMP alt gölgesi (Underlay); UI Shadow bileşeni TMP'de çalışmaz.</summary>
    static void GolgeEkle(TextMeshProUGUI tmp)
    {
        Material m = tmp.fontMaterial;
        if (m == null || !m.HasProperty(ShaderUtilities.ID_UnderlayColor))
            return;

        m.EnableKeyword("UNDERLAY_ON");
        m.SetColor(ShaderUtilities.ID_UnderlayColor, GolgeRengi);
        m.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0.6f);
        m.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.6f);
        m.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.2f);
        m.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.3f);
        tmp.UpdateMeshPadding();
        tmp.SetVerticesDirty();
    }
}
