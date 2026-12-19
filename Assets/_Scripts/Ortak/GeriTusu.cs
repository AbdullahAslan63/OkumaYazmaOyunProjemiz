using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Android Geri tuşu / masaüstünde Escape: bağlı olduğu buton görünür ve tıklanabilirse onu "basar".
/// Duraklat butonu (oyunda → duraklat), duraklat menüsündeki Devam (→ devam) ve harita Geri butonuna takılır.
/// Bir karede yalnızca bir buton tepki verir (duraklat açılır açılmaz Devam'ın da tetiklenmemesi için).
/// </summary>
[RequireComponent(typeof(Button))]
public class GeriTusu : MonoBehaviour
{
    static int sonIslenenKare = -1;
    Button buton;

    void Awake()
    {
        buton = GetComponent<Button>();
    }

    void Update()
    {
        if (!BasildiMi() || sonIslenenKare == Time.frameCount)
            return;
        if (buton == null || !buton.isActiveAndEnabled || !buton.interactable)
            return;

        sonIslenenKare = Time.frameCount;
        buton.onClick.Invoke();
    }

    /// <summary>Bu karede Geri / Escape basıldı mı (Input System ve eski giriş ikisi de).</summary>
    public static bool BasildiMi()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape))
            return true;
#endif
        return false;
    }

    /// <summary>Butona Geri tuşu davranışı ekler (varsa dokunmaz).</summary>
    public static void Ekle(GameObject butonNesnesi)
    {
        if (butonNesnesi != null && butonNesnesi.GetComponent<GeriTusu>() == null)
            butonNesnesi.AddComponent<GeriTusu>();
    }
}
