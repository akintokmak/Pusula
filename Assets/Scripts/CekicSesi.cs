using UnityEngine;

// Çekiççinin animasyonunda ses olayı yok: çekiç en alçak noktasına inip geri kalkınca vuruş sesi çalınır.
// Çekicin en alçak yüksekliği oynarken öğrenilir, ona 4 cm yaklaşıp geri dönerse "vurdu" sayılır.
public class CekicSesi : MonoBehaviour
{
    public Transform cekic;
    public AudioClip[] vuruslar;
    [Range(0, 1)] public float duzey = 0.7f;

    AudioSource ses;
    float onceki, enAlt = 99;
    bool iniyor, vurdu;

    void Start()
    {
        ses = gameObject.AddComponent<AudioSource>();
        ses.playOnAwake = false;
        ses.spatialBlend = 1;
        ses.rolloffMode = AudioRolloffMode.Linear;
        ses.minDistance = 2;
        ses.maxDistance = 22;
        ses.dopplerLevel = 0;
        onceki = Yukseklik();
    }

    float Yukseklik() => cekic.position.y - transform.position.y;

    void LateUpdate()
    {
        if (cekic == null || vuruslar.Length == 0) return;
        float h = Yukseklik();
        enAlt = Mathf.Min(enAlt + 0.01f * Time.deltaTime, h);
        if (h < onceki - 0.002f) iniyor = true;
        else if (iniyor && h > onceki)
        {
            // dönüş noktası: yeterince alçaktaysa vuruş
            if (onceki < enAlt + 0.04f && !vurdu)
            {
                ses.pitch = Random.Range(0.94f, 1.06f);
                ses.PlayOneShot(vuruslar[Random.Range(0, vuruslar.Length)], duzey);
                vurdu = true;
            }
            iniyor = false;
        }
        if (h > enAlt + 0.12f) vurdu = false;      // çekiç yeniden kalktı
        onceki = h;
    }
}
