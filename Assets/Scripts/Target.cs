using UnityEngine;

public class Target : MonoBehaviour
{
    [Range(0f, 360f)]
    public float angle = 0f;
    public float radius = 1.6f;

    public bool IsHit { get; private set; }
    public float Angle => Mathf.Repeat(angle, 360f);

    void Start()
    {
        Place();
    }

    void OnValidate()
    {
        Place();
    }

    public void Place()
    {
        float rad = angle * Mathf.Deg2Rad;
        transform.localPosition = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * radius;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }

    public void Hit()
    {
        IsHit = true;
        gameObject.SetActive(false); // nanti bisa diganti efek pecah/partikel
    }
}