#!/usr/bin/env python3
import sys, unittest
from datetime import datetime
from pathlib import Path
sys.path.insert(0, str(Path(__file__).parent))
from limit import analyze, TZ

def at(h, m=0): return datetime(2026, 12, 10, h, m, tzinfo=TZ)

class T(unittest.TestCase):
    def test_5am_ileri(self):
        r = analyze("5-hour limit reached ∙ resets 5am", at(3, 0))
        self.assertEqual((r["kind"], r["wait"]), ("limit", 2 * 3600 + 180))
    def test_330pm(self):
        r = analyze("Session limit reached ∙ resets 3:30pm", at(14, 0))
        self.assertEqual((r["kind"], r["wait"]), ("limit", 90 * 60 + 180))
    def test_gecmis_saat_ertesi_gun(self):
        r = analyze("5-hour limit reached ∙ resets 5am", at(6, 0))   # 23 saat -> 6 saatten uzun
        self.assertEqual(r["kind"], "toolong")
    def test_gecmis_saat_ertesi_gun_kisa(self):
        r = analyze("usage limit reached resets 1am", at(23, 30))     # 1.5 saat sonra (ertesi gün)
        self.assertEqual((r["kind"], r["wait"]), ("limit", 90 * 60 + 180))
    def test_haftalik(self):
        self.assertEqual(analyze("Weekly limit reached ∙ resets Mon 9am", at(3))["kind"], "weekly")
    def test_saat_dilimi_parantez(self):
        r = analyze("usage limit reached resets 5am (Europe/Istanbul)", at(4, 0))
        self.assertEqual(r["wait"], 3600 + 180)
    def test_12am_12pm(self):
        self.assertEqual(analyze("limit reached resets 12am", at(23, 0))["wait"], 3600 + 180)
        self.assertEqual(analyze("limit reached resets 12pm", at(11, 0))["wait"], 3600 + 180)
    def test_ayrisamayan(self):
        self.assertEqual(analyze("usage limit reached, try later", at(3))["kind"], "unparsed")
    def test_haftalik_biçimleri(self):
        for m in ["You have hit your weekly limit", "You've hit your weekly limit · resets Dec 14 at 9am",
                  "weekly limit reached", "Weekly usage limit", "WEEKLY LIMIT REACHED ∙ resets Mon 9am",
                  "Your usage limit for the week has been reached", "7-day limit reached", "limit reached (weekly)"]:
            self.assertEqual(analyze(m, at(3))["kind"], "weekly", m)
    def test_haftalik_degil(self):
        self.assertEqual(analyze("5-hour limit reached ∙ resets 5am", at(3))["kind"], "limit")
        self.assertEqual(analyze("Session limit reached ∙ resets 3:30pm. Haftaya devam", at(14))["kind"], "limit")
    def test_tanınmayan_limit_30dk(self):
        for m in ["Rate limit exceeded", "context limit hit", "limits are in effect", "You are out of extra usage"]:
            self.assertEqual(analyze(m, at(3))["kind"], "unparsed", m)
    def test_limit_degil(self):
        self.assertEqual(analyze("her şey yolunda", at(3))["kind"], "none")
        self.assertEqual(analyze("API Error: 529 overloaded_error", at(3))["kind"], "none")
        self.assertEqual(analyze("unlimited, delimiter, limiting", at(3))["kind"], "none")
    def test_epoch(self):
        t = int(at(5).timestamp())
        r = analyze("Claude AI usage limit reached|%d" % t, at(4))
        self.assertEqual(r["wait"], 3600 + 180)

if __name__ == "__main__": unittest.main()
