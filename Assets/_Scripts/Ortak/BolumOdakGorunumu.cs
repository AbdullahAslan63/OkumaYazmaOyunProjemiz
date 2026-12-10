using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Bir bölüme (güneş/gezegen) yaklaşıldığında ekran ortasında görünen katman:
/// gövdenin içine saçılmış harf/heceler + gövdenin çevresinde yörüngede dönen mini oyun uyduları.
/// Zamanlamayı GezegenSecimi verir (Guncelle: t 0–1 yakınlaşma ilerlemesi), bu sınıf yalnızca yerleşim/animasyon yapar.
/// Ekran uzayında çalışır; gövde ekran ortasında GovdeCap çapında görünür.
/// </summary>
public class BolumOdakGorunumu : MonoBehaviour
{
    public const float GovdeCap = 560f;   // yakınlaşınca gövdenin ekrandaki çapı (referans piksel)
    public const float UyduRx = 600f;
    public const float UyduRy = 300f;
    public const float UyduCap = 190f;
    private const float UyduDonusHizi = 0.25f; // rad/sn

    public class Harf
    {
        public RectTransform rt;
        public CanvasGroup grup;
        public Vector2 konum;
        public float donus;
        public float esik;      // t bu değeri geçince belirir
        public float sicrama;   // dokunma sıçraması (sn)
        public string metin;
    }

    public class Uydu
    {
        public RectTransform rt;
        public CanvasGroup grup;
        public Button buton;
        public MiniOyun oyun;
        public string hedef;
        public bool kilitli;
        public float aci;
        public float sallanma;
    }

    public int durak;
    [System.NonSerialized] public Bolum bolum;
    public readonly List<Harf> harfler = new List<Harf>();
    public readonly List<Uydu> uydular = new List<Uydu>();

    private RectTransform kok;
    private CanvasGroup kokGrup;
    private float sonZaman;

    public RectTransform Kok => kok;

    /// <summary>t = yakınlaşma ilerlemesi (0–1), zaman = ölçeksiz toplam süre, fs = ekrana sığdırma ölçeği.</summary>
    public void Guncelle(float t, float zaman, float fs)
    {
        if (kok == null) kok = (RectTransform)transform;
        float dt = Mathf.Clamp(zaman - sonZaman, 0f, 0.1f);
        sonZaman = zaman;

        kok.localScale = new Vector3(fs, fs, 1f);
        if (kokGrup != null)
        {
            kokGrup.alpha = t > 0.001f ? 1f : 0f;
            kokGrup.blocksRaycasts = t >= 0.95f;
        }

        for (int i = 0; i < harfler.Count; i++)
        {
            Harf h = harfler[i];
            float p = Mathf.Clamp01((t - h.esik) / 0.18f);
            float s = p <= 0f ? 0f : SekmeEgrisi(p);
            if (h.sicrama > 0f)
            {
                h.sicrama = Mathf.Max(0f, h.sicrama - dt);
                s *= 1f + 0.28f * Mathf.Sin(h.sicrama / 0.3f * Mathf.PI);
            }
            Vector2 salin = new Vector2(Mathf.Sin(zaman * 1.1f + i * 1.7f), Mathf.Cos(zaman * 0.9f + i * 2.3f)) * 5f;
            h.rt.anchoredPosition = h.konum + salin;
            h.rt.localScale = new Vector3(s, s, 1f);
            h.rt.localEulerAngles = new Vector3(0f, 0f, h.donus + Mathf.Sin(zaman * 0.8f + i) * 2.5f);
            h.grup.alpha = Mathf.Clamp01(p * 1.5f);
        }

        float u = Mathf.Clamp01((t - 0.8f) / 0.2f);
        for (int i = 0; i < uydular.Count; i++)
        {
            Uydu y = uydular[i];
            float aci = y.aci + zaman * UyduDonusHizi;
            Vector2 konum = new Vector2(Mathf.Cos(aci) * UyduRx, Mathf.Sin(aci) * UyduRy);
            if (y.sallanma > 0f)
            {
                y.sallanma = Mathf.Max(0f, y.sallanma - dt);
                konum.x += Mathf.Sin(y.sallanma * 70f) * 12f * (y.sallanma / 0.4f);
            }
            float s = u <= 0f ? 0f : SekmeEgrisi(u);
            y.rt.anchoredPosition = konum;
            y.rt.localScale = new Vector3(s, s, 1f);
            y.grup.alpha = u;
            y.grup.blocksRaycasts = u >= 0.95f;
        }
    }

    /// <summary>Kilitli uydu / yakında yuvası dokunuşunda kısa sallanma.</summary>
    public void Salla(Uydu y)
    {
        if (y != null) y.sallanma = 0.4f;
    }

    public void HarfeDokun(Harf h)
    {
        if (h == null) return;
        h.sicrama = 0.3f;
        if (SesYoneticisi.Instance != null && h.metin != null && h.metin.Length == 1)
            SesYoneticisi.Instance.HarfSesiCal(h.metin[0]);
        else if (SesYoneticisi.Instance != null)
            SesYoneticisi.Instance.TiklamaSesiCal();
    }

    /// <summary>0→1 giderken hafif aşan (overshoot) yumuşak büyüme.</summary>
    private static float SekmeEgrisi(float p)
    {
        const float c = 1.9f;
        float x = p - 1f;
        return 1f + (c + 1f) * x * x * x + c * x * x;
    }

    // ---------- Kurulum ----------

    /// <summary>Bir bölümün odak katmanını kurar (başta gizli). Harf renkleri gövde rengine göre seçilir.</summary>
    public static BolumOdakGorunumu Kur(Transform ebeveyn, int durak, Bolum bolum, GezegenSecimi gs,
        Sprite yildizSprite, Sprite kilitSprite)
    {
        GameObject go = new GameObject("BolumOdak" + durak, typeof(RectTransform), typeof(CanvasGroup));
        go.transform.SetParent(ebeveyn, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = Vector2.zero;
        BolumOdakGorunumu v = go.AddComponent<BolumOdakGorunumu>();
        v.kok = rt;
        v.kokGrup = go.GetComponent<CanvasGroup>();
        v.kokGrup.alpha = 0f;
        v.kokGrup.blocksRaycasts = false;
        v.durak = durak;
        v.bolum = bolum;

        v.HarfleriKur(bolum);
        v.UydulariKur(bolum, gs, yildizSprite, kilitSprite);
        go.SetActive(false);
        return v;
    }

    private void HarfleriKur(Bolum b)
    {
        int n = b.ogeler != null ? b.ogeler.Length : 0;
        if (n == 0) return;

        HarfRenkPaleti.Takim[] renkler = HarfRenkPaleti.Uret(b.govdeRengi, n, durak * 17 + 3);
        System.Random rng = new System.Random(durak * 31 + 7);

        // Sıra karışık: hangi harf nereye düşeceği tohumla sabit
        int[] sira = new int[n];
        for (int i = 0; i < n; i++) sira[i] = i;
        for (int i = n - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            int tmp = sira[i]; sira[i] = sira[j]; sira[j] = tmp;
        }

        // Ayçiçeği (altın açı) dağılımı: üst üste binmez, doğal saçılmış görünür
        float R = GovdeCap * 0.5f * 0.72f;
        float faz = (float)rng.NextDouble() * Mathf.PI * 2f;
        GameObject katman = new GameObject("Harfler", typeof(RectTransform));
        katman.transform.SetParent(transform, false);
        for (int i = 0; i < n; i++)
        {
            string metin = b.ogeler[sira[i]];
            float r = R * Mathf.Sqrt((i + 0.5f) / n);
            float a = faz + i * 2.39996f;
            Vector2 konum = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r
                + new Vector2((float)rng.NextDouble() - 0.5f, (float)rng.NextDouble() - 0.5f) * 14f;
            float boyut = (metin.Length == 1 ? 124f : 90f) * (0.92f + 0.16f * (float)rng.NextDouble());

            TextMeshProUGUI yazi = LevelEkraniKurucu.TmpOlustur(katman.transform, "Harf_" + metin, metin, boyut,
                Vector2.zero, new Vector2(boyut * 0.7f * metin.Length + 40f, boyut * 1.3f));
            yazi.fontStyle = FontStyles.Bold;
            yazi.color = renkler[i].yuz;
            yazi.raycastTarget = true;
            OyunFontu.Kontur(yazi, 0.22f, renkler[i].kontur);

            CanvasGroup g = yazi.gameObject.AddComponent<CanvasGroup>();
            Harf h = new Harf
            {
                rt = yazi.rectTransform,
                grup = g,
                konum = konum,
                donus = ((float)rng.NextDouble() - 0.5f) * 32f,
                esik = 0.50f + 0.30f * i / n,
                metin = metin,
            };
            Button btn = yazi.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = yazi;
            btn.onClick.AddListener(() => HarfeDokun(h));
            harfler.Add(h);
        }
    }

    private void UydulariKur(Bolum b, GezegenSecimi gs, Sprite yildizSprite, Sprite kilitSprite)
    {
        int n = b.oyunlar != null ? b.oyunlar.Length : 0;
        for (int i = 0; i < n; i++)
        {
            MiniOyun oyun = b.oyunlar[i];
            string hedef = oyun.seviyeNo > 0 ? LevelEkraniKurucu.HedefSahne(oyun.seviyeNo) : null;
            bool kilitli = oyun.seviyeNo <= 0 || string.IsNullOrEmpty(hedef) || LevelEkraniKurucu.KartKilitliMi(oyun.seviyeNo);

            GameObject kokGo = new GameObject("Uydu" + (i + 1), typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(Button));
            kokGo.transform.SetParent(transform, false);
            RectTransform urt = kokGo.GetComponent<RectTransform>();
            urt.sizeDelta = new Vector2(UyduCap + 40f, UyduCap + 40f);
            Image vurus = kokGo.GetComponent<Image>();
            vurus.color = new Color(1f, 1f, 1f, 0f);
            Button btn = kokGo.GetComponent<Button>();
            btn.targetGraphic = vurus;
            btn.transition = Selectable.Transition.None;
            if (!kilitli) LevelEkraniKurucu.TiklamaSesiEkle(kokGo);

            // Halka (krem çerçeve) + daire maske + kapak görseli
            Sprite kure = UzaySpriteUretici.Kure();
            Image halka = LevelEkraniKurucu.ImageOlustur(urt, "Halka", Vector2.zero, new Vector2(UyduCap + 18f, UyduCap + 18f));
            halka.sprite = kure;
            halka.color = kilitli ? new Color(0.75f, 0.72f, 0.80f, 1f) : new Color(1f, 0.93f, 0.70f, 1f);
            halka.raycastTarget = false;

            Image maske = LevelEkraniKurucu.ImageOlustur(urt, "Maske", Vector2.zero, new Vector2(UyduCap, UyduCap));
            maske.sprite = kure;
            maske.color = new Color(0.30f, 0.20f, 0.45f, 1f);
            maske.raycastTarget = false;
            Mask m = maske.gameObject.AddComponent<Mask>();
            m.showMaskGraphic = true;

            Sprite kapak = !string.IsNullOrEmpty(oyun.kapakYol) ? GorselKatalogu.TamSpriteBul(oyun.kapakYol) : null;
            if (kapak != null)
            {
                // Merkez kırpma: kare maskeyi dolduracak şekilde 16:9 görsel
                float oran = kapak.rect.width / Mathf.Max(1f, kapak.rect.height);
                Image k = LevelEkraniKurucu.ImageOlustur(maske.rectTransform, "Kapak", Vector2.zero,
                    new Vector2(UyduCap * oran, UyduCap));
                k.sprite = kapak;
                k.color = kilitli ? new Color(0.45f, 0.45f, 0.52f, 1f) : Color.white;
                k.raycastTarget = false;
            }
            else
            {
                TextMeshProUGUI soru = LevelEkraniKurucu.TmpOlustur(maske.rectTransform, "Soru", "?", 110f,
                    Vector2.zero, new Vector2(UyduCap, UyduCap));
                soru.fontStyle = FontStyles.Bold;
                soru.color = new Color(1f, 1f, 1f, 0.55f);
            }

            if (kilitli && kapak != null)
            {
                Image kilit = LevelEkraniKurucu.ImageOlustur(urt, "KilitIkon", Vector2.zero, new Vector2(64f, 72f));
                if (kilitSprite != null) { kilit.sprite = kilitSprite; kilit.preserveAspect = true; kilit.color = Color.white; }
                else kilit.color = new Color(1f, 0.85f, 0.15f, 1f);
                kilit.raycastTarget = false;
            }

            // Ad
            TextMeshProUGUI ad = LevelEkraniKurucu.TmpOlustur(urt, "Ad", oyun.ad, 38f,
                new Vector2(0f, -(UyduCap * 0.5f + 34f)), new Vector2(360f, 48f));
            ad.fontStyle = FontStyles.Bold;
            ad.color = Color.white;
            OyunFontu.Kontur(ad, 0.25f, new Color32(40, 20, 70, 255));

            // Yıldızlar (açık oyun)
            if (!kilitli)
            {
                int yildiz = SeviyeIlerleme.YildizOku(oyun.seviyeNo);
                GameObject satir = new GameObject("Yildizlar", typeof(RectTransform));
                satir.transform.SetParent(urt, false);
                RectTransform srt = satir.GetComponent<RectTransform>();
                srt.anchoredPosition = new Vector2(0f, -(UyduCap * 0.5f + 82f));
                srt.sizeDelta = new Vector2(150f, 40f);
                for (int s = 0; s < 3; s++)
                {
                    Image yi = LevelEkraniKurucu.ImageOlustur(satir.transform, "Yildiz" + (s + 1),
                        new Vector2(-46f + s * 46f, 0f), new Vector2(40f, 40f));
                    if (yildizSprite != null) { yi.sprite = yildizSprite; yi.preserveAspect = true; }
                    yi.color = s < yildiz ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.7f);
                    yi.raycastTarget = false;
                }
            }

            Uydu uydu = new Uydu
            {
                rt = urt,
                grup = kokGo.GetComponent<CanvasGroup>(),
                buton = btn,
                oyun = oyun,
                hedef = hedef,
                kilitli = kilitli,
                aci = Mathf.PI * 2f * i / Mathf.Max(1, n),
            };
            int idx = i;
            int d = durak;
            btn.onClick.AddListener(() => gs.UyduDokun(d, idx));
            uydular.Add(uydu);
        }
    }
}
