using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Efekt türü: ödül / nazik hata / bitiş.</summary>
public enum EfektTuru
{
    // Doğru cevap: yıldız patlaması + genişleyen halka
    Yildiz = 0,
    // Bitiş ekranı: renkli konfeti
    Konfeti = 1,
    // Yanlış cevap: nazik gri-mavi toz (kutlama değil)
    Toz = 2,
}

/// <summary>
/// Overlay (ScreenSpaceOverlay) tuval için havuzlu UI parçacık efektleri.
/// Neden ParticleSystem değil: Overlay tuvaldeki bir ParticleSystem dünya uzayında (piksel koordinatında)
/// çizilir ve ortografik kameranın dışında kalır; ayrıca Overlay UI her zaman kamera çıktısının üstüne biner.
/// Burada parçacıklar tuvalin son çocuğu olan bir "Efektler" katmanındaki Image'lardır: her zaman en üstte,
/// ekran boyutundan ve timeScale'den bağımsız. En fazla <see cref="enFazlaParcacik"/> Image (havuz, GC yok).
/// Kullanım: EfektYoneticisi.GarantiEt().Patlat(EfektYoneticisi.EkranNoktasi(nesne), EfektTuru.Yildiz).
/// </summary>
public class EfektYoneticisi : MonoBehaviour
{
    public static EfektYoneticisi Instance;

    [Tooltip("Aynı anda canlı en fazla parçacık (havuz boyutu). Mobilde 80 güvenlidir.")]
    public int enFazlaParcacik = 80;

    static readonly Color[] KonfetiRenkleri =
    {
        new Color(1f, 0.35f, 0.35f, 1f),
        new Color(1f, 0.85f, 0.2f, 1f),
        new Color(0.25f, 0.8f, 0.85f, 1f),
        new Color(1f, 0.55f, 0.8f, 1f),
    };

    class Parcacik
    {
        public RectTransform rt;
        public Image gorsel;
        public bool canli;
        public Vector2 konum;
        public Vector2 hiz;
        public float yercekimi;
        public float omur;
        public float yas;
        public float boyutBasi;
        public float boyutSonu;
        public float donusHizi;
        public Color renkBasi;
        public Color renkSonu;
    }

    readonly List<Parcacik> havuz = new List<Parcacik>();
    int canliSayisi;
    RectTransform katman;

    static Sprite kareSprite;
    static Sprite yildizSprite;

    /// <summary>Sahnede varsa onu, yoksa oyun canvas'ının altında yenisini verir (canvas yoksa null).</summary>
    public static EfektYoneticisi GarantiEt()
    {
        if (Instance != null)
            return Instance;

        EfektYoneticisi sahnede = FindAnyObjectByType<EfektYoneticisi>();
        if (sahnede != null)
        {
            Instance = sahnede;
            return sahnede;
        }

        Canvas c = SahneGecisi.OyunCanvasiniBul();
        if (c == null)
            return null;

        GameObject go = new GameObject("Efektler", typeof(RectTransform));
        go.transform.SetParent(c.transform, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return go.AddComponent<EfektYoneticisi>();
    }

    /// <summary>Nesnenin ekran noktası (UI merkezi ya da dünya nesnesinin sınır merkezi).</summary>
    public static Vector2 EkranNoktasi(GameObject nesne)
    {
        return OgreticiYoneticisi.EkranNoktasi(nesne);
    }

    void Awake()
    {
        Instance = this;
        katman = transform as RectTransform;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>Ekran noktasında (piksel) efekt başlatır.</summary>
    public void Patlat(Vector2 ekranNoktasi, EfektTuru tur)
    {
        if (katman == null)
            katman = transform as RectTransform;
        if (katman == null)
            return;

        Vector2 yerel;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(katman, ekranNoktasi, null, out yerel);
        Vector2 merkez = yerel - katman.rect.center;

        // Her patlamada tuvalin en üstüne al: sonradan açılan tik/panel efekti örtmesin
        transform.SetAsLastSibling();

        switch (tur)
        {
            case EfektTuru.Yildiz:
                Halka(merkez);
                for (int i = 0; i < 14; i++)
                    Yayil(merkez, YildizSpriteAl(), 260f, 520f, -520f, 0.8f, 1.1f, 34f, 62f, 0.5f, Color.white, new Color(1f, 1f, 1f, 0f), 120f);
                break;

            case EfektTuru.Konfeti:
                for (int i = 0; i < 22; i++)
                {
                    Color c = KonfetiRenkleri[i % KonfetiRenkleri.Length];
                    Yayil(merkez, KareSpriteAl(), 300f, 620f, -900f, 1.2f, 1.7f, 14f, 24f, 0.8f, c, new Color(c.r, c.g, c.b, 0f), 360f);
                }
                break;

            case EfektTuru.Toz:
                for (int i = 0; i < 7; i++)
                    Yayil(merkez, YumusakPariltiYardimcisi.DaireSpriteAl(), 50f, 130f, 120f, 0.5f, 0.75f, 36f, 60f, 1.7f,
                        new Color(0.55f, 0.63f, 0.75f, 0.65f), new Color(0.55f, 0.63f, 0.75f, 0f), 0f);
                break;
        }
    }

    /// <summary>
    /// Bitiş ekranı: yanık yıldızlar 0.35 sn arayla sırayla büyür (0→1.25→1), her birinde yıldız patlaması;
    /// 2+ yıldızda sonunda konfeti. Yıldızların rengini/etkinliğini değiştirmez, yalnızca ölçeğini oynatır.
    /// </summary>
    public void YildizKutlamasi(Image[] yildizlar, int yanikSayisi)
    {
        if (yildizlar == null || yanikSayisi <= 0)
            return;
        StartCoroutine(YildizKutlamasiAkisi(yildizlar, yanikSayisi));
    }

    IEnumerator YildizKutlamasiAkisi(Image[] yildizlar, int yanikSayisi)
    {
        int adet = Mathf.Min(yanikSayisi, yildizlar.Length);
        for (int i = 0; i < adet; i++)
        {
            if (yildizlar[i] != null)
                yildizlar[i].rectTransform.localScale = Vector3.zero;
        }

        yield return new WaitForSecondsRealtime(0.25f);

        GameObject sonYildiz = null;
        for (int i = 0; i < adet; i++)
        {
            if (yildizlar[i] == null)
                continue;

            sonYildiz = yildizlar[i].gameObject;
            Patlat(EkranNoktasi(sonYildiz), EfektTuru.Yildiz);
            // Her yıldız bir çınlama: okuyamayan çocuk sonucu sesle de duyar
            if (SesYoneticisi.Instance != null)
                SesYoneticisi.Instance.DogruSesiCal();
            const float sure = 0.35f;
            for (float t = 0f; t < sure; t += Time.unscaledDeltaTime)
            {
                float u = t / sure;
                float olcek = u < 0.6f ? Mathf.Lerp(0f, 1.25f, u / 0.6f) : Mathf.Lerp(1.25f, 1f, (u - 0.6f) / 0.4f);
                if (yildizlar[i] != null)
                    yildizlar[i].rectTransform.localScale = Vector3.one * olcek;
                yield return null;
            }
            if (yildizlar[i] != null)
                yildizlar[i].rectTransform.localScale = Vector3.one;
        }

        if (yanikSayisi >= 2 && sonYildiz != null)
            Patlat(EkranNoktasi(sonYildiz), EfektTuru.Konfeti);
    }

    // genişleyen halka (tek büyük yumuşak daire)
    void Halka(Vector2 merkez)
    {
        Parcacik p = Al();
        if (p == null)
            return;

        Baslat(p, YumusakPariltiYardimcisi.DaireSpriteAl(), merkez, Vector2.zero, 0f, 0.5f,
            90f, 330f, new Color(1f, 0.93f, 0.45f, 0.8f), new Color(1f, 0.93f, 0.45f, 0f), 0f);
    }

    // merkezden rastgele yönde saçılan tek parçacık
    // yercekimi: piksel/sn², negatif = aşağı. sonOlcek: ömür sonundaki boyut / ilk boyut
    void Yayil(Vector2 merkez, Sprite sprite, float hizEn, float hizFazla, float yercekimi,
        float omurEn, float omurFazla, float boyutEn, float boyutFazla, float sonOlcek, Color renk0, Color renk1, float donus)
    {
        Parcacik p = Al();
        if (p == null)
            return;

        float aci = Random.Range(0f, Mathf.PI * 2f);
        float hiz = Random.Range(hizEn, hizFazla);
        Vector2 v = new Vector2(Mathf.Cos(aci), Mathf.Sin(aci)) * hiz;
        float boyut = Random.Range(boyutEn, boyutFazla);
        Baslat(p, sprite, merkez, v, yercekimi, Random.Range(omurEn, omurFazla),
            boyut, boyut * sonOlcek, renk0, renk1,
            donus > 0f ? Random.Range(-donus, donus) : 0f);
    }

    void Baslat(Parcacik p, Sprite sprite, Vector2 konum, Vector2 hiz, float yercekimi, float omur,
        float boyutBasi, float boyutSonu, Color renkBasi, Color renkSonu, float donusHizi)
    {
        p.canli = true;
        p.konum = konum;
        p.hiz = hiz;
        p.yercekimi = yercekimi;
        p.omur = Mathf.Max(0.05f, omur);
        p.yas = 0f;
        p.boyutBasi = boyutBasi;
        p.boyutSonu = boyutSonu;
        p.renkBasi = renkBasi;
        p.renkSonu = renkSonu;
        p.donusHizi = donusHizi;

        p.gorsel.sprite = sprite;
        p.gorsel.color = renkBasi;
        p.rt.anchoredPosition = konum;
        p.rt.sizeDelta = new Vector2(boyutBasi, boyutBasi);
        p.rt.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        p.gorsel.enabled = true;
        canliSayisi++;
    }

    // havuzdan boş parçacık; yoksa (sınır doluysa) null
    Parcacik Al()
    {
        for (int i = 0; i < havuz.Count; i++)
        {
            if (!havuz[i].canli)
                return havuz[i];
        }

        if (havuz.Count >= enFazlaParcacik)
            return null;

        GameObject go = new GameObject("Parcacik", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(katman, false);
        Parcacik p = new Parcacik();
        p.rt = (RectTransform)go.transform;
        p.gorsel = go.GetComponent<Image>();
        p.gorsel.raycastTarget = false;
        p.gorsel.enabled = false;
        havuz.Add(p);
        return p;
    }

    void Update()
    {
        if (canliSayisi == 0)
            return;

        float dt = Time.unscaledDeltaTime;
        for (int i = 0; i < havuz.Count; i++)
        {
            Parcacik p = havuz[i];
            if (!p.canli)
                continue;

            p.yas += dt;
            if (p.yas >= p.omur)
            {
                p.canli = false;
                p.gorsel.enabled = false;
                canliSayisi--;
                continue;
            }

            float u = p.yas / p.omur;
            p.hiz.y += p.yercekimi * dt;
            p.konum += p.hiz * dt;
            p.rt.anchoredPosition = p.konum;
            float boyut = Mathf.Lerp(p.boyutBasi, p.boyutSonu, u);
            p.rt.sizeDelta = new Vector2(boyut, boyut);
            if (p.donusHizi != 0f)
                p.rt.Rotate(0f, 0f, p.donusHizi * dt);
            p.gorsel.color = Color.Lerp(p.renkBasi, p.renkSonu, u);
        }
    }

    static Sprite KareSpriteAl()
    {
        if (kareSprite == null)
            kareSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 100f);
        return kareSprite;
    }

    static Sprite YildizSpriteAl()
    {
        if (yildizSprite == null)
        {
            yildizSprite = Resources.Load<Sprite>("UI/Dogru_Yildiz");
            if (yildizSprite == null)
                yildizSprite = YumusakPariltiYardimcisi.YildizHaloSpriteAl();
        }
        return yildizSprite;
    }
}
