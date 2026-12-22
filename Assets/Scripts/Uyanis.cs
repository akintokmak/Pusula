using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

// Eve'in masada uyanması (FPS). Hepsi kameranın gözünden:
// masada uyuyor (yavaş nefes), gemi düdüğüyle irkiliyor (gözler birden açılır, baş sarsılarak kalkar),
// şaşkınca sağa sola bakıyor, masaya bakıyor, esneyip geriniyor, sonra kapıya ve pencereye bakıyor.
// Kameranın durakları sahnedeki boş objelerdir, yerleri değiştirilerek sahne ayarlanır.
public class Uyanis : MonoBehaviour
{
    [Serializable]
    public struct Durak
    {
        public Transform yer;
        public float sure;          // bu durağa gelme süresi
        public float bekleme;       // geldikten sonra durma süresi
    }

    public CinemachineCamera kamera;
    public Durak[] duraklar;        // 0 uyuyor, 1 irkilip doğrulur, 2 masaya bakar, sonrakiler sırayla

    [Header("Göz kapakları")]
    public RectTransform ustKapak;
    public RectTransform altKapak;

    [Header("Ses (isteğe bağlı)")]
    public AudioSource ses;
    public AudioClip esnemeSesi;
    public Action dudukCal;         // irkilme anında çalınır (LimanYoneticisi bağlar)

    [Header("Ayar")]
    public float uykuSuresi = 1.6f;
    public float tepkiGecikmesi = 0.22f;    // düdükten irkilmeye kadar

    Vector3 tabanYer;
    Quaternion tabanDonus;

    public IEnumerator Oynat()
    {
        kamera.Priority = 30;
        Taban(duraklar[0].yer.position, duraklar[0].yer.rotation);
        GozuAyarla(0);

        // Uyku: karanlık, yavaş nefes
        for (float t = 0; t < uykuSuresi; t += Time.deltaTime)
        {
            Uygula(new Vector3(0, Mathf.Sin(t * 2.2f) * 0.012f, 0), Vector3.zero);
            yield return null;
        }

        // Düdük: kısa bir an sonra irkilme
        dudukCal?.Invoke();
        yield return new WaitForSeconds(tepkiGecikmesi);
        yield return Irkil();

        // Şaşkın şaşkın sağa sola bakar, arada gözlerini kırpar
        yield return Bak(new Vector3(0, -38, 0), 0.22f, 0.3f);
        yield return Kirp(0.12f);
        yield return Bak(new Vector3(-4, 42, 0), 0.3f, 0.35f);
        yield return Bak(Vector3.zero, 0.25f, 0.15f);
        yield return Kirp(0.1f);
        yield return Kirp(0.1f);

        // Masaya bakar
        yield return Git(duraklar[1].yer, duraklar[2].yer, duraklar[2].sure);
        yield return new WaitForSeconds(duraklar[2].bekleme);

        // Esner ve gerinir
        yield return Esne();

        // Kalan duraklar: kapı, pencere
        for (int i = 3; i < duraklar.Length; i++)
        {
            yield return Git(duraklar[i - 1].yer, duraklar[i].yer, duraklar[i].sure);
            yield return new WaitForSeconds(duraklar[i].bekleme);
        }
    }

    // Uyanma kamerası bırakılır, sıradaki kamera (FPS) görüntüyü alır
    public void Birak() { kamera.Priority = -10; }

    // Gözler bir anda açılır, baş masadan fırlar, biraz fazla kalkıp geri oturur, sarsıntıyla titrer
    IEnumerator Irkil()
    {
        Transform a = duraklar[0].yer, b = duraklar[1].yer;
        const float sure = 0.32f;
        for (float t = 0; t < 1; t += Time.deltaTime / sure)
        {
            GozuAyarla(Mathf.Clamp01(t * 3));                   // ilk üçte birde gözler açılır
            float o = GeriTasma(t);
            Taban(Vector3.LerpUnclamped(a.position, b.position, o), Quaternion.SlerpUnclamped(a.rotation, b.rotation, o));
            Uygula(Vector3.zero, Sarsinti(t, 3.5f));
            yield return null;
        }
        GozuAyarla(1);
        Taban(b.position, b.rotation);

        // Kalp çarpıntısı gibi sönen titreme
        for (float t = 0; t < 1; t += Time.deltaTime / 0.5f)
        {
            Uygula(new Vector3(0, -0.015f * Mathf.Sin(t * Mathf.PI), 0), Sarsinti(t, 2f * (1 - t)));
            yield return null;
        }
        Uygula(Vector3.zero, Vector3.zero);
        yield return new WaitForSeconds(duraklar[1].bekleme * 0.5f);
    }

    // Esneme: baş geriye yaslanır, gözler yarı kapanır, gerinirken titrer, sonra iki kez kırpar
    IEnumerator Esne()
    {
        if (ses != null && esnemeSesi != null) ses.PlayOneShot(esnemeSesi, 0.6f);
        Vector3 geri = new Vector3(-24, 0, 3), yukari = new Vector3(0, 0.05f, -0.04f);
        for (float t = 0; t < 1; t += Time.deltaTime / 1.1f)
        {
            float o = Mathf.SmoothStep(0, 1, t);
            Uygula(yukari * o, geri * o);
            GozuAyarla(1 - 0.62f * o);
            yield return null;
        }
        for (float t = 0; t < 1; t += Time.deltaTime / 0.7f)
        {
            Uygula(yukari, geri + Sarsinti(t, 0.8f));
            yield return null;
        }
        for (float t = 0; t < 1; t += Time.deltaTime / 0.8f)
        {
            float o = 1 - Mathf.SmoothStep(0, 1, t);
            Uygula(yukari * o, geri * o);
            GozuAyarla(1 - 0.62f * o);
            yield return null;
        }
        Uygula(Vector3.zero, Vector3.zero);
        yield return Kirp(0.12f);
        yield return Kirp(0.12f);
    }

    // Tabana göre baş çevirme (açı farkı), gidip bekler
    IEnumerator Bak(Vector3 aci, float sure, float bekle)
    {
        Quaternion bas = kamera.transform.rotation, son = tabanDonus * Quaternion.Euler(aci);
        for (float t = 0; t < 1; t += Time.deltaTime / sure)
        {
            kamera.transform.rotation = Quaternion.Slerp(bas, son, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
        kamera.transform.rotation = son;
        yield return new WaitForSeconds(bekle);
    }

    IEnumerator Kirp(float sure)
    {
        yield return Goz(1, 0.05f, sure * 0.5f);
        yield return Goz(0.05f, 1, sure * 0.5f);
    }

    IEnumerator Git(Transform nereden, Transform nereye, float sure)
    {
        for (float t = 0; t < 1; t += Time.deltaTime / sure)
        {
            float o = Mathf.SmoothStep(0, 1, t);
            Taban(Vector3.Lerp(nereden.position, nereye.position, o), Quaternion.Slerp(nereden.rotation, nereye.rotation, o));
            Uygula(Vector3.zero, Vector3.zero);
            yield return null;
        }
        Taban(nereye.position, nereye.rotation);
        Uygula(Vector3.zero, Vector3.zero);
    }

    IEnumerator Goz(float bas, float son, float sure)
    {
        for (float t = 0; t < 1; t += Time.deltaTime / sure)
        {
            GozuAyarla(Mathf.SmoothStep(bas, son, t));
            yield return null;
        }
        GozuAyarla(son);
    }

    void Taban(Vector3 yer, Quaternion donus) { tabanYer = yer; tabanDonus = donus; }

    // Taban duruşun üstüne kafa hareketi: konum farkı (kameranın kendi eksenlerinde) ve açı farkı
    void Uygula(Vector3 konum, Vector3 aci)
    {
        kamera.transform.SetPositionAndRotation(tabanYer + tabanDonus * konum, tabanDonus * Quaternion.Euler(aci));
    }

    // Hızlı başlayıp hedefi biraz geçen, sonra geri oturan eğri
    static float GeriTasma(float t)
    {
        const float s = 1.9f;
        t -= 1;
        return t * t * ((s + 1) * t + s) + 1;
    }

    static Vector3 Sarsinti(float t, float guc)
    {
        float z = Time.time * 38;
        return new Vector3(Mathf.PerlinNoise(z, 0.3f) - 0.5f, Mathf.PerlinNoise(0.7f, z) - 0.5f, Mathf.PerlinNoise(z, z * 0.5f) - 0.5f) * 2 * guc;
    }

    // 0 = kapalı, 1 = açık. Kapaklar ekranın üst ve alt yarısını örter, açıldıkça kenara çekilir.
    void GozuAyarla(float aciklik)
    {
        ustKapak.localScale = altKapak.localScale = new Vector3(1, 1 - aciklik, 1);
        ustKapak.gameObject.SetActive(aciklik < 1);
        altKapak.gameObject.SetActive(aciklik < 1);
    }
}
