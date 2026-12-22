using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Alttaki konuşma kutusu. Yazı harf harf gelir.
// Ekrana bir kez dokununca yazı tamamlanır, bir daha dokununca sıradaki söze geçer.
// Sor() ile oyuncuya seçenekler sunulur (karşıdakine soru sormak gibi).
public class KonusmaPaneli : MonoBehaviour
{
    [Serializable]
    public struct Satir
    {
        public string kim;
        public string soz;
        public Satir(string kim, string soz) { this.kim = kim; this.soz = soz; }
    }

    [Header("Bağlantılar")]
    public GameObject panel;
    public Button dokunmaAlani;
    public TMP_Text isimYazisi;
    public TMP_Text sozYazisi;
    public float harfSuresi = 0.025f;

    [Header("Seçenekler (sorular)")]
    public GameObject secenekPaneli;
    public Button[] secenekler;

    [Header("Konuşma sesi (yazı akarken çalar)")]
    public AudioSource konusmaSesi;
    public float eveTonu = 1.2f, kaptanTonu = 0.9f, korsanTonu = 0.78f;   // büyük sayı = ince ses

    public bool Acik => panel.activeSelf || secenekPaneli.activeSelf;

    Satir[] satirlar;
    int sira;
    bool yaziliyor;
    Action bitince;

    void Awake()
    {
        dokunmaAlani.onClick.AddListener(Ilerle);
        panel.SetActive(false);
        secenekPaneli.SetActive(false);
        for (int i = 0; i < secenekler.Length; i++)
        {
            int sira = i;
            secenekler[i].onClick.AddListener(() => Sec(sira));
        }
    }

    // Konuşmayı açar. Son söz de geçilince "bitince" çalışır.
    public void Baslat(Satir[] yeniSatirlar, Action bitinceCalisacak)
    {
        satirlar = yeniSatirlar;
        bitince = bitinceCalisacak;
        sira = 0;
        panel.SetActive(true);
        StartCoroutine(Yaz());
    }

    // Seçenekleri gösterir, oyuncu birine dokununca "secildi" o seçeneğin sırasıyla çalışır
    public void Sor(string[] yazilar, Action<int> secildi)
    {
        secim = secildi;
        for (int i = 0; i < secenekler.Length; i++)
        {
            secenekler[i].gameObject.SetActive(i < yazilar.Length);
            if (i < yazilar.Length) secenekler[i].GetComponentInChildren<TMP_Text>().text = yazilar[i];
        }
        secenekPaneli.SetActive(true);
    }

    void Sec(int sira)
    {
        secenekPaneli.SetActive(false);
        Action<int> a = secim;
        secim = null;
        a?.Invoke(sira);
    }

    Action<int> secim;

    public void Ilerle()
    {
        if (!Acik) return;
        StopAllCoroutines();
        konusmaSesi.Stop();

        if (yaziliyor)   // yazı bitmeden dokunuldu: hepsini göster
        {
            sozYazisi.maxVisibleCharacters = int.MaxValue;
            yaziliyor = false;
            return;
        }

        sira++;
        if (sira < satirlar.Length) { StartCoroutine(Yaz()); return; }

        panel.SetActive(false);
        bitince?.Invoke();
    }

    IEnumerator Yaz()
    {
        yaziliyor = true;
        isimYazisi.text = satirlar[sira].kim;
        sozYazisi.text = satirlar[sira].soz;
        SesiBaslat(satirlar[sira].kim);
        for (int i = 0; i <= satirlar[sira].soz.Length; i++)
        {
            sozYazisi.maxVisibleCharacters = i;
            yield return new WaitForSeconds(harfSuresi);
        }
        sozYazisi.maxVisibleCharacters = int.MaxValue;
        konusmaSesi.Stop();
        yaziliyor = false;
    }

    // Tek ses dosyası var: kim konuşuyorsa tonu değişir, her söz kaydın başka bir yerinden başlar
    void SesiBaslat(string kim)
    {
        konusmaSesi.pitch = kim == "Eve" ? eveTonu : kim == "Kaptan" || kim.Contains("Denizci") ? kaptanTonu : korsanTonu;
        konusmaSesi.Play();
        konusmaSesi.time = UnityEngine.Random.Range(0, konusmaSesi.clip.length * 0.8f);
    }
}
