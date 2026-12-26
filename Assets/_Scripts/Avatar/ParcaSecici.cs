using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Satırdaki resme dokununca o yuvanın bütün parçaları, yan panelin yerinde açılır.
/// Karakter görünür kalır: çocuk dokundukça dener, X ile satırlara döner.
/// </summary>
public class ParcaSecici : MonoBehaviour
{
    public const string KokAdi = "ParcaSecici";
    public const int Hucre = 9;

    const int Sutun = 3;
    const float HucreBoyu = 124f;
    const float HucreAdimi = 136f;
    const float BaslikBoyu = 116f;
    const float SatirAdimi = 156f;

    // Yuva sırasıyla
    static readonly string[] basliklar =
        { "Başlık", "Gözlük", "Atkı", "Eldiven", "Üst", "Alt", "Elbise", "Ayakkabı" };

    AvatarSecimEkrani ekran;
    TextMeshProUGUI baslik;
    readonly Button[] hucreler = new Button[Hucre];
    readonly Image[] simgeler = new Image[Hucre];
    readonly GameObject[] yoklar = new GameObject[Hucre];
    List<string> secenekler;

    public Yuva AcikYuva { get; private set; }
    public bool AcikMi => gameObject.activeSelf;

    public static ParcaSecici Olustur(Transform ebeveyn, AvatarSecimEkrani ekran)
    {
        Image kutu = AvatarSahneKurucu.Cerceve(ebeveyn, KokAdi, AvatarSahneKurucu.PanelBoyutu(4), 48f);
        ParcaSecici secici = kutu.gameObject.AddComponent<ParcaSecici>();
        secici.ekran = ekran;
        secici.Kur();
        kutu.gameObject.SetActive(false);
        return secici;
    }

    void Kur()
    {
        baslik = AvatarSahneKurucu.Yazi(transform, "", 44f, AvatarSahneKurucu.YaziKahve);
        baslik.alignment = TextAlignmentOptions.MidlineLeft;
        UstSerit(baslik.rectTransform, new Vector2(36f, 0f), new Vector2(-130f, 0f));

        Button kapat = AvatarSahneKurucu.DaireDugme(transform, "SeciciKapat", 92f, AvatarSahneKurucu.Kirmizi);
        RectTransform rt = (RectTransform)kapat.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-68f, -68f);
        AvatarSahneKurucu.Yazi(kapat.transform, "X", 46f, Color.white);
        kapat.onClick.AddListener(Kapat);
        GeriTusu.Ekle(kapat.gameObject);

        for (int i = 0; i < Hucre; i++)
        {
            Button dugme = AvatarSahneKurucu.Dugme(transform, "Parca" + i,
                new Vector2(HucreBoyu, HucreBoyu), AvatarSahneKurucu.Yuvacik, 32f);
            RectTransform hucre = (RectTransform)dugme.transform;
            hucre.anchorMin = hucre.anchorMax = new Vector2(0.5f, 1f);
            hucre.anchoredPosition = new Vector2(
                (i % Sutun - 1) * HucreAdimi, -BaslikBoyu - SatirAdimi * (i / Sutun + 0.5f));

            // Beyaz iç kutu: düğmenin kendi rengi seçili parçada çerçeve olur
            Image ic = AvatarSahneKurucu.Kutu(hucre, "Ic", Vector2.zero, Color.white, 24f);
            ic.raycastTarget = false;
            AvatarSahneKurucu.Yay(ic.rectTransform, new Vector2(0.07f, 0.07f), new Vector2(0.93f, 0.93f));
            simgeler[i] = AvatarSahneKurucu.Resim(hucre, "Simge", null, Color.white);
            AvatarSahneKurucu.Yay(simgeler[i].rectTransform, new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.9f));
            Image yok = AvatarSahneKurucu.Resim(hucre, "Yok", UiSekilleri.YokAl(), AvatarSahneKurucu.YokRengi);
            AvatarSahneKurucu.Yay(yok.rectTransform, new Vector2(0.24f, 0.24f), new Vector2(0.76f, 0.76f));

            hucreler[i] = dugme;
            yoklar[i] = yok.gameObject;
            int sira = i;
            dugme.onClick.AddListener(() => ekran.ParcaSec(AcikYuva, secenekler[sira]));
        }
    }

    static void UstSerit(RectTransform rt, Vector2 sol, Vector2 sag)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(sol.x, -BaslikBoyu - 10f);
        rt.offsetMax = new Vector2(sag.x, -14f);
    }

    /// <summary>
    /// Paneli örterek açılır; panelin üst kenarına hizalanır. Kurulum sırası gereği panellerin
    /// üstünde, ayarlar kartının altındadır; sıra değiştirilmez.
    /// </summary>
    public void Ac(Yuva yuva, RectTransform panel)
    {
        AcikYuva = yuva;
        baslik.text = basliklar[(int)yuva];
        RectTransform rt = (RectTransform)transform;
        rt.anchorMin = panel.anchorMin;
        rt.anchorMax = panel.anchorMax;
        rt.pivot = panel.pivot;
        rt.anchoredPosition = panel.anchoredPosition;
        gameObject.SetActive(true);
    }

    public void Kapat()
    {
        gameObject.SetActive(false);
    }

    /// <summary>Parçaları karakterin son haline göre tazeler; satır kapandıysa seçici de kapanır.</summary>
    public void Yenile(int karakter, Kiyafet kiyafet)
    {
        if (!AcikMi)
            return;
        YuvaDurumu durum = Gardirop.Durum(karakter, kiyafet, AcikYuva);
        if (durum == YuvaDurumu.Gizli || durum == YuvaDurumu.Kapali)
        {
            Kapat();
            return;
        }

        secenekler = Gardirop.Secenekler(karakter, kiyafet, AcikYuva);
        // Elbise giyiliyken üst ve alt görünmez: hiçbiri seçili değil
        string giyilen = durum == YuvaDurumu.Soluk ? null : kiyafet.Al(AcikYuva);
        for (int i = 0; i < Hucre; i++)
        {
            bool dolu = i < secenekler.Count;
            hucreler[i].gameObject.SetActive(dolu);
            if (!dolu)
                continue;
            string parca = secenekler[i];
            hucreler[i].image.color = parca == giyilen ? AvatarSahneKurucu.Secili : AvatarSahneKurucu.Yuvacik;
            yoklar[i].SetActive(parca == "");
            simgeler[i].enabled = parca != "";
            if (parca != "")
                simgeler[i].sprite = Resources.Load<Sprite>(Gardirop.SimgeYolu(AcikYuva, parca));
        }
    }
}
