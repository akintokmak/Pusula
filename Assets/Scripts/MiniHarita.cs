using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Sağ üstte canlı mini harita (GTA tarzı): oyuncunun tepesinde dik bakan bir kamera görüntüyü küçük bir dokuya çizer.
// Harita kameranın baktığı yöne göre döner, ortada Eve'in oku durur.
// Sıradaki görev hedefi nokta olarak görünür; uzaktaysa çemberin kenarına yapışır. Kenarda kuzeyi gösteren "K" döner.
// İçerideyken oyuncunun biraz üstü kesilir, çatı yerine odanın planı görünür.
public class MiniHarita : MonoBehaviour
{
    public RawImage harita;
    public RectTransform ok, hedefNoktasi, kuzey;
    public IcMekanKamerasi icMekan;     // boş olabilir

    [Header("Ayar")]
    public float alan = 26;             // haritanın gösterdiği yarıçap (metre)
    public float yukseklik = 60;
    public float iceridekiKesim = 2.6f; // içerideyken oyuncunun bu kadar üstü çizilmez
    public int cozunurluk = 256;
    public int kareAtla = 1;            // telefonda yük olmasın diye her ikinci karede çizilir

    [Header("Dokununca büyür")]
    public Button dokunma;
    public float buyukBoy = 720, buyukAlan = 75;
    float kucukBoy, kucukAlan;
    bool buyuk;
    float gecis;                        // 0 küçük, 1 büyük

    Camera kam;
    RenderTexture doku;
    float yaricap;

    void Start()
    {
        doku = new RenderTexture(cozunurluk, cozunurluk, 16) { name = "MiniHarita" };
        var g = new GameObject("MiniHaritaKamerasi");
        kam = g.AddComponent<Camera>();
        kam.orthographic = true;
        kam.orthographicSize = alan;
        kam.clearFlags = CameraClearFlags.SolidColor;
        kam.backgroundColor = new Color(0.12f, 0.16f, 0.2f);
        kam.cullingMask = ~(1 << LayerMask.NameToLayer("UI"));
        kam.targetTexture = doku;
        var veri = kam.GetUniversalAdditionalCameraData();
        veri.renderShadows = false;
        veri.renderPostProcessing = false;
        harita.texture = doku;
        kucukBoy = ((RectTransform)transform).sizeDelta.x;
        kucukAlan = alan;
        if (dokunma != null) dokunma.onClick.AddListener(() => buyuk = !buyuk);
    }

    // Küçük ve büyük hal arasında yumuşak geçiş: çerçeve büyür, harita daha geniş bir alanı gösterir, doku keskinleşir
    void Boyutla()
    {
        float hedef = buyuk ? 1 : 0;
        if (Mathf.Approximately(gecis, hedef) && doku.width == (buyuk ? 640 : cozunurluk)) return;
        gecis = Mathf.MoveTowards(gecis, hedef, Time.unscaledDeltaTime / 0.25f);
        float o = Mathf.SmoothStep(0, 1, gecis);
        float b = Mathf.Lerp(kucukBoy, buyukBoy, o);
        foreach (RectTransform r in GetComponentsInChildren<RectTransform>(true))
        {
            if (r == transform) r.sizeDelta = new Vector2(b, b);
            else if (r.name == "Zemin" || r.name == "Cerceve") r.sizeDelta = new Vector2(b, b);
            else if (r.name == "Maske" || r.name == "Goruntu") r.sizeDelta = new Vector2(b - 16, b - 16);
        }
        alan = Mathf.Lerp(kucukAlan, buyukAlan, o);
        kam.orthographicSize = alan;
        int istenen = gecis > 0.5f ? 640 : cozunurluk;
        if (doku.width != istenen)
        {
            doku.Release();
            doku = new RenderTexture(istenen, istenen, 16) { name = "MiniHarita" };
            kam.targetTexture = doku;
            harita.texture = doku;
        }
    }

    void LateUpdate()
    {
        GorevTemeli y = GorevTemeli.Ornek;
        if (y == null || y.oyuncu == null || Camera.main == null) return;
        Boyutla();
        yaricap = (harita.rectTransform.sizeDelta.x) * 0.5f;
        Vector3 p = y.oyuncu.position;
        float yon = Camera.main.transform.eulerAngles.y;

        bool iceride = icMekan != null && icMekan.Iceride;
        kam.transform.SetPositionAndRotation(p + Vector3.up * yukseklik, Quaternion.Euler(90, yon, 0));
        kam.nearClipPlane = iceride ? yukseklik - iceridekiKesim : 0.3f;
        kam.farClipPlane = yukseklik + 30;
        kam.enabled = Time.frameCount % (kareAtla + 1) == 0;    // her karede çizilmez

        // Ok: oyuncunun yüzü, haritaya göre
        ok.localEulerAngles = new Vector3(0, 0, yon - y.oyuncu.eulerAngles.y);
        // Kuzey: dünya +Z yönü harita üzerinde nerede
        kuzey.anchoredPosition = HaritaNoktasi(Vector3.forward * 1000, yon, true);

        Transform h = y.Hedef;
        hedefNoktasi.gameObject.SetActive(h != null);
        if (h != null) hedefNoktasi.anchoredPosition = HaritaNoktasi(h.position - p, yon, true);
    }

    // Dünyadaki fark -> harita üzerindeki konum (piksel), istenirse çemberin kenarına kırpılır
    Vector2 HaritaNoktasi(Vector3 fark, float yon, bool kenaraYapis)
    {
        Vector3 yerel = Quaternion.Euler(0, -yon, 0) * fark;
        Vector2 n = new Vector2(yerel.x, yerel.z) / alan * yaricap;
        float sinir = yaricap * 0.86f;
        if (kenaraYapis && n.magnitude > sinir) n = n.normalized * sinir;
        return n;
    }

    void OnDestroy()
    {
        if (doku != null) doku.Release();
        if (kam != null) Destroy(kam.gameObject);
    }
}
