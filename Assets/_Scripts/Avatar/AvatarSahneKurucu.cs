using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Avatar sahnesini ana menü yapar: üstte renkli başlık, karakter ışıkta ortada
/// (ayaklar zeminde), sağ altta BAŞLA + Çıkış, oklar gövde ortasında.
/// Renk / aksesuar panelleri kurulmaz.
/// </summary>
[DefaultExecutionOrder(-50)]
public class AvatarSahneKurucu : MonoBehaviour
{
    public AvatarGorunumu avatarGorunumu;

    // Bolum1KurulumEditor ile aynı sıra (UI index)
    private static readonly string[] AksesuarDosyaAdlari =
    {
        "gozluk_kus",
        "kaplan_arkadan_takmali_sapka",
        "kaplan_gozluk",
        "kaplan_gunes_gozlugu",
        "kaplan_kova_sapka",
        "kaplan_kulakli_sapka",
        "kaplan_logolu_sapka",
        "kaplan_sapka",
        "kaplan_yuvarlak_gozluk",
        "kulaklik_maymun",
        "sapka_kus"
    };

    private static readonly string[] HayvanAksesuarKlasor =
    {
        "kedi", "tavsan", "kus", "rakun"
    };

    // Şapka / gözlük varsayılan Y (hayvan sırası)
    private static readonly float[] SapkaY = { 2.25f, 1.56f, 2.30f, 2.38f };
    private static readonly float[] GozlukY = { 1.64f, 1.21f, 1.75f, 1.88f };

    // Paylaşılan basit kare / daire / yuvarlak kare sprite'ları
    private static Sprite kareSprite;
    private static Sprite daireSprite;
    private static Sprite yuvarlakKareSprite;
    private static Sprite hapSprite;

    // Başlık harfleri: kırmızı, turuncu, altın, yeşil, mavi, mor
    static readonly Color[] HarfRenkleri =
    {
        new Color(0.90f, 0.22f, 0.24f, 1f),
        new Color(0.95f, 0.48f, 0.12f, 1f),
        new Color(0.95f, 0.75f, 0.12f, 1f),
        new Color(0.18f, 0.62f, 0.34f, 1f),
        new Color(0.18f, 0.42f, 0.88f, 1f),
        new Color(0.52f, 0.26f, 0.76f, 1f)
    };

    static readonly Color SariOyna = new Color(1f, 0.85f, 0.15f, 1f);
    static readonly Color KremCikis = new Color(0.96f, 0.90f, 0.78f, 1f);
    static readonly Color YaziKahve = new Color(0.35f, 0.20f, 0.10f, 1f);

    // BAŞLA hapı ve oklar — referans tuval 1920×1080
    const float BaslaGenislik = 460f;
    const float BaslaYukseklik = 150f;
    // Ayakların ekran altından yüksekliği (dolap zemini ~%10); BAŞLA artık ayak altında değil
    const float ZeminKenar = 110f;
    const float AltKenar = 36f;
    const float OkCap = 130f;
    const float OkKenarPayi = 40f;
    const float CikisKenar = 40f;
    // Çıkış hapı yüksekliği — BAŞLA bunun üstüne konur
    const float CikisYukseklik = 78f;
    const float BaslaCikisAralik = 28f;

    // Dolap görselinin dünya merkezi
    private static Vector3 dolapMerkez;

    void Awake()
    {
        if (avatarGorunumu == null)
            avatarGorunumu = Object.FindAnyObjectByType<AvatarGorunumu>();

        // Ses yöneticisi yoksa oluştur (clip'ler Inspector / Paket 6)
        SesYoneticisi.GarantiEt();

        EventSystemiGarantiEt();

        AvatarSecimEkrani mevcut = Object.FindAnyObjectByType<AvatarSecimEkrani>();
        if (mevcut != null)
        {
            MevcutCanvasaDolapUygula(mevcut);
            return;
        }

        if (avatarGorunumu != null && (avatarGorunumu.hayvanlar == null || avatarGorunumu.hayvanlar.Length == 0))
            Debug.LogWarning("AvatarSahneKurucu: hayvanlar listesi boş — Inspector'dan sprite ata veya Editor menüsünü çalıştır.");

        GameObject canvasGo = new GameObject("AvatarCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        // Mobil + akıllı tahta: genişlik/yükseklik ortası
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        AvatarSecimEkrani secim = canvasGo.AddComponent<AvatarSecimEkrani>();
        secim.avatarGorunumu = avatarGorunumu;
        secim.sonrakiSahneAdi = "LevelEkranı";

        // AddComponent Awake menüyü kurduysa ikinci kez ekleme
        if (secim.playDuzeniKuruldu)
            return;

        AnaMenuKur(secim);
        DolapArkaPlaniniKur();
        if (avatarGorunumu != null)
            avatarGorunumu.Guncelle();
        AvatariSagaAl(avatarGorunumu);
        MenuyuKaraktereHizala(secim, avatarGorunumu);
    }

    /// <summary>
    /// Sahnedeki eski Canvas'ı ana menüye çevirir.
    /// Hayvan verisini silmez.
    /// </summary>
    public static void MevcutCanvasaDolapUygula(AvatarSecimEkrani secim)
    {
        if (secim == null)
            return;

        EventSystemiGarantiEt();

        // Play'de sahneye kayıtlı butonların OnClick'i boş kalır — her Play'de bir kez yeniden kur
        if (Application.isPlaying)
        {
            if (secim.playDuzeniKuruldu)
                return;
            secim.playDuzeniKuruldu = true;
        }
        else
        {
            // Oyna varsa menü güncel; eski sol katalog yeniden kurulur
            if (secim.transform.Find("OynaButon") != null)
                return;
        }

        CanvasScaler scaler = secim.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        AvatarGorunumu gorunum = secim.avatarGorunumu;
        if (gorunum == null)
            gorunum = Object.FindAnyObjectByType<AvatarGorunumu>();
        secim.avatarGorunumu = gorunum;

        // Eski çocukları hemen gizle, sonra sil (Play'de oklar bir kare bile görünmesin)
        for (int i = secim.transform.childCount - 1; i >= 0; i--)
        {
            GameObject cocuk = secim.transform.GetChild(i).gameObject;
            cocuk.SetActive(false);
            Object.DestroyImmediate(cocuk);
        }

        AnaMenuKur(secim);
        DolapArkaPlaniniKur();
        if (gorunum != null)
            gorunum.Guncelle();
        AvatariSagaAl(gorunum);
        MenuyuKaraktereHizala(secim, gorunum);
    }

    /// <summary>Karakteri odanın ortasındaki ışık sütununa alır; ayaklar arka plan zeminine oturur.</summary>
    static void AvatariSagaAl(AvatarGorunumu gorunum)
    {
        if (gorunum == null)
            return;

        Camera cam = Camera.main;
        float yukseklik = 10f;
        Vector3 camPos = Vector3.zero;
        if (cam != null && cam.orthographic)
        {
            yukseklik = cam.orthographicSize * 2f;
            camPos = cam.transform.position;
        }

        // Referans tuval 1080: ayaklar dolap zemin çizgisine yakın
        const float referansYukseklik = 1080f;
        float birim = yukseklik / referansYukseklik;
        float ayakY = camPos.y - yukseklik * 0.5f + ZeminKenar * birim;

        float zemin = gorunum.hedefZeminY;
        gorunum.transform.position = new Vector3(camPos.x, ayakY - zemin, 0f);

        if (gorunum.govdeRenderer != null)
            gorunum.govdeRenderer.sortingOrder = 10;
        if (gorunum.aksesuarRenderer != null)
            gorunum.aksesuarRenderer.sortingOrder = 11;
    }

    /// <summary>Sağ tarafta giyinme odası görselini arka plan yapar.</summary>
    static void DolapArkaPlaniniKur()
    {
        GameObject eski = GameObject.Find("DolapSahne");
        if (eski != null)
            Object.DestroyImmediate(eski);

        GameObject kok = new GameObject("DolapSahne");
        Sprite dolap = DolapSpriteYukle();

        Camera cam = Camera.main;
        if (cam != null)
            cam.backgroundColor = new Color(0.96f, 0.97f, 0.98f, 1f);

        if (dolap == null)
        {
            Debug.LogWarning("AvatarSahneKurucu: dolap_arkaplan yüklenemedi. Resources/dolap_arkaplan kontrol et.");
            return;
        }

        // Kameranın gördüğü dünya boyutu
        float yukseklik = 10f;
        float genislik = 16f;
        if (cam != null && cam.orthographic)
        {
            yukseklik = cam.orthographicSize * 2f;
            genislik = yukseklik * cam.aspect;
        }

        // Katalog paneli yok; oda görseli tüm kamerayı kaplar
        float hedefW = genislik;
        float hedefH = yukseklik;
        float merkezX = 0f;
        float merkezY = 0f;

        // Görseli sağ paneli kaplayacak şekilde ölçekle (en-boy bozulmasın)
        float spriteW = Mathf.Max(0.001f, dolap.bounds.size.x);
        float spriteH = Mathf.Max(0.001f, dolap.bounds.size.y);
        float olcek = Mathf.Max(hedefW / spriteW, hedefH / spriteH);

        dolapMerkez = new Vector3(merkezX, merkezY, 0f);
        SpriteObje(kok.transform, "DolapArkaPlan", dolap, Color.white, dolapMerkez, new Vector3(olcek, olcek, 1f), -50);
    }

    /// <summary>Giyinme odası sprite'ını Resources'tan yükler.</summary>
    static Sprite DolapSpriteYukle()
    {
        Sprite sprite = Resources.Load<Sprite>("dolap_arkaplan");
        if (sprite != null)
            return sprite;

        Texture2D tex = Resources.Load<Texture2D>("dolap_arkaplan");
        if (tex == null)
            return null;

        return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
    }

    /// <summary>Eski renk ve aksesuar kaydını kapatır; hayvanın kendi çizimi kalsın.</summary>
    static void SadeGorunumuUygula()
    {
        if (!Application.isPlaying || AvatarYoneticisi.Instance == null)
            return;

        AvatarYoneticisi.Instance.RenkSec(Color.white);
        AvatarYoneticisi.Instance.AksesuarSec(-1);
    }

    /// <summary>Başlık, BAŞLA, Çıkış ve karakter oklarını kurar.</summary>
    static void AnaMenuKur(AvatarSecimEkrani secim)
    {
        if (secim == null)
            return;

        SadeGorunumuUygula();

        Transform canvas = secim.transform;
        BaslikKur(canvas);
        MenuButonlariniKur(canvas, secim);
        OklariKur(canvas, secim);
        // Sol üst: ayarlar (müzik aç/kapa); seviye ekranıyla aynı bileşen
        AyarlarMenusu.Kur(canvas, new Vector2(100f, -90f));
    }

    /// <summary>Üst ortada her harfi ayrı renkli başlık.</summary>
    static void BaslikKur(Transform canvas)
    {
        GameObject kok = new GameObject("OyunBasligi", typeof(RectTransform));
        kok.transform.SetParent(canvas, false);
        RectTransform rt = kok.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -28f);
        rt.sizeDelta = new Vector2(1500f, 120f);

        HorizontalLayoutGroup lay = kok.AddComponent<HorizontalLayoutGroup>();
        lay.childAlignment = TextAnchor.MiddleCenter;
        lay.spacing = 2f;
        // Harf genişliklerini LayoutElement belirlesin (false iken her harf 100 px kalıp aralık çok açılıyordu)
        lay.childControlWidth = true;
        lay.childControlHeight = true;
        lay.childForceExpandWidth = false;
        lay.childForceExpandHeight = true;

        TMP_FontAsset font = SoruFontuYukle();
        const string yazi = "Okuma Yazma Oyunu";
        int renkIndex = 0;
        for (int i = 0; i < yazi.Length; i++)
        {
            char harf = yazi[i];
            bool bosluk = harf == ' ';
            Color renk = bosluk ? Color.clear : HarfRenkleri[renkIndex % HarfRenkleri.Length];
            if (!bosluk)
                renkIndex++;

            GameObject harfGo = new GameObject(bosluk ? "Bosluk" : harf.ToString(), typeof(RectTransform));
            harfGo.transform.SetParent(kok.transform, false);
            LayoutElement le = harfGo.AddComponent<LayoutElement>();
            le.preferredWidth = bosluk ? 28f : 72f;
            le.preferredHeight = 110f;

            if (bosluk)
                continue;

            if (font != null)
                HarfTmpEkle(harfGo.transform, harf, renk, font);
            else
                HarfGolgeli(TextEkle(harfGo.transform, harf.ToString(), 72, renk).gameObject);
        }
    }

    /// <summary>Kahverengi düşen gölge; yazının okunması için.</summary>
    static void HarfGolgeli(GameObject yazi)
    {
        Shadow golge = yazi.AddComponent<Shadow>();
        golge.effectColor = new Color(YaziKahve.r, YaziKahve.g, YaziKahve.b, 0.8f);
        golge.effectDistance = new Vector2(3f, -3f);
        golge.useGraphicAlpha = true;
    }

    /// <summary>Tek başlık harfi.</summary>
    static void HarfTmpEkle(Transform parent, char harf, Color renk, TMP_FontAsset font)
    {
        GameObject go = new GameObject("Yazi", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = harf.ToString();
        tmp.font = font;
        tmp.fontSize = 78f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = renk;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.raycastTarget = false;
        // Karmaşık arka planda (açık renk harfler) okunabilirlik için koyu kahve dış çizgi
        OyunFontu.Kontur(tmp, 0.22f, new Color32(80, 45, 20, 255));
        HarfGolgeli(go);
    }

    /// <summary>BAŞLA ve Çıkış. Asıl yer MenuyuKaraktereHizala ile yazılır.</summary>
    static void MenuButonlariniKur(Transform canvas, AvatarSecimEkrani secim)
    {
        TMP_FontAsset font = SoruFontuYukle();

        Button oyna = HapButon(canvas, "OynaButon", new Vector2(90f, 56f), new Vector2(BaslaGenislik, BaslaYukseklik), SariOyna);
        ButonYazisi(oyna.transform, "BAŞLA", 64f, YaziKahve, font);
        GolgeEkle(oyna.gameObject, new Color(0.45f, 0.28f, 0.08f, 0.45f), new Vector2(0f, -8f));
        oyna.onClick.AddListener(secim.DevamEt);

        Button cikis = HapButon(canvas, "CikisButon", new Vector2(90f, -78f), new Vector2(240f, CikisYukseklik), KremCikis);
        ButonYazisi(cikis.transform, "Çıkış", 34f, YaziKahve, font);
        GolgeEkle(cikis.gameObject, new Color(0.35f, 0.20f, 0.10f, 0.28f), new Vector2(0f, -5f));
        cikis.onClick.AddListener(secim.Cikis);
    }

    /// <summary>
    /// BAŞLA ve Çıkış'ı sağ alta, okları gövdenin dikey ortasına koyar.
    /// Oklar tüm hayvanların en geniş gövdesine göre sabit durur; kayma sırasında çağrılmaz.
    /// </summary>
    public static void MenuyuKaraktereHizala(AvatarSecimEkrani secim, AvatarGorunumu gorunum)
    {
        if (secim == null)
            return;

        RectTransform canvasRt = secim.transform as RectTransform;
        BaslayiSagaAl(canvasRt);
        CikisiSagaAl(canvasRt);

        if (gorunum == null || gorunum.govdeRenderer == null || gorunum.govdeRenderer.sprite == null)
            return;

        Camera cam = Camera.main;
        if (cam == null || canvasRt == null)
            return;

        Bounds govde = gorunum.govdeRenderer.bounds;
        Vector3 kok = gorunum.transform.position;
        float yari = EnGenisYarim(gorunum);
        Vector2 orta;
        Vector2 solKenar;
        Vector2 sagKenar;
        if (!DunyaTuval(canvasRt, cam, govde.center, out orta))
            return;
        if (!DunyaTuval(canvasRt, cam, new Vector3(kok.x - yari, govde.center.y, kok.z), out solKenar))
            return;
        if (!DunyaTuval(canvasRt, cam, new Vector3(kok.x + yari, govde.center.y, kok.z), out sagKenar))
            return;

        float disari = OkCap * 0.5f + OkKenarPayi;
        RectTransform solOk = secim.transform.Find("SolOk") as RectTransform;
        if (solOk != null)
            MerkezeKoy(solOk, canvasRt, new Vector2(solKenar.x - disari, orta.y), new Vector2(0.5f, 0.5f));

        RectTransform sagOk = secim.transform.Find("SagOk") as RectTransform;
        if (sagOk != null)
            MerkezeKoy(sagOk, canvasRt, new Vector2(sagKenar.x + disari, orta.y), new Vector2(0.5f, 0.5f));
    }

    /// <summary>BAŞLA hapını sağ alta, Çıkış'ın hemen üstüne yaslar.</summary>
    static void BaslayiSagaAl(RectTransform canvasRt)
    {
        if (canvasRt == null)
            return;

        RectTransform oyna = canvasRt.Find("OynaButon") as RectTransform;
        if (oyna == null)
            return;

        oyna.anchorMin = new Vector2(1f, 0f);
        oyna.anchorMax = new Vector2(1f, 0f);
        oyna.pivot = new Vector2(1f, 0f);
        oyna.anchoredPosition = new Vector2(
            -CikisKenar,
            AltKenar + CikisYukseklik + BaslaCikisAralik);
    }

    /// <summary>
    /// Tüm hayvan ve ifadelerin, gövde kökünden en uzak yatay kenarı (dünya birimi).
    /// Oklar bu tek yarı genişliğin dışında sabit kalır.
    /// </summary>
    static float EnGenisYarim(AvatarGorunumu gorunum)
    {
        float en = 0f;
        float kokOlcek = Mathf.Abs(gorunum.transform.lossyScale.x);
        if (kokOlcek < 0.001f)
            kokOlcek = 1f;

        if (gorunum.hayvanlar != null)
        {
            for (int i = 0; i < gorunum.hayvanlar.Length; i++)
            {
                HayvanGorseli hayvan = gorunum.hayvanlar[i];
                if (hayvan == null)
                    continue;

                float carpani = hayvan.govdeOlcekCarpani > 0.001f ? hayvan.govdeOlcekCarpani : 1f;
                en = Mathf.Max(en, SpriteYarim(hayvan.normalPoz, gorunum.hedefGovdeYuksekligi, carpani, kokOlcek));
                en = Mathf.Max(en, SpriteYarim(hayvan.mutluPoz, gorunum.hedefGovdeYuksekligi, carpani, kokOlcek));
                en = Mathf.Max(en, SpriteYarim(hayvan.uzgunPoz, gorunum.hedefGovdeYuksekligi, carpani, kokOlcek));
            }
        }

        if (en < 0.001f && gorunum.govdeRenderer != null)
        {
            Bounds b = gorunum.govdeRenderer.bounds;
            float kokX = gorunum.transform.position.x;
            en = Mathf.Max(Mathf.Abs(b.min.x - kokX), Mathf.Abs(b.max.x - kokX));
        }

        return en;
    }

    /// <summary>Normalize edilmiş sprite'ın kökten en uzak yatay kenarı.</summary>
    static float SpriteYarim(Sprite sprite, float hedefYukseklik, float carpani, float kokOlcek)
    {
        if (sprite == null)
            return 0f;

        float hamY = sprite.bounds.size.y;
        if (hamY < 0.001f || hedefYukseklik < 0.001f)
            return 0f;

        float olcek = hedefYukseklik / hamY * carpani * kokOlcek;
        float sol = Mathf.Abs(sprite.bounds.min.x * olcek);
        float sag = Mathf.Abs(sprite.bounds.max.x * olcek);
        return Mathf.Max(sol, sag);
    }

    /// <summary>Çıkış hapını ekranın sağ alt köşesine yaslar.</summary>
    static void CikisiSagaAl(RectTransform canvasRt)
    {
        if (canvasRt == null)
            return;

        RectTransform cikis = canvasRt.Find("CikisButon") as RectTransform;
        if (cikis == null)
            return;

        cikis.anchorMin = new Vector2(1f, 0f);
        cikis.anchorMax = new Vector2(1f, 0f);
        cikis.pivot = new Vector2(1f, 0f);
        cikis.anchoredPosition = new Vector2(-CikisKenar, AltKenar);
    }

    /// <summary>Dünya noktasını tuvalin yerel uzayına çevirir.</summary>
    static bool DunyaTuval(RectTransform canvasRt, Camera cam, Vector3 dunya, out Vector2 yerel)
    {
        yerel = Vector2.zero;
        Canvas canvas = canvasRt.GetComponent<Canvas>();
        Camera uiCam = null;
        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            uiCam = canvas.worldCamera != null ? canvas.worldCamera : cam;

        Vector3 ekran = cam.WorldToScreenPoint(dunya);
        if (ekran.z < 0f)
            return false;

        return RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRt, new Vector2(ekran.x, ekran.y), uiCam, out yerel);
    }

    /// <summary>Noktayı tuval merkezine göre yerleştirir. pivot, butonun hangi kenarının o noktada duracağını söyler.</summary>
    static void MerkezeKoy(RectTransform rt, RectTransform canvasRt, Vector2 yerel, Vector2 pivot)
    {
        Rect alan = canvasRt.rect;
        Vector2 merkez = new Vector2(
            (0.5f - canvasRt.pivot.x) * alan.width,
            (0.5f - canvasRt.pivot.y) * alan.height);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = pivot;
        rt.anchoredPosition = yerel - merkez;
    }

    /// <summary>Karakterin solunda ve sağında ok.</summary>
    static void OklariKur(Transform canvas, AvatarSecimEkrani secim)
    {
        Button sol = OkButonu(canvas, "SolOk", new Vector2(0.58f, 0.42f), true);
        sol.onClick.AddListener(secim.OncekiHayvan);

        Button sag = OkButonu(canvas, "SagOk", new Vector2(0.86f, 0.42f), false);
        sag.onClick.AddListener(secim.SonrakiHayvan);
    }

    /// <summary>Sol kenara yaslı hap buton.</summary>
    static Button HapButon(Transform parent, string ad, Vector2 pos, Vector2 size, Color renk)
    {
        Button btn = Buton(parent, ad, pos, size, renk);
        Image img = btn.GetComponent<Image>();
        img.sprite = HapSpriteAl();
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1f;
        RectTransform rt = btn.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(0f, 0.5f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return btn;
    }

    /// <summary>Krem daire içinde ok. Sola bakması için ikon çevrilir.</summary>
    static Button OkButonu(Transform parent, string ad, Vector2 anchor, bool sola)
    {
        Button btn = Buton(parent, ad, Vector2.zero, new Vector2(130f, 130f), new Color(0.98f, 0.95f, 0.88f, 1f));
        Image img = btn.GetComponent<Image>();
        img.sprite = DaireSpriteAl();
        img.type = Image.Type.Simple;
        RectTransform rt = btn.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;

        GolgeEkle(btn.gameObject, new Color(0.35f, 0.20f, 0.10f, 0.28f), new Vector2(0f, -6f));

        GameObject ikon = new GameObject("Ikon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        ikon.transform.SetParent(btn.transform, false);
        RectTransform ikonRt = ikon.GetComponent<RectTransform>();
        ikonRt.anchorMin = new Vector2(0.16f, 0.22f);
        ikonRt.anchorMax = new Vector2(0.84f, 0.78f);
        ikonRt.offsetMin = Vector2.zero;
        ikonRt.offsetMax = Vector2.zero;
        if (sola)
            ikonRt.localScale = new Vector3(-1f, 1f, 1f);

        Image ikonImg = ikon.GetComponent<Image>();
        ikonImg.sprite = OkSpriteYukle();
        ikonImg.preserveAspect = true;
        ikonImg.raycastTarget = false;
        return btn;
    }

    static void ButonYazisi(Transform parent, string metin, float punto, Color renk, TMP_FontAsset font)
    {
        if (font == null)
        {
            TextEkle(parent, metin, Mathf.RoundToInt(punto), renk);
            return;
        }

        GameObject go = new GameObject("Yazi", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = metin;
        tmp.font = font;
        tmp.fontSize = punto;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = renk;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
    }

    static TMP_FontAsset SoruFontuYukle()
    {
        // Oyunun tek fontu (eski ad korundu; asset artık OyunFontu)
        return OyunFontu.Al();
    }

    /// <summary>Okun ana gövdesi. Editörde dilim, build'de dosyadaki aynı dikdörtgen.</summary>
    static Sprite OkSpriteYukle()
    {
#if UNITY_EDITOR
        Object[] hepsi = AssetDatabase.LoadAllAssetsAtPath("Assets/_Art/Avatar/UI/ui_icon_sag_ok.png");
        if (hepsi != null)
        {
            for (int i = 0; i < hepsi.Length; i++)
            {
                Sprite s = hepsi[i] as Sprite;
                if (s != null && s.name == "ui_icon_sag_ok_0")
                    return s;
            }
        }
#endif
        string tam = Path.Combine(Application.dataPath, "_Art/Avatar/UI/ui_icon_sag_ok.png");
        if (!File.Exists(tam))
            // Build: ham dosya yok, katalogdaki aynı dilim
            return GorselKatalogu.SpriteBul("Assets/_Art/Avatar/UI/ui_icon_sag_ok.png", "ui_icon_sag_ok_0");

        byte[] bayt = File.ReadAllBytes(tam);
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!tex.LoadImage(bayt))
            return null;

        // Sprite sheet'teki büyük ok (meta rect)
        const int x = 13;
        const int y = 75;
        const int w = 495;
        const int h = 366;
        if (x + w > tex.width || y + h > tex.height)
            return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);

        return Sprite.Create(tex, new Rect(x, y, w, h), new Vector2(0.5f, 0.5f), 100f);
    }

    /// <summary>Soldaki katalog paneli + sekmeleri + seçenek ızgaralarını kurar.</summary>
    static void SolPaneliKur(AvatarSecimEkrani secim, AvatarGorunumu gorunum)
    {
        // Aksesuar sprite'ları yoksa art'tan doldur
        AksesuarVerisiniGarantiEt(gorunum);

        Transform canvas = secim.transform;

        GameObject sol = Panel(canvas, "SolPanel", new Color(0.94f, 0.95f, 0.98f, 1f));
        Stretch(sol.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(0.48f, 1f), Vector2.zero, Vector2.zero);
        YuvarlakYap(sol.GetComponent<Image>(), true);
        GolgeEkle(sol, new Color(0.04f, 0.05f, 0.10f, 0.22f), new Vector2(10f, 0f));
        GolgeEkle(sol, new Color(0.04f, 0.05f, 0.10f, 0.16f), new Vector2(22f, -2f));
        GolgeEkle(sol, new Color(0.04f, 0.05f, 0.10f, 0.10f), new Vector2(40f, -4f));
        GolgeEkle(sol, new Color(0.04f, 0.05f, 0.10f, 0.05f), new Vector2(64f, -6f));

        GameObject ustIsik = Panel(sol.transform, "UstIsik", new Color(1f, 1f, 1f, 0.35f));
        Stretch(ustIsik.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -70f), Vector2.zero);
        ustIsik.GetComponent<Image>().raycastTarget = false;

        GameObject kenar1 = Panel(sol.transform, "Kenar1", new Color(0.08f, 0.09f, 0.14f, 0.22f));
        Stretch(kenar1.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-18f, 0f), Vector2.zero);
        kenar1.GetComponent<Image>().raycastTarget = false;
        GameObject kenar2 = Panel(sol.transform, "Kenar2", new Color(0.08f, 0.09f, 0.14f, 0.10f));
        Stretch(kenar2.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-36f, 0f), Vector2.zero);
        kenar2.GetComponent<Image>().raycastTarget = false;

        // Üst sekme çubuğu
        GameObject sekmeCubugu = Panel(sol.transform, "SekmeCubugu", new Color(0.88f, 0.90f, 0.95f, 1f));
        RectTransform sekmeRt = sekmeCubugu.GetComponent<RectTransform>();
        Stretch(sekmeRt, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -112f), new Vector2(-20f, -18f));
        YuvarlakYap(sekmeCubugu.GetComponent<Image>(), true);
        GolgeEkle(sekmeCubugu, new Color(0.08f, 0.09f, 0.14f, 0.18f), new Vector2(0f, -4f));
        GolgeEkle(sekmeCubugu, new Color(0.08f, 0.09f, 0.14f, 0.08f), new Vector2(0f, -10f));
        HorizontalLayoutGroup sekmeLay = sekmeCubugu.AddComponent<HorizontalLayoutGroup>();
        sekmeLay.spacing = 10f;
        sekmeLay.padding = new RectOffset(10, 10, 10, 10);
        sekmeLay.childAlignment = TextAnchor.MiddleCenter;
        sekmeLay.childForceExpandWidth = true;
        sekmeLay.childForceExpandHeight = true;

        Button karakterSekme = SekmeButon(sekmeCubugu.transform, "KarakterSekme", "Karakter");
        Button renkSekme = SekmeButon(sekmeCubugu.transform, "RenkSekme", "Renk");
        Button aksesuarSekme = SekmeButon(sekmeCubugu.transform, "AksesuarSekme", "Aksesuar");

        karakterSekme.onClick.AddListener(secim.KarakterSekmesiniAc);
        renkSekme.onClick.AddListener(secim.RenkSekmesiniAc);
        aksesuarSekme.onClick.AddListener(secim.AksesuarSekmesiniAc);

        // İçerik alanı (sekme ile değişen paneller)
        GameObject icerik = new GameObject("IcerikAlani", typeof(RectTransform));
        icerik.transform.SetParent(sol.transform, false);
        Stretch(icerik.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(20f, 140f), new Vector2(-20f, -120f));

        // Sol panel ~%48 genişlik: hücreler satırı doldursun, boş alan kalmasın
        GameObject karakterPaneli = IzgaraPanel(icerik.transform, "KarakterPaneli", new Vector2(400f, 420f), 20f, 2);
        GameObject renkPaneli = IzgaraPanel(icerik.transform, "RenkPaneli", new Vector2(190f, 190f), 18f, 4);
        GameObject aksesuarKoku = ScrollIzgara(icerik.transform, "AksesuarPaneli", new Vector2(260f, 260f), 16f, 3);
        Transform aksesuarIcerikT = aksesuarKoku.transform.Find("Viewport/Icerik");
        Transform aksesuarParent = aksesuarIcerikT != null ? aksesuarIcerikT : aksesuarKoku.transform;

        KarakterKartlariniKur(karakterPaneli.transform, gorunum);
        RenkKartlariniKur(renkPaneli.transform, gorunum);
        AksesuarKartlariniKur(aksesuarParent, gorunum);

        secim.karakterPaneli = karakterPaneli;
        secim.renkPaneli = renkPaneli;
        secim.aksesuarPaneli = aksesuarKoku;
        secim.karakterSekmeButon = karakterSekme;
        secim.renkSekmeButon = renkSekme;
        secim.aksesuarSekmeButon = aksesuarSekme;

        // Devam butonu sol panelin altında
        Button devam = Buton(sol.transform, "DevamButon", Vector2.zero, new Vector2(340f, 92f), new Color(0.22f, 0.72f, 0.48f));
        YuvarlakYap(devam.GetComponent<Image>(), true);
        RectTransform devamRt = devam.GetComponent<RectTransform>();
        devamRt.anchorMin = new Vector2(0.5f, 0f);
        devamRt.anchorMax = new Vector2(0.5f, 0f);
        devamRt.pivot = new Vector2(0.5f, 0f);
        devamRt.anchoredPosition = new Vector2(0f, 28f);
        TextEkle(devam.transform, "Devam", 42, Color.white);
        GolgeEkle(devam.gameObject, new Color(0.08f, 0.32f, 0.18f, 0.40f), new Vector2(0f, -6f));
        GolgeEkle(devam.gameObject, new Color(0.08f, 0.32f, 0.18f, 0.18f), new Vector2(0f, -14f));
        devam.onClick.AddListener(secim.DevamEt);

        // Açılışta karakter sekmesi görünsün
        secim.KarakterSekmesiniAc();

        // Kayıtlı seçime göre çerçeveleri boya
        SecimVurgusu.HepsiniYenile();
    }

    /// <summary>Inspector'daki hayvan listesinden kart üretir; listeyi değiştirmez.</summary>
    static void KarakterKartlariniKur(Transform parent, AvatarGorunumu gorunum)
    {
        if (gorunum == null || gorunum.hayvanlar == null)
            return;

        for (int i = 0; i < gorunum.hayvanlar.Length; i++)
        {
            HayvanGorseli hayvan = gorunum.hayvanlar[i];
            if (hayvan == null)
                continue;

            GameObject kart = Kart(parent, "Karakter" + i);
            Image kapak = kart.GetComponent<Image>();
            kapak.color = new Color(1f, 1f, 1f, 1f);
            YuvarlakYap(kapak, true);
            KartGolgeEkle(kart);

            GameObject resimGo = new GameObject("Resim", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            resimGo.transform.SetParent(kart.transform, false);
            RectTransform resimRt = resimGo.GetComponent<RectTransform>();
            Stretch(resimRt, new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.96f), Vector2.zero, Vector2.zero);
            Image resim = resimGo.GetComponent<Image>();
            resim.sprite = hayvan.normalPoz;
            resim.preserveAspect = true;
            resim.color = Color.white;
            resim.raycastTarget = false;

            GameObject yaziGo = new GameObject("Ad", typeof(RectTransform));
            yaziGo.transform.SetParent(kart.transform, false);
            Stretch(yaziGo.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0.22f), Vector2.zero, Vector2.zero);
            string ad = string.IsNullOrEmpty(hayvan.hayvanAdi) ? ("Karakter " + (i + 1)) : hayvan.hayvanAdi;
            TextEkle(yaziGo.transform, ad, 34, new Color(0.16f, 0.16f, 0.18f));

            Button btn = kart.GetComponent<Button>();
            HayvanSecici secici = kart.AddComponent<HayvanSecici>();
            secici.avatarGorunumu = gorunum;
            secici.hayvanIndex = i;
            btn.onClick.AddListener(secici.BuHayvaniSec);

            SecimVurgusuEkle(kart, SecimVurgusu.Tur.Hayvan, i);
        }
    }

    /// <summary>Orijinal 4 rengi korur, ten ve canlı renklerle paleti genişletir.</summary>
    static void RenkKartlariniKur(Transform parent, AvatarGorunumu gorunum)
    {
        Color[] renkler =
        {
            Color.white,
            new Color(1f, 0.55f, 0.2f),
            new Color(1f, 0.6f, 0.8f),
            new Color(0.4f, 0.75f, 1f),
            new Color(1.00f, 0.88f, 0.74f),
            new Color(0.90f, 0.68f, 0.48f),
            new Color(0.62f, 0.40f, 0.26f),
            new Color(1.00f, 0.86f, 0.28f),
            new Color(0.42f, 0.82f, 0.48f),
            new Color(0.72f, 0.48f, 0.95f),
            new Color(0.95f, 0.32f, 0.34f),
            new Color(0.55f, 0.58f, 0.62f),
            new Color(0.22f, 0.22f, 0.26f),
            new Color(0.42f, 0.90f, 0.82f),
            new Color(0.95f, 0.78f, 0.32f),
            new Color(0.78f, 0.88f, 1.00f)
        };

        for (int i = 0; i < renkler.Length; i++)
        {
            Button rb = Buton(parent, "Renk" + i, Vector2.zero, new Vector2(190f, 190f), Color.white);
            Image img = rb.GetComponent<Image>();
            img.sprite = DaireSpriteAl();
            img.color = renkler[i];
            img.preserveAspect = true;

            GolgeEkle(rb.gameObject, new Color(0.10f, 0.12f, 0.16f, 0.28f), new Vector2(0f, -5f));
            Outline cerceve = rb.gameObject.AddComponent<Outline>();
            cerceve.effectColor = new Color(1f, 1f, 1f, 0.85f);
            cerceve.effectDistance = new Vector2(3f, -3f);

            RenkSecici rs = rb.gameObject.AddComponent<RenkSecici>();
            rs.avatarGorunumu = gorunum;
            rs.builtinRenk = renkler[i];
            rb.onClick.AddListener(rs.BuButonunRenginiSec);

            SecimVurgusuEkle(rb.gameObject, SecimVurgusu.Tur.Renk, i, renkler[i]);
        }
    }

    /// <summary>
    /// aksesuarlar / hayvan aksesuarAyarlari boş veya spritesizse art klasöründen doldurur.
    /// </summary>
    static void AksesuarVerisiniGarantiEt(AvatarGorunumu gorunum)
    {
        if (gorunum == null)
            return;

#if UNITY_EDITOR
        bool katalogEksik = gorunum.aksesuarlar == null || gorunum.aksesuarlar.Length == 0;
        if (!katalogEksik)
        {
            katalogEksik = true;
            for (int i = 0; i < gorunum.aksesuarlar.Length; i++)
            {
                if (gorunum.aksesuarlar[i] != null && gorunum.aksesuarlar[i].sprite != null)
                {
                    katalogEksik = false;
                    break;
                }
            }
        }

        if (katalogEksik)
            gorunum.aksesuarlar = AksesuarKatalogYukle();

        if (gorunum.hayvanlar != null)
        {
            for (int h = 0; h < gorunum.hayvanlar.Length && h < HayvanAksesuarKlasor.Length; h++)
            {
                HayvanGorseli hayvan = gorunum.hayvanlar[h];
                if (hayvan == null)
                    continue;

                bool satirEksik = hayvan.aksesuarAyarlari == null ||
                    hayvan.aksesuarAyarlari.Length == 0 ||
                    HayvanAksesuarSpriteEksik(hayvan);
                if (satirEksik)
                {
                    hayvan.aksesuarAyarlari = HayvanAksesuarSatirlariniYukle(
                        HayvanAksesuarKlasor[h], SapkaY[h], GozlukY[h]);
                }
            }
        }

        gorunum.AksesuarAyarlariniSenkronizeEt();
        gorunum.SablonOlarakKaydet();
        gorunum.Guncelle();
#endif
    }

#if UNITY_EDITOR
    static bool HayvanAksesuarSpriteEksik(HayvanGorseli hayvan)
    {
        if (hayvan.aksesuarAyarlari == null || hayvan.aksesuarAyarlari.Length == 0)
            return true;
        for (int i = 0; i < hayvan.aksesuarAyarlari.Length; i++)
        {
            if (hayvan.aksesuarAyarlari[i] != null && hayvan.aksesuarAyarlari[i].sprite != null)
                return false;
        }
        return true;
    }

    static AksesuarGorseli[] AksesuarKatalogYukle()
    {
        string klasor = "Assets/_Art/Avatar/Aksesuar/kedi";
        List<AksesuarGorseli> list = new List<AksesuarGorseli>();
        for (int i = 0; i < AksesuarDosyaAdlari.Length; i++)
        {
            Sprite s = ArtSpriteYukle(klasor + "/" + AksesuarDosyaAdlari[i] + ".png");
            if (s == null)
                continue;
            list.Add(new AksesuarGorseli
            {
                sprite = s,
                olcek = 1f,
                yerelOfset = Vector2.zero
            });
        }
        return list.ToArray();
    }

    static HayvanAksesuarAyari[] HayvanAksesuarSatirlariniYukle(string klasorAdi, float sapkaY, float gozlukY)
    {
        string klasor = "Assets/_Art/Avatar/Aksesuar/" + klasorAdi;
        HayvanAksesuarAyari[] satirlar = new HayvanAksesuarAyari[AksesuarDosyaAdlari.Length];
        for (int i = 0; i < AksesuarDosyaAdlari.Length; i++)
        {
            string ad = AksesuarDosyaAdlari[i];
            bool gozluk = ad.Contains("gozluk") || ad.Contains("gunes");
            satirlar[i] = new HayvanAksesuarAyari
            {
                aksesuarAdi = ad,
                sprite = ArtSpriteYukle(klasor + "/" + ad + ".png"),
                ofset = new Vector2(0f, gozluk ? gozlukY : sapkaY),
                olcekCarpani = 1f
            };
        }
        return satirlar;
    }

    static Sprite ArtSpriteYukle(string yol)
    {
        Object[] hepsi = AssetDatabase.LoadAllAssetsAtPath(yol);
        if (hepsi != null)
        {
            for (int i = 0; i < hepsi.Length; i++)
            {
                Sprite s = hepsi[i] as Sprite;
                if (s != null)
                    return s;
            }
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }
#endif

    /// <summary>Inspector'daki aksesuar listesini kart olarak ekler; ayarları değiştirmez.</summary>
    static void AksesuarKartlariniKur(Transform parent, AvatarGorunumu gorunum)
    {
        // Yok kartı
        GameObject yokKart = Kart(parent, "AksesuarYok");
        yokKart.GetComponent<Image>().color = new Color(0.93f, 0.94f, 0.96f, 1f);
        YuvarlakYap(yokKart.GetComponent<Image>(), true);
        KartGolgeEkle(yokKart);
        TextEkle(yokKart.transform, "Yok", 40, new Color(0.2f, 0.2f, 0.22f));
        AksesuarSecici yokSec = yokKart.AddComponent<AksesuarSecici>();
        yokSec.avatarGorunumu = gorunum;
        yokSec.aksesuarIndex = -1;
        yokKart.GetComponent<Button>().onClick.AddListener(yokSec.BuAksesuariSec);
        SecimVurgusuEkle(yokKart, SecimVurgusu.Tur.Aksesuar, -1);

        if (gorunum == null || gorunum.aksesuarlar == null)
            return;

        for (int i = 0; i < gorunum.aksesuarlar.Length; i++)
        {
            AksesuarGorseli aks = gorunum.aksesuarlar[i];
            GameObject kart = Kart(parent, "Aksesuar" + i);
            kart.GetComponent<Image>().color = Color.white;
            YuvarlakYap(kart.GetComponent<Image>(), true);
            KartGolgeEkle(kart);

            if (aks != null && aks.sprite != null)
            {
                GameObject resimGo = new GameObject("Resim", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                resimGo.transform.SetParent(kart.transform, false);
                Stretch(resimGo.GetComponent<RectTransform>(), new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.9f), Vector2.zero, Vector2.zero);
                Image resim = resimGo.GetComponent<Image>();
                resim.sprite = aks.sprite;
                resim.preserveAspect = true;
                resim.color = Color.white;
                resim.raycastTarget = false;
            }

            AksesuarSecici asec = kart.AddComponent<AksesuarSecici>();
            asec.avatarGorunumu = gorunum;
            asec.aksesuarIndex = i;
            kart.GetComponent<Button>().onClick.AddListener(asec.BuAksesuariSec);
            SecimVurgusuEkle(kart, SecimVurgusu.Tur.Aksesuar, i);
        }
    }

    /// <summary>Karta seçim çerçevesi + tik rozeti ekler.</summary>
    static void SecimVurgusuEkle(GameObject kart, SecimVurgusu.Tur tur, int indeks, Color renk = default)
    {
        SecimVurgusu v = kart.GetComponent<SecimVurgusu>();
        if (v == null)
            v = kart.AddComponent<SecimVurgusu>();
        v.tur = tur;
        v.indeks = indeks;
        v.renk = renk;
        v.Kur();
    }

    static GameObject IzgaraPanel(Transform parent, string ad, Vector2 hucre, float bosluk, int sutun = 2)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Image img = go.GetComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0f);
        img.raycastTarget = false;

        GridLayoutGroup grid = go.AddComponent<GridLayoutGroup>();
        grid.cellSize = hucre;
        grid.spacing = new Vector2(bosluk, bosluk);
        grid.padding = new RectOffset(16, 16, 16, 16);
        // Üst-orta: satır paneli yatayda doldurur
        grid.childAlignment = TextAnchor.UpperCenter;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = sutun;
        return go;
    }

    static GameObject ScrollIzgara(Transform parent, string ad, Vector2 hucre, float bosluk, int sutun = 3)
    {
        GameObject scrollGo = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(ScrollRect));
        scrollGo.transform.SetParent(parent, false);
        Stretch(scrollGo.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Image bg = scrollGo.GetComponent<Image>();
        bg.color = new Color(1f, 1f, 1f, 0f);
        bg.raycastTarget = true;

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Mask));
        viewport.transform.SetParent(scrollGo.transform, false);
        Stretch(viewport.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-22f, 0f));
        Image vpImg = viewport.GetComponent<Image>();
        vpImg.color = Color.white;
        viewport.GetComponent<Mask>().showMaskGraphic = false;

        GameObject icerik = new GameObject("Icerik", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
        icerik.transform.SetParent(viewport.transform, false);
        RectTransform icerikRt = icerik.GetComponent<RectTransform>();
        icerikRt.anchorMin = new Vector2(0f, 1f);
        icerikRt.anchorMax = new Vector2(1f, 1f);
        icerikRt.pivot = new Vector2(0.5f, 1f);
        icerikRt.anchoredPosition = Vector2.zero;
        icerikRt.sizeDelta = new Vector2(0f, 0f);

        GridLayoutGroup grid = icerik.GetComponent<GridLayoutGroup>();
        grid.cellSize = hucre;
        grid.spacing = new Vector2(bosluk, bosluk);
        grid.padding = new RectOffset(12, 12, 12, 12);
        grid.childAlignment = TextAnchor.UpperCenter;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = sutun;

        ContentSizeFitter fitter = icerik.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Scrollbar kaydirma = DikeyKaydirmaCubugu(scrollGo.transform);

        ScrollRect scroll = scrollGo.GetComponent<ScrollRect>();
        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.content = icerikRt;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Elastic;
        scroll.inertia = true;
        scroll.decelerationRate = 0.03f;
        scroll.scrollSensitivity = 90f;
        scroll.verticalScrollbar = kaydirma;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        scroll.verticalScrollbarSpacing = 6f;
        return scrollGo;
    }

    /// <summary>Aksesuar listesi için sağdaki dikey kaydırma çubuğu.</summary>
    static Scrollbar DikeyKaydirmaCubugu(Transform parent)
    {
        GameObject sbGo = new GameObject("Scrollbar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Scrollbar));
        sbGo.transform.SetParent(parent, false);
        RectTransform sbRt = sbGo.GetComponent<RectTransform>();
        sbRt.anchorMin = new Vector2(1f, 0f);
        sbRt.anchorMax = new Vector2(1f, 1f);
        sbRt.pivot = new Vector2(1f, 1f);
        sbRt.sizeDelta = new Vector2(16f, 0f);
        sbRt.anchoredPosition = Vector2.zero;
        Image sbBg = sbGo.GetComponent<Image>();
        sbBg.color = new Color(0.88f, 0.89f, 0.92f, 1f);

        GameObject alan = new GameObject("Sliding Area", typeof(RectTransform));
        alan.transform.SetParent(sbGo.transform, false);
        Stretch(alan.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(3f, 8f), new Vector2(-3f, -8f));

        GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        handle.transform.SetParent(alan.transform, false);
        Stretch(handle.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Image handleImg = handle.GetComponent<Image>();
        handleImg.color = new Color(0.48f, 0.50f, 0.56f, 1f);

        Scrollbar sb = sbGo.GetComponent<Scrollbar>();
        sb.handleRect = handle.GetComponent<RectTransform>();
        sb.targetGraphic = handleImg;
        sb.direction = Scrollbar.Direction.BottomToTop;
        sb.size = 0.3f;
        return sb;
    }

    static Button SekmeButon(Transform parent, string ad, string yazi)
    {
        Button btn = Buton(parent, ad, Vector2.zero, new Vector2(180f, 64f), new Color(0.96f, 0.97f, 0.99f, 1f));
        YuvarlakYap(btn.GetComponent<Image>(), true);
        LayoutElement le = btn.gameObject.AddComponent<LayoutElement>();
        le.flexibleWidth = 1f;
        le.minHeight = 64f;
        GolgeEkle(btn.gameObject, new Color(0.08f, 0.09f, 0.14f, 0.20f), new Vector2(0f, -3f));
        GolgeEkle(btn.gameObject, new Color(0.08f, 0.09f, 0.14f, 0.08f), new Vector2(0f, -8f));
        TextEkle(btn.transform, yazi, 30, new Color(0.18f, 0.18f, 0.2f));
        return btn;
    }

    static GameObject Kart(Transform parent, string ad)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.color = Color.white;
        // Ortak tıklama sesi — seçim mantığına dokunmaz
        go.AddComponent<ButonTiklamaSesi>();
        return go;
    }

    /// <summary>Kartın altına yumuşak gölge ve ince çerçeve ekler.</summary>
    static void KartGolgeEkle(GameObject kart)
    {
        GolgeEkle(kart, new Color(0.08f, 0.10f, 0.16f, 0.22f), new Vector2(0f, -6f));
        GolgeEkle(kart, new Color(0.08f, 0.10f, 0.16f, 0.10f), new Vector2(0f, -14f));
        Outline cerceve = kart.AddComponent<Outline>();
        cerceve.effectColor = new Color(1f, 1f, 1f, 0.55f);
        cerceve.effectDistance = new Vector2(1f, -1f);
    }

    /// <summary>Image'i 9-slice yuvarlak köşeli yapar.</summary>
    static void YuvarlakYap(Image img, bool sliced)
    {
        if (img == null)
            return;
        img.sprite = YuvarlakKareSpriteAl();
        img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.pixelsPerUnitMultiplier = sliced ? 1.15f : 1f;
    }

    /// <summary>Unity UI Shadow ile düşen gölge ekler.</summary>
    static void GolgeEkle(GameObject go, Color renk, Vector2 mesafe)
    {
        Shadow golge = go.AddComponent<Shadow>();
        golge.effectColor = renk;
        golge.effectDistance = mesafe;
        golge.useGraphicAlpha = true;
    }

    static GameObject Panel(Transform parent, string ad, Color renk)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.color = renk;
        img.sprite = KareSpriteAl();
        img.type = Image.Type.Simple;
        return go;
    }

    static Button Buton(Transform parent, string ad, Vector2 pos, Vector2 size, Color renk)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.GetComponent<Image>();
        img.color = renk;
        img.sprite = KareSpriteAl();
        // Ortak tıklama sesi — OnClick işine karışmaz
        go.AddComponent<ButonTiklamaSesi>();
        return go.GetComponent<Button>();
    }

    static Text TextEkle(Transform parent, string metin, int punto, Color renk)
    {
        GameObject go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        Text t = go.AddComponent<Text>();
        t.text = metin;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = renk;
        t.fontSize = punto;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.raycastTarget = false;
        RectTransform rt = t.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return t;
    }

    static void Stretch(RectTransform rt, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
    }

    static void SpriteObje(Transform parent, string ad, Sprite sprite, Color renk, Vector3 pos, Vector3 olcek, int sira)
    {
        GameObject go = new GameObject(ad);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = olcek;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = renk;
        sr.sortingOrder = sira;
    }

    static Sprite KareSpriteAl()
    {
        if (kareSprite != null)
            return kareSprite;

        Texture2D t = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color[] px = new Color[16];
        for (int i = 0; i < px.Length; i++)
            px[i] = Color.white;
        t.SetPixels(px);
        t.Apply();
        t.filterMode = FilterMode.Bilinear;
        kareSprite = Sprite.Create(t, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
        kareSprite.name = "KareSprite";
        return kareSprite;
    }

    static Sprite DaireSpriteAl()
    {
        if (daireSprite != null)
            return daireSprite;

        int s = 64;
        Texture2D t = new Texture2D(s, s, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        float c = (s - 1) * 0.5f;
        float r = c - 1f;
        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float dx = x - c;
                float dy = y - c;
                t.SetPixel(x, y, (dx * dx + dy * dy) <= r * r ? Color.white : Color.clear);
            }
        }
        t.Apply();
        daireSprite = Sprite.Create(t, new Rect(0f, 0f, s, s), new Vector2(0.5f, 0.5f), s);
        daireSprite.name = "DaireSprite";
        return daireSprite;
    }

    /// <summary>9-slice yuvarlak köşeli beyaz kare üretir (kart ve panel için).</summary>
    static Sprite YuvarlakKareSpriteAl()
    {
        if (yuvarlakKareSprite != null)
            return yuvarlakKareSprite;

        int s = 64;
        int r = 14;
        Texture2D t = new Texture2D(s, s, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        t.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float cx = Mathf.Clamp(x, r, s - 1 - r);
                float cy = Mathf.Clamp(y, r, s - 1 - r);
                float dx = x - cx;
                float dy = y - cy;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                Color c = Color.white;
                if (d > r)
                    c = Color.clear;
                else if (d > r - 1.2f)
                    c.a = Mathf.Clamp01(r - d);
                t.SetPixel(x, y, c);
            }
        }
        t.Apply();
        yuvarlakKareSprite = Sprite.Create(
            t,
            new Rect(0f, 0f, s, s),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(r, r, r, r));
        yuvarlakKareSprite.name = "YuvarlakKareSprite";
        return yuvarlakKareSprite;
    }

    /// <summary>Uçları yuvarlak hap. Geniş butonda 9-slice ile şeker gibi durur.</summary>
    static Sprite HapSpriteAl()
    {
        if (hapSprite != null)
            return hapSprite;

        int s = 64;
        int r = 30;
        Texture2D t = new Texture2D(s, s, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        t.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float cx = Mathf.Clamp(x, r, s - 1 - r);
                float cy = Mathf.Clamp(y, r, s - 1 - r);
                float dx = x - cx;
                float dy = y - cy;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                Color c = Color.white;
                if (d > r)
                    c = Color.clear;
                else if (d > r - 1.2f)
                    c.a = Mathf.Clamp01(r - d);
                t.SetPixel(x, y, c);
            }
        }
        t.Apply();
        hapSprite = Sprite.Create(
            t,
            new Rect(0f, 0f, s, s),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(r, r, r, r));
        hapSprite.name = "HapSprite";
        return hapSprite;
    }

    static void EventSystemiGarantiEt()
    {
        EventSystem es = Object.FindAnyObjectByType<EventSystem>();
        if (es == null)
        {
            GameObject go = new GameObject("EventSystem");
            es = go.AddComponent<EventSystem>();
        }

#if ENABLE_INPUT_SYSTEM
        if (es.GetComponent<InputSystemUIInputModule>() == null)
            es.gameObject.AddComponent<InputSystemUIInputModule>();
        StandaloneInputModule eski = es.GetComponent<StandaloneInputModule>();
        if (eski != null)
            Object.DestroyImmediate(eski);
#else
        if (es.GetComponent<StandaloneInputModule>() == null)
            es.gameObject.AddComponent<StandaloneInputModule>();
#endif
    }
}
