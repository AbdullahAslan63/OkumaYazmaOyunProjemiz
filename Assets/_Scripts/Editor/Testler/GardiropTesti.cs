#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

/// <summary>Minik Gardırop: katalog, giyim kuralları, katman sırası ve kayıt defteri.</summary>
public class GardiropTesti
{
    const int Kedi = 0, Tavsan = 1, Kus = 2, Rakun = 3, Maymun = 4, Aslan = 5, Kaplan = 6, Penguen = 7;

    static readonly string[] KizParcalari = { "etek", "lale", "papatya", "ortusu", "fiyonk", "babet" };
    static readonly string[] ErkekParcalari = { "kasket", "fes" };

    static IEnumerable<Yuva> Yuvalar => (Yuva[])System.Enum.GetValues(typeof(Yuva));

    static List<string> Yollar(int karakter, Kiyafet k, int ifade = 0)
    {
        return Gardirop.Katmanlar(karakter, k, ifade).Select(x => x.yol).ToList();
    }

    [Test]
    public void Karakterler_Sekiz_IlkDortEskiSiraylaAyni()
    {
        Assert.AreEqual(8, Gardirop.KarakterSayisi);
        CollectionAssert.AreEqual(
            new[] { "kedi", "tavsan", "kus", "rakun", "maymun", "aslan", "kaplan", "penguen" },
            Enumerable.Range(0, 8).Select(Gardirop.Anahtar).ToArray());
        CollectionAssert.AreEqual(new[] { Kedi, Kus, Penguen },
            Enumerable.Range(0, 8).Where(Gardirop.KizMi).ToArray());
    }

    [Test]
    public void KatalogdakiHerKatmaninVeSimgeninSpriteiVar()
    {
        var eksik = new List<string>();
        void Bak(string yol)
        {
            if (Resources.Load<Sprite>(yol) == null) eksik.Add(yol);
        }

        int parcaSayisi = 0;
        for (int c = 0; c < Gardirop.KarakterSayisi; c++)
        {
            string kok = "Gardirop/" + Gardirop.Anahtar(c) + "/";
            Bak(kok + "govde/temel");
            foreach (string ifade in new[] { "normal", "mutlu", "uzgun" })
            {
                Bak(kok + "yuz/" + ifade);
                Bak(kok + "yuz_ortulu/" + ifade);
            }
            if (c == Tavsan || c == Rakun) Bak(kok + "kulak/sapka");
            foreach (Yuva y in Yuvalar)
                foreach (string parca in Gardirop.Katalog(y))
                    Bak(kok + Gardirop.Klasor(y) + "/" + parca);
        }
        foreach (Yuva y in Yuvalar)
            foreach (string parca in Gardirop.Katalog(y))
            {
                parcaSayisi++;
                Bak(Gardirop.SimgeYolu(y, parca));
            }

        Assert.AreEqual(38, parcaSayisi);
        CollectionAssert.IsEmpty(eksik);
    }

    [Test]
    public void Varsayilanlar_KurallaraUyar()
    {
        for (int c = 0; c < Gardirop.KarakterSayisi; c++)
        {
            Kiyafet k = Gardirop.Varsayilan(c);
            string once = k.Yaz();
            Gardirop.Duzelt(c, k);
            Assert.AreEqual(once, k.Yaz(), Gardirop.Anahtar(c));
        }
    }

    [Test]
    public void OklarlaGezerken_CinsiyeteUymayanParcaHicGelmez()
    {
        var rastgele = new System.Random(1);
        Yuva[] yuvalar = Yuvalar.ToArray();
        for (int c = 0; c < Gardirop.KarakterSayisi; c++)
        {
            string[] yasak = Gardirop.KizMi(c) ? ErkekParcalari : KizParcalari;
            Kiyafet k = Gardirop.Varsayilan(c);
            for (int adim = 0; adim < 3000; adim++)
            {
                Gardirop.Degistir(c, k, yuvalar[rastgele.Next(yuvalar.Length)], rastgele.Next(2) == 0 ? 1 : -1);
                foreach (string yol in Yollar(c, k))
                    CollectionAssert.DoesNotContain(yasak, yol.Split('/').Last(), Gardirop.Anahtar(c));
                Assert.IsNotEmpty(k.ust);
                Assert.IsNotEmpty(k.alt);
                Assert.IsNotEmpty(k.ayakkabi);
                if (k.bas == "ortusu")
                    CollectionAssert.Contains(new[] { "etek", "salvar" }, k.alt, "örtülüyken pantolon yok");
            }
        }
    }

    [Test]
    public void Ortu_PantolonuEtegeCevirir_CikincaGeriGetirir()
    {
        Kiyafet k = Gardirop.Varsayilan(Penguen);
        Assert.AreEqual("spor_alt", k.alt);

        Gardirop.Giy(Penguen, k, Yuva.Bas, "ortusu");
        Assert.AreEqual("etek", k.alt);

        Gardirop.Giy(Penguen, k, Yuva.Bas, "");
        Assert.AreEqual("spor_alt", k.alt);
    }

    [Test]
    public void Ortu_AltiElleSecince_CikincaSecimKalir()
    {
        Kiyafet k = Gardirop.Varsayilan(Penguen);
        Gardirop.Giy(Penguen, k, Yuva.Bas, "ortusu");
        Gardirop.Degistir(Penguen, k, Yuva.Alt, 1); // etek/şalvar arasında
        Assert.AreEqual("salvar", k.alt);

        Gardirop.Giy(Penguen, k, Yuva.Bas, "bere");
        Assert.AreEqual("salvar", k.alt);
    }

    [Test]
    public void Ortu_AtkiyiKapatir_OrtuluYuzKullanilir()
    {
        Kiyafet k = Gardirop.Varsayilan(Penguen); // turuncu atkılı
        Gardirop.Giy(Penguen, k, Yuva.Bas, "ortusu");

        Assert.AreEqual(YuvaDurumu.Kapali, Gardirop.Durum(Penguen, k, Yuva.Boyun));
        List<string> y = Yollar(Penguen, k, 1);
        CollectionAssert.DoesNotContain(y, "Gardirop/penguen/boyun/turuncu");
        CollectionAssert.Contains(y, "Gardirop/penguen/yuz_ortulu/mutlu");
        CollectionAssert.DoesNotContain(y, "Gardirop/penguen/yuz/mutlu");
    }

    [Test]
    public void Elbise_UstVeAltiGizler_OkaDokununcaYalnizElbiseCikar()
    {
        Kiyafet k = Gardirop.Varsayilan(Kus); // laleli elbiseli
        Assert.AreEqual(YuvaDurumu.Soluk, Gardirop.Durum(Kus, k, Yuva.Ust));
        Assert.AreEqual(YuvaDurumu.Soluk, Gardirop.Durum(Kus, k, Yuva.Alt));
        Assert.IsFalse(Yollar(Kus, k).Any(y => y.Contains("/ust/") || y.Contains("/alt/")));

        string ust = k.ust;
        Gardirop.Degistir(Kus, k, Yuva.Ust, 1);
        Assert.IsEmpty(k.elbise);
        Assert.AreEqual(ust, k.ust, "ilk dokunuş satırda görüneni giydirir");
        Assert.AreEqual(YuvaDurumu.Acik, Gardirop.Durum(Kus, k, Yuva.Ust));
    }

    [Test]
    public void ErkekKarakterde_ElbiseSatiriYok()
    {
        Assert.AreEqual(YuvaDurumu.Gizli, Gardirop.Durum(Rakun, Gardirop.Varsayilan(Rakun), Yuva.Elbise));
        Assert.AreEqual(YuvaDurumu.Acik, Gardirop.Durum(Kedi, Gardirop.Varsayilan(Kedi), Yuva.Elbise));
    }

    [Test]
    public void KatmanSirasi_VeSapkaliKulak()
    {
        Kiyafet k = Gardirop.Varsayilan(Tavsan);
        Gardirop.Giy(Tavsan, k, Yuva.Gozluk, "kare");
        CollectionAssert.AreEqual(new[]
        {
            "Gardirop/tavsan/govde/temel",
            "Gardirop/tavsan/ayakkabi/yemeni",
            "Gardirop/tavsan/alt/salvar",
            "Gardirop/tavsan/ust/yelek",
            "Gardirop/tavsan/yuz/normal",
            "Gardirop/tavsan/kulak/sapka",
            "Gardirop/tavsan/bas/kasket",
            "Gardirop/tavsan/gozluk/kare",
        }, Yollar(Tavsan, k));
    }

    // PNG'nin dolu pikselleri; [x, y] ve y yukarıdan aşağı
    static bool[,] Maske(string yol)
    {
        var doku = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        doku.LoadImage(System.IO.File.ReadAllBytes("Assets/_Art/Gardirop/Resources/" + yol + ".png"));
        int n = (int)Gardirop.KareBoyu;
        Assert.AreEqual(n, doku.width, yol);
        Color32[] px = doku.GetPixels32();
        Object.DestroyImmediate(doku);
        var maske = new bool[n, n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                maske[x, y] = px[(n - 1 - y) * n + x].a > 128;
        return maske;
    }

    static bool Aralik(bool[,] maske, int y, out int sol, out int sag)
    {
        sol = -1;
        sag = -1;
        for (int x = 0; x < maske.GetLength(0); x++)
        {
            if (!maske[x, y]) continue;
            if (sol < 0) sol = x;
            sag = x;
        }
        return sol >= 0;
    }

    [Test]
    public void Bereler_KafaninKenarindanSarkmaz()
    {
        const float Pay = 12f; // kenarlık kalınlığı kadar taşma doğal
        const float Yari = Gardirop.KareBoyu * 0.5f;
        var hatalar = new List<string>();
        for (int c = 0; c < Gardirop.KarakterSayisi; c++)
        {
            bool[,] kafa = Maske("Gardirop/" + Gardirop.Anahtar(c) + "/yuz/normal");
            foreach (string sapka in new[] { "bere", "ponpon", "kep" })
            {
                Kiyafet k = Gardirop.Varsayilan(c);
                Gardirop.Giy(c, k, Yuva.Bas, sapka);
                Katman katman = Gardirop.Katmanlar(c, k, 0).First(x => x.yol.EndsWith("/bas/" + sapka));
                bool[,] maske = Maske(katman.yol);

                // Alt kenardaki en geniş satır: şeridin kafaya değdiği yer
                int alt = 511, enSol = 512, enSag = -1, satir = 0;
                while (!Aralik(maske, alt, out _, out _)) alt--;
                for (int y = alt; y > alt - 15; y--)
                {
                    Aralik(maske, y, out int s, out int g);
                    if (g - s <= enSag - enSol) continue;
                    enSol = s;
                    enSag = g;
                    satir = y;
                }

                float ekranY = Yari + (satir - Yari) * katman.olcek - katman.kayma.y;
                float sol = Yari + (enSol - Yari) * katman.olcek + katman.kayma.x;
                float sag = Yari + (enSag - Yari) * katman.olcek + katman.kayma.x;
                Assert.IsTrue(Aralik(kafa, Mathf.RoundToInt(ekranY), out int kafaSol, out int kafaSag), katman.yol);
                float tasma = Mathf.Max(kafaSol - sol, sag - kafaSag);
                if (tasma > Pay)
                    hatalar.Add(katman.yol + " " + tasma.ToString("0") + " px sarkıyor");
            }
        }
        CollectionAssert.IsEmpty(hatalar);
    }

    [Test]
    public void OturtmaAyarlari_GercekParcayaAit_VeOlculu()
    {
        for (int c = 0; c < Gardirop.KarakterSayisi; c++)
            foreach (Yuva y in Yuvalar)
                foreach (string parca in Gardirop.Katalog(y))
                {
                    Katman k = Gardirop.Oturt(c, y, parca);
                    Assert.That(k.olcek, Is.InRange(0.75f, 1.25f), k.yol);
                    Assert.That(k.kayma.magnitude, Is.LessThan(40f), k.yol);
                }

        // Yazım hatalı anahtar sessizce boşa düşmesin
        foreach (string anahtar in Gardirop.AyarAnahtarlari)
            Assert.IsTrue(anahtar.EndsWith("/gozluk")
                ? Resources.Load<Sprite>("Gardirop/" + anahtar + "/kare") != null
                : Resources.Load<Sprite>("Gardirop/" + anahtar) != null, anahtar);
    }

    [Test]
    public void Bot_PantolonunUstunde_EteginAltinda()
    {
        Kiyafet k = Gardirop.Varsayilan(Penguen); // bot + eşofman altı
        List<string> y = Yollar(Penguen, k);
        Assert.Greater(y.IndexOf("Gardirop/penguen/ayakkabi/bot"), y.IndexOf("Gardirop/penguen/alt/spor_alt"));
        Assert.Less(y.IndexOf("Gardirop/penguen/ayakkabi/bot"), y.IndexOf("Gardirop/penguen/ust/kaban"));

        Gardirop.Giy(Penguen, k, Yuva.Alt, "etek");
        y = Yollar(Penguen, k);
        Assert.Less(y.IndexOf("Gardirop/penguen/ayakkabi/bot"), y.IndexOf("Gardirop/penguen/alt/etek"));
    }

    [Test]
    public void Bot_DarPacayiOrter_TabaniKaymaz()
    {
        for (int c = 0; c < Gardirop.KarakterSayisi; c++)
            foreach (string alt in new[] { "kot", "keten", "spor_alt", "salvar" })
            {
                Kiyafet k = Gardirop.Varsayilan(c);
                k.bas = k.elbise = "";
                k.alt = alt;
                k.ayakkabi = "bot";
                List<Katman> liste = Gardirop.Katmanlar(c, k, 0);
                int bot = liste.FindIndex(x => x.yol.EndsWith("/ayakkabi/bot"));
                int pantolon = liste.FindIndex(x => x.yol.EndsWith("/alt/" + alt));
                string ad = Gardirop.Anahtar(c) + "/" + alt;
                Assert.AreEqual(alt != "salvar", bot > pantolon, ad);
                Assert.AreEqual(alt != "salvar", liste[bot].olcek > 1.05f, ad);

                // Ayak tabanı (karede y = 499) büyüyünce de yerinde kalır
                float yari = Gardirop.KareBoyu * 0.5f;
                Assert.AreEqual(499f, yari + (499f - yari) * liste[bot].olcek - liste[bot].kayma.y, 0.01f, ad);
            }
    }

    [Test]
    public void BuyukKafalilaraSapkaBuyur_GagalilaraGozlukYukselir()
    {
        // Kedi, aslan, kaplan: olduğu gibi çizilirse bere kulakların arasında küçük kalıyor
        foreach (int c in new[] { 0, 5, 6 })
            foreach (string sapka in new[] { "bere", "ponpon", "kep" })
                Assert.Greater(Gardirop.Oturt(c, Yuva.Bas, sapka).olcek, 1.05f, Gardirop.Anahtar(c) + "/" + sapka);
        // Kuş ve penguen: her gözlük göz hizasına çıkar
        foreach (int c in new[] { 2, 7 })
            foreach (string gozluk in Gardirop.Katalog(Yuva.Gozluk).Where(g => g != ""))
                Assert.That(Gardirop.Oturt(c, Yuva.Gozluk, gozluk).kayma.y, Is.InRange(3f, 6f), Gardirop.Anahtar(c) + "/" + gozluk);
    }

    [Test]
    public void ParcaSecici_ButunSeceneklereYeter()
    {
        for (int c = 0; c < Gardirop.KarakterSayisi; c++)
            foreach (Yuva y in Yuvalar)
                Assert.LessOrEqual(Gardirop.Secenekler(c, Gardirop.Varsayilan(c), y).Count, ParcaSecici.Hucre,
                    Gardirop.Anahtar(c) + "/" + y);
    }

    [Test]
    public void GuvenliAlan_CentigiIkiYanaEsitPaylastirir()
    {
        Assert.AreEqual(0f, GuvenliAlan.YanPay(new Rect(0, 0, 2400, 1080), 2400));
        Assert.AreEqual(0.05f, GuvenliAlan.YanPay(new Rect(120, 0, 2280, 1080), 2400), 0.0001f);
        Assert.AreEqual(0.05f, GuvenliAlan.YanPay(new Rect(0, 0, 2280, 1080), 2400), 0.0001f);
    }

    [Test]
    public void Defter_GidisDonus()
    {
        var d = new GardiropDefteri();
        Gardirop.Giy(Rakun, d.Guncel(Rakun), Yuva.Gozluk, "bal");
        Assert.AreEqual(0, d.Ekle(Rakun));

        var okunan = GardiropDefteri.Oku(d.Yaz());
        Assert.AreEqual("bal", okunan.Guncel(Rakun).gozluk);
        Assert.AreEqual(Rakun, okunan.Kayit(0).karakter);
        Assert.AreEqual("bal", okunan.Kayit(0).kiyafet.gozluk);
        Assert.IsNull(okunan.Kayit(1));
    }

    [Test]
    public void Defter_AyniGorunumIkiKezKaydedilmez_DoluncaEksiBir()
    {
        var d = new GardiropDefteri();
        Assert.AreEqual(0, d.Ekle(Kedi));
        Assert.AreEqual(0, d.Ekle(Kedi), "aynı görünüm aynı yeri döner");
        Assert.IsNull(d.Kayit(1));

        string[] ustler = Gardirop.Katalog(Yuva.Ust);
        for (int i = 1; i < GardiropDefteri.Yer; i++)
        {
            Gardirop.Giy(Maymun, d.Guncel(Maymun), Yuva.Ust, ustler[i]);
            Assert.AreEqual(i, d.Ekle(Maymun));
        }
        Gardirop.Giy(Maymun, d.Guncel(Maymun), Yuva.Gozluk, "kare");
        Assert.AreEqual(-1, d.Ekle(Maymun), "raf dolu: sessizce silinmez");

        d.UzerineYaz(3, Maymun);
        Assert.AreEqual("kare", d.Kayit(3).kiyafet.gozluk);
    }

    [Test]
    public void Defter_KayittanGeriYukleme_Kopyadir()
    {
        var d = new GardiropDefteri();
        d.Ekle(Kaplan);
        Gardirop.Giy(Kaplan, d.Guncel(Kaplan), Yuva.Bas, "kep");
        Assert.AreEqual(Kaplan, d.Yukle(0));
        Assert.IsEmpty(d.Guncel(Kaplan).bas);

        Gardirop.Giy(Kaplan, d.Guncel(Kaplan), Yuva.Bas, "bere");
        Assert.IsEmpty(d.Kayit(0).kiyafet.bas, "kayıt, sonradan giydirince değişmez");
        Assert.AreEqual(-1, d.Yukle(5), "boş yer");
    }

    [Test]
    public void Defter_BozukMetin_VarsayilanaDoner()
    {
        foreach (string bozuk in new[] { null, "", "???", "{\"guncel\":[\"x\"],\"kayitlar\":[\"99;a\",\"kedi\"]}" })
        {
            var d = GardiropDefteri.Oku(bozuk);
            Assert.AreEqual(Gardirop.Varsayilan(Kedi).Yaz(), d.Guncel(Kedi).Yaz(), bozuk);
            Assert.IsNull(d.Kayit(0), bozuk);
        }
    }
}
#endif
