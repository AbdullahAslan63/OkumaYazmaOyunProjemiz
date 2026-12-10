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
    }
}
