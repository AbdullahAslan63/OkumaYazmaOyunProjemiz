using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Mini oyun açılışındaki öğretici: ses istemi bittikten sonra, süre BAŞLAMADAN önce büyük bir el imleci
/// doğru hareketi gösterir (Seviye 1: obje → balon sürükle; Seviye 2: doğru balona dokun).
/// Metin yok: çocuklar okuyamaz. Herhangi bir dokunuş öğreticiyi atlatır; en fazla
/// <see cref="tekrarSayisi"/> tur oynar, sonra kendiliğinden biter (süre mutlaka başlar).
///
/// Kullanım (mini oyun yöneticisi, sayaç başlamadan hemen önce):
///   yield return OgreticiYoneticisi.GarantiEt().Oynat(OgreticiAdimi.Surukle(a, b));
/// Konumlar ekran pikselidir; <see cref="EkranNoktasi(GameObject)"/> dünya/UI nesnesini çevirir.
/// El görseli sahnede hazır verilmişse (Inspector) olduğu gibi kullanılır, yoksa kodla kurulur.
/// </summary>
public class OgreticiYoneticisi : MonoBehaviour
{
    public static OgreticiYoneticisi Instance;

    // Resources/Ogretici/el_imleci (Assets/_Art/Ortak/Resources/Ogretici)
    public const string ElSpriteYolu = "Ogretici/el_imleci";

    // El görselinin parmak ucu (sprite içinde, 0-1): elin "noktası" buradadır
    static readonly Vector2 ParmakUcu = new Vector2(0.445f, 0.93f);

    [Header("Görsel (boşsa kodla kurulur)")]
    public RectTransform el;
    public Image elGorseli;
    public Image dokunmaHalkasi;

    [Header("Ayar (1920x1080 referans pikseli)")]
    public float elBoyutu = 260f;
    [Tooltip("Tüm adım listesinin kaç kez oynatılacağı")]
    public int tekrarSayisi = 3;
    public float surukleSuresi = 1.25f;
    public float dokunYaklasmaSuresi = 0.45f;
    [Tooltip("Dokun adımında elin geri çekildiği uzaklık (canvas pikseli)")]
    public Vector2 dokunUzaklik = new Vector2(140f, -170f);

    public bool Calisiyor { get; private set; }

    RectTransform kok;
    Canvas canvas;
    bool atlandi;

    void Awake()
    {
        Instance = this;
        kok = transform as RectTransform;
        if (HazirlikGarantiEt())
            el.gameObject.SetActive(false);
    }

    // Dokunuş her karede burada yoklanır; animasyon döngüleri 'atlandi' bayrağına bakıp erken çıkar
    void Update()
    {
        if (Calisiyor && !atlandi && YeniDokunus())
            atlandi = true;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>Sahnede varsa onu, yoksa oyun canvas'ının altında yenisini verir.</summary>
    public static OgreticiYoneticisi GarantiEt()
    {
        if (Instance != null)
            return Instance;

        OgreticiYoneticisi sahnede = FindAnyObjectByType<OgreticiYoneticisi>();
        if (sahnede != null)
        {
            Instance = sahnede;
            return sahnede;
        }

        GameObject go = new GameObject("Ogretici", typeof(RectTransform));
        Canvas c = SahneGecisi.OyunCanvasiniBul();
        if (c != null)
            go.transform.SetParent(c.transform, false);

        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return go.AddComponent<OgreticiYoneticisi>();
    }

    /// <summary>
    /// Nesnenin ekran noktası (merkez): SpriteRenderer/Renderer sınırı ya da UI RectTransform merkezi.
    /// </summary>
    public static Vector2 EkranNoktasi(GameObject nesne)
    {
        if (nesne == null)
            return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        RectTransform rt = nesne.transform as RectTransform;
        if (rt != null)
        {
            Canvas c = rt.GetComponentInParent<Canvas>();
            Camera kam = (c != null && c.renderMode != RenderMode.ScreenSpaceOverlay) ? c.worldCamera : null;
            Vector3 dunya = rt.TransformPoint(rt.rect.center);
            return RectTransformUtility.WorldToScreenPoint(kam, dunya);
        }

        Camera ana = Camera.main;
        Renderer r = nesne.GetComponentInChildren<Renderer>();
        Vector3 nokta = r != null ? r.bounds.center : nesne.transform.position;
        return ana != null ? (Vector2)ana.WorldToScreenPoint(nokta) : new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
    }

    /// <summary>Çağıran yönetici StopAllCoroutines ile öğreticiyi yarıda keserse el ekranda kalmasın, Calisiyor takılmasın.</summary>
    void OnDisable()
    {
        Durdur();
    }

    public void Durdur()
    {
        Calisiyor = false;
        if (el != null) el.gameObject.SetActive(false);
        if (dokunmaHalkasi != null) dokunmaHalkasi.gameObject.SetActive(false);
    }

    /// <summary>
    /// Adımları sırayla oynatır; bitince (ya da dokunulunca) döner. Süreyi BAŞLATMAZ, sadece bekletir.
    /// </summary>
    public IEnumerator Oynat(params OgreticiAdimi[] adimlar)
    {
        if (adimlar == null || adimlar.Length == 0 || !HazirlikGarantiEt())
            yield break;

        transform.SetAsLastSibling();
        el.gameObject.SetActive(true);
        elGorseli.color = new Color(1f, 1f, 1f, 0f);

        // Önceki dokunuş (ör. sahne geçişi) öğreticiyi hemen kapatmasın: yoklama bir kare sonra açılır
        yield return null;
        atlandi = false;
        Calisiyor = true;

        for (int tekrar = 0; tekrar < tekrarSayisi && !atlandi; tekrar++)
        {
            for (int i = 0; i < adimlar.Length && !atlandi; i++)
            {
                if (adimlar[i].tur == OgreticiAdimTuru.Surukle)
                    yield return SurukleAnimasyonu(adimlar[i]);
                else
                    yield return DokunAnimasyonu(adimlar[i]);
            }
        }

        el.gameObject.SetActive(false);
        dokunmaHalkasi.gameObject.SetActive(false);
        Calisiyor = false;
        // Atlatan dokunuş oyun girdisine karışmasın diye bir kare bekle
        yield return null;
    }

    // el basar, hedefe kayar, bırakır
    IEnumerator SurukleAnimasyonu(OgreticiAdimi a)
    {
        Vector2 bas = CanvasNoktasi(a.baslangic);
        Vector2 son = CanvasNoktasi(a.hedef);

        el.anchoredPosition = bas;
        yield return Ac(0.25f);
        yield return Boyutla(1f, 0.86f, 0.15f);              // basma
        yield return Kay(bas, son, surukleSuresi, 0.86f);     // sürükleme
        yield return Boyutla(0.86f, 1f, 0.15f);              // bırakma
        HalkaGoster(son);
        yield return Bekle(0.25f);
        yield return Kapat(0.25f);
        yield return Bekle(0.45f);
    }

    // el yaklaşır, dokunur, geri çekilir; iki kez (bir ileri bir geri)
    IEnumerator DokunAnimasyonu(OgreticiAdimi a)
    {
        Vector2 hedef = CanvasNoktasi(a.baslangic);
        Vector2 uzak = hedef + dokunUzaklik;

        el.anchoredPosition = uzak;
        yield return Ac(0.25f);
        for (int i = 0; i < 2; i++)
        {
            yield return Kay(uzak, hedef, dokunYaklasmaSuresi, 1f);
            yield return Boyutla(1f, 0.82f, 0.1f);
            HalkaGoster(hedef);
            yield return Boyutla(0.82f, 1f, 0.1f);
            yield return Kay(hedef, uzak, dokunYaklasmaSuresi, 1f);
        }
        yield return Kapat(0.25f);
        yield return Bekle(0.45f);
    }

    IEnumerator Ac(float sure)
    {
        el.localScale = Vector3.one;
        for (float t = 0f; t < sure && !atlandi; t += Time.unscaledDeltaTime)
        {
            elGorseli.color = new Color(1f, 1f, 1f, Mathf.Clamp01(t / sure));
            yield return null;
        }
        elGorseli.color = Color.white;
    }

    IEnumerator Kapat(float sure)
    {
        for (float t = 0f; t < sure && !atlandi; t += Time.unscaledDeltaTime)
        {
            elGorseli.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01(t / sure));
            yield return null;
        }
        elGorseli.color = new Color(1f, 1f, 1f, 0f);
    }

    IEnumerator Kay(Vector2 a, Vector2 b, float sure, float olcek)
    {
        el.localScale = Vector3.one * olcek;
        for (float t = 0f; t < sure && !atlandi; t += Time.unscaledDeltaTime)
        {
            float u = Mathf.Clamp01(t / sure);
            u = u * u * (3f - 2f * u);
            el.anchoredPosition = Vector2.LerpUnclamped(a, b, u);
            yield return null;
        }
        el.anchoredPosition = b;
    }

    IEnumerator Boyutla(float a, float b, float sure)
    {
        for (float t = 0f; t < sure && !atlandi; t += Time.unscaledDeltaTime)
        {
            el.localScale = Vector3.one * Mathf.Lerp(a, b, Mathf.Clamp01(t / sure));
            yield return null;
        }
        el.localScale = Vector3.one * b;
    }

    IEnumerator Bekle(float sure)
    {
        for (float t = 0f; t < sure && !atlandi; t += Time.unscaledDeltaTime)
            yield return null;
    }

    // dokunma/bırakma noktasında genişleyip sönen halka
    void HalkaGoster(Vector2 canvasNoktasi)
    {
        dokunmaHalkasi.rectTransform.anchoredPosition = canvasNoktasi;
        dokunmaHalkasi.gameObject.SetActive(true);
        StartCoroutine(HalkaAnimasyonu());
    }

    IEnumerator HalkaAnimasyonu()
    {
        RectTransform rt = dokunmaHalkasi.rectTransform;
        const float sure = 0.5f;
        for (float t = 0f; t < sure && !atlandi; t += Time.unscaledDeltaTime)
        {
            float u = t / sure;
            rt.localScale = Vector3.one * Mathf.Lerp(0.4f, 1.5f, u);
            dokunmaHalkasi.color = new Color(1f, 0.93f, 0.45f, 0.85f * (1f - u));
            yield return null;
        }
        dokunmaHalkasi.gameObject.SetActive(false);
    }

    Vector2 CanvasNoktasi(Vector2 ekran)
    {
        Camera kam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null;
        Vector2 yerel;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(kok, ekran, kam, out yerel);
        // Çocuklar merkez çapalıdır (0.5, 0.5): anchoredPosition = yerel - kök dikdörtgen merkezi
        return yerel - kok.rect.center;
    }

    // el ve halka yoksa kurar; sprite yoksa false (öğretici sessizce atlanır)
    bool HazirlikGarantiEt()
    {
        if (kok == null)
            kok = transform as RectTransform;
        if (canvas == null)
            canvas = GetComponentInParent<Canvas>();
        if (kok == null || canvas == null)
        {
            Debug.LogWarning("OgreticiYoneticisi: canvas yok, öğretici atlandı.");
            return false;
        }

        if (elGorseli == null)
        {
            Sprite sprite = Resources.Load<Sprite>(ElSpriteYolu);
            if (sprite == null)
            {
                Debug.LogWarning("OgreticiYoneticisi: Resources/" + ElSpriteYolu + " bulunamadı, öğretici atlandı.");
                return false;
            }

            GameObject go = new GameObject("ElImleci", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(kok, false);
            elGorseli = go.GetComponent<Image>();
            elGorseli.sprite = sprite;
            elGorseli.raycastTarget = false;
            elGorseli.preserveAspect = true;
            el = (RectTransform)go.transform;
            el.sizeDelta = new Vector2(elBoyutu, elBoyutu);
            el.pivot = ParmakUcu;
        }
        else if (el == null)
        {
            el = elGorseli.rectTransform;
        }

        if (dokunmaHalkasi == null)
        {
            GameObject go = new GameObject("DokunmaHalkasi", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(kok, false);
            go.transform.SetSiblingIndex(0);
            dokunmaHalkasi = go.GetComponent<Image>();
            dokunmaHalkasi.sprite = YumusakPariltiYardimcisi.DaireSpriteAl();
            dokunmaHalkasi.raycastTarget = false;
            dokunmaHalkasi.rectTransform.sizeDelta = new Vector2(220f, 220f);
            go.SetActive(false);
        }

        return true;
    }

    static bool YeniDokunus()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            return true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            return true;
        return false;
    }
}
