
using UnityEngine;

public class SpinningLog : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 90f;

    [Header("Reverse Rotation Settings")]
    public bool reverseRotation = false;
    public float directionChangeInterval = 2f;

    public float RotationDeg { get; private set; }

    private int rotationDirection = 1;
    private float directionTimer = 0f;

    void Start()
    {
        rotationDirection = 1;
        directionTimer = 0f;
    }

    void Update()
    {
        // Jika Reverse Rotation aktif
        if (reverseRotation)
        {
            directionTimer += Time.deltaTime;

            if (directionTimer >= directionChangeInterval)
            {
                rotationDirection *= -1;
                directionTimer = 0f;
            }
        }
        else
        {
            // Jika tidak aktif, kayu berputar satu arah
            rotationDirection = 1;
            directionTimer = 0f;
        }

        // Menghitung rotasi kayu
        RotationDeg = Mathf.Repeat(
            RotationDeg + rotationSpeed * rotationDirection * Time.deltaTime,
            360f
        );

        transform.rotation = Quaternion.Euler(
            0f,
            0f,
            -RotationDeg
        );
    }
}
