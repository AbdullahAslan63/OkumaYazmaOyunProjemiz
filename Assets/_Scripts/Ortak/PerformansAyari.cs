using UnityEngine;

/// <summary>
/// Tüm platformlar için çalışma zamanı performans ayarı. Sahne yüklenmeden önce bir kez çalışır;
/// sahneye nesne koymak gerekmez. 2D sprite + uGUI oyunda 60 FPS yeterlidir: gereksiz yüksek kare hızı
/// mobilde pil/ısınma, whiteboard donanımında CPU/GPU yükü demektir.
/// </summary>
public static class PerformansAyari
{
    public const int HedefKareHizi = 60;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Uygula()
    {
        // VSync açıkken targetFrameRate yok sayılır; tek bir kural için VSync kapatılır
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = HedefKareHizi;
    }
}
