using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Evin içi FPS, dışı TPS.
// İç kameranın önceliği içeride yükselir, dışarıda düşer ve görüntüyü PlayerFollowCamera (TPS) alır.
// Aradaki yumuşak geçişi CinemachineBrain yapar.
public class IcMekanKamerasi : MonoBehaviour
{
    public Transform oyuncu;
    public CinemachineCamera icKamera;      // göz hizasında, FPS
    public BoxCollider evinIci;             // bu kutunun içi FPS
    public float cikisPayi = 1;             // kapıdan bu kadar uzaklaşınca TPS'e geçer (eşikte gidip gelmesin)
    public Renderer[] govde;                // FPS'te kendi gövdemizi görmeyelim

    public float icGolgeMesafesi = 16;      // oda küçük: gölgeyi yakına toplayınca kenarları keskinleşir

    [HideInInspector] public bool govdeyiGizle;     // uyanma sahnesi için

    public bool Iceride { get; private set; } = true;

    float disGolgeMesafesi;

    // Gölge mesafesi ortak bir ayar dosyasında durur, sahneden çıkarken eski değerine döner
    void OnEnable() { disGolgeMesafesi = UniversalRenderPipeline.asset.shadowDistance; }
    void OnDisable() { UniversalRenderPipeline.asset.shadowDistance = disGolgeMesafesi; }

    void Update()
    {
        Bounds kutu = evinIci.bounds;
        if (Iceride) kutu.Expand(cikisPayi * 2);
        Iceride = kutu.Contains(oyuncu.position + Vector3.up);

        icKamera.Priority = Iceride ? 20 : 0;
        UniversalRenderPipeline.asset.shadowDistance = Iceride ? icGolgeMesafesi : disGolgeMesafesi;
    }

    void LateUpdate()
    {
        // Kamera gözün yanındayken gövde çizilmez ama gölgesi kalır
        bool gozde = Vector3.Distance(Camera.main.transform.position, icKamera.transform.position) < 0.6f;
        ShadowCastingMode mod = gozde || govdeyiGizle ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
        foreach (Renderer r in govde) r.shadowCastingMode = mod;
    }
}
