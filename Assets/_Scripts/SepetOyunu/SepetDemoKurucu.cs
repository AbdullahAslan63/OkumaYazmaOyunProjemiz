using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif
using UnityEngine.EventSystems;

/// <summary>
/// Play'de sahneyi hazırlar: balon, UI puan barı, tik/çarpı, SepetOyunYoneticisi bağları.
/// Tur ve skor yönetimini SepetOyunYoneticisi yapar.
/// </summary>
[DefaultExecutionOrder(-50)]
public class SepetDemoKurucu : MonoBehaviour
{
    // Arkaplan görselinin proje yolu
    private const string ArkaplanYolu = "Assets/_Art/Bolum1/Arkaplan/arkaplan_adiyaman.png";

    // Doğru tik görseli
    private const string DogruIkonYolu = "Assets/_Art/Bolum1/UI/correct_check.png";

    // Yanlış çarpı görseli
    private const string YanlisIkonYolu = "Assets/_Art/Bolum1/UI/wrong_x.png";

    // Güneş sayacı
    private const string GunesYolu = "Assets/_Art/Bolum1/UI/güneş.jpeg";

    // Işın
    private const string IsinYolu = "Assets/_Art/Bolum1/UI/ışın.jpeg";

    // Tekrar Dene butonu
    private const string TekrarDeneYolu = "Assets/_Art/Bolum1/UI/Tekrar_Dene_Turuncu.png";

    // Sonraki Level ikonu (avatar ok)
    private const string SonrakiIkonYolu = "Assets/_Art/Avatar/UI/ui_icon_sag_ok.png";

    // Yıldız (Bolum1'de yok; Bolum2'deki kullanılır)
    private const string YildizYolu = "Assets/_Art/Bolum2/UI/Dogru_Yildiz.png";

    // Bir turda kaç obje
    private const int ObjeSayisi = 4;

    // Objelerin Start'ından önce sahneyi kur
    private void Awake()
    {
        // Clip'li SesYoneticisi (prefab); boş GO oluşturmayı önler
        SesYoneticisi ses = SesYoneticisi.GarantiEt();
        // Level 1 fon müziğini hemen başlat (DDOL Start kaçsa bile)
        if (ses != null)
        {
            ses.SahneMuziginiAyarla("SepetOyunu");
        }

        // Ana kamerayı al
        Camera kamera = Camera.main;
        // Kamera yoksa kurulumu durdur
        if (kamera == null)
        {
            // Uyarı yaz
            Debug.LogWarning("SepetDemoKurucu: Main Camera yok.");
            // Çık
            return;
        }

        // Arkaplanı kameraya yay
        ArkaplaniHazirla(kamera);
        // Ortadaki deneme arabasını kapat
        DenemeArabasiniKapat();
        // Seçim hafızası + şablon (köşe karakteri için)
        AvatarYoneticisiniGarantiEt();
        OyunKarakteri.SablonuGarantiEt();
        // DDOL büyük seçim avatarını gizle (köşede küçük kopya var)
        SecimAvatariniGizle();
        // Harf kartlarını yükle
        List<HarfObjeVerisi> harfler = DoluHarfleriYukle();
        // Kart yoksa sistem kurma
        if (harfler.Count == 0)
        {
            // Eksik veri uyarısı
            Debug.LogWarning("SepetDemoKurucu: Resources/Harfler boş.");
            // Çık
            return;
        }

        // 4 balon kuyruğu (01–04): solda küçükler + ortada ana
        BalonKuyrugu kuyruk = BalonKuyrugunuKur(kamera);
        // Sağ alt köşe seçili karakter
        OyunKarakteri.GarantiEt(kamera);
        // Oyun yöneticisi + UI + ortak sistemler
        OyunSistemleriniKur(kamera, kuyruk, harfler);
    }

    // PlayerPrefs'li AvatarYoneticisi yoksa oluştur
    private void AvatarYoneticisiniGarantiEt()
    {
        // Singleton zaten varsa çık
        if (AvatarYoneticisi.Instance != null)
        {
            return;
        }

        // Sahnede / DDOL'da ara
        AvatarYoneticisi mevcut = FindAnyObjectByType<AvatarYoneticisi>();
        if (mevcut != null)
        {
            return;
        }

        // Boş yönetici (Awake PlayerPrefs yükler)
        GameObject go = new GameObject("AvatarYoneticisi");
        go.AddComponent<AvatarYoneticisi>();
    }

    // Karakter ekranından gelen büyük AvatarGorunumu'yu kapat
    private void SecimAvatariniGizle()
    {
        AvatarYoneticisi yonetici = AvatarYoneticisi.Instance;
        if (yonetici == null)
        {
            return;
        }

        // Yalnızca yönetici altındaki seçim görünümleri
        AvatarGorunumu[] list = yonetici.GetComponentsInChildren<AvatarGorunumu>(true);
        for (int i = 0; i < list.Length; i++)
        {
            if (list[i] != null)
            {
                list[i].gameObject.SetActive(false);
            }
        }
    }

    // BalonKuyrugu objesini oluşturur
    private BalonKuyrugu BalonKuyrugunuKur(Camera kamera)
    {
        // Varsa kullan
        BalonKuyrugu mevcut = FindAnyObjectByType<BalonKuyrugu>();
        if (mevcut != null)
        {
            mevcut.Kur(kamera);
            return mevcut;
        }

        // Yeni kuyruk
        GameObject go = new GameObject("BalonKuyrugu");
        BalonKuyrugu kuyruk = go.AddComponent<BalonKuyrugu>();
        kuyruk.Kur(kamera);
        return kuyruk;
    }

    // SepetOyunYoneticisi, skor barı, tik/çarpı ve slotları bağlar
    private void OyunSistemleriniKur(Camera kamera, BalonKuyrugu kuyruk, List<HarfObjeVerisi> harfler)
    {
        // Yönetici objesi (yoksa oluştur)
        SepetOyunYoneticisi yonetici = FindAnyObjectByType<SepetOyunYoneticisi>();
        if (yonetici == null)
        {
            // Boş yönetici
            GameObject go = new GameObject("OyunYoneticisi");
            // Bileşen
            yonetici = go.AddComponent<SepetOyunYoneticisi>();
        }

        // Ortak bileşenler aynı objede dursun
        GameObject ortak = yonetici.gameObject;
        // Soru seçici
        SoruSecici soru = ortak.GetComponent<SoruSecici>();
        if (soru == null)
        {
            soru = ortak.AddComponent<SoruSecici>();
        }

        // Skor
        SkorYoneticisi skor = ortak.GetComponent<SkorYoneticisi>();
        if (skor == null)
        {
            skor = ortak.AddComponent<SkorYoneticisi>();
        }

        // Her doğru +1
        skor.dogruPuan = 1;
        // Geri bildirim
        GeriBildirimYoneticisi geri = ortak.GetComponent<GeriBildirimYoneticisi>();
        if (geri == null)
        {
            geri = ortak.AddComponent<GeriBildirimYoneticisi>();
        }

        // Harf listesini doldur
        soru.tumHarfler = harfler.ToArray();
        // UI Canvas + puan barı + ikonlar
        CanvasUiKur(geri, yonetici);
        // Alt 4 slot (ortada sık küme)
        Transform[] slotlar = ObjeSlotlariniKur(kamera);
        // Eski turuncu plakayı kapat; yerine ışık konisi + ambient
        ObjeArkaPlakasiniKapat();
        IsikKonisiniKur(kamera, kuyruk, slotlar);
        ObjeSirasiOrtamPariltilariKur(kamera, slotlar);
        // Gizli obje şablonu
        GameObject prefab = ObjePrefabSablonuKur(yonetici.transform);
        // Yönetici alanlarını bağla
        yonetici.soruSecici = soru;
        yonetici.skorYoneticisi = skor;
        yonetici.geriBildirim = geri;
        yonetici.balonKuyrugu = kuyruk;
        yonetici.objePrefab = prefab;
        yonetici.objePozisyonlari = slotlar;
        yonetici.harfRozeti = kuyruk != null ? kuyruk.HarfRozeti : null;
        yonetici.dogruPuan = 1;
        yonetici.kalanSure = 60f;
    }

    // Canvas, üst orta puan barı, süre, correct_check / wrong_x
    private void CanvasUiKur(GeriBildirimYoneticisi geri, SepetOyunYoneticisi yonetici)
    {
        // EventSystem (UI tıklaması için)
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

        // Geçiş perdesinin canvas'ı değil; oyun canvas'ı
        Canvas canvas = SahneGecisi.OyunCanvasiniBul();
        GameObject canvasGo;
        if (canvas == null)
        {
            canvasGo = new GameObject("SepetCanvas");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            // 0.5: geniş telefonda (20:9) ve 4:3'te üst/alt öğeler kırpılmasın (ui-canvas-rules)
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
        }
        else
        {
            canvasGo = canvas.gameObject;
        }

        // Sol üst, güneşin sağında küçük puan barı
        GameObject bar = new GameObject("PuanBari", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bar.transform.SetParent(canvasGo.transform, false);
        RectTransform barRt = bar.GetComponent<RectTransform>();
        // Güneş kökü x=28, genişlik 320; bar ışınların dışında kalsın
        barRt.anchorMin = new Vector2(0f, 1f);
        barRt.anchorMax = new Vector2(0f, 1f);
        barRt.pivot = new Vector2(0f, 1f);
        barRt.anchoredPosition = new Vector2(360f, -24f);
        barRt.sizeDelta = new Vector2(280f, 64f);
        Image barImg = bar.GetComponent<Image>();
        barImg.color = new Color(0.12f, 0.18f, 0.32f, 0.82f);

        // Puan yazısı
        TextMeshProUGUI skorTmp = UiTmp(bar.transform, "SkorYazisi", "Puan: 0", 36f, Vector2.zero, new Vector2(260f, 56f));
        skorTmp.color = Color.white;
        // Eski metin süre gizlenir (yerine güneş sayacı)
        TextMeshProUGUI sureTmp = UiTmp(canvasGo.transform, "SureYazisi", "01:00", 40f, new Vector2(720f, 480f), new Vector2(220f, 56f));
        sureTmp.color = Color.white;
        sureTmp.gameObject.SetActive(false);

        // Sol üst: güneş + ışınlar
        GunesSayac gunes = GunesSayaciniKur(canvasGo.transform, yonetici);

        // Bitiş paneli: 3 yıldız + Tekrar Dene
        BitisPaneliniKur(canvasGo.transform, yonetici);

        // Doğru / yanlış ikonları (ekran ortası üst)
        GameObject dogruFb = FeedbackImage(canvasGo.transform, "DogruGeriBildirim", DogruIkonYolu);
        GameObject yanlisFb = FeedbackImage(canvasGo.transform, "YanlisGeriBildirim", YanlisIkonYolu);
        dogruFb.SetActive(false);
        yanlisFb.SetActive(false);

        // Ses kaynağı
        AudioSource ses = geri.GetComponent<AudioSource>();
        if (ses == null)
        {
            ses = geri.gameObject.AddComponent<AudioSource>();
        }

        ses.playOnAwake = false;
        // Geri bildirim sesi yüksek olsun (asıl SFX SesYoneticisi üzerinden)
        ses.volume = 1f;
        geri.sesKaynagi = ses;
        // Clip yoksa kısa bip üret (Yiğit / Paket 6 final clip bağlayana kadar)
        if (geri.dogruSes == null)
        {
            geri.dogruSes = KisaBipOlustur(880f, 0.14f);
        }

        if (geri.yanlisSes == null)
        {
            geri.yanlisSes = KisaBipOlustur(220f, 0.2f);
        }

        // Geri bildirim bağları
        geri.dogruGorsel = dogruFb;
        geri.yanlisGorsel = yanlisFb;
        geri.skorYazisi = skorTmp;
        geri.sesKaynagi = ses;
        // Tik arkası doğru-cevap partikül burst (HarfSecme paritesi)
        OrtamPariltilari.DogruBurstGarantiEt(dogruFb.transform, geri);
        // Yönetici UI
        yonetici.skorYazisi = skorTmp;
        yonetici.sureYazisi = sureTmp;
        yonetici.gunesSayac = gunes;
        DuraklatmaMenusu.Kur(
            canvasGo.transform,
            new Color(1f, 0.5f, 0.22f, 1f),
            ArtSpriteYukle(TekrarDeneYolu),
            yonetici.TekrarOyna,
            yonetici.AnaMenuyeDon);
    }

    // Sol üst güneş + çevresinde ışınlar (siyah arka plan silinir)
    private GunesSayac GunesSayaciniKur(Transform canvas, SepetOyunYoneticisi yonetici)
    {
        GameObject kok = new GameObject("GunesSayac", typeof(RectTransform));
        kok.transform.SetParent(canvas, false);
        RectTransform kokRt = kok.GetComponent<RectTransform>();
        kokRt.anchorMin = new Vector2(0f, 1f);
        kokRt.anchorMax = new Vector2(0f, 1f);
        kokRt.pivot = new Vector2(0f, 1f);
        kokRt.anchoredPosition = new Vector2(28f, -12f);
        // Daha büyük sayaç
        kokRt.sizeDelta = new Vector2(320f, 320f);

        GunesSayac sayac = kok.AddComponent<GunesSayac>();
        // JPEG siyahlıkları şeffaf olsun
        Sprite gunesSp = SiyahligiSeffafYap(ArtSpriteYukle(GunesYolu));
        Sprite isinSp = SiyahligiSeffafYap(ArtSpriteYukle(IsinYolu));

        // Ortadaki güneş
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

        // 15 ışın: eşit aralık (her 24°), biraz küçük, dışa bakacak
        const int isinAdet = 15;
        Image[] isinlar = new Image[isinAdet];
        // Güneş kenarı ile ışın tabanı arası boşluk
        float icYaricap = 70f;
        float aciAdim = 360f / isinAdet;
        for (int i = 0; i < isinAdet; i++)
        {
            GameObject isinGo = new GameObject("Isin_" + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            isinGo.transform.SetParent(kok.transform, false);
            RectTransform iRt = isinGo.GetComponent<RectTransform>();
            iRt.anchorMin = iRt.anchorMax = new Vector2(0.5f, 0.5f);
            // Pivot alt orta: ışın güneşten dışarı uzansın
            iRt.pivot = new Vector2(0.5f, 0f);
            // Biraz daha küçük ışın
            iRt.sizeDelta = new Vector2(28f, 48f);
            // Saat yönünde eşit açı
            float aci = i * aciAdim;
            float rad = aci * Mathf.Deg2Rad;
            iRt.anchoredPosition = new Vector2(Mathf.Sin(rad) * icYaricap, Mathf.Cos(rad) * icYaricap);
            // Yukarı bakan kapsülü dışa çevir
            iRt.localRotation = Quaternion.Euler(0f, 0f, -aci);
            Image iImg = isinGo.GetComponent<Image>();
            iImg.sprite = isinSp;
            iImg.preserveAspect = true;
            iImg.raycastTarget = false;
            iImg.color = Color.white;
            isinlar[i] = iImg;
        }

        sayac.isinlar = isinlar;
        sayac.isinSuresi = 4f;
        // Güneş ışınların üstünde
        gunesGo.transform.SetAsLastSibling();
        return sayac;
    }

    // JPEG siyah arka planı şeffaf yapar (UI sayaç için)
    private Sprite SiyahligiSeffafYap(Sprite kaynak)
    {
        if (kaynak == null || kaynak.texture == null)
        {
            return kaynak;
        }

        Texture2D okunabilir = TextureOkunabilirKopyala(kaynak.texture);
        if (okunabilir == null)
        {
            return kaynak;
        }

        // Sprite'ın textureRect alanını işle
        Rect r = kaynak.textureRect;
        int x0 = Mathf.FloorToInt(r.x);
        int y0 = Mathf.FloorToInt(r.y);
        int w = Mathf.FloorToInt(r.width);
        int h = Mathf.FloorToInt(r.height);
        if (w <= 0 || h <= 0)
        {
            return kaynak;
        }

        Color[] px = okunabilir.GetPixels(x0, y0, w, h);
        for (int i = 0; i < px.Length; i++)
        {
            // Koyu / siyah pikselleri tamamen şeffaf yap
            float parlak = (px[i].r + px[i].g + px[i].b) / 3f;
            if (parlak < 0.18f)
            {
                px[i].a = 0f;
            }
            else if (parlak < 0.32f)
            {
                // Yumuşak kenar
                px[i].a = Mathf.Clamp01((parlak - 0.18f) / 0.14f);
            }
        }

        Texture2D yeni = new Texture2D(w, h, TextureFormat.RGBA32, false);
        yeni.filterMode = FilterMode.Bilinear;
        yeni.wrapMode = TextureWrapMode.Clamp;
        yeni.SetPixels(px);
        yeni.Apply();
        return Sprite.Create(yeni, new Rect(0f, 0f, w, h), new Vector2(0.5f, 0.5f), 100f);
    }

    // GPU üzerinden okunabilir Texture2D kopyası
    private Texture2D TextureOkunabilirKopyala(Texture kaynak)
    {
        if (kaynak == null)
        {
            return null;
        }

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

    // Ortada bitiş: tebrik yazısı + 3 yıldız + Tekrar Dene
    private void BitisPaneliniKur(Transform canvas, SepetOyunYoneticisi yonetici)
    {
        // Tam ekran koyu perde
        GameObject panel = new GameObject("BitisPaneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(canvas, false);
        RectTransform pRt = panel.GetComponent<RectTransform>();
        pRt.anchorMin = Vector2.zero;
        pRt.anchorMax = Vector2.one;
        pRt.offsetMin = Vector2.zero;
        pRt.offsetMax = Vector2.zero;
        // Yumuşak dim — sahne tamamen kararmasın (kutlama hissi)
        panel.GetComponent<Image>().color = new Color(0.08f, 0.1f, 0.18f, 0.50f);
        panel.GetComponent<Image>().raycastTarget = true;

        // Ortada krem kutlama kartı
        GameObject kart = new GameObject("BitisKart", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        kart.transform.SetParent(panel.transform, false);
        RectTransform kRt = kart.GetComponent<RectTransform>();
        kRt.anchorMin = kRt.anchorMax = kRt.pivot = new Vector2(0.5f, 0.5f);
        kRt.anchoredPosition = new Vector2(0f, 20f);
        kRt.sizeDelta = new Vector2(780f, 620f);
        Image kartImg = kart.GetComponent<Image>();
        kartImg.sprite = YumusakPariltiYardimcisi.ElipsSpriteAl();
        kartImg.type = Image.Type.Simple;
        kartImg.color = new Color(1f, 0.97f, 0.92f, 0.96f);
        kartImg.raycastTarget = false;

        // Büyük düz tebrik (eğri yok — okunaklı)
        TextMeshProUGUI tebrik = UiTmp(
            kart.transform,
            "BitisTebrik",
            "Süper!",
            78f,
            new Vector2(0f, 210f),
            new Vector2(700f, 110f));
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
        OyunFontu.Kontur(tebrik, 0.28f, new Color32(80, 30, 10, 255));
        // Eski EgimliYazi varsa kaldır (kart yeniden kurulunca yok)
        EgimliYazi eskiEgim = tebrik.GetComponent<EgimliYazi>();
        if (eskiEgim != null)
            Object.Destroy(eskiEgim);

        // Yıldızlar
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

        // Doğru sayısı — büyük ve net
        TextMeshProUGUI bitisSkor = UiTmp(
            kart.transform,
            "BitisSkor",
            "Doğru: 0",
            52f,
            new Vector2(0f, -40f),
            new Vector2(420f, 70f));
        bitisSkor.fontStyle = FontStyles.Bold;
        bitisSkor.color = new Color(0.2f, 0.35f, 0.55f, 1f);
        OyunFontu.Kontur(bitisSkor, 0.15f, new Color32(255, 255, 255, 220));

        // Buton satırı: Ana Menü | Yeniden Başla | Sonraki Seviye (ortak bileşen)
        SonucButonSatiri.Dugmeler dugmeler = SonucButonSatiri.Kur(
            kart.transform,
            ArtSpriteYukle(TekrarDeneYolu),
            ArtSpriteYukle(SonrakiIkonYolu),
            null,
            null,
            null);
        Button anaBtn = dugmeler.anaMenu;
        Button tekrarBtn = dugmeler.tekrar;
        Button sonrakiBtn = dugmeler.sonraki;

        panel.SetActive(false);
        yonetici.bitisPaneli = panel;
        yonetici.bitisTebrikYazisi = tebrik;
        yonetici.bitisSkorYazisi = bitisSkor;
        yonetici.bitisYildizlari = yildizlar;
        yonetici.anaMenuButonu = anaBtn;
        yonetici.tekrarDeneButonu = tekrarBtn;
        yonetici.sonrakiLevelButonu = sonrakiBtn;
        yonetici.anaMenuSahneAdi = "LevelEkranı";
        yonetici.sonrakiSahneAdi = "HarfSecmeOyunu";
    }

    // UI Image geri bildirim ikonu
    private GameObject FeedbackImage(Transform parent, string ad, string yol)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, 120f);
        rt.sizeDelta = new Vector2(160f, 160f);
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
            // Sprite yoksa renkli kare
            img.color = ad.Contains("Yanlis") ? new Color(0.9f, 0.3f, 0.3f, 0.9f) : new Color(0.3f, 0.85f, 0.4f, 0.9f);
        }

        return go;
    }

    // Basit UI TMP
    private TextMeshProUGUI UiTmp(Transform parent, string ad, string metin, float size, Vector2 pos, Vector2 boyut)
    {
        GameObject go = new GameObject(ad);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        OyunFontu.Uygula(tmp);
        tmp.text = metin;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        RectTransform rt = tmp.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = boyut;
        return tmp;
    }

    // Alt ortada 4 sık slot; localScale.x = hedef dünya boyutu
    private Transform[] ObjeSlotlariniKur(Camera kamera)
    {
        // Grup
        GameObject grup = GameObject.Find("ObjePozisyonlari");
        if (grup == null)
        {
            grup = new GameObject("ObjePozisyonlari");
        }

        float yukseklik = kamera.orthographicSize * 2f;
        float genislik = yukseklik * kamera.aspect;
        // Ortada dar küme (~ekranın yarısı)
        float clusterW = genislik * 0.48f;
        float adim = clusterW / ObjeSayisi;
        float objeMax = Mathf.Min(adim * 0.88f, yukseklik * 0.24f);
        float altY = -kamera.orthographicSize + objeMax * 0.62f;

        Transform[] slotlar = new Transform[ObjeSayisi];
        for (int i = 0; i < ObjeSayisi; i++)
        {
            string ad = "ObjePozisyon" + (i + 1);
            Transform mevcut = grup.transform.Find(ad);
            GameObject slotGo = mevcut != null ? mevcut.gameObject : new GameObject(ad);
            if (mevcut == null)
            {
                slotGo.transform.SetParent(grup.transform, true);
            }

            float x = -clusterW * 0.5f + adim * (i + 0.5f);
            slotGo.transform.position = new Vector3(x, altY, 0f);
            // SepetOyunYoneticisi ölçek için localScale.x kullanır
            slotGo.transform.localScale = new Vector3(objeMax, objeMax, 1f);
            slotlar[i] = slotGo.transform;
        }

        return slotlar;
    }

    // Eski turuncu sıra plakasını gizle (per-obje glow kullanılıyor)
    private static void ObjeArkaPlakasiniKapat()
    {
        GameObject plaka = GameObject.Find("ObjeArkaPlaka");
        if (plaka != null)
            plaka.SetActive(false);
    }

    // Balondan obje sırasına yumuşak ışık konisi
    private void IsikKonisiniKur(Camera kamera, BalonKuyrugu kuyruk, Transform[] slotlar)
    {
        if (kamera == null || slotlar == null || slotlar.Length == 0)
            return;

        GameObject koniGo = GameObject.Find("IsikKonisi");
        if (koniGo == null)
            koniGo = new GameObject("IsikKonisi");

        SpriteRenderer sr = koniGo.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = koniGo.AddComponent<SpriteRenderer>();

        sr.sprite = YumusakPariltiYardimcisi.KoniSpriteAl();
        sr.color = new Color(1f, 1f, 1f, 0.38f);
        sr.sortingOrder = 3;

        Transform ana = kuyruk != null ? kuyruk.AnaBalonKok : null;
        float ustY = ana != null
            ? ana.position.y - 0.35f
            : kamera.transform.position.y + kamera.orthographicSize * 0.15f;
        float altY = slotlar[0] != null
            ? slotlar[0].position.y + 0.2f
            : -kamera.orthographicSize * 0.55f;
        float ortaX = ana != null ? ana.position.x : 0f;

        // Pivot üst orta — koni aşağı uzar
        koniGo.transform.position = new Vector3(ortaX, ustY, 0f);
        float hedefH = Mathf.Max(0.5f, ustY - altY);
        float hedefW = kamera.orthographicSize * kamera.aspect * 0.72f;
        float spriteW = sr.sprite != null ? sr.sprite.bounds.size.x : 1f;
        float spriteH = sr.sprite != null ? sr.sprite.bounds.size.y : 1f;
        if (spriteW < 0.001f) spriteW = 1f;
        if (spriteH < 0.001f) spriteH = 1f;
        koniGo.transform.localScale = new Vector3(hedefW / spriteW, hedefH / spriteH, 1f);
    }

    // Obje sırası çevresinde ambient sparkle
    private void ObjeSirasiOrtamPariltilariKur(Camera kamera, Transform[] slotlar)
    {
        if (kamera == null || slotlar == null || slotlar.Length == 0)
            return;

        GameObject kok = GameObject.Find("ObjeSirasiOrtam");
        if (kok == null)
            kok = new GameObject("ObjeSirasiOrtam");

        float altY = slotlar[0] != null ? slotlar[0].position.y : -kamera.orthographicSize * 0.55f;
        kok.transform.position = new Vector3(0f, altY, 0f);

        float yaricap = kamera.orthographicSize * kamera.aspect * 0.28f;
        OrtamPariltilari.GarantiEt(kok.transform, "OrtamPariltilari", yaricap, 5f, 6, false);
    }

    // Yumuşak kenarlı beyaz daire (SpriteRenderer rengi ile turuncu boyanır)
    private static Sprite turuncuDaireSprite;

    // Instantiate için gizli şablon
    private GameObject ObjePrefabSablonuKur(Transform parent)
    {
        Transform eski = parent.Find("ObjeSablon");
        if (eski != null)
        {
            return eski.gameObject;
        }

        GameObject go = new GameObject("ObjeSablon");
        go.transform.SetParent(parent, false);
        go.AddComponent<SpriteRenderer>();
        go.AddComponent<BoxCollider2D>();
        go.AddComponent<ObjeSurukleme>();
        go.SetActive(false);
        return go;
    }

    // Kısa sinüs bip (geçici SFX)
    private static AudioClip KisaBipOlustur(float frekans, float sure)
    {
        int ornekHiz = 22050;
        int ornekSayisi = Mathf.CeilToInt(ornekHiz * sure);
        AudioClip clip = AudioClip.Create("Bip_" + frekans, ornekSayisi, 1, ornekHiz, false);
        float[] ornekler = new float[ornekSayisi];
        for (int i = 0; i < ornekSayisi; i++)
        {
            float t = i / (float)ornekHiz;
            float zarf = 1f - (t / sure);
            // Daha yüksek genlik (duyulur bip)
            ornekler[i] = Mathf.Sin(2f * Mathf.PI * frekans * t) * 0.85f * zarf;
        }

        clip.SetData(ornekler, 0);
        return clip;
    }

    // Adı Arkaplan olan objeye görseli verir ve ekranı kaplatır
    private void ArkaplaniHazirla(Camera kamera)
    {
        // İsimle arkaplanı bul
        GameObject arkaplan = GameObject.Find("Arkaplan");
        // Yoksa uyar ve çık
        if (arkaplan == null)
        {
            // Eksik obje
            Debug.LogWarning("SepetDemoKurucu: Arkaplan objesi yok.");
            // Çık
            return;
        }

        // Çiziciyi al
        SpriteRenderer cizici = arkaplan.GetComponent<SpriteRenderer>();
        // Çizici yoksa ekle
        if (cizici == null)
        {
            // Sprite çizici oluştur
            cizici = arkaplan.AddComponent<SpriteRenderer>();
        }

        // _Art klasöründen arkaplan sprite'ı
        Sprite sprite = ArtSpriteYukle(ArkaplanYolu);
        // Yüklendiyse ata
        if (sprite != null)
        {
            // Görseli değiştir
            cizici.sprite = sprite;
        }

        // Her şeyin arkasında kalsın
        cizici.sortingOrder = -10;
        // Sprite hâlâ yoksa ölçekleme
        if (cizici.sprite == null)
        {
            // Ölçek için görsel şart
            return;
        }

        // Kameranın gördüğü yükseklik
        float yukseklik = kamera.orthographicSize * 2f;
        // Kameranın gördüğü genişlik
        float genislik = yukseklik * kamera.aspect;
        // Sprite'ın yerel boyutu
        Vector2 boyut = cizici.sprite.bounds.size;
        // Genişliğe göre ölçek
        float olcekX = boyut.x > 0.001f ? genislik / boyut.x : 1f;
        // Yüksekliğe göre ölçek
        float olcekY = boyut.y > 0.001f ? yukseklik / boyut.y : 1f;
        // Ekranı kaplamak için büyük olan
        float olcek = Mathf.Max(olcekX, olcekY);
        // Görsel merkezi kamera ortasına gelsin
        MerkezeOturt(arkaplan.transform, cizici.sprite, Vector3.zero, olcek);

        // Aynı arkaplanın ikinci kopyasını kapat
        SpriteRenderer[] hepsi = Object.FindObjectsByType<SpriteRenderer>();
        // Her çiziciyi dolaş
        for (int i = 0; i < hepsi.Length; i++)
        {
            // Seçilen arkaplan kalsın
            if (hepsi[i].gameObject == arkaplan)
            {
                // Atla
                continue;
            }

            // Adında arkaplan geçen diğer objeler
            if (hepsi[i].gameObject.name.ToLowerInvariant().Contains("arkaplan"))
            {
                // Çift görüntüyü kapat
                hepsi[i].gameObject.SetActive(false);
            }
        }
    }

    // Sahneye elle konmuş deneme arabasını gizle
    private void DenemeArabasiniKapat()
    {
        // Elle bırakılan araba
        GameObject araba = GameObject.Find("araba_0");
        // Varsa kapat
        if (araba != null)
        {
            // Demo objeleriyle çakışmasın
            araba.SetActive(false);
        }
    }

    // İçinde sprite olan harf kartlarını yükler
    private List<HarfObjeVerisi> DoluHarfleriYukle()
    {
        // Resources/Harfler altındaki kartlar
        HarfObjeVerisi[] tumu = Resources.LoadAll<HarfObjeVerisi>("Harfler");
        // Dolu kartlar
        List<HarfObjeVerisi> dolu = new List<HarfObjeVerisi>();
        // Kart yoksa boş liste
        if (tumu == null)
        {
            // Boş sonuç
            return dolu;
        }

        // Her kartı kontrol et
        for (int i = 0; i < tumu.Length; i++)
        {
            // Boş referansı atla
            if (tumu[i] == null || tumu[i].dogruObjeler == null)
            {
                // Sonraki kart
                continue;
            }

            // En az bir sprite var mı
            bool spriteVar = false;
            // Sprite dizisini dolaş
            for (int s = 0; s < tumu[i].dogruObjeler.Length; s++)
            {
                // Dolu sprite bulundu
                if (tumu[i].dogruObjeler[s] != null)
                {
                    // Bu kart kullanılabilir
                    spriteVar = true;
                    // Aramayı kes
                    break;
                }
            }

            // Sprite'ı olan kartı ekle
            if (spriteVar)
            {
                // Listeye al
                dolu.Add(tumu[i]);
            }
        }

        // Dolu kart listesi
        return dolu;
    }

    // Parıltı sprite'ı bir kez üretilir
    private static Sprite pariltiSprite;

    // Sprite merkezini hedef dünya noktasına getirir
    private void MerkezeOturt(Transform hedef, Sprite sprite, Vector3 merkez, float olcek)
    {
        // Tek tip ölçek
        hedef.localScale = new Vector3(olcek, olcek, 1f);
        // Pivot ile görsel merkez arasındaki kayma
        Vector3 kayma = Vector3.Scale(sprite.bounds.center, hedef.localScale);
        // Merkez hedefte kalsın
        Vector3 konum = merkez - kayma;
        // 2D düzlem
        konum.z = 0f;
        // Konumu yaz
        hedef.position = konum;
    }

    // Editor'de _Art yolundan ilk sprite'ı yükler
    private Sprite ArtSpriteYukle(string yol)
    {
        // Editor: AssetDatabase, build: Resources/GorselKatalogu
        return GorselKatalogu.SpriteBul(yol);
    }
}

/// <summary>
/// Harfin arkasındaki parıltıyı yavaşça büyütür ve döndürür.
/// </summary>
public class HarfPariltisi : MonoBehaviour
{
    // Nabızsız yerel ölçek
    private Vector3 tabanOlcek = Vector3.one;
    // Görsel
    private SpriteRenderer cizici;
    // Her balonda faz kaymasın diye sabit başlangıç
    private float faz;

    // Çiziciyi ve fazı al
    private void Awake()
    {
        // Sprite çizici
        cizici = GetComponent<SpriteRenderer>();
        // Dönüş fazı
        faz = 0.4f;
    }

    // Ölçek kurulduktan sonra tabanı kaydet
    public void TabanOlcegiKaydet(Vector3 olcek)
    {
        // Nabzın ortası bu boy
        tabanOlcek = olcek;
        // Hemen uygula
        transform.localScale = olcek;
    }

    // Her karede hafif büyür ve döner
    private void Update()
    {
        // 0 ile 1 arası nabız
        float nabiz = 0.5f + 0.5f * Mathf.Sin(Time.time * 3.1f + faz);
        // Biraz küçülüp büyüsün
        float carpan = Mathf.Lerp(0.9f, 1.1f, nabiz);
        // Taban ölçeğe uygula
        transform.localScale = tabanOlcek * carpan;
        // Çizici varsa parlaklık da nabızlasın (daha güçlü)
        if (cizici != null)
        {
            // Mevcut renk
            Color renk = cizici.color;
            // Yüksek alfa aralığı
            renk.a = Mathf.Lerp(0.72f, 0.95f, nabiz);
            // Rengi yaz
            cizici.color = renk;
        }

        // Yıldız kolları yavaş dönsün
        transform.Rotate(0f, 0f, 16f * Time.deltaTime);
    }
}

/// <summary>
/// Balonu yavaş ve hafif sağa-sola sallar (salıncak gibi).
/// </summary>
public class BalonSallanma : MonoBehaviour
{
    // Yatay salınım genliği (dünya birimi)
    public float yatayGenlik = 0.12f;

    // Dönüş genliği (derece)
    public float donusGenlik = 3.5f;

    // Salınım hızı (düşük = yavaş)
    public float hiz = 1.15f;

    // Animasyon sırasında kapatılır
    public bool sallanmaAktif = true;

    // Play başındaki konum
    private Vector3 tabanKonum;

    // Play başındaki Z dönüşü
    private float tabanDonus;

    // Başlangıç konumunu kaydet
    private void Start()
    {
        // Orta nokta
        tabanKonum = transform.position;
        // Başlangıç açısı
        tabanDonus = transform.eulerAngles.z;
    }

    /// <summary>Salınım merkezini günceller.</summary>
    public void TabanAyarla(Vector3 konum)
    {
        tabanKonum = konum;
        transform.position = konum;
        tabanDonus = transform.eulerAngles.z;
    }

    // Her karede hafif sağa-sola
    private void Update()
    {
        // Kapalıysa dokunma
        if (!sallanmaAktif)
        {
            return;
        }

        // -1..1 yavaş sinüs
        float s = Mathf.Sin(Time.time * hiz);
        // Yatay kaydır
        Vector3 konum = tabanKonum;
        konum.x += s * yatayGenlik;
        // 2D düzlem
        konum.z = 0f;
        // Konumu yaz
        transform.position = konum;
        // Hafif eğilme
        transform.rotation = Quaternion.Euler(0f, 0f, tabanDonus + s * donusGenlik);
    }
}
