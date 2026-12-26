using UnityEngine;
using UnityEngine.SceneManagement;
// Abdullah Aslan test yaptı.
/// <summary>
/// Oyuncunun seçtiği karakteri, her karakterin kıyafetini ve "Karakterlerim" rafını tutar.
/// Sahne değişse bile silinmez; kalıcı seçimler PlayerPrefs ile kaydedilir.
/// </summary>
[DefaultExecutionOrder(-100)]
public class AvatarYoneticisi : MonoBehaviour
{
    // Tek kopyaya her yerden erişim için Singleton
    public static AvatarYoneticisi Instance;

    // PlayerPrefs anahtarları
    private const string PrefHayvan = "Avatar_Hayvan";
    private const string PrefDefter = "Gardirop_Defter";

    // Gardirop.Anahtar sırası; ilk dördü Kedi, Tavşan, Kuş, Rakun
    public int seciliHayvanIndex = 0;

    // 0=normal, 1=mutlu, 2=üzgün — geçici; PlayerPrefs'e yazılmaz
    public int seciliIfadeIndex = 0;

    GardiropDefteri defter;

    public GardiropDefteri Defter
    {
        get
        {
            if (defter == null)
                defter = GardiropDefteri.Oku(PlayerPrefs.GetString(PrefDefter, ""));
            return defter;
        }
    }

    /// <summary>Seçili karakterin üstündekiler.</summary>
    public Kiyafet GuncelKiyafet => Defter.Guncel(seciliHayvanIndex);

    /// <summary>Yönetici yokken de okunabilen kayıtlı karakter numarası.</summary>
    public static int KayitliKarakter()
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(PrefHayvan, 0), 0, Gardirop.KarakterSayisi - 1);
    }

    /// <summary>Yönetici yokken de okunabilen defter (seviye ekranı profili).</summary>
    public static GardiropDefteri KayitliDefter()
    {
        return Instance != null ? Instance.Defter : GardiropDefteri.Oku(PlayerPrefs.GetString(PrefDefter, ""));
    }

    private void Awake()
    {
        // Zaten bir kopya varsa bu yenisini yok et
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Tek kopyayı ayarla
        Instance = this;

        // Sahne değişince bu objeyi silme
        DontDestroyOnLoad(gameObject);

        seciliHayvanIndex = KayitliKarakter();
        // İfade her açılışta normal başlar
        seciliIfadeIndex = 0;
    }

    private void OnEnable()
    {
        // Sahne değişince geçici ifadeyi dinle
        SceneManager.sceneLoaded += SahneYuklendi;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SahneYuklendi;
    }

    /// <summary>
    /// BAŞLA / oyun tepkisi mutlu-üzgün bırakır; menüye dönüşte normala çek.
    /// sceneLoaded, yeni sahnedeki Start'tan önce çalışır.
    /// </summary>
    private void SahneYuklendi(Scene sahne, LoadSceneMode mod)
    {
        if (seciliIfadeIndex == 0)
            return;

        seciliIfadeIndex = 0;
        GorunumuYenile();
    }

    /// <summary>
    /// Inspector'dan alan değiştirilince (Play içinde dahil) görünümü yeniler.
    /// </summary>
    private void OnValidate()
    {
#if UNITY_EDITOR
        // OnValidate içinde katman nesnesi kurulamaz; bir sonraki editör döngüsüne bırakılır
        if (Application.isPlaying)
            UnityEditor.EditorApplication.delayCall += GorunumuYenile;
#endif
    }

    /// <summary>Karakter seçer ve cihaza kaydeder.</summary>
    public void HayvanSec(int index)
    {
        seciliHayvanIndex = Mathf.Clamp(index, 0, Gardirop.KarakterSayisi - 1);
        Kaydet();
        GorunumuYenile();
    }

    /// <summary>Kıyafet satırında ok: yon +1 sonraki, -1 önceki.</summary>
    public void ParcaDegistir(Yuva yuva, int yon)
    {
        Gardirop.Degistir(seciliHayvanIndex, GuncelKiyafet, yuva, yon);
        Kaydet();
        GorunumuYenile();
    }

    /// <summary>Parça seçiciden doğrudan giydirir ("" = çıkar).</summary>
    public void ParcaGiy(Yuva yuva, string parca)
    {
        Gardirop.Giy(seciliHayvanIndex, GuncelKiyafet, yuva, parca);
        Kaydet();
        GorunumuYenile();
    }

    /// <summary>Raftaki karakteri ve kıyafeti geri getirir; boş yerde false.</summary>
    public bool RaftanYukle(int yer)
    {
        int karakter = Defter.Yukle(yer);
        if (karakter < 0)
            return false;
        HayvanSec(karakter);
        return true;
    }

    /// <summary>Seçili karakteri, kıyafetleri ve rafı cihaza yazar.</summary>
    public void Kaydet()
    {
        PlayerPrefs.SetInt(PrefHayvan, seciliHayvanIndex);
        PlayerPrefs.SetString(PrefDefter, Defter.Yaz());
        PlayerPrefs.Save();
    }

    /// <summary>
    /// İfadeyi değiştirir (0=normal, 1=mutlu, 2=üzgün).
    /// Geçici olduğu için PlayerPrefs'e yazılmaz.
    /// </summary>
    public void IfadeSec(int index)
    {
        // 0–2 aralığına sabitle
        seciliIfadeIndex = Mathf.Clamp(index, 0, 2);
        GorunumuYenile();
    }

    /// <summary>Sahnedeki tüm AvatarGorunumu bileşenlerini yeniler.</summary>
    private void GorunumuYenile()
    {
        // Oyun çalışmıyorsa Find güvenli değil / gerek yok
        if (!Application.isPlaying)
            return;

        // Sahnedeki tüm görünümleri bul (sıralama gerekmez)
        AvatarGorunumu[] gorunumler = Object.FindObjectsByType<AvatarGorunumu>();
        for (int i = 0; i < gorunumler.Length; i++)
        {
            if (gorunumler[i] != null)
                gorunumler[i].Guncelle();
        }
    }
}
