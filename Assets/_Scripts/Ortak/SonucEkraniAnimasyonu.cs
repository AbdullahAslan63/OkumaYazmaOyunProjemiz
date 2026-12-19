using UnityEngine;

/// <summary>
/// Bitiş kartını canlandırır: kart yaylı açılır, arkada güneş ışınları döner, kurdele/tebrik hafifçe
/// süzülür, yıldızlar sallanır, buton satırı en son zıplayarak gelir. Panel her açıldığında baştan oynar.
/// Zaman ölçeğinden bağımsızdır (unscaled). Yıldızların ve butonların ölçeğine dokunmaz
/// (yıldız büyümesi EfektYoneticisi'nde, Tekrar vurgusu SonucButonlari'nda); yalnızca dönüş/konum oynatır.
/// </summary>
public class SonucEkraniAnimasyonu : MonoBehaviour
{
    public RectTransform kart;
    public RectTransform isinlar;
    public RectTransform kurdele;
    public RectTransform tebrik;
    public RectTransform butonSatiri;
    public RectTransform[] yildizlar;

    [Tooltip("Baştan kaç yıldız sallanır (yalnız yananlar; SonucKarti.YildizlariBoya ayarlar)")]
    public int sallananYildizSayisi = 3;
    [Tooltip("Işınların dönüş hızı (derece/sn)")]
    public float isinHizi = 12f;
    [Tooltip("Kurdele ve tebrik yazısının süzülme genliği (UI birimi)")]
    public float suzulmeGenligi = 7f;
    [Tooltip("Yıldız sallanma açısı (derece)")]
    public float yildizSallanma = 7f;
    public float kartAcilisSuresi = 0.4f;
    public float butonGecikmesi = 0.55f;
    public float butonAcilisSuresi = 0.4f;

    // Sahneye kaydedilen kartta da korunsun (Bagla yalnız kurulumda çağrılır)
    [SerializeField, HideInInspector] Vector2 kurdeleTaban;
    [SerializeField, HideInInspector] Vector2 tebrikTaban;
    float baslangic;

    /// <summary>Kurucu parçaları bağlar; taban konumlar burada saklanır.</summary>
    public void Bagla(RectTransform kart, RectTransform isinlar, RectTransform kurdele, RectTransform tebrik,
        RectTransform butonSatiri, RectTransform[] yildizlar)
    {
        this.kart = kart;
        this.isinlar = isinlar;
        this.kurdele = kurdele;
        this.tebrik = tebrik;
        this.butonSatiri = butonSatiri;
        this.yildizlar = yildizlar;
        if (kurdele != null) kurdeleTaban = kurdele.anchoredPosition;
        if (tebrik != null) tebrikTaban = tebrik.anchoredPosition;
    }

    void OnEnable()
    {
        baslangic = Time.unscaledTime;
        Guncelle(0f);
    }

    void OnDisable()
    {
        // Bir sonraki açılışta taban değerler bozulmamış olsun
        Guncelle(10f);
        if (kart != null) kart.localScale = Vector3.one;
        if (butonSatiri != null) butonSatiri.localScale = Vector3.one;
    }

    void Update()
    {
        Guncelle(Time.unscaledTime - baslangic);
    }

    void Guncelle(float t)
    {
        if (isinlar != null)
        {
            isinlar.localRotation = Quaternion.Euler(0f, 0f, -t * isinHizi);
            isinlar.localScale = Vector3.one * (1f + 0.04f * Mathf.Sin(t * 1.8f));
        }

        if (kart != null)
            kart.localScale = Vector3.one * Yayli(Mathf.Clamp01(t / kartAcilisSuresi));

        float suzulme = Mathf.Sin(t * 2.4f) * suzulmeGenligi;
        if (kurdele != null)
            kurdele.anchoredPosition = kurdeleTaban + new Vector2(0f, suzulme);
        if (tebrik != null)
            tebrik.anchoredPosition = tebrikTaban + new Vector2(0f, suzulme);

        if (yildizlar != null)
        {
            for (int i = 0; i < yildizlar.Length; i++)
            {
                if (yildizlar[i] == null) continue;
                float aci = i < sallananYildizSayisi ? Mathf.Sin(t * 3f + i * 1.3f) * yildizSallanma : 0f;
                yildizlar[i].localRotation = Quaternion.Euler(0f, 0f, aci);
            }
        }

        if (butonSatiri != null)
            butonSatiri.localScale = Vector3.one * Yayli(Mathf.Clamp01((t - butonGecikmesi) / butonAcilisSuresi));
    }

    /// <summary>0→1 arası, sonda hafif taşan (back ease-out) eğri.</summary>
    public static float Yayli(float u)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float v = u - 1f;
        return 1f + c3 * v * v * v + c1 * v * v;
    }
}
