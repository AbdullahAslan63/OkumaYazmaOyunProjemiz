using System;
using System.Text;
using UnityEngine;

/// <summary>"Karakterlerim" rafındaki bir kayıt.</summary>
public class GardiropKaydi
{
    public int karakter;
    public Kiyafet kiyafet;
}

/// <summary>
/// Her karakterin güncel kıyafeti ve 8 yerlik raf. Tek metin olarak saklanır
/// (AvatarYoneticisi PlayerPrefs'e yazar).
/// </summary>
public class GardiropDefteri
{
    public const int Yer = 8;

    readonly Kiyafet[] guncel = new Kiyafet[Gardirop.KarakterSayisi];
    readonly GardiropKaydi[] kayitlar = new GardiropKaydi[Yer];

    public GardiropDefteri()
    {
        for (int i = 0; i < guncel.Length; i++)
            guncel[i] = Gardirop.Varsayilan(i);
    }

    public Kiyafet Guncel(int karakter) => guncel[karakter];

    /// <summary>Boş yerde null.</summary>
    public GardiropKaydi Kayit(int yer) => kayitlar[yer];

    /// <summary>
    /// Karakterin güncel görünümünü rafa koyar. Aynı görünüm zaten varsa onun yerini döner.
    /// Raf doluysa -1: hiçbir şey silinmez.
    /// </summary>
    public int Ekle(int karakter)
    {
        int ayni = Bul(karakter);
        if (ayni >= 0)
            return ayni;
        for (int i = 0; i < Yer; i++)
        {
            if (kayitlar[i] == null)
            {
                UzerineYaz(i, karakter);
                return i;
            }
        }
        return -1;
    }

    /// <summary>Güncel görünüm rafta hangi yerde; yoksa -1.</summary>
    public int Bul(int karakter)
    {
        string aranan = Gorunum(karakter, guncel[karakter]);
        for (int i = 0; i < Yer; i++)
        {
            if (kayitlar[i] != null && kayitlar[i].karakter == karakter &&
                Gorunum(karakter, kayitlar[i].kiyafet) == aranan)
                return i;
        }
        return -1;
    }

    public void UzerineYaz(int yer, int karakter)
    {
        kayitlar[yer] = new GardiropKaydi { karakter = karakter, kiyafet = guncel[karakter].Kopya() };
    }

    /// <summary>Raftaki görünümü karaktere giydirir ve karakter numarasını döner; boş yerde -1.</summary>
    public int Yukle(int yer)
    {
        GardiropKaydi k = kayitlar[yer];
        if (k == null)
            return -1;
        guncel[k.karakter] = k.kiyafet.Kopya();
        return k.karakter;
    }

    // Ekranda aynı görünen iki kıyafet aynı sayılır (elbisenin altındaki üst gibi gizliler önemsiz)
    static string Gorunum(int karakter, Kiyafet k)
    {
        StringBuilder s = new StringBuilder();
        foreach (Katman katman in Gardirop.Katmanlar(karakter, k, 0))
            s.Append(katman.yol).Append(';');
        return s.ToString();
    }

    [Serializable]
    class Metin
    {
        public string[] guncel;
        public string[] kayitlar;
    }

    public string Yaz()
    {
        Metin m = new Metin { guncel = new string[guncel.Length], kayitlar = new string[Yer] };
        for (int i = 0; i < guncel.Length; i++)
            m.guncel[i] = guncel[i].Yaz();
        for (int i = 0; i < Yer; i++)
            m.kayitlar[i] = kayitlar[i] == null ? "" : kayitlar[i].karakter + ";" + kayitlar[i].kiyafet.Yaz();
        return JsonUtility.ToJson(m);
    }

    /// <summary>Boş ya da bozuk metinde varsayılan defter döner.</summary>
    public static GardiropDefteri Oku(string metin)
    {
        GardiropDefteri defter = new GardiropDefteri();
        Metin m = null;
        try
        {
            if (!string.IsNullOrEmpty(metin))
                m = JsonUtility.FromJson<Metin>(metin);
        }
        catch (ArgumentException)
        {
            Debug.Log("GardiropDefteri: kayıt okunamadı, varsayılanlar kullanılıyor.");
        }
        if (m == null)
            return defter;

        for (int i = 0; m.guncel != null && i < m.guncel.Length && i < defter.guncel.Length; i++)
        {
            Kiyafet k = Kiyafet.Oku(m.guncel[i]);
            if (k == null)
                continue;
            Gardirop.Duzelt(i, k);
            defter.guncel[i] = k;
        }

        for (int i = 0; m.kayitlar != null && i < m.kayitlar.Length && i < Yer; i++)
        {
            string[] p = (m.kayitlar[i] ?? "").Split(';');
            if (p.Length != 2 || !int.TryParse(p[0], out int karakter) ||
                karakter < 0 || karakter >= Gardirop.KarakterSayisi)
                continue;
            Kiyafet k = Kiyafet.Oku(p[1]);
            if (k == null)
                continue;
            Gardirop.Duzelt(karakter, k);
            defter.kayitlar[i] = new GardiropKaydi { karakter = karakter, kiyafet = k };
        }
        return defter;
    }
}
