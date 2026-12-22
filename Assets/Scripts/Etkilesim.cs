using System.Collections.Generic;
using UnityEngine;

// Yanına gidince bir şey yapılabilen her objeye eklenir (kaptan, harita, şişe, gemi...).
// Hangi iş olduğunu "tur" söyler, işin kendisini sahnenin görev yöneticisi yapar.
[SelectionBase]   // Sahnede modele tıklayınca içindeki parça değil, bu obje seçilsin (taşırken kaymasın)
public class Etkilesim : MonoBehaviour
{
    public enum Tur { Kaptan, Korsan, Harita, Rom, Surahi, Gemi, Kapi, Amir, Isci, Konteyner, Pusula, YukSorumlusu, EskiGemi, Sarhos }

    public Tur tur;
    public string butonYazisi = "Konuş";
    public float mesafe = 2.5f;          // oyuncu bu kadar yaklaşınca buton çıkar
    public GameObject isaret;            // üstündeki altın işaret ve parıltı (boş olabilir)

    // Sahnede açık olan bütün etkileşimler (OyuncuEtkilesim buradan en yakını seçer)
    public static readonly List<Etkilesim> Hepsi = new List<Etkilesim>();

    void OnEnable()  { Hepsi.Add(this); }
    void OnDisable() { Hepsi.Remove(this); }

    // ---------- Parlama (yalnız işareti olan eşyalar) ----------

    readonly List<Material> malzemeler = new List<Material>();
    readonly List<Color> isimaRenkleri = new List<Color>();

    void Awake()
    {
        if (isaret == null) return;

        // Eşyanın kendi malzemelerini ve ışıma renklerini hatırla
        foreach (MeshRenderer r in GetComponentsInChildren<MeshRenderer>(true))
        {
            if (r.transform.IsChildOf(isaret.transform)) continue;
            malzemeler.Add(r.material);
            isimaRenkleri.Add(r.material.GetColor("_EmissionColor"));
        }
    }

    // Görev gelince açılır: işaret ve parıltı görünür, eşya hafifçe ışır. Kapalıyken sıradan bir eşyadır.
    public void Parlat(bool acik)
    {
        if (isaret == null) return;
        isaret.SetActive(acik);
        for (int i = 0; i < malzemeler.Count; i++)
            malzemeler[i].SetColor("_EmissionColor", acik ? isimaRenkleri[i] : Color.black);
    }
}
