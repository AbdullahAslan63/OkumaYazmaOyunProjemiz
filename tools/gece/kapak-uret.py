#!/usr/bin/env python3
"""Seviye kapaklarini sablonla uretir: gorsel (oyun ekran goruntusu ya da arka plan) + koyu mor-gri panel
("SEVIYE N" + konu adi). Arka planlar art-install.py ile gelince tek komut:

  tools/gece/.venv/bin/python tools/gece/kapak-uret.py            # onizleme: docs/gece/RAPOR/kapaklar/
  tools/gece/.venv/bin/python tools/gece/kapak-uret.py --apply    # Assets/_Art/Leveller/seviyeN_kapak.png uzerine yaz
  ... --seviye 2 --konu "2=Harf Secme"                            # tek seviye / konu adi degistir

Kaynak gorsel (oncelik sirasiyla): docs/gece/art/ekran/seviyeN.png (oyun ekran goruntusu; ornek:
`tools/gece/unity-capture.sh SepetOyunu docs/gece/art/ekran/seviye1.png 3`), yoksa seviyenin arka plani.
Kurallar: .meta'ya dokunulmaz; ilk hal docs/gece/orijinaller/ altina (yoksa) kopyalanir; cikti 1920x1080 RGB.
"""
import argparse
import shutil
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont

KOK = Path(__file__).resolve().parents[2]
ASSETS = KOK / "Assets"
EKRAN = KOK / "docs" / "gece" / "art" / "ekran"
RAPOR = KOK / "docs" / "gece" / "RAPOR" / "kapaklar"
ORIJINAL = KOK / "docs" / "gece" / "orijinaller"
FONT_KALIN = ASSETS / "_Art" / "Fonts" / "Nunito-ExtraBold.ttf"
FONT_ORTA = ASSETS / "_Art" / "Fonts" / "Nunito-Bold.ttf"

BOYUT = (1920, 1080)
# Sablon (1920x1080 uzerinde): sag ust kose paneli; sol-alt kose yuvarlak (oyundaki seviye 1 kapagi ile ayni yerlesim)
PANEL_KUTU = (1280, 0, 1920, 300)
PANEL_YARICAP = 44
PANEL_RENK = (58, 48, 92)
PANEL_ALFA = 0.90
YAZI_BEYAZ = (255, 255, 255)
KONU_SARI = (255, 226, 40)
KONTUR_MOR = (38, 28, 70)
KONTUR_KAHVE = (74, 46, 10)

SEVIYELER = {
    1: {"arka": "Assets/_Art/Bolum1/Arkaplan/arkaplan_adiyaman.png", "kapak": "Assets/_Art/Leveller/seviye1_kapak.png",
        "konu": "Sesli Harfler"},
    2: {"arka": "Assets/_Art/Bolum2/Arkaplan/arkaplan_canakkale.png", "kapak": "Assets/_Art/Leveller/seviye2_kapak.png",
        "konu": "Sesli Harfler"},
}


def _font(yol: Path, boyut: int):
    try:
        return ImageFont.truetype(str(yol), boyut)
    except OSError:
        return ImageFont.load_default()


def _luminans(rgb):
    def k(c):
        c = c / 255.0
        return c / 12.92 if c <= 0.03928 else ((c + 0.055) / 1.055) ** 2.4
    r, g, b = (k(c) for c in rgb[:3])
    return 0.2126 * r + 0.7152 * g + 0.0722 * b


def kontrast(a, b) -> float:
    la, lb = sorted((_luminans(a), _luminans(b)), reverse=True)
    return (la + 0.05) / (lb + 0.05)


def kaynak_hazirla(im: Image.Image) -> Image.Image:
    """16:9 olmayan kaynagi reddeder; 1920x1080'e olcekler, RGB dondurur."""
    w, h = im.size
    if abs((w / h) - BOYUT[0] / BOYUT[1]) / (BOYUT[0] / BOYUT[1]) > 0.01:
        raise ValueError(f"kaynak 16:9 olmali, gelen {w}x{h}")
    rgb = im.convert("RGB")
    return rgb if rgb.size == BOYUT else rgb.resize(BOYUT, Image.LANCZOS)


def _sigdir(draw, merkez, metin, font, dolgu, kontur, kalinlik):
    draw.text(merkez, metin, font=font, fill=dolgu, anchor="mm", stroke_width=kalinlik, stroke_fill=kontur)


def _sigan_font(yol, metin, azami_genislik, baslangic):
    """Metin azami_genislik'e sigana dek punto kucultulur."""
    boyut = baslangic
    while boyut > 20:
        f = _font(yol, boyut)
        sol, _, sag, _ = f.getbbox(metin)
        if sag - sol <= azami_genislik:
            return f, boyut
        boyut -= 2
    return _font(yol, 20), 20


def kapak_ciz(kaynak: Image.Image, seviye_no: int, konu: str) -> Image.Image:
    """Kaynak (16:9) uzerine sag ust panel + "SEVIYE N" + konu cizer; 1920x1080 RGB dondurur."""
    taban = kaynak_hazirla(kaynak).convert("RGBA")
    x0, y0, x1, y1 = PANEL_KUTU
    pw, ph = x1 - x0, y1 - y0

    panel_maske = Image.new("L", (pw, ph), 0)
    ImageDraw.Draw(panel_maske).rounded_rectangle([0, -PANEL_YARICAP, pw + PANEL_YARICAP, ph],
                                                  radius=PANEL_YARICAP, fill=int(255 * PANEL_ALFA))
    katman = Image.new("RGBA", BOYUT, (0, 0, 0, 0))
    golge = Image.new("L", BOYUT, 0)
    golge.paste(panel_maske.point(lambda v: int(v * 0.35)), (x0 - 6, y0 + 8))
    katman.paste((0, 0, 0, 255), (0, 0), golge.filter(ImageFilter.GaussianBlur(10)))
    taban.alpha_composite(katman)
    panel = Image.new("RGBA", (pw, ph), PANEL_RENK + (255,))
    panel.putalpha(panel_maske)
    taban.alpha_composite(panel, (x0, y0))

    d = ImageDraw.Draw(taban)
    pad = 36
    cx = x0 + pw // 2
    baslik = f"SEVİYE {seviye_no}"
    f1, _ = _sigan_font(FONT_KALIN, baslik, pw - 2 * pad, 118)
    _sigdir(d, (cx, y0 + 105), baslik, f1, YAZI_BEYAZ, KONTUR_MOR, 5)
    f2, _ = _sigan_font(FONT_ORTA, konu, pw - 2 * pad, 68)
    _sigdir(d, (cx, y0 + 218), konu, f2, KONU_SARI, KONTUR_KAHVE, 4)
    return taban.convert("RGB")


def kaynak_sec(seviye_no: int, ekran: Path, assets_kok: Path):
    """(Image, aciklama) dondurur; once ekran goruntusu, yoksa arka plan."""
    adaylar = [(ekran / f"seviye{seviye_no}.png", "ekran goruntusu"),
               (assets_kok / SEVIYELER[seviye_no]["arka"], "arka plan")]
    for yol, ad in adaylar:
        if yol.exists():
            with Image.open(yol) as im:
                im.load()
                return im.copy(), f"{ad}: {yol}"
    raise FileNotFoundError(f"seviye {seviye_no}: ne ekran goruntusu ne arka plan bulundu")


def calistir(seviyeler, konular, uygula, kok=KOK, ekran=EKRAN, cikti=RAPOR, orijinal=ORIJINAL, yazdir=print) -> int:
    hata = 0
    for no in seviyeler:
        try:
            kaynak, aciklama = kaynak_sec(no, ekran, kok)
            kapak = kapak_ciz(kaynak, no, konular.get(no, SEVIYELER[no]["konu"]))
        except (ValueError, FileNotFoundError) as e:
            yazdir(f"[HATA] seviye {no}: {e}")
            hata += 1
            continue
        onizleme = cikti / f"seviye{no}_kapak.png"
        onizleme.parent.mkdir(parents=True, exist_ok=True)
        kapak.save(onizleme, "PNG")
        yazdir(f"[TAMAM] seviye {no}: kaynak = {aciklama}; onizleme = {onizleme}")
        if uygula:
            hedef = kok / SEVIYELER[no]["kapak"]
            yedek = orijinal / hedef.relative_to(kok / "Assets")
            if hedef.exists() and not yedek.exists():  # orijinal = ilk hal; ezilmez
                yedek.parent.mkdir(parents=True, exist_ok=True)
                shutil.copy2(hedef, yedek)
            kapak.save(hedef, "PNG")  # .meta'ya dokunulmaz (boyut ayni: 1920x1080)
            yazdir(f"    yazildi: {hedef} (.meta degismedi)")
    yazdir("Ozet: " + (f"{hata} hata" if hata else "hatasiz") + ("" if uygula else " (--apply yok: Assets degismedi)"))
    return 1 if hata else 0


def main(argv=None) -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--apply", action="store_true", help="kapaklari Assets/_Art/Leveller altina yaz")
    ap.add_argument("--seviye", type=int, action="append", choices=sorted(SEVIYELER), help="yalnizca bu seviye(ler)")
    ap.add_argument("--konu", action="append", metavar="N=METIN", help="konu adini degistir")
    a = ap.parse_args(argv)
    konular = {}
    for k in a.konu or []:
        try:
            n, m = k.split("=", 1)
            konular[int(n)] = m
        except ValueError:
            raise SystemExit(f"--konu bicimi N=METIN olmali: {k}")
    return calistir(a.seviye or sorted(SEVIYELER), konular, a.apply)


if __name__ == "__main__":
    sys.exit(main())
