using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Uzay temalı seviye seçimi: açılış animasyonu (UzayAnimasyonu) + yatay sürükleme ve gezegene yakalama.
/// Nesneleri LevelEkraniKurucu kurar; bu bileşen yalnızca konum/ölçek/saydamlık günceller.
/// Zaman ölçeksizdir (Time.unscaledDeltaTime). Animasyon sırasında herhangi bir dokunuş doğrudan etkileşime geçer.
/// </summary>
public class GezegenSecimi : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // Sıra düzeni (dünya birimi = referans canvas pikseli, ölçek 1'de)
    public const float IlkMesafe = 460f;   // güneş merkezi → 1. gezegen
    public const float Aralik = 420f;      // gezegenler arası
    public const float GovdeY = 70f;       // grup içinde gezegen gövdesinin yüksekliği
    public const float SiraKameraY = -40f;// sıra görünümünde ekran ortasına gelen dünya y'si

    private const float YorungeIlkYaricap = 170f;
    private const float YorungeAdim = 50f;
    private const float YorungeYassilik = 0.42f;
    private const float YorungeGezegenOlcek = 0.45f;
    private const float YorungeGunesOlcek = 0.6f;
    private const float FiskeHizi = 1500f;  // birim/sn üstü bırakma → bir sonraki gezegene

    public class Gezegen
    {
        public int seviyeNo;
        public string hedef;
        public bool kilitli;
        public RectTransform grup;
        public RectTransform govde;
        public CanvasGroup kart;
        public Button buton;
        public float yaricap;
        public float aci;
        public float acisalHiz;
    }

    public readonly List<Gezegen> gezegenler = new List<Gezegen>();
    public UzayAnimasyonu Animasyon { get; } = new UzayAnimasyonu();

    /// <summary>Açık gezegene dokunulunca çağrılır (Kurucu: SeviyeSecimEkrani.SeviyeAc). Testler değiştirebilir.</summary>
    public System.Action<string> seviyeAcIstegi;

    public int SeciliIndex { get; private set; }
    public float KameraX { get; private set; }
    public float KameraY { get; private set; } = GovdeY;
    public float KameraOlcek { get; private set; } = 1f;
    public bool Surukleniyor => surukleniyor;

    private RectTransform alan;
    private RectTransform icerik;
    private CanvasGroup icerikGrubu;
    private RectTransform gunes;
    private RectTransform gunesParilti;
    private readonly List<Image> yorungeler = new List<Image>();
    private RawImage[] yildizKatmanlari;
    private float[] paralaks;

    private bool surukleniyor;
    private float surukleBirikim;
    private float surukleHizi;
    private float kameraHizi;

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

    /// <summary>Gezegeni sıraya ekler; yörünge yarıçapı/açısı sıradan hesaplanır (1. gezegen güneşe en yakın).</summary>
    public Gezegen GezegenEkle(int seviyeNo, string hedef, bool kilitli, RectTransform grup, RectTransform govde,
        CanvasGroup kart, Button buton)
    {
        int i = gezegenler.Count;
        var g = new Gezegen
        {
            seviyeNo = seviyeNo,
            hedef = hedef,
            kilitli = kilitli,
            grup = grup,
            govde = govde,
            kart = kart,
            buton = buton,
            yaricap = YorungeYaricapi(i),
            aci = i * 2.39996f, // altın açı: gezegenler yörüngelere dağınık başlar
        };
        g.acisalHiz = 2.2f * YorungeIlkYaricap / g.yaricap;
        gezegenler.Add(g);
        if (buton != null)
        {
            int idx = i;
            buton.onClick.AddListener(() => GezegeneDokun(idx));
        }
        return g;
    }

    /// <summary>Yörünge çizgisi (A aşamasında görünür, B'de söner).</summary>
    public void YorungeEkle(Image cizgi) { if (cizgi != null) yorungeler.Add(cizgi); }

    public static float YorungeYaricapi(int index) => YorungeIlkYaricap + index * YorungeAdim;
    public static float SiraX(int index) => IlkMesafe + index * Aralik;
    public static Vector2 YorungeBoyutu(int index) =>
        new Vector2(2f * YorungeYaricapi(index), 2f * YorungeYaricapi(index) * YorungeYassilik);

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
        if (!onceEtkilesim && Animasyon.EtkilesimdeMi)
        {
            // D sonu (veya büyük dt ile atlanan aşamalar): sıra görünümüne oturt
            SeciliIndex = 0;
            KameraX = SiraX(0); // D'nin bitiş noktası
            KameraY = SiraKameraY;
            KameraOlcek = 1f;
            kameraHizi = 0f;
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
                KameraX = Mathf.SmoothDamp(KameraX, SiraX(SeciliIndex), ref kameraHizi, 0.18f, Mathf.Infinity, dt);
            }
        }
        Yerlestir();
    }

    /// <summary>Animasyonu atlar: sıra düzeni, ilk gezegen ortada, etkileşim açık.</summary>
    public void Atla()
    {
        if (Animasyon.EtkilesimdeMi) return;
        Animasyon.Atla();
        SeciliIndex = 0;
        KameraX = SiraX(0);
        KameraY = SiraKameraY;
        KameraOlcek = 1f;
        kameraHizi = 0f;
        Yerlestir();
    }

    /// <summary>Gezegen dokunuşu: E dışında animasyonu atlar; E'de açık seviyeyi başlatır.</summary>
    public bool GezegeneDokun(int index)
    {
        if (!Animasyon.EtkilesimdeMi) { Atla(); return false; }
        if (index < 0 || index >= gezegenler.Count) return false;
        Gezegen g = gezegenler[index];
        if (g.kilitli || string.IsNullOrEmpty(g.hedef)) return false;
        seviyeAcIstegi?.Invoke(g.hedef);
        return true;
    }

    /// <summary>Yatay sürükleme (canvas birimi; sola sürükleme = negatif = sağdaki gezegenlere).</summary>
    public void SurukleUygula(float canvasDx)
    {
        if (!Animasyon.EtkilesimdeMi) Atla();
        surukleniyor = true;
        kameraHizi = 0f;
        float dx = -canvasDx / Mathf.Max(0.01f, KameraOlcek);
        float min = SiraX(0), max = SiraX(Mathf.Max(0, gezegenler.Count - 1));
        if ((KameraX < min && dx < 0f) || (KameraX > max && dx > 0f)) dx *= 0.35f; // kenarda direnç
        KameraX += dx;
        surukleBirikim += dx;
        Yerlestir();
    }

    /// <summary>Bırakma: en yakın gezegene yakalar (hızlı fiskede yön yönünde bir sonrakine).</summary>
    public void SurukleBitir()
    {
        if (!surukleniyor) return;
        surukleniyor = false;
        float konum = (KameraX - IlkMesafe) / Aralik;
        int idx = Mathf.RoundToInt(konum);
        if (Mathf.Abs(surukleHizi) > FiskeHizi)
            idx = surukleHizi > 0f ? Mathf.CeilToInt(konum) : Mathf.FloorToInt(konum);
        SeciliIndex = Mathf.Clamp(idx, 0, Mathf.Max(0, gezegenler.Count - 1));
        surukleHizi = 0f;
        surukleBirikim = 0f;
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

    private static float Yumusat(float t) => t * t * (3f - 2f * t);

    /// <summary>Geçerli duruma göre kamera, gezegen, kart, yörünge ve paralaks yerleşimi.</summary>
    private void Yerlestir()
    {
        if (alan == null) alan = (RectTransform)transform;
        int n = gezegenler.Count;
        UzayAnimasyonu.Asama a = Animasyon.Durum;
        float t = Yumusat(Animasyon.Ilerleme);

        float dagilma = a == UzayAnimasyonu.Asama.Yorunge ? 0f : a == UzayAnimasyonu.Asama.Dagilma ? t : 1f;
        float kartAlfa = a <= UzayAnimasyonu.Asama.Dagilma ? 0f : a == UzayAnimasyonu.Asama.Zum ? t : 1f;

        // Tüm sırayı sığdıran görünüm (B sonu)
        float genislik = alan.rect.width > 1f ? alan.rect.width : 1920f;
        float solKenar = -260f, sagKenar = SiraX(Mathf.Max(0, n - 1)) + 240f;
        float sigdir = Mathf.Min(1f, genislik * 0.95f / (sagKenar - solKenar));
        float ortaX = (solKenar + sagKenar) * 0.5f;
        float sonX = SiraX(Mathf.Max(0, n - 1)), ilkX = SiraX(0);

        switch (a)
        {
            case UzayAnimasyonu.Asama.Yorunge:
                Kamera(0f, GovdeY, 1f);
                break;
            case UzayAnimasyonu.Asama.Dagilma:
                Kamera(Mathf.Lerp(0f, ortaX, t), Mathf.Lerp(GovdeY, SiraKameraY, t), Mathf.Lerp(1f, sigdir, t));
                break;
            case UzayAnimasyonu.Asama.Zum:
                Kamera(Mathf.Lerp(ortaX, sonX, t), SiraKameraY, Mathf.Lerp(sigdir, 1f, t));
                break;
            case UzayAnimasyonu.Asama.Donus:
                Kamera(Mathf.Lerp(sonX, ilkX, t), SiraKameraY, 1f);
                break;
        }

        if (icerik != null)
        {
            icerik.localScale = new Vector3(KameraOlcek, KameraOlcek, 1f);
            icerik.anchoredPosition = new Vector2(-KameraX * KameraOlcek, -KameraY * KameraOlcek);
        }
        if (icerikGrubu != null)
            icerikGrubu.blocksRaycasts = Animasyon.EtkilesimdeMi;

        float zaman = Animasyon.ToplamZaman;
        for (int i = 0; i < n; i++)
        {
            Gezegen g = gezegenler[i];
            float aci = g.aci + g.acisalHiz * zaman;
            Vector2 yorunge = new Vector2(Mathf.Cos(aci) * g.yaricap, Mathf.Sin(aci) * g.yaricap * YorungeYassilik);
            Vector2 sira = new Vector2(SiraX(i), 0f);
            if (g.grup != null) g.grup.anchoredPosition = Vector2.Lerp(yorunge, sira, dagilma);
            if (g.govde != null)
            {
                float s = Mathf.Lerp(YorungeGezegenOlcek, 1f, dagilma);
                g.govde.localScale = new Vector3(s, s, 1f);
            }
            if (g.kart != null)
            {
                g.kart.alpha = kartAlfa;
                g.kart.gameObject.SetActive(kartAlfa > 0.001f);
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
        }
        if (gunesParilti != null)
        {
            float nabiz = 1f + 0.05f * Mathf.Sin(zaman * 2.2f);
            gunesParilti.localScale = new Vector3(nabiz, nabiz, 1f);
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

    private void Kamera(float x, float y, float olcek)
    {
        KameraX = x;
        KameraY = y;
        KameraOlcek = olcek;
    }
}
