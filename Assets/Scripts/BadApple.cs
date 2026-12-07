using UnityEngine;

public class BadApple : MonoBehaviour
{
    [Range(0f, 360f)]
    public float angle = 0f;       // posisi apel di kayu (sudut lokal)
    public float radius = 1.6f;    // jarak dari pusat kayu, sesuaikan

    public float Angle => Mathf.Repeat(angle, 360f);

    void Start()
    {
        Place();
    }

    void OnValidate()
    {
        Place(); // supaya posisi langsung terlihat saat angle diubah di Inspector
    }

    public void Place()
    {
        float rad = angle * Mathf.Deg2Rad;
        transform.localPosition = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * radius;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle - 90f); // ujung apel menghadap keluar
    }
}