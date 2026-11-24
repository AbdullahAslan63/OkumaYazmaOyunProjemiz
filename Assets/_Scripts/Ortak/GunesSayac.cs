using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Güneş etrafında ışınlar; her 4 saniyede bir ışın söner (15×4 = 60 sn).
/// Ortadaki dairede kalan süre 60, 59, … 01 yazar.
/// Her iki mini oyunda ortak süre görseli.
/// </summary>
public class GunesSayac : MonoBehaviour
{
    // Güneş görseli
    public Image gunesGorsel;

    // Işınlar (saat yönünde)
    public Image[] isinlar = new Image[15];

    // Bir ışının süresi (saniye)
    public float isinSuresi = 4f;

    // Dairenin ortasındaki saniye yazısı
    public TextMeshProUGUI sureYazisi;

    // Süre bitince çağrılır
    public System.Action SureBitti;

    // Kalan ışın sayısı
    private int kalanIsin = 20;

    // Bir sonraki ışına kalan süre
    private float sayac;

    // Sayaç çalışıyor mu
    private bool aktif;

    // Baslat çağrıldı mı (prompt sırasında 60 göstermek için)
    private bool sayimBasladi;

    private void Start()
    {
        // Prompt bitene kadar dairede tam süre görünsün
        SureYazisiniHazirla();
        // 60 yaz
        SureYazisiniGuncelle();
    }

    private void OnEnable()
    {
        // AddComponent anında güneş görseli henüz yok
        if (gunesGorsel == null && sureYazisi == null)
        {
            return;
        }

        // Tekrar açılınca yazıyı dairenin ortasına al
        SureYazisiniHazirla();
        // Sayım yoksa (prompt / Durdur sonrası) 60 göster
        if (!sayimBasladi)
        {
            SureYazisiniGuncelle();
        }
    }

    /// <summary>Tüm ışınları açıp sayacı başlatır.</summary>
    public void Baslat()
    {
        kalanIsin = isinlar != null ? isinlar.Length : 0;
        sayac = isinSuresi;
        aktif = true;
        // Geri sayım bu andan itibaren ışın saatiyle gider
        sayimBasladi = true;
        // Tüm ışınları göster
        for (int i = 0; i < isinlar.Length; i++)
        {
            if (isinlar[i] != null)
            {
                isinlar[i].enabled = true;
                isinlar[i].gameObject.SetActive(true);
            }
        }

        // Daire yazısı hazır olsun
        SureYazisiniHazirla();
        // Açılışta 60
        SureYazisiniGuncelle();
    }

    /// <summary>Sayacı tamamen durdurur (oyun sonu).</summary>
    public void Durdur()
    {
        aktif = false;
        // Yazı son sayıda kalır; sonraki açılış 60'a döner
        sayimBasladi = false;
    }

    /// <summary>Geri bildirim sırasında sayacı geçici duraklatır; kalan süre korunur.</summary>
    public void Duraklat()
    {
        aktif = false;
    }

    /// <summary>Duraklatmadan sonra aynı ışın/sayac ile devam eder.</summary>
    public void DevamEt()
    {
        // Oyun bitmişse (ışın kalmadı) yeniden başlatma
        if (kalanIsin <= 0)
        {
            return;
        }

        aktif = true;
    }

    private void Update()
    {
        // Görsel kurucudan sonra bağlanırsa yazıyı güneşin çocuğu yap
        if (sureYazisi == null || (gunesGorsel != null && sureYazisi.transform.parent != gunesGorsel.transform))
        {
            SureYazisiniHazirla();
            SureYazisiniGuncelle();
        }

        // Duraklatma ve prompt: ışın saati durunca rakam da durur
        if (!aktif)
        {
            // Henüz başlamadıysa veya Durdur olduysa dairede 60 durur
            if (!sayimBasladi)
            {
                SureYazisiniGuncelle();
            }

            return;
        }

        sayac -= Time.deltaTime;
        if (sayac <= 0f)
        {
            // Sonraki ışın periyodu
            sayac = isinSuresi;
            // Bir ışın azalt (sondan başa doğru kapat)
            if (kalanIsin > 0)
            {
                kalanIsin--;
                if (kalanIsin < isinlar.Length && isinlar[kalanIsin] != null)
                {
                    isinlar[kalanIsin].gameObject.SetActive(false);
                }
            }

            // Hepsi bittiyse oyun sonu
            if (kalanIsin <= 0)
            {
                aktif = false;
                // 00 yaz; SureBitti HUD'u kapatır
                SureYazisiniGuncelle();
                if (SureBitti != null)
                {
                    SureBitti.Invoke();
                }

                return;
            }
        }

        // Işın kararıyla aynı karede saniyeyi yenile
        SureYazisiniGuncelle();
    }

    /// <summary>Sarı dairenin ortasına iki haneli saniye yazısını kurar.</summary>
    private void SureYazisiniHazirla()
    {
        // Güneş varsa yazı onun çocuğu; yoksa sayacın kendisinde durur
        Transform ebeveyn = gunesGorsel != null ? gunesGorsel.transform : transform;

        if (sureYazisi == null)
        {
            // Aynı isimde yazı varsa onu kullan
            Transform eski = ebeveyn.Find("SureYazisi");
            if (eski != null)
            {
                sureYazisi = eski.GetComponent<TextMeshProUGUI>();
            }
        }

        if (sureYazisi == null)
        {
            // Ortadaki rakam objesi
            GameObject yaziGo = new GameObject("SureYazisi", typeof(RectTransform));
            yaziGo.transform.SetParent(ebeveyn, false);
            sureYazisi = yaziGo.AddComponent<TextMeshProUGUI>();
        }
        else if (sureYazisi.transform.parent != ebeveyn)
        {
            // Güneş geç bağlandıysa yazıyı dairenin içine al
            sureYazisi.transform.SetParent(ebeveyn, false);
        }

        // Dairenin tam ortası
        RectTransform yaziRt = sureYazisi.rectTransform;
        yaziRt.anchorMin = new Vector2(0.5f, 0.5f);
        yaziRt.anchorMax = new Vector2(0.5f, 0.5f);
        yaziRt.pivot = new Vector2(0.5f, 0.5f);
        yaziRt.anchoredPosition = Vector2.zero;

        // Güneş karesine göre kutu ve punto
        float kenar = GunesKenari();
        float kutu = kenar * 0.75f;
        yaziRt.sizeDelta = new Vector2(kutu, kutu);

        // Rakamlar için varsayılan TMP fontu
        TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (font == null)
        {
            font = TMP_Settings.defaultFontAsset;
        }

        if (font != null)
        {
            sureYazisi.font = font;
        }

        // Sarı zeminde okunan koyu, kalın sayı
        sureYazisi.fontStyle = FontStyles.Bold;
        sureYazisi.fontSize = Mathf.Max(28f, kenar * 0.42f);
        sureYazisi.alignment = TextAlignmentOptions.Center;
        sureYazisi.color = new Color(0.28f, 0.12f, 0.02f, 1f);
        sureYazisi.raycastTarget = false;
        sureYazisi.textWrappingMode = TextWrappingModes.NoWrap;
        sureYazisi.overflowMode = TextOverflowModes.Overflow;
        sureYazisi.extraPadding = true;
    }

    /// <summary>Işın saatinden kalan tam saniyeyi yazar (60 … 00).</summary>
    private void SureYazisiniGuncelle()
    {
        if (sureYazisi == null)
        {
            return;
        }

        // İki hane: 60, 09, 03, 01, 00
        string metin = GosterilecekSaniye().ToString("00");
        if (sureYazisi.text != metin)
        {
            sureYazisi.text = metin;
        }
    }

    /// <summary>Gösterilecek saniye. Sayım yoksa tam süre; varken ışın saatinden yukarı yuvarlanır.</summary>
    private int GosterilecekSaniye()
    {
        int toplam = ToplamSaniye();
        // Prompt veya Durdur sonrası
        if (!sayimBasladi)
        {
            return toplam;
        }

        int adet = isinlar != null ? isinlar.Length : 0;
        if (adet <= 0 || isinSuresi <= 0f)
        {
            return 0;
        }

        // Geçen = kapanan ışınlar + içinde bulunulan ışının geçen kısmı
        float toplamSure = adet * isinSuresi;
        float gecen = (adet - kalanIsin) * isinSuresi + (isinSuresi - sayac);
        float kalan = Mathf.Clamp(toplamSure - gecen, 0f, toplamSure);
        // Tam saniyede 61'e yuvarlanmasın
        int sn = Mathf.CeilToInt(kalan - 0.0001f);
        return Mathf.Clamp(sn, 0, toplam);
    }

    /// <summary>Işın sayısı × ışın süresi (varsayılan 15 × 4 = 60).</summary>
    private int ToplamSaniye()
    {
        int adet = isinlar != null && isinlar.Length > 0 ? isinlar.Length : 15;
        return Mathf.Max(0, Mathf.RoundToInt(adet * isinSuresi));
    }

    /// <summary>Güneş karesinin kısa kenarı; layout yoksa kurucudaki 120.</summary>
    private float GunesKenari()
    {
        if (gunesGorsel == null)
        {
            return 120f;
        }

        RectTransform gRt = gunesGorsel.rectTransform;
        float w = gRt.rect.width;
        float h = gRt.rect.height;
        if (w < 1f || h < 1f)
        {
            w = Mathf.Abs(gRt.sizeDelta.x);
            h = Mathf.Abs(gRt.sizeDelta.y);
        }

        float kenar = Mathf.Min(w, h);
        if (kenar < 1f)
        {
            kenar = 120f;
        }

        return kenar;
    }
}
