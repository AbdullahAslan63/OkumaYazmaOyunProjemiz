using System.Collections;
using UnityEngine;

/// <summary>
/// Mutlu zıplama + squash-stretch + parıltı patlaması.
/// Ana menü BAŞLA ve mini oyun doğru cevap aynı kutlamayı kullanır.
/// </summary>
public static class AvatarKutlama
{
    // Menü varsayılan süre (sn)
    public const float VarsayilanSure = 0.7f;

    // Menü varsayılan zıplama yüksekliği (dünya birimi)
    public const float VarsayilanYukseklik = 0.55f;

    // Burst child adı
    const string BurstAd = "KutlamaPariltilari";

    /// <summary>
    /// Karakter kökünde kutlama burst'ünü garanti eder (tik ile aynı altın ayar).
    /// </summary>
    public static ParticleSystem BurstGarantiEt(Transform parent)
    {
        if (parent == null)
            return null;

        Transform eski = parent.Find(BurstAd);
        GameObject go = eski != null ? eski.gameObject : new GameObject(BurstAd);
        if (eski == null)
            go.transform.SetParent(parent, false);

        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;

        ParticleSystem ps = go.GetComponent<ParticleSystem>();
        if (ps == null)
            ps = go.AddComponent<ParticleSystem>();

        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        OrtamPariltilari.BurstAyarla(ps);

        // Karakterin üstünde görünsün
        ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
            renderer.sortingOrder = 60;

        return ps;
    }

    /// <summary>
    /// Zıpla + squash-stretch + parıltı. Bitince kök taban konum ve ölçeğe döner.
    /// </summary>
    public static IEnumerator Oynat(
        Transform kok,
        Vector3 taban,
        float sure = VarsayilanSure,
        float yukseklik = VarsayilanYukseklik)
    {
        if (kok == null)
            yield break;

        sure = Mathf.Max(0.05f, sure);
        Vector3 olcekBas = kok.localScale;

        ParticleSystem burst = BurstGarantiEt(kok);
        if (burst != null)
            burst.Play();

        float t = 0f;
        while (t < sure)
        {
            t += Time.deltaTime;
            float n = Mathf.Clamp01(t / sure);

            // 0→1→0 sine zıplama
            float yukari = Mathf.Sin(n * Mathf.PI) * yukseklik;
            kok.position = new Vector3(taban.x, taban.y + yukari, taban.z);

            // Kol kaldırma hissi: inişte ezil, zirvede uzat, sonda 1
            float ez = 1f - 0.12f * Mathf.Sin(n * Mathf.PI);
            float uzat = 1f + 0.18f * Mathf.Sin(n * Mathf.PI);
            kok.localScale = new Vector3(olcekBas.x * ez, olcekBas.y * uzat, olcekBas.z);

            yield return null;
        }

        kok.position = taban;
        kok.localScale = olcekBas;
    }
}
