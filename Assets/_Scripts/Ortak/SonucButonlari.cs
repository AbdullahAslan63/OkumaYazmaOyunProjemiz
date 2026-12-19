using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Bitiş paneli butonlarını sonuca göre ayarlar (iki mini oyun ortak).
/// Seviye geçildiyse "Sonraki" görünür; geçilmediyse gizlenir ve "Tekrar" büyür.
/// </summary>
public static class SonucButonlari
{
    // Geçilemeyen seviyede Tekrar butonunun büyüme oranı
    public const float TekrarVurguOlcegi = 1.15f;

    /// <summary>Tekrar / Sonraki butonlarını seviye sonucuna göre gösterir.</summary>
    public static void Ayarla(Button tekrar, Button sonraki, bool seviyeGecildi)
    {
        if (tekrar != null)
        {
            tekrar.gameObject.SetActive(true);
            tekrar.transform.localScale = seviyeGecildi ? Vector3.one : Vector3.one * TekrarVurguOlcegi;
        }

        if (sonraki != null)
        {
            sonraki.interactable = seviyeGecildi;
            sonraki.gameObject.SetActive(seviyeGecildi);
        }

        SatiriOrtala(tekrar, seviyeGecildi);
    }

    /// <summary>
    /// Bitiş kartı satırında Sonraki gizliyse kalan iki buton (Ana Menü | Yeniden Başla) ortalanır;
    /// görünürse üçlü sıra (Ana Menü | Yeniden Başla | Sonraki) geri gelir.
    /// </summary>
    static void SatiriOrtala(Button tekrar, bool ucButon)
    {
        if (tekrar == null)
            return;

        Transform satir = tekrar.transform.parent;
        if (satir == null || satir.name != "ButonSatiri")
            return;

        Transform ana = satir.Find("AnaMenu");
        Transform sonraki = satir.Find("SonrakiLevel");
        float ara = SonucButonSatiri.SonucAralik;
        if (ucButon)
        {
            SonucButonSatiri.Diz(ana, tekrar.transform, sonraki, ara);
            return;
        }

        // İkili: merkeze simetrik
        XYaz(ana, -ara * 0.5f);
        XYaz(tekrar.transform, ara * 0.5f);
    }

    static void XYaz(Transform t, float x)
    {
        RectTransform rt = t as RectTransform;
        if (rt != null)
            rt.anchoredPosition = new Vector2(x, rt.anchoredPosition.y);
    }
}
