#!/usr/bin/env python3
"""art-install.py testleri (sahte gorsellerle, gecici klasorde; gercek Assets'e dokunmaz).
Calistir: tools/gece/.venv/bin/python tools/gece/test_art_install.py"""
import hashlib
import importlib.util
import tempfile
import unittest
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw

spec = importlib.util.spec_from_file_location("art_install", Path(__file__).parent / "art-install.py")
ai = importlib.util.module_from_spec(spec)
spec.loader.exec_module(ai)

META = "fileFormatVersion: 2\nTextureImporter:\n  spriteMode: 1\n  spritePixelsToUnits: 100\n  alignment: 0\n  spriteBorder: {x: 0, y: 0, z: 0, w: 0}\n  textureType: 8\n"


def karakter(boyut=(100, 200), seffaf=True, zemin=(255, 255, 255)):
    """Sahte karakter: kirmizi govde, icinde beyaz goz; zemin seffaf veya duz renk."""
    im = Image.new("RGBA", boyut, (0, 0, 0, 0) if seffaf else zemin + (255,))
    d = ImageDraw.Draw(im)
    w, h = boyut
    d.ellipse([w * .2, h * .2, w * .8, h * .9], fill=(200, 40, 40, 255), outline=(20, 10, 10, 255), width=3)
    d.ellipse([w * .4, h * .4, w * .6, h * .5], fill=(255, 255, 255, 255))  # ic beyaz (korunmali)
    return im


class Ortam:
    def __init__(self):
        self._t = tempfile.TemporaryDirectory()
        self.kok = Path(self._t.name)
        self.assets = self.kok / "Assets"
        self.gelen = self.kok / "gelen"
        self.orijinal = self.kok / "orijinaller"
        self.kontak = self.kok / "rapor" / "k.png"
        self.cikti = []
        (self.assets / "Avatar").mkdir(parents=True)
        self.gelen.mkdir()

    def asset(self, ad, im, alt="Avatar"):
        p = self.assets / alt / ad
        p.parent.mkdir(parents=True, exist_ok=True)
        im.save(p)
        Path(str(p) + ".meta").write_text(META)
        return p

    def calistir(self, **kw):
        kw.setdefault("uygula", False)
        kw.setdefault("zemin", None)
        kw.setdefault("tolerans", 40)
        return ai.calistir(self.gelen, self.assets, kontak=self.kontak, orijinal=self.orijinal,
                           yazdir=self.cikti.append, **kw)

    def metin(self):
        return "\n".join(self.cikti)


def sha(p):
    return hashlib.sha256(Path(p).read_bytes()).hexdigest()


class T(unittest.TestCase):
    def setUp(self):
        self.o = Ortam()

    def tearDown(self):
        self.o._t.cleanup()

    def test_gecerli_dosya_dogrulanir_ve_apply_yazar(self):
        hedef = self.o.asset("a.png", karakter())
        meta_once = sha(str(hedef) + ".meta")
        eski = sha(hedef)
        yeni = karakter()
        ImageDraw.Draw(yeni).rectangle([45, 120, 55, 130], fill=(0, 0, 255, 255))
        yeni.save(self.o.gelen / "a.png")
        self.assertEqual(self.o.calistir(), 0)
        self.assertEqual(sha(hedef), eski, "apply yokken Assets degismemeli")
        self.assertEqual(self.o.calistir(uygula=True), 0)
        self.assertNotEqual(sha(hedef), eski)
        self.assertEqual(sha(str(hedef) + ".meta"), meta_once, ".meta degismemeli")
        self.assertEqual(Image.open(hedef).getpixel((50, 125)), (0, 0, 255, 255))
        self.assertTrue((self.o.orijinal / "Avatar" / "a.png").exists(), "orijinal yedegi alinmali")
        self.assertTrue(self.o.kontak.exists())

    def test_orijinal_yedek_ezilmez(self):
        hedef = self.o.asset("a.png", karakter())
        yedek = self.o.orijinal / "Avatar" / "a.png"
        yedek.parent.mkdir(parents=True)
        Image.new("RGBA", (5, 5), (1, 2, 3, 255)).save(yedek)
        once = sha(yedek)
        karakter().save(self.o.gelen / "a.png")
        self.o.calistir(uygula=True)
        self.assertEqual(sha(yedek), once)
        self.assertTrue(hedef.exists())

    def test_alfa_yok_hata_ve_apply_yazmaz(self):
        hedef = self.o.asset("a.png", karakter())
        once = sha(hedef)
        karakter(seffaf=False).convert("RGB").save(self.o.gelen / "a.png")
        self.assertEqual(self.o.calistir(uygula=True), 1)
        self.assertIn("alfa kanali yok", self.o.metin())
        self.assertEqual(sha(hedef), once)

    def test_opak_zemin_kose_hatasi(self):
        self.o.asset("a.png", karakter())
        karakter(seffaf=False).save(self.o.gelen / "a.png")  # RGBA ama zemin opak
        self.assertEqual(self.o.calistir(), 1)
        self.assertIn("kose pikselleri seffaf degil", self.o.metin())

    def test_beyaz_zemin_anahtarlama_ic_beyazi_korur(self):
        hedef = self.o.asset("a.png", karakter())
        karakter(seffaf=False).convert("RGB").save(self.o.gelen / "a.png")
        self.assertEqual(self.o.calistir(uygula=True, zemin="beyaz"), 0, self.o.metin())
        sonuc = Image.open(hedef).convert("RGBA")
        self.assertEqual(sonuc.getpixel((0, 0))[3], 0)
        self.assertEqual(sonuc.getpixel((99, 199))[3], 0)
        self.assertEqual(sonuc.getpixel((50, 90)), (255, 255, 255, 255), "govde icindeki beyaz korunmali")
        self.assertEqual(sonuc.getpixel((50, 150))[3], 255)

    def test_yesil_zemin_anahtarlama(self):
        hedef = self.o.asset("a.png", karakter())
        karakter(seffaf=False, zemin=(0, 255, 0)).convert("RGB").save(self.o.gelen / "a.png")
        self.assertEqual(self.o.calistir(uygula=True, zemin="yesil"), 0, self.o.metin())
        self.assertEqual(Image.open(hedef).convert("RGBA").getpixel((2, 2))[3], 0)

    def test_boyut_ayni_oranda_farkliysa_uyari_ve_ppu_onerisi(self):
        hedef = self.o.asset("a.png", karakter((100, 200)))
        karakter((200, 400)).save(self.o.gelen / "a.png")
        self.assertEqual(self.o.calistir(uygula=True), 0)
        self.assertIn("boyut farkli", self.o.metin())
        self.assertIn("Pixels Per Unit 100 -> 200.0", self.o.metin())
        self.assertEqual(Image.open(hedef).size, (200, 400))

    def test_en_boy_uyumsuz_hata_ya_da_uyari(self):
        hedef = self.o.asset("a.png", karakter((100, 200)))
        once = sha(hedef)
        karakter((150, 200)).save(self.o.gelen / "a.png")
        self.assertEqual(self.o.calistir(uygula=True), 1)
        self.assertIn("en-boy uyumsuz", self.o.metin())
        self.assertEqual(sha(hedef), once)
        self.assertEqual(self.o.calistir(uygula=True, oran_hata=False), 0)

    def test_ad_eslesmiyorsa_hata_benzer_onerir(self):
        self.o.asset("kedi_normal.png", karakter())
        karakter().save(self.o.gelen / "kedi_normall.png")
        self.assertEqual(self.o.calistir(uygula=True), 1)
        self.assertIn("kedi_normal.png", self.o.metin())

    def test_ayni_ad_birden_cok_yerde_alt_yol_ister(self):
        a = self.o.asset("sapka.png", karakter(), alt="Avatar/kedi")
        b = self.o.asset("sapka.png", karakter(), alt="Avatar/kus")
        karakter().save(self.o.gelen / "sapka.png")
        self.assertEqual(self.o.calistir(), 1)
        self.assertIn("birden cok eslesme", self.o.metin())
        (self.o.gelen / "sapka.png").unlink()
        (self.o.gelen / "kus").mkdir()
        karakter().save(self.o.gelen / "kus" / "sapka.png")
        self.o.cikti.clear()
        self.assertEqual(self.o.calistir(uygula=True), 0, self.o.metin())
        self.assertTrue((self.o.orijinal / "Avatar" / "kus" / "sapka.png").exists())
        self.assertFalse((self.o.orijinal / "Avatar" / "kedi" / "sapka.png").exists())

    def test_bos_gelen(self):
        self.assertEqual(self.o.calistir(), 0)

    def test_ay_yildiz_yonu_dogru(self):
        # Hilal tek basina: kutlenin agirlik merkezi dis dairenin merkezinin SOLUNDA -> acik taraf SAGDA.
        hilal = np.array(ai.ay_yildiz_ciz(400, yildiz=False).getchannel("A")).astype(float)
        ys, xs = np.nonzero(hilal > 128)
        daire_merkez_x = hilal.shape[1] * 0 + (hilal.shape[0] / 2)  # dis yaricap = yukseklik/2, sol kenar x=0
        self.assertLess(xs.mean(), daire_merkez_x)
        # Yildiz tek basina: tamamen hilalin uc noktalarinin (x=0.845) saginda agirlikta
        yildiz = np.array(ai.ay_yildiz_ciz(400, hilal=False).getchannel("A")).astype(float)
        ysy, xsy = np.nonzero(yildiz > 128)
        self.assertGreater(xsy.mean(), daire_merkez_x)
        self.assertGreater(xsy.mean(), xs.mean())
        # Birlikte: yildiz tek parca, hilalle cakismaz (hilal piksellerinde yildiz yok)
        tam = np.array(ai.ay_yildiz_ciz(400).getchannel("A"))
        h2 = np.array(ai.ay_yildiz_ciz(400, yildiz=False).getchannel("A")).astype(float)
        y2 = np.array(ai.ay_yildiz_ciz(400, hilal=False).getchannel("A")).astype(float)
        self.assertLess(((h2 > 128) & (y2 > 128)).sum(), 20)
        self.assertEqual(tam.shape, h2.shape)

    def test_ay_yildiz_genislik_ve_renk(self):
        im = ai.ay_yildiz_ciz(120, renk=ai.BAYRAK_KIRMIZI)
        self.assertEqual(im.mode, "RGBA")
        self.assertAlmostEqual(im.width, 120, delta=2)
        arr = np.array(im).reshape(-1, 4)
        px = [tuple(p) for p in arr if p[3] == 255]
        self.assertTrue(px and all(p[:3] == (227, 10, 23) for p in px))

    def test_ay_yildiz_yerlestirme_koordinat_ve_seffaf_zemin(self):
        hedef = self.o.asset("a.png", karakter((200, 400)))
        karakter((200, 400)).save(self.o.gelen / "a.png")
        # merkez (100,150) govdenin icinde; genislik 60
        self.assertEqual(self.o.calistir(uygula=True, ay_yildiz={"a.png": (100, 150, 60)}), 0, self.o.metin())
        sonuc = Image.open(hedef).convert("RGBA")
        beyaz = np.array(sonuc)[:, :, :3].sum(axis=2) >= 760
        govde_ici = np.array(sonuc.getchannel("A")) == 255
        ys, xs = np.nonzero(beyaz[100:200, 60:140] & govde_ici[100:200, 60:140])
        self.assertGreater(len(xs), 200, "motif cizilmis olmali")
        self.assertAlmostEqual(xs.mean() + 60, 100, delta=20)
        # seffaf koseler seffaf kalmali
        self.assertEqual(sonuc.getpixel((0, 0))[3], 0)
        # motifi karakterin disina (seffaf alana) koymak seffaflik eklememeli
        dis = ai.ay_yildiz_yerlestir(Image.new("RGBA", (100, 100), (0, 0, 0, 0)), (50, 50), 40)
        self.assertEqual(dis.getchannel("A").getextrema(), (0, 0))

    def test_kontak_sayfasi_uretilir(self):
        self.o.asset("a.png", karakter())
        karakter().save(self.o.gelen / "a.png")
        self.o.calistir()
        sayfa = Image.open(self.o.kontak)
        self.assertGreater(sayfa.width, 200)
        self.assertGreater(sayfa.height, 300)

    # ---- arka plan modu
    def manzara(self, boyut=(1920, 1080), alfa=False):
        im = Image.new("RGB", boyut, (200, 120, 60))
        ImageDraw.Draw(im).rectangle([0, 0, boyut[0] // 2, boyut[1] // 2], fill=(20, 90, 200))
        return im.convert("RGBA") if alfa else im

    def test_arkaplan_opak_16_9_kabul_ve_apply(self):
        hedef = self.o.asset("arkaplan_x.png", self.manzara((192, 108), alfa=True), alt="Bolum1/Arkaplan")
        meta_once = sha(str(hedef) + ".meta")
        self.manzara((1920, 1080)).save(self.o.gelen / "arkaplan_x.png")  # RGB, alfa yok: arka planda sorun degil
        self.assertEqual(self.o.calistir(uygula=True, zemin="beyaz"), 0, self.o.metin())
        self.assertEqual(Image.open(hedef).size, (1920, 1080))
        self.assertEqual(sha(str(hedef) + ".meta"), meta_once)
        self.assertNotIn("alfa kanali yok", self.o.metin())
        self.assertTrue((self.o.orijinal / "Bolum1" / "Arkaplan" / "arkaplan_x.png").exists())

    def test_arkaplan_zemin_anahtarlanmaz(self):
        hedef = self.o.asset("arkaplan_x.png", self.manzara((192, 108)), alt="Bolum1/Arkaplan")
        beyaz = Image.new("RGB", (1920, 1080), (255, 255, 255))
        beyaz.save(self.o.gelen / "arkaplan_x.png")
        self.assertEqual(self.o.calistir(uygula=True, zemin="beyaz"), 0, self.o.metin())
        self.assertEqual(Image.open(hedef).convert("RGBA").getpixel((0, 0)), (255, 255, 255, 255))

    def test_arkaplan_16_9_degilse_hata(self):
        hedef = self.o.asset("arkaplan_x.png", self.manzara((192, 108)), alt="Bolum1/Arkaplan")
        once = sha(hedef)
        self.manzara((1000, 1000)).save(self.o.gelen / "arkaplan_x.png")
        self.assertEqual(self.o.calistir(uygula=True), 1)
        self.assertIn("16:9 olmali", self.o.metin())
        self.assertEqual(sha(hedef), once)

    def test_arkaplan_orijinal_oran_farkli_olsa_da_16_9_kabul(self):
        # dolap_arkaplan.png gibi: orijinal ~1:1, yeni 16:9; ayrica Multiple dilim uyarisi
        hedef = self.o.asset("dolap_arkaplan.png", self.manzara((515, 512)), alt="Avatar/Resources")
        Path(str(hedef) + ".meta").write_text(META.replace("spriteMode: 1", "spriteMode: 2"))
        self.manzara((1920, 1080)).save(self.o.gelen / "dolap_arkaplan.png")
        self.assertEqual(self.o.calistir(uygula=True), 0, self.o.metin())
        self.assertIn("Sprite Editor", self.o.metin())
        self.assertEqual(Image.open(hedef).size, (1920, 1080))

    def test_arkaplan_boyut_ve_saydamlik_uyarisi(self):
        self.o.asset("arkaplan_x.png", self.manzara((192, 108)), alt="Bolum1/Arkaplan")
        im = self.manzara((3840, 2160), alfa=True)
        im.putpixel((5, 5), (0, 0, 0, 0))
        im.save(self.o.gelen / "arkaplan_x.png")
        self.assertEqual(self.o.calistir(), 0, self.o.metin())
        self.assertIn("onerilen boyut 1920x1080", self.o.metin())
        self.assertIn("opak olmali", self.o.metin())

    def test_karakter_dosyasi_arkaplan_sayilmaz(self):
        self.assertFalse(ai.arkaplan_mi(Path("/x/Avatar/Karakterler/kedi_normal.png")))
        self.assertTrue(ai.arkaplan_mi(Path("/x/Bolum2/Arkaplan/arkaplan_canakkale.png")))
        self.assertTrue(ai.arkaplan_mi(Path("/x/Avatar/Resources/dolap_arkaplan.png")))


if __name__ == "__main__":
    unittest.main()
