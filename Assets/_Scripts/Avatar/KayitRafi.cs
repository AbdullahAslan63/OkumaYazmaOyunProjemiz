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

    AvatarSecimEkrani ekran;
    TextMeshProUGUI baslik;
    readonly Button[] yerler = new Button[GardiropDefteri.Yer];
    readonly KarakterResmi[] resimler = new KarakterResmi[GardiropDefteri.Yer];
    readonly GameObject[] bosKalpler = new GameObject[GardiropDefteri.Yer];
    readonly GameObject[] zeminler = new GameObject[GardiropDefteri.Yer];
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
        Image kart = AvatarSahneKurucu.Cerceve(transform, "Kart", new Vector2(1200f, 840f), 60f);

        baslik = AvatarSahneKurucu.Yazi(kart.transform, "", 56f, AvatarSahneKurucu.YaziKahve);
        AvatarSahneKurucu.Yay(baslik.rectTransform, new Vector2(0f, 0.85f), new Vector2(1f, 0.97f));

        for (int i = 0; i < yerler.Length; i++)
        {
            Button dugme = AvatarSahneKurucu.Dugme(kart.transform, "Yer" + i, new Vector2(260f, 310f), AvatarSahneKurucu.Yuvacik, 36f);
            ((RectTransform)dugme.transform).anchoredPosition =
                new Vector2((i % 4 - 1.5f) * 280f, i < 4 ? 124f : -210f);
            yerler[i] = dugme;

            // Beyaz iç zemin: düğmenin kendi rengi seçili kayıtta çerçeve olur
            Image zemin = AvatarSahneKurucu.Kutu(dugme.transform, "Zemin", Vector2.zero, Color.white, 28f);
            zemin.raycastTarget = false;
            AvatarSahneKurucu.Yay(zemin.rectTransform, Vector2.zero, Vector2.one);
            zemin.rectTransform.sizeDelta = new Vector2(-20f, -20f);
            zeminler[i] = zemin.gameObject;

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

        Button kapat = AvatarSahneKurucu.DaireDugme(kart.transform, "KapatButon", 130f, AvatarSahneKurucu.Kirmizi);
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
            zeminler[i].SetActive(kayit != null);
            yerler[i].interactable = kayit != null;
            yerler[i].image.color = kayit != null && i == simdiki ? AvatarSahneKurucu.Secili : AvatarSahneKurucu.Yuvacik;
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
