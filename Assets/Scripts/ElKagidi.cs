using System.Collections;
using UnityEngine;

// Üstünde liste olan pano. Önce amirin elindedir, sonra Eve'in sol eline geçer.
// "Tutuş"lar el kemiklerinin altındaki boş objelerdir, pano oraya yapışır.
public class ElKagidi : MonoBehaviour
{
    public Transform amirTutusu, eveSagTutusu, eveTutusu, yukSorumlusuTutusu;
    public bool EveElinde { get; private set; }

    public IEnumerator EveeVer()
    {
        yield return Gec(eveSagTutusu, 0.25f);
        yield return new WaitForSeconds(0.45f);
        yield return Gec(eveTutusu, 0.3f);
        EveElinde = true;
    }

    public IEnumerator YukSorumlusunaVer()
    {
        EveElinde = false;
        yield return Gec(eveSagTutusu, 0.25f);
        yield return Gec(yukSorumlusuTutusu, 0.35f);
    }

    // Eve iki eliyle çalışırken panoyu yanına koyar, işi bitince geri alır
    public IEnumerator YereKoy(Transform oyuncu)
    {
        transform.SetParent(null, true);
        Vector3 yer = oyuncu.position - oyuncu.right * 0.6f + oyuncu.forward * 0.15f + Vector3.up * 0.03f;
        yield return Tasi(yer, oyuncu.rotation * Quaternion.Euler(0, 20, 0), 0.35f);
    }

    public IEnumerator YerdenAl() { yield return Gec(eveTutusu, 0.3f); }

    IEnumerator Gec(Transform tutus, float sure)
    {
        transform.SetParent(tutus, true);
        Vector3 ilkYer = transform.localPosition;
        Quaternion ilkDonus = transform.localRotation;
        for (float t = 0; t < 1; t += Time.deltaTime / sure)
        {
            transform.localPosition = Vector3.Lerp(ilkYer, Vector3.zero, t);
            transform.localRotation = Quaternion.Slerp(ilkDonus, Quaternion.identity, t);
            yield return null;
        }
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    IEnumerator Tasi(Vector3 yer, Quaternion donus, float sure)
    {
        Vector3 ilkYer = transform.position;
        Quaternion ilkDonus = transform.rotation;
        for (float t = 0; t < 1; t += Time.deltaTime / sure)
        {
            transform.SetPositionAndRotation(Vector3.Lerp(ilkYer, yer, t), Quaternion.Slerp(ilkDonus, donus, t));
            yield return null;
        }
        transform.SetPositionAndRotation(yer, donus);
    }
}
