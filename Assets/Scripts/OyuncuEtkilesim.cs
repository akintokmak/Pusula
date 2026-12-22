using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

// Oyuncuya en yakın etkileşimi bulur ve ekrandaki tek butonun yazısını ona göre değiştirir.
// Konuşma, harita ya da ekran geçişi açıkken oyuncuyu durdurur ve joystick'i gizler.
[DefaultExecutionOrder(-10)]   // ThirdPersonController'dan önce çalışsın ki girdiyi sıfırlayabilelim
public class OyuncuEtkilesim : MonoBehaviour
{
    [Header("Bağlantılar")]
    public Transform oyuncu;
    public StarterAssetsInputs girdi;
    public UIDocument joystick;
    public Button buton;
    public TMP_Text butonYazisi;

    public Etkilesim EnYakin { get; private set; }

    void Start()
    {
        buton.onClick.AddListener(Kullan);
        buton.gameObject.SetActive(false);
    }

    void Update()
    {
        bool mesgul = GorevTemeli.Ornek.Mesgul;

        // Joystick'i kapatmak yerine gizliyoruz: kapatıp açınca Starter Assets bağlantıları kopuyor
        joystick.rootVisualElement.style.display = mesgul ? DisplayStyle.None : DisplayStyle.Flex;

        if (mesgul)
        {
            girdi.move = GorevTemeli.Ornek.OtomatikYon;   // normalde sıfır, eşyaya yaklaşırken dolu
            girdi.look = Vector2.zero;
            girdi.jump = false;
            girdi.sprint = false;
        }

        EnYakin = mesgul ? null : EnYakiniBul();
        buton.gameObject.SetActive(EnYakin != null);
        if (EnYakin == null) return;

        butonYazisi.text = EnYakin.butonYazisi;

        // Editörde klavyeyle de denenebilsin
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) Kullan();
    }

    Etkilesim EnYakiniBul()
    {
        Etkilesim enYakin = null;
        float enKisa = float.MaxValue;

        foreach (Etkilesim e in Etkilesim.Hepsi)
        {
            if (!GorevTemeli.Ornek.KullanilabilirMi(e)) continue;

            float uzaklik = Vector3.Distance(oyuncu.position, e.transform.position);
            if (uzaklik < e.mesafe && uzaklik < enKisa)
            {
                enKisa = uzaklik;
                enYakin = e;
            }
        }
        return enYakin;
    }

    void Kullan()
    {
        if (EnYakin != null) GorevTemeli.Ornek.Kullan(EnYakin);
    }
}
