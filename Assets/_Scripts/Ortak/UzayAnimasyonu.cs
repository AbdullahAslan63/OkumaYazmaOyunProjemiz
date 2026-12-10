using UnityEngine;

/// <summary>
/// Seviye seçimi açılış animasyonunun durum makinesi (görselden bağımsız, test edilebilir).
/// A Yörünge → B Dağılma → C Zum → D Dönüş → E Etkileşim. Atla() doğrudan E'ye geçer.
/// </summary>
public class UzayAnimasyonu
{
    public enum Asama { Yorunge, Dagilma, Zum, Donus, Etkilesim }

    public const float YorungeSure = 1.5f;
    public const float DagilmaSure = 1.5f;
    public const float ZumSure = 1f;
    public const float DonusSure = 1.5f;

    public Asama Durum { get; private set; } = Asama.Yorunge;

    /// <summary>Geçerli aşamada geçen süre (sn).</summary>
    public float AsamaZamani { get; private set; }

    /// <summary>Animasyon başından beri geçen toplam süre (yörünge açısı için).</summary>
    public float ToplamZaman { get; private set; }

    public bool EtkilesimdeMi => Durum == Asama.Etkilesim;

    /// <summary>Geçerli aşamanın 0–1 ilerlemesi (E'de 1).</summary>
    public float Ilerleme
    {
        get
        {
            float s = Sure(Durum);
            return s <= 0f ? 1f : Mathf.Clamp01(AsamaZamani / s);
        }
    }

    public static float Sure(Asama a)
    {
        switch (a)
        {
            case Asama.Yorunge: return YorungeSure;
            case Asama.Dagilma: return DagilmaSure;
            case Asama.Zum: return ZumSure;
            case Asama.Donus: return DonusSure;
            default: return 0f;
        }
    }

    /// <summary>Zamanı ilerletir; artan süre bir sonraki aşamaya taşınır.</summary>
    public void Ilerle(float dt)
    {
        if (dt <= 0f) return;
        ToplamZaman += dt;
        if (Durum == Asama.Etkilesim) { AsamaZamani += dt; return; }
        AsamaZamani += dt;
        while (Durum != Asama.Etkilesim && AsamaZamani >= Sure(Durum))
        {
            AsamaZamani -= Sure(Durum);
            Durum = Durum + 1;
        }
    }

    /// <summary>Dokunuşla animasyonu atlar: doğrudan etkileşim.</summary>
    public void Atla()
    {
        Durum = Asama.Etkilesim;
        AsamaZamani = 0f;
    }
}
