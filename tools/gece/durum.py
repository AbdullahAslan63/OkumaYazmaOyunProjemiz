#!/usr/bin/env python3
"""Çalışma ağacı anlık görüntüsü: iterasyon öncesi/sonrası karşılaştırıp yalnızca YENİ kirlenen yolları bulur.
  durum.py snap            -> stdout'a "XY<TAB>yol<TAB>hash" satırları (git status + içerik özeti)
  durum.py yeni ONCE SONRA -> SONRA'da olup ONCE'de OLMAYAN yolları NUL ile ayırıp yazar.
                              ONCE'de zaten kirli olan yola dokunmaz (içeriği değiştiyse stderr'e uyarı)."""
import subprocess, sys, os

SKIP = ("docs/gece/logs/", "docs/gece/state/")

def snap():
    out = subprocess.run(["git", "status", "--porcelain=v1", "-z", "--untracked-files=all"],
                         capture_output=True, check=True).stdout.split(b"\0")
    rows, i = [], 0
    while i < len(out):
        e = out[i]; i += 1
        if len(e) < 4: continue
        xy, path = e[:2].decode(), e[3:].decode("utf-8", "surrogateescape")
        if xy[0] in "RC": i += 1  # yeniden adlandırma: eski ad ayrı alan
        if path.startswith(SKIP): continue
        h = "-"
        if os.path.isfile(path):
            r = subprocess.run(["git", "hash-object", "--", path], capture_output=True)
            h = r.stdout.decode().strip() or "?"
        rows.append(f"{xy}\t{path}\t{h}")
    return sorted(rows)

def parse(f):
    d = {}
    for l in open(f, encoding="utf-8", errors="surrogateescape").read().splitlines():
        if not l: continue
        xy, p, h = l.split("\t"); d[p] = h
    return d

if __name__ == "__main__":
    if sys.argv[1] == "snap":
        sys.stdout.write("\n".join(snap()) + "\n")
    elif sys.argv[1] == "yeni":
        pre, post = parse(sys.argv[2]), parse(sys.argv[3])
        for p, h in post.items():
            if p in pre:
                if pre[p] != h: print(f"UYARI: önceden kirli dosya değişti, dokunulmadı: {p}", file=sys.stderr)
            else:
                sys.stdout.buffer.write(p.encode("utf-8", "surrogateescape") + b"\0")
