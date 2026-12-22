using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Bir aracı verilen noktalardan geçen yumuşak bir yolda sürer (kamyon ve forklift ortak).
// Aracın kökü dönmeyen aksının altındadır: yolun yönü aracın yönü olur, öbür aksın tekerleri viraja kırılır.
public class Arac : MonoBehaviour
{
    public float aksArasi = 6.7f;           // direksiyonlu aksın köke uzaklığı (forklift'te arkada, yani eksi)
    public float onUc = 8.7f;               // aracın burnu ve kuyruğu, köke göre
    public float arkaUc = -2.8f;
    public float yarimGenislik = 1.5f;
    public float ivme = 2;

    [Header("Tekerler")]
    public Transform[] sabitTekerler;
    public Transform[] direksiyonluTekerler;
    public float tekerYaricapi = 0.6f;

    [Header("Bağlantılar")]
    public Transform oyuncu;                // yolundaysa durup bekler
    public AudioSource motor;
    public float rolanti = 0.85f;           // dururken motor sesinin tonu, hızlandıkça incelir
    public float hizTonu = 0.06f;

    public float Hiz { get; private set; }

    readonly List<Vector3> yol = new List<Vector3>();   // sık aralıklı noktalar
    Quaternion[] sabitIlk, direksiyonIlk;
    Vector3[] sabitMerkez, direksiyonMerkez, sabitKonum, direksiyonKonum;    // araca göre: tekerin ortası ve ilk yeri
    float donus;                                        // tekerlerin dönme açısı
    float kirmaAcisi;                                   // direksiyonun o anki açısı (yumuşatılmış)
    public float enFazlaKirma = 32;

    void Awake()
    {
        sabitIlk = IlkDonusler(sabitTekerler);
        direksiyonIlk = IlkDonusler(direksiyonluTekerler);
        Merkezler(sabitTekerler, out sabitMerkez, out sabitKonum);
        Merkezler(direksiyonluTekerler, out direksiyonMerkez, out direksiyonKonum);
    }

    // Bazı modellerde tekerin dönme noktası ortasında değil: döndürünce teker yerinden kayar.
    // Bu yüzden teker, görüntüsünün ortası etrafında döndürülür.
    void Merkezler(Transform[] tekerler, out Vector3[] merkez, out Vector3[] konum)
    {
        merkez = new Vector3[tekerler.Length];
        konum = new Vector3[tekerler.Length];
        for (int i = 0; i < tekerler.Length; i++)
        {
            konum[i] = transform.InverseTransformPoint(tekerler[i].position);
            merkez[i] = konum[i];
            var rs = tekerler[i].GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) continue;
            Bounds b = rs[0].bounds;
            foreach (Renderer r in rs) b.Encapsulate(r.bounds);
            merkez[i] = transform.InverseTransformPoint(b.center);
        }
    }

    void TekeriKoy(Transform teker, Quaternion yerelDonus, Quaternion ilk, Vector3 merkez, Vector3 konum)
    {
        Quaternion fark = yerelDonus * ilk * Quaternion.Inverse(ilk);
        teker.SetPositionAndRotation(transform.TransformPoint(merkez + fark * (konum - merkez)), transform.rotation * yerelDonus * ilk);
    }

    Quaternion[] IlkDonusler(Transform[] tekerler)
    {
        var ilk = new Quaternion[tekerler.Length];
        for (int i = 0; i < ilk.Length; i++) ilk[i] = Quaternion.Inverse(transform.rotation) * tekerler[i].rotation;
        return ilk;
    }

    // Noktalardan geçerek son noktada durur. "geri" ise kuyruğu önde gider.
    public IEnumerator Git(float enHizli, bool geri, params Vector3[] noktalar)
    {
        YoluKur(noktalar, geri);
        float toplam = (yol.Count - 1) * Adim, gidilen = 0;
        Hiz = 0;

        while (gidilen < toplam - 0.01f)
        {
            // Virajda ve sona yaklaşınca yavaşlar, önüne oyuncu çıkınca durur
            float viraj = Mathf.Abs(Viraj(gidilen + Hiz, geri)) + 0.01f;
            float hedefHiz = Mathf.Min(enHizli, Mathf.Sqrt(2 * ivme * (toplam - gidilen)) + 0.05f, Mathf.Sqrt(2.5f / viraj));
            if (OyuncuOnumde(geri)) hedefHiz = 0;
            Hiz = Mathf.MoveTowards(Hiz, hedefHiz, (hedefHiz < Hiz ? 4 : 1) * ivme * Time.deltaTime);
            gidilen = Mathf.Min(gidilen + Hiz * Time.deltaTime, toplam);
            Yerlestir(gidilen, geri);
            yield return null;
        }
        Hiz = 0;

        // Durunca direksiyon düzelir: yolun ucunda yön hesabı güvenilmez, tekerler yamuk kalmasın
        for (float t = 0; t < 0.6f; t += Time.deltaTime)
        {
            kirmaAcisi = Mathf.MoveTowards(kirmaAcisi, 0, 90 * Time.deltaTime);
            Tekerler();
            yield return null;
        }
        kirmaAcisi = 0;
        Tekerler();
    }

    void Update()
    {
        if (motor != null) motor.pitch = Mathf.Lerp(motor.pitch, rolanti + Hiz * hizTonu, 3 * Time.deltaTime);
    }

    // ---------- Yol ----------

    const float Adim = 0.1f;        // yol noktaları arası, metre

    // Catmull-Rom eğrisi: bütün noktalardan geçer, köşe yapmaz
    void YoluKur(Vector3[] noktalar, bool geri)
    {
        var p = new List<Vector3> { transform.position };
        p.AddRange(noktalar);
        Vector3 ilkYon = geri ? -transform.forward : transform.forward;
        p.Insert(0, p[0] - ilkYon * Vector3.Distance(p[0], p[1]));
        p.Add(2 * p[p.Count - 1] - p[p.Count - 2]);

        yol.Clear();
        yol.Add(p[1]);
        float artan = 0;
        Vector3 onceki = p[1];
        for (int i = 1; i < p.Count - 2; i++)
            for (int k = 1; k <= 200; k++)
            {
                Vector3 yeni = Egri(p[i - 1], p[i], p[i + 1], p[i + 2], k / 200f);
                artan += Vector3.Distance(onceki, yeni);
                if (artan >= Adim) { yol.Add(yeni); artan -= Adim; }
                onceki = yeni;
            }
    }

    static Vector3 Egri(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
    {
        return 0.5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t);
    }

    Vector3 Nokta(float uzaklik)
    {
        float x = Mathf.Clamp(uzaklik / Adim, 0, yol.Count - 1.001f);
        int i = (int)x;
        return Vector3.Lerp(yol[i], yol[i + 1], x - i);
    }

    Quaternion Yon(float uzaklik, bool geri)
    {
        Vector3 d = Nokta(uzaklik + 0.4f) - Nokta(uzaklik - 0.4f);
        return Quaternion.LookRotation(geri ? -d : d);
    }

    // Yol burada ne kadar kıvrılıyor? (metrede radyan)
    float Viraj(float uzaklik, bool geri)
    {
        return Mathf.DeltaAngle(Yon(uzaklik - 0.5f, geri).eulerAngles.y, Yon(uzaklik + 0.5f, geri).eulerAngles.y) * Mathf.Deg2Rad;
    }

    void Yerlestir(float uzaklik, bool geri)
    {
        transform.SetPositionAndRotation(Nokta(uzaklik), Yon(uzaklik, geri));

        // Tekerler: gidilen yol kadar döner, viraj kadar kırılır
        float ileri = geri ? -1 : 1;
        donus += ileri * Hiz * Time.deltaTime / tekerYaricapi * Mathf.Rad2Deg;
        float kirma = Mathf.Atan(aksArasi * Viraj(uzaklik, geri) * ileri) * Mathf.Rad2Deg;
        // Yolun son metresinde eğri uzatılmış noktalara dayanır: kırma açısı orada sıfıra çekilir
        float kalan = (yol.Count - 1) * Adim - uzaklik;
        if (kalan < 1.5f || float.IsNaN(kirma)) kirma *= Mathf.Clamp01(kalan / 1.5f);
        kirma = Mathf.Clamp(float.IsNaN(kirma) ? 0 : kirma, -enFazlaKirma, enFazlaKirma);
        kirmaAcisi = Mathf.MoveTowards(kirmaAcisi, kirma, 120 * Time.deltaTime);
        Tekerler();
    }

    void Tekerler()
    {
        float kirma = kirmaAcisi;
        Quaternion yuvarlanma = Quaternion.Euler(donus, 0, 0);
        for (int i = 0; i < sabitTekerler.Length; i++)
            TekeriKoy(sabitTekerler[i], yuvarlanma, sabitIlk[i], sabitMerkez[i], sabitKonum[i]);
        for (int i = 0; i < direksiyonluTekerler.Length; i++)
            TekeriKoy(direksiyonluTekerler[i], Quaternion.Euler(0, kirma, 0) * yuvarlanma, direksiyonIlk[i], direksiyonMerkez[i], direksiyonKonum[i]);
    }

    bool OyuncuOnumde(bool geri)
    {
        Vector3 o = transform.InverseTransformPoint(oyuncu.position);
        if (Mathf.Abs(o.x) > yarimGenislik + 0.5f) return false;
        return geri ? o.z < arkaUc + 1 && o.z > arkaUc - 2.5f : o.z > onUc - 1 && o.z < onUc + 3.5f;
    }
}
