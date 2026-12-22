using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Özelleştirme satırları. İlk dördü sol panel, son dördü sağ panel.</summary>
public enum Yuva { Bas, Gozluk, Boyun, Eldiven, Ust, Alt, Elbise, Ayakkabi }

/// <summary>Bir satırın ekrandaki hali.</summary>
public enum YuvaDurumu
{
    Acik,   // normal
    Soluk,  // elbise seçili: oka dokunmak elbiseyi çıkarır
    Kapali, // başörtüsü atkıyı kapatır
    Gizli   // bu karakterde satır yok
}

/// <summary>Bir karakterin giydikleri. Boş metin = o satır boş.</summary>
[Serializable]
public class Kiyafet
{
    public string bas = "", gozluk = "", boyun = "", eldiven = "";
    public string ust = "", alt = "", elbise = "", ayakkabi = "";

    // Başörtüsü takılmadan önceki pantolon; örtü çıkınca geri gelir
    public string sakliAlt = "";

    public string Al(Yuva yuva)
    {
        switch (yuva)
        {
            case Yuva.Bas: return bas;
            case Yuva.Gozluk: return gozluk;
            case Yuva.Boyun: return boyun;
            case Yuva.Eldiven: return eldiven;
            case Yuva.Ust: return ust;
            case Yuva.Alt: return alt;
            case Yuva.Elbise: return elbise;
            default: return ayakkabi;
        }
    }

    public void Koy(Yuva yuva, string parca)
    {
        switch (yuva)
        {
            case Yuva.Bas: bas = parca; break;
            case Yuva.Gozluk: gozluk = parca; break;
            case Yuva.Boyun: boyun = parca; break;
            case Yuva.Eldiven: eldiven = parca; break;
            case Yuva.Ust: ust = parca; break;
            case Yuva.Alt: alt = parca; break;
            case Yuva.Elbise: elbise = parca; break;
            default: ayakkabi = parca; break;
        }
    }

    public Kiyafet Kopya()
    {
        return (Kiyafet)MemberwiseClone();
    }

    public string Yaz()
    {
        return string.Join("|", bas, gozluk, boyun, eldiven, ust, alt, elbise, ayakkabi, sakliAlt);
    }

    /// <summary>Bozuk metinde null döner.</summary>
    public static Kiyafet Oku(string metin)
    {
        string[] p = (metin ?? "").Split('|');
        if (p.Length != 9)
            return null;
        return new Kiyafet
        {
            bas = p[0], gozluk = p[1], boyun = p[2], eldiven = p[3],
            ust = p[4], alt = p[5], elbise = p[6], ayakkabi = p[7], sakliAlt = p[8]
        };
    }
}

/// <summary>Üst üste çizilecek tek katman. kayma, 512'lik karede piksel (y yukarı).</summary>
public struct Katman
{
    public string yol;
    public float olcek;
    public Vector2 kayma;
}

/// <summary>
/// Minik Gardırop kataloğu ve giyim kuralları. Cinsiyet karakterden gelir, seçilmez.
/// Sanat: Assets/_Art/Gardirop/Resources/Gardirop/{karakter}/{yuva}/{parça}.png (512×512, hizalı).
/// </summary>
public static class Gardirop
{
    public const float KareBoyu = 512f;
    public const string Koku = "Gardirop/";
    const string Ortu = "ortusu";

    // İlk dördü eski kayıtlarla aynı sırada (Kedi, Tavşan, Kuş, Rakun)
    static readonly string[] anahtarlar = { "kedi", "tavsan", "kus", "rakun", "maymun", "aslan", "kaplan", "penguen" };
    static readonly bool[] kizlar = { true, false, true, false, false, false, false, true };

    // Grafik ekibinin ilk kıyafetleri: bas|gozluk|boyun|eldiven|ust|alt|elbise|ayakkabi|sakliAlt
    static readonly string[] varsayilanlar =
    {
        "fiyonk||||hirka|etek||babet|",
        "kasket||||yelek|salvar||yemeni|",
        "ortusu||||hirka|etek|lale|babet|",
        "bere||||ceket|kot||yemeni|",
        "||||kazak|keten||spor|",
        "fes||||kaftan|keten||yemeni|",
        "||||esofman|spor_alt||spor|",
        "ponpon||turuncu||kaban|spor_alt||bot|",
    };

    static readonly string[] klasorler = { "bas", "gozluk", "boyun", "eldiven", "ust", "alt", "elbise", "ayakkabi" };

    static readonly string[][] katalog =
    {
        new[] { "kasket", "bere", "ponpon", "kep", "fiyonk", Ortu, "fes" },
        new[] { "yuvarlak", "kare", "turkuaz", "bal" },
        new[] { "turuncu", "yesil" },
        new[] { "bordo", "mavi", "deri", "pembe" },
        new[] { "hirka", "yelek", "ceket", "kazak", "esofman", "cepken", "kaban", "tisort", "kaftan" },
        new[] { "kot", "salvar", "etek", "spor_alt", "keten" },
        new[] { "lale", "papatya" },
        new[] { "yemeni", "spor", "bot", "babet", "yesil_spor" },
    };

    static readonly HashSet<string> yalnizKiz = new HashSet<string> { "etek", "lale", "papatya", Ortu, "fiyonk", "babet" };
    static readonly HashSet<string> yalnizErkek = new HashSet<string> { "kasket", "fes" };
    static readonly HashSet<string> ortuluAlt = new HashSet<string> { "etek", "salvar" };
    static readonly HashSet<string> sapkalar = new HashSet<string> { "kasket", "bere", "ponpon", "kep", "fes" };

    // Aslanın yelesi şapkaları küçük gösterir: alt-orta nokta (görsel koordinatı) sabit kalıp büyür
    const float AslanSapkaOlcegi = 1.25f;
    const float AslanSapkaYukari = 6f;
    static readonly Dictionary<string, Vector2> aslanSapkaNoktalari = new Dictionary<string, Vector2>
    {
        { "kasket", new Vector2(254.5f, 132f) },
        { "bere", new Vector2(256f, 130f) },
        { "ponpon", new Vector2(256f, 130f) },
        { "kep", new Vector2(256f, 135f) },
        { "fes", new Vector2(269f, 111f) },
    };

    static readonly string[] ifadeler = { "normal", "mutlu", "uzgun" };

    public static int KarakterSayisi => anahtarlar.Length;
    public static string Anahtar(int karakter) => anahtarlar[karakter];
    public static bool KizMi(int karakter) => kizlar[karakter];
    public static string Klasor(Yuva yuva) => klasorler[(int)yuva];
    public static string[] Katalog(Yuva yuva) => katalog[(int)yuva];
    public static Kiyafet Varsayilan(int karakter) => Kiyafet.Oku(varsayilanlar[karakter]);
    public static string SimgeYolu(Yuva yuva, string parca) => Koku + "Ikon/" + Klasor(yuva) + "/" + parca;

    static bool Zorunlu(Yuva yuva) => yuva == Yuva.Ust || yuva == Yuva.Alt || yuva == Yuva.Ayakkabi;

    static bool Uygun(int karakter, string parca)
    {
        return !(KizMi(karakter) ? yalnizErkek : yalnizKiz).Contains(parca);
    }

    /// <summary>Bu karakter ve bu kıyafetle satırda gezilebilen seçenekler ("" = yok).</summary>
    public static List<string> Secenekler(int karakter, Kiyafet kiyafet, Yuva yuva)
    {
        List<string> liste = new List<string>();
        if (!Zorunlu(yuva))
            liste.Add("");
        foreach (string parca in Katalog(yuva))
        {
            if (!Uygun(karakter, parca))
                continue;
            if (yuva == Yuva.Alt && kiyafet.bas == Ortu && !ortuluAlt.Contains(parca))
                continue;
            liste.Add(parca);
        }
        return liste;
    }

    public static YuvaDurumu Durum(int karakter, Kiyafet kiyafet, Yuva yuva)
    {
        if (yuva == Yuva.Elbise && !KizMi(karakter))
            return YuvaDurumu.Gizli;
        if (yuva == Yuva.Boyun && kiyafet.bas == Ortu)
            return YuvaDurumu.Kapali;
        if ((yuva == Yuva.Ust || yuva == Yuva.Alt) && kiyafet.elbise != "")
            return YuvaDurumu.Soluk;
        return YuvaDurumu.Acik;
    }

    /// <summary>Ok: yon +1 sonraki, -1 önceki.</summary>
    public static void Degistir(int karakter, Kiyafet kiyafet, Yuva yuva, int yon)
    {
        YuvaDurumu durum = Durum(karakter, kiyafet, yuva);
        if (durum == YuvaDurumu.Gizli || durum == YuvaDurumu.Kapali)
            return;
        if (durum == YuvaDurumu.Soluk)
        {
            // İlk dokunuş elbiseyi çıkarır: satırda görünen parça karakterin üstüne gelir
            kiyafet.elbise = "";
            return;
        }

        List<string> liste = Secenekler(karakter, kiyafet, yuva);
        int sira = Mathf.Max(0, liste.IndexOf(kiyafet.Al(yuva)));
        Giy(karakter, kiyafet, yuva, liste[(sira + yon + liste.Count) % liste.Count]);
    }

    /// <summary>Parçayı kurallarıyla giydirir; uygun olmayan parça yok sayılır.</summary>
    public static void Giy(int karakter, Kiyafet kiyafet, Yuva yuva, string parca)
    {
        if (!Secenekler(karakter, kiyafet, yuva).Contains(parca))
            return;

        bool ortuluydu = kiyafet.bas == Ortu;
        kiyafet.Koy(yuva, parca);

        if (yuva == Yuva.Ust || yuva == Yuva.Alt)
            kiyafet.elbise = "";
        if (yuva == Yuva.Alt)
            kiyafet.sakliAlt = "";

        if (yuva != Yuva.Bas)
            return;
        if (!ortuluydu && parca == Ortu)
        {
            OrtuyeUydur(kiyafet);
        }
        else if (ortuluydu && parca != Ortu && kiyafet.sakliAlt != "")
        {
            kiyafet.alt = kiyafet.sakliAlt;
            kiyafet.sakliAlt = "";
        }
    }

    static void OrtuyeUydur(Kiyafet kiyafet)
    {
        if (ortuluAlt.Contains(kiyafet.alt))
            return;
        kiyafet.sakliAlt = kiyafet.alt;
        kiyafet.alt = "etek";
    }

    /// <summary>Kayıttan gelen kıyafeti kurallara uydurur.</summary>
    public static void Duzelt(int karakter, Kiyafet kiyafet)
    {
        Kiyafet ilk = Varsayilan(karakter);
        foreach (Yuva yuva in (Yuva[])Enum.GetValues(typeof(Yuva)))
        {
            string parca = kiyafet.Al(yuva) ?? "";
            bool gecerli = parca != "" && Array.IndexOf(Katalog(yuva), parca) >= 0 && Uygun(karakter, parca);
            kiyafet.Koy(yuva, gecerli ? parca : Zorunlu(yuva) ? ilk.Al(yuva) : "");
        }
        if (Array.IndexOf(Katalog(Yuva.Alt), kiyafet.sakliAlt) < 0 || !Uygun(karakter, kiyafet.sakliAlt))
            kiyafet.sakliAlt = "";
        if (kiyafet.bas == Ortu)
            OrtuyeUydur(kiyafet);
    }

    /// <summary>Arkadan öne katmanlar. ifade: 0 normal, 1 mutlu, 2 üzgün.</summary>
    public static List<Katman> Katmanlar(int karakter, Kiyafet kiyafet, int ifade)
    {
        List<Katman> liste = new List<Katman>();
        string kok = Koku + Anahtar(karakter) + "/";
        bool ortulu = kiyafet.bas == Ortu;
        bool elbiseli = kiyafet.elbise != "";

        void Ekle(string klasor, string parca)
        {
            if (parca != "")
                liste.Add(new Katman { yol = kok + klasor + "/" + parca, olcek = 1f });
        }

        Ekle("govde", "temel");
        Ekle("ayakkabi", kiyafet.ayakkabi);
        if (!elbiseli)
        {
            Ekle("alt", kiyafet.alt);
            Ekle("ust", kiyafet.ust);
        }
        Ekle("elbise", kiyafet.elbise);
        Ekle("eldiven", kiyafet.eldiven);
        if (!ortulu)
            Ekle("boyun", kiyafet.boyun);
        Ekle(ortulu ? "yuz_ortulu" : "yuz", ifadeler[Mathf.Clamp(ifade, 0, 2)]);
        // Tavşan ve rakunun kulakları yüzle şapka arasına girer
        if ((karakter == 1 || karakter == 3) && sapkalar.Contains(kiyafet.bas))
            Ekle("kulak", "sapka");
        Ekle("bas", kiyafet.bas);
        if (Anahtar(karakter) == "aslan")
            AslanSapkasiniOturt(liste, kiyafet.bas);
        Ekle("gozluk", kiyafet.gozluk);
        return liste;
    }

    // Son eklenen katman şapkaysa büyütüp yerine oturtur
    static void AslanSapkasiniOturt(List<Katman> liste, string bas)
    {
        if (!aslanSapkaNoktalari.TryGetValue(bas, out Vector2 nokta))
            return;
        Katman k = liste[liste.Count - 1];
        float yariKare = KareBoyu * 0.5f;
        k.olcek = AslanSapkaOlcegi;
        k.kayma = new Vector2(
            (nokta.x - yariKare) * (1f - AslanSapkaOlcegi),
            -(nokta.y - yariKare) * (1f - AslanSapkaOlcegi) + AslanSapkaYukari);
        liste[liste.Count - 1] = k;
    }
}
