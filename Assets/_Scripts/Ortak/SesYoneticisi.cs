using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Fon müzik + SFX yöneticisi. Sahne değişince silinmez (DDOL).
/// Clip veya kaynak yoksa sessiz geçer; hata üretmez.
/// </summary>
[DefaultExecutionOrder(-90)]
public class SesYoneticisi : MonoBehaviour
{
    // Tek kopya erişimi
    public static SesYoneticisi Instance;

    [Header("Kaynaklar")]
    // Loop eden fon müzik
    public AudioSource muzikKaynagi;
    // OneShot efektler (tıklama, yanlış, harf, obje)
    public AudioSource efektKaynagi;

    [Header("Menü müziği — hayvanlara göre")]
    // 0=Kedi, 1=Tavşan, 2=Kuş, 3=Rakun
    public AudioClip[] hayvanMuzikleri = new AudioClip[4];

    [Header("Oyun müziği")]
    // Genel yedek (level clip yoksa)
    public AudioClip oyunMuzigi;
    // Level 1 (SepetOyunu) — bitiş panelinde de loop sürer
    public AudioClip level1Muzigi;
    // Level 2 (HarfSecmeOyunu) — bitiş panelinde de loop sürer
    public AudioClip level2Muzigi;
    // Ana menü ve level ekranı — Harf Harfe El Verir
    public AudioClip anaTemaMuzigi;

    [Header("Ses seviyeleri")]
    // Ana menü ve level ekranı — normal ses
    [Range(0f, 1f)] public float menuMuzikSesSeviyesi = 1f;
    // Level içi fon kısık; harf/obje sesleri duyulsun
    [Range(0f, 1f)] public float muzikSesSeviyesi = 0.18f;
    // SFX (harf, obje, tıklama, doğru/yanlış)
    [Range(0f, 1f)] public float efektSesSeviyesi = 1f;

    [Header("SFX")]
    // Ortak buton tıklama
    public AudioClip tiklamaSesi;
    // Doğru cevap kısa efekti (obje adı sesinin yanında)
    public AudioClip dogruSes;
    // Yanlış cevap
    public AudioClip yanlisSes;
    // Oyun başı soru cümlesi ("Hangisinin baş harfi")
    public AudioClip soruPromptSesi;

    [Header("Uzay geçişleri (boşsa Resources/Ses/Uzay'dan yüklenir)")]
    public AudioClip uzayYaklasSesi;
    public AudioClip uzayUzaklasSesi;
    public AudioClip harfSacilmaSesi;
    public AudioClip uyduBelirSesi;
    public AudioClip kilitliSesi;

    [Header("Harf sesleri (soru çıkınca)")]
    // İsteğe bağlı; Inspector'dan harf adına göre doldurulur
    public AudioClip[] harfSesleri;

    [Header("Obje adı sesleri")]
    // sprite.name ile eşleşir (örn. elma; elma_0 de kabul)
    public AudioClip[] objeSesleri;

    // Oyun sahnelerinde level müziği
    private static readonly HashSet<string> OyunSahneAdlari = new HashSet<string>
    {
        "HarfSecmeOyunu",
        "SepetOyunu"
    };

    // Obje clip sözlüğü (isim → clip)
    private Dictionary<string, AudioClip> objeSozlugu;

    // PlayerPrefs: 1 = yalnızca fon müziği kapalı (SFX açık kalır)
    private const string SesKapaliPref = "SesKapali";
    // true ise sadece muzikKaynagi sessiz
    private bool sesKapali;

    /// <summary>
    /// Sahnedeki / Instance kopyasını döner.
    /// Yoksa clip'li prefab'dan üretir (boş GO ile sessiz kalmayı önler).
    /// </summary>
    public static SesYoneticisi GarantiEt()
    {
        if (Instance != null) return Instance;

        // Sahneye yerleştirilmiş prefab Awake olmadan da bulunabilsin
        SesYoneticisi sahnede = Object.FindAnyObjectByType<SesYoneticisi>();
        if (sahnede != null)
        {
            Instance = sahnede;
            return sahnede;
        }

        // Clip'li prefab (Assets/Resources/SesYoneticisi.prefab)
        GameObject prefab = Resources.Load<GameObject>("SesYoneticisi");
        if (prefab != null)
        {
            GameObject ornek = Object.Instantiate(prefab);
            ornek.name = "SesYoneticisi";
            SesYoneticisi ses = ornek.GetComponent<SesYoneticisi>();
            if (ses != null) return ses;
        }

        // Son çare: boş yönetici (clip'ler runtime'da doldurulmaya çalışılır)
        GameObject go = new GameObject("SesYoneticisi");
        return go.AddComponent<SesYoneticisi>();
    }

    void Awake()
    {
        // Çift kopyayı yok et
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Kaynaklar yoksa oluştur
        KaynaklariGarantiEt();
        // Prefab/Inspector boşsa level1.wav'ı yüklemeyi dene
        EksikMuzikClipleriniDoldur();
        ObjeSozlugunuKur();
        // Level ekranı butonundan kalan sessiz tercih
        sesKapali = PlayerPrefs.GetInt(SesKapaliPref, 0) == 1;
        SesMuteUygula();
    }

    /// <summary>Şu an fon müziği kapalı mı? (SFX etkilenmez.)</summary>
    public bool SesKapaliMi => sesKapali;

    /// <summary>Müzik açık ↔ kapalı; LevelEkranı butonu için.</summary>
    public void SesAcKapa()
    {
        SesKapaliAyarla(!sesKapali);
    }

    /// <summary>Yalnızca fon müziğini kapatır veya açar (kalıcı). Harf/obje/tıklama SFX açık kalır.</summary>
    public void SesKapaliAyarla(bool kapali)
    {
        sesKapali = kapali;
        PlayerPrefs.SetInt(SesKapaliPref, kapali ? 1 : 0);
        PlayerPrefs.Save();
        SesMuteUygula();
    }

    /// <summary>Sadece müzik mute; SFX ve AudioListener her zaman açık.</summary>
    void SesMuteUygula()
    {
        // Eski "tüm sesi kapat" denemesinden kalan 0'ı düzelt
        AudioListener.volume = 1f;
        if (muzikKaynagi != null)
            muzikKaynagi.mute = sesKapali;
        if (efektKaynagi != null)
            efektKaynagi.mute = false;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += SahneYuklendi;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= SahneYuklendi;
    }

    void Start()
    {
        // İlk sahnede doğru müzik modunu aç
        string sahneAdi = SceneManager.GetActiveScene().name;
        SahneMuziginiAyarla(sahneAdi);
        if (!OyunSahneAdlari.Contains(sahneAdi))
            MenüButonlarinaTiklamaEkle();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>Eksik AudioSource'ları ekler; müzik kısık, SFX tam ses.</summary>
    void KaynaklariGarantiEt()
    {
        if (muzikKaynagi == null)
        {
            muzikKaynagi = gameObject.AddComponent<AudioSource>();
            muzikKaynagi.playOnAwake = false;
            muzikKaynagi.loop = true;
        }
        else
        {
            muzikKaynagi.loop = true;
            muzikKaynagi.playOnAwake = false;
        }

        // Müzik her zaman 2B; sesi sahne (menü / level) belirler
        muzikKaynagi.spatialBlend = 0f;

        if (efektKaynagi == null)
        {
            efektKaynagi = gameObject.AddComponent<AudioSource>();
            efektKaynagi.playOnAwake = false;
            efektKaynagi.loop = false;
        }

        efektKaynagi.volume = Mathf.Clamp01(efektSesSeviyesi);
        // mute: SesMuteUygula / Awake Prefs
    }

    /// <summary>Obje clip dizisinden isim sözlüğü kurar.</summary>
    void ObjeSozlugunuKur()
    {
        objeSozlugu = new Dictionary<string, AudioClip>();
        if (objeSesleri == null) return;

        for (int i = 0; i < objeSesleri.Length; i++)
        {
            AudioClip clip = objeSesleri[i];
            if (clip == null) continue;
            string anahtar = IsmiNormalizeEt(clip.name);
            if (string.IsNullOrEmpty(anahtar)) continue;
            if (!objeSozlugu.ContainsKey(anahtar))
                objeSozlugu.Add(anahtar, clip);
        }
    }

    /// <summary>Sahne yüklenince menü / oyun müziğini seçer.</summary>
    void SahneYuklendi(Scene sahne, LoadSceneMode mod)
    {
        SahneMuziginiAyarla(sahne.name);

        // Level / menü butonlarına tıklama sesi (Inspector şart değil)
        if (!OyunSahneAdlari.Contains(sahne.name))
            MenüButonlarinaTiklamaEkle();
    }

    /// <summary>Sahnedeki Button'lara ButonTiklamaSesi ekler (yoksa).</summary>
    void MenüButonlarinaTiklamaEkle()
    {
        Button[] butonlar = Object.FindObjectsByType<Button>();
        for (int i = 0; i < butonlar.Length; i++)
        {
            if (butonlar[i] == null) continue;
            if (butonlar[i].GetComponent<ButonTiklamaSesi>() != null) continue;
            butonlar[i].gameObject.AddComponent<ButonTiklamaSesi>();
        }
    }

    /// <summary>Inspector/prefab'da eksik müzik clip'lerini Resources veya Editor'dan doldurur.</summary>
    void EksikMuzikClipleriniDoldur()
    {
        if (level1Muzigi == null)
        {
            level1Muzigi = Resources.Load<AudioClip>("Muzik/level1");
#if UNITY_EDITOR
            if (level1Muzigi == null)
            {
                level1Muzigi = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
                    "Assets/_Audio/Muzik/level1.wav");
            }
#endif
        }

        if (level2Muzigi == null)
        {
            level2Muzigi = Resources.Load<AudioClip>("Muzik/level2");
#if UNITY_EDITOR
            if (level2Muzigi == null)
            {
                level2Muzigi = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
                    "Assets/_Audio/Muzik/level2.wav");
            }
#endif
        }

        if (oyunMuzigi == null)
            oyunMuzigi = level2Muzigi != null ? level2Muzigi : level1Muzigi;

        if (anaTemaMuzigi == null)
        {
            anaTemaMuzigi = Resources.Load<AudioClip>("Muzik/Harf Harfe El Verir");
#if UNITY_EDITOR
            if (anaTemaMuzigi == null)
            {
                anaTemaMuzigi = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
                    "Assets/_Audio/Muzik/Harf Harfe El Verir.wav");
            }
#endif
        }
    }

    /// <summary>Sahneye göre level müziği veya ana temayı seçer.</summary>
    AudioClip SahneMuzikClipiniSec(string sahneAdi)
    {
        if (sahneAdi == "SepetOyunu")
            return level1Muzigi != null ? level1Muzigi : oyunMuzigi;
        if (sahneAdi == "HarfSecmeOyunu")
            return level2Muzigi != null ? level2Muzigi : oyunMuzigi;
        // Ana menü, level ekranı ve diğer sahneler
        return anaTemaMuzigi;
    }

    /// <summary>Level'de level müziği, menüde ana tema. Aynı klip çalıyorsa kesilmez.</summary>
    public void SahneMuziginiAyarla(string sahneAdi)
    {
        EksikMuzikClipleriniDoldur();
        KaynaklariGarantiEt();

        AudioClip clip = SahneMuzikClipiniSec(sahneAdi);
        if (clip != null)
        {
            MuzikClipiniCal(clip);
            return;
        }

        if (OyunSahneAdlari.Contains(sahneAdi))
            OyunMuziginiCal();
    }

    /// <summary>Ortak buton tıklama sesi.</summary>
    public void TiklamaSesiCal()
    {
        // Ayrı kaynak: duraklat menüsünde AudioListener.pause açıkken de duyulur [UX-19]
        if (tiklamaSesi == null) return;
        if (arayuzKaynagi == null)
        {
            arayuzKaynagi = gameObject.AddComponent<AudioSource>();
            arayuzKaynagi.playOnAwake = false;
            arayuzKaynagi.loop = false;
            arayuzKaynagi.spatialBlend = 0f;
            arayuzKaynagi.ignoreListenerPause = true;
        }
        arayuzKaynagi.volume = Mathf.Clamp01(efektSesSeviyesi);
        arayuzKaynagi.PlayOneShot(tiklamaSesi, 1f);
    }

    // Yalnız buton tıklaması için (duraklatmadan etkilenmez)
    AudioSource arayuzKaynagi;
    // Harf sesi bitene kadar soru tekrarı kabul edilmez (üst üste binmesin)
    float harfSesiBitis = -1f;

    /// <summary>Son çalınan harf sesi hâlâ sürüyor mu (gerçek zaman).</summary>
    public bool HarfSesiCaliyor
    {
        get { return Time.unscaledTime < harfSesiBitis; }
    }

    /// <summary>Menüde seçili hayvana göre müzik (loop).</summary>
    public void HayvanMuziginiCal(int index)
    {
        if (muzikKaynagi == null) return;
        if (hayvanMuzikleri == null || hayvanMuzikleri.Length == 0) return;

        // Geçersiz index'i sınırla
        if (index < 0 || index >= hayvanMuzikleri.Length)
            index = 0;

        AudioClip clip = hayvanMuzikleri[index];
        if (clip == null) return;

        // Aynı clip zaten çalıyorsa dokunma
        if (muzikKaynagi.clip == clip && muzikKaynagi.isPlaying)
            return;

        muzikKaynagi.clip = clip;
        muzikKaynagi.loop = true;
        muzikKaynagi.volume = AktifMuzikSesi();
        muzikKaynagi.mute = sesKapali;
        muzikKaynagi.Play();
    }

    /// <summary>Oyun içinde genel oyun şarkısını çalar (aktif sahneye göre level clip tercih).</summary>
    public void OyunMuziginiCal()
    {
        EksikMuzikClipleriniDoldur();
        AudioClip clip = SahneMuzikClipiniSec(SceneManager.GetActiveScene().name);
        if (clip == null) clip = oyunMuzigi;
        MuzikClipiniCal(clip);
    }

    /// <summary>
    /// Bitiş / game over panelinde fon müziğin loop ile sürmesini sağlar.
    /// Clip yoksa veya zaten çalıyorsa dokunmaz; durmuşsa aynı clip ile devam eder.
    /// </summary>
    public void OyunMuziginiSurdur()
    {
        EksikMuzikClipleriniDoldur();
        KaynaklariGarantiEt();
        if (muzikKaynagi == null) return;

        // Loop bayrağı her zaman açık kalsın
        muzikKaynagi.loop = true;
        muzikKaynagi.volume = AktifMuzikSesi();

        // Aktif sahneye göre doğru clip'i seç
        string sahneAdi = SceneManager.GetActiveScene().name;
        AudioClip hedef = SahneMuzikClipiniSec(sahneAdi);
        if (hedef == null)
            hedef = muzikKaynagi.clip;
        if (hedef == null) return;

        if (muzikKaynagi.clip == hedef && muzikKaynagi.isPlaying)
            return;

        muzikKaynagi.clip = hedef;
        muzikKaynagi.Play();
    }

    /// <summary>Menüde normal ses, levelde kısık fon.</summary>
    float AktifMuzikSesi()
    {
        string ad = SceneManager.GetActiveScene().name;
        if (OyunSahneAdlari.Contains(ad))
        {
            return Mathf.Clamp01(muzikSesSeviyesi);
        }

        return Mathf.Clamp01(menuMuzikSesSeviyesi);
    }

    /// <summary>Verilen klibi loop ile çalar; null veya aynı clip çalıyorsa sessiz/dokunma.</summary>
    void MuzikClipiniCal(AudioClip clip)
    {
        if (muzikKaynagi == null) return;
        if (clip == null)
        {
            Debug.LogWarning("SesYoneticisi: müzik clip null — level1/level2.wav bağlı mı?");
            return;
        }

        // Aynı clip zaten çalıyorsa kesme; yalnızca bu sahnenin sesini yaz
        float ses = AktifMuzikSesi();
        if (muzikKaynagi.clip == clip && muzikKaynagi.isPlaying)
        {
            muzikKaynagi.loop = true;
            muzikKaynagi.volume = ses;
            return;
        }

        muzikKaynagi.clip = clip;
        muzikKaynagi.loop = true;
        muzikKaynagi.volume = ses;
        muzikKaynagi.mute = sesKapali;
        muzikKaynagi.Play();

        if (!muzikKaynagi.isPlaying && !sesKapali)
            Debug.LogWarning("SesYoneticisi: Play çağrıldı ama müzik çalmıyor (" + clip.name + ")");
    }

    /// <summary>Doğru cevap kısa SFX (obje adı sesinin yerine geçmez).</summary>
    public void DogruSesiCal()
    {
        EfektCal(dogruSes);
    }

    /// <summary>Bölüme yakınlaşma geçişi (whoosh + parıltı).</summary>
    public void UzayYaklasSesiCal()
    {
        EfektCal(UzayClipi(ref uzayYaklasSesi, "uzay_yaklas"));
    }

    /// <summary>Bölümden uzaklaşma geçişi (alçalan whoosh).</summary>
    public void UzayUzaklasSesiCal()
    {
        EfektCal(UzayClipi(ref uzayUzaklasSesi, "uzay_uzaklas"));
    }

    /// <summary>Harf/hecelerin gövdeye saçılması.</summary>
    public void HarfSacilmaSesiCal()
    {
        EfektCal(UzayClipi(ref harfSacilmaSesi, "harf_sacilma"));
    }

    /// <summary>Mini oyun uydularının yörüngeye açılması.</summary>
    public void UyduBelirSesiCal()
    {
        EfektCal(UzayClipi(ref uyduBelirSesi, "uydu_belir"));
    }

    /// <summary>Kilitli bölüm / yakında yuvası dokunuşu.</summary>
    public void KilitliSesiCal()
    {
        EfektCal(UzayClipi(ref kilitliSesi, "kilitli"));
    }

    static AudioClip UzayClipi(ref AudioClip alan, string ad)
    {
        if (alan == null)
            alan = Resources.Load<AudioClip>("Ses/Uzay/" + ad);
        return alan;
    }

    /// <summary>Yanlış cevap sesi.</summary>
    public void YanlisSesiCal()
    {
        EfektCal(yanlisSes);
    }

    /// <summary>
    /// "Hangisinin baş harfi" soru cümlesini bir kez çalar.
    /// Dönüş: clip süresi (yoksa 0).
    /// </summary>
    public float SoruPromptSesiCal()
    {
        EfektCal(soruPromptSesi);
        return soruPromptSesi != null ? soruPromptSesi.length : 0f;
    }

    /// <summary>Soru harfinin adını bir kez seslendirir; süre döner.</summary>
    public float HarfSesiCal(char harf)
    {
        AudioClip clip = HarfClipiniBul(harf);
        EfektCal(clip);
        if (clip != null)
            harfSesiBitis = Time.unscaledTime + clip.length;
        return clip != null ? clip.length : 0f;
    }

    /// <summary>Doğru objenin adını sprite ismine göre seslendirir; süre döner.</summary>
    public float ObjeSesiCal(Sprite resim)
    {
        AudioClip clip = ObjeClipiniBul(resim);
        EfektCal(clip);
        return clip != null ? clip.length : 0f;
    }

    /// <summary>Sprite adına uyan obje klibini bulur (elma_0 → elma).</summary>
    public AudioClip ObjeClipiniBul(Sprite resim)
    {
        if (resim == null) return null;
        if (objeSozlugu == null || objeSozlugu.Count == 0)
            ObjeSozlugunuKur();
        if (objeSozlugu == null || objeSozlugu.Count == 0) return null;

        string anahtar = IsmiNormalizeEt(resim.name);
        while (!string.IsNullOrEmpty(anahtar))
        {
            AudioClip clip;
            if (objeSozlugu.TryGetValue(anahtar, out clip))
                return clip;

            // elma_0 / isik,_1 gibi sonekleri soy
            string kisaltilmis = SpriteSonekiniSoy(anahtar);
            if (kisaltilmis == anahtar)
                break;
            anahtar = kisaltilmis;
        }

        return null;
    }

    /// <summary>Harf karakterine uyan clip'i bulur (adında harf geçen).</summary>
    AudioClip HarfClipiniBul(char harf)
    {
        if (harfSesleri == null || harfSesleri.Length == 0) return null;

        // Önce birebir (büyük/küçük duyarlı, kültürsüz) eşleşme: I.wav ile İ.wav ToLowerInvariant'ta
        // aynı anahtara düşebilir ve çocuk yanlış harfin sesini duyar
        string tam = harf.ToString();
        for (int i = 0; i < harfSesleri.Length; i++)
        {
            AudioClip clip = harfSesleri[i];
            if (clip != null && string.Equals(clip.name.Normalize(System.Text.NormalizationForm.FormC), tam, System.StringComparison.Ordinal))
                return clip;
        }

        string hedef = IsmiNormalizeEt(harf.ToString());
        for (int i = 0; i < harfSesleri.Length; i++)
        {
            AudioClip clip = harfSesleri[i];
            if (clip == null) continue;
            string ad = IsmiNormalizeEt(clip.name);
            if (ad == hedef || ad.StartsWith(hedef))
                return clip;
        }

        // Sıralı dizi varsayımı yoksa ilk null olmayanı zorla çalma
        return null;
    }

    /// <summary>efektKaynagi üzerinden OneShot; null ise sessiz. Müzik kapalı olsa da SFX çalar.</summary>
    void EfektCal(AudioClip clip)
    {
        if (efektKaynagi == null || clip == null) return;
        efektKaynagi.mute = false;
        efektKaynagi.volume = Mathf.Clamp01(efektSesSeviyesi);
        // PlayOneShot kendi volume çarpanı: 1 = kaynak volume
        efektKaynagi.PlayOneShot(clip, 1f);
    }

    /// <summary>Karşılaştırma için küçük harf + trim + Multiple sprite sonek temizliği.</summary>
    static string IsmiNormalizeEt(string ad)
    {
        if (string.IsNullOrEmpty(ad)) return string.Empty;
        // Unity "(Clone)" ekini temizle
        int parantez = ad.IndexOf('(');
        if (parantez > 0)
            ad = ad.Substring(0, parantez);
        ad = ad.Trim().ToLowerInvariant();
        // "isik," gibi sondaki noktalama
        ad = ad.TrimEnd(',', '.', '!', '?', ' ', '_');
        return ad;
    }

    /// <summary>elma_0 → elma; isik,_1 → isik,</summary>
    static string SpriteSonekiniSoy(string anahtar)
    {
        if (string.IsNullOrEmpty(anahtar)) return anahtar;

        // Sondaki _digit veya ,digit
        int i = anahtar.Length - 1;
        if (i < 0 || !char.IsDigit(anahtar[i]))
            return anahtar.TrimEnd(',', '.', '!', '?', ' ', '_');

        while (i >= 0 && char.IsDigit(anahtar[i]))
            i--;
        if (i >= 0 && (anahtar[i] == '_' || anahtar[i] == ','))
            return anahtar.Substring(0, i).TrimEnd(',', '.', '!', '?', ' ', '_');

        return anahtar;
    }
}
