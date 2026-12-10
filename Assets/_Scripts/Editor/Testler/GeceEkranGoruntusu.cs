#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// Görsel doğrulama aracı (gece çalışması). Normal test koşusuna girmez ([Explicit]).
/// Kullanım: tools/gece/unity-capture.sh Assets/Scenes/LevelEkranı.unity docs/gece/capture/x.png [bekleme_sn] [GxY]
/// Play modunda sahneyi açar, bekler, oyun görünümünü PNG'ye yazar.
/// </summary>
public class GeceEkranGoruntusu
{
    [UnityTest, Explicit("Yalnızca tools/gece/unity-capture.sh çağırır")]
    public IEnumerator Yakala()
    {
        string sahne = Environment.GetEnvironmentVariable("GECE_SAHNE");
        string cikti = Environment.GetEnvironmentVariable("GECE_CIKTI");
        float bekle = float.TryParse(Environment.GetEnvironmentVariable("GECE_BEKLE"), out var b) ? b : 2f;
        Assert.IsNotEmpty(sahne, "GECE_SAHNE yok");
        Assert.IsNotEmpty(cikti, "GECE_CIKTI yok");

        yield return new EnterPlayMode();
        var op = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(
            System.IO.Path.GetFileNameWithoutExtension(sahne));
        if (op == null)
        {
            // Build Settings dışı sahne: editörde yükle
            EditorSceneManager.LoadSceneInPlayMode(sahne, new UnityEngine.SceneManagement.LoadSceneParameters());
        }
        else yield return op;

        float t0 = Time.realtimeSinceStartup;
        while (Time.realtimeSinceStartup - t0 < bekle) yield return null;
        yield return null;

        int w = int.TryParse(Environment.GetEnvironmentVariable("GECE_GEN"), out var gw) ? gw : 1920;
        int h = int.TryParse(Environment.GetEnvironmentVariable("GECE_YUK"), out var gh) ? gh : 1080;
        // ScreenCapture batchmode/EditMode-runner'da çalışmıyor: Overlay canvas'ları kameraya bağlayıp RT'ye çiz.
        Camera cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject("GeceKamera");
            cam = go.AddComponent<Camera>();
            cam.orthographic = true; cam.clearFlags = CameraClearFlags.SolidColor;
        }
        foreach (var cv in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude))
        {
            if (!cv.isRootCanvas || cv.renderMode != RenderMode.ScreenSpaceOverlay) continue;
            cv.renderMode = RenderMode.ScreenSpaceCamera;
            cv.worldCamera = cam;
            cv.planeDistance = 1f;
        }
        yield return null;
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
        var eskiHedef = cam.targetTexture;
        cam.targetTexture = rt;
        cam.Render();
        cam.targetTexture = eskiHedef;
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        RenderTexture.active = null;
        UnityEngine.Object.DestroyImmediate(rt);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(cikti)));
        File.WriteAllBytes(cikti, tex.EncodeToPNG());
        Debug.Log($"GECE_YAKALANDI {cikti} {tex.width}x{tex.height}");
        UnityEngine.Object.Destroy(tex);
        yield return new ExitPlayMode();
    }
}
#endif
