#if UNITY_EDITOR
using NUnit.Framework;
using UnityEngine;

/// <summary>Öğretici (el imleci) adım verisi ve görsel varlığı. Bkz. docs/OGRETICI.md.</summary>
public class OgreticiTesti
{
    [Test]
    public void Dokun_BaslangicVeHedefAyni()
    {
        OgreticiAdimi a = OgreticiAdimi.Dokun(new Vector2(10f, 20f));
        Assert.AreEqual(OgreticiAdimTuru.Dokun, a.tur);
        Assert.AreEqual(new Vector2(10f, 20f), a.baslangic);
        Assert.AreEqual(a.baslangic, a.hedef);
    }

    [Test]
    public void Surukle_AlanlariKorunur()
    {
        OgreticiAdimi a = OgreticiAdimi.Surukle(new Vector2(1f, 2f), new Vector2(3f, 4f));
        Assert.AreEqual(OgreticiAdimTuru.Surukle, a.tur);
        Assert.AreEqual(new Vector2(1f, 2f), a.baslangic);
        Assert.AreEqual(new Vector2(3f, 4f), a.hedef);
    }

    [Test]
    public void ElSprite_ResourcesTanYuklenir()
    {
        Sprite s = Resources.Load<Sprite>(OgreticiYoneticisi.ElSpriteYolu);
        Assert.IsNotNull(s, "Resources/" + OgreticiYoneticisi.ElSpriteYolu + " Sprite olarak yüklenmeli (OgreticiDokuAyari import ayarı).");
    }

    [Test]
    public void VarsayilanAyarlar_SureyiAsmaz()
    {
        // Süre mutlaka başlamalı: en kötü durumda öğretici kendiliğinden birkaç saniyede bitmeli
        GameObject go = new GameObject("OgreticiTest", typeof(RectTransform));
        try
        {
            OgreticiYoneticisi y = go.AddComponent<OgreticiYoneticisi>();
            Assert.GreaterOrEqual(y.tekrarSayisi, 1);
            Assert.Greater(y.surukleSuresi, 0f);
            Assert.Greater(y.dokunYaklasmaSuresi, 0f);
            // En uzun adım: sürükle ~2.9 sn; tekrar sayısıyla çarpıp 15 sn altında kalmalı
            Assert.LessOrEqual(y.tekrarSayisi * (y.surukleSuresi + 1.65f), 15f);
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }
}
#endif
