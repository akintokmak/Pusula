using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

// Oyunun sonunda kayan jenerik. Varsa önce jenerik videosu oynar (sonra eklenecek), sonra yazılar yukarı kayar.
// Bitince "bitince" çalışır (bitiş paneli açılır). Ekrana dokunmak jeneriği hızlandırır.
public class Jenerik : MonoBehaviour
{
    public GameObject panel;
    public RectTransform yazilar;           // kayan blok (içinde TMP)
    public VideoPlayer video;               // klibi boş bırakılırsa atlanır (jenerik videosu sonra eklenecek)
    public RawImage videoGoruntu;
    public float hiz = 70;                  // piksel/sn
    public Button hizlandir;

    bool hizli;

    void Awake()
    {
        panel.SetActive(false);
        if (hizlandir != null) hizlandir.onClick.AddListener(() => hizli = true);
    }

    public void Baslat(Action bitince) { panel.SetActive(true); StartCoroutine(Oynat(bitince)); }

    IEnumerator Oynat(Action bitince)
    {
        if (video != null && video.clip != null)
        {
            var rt = new RenderTexture((int)video.clip.width, (int)video.clip.height, 0);
            video.renderMode = VideoRenderMode.RenderTexture; video.targetTexture = rt; videoGoruntu.texture = rt;
            video.gameObject.SetActive(true);
            video.Play();
            yield return new WaitForSeconds(0.2f);
            while (video.isPlaying && !hizli) yield return null;
            video.gameObject.SetActive(false);
            hizli = false;
        }

        var ust = (RectTransform)yazilar.parent;
        float ekran = ust.rect.height;
        LayoutRebuilder.ForceRebuildLayoutImmediate(yazilar);
        float boy = yazilar.rect.height;
        float y = -ekran / 2 - boy / 2;
        float son = ekran / 2 + boy / 2;
        while (y < son)
        {
            y += (hizli ? hiz * 5 : hiz) * Time.unscaledDeltaTime;
            yazilar.anchoredPosition = new Vector2(0, y);
            yield return null;
        }
        panel.SetActive(false);
        bitince?.Invoke();
    }
}
