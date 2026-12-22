using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Amirin verdiği kontrol listesinin tam ekran hali.
// Mühürlenen konteynerin kutusunu oyuncu kendisi işaretler. Hepsi işaretlenince imza yeri belirir, oyuncu dokununca Eve imzalar.
public class KontrolListesi : MonoBehaviour
{
    [Header("Bağlantılar")]
    public GameObject panel;
    public Button acButonu, kapatButonu;
    public GameObject uyariNoktasi;         // işaretlenmeyi bekleyen mühür varsa butonun köşesinde görünür
    public TMP_Text ipucuYazisi;
    public Image imza;

    [Header("Satırlar (konteynerlerle aynı sırada)")]
    public Button[] kutular;
    public Image[] tikler;

    [Header("Sesler")]
    public AudioSource ses;
    public AudioClip kagitSesi, kalemSesi, tikSesi;     // tik: tok ve oturaklı kalem vuruşu
    public Button imzaButonu;                             // imza yerine dokununca imzalar

    public bool Acik => panel.activeSelf;
    public int Isaretlenen { get; private set; }
    public bool HepsiIsaretli => Isaretlenen == kutular.Length;
    public bool Imzali { get; private set; }
    public bool Tamam => HepsiIsaretli && Imzali;

    bool[] muhurlu, isaretli;
    bool imzaBekliyor;
    Action kapaninca;

    void Awake()
    {
        muhurlu = new bool[kutular.Length];
        isaretli = new bool[kutular.Length];
        for (int i = 0; i < kutular.Length; i++)
        {
            int satir = i;
            kutular[i].onClick.AddListener(() => Isaretle(satir));
            tikler[i].fillAmount = 0;
        }
        imza.fillAmount = 0;
        if (imzaButonu != null) imzaButonu.onClick.AddListener(Imzala);
        acButonu.onClick.AddListener(() => Ac(null));
        kapatButonu.onClick.AddListener(Kapat);
        uyariNoktasi.SetActive(false);
        panel.SetActive(false);
    }

    public void Ac(Action kapanincaCalisacak)
    {
        kapaninca = kapanincaCalisacak;
        panel.SetActive(true);
        ses.PlayOneShot(kagitSesi, 0.5f);
        Ipucu(uyariNoktasi.activeSelf ? "Mühürlediğin konteynerin kutusuna dokun" : "Mühürlediğin konteynerleri buradan işaretleyeceksin");
    }

    public void Kapat()
    {
        panel.SetActive(false);
        ses.PlayOneShot(kagitSesi, 0.3f);
        Action a = kapaninca;
        kapaninca = null;
        a?.Invoke();
    }

    // Konteyner mühürlenince çağrılır: kutusu artık işaretlenebilir
    public void Muhurlendi(int satir)
    {
        muhurlu[satir] = true;
        uyariNoktasi.SetActive(true);
    }

    void Isaretle(int satir)
    {
        if (isaretli[satir]) return;
        if (!muhurlu[satir]) { Ipucu("Bu konteyner henüz mühürlenmedi"); return; }

        isaretli[satir] = true;
        Isaretlenen++;
        uyariNoktasi.SetActive(BekleyenVar());
        StartCoroutine(Tikle(tikler[satir]));

        if (HepsiIsaretli)
        {
            imzaBekliyor = true;
            imza.fillAmount = 1;
            Ipucu("Hepsi işaretlendi. İmzalamak için imza yerine dokun");
        }
        else Ipucu(BekleyenVar() ? "Mühürlediğin konteynerin kutusuna dokun" : "İşaretlendi");
    }

    void Imzala()
    {
        if (!imzaBekliyor || Imzali) return;
        imzaBekliyor = false;
        Imzali = true;
        imza.color = new Color(imza.color.r, imza.color.g, imza.color.b, 1);
        ses.PlayOneShot(kalemSesi, 0.6f);
        StartCoroutine(Ciz(imza, 0.8f, 0));
        Ipucu("Liste tamam, yük sorumlusuna götür");
    }

    // İmzalanmayı beklerken imza soluk soluk yanıp söner
    void Update()
    {
        if (!imzaBekliyor) return;
        Color c = imza.color;
        c.a = 0.12f + 0.2f * (0.5f + 0.5f * Mathf.Sin(Time.time * 4));
        imza.color = c;
    }

    // Tik kalemle hızla çizilir, sonra bastırılmış gibi büyüyüp yerine oturur; sesi tok bir kalem vuruşu
    IEnumerator Tikle(Image tik)
    {
        Transform t0 = tik.transform;
        Vector3 boy = t0.localScale;
        for (float t = 0; t < 1; t += Time.deltaTime / 0.18f) { tik.fillAmount = Mathf.SmoothStep(0, 1, t); yield return null; }
        tik.fillAmount = 1;
        ses.PlayOneShot(tikSesi != null ? tikSesi : kalemSesi, 0.9f);
        for (float t = 0; t < 1; t += Time.deltaTime / 0.22f)
        {
            float s = 1 + 0.35f * Mathf.Sin(t * Mathf.PI) * (1 - t);
            t0.localScale = boy * s;
            yield return null;
        }
        t0.localScale = boy;
    }

    bool BekleyenVar()
    {
        for (int i = 0; i < muhurlu.Length; i++) if (muhurlu[i] && !isaretli[i]) return true;
        return false;
    }

    // Kalemle çiziliyormuş gibi soldan sağa belirir
    IEnumerator Ciz(Image resim, float sure, float gecikme)
    {
        yield return new WaitForSeconds(gecikme);
        for (float t = 0; t < 1; t += Time.deltaTime / sure) { resim.fillAmount = t; yield return null; }
        resim.fillAmount = 1;
    }

    void Ipucu(string yazi) { ipucuYazisi.text = yazi; }

}
