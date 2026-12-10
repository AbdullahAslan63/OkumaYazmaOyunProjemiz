#!/usr/bin/env python3
"""Sanat envanteri (T7): Assets altindaki tum raster gorselleri tarar.

- docs/gece/sanat_envanteri.md uretir (boyut, alfa, import ayarlari: PPU, pivot, slice).
- Orijinalleri docs/gece/orijinaller/ altina ayni alt klasor yapisiyla kopyalar.
  Var olan bir kopya ASLA ezilmez (orijinal = ilk hal).
Calistirma: tools/gece/.venv/bin/python tools/gece/sanat_envanteri.py
Yalnizca okur (Assets, .meta); yalnizca docs/gece/ altina yazar.
"""
import re
import shutil
import sys
from pathlib import Path

from PIL import Image

KOK = Path(__file__).resolve().parents[2]
ASSETS = KOK / "Assets"
CIKTI_MD = KOK / "docs" / "gece" / "sanat_envanteri.md"
ORIJINAL = KOK / "docs" / "gece" / "orijinaller"
UZANTILAR = {".png", ".jpg", ".jpeg"}
TEXTURE_TURU = {0: "Default", 1: "NormalMap", 2: "GUI", 4: "Cursor", 8: "Sprite", 10: "Cookie", 11: "Lightmap"}
SPRITE_MODU = {0: "-", 1: "Single", 2: "Multiple", 3: "Polygon"}
HIZA = {0: "Center", 1: "TopLeft", 2: "Top", 3: "TopRight", 4: "Left", 5: "Right",
        6: "BottomLeft", 7: "Bottom", 8: "BottomRight", 9: "Custom"}


def meta_oku(png: Path) -> dict:
    """TextureImporter .meta dosyasindan ilgili alanlari okur (yalnizca okuma)."""
    m = Path(str(png) + ".meta")
    sonuc = {"meta_var": m.exists()}
    if not m.exists():
        return sonuc
    metin = m.read_text(encoding="utf-8", errors="replace")
    ust = metin.split("  spriteSheet:")[0]

    def al(anahtar, kaynak=ust):
        r = re.search(rf"^  {anahtar}: (.+)$", kaynak, re.M)
        return r.group(1).strip() if r else None

    sonuc["textureType"] = int(al("textureType") or 0)
    sonuc["spriteMode"] = int(al("spriteMode") or 0)
    sonuc["ppu"] = al("spritePixelsToUnits")
    sonuc["pivot"] = al("spritePivot")
    sonuc["hiza"] = int(al("alignment") or 0)
    sonuc["border"] = al("spriteBorder")
    sonuc["maxSize"] = al("maxTextureSize")
    sonuc["mip"] = al("enableMipMap")
    sonuc["filtre"] = al("filterMode")
    sonuc["srgb"] = al("sRGBTexture")
    sonuc["alphaTransp"] = al("alphaIsTransparency")
    sonuc["meshType"] = al("spriteMeshType")
    # Slice: spriteSheet.sprites altindaki girdiler
    sayfa = metin.split("  spriteSheet:")[1] if "  spriteSheet:" in metin else ""
    dilimler = []
    for blok in re.split(r"\n    - serializedVersion: 2\n", sayfa)[1:]:
        ad = re.search(r"^      name: (.+)$", blok, re.M)
        x = re.search(r"^        x: (-?[\d.]+)", blok, re.M)
        y = re.search(r"^        y: (-?[\d.]+)", blok, re.M)
        w = re.search(r"^        width: (-?[\d.]+)", blok, re.M)
        h = re.search(r"^        height: (-?[\d.]+)", blok, re.M)
        pv = re.search(r"^      pivot: (.+)$", blok, re.M)
        if ad and w and h:
            dilimler.append((ad.group(1).strip(), x.group(1), y.group(1), w.group(1), h.group(1),
                             pv.group(1).strip() if pv else "?"))
    sonuc["dilimler"] = dilimler
    return sonuc


def resim_oku(png: Path) -> dict:
    bilgi = {"bayt": png.stat().st_size}
    with Image.open(png) as im:
        bilgi["w"], bilgi["h"] = im.size
        bilgi["mod"] = im.mode
        if im.mode in ("RGBA", "LA") or "transparency" in im.info:
            a = im.convert("RGBA").getchannel("A")
            kose = [a.getpixel(p) for p in ((0, 0), (im.width - 1, 0), (0, im.height - 1), (im.width - 1, im.height - 1))]
            bilgi["alfa"] = True
            bilgi["kose_seffaf"] = all(v == 0 for v in kose)
            bilgi["bbox"] = a.point(lambda v: 255 if v > 8 else 0).getbbox()
            ekstrema = a.getextrema()
            bilgi["alfa_aralik"] = ekstrema
        else:
            bilgi["alfa"] = False
            bilgi["kose_seffaf"] = False
            bilgi["bbox"] = None
    return bilgi


def kategori(rel: Path) -> str:
    p = rel.as_posix()
    if p.startswith("_Art/Avatar/Karakterler/"):
        return "Karakter varyantları (duygu)"
    if p.startswith("_Art/Avatar/Profiller/"):
        return "Karakter profil görselleri"
    if p.startswith("_Art/Avatar/Aksesuar/"):
        return "Karakter aksesuarları"
    if "/Arkaplan/" in p:
        return "Arka planlar"
    if p.startswith("_Art/Leveller/"):
        return "Seviye kapakları ve kilit"
    if "/Balon/" in p:
        return "Balonlar"
    if "/Objeler/" in p:
        return "Harf nesneleri (Seviye 1)"
    if "/UI/" in p or p.startswith("_Art/Avatar/UI") or "/Resources/" in p:
        return "UI ve ikonlar"
    return "Diğer"


SIRA = ["Karakter varyantları (duygu)", "Karakter profil görselleri", "Karakter aksesuarları", "Arka planlar",
        "UI ve ikonlar", "Seviye kapakları ve kilit", "Balonlar", "Harf nesneleri (Seviye 1)", "Diğer"]


def oran(w, h):
    from math import gcd
    g = gcd(w, h)
    return f"{w // g}:{h // g}" if max(w, h) // g <= 40 else f"{w / h:.3f}"


def main() -> int:
    dosyalar = sorted(p for p in ASSETS.rglob("*") if p.suffix.lower() in UZANTILAR and p.is_file())
    satirlar, kopya_yeni, kopya_var = [], 0, 0
    hatalar = []
    for p in dosyalar:
        rel = p.relative_to(ASSETS)
        try:
            r = resim_oku(p)
        except Exception as e:  # bozuk/LFS isaretcisi
            hatalar.append(f"{rel}: {e}")
            continue
        m = meta_oku(p)
        satirlar.append((kategori(rel), rel, r, m))
        hedef = ORIJINAL / rel
        if hedef.exists():
            kopya_var += 1
        else:
            hedef.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(p, hedef)
            kopya_yeni += 1

    cikti = ["# Sanat envanteri", "",
             "Otomatik üretildi: `tools/gece/.venv/bin/python tools/gece/sanat_envanteri.py` (yalnızca okur; Assets'e yazmaz).",
             f"Toplam **{len(satirlar)}** raster görsel (png/jpg). Orijinal kopyalar: `docs/gece/orijinaller/<Assets'e göre yol>` "
             "(var olan kopya asla ezilmez; yeni görsel üretimi önce buradan karşılaştırılır).", ""]
    # Ozet tablo
    cikti += ["## Özet", "", "| Kategori | Dosya | Toplam boyut |", "|---|---:|---:|"]
    for k in SIRA:
        grup = [s for s in satirlar if s[0] == k]
        if grup:
            mb = sum(s[2]["bayt"] for s in grup) / 1048576
            cikti.append(f"| {k} | {len(grup)} | {mb:.1f} MB |")
    cikti.append("")
    # Anomaliler
    uyari = []
    for k, rel, r, m in satirlar:
        if not r["alfa"] and "Arkaplan" not in rel.as_posix() and "Kapak" not in rel.name.lower() and "kapak" not in rel.name:
            uyari.append(f"`{rel.as_posix()}`: alfa kanalı yok ({r['mod']})")
        elif r["alfa"] and not r["kose_seffaf"] and "Arkaplan" not in rel.as_posix():
            uyari.append(f"`{rel.as_posix()}`: alfa var ama köşe pikselleri şeffaf değil")
        if m.get("meta_var") is False:
            uyari.append(f"`{rel.as_posix()}`: .meta yok")
        elif m.get("textureType") not in (8, None) and "Arkaplan" not in rel.as_posix():
            uyari.append(f"`{rel.as_posix()}`: texture türü {TEXTURE_TURU.get(m['textureType'], m['textureType'])} (Sprite değil)")
        if m.get("spriteMode") == 2 and len(m.get("dilimler", [])) > 1:
            uyari.append(f"`{rel.as_posix()}`: {len(m['dilimler'])} dilimli sprite sheet")
        if max(r["w"], r["h"]) > 2048:
            uyari.append(f"`{rel.as_posix()}`: kenar > 2048 px, Unity maxTextureSize ({m.get('maxSize')}) ile küçültülür")
    cikti += ["## Dikkat edilecekler", ""]
    cikti += [f"- {u}" for u in uyari] or ["- Yok."]
    cikti.append("")
    if hatalar:
        cikti += ["## Okunamayan dosyalar", ""] + [f"- {h}" for h in hatalar] + [""]

    # Kategori tablolari
    cikti += ["## Ayrıntılı liste", "",
              "Sütunlar: boyut (px), en-boy, alfa (A) ve köşe şeffaflığı (K), içerik sınırı (alfa>8 kutusu), "
              "tür/mod (Sprite Single/Multiple), PPU, pivot (alignment), border, dilim sayısı, dosya boyutu.", ""]
    for k in SIRA:
        grup = [s for s in satirlar if s[0] == k]
        if not grup:
            continue
        cikti += [f"### {k} ({len(grup)})", "",
                  "| Dosya | Boyut | Oran | A/K | İçerik kutusu | Tür | PPU | Pivot | Border | Dilim | KB |",
                  "|---|---|---|---|---|---|---|---|---|---|---:|"]
        for _, rel, r, m in grup:
            ad = rel.as_posix().removeprefix("_Art/")
            ak = ("A" if r["alfa"] else "-") + "/" + ("K" if r["kose_seffaf"] else "-")
            bb = r["bbox"]
            bbs = f"{bb[0]},{bb[1]}–{bb[2]},{bb[3]}" if bb else "-"
            tur = TEXTURE_TURU.get(m.get("textureType"), "?") if m.get("meta_var") else "?"
            if m.get("textureType") == 8:
                tur += f" {SPRITE_MODU.get(m.get('spriteMode'), '?')}"
            pivot = f"{m.get('pivot', '?')} ({HIZA.get(m.get('hiza'), '?')})" if m.get("meta_var") else "?"
            if m.get("textureType") == 8 and m.get("spriteMode") == 2 and m.get("dilimler"):
                # Multiple: gecerli pivot dilim basinadir
                pivot = "dilim: " + "; ".join(sorted({d[5] for d in m["dilimler"]}))
            pivot = pivot.replace("{", "").replace("}", "")
            border = (m.get("border") or "-").replace("{", "").replace("}", "")
            if border.replace(" ", "") == "x:0,y:0,z:0,w:0":
                border = "-"
            cikti.append(f"| {ad} | {r['w']}×{r['h']} | {oran(r['w'], r['h'])} | {ak} | {bbs} | {tur} | "
                         f"{m.get('ppu', '?')} | {pivot} | {border} | {len(m.get('dilimler', [])) or '-'} | {r['bayt'] // 1024} |")
        cikti.append("")

    # Karakter matrisi
    cikti += ["## Karakter matrisi", "",
              "Karakter başına varyant dosyaları (`Avatar/Karakterler`, `Avatar/Profiller`, `Avatar/Aksesuar/<karakter>`). "
              "Yeni üretimde AYNI dosya adı ve boyut korunmalı (bkz. ART_RULES).", ""]
    karakterler = sorted({s[1].name.split("_")[0].replace(".png", "") for s in satirlar if s[0] == "Karakter varyantları (duygu)"})
    for kar in karakterler:
        var = [s for s in satirlar if s[0] == "Karakter varyantları (duygu)" and s[1].name.startswith(kar + "_")]
        prof = [s for s in satirlar if s[0] == "Karakter profil görselleri" and s[1].stem == kar]
        aks = [s for s in satirlar if s[0] == "Karakter aksesuarları" and f"/Aksesuar/{kar}/" in s[1].as_posix()]
        cikti.append(f"- **{kar}**: duygu varyantları " + ", ".join(f"`{s[1].stem}` {s[2]['w']}×{s[2]['h']}" for s in var)
                     + "; profil " + (", ".join(f"{s[2]['w']}×{s[2]['h']}" for s in prof) or "yok")
                     + f"; aksesuar {len(aks)} dosya")
    cikti.append("")
    CIKTI_MD.write_text("\n".join(cikti), encoding="utf-8")
    print(f"gorsel={len(satirlar)} yeni_kopya={kopya_yeni} mevcut_kopya={kopya_var} uyari={len(uyari)} hata={len(hatalar)}")
    print(f"yazildi: {CIKTI_MD.relative_to(KOK)}")
    return 1 if hatalar else 0


if __name__ == "__main__":
    sys.exit(main())
