using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Satir = KonusmaPaneli.Satir;

// Sahne 1'in (rüya) bütün görev akışı burada.
// Aşamalar sırayla ilerler: kaptan -> harita -> toplama -> kaptan -> gemi -> sahne 2
// Oyuncu bunun rüya olduğunu burada öğrenmez, Eve sahne 2'de uyanınca anlaşılır.
public class GorevYoneticisi : GorevTemeli
{
    public enum Asama { KaptaniBul, HaritayaBak, Topla, KaptanaDon, GemiyeBin, Bitti }

    [Header("Durum (oyun sırasında izlemek için)")]
    public Asama asama = Asama.KaptaniBul;
    public int rom;
    public bool surahi;
    public bool pusula;
    public bool sarhosYenildi;

    [Header("Ayarlar")]
    public int gerekenRom = 3;
    public string sonrakiSahne = "Liman";

    [Header("Sahnedekiler")]
    public Transform kaptan;
    public Transform korsan;
    public ElUzat korsanKolu;              // pusulayı elden verirken kolunu uzatır
    public PusulaGostergesi pusulaGostergesi;
    public Animator sarhos;                 // sürahinin başında oturan, vermeyen korsan
    public Transform sandalye;              // sarhoşun oturduğu yer; ileri yönü kavga yönü
    public Kavga kavga;
    public float dovusMesafesi = 1.45f;    // Eve ile korsan arası: yeni boks klipleri vücudu öne taşıyor
    public float ayaktaIleri = 0.54f;      // Sit To Stand bitince kalça sandalyeden bu kadar önde
    public float oturmaIleri = 0.2f;       // oturma klibinde kalça kökün gerisinde kalıyor, sırtlığa girmesin diye korsan bu kadar öne alınır
    public float oturmaFarki = 0.14f;       // Sitting Rubbing Arm klibi Sit To Stand'den bu kadar yüksek oturur   // pusula alınınca ekranda görünür, gemiyi gösterir
    public Transform masa;                  // haritanın durduğu masa
    public Transform gemi;                  // gemiye binilen nokta

    [Header("Sahne 1 arayüzü")]
    public HaritaPaneli harita;
    public Button haritaButonu;
    public GameObject bitisPaneli;
    public Button tekrarButonu;

    [Header("Sahne 1 sesi")]
    public AudioClip kagitSesi;
    [Range(0, 1)] public float kagitDuzeyi = 0.5f;

    static readonly Color Beyaz = Color.white;

    // Bu sırada oyuncu yürüyemez
    public override bool Mesgul => konusma.Acik || harita.Acik || gecis.Calisiyor || canlandiriyor;


    void Start()
    {
        bitisPaneli.SetActive(false);
        pusulaGostergesi.gameObject.SetActive(false);
        pusulaGostergesi.hedef = gemi;
        haritaButonu.gameObject.SetActive(false);
        bildirim.alpha = 0;
        haritaButonu.onClick.AddListener(() => { if (!Mesgul) HaritayiAc(); });
        tekrarButonu.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));

        // Giriş videosundan sonra hafif bir kararmayla sahne açılır (oyunun adı giriş videosunda)
        gecis.Ac(Color.black, 1.3f);
        StartCoroutine(BasligiGoster(0.9f));
        GoreviYaz();
        IsaretleriGuncelle();
    }

    // ---------- Hangi obje şu an kullanılabilir? ----------

    public override bool KullanilabilirMi(Etkilesim e)
    {
        switch (e.tur)
        {
            case Etkilesim.Tur.Rom:
            case Etkilesim.Tur.Surahi: return asama == Asama.Topla;
            case Etkilesim.Tur.Harita: return asama != Asama.KaptaniBul;
            case Etkilesim.Tur.Gemi:   return asama == Asama.GemiyeBin;
            default:                   return asama != Asama.Bitti;      // kaptan ve korsanla hep konuşulur
        }
    }

    // Haritada işareti gösterilsin mi?
    public override bool HaritadaMi(Etkilesim.Tur tur)
    {
        if (tur == Etkilesim.Tur.Korsan) return !pusula;
        if (tur == Etkilesim.Tur.Kaptan) return asama == Asama.KaptanaDon;
        return true;
    }

    // ---------- Butona basılınca ----------

    public override void Kullan(Etkilesim e)
    {
        switch (e.tur)
        {
            case Etkilesim.Tur.Kaptan: KaptanlaKonus(); break;
            case Etkilesim.Tur.Korsan: KorsanlaKonus(); break;
            case Etkilesim.Tur.Harita:
                StartCoroutine(Al(e, () =>
                {
                    haritaButonu.gameObject.SetActive(true);   // harita artık yanımızda
                    HaritayiAc();
                }));
                break;
            case Etkilesim.Tur.Rom:
                StartCoroutine(Al(e, () =>
                {
                    rom++;
                    Bildir("Rom şişesi bulundu (" + rom + "/" + gerekenRom + ")");
                    KontrolEt();
                }));
                break;
            case Etkilesim.Tur.Sarhos: SarhoslaKonus(); break;
            case Etkilesim.Tur.Surahi:
                if (!sarhosYenildi) { StartCoroutine(SurahiKavgasi()); break; }
                StartCoroutine(Al(e, () =>
                {
                    surahi = true;
                    Bildir("Kaptanın sürahisi bulundu");
                    KontrolEt();
                }));
                break;
            case Etkilesim.Tur.Gemi: SahneyiBitir(); break;
        }
    }

    void KaptanlaKonus()
    {
        StartCoroutine(YuzYuzeDon(kaptan));

        if (asama == Asama.KaptaniBul)
        {
            konusma.Baslat(new[]
            {
                new Satir("Kaptan", "Hey, sen! Gecenin bu saatinde iskelemde ne arıyorsun?"),
                new Satir("Eve", "Mürettebatına katılmak istiyorum, kaptan."),
                new Satir("Kaptan", "Ha! Önce işe yaradığını göster. Üç şişe romum, yeşil sürahim ve pusulam kayıp."),
                new Satir("Kaptan", "Masadaki haritayı al, yerlerini işaretledim. Pusulayı da kuyunun başındaki korsana sor."),
            }, () => AsamayaGec(Asama.HaritayaBak));
        }
        else if (asama == Asama.KaptanaDon)
        {
            konusma.Baslat(new[]
            {
                new Satir("Kaptan", "Rom, sürahi, pusula... Hepsi tamam! Senden iyi korsan olur."),
                new Satir("Kaptan", "Bu geceden sonra mürettebatımdansın, Eve. Pusula da sende kalsın."),
                new Satir("Kaptan", "Haydi, gemiye bin! Şafakta yelken açıyoruz."),
            }, () => AsamayaGec(Asama.GemiyeBin));
        }
        else if (asama == Asama.GemiyeBin)
            konusma.Baslat(new[] { new Satir("Kaptan", "Daha ne bekliyorsun? Gemi hemen arkamda!") }, null);
        else
            konusma.Baslat(new[] { new Satir("Kaptan", "Eksiklerim hâlâ duruyor. Haritaya bir daha bak, çaylak.") }, null);
    }

    void KorsanlaKonus()
    {
        StartCoroutine(YuzYuzeDon(korsan));

        if (asama == Asama.KaptaniBul)
            konusma.Baslat(new[] { new Satir("Korsan", "Yeni yüz ha? Önce iskeledeki kaptana görün.") }, null);
        else if (!pusula)
        {
            konusma.Baslat(new[]
            {
                new Satir("Eve", "Kaptanın pusulası sendeymiş."),
                new Satir("Korsan", "Sende dediğin, onu zarda kazandım ben!"),
                new Satir("Eve", "Pusula olmadan gemi kalkmaz. Hepimiz bu adada kalırız."),
                new Satir("Korsan", "Hmm, haklısın. Al bakalım."),
            }, () => StartCoroutine(PusulayiVer()));
        }
        else
            konusma.Baslat(new[] { new Satir("Korsan", "Yine mi sen? Sor bakalım.") }, Sorular);
    }

    // Korsan kolunu uzatır, Eve pusulayı avucundan alır. Pusula cebe girer, ekranda belirir.
    IEnumerator PusulayiVer()
    {
        canlandiriyor = true;
        Transform pus = korsanKolu.elindeki;
        yield return Yaklas(korsan.position, 1.25f);
        yield return YuzYuzeDon(korsan);

        // Cebinden çıkarıp avucunda uzatır
        korsanKolu.hedef = (korsan.position + oyuncu.position) / 2 + Vector3.up * 1.15f;
        yield return korsanKolu.Kaldir(1, 0.7f);
        Transform kel = korsanKolu.el;
        pus.SetParent(kel, true);
        pus.SetPositionAndRotation(kel.position + kel.up * 0.08f + Vector3.up * 0.04f, Quaternion.LookRotation(Vector3.ProjectOnPlane(oyuncu.position - korsan.position, Vector3.up)));
        Vector3 boy = pus.localScale;
        pus.gameObject.SetActive(true);
        for (float t = 0; t < 1; t += Time.deltaTime / 0.2f) { pus.localScale = boy * t; yield return null; }
        pus.localScale = boy;
        yield return new WaitForSeconds(0.3f);

        oyuncuAnimator.CrossFadeInFixedTime("YuksektenAl", 0.2f);
        yield return new WaitForSeconds(0.8f);
        ses.PlayOneShot(almaSesi, almaDuzeyi);
        Transform el = oyuncuAnimator.GetBoneTransform(HumanBodyBones.RightHand);
        pus.SetParent(el, true);
        Vector3 ilk = pus.localPosition, avuc = el.InverseTransformPoint(el.position + el.up * 0.09f);
        for (float t = 0; t < 1; t += Time.deltaTime / 0.25f) { pus.localPosition = Vector3.Lerp(ilk, avuc, t); yield return null; }
        StartCoroutine(korsanKolu.Kaldir(0, 0.6f));

        yield return new WaitForSeconds(1.1f);
        pus.gameObject.SetActive(false);         // cebe girdi
        oyuncuAnimator.CrossFadeInFixedTime("Idle Walk Run Blend", 0.3f);
        pusulaGostergesi.gameObject.SetActive(true);
        pusula = true;
        GoreviYaz();
        Bildir("Pusula alındı");
        yield return new WaitForSeconds(0.4f);
        canlandiriyor = false;

        konusma.Baslat(new[]
        {
            new Satir("Eve", "İbresi dönüp duruyor... Şimdi de durdu."),
            new Satir("Korsan", "Merak ettiğin bir şey varsa sor. Gece uzun."),
        }, Sorular);
    }

    // ---------- Korsana sorular ----------

    static readonly string[] SoruYazilari = { "Bu pusula ne?", "Neden bana verdin?", "Kuzeyi göstermiyor mu?" };
    readonly bool[] soruldu = new bool[3];

    void Sorular()
    {
        var acik = new System.Collections.Generic.List<int>();
        for (int i = 0; i < SoruYazilari.Length; i++) if (!soruldu[i]) acik.Add(i);

        string[] yazilar = new string[acik.Count + 1];
        for (int i = 0; i < acik.Count; i++) yazilar[i] = SoruYazilari[acik[i]];
        yazilar[acik.Count] = acik.Count == SoruYazilari.Length ? "Sağ ol, gidiyorum" : "Tamam, gidiyorum";

        konusma.Sor(yazilar, secilen =>
        {
            if (secilen == acik.Count) { Vedalas(); return; }
            soruldu[acik[secilen]] = true;
            konusma.Baslat(Cevap(acik[secilen]), Sorular);
        });
    }

    Satir[] Cevap(int soru)
    {
        switch (soru)
        {
            case 0: return new[]
            {
                new Satir("Eve", "Bu pusula ne?"),
                new Satir("Korsan", "Kaptanın babasından kalma. Kırk yıl denize açıldı, bir kez bile yolunu kaybetmedi."),
                new Satir("Korsan", "Ama kimse ondan sonra okumayı beceremedi. Kaptan bile."),
            };
            case 1: return new[]
            {
                new Satir("Eve", "Neden bana verdin?"),
                new Satir("Korsan", "Ben tutunca deli gibi döner. Sen yaklaştın, durdu. Pusula sahibini kendi seçer, Eve."),
                new Satir("Eve", "Adımı nereden biliyorsun?"),
                new Satir("Korsan", "Bu adada herkes herkesi tanır. Bir tek sen kimseyi tanımıyorsun."),
            };
            default: return new[]
            {
                new Satir("Eve", "Kuzeyi göstermiyor mu?"),
                new Satir("Korsan", "Kuzey herkesin kuzeyi. Bu pusula kuzeyi değil, seni bekleyen yeri gösterir."),
                new Satir("Eve", "Şu an kaptanın gemisini gösteriyor."),
                new Satir("Korsan", "Demek seni bekleyen yer orası. Şimdilik."),
            };
        }
    }

    void Vedalas()
    {
        konusma.Baslat(new[] { new Satir("Korsan", "Rüzgâr dönmeden kaptana yetiş. Pusulayı da kaybetme.") }, KontrolEt);
    }

    // ---------- Sürahinin başındaki sarhoş ----------

    void SarhoslaKonus()
    {
        if (sarhosYenildi)
            konusma.Baslat(new[] { new Satir("Korsan", "Kolum hâlâ sızlıyor... Kaptana söyle, o sürahiyi ilk ben bulmuştum.") }, null);
        else if (asama == Asama.Topla)
            StartCoroutine(SurahiKavgasi());
        else
            konusma.Baslat(new[] { new Satir("Korsan", "Hık! Ne bakıyorsun? Yürü git, sürahime dokunma yeter.") }, null);
    }

    IEnumerator Konus(params Satir[] satirlar)
    {
        bool bitti = false;
        konusma.Baslat(satirlar, () => bitti = true);
        yield return new WaitUntil(() => bitti);
        yield return null;          // konuşma animasyonu kapanırken yeni animasyon ezilmesin
        yield return null;
    }

    // Sürahiye uzanınca korsan kalkar, vermez, kavga eder. Yenilince sandalyesine çöker.
    IEnumerator SurahiKavgasi()
    {
        canlandiriyor = true;
        Transform k = sarhos.transform;
        Vector3 ileri = sandalye.forward;
        Vector3 taban = sandalye.position + ileri * oturmaIleri;
        Vector3 ayakta = taban + ileri * ayaktaIleri;                     // Sit To Stand bitince kalçanın geldiği yer
        yield return Yaklas(ayakta + ileri * dovusMesafesi, 0.3f);
        yield return Don(oyuncu, k.position - oyuncu.position);

        yield return Konus(new Satir("Korsan", "Hey! Çek elini, o sürahi benim!"));

        // Kalkar: oturuş yüksekliği farkını kapatarak
        canlandiriyor = true;
        sarhos.CrossFadeInFixedTime("Kalkma", 0.3f);
        for (float t = 0; t < 1; t += Time.deltaTime / 0.3f) { k.position = taban - Vector3.up * oturmaFarki * (1 - t); yield return null; }
        k.position = taban;
        yield return new WaitForSeconds(2.2f);
        k.position = ayakta;
        sarhos.CrossFadeInFixedTime("SarhosDurus", 0f);

        yield return Konus(
            new Satir("Eve", "Kaptanın sürahisi bu."),
            new Satir("Korsan", "Kaptan mı? Hık! Bu adada sürahi kimin elindeyse onundur."),
            new Satir("Eve", "O zaman elinden alırım."),
            new Satir("Korsan", "Ha! Gel bakalım, çaylak!"));

        yield return Don(oyuncu, k.position - oyuncu.position);
        yield return kavga.Oyna(oyuncuAnimator, sarhos);

        // Yenildi: bir süre yenilgiyi sindirir, sonra sandalyesine geri çöker, kolunu ovar
        yield return new WaitForSeconds(1.0f);
        sarhos.CrossFadeInFixedTime("Oturma_Ters", 0.3f, 0, 2.2f);
        for (float t = 0; t < 1; t += Time.deltaTime / 0.3f) { k.position = Vector3.Lerp(ayakta, taban, t); yield return null; }
        k.position = taban;
        yield return new WaitForSeconds(1.9f);
        sarhos.CrossFadeInFixedTime("Oturma", 0.35f);
        for (float t = 0; t < 1; t += Time.deltaTime / 0.35f) { k.position = taban - Vector3.up * oturmaFarki * t; yield return null; }

        sarhosYenildi = true;
        canlandiriyor = false;
        yield return Konus(
            new Satir("Korsan", "Tamam, tamam! Al şu sürahiyi... Ah, kolum."),
            new Satir("Eve", "Kaptana selamını söylerim."));

        Etkilesim surahiEsyasi = null;
        foreach (Etkilesim e in Etkilesim.Hepsi) if (e.tur == Etkilesim.Tur.Surahi) surahiEsyasi = e;
        if (surahiEsyasi != null) Kullan(surahiEsyasi);
    }

    void HaritayiAc()
    {
        ses.PlayOneShot(kagitSesi, kagitDuzeyi);
        harita.Ac(true, () =>
        {
            if (asama == Asama.HaritayaBak) AsamayaGec(Asama.Topla);
        });
    }

    // Her şey toplandı mı?
    void KontrolEt()
    {
        if (asama == Asama.Topla && rom >= gerekenRom && surahi && pusula) AsamayaGec(Asama.KaptanaDon);
        else GoreviYaz();
    }

    void AsamayaGec(Asama yeni)
    {
        asama = yeni;
        ses.PlayOneShot(gorevSesi, gorevDuzeyi);
        GoreviYaz();
        IsaretleriGuncelle();
    }

    // Büyük altın işareti sıradaki hedefin üstüne koyar.
    // Toplama aşamasında o gizlenir, eşyaların kendi küçük işaretleri açılır.
    void IsaretleriGuncelle()
    {
        hedef = null;
        if (asama == Asama.KaptaniBul || asama == Asama.KaptanaDon) hedef = kaptan;
        else if (asama == Asama.HaritayaBak) hedef = masa;
        else if (asama == Asama.GemiyeBin) hedef = gemi;

        if (hedef != null) hedefIsareti.position = hedef.position + Vector3.up * 3;

        foreach (Etkilesim e in Etkilesim.Hepsi)
            e.Parlat(KullanilabilirMi(e));
    }

    // ---------- Sahnenin sonu ----------

    void SahneyiBitir()
    {
        asama = Asama.Bitti;
        ses.PlayOneShot(gemiDudugu, dudukDuzeyi);
        gecis.Kapat(Beyaz, 3, () => StartCoroutine(SonrakiSahneyeGec()));
    }

    IEnumerator SonrakiSahneyeGec()
    {
        yield return new WaitForSeconds(2);   // beyaz ekranda gemi düdüğü bitsin

        // Sahne 2 hazır olup Build listesine eklenince oraya geçer, yoksa bitiş ekranını gösterir
        if (Application.CanStreamedLevelBeLoaded(sonrakiSahne)) SceneManager.LoadScene(sonrakiSahne);
        else bitisPaneli.SetActive(true);
    }

    // ---------- Ekrandaki yazılar ----------

    void GoreviYaz()
    {
        switch (asama)
        {
            case Asama.KaptaniBul:  gorevYazisi.text = "İskeledeki kaptanla konuş"; break;
            case Asama.HaritayaBak: gorevYazisi.text = "İskele girişindeki masadan haritayı al"; break;
            case Asama.Topla:
                gorevYazisi.text =
                    Madde("Rom şişesi  " + rom + "/" + gerekenRom, rom >= gerekenRom) + "\n" +
                    Madde("Yeşil sürahi", surahi) + "\n" +
                    Madde("Pusula (kuyudaki korsan)", pusula);
                break;
            case Asama.KaptanaDon:  gorevYazisi.text = "Hepsi tamam, kaptana dön"; break;
            case Asama.GemiyeBin:   gorevYazisi.text = "Gemiye bin"; break;
            default:                gorevYazisi.text = ""; break;
        }
    }
}
