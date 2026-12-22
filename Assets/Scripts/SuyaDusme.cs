using UnityEngine;

// Oyuncu denize girerse onu bastığı son kuru yere geri koyar.
public class SuyaDusme : MonoBehaviour
{
    public CharacterController oyuncu;
    public float suSeviyesi = -19.4f;     // ayak bunun altına inerse denizde sayılır
    public float kuruSeviye = -17.5f;     // bunun üstü güvenli zemin

    Vector3 sonKuruYer;
    float sayac;

    void Start() { sonKuruYer = oyuncu.transform.position; }

    void Update()
    {
        Vector3 yer = oyuncu.transform.position;

        // Saniyede bir, yere basıyorsa konumu hatırla
        sayac += Time.deltaTime;
        if (sayac > 1 && oyuncu.isGrounded && yer.y > kuruSeviye)
        {
            sonKuruYer = yer;
            sayac = 0;
        }

        if (yer.y < suSeviyesi)
        {
            // CharacterController açıkken konum değiştirilemez
            oyuncu.enabled = false;
            oyuncu.transform.position = sonKuruYer + Vector3.up * 0.2f;
            oyuncu.enabled = true;
            GorevTemeli.Ornek.Bildir("Dikkat, deniz derin!");
        }
    }
}
