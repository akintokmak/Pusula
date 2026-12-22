using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Satir = KonusmaPaneli.Satir;

// Sahne 2'nin (liman, sabah) görev akışı.
// Uyanma -> kapı -> vardiya amiri (listeyi verir) -> üç konteyneri mühürle ve listede işaretle (pusula sonuncusunda)
// -> listeyi yük sorumlusuna ver -> pusulayı izle -> eski gemi
public class LimanYoneticisi : GorevTemeli
{
    public enum Asama { Uyaniyor, DisariCik, AmirleKonus, Muhurle, TeslimEt, PusulayiIzle, Bitti }

    [Header("Durum (oyun sırasında izlemek için)")]
    public Asama asama = Asama.Uyaniyor;
    public int muhurlenen;
    public bool pusulaBulundu;

    [Header("Uyanma")]
    public Uyanis uyanis;
    public IcMekanKamerasi kameralar;
    public Kapi kapi;
    public Etkilesim kapiButonu;
    public GemiYanasma gemi;

    [Header("Kişiler")]
    public Transform amir;
    public Animator amirAnimator;           // "Durus" ve "Konusma" durumları
    public Transform yukSorumlusu;

    [Header("Görev")]
    public Konteyner[] konteynerler;        // listedeki satırlarla aynı sırada
    public KontrolListesi liste;
    public ElKagidi kagit;
    public Kamyon kamyon;                   // amir işi verince gelir, forklift onu bekliyor
    public AudioClip muhurSesi;
    public PusulaGostergesi pusulaGostergesi;
    public Transform eskiGemi;              // pusulanın gösterdiği yer
    public Transform sonKaptan;             // eski geminin önünde bekleyen yaşlı denizci (rüyadaki kaptan)
    public ElUzat amirKolu;
    public Jenerik jenerik;                 // son konuşmadan sonra kayan jenerik                 // amirin panoyu tutan sol kolu, listeyi uzatırken kalkar
    public CinemachineCamera sonKamera;

    [Header("Liman arayüzü")]
    public GameObject gorevPaneli;
    public GameObject bitisPaneli;
    public Button tekrarButonu;

    bool uyaniyor = true;
    bool yazilanImza;
    int yazilanIsaret;                      // görev yazısında en son görünen işaret sayısı

    public override bool Mesgul => uyaniyor || canlandiriyor || liste.Acik || konusma.Acik || gecis.Calisiyor;

    IEnumerator Start()
    {
        bildirim.alpha = 0;
        gorevPaneli.SetActive(false);
        bitisPaneli.SetActive(false);
        pusulaGostergesi.gameObject.SetActive(false);
        kamyon.gameObject.SetActive(false);
        tekrarButonu.onClick.AddListener(() => SceneManager.LoadScene(0));
        kameralar.govdeyiGizle = true;

        // Sahne 1 beyaz ekran ve gemi düdüğüyle bitmişti, aynı yerden devam eder
        gecis.Ac(Color.white, 1);
        StartCoroutine(BasligiGoster());
        gemi.Baslat();
        uyanis.dudukCal = () => ses.PlayOneShot(gemiDudugu, dudukDuzeyi);   // düdük uyanışın içinde, irkilmeyle aynı anda
        yield return uyanis.Oynat();

        yield return Konus(
            new Satir("Eve", "Kaptan! Gemi kalkıyor, ben... Burası neresi?"),
            new Satir("Eve", "Burası benim masam. Ama pusula az önce elimdeydi... Bu rüya mıydı? Gerçek sandım."),
            new Satir("Eve", "Bu düdük gerçek ama! Yük gemisi yanaşıyor, amir beni arıyordur."));

        // Ayağa kalk: FPS kamera görüntüyü alır
        uyanis.Birak();
        yield return new WaitForSeconds(1.2f);
        kameralar.govdeyiGizle = false;
        uyaniyor = false;
        gorevPaneli.SetActive(true);
        AsamayaGec(Asama.DisariCik);

        yield return new WaitUntil(() => gemi.Yanasti);
        Bildir("Yük gemisi rıhtıma yanaştı");
    }

    [Header("Liman ambiyansı")]
    public AudioSource ambiyans;
    public float ambiyansDisari = 0.16f, ambiyansIceri = 0.05f;

    protected override void Update()
    {
        if (ambiyans != null) ambiyans.volume = Mathf.MoveTowards(ambiyans.volume, (kameralar.Iceride ? ambiyansIceri : ambiyansDisari) * Ayarlar.Ortam, 0.08f * Time.deltaTime);
        HedefiSec();
        base.Update();
        kapiButonu.butonYazisi = kapi.Acik ? "Kapıyı kapat" : "Kapıyı aç";

        liste.acButonu.gameObject.SetActive(asama == Asama.Muhurle && !Mesgul);

        if (asama == Asama.DisariCik && !kameralar.Iceride) AsamayaGec(Asama.AmirleKonus);
        if (asama == Asama.Muhurle && (liste.Isaretlenen != yazilanIsaret || liste.Imzali != yazilanImza)) { yazilanImza = liste.Imzali; GoreviYaz(); }
        if (asama == Asama.Muhurle && liste.Tamam && !liste.Acik) AsamayaGec(Asama.TeslimEt);
    }

    // Altın işaretin duracağı yer. Pusulayı izlerken işaret yoktur, yolu yalnız pusula gösterir.
    void HedefiSec()
    {
        hedef = null;
        float boy = 2.6f;

        if (asama == Asama.AmirleKonus) hedef = amir;
        else if (asama == Asama.TeslimEt) hedef = yukSorumlusu;
        else if (asama == Asama.Muhurle)
        {
            Konteyner k = SiradakiKonteyner();
            if (k == null) return;      // hepsi mühürlendi, sıra işaretlemede
            hedef = k.transform;
            boy = 3.6f;

        }

        if (hedef != null) hedefIsareti.position = hedef.position + Vector3.up * boy;
    }

    // Mühürlenmemiş olanların en yakını
    Konteyner SiradakiKonteyner()
    {
        Konteyner enYakin = null;
        foreach (Konteyner k in konteynerler)
        {
            if (k.Muhurlu) continue;
            if (enYakin == null || Vector3.Distance(oyuncu.position, k.transform.position) < Vector3.Distance(oyuncu.position, enYakin.transform.position))
                enYakin = k;
        }
        return enYakin;
    }

    // ---------- Hangi obje şu an kullanılabilir? ----------

    public override bool KullanilabilirMi(Etkilesim e)
    {
        switch (e.tur)
        {
            case Etkilesim.Tur.Kapi:
                // Eşikte duruyorsa kapatamaz, kapının içinde kalmasın
                Vector3 fark = oyuncu.position - e.transform.position;
                fark.y = 0;
                return !kapi.Hareketli && !(kapi.Acik && fark.magnitude < 0.8f);
            case Etkilesim.Tur.Konteyner: return asama == Asama.Muhurle && e.GetComponent<Konteyner>().Muhurlenebilir(oyuncu.position);
            case Etkilesim.Tur.Pusula:    return asama == Asama.Muhurle;
            case Etkilesim.Tur.EskiGemi:  return asama == Asama.PusulayiIzle;
            default:                      return asama != Asama.Bitti;      // insanlarla hep konuşulur
        }
    }

    // ---------- Butona basılınca ----------

    public override void Kullan(Etkilesim e)
    {
        switch (e.tur)
        {
            case Etkilesim.Tur.Kapi:         kapi.Degistir(); break;
            case Etkilesim.Tur.Amir:         StartCoroutine(AmirleKonus()); break;
            case Etkilesim.Tur.Isci:         StartCoroutine(Selamlas(e.GetComponent<Isci>())); break;
            case Etkilesim.Tur.Konteyner:    StartCoroutine(Muhurle(e.GetComponent<Konteyner>())); break;
            case Etkilesim.Tur.Pusula:       StartCoroutine(Al(e, () => StartCoroutine(PusulayiBul()))); break;
            case Etkilesim.Tur.YukSorumlusu: StartCoroutine(YukSorumlusuylaKonus()); break;
            case Etkilesim.Tur.EskiGemi:     StartCoroutine(Bitir()); break;
        }
    }

    IEnumerator AmirleKonus()
    {
        StartCoroutine(YuzYuzeDon(amir));
        amirAnimator.CrossFadeInFixedTime("Konusma", 0.3f);

        if (asama == Asama.AmirleKonus)
            yield return Konus(
                new Satir("Vardiya Amiri", "Eve! Nerede kaldın? Gemi yanaşıyor."),
                new Satir("Eve", "Geldim, kaptan!"),
                new Satir("Vardiya Amiri", "Ne kaptanı? Gece vardiyasında yine masada uyuyakaldın, değil mi?"),
                new Satir("Vardiya Amiri", "Üç konteynerin kapağı açık kalmış. Kapat, mühürle, listede kendin işaretle."),
                new Satir("Vardiya Amiri", "İşin bitince liste yük sorumlusuna. Kamyon da geliyor, paletler ona. Al bakalım."));
        else if (asama == Asama.Muhurle)
            yield return Konus(new Satir("Vardiya Amiri", "Konteynerler gemi boyunca, batıya doğru. İşaretlenmeyen yük gemiye binmez."));
        else if (asama == Asama.TeslimEt)
            yield return Konus(new Satir("Vardiya Amiri", "Liste bana değil, yük sorumlusuna. Geminin burnunda bekliyor."));
        else
            yield return Konus(new Satir("Vardiya Amiri", "Bir pusulanın peşinden gitmek mi? Sen hâlâ uyuyorsun Eve."));

        amirAnimator.CrossFadeInFixedTime("Durus", 0.3f);
        if (asama != Asama.AmirleKonus) yield break;

        // Listeyi alır, göz atar, eğilerek onaylar. İş başlar, kamyon yola çıkar.
        canlandiriyor = true;
        yield return Yaklas(amir.position, 1.15f);
        yield return Don(oyuncu, amir.position - oyuncu.position);
        if (amirKolu != null)
        {
            // Amir panoyu Eve'e doğru uzatır, Eve uzanıp alır
            Vector3 yon = oyuncu.position - amir.position; yon.y = 0;
            amirKolu.hedef = amir.position + yon.normalized * 0.6f + Vector3.up * 1.15f;
            yield return amirKolu.Kaldir(1, 0.5f);
        }
        yield return UzatVeAl(kagit.EveeVer());
        if (amirKolu != null) StartCoroutine(amirKolu.Kaldir(0, 0.6f));
        bool okundu = false;
        liste.Ac(() => okundu = true);
        yield return new WaitUntil(() => okundu);
        yield return Canlandir("Onay", 2);
        canlandiriyor = false;
        kamyon.Gel();
        AsamayaGec(Asama.Muhurle);
    }

    // Elini uzatır, o sırada pano el değiştirir
    IEnumerator UzatVeAl(IEnumerator elDegistir)
    {
        StartCoroutine(Canlandir("YuksektenAl", 1.5f));
        yield return new WaitForSeconds(0.75f);
        ses.PlayOneShot(liste.kagitSesi, 0.5f);
        yield return elDegistir;
        yield return new WaitForSeconds(0.5f);
    }

    IEnumerator Selamlas(Isci isci)
    {
        canlandiriyor = true;
        yield return Don(oyuncu, isci.transform.position - oyuncu.position);
        StartCoroutine(Canlandir("Selam", 2.4f, 1.3f));
        StartCoroutine(Mirilda(konusma.eveTonu, 0.1f, 0.55f));         // Eve: "Günaydın!"
        yield return new WaitForSeconds(0.7f);

        if (isci.animator != null) isci.animator.CrossFadeInFixedTime("Selam", 0.3f, isci.katman, 1.3f);
        Bildir("<b>" + isci.ad + ":</b> " + isci.SiradakiSoz());
        StartCoroutine(Mirilda(0.82f, 0.15f, 1.1f));                    // işçi karşılık verir
        yield return new WaitForSeconds(2);

        if (isci.animator != null) isci.animator.CrossFadeInFixedTime(isci.isDurumu, 0.4f, isci.katman);
        canlandiriyor = false;
    }

    // Selamlaşırken konuşma kutusunun sesiyle kısa ve hafif bir mırıltı
    IEnumerator Mirilda(float ton, float gecikme, float sure)
    {
        yield return new WaitForSeconds(gecikme);
        AudioSource k = konusma.konusmaSesi;
        if (k == null || k.clip == null || konusma.Acik) yield break;
        float eski = k.volume;
        k.volume = eski * 0.55f;
        k.pitch = ton;
        k.Play();
        k.time = Random.Range(0, k.clip.length * 0.8f);
        yield return new WaitForSeconds(sure);
        if (!konusma.Acik) k.Stop();
        k.volume = eski;
    }

    // Kapakların önüne gider, diz çöker, kapaklar kapanır, mühür takılır
    IEnumerator Muhurle(Konteyner k)
    {
        canlandiriyor = true;
        yield return Yaklas(k.transform.position + k.transform.forward * 1.1f, 0.3f);
        yield return Don(oyuncu, -k.transform.forward);

        k.KapaklariKapat();
        yield return new WaitForSeconds(0.6f);
        StartCoroutine(kagit.YereKoy(oyuncu));
        StartCoroutine(Canlandir("Muhur", 2.6f));
        yield return new WaitForSeconds(2);
        k.Muhurle();
        ses.PlayOneShot(muhurSesi, 0.7f);
        yield return new WaitForSeconds(0.7f);
        yield return kagit.YerdenAl();
        canlandiriyor = false;

        muhurlenen++;
        liste.Muhurlendi(System.Array.IndexOf(konteynerler, k));
        Bildir("Mühür takıldı. Listeyi aç, işaretle");
        GoreviYaz();
    }

    IEnumerator PusulayiBul()
    {
        pusulaBulundu = true;
        pusulaGostergesi.gameObject.SetActive(true);
        yield return Konus(
            new Satir("Eve", "Bu... rüyamdaki pusula! Kaptan onu bana bırakmıştı."),
            new Satir("Eve", "İbresi durmadan dönüyor. Önce şu konteyneri mühürleyeyim, sonra sorarım."));
        GoreviYaz();
    }

    IEnumerator YukSorumlusuylaKonus()
    {
        StartCoroutine(Don(oyuncu, yukSorumlusu.position - oyuncu.position));

        if (asama == Asama.TeslimEt)
        {
            yield return Konus(new Satir("Eve", "Üç konteyner de mühürlü, hepsini işaretledim. Liste burada."));
            canlandiriyor = true;
            yield return UzatVeAl(kagit.YukSorumlusunaVer());
            canlandiriyor = false;
            yield return Konus(
                new Satir("Yük Sorumlusu", "Numaralar tamam. Yükleme başlayabilir, eline sağlık."),
                new Satir("Eve", "Son konteynerde bunu buldum. Listede var mı?"),
                new Satir("Yük Sorumlusu", "Eski bir pusula mı? Listede yok. Kuzeyi de göstermiyor, bozuk bu."),
                new Satir("Eve", "Bozuk değil. Kuzeyi değil, beni bekleyen yeri gösteriyor."),
                new Satir("Yük Sorumlusu", "Sahibi yoksa sende kalsın."));
            pusulaGostergesi.hedef = eskiGemi;
            AsamayaGec(Asama.PusulayiIzle);
        }
        else if (asama == Asama.PusulayiIzle)
            yield return Konus(new Satir("Yük Sorumlusu", "Pusulan şu eski gemiyi gösteriyor galiba."));
        else
            yield return Konus(new Satir("Yük Sorumlusu", "Üç kutu da işaretlenince listeyi bana getir."));
    }

    // ---------- Oyunun sonu ----------

    IEnumerator Bitir()
    {
        asama = Asama.Bitti;
        canlandiriyor = true;
        gorevPaneli.SetActive(false);
        // Son sahne sade kalsın: harita ve saat çekilir, pusula hikâyenin parçası olduğu için kalır
        var harita = FindAnyObjectByType<MiniHarita>(); if (harita != null) harita.gameObject.SetActive(false);
        var saat = FindAnyObjectByType<OyunSaati>(); if (saat != null) saat.gameObject.SetActive(false);
        sonKamera.Priority = 30;
        yield return Don(oyuncu, eskiGemi.forward);
        if (sonKaptan != null)
        {
            StartCoroutine(Don(sonKaptan, oyuncu.position - sonKaptan.position));
            // Konuşma kamerası: ikisini yandan, bel hizasından gösterir
            Vector3 orta = (oyuncu.position + sonKaptan.position) / 2;
            Vector3 ara = sonKaptan.position - oyuncu.position; ara.y = 0;
            Vector3 yan = Vector3.Cross(Vector3.up, ara.normalized);
            Vector3 kamYeri = orta + yan * 4.2f + Vector3.up * 1.5f - ara.normalized * 0.8f;
            sonKamera.transform.SetPositionAndRotation(kamYeri, Quaternion.LookRotation(orta + Vector3.up * 1.15f - kamYeri));
        }
        yield return new WaitForSeconds(1.2f);

        // Pusula ilk kez durur: yaşlı denizciyi gösterir
        if (sonKaptan != null) { pusulaGostergesi.hedef = sonKaptan; pusulaGostergesi.sabit = true; }
        yield return Konus(
            new Satir("Eve", "Pusula durdu. Buraya getirdi beni."),
            new Satir("Yaşlı Denizci", "Pusulayı getirmişsin. Rüzgâr dönmeden yetiştin."),
            new Satir("Eve", "Kaptan? Ama siz... Sizi rüyamda gördüm."),
            new Satir("Yaşlı Denizci", "Bu pusula kırk yıl denize açıldı, bir kez bile yolunu kaybetmedi."),
            new Satir("Yaşlı Denizci", "Sahibini kendi seçer. Seni seçmiş, Eve."),
            new Satir("Eve", "Adımı nereden biliyorsunuz?"),
            new Satir("Yaşlı Denizci", "Bu limanda herkes herkesi tanır. Hadi, gemi seni bekliyor."));

        pusulaGostergesi.gameObject.SetActive(false);
        ses.PlayOneShot(gemiDudugu, dudukDuzeyi);
        yield return KameraYuksel(7f);
    }

    // Son kamera limanın üstüne doğru yükselir, ufka döner; sonunda ekran ağarır ve bitiş paneli açılır
    IEnumerator KameraYuksel(float sure)
    {
        Transform k = sonKamera.transform;
        Vector3 ilkYer = k.position; Quaternion ilkDonus = k.rotation;
        Vector3 geri = ilkYer - eskiGemi.position; geri.y = 0;
        Vector3 sonYer = ilkYer + Vector3.up * 24 + geri.normalized * 12;
        Vector3 ufuk = eskiGemi.position + eskiGemi.forward * 60 + Vector3.up * 6;
        Quaternion sonDonus = Quaternion.LookRotation(ufuk - sonYer);
        bool karardi = false;
        for (float t = 0; t < 1; t += Time.deltaTime / sure)
        {
            float o = Mathf.SmoothStep(0, 1, t);
            k.SetPositionAndRotation(Vector3.Lerp(ilkYer, sonYer, o), Quaternion.Slerp(ilkDonus, sonDonus, o));
            if (!karardi && t > 0.65f)
            {
                karardi = true;
                gecis.Kapat(Color.black, sure * 0.4f, () =>
                {
                    if (jenerik != null) jenerik.Baslat(() => bitisPaneli.SetActive(true));
                    else bitisPaneli.SetActive(true);
                });
            }
            yield return null;
        }
    }

    // ---------- Yardımcılar ----------

    // Konuşma kutusunu açar, son söz geçilene kadar bekler
    IEnumerator Konus(params Satir[] sozler)
    {
        bool bitti = false;
        konusma.Baslat(sozler, () => bitti = true);
        yield return new WaitUntil(() => bitti);
        yield return null;      // konuşma animasyonu kapansın, sıradaki hareket üstüne gelsin
    }

    void AsamayaGec(Asama yeni)
    {
        asama = yeni;
        ses.PlayOneShot(gorevSesi, gorevDuzeyi);
        GoreviYaz();
    }

    void GoreviYaz()
    {
        switch (asama)
        {
            case Asama.DisariCik:   gorevYazisi.text = "Kapıyı aç, dışarı çık"; break;
            case Asama.AmirleKonus: gorevYazisi.text = "Vardiya amiriyle konuş"; break;
            case Asama.Muhurle:
                int hepsi = konteynerler.Length;
                yazilanIsaret = liste.Isaretlenen;
                gorevYazisi.text = Madde("Konteynerleri mühürle  " + muhurlenen + "/" + hepsi, muhurlenen == hepsi) +
                                   "\n" + Madde("Listede işaretle  " + yazilanIsaret + "/" + hepsi, liste.HepsiIsaretli) +
                                   (liste.HepsiIsaretli ? "\n" + Madde("Listeyi imzala", liste.Imzali) : "");
                break;
            case Asama.TeslimEt:     gorevYazisi.text = "Listeyi yük sorumlusuna ver"; break;
            case Asama.PusulayiIzle: gorevYazisi.text = "Pusulanın gösterdiği yere git"; break;
            default:                 gorevYazisi.text = ""; break;
        }
    }
}
