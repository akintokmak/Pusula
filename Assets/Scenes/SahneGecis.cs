using UnityEngine;
using UnityEngine.SceneManagement;

// Mobil sürüm: PC'deki fare kilidi (Cursor.lockState) ve Esc kontrolü kaldırıldı,
// çünkü telefonda fare yok, editörde de joystick'e tıklamayı engelliyordu.
public class SahneGecis : MonoBehaviour
{
    // Butondan çağrılır, kutuya yazılan sahneyi açar
    public void Git(string sahneAdi)
    {
        SceneManager.LoadScene(sahneAdi);
    }

    // Oyunu kapatır (editörde çalışmaz, sadece telefonda/EXE'de)
    public void Cik()
    {
        Debug.Log("Oyundan çıkılıyor");
        Application.Quit();
    }
}
