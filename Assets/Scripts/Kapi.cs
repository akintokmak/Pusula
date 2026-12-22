using System.Collections;
using UnityEngine;

// Menteşesinin etrafında dönen kapı. Oyuncu butona basınca açılır, bir daha basınca kapanır.
public class Kapi : MonoBehaviour
{
    public Transform kanat;             // dönen parça
    public Transform mentese;           // kapının döndüğü kenar (yukarı yönü dönme eksenidir)
    public float aciklik = 120;         // derece, artı değer dışarı açar
    public float sure = 0.9f;
    public AudioSource ses;             // boş olabilir
    public bool acikBaslar;             // konteyner kapakları açık başlar

    public bool Acik { get; private set; }
    public bool Hareketli { get; private set; }

    void Awake() { Acik = acikBaslar; }

    public void Degistir()
    {
        if (!Hareketli) StartCoroutine(Cevir(Acik ? -aciklik : aciklik));
    }

    IEnumerator Cevir(float derece)
    {
        Hareketli = true;
        if (ses != null) ses.Play();

        // Dönerken oyuncuya takılmasın
        Collider carpisma = kanat.GetComponent<Collider>();
        if (carpisma != null) carpisma.enabled = false;

        float donen = 0;
        for (float t = 0; t < 1; t += Time.deltaTime / sure)
        {
            float yeni = derece * Mathf.SmoothStep(0, 1, t);
            kanat.RotateAround(mentese.position, mentese.up, yeni - donen);
            donen = yeni;
            yield return null;
        }
        kanat.RotateAround(mentese.position, mentese.up, derece - donen);

        if (carpisma != null) carpisma.enabled = true;
        Acik = !Acik;
        Hareketli = false;
    }
}
