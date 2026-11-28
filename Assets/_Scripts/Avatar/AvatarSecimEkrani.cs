using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Ana menü: okla hayvan seçimi, Oyna ve Çıkış.
/// </summary>
public class AvatarSecimEkrani : MonoBehaviour
{
    // Görünümü yenilemek için referans
    public AvatarGorunumu avatarGorunumu;

    // Devam butonu hedef sahnesi
    public string sonrakiSahneAdi = "LevelEkranı";

    // Sol paneldeki içerik panelleri (sekme ile aç/kapa)
    public GameObject karakterPaneli;
    public GameObject renkPaneli;
    public GameObject aksesuarPaneli;

    // Üst sekme butonları (seçili rengi güncellemek için)
    public Button karakterSekmeButon;
    public Button renkSekmeButon;
    public Button aksesuarSekmeButon;

    // Play'de UI bir kez kurulunca tekrar yıkılmasın
    [System.NonSerialized] public bool playDuzeniKuruldu;

    // Karakterin durduğu yer; okla değişince buraya kayar
    Vector3 karakterTaban;
    bool tabanHazir;
    Coroutine kayma;

    // Hayvan sayısı (Kedi, Tavşan, Kuş, Rakun)
    private const int HayvanSayisi = 4;

    // Seçili sekme rengi
    private static readonly Color SekmeAcik = new Color(0.22f, 0.22f, 0.25f, 1f);
    private static readonly Color SekmeKapali = new Color(0.93f, 0.93f, 0.95f, 1f);

    private void Awake()
    {
        AvatarSahneKurucu.MevcutCanvasaDolapUygula(this);
    }

    private void Start()
    {
        // Awake atlanırsa (scene reload kapalı vb.) eski oklar kalmasın
        AvatarSahneKurucu.MevcutCanvasaDolapUygula(this);
        if (avatarGorunumu == null)
            avatarGorunumu = Object.FindAnyObjectByType<AvatarGorunumu>();
        // BAŞLA sonrası menüye dönüşte mutlu/üzgün takılı kalmasın
        if (AvatarYoneticisi.Instance != null)
            AvatarYoneticisi.Instance.IfadeSec(0);
        // Gövde ölçeği Start sırasından önce hazır olsun; butonlar ayaklara göre durur
        else if (avatarGorunumu != null)
            avatarGorunumu.Guncelle();
        TabanıKaydet();
        AvatarSahneKurucu.MenuyuKaraktereHizala(this, avatarGorunumu);
    }

    /// <summary>Sıradaki hayvana geçer (3'ten sonra 0).</summary>
    public void SonrakiHayvan()
    {
        if (AvatarYoneticisi.Instance == null) return;

        int yeni = (AvatarYoneticisi.Instance.seciliHayvanIndex + 1) % HayvanSayisi;
        AvatarYoneticisi.Instance.HayvanSec(yeni);
        GorunumuYenile();
        Kaydir(1f);
    }

    /// <summary>Önceki hayvana geçer (0'dan önce 3).</summary>
    public void OncekiHayvan()
    {
        if (AvatarYoneticisi.Instance == null) return;

        int yeni = AvatarYoneticisi.Instance.seciliHayvanIndex - 1;
        if (yeni < 0) yeni = HayvanSayisi - 1;
        AvatarYoneticisi.Instance.HayvanSec(yeni);
        GorunumuYenile();
        Kaydir(-1f);
    }

    /// <summary>Verilen indeksteki hayvanı seçer.</summary>
    public void HayvanSec(int index)
    {
        if (AvatarYoneticisi.Instance == null) return;
        AvatarYoneticisi.Instance.HayvanSec(index);
        GorunumuYenile();
    }

    /// <summary>Sol panelde karakter listesini açar.</summary>
    public void KarakterSekmesiniAc()
    {
        SekmeGoster(0);
    }

    /// <summary>Sol panelde renk listesini açar.</summary>
    public void RenkSekmesiniAc()
    {
        SekmeGoster(1);
    }

    /// <summary>Sol panelde aksesuar listesini açar.</summary>
    public void AksesuarSekmesiniAc()
    {
        SekmeGoster(2);
    }

    // BAŞLA kutlaması sürerken ikinci tıklama yok
    bool gecisSuruyor;

    /// <summary>Seçimi kaydedip level ekranına eğlenceli geçişle gider.</summary>
    public void DevamEt()
    {
        if (gecisSuruyor)
            return;
        if (string.IsNullOrEmpty(sonrakiSahneAdi))
        {
            Debug.LogWarning("AvatarSecimEkrani: sonrakiSahneAdi boş.");
            return;
        }
        StartCoroutine(OynaGecisi());
    }

    /// <summary>Oyunu kapatır. Editörde Play durur.</summary>
    public void Cikis()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /// <summary>BAŞLA büzülür, karakter mutlu zıplar, sonra sarı daire geçişi.</summary>
    IEnumerator OynaGecisi()
    {
        gecisSuruyor = true;
        MenuButonlariniKilitle(false);

        // Kayma ortasındaysa kes; kutlama tabandan başlasın
        if (kayma != null)
        {
            StopCoroutine(kayma);
            kayma = null;
        }
        if (!tabanHazir)
            TabanıKaydet();
        if (avatarGorunumu != null && tabanHazir)
            avatarGorunumu.transform.position = karakterTaban;

        Transform btn = transform.Find("OynaButon");
        if (btn != null)
        {
            Vector3 olcek = btn.localScale;
            float gecen = 0f;
            const float sure = 0.12f;
            while (gecen < sure)
            {
                gecen += Time.unscaledDeltaTime;
                float oran = Mathf.Clamp01(gecen / sure);
                float k = oran < 0.5f
                    ? Mathf.Lerp(1f, 0.92f, oran * 2f)
                    : Mathf.Lerp(0.92f, 1f, (oran - 0.5f) * 2f);
                btn.localScale = olcek * k;
                yield return null;
            }
            btn.localScale = olcek;
        }

        // Mutlu ifade
        if (AvatarYoneticisi.Instance != null)
            AvatarYoneticisi.Instance.IfadeSec(1);
        if (avatarGorunumu != null)
            avatarGorunumu.Guncelle();

        Vector3 taban = tabanHazir && avatarGorunumu != null
            ? karakterTaban
            : (avatarGorunumu != null ? avatarGorunumu.transform.position : Vector3.zero);
        if (avatarGorunumu != null)
            yield return AvatarKutlama.Oynat(avatarGorunumu.transform, taban);

        SahneGecisi.GitEglenceli(sonrakiSahneAdi);
    }

    /// <summary>BAŞLA ve yön oklarını aç/kapa.</summary>
    void MenuButonlariniKilitle(bool acik)
    {
        string[] adlar = { "OynaButon", "SolOk", "SagOk", "CikisButon" };
        for (int i = 0; i < adlar.Length; i++)
        {
            Transform t = transform.Find(adlar[i]);
            if (t == null)
                continue;
            Button b = t.GetComponent<Button>();
            if (b != null)
                b.interactable = acik;
        }
    }

    void TabanıKaydet()
    {
        if (avatarGorunumu == null)
            avatarGorunumu = Object.FindAnyObjectByType<AvatarGorunumu>();
        if (avatarGorunumu == null)
            return;
        karakterTaban = avatarGorunumu.transform.position;
        tabanHazir = true;
    }

    /// <summary>Yeni hayvan yana kayarak gelir. yon: 1 sağdan, -1 soldan.</summary>
    void Kaydir(float yon)
    {
        if (!tabanHazir)
            TabanıKaydet();
        if (!tabanHazir || avatarGorunumu == null)
            return;
        if (kayma != null)
            StopCoroutine(kayma);
        kayma = StartCoroutine(KaymaOynat(yon));
    }

    IEnumerator KaymaOynat(float yon)
    {
        Transform govde = avatarGorunumu.transform;
        Vector3 bas = karakterTaban + new Vector3(0.45f * yon, 0f, 0f);
        govde.position = bas;
        float gecen = 0f;
        const float sure = 0.2f;
        while (gecen < sure)
        {
            gecen += Time.unscaledDeltaTime;
            float oran = Mathf.Clamp01(gecen / sure);
            float s = oran * oran * (3f - 2f * oran);
            govde.position = Vector3.Lerp(bas, karakterTaban, s);
            yield return null;
        }
        govde.position = karakterTaban;
        kayma = null;
        // Ok mesafesi tüm hayvanlar için aynı kalır; BAŞLA sağda sabit
        AvatarSahneKurucu.MenuyuKaraktereHizala(this, avatarGorunumu);
    }

    /// <summary>0=karakter, 1=renk, 2=aksesuar panelini gösterir.</summary>
    private void SekmeGoster(int sekme)
    {
        if (karakterPaneli != null) karakterPaneli.SetActive(sekme == 0);
        if (renkPaneli != null) renkPaneli.SetActive(sekme == 1);
        if (aksesuarPaneli != null) aksesuarPaneli.SetActive(sekme == 2);

        SekmeRenginiAyarla(karakterSekmeButon, sekme == 0);
        SekmeRenginiAyarla(renkSekmeButon, sekme == 1);
        SekmeRenginiAyarla(aksesuarSekmeButon, sekme == 2);
    }

    /// <summary>Sekme butonunun açık/kapalı rengini ve yazı rengini ayarlar.</summary>
    private static void SekmeRenginiAyarla(Button buton, bool acik)
    {
        if (buton == null) return;

        Image img = buton.GetComponent<Image>();
        if (img != null)
            img.color = acik ? SekmeAcik : SekmeKapali;

        Text yazi = buton.GetComponentInChildren<Text>();
        if (yazi != null)
            yazi.color = acik ? Color.white : new Color(0.18f, 0.18f, 0.2f, 1f);
    }

    // AvatarGorunumu varsa Guncelle çağır
    private void GorunumuYenile()
    {
        if (avatarGorunumu != null)
            avatarGorunumu.Guncelle();
    }
}
