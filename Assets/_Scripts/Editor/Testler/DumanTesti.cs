#if UNITY_EDITOR
using NUnit.Framework;

/// <summary>Test altyapısının çalıştığını kanıtlayan duman testi (gece çalışması).</summary>
public class DumanTesti
{
    [Test]
    public void YildizHesaplayici_BesDogru_UcYildiz()
    {
        Assert.AreEqual(3, YildizHesaplayici.Hesapla(5));
    }
}
#endif
