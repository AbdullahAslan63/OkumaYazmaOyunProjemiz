#!/usr/bin/env python3
"""Gelen gorselleri dogrular ve (--apply ile) Assets'teki ayni adli dosyanin uzerine yazar.

Kullanim (proje kokunden):
  tools/gece/.venv/bin/python tools/gece/art-install.py                 # yalnizca dogrula + kontak sayfasi
  tools/gece/.venv/bin/python tools/gece/art-install.py --zemin beyaz   # beyaz zemini seffafa cevir (dogrula)
  tools/gece/.venv/bin/python tools/gece/art-install.py --apply         # hatasiz dosyalari Assets'e yaz
  ... --ay-yildiz kedi_normal.png:225,60,38   # dogru geometriyle ay-yildiz ekle (merkez X,Y px, genislik px)

Arka planlar (dosya/klasor adinda "arkaplan"): alfa/seffaf kose ARANMAZ, --zemin uygulanmaz; 16:9 (1920x1080 onerilir) ve
opak olmasi beklenir, orijinalin orani onemsizdir (oyun kamerayi kaplayacak sekilde olceklenir).
Kurallar: .meta'ya dokunulmaz; dosya adi orijinalle birebir ayni olmali; orijinal ilk halde
docs/gece/orijinaller/ altina kopyalanir (var olan kopya ezilmez). Kontak sayfasi: onceki | yeni.
"""
import argparse
import difflib
import math
import shutil
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFont

KOK = Path(__file__).resolve().parents[2]
ASSETS = KOK / "Assets"
GELEN = KOK / "docs" / "gece" / "art" / "gelen"
ORIJINAL = KOK / "docs" / "gece" / "orijinaller"
KONTAK = KOK / "docs" / "gece" / "RAPOR" / "karakterler.png"
FONT = ASSETS / "_Art" / "Fonts" / "Nunito-Bold.ttf"
BAYRAK_KIRMIZI = (227, 10, 23, 255)

sys.path.insert(0, str(Path(__file__).resolve().parent))
import sanat_envanteri  # noqa: E402  (yalnizca .meta okuma yardimcisi)


# ---------------------------------------------------------------- eslestirme
def hedef_bul(gelen_kok: Path, dosya: Path, assets: Path = ASSETS):
    """(hedef_yol, hata) dondurur. Eslesme: gelen'e gore goreli yol, Assets altindaki yolun sonu olmali."""
    rel = dosya.relative_to(gelen_kok).as_posix()
    adaylar = [p for p in assets.rglob(dosya.name)
               if p.is_file() and p.suffix.lower() == ".png"
               and (p.relative_to(assets).as_posix() == rel or p.relative_to(assets).as_posix().endswith("/" + rel))]
    if len(adaylar) == 1:
        return adaylar[0], None
    if len(adaylar) > 1:
        liste = ", ".join(p.relative_to(assets).as_posix() for p in adaylar)
        return None, f"birden cok eslesme ({liste}); gelen altina alt yolu koruyarak koyun"
    tum = [p.name for p in assets.rglob("*.png")]
    yakin = difflib.get_close_matches(dosya.name, tum, n=3, cutoff=0.6)
    ek = f" (benzer: {', '.join(yakin)})" if yakin else ""
    return None, f"Assets'te ayni adli dosya yok{ek}; ad orijinalle birebir ayni olmali"


# ---------------------------------------------------------------- zemin anahtarlama
ZEMIN_RENGI = {"beyaz": (255, 255, 255), "yesil": (0, 255, 0)}


def kose_seffaf(im: Image.Image) -> bool:
    if im.mode != "RGBA":
        return False
    a = im.getchannel("A")
    w, h = im.size
    return all(a.getpixel(p) == 0 for p in ((0, 0), (w - 1, 0), (0, h - 1), (w - 1, h - 1)))


def zemin_anahtarla(im: Image.Image, zemin: str, tolerans: int = 40) -> Image.Image:
    """Kenarlardan erisilebilen zemin rengini seffaf yapar (icteki beyazlar, ornegin goz akligi, korunur)."""
    rgba = im.convert("RGBA")
    a = np.array(rgba).astype(np.int32)
    anahtar = np.array(ZEMIN_RENGI[zemin], dtype=np.int32)
    uzaklik = np.sqrt(((a[:, :, :3] - anahtar) ** 2).sum(axis=2))
    benzer = uzaklik <= tolerans
    h, w = benzer.shape
    maske = Image.new("L", (w + 2, h + 2), 255)  # 1 px cerceve: kenar boyunca baglanti saglar
    maske.paste(Image.fromarray(np.where(benzer, 255, 0).astype(np.uint8)), (1, 1))
    ImageDraw.floodfill(maske, (0, 0), 128)
    dis = np.array(maske)[1:-1, 1:-1] == 128
    # bir piksellik yumusak kenar: dis bolgeye bitisik ama anahtar renge uzak olmayan pikseller
    genis = dis.copy()
    genis[1:, :] |= dis[:-1, :]
    genis[:-1, :] |= dis[1:, :]
    genis[:, 1:] |= dis[:, :-1]
    genis[:, :-1] |= dis[:, 1:]
    halka = genis & ~dis
    alfa = a[:, :, 3].copy()
    alfa[dis] = 0
    alfa[halka] = np.minimum(alfa[halka], np.clip(uzaklik[halka] / (tolerans * 3.0) * 255.0, 0, 255).astype(np.int32))
    a[:, :, 3] = alfa
    return Image.fromarray(a.astype(np.uint8))


# ---------------------------------------------------------------- ay-yildiz
_YILDIZ_MERKEZ = 0.95
_YILDIZ_YARICAP = 0.5


def _yildiz_noktalari(cx, cy, r_dis):
    r_ic = r_dis * 0.381966
    return [(cx + (r_dis if k % 2 == 0 else r_ic) * math.cos(math.radians(-90 + 36 * k)),
             cy + (r_dis if k % 2 == 0 else r_ic) * math.sin(math.radians(-90 + 36 * k))) for k in range(10)]


def ay_yildiz_ciz(genislik: int, renk=(255, 255, 255, 255), hilal: bool = True, yildiz: bool = True) -> Image.Image:
    """Turk bayragi geometrisi: dis daire r=1, ic daire r=0.8 merkezi saga 0.25 kaymis (hilal SAGA acik),
    yildiz (r=0.5, bir ucu yukari) hilalin agzinda, SAGDA. Seffaf RGBA dondurur; genislik = toplam motif genisligi."""
    sag = _YILDIZ_MERKEZ + _YILDIZ_YARICAP * math.sin(math.radians(72))
    birim_w = 1.0 + sag
    ss = 4
    olcek = genislik * ss / birim_w
    wpx, hpx = int(round(birim_w * olcek)), int(round(2 * olcek))
    maske = Image.new("L", (wpx, hpx), 0)
    d = ImageDraw.Draw(maske)

    def px(x, y):
        return ((x + 1.0) * olcek, (y + 1.0) * olcek)

    if hilal:
        d.ellipse([*px(-1, -1), *px(1, 1)], fill=255)
        d.ellipse([*px(0.25 - 0.8, -0.8), *px(0.25 + 0.8, 0.8)], fill=0)
    if yildiz:
        d.polygon([px(x, y) for x, y in _yildiz_noktalari(_YILDIZ_MERKEZ, 0.0, _YILDIZ_YARICAP)], fill=255)
    maske = maske.resize((max(1, wpx // ss), max(1, hpx // ss)), Image.LANCZOS)
    cikti = Image.new("RGBA", maske.size, tuple(renk[:3]) + (0,))
    cikti.putalpha(maske.point(lambda v: int(v * renk[3] / 255)))
    return cikti


def ay_yildiz_yerlestir(im: Image.Image, merkez, genislik: int, renk=(255, 255, 255, 255)) -> Image.Image:
    """Motifi (merkez X,Y; sol-ust orijinli piksel) goruntunun uzerine yerlestirir, yeni RGBA dondurur."""
    hedef = im.convert("RGBA").copy()
    motif = ay_yildiz_ciz(genislik, renk)
    sol = int(round(merkez[0] - motif.width / 2))
    ust = int(round(merkez[1] - motif.height / 2))
    katman = Image.new("RGBA", hedef.size, (0, 0, 0, 0))
    katman.paste(motif, (sol, ust))
    # Motif yalnizca karakterin opak pikselleri uzerine cizilir (seffaf zemine tasmaz)
    alfa_hedef = hedef.getchannel("A")
    katman.putalpha(Image.fromarray(np.minimum(np.array(katman.getchannel("A")), np.array(alfa_hedef))))
    hedef.alpha_composite(katman)
    return hedef


# ---------------------------------------------------------------- inceleme
def ppu_oner(meta: dict, eski, yeni):
    if not meta.get("meta_var"):
        return None
    try:
        ppu = float(meta.get("ppu") or 100)
    except ValueError:
        ppu = 100.0
    onerilen = ppu * yeni[0] / eski[0]
    metin = (f"import ayari onerisi (elle, Unity'de): Pixels Per Unit {ppu:g} -> {onerilen:.1f} "
             f"(ekrandaki boyut ayni kalir)")
    if meta.get("spriteMode") == 2:
        metin += "; Sprite Mode Multiple: dilim dikdortgeni eski boyutta, Sprite Editor'da yeniden dilimleyin"
    if meta.get("border") and meta["border"] != "{x: 0, y: 0, z: 0, w: 0}":
        metin += f"; border {meta['border']} yeni boyuta gore guncellenmeli"
    return metin


ARKAPLAN_ORAN = 16 / 9
ARKAPLAN_BOYUT = (1920, 1080)
ARKAPLAN_MAKS_GENISLIK = 2048  # mobil bellek: bunun ustu uyari


def arkaplan_mi(hedef: Path) -> bool:
    """Hedef bir arka plan mi? Dosya veya ust klasor adinda 'arkaplan' gecer (arkaplan_*.png, Arkaplan/, dolap_arkaplan.png)."""
    return "arkaplan" in (hedef.parent.name + "/" + hedef.name).lower()


def arkaplan_incele(yeni: Image.Image, hedef: Path, oran_esik: float = 0.01):
    """Arka plan kurallari: 16:9 (oyun kamerayi kaplar), opak; alfa/seffaf kose ARANMAZ, orijinalin orani onemsiz."""
    hatalar, uyarilar = [], []
    w, h = yeni.size
    if abs((w / h) - ARKAPLAN_ORAN) / ARKAPLAN_ORAN > oran_esik:
        hatalar.append(f"arka plan 16:9 olmali (1920x1080 onerilir); gelen {w}x{h} (oran {w / h:.3f})")
    elif (w, h) != ARKAPLAN_BOYUT:
        uyarilar.append(f"onerilen boyut 1920x1080; gelen {w}x{h}" + (
            f" (mobil bellek icin {ARKAPLAN_MAKS_GENISLIK} px genislik ustu onerilmez)" if w > ARKAPLAN_MAKS_GENISLIK else ""))
    if yeni.mode == "RGBA" and yeni.getchannel("A").getextrema()[0] < 255:
        uyarilar.append("yari saydam/seffaf piksel var; arka plan opak olmali (kamera rengi gorunur)")
    with Image.open(hedef) as eski:
        eski_boyut = eski.size
    if (w, h) != eski_boyut:
        meta = sanat_envanteri.meta_oku(hedef)
        if meta.get("meta_var") and meta.get("spriteMode") == 2:
            uyarilar.append(f"DIKKAT: {hedef.name} 'Sprite Mode Multiple' ve dilim eski boyutta ({eski_boyut[0]}x{eski_boyut[1]}); "
                            "Unity'de Sprite Editor > Slice ile yeniden dilimleyin (veya Sprite Mode Single yapin), "
                            "yoksa gorselin yalnizca sol-alt parcasi gorunur")
        uyarilar.append("oyun arka plani kamerayi kaplayacak sekilde olcekler (PPU onemsiz)")
    return hatalar, uyarilar


def incele(yeni: Image.Image, hedef: Path, oran_esik: float = 0.01, oran_hata: bool = True):
    """(hatalar, uyarilar) listeleri."""
    if arkaplan_mi(hedef):
        return arkaplan_incele(yeni, hedef, oran_esik)
    hatalar, uyarilar = [], []
    with Image.open(hedef) as eski:
        eski_boyut = eski.size
    meta = sanat_envanteri.meta_oku(hedef)
    if yeni.mode != "RGBA":
        hatalar.append("alfa kanali yok; --zemin beyaz|yesil ile anahtarlayin")
    elif not kose_seffaf(yeni):
        hatalar.append("kose pikselleri seffaf degil (zemin kalmis); --zemin beyaz|yesil deneyin")
    elif yeni.getchannel("A").getextrema()[1] == 0:
        hatalar.append("goruntu tamamen seffaf")
    if yeni.size != eski_boyut:
        eo, yo = eski_boyut[0] / eski_boyut[1], yeni.size[0] / yeni.size[1]
        mesaj = f"boyut {yeni.size[0]}x{yeni.size[1]} (orijinal {eski_boyut[0]}x{eski_boyut[1]}), en-boy {yo:.3f} / {eo:.3f}"
        if abs(yo - eo) / eo > oran_esik:
            (hatalar if oran_hata else uyarilar).append("en-boy uyumsuz: " + mesaj)
        else:
            uyarilar.append("boyut farkli: " + mesaj)
        oner = ppu_oner(meta, eski_boyut, yeni.size)
        if oner:
            uyarilar.append(oner)
    return hatalar, uyarilar


# ---------------------------------------------------------------- kontak sayfasi
def _dama(boyut, kare=12):
    t = Image.new("RGB", boyut, (235, 235, 235))
    d = ImageDraw.Draw(t)
    for y in range(0, boyut[1], kare):
        for x in range(0, boyut[0], kare):
            if (x // kare + y // kare) % 2:
                d.rectangle([x, y, x + kare - 1, y + kare - 1], fill=(200, 200, 200))
    return t


def kontak_sayfasi(ciftler, cikti: Path, hucre_yuk: int = 360):
    """ciftler: [(etiket, onceki Image|None, yeni Image)]. Satir: etiket, onceki | yeni (dama zeminde)."""
    try:
        font = ImageFont.truetype(str(FONT), 18)
    except OSError:
        font = ImageFont.load_default()
    satirlar = []
    for etiket, once, yeni in ciftler:
        goz = []
        for im in (once, yeni):
            if im is None:
                goz.append(Image.new("RGBA", (hucre_yuk // 2, hucre_yuk), (0, 0, 0, 0)))
                continue
            o = hucre_yuk / im.height
            goz.append(im.convert("RGBA").resize((max(1, int(im.width * o)), hucre_yuk), Image.LANCZOS))
        satirlar.append((etiket, goz))
    if not satirlar:
        return None
    ayrac, ust = 16, 30
    genislik = max(a.width + b.width + 3 * ayrac for _, (a, b) in satirlar)
    yukseklik = len(satirlar) * (hucre_yuk + ust + ayrac) + ayrac
    sayfa = Image.new("RGB", (genislik, yukseklik), (60, 60, 70))
    d = ImageDraw.Draw(sayfa)
    y = ayrac
    for etiket, (a, b) in satirlar:
        d.text((ayrac, y), f"{etiket}   (sol: onceki, sag: yeni)", fill=(255, 255, 255), font=font)
        y += ust
        x = ayrac
        for g in (a, b):
            zemin = _dama(g.size)
            zemin.paste(g, (0, 0), g)
            sayfa.paste(zemin, (x, y))
            x += g.width + ayrac
        y += hucre_yuk + ayrac
    cikti.parent.mkdir(parents=True, exist_ok=True)
    sayfa.save(cikti)
    return cikti


# ---------------------------------------------------------------- ana akis
def _ay_yildiz_ayrisim(degerler):
    sonuc = {}
    for d in degerler or []:
        try:
            ad, kon = d.rsplit(":", 1)
            x, y, g = (int(v) for v in kon.split(","))
        except ValueError:
            raise SystemExit(f"--ay-yildiz bicimi dosya.png:X,Y,GENISLIK olmali: {d}")
        sonuc[ad] = (x, y, g)
    return sonuc


def calistir(gelen: Path, assets: Path, uygula: bool, zemin, tolerans, kontak: Path,
             ay_yildiz=None, oran_hata=True, orijinal=ORIJINAL, yazdir=print) -> int:
    ay_yildiz = ay_yildiz or {}
    dosyalar = sorted(p for p in gelen.rglob("*") if p.is_file() and p.name != ".gitkeep")
    if not dosyalar:
        yazdir(f"Gelen klasoru bos: {gelen}")
        return 0
    ciftler, hata_sayisi, yazilan = [], 0, 0
    for dosya in dosyalar:
        rel = dosya.relative_to(gelen).as_posix()
        if dosya.suffix.lower() != ".png":
            yazdir(f"[YOKSAYILDI] {rel}: PNG degil")
            continue
        hedef, hata = hedef_bul(gelen, dosya, assets)
        if hata:
            yazdir(f"[HATA] {rel}: {hata}")
            hata_sayisi += 1
            continue
        try:
            with Image.open(dosya) as g:
                g.load()
                yeni = g.convert("RGBA") if (g.mode in ("RGBA", "LA") or "transparency" in g.info) else g.convert("RGB")
        except Exception as e:  # bozuk dosya
            yazdir(f"[HATA] {rel}: acilamadi ({e})")
            hata_sayisi += 1
            continue
        notlar = []
        if zemin and not arkaplan_mi(hedef) and not kose_seffaf(yeni):
            yeni = zemin_anahtarla(yeni, zemin, tolerans)
            notlar.append(f"{zemin} zemin seffafa cevrildi")
        for ad, (x, y, gw) in ay_yildiz.items():
            if ad == rel or ad == dosya.name:
                if yeni.mode != "RGBA":
                    yeni = yeni.convert("RGBA")
                yeni = ay_yildiz_yerlestir(yeni, (x, y), gw)
                notlar.append(f"ay-yildiz yerlestirildi ({x},{y}) g={gw}")
        hatalar, uyarilar = incele(yeni, hedef, oran_hata=oran_hata)
        with Image.open(hedef) as o:
            onceki = o.convert("RGBA")
        etiket = hedef.relative_to(assets).as_posix()
        ciftler.append((etiket, onceki, yeni if yeni.mode == "RGBA" else yeni.convert("RGBA")))
        durum = "HATA" if hatalar else "TAMAM"
        yazdir(f"[{durum}] {etiket}" + (f"  ({'; '.join(notlar)})" if notlar else ""))
        for m in hatalar:
            yazdir(f"    hata: {m}")
        for m in uyarilar:
            yazdir(f"    uyari: {m}")
        if hatalar:
            hata_sayisi += 1
            continue
        if uygula:
            yedek = orijinal / hedef.relative_to(assets)
            if not yedek.exists():  # orijinal = ilk hal; var olan kopya asla ezilmez
                yedek.parent.mkdir(parents=True, exist_ok=True)
                shutil.copy2(hedef, yedek)
            yeni.save(hedef, "PNG")  # .meta'ya dokunulmaz
            yazilan += 1
            yazdir("    yazildi (.meta degismedi)")
    sayfa = kontak_sayfasi(ciftler, kontak)
    if sayfa:
        yazdir(f"Kontak sayfasi: {sayfa}")
    yazdir(f"Ozet: {len(ciftler)} incelendi, {hata_sayisi} hata, {yazilan} yazildi" + ("" if uygula else " (--apply yok: degisiklik yapilmadi)"))
    return 1 if hata_sayisi else 0


def main(argv=None) -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--gelen", type=Path, default=GELEN)
    ap.add_argument("--assets", type=Path, default=ASSETS)
    ap.add_argument("--apply", action="store_true", help="hatasiz dosyalari Assets'e yaz")
    ap.add_argument("--zemin", choices=sorted(ZEMIN_RENGI), help="seffaf olmayan gorselde bu zemin rengini anahtarla")
    ap.add_argument("--tolerans", type=int, default=40)
    ap.add_argument("--en-boy-uyar", action="store_true", help="en-boy uyumsuzlugunu hata degil uyari say")
    ap.add_argument("--ay-yildiz", action="append", metavar="DOSYA:X,Y,GENISLIK")
    ap.add_argument("--kontak", type=Path, default=KONTAK)
    a = ap.parse_args(argv)
    return calistir(a.gelen, a.assets, a.apply, a.zemin, a.tolerans, a.kontak,
                    _ay_yildiz_ayrisim(a.ay_yildiz), oran_hata=not a.en_boy_uyar)


if __name__ == "__main__":
    sys.exit(main())
