using UnityEngine;

// Selam verilebilen işçi. Her selamda sıradaki sözü söyler.
public class Isci : MonoBehaviour
{
    public string ad = "İşçi";
    public string[] sozler = { "Günaydın Eve!" };
    public Animator animator;           // "Selam" durumu varsa el sallar, boşsa işine devam eder
    public int katman;                  // selamın oynadığı animasyon katmanı (şoförde 1: yalnız kolu)
    public string isDurumu = "Durus";   // selamdan sonra döndüğü durum

    int sira;

    public string SiradakiSoz()
    {
        return sozler[sira++ % sozler.Length];
    }
}
