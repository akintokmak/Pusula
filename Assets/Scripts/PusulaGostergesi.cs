using UnityEngine;

// Ekrandaki pusula. Kuzeyi değil, "hedef"i gösterir. Hedefi yoksa ibresi boşa döner.
public class PusulaGostergesi : MonoBehaviour
{
    public Transform oyuncu;
    public RectTransform ibre;
    public Transform hedef;
    public bool sabit;                  // sonda: ibre titremeden durur

    float aci;

    void Update()
    {
        if (hedef == null)
        {
            // Ne göstereceğini bilmiyor: bir hızlanır bir yavaşlar
            aci += (120 + 160 * Mathf.Sin(Time.time * 0.9f)) * Time.deltaTime;
        }
        else
        {
            // Kameranın baktığı yöne göre hedef ne tarafta?
            Vector3 fark = hedef.position - oyuncu.position;
            float yon = Mathf.Atan2(fark.x, fark.z) * Mathf.Rad2Deg - Camera.main.transform.eulerAngles.y;
            float titreme = sabit ? 0 : Mathf.Sin(Time.time * 5) * 2;
            aci = Mathf.LerpAngle(aci, yon + titreme, 5 * Time.deltaTime);
        }
        ibre.localRotation = Quaternion.Euler(0, 0, -aci);
    }
}
