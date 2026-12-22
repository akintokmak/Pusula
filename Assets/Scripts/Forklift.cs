using System;
using System.Collections;
using UnityEngine;

// Forklift'in işi: kamyon yanaşınca palet yığınlarını sırayla alır, kamyonun kasasına koyar, yerine döner.
public class Forklift : MonoBehaviour
{
    [Serializable] public class Yigin { public Transform[] paletler; }

    public Arac arac;
    public Kamyon kamyon;
    public Transform catal;                 // yukarı aşağı giden parça
    public Yigin[] yiginlar;
    public float paletUzakligi = 1.5f;      // çatala binen paletin ortası, köke göre
    public float hiz = 2.6f;

    public int Yuklenen { get; private set; }

    const float Yerde = -0.12f;             // çatalın palete girdiği yükseklik (0 = duruşu)
    const float PaletBoyu = 1.75f;

    Transform yuk;                          // çatalla birlikte yükselen görünmez tutucu
    Vector3 catalIlk;
    float yukseklik;
    Transform kasadakiler;                  // son konan yığından önceki paletler
    bool itiyor;

    void Awake()
    {
        catalIlk = catal.localPosition;
        yuk = new GameObject("Yuk").transform;
        yuk.SetParent(transform, false);
    }

    IEnumerator Start()
    {
        Vector3 parkYeri = transform.position;
        yield return new WaitUntil(() => kamyon.Yanasti);

        // Kamyon batıya bakar, forklift yüke doğudan gelir
        Vector3 kasaUcu = kamyon.transform.TransformPoint(0, 0, kamyon.kasaUcu);
        float serit = kasaUcu.z;
        kasadakiler = new GameObject("Kasadakiler").transform;
        kasadakiler.SetParent(kamyon.transform, false);

        for (int i = 0; i < yiginlar.Length; i++)
        {
            Transform[] paletler = yiginlar[i].paletler;
            Vector3 yer = paletler[0].GetComponent<Renderer>().bounds.center;
            yer.y = 0;

            // Yığına yanaş, çatalı altına sok, kaldır
            yield return Kaldir(Yerde);
            Vector3 alma = yer + Vector3.forward * paletUzakligi;
            if (i == 0) yield return arac.Git(1.2f, false, alma);
            else yield return arac.Git(hiz, false, new Vector3(yer.x + 4, 0, serit), new Vector3(yer.x + 1.2f, 0, serit - 1.2f), new Vector3(yer.x, 0, serit - 4), alma + Vector3.forward * 1.5f, alma);
            foreach (Transform p in paletler) p.SetParent(yuk, true);
            yield return Kaldir(0.15f);

            // Geri geri şeride çık, kamyonun arkasına gel
            yield return arac.Git(hiz, true, alma + Vector3.forward * 1.5f, new Vector3(yer.x, 0, serit - 4), new Vector3(yer.x + 1.2f, 0, serit - 1.2f), new Vector3(yer.x + 4, 0, serit), new Vector3(yer.x + 5, 0, serit));
            yield return arac.Git(hiz, false, new Vector3(kasaUcu.x + 3.6f, 0, serit));
            yield return Kaldir(kamyon.kasaZemini + 0.06f + Yerde);

            // Kasaya sür, bırak. Önceki paletleri içeri iter.
            itiyor = true;
            yield return arac.Git(0.8f, false, new Vector3(kasaUcu.x + paletUzakligi - 0.95f, 0, serit));
            itiyor = false;
            yield return Kaldir(kamyon.kasaZemini + Yerde);
            foreach (Transform p in paletler) p.SetParent(kasadakiler, true);
            Yuklenen++;
            yield return arac.Git(1.5f, true, new Vector3(kasaUcu.x + 3.6f, 0, serit));
            StartCoroutine(Kaldir(0));
            float geriX = i + 1 < yiginlar.Length ? yiginlar[i + 1].paletler[0].GetComponent<Renderer>().bounds.center.x : parkYeri.x;
            yield return arac.Git(hiz, true, new Vector3(geriX + 5, 0, serit));
        }

        yield return arac.Git(hiz, false, new Vector3(parkYeri.x + 4, 0, serit), new Vector3(parkYeri.x + 1.2f, 0, serit - 1.2f), new Vector3(parkYeri.x, 0, serit - 4), parkYeri);
        kamyon.KapaklariCevir();
    }

    void Update()
    {
        // Yeni yığın kasaya girerken öncekileri önünde iter
        if (!itiyor || kasadakiler.childCount == 0) return;
        float enArka = float.MaxValue;
        foreach (Transform p in kasadakiler)
            enArka = Mathf.Min(enArka, kamyon.transform.InverseTransformPoint(p.GetComponent<Renderer>().bounds.center).z);
        float yeni = kamyon.transform.InverseTransformPoint(transform.TransformPoint(0, 0, paletUzakligi)).z;
        if (yeni + PaletBoyu > enArka) kasadakiler.localPosition += Vector3.forward * (yeni + PaletBoyu - enArka);
    }

    IEnumerator Kaldir(float hedef)
    {
        while (!Mathf.Approximately(yukseklik, hedef))
        {
            yukseklik = Mathf.MoveTowards(yukseklik, hedef, 0.6f * Time.deltaTime);
            catal.localPosition = catalIlk + catal.parent.InverseTransformVector(Vector3.up * yukseklik);
            yuk.localPosition = Vector3.up * yukseklik;
            yield return null;
        }
    }
}
