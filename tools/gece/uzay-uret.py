#!/usr/bin/env python3
"""T12: seviye seçimi uzay görsellerini (gezegenler, güneş, halka, yıldız alanı) numpy+Pillow ile üretir.

Çıktı klasörü: Assets/_Art/Leveller/Uzay/ (GorselKatalogu klasörü; Unity .meta'yı kendisi üretir).
  uzay_<ad>.png          ad = LevelEkraniKurucu.GezegenAdlari (merkur ... pluton), 320x320, şeffaf köşe
  uzay_gunes.png         384x384 (granül + kenar kararması)
  uzay_gunes_parilti.png 256x256 (yumuşak hale + ışınlar)
  uzay_halka.png         512x512 (yüzü dönük Satürn halkası; kodda eliptik ölçeklenir)
  uzay_yildiz_alani.png  1024x576 (çok hafif toz bulutu + yıldızlar, çoğu şeffaf)
Sabit tohum: her çalıştırmada aynı çıktı.

Kullanım: tools/gece/.venv/bin/python tools/gece/uzay-uret.py [--kuru] [--onizleme DOSYA.png]
  --kuru: Assets'e yazma, yalnızca önizleme (varsa) üret.
"""
import argparse
import math
import sys
from pathlib import Path

import numpy as np
from PIL import Image

KOK = Path(__file__).resolve().parents[2]
CIKTI = KOK / "Assets/_Art/Leveller/Uzay"
GEZEGEN_BOYUT = 320
ISIK = np.array([-0.50, 0.55, 0.67])
ISIK = ISIK / np.linalg.norm(ISIK)


# ---------- gürültü ----------
def gurultu(rng, h, w, oktav=4, taban=4):
    """0..1 değer gürültüsü (bilinear büyütülmüş rastgele ızgaralar toplamı)."""
    toplam = np.zeros((h, w), np.float32)
    genlik, ag = 1.0, 0.0
    for o in range(oktav):
        n = taban * 2 ** o
        kucuk = rng.random((n, n * 2), dtype=np.float32)
        img = Image.fromarray(kucuk, mode="F").resize((w, h), Image.BICUBIC)
        toplam += genlik * np.asarray(img)
        ag += genlik
        genlik *= 0.5
    toplam /= ag
    return (toplam - toplam.min()) / (toplam.max() - toplam.min() + 1e-6)


def ornekle(doku, lon, lat):
    """Boylam (-pi..pi) / enlem (-pi/2..pi/2) ile bilinear örnekleme (boylamda sarmal)."""
    h, w = doku.shape
    fx = (lon / (2 * math.pi) + 0.5) * w
    fy = (lat / math.pi + 0.5) * (h - 1)
    x0 = np.floor(fx).astype(int)
    y0 = np.clip(np.floor(fy).astype(int), 0, h - 2)
    tx, ty = fx - x0, fy - np.floor(fy)
    x0 %= w
    x1 = (x0 + 1) % w
    a = doku[y0, x0] * (1 - tx) + doku[y0, x1] * tx
    b = doku[y0 + 1, x0] * (1 - tx) + doku[y0 + 1, x1] * tx
    return a * (1 - ty) + b * ty


def hex_rgb(s):
    s = s.lstrip("#")
    return np.array([int(s[i:i + 2], 16) for i in (0, 2, 4)], np.float32) / 255.0


def karistir(a, b, t):
    return a * (1 - t[..., None]) + b * t[..., None]


# ---------- küre iskeleti ----------
class Kure:
    def __init__(self, n, tohum):
        self.n = n
        self.rng = np.random.default_rng(tohum)
        ys, xs = np.mgrid[0:n, 0:n].astype(np.float32)
        self.nx = (xs + 0.5 - n / 2) / (n / 2 - 1)
        self.ny = -((ys + 0.5 - n / 2) / (n / 2 - 1))  # yukarı +
        r2 = self.nx ** 2 + self.ny ** 2
        self.r = np.sqrt(r2)
        self.nz = np.sqrt(np.clip(1 - r2, 0, 1))
        self.lon = np.arctan2(self.nx, self.nz)
        self.lat = np.arcsin(np.clip(self.ny, -1, 1))
        self.alfa = np.clip((1 - self.r) * (n / 2 - 1) + 0.5, 0, 1)
        self.yuzey = np.stack([self.nx, self.ny, self.nz], axis=-1)

    def doku(self, oktav=4, taban=4):
        return ornekle(gurultu(self.rng, 256, 512, oktav, taban), self.lon, self.lat)

    def kraterler(self, adet, min_r, max_r, derinlik=0.30):
        """Küre üstünde kraterler: iç karartma + aydınlık kenar halkası. Döner: çarpan (0.6..1.2)."""
        carpan = np.ones((self.n, self.n), np.float32)
        for _ in range(adet):
            # kameraya bakan yarıda rastgele merkez
            for _ in range(20):
                v = self.rng.normal(size=3)
                v /= np.linalg.norm(v)
                if v[2] > -0.1:
                    break
            rad = self.rng.uniform(min_r, max_r)
            aci = np.arccos(np.clip(self.yuzey @ v, -1, 1))
            d = aci / rad
            ic = np.clip(1 - d, 0, 1) ** 0.5
            kenar = np.exp(-((d - 1.0) / 0.18) ** 2)
            carpan *= 1 - derinlik * ic * (d < 1)
            carpan += 0.22 * kenar * (1 - 0.0)
        return np.clip(carpan, 0.5, 1.3)

    def golge(self, taban=0.36):
        """Soldan-üstten ışık + kenar karartması."""
        nl = np.clip(self.yuzey @ ISIK, 0, 1)
        v = taban + (1 - taban) * nl ** 0.85
        return v * (0.88 + 0.12 * self.nz)

    def hale(self, renk, guc=0.55, us=3.0):
        """Atmosfer: kenara yakın parlak halka (ışıklı tarafta daha güçlü)."""
        nl = np.clip(self.yuzey @ ISIK, 0, 1)
        k = self.r ** us * guc * (0.4 + 0.6 * nl)
        return k[..., None] * renk

    def bitir(self, renk, hale=None):
        rgb = np.clip(renk, 0, 1)
        if hale is not None:
            rgb = np.clip(rgb + hale, 0, 1)
        a = self.alfa[..., None]
        rgba = np.concatenate([rgb * 255, a * 255], axis=-1)
        return Image.fromarray(rgba.astype(np.uint8), "RGBA")


# ---------- gezegenler ----------
def kayaç(n, tohum, ana, koyu, krater_adet, krater_r, hale=None):
    k = Kure(n, tohum)
    t = k.doku(5, 4)
    zemin = karistir(hex_rgb(koyu), hex_rgb(ana), 0.35 + 0.65 * t)
    zemin = zemin * k.kraterler(*([krater_adet] + list(krater_r)))[..., None]
    zemin = zemin * k.golge()[..., None]
    return k, zemin


def merkur(n):
    k, z = kayaç(n, 11, "#B9B2AA", "#7C746C", 26, (0.07, 0.30))
    return k.bitir(z)


def venus(n):
    k = Kure(n, 22)
    t = k.doku(4, 3)
    sar = np.sin((k.lat * 7 + t * 5.0) + k.lon * 1.2) * 0.5 + 0.5  # akıntılı bulut şeritleri
    zemin = karistir(hex_rgb("#D9A55A"), hex_rgb("#F6E3B0"), 0.25 + 0.55 * sar * (0.6 + 0.4 * t))
    zemin = zemin * k.golge(0.42)[..., None]
    return k.bitir(zemin, k.hale(hex_rgb("#FFE9B8"), 0.35))


def dunya(n):
    k = Kure(n, 33)
    kita = k.doku(5, 3)
    kara = kita > 0.54
    sinir = np.clip((kita - 0.50) / 0.08, 0, 1)
    okyanus = karistir(hex_rgb("#1F4FA8"), hex_rgb("#3F86D6"), 0.3 + 0.7 * k.doku(3, 5))
    yesil = karistir(hex_rgb("#3E8E3E"), hex_rgb("#B5A35A"), np.clip((kita - 0.54) * 4, 0, 1))
    zemin = karistir(okyanus, yesil, sinir * kara.astype(np.float32))
    kutup = np.clip((np.abs(k.ny) - 0.86) / 0.06, 0, 1)
    zemin = karistir(zemin, hex_rgb("#F4F8FF"), kutup)
    bulut = np.clip((k.doku(5, 6) - 0.55) / 0.2, 0, 1) * 0.85
    zemin = karistir(zemin, hex_rgb("#FFFFFF"), bulut)
    zemin = zemin * k.golge(0.34)[..., None]
    return k.bitir(zemin, k.hale(hex_rgb("#8CC4FF"), 0.5))


def mars(n):
    k = Kure(n, 44)
    t = k.doku(5, 3)
    zemin = karistir(hex_rgb("#A9482A"), hex_rgb("#E27A4B"), 0.25 + 0.75 * t)
    koyu = np.clip((k.doku(3, 3) - 0.62) / 0.12, 0, 1)  # koyu bölgeler
    zemin = karistir(zemin, hex_rgb("#6E2E1E"), koyu * 0.7)
    zemin = zemin * k.kraterler(14, 0.06, 0.22, 0.22)[..., None]
    kutup = np.clip((k.ny - 0.88) / 0.10, 0, 1) ** 0.8 * (0.7 + 0.3 * k.doku(3, 6))
    zemin = karistir(zemin, hex_rgb("#FBF3EA"), kutup)  # kuzey kutup başlığı
    zemin = zemin * k.golge()[..., None]
    return k.bitir(zemin, k.hale(hex_rgb("#FFB48C"), 0.18))


def ceres(n):
    k, z = kayaç(n, 55, "#9A958F", "#625D58", 22, (0.06, 0.26))
    # tek parlak tuz lekesi
    v = np.array([-0.25, 0.30, 0.92]); v /= np.linalg.norm(v)
    aci = np.arccos(np.clip(k.yuzey @ v, -1, 1))
    z = z + (np.exp(-(aci / 0.07) ** 2)[..., None] * 0.35)
    return k.bitir(z)


def bantli(n, tohum, renkler, bant_sayisi, ciddiyet, dalga, leke=None, taban=0.34, hale=None):
    """Enleme göre yatay bantlar. renkler = bant paleti (açık→koyu), dalgalı kenarlı."""
    k = Kure(n, tohum)
    t = k.doku(5, 6)
    kayma = (t - 0.5) * dalga
    x = np.sin((k.lat + kayma) * bant_sayisi * math.pi) * 0.5 + 0.5
    x = np.clip(x * ciddiyet + (1 - ciddiyet) * 0.5 + (t - 0.5) * 0.25, 0, 1)
    p = [hex_rgb(c) for c in renkler]
    seg = x * (len(p) - 1)
    i = np.clip(np.floor(seg).astype(int), 0, len(p) - 2)
    f = (seg - i)[..., None]
    pa = np.stack(p)
    zemin = pa[i] * (1 - f) + pa[i + 1] * f
    if leke is not None:
        cx, cy, rx, ry, renk = leke
        # leke küre üstünde (boylam/enlem uzayında elips)
        d = ((k.lon - cx) / rx) ** 2 + ((k.lat - cy) / ry) ** 2
        m = np.clip(1 - d, 0, 1) ** 0.6
        halka = np.exp(-((np.sqrt(d) - 1.05) / 0.12) ** 2) * 0.35
        zemin = karistir(zemin, hex_rgb(renk), m * 0.95)
        zemin = zemin * (1 - halka[..., None] * 0.5)
    zemin = zemin * k.golge(taban)[..., None]
    return k, zemin, hale


def jupiter(n):
    k, z, _ = bantli(n, 66, ["#F2E2C4", "#D9B48A", "#B5784F", "#E8CBA0", "#9C6A48"],
                     bant_sayisi=6.5, ciddiyet=1.0, dalga=0.16,
                     leke=(0.35, -0.38, 0.30, 0.17, "#C4552E"))
    return k.bitir(z)


def saturn(n):
    k, z, _ = bantli(n, 77, ["#F7EBC8", "#E6D3A0", "#D4BC86", "#EFDDB0"],
                     bant_sayisi=5, ciddiyet=0.9, dalga=0.18)
    return k.bitir(z, k.hale(hex_rgb("#FFF1C8"), 0.12))


def uranus(n):
    k, z, _ = bantli(n, 88, ["#C8F2F2", "#9EDDE0", "#B8EBEC"], bant_sayisi=3, ciddiyet=0.6, dalga=0.08)
    return k.bitir(z, k.hale(hex_rgb("#D8FFFF"), 0.4))


def neptun(n):
    k, z, _ = bantli(n, 99, ["#4F6FE6", "#3047C2", "#5B86F0", "#2A3CA8"], bant_sayisi=4, ciddiyet=0.8,
                     dalga=0.3, leke=(-0.2, -0.30, 0.22, 0.12, "#1C2A86"))
    return k.bitir(z, k.hale(hex_rgb("#9DB4FF"), 0.35))


def pluton(n):
    k = Kure(n, 111)
    t = k.doku(5, 3)
    zemin = karistir(hex_rgb("#7A5F4C"), hex_rgb("#D8C0A8"), 0.25 + 0.65 * t)
    # "kalp" biçimli açık ova: iki üst üste yumuşak leke
    for cx, cy, r in ((-0.10, 0.02, 0.20), (0.12, 0.02, 0.20)):
        d = np.sqrt((k.lon - cx) ** 2 + (k.lat - cy) ** 2) / r
        zemin = karistir(zemin, hex_rgb("#F2E6D6"), np.clip(1 - d, 0, 1) ** 0.5 * 0.85)
    zemin = zemin * k.kraterler(10, 0.05, 0.16, 0.2)[..., None]
    zemin = zemin * k.golge()[..., None]
    return k.bitir(zemin)


GEZEGENLER = [("merkur", merkur), ("venus", venus), ("dunya", dunya), ("mars", mars), ("ceres", ceres),
              ("jupiter", jupiter), ("saturn", saturn), ("uranus", uranus), ("neptun", neptun),
              ("pluton", pluton)]


# ---------- güneş, halka, yıldız alanı ----------
def gunes(n=384):
    k = Kure(n, 5)
    gran = k.doku(6, 8)
    ince = k.doku(6, 24)
    t = 0.55 * gran + 0.45 * ince
    merkez = hex_rgb("#FFF3A8")
    kenar = hex_rgb("#FF9A1F")
    mu = k.nz ** 0.6  # kenar kararması
    zemin = karistir(kenar, merkez, np.clip(mu * 0.85 + (t - 0.5) * 0.5, 0, 1))
    zemin = zemin * (0.93 + 0.12 * t[..., None])
    # 3 güneş lekesi (koyu, küçük)
    for cx, cy, rr in ((-0.35, 0.18, 0.07), (0.28, -0.22, 0.05), (0.05, 0.32, 0.04)):
        d = np.sqrt((k.lon - cx) ** 2 + (k.lat - cy) ** 2) / rr
        zemin = karistir(zemin, hex_rgb("#C2560F"), np.clip(1 - d, 0, 1) * 0.6)
    return k.bitir(zemin)


def gunes_parilti(n=256):
    ys, xs = np.mgrid[0:n, 0:n].astype(np.float32)
    dx, dy = xs + 0.5 - n / 2, ys + 0.5 - n / 2
    d = np.sqrt(dx ** 2 + dy ** 2) / (n / 2)
    aci = np.arctan2(dy, dx)
    isin = 0.5 + 0.5 * np.cos(aci * 12 + 0.3)  # 12 yumuşak ışın
    hale = np.clip(1 - d, 0, 1) ** 2.0
    isin_a = np.clip(1 - d, 0, 1) ** 1.6 * (isin ** 2) * 0.5
    a = np.clip(hale + isin_a, 0, 1)
    a = np.where(d > 1, 0, a)
    rgb = np.stack([np.full_like(a, 255), 232 - 50 * d, 150 - 80 * d], axis=-1)
    rgba = np.concatenate([rgb, (a * 255)[..., None]], axis=-1)
    return Image.fromarray(np.clip(rgba, 0, 255).astype(np.uint8), "RGBA")


def halka(n=512):
    """Yüzü dönük halka: iç boşluk, bantlar, Cassini aralığı. Renk krem/kahve, kenar yumuşak."""
    rng = np.random.default_rng(88)
    ys, xs = np.mgrid[0:n, 0:n].astype(np.float32)
    d = np.sqrt((xs + 0.5 - n / 2) ** 2 + (ys + 0.5 - n / 2) ** 2) / (n / 2)
    ic, dis = 0.60, 0.98
    u = (d - ic) / (dis - ic)  # 0..1 halka içi
    maske = np.clip((d - ic) * (n / 2), 0, 1) * np.clip((dis - d) * (n / 2), 0, 1)
    bant = 0.90 + 0.10 * np.sin(u * 38 + np.sin(u * 7) * 2.0)
    bant = bant * (0.94 + 0.06 * np.sin(u * 91))
    aralik = 1 - 0.85 * np.exp(-((u - 0.62) / 0.025) ** 2)  # Cassini aralığı
    ic_soluk = 0.55 + 0.45 * np.clip(u / 0.15, 0, 1)  # iç halka daha saydam
    a = maske * aralik * ic_soluk
    taban = np.stack([hex_rgb("#F1DDB0"), hex_rgb("#CFA977")])
    t = np.clip(u, 0, 1)[..., None]
    rgb = (taban[0] * (1 - t) + taban[1] * t) * bant[..., None]
    rgba = np.concatenate([np.clip(rgb, 0, 1) * 255, (a * 255)[..., None]], axis=-1)
    return Image.fromarray(rgba.astype(np.uint8), "RGBA")


def yildiz_alani(w=1024, h=576):
    """Çok hafif toz bulutu (alfa ≤ ~0.18) + küçük yıldızlar. Altındaki gradyan görünür kalır."""
    rng = np.random.default_rng(2024)
    toz1 = np.asarray(Image.fromarray(gurultu(rng, 72, 128, 4, 3), "F").resize((w, h), Image.BICUBIC))
    toz2 = np.asarray(Image.fromarray(gurultu(rng, 72, 128, 3, 2), "F").resize((w, h), Image.BICUBIC))
    morlar = np.clip((toz1 - 0.55) / 0.35, 0, 1)
    maviler = np.clip((toz2 - 0.58) / 0.35, 0, 1)
    rgb = np.zeros((h, w, 3), np.float32)
    rgb += morlar[..., None] * np.array([0.55, 0.30, 0.80])
    rgb += maviler[..., None] * np.array([0.20, 0.45, 0.90])
    a = np.clip(morlar * 0.16 + maviler * 0.10, 0, 0.2)
    rgb = np.where(a[..., None] > 0, rgb / np.maximum(morlar + maviler, 1e-3)[..., None], 1.0)
    rgb = np.clip(rgb, 0, 1)
    # yıldızlar
    for _ in range(420):
        sx, sy = rng.integers(0, w), rng.integers(0, h)
        parlak = rng.uniform(0.35, 1.0)
        yar = 1 if rng.random() < 0.85 else 2
        ton = np.array([1.0, 0.95, 0.82]) if rng.random() < 0.25 else (
            np.array([0.82, 0.90, 1.0]) if rng.random() < 0.4 else np.array([1.0, 1.0, 1.0]))
        for dy in range(-yar - 1, yar + 2):
            for dx in range(-yar - 1, yar + 2):
                x, y = sx + dx, sy + dy
                if 0 <= x < w and 0 <= y < h:
                    s = max(0.0, 1 - math.hypot(dx, dy) / (yar + 0.6)) * parlak
                    if s > a[y, x]:
                        a[y, x] = s
                        rgb[y, x] = ton
    rgba = np.concatenate([rgb * 255, (a * 255)[..., None]], axis=-1)
    return Image.fromarray(rgba.astype(np.uint8), "RGBA")


def tumunu_uret():
    cikti = {}
    for ad, f in GEZEGENLER:
        cikti[f"uzay_{ad}.png"] = f(GEZEGEN_BOYUT)
    cikti["uzay_gunes.png"] = gunes()
    cikti["uzay_gunes_parilti.png"] = gunes_parilti()
    cikti["uzay_halka.png"] = halka()
    cikti["uzay_yildiz_alani.png"] = yildiz_alani()
    return cikti


def kontak(cikti, yol):
    """Koyu zeminde kontak sayfası (gözle kontrol)."""
    hucre = 320
    adlar = list(cikti)
    sutun = 4
    satir = math.ceil(len(adlar) / sutun)
    sayfa = Image.new("RGBA", (sutun * hucre, satir * hucre), (10, 10, 30, 255))
    for i, ad in enumerate(adlar):
        im = cikti[ad].copy()
        im.thumbnail((hucre - 10, hucre - 10))
        sayfa.alpha_composite(im, ((i % sutun) * hucre + 5, (i // sutun) * hucre + 5))
    sayfa.convert("RGB").save(yol)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--kuru", action="store_true")
    ap.add_argument("--onizleme")
    args = ap.parse_args()
    cikti = tumunu_uret()
    if not args.kuru:
        CIKTI.mkdir(parents=True, exist_ok=True)
        for ad, im in cikti.items():
            im.save(CIKTI / ad)
            print("yazıldı:", (CIKTI / ad).relative_to(KOK), im.size)
    if args.onizleme:
        kontak(cikti, args.onizleme)
        print("önizleme:", args.onizleme)
    return 0


if __name__ == "__main__":
    sys.exit(main())
