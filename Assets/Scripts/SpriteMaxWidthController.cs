
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteMaxWidthController : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Camera mainCamera;
    private Vector3 originalScale;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;

        originalScale = transform.localScale;
    }

    private void LateUpdate()
    {
        if (mainCamera == null || spriteRenderer.sprite == null)
            return;

        if (!mainCamera.orthographic)
            return;

        float screenHeight = mainCamera.orthographicSize * 2f;
        float screenWidth = screenHeight * mainCamera.aspect;

        float spriteWidth =
            spriteRenderer.sprite.bounds.size.x *
            Mathf.Abs(originalScale.x);

        float spriteHeight =
            spriteRenderer.sprite.bounds.size.y *
            Mathf.Abs(originalScale.y);

        float scaleX = screenWidth / spriteWidth;
        float scaleY = screenHeight / spriteHeight;

        float scaleFactor = Mathf.Max(scaleX, scaleY);

        transform.localScale = new Vector3(
            originalScale.x * scaleFactor,
            originalScale.y * scaleFactor,
            originalScale.z
        );

        Vector3 position = transform.position;
        position.x = mainCamera.transform.position.x;
        position.y = mainCamera.transform.position.y;
        transform.position = position;
    }
}
