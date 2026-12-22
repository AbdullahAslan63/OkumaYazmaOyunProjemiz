using System.Collections;
using UnityEngine;

/// <summary>
/// Mini oyunlarda sağ alt köşede seçili avatarı gösterir.
/// Doğruda mutlu + squash zıplama + parıltı; yanlışta üzgün; süre bitince normal.
/// </summary>
public class OyunKarakteri : MonoBehaviour
{
    // Tek örnek (sahne başına)
    public static OyunKarakteri Instance;

    // Kamera yarısına göre ofset oranı (x sağ, y alt) — köşeye yapışık
    public Vector2 ekranOfsetOrani = new Vector2(0.90f, 0.88f);

    // Ekran yüksekliğine göre karakter boyu oranı
    public float ekranYukseklikOrani = 0.30f;

    // Zıplama süresi (sn) — menü BAŞLA ile aynı
    public float ziplamaSuresi = AvatarKutlama.VarsayilanSure;

    // Zıplama yüksekliği (dünya birimi) — menü BAŞLA ile aynı
    public float ziplamaYuksekligi = AvatarKutlama.VarsayilanYukseklik;

    // Karakterin tüm katmanlarıyla sahnede kapladığı çizim sırası
    public int sortingOrderGovde = 7;

    // Katmanların (0-11) üstünde kalan parıltı sırası; SortingGroup içinde geçerlidir
    private const int PariltiSirasi = 20;

    // Seçim ekranı ile aynı normalize yüksekliği; kök scale küçültür
    private const float SablonGovdeYuksekligi = 4.5f;

    // Avatar görünümü
    private AvatarGorunumu gorunum;

    // Zıplama taban dünya konumu
    private Vector3 tabanKonum;

    // Aktif zıplama coroutine
    private Coroutine ziplaRutin;

    /// <summary>Sahnede yoksa oluşturur; konumu kameraya göre ayarlar.</summary>
    public static OyunKarakteri GarantiEt(Camera kamera)
    {
        OyunKarakteri mevcut = Instance;
        if (mevcut == null)
        {
            mevcut = Object.FindAnyObjectByType<OyunKarakteri>();
        }

        if (mevcut == null)
        {
            GameObject go = new GameObject("OyunKarakteri");
            mevcut = go.AddComponent<OyunKarakteri>();
            mevcut.HiyerarsiKur();
        }

        if (kamera != null)
        {
            mevcut.YerlesimiAyarla(kamera);
        }

        mevcut.GorunumuYenile();
        mevcut.NormalPoz();
        // Soft halo + ambient sparkle (her iki mini oyun)
        mevcut.PariltiyiGarantiEt();
        return mevcut;
    }

    private void Awake()
    {
        // Tek örnek
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // Child'lar yoksa kur
        HiyerarsiKur();
        PariltiyiGarantiEt();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>Sağ alt köşeye yerleştirir ve boyutu ayarlar.</summary>
    public void YerlesimiAyarla(Camera kamera)
    {
        if (kamera == null)
        {
            return;
        }

        // Hiyerarşi hazır olsun
        HiyerarsiKur();

        float halfH = kamera.orthographicSize;
        float halfW = halfH * kamera.aspect;
        Vector3 cam = kamera.transform.position;

        // Sağ alt
        float x = cam.x + halfW * ekranOfsetOrani.x;
        float y = cam.y - halfH * ekranOfsetOrani.y;
        tabanKonum = new Vector3(x, y, 0f);
        transform.position = tabanKonum;

        // Ekranın ~%22'si yükseklik
        float hedefWorldH = (halfH * 2f) * ekranYukseklikOrani;
        if (gorunum != null)
        {
            gorunum.hedefGovdeYuksekligi = SablonGovdeYuksekligi;
            gorunum.hedefZeminY = 0f;
        }

        float sablonH = SablonGovdeYuksekligi;
        float olcek = sablonH > 0.001f ? hedefWorldH / sablonH : 0.2f;
        transform.localScale = new Vector3(olcek, olcek, 1f);
        kokOlcek = transform.localScale;
        PariltiyiGarantiEt();
    }

    /// <summary>Seçili karakter, kıyafet ve ifadeyi yeniden çizer.</summary>
    public void GorunumuYenile()
    {
        HiyerarsiKur();
        if (gorunum != null)
        {
            gorunum.Guncelle();
        }
    }

    // Kutlama öncesi kök ölçeği (squash bozmasın)
    private Vector3 kokOlcek;

    /// <summary>Mutlu poz + squash zıplama + parıltı (menü BAŞLA ile aynı).</summary>
    public void DogruTepki()
    {
        if (AvatarYoneticisi.Instance != null)
        {
            AvatarYoneticisi.Instance.IfadeSec(1);
        }
        else
        {
            GorunumuYenile();
        }

        // Önceki kutlamayı kes
        if (ziplaRutin != null)
        {
            StopCoroutine(ziplaRutin);
            transform.position = tabanKonum;
            if (kokOlcek.sqrMagnitude > 0.0001f)
                transform.localScale = kokOlcek;
        }

        kokOlcek = transform.localScale;
        AvatarKutlama.BurstGarantiEt(transform);
        ziplaRutin = StartCoroutine(KutlamaOynat());
    }

    /// <summary>Üzgün poz (zıplama yok).</summary>
    public void YanlisTepki()
    {
        if (AvatarYoneticisi.Instance != null)
        {
            AvatarYoneticisi.Instance.IfadeSec(2);
        }
        else
        {
            GorunumuYenile();
        }
    }

    /// <summary>Normal poza döner.</summary>
    public void NormalPoz()
    {
        if (ziplaRutin != null)
        {
            StopCoroutine(ziplaRutin);
            ziplaRutin = null;
        }

        if (AvatarYoneticisi.Instance != null)
        {
            AvatarYoneticisi.Instance.IfadeSec(0);
        }
        else if (gorunum != null)
        {
            gorunum.Guncelle();
        }

        // Zıplama ortasında kaldıysa taban + ölçek
        transform.position = tabanKonum;
        if (kokOlcek.sqrMagnitude > 0.0001f)
            transform.localScale = kokOlcek;
    }

    // Ortak kutlama (zıpla + squash + burst)
    private IEnumerator KutlamaOynat()
    {
        yield return AvatarKutlama.Oynat(
            transform,
            tabanKonum,
            Mathf.Max(0.05f, ziplamaSuresi),
            ziplamaYuksekligi);
        ziplaRutin = null;
    }

    // Govde + AvatarGorunumu
    private void HiyerarsiKur()
    {
        if (gorunum != null)
        {
            return;
        }

        gorunum = GetComponent<AvatarGorunumu>();
        if (gorunum == null)
        {
            gorunum = gameObject.AddComponent<AvatarGorunumu>();
        }

        Transform govdeT = transform.Find("Govde");
        if (govdeT == null)
        {
            GameObject govdeGo = new GameObject("Govde");
            govdeGo.transform.SetParent(transform, false);
            govdeT = govdeGo.transform;
            govdeGo.AddComponent<SpriteRenderer>();
        }

        gorunum.govdeRenderer = govdeT.GetComponent<SpriteRenderer>();
        gorunum.hedefGovdeYuksekligi = SablonGovdeYuksekligi;
        gorunum.hedefZeminY = 0f;
        gorunum.siralama = sortingOrderGovde;
    }

    /// <summary>Gövde arkasına soft halo + hafif ambient sparkle.</summary>
    public void PariltiyiGarantiEt()
    {
        HiyerarsiKur();

        // Halo gövde child'ı olarak (ölçek karakterle birlikte)
        Transform govdeT = transform.Find("Govde");
        Transform haloParent = govdeT != null ? govdeT : transform;
        // Gövde sprite varsa onu saran beyaz halo; yoksa sabit ölçek
        SpriteRenderer govdeSr = gorunum != null ? gorunum.govdeRenderer : null;
        if (govdeSr != null && govdeSr.sprite != null)
        {
            YumusakPariltiYardimcisi.ObjeHalosuEkle(
                govdeSr,
                "KarakterPariltisi",
                1.05f,
                Color.white);
        }
        else
        {
            YumusakPariltiYardimcisi.WorldHaloEkle(
                haloParent,
                "KarakterPariltisi",
                5.2f,
                -1,
                Color.white,
                true,
                false);
        }

        // Sparkle kökte — karakteri boğmayan düşük rate
        OrtamPariltilari.GarantiEt(
            transform,
            "KarakterOrtamPariltilari",
            0.7f,
            3f,
            PariltiSirasi,
            false);

        // Doğru cevap burst'ü hazır dursun
        AvatarKutlama.BurstGarantiEt(transform);
    }
}
