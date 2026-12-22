using UnityEngine;

// Hareket eden gemilerin sesi: tahta gıcırtısı, halat, dalga... Ses dosyası "ses"in Clip alanına konur.
// İki gemi aynı dosyayı kullansa da aynı anda aynı yeri çalmasın diye başlangıç ve ton biraz değişir.
[RequireComponent(typeof(AudioSource))]
public class GemiSesi : MonoBehaviour
{
    [Range(0, 0.2f)] public float tonFarki = 0.06f;

    void Start()
    {
        AudioSource ses = GetComponent<AudioSource>();
        if (ses.clip == null) return;
        ses.pitch = 1 + Random.Range(-tonFarki, tonFarki);
        ses.time = Random.Range(0, ses.clip.length * 0.9f);
        ses.Play();
    }
}
