using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

// Oyun açılınca giriş videosu oynar ve son karede bekler.
// Videonun sonundaki "Başlamak için dokunun" yazısı videodan ayrılmış bir katmandır (yama + yazı + ok):
// son karede yazı yavaşça parlayıp söner, ok aşağı yukarı sallanır.
// Müzik kesilmez: video bitmeden videodaki akorun devamı olan döngü (Giris_Muzik) yumuşakça girer.
// Dokununca hafifçe kararır ve ilk sahne açılır. Video bitmeden dokunulursa sona atlanır.
public class GirisEkrani : MonoBehaviour
{
    public VideoPlayer video;
    public Button dokunma;                  // tam ekran, görünmez
    public Image perde;                     // siyah, geçişte kararır
    public string ilkSahne = "Islands";

    [Header("Son kare katmanı")]
    public CanvasGroup sonKatman;           // yazı, süs çizgileri, ok, parıltı (ekranın altına sabit)
    public Graphic yama;                    // isteğe bağlı: videoda yazı varsa üstünü örter (video koordinatında)
    public RectTransform yazi, ok;
    public Graphic yaziGrafik, okGrafik, parilti;
    public float yamaBas = 6.7f, yaziBas = 6.8f;  // videoda yazının belirdiği an

    [Header("Müzik")]
    public AudioSource muzik;               // döngü
    public float muzikDuzeyi = 1f;
    public float gecisSuresi = 1.2f;

    bool bitti, gidiyor, muzikBasladi, yenidenDenendi;
    float videoSes = 1, bitisZamani;
    Vector2 okYeri;

    void Start()
    {
        perde.color = new Color(0, 0, 0, 1);
        sonKatman.alpha = 0;
        if (yama != null) yama.color = new Color(1, 1, 1, 0);
        bitisZamani = Time.unscaledTime;
        okYeri = ok.anchoredPosition;
        video.loopPointReached += _ => SonKarede();
        video.prepareCompleted += _ => { video.Play(); StartCoroutine(Ac()); };
        video.Prepare();
        dokunma.onClick.AddListener(Dokundu);
    }

    IEnumerator Ac()
    {
        for (float t = 1; t > 0; t -= Time.unscaledDeltaTime / 0.6f) { perde.color = new Color(0, 0, 0, t); yield return null; }
        perde.color = new Color(0, 0, 0, 0);
        perde.raycastTarget = false;
    }

    void Update()
    {
        float genel = Ayarlar.Genel;

        // Güvenlik: video takılırsa yeniden dene, yine açılmazsa doğrudan "dokunun" ekranına geç
        float gecen = Time.unscaledTime - bitisZamani;
        if (!bitti && !video.isPlaying)
        {
            if (gecen > 3f && !yenidenDenendi) { yenidenDenendi = true; video.Play(); }
            if (gecen > 9f) { SonKarede(); perde.color = new Color(0, 0, 0, 0); perde.raycastTarget = false; }
        }

        // Video bitmeden müzik döngüsü girer, video sesi çekilir
        if (!muzikBasladi && video.isPrepared && video.length > 0 && video.time > video.length - gecisSuresi) MuzikBaslat();
        if (muzikBasladi && !gidiyor)
        {
            videoSes = Mathf.MoveTowards(videoSes, 0, Time.unscaledDeltaTime / gecisSuresi);
            muzik.volume = Mathf.MoveTowards(muzik.volume, muzikDuzeyi, Time.unscaledDeltaTime / gecisSuresi);
        }
        if (video.audioTrackCount > 0) video.SetDirectAudioVolume(0, videoSes * genel);

        // Videodaki yazı belirirken üstü örtülür, yerine bizim hareketli yazımız gelir
        double vt = bitti ? 999 : video.time;
        if (yama != null) yama.color = new Color(1, 1, 1, Mathf.Clamp01((float)(vt - yamaBas) / 0.25f));
        sonKatman.alpha = Mathf.Clamp01((float)(vt - yaziBas) / 0.6f);
        if (sonKatman.alpha <= 0) return;
        float t = Time.unscaledTime - bitisZamani;
        // yazı nefes alır: parlaklık ve çok hafif büyüme
        float nefes = 0.5f + 0.5f * Mathf.Sin(t * 2.4f - Mathf.PI / 2);
        var c = yaziGrafik.color; c.a = Mathf.Lerp(0.5f, 1f, nefes); yaziGrafik.color = c;
        yazi.localScale = Vector3.one * Mathf.Lerp(1f, 1.04f, nefes);
        if (parilti != null) { var p = parilti.color; p.a = Mathf.Lerp(0.15f, 0.75f, nefes); parilti.color = p; }
        // ok aşağı yukarı sallanır
        float sal = Mathf.Abs(Mathf.Sin(t * 2.4f));
        ok.anchoredPosition = okYeri + Vector2.down * sal * ok.rect.height * 0.35f;
        var o = okGrafik.color; o.a = Mathf.Lerp(0.55f, 1f, 1 - sal); okGrafik.color = o;
    }

    void MuzikBaslat()
    {
        muzikBasladi = true;
        if (muzik == null) return;
        muzik.loop = true;
        muzik.volume = 0;
        muzik.Play();
    }

    void SonKarede()
    {
        if (bitti) return;
        bitti = true;
        if (!muzikBasladi) MuzikBaslat();
        if (video.isPrepared && video.frameCount > 0) { video.frame = (long)video.frameCount - 1; video.Pause(); }
    }

    void Dokundu()
    {
        if (gidiyor) return;
        if (!bitti && video.isPrepared && video.time < video.length - 1.2f)
        {
            // Video sürerken dokunmak: sona atla
            video.time = video.length - 1.0;
            return;
        }
        gidiyor = true;
        StartCoroutine(Git());
    }

    // Hafif kararma: perde yarı saydamdan siyaha kısa sürede iner, müzik kısılır
    IEnumerator Git()
    {
        perde.raycastTarget = true;
        float m0 = muzik != null ? muzik.volume : 0, v0 = videoSes;
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.7f)
        {
            float e = t * t * (3 - 2 * t);
            perde.color = new Color(0, 0, 0, e);
            if (muzik != null) muzik.volume = m0 * (1 - e);
            videoSes = v0 * (1 - e);
            yield return null;
        }
        perde.color = Color.black;
        SceneManager.LoadScene(ilkSahne);
    }
}
