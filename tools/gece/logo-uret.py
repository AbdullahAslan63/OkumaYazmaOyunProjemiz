#!/usr/bin/env python3
"""T10: ana menü logosunun amblemini (açık kitap + kalem + küçük ay-yıldız) SVG olarak çizer ve
rsvg-convert ile PNG'ye çevirir. Düz renk, gradyan/gölge yok.

Kullanım: python3 tools/gece/logo-uret.py [--png ÇIKTI.png] [--svg ÇIKTI.svg]
Varsayılan çıktılar:
  docs/gece/art/logo/logo_amblem.svg
  Assets/_Art/Avatar/UI/logo_amblem.png   (GorselKataloguGuncelleyici'nin taradığı klasör)

Ay-yıldız geometrisi art-install.py ile aynıdır (T8): dış daire r=1, iç daire r=0.8 merkezi sağa 0.25,
hilal SAĞA açık, yıldız (r=0.5, bir ucu yukarı) hilalin ağzında, SAĞDA. Kırmızı #E30A17.
"""
import argparse
import math
import subprocess
import sys
from pathlib import Path

KOK = Path(__file__).resolve().parents[2]
BOYUT = 512

KAHVE = "#6B3E1E"
KREM = "#FFF1B8"
MAVI = "#2E6FD8"
MAVI_KOYU = "#1F4FA3"
SAYFA = "#FFFFFF"
CIZGI = "#9DB4D8"
KIRMIZI = "#E30A17"

YILDIZ_MERKEZ = 0.95
YILDIZ_YARICAP = 0.5


def yildiz_noktalari(cx, cy, r_dis):
    r_ic = r_dis * 0.381966
    pts = []
    for k in range(10):
        r = r_dis if k % 2 == 0 else r_ic
        a = math.radians(-90 + 36 * k)  # k=0: bir ucu yukarı
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    return pts


def ay_yildiz_svg(cx, cy, birim):
    """Hilal merkezi (cx, cy), dış yarıçap = birim px. Hilal sağa açık, yıldız sağda."""
    yildiz = " ".join(
        "%.2f,%.2f" % (cx + x * birim, cy + y * birim)
        for x, y in yildiz_noktalari(YILDIZ_MERKEZ, 0.0, YILDIZ_YARICAP)
    )
    return f"""
  <mask id="hilalMaske" maskUnits="userSpaceOnUse" x="{cx - birim:.1f}" y="{cy - birim:.1f}" width="{2 * birim:.1f}" height="{2 * birim:.1f}">
    <rect x="{cx - birim:.1f}" y="{cy - birim:.1f}" width="{2 * birim:.1f}" height="{2 * birim:.1f}" fill="black"/>
    <circle cx="{cx:.1f}" cy="{cy:.1f}" r="{birim:.1f}" fill="white"/>
    <circle cx="{cx + 0.25 * birim:.1f}" cy="{cy:.1f}" r="{0.8 * birim:.1f}" fill="black"/>
  </mask>
  <g id="ayYildiz">
    <rect x="{cx - birim:.1f}" y="{cy - birim:.1f}" width="{2 * birim:.1f}" height="{2 * birim:.1f}" fill="{KIRMIZI}" mask="url(#hilalMaske)"/>
    <polygon points="{yildiz}" fill="{KIRMIZI}"/>
  </g>"""


def sayfa_grubu():
    """Sol sayfa; sağ sayfa aynalanarak çizilir."""
    cizgiler = "".join(
        f'<path d="M122,{y} C165,{y - 14} 205,{y - 10} 236,{y + 6}" fill="none" stroke="{CIZGI}" stroke-width="9" stroke-linecap="round"/>'
        for y in (262, 302, 342)
    )
    return (
        f'<path d="M256,232 C220,208 150,206 96,228 L96,398 C150,378 220,380 256,404 Z" '
        f'fill="{SAYFA}" stroke="{KAHVE}" stroke-width="10" stroke-linejoin="round"/>' + cizgiler
    )


def svg_uret():
    sol = sayfa_grubu()
    kalem = f"""
  <g transform="translate(372,352) rotate(-45)" stroke="{KAHVE}" stroke-width="7" stroke-linejoin="round">
    <polygon points="-112,0 -70,-19 -70,19" fill="#F3D2A2"/>
    <polygon points="-112,0 -96,-7 -96,7" fill="#444444"/>
    <rect x="-70" y="-19" width="140" height="38" fill="#F5B800"/>
    <rect x="-70" y="-5" width="140" height="10" fill="#D99A00" stroke="none"/>
    <rect x="70" y="-19" width="14" height="38" fill="#B8BCC4"/>
    <path d="M84,-19 L106,-19 A19,19 0 0 1 106,19 L84,19 Z" fill="#E86A8A"/>
  </g>"""
    return f"""<?xml version="1.0" encoding="UTF-8"?>
<svg xmlns="http://www.w3.org/2000/svg" width="{BOYUT}" height="{BOYUT}" viewBox="0 0 {BOYUT} {BOYUT}">
  <circle cx="256" cy="256" r="238" fill="{KREM}" stroke="{KAHVE}" stroke-width="16"/>
  <!-- kitap kapağı -->
  <path d="M256,246 C220,222 144,220 82,244 L82,424 C144,404 220,406 256,430 C292,406 368,404 430,424 L430,244 C368,220 292,222 256,246 Z"
        fill="{MAVI}" stroke="{KAHVE}" stroke-width="10" stroke-linejoin="round"/>
  <!-- sayfalar -->
  <g>{sol}</g>
  <g transform="translate(512,0) scale(-1,1)">{sol}</g>
  <line x1="256" y1="232" x2="256" y2="404" stroke="{KAHVE}" stroke-width="8" stroke-linecap="round"/>
  <path d="M96,404 C150,384 220,386 256,410 C292,386 362,384 416,404" fill="none" stroke="{MAVI_KOYU}" stroke-width="8" stroke-linecap="round"/>
  {kalem}
  {ay_yildiz_svg(236, 128, 44)}
</svg>
"""


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--svg", default=str(KOK / "docs/gece/art/logo/logo_amblem.svg"))
    ap.add_argument("--png", default=str(KOK / "Assets/_Art/Avatar/UI/logo_amblem.png"))
    args = ap.parse_args()

    svg = Path(args.svg)
    png = Path(args.png)
    svg.parent.mkdir(parents=True, exist_ok=True)
    png.parent.mkdir(parents=True, exist_ok=True)
    svg.write_text(svg_uret(), encoding="utf-8")
    sonuc = subprocess.run(
        ["rsvg-convert", "-w", str(BOYUT), "-h", str(BOYUT), "-o", str(png), str(svg)],
        capture_output=True, text=True,
    )
    if sonuc.returncode != 0:
        print("rsvg-convert hatası:", sonuc.stderr, file=sys.stderr)
        return 1
    print("TAMAM:", svg, "->", png)
    return 0


if __name__ == "__main__":
    sys.exit(main())
