using UnityEngine;

// İskeleti Generic olan karakterin (kuyudaki korsan) sağ kolunu bir hedefe doğru uzatır.
// Animasyonun üstüne biner: "agirlik" 0 iken kol kendi animasyonundadır, 1 iken hedefe uzanmıştır.
public class ElUzat : MonoBehaviour
{
    public Transform omuz, dirsek, el;      // kolun kemikleri
    public Transform elindeki;              // avucundaki eşya (pusula)
    [Range(0, 1)] public float agirlik;
    public Vector3 hedef;                   // elin uzanacağı yer (dünyada)

    void LateUpdate()
    {
        if (agirlik <= 0) return;

        // Önce dirseği aç, sonra bütün kolu hedefe çevir
        Quaternion acik = Quaternion.FromToRotation(el.position - dirsek.position, dirsek.position - omuz.position);
        dirsek.rotation = Quaternion.Slerp(Quaternion.identity, acik, agirlik * 0.7f) * dirsek.rotation;

        Quaternion cevir = Quaternion.FromToRotation(el.position - omuz.position, hedef - omuz.position);
        omuz.rotation = Quaternion.Slerp(Quaternion.identity, cevir, agirlik) * omuz.rotation;
    }

    // Kolu "sure" saniyede kaldırır ya da indirir (GorevYoneticisi çağırır)
    public System.Collections.IEnumerator Kaldir(float hedefAgirlik, float sure)
    {
        float ilk = agirlik;
        for (float t = 0; t < 1; t += Time.deltaTime / sure)
        {
            agirlik = Mathf.Lerp(ilk, hedefAgirlik, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
        agirlik = hedefAgirlik;
    }
}
