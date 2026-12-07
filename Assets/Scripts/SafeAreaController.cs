
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaController : MonoBehaviour
{
    private RectTransform rectTransform;
    private RectTransform canvasRect;

    [Range(0.1f, 1f)]
    public float areaScale = 0.9f;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        Canvas canvas = GetComponentInParent<Canvas>();

        if (canvas == null)
        {
            Debug.LogError("Canvas tidak ditemukan!");
            return;
        }

        canvasRect = canvas.GetComponent<RectTransform>();

        ApplySafeArea();
    }

    private void ApplySafeArea()
    {
        Rect safeArea = Screen.safeArea;

        Vector2 minPoint;
        Vector2 maxPoint;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            safeArea.min,
            null,
            out minPoint
        );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            safeArea.max,
            null,
            out maxPoint
        );

        Rect canvasBounds = canvasRect.rect;

        Vector2 anchorMin = new Vector2(
            (minPoint.x - canvasBounds.xMin) / canvasBounds.width,
            (minPoint.y - canvasBounds.yMin) / canvasBounds.height
        );

        Vector2 anchorMax = new Vector2(
            (maxPoint.x - canvasBounds.xMin) / canvasBounds.width,
            (maxPoint.y - canvasBounds.yMin) / canvasBounds.height
        );

        Vector2 center = (anchorMin + anchorMax) / 2f;
        Vector2 size = (anchorMax - anchorMin) * areaScale;

        rectTransform.anchorMin = center - size / 2f;
        rectTransform.anchorMax = center + size / 2f;

        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }
}
