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

    struct Ayar
    {
        public readonly float olcek;
        public readonly Vector2 kayma;

        public Ayar(float olcek, float x, float y)
        {
            this.olcek = olcek;
            kayma = new Vector2(x, y);
        }
    }

    // Sanat tek kalıptan geldiği için başlıklar her kafaya oturmuyor. Anahtar "karakter/yuva/parça",
    // yoksa "karakter/yuva"; ölçek karenin ortasından, kayma 512'lik karede piksel (y yukarı).
    static readonly Dictionary<string, Ayar> ayarlar = new Dictionary<string, Ayar>
    {
        { "kus/gozluk", new Ayar(1f, 0f, 4f) },
        { "penguen/gozluk", new Ayar(1f, 0f, 5f) },
        { "kedi/bas/bere", new Ayar(1.07f, 0.0f, -14.5f) },
        { "kedi/bas/ponpon", new Ayar(1.07f, 0.0f, -3.5f) },
        { "kedi/bas/kep", new Ayar(1.07f, 0.0f, -13.1f) },
        { "tavsan/bas/bere", new Ayar(0.86f, 0.0f, 9.0f) },
        { "tavsan/bas/ponpon", new Ayar(0.86f, 0.0f, 13.1f) },
        { "tavsan/bas/kep", new Ayar(0.86f, 0.0f, 10.3f) },
        { "tavsan/bas/kasket", new Ayar(0.92f, 0.0f, 5.7f) },
        { "tavsan/bas/fes", new Ayar(0.90f, 1.0f, 9.7f) },
        { "kus/bas/bere", new Ayar(0.81f, 0.0f, 17.1f) },
        { "kus/bas/ponpon", new Ayar(0.81f, 0.0f, 32.1f) },
        { "kus/bas/kep", new Ayar(0.81f, 0.0f, 17.9f) },
        { "rakun/bas/bere", new Ayar(0.93f, 0.0f, 4.0f) },
        { "rakun/bas/ponpon", new Ayar(0.93f, 0.0f, 17.8f) },
        { "rakun/bas/kep", new Ayar(0.93f, 0.0f, 5.5f) },
        { "rakun/bas/kasket", new Ayar(0.96f, 0.0f, 4.0f) },
        { "rakun/bas/fes", new Ayar(0.95f, 0.5f, 5.0f) },
        { "maymun/bas/bere", new Ayar(0.86f, 0.0f, 11.7f) },
        { "maymun/bas/ponpon", new Ayar(0.86f, 0.0f, 11.7f) },
        { "maymun/bas/kep", new Ayar(0.86f, 0.0f, 13.0f) },
        { "maymun/bas/kasket", new Ayar(0.92f, 0.0f, 5.8f) },
        { "maymun/bas/fes", new Ayar(0.90f, 1.0f, 8.3f) },
        { "aslan/bas/bere", new Ayar(1.12f, 0.0f, -17.2f) },
        { "aslan/bas/ponpon", new Ayar(1.12f, 0.0f, -17.2f) },
        { "aslan/bas/kep", new Ayar(1.12f, 0.0f, -14.6f) },
        { "aslan/bas/kasket", new Ayar(1.18f, 0.0f, -22.5f) },
        { "aslan/bas/fes", new Ayar(1.00f, 0.0f, -2.0f) },
        { "kaplan/bas/bere", new Ayar(1.15f, 0.0f, -29.0f) },
        { "kaplan/bas/ponpon", new Ayar(1.15f, 0.0f, -10.1f) },
        { "kaplan/bas/kep", new Ayar(1.15f, 0.0f, -27.2f) },
        { "kaplan/bas/kasket", new Ayar(1.15f, 0.0f, -24.7f) },
        { "kaplan/bas/fes", new Ayar(1.05f, -0.5f, -9.3f) },
        { "penguen/bas/bere", new Ayar(0.87f, 0.0f, 12.5f) },
        { "penguen/bas/ponpon", new Ayar(0.87f, 0.0f, 23.4f) },
        { "penguen/bas/kep", new Ayar(0.87f, 0.0f, 12.7f) },
    };

    // Dar paçaların üstüne çekilir; şalvar ve etek botun üstüne düşer
    static readonly HashSet<string> botaGiren = new HashSet<string> { "kot", "keten", "spor_alt" };

    // Konç, paçayı yandan da örtsün diye bot tabanı (karede y) sabit kalarak büyür
    const float BotOlcegi = 1.08f;
    const float BotTabani = 499f;

    static readonly string[] ifadeler = { "normal", "mutlu", "uzgun" };

    public static int KarakterSayisi => anahtarlar.Length;
    public static string Anahtar(int karakter) => anahtarlar[karakter];
    public static bool KizMi(int karakter) => kizlar[karakter];
    public static string Klasor(Yuva yuva) => klasorler[(int)yuva];
    public static string[] Katalog(Yuva yuva) => katalog[(int)yuva];
    public static Kiyafet Varsayilan(int karakter) => Kiyafet.Oku(varsayilanlar[karakter]);
    public static string SimgeYolu(Yuva yuva, string parca) => Koku + "Ikon/" + Klasor(yuva) + "/" + parca;

    /// <summary>Oturtma ayarı olan parçalar (testler için).</summary>
    public static IEnumerable<string> AyarAnahtarlari => ayarlar.Keys;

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

        void Giydir(Yuva yuva)
        {
            string parca = kiyafet.Al(yuva);
            if (parca != "")
                liste.Add(Oturt(karakter, yuva, parca));
        }

        bool botUstte = !elbiseli && kiyafet.ayakkabi == "bot" && botaGiren.Contains(kiyafet.alt);

        Ekle("govde", "temel");
        if (!botUstte)
            Giydir(Yuva.Ayakkabi);
        if (!elbiseli)
        {
            Giydir(Yuva.Alt);
            if (botUstte)
                liste.Add(PacayiOrtenBot(karakter));
            Giydir(Yuva.Ust);
        }
        Giydir(Yuva.Elbise);
        Giydir(Yuva.Eldiven);
        if (!ortulu)
            Giydir(Yuva.Boyun);
        Ekle(ortulu ? "yuz_ortulu" : "yuz", ifadeler[Mathf.Clamp(ifade, 0, 2)]);
        // Tavşan ve rakunun kulakları yüzle şapka arasına girer
        if ((karakter == 1 || karakter == 3) && sapkalar.Contains(kiyafet.bas))
            Ekle("kulak", "sapka");
        Giydir(Yuva.Bas);
        Giydir(Yuva.Gozluk);
        return liste;
    }

    /// <summary>Parçanın katmanı, bu karaktere göre ölçek ve kaymasıyla.</summary>
    public static Katman Oturt(int karakter, Yuva yuva, string parca)
    {
        string klasor = Anahtar(karakter) + "/" + Klasor(yuva);
        string anahtar = klasor + "/" + parca;
        if (!ayarlar.TryGetValue(anahtar, out Ayar ayar) && !ayarlar.TryGetValue(klasor, out ayar))
            ayar = new Ayar(1f, 0f, 0f);
        return new Katman { yol = Koku + anahtar, olcek = ayar.olcek, kayma = ayar.kayma };
    }

    static Katman PacayiOrtenBot(int karakter)
    {
        Katman k = Oturt(karakter, Yuva.Ayakkabi, "bot");
        k.olcek = BotOlcegi;
        k.kayma = new Vector2(0f, (BotTabani - KareBoyu * 0.5f) * (BotOlcegi - 1f));
        return k;
    }
}
