using UnityEngine;

/// <summary>Bir bölümün (güneş/gezegen) içindeki mini oyun yuvası. seviyeNo 0 = henüz oyun yok.</summary>
public class MiniOyun
{
    public string ad;
    public int seviyeNo;
    public string kapakYol;
}

/// <summary>Seviye ekranındaki bir gök cismi = bir bölüm.</summary>
public class Bolum
{
    public string baslik;
    public string[] ogeler;
    public Color govdeRengi;
    public MiniOyun[] oyunlar;
    public bool acik;
}

/// <summary>
/// Bölüm haritası: durak 0 = güneş (Sesli Harfler), durak k = k. gezegen (Merkür = AN-ET-İL ...).
/// Mini oyunun sahnesi LevelEkraniKurucu.HedefSahne(seviyeNo) ile bulunur.
/// </summary>
public static class UzayBolumleri
{
    public static readonly Color GunesRengi = new Color(1f, 0.72f, 0.18f, 1f);

    private static Bolum[] tum;

    /// <summary>Güneş + 10 gezegen = 11 durak.</summary>
    public static Bolum[] Tum
    {
        get
        {
            if (tum == null) tum = Olustur();
            return tum;
        }
    }

    public static Bolum Al(int durak)
    {
        Bolum[] t = Tum;
        return durak >= 0 && durak < t.Length ? t[durak] : null;
    }

    private static Bolum[] Olustur()
    {
        int gezegenSayisi = LevelEkraniKurucu.GezegenRenkleri.Length;
        Bolum[] b = new Bolum[gezegenSayisi + 1];

        b[0] = new Bolum
        {
            baslik = "Sesli Harfler",
            ogeler = new[] { "A", "E", "I", "İ", "O", "Ö", "U", "Ü" },
            govdeRengi = GunesRengi,
            acik = true,
            oyunlar = new[]
            {
                new MiniOyun { ad = "Sepet", seviyeNo = 1, kapakYol = LevelEkraniKurucu.Kapak1Yol },
                new MiniOyun { ad = "Harf Seçme", seviyeNo = 2, kapakYol = LevelEkraniKurucu.Kapak2Yol },
            },
        };

        for (int i = 1; i <= gezegenSayisi; i++)
        {
            Bolum x = new Bolum
            {
                govdeRengi = LevelEkraniKurucu.GezegenRenkleri[i - 1],
                ogeler = new string[0],
                oyunlar = new MiniOyun[0],
                acik = false,
            };
            b[i] = x;
        }

        // 2. bölüm: Merkür — N, T, L harfleri; mini oyun henüz yok (tasarım hazır)
        b[1].baslik = "AN-ET-İL";
        b[1].ogeler = new[] { "N", "T", "L", "AN", "ET", "İL" };
        b[1].acik = true;
        b[1].oyunlar = new[]
        {
            new MiniOyun { ad = "Yakında", seviyeNo = 0 },
            new MiniOyun { ad = "Yakında", seviyeNo = 0 },
        };
        return b;
    }
}
