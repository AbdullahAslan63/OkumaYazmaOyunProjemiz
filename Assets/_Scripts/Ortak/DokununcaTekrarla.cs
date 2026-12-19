using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Soruyu yeniden dinletme dokunuşu: UI nesnesinde (TMP/Image, raycastTarget açık) ya da
/// collider'lı dünya nesnesinde dokununca <see cref="Dokunuldu"/> çağrılır ve nesne kısa bir
/// "zıplama" yapar. Okuyamayan çocuk harfin sesini istediği kadar tekrar dinleyebilir.
/// Art arda dokunuşlar <see cref="beklemeSuresi"/> ile sınırlanır (ses üst üste binmesin).
/// </summary>
public class DokununcaTekrarla : MonoBehaviour, IPointerClickHandler
{
    /// <summary>Dokunulunca çalışan eylem; kabul ettiyse true döner (kilitliyken false: zıplama da olmaz).</summary>
    public System.Func<bool> Dokunuldu;

    [Tooltip("İki dokunuş arası en kısa süre (sn)")]
    public float beklemeSuresi = 1f;
    [Tooltip("Zıplama büyüklüğü (1 = yok)")]
    public float ziplamaOlcegi = 1.15f;

    float sonDokunus = -10f;
    Coroutine ziplama;

    public void OnPointerClick(PointerEventData eventData)
    {
        Tetikle();
    }

    // Dünya nesnesi (collider) için: bas-bırak aynı nesnede olmalı; sürükleme bırakması tetiklemez
    void OnMouseUpAsButton()
    {
        // Üstte bir UI varsa (duraklat menüsü vb.) dünya dokunuşunu sayma
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        Tetikle();
    }

    void Tetikle()
    {
        if (DuraklatmaMenusu.Acik)
            return;
        if (Time.unscaledTime - sonDokunus < beklemeSuresi)
            return;

        if (Dokunuldu == null || !Dokunuldu())
            return;
        sonDokunus = Time.unscaledTime;

        if (ziplamaOlcegi > 1f && isActiveAndEnabled && ziplama == null)
        {
            ziplama = StartCoroutine(Zipla());
        }
    }

    IEnumerator Zipla()
    {
        // Nesnenin kendi ölçeğinden (1 olmayabilir) zıpla, sonra ona dön
        Vector3 taban = transform.localScale;
        const float sure = 0.3f;
        for (float t = 0f; t < sure; t += Time.unscaledDeltaTime)
        {
            float u = t / sure;
            float olcek = 1f + (ziplamaOlcegi - 1f) * Mathf.Sin(u * Mathf.PI);
            transform.localScale = taban * olcek;
            yield return null;
        }
        transform.localScale = taban;
        ziplama = null;
    }
}
