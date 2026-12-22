using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;
using Dokunus = UnityEngine.InputSystem.EnhancedTouch.Touch;

// Masadaki haritanın tam ekran hali.
// Tek parmakla kaydırılır (ScrollRect), iki parmakla ya da +/- butonlarıyla yakınlaştırılır.
public class HaritaPaneli : MonoBehaviour
{
    [Header("Bağlantılar")]
    public GameObject panel;
    public ScrollRect kaydirma;
    public RectTransform harita;          // büyüyüp küçülen resim
    public Button kapatButonu, yakinButonu, uzakButonu;
    public Transform oyuncu;
    public RectTransform oyuncuIsareti;

    [Header("İşaretler (sıraları aynı olmalı)")]
    public Etkilesim[] hedefler;          // dünyadaki obje
    public RectTransform[] isaretler;     // haritadaki X

    [Header("Haritanın gösterdiği alan (dünya x ve z)")]
    public Vector2 dunyaMerkezi = new Vector2(587, 585);
    public Vector2 dunyaBoyutu = new Vector2(150, 100);

    [Header("Yakınlaştırma")]
    public float enBuyuk = 3.5f;

    public bool Acik => panel.activeSelf;
    public float Olcek { get; private set; } = 1;

    Vector2 ilkBoyut;
    System.Action kapaninca;

    void Awake()
    {
        ilkBoyut = harita.sizeDelta;
        kapatButonu.onClick.AddListener(Kapat);
        yakinButonu.onClick.AddListener(() => Yakinlastir(1.4f));
        uzakButonu.onClick.AddListener(() => Yakinlastir(1 / 1.4f));
        panel.SetActive(false);
    }

    void OnEnable()  { EnhancedTouchSupport.Enable(); }
    void OnDisable() { EnhancedTouchSupport.Disable(); }

    public void Ac(bool isaretleriGoster, System.Action kapanincaCalisacak = null)
    {
        kapaninca = kapanincaCalisacak;
        panel.SetActive(true);
        Olcek = 1;
        harita.sizeDelta = ilkBoyut;
        harita.anchoredPosition = Vector2.zero;

        for (int i = 0; i < hedefler.Length; i++)
        {
            // Toplanan obje yok edildiği için hedefi boş olan işaret gizlenir
            bool goster = isaretleriGoster && hedefler[i] != null && GorevTemeli.Ornek.HaritadaMi(hedefler[i].tur);
            isaretler[i].gameObject.SetActive(goster);
            if (goster) Yerlestir(isaretler[i], hedefler[i].transform.position);
        }

        Yerlestir(oyuncuIsareti, oyuncu.position);
        oyuncuIsareti.localRotation = Quaternion.Euler(0, 0, -oyuncu.eulerAngles.y);
    }

    public void Kapat()
    {
        panel.SetActive(false);
        System.Action a = kapaninca;
        kapaninca = null;
        a?.Invoke();
    }

    // Dünyadaki (x, z) konumunu haritada 0-1 arası orana çevirir.
    // Anchor kullandığımız için harita büyüse de işaret doğru yerde ve aynı boyda kalır.
    void Yerlestir(RectTransform isaret, Vector3 dunya)
    {
        Vector2 oran = new Vector2(
            (dunya.x - dunyaMerkezi.x) / dunyaBoyutu.x + 0.5f,
            (dunya.z - dunyaMerkezi.y) / dunyaBoyutu.y + 0.5f);
        isaret.anchorMin = isaret.anchorMax = oran;
        isaret.anchoredPosition = Vector2.zero;
    }

    void Update()
    {
        if (!Acik) return;

        // Bilgisayarda fare tekerleği
        if (Mouse.current != null)
        {
            float teker = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(teker) > 0.01f) Yakinlastir(teker > 0 ? 1.1f : 1 / 1.1f);
        }

        // Telefonda iki parmak: parmaklar arası mesafe ne kadar değiştiyse o kadar büyüt
        bool ikiParmak = Dokunus.activeTouches.Count >= 2;
        kaydirma.enabled = !ikiParmak;
        if (!ikiParmak) return;

        Dokunus a = Dokunus.activeTouches[0], b = Dokunus.activeTouches[1];
        float simdi = Vector2.Distance(a.screenPosition, b.screenPosition);
        float once = Vector2.Distance(a.screenPosition - a.delta, b.screenPosition - b.delta);
        if (once > 1) Yakinlastir(simdi / once);
    }

    public void Yakinlastir(float kat)
    {
        float yeni = Mathf.Clamp(Olcek * kat, 1, enBuyuk);
        harita.sizeDelta = ilkBoyut * yeni;
        harita.anchoredPosition *= yeni / Olcek;   // ekranın ortası sabit kalsın
        Olcek = yeni;
    }
}
