using UnityEngine;

/// <summary>
/// Çentikli telefonda kenar düğmelerini içeri alır. Boşluk iki yana eşit verilir:
/// ortadaki öğeler kaymaz, telefon ters çevrilince de yerleşim aynı kalır.
/// </summary>
public class GuvenliAlan : MonoBehaviour
{
    Rect sonAlan;
    int sonGenislik;

    public static RectTransform Olustur(Transform tuval)
    {
        GameObject go = new GameObject("GuvenliAlan", typeof(RectTransform));
        go.transform.SetParent(tuval, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        go.AddComponent<GuvenliAlan>().Uygula();
        return rt;
    }

    void Update()
    {
        if (Screen.safeArea != sonAlan || Screen.width != sonGenislik)
            Uygula();
    }

    void Uygula()
    {
        sonAlan = Screen.safeArea;
        sonGenislik = Screen.width;
        float pay = YanPay(sonAlan, sonGenislik);
        RectTransform rt = (RectTransform)transform;
        rt.anchorMin = new Vector2(pay, 0f);
        rt.anchorMax = new Vector2(1f - pay, 1f);
    }

    /// <summary>İki yandan bırakılacak pay (ekran genişliğine oran).</summary>
    public static float YanPay(Rect alan, float genislik)
    {
        if (genislik <= 0f)
            return 0f;
        return Mathf.Max(0f, alan.xMin, genislik - alan.xMax) / genislik;
    }
}
