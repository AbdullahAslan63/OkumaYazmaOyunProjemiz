#!/usr/bin/env python3
"""T11: ikon setini tek stile getirir (aynı dosya adı, aynı boyut).

Yapılanlar (ayrıntı: docs/gece/ikon_envanteri.md "E. T11 kararı"):
  1. Tekrar_Dene_Mavi.png (2 kopya): Tekrar_Dene_Turuncu.png'nin (referans stil: yuvarlak, geri-dön oku)
     renk tonu kaydırılarak mavi hali. Biçim/ok metaforu artık Turuncu ile aynı.
  2. volume-on.png / volume-off.png (192x192): düz siyah ince çizgi yerine, referans ikonlardaki gibi
     krem dolgu + koyu kahve dış çizgi ile SVG'den çizilir (rsvg-convert). Sarı düğme üstünde okunur.

Kullanım: tools/gece/.venv/bin/python tools/gece/ikon-uret.py [--kuru] [--onizleme DOSYA.png]
  --kuru: Assets'e yazma, yalnızca önizleme üret.
Dokunulmayanlar: kilit, yıldız, tik/çarpı, sağ ok, Turuncu (zaten aynı parlak çizgi film stilinde).
"""
import argparse
import subprocess
import sys
import tempfile
from pathlib import Path

import numpy as np
from PIL import Image

KOK = Path(__file__).resolve().parents[2]
TURUNCU = KOK / "Assets/_Art/Bolum1/UI/Tekrar_Dene_Turuncu.png"
MAVI_HEDEFLER = [
    KOK / "Assets/_Art/Bolum2/UI/Tekrar_Dene_Mavi.png",
    KOK / "Assets/Resources/UI/Tekrar_Dene_Mavi.png",
]
VOLUME_ACIK = KOK / "Assets/volume-on.png"
VOLUME_KAPALI = KOK / "Assets/volume-off.png"
ORIJINAL_YEDEK = KOK / "docs/gece/orijinaller"

KAHVE = "#6B3E1E"
KREM = "#FFF6DC"
KIRMIZI = "#E5412D"
BOYUT = 192

HUE_KAYMA = 0.5  # turuncu (~30°) -> mavi (~210°)
DOYGUNLUK_ESIGI = 0.35  # krem/beyaz (düşük doygunluk) aynı kalır


def mavi_uret(kaynak: Image.Image) -> Image.Image:
    """Turuncu ikonun tonunu maviye kaydırır; alfa, parlama (beyaz) ve krem ok korunur."""
    rgba = np.asarray(kaynak.convert("RGBA"), dtype=np.float32) / 255.0
    rgb = rgba[..., :3]
    mx = rgb.max(axis=2)
    mn = rgb.min(axis=2)
    d = mx - mn
    s = np.where(mx > 0, d / np.maximum(mx, 1e-6), 0.0)
    h = np.zeros_like(mx)
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    dd = np.maximum(d, 1e-6)
    h = np.where(mx == r, ((g - b) / dd) % 6, h)
    h = np.where(mx == g, (b - r) / dd + 2, h)
    h = np.where(mx == b, (r - g) / dd + 4, h)
    h = np.where(d == 0, 0, h) / 6.0
    agirlik = np.clip((s - DOYGUNLUK_ESIGI) / 0.15, 0.0, 1.0)  # yumuşak geçiş
    h2 = (h + HUE_KAYMA * agirlik) % 1.0
    # HSV -> RGB (vektörel)
    i = np.floor(h2 * 6).astype(int) % 6
    f = h2 * 6 - np.floor(h2 * 6)
    p = mx * (1 - s)
    q = mx * (1 - f * s)
    t = mx * (1 - (1 - f) * s)
    v = mx
    kanallar = [
        (v, t, p), (q, v, p), (p, v, t), (p, q, v), (t, p, v), (v, p, q),
    ]
    out = np.zeros_like(rgb)
    for k, (cr, cg, cb) in enumerate(kanallar):
        m = i == k
        out[..., 0] = np.where(m, cr, out[..., 0])
        out[..., 1] = np.where(m, cg, out[..., 1])
        out[..., 2] = np.where(m, cb, out[..., 2])
    res = np.concatenate([out, rgba[..., 3:4]], axis=2)
    return Image.fromarray((np.clip(res, 0, 1) * 255 + 0.5).astype(np.uint8), "RGBA")


def hoparlor(ekstra: str) -> str:
    govde = "M26,76 H58 L100,38 V154 L58,116 H26 Z"
    return f"""<svg xmlns="http://www.w3.org/2000/svg" width="{BOYUT}" height="{BOYUT}" viewBox="0 0 192 192">
  <g stroke-linejoin="round" stroke-linecap="round" fill="none">
    {ekstra}
    <path d="{govde}" fill="{KREM}" stroke="{KAHVE}" stroke-width="11"/>
  </g>
</svg>"""


def dalga(yol: str) -> str:
    return (f'<path d="{yol}" stroke="{KAHVE}" stroke-width="24"/>'
            f'<path d="{yol}" stroke="{KREM}" stroke-width="10"/>')


def cizgi_x(yol: str) -> str:
    return (f'<path d="{yol}" stroke="{KAHVE}" stroke-width="28"/>'
            f'<path d="{yol}" stroke="{KIRMIZI}" stroke-width="13"/>')


def volume_svg(acik: bool) -> str:
    if acik:
        ekstra = dalga("M124,72 C138,86 138,108 124,122") + dalga("M142,52 C168,76 168,118 142,142")
    else:
        ekstra = cizgi_x("M128,74 L170,118") + cizgi_x("M170,74 L128,118")
    return hoparlor(ekstra)


def svg_png(svg: str, hedef: Path):
    with tempfile.TemporaryDirectory() as td:
        svg_yol = Path(td) / "i.svg"
        svg_yol.write_text(svg, encoding="utf-8")
        subprocess.run(["rsvg-convert", "-w", str(BOYUT), "-h", str(BOYUT), "-o", str(hedef), str(svg_yol)],
                       check=True)


def yedekle(yol: Path):
    """Orijinal kopya yoksa (T7) docs/gece/orijinaller altına kopyalar; var olan asla ezilmez."""
    goreli = yol.relative_to(KOK / "Assets")
    hedef = ORIJINAL_YEDEK / goreli
    if not hedef.exists():
        hedef.parent.mkdir(parents=True, exist_ok=True)
        hedef.write_bytes(yol.read_bytes())


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--kuru", action="store_true", help="Assets'e yazma")
    ap.add_argument("--onizleme", help="önce/sonra kontak sayfası PNG yolu")
    a = ap.parse_args()

    turuncu = Image.open(TURUNCU).convert("RGBA")
    mavi = mavi_uret(turuncu)
    with tempfile.TemporaryDirectory() as td:
        td = Path(td)
        svg_png(volume_svg(True), td / "on.png")
        svg_png(volume_svg(False), td / "off.png")
        on = Image.open(td / "on.png").convert("RGBA")
        off = Image.open(td / "off.png").convert("RGBA")

        if a.onizleme:
            sayfa = Image.new("RGBA", (4 * 270, 270), (40, 40, 70, 255))
            sari = Image.new("RGBA", (192, 192), (255, 217, 38, 255))
            parcalar = [turuncu.resize((256, 256)), mavi.resize((256, 256))]
            for k, im in enumerate(parcalar):
                sayfa.alpha_composite(im, (k * 270 + 7, 7))
            for k, im in enumerate((on, off)):
                zemin = sari.copy()
                zemin.alpha_composite(im)
                sayfa.alpha_composite(zemin.resize((256, 256)), ((k + 2) * 270 + 7, 7))
            Path(a.onizleme).parent.mkdir(parents=True, exist_ok=True)
            sayfa.convert("RGB").save(a.onizleme)
            print("önizleme:", a.onizleme)

        if a.kuru:
            return 0

        for yol, im in [(h, mavi) for h in MAVI_HEDEFLER] + [(VOLUME_ACIK, on), (VOLUME_KAPALI, off)]:
            yedekle(yol)
            eski = Image.open(yol)
            if eski.size != im.size:
                print("HATA: boyut farkı", yol, eski.size, im.size, file=sys.stderr)
                return 1
            im.save(yol)
            print("yazıldı:", yol.relative_to(KOK), im.size)
    return 0


if __name__ == "__main__":
    sys.exit(main())
