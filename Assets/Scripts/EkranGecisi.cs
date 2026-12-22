using System;
using System.Collections;
using TMPro;
using UnityEngine;

// Bütün ekranı kaplayan renkli perde: sahne açılışı ve rüyadan uyanma.
public class EkranGecisi : MonoBehaviour
{
    public CanvasGroup perde;
    public UnityEngine.UI.Image renk;
    public TMP_Text yazi;
    public GameObject oyunAdi;              // pusula ve "PUSULA" yazısı, yalnız oyunun başında görünür

    public bool Calisiyor { get; private set; }

    // Perdeyi kaldırır (sahne başı)
    public void Ac(Color perdeRengi, float sure)
    {
        renk.color = perdeRengi;
        yazi.text = "";
        StartCoroutine(Gecis(1, 0, sure, null));
    }

    // Oyunun adını gösterip perdeyi kaldırır (oyunun başı)
    public void AdlaAc(Color perdeRengi, float bekleme, float sure)
    {
        renk.color = perdeRengi;
        yazi.text = "";
        perde.alpha = 1;
        Calisiyor = true;
        StartCoroutine(AdiGoster(bekleme, sure));
    }

    IEnumerator AdiGoster(float bekleme, float sure)
    {
        oyunAdi.SetActive(true);
        yield return new WaitForSeconds(bekleme);
        yield return Gecis(1, 0, sure, () => oyunAdi.SetActive(false));
    }

    // Perdeyi indirir (sahne sonu), bitince verilen işi yapar
    public void Kapat(Color perdeRengi, float sure, Action bitince)
    {
        renk.color = perdeRengi;
        yazi.text = "";
        StartCoroutine(Gecis(0, 1, sure, bitince));
    }

    IEnumerator Gecis(float bas, float son, float sure, Action bitince)
    {
        Calisiyor = true;
        perde.blocksRaycasts = true;
        for (float t = 0; t < sure; t += Time.deltaTime)
        {
            perde.alpha = Mathf.Lerp(bas, son, t / sure);
            yield return null;
        }
        perde.alpha = son;
        perde.blocksRaycasts = son > 0.5f;
        Calisiyor = son > 0.5f;   // perde kapalıyken oyuncu hareket etmesin
        bitince?.Invoke();
    }
}
