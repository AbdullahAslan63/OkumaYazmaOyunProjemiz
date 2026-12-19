using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Level içi duraklatma butonu ve ikon menüsü. Soldan sağa: Ana Menü | Yeniden Başla | Devam
/// (sıra <see cref="SonucButonSatiri"/> ile bitiş paneliyle ortak).
/// </summary>
public class DuraklatmaMenusu : MonoBehaviour
{
    // Menü açıkken sürükleme ve seçim durur
    public static bool Acik { get; private set; }

    // Sahnedeki tek menü
    static DuraklatmaMenusu aktif;

    // Sağ üst buton
    GameObject buton;

    // Karartma + üç ikon
    GameObject panel;

    UnityAction tekrarEylemi;
    UnityAction anaMenuEylemi;

    static Sprite daireSprite;
    static Sprite ucgenSprite;

    /// <summary>Canvas'a bir kez kurar. Varsa aynısını döner.</summary>
    public static DuraklatmaMenusu Kur(
        Transform canvas,
        Color renk,
        Sprite tekrarSprite,
        UnityAction tekrar,
        UnityAction anaMenu)
    {
        if (canvas == null)
        {
            return null;
        }

        Transform mevcut = canvas.Find("DuraklatmaMenusu");
        DuraklatmaMenusu menu;
        if (mevcut != null)
        {
            menu = mevcut.GetComponent<DuraklatmaMenusu>();
        }
        else
        {
            GameObject kok = new GameObject("DuraklatmaMenusu", typeof(RectTransform));
            kok.transform.SetParent(canvas, false);
            RectTransform rt = kok.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            menu = kok.AddComponent<DuraklatmaMenusu>();
            menu.ArayuzuKur(renk, tekrarSprite);
        }

        menu.tekrarEylemi = tekrar;
        menu.anaMenuEylemi = anaMenu;
        menu.transform.SetAsLastSibling();
        return menu;
    }

    /// <summary>Oyun bitince butonu ve menüyü kapatır; zaman akar.</summary>
    public static void OyunuKapatti()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Acik = false;
        if (aktif == null)
        {
            return;
        }

        if (aktif.panel != null)
        {
            aktif.panel.SetActive(false);
        }

        if (aktif.buton != null)
        {
            aktif.buton.SetActive(false);
        }
    }

    /// <summary>Tekrar başlayınca duraklat butonunu geri gösterir.</summary>
    public static void ButonuGoster()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Acik = false;
        if (aktif == null)
        {
            return;
        }

        if (aktif.panel != null)
        {
            aktif.panel.SetActive(false);
        }

        if (aktif.buton != null)
        {
            aktif.buton.SetActive(true);
        }
    }

    void OnDestroy()
    {
        if (aktif == this)
        {
            aktif = null;
            Acik = false;
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }

    void ArayuzuKur(Color renk, Sprite tekrarSprite)
    {
        aktif = this;
        buton = DuraklatButonuKur(renk);
        panel = MenuPaneliniKur(renk, tekrarSprite);
        panel.SetActive(false);
    }

    GameObject DuraklatButonuKur(Color renk)
    {
        GameObject go = DaireButon("DuraklatButonu", transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-28f, -28f), 110f, renk);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.pivot = new Vector2(1f, 1f);

        // İki dikey çubuk
        Cubuk(go.transform, -16f);
        Cubuk(go.transform, 16f);

        go.GetComponent<Button>().onClick.AddListener(Duraklat);
        // Android Geri / Escape oyunu duraklatır [UX-7]
        GeriTusu.Ekle(go);
        return go;
    }

    void Duraklat()
    {
        if (Acik)
        {
            return;
        }

        TikSesi();
        Acik = true;
        // Sayaç, animasyon ve bekleme dursun; konuşma/müzik de yarıda beklesin [UX-19]
        Time.timeScale = 0f;
        AudioListener.pause = true;
        if (buton != null)
        {
            buton.SetActive(false);
        }

        if (panel != null)
        {
            panel.SetActive(true);
            panel.transform.SetAsLastSibling();
        }
    }

    void DevamEt()
    {
        TikSesi();
        Acik = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (panel != null)
        {
            panel.SetActive(false);
        }

        if (buton != null)
        {
            buton.SetActive(true);
        }
    }

    void TekraraBasildi()
    {
        TikSesi();
        Acik = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (panel != null)
        {
            panel.SetActive(false);
        }

        if (buton != null)
        {
            buton.SetActive(true);
        }

        if (tekrarEylemi != null)
        {
            tekrarEylemi.Invoke();
        }
    }

    void AnaMenuyeBasildi()
    {
        TikSesi();
        Acik = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (anaMenuEylemi != null)
        {
            anaMenuEylemi.Invoke();
        }
    }

    GameObject MenuPaneliniKur(Color renk, Sprite tekrarSprite)
    {
        GameObject kok = new GameObject("Panel", typeof(RectTransform));
        kok.transform.SetParent(transform, false);
        RectTransform rt = kok.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        GameObject karart = new GameObject("Karartma", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        karart.transform.SetParent(kok.transform, false);
        RectTransform krt = karart.GetComponent<RectTransform>();
        krt.anchorMin = Vector2.zero;
        krt.anchorMax = Vector2.one;
        krt.offsetMin = Vector2.zero;
        krt.offsetMax = Vector2.zero;
        Image kimg = karart.GetComponent<Image>();
        kimg.color = new Color(0.05f, 0.08f, 0.16f, 0.62f);
        kimg.raycastTarget = true;

        GameObject devam = DaireButon("Devam", kok.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 160f, renk);
        OyunIkonu(devam.transform, UcgenSpriteAl(), new Vector2(78f, 78f), new Vector2(6f, 0f));
        devam.GetComponent<Button>().onClick.AddListener(DevamEt);
        // Duraklatılmışken Geri / Escape devam ettirir [UX-7]
        GeriTusu.Ekle(devam);

        GameObject tekrar = DaireButon("Tekrar", kok.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 160f, renk);
        if (tekrarSprite != null)
        {
            Image timg = tekrar.GetComponent<Image>();
            timg.sprite = tekrarSprite;
            timg.preserveAspect = true;
            timg.color = Color.white;
        }
        tekrar.GetComponent<Button>().onClick.AddListener(TekraraBasildi);

        GameObject ana = DaireButon("AnaMenu", kok.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 160f, renk);
        OyunIkonu(ana.transform, SonucButonSatiri.EvSpriteAl(), new Vector2(84f, 84f), Vector2.zero);
        ana.GetComponent<Button>().onClick.AddListener(AnaMenuyeBasildi);

        // Sıra: Ana Menü | Yeniden Başla | Devam (bitiş paneliyle aynı)
        SonucButonSatiri.Diz(ana.transform, tekrar.transform, devam.transform, SonucButonSatiri.DuraklatAralik);
        return kok;
    }

    static void TikSesi()
    {
        if (SesYoneticisi.Instance != null)
        {
            SesYoneticisi.Instance.TiklamaSesiCal();
        }
    }

    static GameObject DaireButon(
        string ad,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pos,
        float boy,
        Color renk)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(boy, boy);
        Image img = go.GetComponent<Image>();
        img.sprite = DaireSpriteAl();
        img.color = renk;
        img.type = Image.Type.Simple;
        go.GetComponent<Button>().targetGraphic = img;
        return go;
    }

    static void Cubuk(Transform parent, float x)
    {
        GameObject go = new GameObject("Cubuk", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, 0f);
        rt.sizeDelta = new Vector2(16f, 48f);
        Image img = go.GetComponent<Image>();
        img.color = Color.white;
        img.raycastTarget = false;
    }

    static void OyunIkonu(Transform parent, Sprite sprite, Vector2 boy, Vector2 kayma)
    {
        GameObject go = new GameObject("Ikon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = kayma;
        rt.sizeDelta = boy;
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = Color.white;
        img.preserveAspect = true;
        img.raycastTarget = false;
    }

    static Sprite DaireSpriteAl()
    {
        if (daireSprite != null)
        {
            return daireSprite;
        }

        const int n = 64;
        Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        Color[] px = new Color[n * n];
        float yari = (n - 1) * 0.5f;
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                float dx = x - yari;
                float dy = y - yari;
                px[y * n + x] = (dx * dx + dy * dy) <= yari * yari ? Color.white : Color.clear;
            }
        }

        tex.SetPixels(px);
        tex.Apply();
        daireSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        return daireSprite;
    }

    static Sprite UcgenSpriteAl()
    {
        if (ucgenSprite != null)
        {
            return ucgenSprite;
        }

        const int n = 64;
        Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
        {
            float ny = (y + 0.5f) / n;
            float kenar = Mathf.Abs(ny - 0.5f) / 0.36f;
            if (kenar > 1f)
            {
                continue;
            }

            float sol = 0.18f;
            float sag = Mathf.Lerp(0.84f, 0.18f, kenar);
            for (int x = 0; x < n; x++)
            {
                float nx = (x + 0.5f) / n;
                if (nx >= sol && nx <= sag)
                {
                    px[y * n + x] = Color.white;
                }
            }
        }

        tex.SetPixels(px);
        tex.Apply();
        ucgenSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        return ucgenSprite;
    }
}
