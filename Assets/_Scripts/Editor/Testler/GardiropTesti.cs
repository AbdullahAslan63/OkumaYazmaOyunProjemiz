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

    [Test]
    public void AslanSapkasi_Buyutulur_DigerKatmanlarAyni()
    {
        List<Katman> aslan = Gardirop.Katmanlar(Aslan, Gardirop.Varsayilan(Aslan), 0);
        foreach (Katman x in aslan)
            Assert.AreEqual(x.yol.Contains("/bas/") ? 1.25f : 1f, x.olcek, 0.001f, x.yol);

        Katman fes = aslan.First(x => x.yol.EndsWith("/bas/fes"));
        // Alt-orta nokta (269,111) sabit kalıp 6 px yukarı çıkar: görselde y aşağı, kayma y yukarı
        Assert.AreEqual(-0.25f * (269f - 256f), fes.kayma.x, 0.01f);
        Assert.AreEqual(0.25f * (111f - 256f) + 6f, fes.kayma.y, 0.01f);

        Katman kedi = Gardirop.Katmanlar(Kedi, Gardirop.Varsayilan(Kedi), 0).First(x => x.yol.Contains("/bas/"));
        Assert.AreEqual(1f, kedi.olcek);
        Assert.AreEqual(Vector2.zero, kedi.kayma);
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
