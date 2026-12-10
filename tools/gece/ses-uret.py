#!/usr/bin/env python3
"""Seviye ekranı uzay geçişleri için kısa ses efektlerini sentezler (yalnızca standart kütüphane).

Çıktı klasörü: Assets/Resources/Ses/Uzay/ (SesYoneticisi runtime'da Resources.Load ile yükler; Unity .meta'yı kendisi üretir)
  uzay_yaklas.wav    bölüme yaklaşma: yükselen filtreli "whoosh" + sonda parıltı (1.0 sn)
  uzay_uzaklas.wav   bölümden uzaklaşma: alçalan "whoosh" (0.9 sn)
  harf_sacilma.wav   harflerin saçılması: pentatonik çan tıngırtıları (0.8 sn)
  uydu_belir.wav     mini oyun uydularının belirmesi: yumuşak "bloop" (0.35 sn)
  kilitli.wav        kilitli bölüm / yakında: kısa yumuşak "bonk" (0.25 sn)
Sabit tohum: her çalıştırmada aynı çıktı.

Kullanım: python tools/gece/ses-uret.py [--kuru]
  --kuru: dosya yazma, yalnızca süre/tepe değerlerini yazdır.
"""
import argparse
import array
import math
import random
import struct
import sys
import wave
from pathlib import Path

KOK = Path(__file__).resolve().parents[2]
CIKTI = KOK / "Assets/Resources/Ses/Uzay"
SR = 44100
TEPE = 0.8  # normalizasyon hedefi (0..1)


def bos(sure):
    return [0.0] * int(SR * sure)


def zarf_sin(i, n):
    """0→1→0 yumuşak çan zarfı."""
    return math.sin(math.pi * i / max(1, n - 1)) ** 2


def whoosh(sure, f0, f1, tohum, ses=1.0):
    """Beyaz gürültü → kesim frekansı f0'dan f1'e kayan tek kutuplu alçak geçiren + zarf."""
    rng = random.Random(tohum)
    n = int(SR * sure)
    cikis = [0.0] * n
    y = 0.0
    y2 = 0.0
    for i in range(n):
        t = i / (n - 1)
        # üstel kesim frekansı süpürmesi
        fc = f0 * (f1 / f0) ** t
        a = 1.0 - math.exp(-2.0 * math.pi * fc / SR)
        x = rng.uniform(-1.0, 1.0)
        y += a * (x - y)
        y2 += a * (y - y2)  # iki kutup: daha yumuşak
        cikis[i] = y2 * zarf_sin(i, n) * ses
    return cikis


def can(freq, sure, ses=1.0, bozulma=2.0):
    """Çan: temel + 2.76x inharmonik üst ton, üstel sönüm."""
    n = int(SR * sure)
    c = [0.0] * n
    for i in range(n):
        t = i / SR
        e = math.exp(-bozulma * 6.0 * t / sure)
        c[i] = ses * e * (math.sin(2 * math.pi * freq * t) + 0.35 * math.sin(2 * math.pi * freq * 2.76 * t))
    return c


def karistir(hedef, kaynak, baslangic_sn):
    ofs = int(SR * baslangic_sn)
    for i, v in enumerate(kaynak):
        j = ofs + i
        if j >= len(hedef):
            break
        hedef[j] += v
    return hedef


def normalize(ornek, tepe=TEPE, solma=0.01):
    m = max(abs(v) for v in ornek) or 1.0
    k = tepe / m
    n = len(ornek)
    f = int(SR * solma)
    out = []
    for i, v in enumerate(ornek):
        g = 1.0
        if i < f:
            g = i / f
        elif i > n - f:
            g = (n - i) / f
        out.append(v * k * g)
    return out


def yaklas():
    s = bos(1.0)
    karistir(s, whoosh(1.0, 250, 5200, 11, 1.0), 0.0)
    # sonda yükselen pırıltı
    for k, f in enumerate((1568.0, 2093.0, 2637.0)):
        karistir(s, can(f, 0.35, 0.10, 1.2), 0.62 + k * 0.07)
    return normalize(s)


def uzaklas():
    s = bos(0.9)
    karistir(s, whoosh(0.9, 4200, 220, 23, 1.0), 0.0)
    return normalize(s)


def harf_sacilma():
    s = bos(0.8)
    nota = (523.25, 659.25, 783.99, 880.00, 1046.5, 783.99, 1174.7, 880.00)  # C majör pentatonik
    for k, f in enumerate(nota):
        karistir(s, can(f, 0.35, 0.5, 1.4), 0.045 * k)
    return normalize(s)


def uydu_belir():
    n = int(SR * 0.35)
    s = [0.0] * n
    faz = 0.0
    for i in range(n):
        t = i / n
        f = 330.0 + 330.0 * min(1.0, t * 3.0)  # 330 → 660 Hz hızlı süpürme
        faz += 2 * math.pi * f / SR
        s[i] = math.sin(faz) * math.exp(-5.0 * t) * min(1.0, i / (SR * 0.01))
    return normalize(s)


def kilitli():
    n = int(SR * 0.25)
    s = [0.0] * n
    faz = 0.0
    for i in range(n):
        t = i / n
        f = 190.0 - 70.0 * t
        faz += 2 * math.pi * f / SR
        s[i] = (math.sin(faz) + 0.3 * math.sin(2 * faz)) * math.exp(-9.0 * t) * min(1.0, i / (SR * 0.004))
    return normalize(s, 0.7)


SESLER = (
    ("uzay_yaklas", yaklas),
    ("uzay_uzaklas", uzaklas),
    ("harf_sacilma", harf_sacilma),
    ("uydu_belir", uydu_belir),
    ("kilitli", kilitli),
)


def yaz(yol, ornek):
    veri = array.array("h", (int(max(-1.0, min(1.0, v)) * 32767) for v in ornek))
    with wave.open(str(yol), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(veri.tobytes())


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--kuru", action="store_true", help="dosya yazma")
    args = ap.parse_args()
    if not args.kuru:
        CIKTI.mkdir(parents=True, exist_ok=True)
    for ad, uret in SESLER:
        ornek = uret()
        print("%-14s %.2f sn  tepe %.2f" % (ad, len(ornek) / SR, max(abs(v) for v in ornek)))
        if not args.kuru:
            yaz(CIKTI / (ad + ".wav"), ornek)
    return 0


if __name__ == "__main__":
    sys.exit(main())
