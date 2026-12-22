using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// "Karakterlerim" rafı: 8 yer, 4×2. Dolu yere dokununca o karakter ve kıyafet geri gelir.
/// Raf doluyken kaydetmek istenirse aynı panel "hangisinin yerine" diye sorar.
/// </summary>
public class KayitRafi : MonoBehaviour
{
    public const string KokAdi = "KayitRafi";

    static readonly Color Karartma = new Color(0.10f, 0.05f, 0.12f, 0.70f);
    static readonly Color Kart = new Color(1f, 0.96f, 0.88f, 1f);
    static readonly Color Bos = new Color(0.92f, 0.86f, 0.74f, 1f);
    static readonly Color Secili = new Color(1f, 0.85f, 0.15f, 1f);
    static readonly Color Kahve = new Color(0.35f, 0.20f, 0.10f, 1f);

    AvatarSecimEkrani ekran;
    TextMeshProUGUI baslik;
    readonly Button[] yerler = new Button[GardiropDefteri.Yer];
    readonly KarakterResmi[] resimler = new KarakterResmi[GardiropDefteri.Yer];
    readonly GameObject[] bosKalpler = new GameObject[GardiropDefteri.Yer];
    bool uzerineYazma;

    public static KayitRafi Olustur(Transform tuval, AvatarSecimEkrani ekran)
    {
        Image dim = AvatarSahneKurucu.Resim(tuval, KokAdi, UiSekilleri.DuzBeyazAl(), Karartma);
        dim.raycastTarget = true;
        AvatarSahneKurucu.Yay(dim.rectTransform, Vector2.zero, Vector2.one);
        KayitRafi raf = dim.gameObject.AddComponent<KayitRafi>();
        raf.ekran = ekran;
        raf.Kur();
        dim.gameObject.SetActive(false);
        return raf;
    }

    void Kur()
    {
        Image kart = AvatarSahneKurucu.Kutu(transform, "Kart", new Vector2(1180f, 820f), Kart, 60f);

        baslik = AvatarSahneKurucu.Yazi(kart.transform, "", 56f, Kahve);
        AvatarSahneKurucu.Yay(baslik.rectTransform, new Vector2(0f, 0.86f), new Vector2(1f, 0.98f));

        for (int i = 0; i < yerler.Length; i++)
        {
            Button dugme = AvatarSahneKurucu.Dugme(kart.transform, "Yer" + i, new Vector2(260f, 320f), Bos, 36f);
            ((RectTransform)dugme.transform).anchoredPosition =
                new Vector2((i % 4 - 1.5f) * 280f, i < 4 ? 110f : -230f);
            yerler[i] = dugme;

            Image kalp = AvatarSahneKurucu.Resim(dugme.transform, "Kalp", UiSekilleri.KalpAl(), new Color(1f, 1f, 1f, 0.7f));
            AvatarSahneKurucu.Yay(kalp.rectTransform, new Vector2(0.32f, 0.37f), new Vector2(0.68f, 0.63f));
            bosKalpler[i] = kalp.gameObject;

            GameObject kare = new GameObject("Kare", typeof(RectTransform));
            kare.transform.SetParent(dugme.transform, false);
            ((RectTransform)kare.transform).sizeDelta = new Vector2(300f, 300f);
            resimler[i] = KarakterResmi.Olustur(kare.transform, false);

            int yer = i;
            dugme.onClick.AddListener(() => Sec(yer));
        }

        Button kapat = AvatarSahneKurucu.DaireDugme(kart.transform, "KapatButon", 130f, new Color(0.90f, 0.32f, 0.30f, 1f));
        RectTransform rt = (RectTransform)kapat.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-20f, -20f);
        AvatarSahneKurucu.Yazi(kapat.transform, "X", 64f, Color.white);
        kapat.onClick.AddListener(Kapat);
        GeriTusu.Ekle(kapat.gameObject);
    }

    public void Ac(bool uzerineYaz)
    {
        uzerineYazma = uzerineYaz;
        baslik.text = uzerineYaz ? "Hangisinin yerine?" : "Karakterlerim";

        AvatarYoneticisi yonetici = AvatarYoneticisi.Instance;
        int simdiki = yonetici != null ? yonetici.Defter.Bul(yonetici.seciliHayvanIndex) : -1;
        for (int i = 0; i < yerler.Length; i++)
        {
            GardiropKaydi kayit = yonetici != null ? yonetici.Defter.Kayit(i) : null;
            resimler[i].gameObject.SetActive(kayit != null);
            bosKalpler[i].SetActive(kayit == null);
            yerler[i].interactable = kayit != null;
            yerler[i].image.color = kayit == null ? Bos : i == simdiki ? Secili : Color.white;
            if (kayit != null)
                resimler[i].Goster(kayit.karakter, kayit.kiyafet);
        }

        gameObject.SetActive(true);
        transform.SetAsLastSibling();
    }

    public void Kapat()
    {
        gameObject.SetActive(false);
    }

    void Sec(int yer)
    {
        if (uzerineYazma)
            ekran.RafUzerineYaz(yer);
        else
            ekran.RaftanYukle(yer);
    }
}
