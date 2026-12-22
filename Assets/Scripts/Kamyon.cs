using System.Collections;
using UnityEngine;

// Amir işi verince limana gelen kamyon: yanaşır, arka kapaklarını açar, forklift'i bekler.
public class Kamyon : MonoBehaviour
{
    public Arac arac;
    public Transform yol;                   // çocukları sırayla geçilecek noktalar, sonuncusu yanaşacağı yer
    public float hiz = 9;
    public Kapi[] kapaklar;
    public float kasaZemini = 1.2f;         // yerden yüksekliği
    public float kasaUcu = -2.75f;          // kasanın arka kenarı, köke göre

    public bool Yanasti { get; private set; }

    // Kamyon sahnede kapalı durur, gelince açılır
    public void Gel()
    {
        gameObject.SetActive(true);
        StartCoroutine(Yanas());
    }

    IEnumerator Yanas()
    {
        var noktalar = new Vector3[yol.childCount];
        for (int i = 0; i < noktalar.Length; i++) noktalar[i] = yol.GetChild(i).position;
        yield return arac.Git(hiz, false, noktalar);

        yield return new WaitForSeconds(1);
        KapaklariCevir();
        yield return new WaitForSeconds(1.5f);
        Yanasti = true;
    }

    public void KapaklariCevir()
    {
        foreach (Kapi k in kapaklar) k.Degistir();
    }
}
