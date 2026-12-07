
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(UnityEngine.UI.Image))]
public class MaxWidthController : MonoBehaviour
{
    [Header("Max Width Settings")]
    public float maxWidth = 600f;

    private RectTransform rectTransform;
    private RectTransform parentRect;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentRect = rectTransform.parent as RectTransform;

        UpdateMaxWidth();
    }

    private void UpdateMaxWidth()
    {
        if (parentRect == null) return;

        float parentWidth = parentRect.rect.width;
        float targetWidth = Mathf.Min(parentWidth, maxWidth);

        Vector2 size = rectTransform.sizeDelta;
        size.x = targetWidth;
        rectTransform.sizeDelta = size;

        rectTransform.anchorMin = new Vector2(0.5f, rectTransform.anchorMin.y);
        rectTransform.anchorMax = new Vector2(0.5f, rectTransform.anchorMax.y);
        rectTransform.anchoredPosition = new Vector2(0, rectTransform.anchoredPosition.y);
    }
}
