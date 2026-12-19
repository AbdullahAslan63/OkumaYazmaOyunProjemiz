using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Mini Oyun 2: UI prefab ile 4 seçenek; HarfObjeVerisi + SoruSecici kullanır.
/// AutoDoldur / isim araması yoktur.
/// </summary>
public class HarfSecmeYoneticisi : MonoBehaviour
{
    // Tek kopya erişimi
    public static HarfSecmeYoneticisi Instance;

    [Header("Ortak sistemler")]
    public SoruSecici soruSecici;
    public SkorYoneticisi skorYoneticisi;
    public GeriBildirimYoneticisi geriBildirim;

    [Header("Seçenekler")]
    public GameObject secenekPrefab;
    public Transform[] secenekPozisyonlari = new Transform[4];

    [Header("UI")]
    public TextMeshProUGUI buyukHarf;
    public TextMeshProUGUI soruBaslikYazisi;
    public TextMeshProUGUI sureYazisi;
    public GameObject bitisPaneli;
    public TextMeshProUGUI bitisTebrikYazisi;
    public TextMeshProUGUI bitisSkorYazisi;
    public Image[] bitisYildizlari;
    public Button tekrarDeneButonu;
    public Button anaMenuButonu;
    public Button sonrakiLevelButonu;
    public TMP_FontAsset soruFontu;
    public string soruBaslikMetni = "Hangisinin baş harfi";
    [Tooltip("Soru cümlesinin yazı boyutu (büyük ve belirgin)")]
    public float soruBaslikBoyutu = 74f;

    [Header("Balon görselleri")]
    [Tooltip("Her soruda 4 seçenek bu listeden rastgele ve birbirinden farklı balon alır. Boşsa Bölüm 1 ve 2 balonları yüklenir.")]
    public Sprite[] balonGorselleri;

    [Header("Süre")]
    // Level 2 turu 60 saniye
    public float oyunSuresi = 60f;
    public float kalanSure;
    // Ortak güneş sayacı (15×4 = 60 sn); varsa dijital süre gizlenir
    public GunesSayac gunesSayac;

    [Header("Sahne")]
    public string anaMenuSahneAdi = "LevelEkranı";
    // Level 3 yokken geçici: LevelEkranı
    public string sonrakiSahneAdi = "LevelEkranı";

    [Header("Animasyon")]
    public float yukselmeSuresi = 0.45f;
    public float yukselmeOfsetY = 400f;

    [Header("Ses aralığı")]
    // İki konuşma klibi arası nefes / doğal durak (sn)
    public float sesArasiBosluk = 0.85f;

    // Aktif tur harfi
    private HarfObjeVerisi aktifHarf;
    private readonly List<GameObject> aktifSecenekler = new List<GameObject>();
    private bool islemYapiliyor;
    private bool oyunBitti;

    // Açılış öğreticisi bu sahne yüklemesinde gösterildi mi (Tekrar'da tekrarlanmaz)
    private bool ogreticiGosterildi;
    // Intro + animasyon bitene kadar süre durur
    private bool sureAkiyor;
    private int dogruSayisi;
    // İlk tur / TekrarOyna sonrası güneşi Baslat (yoksa yalnızca DevamEt)
    private bool gunesYenidenBaslat = true;

    // Son tıklanan obje — tik/çarpı konumu
    private Transform sonTiklananHedef;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Sahne kurucu yoksa ekle (güneş / bitiş / feedback paritesi)
        HarfSecmeSahneKurucu kurucu = GetComponent<HarfSecmeSahneKurucu>();
        if (kurucu == null)
            kurucu = gameObject.AddComponent<HarfSecmeSahneKurucu>();
        // AddComponent Awake hemen çalışır; yonetici ref'i garanti olsun
        kurucu.yonetici = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Start()
    {
        kalanSure = oyunSuresi;
        dogruSayisi = 0;
        sureAkiyor = false;
        if (skorYoneticisi != null)
        {
            skorYoneticisi.dogruPuan = 1;
            skorYoneticisi.SkoruSifirla();
        }

        if (bitisPaneli != null)
            bitisPaneli.SetActive(false);

        // Parite (Awake) sonrası butonları bağla
        ButonDinleyicileriniBagla();

        if (gunesSayac != null)
            gunesSayac.SureBitti = OyunuBitir;

        SoruUiHazirla();
        SlotlariEkranaGoreAyarla();
        SureYazisiniGuncelle();
        // Prompt → ilk soru → balonlar → sonra süre
        StartCoroutine(OyunBaslat());
    }

    void ButonDinleyicileriniBagla()
    {
        if (tekrarDeneButonu != null)
        {
            tekrarDeneButonu.onClick.RemoveListener(TekrarOyna);
            tekrarDeneButonu.onClick.AddListener(TekrarOyna);
        }

        if (anaMenuButonu != null)
        {
            anaMenuButonu.onClick.RemoveListener(AnaMenuyeDon);
            anaMenuButonu.onClick.AddListener(AnaMenuyeDon);
        }

        if (sonrakiLevelButonu != null)
        {
            sonrakiLevelButonu.onClick.RemoveListener(SonrakiSeviyeyeGit);
            sonrakiLevelButonu.onClick.AddListener(SonrakiSeviyeyeGit);
        }
    }

    /// <summary>Önce Hangisinin prompt, sonra ilk harf; süre balonlar gelince başlar.</summary>
    IEnumerator OyunBaslat()
    {
        islemYapiliyor = true;
        sureAkiyor = false;

        // Köşe karakteri normal
        if (OyunKarakteri.Instance != null)
            OyunKarakteri.Instance.NormalPoz();

        SesYoneticisi ses = SesYoneticisi.GarantiEt();
        // Level 2 fon müziği (kısık loop); harf/obje SFX üstte kalsın
        if (ses != null)
            ses.SahneMuziginiAyarla("HarfSecmeOyunu");

        // "Hangisinin baş harfi" bir kez, sonra kısa nefes, sonra harf
        float promptSure = 0f;
        if (ses != null)
            promptSure = ses.SoruPromptSesiCal();
        if (promptSure <= 0f)
            promptSure = 1.2f;
        yield return new WaitForSeconds(promptSure);
        yield return new WaitForSeconds(sesArasiBosluk);

        islemYapiliyor = false;
        YeniSoru();
        // sureAkiyor, SecenekleriYerlestir bitince açılır
    }

    /// <summary>
    /// Sabit "Hangisinin baş harfi" yazısı + tatlı/kalın font uygular.
    /// Eksikse Canvas altında oluşturur.
    /// </summary>
    void SoruUiHazirla()
    {
        try
        {
            SoruFontunuGuvenliYukle();
            SoruPaneliniHazirla();

            if (soruBaslikYazisi == null && buyukHarf != null)
            {
                Transform parent = buyukHarf.transform.parent;
                Transform mevcut = parent != null ? parent.Find("SoruBaslik") : null;
                if (mevcut != null)
                    soruBaslikYazisi = mevcut.GetComponent<TextMeshProUGUI>();
                else if (parent != null)
                {
                    GameObject go = new GameObject("SoruBaslik");
                    go.transform.SetParent(parent, false);
                    soruBaslikYazisi = go.AddComponent<TextMeshProUGUI>();
                }
            }

            // Skor satırı — güneşin sağında, sol yarıda "Doğru: N"
            if (sureYazisi != null)
            {
                RectTransform srt = sureYazisi.rectTransform;
                srt.anchorMin = srt.anchorMax = srt.pivot = new Vector2(0f, 1f);
                srt.anchoredPosition = new Vector2(360f, -24f);
                srt.sizeDelta = new Vector2(280f, 64f);
                sureYazisi.fontSize = 40f;
                sureYazisi.fontStyle = FontStyles.Bold;
                sureYazisi.color = Color.white;
                sureYazisi.alignment = TextAlignmentOptions.Left;
                sureYazisi.textWrappingMode = TextWrappingModes.NoWrap;
                OyunFontu.Uygula(sureYazisi);
                OyunFontu.Kontur(sureYazisi, 0.2f, new Color32(20, 30, 60, 255));
            }

            if (soruBaslikYazisi != null)
            {
                RectTransform rt = soruBaslikYazisi.rectTransform;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                // Üst HUD satırının (güneş, Doğru: N) altında, harfin üstünde
                rt.anchoredPosition = new Vector2(0f, 392f);
                rt.sizeDelta = new Vector2(1000f, 104f);
                soruBaslikYazisi.text = soruBaslikMetni;
                soruBaslikYazisi.alignment = TextAlignmentOptions.Center;
                soruBaslikYazisi.textWrappingMode = TextWrappingModes.NoWrap;
                soruBaslikYazisi.fontSize = soruBaslikBoyutu;
                soruBaslikYazisi.enableAutoSizing = false;
                soruBaslikYazisi.fontStyle = FontStyles.Bold;
                soruBaslikYazisi.characterSpacing = 2f;
                soruBaslikYazisi.raycastTarget = false;
                OyunFontu.Uygula(soruBaslikYazisi);
                soruBaslikYazisi.enableVertexGradient = false;
                // Krem hap üstünde koyu lacivert, beyaz konturlu = uzaktan (tahtada) da net
                soruBaslikYazisi.color = new Color(0.10f, 0.16f, 0.40f, 1f);
                OyunFontu.Kontur(soruBaslikYazisi, 0.18f, new Color32(255, 255, 255, 255));
                SoruBaslikBandiniGarantiEt();
                soruBaslikYazisi.transform.SetAsLastSibling();
            }

            if (buyukHarf != null)
            {
                RectTransform brt = buyukHarf.rectTransform;
                brt.anchorMin = brt.anchorMax = brt.pivot = new Vector2(0.5f, 0.5f);
                brt.anchoredPosition = new Vector2(0f, 248f);
                brt.sizeDelta = new Vector2(420f, 200f);
                buyukHarf.alignment = TextAlignmentOptions.Center;
                buyukHarf.fontStyle = FontStyles.Bold;
                buyukHarf.color = Color.white;
                FontuUygula(buyukHarf);
                OyunFontu.Kontur(buyukHarf, 0.30f, new Color32(15, 25, 70, 255));
                BuyukHarfPariltisiniGarantiEt();
                buyukHarf.transform.SetAsLastSibling();

                // Büyük harfe dokununca harf sesi yeniden (UX-3)
                buyukHarf.raycastTarget = true;
                DokununcaTekrarla dokunus = buyukHarf.GetComponent<DokununcaTekrarla>();
                if (dokunus == null)
                    dokunus = buyukHarf.gameObject.AddComponent<DokununcaTekrarla>();
                dokunus.Dokunuldu = SoruyuTekrarla;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("SoruUiHazirla atlandı (font): " + e.Message);
            soruFontu = null;
        }
    }

    /// <summary>Harf arkasına açık soft halo (koyu gölge yok).</summary>
    void BuyukHarfPariltisiniGarantiEt()
    {
        if (buyukHarf == null)
            return;

        Transform parent = buyukHarf.transform.parent;
        if (parent == null)
            return;

        RectTransform brt = buyukHarf.rectTransform;
        Vector2 pos = brt.anchoredPosition;

        // Açık krem halo — meşgul arka planda harfi netleştirir
        Image halo = YumusakPariltiYardimcisi.UiHaloEkle(
            parent,
            "BuyukHarfPariltisi",
            new Vector2(260f, 260f),
            pos,
            new Color(1f, 0.95f, 0.75f, 0.55f),
            false,
            false,
            buyukHarf.transform.GetSiblingIndex());

        if (halo != null)
        {
            halo.transform.SetSiblingIndex(Mathf.Max(0, buyukHarf.transform.GetSiblingIndex()));
            halo.maskable = false;
        }

        Transform sparkleParent = parent.Find("BuyukHarfOrtam");
        if (sparkleParent == null)
        {
            GameObject spGo = new GameObject("BuyukHarfOrtam", typeof(RectTransform));
            spGo.transform.SetParent(parent, false);
            sparkleParent = spGo.transform;
        }

        RectTransform spRt = sparkleParent as RectTransform;
        if (spRt != null)
        {
            spRt.anchorMin = spRt.anchorMax = spRt.pivot = new Vector2(0.5f, 0.5f);
            spRt.anchoredPosition = pos;
            spRt.sizeDelta = Vector2.zero;
        }

        sparkleParent.SetSiblingIndex(buyukHarf.transform.GetSiblingIndex() + 1);
        OrtamPariltilari.GarantiEt(sparkleParent, "OrtamPariltilari", 0.7f, 2f, 5, true);
    }

    /// <summary>Soru cümlesinin arkasına açık krem bant (koyu panel yok).</summary>
    void SoruBaslikBandiniGarantiEt()
    {
        if (soruBaslikYazisi == null) return;
        Transform parent = soruBaslikYazisi.transform.parent;
        if (parent == null) return;

        Transform bandT = parent.Find("SoruBaslikBand");
        GameObject bandGo;
        if (bandT == null)
        {
            bandGo = new GameObject("SoruBaslikBand", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bandGo.transform.SetParent(parent, false);
        }
        else
        {
            bandGo = bandT.gameObject;
        }

        bandGo.SetActive(true);
        RectTransform brt = bandGo.GetComponent<RectTransform>();
        brt.anchorMin = brt.anchorMax = brt.pivot = new Vector2(0.5f, 0.5f);
        brt.anchoredPosition = soruBaslikYazisi.rectTransform.anchoredPosition;
        // Yazı genişliğine göre hap (+ kenar payı)
        float yaziW = soruBaslikYazisi.GetPreferredValues(soruBaslikMetni).x;
        float bandW = Mathf.Clamp(yaziW + 110f, 640f, 1180f);
        brt.sizeDelta = new Vector2(bandW, 118f);

        // Dış: turuncu çerçeve; iç: krem dolgu (net kenarlı hap)
        Image img = bandGo.GetComponent<Image>();
        UiSekilleri.YuvarlakKoseUygula(img, 59f);
        img.color = new Color(1f, 0.58f, 0.12f, 1f);
        img.raycastTarget = false;

        Transform icT = bandGo.transform.Find("Ic");
        GameObject icGo = icT != null
            ? icT.gameObject
            : new GameObject("Ic", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        icGo.transform.SetParent(bandGo.transform, false);
        RectTransform icRt = icGo.GetComponent<RectTransform>();
        icRt.anchorMin = icRt.anchorMax = icRt.pivot = new Vector2(0.5f, 0.5f);
        icRt.anchoredPosition = Vector2.zero;
        icRt.sizeDelta = brt.sizeDelta - new Vector2(16f, 16f);
        Image icImg = icGo.GetComponent<Image>();
        UiSekilleri.YuvarlakKoseUygula(icImg, 51f);
        icImg.color = new Color(1f, 0.97f, 0.86f, 1f);
        icImg.raycastTarget = false;

        // Bant yazının hemen altında
        bandGo.transform.SetSiblingIndex(Mathf.Max(0, soruBaslikYazisi.transform.GetSiblingIndex()));
    }

    /// <summary>Eski koyu SoruPanel'i yok eder.</summary>
    void SoruPaneliniHazirla()
    {
        if (buyukHarf == null) return;
        Transform parent = buyukHarf.transform.parent;
        if (parent == null) return;

        Transform panelT = parent.Find("SoruPanel");
        if (panelT != null)
            Destroy(panelT.gameObject);
    }

    void SoruFontunuGuvenliYukle()
    {
        if (soruFontu == null)
            soruFontu = OyunFontu.Al();

        if (soruFontu != null && !FontAtlasGecerliMi(soruFontu))
        {
            Debug.LogWarning("OyunFontu geçersiz — varsayılan TMP font kullanılacak.");
            soruFontu = null;
        }
    }

    static bool FontAtlasGecerliMi(TMP_FontAsset font)
    {
        if (font == null) return false;
        try
        {
            if (font.material == null) return false;
            Texture2D atlas = font.atlasTexture;
            if (atlas == null) return false;
            return atlas.width > 0;
        }
        catch
        {
            return false;
        }
    }

    void FontuUygula(TextMeshProUGUI yazi)
    {
        if (yazi == null) return;
        if (soruFontu == null || !FontAtlasGecerliMi(soruFontu)) return;

        // Zaten OyunFontu ise dokunma: malzeme örneği sıfırlanırsa dış çizgi kaybolur
        if (yazi.font == soruFontu) return;

        try
        {
            yazi.font = soruFontu;
            if (soruFontu.material != null)
                yazi.fontSharedMaterial = soruFontu.material;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Font uygulanamadı: " + e.Message);
        }
    }

    /// <summary>
    /// 4 slot’u Canvas genişlik/yüksekliğine göre büyütür ve yatayda eşit aralar.
    /// Mobil (dar) ve akıllı tahta (geniş) için clamp’li ölçek.
    /// </summary>
    public void SlotlariEkranaGoreAyarla()
    {
        if (secenekPozisyonlari == null || secenekPozisyonlari.Length == 0)
            return;

        Canvas canvas = null;
        for (int i = 0; i < secenekPozisyonlari.Length; i++)
        {
            if (secenekPozisyonlari[i] == null) continue;
            canvas = secenekPozisyonlari[i].GetComponentInParent<Canvas>();
            if (canvas != null) break;
        }
        if (canvas == null) canvas = SahneGecisi.OyunCanvasiniBul();
        if (canvas == null) return;

        RectTransform canvasRt = canvas.GetComponent<RectTransform>();
        Canvas.ForceUpdateCanvases();
        float cw = canvasRt.rect.width;
        float ch = canvasRt.rect.height;
        if (cw < 100f) cw = 1920f;
        if (ch < 100f) ch = 1080f;

        // Her balon: ekranın ~%23’ü genişlik, yükseklik 1.18 oran; sınırlar mobil/tahta
        float balonW = Mathf.Clamp(cw * 0.23f, 300f, 480f);
        float balonH = Mathf.Clamp(balonW * 1.18f, 360f, 560f);
        // 4 balon sığmazsa küçült
        float maxW = (cw * 0.92f) / 4f;
        if (balonW > maxW)
        {
            balonW = maxW;
            balonH = balonW * 1.18f;
        }

        float ara = Mathf.Min(cw * 0.24f, balonW + cw * 0.02f);
        float basX = -1.5f * ara;
        // Soru cümlesi + harf üstte yer alsın diye balonlar biraz aşağıda
        float y = -ch * 0.06f - 50f;

        // Yükseliş ofsetini ekrana göre ayarla
        yukselmeOfsetY = Mathf.Clamp(ch * 0.55f, 350f, 700f);

        for (int i = 0; i < secenekPozisyonlari.Length && i < 4; i++)
        {
            Transform t = secenekPozisyonlari[i];
            if (t == null) continue;
            RectTransform rt = t as RectTransform;
            if (rt == null) continue;

            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(balonW, balonH);
            rt.anchoredPosition = new Vector2(basX + i * ara, y);
        }
    }

    void Update()
    {
        if (oyunBitti) return;
        // Intro / balon animasyonu / cevap beklerken süre durur
        if (!sureAkiyor || islemYapiliyor) return;

        // Güneş sayacı varsa o yönetir (SureBitti → OyunuBitir)
        if (gunesSayac != null)
            return;

        kalanSure -= Time.deltaTime;
        if (kalanSure < 0f) kalanSure = 0f;
        SureYazisiniGuncelle();

        if (kalanSure <= 0f && !islemYapiliyor)
            OyunuBitir();
    }

    /// <summary>Bitiş panelinden oyunu sıfırlayıp yeniden başlar.</summary>
    public void TekrarOyna()
    {
        StopAllCoroutines();
        if (OgreticiYoneticisi.Instance != null) OgreticiYoneticisi.Instance.Durdur();
        SecenekleriTemizle();

        if (bitisPaneli != null)
            bitisPaneli.SetActive(false);

        DuraklatmaMenusu.ButonuGoster();
        OyunHudunuAyarla(true);

        oyunBitti = false;
        islemYapiliyor = false;
        sureAkiyor = false;
        dogruSayisi = 0;
        kalanSure = oyunSuresi;

        if (skorYoneticisi != null)
            skorYoneticisi.SkoruSifirla();

        if (gunesSayac != null)
        {
            gunesSayac.gameObject.SetActive(true);
            gunesSayac.SureBitti = OyunuBitir;
            gunesSayac.Durdur();
        }

        gunesYenidenBaslat = true;
        SureYazisiniGuncelle();
        if (OyunKarakteri.Instance != null)
            OyunKarakteri.Instance.NormalPoz();
        StartCoroutine(OyunBaslat());
    }

    /// <summary>Yeni rastgele soru: 1 doğru + 3 çeldirici → 4 slot.</summary>
    public void YeniSoru()
    {
        if (oyunBitti || kalanSure <= 0f)
        {
            if (!oyunBitti) OyunuBitir();
            return;
        }

        if (soruSecici == null)
        {
            Debug.LogWarning("HarfSecmeYoneticisi: soruSecici atanmamış.");
            return;
        }

        aktifHarf = soruSecici.YeniHarfSec();
        if (aktifHarf == null)
        {
            Debug.LogWarning("HarfSecmeYoneticisi: harf seçilemedi.");
            return;
        }

        if (buyukHarf != null)
        {
            buyukHarf.text = aktifHarf.harf.ToString();
            buyukHarf.color = Color.white;
            buyukHarf.fontSize = 160f;
            buyukHarf.fontStyle = FontStyles.Bold;
            buyukHarf.enableAutoSizing = false;
            buyukHarf.alignment = TextAlignmentOptions.Center;
            FontuUygula(buyukHarf);
            OyunFontu.Kontur(buyukHarf, 0.30f, new Color32(15, 25, 70, 255));
            BuyukHarfPariltisiniGarantiEt();
        }

        if (soruBaslikYazisi != null)
            soruBaslikYazisi.text = soruBaslikMetni;

        // Soru harfi sesi bir kez (clip yoksa sessiz)
        if (SesYoneticisi.Instance != null)
            SesYoneticisi.Instance.HarfSesiCal(aktifHarf.harf);

        StartCoroutine(SecenekleriYerlestir());
    }

    /// <summary>Büyük harfe dokununca harf sesini yeniden çalar; balonlar kilitliyken (yükseliş, öğretici, geri bildirim) kabul etmez.</summary>
    public bool SoruyuTekrarla()
    {
        if (oyunBitti || islemYapiliyor || aktifHarf == null)
            return false;
        if (SesYoneticisi.Instance != null && SesYoneticisi.Instance.HarfSesiCaliyor)
            return false;

        if (SesYoneticisi.Instance != null)
            SesYoneticisi.Instance.HarfSesiCal(aktifHarf.harf);
        return true;
    }

    /// <summary>Seçenek tıklanınca; hedef = tik/çarpı konumu (obje).</summary>
    public void SecenekSecildi(bool dogruMu, Sprite secilenResim = null, Transform hedef = null)
    {
        if (oyunBitti || islemYapiliyor || kalanSure <= 0f) return;

        sonTiklananHedef = hedef;
        if (dogruMu)
            StartCoroutine(DogruCevapSureci(secilenResim));
        else
            StartCoroutine(YanlisCevapSureci());
    }

    /// <summary>Ana menü sahnesine döner; menü müziği sceneLoaded ile gelir.</summary>
    public void AnaMenuyeDon()
    {
        if (string.IsNullOrEmpty(anaMenuSahneAdi)) return;
        SahneGecisi.Git(anaMenuSahneAdi);
    }

    /// <summary>Sonraki seviye; L2’de geçici olarak LevelEkranı.</summary>
    public void SonrakiSeviyeyeGit()
    {
        if (string.IsNullOrEmpty(sonrakiSahneAdi)) return;
        SahneGecisi.Git(sonrakiSahneAdi);
    }

    IEnumerator SecenekleriYerlestir()
    {
        islemYapiliyor = true;
        SecenekleriTemizle();
        SlotlariEkranaGoreAyarla();

        List<SecenekVerisi> liste = SecenekListesiOlustur();
        if (liste.Count == 0)
        {
            islemYapiliyor = false;
            yield break;
        }

        Karistir(liste);
        List<Sprite> balonSpritelari = RastgeleBalonlar(liste.Count);

        List<SecenekBalonu> balonlar = new List<SecenekBalonu>();
        List<Vector2> hedefler = new List<Vector2>();

        for (int i = 0; i < liste.Count && i < secenekPozisyonlari.Length; i++)
        {
            Transform slot = secenekPozisyonlari[i];
            if (slot == null || secenekPrefab == null) continue;

            GameObject go = Instantiate(secenekPrefab, slot);
            go.SetActive(true);
            go.name = "Secenek_" + i;

            SecenekBalonu balon = go.GetComponent<SecenekBalonu>();
            if (balon == null)
                balon = go.AddComponent<SecenekBalonu>();

            // Her seçenek farklı, rastgele bir balon
            if (i < balonSpritelari.Count)
                balon.BalonGorseliniAyarla(balonSpritelari[i]);

            // Önce boyutu slot’a oturt, sonra animasyon Y’si
            balon.YerlesimiDuzenle(true);
            balon.Ayarla(liste[i].resim, liste[i].harf, aktifHarf.harf);
            balon.TiklamayiAyarla(false);
            balonlar.Add(balon);

            RectTransform rt = go.GetComponent<RectTransform>();
            Vector2 hedef = Vector2.zero;
            if (rt != null)
            {
                hedefler.Add(hedef);
                float hizFarki = Random.Range(0.85f, 1.15f);
                rt.anchoredPosition = new Vector2(0f, -yukselmeOfsetY * hizFarki);
            }
            else
            {
                hedefler.Add(Vector2.zero);
            }

            aktifSecenekler.Add(go);
        }

        // Bir frame bekle — layout rect güncellensin, obje merkezlensin
        yield return null;
        for (int i = 0; i < balonlar.Count; i++)
            balonlar[i].YerlesimiDuzenle(false);

        float sure = yukselmeSuresi;
        float t = 0f;
        while (t < sure)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / sure);
            float s = u * u * (3f - 2f * u);
            for (int i = 0; i < aktifSecenekler.Count; i++)
            {
                RectTransform rt = aktifSecenekler[i].GetComponent<RectTransform>();
                if (rt == null) continue;
                float basY = -yukselmeOfsetY;
                rt.anchoredPosition = new Vector2(hedefler[i].x, Mathf.Lerp(basY, hedefler[i].y, s));
            }
            yield return null;
        }

        for (int i = 0; i < aktifSecenekler.Count; i++)
        {
            RectTransform rt = aktifSecenekler[i].GetComponent<RectTransform>();
            if (rt != null) rt.anchoredPosition = hedefler[i];
        }

        // Öğretici: sahne açılışındaki ilk soruda (Tekrar'da gösterilmez). Süre ondan sonra başlar;
        // balonlar öğretici boyunca tıklanamaz.
        if (!ogreticiGosterildi)
        {
            ogreticiGosterildi = true;
            for (int i = 0; i < balonlar.Count; i++)
            {
                if (balonlar[i] != null && balonlar[i].DogruSecenekMi())
                {
                    yield return OgreticiYoneticisi.GarantiEt().Oynat(
                        OgreticiAdimi.Dokun(OgreticiYoneticisi.EkranNoktasi(balonlar[i].gameObject)));
                    break;
                }
            }
        }

        for (int i = 0; i < balonlar.Count; i++)
        {
            balonlar[i].YerlesimiDuzenle(true);
            balonlar[i].TiklamayiAyarla(true);
        }

        islemYapiliyor = false;
        // Balonlar hazır — süre / güneş artık aksın
        if (!oyunBitti)
        {
            sureAkiyor = true;
            if (gunesSayac != null)
            {
                if (gunesSayac.SureBitti == null)
                    gunesSayac.SureBitti = OyunuBitir;

                if (gunesYenidenBaslat)
                {
                    gunesSayac.Baslat();
                    gunesYenidenBaslat = false;
                }
                else
                {
                    gunesSayac.DevamEt();
                }
            }
        }
    }

    // Inspector listesi boşsa kullanılan balonlar (GorselKatalogu oyuncu derlemesinde de bulur)
    static readonly string[] VarsayilanBalonYollari =
    {
        "Assets/_Art/Bolum2/Balon/Balon_05.png",
        "Assets/_Art/Bolum2/Balon/Balon_06.png",
        "Assets/_Art/Bolum2/Balon/Balon_07.png",
        "Assets/_Art/Bolum2/Balon/Balon_08.png",
        "Assets/_Art/Bolum1/Balon/Balon_01.png",
        "Assets/_Art/Bolum1/Balon/Balon_02.png",
        "Assets/_Art/Bolum1/Balon/Balon_03.png",
        "Assets/_Art/Bolum1/Balon/Balon_04.png",
    };

    /// <summary>Balon havuzundan karıştırılmış, birbirinden farklı <paramref name="adet"/> balon.</summary>
    List<Sprite> RastgeleBalonlar(int adet)
    {
        if (balonGorselleri == null || balonGorselleri.Length == 0)
        {
            List<Sprite> yuklenen = new List<Sprite>();
            for (int i = 0; i < VarsayilanBalonYollari.Length; i++)
            {
                Sprite s = GorselKatalogu.SpriteBul(VarsayilanBalonYollari[i]);
                if (s != null) yuklenen.Add(s);
            }
            balonGorselleri = yuklenen.ToArray();
        }

        List<Sprite> havuz = new List<Sprite>();
        for (int i = 0; i < balonGorselleri.Length; i++)
        {
            if (balonGorselleri[i] != null && !havuz.Contains(balonGorselleri[i]))
                havuz.Add(balonGorselleri[i]);
        }
        Karistir(havuz);

        // Havuz adetten küçükse tekrar eder (yine karışık)
        List<Sprite> sonuc = new List<Sprite>(adet);
        for (int i = 0; i < adet && havuz.Count > 0; i++)
            sonuc.Add(havuz[i % havuz.Count]);
        return sonuc;
    }

    List<SecenekVerisi> SecenekListesiOlustur()
    {
        List<SecenekVerisi> sonuc = new List<SecenekVerisi>(4);

        if (aktifHarf.dogruObjeler == null || aktifHarf.dogruObjeler.Length == 0)
        {
            Debug.LogWarning("Aktif harfin dogruObjeler listesi boş: " + aktifHarf.harf);
            return sonuc;
        }

        // 1 doğru
        Sprite dogruSprite = aktifHarf.dogruObjeler[Random.Range(0, aktifHarf.dogruObjeler.Length)];
        sonuc.Add(new SecenekVerisi(dogruSprite, aktifHarf.harf));

        // 3 çeldirici
        List<HarfObjeVerisi> digerler = new List<HarfObjeVerisi>();
        if (soruSecici != null && soruSecici.tumHarfler != null)
        {
            for (int i = 0; i < soruSecici.tumHarfler.Length; i++)
            {
                HarfObjeVerisi h = soruSecici.tumHarfler[i];
                if (h == null || h == aktifHarf) continue;
                if (h.dogruObjeler == null || h.dogruObjeler.Length == 0) continue;
                digerler.Add(h);
            }
        }
        Karistir(digerler);

        for (int i = 0; i < digerler.Count && sonuc.Count < 4; i++)
        {
            Sprite s = digerler[i].dogruObjeler[Random.Range(0, digerler[i].dogruObjeler.Length)];
            sonuc.Add(new SecenekVerisi(s, digerler[i].harf));
        }

        return sonuc;
    }

    IEnumerator DogruCevapSureci(Sprite secilenResim)
    {
        islemYapiliyor = true;
        sureAkiyor = false;
        if (gunesSayac != null)
            gunesSayac.Duraklat();

        dogruSayisi++;

        if (skorYoneticisi != null)
            skorYoneticisi.DogruPuanEkle();

        // Doğru obje adı sesi (elma_0 → elma eşleşir; yoksa sessiz)
        float objeSure = 0f;
        if (SesYoneticisi.Instance != null && secilenResim != null)
            objeSure = SesYoneticisi.Instance.ObjeSesiCal(secilenResim);

        float geriSure = 1.5f;
        if (geriBildirim != null)
        {
            geriSure = geriBildirim.gosterimSuresi;
            geriBildirim.DogruGoster(sonTiklananHedef);
            geriBildirim.SkorYazisiniGuncelle(dogruSayisi);
        }

        // Mutlu + zıpla
        if (OyunKarakteri.Instance != null)
            OyunKarakteri.Instance.DogruTepki();

        SureYazisiniGuncelle();
        // 1) Obje / tik bitsin  2) Doğal nefes  3) Sonra yeni harf
        float icerikBitis = Mathf.Max(objeSure, geriSure, 1.2f);
        yield return new WaitForSeconds(icerikBitis);
        yield return new WaitForSeconds(sesArasiBosluk);

        if (oyunBitti)
            yield break;

        if (OyunKarakteri.Instance != null)
            OyunKarakteri.Instance.NormalPoz();

        // Güneş, yeni balonlar yerleşene kadar duraklatık kalır
        // Önce bayrağı bırak, sonra yeni soru: SecenekleriYerlestir bayrağı yeniden true yapar ve
        // balonlar yerleşip öğretici bitene kadar tutar. (Eski sıra YeniSoru sonrasında false yazıyordu:
        // yükseliş boyunca kilit kalkıyordu.) YeniSoru erken dönerse bayrak false kalır, oyun kilitlenmez.
        islemYapiliyor = false;
        YeniSoru();
    }

    IEnumerator YanlisCevapSureci()
    {
        islemYapiliyor = true;
        sureAkiyor = false;
        if (gunesSayac != null)
            gunesSayac.Duraklat();

        float geriSure = 0.6f;
        if (geriBildirim != null)
        {
            geriSure = Mathf.Max(0.6f, geriBildirim.gosterimSuresi);
            geriBildirim.YanlisGoster(sonTiklananHedef);
        }

        // Üzgün poz
        if (OyunKarakteri.Instance != null)
            OyunKarakteri.Instance.YanlisTepki();

        yield return new WaitForSeconds(geriSure);

        if (oyunBitti)
            yield break;

        if (OyunKarakteri.Instance != null)
            OyunKarakteri.Instance.NormalPoz();

        // Yanlışta aynı soru kalır — seçenekler yerinde
        if (gunesSayac != null)
            gunesSayac.DevamEt();
        sureAkiyor = true;

        islemYapiliyor = false;
    }

    void OyunuBitir()
    {
        if (oyunBitti) return;
        oyunBitti = true;
        islemYapiliyor = true;
        sureAkiyor = false;
        DuraklatmaMenusu.OyunuKapatti();
        StopAllCoroutines();
        if (OgreticiYoneticisi.Instance != null) OgreticiYoneticisi.Instance.Durdur();
        SecenekleriTemizle();

        if (gunesSayac != null)
            gunesSayac.Durdur();

        kalanSure = 0f;
        OyunHudunuAyarla(false);

        // Bitiş panelinde Level 2 müziği loop ile devam etsin
        if (SesYoneticisi.Instance != null)
            SesYoneticisi.Instance.OyunMuziginiSurdur();

        BitisPaneliniGoster();
    }

    /// <summary>L1 paritesi: tebrik + yıldız + Doğru: N + üç ikon buton.</summary>
    void BitisPaneliniGoster()
    {
        if (bitisPaneli != null)
        {
            bitisPaneli.SetActive(true);
            bitisPaneli.transform.SetAsLastSibling();
        }

        int yildiz = YildizHesaplayici.Hesapla(dogruSayisi);
        // Seviye 2 en iyi yıldızını kalıcı kaydet
        SeviyeIlerleme.KaydetYildiz(2, yildiz);

        // ≥2 yıldızda kutlama zıplaması; aksi halde nötr poz
        if (OyunKarakteri.Instance != null)
        {
            if (yildiz >= 2)
                OyunKarakteri.Instance.DogruTepki();
            else
                OyunKarakteri.Instance.NormalPoz();
        }

        if (bitisTebrikYazisi != null)
        {
            bitisTebrikYazisi.text = TebrikMetni(dogruSayisi, yildiz);
            bitisTebrikYazisi.gameObject.SetActive(true);
        }

        if (bitisSkorYazisi != null)
        {
            bitisSkorYazisi.text = "Doğru: " + dogruSayisi;
            bitisSkorYazisi.gameObject.SetActive(true);
        }

        if (bitisYildizlari != null)
        {
            // Yanan: kendi renkleri; sönük: küçük koyu siluet (yalnız renge bağlı değil) [UX-20]
            SonucKarti.YildizlariBoya(bitisYildizlari, yildiz);
            // Konturlar gösterirken: sahnedeki kartta font ataması önceki konturu sıfırlayabiliyor
            SonucKarti.KonturlariUygula(bitisTebrikYazisi, bitisSkorYazisi);

            // Yıldızlar sırayla büyür, her birinde patlama; 2+ yıldızda konfeti
            EfektYoneticisi efekt = EfektYoneticisi.GarantiEt();
            if (efekt != null)
                efekt.YildizKutlamasi(bitisYildizlari, yildiz);
        }

        // Butonlar görünür kalsın (sahne/kurucu pasif bıraktıysa)
        if (anaMenuButonu != null)
            anaMenuButonu.gameObject.SetActive(true);
        // 0 yıldız: Sonraki gizli, Tekrar öne çıkar
        SonucButonlari.Ayarla(tekrarDeneButonu, sonrakiLevelButonu,
            YildizHesaplayici.SeviyeGecildiMi(yildiz));
    }

    void SecenekleriTemizle()
    {
        // Tik/çarpı balonun çocuğu olarak taşınır: balonlarla birlikte yok olmasın diye önce geri al
        if (geriBildirim != null)
            geriBildirim.GizleHepsi();

        for (int i = 0; i < aktifSecenekler.Count; i++)
        {
            if (aktifSecenekler[i] != null)
                Destroy(aktifSecenekler[i]);
        }
        aktifSecenekler.Clear();
    }

    void SureYazisiniGuncelle()
    {
        if (sureYazisi == null) return;
        // Güneş varken yalnızca doğru sayısı (okunaklı varsayılan font)
        if (gunesSayac != null)
        {
            sureYazisi.text = "Doğru: " + dogruSayisi;
            return;
        }

        int sn = Mathf.CeilToInt(kalanSure);
        sureYazisi.text = string.Format("{0:00}:{1:00}   Doğru: {2}", sn / 60, sn % 60, dogruSayisi);
    }

    /// <summary>Skora göre kısa tebrik (0 doğru → teşvik; L1 ile aynı).</summary>
    string TebrikMetni(int dogru, int yildiz)
    {
        if (dogru <= 0) return "Tekrar dene!";
        if (yildiz >= 3) return "Süper!";
        if (yildiz == 2) return "Aferin!";
        return "Güzel!";
    }

    /// <summary>Güneş / doğru HUD + soru parıltıları bitişte gizlenir.</summary>
    void OyunHudunuAyarla(bool acik)
    {
        if (gunesSayac != null)
            gunesSayac.gameObject.SetActive(acik);
        if (sureYazisi != null)
            sureYazisi.gameObject.SetActive(acik);
        if (soruBaslikYazisi != null)
            soruBaslikYazisi.gameObject.SetActive(acik);
        if (buyukHarf != null)
            buyukHarf.gameObject.SetActive(acik);

        // Soru paneli / halo / ambient sparkle bitişte kalmasın
        Transform hudParent = null;
        if (buyukHarf != null)
            hudParent = buyukHarf.transform.parent;
        else if (soruBaslikYazisi != null)
            hudParent = soruBaslikYazisi.transform.parent;

        if (hudParent != null)
        {
            Transform soruPanel = hudParent.Find("SoruPanel");
            if (soruPanel != null)
                soruPanel.gameObject.SetActive(false);

            Transform band = hudParent.Find("SoruBaslikBand");
            if (band != null)
                band.gameObject.SetActive(acik);

            Transform halo = hudParent.Find("BuyukHarfPariltisi");
            if (halo != null)
                halo.gameObject.SetActive(acik);

            Transform ortam = hudParent.Find("BuyukHarfOrtam");
            if (ortam != null)
            {
                ortam.gameObject.SetActive(acik);
                if (!acik)
                {
                    ParticleSystem ps = ortam.GetComponentInChildren<ParticleSystem>(true);
                    if (ps != null)
                        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }
            }
        }
    }

    void Karistir<T>(List<T> liste)
    {
        for (int i = liste.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            T tmp = liste[i];
            liste[i] = liste[j];
            liste[j] = tmp;
        }
    }

    // İç seçenek kaydı
    private struct SecenekVerisi
    {
        public Sprite resim;
        public char harf;
        public SecenekVerisi(Sprite r, char h)
        {
            resim = r;
            harf = h;
        }
    }
}
