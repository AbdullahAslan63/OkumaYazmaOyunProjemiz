using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// LevelEkranı sol alt buton: tıklanınca yalnızca fon müziğini aç/kapa (SFX açık kalır).
/// Açık/kapalı ikonu volume-on / volume-off sprite'ları ile gösterilir.
/// </summary>
[RequireComponent(typeof(Button))]
public class SesAcKapaButonu : MonoBehaviour
{
    // Buton üzerindeki ikon Image
    public Image ikonGorseli;
    // Müzik açık ikonu
    public Sprite volumeAcik;
    // Müzik kapalı ikonu
    public Sprite volumeKapali;

    private Button buton;

    void Awake()
    {
        buton = GetComponent<Button>();
        if (buton != null)
            buton.onClick.AddListener(Tiklandi);

        GorunumuGuncelle();
    }

    void OnEnable()
    {
        GorunumuGuncelle();
    }

    void OnDestroy()
    {
        if (buton != null)
            buton.onClick.RemoveListener(Tiklandi);
    }

    void Tiklandi()
    {
        SesYoneticisi ses = SesYoneticisi.GarantiEt();
        if (ses != null)
            ses.SesAcKapa();
        GorunumuGuncelle();
    }

    /// <summary>Açıkken volume-on, kapalıyken volume-off.</summary>
    public void GorunumuGuncelle()
    {
        if (ikonGorseli == null) return;

        bool kapali = SesYoneticisi.Instance != null && SesYoneticisi.Instance.SesKapaliMi;
        Sprite hedef = kapali ? volumeKapali : volumeAcik;
        if (hedef != null)
        {
            ikonGorseli.sprite = hedef;
            ikonGorseli.preserveAspect = true;
            ikonGorseli.color = Color.white;
        }
    }
}
