using TMPro;
using UnityEngine;

/// <summary>
/// TMP metnini hafif bir yay üzerine yatırır (orta yukarıda, uçlar aşağıda). Harfler yayın
/// teğetine göre de döner. Her karede ağı yeniden kurar: canvas yeniden çizimi yayı bozmasın diye.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class YayliYazi : MonoBehaviour
{
    [Tooltip("Yay yarıçapı (px). Büyük değer = daha düz.")]
    public float yaricap = 2200f;

    private TMP_Text yazi;

    private void Awake()
    {
        yazi = GetComponent<TMP_Text>();
    }

    private void LateUpdate()
    {
        if (yazi == null || yaricap < 1f)
            return;

        yazi.ForceMeshUpdate();
        TMP_TextInfo bilgi = yazi.textInfo;
        if (bilgi == null || bilgi.characterCount == 0)
            return;

        float merkezX = yazi.bounds.center.x;

        for (int i = 0; i < bilgi.characterCount; i++)
        {
            TMP_CharacterInfo c = bilgi.characterInfo[i];
            if (!c.isVisible)
                continue;

            Vector3[] v = bilgi.meshInfo[c.materialReferenceIndex].vertices;
            int ilk = c.vertexIndex;

            Vector3 orta = (v[ilk] + v[ilk + 2]) * 0.5f;
            float x = orta.x - merkezX;
            float aci = x / yaricap;
            Quaternion don = Quaternion.Euler(0f, 0f, -aci * Mathf.Rad2Deg);
            Vector3 yeniOrta = new Vector3(
                merkezX + yaricap * Mathf.Sin(aci),
                orta.y + yaricap * (Mathf.Cos(aci) - 1f),
                orta.z);

            for (int k = 0; k < 4; k++)
                v[ilk + k] = yeniOrta + don * (v[ilk + k] - orta);
        }

        yazi.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
    }
}
