using UnityEngine;

// Yük gemisini açıktan rıhtıma getirir. Sahnedeki yeri geminin yanaşmış halidir,
// oyun başlayınca "uzaklik" kadar açığa alınır ve yavaşlayarak geri gelir.
public class GemiYanasma : MonoBehaviour
{
    public Transform[] parcalar;                            // gövde, konteynerler, kapılar, pervaneler
    public Vector3 uzaklik = new Vector3(40, 0, 24);        // doğudan ve açıktan
    public float sure = 55;

    public bool Yanasti { get; private set; }

    Vector3[] yerler;
    float gecen;
    bool basladi;

    void Awake()
    {
        yerler = new Vector3[parcalar.Length];
        for (int i = 0; i < parcalar.Length; i++) yerler[i] = parcalar[i].position;
        CarpismayiAyarla(false);        // hareket ederken gereksiz fizik yükü olmasın
        Yerlestir(1);
    }

    public void Baslat() { basladi = true; }

    void Update()
    {
        if (!basladi || Yanasti) return;

        gecen += Time.deltaTime;
        float kalan = Mathf.Pow(1 - Mathf.Clamp01(gecen / sure), 1.6f);     // 1'den 0'a, sona doğru yavaşlar
        Yerlestir(kalan);

        if (gecen >= sure)
        {
            Yanasti = true;
            CarpismayiAyarla(true);
        }
    }

    // Önce rıhtıma paralel gelir, sonra yana kayarak yanaşır (köşedeki kayalara girmesin)
    void Yerlestir(float kalan)
    {
        Vector3 fark = new Vector3(uzaklik.x * kalan * kalan, uzaklik.y, uzaklik.z * kalan);
        for (int i = 0; i < parcalar.Length; i++) parcalar[i].position = yerler[i] + fark;
    }

    void CarpismayiAyarla(bool acik)
    {
        foreach (Transform p in parcalar)
            foreach (Collider c in p.GetComponents<Collider>()) c.enabled = acik;
    }
}
