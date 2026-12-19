using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Sahne değişiminde kısa karartma ve açılma. İlk Git çağrısında oluşur, sahneler arasında kalır.
/// </summary>
public class SahneGecisi : MonoBehaviour
{
    // Tek kopya
    public static SahneGecisi Instance;

    // Karartma ve açılma süresi (saniye)
    const float KarartmaSuresi = 0.3f;

    // Ana menü Oyna: daire kapanış / açılış
    const float DaireKapatma = 0.4f;
    const float DaireAcma = 0.35f;

    // Bitiş perdesiyle aynı koyu lacivert
    static readonly Color PerdeRengi = new Color(0.08f, 0.1f, 0.18f, 1f);

    // Oyna geçişindeki sıcak sarı
    static readonly Color DaireRengi = new Color(1f, 0.86f, 0.28f, 1f);

    // Perdenin görünürlüğü
    CanvasGroup perde;

    // Tam ekran karartma görseli
    Image perdeImg;

    // Oyna geçişindeki daire
    RectTransform daire;

    // Geçiş bitmeden ikinci tıklama yok sayılır
    bool gecisSuruyor;

    static Sprite daireSprite;

    // Perde tam kapalı kaldıysa zorla aç (yükleme coroutine'i kesilirse)
    float perdeKapaliSure;

    /// <summary>Perdeyi kapatır, sahneyi yükler, perdeyi açar.</summary>
    public static void Git(string sahneAdi)
    {
        // Hedef yoksa dokunma
        if (string.IsNullOrEmpty(sahneAdi))
        {
            return;
        }

        // Duraklatılmış levelden çıkınca menü donmasın
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SahneGecisi gecis = GarantiEt();
        // Önceki geçiş bitmeden yenisini başlatma
        if (gecis.gecisSuruyor)
        {
            return;
        }

        gecis.StartCoroutine(gecis.GecisiOynat(sahneAdi));
    }

    /// <summary>Sarı daire büyür, sahne yüklenir, daire küçülür. Yalnızca ana menü Oyna.</summary>
    public static void GitEglenceli(string sahneAdi)
    {
        if (string.IsNullOrEmpty(sahneAdi))
            return;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SahneGecisi gecis = GarantiEt();
        if (gecis.gecisSuruyor)
            return;

        gecis.StartCoroutine(gecis.EglenceliOynat(sahneAdi));
    }

    /// <summary>Geçiş perdesi olmayan oyun canvas'ı. Perdeye UI kurulursa alfa 0 olunca kaybolur.</summary>
    public static Canvas OyunCanvasiniBul()
    {
        Canvas[] hepsi = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude);
        for (int i = 0; i < hepsi.Length; i++)
        {
            Canvas c = hepsi[i];
            if (c == null)
            {
                continue;
            }

            if (c.GetComponentInParent<SahneGecisi>(true) != null)
            {
                continue;
            }

            return c;
        }

        return null;
    }

    /// <summary>Yoksa perde objesini oluşturur.</summary>
    static SahneGecisi GarantiEt()
    {
        if (Instance != null)
        {
            return Instance;
        }

        SahneGecisi sahnede = Object.FindAnyObjectByType<SahneGecisi>();
        if (sahnede != null)
        {
            Instance = sahnede;
            return sahnede;
        }

        GameObject kok = new GameObject("SahneGecisi");
        return kok.AddComponent<SahneGecisi>();
    }

    void Awake()
    {
        // Çift kopyayı sil
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // Sahne değişince perde kalsın
        DontDestroyOnLoad(gameObject);
        PerdeyiKur();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>Tam ekran, en üstte, başta görünmez perde.</summary>
    void PerdeyiKur()
    {
        GameObject canvasGo = new GameObject(
            "GecisPerdesi",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster),
            typeof(CanvasGroup));
        canvasGo.transform.SetParent(transform, false);

        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        // Oyun UI'sinin üstünde
        canvas.sortingOrder = 5000;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        perde = canvasGo.GetComponent<CanvasGroup>();
        perde.alpha = 0f;
        perde.blocksRaycasts = false;
        perde.interactable = false;

        GameObject imgGo = new GameObject("Perde", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imgGo.transform.SetParent(canvasGo.transform, false);
        RectTransform rt = imgGo.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = imgGo.GetComponent<Image>();
        img.color = PerdeRengi;
        img.raycastTarget = true;
        perdeImg = img;

        GameObject daireGo = new GameObject("EglenceDairesi", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        daireGo.transform.SetParent(canvasGo.transform, false);
        daire = daireGo.GetComponent<RectTransform>();
        daire.anchorMin = new Vector2(0.5f, 0.5f);
        daire.anchorMax = new Vector2(0.5f, 0.5f);
        daire.pivot = new Vector2(0.5f, 0.5f);
        daire.sizeDelta = new Vector2(220f, 220f);
        daire.localScale = Vector3.zero;

        Image daireImg = daireGo.GetComponent<Image>();
        daireImg.sprite = DaireSpriteAl();
        daireImg.color = DaireRengi;
        daireImg.raycastTarget = false;
    }

    /// <summary>Karart, yükle, aç.</summary>
    IEnumerator GecisiOynat(string sahneAdi)
    {
        gecisSuruyor = true;
        // Perde tıklamayı yesin
        perde.blocksRaycasts = true;
        if (perdeImg != null)
            perdeImg.color = PerdeRengi;
        yield return StartCoroutine(Karart(0f, 1f));

        AsyncOperation yukleme = SceneManager.LoadSceneAsync(sahneAdi);
        if (yukleme == null)
        {
            // Sahne yoksa perdeyi geri aç
            yield return StartCoroutine(Karart(1f, 0f));
            perde.blocksRaycasts = false;
            gecisSuruyor = false;
            yield break;
        }

        while (!yukleme.isDone)
        {
            yield return null;
        }

        // sceneLoaded müziği perde kapalıyken seçer; bir kare bekle
        yield return null;
        yield return StartCoroutine(Karart(1f, 0f));
        perde.blocksRaycasts = false;
        gecisSuruyor = false;
    }

    void Update()
    {
        if (perde == null || !gecisSuruyor)
        {
            perdeKapaliSure = 0f;
            return;
        }

        // Sarı daire geçişi perde grubunu açık tutar; lacivert takılmayı sayma
        if (perdeImg != null && perdeImg.color.a < 0.5f)
        {
            perdeKapaliSure = 0f;
            return;
        }

        // Yükleme coroutine'i koparsa ekran lacivert kalmasın
        if (perde.alpha > 0.95f)
        {
            perdeKapaliSure += Time.unscaledDeltaTime;
            if (perdeKapaliSure > 1.5f)
            {
                perde.alpha = 0f;
                perde.blocksRaycasts = false;
                gecisSuruyor = false;
                perdeKapaliSure = 0f;
            }
        }
        else
        {
            perdeKapaliSure = 0f;
        }
    }

    /// <summary>Perde saydamlığını yumuşak eğriyle değiştirir.</summary>
    IEnumerator Karart(float bas, float bit)
    {
        float t = 0f;
        while (t < KarartmaSuresi)
        {
            t += Time.unscaledDeltaTime;
            float oran = Mathf.Clamp01(t / KarartmaSuresi);
            // Smoothstep
            float s = oran * oran * (3f - 2f * oran);
            perde.alpha = Mathf.Lerp(bas, bit, s);
            yield return null;
        }

        perde.alpha = bit;
    }

    /// <summary>Daire ekranı kaplar, level yüklenir, daire açılır.</summary>
    IEnumerator EglenceliOynat(string sahneAdi)
    {
        gecisSuruyor = true;
        perde.blocksRaycasts = true;
        perde.alpha = 1f;
        // Koyu perde görünmez; tıklamayı yine keser
        if (perdeImg != null)
            perdeImg.color = new Color(PerdeRengi.r, PerdeRengi.g, PerdeRengi.b, 0f);

        yield return StartCoroutine(DaireOlcek(0f, 20f, DaireKapatma));

        AsyncOperation yukleme = SceneManager.LoadSceneAsync(sahneAdi);
        if (yukleme == null)
        {
            yield return StartCoroutine(DaireOlcek(20f, 0f, DaireAcma));
            GecisiKapat();
            yield break;
        }

        while (!yukleme.isDone)
            yield return null;

        yield return null;
        yield return StartCoroutine(DaireOlcek(20f, 0f, DaireAcma));
        GecisiKapat();
    }

    /// <summary>Dairenin ölçeğini smoothstep ile değiştirir.</summary>
    IEnumerator DaireOlcek(float bas, float bit, float sure)
    {
        if (daire == null)
            yield break;

        float t = 0f;
        while (t < sure)
        {
            t += Time.unscaledDeltaTime;
            float oran = Mathf.Clamp01(t / sure);
            float s = oran * oran * (3f - 2f * oran);
            float olcek = Mathf.Lerp(bas, bit, s);
            daire.localScale = new Vector3(olcek, olcek, 1f);
            yield return null;
        }

        daire.localScale = new Vector3(bit, bit, 1f);
    }

    /// <summary>Perdeyi eski koyu haline alır ve tıklamayı bırakır.</summary>
    void GecisiKapat()
    {
        if (perdeImg != null)
            perdeImg.color = PerdeRengi;
        if (daire != null)
            daire.localScale = Vector3.zero;
        if (perde != null)
        {
            perde.alpha = 0f;
            perde.blocksRaycasts = false;
        }
        gecisSuruyor = false;
    }

    /// <summary>Yumuşak kenarlı beyaz daire.</summary>
    static Sprite DaireSpriteAl()
    {
        if (daireSprite != null)
            return daireSprite;

        int s = 64;
        Texture2D t = new Texture2D(s, s, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        t.wrapMode = TextureWrapMode.Clamp;
        float c = (s - 1) * 0.5f;
        float r = c - 0.5f;
        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float dx = x - c;
                float dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                Color renk = Color.white;
                if (d > r)
                    renk.a = 0f;
                else if (d > r - 1.5f)
                    renk.a = Mathf.Clamp01(r - d);
                t.SetPixel(x, y, renk);
            }
        }
        t.Apply();
        daireSprite = Sprite.Create(t, new Rect(0f, 0f, s, s), new Vector2(0.5f, 0.5f), s);
        daireSprite.name = "GecisDairesi";
        return daireSprite;
    }
}
