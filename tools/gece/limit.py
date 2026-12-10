#!/usr/bin/env python3
"""Limit mesajı ayrıştırma. Kullanım: limit.py <dosya> -> tek satır JSON: {"kind": "none|limit|weekly|unparsed", "wait": saniye|null}
kind: none=limit yok; limit=oturum limiti, wait=bekleme sn (reset+3dk pay); weekly=haftalık (bekleme yok);
unparsed=limit var ama saat okunamadı (runner 30 dk bekler). wait > 6 saat ise kind='toolong'."""
import json, re, sys
from datetime import datetime, timedelta
from zoneinfo import ZoneInfo

TZ = ZoneInfo("Europe/Istanbul")
PAY = 180
MAX_WAIT = 6 * 3600
LIMIT_RE = re.compile(r"limit reached|usage limit|rate limit|hit your limit|you've hit your|out of extra usage", re.I)
RESET_RE = re.compile(r"resets?\s+(?:at\s+)?(\d{1,2})(?::(\d{2}))?\s*([ap]m)?(?:\s*\(([^)]+)\))?", re.I)
EPOCH_RE = re.compile(r"limit reached\|(\d{10})", re.I)
GENERIC_RE = re.compile(r"\blimits?\b", re.I)          # tanınmayan ama "limit" içeren mesaj -> unparsed (30 dk)
_WK = r"(?:weekly|7[- ]day|per week|week)"
_LM = r"(?:limit|usage|quota|cap)"
WEEKLY_RE = re.compile(rf"{_WK}\W+(?:\w+\W+){{0,6}}?{_LM}|{_LM}\W+(?:\w+\W+){{0,6}}?{_WK}", re.I)  # "limit" yakınında weekly/week


def analyze(text, now=None):
    now = now or datetime.now(TZ)
    if not (LIMIT_RE.search(text) or EPOCH_RE.search(text) or GENERIC_RE.search(text) or WEEKLY_RE.search(text)):
        return {"kind": "none", "wait": None}
    if WEEKLY_RE.search(text):
        return {"kind": "weekly", "wait": None}
    m = EPOCH_RE.search(text)
    if m:
        wait = int(datetime.fromtimestamp(int(m.group(1)), TZ).timestamp() - now.timestamp()) + PAY
        wait = max(wait, PAY)
        return {"kind": "toolong" if wait > MAX_WAIT else "limit", "wait": wait}
    m = RESET_RE.search(text)
    if not m:
        return {"kind": "unparsed", "wait": None}
    h, mi, ap, tzname = int(m.group(1)), int(m.group(2) or 0), (m.group(3) or "").lower(), m.group(4)
    if ap == "pm" and h < 12: h += 12
    if ap == "am" and h == 12: h = 0
    if h > 23 or mi > 59:
        return {"kind": "unparsed", "wait": None}
    tz = TZ
    if tzname:
        try: tz = ZoneInfo(tzname.strip())
        except Exception: tz = TZ
    n = now.astimezone(tz)
    target = n.replace(hour=h, minute=mi, second=0, microsecond=0)
    if target <= n: target += timedelta(days=1)
    wait = int((target - n).total_seconds()) + PAY
    return {"kind": "toolong" if wait > MAX_WAIT else "limit", "wait": wait}


if __name__ == "__main__":
    print(json.dumps(analyze(open(sys.argv[1], errors="ignore").read())))
