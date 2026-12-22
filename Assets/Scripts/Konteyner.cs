using UnityEngine;

// Mühürlenecek konteyner. Obje kapaklı ucun önünde, yerde durur; mavi oku (z) dışarıyı gösterir.
public class Konteyner : MonoBehaviour
{
    public Kapi[] kapaklar;             // açık kalan kapaklar, mühürlenirken kapanır
    public GameObject muhur;            // kırmızı mühür, başta kapalı
    public Etkilesim icindeki;          // içinde eşya varsa önce o alınmalı (alınınca yok olur)

    public bool Muhurlu { get; private set; }

    public bool Muhurlenebilir(Vector3 oyuncu)
    {
        bool disarida = transform.InverseTransformPoint(oyuncu).z > 0.3f;
        return !Muhurlu && icindeki == null && disarida;
    }

    public void KapaklariKapat()
    {
        foreach (Kapi k in kapaklar) k.Degistir();
    }

    public void Muhurle()
    {
        Muhurlu = true;
        muhur.SetActive(true);
    }
}
