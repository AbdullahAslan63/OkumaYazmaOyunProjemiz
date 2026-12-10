using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Uzay temalı bölüm seçimi: açılış animasyonu (UzayAnimasyonu), yatay sürükleme ve duraklara yakalama,
/// bir bölüme yakınlaşma (odak) ve geri uzaklaşma.
/// Duraklar: 0 = güneş (Sesli Harfler), k = k. gezegen (Merkür = AN-ET-İL ...).
/// Nesneleri LevelEkraniKurucu kurar; bu bileşen konum/ölçek/saydamlık günceller ve ses efektlerini tetikler.
/// Zaman ölçeksizdir (Time.unscaledDeltaTime). Animasyon sırasında herhangi bir dokunuş doğrudan etkileşime geçer.
/// </summary>
public class GezegenSecimi : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // Sıra düzeni (dünya birimi = referans canvas pikseli, ölçek 1'de)
    public const float IlkMesafe = 600f;   // güneş merkezi → 1. gezegen
    public const float Aralik = 500f;      // gezegenler arası
    public const float GovdeY = 70f;       // grup içinde gezegen gövdesinin yüksekliği
    public const float SiraKameraY = GovdeY; // sıra görünümünde ekran ortasına gelen dünya y'si

    private const float YorungeIlkYaricap = 300f;
    private const float YorungeAdim = 55f;
    private const float YorungeYassilik = 0.42f;
    private const float YorungeGezegenOlcek = 0.45f;
    private const float YorungeGunesOlcek = 0.4f;
    private const float FiskeHizi = 1500f;  // birim/sn üstü bırakma → bir sonraki durağa
    public const float OdakSuresi = 1.0f;   // yakınlaşma / uzaklaşma süresi (sn)

    /// <summary>Mini oyundan LevelEkranı'na dönüşte hangi bölüme yakınlaşılacak (-1 yok).</summary>
    public static int DonusOdakDurak = -1;

    public class Gezegen
    {
        public int seviyeNo;      // gezegen sırası (1 = Merkür); bölüm durağı = seviyeNo
        public string hedef;      // gezegenler sahne açmaz (mini oyunlar uydulardadır)
        public bool kilitli;
        public RectTransform grup;
        public RectTransform govde;
        public CanvasGroup etiket;
        public Button buton;
        public float cap;
        public float yaricap;
        public float aci;
        public float acisalHiz;
        public float sallanma;
        public CanvasGroup soluk;   // odak dışındaki cisimleri soldurmak için (kök üzerinde)
    }

    public readonly List<Gezegen> gezegenler = new List<Gezegen>();
    public UzayAnimasyonu Animasyon { get; } = new UzayAnimasyonu();

    /// <summary>Mini oyun uydusuna dokunulunca çağrılır (Kurucu: SeviyeSecimEkrani.SeviyeAc). Testler değiştirebilir.</summary>
    public System.Action<string> seviyeAcIstegi;

    /// <summary>Başlık bandı: odakta bölüm adı, odak yokken null (Kurucu varsayılan metni yazar).</summary>
    public System.Action<string> baslikIstegi;

    /// <summary>Seçili durak (0 = güneş).</summary>
    public int SeciliIndex { get; private set; }
    public float KameraX { get; private set; }
    public float KameraY { get; private set; } = GovdeY;
    public float KameraOlcek { get; private set; } = 1f;
    public bool Surukleniyor => surukleniyor;

    /// <summary>Yakınlaşılan durak (-1 yok; uzaklaşma bitene kadar değeri korunur).</summary>
    public int OdakDurak { get; private set; } = -1;
    /// <summary>Yakınlaşma ilerlemesi 0–1 (doğrusal).</summary>
    public float OdakIlerleme => odakT;
    /// <summary>Bir bölüme yakınlaşılmış ya da yakınlaşılıyor.</summary>
    public bool OdaktaMi => OdakDurak >= 0 && odakHedef > 0.5f;

    private RectTransform alan;
    private RectTransform icerik;
    private CanvasGroup icerikGrubu;
    private RectTransform gunes;
    private RectTransform gunesParilti;
    private Button gunesButon;
    private CanvasGroup gunesEtiket;
    private float gunesCap = 480f;
    private float gunesSallanma;
    private CanvasGroup gunesSoluk;
    private readonly List<Image> yorungeler = new List<Image>();
    private readonly Dictionary<int, BolumOdakGorunumu> odaklar = new Dictionary<int, BolumOdakGorunumu>();
    private RawImage[] yildizKatmanlari;
    private float[] paralaks;

    private bool surukleniyor;
    private float surukleBirikim;
    private float surukleHizi;
    private float kameraHizi;
    private float sx;           // sıra kamerası x (durak konumuna yakalanan durum)
    private float odakT;
    private float odakHedef;
    private UzayAnimasyonu.Asama oncekiAsama;

    /// <summary>Kurucu, nesneleri oluşturduktan sonra çağırır.</summary>
    public void Hazirla(RectTransform icerikRt, CanvasGroup grup, RectTransform gunesRt, RectTransform parilti,
        RawImage[] katmanlar, float[] katmanParalaks)
    {
        alan = (RectTransform)transform;
        icerik = icerikRt;
        icerikGrubu = grup;
        gunes = gunesRt;
        gunesParilti = parilti;
        yildizKatmanlari = katmanlar;
        paralaks = katmanParalaks;
        Yerlestir();
    }

    /// <summary>Güneşin dokunma düğmesi, üzerindeki başlık ve gövde çapı (durak 0).</summary>
    public void GunesAyarla(Button buton, CanvasGroup etiket, float cap)
    {
        gunesButon = buton;
        gunesEtiket = etiket;
        gunesCap = cap;
        if (buton != null)
            buton.onClick.AddListener(() => DurakaDokun(0));
    }

    /// <summary>Bir durağın odak katmanını kaydeder.</summary>
    public void OdakEkle(int durak, BolumOdakGorunumu gorunum)
    {
        if (gorunum != null) odaklar[durak] = gorunum;
    }

    public BolumOdakGorunumu OdakGorunumu(int durak)
    {
        BolumOdakGorunumu v;
        return odaklar.TryGetValue(durak, out v) ? v : null;
    }

    /// <summary>Gezegeni sıraya ekler; yörünge yarıçapı/açısı sıradan hesaplanır (1. gezegen güneşe en yakın).</summary>
    public Gezegen GezegenEkle(int seviyeNo, string hedef, bool kilitli, RectTransform grup, RectTransform govde,
        CanvasGroup etiket, Button buton, float cap)
    {
        int i = gezegenler.Count;
        var g = new Gezegen
        {
            seviyeNo = seviyeNo,
            hedef = hedef,
            kilitli = kilitli,
            grup = grup,
            govde = govde,
            etiket = etiket,
            buton = buton,
            cap = cap,
            yaricap = YorungeYaricapi(i),
            aci = i * 2.39996f, // altın açı: gezegenler yörüngelere dağınık başlar
        };
        g.acisalHiz = 2.2f * YorungeIlkYaricap / g.yaricap;
        gezegenler.Add(g);
        if (buton != null)
        {
            int durak = i + 1;
            buton.onClick.AddListener(() => DurakaDokun(durak));
        }
        return g;
    }

    /// <summary>Yörünge çizgisi (A aşamasında görünür, B'de söner).</summary>
    public void YorungeEkle(Image cizgi) { if (cizgi != null) yorungeler.Add(cizgi); }

    public static float YorungeYaricapi(int index) => YorungeIlkYaricap + index * YorungeAdim;
    /// <summary>Gezegenin (0 tabanlı) sıra konumu x.</summary>
    public static float SiraX(int index) => IlkMesafe + index * Aralik;
    /// <summary>Durak konumu x: 0 = güneş, k = SiraX(k-1).</summary>
    public static float DurakX(int durak) => durak <= 0 ? 0f : SiraX(durak - 1);
    public static Vector2 YorungeBoyutu(int index) =>
        new Vector2(2f * YorungeYaricapi(index), 2f * YorungeYaricapi(index) * YorungeYassilik);

    /// <summary>Toplam durak sayısı (güneş + gezegenler).</summary>
    public int DurakSayisi => gezegenler.Count + 1;

    private float DurakCap(int durak) => durak <= 0 ? gunesCap : gezegenler[durak - 1].cap;

    void Start()
    {
        // Mini oyundan dönüş: doğrudan o bölüme yakınlaşmış başla
        if (DonusOdakDurak >= 0)
        {
            int d = DonusOdakDurak;
            DonusOdakDurak = -1;
            Atla();
            OdagaGir(d, false);
        }
    }

    void Update()
    {
        // Sahne yükleme takılması tek karede animasyonu atlatmasın
        Ilerle(Mathf.Min(Time.unscaledDeltaTime, 0.1f));
    }

    /// <summary>Durum makinesini ve görseli dt kadar ilerletir (testler doğrudan çağırır).</summary>
    public void Ilerle(float dt)
    {
        bool onceEtkilesim = Animasyon.EtkilesimdeMi;
        Animasyon.Ilerle(dt);

        // Açılış geçişlerinde ses: dağılırken uzaklaşma, güneşe dönerken yaklaşma
        UzayAnimasyonu.Asama a = Animasyon.Durum;
        if (a != oncekiAsama)
        {
            if (dt < 0.5f)
            {
                if (a == UzayAnimasyonu.Asama.Dagilma) Ses(s => s.UzayUzaklasSesiCal());
                else if (a == UzayAnimasyonu.Asama.Donus) Ses(s => s.UzayYaklasSesiCal());
            }
            oncekiAsama = a;
        }

        if (!onceEtkilesim && Animasyon.EtkilesimdeMi)
        {
            // D sonu (veya büyük dt ile atlanan aşamalar): güneşte sıra görünümüne oturt
            SiraGorunumunuSifirla();
        }
        if (Animasyon.EtkilesimdeMi && dt > 0f)
        {
            if (surukleniyor)
            {
                surukleHizi = Mathf.Lerp(surukleHizi, surukleBirikim / dt, 0.5f);
                surukleBirikim = 0f;
            }
            else if (gezegenler.Count > 0)
            {
                sx = Mathf.SmoothDamp(sx, DurakX(SeciliIndex), ref kameraHizi, 0.18f, Mathf.Infinity, dt);
            }
        }

        OdakIlerlet(dt);
        SallanmaIlerlet(dt);
        Yerlestir();
    }

    private void SiraGorunumunuSifirla()
    {
        SeciliIndex = 0;
        sx = DurakX(0);
        kameraHizi = 0f;
    }

    private void OdakIlerlet(float dt)
    {
        if (dt <= 0f || OdakDurak < 0) return;
        float onceki = odakT;
        odakT = Mathf.MoveTowards(odakT, odakHedef, dt / OdakSuresi);
        if (odakHedef > 0.5f)
        {
            if (onceki < 0.5f && odakT >= 0.5f) Ses(s => s.HarfSacilmaSesiCal());
            if (onceki < 0.8f && odakT >= 0.8f) Ses(s => s.UyduBelirSesiCal());
        }
        else if (odakT <= 0f)
        {
            OdakDurak = -1;
        }
    }

    private void SallanmaIlerlet(float dt)
    {
        if (dt <= 0f) return;
        gunesSallanma = Mathf.Max(0f, gunesSallanma - dt);
        for (int i = 0; i < gezegenler.Count; i++)
            gezegenler[i].sallanma = Mathf.Max(0f, gezegenler[i].sallanma - dt);
    }

    /// <summary>Animasyonu atlar: sıra düzeni, güneş ortada, etkileşim açık.</summary>
    public void Atla()
    {
        if (Animasyon.EtkilesimdeMi) return;
        Animasyon.Atla();
        oncekiAsama = Animasyon.Durum;
        SiraGorunumunuSifirla();
        Yerlestir();
    }

    /// <summary>Gezegene (0 tabanlı) dokunuş; bkz. DurakaDokun.</summary>
    public bool GezegeneDokun(int index)
    {
        return DurakaDokun(index + 1);
    }

    /// <summary>
    /// Durak dokunuşu (0 = güneş): animasyondaysa atlar; açık bölüme yakınlaşır; kilitliyse sallanıp kilit sesi çalar.
    /// Yakınlaşma başladıysa true.
    /// </summary>
    public bool DurakaDokun(int durak)
    {
        if (!Animasyon.EtkilesimdeMi) { Atla(); return false; }
        if (OdakDurak >= 0) return false;
        if (durak < 0 || durak >= DurakSayisi) return false;

        Bolum b = UzayBolumleri.Al(durak);
        if (b == null || !b.acik)
        {
            Salla(durak);
            Ses(s => s.KilitliSesiCal());
            return false;
        }
        OdagaGir(durak, true);
        return true;
    }

    /// <summary>Bölüme animasyonlu yakınlaşır (ses: yaklaşma). Açık olmayan bölüme girilmez.</summary>
    public bool OdagaGir(int durak, bool sesli)
    {
        if (!Animasyon.EtkilesimdeMi || OdakDurak >= 0) return false;
        Bolum b = UzayBolumleri.Al(durak);
        if (b == null || !b.acik || durak >= DurakSayisi) return false;

        surukleniyor = false;
        SeciliIndex = durak;
        OdakDurak = durak;
        odakT = 0f;
        odakHedef = 1f;
        if (sesli) Ses(s => s.UzayYaklasSesiCal());
        baslikIstegi?.Invoke(b.baslik);
        return true;
    }

    /// <summary>Yakınlaşmadan animasyonlu uzaklaşır (ses: uzaklaşma).</summary>
    public bool OdaktanCik()
    {
        if (!OdaktaMi) return false;
        odakHedef = 0f;
        Ses(s => s.UzayUzaklasSesiCal());
        baslikIstegi?.Invoke(null);
        return true;
    }

    /// <summary>Odaktaki bölümün mini oyun uydusuna dokunuş: açıksa sahneyi ister, değilse sallanıp kilit sesi çalar.</summary>
    public bool UyduDokun(int durak, int uyduIndex)
    {
        if (!OdaktaMi || durak != OdakDurak) return false;
        BolumOdakGorunumu v = OdakGorunumu(durak);
        if (v == null || uyduIndex < 0 || uyduIndex >= v.uydular.Count) return false;

        BolumOdakGorunumu.Uydu u = v.uydular[uyduIndex];
        if (u.kilitli || string.IsNullOrEmpty(u.hedef))
        {
            v.Salla(u);
            Ses(s => s.KilitliSesiCal());
            return false;
        }
        DonusOdakDurak = durak;
        seviyeAcIstegi?.Invoke(u.hedef);
        return true;
    }

    private void Salla(int durak)
    {
        if (durak <= 0) gunesSallanma = 0.4f;
        else if (durak - 1 < gezegenler.Count) gezegenler[durak - 1].sallanma = 0.4f;
    }

    private static void Ses(System.Action<SesYoneticisi> islem)
    {
        SesYoneticisi s = SesYoneticisi.Instance;
        if (s != null) islem(s);
    }

    /// <summary>Yatay sürükleme (canvas birimi; sola sürükleme = negatif = sağdaki duraklara).</summary>
    public void SurukleUygula(float canvasDx)
    {
        if (!Animasyon.EtkilesimdeMi) Atla();
        if (OdakDurak >= 0) return; // yakınlaşılmışken kaydırma yok
        surukleniyor = true;
        kameraHizi = 0f;
        float dx = -canvasDx / Mathf.Max(0.01f, KameraOlcek);
        float min = DurakX(0), max = DurakX(Mathf.Max(0, gezegenler.Count));
        if ((sx < min && dx < 0f) || (sx > max && dx > 0f)) dx *= 0.35f; // kenarda direnç
        sx += dx;
        surukleBirikim += dx;
        Yerlestir();
    }

    /// <summary>Bırakma: en yakın durağa yakalar (hızlı fiskede yön yönünde bir sonrakine).</summary>
    public void SurukleBitir()
    {
        if (!surukleniyor) return;
        surukleniyor = false;
        float konum = DurakKonumu(sx);
        int idx = Mathf.RoundToInt(konum);
        if (Mathf.Abs(surukleHizi) > FiskeHizi)
            idx = surukleHizi > 0f ? Mathf.CeilToInt(konum) : Mathf.FloorToInt(konum);
        SeciliIndex = Mathf.Clamp(idx, 0, Mathf.Max(0, gezegenler.Count));
        surukleHizi = 0f;
        surukleBirikim = 0f;
    }

    /// <summary>x konumunu sürekli durak indeksine çevirir (güneş–1. gezegen aralığı farklı).</summary>
    private static float DurakKonumu(float x)
    {
        if (x <= IlkMesafe) return x / IlkMesafe;
        return 1f + (x - IlkMesafe) / Aralik;
    }

    public void OnPointerDown(PointerEventData e)
    {
        if (!Animasyon.EtkilesimdeMi) Atla();
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (!Animasyon.EtkilesimdeMi) Atla();
        surukleHizi = 0f;
        surukleBirikim = 0f;
    }

    public void OnDrag(PointerEventData e)
    {
        Canvas c = GetComponentInParent<Canvas>();
        float olcek = c != null ? c.scaleFactor : 1f;
        SurukleUygula(e.delta.x / Mathf.Max(0.01f, olcek));
    }

    public void OnEndDrag(PointerEventData e)
    {
        SurukleBitir();
    }

    private static CanvasGroup GrupAl(GameObject go)
    {
        CanvasGroup g = go.GetComponent<CanvasGroup>();
        return g != null ? g : go.AddComponent<CanvasGroup>();
    }

    private static float Yumusat(float t) => t * t * (3f - 2f * t);

    /// <summary>Odak katmanının ekrana sığma ölçeği (dar ekranda küçülür).</summary>
    private float OdakOlcegi()
    {
        float w = alan != null && alan.rect.width > 1f ? alan.rect.width : 1920f;
        float h = alan != null && alan.rect.height > 1f ? alan.rect.height : 1080f;
        return Mathf.Clamp(Mathf.Min(w / 1500f, h / 1000f), 0.5f, 1f);
    }

    /// <summary>Geçerli duruma göre kamera, gezegen, etiket, yörünge, odak katmanı ve paralaks yerleşimi.</summary>
    private void Yerlestir()
    {
        if (alan == null) alan = (RectTransform)transform;
        int n = gezegenler.Count;
        UzayAnimasyonu.Asama a = Animasyon.Durum;
        float t = Yumusat(Animasyon.Ilerleme);

        float dagilma = a == UzayAnimasyonu.Asama.Yorunge ? 0f : a == UzayAnimasyonu.Asama.Dagilma ? t : 1f;
        float odakE = Yumusat(odakT);
        float etiketAlfa = (a <= UzayAnimasyonu.Asama.Dagilma ? 0f : a == UzayAnimasyonu.Asama.Zum ? t : 1f) * (1f - Mathf.Clamp01(odakE * 2f));

        // Tüm sırayı sığdıran görünüm (B sonu)
        float genislik = alan.rect.width > 1f ? alan.rect.width : 1920f;
        float solKenar = -340f, sagKenar = DurakX(n) + 200f;
        float sigdir = Mathf.Min(1f, genislik * 0.95f / (sagKenar - solKenar));
        float ortaX = (solKenar + sagKenar) * 0.5f;
        float sonX = DurakX(n), ilkX = DurakX(0);

        float cx = sx, cy = SiraKameraY, cs = 1f;
        switch (a)
        {
            case UzayAnimasyonu.Asama.Yorunge:
                cx = 0f; cy = GovdeY; cs = 1f;
                break;
            case UzayAnimasyonu.Asama.Dagilma:
                cx = Mathf.Lerp(0f, ortaX, t); cy = Mathf.Lerp(GovdeY, SiraKameraY, t); cs = Mathf.Lerp(1f, sigdir, t);
                break;
            case UzayAnimasyonu.Asama.Zum:
                cx = Mathf.Lerp(ortaX, sonX, t); cy = SiraKameraY; cs = Mathf.Lerp(sigdir, 1f, t);
                break;
            case UzayAnimasyonu.Asama.Donus:
                cx = Mathf.Lerp(sonX, ilkX, t); cy = SiraKameraY; cs = 1f;
                break;
        }

        // Yakınlaşma: sıra kamerasından odak durağına (gövde ekran ortasında GovdeCap çapında)
        float fs = OdakOlcegi();
        if (OdakDurak >= 0 && odakE > 0f)
        {
            float hedefOlcek = BolumOdakGorunumu.GovdeCap * fs / Mathf.Max(1f, DurakCap(OdakDurak));
            cx = Mathf.Lerp(cx, DurakX(OdakDurak), odakE);
            cy = Mathf.Lerp(cy, GovdeY, odakE);
            cs = Mathf.Exp(Mathf.Lerp(Mathf.Log(Mathf.Max(0.01f, cs)), Mathf.Log(hedefOlcek), odakE));
        }
        KameraX = cx;
        KameraY = cy;
        KameraOlcek = cs;

        if (icerik != null)
        {
            icerik.localScale = new Vector3(KameraOlcek, KameraOlcek, 1f);
            icerik.anchoredPosition = new Vector2(-KameraX * KameraOlcek, -KameraY * KameraOlcek);
        }
        if (icerikGrubu != null)
            icerikGrubu.blocksRaycasts = Animasyon.EtkilesimdeMi && odakT <= 0.001f;

        float zaman = Animasyon.ToplamZaman;
        for (int i = 0; i < n; i++)
        {
            Gezegen g = gezegenler[i];
            float aci = g.aci + g.acisalHiz * zaman;
            Vector2 yorunge = new Vector2(Mathf.Cos(aci) * g.yaricap, Mathf.Sin(aci) * g.yaricap * YorungeYassilik);
            Vector2 sira = new Vector2(SiraX(i), 0f);
            Vector2 konum = Vector2.Lerp(yorunge, sira, dagilma);
            if (g.sallanma > 0f) konum.x += Mathf.Sin(g.sallanma * 70f) * 10f * (g.sallanma / 0.4f);
            if (g.grup != null)
            {
                g.grup.anchoredPosition = konum;
                if (g.soluk == null) g.soluk = GrupAl(g.grup.gameObject);
                g.soluk.alpha = i + 1 == OdakDurak ? 1f : 1f - odakE;
            }
            if (g.govde != null)
            {
                float s = Mathf.Lerp(YorungeGezegenOlcek, 1f, dagilma);
                g.govde.localScale = new Vector3(s, s, 1f);
            }
            if (g.etiket != null)
            {
                g.etiket.alpha = etiketAlfa;
                g.etiket.gameObject.SetActive(etiketAlfa > 0.001f);
            }
        }

        float yorungeAlfa = 0.22f * (1f - dagilma);
        foreach (Image y in yorungeler)
        {
            if (y == null) continue;
            Color c = y.color; c.a = yorungeAlfa; y.color = c;
            y.gameObject.SetActive(yorungeAlfa > 0.001f);
        }

        if (gunes != null)
        {
            float s = Mathf.Lerp(YorungeGunesOlcek, 1f, dagilma);
            gunes.localScale = new Vector3(s, s, 1f);
            float sallan = gunesSallanma > 0f ? Mathf.Sin(gunesSallanma * 70f) * 10f * (gunesSallanma / 0.4f) : 0f;
            gunes.anchoredPosition = new Vector2(sallan, GovdeY);
            if (gunesSoluk == null) gunesSoluk = GrupAl(gunes.gameObject);
            gunesSoluk.alpha = OdakDurak == 0 ? 1f : 1f - odakE;
        }
        if (gunesEtiket != null)
        {
            gunesEtiket.alpha = etiketAlfa;
            gunesEtiket.gameObject.SetActive(etiketAlfa > 0.001f);
        }
        if (gunesParilti != null)
        {
            float nabiz = 1f + 0.05f * Mathf.Sin(zaman * 2.2f);
            gunesParilti.localScale = new Vector3(nabiz, nabiz, 1f);
        }

        // Odak katmanları: yalnızca yakınlaşılan durağınki görünür
        foreach (KeyValuePair<int, BolumOdakGorunumu> kv in odaklar)
        {
            BolumOdakGorunumu v = kv.Value;
            if (v == null) continue;
            bool goster = kv.Key == OdakDurak && odakT > 0.001f;
            if (v.gameObject.activeSelf != goster) v.gameObject.SetActive(goster);
            if (goster) v.Guncelle(odakT, zaman, fs);
        }

        // Paralaks: uzak katman az, yakın katman çok kayar
        if (yildizKatmanlari != null)
        {
            float yukseklik = alan.rect.height > 1f ? alan.rect.height : 1080f;
            for (int k = 0; k < yildizKatmanlari.Length; k++)
            {
                RawImage r = yildizKatmanlari[k];
                if (r == null || r.texture == null) continue;
                float p = paralaks != null && k < paralaks.Length ? paralaks[k] : 0.1f;
                float dw = r.texture.width, dh = r.texture.height;
                r.uvRect = new Rect(KameraX * p / dw, KameraY * p / dh, genislik / dw, yukseklik / dh);
            }
        }
    }
}
