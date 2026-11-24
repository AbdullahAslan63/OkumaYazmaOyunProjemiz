using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Objeyi fare veya parmakla sürükler. Balonun üzerine bırakılmazsa başa döner.
/// </summary>
public class ObjeSurukleme : MonoBehaviour
{
    // Bu objenin adı (Inspector veya kurucu doldurur)
    public string objeAdi;

    // Bu objenin baş harfi
    public char dogruHarf;

    // Yakın çevre kabul edilmez; merkez balon çiziminin içinde olmalı
    public float birakmaMesafesi = 0f;

    // Tur başındaki dünya konumu
    private Vector3 baslangicPozisyonu;

    // Şu an bu obje sürükleniyor mu
    private bool surukleniyor;

    // Sürüklemeden önceki çizim sırası (kök + çocuk parıltı)
    private int eskiSira;
    private int[] eskiCocukSiralar;
    private int[] eskiPsSiralar;

    // Aynı anda tek obje sürüklensin diye paylaşılan seçim
    private static ObjeSurukleme aktif;

    // Çakışan collider listesi (her kare yeni dizi açmamak için)
    private static readonly List<Collider2D> vuruslar = new List<Collider2D>();

    // Oyun başında başlangıç konumunu sakla
    private void Start()
    {
        // Spawn konumu bu karede hazır olur
        baslangicPozisyonu = transform.position;
    }

    // Obje kapanırsa sürüklemeyi bırak
    private void OnDisable()
    {
        // Bu obje seçiliyse seçimi temizle
        if (aktif == this)
        {
            // Başka obje sürüklenemesin diye kilidi kaldır
            aktif = null;
            // Sürükleme bayrağını kapat
            surukleniyor = false;
        }
    }

    // Her karede basış, takip ve bırakmayı yönet
    private void Update()
    {
        // Duraklatma menüsü açıkken obje bırakılıp puan yazılmasın
        if (DuraklatmaMenusu.Acik)
        {
            if (aktif == this && surukleniyor)
            {
                SuruklemeyiIptalEt();
                aktif = null;
            }

            return;
        }

        // İşaretçi bu kare basılı mı
        bool basili = IsaretBasiliMi();

        // Yeni basışta, henüz seçim yoksa en üstteki objeyi al
        if (YeniBasildiMi() && aktif == null)
        {
            // İmlecin altındaki en üst sürüklenebilir obje
            ObjeSurukleme bulunan = UsttekiObje();
            // Bir obje bulunduysa onu seç
            if (bulunan != null)
            {
                // Paylaşılan seçimi ata
                aktif = bulunan;
                // Sürüklemeyi o objede aç
                bulunan.SuruklemeyiBaslat();
            }
        }

        // Bu obje seçili değilse veya sürükleme açılmadıysa dokunma
        if (aktif != this || !surukleniyor)
        {
            // Erken çık
            return;
        }

        // Basılı tutuluyorsa işaretçiyi takip et
        if (basili)
        {
            // Ekran konumunu dünyaya çevir
            Vector3 hedef = GetIsaretDunyaPozisyonu();
            // 2D düzlemde kal
            hedef.z = 0f;
            // Objeyi işaretçiye taşı
            transform.position = hedef;
        }
        else
        {
            // Parmak veya fare kalktı
            SuruklemeyiBitir();
            // Seçimi serbest bırak
            aktif = null;
        }
    }

    // Çizim sırasını sürükleme öncesine alır
    private void SirayiGeriAl()
    {
        SpriteRenderer cizici = GetComponent<SpriteRenderer>();
        if (cizici != null)
        {
            cizici.sortingOrder = eskiSira;
        }

        if (eskiPsSiralar != null)
        {
            ParticleSystemRenderer[] psList = GetComponentsInChildren<ParticleSystemRenderer>(true);
            int nPs = Mathf.Min(eskiPsSiralar.Length, psList.Length);
            for (int i = 0; i < nPs; i++)
            {
                if (psList[i] != null)
                    psList[i].sortingOrder = eskiPsSiralar[i];
            }
        }

        if (eskiCocukSiralar != null)
        {
            SpriteRenderer[] cocuklar = GetComponentsInChildren<SpriteRenderer>(true);
            int n = Mathf.Min(eskiCocukSiralar.Length, cocuklar.Length);
            for (int i = 0; i < n; i++)
            {
                if (cocuklar[i] == cizici) continue;
                cocuklar[i].sortingOrder = eskiCocukSiralar[i];
            }

            eskiCocukSiralar = null;
        }
    }

    // Sürüklemeyi aç ve objeyi üste çiz
    private void SuruklemeyiBaslat()
    {
        // Sürükleme durumunu aç
        surukleniyor = true;
        // Çiziciyi bul
        SpriteRenderer cizici = GetComponent<SpriteRenderer>();
        // Çizici varsa sırayı yükselt
        if (cizici != null)
        {
            // Eski sırayı sakla
            eskiSira = cizici.sortingOrder;
            // Sürüklenen obje her şeyin üstünde kalsın
            cizici.sortingOrder = 30;
        }

        // Altındaki parıltı çocukları da birlikte yükselsin (obje - 1)
        SpriteRenderer[] cocuklar = GetComponentsInChildren<SpriteRenderer>(true);
        eskiCocukSiralar = new int[cocuklar.Length];
        for (int i = 0; i < cocuklar.Length; i++)
        {
            eskiCocukSiralar[i] = cocuklar[i].sortingOrder;
            if (cocuklar[i] == cizici) continue;
            cocuklar[i].sortingOrder = 29;
        }

        // Ambient sparkle renderer'ları da üste al
        ParticleSystemRenderer[] psList = GetComponentsInChildren<ParticleSystemRenderer>(true);
        eskiPsSiralar = new int[psList.Length];
        for (int i = 0; i < psList.Length; i++)
        {
            eskiPsSiralar[i] = psList[i] != null ? psList[i].sortingOrder : 0;
            if (psList[i] != null)
                psList[i].sortingOrder = 31;
        }
    }

    // Duraklatınca puan yazmadan başlangıca bırak
    private void SuruklemeyiIptalEt()
    {
        surukleniyor = false;
        transform.position = baslangicPozisyonu;
        SirayiGeriAl();
    }

    // Bırakınca balona yakın mı bak, değilse başa dön
    private void SuruklemeyiBitir()
    {
        // Sürükleme durumunu kapat
        surukleniyor = false;
        SirayiGeriAl();

        // Balonu tag ile bul
        GameObject balon = GameObject.FindGameObjectWithTag("Balon");
        // Balon yoksa başa dön
        if (balon == null)
        {
            // Eksik tag uyarısı
            Debug.LogWarning("Balon tag'li obje bulunamadi.");
            // Başlangıç konumuna koy
            transform.position = baslangicPozisyonu;
            // Çık
            return;
        }

        // Açık çarpışma alanını al
        Collider2D alan = null;
        // Balondaki tüm collider'lar
        Collider2D[] parcalar = balon.GetComponents<Collider2D>();
        // İlk açık olanı kullan
        for (int i = 0; i < parcalar.Length; i++)
        {
            // Kapalı kutuysa atla
            if (parcalar[i] != null && parcalar[i].enabled)
            {
                // Balon şekli
                alan = parcalar[i];
                // Bulundu
                break;
            }
        }

        // Obje merkezi balon çiziminin içinde mi
        bool ustunde = alan != null && alan.OverlapPoint(transform.position);
        // İçerde değilse, çok küçük bir pay varsa kenara bak
        if (!ustunde && alan != null && birakmaMesafesi > 0f)
        {
            // Şekle en yakın nokta
            Vector2 yakin = alan.ClosestPoint(transform.position);
            // Pay kadar dışarısı da üstünde sayılsın
            ustunde = Vector2.Distance(transform.position, yakin) <= birakmaMesafesi;
        }

        // Merkez balonun üstündeyse yöneticiye haber ver
        if (ustunde)
        {
            // Oyun yöneticisi varsa değerlendir
            if (SepetOyunYoneticisi.Instance != null)
            {
                // Doğru/yanlış burada işlenir
                SepetOyunYoneticisi.Instance.ObjeBirakildi(this);
            }
            else
            {
                // Yönetici yoksa eski demo logu
                Debug.Log("Balona birakildi: " + objeAdi);
            }
        }
        else
        {
            // Yakın ama üstünde değilse yuvasına dön
            BaslangicaDon();
        }
    }

    /// <summary>Objeyi tur başındaki konuma geri koyar.</summary>
    public void BaslangicaDon()
    {
        // Başlangıç dünyası
        transform.position = baslangicPozisyonu;
    }

    /// <summary>Spawn sonrası başlangıç konumunu yeniler.</summary>
    public void BaslangiciKaydet()
    {
        // Şu anki konum tur yuvası olsun
        baslangicPozisyonu = transform.position;
    }

    // İmleç veya ilk parmak basılı mı
    private bool IsaretBasiliMi()
    {
        // Dokunmatik varsa ve parmak basılıysa
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            // Parmak basılı
            return true;
        }

        // Yoksa fare sol tuşu
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            // Fare basılı
            return true;
        }

        // Hiçbiri basılı değil
        return false;
    }

    // Bu kare yeni bir basış mı
    private bool YeniBasildiMi()
    {
        // Parmak bu kare değdiyse
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            // Yeni dokunuş
            return true;
        }

        // Fare bu kare tıklandıysa
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Yeni tıklama
            return true;
        }

        // Yeni basış yok
        return false;
    }

    // İmlecin altındaki en üst ObjeSurukleme
    private ObjeSurukleme UsttekiObje()
    {
        // İşaretçinin dünya konumu
        Vector3 dunya = GetIsaretDunyaPozisyonu();
        // Önceki kareden kalan çarpmaları sil
        vuruslar.Clear();
        // Tüm katmanları kabul eden filtre
        ContactFilter2D filtre = new ContactFilter2D();
        // Filtreyi kapat, her collider gelsin
        filtre.NoFilter();
        // Noktaya değen collider'ları topla
        Physics2D.OverlapPoint(dunya, filtre, vuruslar);

        // En yüksek çizim sırasındaki obje
        ObjeSurukleme enIyi = null;
        // Karşılaştırma için en düşük başlangıç
        int enYuksekSira = int.MinValue;
        // Her çarpmayı dolaş
        for (int i = 0; i < vuruslar.Count; i++)
        {
            // Bu collider'da sürükleme var mı
            ObjeSurukleme aday = vuruslar[i].GetComponent<ObjeSurukleme>();
            // Yoksa atla
            if (aday == null)
            {
                // Sonraki collider
                continue;
            }

            // Çizim sırasını oku
            SpriteRenderer cizici = aday.GetComponent<SpriteRenderer>();
            // Çizici yoksa sıra 0
            int sira = cizici != null ? cizici.sortingOrder : 0;
            // Daha üstteyse bunu seç
            if (enIyi == null || sira >= enYuksekSira)
            {
                // Yeni kazanan
                enIyi = aday;
                // Onun sırasını sakla
                enYuksekSira = sira;
            }
        }

        // Bulunan objeyi döndür (yoksa null)
        return enIyi;
    }

    // Fare veya parmak konumunu dünya koordinatına çevirir
    private Vector3 GetIsaretDunyaPozisyonu()
    {
        // Varsayılan ekran noktası
        Vector2 ekran = Vector2.zero;
        // Konum okundu mu
        bool okundu = false;

        // Parmak basılıysa onun konumunu al
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            // İlk parmağın piksel konumu
            ekran = Touchscreen.current.primaryTouch.position.ReadValue();
            // Okuma tamam
            okundu = true;
        }
        else if (Mouse.current != null)
        {
            // Fare piksel konumu
            ekran = Mouse.current.position.ReadValue();
            // Okuma tamam
            okundu = true;
        }

        // Ana kamerayı al
        Camera kamera = Camera.main;
        // Kamera veya işaretçi yoksa yerinde kal
        if (kamera == null || !okundu)
        {
            // Güvenli dönüş
            return transform.position;
        }

        // Kameradan oyun düzlemine uzaklık (ortografik)
        float derinlik = Mathf.Abs(kamera.transform.position.z);
        // Ekran noktasını derinlikle birlikte hazırla
        Vector3 ekran3 = new Vector3(ekran.x, ekran.y, derinlik);
        // Dünyaya çevir
        Vector3 dunya = kamera.ScreenToWorldPoint(ekran3);
        // 2D için z'yi sıfırla
        dunya.z = 0f;
        // Dünya konumunu döndür
        return dunya;
    }
}
