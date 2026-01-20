using UnityEngine;

public class UpdateSafeArea : MonoBehaviour
{
    public RectTransform panel;
    public bool excludeBottom = true;

    private void Start()
    {
        ApplySafeArea();
    }

    private void ApplySafeArea()
    {
        var safeArea = Screen.safeArea;

        if (excludeBottom)
        {
            // Устанавливаем нижнюю часть в 0, чтобы не учитывать нижний край
            safeArea.yMin = 0;
        }

        var anchorMin = safeArea.position;
        var anchorMax = safeArea.position + safeArea.size;

        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        panel.anchorMin = anchorMin;
        panel.anchorMax = anchorMax;
    }
}