#!/usr/bin/env python3
"""docs/gece/baseline.json üretir. Kullanım: python3 tools/gece/baseline.py"""
import json, re, struct, subprocess, sys
from pathlib import Path

R = Path(__file__).resolve().parents[2]

def png_size(p):
    with open(p, "rb") as f:
        h = f.read(24)
    return list(struct.unpack(">II", h[16:24])) if h[:8] == b"\x89PNG\r\n\x1a\n" else None

def files(pat, base="Assets"):
    return sorted(str(p.relative_to(R)) for p in (R / base).rglob(pat) if not p.name.endswith(".meta"))

scenes = re.findall(r"path: (.+)", (R / "ProjectSettings/EditorBuildSettings.asset").read_text())
scenes = [json.loads('"%s"' % s.strip('"')) if s.startswith('"') else s for s in scenes]
kurucu = (R / "Assets/_Scripts/Ortak/LevelEkraniKurucu.cs").read_text()
toplam = int(re.search(r"ToplamSeviye\s*=\s*(\d+)", kurucu).group(1))

pngs = {p: png_size(R / p) for p in files("*.png")}
def grp(sub): return {p: s for p, s in pngs.items() if sub in p}

out = {
    "uretim": "tools/gece/baseline.py",
    "kart_sayisi_ToplamSeviye": toplam,
    "oynanabilir_seviye_sayisi": 2,
    "oynanabilir_seviyeler": {"1": "SepetOyunu", "2": "HarfSecmeOyunu"},
    "build_sahneleri": scenes,
    "sahne_dosyalari": [p.replace("\\", "/") for p in files("*.unity")],
    "karakterler": grp("_Art/Avatar/Karakterler/"),
    "profiller": grp("_Art/Avatar/Profiller/"),
    "aksesuar_sayisi": len(grp("_Art/Avatar/Aksesuar/")),
    "arka_planlar": {**grp("Arkaplan/"), **grp("dolap_arkaplan")},
    "seviye_kapaklari": grp("_Art/Leveller/"),
    "ui_ikon_sprite": {**grp("/UI/"), **grp("Assets/volume-"), **grp("Assets/geri"), **grp("Assets/karakter-sec")},
    "prefablar": files("*.prefab"),
    "font_dosyalari": files("*.ttf", "Assets/_Art/Fonts") + files("*.otf", "Assets/_Art/Fonts"),
    "tmp_font_assetleri": [p for p in files("*.asset") if "Fonts" in p or "TextMesh Pro/Resources/Fonts" in p],
    "kod_yerleri": {
        "yildiz_hesabi": "Assets/_Scripts/Ortak/YildizHesaplayici.cs",
        "ilerleme_kayit": "Assets/_Scripts/Ortak/SeviyeIlerleme.cs (PlayerPrefs Yildiz_Seviye_N)",
        "skor": "Assets/_Scripts/Ortak/SkorYoneticisi.cs",
        "seviye_ekrani": "Assets/_Scripts/Ortak/LevelEkraniKurucu.cs, SeviyeSecimEkrani.cs",
        "sonuc_ekranlari": "SepetOyunYoneticisi.cs, HarfSecmeYoneticisi.cs",
        "duraklatma": "Assets/_Scripts/Ortak/DuraklatmaMenusu.cs",
        "muzik_butonu": "Assets/_Scripts/Ortak/SesAcKapaButonu.cs (LevelEkraniKurucu.cs:290)",
        "avatar_kayit": "Assets/_Scripts/Avatar/AvatarYoneticisi.cs (PlayerPrefs Avatar_*)",
    },
    "renklendirme": "Avatar gövdesi: SpriteRenderer.color = AvatarYoneticisi.seciliRenk (AvatarGorunumu.cs:216); gölge ayrı renderer (alfa .32). Kaynak sprite'lar gri tonlu değilse çarpımsal tint beyaz-dışı renkleri bozar. Sprite'lar GorselKatalogu üzerinden yol ile yüklenir.",
}
dst = R / "docs/gece/baseline.json"
dst.parent.mkdir(parents=True, exist_ok=True)
dst.write_text(json.dumps(out, indent=2, ensure_ascii=False) + "\n")
print("yazıldı:", dst, "| sahne:", len(scenes), "| kart:", toplam)
