using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

// Sürahinin başındaki sarhoş korsanla boks kavgası.
// Korsan kolunu kaldırınca BLOK'a basılırsa Eve gardını kaldırır, yumruk koluna çarpar ve korsan açık verir: o an VUR isabet eder.
// Bloklanmazsa Eve mideden darbe alır. Korsan beklerken vurmak boşa gider, o da geri çekilir.
// Üç isabette korsan yenilir. Eve yenilirse yere serilir, korsan laf atar, Eve kalkar ve kavga baştan başlar.
public class Kavga : MonoBehaviour
{
    public enum Durum { Yok, Bekliyor, Hazirlaniyor, Saldiriyor, AcikVerdi, Serildi, Bitti }

    [Header("Arayüz")]
    public GameObject arayuz;
    public Button vurButonu, savusButonu;
    public RectTransform eveDolu, eveIz, rakipDolu, rakipIz;   // can çubukları: dolu kısım ve arkasında geciken beyaz iz
    public RectTransform vurHalka, savusHalka;                 // sırası gelen düğmenin etrafında atan halka
    public TMP_Text ipucu;
    public Image flas;                                          // Eve darbe alınca ekran kenarı kızarır
    public GameObject[] gizlenecekler;                          // kavga sırasında kapanan HUD parçaları
    public KonusmaPaneli konusma;                               // Eve yere serilince korsanın laf attığı yer

    [Header("Sesler")]
    public AudioSource ses;
    public AudioClip vurusSesi, iskaSesi, inlemeSesi;

    [Header("Zamanlama (kliplerden ölçüldü)")]
    public float jabVurus = 0.40f;          // Boks_Jab: yumruğun değdiği an
    public float kroseVurus = 0.50f;        // Boks_Krose: 1x hızda değdiği an
    public float kroseHizi = 0.8f;          // sarhoş, yavaş vurur (denetleyicideki durum hızı)
    public float kafaTepkiOnce = 0.25f;     // Boks_KafaDarbe: kafa 0,30 sn'de en geride, biraz önce başlasın
    public float mideTepkiOnce = 0.15f;     // Boks_MideDarbe
    public float hazirlik = 0.35f;          // yumruktan önce "Dikkat!" uyarısı
    public float kancaVurus = 0.92f;        // Boks_UzunKanca: korsanın uzun kancası, eli 0,92 sn'de en önde
    public float kancaHizi = 1f;
    public float kafaAtmaVurus = 0.88f;     // Boks_KafaAtma: kafa 0,88 sn'de en önde
    public float komboVurus = 0.62f;        // Boks_EveKombo: direkt+kroşe, ikinci yumruk değdiği an
    public float eveKancaVurus = 0.50f;     // Boks_EveKanca
    public float yanTepkiOnce = 0.3f;       // Boks_KancaYe: korsan yandan darbe alır
    public float nakavtSavrulma = 0.45f;    // Boks_BuyukAparkatYe: korsan bu kadar savrulur (arkası sandalye), sonra yenilgi duruşuna geçer
    public float blokBaslangic = 0.75f;     // Boks_Blok: eller 1,13 sn'de en yukarıda; buradan başlayınca gard yumruk anında kalkar
    public float kafaDarbeOnce = 0.3f;      // Boks_KancaYe: Eve'nin kafası 0,43 sn'de en geride
    public float aparkatVurus = 0.72f;      // Boks_EveAparkat: Eve'nin aparkatı
    public float aparkatTepkiOnce = 0.3f;   // Boks_AparkatYe: korsanın kafası 0,35 sn'de en geride
    public int can = 3;

    [Header("Dövüş kamerası: ikisini yandan, tam boy gösterir")]
    public float kameraUzakligi = 4.2f;
    public float kameraYuksekligi = 0.35f;
    public float kameraAcisi = 42f;
    public float dolguIsigi = 2.5f;

    public Durum Hal { get; private set; }
    public int EveCan => eveCan;
    public int RakipCan => rakipCan;

    Animator eve, rakip;
    Transform eveGovde;
    int eveCan, rakipCan, serilme;
    CharacterController eveCc;
    bool vurBasildi, savusBasildi;
    bool vurVurgu, savusVurgu;
    bool[] acikti;                          // gizlemeden önce hangisi açıktı
    float ipucuZamani, flasGucu;

    void Awake()
    {
        arayuz.SetActive(false);
        vurButonu.onClick.AddListener(() => vurBasildi = true);
        savusButonu.onClick.AddListener(() => savusBasildi = true);
    }

    public IEnumerator Oyna(Animator eveAnimator, Animator rakipAnimator)
    {
        eve = eveAnimator;
        rakip = rakipAnimator;
        eveCc = eve.GetComponentInParent<CharacterController>();
        eveGovde = eveCc.transform;
        serilme = 0;
        bool kokHareketi = eve.applyRootMotion;
        eve.applyRootMotion = false;            // boks klipleri yerinde oynar, Eve kaymaz

        eveCan = rakipCan = can;
        Cubuk(eveDolu, eveIz, 1, true);
        Cubuk(rakipDolu, rakipIz, 1, true);
        acikti = new bool[gizlenecekler.Length];
        for (int i = 0; i < gizlenecekler.Length; i++) { acikti[i] = gizlenecekler[i].activeSelf; gizlenecekler[i].SetActive(false); }
        arayuz.SetActive(true);
        GameObject kamera = DovusKamerasi();
        Oynat(eve, "DovusDurus", 0.3f);
        Oynat(rakip, "DovusDurus", 0.3f);
        Ipucu("Kolunu kaldırınca BLOK, açık verince VUR!", 1.6f);
        yield return new WaitForSeconds(1.8f);

        while (rakipCan > 0)
        {
            // Bekliyor: korsan sallanıyor. Bu sırada vurmak boşa gider.
            Hal = Durum.Bekliyor;
            vurBasildi = savusBasildi = false;
            float bekle = Random.Range(1.1f, 2.0f);
            for (float t = 0; t < bekle; t += Time.deltaTime)
            {
                if (vurBasildi) { yield return EveVurur(false); break; }
                yield return null;
            }

            // Hazırlık: uyarı ve BLOK düğmesi atmaya başlar. Erken basmak da sayılır.
            Hal = Durum.Hazirlaniyor;
            savusBasildi = false;
            savusVurgu = true;
            Ipucu("Dikkat!", 0.6f);
            yield return new WaitForSeconds(hazirlik);

            // Saldırı: yumruk değmeden kısa süre önce karar verilir.
            // Korsan mideye kroşe, kafaya uzun kanca ya da kafa atma seçer
            Hal = Durum.Saldiriyor;
            int tur = Random.Range(0, 3);
            bool kanca = tur != 0;                                  // kafaya gelenler
            Oynat(rakip, tur == 0 ? "Krose" : tur == 1 ? "Kanca" : "KafaAtma", 0.15f);
            float vurus = tur == 0 ? kroseVurus / kroseHizi : tur == 1 ? kancaVurus / kancaHizi : kafaAtmaVurus;
            float tepkiOnce = kanca ? kafaDarbeOnce : mideTepkiOnce;
            bool kacti = false;
            for (float t = 0; t < vurus - tepkiOnce; t += Time.deltaTime)
            {
                if (savusBasildi && !kacti) { kacti = true; eve.CrossFadeInFixedTime("Savus", 0.1f, 0, blokBaslangic); }
                yield return null;
            }
            if (!kacti && savusBasildi) { kacti = true; eve.CrossFadeInFixedTime("Savus", 0.08f, 0, blokBaslangic); }
            savusVurgu = false;

            if (!kacti && eveCan == 1)
            {
                yield return EveSerilir();
                continue;
            }

            if (!kacti)
            {
                Oynat(eve, kanca ? "DarbeAlKafa" : "DarbeAl", 0.08f);
                yield return new WaitForSeconds(tepkiOnce);
                ses.PlayOneShot(vurusSesi, 0.9f);
                eveCan--;
                Cubuk(eveDolu, eveIz, (float)eveCan / can, false);
                flasGucu = 1;
                Ipucu("Darbe aldın", 1f);
                yield return new WaitForSeconds(0.9f);
                Oynat(eve, "DovusDurus", 0.3f);
                yield return new WaitForSeconds(0.4f);
                Oynat(rakip, "DovusDurus", 0.35f);
                continue;
            }

            // Iskaladı: kolu boşa savruldu, açık verdi
            yield return new WaitForSeconds(tepkiOnce);
            ses.PlayOneShot(iskaSesi, 0.7f);
            yield return new WaitForSeconds(0.15f);
            Hal = Durum.AcikVerdi;
            vurVurgu = true;
            Ipucu("Açık verdi, VUR!", 1f);
            vurBasildi = false;
            bool vurdu = false;
            for (float t = 0; t < 1.25f; t += Time.deltaTime)
            {
                if (vurBasildi) { vurdu = true; break; }
                yield return null;
            }
            vurVurgu = false;
            if (vurdu) yield return EveVurur(true);
            else
            {
                Ipucu("Fırsatı kaçırdın", 1f);
                Oynat(eve, "DovusDurus", 0.3f);
                Oynat(rakip, "DovusDurus", 0.35f);
                yield return new WaitForSeconds(0.5f);
            }
        }

        // Nakavt: korsan büyük aparkatla savrulur, sonra yenilgiyi kabul eder
        Hal = Durum.Bitti;
        Oynat(rakip, "Yenilgi", 0.45f);
        yield return new WaitForSeconds(0.6f);
        Oynat(eve, "Idle Walk Run Blend", 0.5f);
        yield return new WaitForSeconds(1.4f);
        arayuz.SetActive(false);
        for (int i = 0; i < gizlenecekler.Length; i++) gizlenecekler[i].SetActive(acikti[i]);
        if (kamera != null) Destroy(kamera);
        eve.applyRootMotion = kokHareketi;
        Hal = Durum.Yok;
    }

    // Eve direkt-kroşe kombosu, ön el kanca ya da aparkat atar (nakavt yumruğu hep aparkat).
    // Açık yakaladıysa korsan vuruşa göre tepki verir, değilse geri çekilip kaçar.
    IEnumerator EveVurur(bool isabet)
    {
        bool nakavt = isabet && rakipCan == 1;
        int tur = nakavt ? 2 : Random.Range(0, 3);              // 0 kombo, 1 kanca, 2 aparkat
        Oynat(eve, tur == 0 ? "Yumruk" : tur == 1 ? "Kanca" : "Aparkat", 0.1f);
        if (!isabet)
        {
            yield return new WaitForSeconds(0.1f);
            Oynat(rakip, "Savus", 0.1f);
            yield return new WaitForSeconds(jabVurus - 0.1f);
            ses.PlayOneShot(iskaSesi, 0.6f);
            Ipucu("Boşa salladın", 0.9f);
            yield return new WaitForSeconds(0.6f);
            Oynat(eve, "DovusDurus", 0.3f);
            Oynat(rakip, "DovusDurus", 0.35f);
            yield return new WaitForSeconds(0.3f);
            yield break;
        }

        float an = tur == 0 ? komboVurus : tur == 1 ? eveKancaVurus : aparkatVurus;
        float once = nakavt ? 0.12f : tur == 0 ? kafaTepkiOnce : tur == 1 ? yanTepkiOnce : aparkatTepkiOnce;
        yield return new WaitForSeconds(an - once);
        Oynat(rakip, nakavt ? "BuyukAparkatYe" : tur == 0 ? "DarbeAl" : tur == 1 ? "DarbeAlYan" : "AparkatYe", 0.08f);
        yield return new WaitForSeconds(once);
        ses.PlayOneShot(vurusSesi, 1f);
        ses.PlayOneShot(inlemeSesi, 0.5f);
        rakipCan--;
        Cubuk(rakipDolu, rakipIz, (float)rakipCan / can, false);
        Ipucu(rakipCan > 0 ? "İsabet!" : "Nakavt!", 1f);
        yield return new WaitForSeconds(nakavt ? nakavtSavrulma : 0.6f);
        Oynat(eve, "DovusDurus", 0.3f);
        if (rakipCan > 0)
        {
            yield return new WaitForSeconds(0.4f);
            Oynat(rakip, "DovusDurus", 0.35f);
            yield return new WaitForSeconds(0.3f);
        }
    }

    // Son darbe: Eve sırtüstü düşer, korsan alay eder ve laf atar, Eve kalkıp yeniden gardını alır
    IEnumerator EveSerilir()
    {
        Hal = Durum.Serildi;
        serilme++;
        Oynat(eve, "Dusme", 0.08f);
        yield return new WaitForSeconds(mideTepkiOnce);
        ses.PlayOneShot(vurusSesi, 1f);
        eveCan = 0;
        Cubuk(eveDolu, eveIz, 0, false);
        flasGucu = 1;
        Ipucu("Yere serildin...", 1.2f);
        yield return new WaitForSeconds(0.9f);
        Oynat(rakip, "Alay", 0.3f);
        yield return new WaitForSeconds(1.1f);                  // Boks_Dusme 2,13 sn: Eve artık yerde

        if (konusma != null)
        {
            arayuz.SetActive(false);
            if (GorevTemeli.Ornek != null) GorevTemeli.Ornek.konusurkenCanlandir = false;
            bool bitti = false;
            konusma.Baslat(serilme == 1
                ? new[] { new KonusmaPaneli.Satir("Korsan", "Hık! Bu kadar mıydı, çaylak? Sürahiyi alacaktın hani!"),
                          new KonusmaPaneli.Satir("Eve", "Daha bitmedi.") }
                : new[] { new KonusmaPaneli.Satir("Korsan", "Yine mi yerdesin? Kalk kalk, ben daha ısınmadım bile!"),
                          new KonusmaPaneli.Satir("Eve", "Bu sefer kolunu izleyeceğim.") },
                () => bitti = true);
            while (!bitti) yield return null;
            arayuz.SetActive(true);
        }
        else yield return new WaitForSeconds(1.5f);
        Oynat(rakip, "DovusDurus", 0.4f);

        // Kalkma klibi kalça yerden kalkmış başlar ve Düşme'nin bittiği yerden ~1 m önde durur.
        // Geçiş boyunca gövde geri kaydırılır ki kalça yerinde kalsın; ayağa kalkınca Eve öne adım atıp eski yerine döner.
        Transform kalca = eve.GetBoneTransform(HumanBodyBones.Hips);
        Vector3 yer = eveGovde.position;
        Vector3 h1 = kalca.position;
        eve.Play("Kalkma", 0, 0); eve.Update(0);
        Vector3 kayma = h1 - kalca.position; kayma.y = 0;
        eve.Play("Dusme", 0, 1); eve.Update(0);
        Oynat(eve, "Kalkma", 0.3f);
        for (float t = 0; t < 0.3f; t += Time.deltaTime) { Konum(yer + kayma * (t / 0.3f)); yield return null; }
        Konum(yer + kayma);
        Ipucu("Kalk, bir daha dene!", 1.4f);
        yield return new WaitForSeconds(2.1f);                  // Boks_Kalkma 2,7 sn
        Oynat(eve, "DovusDurus", 0.4f);
        for (float t = 0; t < 0.6f; t += Time.deltaTime) { Konum(Vector3.Lerp(yer + kayma, yer, Mathf.SmoothStep(0, 1, t / 0.6f))); yield return null; }
        Konum(yer);

        if (GorevTemeli.Ornek != null) GorevTemeli.Ornek.konusurkenCanlandir = true;
        eveCan = rakipCan = can;
        Cubuk(eveDolu, eveIz, 1, false);
        Cubuk(rakipDolu, rakipIz, 1, false);
        yield return new WaitForSeconds(0.6f);
    }

    // İki dövüşçünün arasındaki çizgiye dik, engelsiz taraftan bakan kamera.
    // Bakış noktası biraz sağa kaydırılır ki dövüşçüler sağ alttaki düğmelerin altında kalmasın.
    GameObject DovusKamerasi()
    {
        Vector3 e = eveGovde.position, r = rakip.transform.position;
        Vector3 yon = r - e; yon.y = 0; yon.Normalize();
        Vector3 yan = Vector3.Cross(Vector3.up, yon);
        Vector3 orta = (e + r) / 2 + Vector3.up * 1.05f;

        Vector3 yer = orta; float enIyi = -1;
        foreach (float taraf in new[] { 1f, -1f })
        {
            Vector3 d = yan * taraf * kameraUzakligi + Vector3.up * kameraYuksekligi;
            float bos = Physics.Raycast(orta, d.normalized, out RaycastHit h, d.magnitude, ~0, QueryTriggerInteraction.Ignore)
                && !h.collider.transform.IsChildOf(rakip.transform) && !h.collider.transform.IsChildOf(eveGovde)
                ? h.distance - 0.3f : d.magnitude;
            if (bos > enIyi) { enIyi = bos; yer = orta + d.normalized * bos; }
        }

        var g = new GameObject("DovusKamerasi");
        Vector3 ileri = orta - yer; ileri.y = 0;
        Vector3 sag = Vector3.Cross(Vector3.up, ileri.normalized);
        g.transform.SetPositionAndRotation(yer, Quaternion.LookRotation(orta + sag * 0.55f - yer));
        var cm = g.AddComponent<CinemachineCamera>();
        var lens = cm.Lens; lens.FieldOfView = kameraAcisi; cm.Lens = lens;
        cm.Priority = 50;

        // Gece: fener çoğu zaman arkada kalıyor, dövüşçüler siluet olmasın diye kameranın yanında yumuşak bir dolgu ışığı
        var isik = new GameObject("DolguIsigi").AddComponent<Light>();
        isik.transform.SetParent(g.transform, false);
        isik.transform.localPosition = new Vector3(0.6f, 0.8f, 0);
        isik.type = LightType.Point;
        isik.range = kameraUzakligi + 3;
        isik.intensity = dolguIsigi;
        isik.color = new Color(1f, 0.86f, 0.7f);
        isik.shadows = LightShadows.None;
        return g;
    }

    void Konum(Vector3 p)
    {
        eveCc.enabled = false;
        eveGovde.position = p;
        eveCc.enabled = true;
    }

    static void Oynat(Animator a, string durum, float gecis) { a.CrossFadeInFixedTime(durum, gecis); }

    // Can çubuğu: dolu kısım hemen, beyaz iz yavaşça iner (Update'te)
    void Cubuk(RectTransform dolu, RectTransform iz, float oran, bool hemen)
    {
        dolu.anchorMax = new Vector2(oran, 1);
        if (hemen) iz.anchorMax = new Vector2(oran, 1);
    }

    void Ipucu(string yazi, float sure)
    {
        ipucu.text = yazi;
        ipucu.transform.localScale = Vector3.one * 1.35f;
        ipucu.alpha = 1;
        ipucuZamani = Time.time + sure;
    }

    void Update()
    {
        if (!arayuz.activeSelf) return;
        float dt = Time.deltaTime;

        IziIndir(eveIz, eveDolu, dt);
        IziIndir(rakipIz, rakipDolu, dt);

        ipucu.transform.localScale = Vector3.Lerp(ipucu.transform.localScale, Vector3.one, 12 * dt);
        if (Time.time > ipucuZamani) ipucu.alpha = Mathf.MoveTowards(ipucu.alpha, 0, 3 * dt);

        flasGucu = Mathf.MoveTowards(flasGucu, 0, 2.2f * dt);
        flas.color = new Color(0.75f, 0.05f, 0.05f, 0.55f * flasGucu);

        Halka(vurHalka, vurVurgu);
        Halka(savusHalka, savusVurgu);
    }

    static void IziIndir(RectTransform iz, RectTransform dolu, float dt)
    {
        float x = Mathf.MoveTowards(iz.anchorMax.x, dolu.anchorMax.x, 0.6f * dt);
        iz.anchorMax = new Vector2(Mathf.Max(x, dolu.anchorMax.x), 1);
    }

    static void Halka(RectTransform halka, bool aktif)
    {
        var img = halka.GetComponent<Image>();
        if (!aktif) { img.color = new Color(1, 0.72f, 0.3f, 0); halka.localScale = Vector3.one; return; }
        float f = Mathf.Repeat(Time.time * 1.8f, 1);
        halka.localScale = Vector3.one * (1 + 0.35f * f);
        img.color = new Color(1, 0.72f, 0.3f, 0.9f * (1 - f));
    }
}
