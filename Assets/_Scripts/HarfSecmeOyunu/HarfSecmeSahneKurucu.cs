using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Inspector bağları eksikse Play'de Canvas / slot / prefab / harf verisini kurar.
/// Ortak sözleşme: GunesSayac, TekrarOyna, dogruPuan=1, check/x, SesYoneticisi.
/// </summary>
[DefaultExecutionOrder(-50)]
public class HarfSecmeSahneKurucu : MonoBehaviour
{
    private const string GunesYolu = "Assets/_Art/Bolum1/UI/güneş.jpeg";
    private const string IsinYolu = "Assets/_Art/Bolum1/UI/ışın.jpeg";
    private const string TekrarDeneYolu = "Assets/_Art/Bolum2/UI/Tekrar_Dene_Mavi.png";
    // Level 1 bitiş ekranındaki turuncu yeniden dene
    private const string TekrarDeneTuruncuYolu = "Assets/_Art/Bolum1/UI/Tekrar_Dene_Turuncu.png";
    private const string SonrakiIkonYolu = "Assets/_Art/Avatar/UI/ui_icon_sag_ok.png";
    private const string DogruIkonYolu = "Assets/_Art/Bolum2/UI/correct_check.png";
    private const string YanlisIkonYolu = "Assets/_Art/Bolum2/UI/wrong_x.png";
    private const string YildizYolu = "Assets/_Art/Bolum2/UI/Dogru_Yildiz.png";
    // Bitiş satırı: Yan ikonlar soft, Yeniden Dene dominant (L1 ile aynı)
    private const float BitisIkonYanBoy = 110f;
    private const float BitisIkonTekrarBoy = 140f;

    // UI Image sprite'sız çizilmez; 1×1 beyaz kare önbelleği
    static Sprite doluBeyazSprite;

    public HarfSecmeYoneticisi yonetici;

    void Awake()
    {
        if (yonetici == null)
            yonetici = GetComponent<HarfSecmeYoneticisi>();
        if (yonetici == null)
            yonetici = gameObject.AddComponent<HarfSecmeYoneticisi>();

        // Clip'li ses yöneticisi + Level 2 müziği
        SesYoneticisi ses = SesYoneticisi.GarantiEt();
        if (ses != null)
            ses.SahneMuziginiAyarla("HarfSecmeOyunu");

        // Seçili karakter (sağ alt) + DDOL büyük avatar gizle
        AvatarYoneticisiniGarantiEt();
        SecimAvatariniGizle();
        OyunKarakteri.GarantiEt(Camera.main);

        // Tam kurulum gerekiyorsa
        bool eksik = yonetici.secenekPrefab == null ||
            yonetici.secenekPozisyonlari == null ||
            yonetici.secenekPozisyonlari.Length != 4 ||
            yonetici.secenekPozisyonlari[0] == null ||
            yonetici.soruSecici == null ||
            yonetici.soruSecici.tumHarfler == null ||
            yonetici.soruSecici.tumHarfler.Length == 0;

        if (eksik)
            Kur();

        // Her durumda parite parçalarını tamamla
        PariteyiGarantiEt();
    }

    // PlayerPrefs'li AvatarYoneticisi yoksa oluştur
    void AvatarYoneticisiniGarantiEt()
    {
        if (AvatarYoneticisi.Instance != null)
            return;

        AvatarYoneticisi mevcut = FindAnyObjectByType<AvatarYoneticisi>();
        if (mevcut != null)
            return;

        GameObject go = new GameObject("AvatarYoneticisi");
        go.AddComponent<AvatarYoneticisi>();
    }

    // Karakter ekranından gelen büyük AvatarGorunumu'yu kapat
    void SecimAvatariniGizle()
    {
        AvatarYoneticisi yon = AvatarYoneticisi.Instance;
        if (yon == null)
            return;

        AvatarGorunumu[] list = yon.GetComponentsInChildren<AvatarGorunumu>(true);
        for (int i = 0; i < list.Length; i++)
        {
            if (list[i] != null)
                list[i].gameObject.SetActive(false);
        }
    }

    void Kur()
    {
        // Ortak bileşenler
        SoruSecici soru = yonetici.soruSecici != null ? yonetici.soruSecici : gameObject.AddComponent<SoruSecici>();
        SkorYoneticisi skor = yonetici.skorYoneticisi != null ? yonetici.skorYoneticisi : gameObject.AddComponent<SkorYoneticisi>();
        GeriBildirimYoneticisi geri = yonetici.geriBildirim != null ? yonetici.geriBildirim : gameObject.AddComponent<GeriBildirimYoneticisi>();
        skor.dogruPuan = 1;

        HarfObjeVerisi[] harfler = Resources.LoadAll<HarfObjeVerisi>("Harfler");
        if (harfler == null || harfler.Length == 0)
            Debug.LogWarning("HarfSecmeSahneKurucu: Resources/Harfler boş. Editor menüsünü çalıştırın veya Resources'a asset koyun.");
        else
            soru.tumHarfler = harfler;

        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        Canvas canvas = SahneGecisi.OyunCanvasiniBul();
        GameObject canvasGo;
        if (canvas == null)
        {
            canvasGo = new GameObject("HarfCanvas");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();
        }
        else
        {
            canvasGo = canvas.gameObject;
        }

        TextMeshProUGUI buyuk = Tmp(canvasGo.transform, "BuyukHarf", "A", 190, new Vector2(0, 400));
        TextMeshProUGUI baslik = Tmp(canvasGo.transform, "SoruBaslik", "Hangisinin baş harfi", 52, new Vector2(0, 500));
        TextMeshProUGUI sure = Tmp(canvasGo.transform, "SureYazisi", "Doğru: 0", 40, new Vector2(-200, 480));
        baslik.fontStyle = FontStyles.Bold;
        baslik.color = Color.white;
        sure.color = Color.white;

        // Tik / çarpı sprite'ları
        GameObject dogruFb = FeedbackImage(canvasGo.transform, "DogruFB", DogruIkonYolu);
        GameObject yanlisFb = FeedbackImage(canvasGo.transform, "YanlisFB", YanlisIkonYolu);
        dogruFb.SetActive(false);
        yanlisFb.SetActive(false);
        geri.dogruGorsel = dogruFb;
        geri.yanlisGorsel = yanlisFb;
        geri.skorYazisi = sure;

        Transform[] slotlar = new Transform[4];
        float[] xs = { -540f, -180f, 180f, 540f };
        for (int i = 0; i < 4; i++)
        {
            GameObject slot = new GameObject("SecenekPozisyon" + (i + 1), typeof(RectTransform));
            slot.transform.SetParent(canvasGo.transform, false);
            RectTransform rt = slot.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(xs[i], -80f);
            rt.sizeDelta = new Vector2(380f, 450f);
            slotlar[i] = slot.transform;
        }

        // Tam ekran yumuşak dim + Level 1 tarzı kutlama kartı
        GameObject bitis = Panel(canvasGo.transform, "BitisPaneli", new Color(0.08f, 0.1f, 0.18f, 0.50f));
        RectTransform brt = bitis.GetComponent<RectTransform>();
        brt.anchorMin = Vector2.zero;
        brt.anchorMax = Vector2.one;
        brt.offsetMin = Vector2.zero;
        brt.offsetMax = Vector2.zero;
        Image bitisImg = bitis.GetComponent<Image>();
        bitisImg.sprite = DoluBeyazSprite();
        bitisImg.type = Image.Type.Simple;
        bitisImg.color = new Color(0.08f, 0.1f, 0.18f, 0.50f);
        bitisImg.raycastTarget = true;
        BitisKartiniLevel1TarziKur(bitis);
        bitis.SetActive(false);

        GameObject prefab = SecenekPrefabOlustur(transform);

        yonetici.soruSecici = soru;
        yonetici.skorYoneticisi = skor;
        yonetici.geriBildirim = geri;
        yonetici.secenekPrefab = prefab;
        yonetici.secenekPozisyonlari = slotlar;
        yonetici.buyukHarf = buyuk;
        yonetici.soruBaslikYazisi = baslik;
        yonetici.sureYazisi = sure;
        yonetici.soruFontu = Resources.Load<TMP_FontAsset>("Fonts/SoruFontu");
        yonetici.bitisPaneli = bitis;
        yonetici.anaMenuSahneAdi = "LevelEkranı";
        yonetici.sonrakiSahneAdi = "LevelEkranı";
    }

    /// <summary>Sahne kısmen kurulu olsa bile güneş / bitiş / feedback tamamlar.</summary>
    void PariteyiGarantiEt()
    {
        if (yonetici.skorYoneticisi != null)
            yonetici.skorYoneticisi.dogruPuan = 1;

        yonetici.oyunSuresi = 60f;

        Canvas canvas = SahneGecisi.OyunCanvasiniBul();
        if (canvas == null)
            return;

        Transform canvasT = canvas.transform;

        // Güneş sayacı (15×4s = 60 sn)
        if (yonetici.gunesSayac == null)
        {
            Transform mevcut = canvasT.Find("GunesSayac");
            if (mevcut != null)
                yonetici.gunesSayac = mevcut.GetComponent<GunesSayac>();
            else
                yonetici.gunesSayac = GunesSayaciniKur(canvasT);
        }

        if (yonetici.gunesSayac != null)
        {
            // Işın sayısı kaç olursa olsun tur 60 saniye
            yonetici.oyunSuresi = 60f;
            int adet = yonetici.gunesSayac.isinlar != null ? yonetici.gunesSayac.isinlar.Length : 0;
            if (adet < 1)
            {
                adet = 15;
            }

            yonetici.gunesSayac.isinSuresi = 60f / adet;
            // Var olan sayaç da sol üste gelsin
            GunesSayaciniSolaAl(yonetici.gunesSayac.GetComponent<RectTransform>());
        }

        DuraklatmaMenusu.Kur(
            canvasT,
            new Color(0.35f, 0.55f, 0.95f, 1f),
            ArtSpriteYukle(TekrarDeneYolu),
            yonetici.TekrarOyna,
            yonetici.AnaMenuyeDon);

        // Bitiş paneli ÖNCE kurulsun — outline NRE sonrası hiç çalışmıyordu
        BitisPaneliniPariteKur(canvasT);

        // Doğru sayacı güneşin sağında, sol yarıda (mm:ss yok; SoruFontu Türkçe bozar)
        if (yonetici.sureYazisi != null && yonetici.gunesSayac != null)
        {
            yonetici.sureYazisi.text = "Doğru: 0";
            RectTransform srt = yonetici.sureYazisi.rectTransform;
            srt.anchorMin = srt.anchorMax = srt.pivot = new Vector2(0f, 1f);
            srt.anchoredPosition = new Vector2(360f, -24f);
            srt.sizeDelta = new Vector2(280f, 64f);
            yonetici.sureYazisi.fontSize = 40f;
            yonetici.sureYazisi.fontStyle = FontStyles.Bold;
            yonetici.sureYazisi.color = Color.white;
            yonetici.sureYazisi.alignment = TextAlignmentOptions.Left;
            yonetici.sureYazisi.textWrappingMode = TextWrappingModes.NoWrap;
            yonetici.sureYazisi.font = TMP_Settings.defaultFontAsset;
            // outlineWidth NRE verebilir — güvenli yol
            KonturUygula(yonetici.sureYazisi, 0.2f, new Color32(20, 30, 60, 255));
            if (yonetici.geriBildirim != null)
                yonetici.geriBildirim.skorYazisi = yonetici.sureYazisi;
        }

        if (yonetici.tekrarDeneButonu != null &&
            yonetici.tekrarDeneButonu.GetComponent<ButonTiklamaSesi>() == null)
        {
            yonetici.tekrarDeneButonu.gameObject.AddComponent<ButonTiklamaSesi>();
        }

        // Geri bildirim sprite’ları — sahne GUID kırık olsa bile Bolum2 path
        if (yonetici.geriBildirim != null)
        {
            if (yonetici.geriBildirim.dogruGorsel == null)
            {
                Transform t = canvasT.Find("DogruGeriBildirim");
                if (t != null) yonetici.geriBildirim.dogruGorsel = t.gameObject;
            }

            if (yonetici.geriBildirim.yanlisGorsel == null)
            {
                Transform t = canvasT.Find("YanlisGeriBildirim");
                if (t != null) yonetici.geriBildirim.yanlisGorsel = t.gameObject;
            }

            yonetici.geriBildirim.dogruGorsel = FeedbackIkonunuGarantiEt(
                canvasT, yonetici.geriBildirim.dogruGorsel, "DogruGeriBildirim", DogruIkonYolu);
            yonetici.geriBildirim.yanlisGorsel = FeedbackIkonunuGarantiEt(
                canvasT, yonetici.geriBildirim.yanlisGorsel, "YanlisGeriBildirim", YanlisIkonYolu);
            yonetici.geriBildirim.gosterimSuresi = 1.5f;

            Transform tikParent = yonetici.geriBildirim.dogruGorsel != null
                ? yonetici.geriBildirim.dogruGorsel.transform
                : yonetici.geriBildirim.transform;
            OrtamPariltilari.DogruBurstGarantiEt(tikParent, yonetici.geriBildirim);
        }
    }

    /// <summary>
    /// Sahne hâlâ eski düz paneli tutuyor (yalnız Süper!); her Play'de L1 kartına zorla çevir.
    /// </summary>
    void BitisPaneliniPariteKur(Transform canvasT)
    {
        GameObject panel = yonetici.bitisPaneli;
        if (panel == null)
        {
            Transform t = canvasT.Find("BitisPaneli");
            if (t != null) panel = t.gameObject;
        }

        if (panel == null)
        {
            panel = new GameObject("BitisPaneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(canvasT, false);
        }

        RectTransform pRt = panel.GetComponent<RectTransform>();
        pRt.anchorMin = Vector2.zero;
        pRt.anchorMax = Vector2.one;
        pRt.offsetMin = Vector2.zero;
        pRt.offsetMax = Vector2.zero;

        Image perde = panel.GetComponent<Image>();
        if (perde == null) perde = panel.AddComponent<Image>();
        // Sprite yoksa Unity Image hiç çizmez → boş/beyaz “yalnız Süper!” ekranı
        perde.sprite = DoluBeyazSprite();
        perde.type = Image.Type.Simple;
        // Yumuşak dim — sahne tamamen kararmasın
        perde.color = new Color(0.08f, 0.1f, 0.18f, 0.50f);
        perde.raycastTarget = true;

        // Eski çocukları sil (BitisTebrik düz panel, eksik butonlar vb.)
        for (int i = panel.transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(panel.transform.GetChild(i).gameObject);

        BitisKartiniLevel1TarziKur(panel);
        panel.SetActive(false);
        yonetici.bitisPaneli = panel;
        yonetici.anaMenuSahneAdi = "LevelEkranı";
        yonetici.sonrakiSahneAdi = "LevelEkranı";
    }

    /// <summary>1×1 opak beyaz sprite (UI Image için).</summary>
    static Sprite DoluBeyazSprite()
    {
        if (doluBeyazSprite != null)
            return doluBeyazSprite;

        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply(false, true);
        doluBeyazSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        doluBeyazSprite.name = "DoluBeyazUI";
        return doluBeyazSprite;
    }

    /// <summary>BitisKart + üç ikon + skor + 3 yıldız var mı?</summary>
    static bool BitisKartGecerliMi(GameObject panel)
    {
        if (panel == null) return false;
        Transform kart = panel.transform.Find("BitisKart");
        if (kart == null) return false;
        if (kart.Find("BitisTebrik") == null) return false;
        if (kart.Find("BitisSkor") == null) return false;
        Transform yildizlar = kart.Find("Yildizlar");
        if (yildizlar == null || yildizlar.childCount < 3) return false;
        Transform btnSatir = kart.Find("ButonSatiri");
        if (btnSatir == null) return false;
        if (btnSatir.Find("TekrarDene") == null) return false;
        if (btnSatir.Find("AnaMenuButon") == null && btnSatir.Find("AnaMenu") == null) return false;
        if (btnSatir.Find("SonrakiLevel") == null) return false;
        return true;
    }

    /// <summary>Mevcut BitisKart çocuklarından yönetici ref'lerini doldurur.</summary>
    bool BitisRefleriniBagla(GameObject panel)
    {
        Transform kart = panel.transform.Find("BitisKart");
        if (kart == null) return false;

        TextMeshProUGUI tebrik = kart.Find("BitisTebrik") != null
            ? kart.Find("BitisTebrik").GetComponent<TextMeshProUGUI>()
            : null;
        TextMeshProUGUI skor = kart.Find("BitisSkor") != null
            ? kart.Find("BitisSkor").GetComponent<TextMeshProUGUI>()
            : null;

        Transform yildizGrup = kart.Find("Yildizlar");
        Image[] yildizlar = new Image[3];
        if (yildizGrup != null)
        {
            for (int i = 0; i < 3; i++)
            {
                Transform yt = yildizGrup.Find("Yildiz" + (i + 1));
                if (yt != null)
                    yildizlar[i] = yt.GetComponent<Image>();
            }
        }

        Transform btnSatir = kart.Find("ButonSatiri");
        Button tekrar = null;
        Button anaMenu = null;
        Button sonraki = null;
        if (btnSatir != null)
        {
            Transform tekrarT = btnSatir.Find("TekrarDene");
            Transform anaT = btnSatir.Find("AnaMenuButon");
            if (anaT == null) anaT = btnSatir.Find("AnaMenu");
            Transform sonrakiT = btnSatir.Find("SonrakiLevel");
            if (tekrarT != null) tekrar = tekrarT.GetComponent<Button>();
            if (anaT != null) anaMenu = anaT.GetComponent<Button>();
            if (sonrakiT != null) sonraki = sonrakiT.GetComponent<Button>();
        }

        if (tebrik == null || skor == null || tekrar == null || anaMenu == null || sonraki == null)
            return false;
        for (int i = 0; i < 3; i++)
        {
            if (yildizlar[i] == null)
                return false;
        }

        // Dinleyicileri her Play'de taze bağla
        tekrar.onClick.RemoveAllListeners();
        tekrar.onClick.AddListener(yonetici.TekrarOyna);
        anaMenu.onClick.RemoveAllListeners();
        anaMenu.onClick.AddListener(yonetici.AnaMenuyeDon);
        sonraki.onClick.RemoveAllListeners();
        sonraki.onClick.AddListener(yonetici.SonrakiSeviyeyeGit);
        if (tekrar.GetComponent<ButonTiklamaSesi>() == null)
            tekrar.gameObject.AddComponent<ButonTiklamaSesi>();
        if (anaMenu.GetComponent<ButonTiklamaSesi>() == null)
            anaMenu.gameObject.AddComponent<ButonTiklamaSesi>();
        if (sonraki.GetComponent<ButonTiklamaSesi>() == null)
            sonraki.gameObject.AddComponent<ButonTiklamaSesi>();

        yonetici.bitisPaneli = panel;
        yonetici.bitisTebrikYazisi = tebrik;
        yonetici.bitisSkorYazisi = skor;
        yonetici.bitisYildizlari = yildizlar;
        yonetici.anaMenuButonu = anaMenu;
        yonetici.tekrarDeneButonu = tekrar;
        yonetici.sonrakiLevelButonu = sonraki;
        return true;
    }

    /// <summary>Level 1 ile aynı bitiş kartı: soft elips, turuncu tebrik, yıldız, skor, butonlar.</summary>
    void BitisKartiniLevel1TarziKur(GameObject panel)
    {
        GameObject kart = new GameObject("BitisKart", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        kart.transform.SetParent(panel.transform, false);
        RectTransform kRt = kart.GetComponent<RectTransform>();
        kRt.anchorMin = kRt.anchorMax = kRt.pivot = new Vector2(0.5f, 0.5f);
        kRt.anchoredPosition = new Vector2(0f, 20f);
        kRt.sizeDelta = new Vector2(780f, 620f);
        Image kartImg = kart.GetComponent<Image>();
        // L1 ile aynı krem kutlama kartı
        kartImg.sprite = YumusakPariltiYardimcisi.ElipsSpriteAl();
        kartImg.type = Image.Type.Simple;
        kartImg.color = new Color(1f, 0.97f, 0.92f, 0.96f);
        kartImg.raycastTarget = false;

        // Turuncu-altın tebrik (L1 ile aynı) — outline EN SONDA (NRE kartı yarıda bırakmasın)
        TextMeshProUGUI tebrik = UiTmp(kart.transform, "BitisTebrik", "Süper!", 78f, new Vector2(0f, 210f), new Vector2(700f, 110f));
        tebrik.fontStyle = FontStyles.Bold;
        tebrik.alignment = TextAlignmentOptions.Center;
        tebrik.textWrappingMode = TextWrappingModes.NoWrap;
        tebrik.color = new Color(1f, 0.45f, 0.15f, 1f);
        tebrik.enableVertexGradient = true;
        tebrik.colorGradient = new VertexGradient(
            new Color32(255, 200, 40, 255),
            new Color32(255, 120, 40, 255),
            new Color32(255, 90, 50, 255),
            new Color32(255, 160, 30, 255));

        // Yıldız grubu
        GameObject yildizGrup = new GameObject("Yildizlar", typeof(RectTransform));
        yildizGrup.transform.SetParent(kart.transform, false);
        RectTransform ygRt = yildizGrup.GetComponent<RectTransform>();
        ygRt.anchorMin = ygRt.anchorMax = ygRt.pivot = new Vector2(0.5f, 0.5f);
        ygRt.anchoredPosition = new Vector2(0f, 70f);
        ygRt.sizeDelta = new Vector2(480f, 140f);

        Sprite yildizSp = ArtSpriteYukle(YildizYolu);
        Image[] yildizlar = new Image[3];
        float[] xPos = { -150f, 0f, 150f };
        for (int i = 0; i < 3; i++)
        {
            GameObject y = new GameObject("Yildiz" + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            y.transform.SetParent(yildizGrup.transform, false);
            RectTransform yrt = y.GetComponent<RectTransform>();
            yrt.anchorMin = yrt.anchorMax = yrt.pivot = new Vector2(0.5f, 0.5f);
            yrt.anchoredPosition = new Vector2(xPos[i], 0f);
            yrt.sizeDelta = new Vector2(120f, 120f);
            Image yi = y.GetComponent<Image>();
            yi.sprite = yildizSp;
            yi.preserveAspect = true;
            yi.color = new Color(0.55f, 0.55f, 0.6f, 0.5f);
            yildizlar[i] = yi;
        }

        TextMeshProUGUI bitisSkor = UiTmp(kart.transform, "BitisSkor", "Doğru: 0", 52f, new Vector2(0f, -40f), new Vector2(420f, 70f));
        bitisSkor.fontStyle = FontStyles.Bold;
        bitisSkor.textWrappingMode = TextWrappingModes.NoWrap;
        bitisSkor.color = new Color(0.2f, 0.35f, 0.55f, 1f);

        // Buton satırı — orta Yeniden Dene dominant (L1 ile aynı)
        GameObject btnSatir = new GameObject("ButonSatiri", typeof(RectTransform));
        btnSatir.transform.SetParent(kart.transform, false);
        RectTransform bsRt = btnSatir.GetComponent<RectTransform>();
        bsRt.anchorMin = bsRt.anchorMax = bsRt.pivot = new Vector2(0.5f, 0.5f);
        bsRt.anchoredPosition = new Vector2(0f, -180f);
        bsRt.sizeDelta = new Vector2(700f, 150f);

        Color turuncuTok = new Color(1f, 0.5f, 0.22f, 1f);
        Color turuncuSoft = new Color(1f, 0.62f, 0.38f, 1f);

        Button anaBtn = BitisIkonButonuKur(
            btnSatir.transform,
            "AnaMenu",
            -190f,
            turuncuSoft,
            null,
            "⌂",
            yonetici.AnaMenuyeDon,
            BitisIkonYanBoy);

        Button tekrarBtn = BitisIkonButonuKur(
            btnSatir.transform,
            "TekrarDene",
            0f,
            turuncuTok,
            ArtSpriteYukle(TekrarDeneTuruncuYolu),
            null,
            yonetici.TekrarOyna,
            BitisIkonTekrarBoy);

        Button sonrakiBtn = BitisIkonButonuKur(
            btnSatir.transform,
            "SonrakiLevel",
            190f,
            turuncuSoft,
            ArtSpriteYukle(SonrakiIkonYolu),
            "›",
            yonetici.SonrakiSeviyeyeGit,
            BitisIkonYanBoy);

        // Ref'leri outline'dan ÖNCE yaz — NRE olsa bile Inspector dolu kalsın
        yonetici.bitisPaneli = panel;
        yonetici.bitisTebrikYazisi = tebrik;
        yonetici.bitisSkorYazisi = bitisSkor;
        yonetici.bitisYildizlari = yildizlar;
        yonetici.anaMenuButonu = anaBtn;
        yonetici.tekrarDeneButonu = tekrarBtn;
        yonetici.sonrakiLevelButonu = sonrakiBtn;
        yonetici.anaMenuSahneAdi = "LevelEkranı";
        yonetici.sonrakiSahneAdi = "LevelEkranı";

        KonturUygula(tebrik, 0.28f, new Color32(80, 30, 10, 255));
        KonturUygula(bitisSkor, 0.15f, new Color32(255, 255, 255, 220));
    }

    // Bitiş satırı için daire ikon butonu (Tekrar büyük, yanlar soft — L1 ile aynı)
    Button BitisIkonButonuKur(
        Transform parent,
        string ad,
        float x,
        Color daireRenk,
        Sprite ikonSprite,
        string glyphFallback,
        UnityEngine.Events.UnityAction onClick,
        float boy)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, 0f);
        rt.sizeDelta = new Vector2(boy, boy);

        Image img = go.GetComponent<Image>();
        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;

        if (ikonSprite != null && ad == "TekrarDene")
        {
            img.sprite = ikonSprite;
            img.preserveAspect = true;
            img.color = Color.white;
        }
        else
        {
            img.sprite = YumusakPariltiYardimcisi.ElipsSpriteAl();
            img.type = Image.Type.Simple;
            img.color = daireRenk;

            if (ikonSprite != null)
            {
                GameObject ikonGo = new GameObject("Ikon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                ikonGo.transform.SetParent(go.transform, false);
                RectTransform iRt = ikonGo.GetComponent<RectTransform>();
                iRt.anchorMin = iRt.anchorMax = iRt.pivot = new Vector2(0.5f, 0.5f);
                iRt.anchoredPosition = Vector2.zero;
                iRt.sizeDelta = new Vector2(64f, 64f);
                Image iImg = ikonGo.GetComponent<Image>();
                iImg.sprite = ikonSprite;
                iImg.preserveAspect = true;
                iImg.color = Color.white;
                iImg.raycastTarget = false;
            }
            else if (!string.IsNullOrEmpty(glyphFallback))
            {
                TextMeshProUGUI yazi = UiTmp(
                    go.transform,
                    "Yazi",
                    glyphFallback,
                    56f,
                    Vector2.zero,
                    new Vector2(100f, 100f));
                yazi.fontStyle = FontStyles.Bold;
                yazi.color = Color.white;
                KonturUygula(yazi, 0.2f, new Color32(90, 30, 10, 255));
                yazi.raycastTarget = false;
            }
        }

        if (go.GetComponent<ButonTiklamaSesi>() == null)
            go.AddComponent<ButonTiklamaSesi>();
        btn.onClick.RemoveAllListeners();
        if (onClick != null)
            btn.onClick.AddListener(onClick);
        return btn;
    }

    // Mevcut FB Image'a sprite zorla ata; yoksa oluştur
    static GameObject FeedbackIkonunuGarantiEt(Transform canvasT, GameObject mevcut, string ad, string yol)
    {
        if (mevcut == null)
        {
            Transform t = canvasT.Find(ad);
            if (t != null) mevcut = t.gameObject;
        }

        Sprite sp = ArtSpriteYukle(yol);
        Image img = mevcut != null ? mevcut.GetComponent<Image>() : null;
        if (mevcut != null && img != null)
        {
            if (sp != null)
            {
                img.sprite = sp;
                img.preserveAspect = true;
                img.type = Image.Type.Simple;
                img.color = Color.white;
                img.enabled = true;
            }
            else
            {
                // Sprite yoksa renkli kare (beyaz boş kutu olmasın)
                img.sprite = null;
                img.color = ad.Contains("Yanlis") || ad.Contains("yanlis")
                    ? new Color(0.9f, 0.2f, 0.2f, 0.95f)
                    : new Color(0.2f, 0.85f, 0.35f, 0.95f);
            }

            RectTransform rt = mevcut.GetComponent<RectTransform>();
            if (rt != null)
                rt.sizeDelta = new Vector2(260f, 260f);

            mevcut.SetActive(false);
            return mevcut;
        }

        GameObject go = FeedbackImage(canvasT, ad, yol);
        go.SetActive(false);
        return go;
    }

    /// <summary>Güneş sayacını sol üste yaslar.</summary>
    static void GunesSayaciniSolaAl(RectTransform kokRt)
    {
        if (kokRt == null)
            return;

        kokRt.anchorMin = new Vector2(0f, 1f);
        kokRt.anchorMax = new Vector2(0f, 1f);
        kokRt.pivot = new Vector2(0f, 1f);
        kokRt.anchoredPosition = new Vector2(28f, -12f);
    }

    GunesSayac GunesSayaciniKur(Transform canvas)
    {
        GameObject kok = new GameObject("GunesSayac", typeof(RectTransform));
        kok.transform.SetParent(canvas, false);
        RectTransform kokRt = kok.GetComponent<RectTransform>();
        GunesSayaciniSolaAl(kokRt);
        kokRt.sizeDelta = new Vector2(320f, 320f);

        GunesSayac sayac = kok.AddComponent<GunesSayac>();
        Sprite gunesSp = SiyahligiSeffafYap(ArtSpriteYukle(GunesYolu));
        Sprite isinSp = SiyahligiSeffafYap(ArtSpriteYukle(IsinYolu));

        GameObject gunesGo = new GameObject("Gunes", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        gunesGo.transform.SetParent(kok.transform, false);
        RectTransform gRt = gunesGo.GetComponent<RectTransform>();
        gRt.anchorMin = gRt.anchorMax = gRt.pivot = new Vector2(0.5f, 0.5f);
        gRt.anchoredPosition = Vector2.zero;
        gRt.sizeDelta = new Vector2(120f, 120f);
        Image gImg = gunesGo.GetComponent<Image>();
        gImg.sprite = gunesSp;
        gImg.preserveAspect = true;
        gImg.color = Color.white;
        sayac.gunesGorsel = gImg;

        const int isinAdet = 15;
        Image[] isinlar = new Image[isinAdet];
        float icYaricap = 70f;
        float aciAdim = 360f / isinAdet;
        for (int i = 0; i < isinAdet; i++)
        {
            GameObject isinGo = new GameObject("Isin_" + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            isinGo.transform.SetParent(kok.transform, false);
            RectTransform iRt = isinGo.GetComponent<RectTransform>();
            iRt.anchorMin = iRt.anchorMax = new Vector2(0.5f, 0.5f);
            iRt.pivot = new Vector2(0.5f, 0f);
            iRt.sizeDelta = new Vector2(28f, 48f);
            float aci = i * aciAdim;
            float rad = aci * Mathf.Deg2Rad;
            iRt.anchoredPosition = new Vector2(Mathf.Sin(rad) * icYaricap, Mathf.Cos(rad) * icYaricap);
            iRt.localRotation = Quaternion.Euler(0f, 0f, -aci);
            Image iImg = isinGo.GetComponent<Image>();
            iImg.sprite = isinSp;
            iImg.preserveAspect = true;
            iImg.raycastTarget = false;
            iImg.color = Color.white;
            isinlar[i] = iImg;
        }

        sayac.isinlar = isinlar;
        // 15 ışın × bu süre = 60 sn
        sayac.isinSuresi = 60f / isinAdet;
        gunesGo.transform.SetAsLastSibling();
        return sayac;
    }

    static GameObject FeedbackImage(Transform parent, string ad, string yol)
    {
        Transform eski = parent.Find(ad);
        if (eski != null)
            Destroy(eski.gameObject);

        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, 120f);
        rt.sizeDelta = new Vector2(260f, 260f);
        Image img = go.GetComponent<Image>();
        Sprite sp = ArtSpriteYukle(yol);
        if (sp != null)
        {
            img.sprite = sp;
            img.preserveAspect = true;
            img.color = Color.white;
        }
        else
        {
            img.color = ad.Contains("Dogru")
                ? new Color(0.3f, 0.8f, 0.4f, 0.85f)
                : new Color(0.9f, 0.4f, 0.3f, 0.85f);
        }

        img.raycastTarget = false;
        return go;
    }

    static GameObject SecenekPrefabOlustur(Transform parent)
    {
        GameObject root = new GameObject("SecenekBalonu");
        root.transform.SetParent(parent, false);
        RectTransform rootRt = root.AddComponent<RectTransform>();
        rootRt.sizeDelta = new Vector2(380f, 450f);
        Image cerceve = root.AddComponent<Image>();
        cerceve.color = new Color(1f, 0.95f, 0.7f, 1f);
        root.AddComponent<Button>().targetGraphic = cerceve;
        SecenekBalonu balon = root.AddComponent<SecenekBalonu>();

        GameObject obje = new GameObject("ObjeResmi");
        obje.transform.SetParent(root.transform, false);
        RectTransform ort = obje.AddComponent<RectTransform>();
        ort.anchorMin = new Vector2(0.5f, 0.5f);
        ort.anchorMax = new Vector2(0.5f, 0.5f);
        ort.sizeDelta = new Vector2(260f, 230f);
        ort.anchoredPosition = new Vector2(0f, -20f);
        Image oi = obje.AddComponent<Image>();
        oi.preserveAspect = true;
        oi.raycastTarget = false;
        balon.objeResmi = oi;

        root.SetActive(false);
        return root;
    }

    static TextMeshProUGUI Tmp(Transform parent, string ad, string metin, float size, Vector2 pos)
    {
        return UiTmp(parent, ad, metin, size, pos, new Vector2(900f, size + 40f));
    }

    /// <summary>Merkez anchor'lı TMP — Level 1 UiTmp ile aynı.</summary>
    static TextMeshProUGUI UiTmp(Transform parent, string ad, string metin, float size, Vector2 pos, Vector2 boyut)
    {
        GameObject go = new GameObject(ad);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = metin;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        // Kontur, malzemesi olan bir font ister; yoksa kartın geri kalanı kurulmaz
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        if (font == null || font.material == null)
            font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (font != null)
            tmp.font = font;
        RectTransform rt = tmp.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = boyut;
        return tmp;
    }

    static GameObject Panel(Transform parent, string ad, Color renk)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(0, 200);
        rt.sizeDelta = new Vector2(420, 180);
        go.GetComponent<Image>().color = renk;
        go.GetComponent<Image>().raycastTarget = false;
        return go;
    }

    /// <summary>outlineWidth SetOutlineThickness NRE atabilir; asla kurulumu kesmesin.</summary>
    static void KonturUygula(TMP_Text tmp, float genislik, Color32 renk)
    {
        if (tmp == null)
            return;
        try
        {
            if (tmp.font == null || tmp.font.material == null)
                return;
            if (tmp.fontSharedMaterial == null)
                return;
            tmp.outlineWidth = genislik;
            tmp.outlineColor = renk;
        }
        catch (System.Exception)
        {
            // Kontursuz metin yeterli; kart/buton kurulumu devam etsin
        }
    }

    // Editor'da AssetDatabase; build/Play'de Resources/UI fallback
    static Sprite ArtSpriteYukle(string assetYolu)
    {
#if UNITY_EDITOR
        Object[] hepsi = AssetDatabase.LoadAllAssetsAtPath(assetYolu);
        if (hepsi != null)
        {
            for (int i = 0; i < hepsi.Length; i++)
            {
                Sprite s = hepsi[i] as Sprite;
                if (s != null)
                    return s;
            }
        }

        Sprite editorSp = AssetDatabase.LoadAssetAtPath<Sprite>(assetYolu);
        if (editorSp != null)
            return editorSp;
#endif
        // Assets/_Art/Bolum2/UI/correct_check.png → Resources/UI/correct_check
        if (string.IsNullOrEmpty(assetYolu))
            return null;

        string dosyaAdi = System.IO.Path.GetFileNameWithoutExtension(assetYolu);
        if (string.IsNullOrEmpty(dosyaAdi))
            return null;

        Sprite[] resources = Resources.LoadAll<Sprite>("UI/" + dosyaAdi);
        if (resources != null && resources.Length > 0)
            return resources[0];

        Sprite uiSp = Resources.Load<Sprite>("UI/" + dosyaAdi);
        if (uiSp != null)
            return uiSp;

        // Resources/UI dışındaki görseller (Bolum1, Avatar) katalogdan
        return GorselKatalogu.SpriteBul(assetYolu);
    }

    // JPEG siyah arka planı şeffaf yapar (UI sayaç için)
    static Sprite SiyahligiSeffafYap(Sprite kaynak)
    {
        if (kaynak == null || kaynak.texture == null)
            return kaynak;

        Texture2D okunabilir = TextureOkunabilirKopyala(kaynak.texture);
        if (okunabilir == null)
            return kaynak;

        Color[] pikseller = okunabilir.GetPixels();
        for (int i = 0; i < pikseller.Length; i++)
        {
            Color c = pikseller[i];
            if (c.r < 0.12f && c.g < 0.12f && c.b < 0.12f)
                pikseller[i] = new Color(c.r, c.g, c.b, 0f);
        }

        okunabilir.SetPixels(pikseller);
        okunabilir.Apply();
        return Sprite.Create(okunabilir, new Rect(0, 0, okunabilir.width, okunabilir.height), new Vector2(0.5f, 0.5f), 100f);
    }

    static Texture2D TextureOkunabilirKopyala(Texture kaynak)
    {
        if (kaynak == null)
            return null;

        int w = kaynak.width;
        int h = kaynak.height;
        // Blit hedefi aktif kalabiliyor; önceki aktif dokuyu blit'ten önce sakla.
        RenderTexture onceki = RenderTexture.active;
        RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(kaynak, rt);
        RenderTexture.active = rt;
        Texture2D kopya = new Texture2D(w, h, TextureFormat.RGBA32, false);
        kopya.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        kopya.Apply();
        RenderTexture.active = onceki != rt ? onceki : null;
        RenderTexture.ReleaseTemporary(rt);
        return kopya;
    }
}
