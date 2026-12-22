using UnityEngine;

// Toplanacak objeyi havada yavaşça döndürür ve aşağı yukarı oynatır, uzaktan fark edilsin diye.
public class DonenObje : MonoBehaviour
{
    public float donmeHizi = 60;
    public float yukseklik = 0.12f;
    public float hiz = 2;

    Vector3 ilkYer;

    void Start() { ilkYer = transform.localPosition; }

    void Update()
    {
        transform.Rotate(0, donmeHizi * Time.deltaTime, 0, Space.World);
        transform.localPosition = ilkYer + Vector3.up * (Mathf.Sin(Time.time * hiz) * yukseklik);
    }
}
