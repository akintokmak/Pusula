using System.Collections;
using UnityEngine;

// Adadaki korsanların kendi kendine yaptıkları: sohbet, sarhoş yürüyüş, güvertede yumruk antrenmanı.
// Sohbet ve antrenmanda ikili çalışır: "basla" işaretli olan ikisini birden yönetir.
// Sohbet edenler ve sarhoş konuşmaya girmez: Eve yaklaşınca onu tersler, ekranda kısa bir laf çıkar.
[RequireComponent(typeof(Animator))]
public class KorsanDavranis : MonoBehaviour
{
    public enum Mod { Dur, Sohbet, Sarhos, Antrenman }

    public Mod mod;
    public string durum = "SarhosDurus";    // Dur modunda oynayan animasyon
    public bool elleriArkada;               // kaptan: "Kollar" katmanı açılır, eller arkada birleşir
    public KorsanDavranis esi;              // sohbet ya da antrenman arkadaşı
    public bool basla;                      // ikiliyi bu yönetir
    public float yolUzunlugu = 7f;          // sarhoş, sahnede konduğu yerden baktığı yöne bu kadar yürüyüp geri döner
    public float hiz = 0.84f;               // Drunk Walk klibinin kendi hızı (m/sn)

    public float terslemeMesafesi = 2.3f;

    [Header("Sohbet sesi (konuşma kutusunun sesi, yakından duyulur)")]
    public AudioClip konusmaKlibi;
    public float ton = 0.8f;                // büyük sayı = ince ses
    AudioSource ses;

    [Header("Adım sesi (sarhoş yürürken)")]
    public AudioClip[] adimSesleri;
    public float adimDuzeyi = 0.7f;
    AudioSource adimKaynagi;
    Transform solAyak, sagAyak;
    bool yuruyor, solYerde = true, sagYerde = true;
    float solEnAlt = 9, sagEnAlt = 9;

    Animator an;
    float sonTersleme = -99;
    bool tersliyor;

    static readonly string[] sohbetLaflari =
    {
        "Hey, burası özel sohbet. Yoluna bak!",
        "Kulak misafiri mi oluyorsun? Defol!",
        "Ne dikiliyorsun? Git kaptanına yardım et!",
    };
    static readonly string[] sarhosLaflari =
    {
        "Hık! Çekil yolumdan!",
        "Ne bakıyorsun? Dünya dönüyor, sen de dön git!",
        "Hık... İki tane misin sen? İkiniz de gidin!",
    };

    void Start()
    {
        an = GetComponent<Animator>();
        int kollar = an.GetLayerIndex("Kollar");
        if (kollar >= 0) an.SetLayerWeight(kollar, elleriArkada ? 1 : 0);
        switch (mod)
        {
            case Mod.Dur: an.Play(durum, 0, Random.value); break;
            case Mod.Sohbet: SesHazirla(); if (basla) StartCoroutine(Sohbet()); break;
            case Mod.Sarhos: AdimHazirla(); StartCoroutine(Sarhos()); break;
            case Mod.Antrenman: if (basla) StartCoroutine(Antrenman()); break;
        }
    }

    void AdimHazirla()
    {
        if (adimSesleri == null || adimSesleri.Length == 0) return;
        adimKaynagi = gameObject.AddComponent<AudioSource>();
        adimKaynagi.playOnAwake = false;
        adimKaynagi.spatialBlend = 1;
        adimKaynagi.rolloffMode = AudioRolloffMode.Linear;
        adimKaynagi.minDistance = 1.5f;
        adimKaynagi.maxDistance = 12;
        adimKaynagi.dopplerLevel = 0;
        solAyak = an.GetBoneTransform(HumanBodyBones.LeftFoot);
        sagAyak = an.GetBoneTransform(HumanBodyBones.RightFoot);
    }

    // Animasyon kliplerinde adım olayı yok: ayak kemiği yere inince ses çalınır.
    // Ayağın en alçak yüksekliği yürürken öğrenilir; ona 2,5 cm yaklaşınca "bastı", 6 cm kalkınca "kalktı" sayılır.
    void LateUpdate()
    {
        if (adimKaynagi == null || !yuruyor) return;
        Adim(solAyak, ref solYerde, ref solEnAlt);
        Adim(sagAyak, ref sagYerde, ref sagEnAlt);
    }

    void Adim(Transform ayak, ref bool yerde, ref float enAlt)
    {
        float h = ayak.position.y - transform.position.y;
        enAlt = Mathf.Min(enAlt + 0.02f * Time.deltaTime, h);
        if (yerde && h > enAlt + 0.06f) yerde = false;
        else if (!yerde && h < enAlt + 0.025f)
        {
            yerde = true;
            adimKaynagi.pitch = Random.Range(0.9f, 1.05f);
            adimKaynagi.PlayOneShot(adimSesleri[Random.Range(0, adimSesleri.Length)], adimDuzeyi);
        }
    }

    void SesHazirla()
    {
        if (konusmaKlibi == null) return;
        ses = gameObject.AddComponent<AudioSource>();
        ses.clip = konusmaKlibi;
        ses.loop = true;
        ses.playOnAwake = false;
        ses.spatialBlend = 1;
        ses.rolloffMode = AudioRolloffMode.Linear;
        ses.minDistance = 1.5f;
        ses.maxDistance = 11;
        ses.volume = 0.45f;
        ses.dopplerLevel = 0;
        ses.pitch = ton;
    }

    void Soyle()
    {
        if (ses == null) return;
        ses.pitch = ton * Random.Range(0.95f, 1.05f);
        ses.Play();
        ses.time = Random.Range(0, ses.clip.length * 0.8f);
    }

    void Sus() { if (ses != null) ses.Stop(); }

    // Eve yakına gelirse tersler; sohbet ikilisinde yalnız yöneten bakar ki iki kez söylenmesin
    void Update()
    {
        if (mod == Mod.Sarhos || (mod == Mod.Sohbet && basla)) Tersle();
    }

    void Tersle()
    {
        GorevTemeli g = GorevTemeli.Ornek;
        if (g == null || g.oyuncu == null || g.Mesgul || Time.time - sonTersleme < 10) return;
        Vector3 o = g.oyuncu.position;
        bool yakin = Vector3.Distance(o, transform.position) < terslemeMesafesi
                     || (mod == Mod.Sohbet && esi != null && Vector3.Distance(o, esi.transform.position) < terslemeMesafesi);
        if (!yakin) return;
        sonTersleme = Time.time;
        string[] laflar = mod == Mod.Sarhos ? sarhosLaflari : sohbetLaflari;
        g.Bildir("Korsan: \u201C" + laflar[Random.Range(0, laflar.Length)] + "\u201D");
        if (mod == Mod.Sarhos) tersliyor = true;
    }

    // Sohbette eşinin Start'ı henüz çalışmamış olabilir: animatörünü kendisi bulur
    void Oynat(string ad, float gecis = 0.35f)
    {
        if (an == null) an = GetComponent<Animator>();
        an.CrossFadeInFixedTime(ad, gecis);
    }

    // Biri anlatır, öteki dinler, sonra sıra değişir
    IEnumerator Sohbet()
    {
        KorsanDavranis anlatan = this, dinleyen = esi;
        while (true)
        {
            anlatan.Oynat("Konusma");
            dinleyen.Oynat("Dinleme");
            dinleyen.Sus();
            // Anlatan cümle cümle konuşur: kısa ses, kısa nefes
            float bitis = Time.time + Random.Range(4f, 7f);
            while (Time.time < bitis)
            {
                anlatan.Soyle();
                yield return new WaitForSeconds(Random.Range(0.9f, 1.8f));
                anlatan.Sus();
                yield return new WaitForSeconds(Random.Range(0.25f, 0.6f));
            }
            (anlatan, dinleyen) = (dinleyen, anlatan);
        }
    }

    // İki nokta arasında sallana sallana yürür, varınca bir süre dikilir
    IEnumerator Sarhos()
    {
        Vector3 yolA = Yer(transform.position);
        Vector3 yolB = Yer(yolA + transform.forward * yolUzunlugu);
        transform.position = yolA;
        Vector3 hedef = yolB;
        while (true)
        {
            Oynat("SarhosYuru", 0.4f);
            yuruyor = true;
            while (true)
            {
                Vector3 fark = hedef - transform.position;
                fark.y = 0;
                if (fark.magnitude < 0.15f) break;
                if (tersliyor) yield return DurupBak();
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(fark), 3 * Time.deltaTime);
                transform.position = Yer(transform.position + transform.forward * hiz * Time.deltaTime);
                yield return null;
            }
            Oynat("SarhosDurus", 0.5f);
            yuruyor = false;
            float bekle = Random.Range(3f, 6f);
            for (float t = 0; t < bekle; t += Time.deltaTime)
            {
                if (tersliyor) { yield return DurupBak(); Oynat("SarhosDurus", 0.3f); }
                yield return null;
            }
            hedef = hedef == yolB ? yolA : yolB;
        }
    }

    // Sarhoş yolunu kesip Eve'ye döner, söylenir, sonra yürümeye devam eder
    IEnumerator DurupBak()
    {
        Oynat("SarhosDurus", 0.3f);
        bool eskiden = yuruyor;
        yuruyor = false;
        Transform o = GorevTemeli.Ornek.oyuncu;
        for (float t = 0; t < 2.2f; t += Time.deltaTime)
        {
            Vector3 yon = o.position - transform.position; yon.y = 0;
            if (yon.sqrMagnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(yon), 5 * Time.deltaTime);
            yield return null;
        }
        tersliyor = false;
        yuruyor = eskiden;
        if (eskiden) Oynat("SarhosYuru", 0.4f);
    }

    // Kumda yürürken yere bassın diye en üstteki zemini bulur.
    // Kendi ve başka karakterlerin kemik çarpıştırıcıları atlanır; RaycastAll sırasız döndüğü için en yüksek nokta seçilir,
    // yoksa alttaki ikinci kum katmanına basıp yerin içine girer.
    Vector3 Yer(Vector3 p)
    {
        float y = float.NegativeInfinity;
        foreach (RaycastHit h in Physics.RaycastAll(p + Vector3.up * 1.5f, Vector3.down, 4))
        {
            if (h.collider.isTrigger || h.collider.transform.IsChildOf(transform)) continue;
            if (h.collider.GetComponentInParent<Animator>() != null) continue;
            if (h.point.y > y) y = h.point.y;
        }
        return float.IsNegativeInfinity(y) ? p : new Vector3(p.x, y, p.z);
    }

    // Güvertede iki korsan: sırayla biri vurur, öteki darbeyi alır
    IEnumerator Antrenman()
    {
        Oynat("DovusDurus");
        esi.Oynat("DovusDurus");
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1.2f, 2.6f));
            KorsanDavranis vuran = Random.value < 0.5f ? this : esi;
            KorsanDavranis yiyen = vuran == this ? esi : this;
            bool savus = Random.value < 0.35f;               // arada bir yumruktan kaçar
            vuran.Oynat("Yumruk", 0.12f);
            yield return new WaitForSeconds(savus ? 0.05f : 0.15f);   // direkt 0,40 sn'de değer, kafa tepkisi 0,25 sn önce başlar
            yiyen.Oynat(savus ? "Savus" : "DarbeAl", 0.1f);
            yield return new WaitForSeconds(1.15f);
            vuran.Oynat("DovusDurus");
            yiyen.Oynat("DovusDurus");
        }
    }
}
