using System.Collections;
using TMPro;
using UnityEngine;

// İki sahnenin görev yöneticisinde ortak olan her şey: konuşma, bildirim, hedef işareti, yüz yüze dönme.
// Sahne 1'in görevleri GorevYoneticisi'nde, limanınkiler LimanYoneticisi'nde.
public abstract class GorevTemeli : MonoBehaviour
{
    public static GorevTemeli Ornek;        // açık sahnenin görev yöneticisi

    [Header("Oyuncu")]
    public Transform oyuncu;
    public Animator oyuncuAnimator;         // EveController: "YerdenAl", "YuksektenAl" ve "Konusma" durumları

    [Header("Arayüz")]
    public KonusmaPaneli konusma;
    public EkranGecisi gecis;
    public TMP_Text gorevYazisi;
    public TMP_Text bildirimYazisi;
    public CanvasGroup bildirim;
    public CanvasGroup sahneBasligi;

    [Header("Ortak")]
    public Transform hedefIsareti;          // sıradaki yerin üstünde dönen altın işaret
    public ParticleSystem toplamaEfekti;
    public float yuksekSiniri = 0.7f;       // eşya ayaktan bu kadar yukarıdaysa çömelmeden uzanır

    [Header("Ortak sesler")]
    public AudioSource ses;
    public AudioClip almaSesi, gorevSesi, gemiDudugu;
    [Range(0, 1)] public float almaDuzeyi = 0.35f, gorevDuzeyi = 0.25f, dudukDuzeyi = 0.3f;

    protected Transform hedef;              // altın işaretin gösterdiği yer
    public Transform Hedef => hedef;        // mini harita okur
    protected bool canlandiriyor;           // alma, selam, mühürleme gibi bir animasyon oynuyor mu?
    bool konusuyor;                         // konuşma animasyonu oynuyor mu?

    // Bu sırada oyuncu yürüyemez
    public abstract bool Mesgul { get; }

    // Eşyaya kendiliğinden yaklaşırken joystick'in yerine geçen yön
    public Vector2 OtomatikYon { get; protected set; }

    public abstract bool KullanilabilirMi(Etkilesim e);
    public abstract void Kullan(Etkilesim e);
    public virtual bool HaritadaMi(Etkilesim.Tur tur) => true;

    // Kavgada Eve yerdeyken konuşma açılır; o sırada duruşunu konuşma animasyonu ezmesin diye kapatılır
    [System.NonSerialized] public bool konusurkenCanlandir = true;

    protected virtual void Awake() { Ornek = this; }

    protected virtual void Update()
    {
        // Konuşma kutusu açıkken Eve konuşma animasyonunda, kapanınca normal duruşa döner
        if (konusma.Acik != konusuyor)
        {
            konusuyor = konusma.Acik;
            if (konusurkenCanlandir) oyuncuAnimator.CrossFadeInFixedTime(konusuyor ? "Konusma" : "Idle Walk Run Blend", 0.3f);
        }

        // İşaret uzaktan yol gösterir, yanına gelince ekranı kapatmasın diye gizlenir
        bool goster = hedef != null && Vector3.Distance(oyuncu.position, hedef.position) > 5;
        hedefIsareti.gameObject.SetActive(goster);
    }

    // ---------- Ekrandaki yazılar ----------

    public void Bildir(string mesaj)
    {
        StopCoroutine(nameof(BildirimGoster));
        bildirimYazisi.text = mesaj;
        StartCoroutine(nameof(BildirimGoster));
    }

    IEnumerator BildirimGoster()
    {
        bildirim.alpha = 1;
        yield return new WaitForSeconds(2);
        for (float t = 1; t > 0; t -= Time.deltaTime * 2) { bildirim.alpha = t; yield return null; }
        bildirim.alpha = 0;
    }

    // Biten maddeyi üstü çizili ve soluk yazar
    protected string Madde(string yazi, bool bitti)
    {
        return bitti ? "<color=#7F8C99><s>" + yazi + "</s></color>" : yazi;
    }

    protected IEnumerator BasligiGoster(float gecikme = 0)
    {
        yield return new WaitForSeconds(gecikme);
        sahneBasligi.gameObject.SetActive(true);
        sahneBasligi.alpha = 1;
        yield return new WaitForSeconds(5);
        for (float t = 1; t > 0; t -= Time.deltaTime) { sahneBasligi.alpha = t; yield return null; }
        sahneBasligi.gameObject.SetActive(false);
    }

    // ---------- Eşya alma ----------

    // Eşyaya yaklaş -> dön -> animasyonu oynat -> eşya ele geçsin -> kaybolsun -> "bitince" çalışsın
    protected IEnumerator Al(Etkilesim e, System.Action bitince)
    {
        canlandiriyor = true;
        Transform esya = e.transform;
        bool yuksekte = esya.position.y - oyuncu.position.y > yuksekSiniri;   // masa, pencere önü, duvar üstü

        yield return Yaklas(esya.position, yuksekte ? 0.75f : 0.5f);
        yield return Don(oyuncu, esya.position - oyuncu.position);

        // Süreler animasyondaki elin eşyaya değdiği ve geri çekildiği ana göre ayarlı
        oyuncuAnimator.CrossFadeInFixedTime(yuksekte ? "YuksektenAl" : "YerdenAl", 0.2f);
        yield return new WaitForSeconds(yuksekte ? 0.8f : 1.0f);

        ses.PlayOneShot(almaSesi, almaDuzeyi);
        if (e.isaret != null) e.isaret.SetActive(false);
        toplamaEfekti.transform.position = esya.position;
        toplamaEfekti.Play();
        yield return EleGec(esya);

        yield return new WaitForSeconds(yuksekte ? 0.9f : 1.2f);
        Destroy(esya.gameObject);
        yield return new WaitForSeconds(yuksekte ? 0.1f : 0.5f);

        oyuncuAnimator.CrossFadeInFixedTime("Idle Walk Run Blend", 0.3f);
        yield return new WaitForSeconds(0.3f);
        canlandiriyor = false;
        bitince();
    }

    // Eşyanın yanına kadar yürütür. Önü kapalıysa (masa, direk, duvar) olduğu yerde durur.
    protected IEnumerator Yaklas(Vector3 yer, float mesafe)
    {
        float enYakin = float.MaxValue, takilma = 0;
        for (float t = 0; t < 1.5f; t += Time.deltaTime)
        {
            Vector3 fark = yer - oyuncu.position;
            fark.y = 0;
            if (fark.magnitude < mesafe) break;

            // Çeyrek saniyedir yaklaşamıyorsa bir şeye takılmıştır
            if (fark.magnitude < enYakin - 0.02f) { enYakin = fark.magnitude; takilma = 0; }
            else takilma += Time.deltaTime;
            if (takilma > 0.25f) break;

            // Joystick yönü kameraya göredir, bu yüzden yönü kameranın dönüşünden arındırıyoruz
            Vector3 yon = Quaternion.Euler(0, -Camera.main.transform.eulerAngles.y, 0) * fark.normalized;
            OtomatikYon = new Vector2(yon.x, yon.z);
            yield return null;
        }
        OtomatikYon = Vector2.zero;
        yield return new WaitForSeconds(0.15f);
    }

    // Eşyayı sağ ele taşır ve elde büyük durmasın diye küçültür
    IEnumerator EleGec(Transform esya)
    {
        Transform el = oyuncuAnimator.GetBoneTransform(HumanBodyBones.RightHand);
        esya.SetParent(el, true);
        Vector3 ilkYer = esya.localPosition, ilkBoy = esya.localScale;
        Vector3 avuc = el.InverseTransformPoint(el.position + el.up * 0.12f);
        for (float t = 0; t < 1; t += Time.deltaTime / 0.2f)
        {
            esya.localPosition = Vector3.Lerp(ilkYer, avuc, t);
            esya.localScale = ilkBoy * Mathf.Lerp(1, 0.5f, t);
            yield return null;
        }
        esya.localPosition = avuc;
    }

    // ---------- Animasyon ----------

    // Oyuncuya bir hareket yaptırır (selam, onay, mühürleme), "sure" kadar sonra normal duruşa döner
    protected IEnumerator Canlandir(string durum, float sure, float bastan = 0)
    {
        oyuncuAnimator.CrossFadeInFixedTime(durum, 0.4f, 0, bastan);
        yield return new WaitForSeconds(sure);
        oyuncuAnimator.CrossFadeInFixedTime("Idle Walk Run Blend", 0.35f);
        yield return new WaitForSeconds(0.35f);
    }

    // ---------- Dönme ----------

    // Konuşurken Eve ve karşısındaki birbirine dönsün
    protected IEnumerator YuzYuzeDon(Transform karsidaki)
    {
        Vector3 yon = karsidaki.position - oyuncu.position;
        StartCoroutine(Don(karsidaki, -yon));
        yield return Don(oyuncu, yon);
    }

    // Bir karakteri yarım saniyede verilen yöne çevirir
    protected IEnumerator Don(Transform kim, Vector3 yon)
    {
        yon.y = 0;
        Quaternion hedefDonus = Quaternion.LookRotation(yon);
        for (float t = 0; t < 0.5f; t += Time.deltaTime)
        {
            kim.rotation = Quaternion.Slerp(kim.rotation, hedefDonus, 10 * Time.deltaTime);
            yield return null;
        }
    }
}
