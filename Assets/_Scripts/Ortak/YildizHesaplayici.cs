/// <summary>
/// Her iki mini oyun için ortak yıldız eşiği (ilkokul dostu).
/// 0 doğru → 0 (seviye geçilmedi), 1 → 1, 2–4 → 2, ≥5 → 3.
/// </summary>
public static class YildizHesaplayici
{
    /// <summary>Doğru sayısına göre 0–3 yıldız döner (0 doğru = 0 yıldız).</summary>
    public static int Hesapla(int dogruSayisi)
    {
        if (dogruSayisi >= 5)
        {
            return 3;
        }

        if (dogruSayisi >= 2)
        {
            return 2;
        }

        if (dogruSayisi >= 1)
        {
            return 1;
        }

        // Hiç doğru yok (zaman aşımı / hep yanlış) → yıldız yok
        return 0;
    }

    /// <summary>En az 1 yıldız = seviye tamamlandı (sonraki seviye açılır).</summary>
    public static bool SeviyeGecildiMi(int yildiz)
    {
        return yildiz >= 1;
    }
}
