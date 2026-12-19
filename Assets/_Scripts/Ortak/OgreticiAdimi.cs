using UnityEngine;

/// <summary>Öğretici adım türü: el imleci ne yapar.</summary>
public enum OgreticiAdimTuru
{
    // El bir noktadan öbürüne sürüklenip bırakılır (Seviye 1: obje → balon)
    Surukle = 0,
    // El bir noktaya ileri-geri yaklaşıp dokunur (Seviye 2: doğru balona dokun)
    Dokun = 1,
}

/// <summary>
/// Tek öğretici adımı. Konumlar EKRAN pikselidir; mini oyun kendi dünyasından (dünya uzayı, UI)
/// ekran noktasına çevirip verir (bkz. <see cref="OgreticiYoneticisi.EkranNoktasi(GameObject)"/>).
/// Yeni seviye eklerken yalnızca bu adımları listeleyin; el animasyonu ortaktır.
/// </summary>
[System.Serializable]
public struct OgreticiAdimi
{
    public OgreticiAdimTuru tur;

    // Surukle: elin basıp başladığı nokta. Dokun: dokunulacak nokta.
    public Vector2 baslangic;

    // Surukle: bırakılacak nokta. Dokun: kullanılmaz.
    public Vector2 hedef;

    /// <summary>obje → hedef sürükleyip bırakma.</summary>
    public static OgreticiAdimi Surukle(Vector2 baslangicEkran, Vector2 hedefEkran)
    {
        return new OgreticiAdimi
        {
            tur = OgreticiAdimTuru.Surukle,
            baslangic = baslangicEkran,
            hedef = hedefEkran,
        };
    }

    /// <summary>noktaya ileri-geri dokunma.</summary>
    public static OgreticiAdimi Dokun(Vector2 noktaEkran)
    {
        return new OgreticiAdimi
        {
            tur = OgreticiAdimTuru.Dokun,
            baslangic = noktaEkran,
            hedef = noktaEkran,
        };
    }
}
