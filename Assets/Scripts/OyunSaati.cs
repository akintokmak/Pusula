using TMPro;
using UnityEngine;

// Ekrandaki oyun saati. Gerçek saat değil, sahnenin saati: korsan adası gece, liman sabah.
public class OyunSaati : MonoBehaviour
{
    public TMP_Text yazi;
    public int saat = 6;
    public int dakika = 30;
    public float dakikaSuresi = 4;      // oyundaki bir dakika kaç saniye sürsün?

    float gecen;
    int sonYazilan = -1;

    void Update()
    {
        gecen += Time.deltaTime;
        int toplam = saat * 60 + dakika + (int)(gecen / dakikaSuresi);
        if (toplam == sonYazilan) return;

        sonYazilan = toplam;
        yazi.text = (toplam / 60 % 24).ToString("00") + ":" + (toplam % 60).ToString("00");
    }
}
