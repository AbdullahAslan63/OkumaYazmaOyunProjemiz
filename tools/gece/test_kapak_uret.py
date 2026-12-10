#!/usr/bin/env python3
"""kapak-uret.py testleri (sahte gorsellerle, gecici klasorde; gercek Assets'e dokunmaz).
Calistir: tools/gece/.venv/bin/python tools/gece/test_kapak_uret.py"""
import hashlib
import importlib.util
import tempfile
import unittest
from pathlib import Path

import numpy as np
from PIL import Image

spec = importlib.util.spec_from_file_location("kapak_uret", Path(__file__).parent / "kapak-uret.py")
ku = importlib.util.module_from_spec(spec)
spec.loader.exec_module(ku)


def sha(p):
    return hashlib.sha256(Path(p).read_bytes()).hexdigest()


def manzara(boyut=(1920, 1080), renk=(220, 150, 60)):
    return Image.new("RGB", boyut, renk)


class T(unittest.TestCase):
    def setUp(self):
        self._t = tempfile.TemporaryDirectory()
        self.kok = Path(self._t.name)
        self.ekran = self.kok / "ekran"
        self.cikti = self.kok / "rapor"
        self.orijinal = self.kok / "orijinaller"
        self.log = []
        for no, s in ku.SEVIYELER.items():
            (self.kok / s["arka"]).parent.mkdir(parents=True, exist_ok=True)
            manzara(renk=(40 * no, 150, 60)).save(self.kok / s["arka"])
            (self.kok / s["kapak"]).parent.mkdir(parents=True, exist_ok=True)
            manzara(renk=(1, 2, 3)).save(self.kok / s["kapak"])
            (self.kok / (s["kapak"] + ".meta")).write_text("meta")

    def tearDown(self):
        self._t.cleanup()

    def calistir(self, seviyeler=(1, 2), konular=None, uygula=False):
        return ku.calistir(list(seviyeler), konular or {}, uygula, kok=self.kok, ekran=self.ekran,
                           cikti=self.cikti, orijinal=self.orijinal, yazdir=self.log.append)

    def test_panel_sag_ustte_kalan_yer_kaynaktan_birebir(self):
        kapak = ku.kapak_ciz(manzara(), 1, "Sesli Harfler")
        self.assertEqual(kapak.size, (1920, 1080))
        self.assertEqual(kapak.mode, "RGB")
        a = np.array(kapak).astype(int)
        self.assertTrue((a[600:, :400] == np.array([220, 150, 60])).all(), "panel disi kaynaktan degismemeli")
        panel = a[100:200, 1300:1900]
        self.assertGreater(np.abs(panel - np.array([220, 150, 60])).sum(axis=2).mean(), 100, "panel koyu cizilmis olmali")

    def test_yazi_panel_icinde_ve_beyaz_sari_var(self):
        a = np.array(ku.kapak_ciz(manzara(), 2, "Sesli Harfler")).astype(int)
        x0, y0, x1, y1 = ku.PANEL_KUTU
        beyaz = (a[:, :, 0] > 245) & (a[:, :, 1] > 245) & (a[:, :, 2] > 245)
        sari = (a[:, :, 0] > 245) & (a[:, :, 1] > 215) & (a[:, :, 2] < 80)
        for maske in (beyaz, sari):
            ys, xs = np.nonzero(maske)
            self.assertGreater(len(xs), 500)
            self.assertGreaterEqual(xs.min(), x0 + 20)
            self.assertLessEqual(xs.max(), x1 - 20)
            self.assertLessEqual(ys.max(), y1 - 20)
        # yazi renkleri panelden okunabilir olmali (>= 4.5:1)
        self.assertGreaterEqual(ku.kontrast(ku.YAZI_BEYAZ, ku.PANEL_RENK), 4.5)
        self.assertGreaterEqual(ku.kontrast(ku.KONU_SARI, ku.PANEL_RENK), 4.5)

    def test_uzun_konu_panele_sigar(self):
        a = np.array(ku.kapak_ciz(manzara(), 1, "Cok Uzun Bir Konu Adi Burada Yaziyor Gercekten")).astype(int)
        sari = (a[:, :, 0] > 245) & (a[:, :, 1] > 215) & (a[:, :, 2] < 80)
        ys, xs = np.nonzero(sari)
        self.assertGreaterEqual(xs.min(), ku.PANEL_KUTU[0] + 20)
        self.assertLessEqual(xs.max(), ku.PANEL_KUTU[2] - 20)

    def test_seviye_no_degisince_cikti_degisir(self):
        a = np.array(ku.kapak_ciz(manzara(), 1, "x"))
        b = np.array(ku.kapak_ciz(manzara(), 2, "x"))
        self.assertFalse((a == b).all())

    def test_arka_plandan_onizleme_apply_yokken_assets_degismez(self):
        once = {n: sha(self.kok / s["kapak"]) for n, s in ku.SEVIYELER.items()}
        self.assertEqual(self.calistir(), 0, "\n".join(self.log))
        for n, s in ku.SEVIYELER.items():
            self.assertEqual(sha(self.kok / s["kapak"]), once[n])
            self.assertTrue((self.cikti / f"seviye{n}_kapak.png").exists())
        self.assertIn("arka plan", "\n".join(self.log))

    def test_ekran_goruntusu_arka_plandan_once_gelir(self):
        self.ekran.mkdir()
        manzara(renk=(10, 200, 10)).save(self.ekran / "seviye1.png")
        self.calistir(seviyeler=(1,))
        a = np.array(Image.open(self.cikti / "seviye1_kapak.png"))
        self.assertEqual(tuple(a[900, 200]), (10, 200, 10))
        self.assertIn("ekran goruntusu", "\n".join(self.log))

    def test_apply_yazar_yedekler_meta_ve_boyut_korunur(self):
        hedef = self.kok / ku.SEVIYELER[2]["kapak"]
        eski = sha(hedef)
        meta = sha(str(hedef) + ".meta")
        self.assertEqual(self.calistir(seviyeler=(2,), uygula=True), 0)
        self.assertNotEqual(sha(hedef), eski)
        self.assertEqual(sha(str(hedef) + ".meta"), meta)
        with Image.open(hedef) as im:
            self.assertEqual(im.size, (1920, 1080))
        yedek = self.orijinal / "_Art" / "Leveller" / "seviye2_kapak.png"
        self.assertEqual(sha(yedek), eski)
        # ikinci apply yedegi ezmez
        self.calistir(seviyeler=(2,), uygula=True)
        self.assertEqual(sha(yedek), eski)

    def test_16_9_olmayan_kaynak_hata_ve_yazmaz(self):
        self.ekran.mkdir()
        manzara((1000, 1000)).save(self.ekran / "seviye1.png")
        hedef = self.kok / ku.SEVIYELER[1]["kapak"]
        once = sha(hedef)
        self.assertEqual(self.calistir(seviyeler=(1,), uygula=True), 1)
        self.assertIn("16:9", "\n".join(self.log))
        self.assertEqual(sha(hedef), once)

    def test_kaynak_yoksa_hata(self):
        (self.kok / ku.SEVIYELER[1]["arka"]).unlink()
        self.assertEqual(self.calistir(seviyeler=(1,)), 1)

    def test_konu_degistirilebilir(self):
        self.calistir(seviyeler=(1,), konular={1: "Harf Secme"})
        a = np.array(Image.open(self.cikti / "seviye1_kapak.png"))
        b = ku.kapak_ciz(manzara(renk=(40, 150, 60)), 1, "Sesli Harfler")
        self.assertFalse((a == np.array(b)).all())


if __name__ == "__main__":
    unittest.main()
