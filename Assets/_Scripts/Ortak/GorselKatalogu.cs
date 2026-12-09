using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Dosya yoluyla ("Assets/_Art/...png") sprite bulur.
/// Editor'de AssetDatabase kullanır; oyuncu derlemesinde AssetDatabase ve ham PNG dosyaları
/// olmadığı için Resources/GorselKatalogu.asset içindeki kayıtlara bakar.
/// Katalog her build öncesi ve "Oyun/Görsel Kataloğunu Güncelle" menüsüyle yeniden doldurulur.
/// </summary>
public class GorselKatalogu : ScriptableObject
{
    public const string ResourcesAdi = "GorselKatalogu";

    [System.Serializable]
    public class Kayit
    {
        public string yol;
        // Dosyadaki tüm sprite dilimleri (AssetDatabase sırasıyla)
        public Sprite[] spritelar;
        // Tam doku: Multiple dilimli dosyada tam kare sprite için
        public Texture2D doku;
    }

    public List<Kayit> kayitlar = new List<Kayit>();

    static Dictionary<string, Kayit> tablo;

    /// <summary>Yoldaki ilk sprite.</summary>
    public static Sprite SpriteBul(string yol)
    {
        return SpriteBul(yol, null);
    }

    /// <summary>Yoldaki adı verilen dilim; ad boşsa ilk sprite.</summary>
    public static Sprite SpriteBul(string yol, string dilimAdi)
    {
        Sprite[] spritelar = SpritelariBul(yol);
        if (spritelar == null)
            return null;

        for (int i = 0; i < spritelar.Length; i++)
        {
            Sprite s = spritelar[i];
            if (s != null && (string.IsNullOrEmpty(dilimAdi) || s.name == dilimAdi))
                return s;
        }
        return null;
    }

    /// <summary>Dokunun tamamından sprite (dilimlerden bağımsız).</summary>
    public static Sprite TamSpriteBul(string yol)
    {
        Texture2D doku = DokuBul(yol);
        if (doku == null)
            return null;

        return Sprite.Create(
            doku,
            new Rect(0f, 0f, doku.width, doku.height),
            new Vector2(0.5f, 0.5f),
            100f);
    }

    public static Sprite[] SpritelariBul(string yol)
    {
        if (string.IsNullOrEmpty(yol))
            return null;

#if UNITY_EDITOR
        List<Sprite> liste = new List<Sprite>();
        Object[] hepsi = AssetDatabase.LoadAllAssetsAtPath(yol);
        if (hepsi != null)
        {
            for (int i = 0; i < hepsi.Length; i++)
            {
                if (hepsi[i] is Sprite s)
                    liste.Add(s);
            }
        }
        if (liste.Count == 0)
        {
            Sprite tek = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
            if (tek != null)
                liste.Add(tek);
        }
        return liste.Count > 0 ? liste.ToArray() : null;
#else
        Kayit kayit = KayitBul(yol);
        return kayit != null ? kayit.spritelar : null;
#endif
    }

    public static Texture2D DokuBul(string yol)
    {
        if (string.IsNullOrEmpty(yol))
            return null;

#if UNITY_EDITOR
        return AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
#else
        Kayit kayit = KayitBul(yol);
        return kayit != null ? kayit.doku : null;
#endif
    }

    /// <summary>Türkçe harfli dosya adları (güneş, ışın) için yolları tek biçime getirir.</summary>
    public static string YoluNormallestir(string yol)
    {
        return yol.Replace('\\', '/').Normalize(System.Text.NormalizationForm.FormC);
    }

    static Kayit KayitBul(string yol)
    {
        if (tablo == null)
        {
            tablo = new Dictionary<string, Kayit>();
            GorselKatalogu katalog = Resources.Load<GorselKatalogu>(ResourcesAdi);
            if (katalog == null)
            {
                Debug.LogError("GorselKatalogu: Resources/" + ResourcesAdi + " bulunamadı. Editor'de Oyun/Görsel Kataloğunu Güncelle'yi çalıştırın.");
            }
            else
            {
                for (int i = 0; i < katalog.kayitlar.Count; i++)
                {
                    Kayit k = katalog.kayitlar[i];
                    if (k != null && !string.IsNullOrEmpty(k.yol))
                        tablo[YoluNormallestir(k.yol)] = k;
                }
            }
        }

        Kayit sonuc;
        if (!tablo.TryGetValue(YoluNormallestir(yol), out sonuc))
            Debug.LogWarning("GorselKatalogu: kayıt yok: " + yol);
        return sonuc;
    }
}
