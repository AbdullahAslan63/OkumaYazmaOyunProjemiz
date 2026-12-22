using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Seçili karakteri kıyafet katmanlarıyla dünya uzayında çizer (menü ve oyun köşesi).
/// İlk katman govdeRenderer'da, diğerleri onun çocuklarında. SortingGroup sayesinde katmanlar
/// kendi içinde sıralanır, sahnede tek bir sıra değeri (siralama) kaplar.
/// </summary>
[RequireComponent(typeof(SortingGroup))]
public class AvatarGorunumu : MonoBehaviour
{
    public SpriteRenderer govdeRenderer;

    // Ayak altı zemin gölgesi (yoksa Play'de otomatik oluşur)
    public SpriteRenderer golgeRenderer;

    // Ayaktan en uzun şapkaya kadar karakter boyu (dünya birimi)
    public float hedefGovdeYuksekligi = 4.5f;

    // Ayakların yerel Y'si
    public float hedefZeminY = -1.5f;

    // Sahnedeki diğer sprite'lara göre çizim sırası
    public int siralama = 10;

    // 512'lik karede ayak çizgisi (üstten) ve çizimin boyu; 100 piksel = 1 birim
    const float AyakSatiri = 494f;
    const float IcerikBoyu = 475f;
    const float PikselBirim = 100f;

    // Gölge: karakter boyuna oran ve yassılık
    const float GolgeGenislikOrani = 0.45f;
    const float GolgeYassilik = 0.28f;
    static readonly Color GolgeRenk = new Color(0.10f, 0.06f, 0.04f, 0.32f);

    readonly List<SpriteRenderer> katmanlar = new List<SpriteRenderer>();

    // Awake içinde ZeminGolge yaratmak SendMessage uyarısı verir
    bool basladi;

    private void Start()
    {
        basladi = true;
        Guncelle();
    }

    /// <summary>Seçili karakter, kıyafet ve ifadeye göre katmanları yeniler.</summary>
    public void Guncelle()
    {
        if (!Application.isPlaying)
            return;

        AvatarYoneticisi yonetici = AvatarYoneticisi.Instance;
        if (yonetici == null)
            yonetici = Object.FindAnyObjectByType<AvatarYoneticisi>();
        if (yonetici == null)
        {
            Debug.LogWarning("AvatarGorunumu: Sahnede AvatarYoneticisi yok.");
            return;
        }

        GovdeyiGarantiEt();
        SortingGroup grup = GetComponent<SortingGroup>();
        if (grup == null)
            grup = gameObject.AddComponent<SortingGroup>();
        grup.sortingOrder = siralama;

        float olcek = hedefGovdeYuksekligi / (IcerikBoyu / PikselBirim);
        Transform govde = govdeRenderer.transform;
        govde.localScale = new Vector3(olcek, olcek, 1f);
        govde.localPosition = new Vector3(
            0f, hedefZeminY + (AyakSatiri - Gardirop.KareBoyu * 0.5f) / PikselBirim * olcek, 0f);

        List<Katman> liste = Gardirop.Katmanlar(
            yonetici.seciliHayvanIndex, yonetici.GuncelKiyafet, yonetici.seciliIfadeIndex);
        for (int i = 0; i < liste.Count; i++)
        {
            SpriteRenderer sr = KatmanAl(i);
            sr.sprite = Resources.Load<Sprite>(liste[i].yol);
            sr.enabled = true;
            sr.color = Color.white;
            sr.sortingOrder = i;
            if (i > 0)
            {
                sr.transform.localScale = new Vector3(liste[i].olcek, liste[i].olcek, 1f);
                sr.transform.localPosition = liste[i].kayma / PikselBirim;
            }
        }
        for (int i = liste.Count; i <= katmanlar.Count; i++)
            katmanlar[i - 1].enabled = false; // önceki kıyafetten artan katmanlar

        ZeminGolgesiniGuncelle();
    }

    // 0 = govdeRenderer, diğerleri onun "Katman" çocukları
    SpriteRenderer KatmanAl(int i)
    {
        if (i == 0)
            return govdeRenderer;
        while (katmanlar.Count < i)
        {
            GameObject go = new GameObject("Katman" + (katmanlar.Count + 1));
            go.transform.SetParent(govdeRenderer.transform, false);
            katmanlar.Add(go.AddComponent<SpriteRenderer>());
        }
        return katmanlar[i - 1];
    }

    void GovdeyiGarantiEt()
    {
        if (govdeRenderer != null)
            return;

        Transform t = transform.Find("Govde");
        if (t == null)
        {
            GameObject go = new GameObject("Govde");
            go.transform.SetParent(transform, false);
            t = go.transform;
        }
        govdeRenderer = t.GetComponent<SpriteRenderer>();
        if (govdeRenderer == null)
            govdeRenderer = t.gameObject.AddComponent<SpriteRenderer>();
    }

    /// <summary>Ayak altında hafif elips gölge (zeminde durduğu belli olsun).</summary>
    private void ZeminGolgesiniGuncelle()
    {
        if (!basladi)
            return;

        if (golgeRenderer == null)
        {
            Transform mevcut = transform.Find("ZeminGolge");
            GameObject go = mevcut != null ? mevcut.gameObject : new GameObject("ZeminGolge");
            go.transform.SetParent(transform, false);
            golgeRenderer = go.GetComponent<SpriteRenderer>();
            if (golgeRenderer == null)
                golgeRenderer = go.AddComponent<SpriteRenderer>();
        }

        golgeRenderer.enabled = true;
        golgeRenderer.sprite = YumusakPariltiYardimcisi.ElipsSpriteAl();
        golgeRenderer.color = GolgeRenk;
        // Katman 0 ve halosu (-1) altında kalsın
        golgeRenderer.sortingOrder = -2;
        golgeRenderer.transform.localPosition = new Vector3(0f, hedefZeminY, 0f);

        float genislik = hedefGovdeYuksekligi * GolgeGenislikOrani;
        Sprite elips = golgeRenderer.sprite;
        golgeRenderer.transform.localScale = new Vector3(
            genislik / Mathf.Max(0.001f, elips.bounds.size.x),
            genislik * GolgeYassilik / Mathf.Max(0.001f, elips.bounds.size.y),
            1f);
    }
}
