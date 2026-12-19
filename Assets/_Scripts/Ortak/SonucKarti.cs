using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// İki mini oyunun ortak bitiş (oyun sonu) kartı. Çocuklara uygun, canlı görünüm:
/// mor-pembe perde, arkada dönen güneş ışınları, turuncu çerçeveli krem kart, kenarlarda renkli konfeti
/// noktaları, pembe kurdele üstünde büyük tebrik, ortası büyük 3 yıldız, turkuaz "Doğru: N" rozeti
/// ve renkli büyük buton satırı. Parçalar <see cref="SonucEkraniAnimasyonu"/> ile canlanır.
/// Yöneticilerin ve testlerin aradığı adlar korunur: BitisKart, BitisTebrik, BitisSkor,
/// Yildizlar/Yildiz1..3, ButonSatiri (TekrarDene, AnaMenu, SonrakiLevel).
/// </summary>
public static class SonucKarti
{
    /// <summary>Kurulan kartın yöneticiye bağlanacak parçaları.</summary>
    public struct Parcalar
    {
        public TextMeshProUGUI tebrik;
        public TextMeshProUGUI skor;
        public Image[] yildizlar;
        public SonucButonSatiri.Dugmeler dugmeler;
    }

    public static readonly Vector2 KartBoyutu = new Vector2(860f, 680f);

    // Renkler (doygun, sıcak; koyu arka planda net)
    static readonly Color PerdeRengi = new Color(0.24f, 0.09f, 0.40f, 0.66f);
    static readonly Color IsinRengi = new Color(1f, 0.90f, 0.40f, 0.42f);
    static readonly Color GolgeRengi = new Color(0.10f, 0.02f, 0.20f, 0.40f);
    static readonly Color CerceveRengi = new Color(1f, 0.60f, 0.12f, 1f);
    static readonly Color KartIcRengi = new Color(1f, 0.97f, 0.88f, 1f);
    static readonly Color KurdeleRengi = new Color(1f, 0.32f, 0.50f, 1f);
    static readonly Color KurdeleKuyrukRengi = new Color(0.82f, 0.18f, 0.38f, 1f);
    static readonly Color RozetRengi = new Color(0.10f, 0.70f, 0.64f, 1f);

    static readonly Color[] KonfetiRenkleri =
    {
        new Color(1f, 0.33f, 0.45f, 0.9f),
        new Color(0.25f, 0.6f, 1f, 0.9f),
        new Color(0.3f, 0.8f, 0.35f, 0.9f),
        new Color(1f, 0.78f, 0.15f, 0.9f),
        new Color(0.7f, 0.4f, 0.95f, 0.9f),
    };

    // Kart içi süs noktaları: (x, y, çap) — köşelerde, içeriğin dışında
    static readonly Vector3[] KonfetiNoktalari =
    {
        new Vector3(-370f, 230f, 26f), new Vector3(-330f, 270f, 16f), new Vector3(-385f, 120f, 18f),
        new Vector3(370f, 230f, 26f), new Vector3(332f, 272f, 16f), new Vector3(386f, 118f, 18f),
        new Vector3(-380f, -150f, 22f), new Vector3(-350f, -270f, 16f), new Vector3(-300f, -20f, 14f),
        new Vector3(380f, -150f, 22f), new Vector3(350f, -270f, 16f), new Vector3(300f, -20f, 14f),
    };

    /// <summary>
    /// Verilen tam ekran paneli perdeye çevirip içine kartı kurar. Eylemler null olabilir
    /// (yönetici butonları kendisi bağlıyorsa). Panel pasif bırakılmaz; çağıran karar verir.
    /// </summary>
    public static Parcalar Kur(
        GameObject panel,
        Sprite yildizSprite,
        Sprite tekrarSprite,
        Sprite sonrakiSprite,
        UnityAction anaMenuEylemi,
        UnityAction tekrarEylemi,
        UnityAction sonrakiEylemi)
    {
        RectTransform pRt = panel.GetComponent<RectTransform>();
        if (pRt == null) pRt = panel.AddComponent<RectTransform>();
        pRt.anchorMin = Vector2.zero;
        pRt.anchorMax = Vector2.one;
        pRt.offsetMin = Vector2.zero;
        pRt.offsetMax = Vector2.zero;

        Image perde = panel.GetComponent<Image>();
        if (perde == null) perde = panel.AddComponent<Image>();
        perde.sprite = UiSekilleri.DuzBeyazAl();
        perde.type = Image.Type.Simple;
        perde.color = PerdeRengi;
        // Arkadaki oyuna dokunuş geçmesin
        perde.raycastTarget = true;

        // Kartın arkasında dönen ışınlar
        Image isin = Resim(panel.transform, "Isinlar", UiSekilleri.IsinlarAl(), new Vector2(0f, 40f),
            new Vector2(1700f, 1700f), IsinRengi);

        // Kart gölgesi + turuncu çerçeve + krem iç
        Image golge = Resim(panel.transform, "KartGolgesi", null, new Vector2(0f, -6f), KartBoyutu, GolgeRengi);
        UiSekilleri.YuvarlakKoseUygula(golge, 60f);

        Image kart = Resim(panel.transform, "BitisKart", null, new Vector2(0f, 10f), KartBoyutu, CerceveRengi);
        UiSekilleri.YuvarlakKoseUygula(kart, 60f);
        Transform k = kart.transform;

        Image ic = Resim(k, "KartIc", null, Vector2.zero, KartBoyutu - new Vector2(36f, 36f), KartIcRengi);
        UiSekilleri.YuvarlakKoseUygula(ic, 46f);

        for (int i = 0; i < KonfetiNoktalari.Length; i++)
        {
            Vector3 n = KonfetiNoktalari[i];
            Resim(k, "Konfeti" + (i + 1), UiSekilleri.DaireAl(), new Vector2(n.x, n.y), new Vector2(n.z, n.z),
                KonfetiRenkleri[i % KonfetiRenkleri.Length]);
        }

        // Kurdele: iki kuyruk arkada, bant önde; hepsi birlikte süzülür
        GameObject kurdele = new GameObject("Kurdele", typeof(RectTransform));
        kurdele.transform.SetParent(k, false);
        RectTransform kurRt = Ortala(kurdele.GetComponent<RectTransform>(), new Vector2(0f, 332f), new Vector2(660f, 140f));
        Image kuyrukSol = Resim(kurdele.transform, "KuyrukSol", null, new Vector2(-285f, -26f), new Vector2(170f, 104f), KurdeleKuyrukRengi);
        UiSekilleri.YuvarlakKoseUygula(kuyrukSol, 22f);
        kuyrukSol.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 14f);
        Image kuyrukSag = Resim(kurdele.transform, "KuyrukSag", null, new Vector2(285f, -26f), new Vector2(170f, 104f), KurdeleKuyrukRengi);
        UiSekilleri.YuvarlakKoseUygula(kuyrukSag, 22f);
        kuyrukSag.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -14f);
        Image bant = Resim(kurdele.transform, "Bant", null, Vector2.zero, new Vector2(580f, 132f), KurdeleRengi);
        UiSekilleri.YuvarlakKoseUygula(bant, 40f);
        // Bandın üst kenarında ince parlama şeridi (yazının üstünde kalır, harflere değmez)
        Image parlama = Resim(bant.transform, "Parlama", null, new Vector2(0f, 50f), new Vector2(500f, 16f), new Color(1f, 1f, 1f, 0.30f));
        UiSekilleri.YuvarlakKoseUygula(parlama, 8f);

        TextMeshProUGUI tebrik = Yazi(k, "BitisTebrik", "Süper!", 88f, new Vector2(0f, 316f), new Vector2(520f, 124f));
        // Uzun tebrik ("Tekrar dene!") bandın dışına taşmasın
        tebrik.enableAutoSizing = true;
        tebrik.fontSizeMax = 88f;
        tebrik.fontSizeMin = 54f;
        tebrik.color = Color.white;
        tebrik.enableVertexGradient = true;
        tebrik.colorGradient = new VertexGradient(
            new Color32(255, 255, 255, 255),
            new Color32(255, 255, 255, 255),
            new Color32(255, 236, 150, 255),
            new Color32(255, 236, 150, 255));

        // Yıldızlar: ortadaki büyük ve yukarıda (kemer)
        GameObject yildizGrup = new GameObject("Yildizlar", typeof(RectTransform));
        yildizGrup.transform.SetParent(k, false);
        Ortala(yildizGrup.GetComponent<RectTransform>(), new Vector2(0f, 118f), new Vector2(600f, 220f));
        Image[] yildizlar = new Image[3];
        Vector2[] konum = { new Vector2(-195f, -12f), new Vector2(0f, 16f), new Vector2(195f, -12f) };
        float[] boy = { 155f, 195f, 155f };
        RectTransform[] yildizRt = new RectTransform[3];
        for (int i = 0; i < 3; i++)
        {
            Image y = Resim(yildizGrup.transform, "Yildiz" + (i + 1), yildizSprite, konum[i], new Vector2(boy[i], boy[i]), SonukYildizRengi);
            y.preserveAspect = true;
            yildizlar[i] = y;
            yildizRt[i] = y.rectTransform;
        }

        // "Doğru: N" turkuaz hap rozeti
        Image rozet = Resim(k, "SkorRozeti", null, new Vector2(0f, -62f), new Vector2(380f, 96f), RozetRengi);
        UiSekilleri.YuvarlakKoseUygula(rozet, 48f);
        TextMeshProUGUI skor = Yazi(k, "BitisSkor", "Doğru: 0", 58f, new Vector2(0f, -60f), new Vector2(360f, 90f));
        skor.color = Color.white;

        // Ana Menü | Yeniden Başla | Sonraki Seviye
        SonucButonSatiri.Dugmeler dugmeler = SonucButonSatiri.Kur(k, tekrarSprite, sonrakiSprite,
            anaMenuEylemi, tekrarEylemi, sonrakiEylemi);
        RectTransform satir = dugmeler.tekrar != null ? dugmeler.tekrar.transform.parent as RectTransform : null;
        if (satir != null)
            satir.anchoredPosition = new Vector2(0f, -228f);

        // Kontur en sonda: font malzemesi sorun çıkarsa kart yarım kalmasın
        KonturlariUygula(tebrik, skor);

        SonucEkraniAnimasyonu anim = panel.GetComponent<SonucEkraniAnimasyonu>();
        if (anim == null) anim = panel.AddComponent<SonucEkraniAnimasyonu>();
        anim.Bagla(kart.rectTransform, isin.rectTransform, kurRt, tebrik.rectTransform, satir, yildizRt);

        Parcalar p;
        p.tebrik = tebrik;
        p.skor = skor;
        p.yildizlar = yildizlar;
        p.dugmeler = dugmeler;
        return p;
    }

    /// <summary>
    /// Sahneye kaydedilmiş kartın parçalarını adlarından bulur (kurulumdaki adlar: BitisKart, BitisTebrik,
    /// BitisSkor, Yildizlar/Yildiz1..3, ButonSatiri/AnaMenu|AnaMenuButon, TekrarDene, SonrakiLevel).
    /// Eksik parça varsa false: çağıran kartı yeniden kurar. Dinleyici bağlamaz.
    /// </summary>
    public static bool SahnedenBagla(GameObject panel, out Parcalar p)
    {
        p = default(Parcalar);
        if (panel == null) return false;
        Transform kart = panel.transform.Find("BitisKart");
        if (kart == null) return false;

        Transform tebrikT = kart.Find("BitisTebrik");
        Transform skorT = kart.Find("BitisSkor");
        Transform grup = kart.Find("Yildizlar");
        Transform satir = kart.Find("ButonSatiri");
        if (tebrikT == null || skorT == null || grup == null || satir == null) return false;

        p.tebrik = tebrikT.GetComponent<TextMeshProUGUI>();
        p.skor = skorT.GetComponent<TextMeshProUGUI>();
        p.yildizlar = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            Transform y = grup.Find("Yildiz" + (i + 1));
            p.yildizlar[i] = y != null ? y.GetComponent<Image>() : null;
            if (p.yildizlar[i] == null) return false;
        }

        Transform ana = satir.Find("AnaMenu");
        if (ana == null) ana = satir.Find("AnaMenuButon");
        Transform tekrar = satir.Find("TekrarDene");
        Transform sonraki = satir.Find("SonrakiLevel");
        p.dugmeler.anaMenu = ana != null ? ana.GetComponent<Button>() : null;
        p.dugmeler.tekrar = tekrar != null ? tekrar.GetComponent<Button>() : null;
        p.dugmeler.sonraki = sonraki != null ? sonraki.GetComponent<Button>() : null;

        // Animasyonun parçaları da dolu olmalı (elle silinen kurdele vb. sessizce atlanmasın)
        SonucEkraniAnimasyonu anim = panel.GetComponent<SonucEkraniAnimasyonu>();
        bool animTamam = anim != null && anim.kart != null && anim.isinlar != null && anim.kurdele != null &&
                         anim.tebrik != null && anim.butonSatiri != null && anim.yildizlar != null && anim.yildizlar.Length == 3;

        return animTamam && p.tebrik != null && p.skor != null && p.dugmeler.anaMenu != null &&
               p.dugmeler.tekrar != null && p.dugmeler.sonraki != null;
    }

#if UNITY_EDITOR
    /// <summary>
    /// Editor: sahneye kaydetmeden önce TMP kontur örnek malzemelerini (Kontur'un fontMaterial kopyası)
    /// paylaşılan font malzemesine döndürür; yoksa kopya sahneye gömülür ve OyunFontu değişikliklerini almaz.
    /// </summary>
    public static void EditorGomuluMalzemeleriTemizle(GameObject kok)
    {
        foreach (TMP_Text yazi in kok.GetComponentsInChildren<TMP_Text>(true))
        {
            if (yazi.font != null && yazi.font.material != null)
                yazi.fontSharedMaterial = yazi.font.material;
            UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(yazi);
            UnityEditor.SerializedProperty fm = so.FindProperty("m_fontMaterial");
            if (fm != null && fm.objectReferenceValue != null && !UnityEditor.EditorUtility.IsPersistent(fm.objectReferenceValue))
            {
                Object kopya = fm.objectReferenceValue;
                fm.objectReferenceValue = null;
                so.ApplyModifiedPropertiesWithoutUndo();
                Object.DestroyImmediate(kopya);
            }
        }
    }
#endif

    /// <summary>
    /// Tebrik ve skor konturları. TMP örnek malzemesi sahneye kaydedilmediği için sahnede hazır duran
    /// kartta da çalışma zamanında yeniden çağrılır.
    /// </summary>
    public static void KonturlariUygula(TMP_Text tebrik, TMP_Text skor)
    {
        OyunFontu.Kontur(tebrik, 0.26f, new Color32(150, 25, 70, 255));
        OyunFontu.Kontur(skor, 0.22f, new Color32(10, 80, 75, 255));
    }

    // Sönük yıldız: koyu, yarı saydam siluet; yanan yıldızdan küçük
    public static readonly Color SonukYildizRengi = new Color(0.26f, 0.22f, 0.36f, 0.55f);
    public const float SonukYildizOlcegi = 0.82f;

    /// <summary>
    /// İlk <paramref name="yanik"/> yıldız kendi renkleriyle (sprite olduğu gibi), kalanı küçük koyu siluet.
    /// Yalnızca yananlar sallanır. Yanık yıldızların büyüme animasyonu EfektYoneticisi'nde.
    /// </summary>
    public static void YildizlariBoya(Image[] yildizlar, int yanik)
    {
        if (yildizlar == null)
            return;

        for (int i = 0; i < yildizlar.Length; i++)
        {
            if (yildizlar[i] == null) continue;
            bool yaniyor = i < yanik;
            yildizlar[i].enabled = true;
            yildizlar[i].color = yaniyor ? Color.white : SonukYildizRengi;
            yildizlar[i].rectTransform.localScale = Vector3.one * (yaniyor ? 1f : SonukYildizOlcegi);
            yildizlar[i].gameObject.SetActive(true);
        }

        SonucEkraniAnimasyonu anim = yildizlar.Length > 0 && yildizlar[0] != null
            ? yildizlar[0].GetComponentInParent<SonucEkraniAnimasyonu>(true)
            : null;
        if (anim != null)
            anim.sallananYildizSayisi = Mathf.Clamp(yanik, 0, yildizlar.Length);
    }

    static Image Resim(Transform parent, string ad, Sprite sprite, Vector2 konum, Vector2 boyut, Color renk)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        Ortala(go.GetComponent<RectTransform>(), konum, boyut);
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Simple;
        img.color = renk;
        // Süs: dokunuşu yalnızca butonlar yakalar
        img.raycastTarget = false;
        return img;
    }

    static TextMeshProUGUI Yazi(Transform parent, string ad, string metin, float boyut, Vector2 konum, Vector2 alan)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        OyunFontu.Uygula(tmp);
        tmp.text = metin;
        tmp.fontSize = boyut;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;
        Ortala(tmp.rectTransform, konum, alan);
        return tmp;
    }

    static RectTransform Ortala(RectTransform rt, Vector2 konum, Vector2 boyut)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = konum;
        rt.sizeDelta = boyut;
        return rt;
    }
}
