using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Bir karakteri UI'da kıyafet katmanlarıyla çizer (portre, raf, seviye ekranı profili).
/// Kök kare olmalı. Portrede yalnız baş ve omuzlar gösterilir; taşanı kesmek ebeveynin maskesine aittir.
/// </summary>
public class KarakterResmi : MonoBehaviour
{
    // 512'lik karede baş bölgesi (sol, üst, kenar)
    const float BasSol = 86f;
    const float BasUst = -10f;
    const float BasKenar = 340f;

    RectTransform cerceve;
    readonly List<Image> katmanlar = new List<Image>();

    public static KarakterResmi Olustur(Transform ebeveyn, bool yalnizBas)
    {
        GameObject go = new GameObject("KarakterResmi", typeof(RectTransform));
        go.transform.SetParent(ebeveyn, false);
        Gerdir((RectTransform)go.transform, Vector2.zero, Vector2.one);
        KarakterResmi resim = go.AddComponent<KarakterResmi>();

        GameObject cerceveGo = new GameObject("Cerceve", typeof(RectTransform));
        cerceveGo.transform.SetParent(go.transform, false);
        resim.cerceve = (RectTransform)cerceveGo.transform;
        if (yalnizBas)
        {
            // Kök = baş bölgesi; çerçeve 512'lik karenin tamamı
            float boy = Gardirop.KareBoyu / BasKenar;
            float ust = 1f + BasUst / BasKenar;
            Gerdir(resim.cerceve,
                new Vector2(-BasSol / BasKenar, ust - boy),
                new Vector2(-BasSol / BasKenar + boy, ust));
        }
        else
        {
            Gerdir(resim.cerceve, Vector2.zero, Vector2.one);
        }
        return resim;
    }

    public void Goster(int karakter, Kiyafet kiyafet, int ifade = 0)
    {
        List<Katman> liste = Gardirop.Katmanlar(karakter, kiyafet, ifade);
        while (katmanlar.Count < liste.Count)
        {
            GameObject go = new GameObject("Katman" + katmanlar.Count, typeof(RectTransform));
            go.transform.SetParent(cerceve, false);
            Image img = go.AddComponent<Image>();
            img.raycastTarget = false;
            katmanlar.Add(img);
        }

        for (int i = 0; i < katmanlar.Count; i++)
        {
            bool dolu = i < liste.Count;
            katmanlar[i].enabled = dolu;
            if (!dolu)
                continue;
            katmanlar[i].sprite = Resources.Load<Sprite>(liste[i].yol);
            Vector2 kayma = liste[i].kayma / Gardirop.KareBoyu;
            RectTransform rt = katmanlar[i].rectTransform;
            Gerdir(rt, kayma, Vector2.one + kayma);
            rt.localScale = new Vector3(liste[i].olcek, liste[i].olcek, 1f);
        }
    }

    static void Gerdir(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
