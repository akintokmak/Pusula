using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Oyun ayarları: ses düzeyleri, tuş boyutu, grafik kalitesi, ana menü ve çıkış.
// Menü "Resources/AyarlarMenusu" prefabıdır; oyun açılınca bir kez yüklenir, sahneler arasında yaşar.
// Değerler telefonda saklanır (PlayerPrefs), her sahne açılınca yeniden uygulanır.
//
// Sesler üç gruba ayrılır:
//   konuşma: konuşma kutusunun sesi ve karakterlerin mırıltısı  → Konuşma × Genel
//   ortam:   sürekli çalan sesler (dalga, gıcırtı, motor, çekiç) → Ortam × Genel
//   efekt:   geri kalan her şey (adım, düğme, kavga)            → Genel
// Yeni çıkan ses kaynakları yarım saniyede bir yakalanır. Bir betik bir kaynağın sesini kendisi değiştirirse
// (ör. selamlaşırken mırıltıyı kısmak) yeni değer o kaynağın tabanı olur.
public class Ayarlar : MonoBehaviour
{
    public static Ayarlar Ornek { get; private set; }

    public static float Genel = 1, Ortam = 1, Konusma = 1, TusBoyutu = 1;
    public static int Kalite = 1;           // 0 düşük, 1 orta, 2 yüksek

    [Header("Bağlantılar")]
    public GameObject panel;
    public Button acButonu;                 // sağ üst köşedeki dişli
    public Slider genelSes, ortamSes, konusmaSes, tusBoyutu;
    public TMP_Text genelYazi, ortamYazi, konusmaYazi, tusYazi;
    public Button[] kaliteButonlari;        // düşük, orta, yüksek
    public Button devamButonu, anaMenuButonu, cikisButonu;
    public Color seciliRenk = new Color(0.91f, 0.75f, 0.43f), seciliOlmayan = new Color(1, 1, 1, 0.06f);

    class Kayit { public float taban, uygulanan; }
    readonly Dictionary<AudioSource, Kayit> sesler = new Dictionary<AudioSource, Kayit>();
    readonly Dictionary<RectTransform, Vector3> tabanBoy = new Dictionary<RectTransform, Vector3>();
    readonly Dictionary<UniversalAdditionalCameraData, bool> asilEfekt = new Dictionary<UniversalAdditionalCameraData, bool>();
    float eskiZaman = 1, sonTarama;

    // Grafik: iki URP ayarı (Mobile, PC) üstünde çözünürlük ve gölge mesafesi değişir.
    UniversalRenderPipelineAsset[] urp;
    float[] asilOlcek, asilGolge;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Yukle()
    {
        if (Ornek != null) return;
        var kalip = Resources.Load<GameObject>("AyarlarMenusu");
        if (kalip == null) return;
        DontDestroyOnLoad(Instantiate(kalip));
    }

    void Awake()
    {
        if (Ornek != null) { Destroy(gameObject); return; }
        Ornek = this;
        Genel = PlayerPrefs.GetFloat("ses_genel", 1);
        Ortam = PlayerPrefs.GetFloat("ses_ortam", 1);
        Konusma = PlayerPrefs.GetFloat("ses_konusma", 1);
        TusBoyutu = PlayerPrefs.GetFloat("tus_boyutu", 1);
        Kalite = Mathf.Clamp(PlayerPrefs.GetInt("kalite3", 1), 0, 2);

        int n = QualitySettings.names.Length;
        urp = new UniversalRenderPipelineAsset[n]; asilOlcek = new float[n]; asilGolge = new float[n];
        for (int i = 0; i < n; i++)
        {
            urp[i] = QualitySettings.GetRenderPipelineAssetAt(i) as UniversalRenderPipelineAsset;
            if (urp[i] != null) { asilOlcek[i] = urp[i].renderScale; asilGolge[i] = urp[i].shadowDistance; }
        }

        genelSes.SetValueWithoutNotify(Genel);
        ortamSes.SetValueWithoutNotify(Ortam);
        konusmaSes.SetValueWithoutNotify(Konusma);
        tusBoyutu.SetValueWithoutNotify(TusBoyutu);
        genelSes.onValueChanged.AddListener(v => { Genel = v; Kaydet(); });
        ortamSes.onValueChanged.AddListener(v => { Ortam = v; Kaydet(); });
        konusmaSes.onValueChanged.AddListener(v => { Konusma = v; Kaydet(); });
        tusBoyutu.onValueChanged.AddListener(v => { TusBoyutu = v; Kaydet(); });
        for (int i = 0; i < kaliteButonlari.Length; i++) { int k = i; kaliteButonlari[i].onClick.AddListener(() => { Kalite = k; Kaydet(); GrafikUygula(); }); }

        acButonu.onClick.AddListener(Ac);
        devamButonu.onClick.AddListener(Kapat);
        anaMenuButonu.onClick.AddListener(() => { Kapat(); SceneManager.LoadScene(0); });
        cikisButonu.onClick.AddListener(Cik);
        panel.SetActive(false);
        SceneManager.sceneLoaded += (s, m) => { sesler.Clear(); tabanBoy.Clear(); asilEfekt.Clear(); DisliGoster(); GrafikUygula(); Uygula(); };
        DisliGoster();
        GrafikUygula();
        Uygula();
    }

    // Giriş ekranında dişli görünmez, ayarlar oyunun içinde açılır
    bool oyunSahnesi;
    void DisliGoster()
    {
        oyunSahnesi = SceneManager.GetActiveScene().name != "Giris";
        acButonu.gameObject.SetActive(oyunSahnesi);
        if (panel.activeSelf && !oyunSahnesi) Kapat();
    }

    public bool Acik => panel.activeSelf;

    void Ac()
    {
        panel.SetActive(true);
        eskiZaman = Time.timeScale;
        Time.timeScale = 0;             // oyun bekler
    }

    void Kapat()
    {
        panel.SetActive(false);
        Time.timeScale = eskiZaman <= 0 ? 1 : eskiZaman;
    }

    void Cik()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Kaydet()
    {
        PlayerPrefs.SetFloat("ses_genel", Genel);
        PlayerPrefs.SetFloat("ses_ortam", Ortam);
        PlayerPrefs.SetFloat("ses_konusma", Konusma);
        PlayerPrefs.SetFloat("tus_boyutu", TusBoyutu);
        PlayerPrefs.SetInt("kalite3", Kalite);
        Uygula();
    }

    void Update()
    {
        // Liste, harita, konuşma, dövüş ya da ara sahne sürerken dişli gizlenir (o ekranların kendi düğmeleri var)
        var g = GorevTemeli.Ornek;
        bool goster = oyunSahnesi && (g == null || !g.Mesgul);
        if (acButonu.gameObject.activeSelf != goster && !panel.activeSelf) acButonu.gameObject.SetActive(goster);

        if (Time.unscaledTime - sonTarama > 0.5f) { sonTarama = Time.unscaledTime; SesleriUygula(); }
    }

    void Uygula()
    {
        AudioListener.volume = Genel;
        SesleriUygula();
        TuslariUygula();

        genelYazi.text = Yuzde(Genel);
        ortamYazi.text = Yuzde(Ortam);
        konusmaYazi.text = Yuzde(Konusma);
        tusYazi.text = Yuzde(TusBoyutu);
        for (int i = 0; i < kaliteButonlari.Length; i++)
        {
            bool secili = i == Kalite;
            kaliteButonlari[i].GetComponent<Image>().color = secili ? seciliRenk : seciliOlmayan;
            var y = kaliteButonlari[i].GetComponentInChildren<TMP_Text>();
            if (y != null) y.color = secili ? new Color(0.043f, 0.102f, 0.18f) : Color.white;
        }
    }

    // ---------- ses ----------
    static bool KonusmaMi(AudioSource s)
    {
        if (s.GetComponent<KonusmaPaneli>() != null) return true;
        if (s.clip == null) return false;
        string a = s.clip.name;
        return a.Contains("Konusma") || a.Contains("Talk");
    }

    void SesleriUygula()
    {
        foreach (AudioSource s in FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            // liman ambiyansı kendi düzeyini Ortam ile ayarlar; giriş müziği yalnız genel sese uyar
            if (s.name == "Ambiyans" || s.transform.IsChildOf(transform) || s.GetComponent<GirisEkrani>() != null) continue;
            float carpan;
            if (KonusmaMi(s)) carpan = Konusma;
            else if (s.loop || s.GetComponent<CekicSesi>() != null) carpan = Ortam;
            else continue;                                                         // efekt: yalnız genel ses

            if (!sesler.TryGetValue(s, out var k)) { k = new Kayit { taban = s.volume }; sesler[s] = k; }
            else if (Mathf.Abs(s.volume - k.uygulanan) > 0.001f)                   // bir betik değiştirdi: yeni taban
                k.taban = s.volume / Mathf.Max(k.taban > 0.0001f ? k.uygulanan / k.taban : 1, 0.001f);
            k.uygulanan = k.taban * carpan;
            s.volume = k.uygulanan;
        }
    }

    // ---------- tuşlar ----------
    void TuslariUygula()
    {
        StarterAssets.TouchscreenInput.TusOlcegi = TusBoyutu;
        foreach (RectTransform r in FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            bool tus = r.name == "EtkilesimButonu" || (r.parent != null && r.parent.name == "KavgaArayuzu" && (r.name == "Vur" || r.name == "Savus"));
            if (!tus) continue;
            if (!tabanBoy.ContainsKey(r)) tabanBoy[r] = r.localScale;
            r.localScale = tabanBoy[r] * TusBoyutu;
        }
    }

    // ---------- grafik ----------
    // Düşük:  %65 çözünürlük, 20 m gölge, görüntü efektleri kapalı, 30 kare/sn
    // Orta:   %85 çözünürlük, 40 m gölge, 60 kare/sn
    // Yüksek: tam çözünürlük, PC ayarı (yumuşak gölge, 4 basamak), 70 m gölge, 60 kare/sn
    void GrafikUygula()
    {
        int seviye = Mathf.Clamp(Kalite == 2 ? 1 : 0, 0, QualitySettings.names.Length - 1);
        if (QualitySettings.GetQualityLevel() != seviye) QualitySettings.SetQualityLevel(seviye, true);
        var a = urp != null && seviye < urp.Length ? urp[seviye] : null;
        if (a != null)
        {
            a.renderScale = Kalite == 0 ? 0.65f : Kalite == 1 ? 0.85f : 1f;
            a.shadowDistance = Kalite == 0 ? 20 : Kalite == 1 ? 40 : 70;
        }
        Application.targetFrameRate = Kalite == 0 ? 30 : 60;
        foreach (var kam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            if (kam.targetTexture != null) continue;
            var ek = kam.GetComponent<UniversalAdditionalCameraData>();
            if (ek == null) continue;
            if (!asilEfekt.ContainsKey(ek)) asilEfekt[ek] = ek.renderPostProcessing;
            ek.renderPostProcessing = asilEfekt[ek] && Kalite > 0;
        }
    }

    // Editörde URP ayar dosyaları oyunda değiştirilince kalıcı olur; çıkarken eski değerlere döndür
    void OnApplicationQuit()
    {
        if (urp == null) return;
        for (int i = 0; i < urp.Length; i++)
            if (urp[i] != null) { urp[i].renderScale = asilOlcek[i]; urp[i].shadowDistance = asilGolge[i]; }
    }

    static string Yuzde(float v) => "%" + Mathf.RoundToInt(v * 100);
}
