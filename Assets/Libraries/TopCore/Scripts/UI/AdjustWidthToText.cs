using TMPro;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class AdjustWidthToText : MonoBehaviour
{
    public TextMeshProUGUI textMeshPro; // Ссылка на TextMeshProUGUI
    public float padding = 10f; // Отступы для добавления ширины
    public float minWidth;
    private RectTransform _rectTransform;

    void Start()
    {
        _rectTransform = GetComponent<RectTransform>();

        if (textMeshPro == null)
        {
            textMeshPro = GetComponent<TextMeshProUGUI>();
        }

        if (textMeshPro != null)
        {
            // Подписываемся на событие изменения текста
            textMeshPro.RegisterDirtyVerticesCallback(OnTextChanged);

            // Выполняем начальную подгонку ширины
            AdjustWidth();
        }
        else
        {
            Debug.LogError("TextMeshProUGUI component is not assigned.");
        }
    }

    private void OnTextChanged()
    {
        AdjustWidth();
    }

    private void AdjustWidth()
    {
        // Получаем ширину текста
        float textWidth = textMeshPro.preferredWidth;
        float width = textWidth + padding;
        if (width < minWidth)
        {
            width = minWidth;
        }
        // Устанавливаем ширину RectTransform с учетом padding
        _rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
    }

    void OnDestroy()
    {
        if (textMeshPro != null)
        {
            // Отписываемся от события изменения текста, чтобы избежать утечек памяти
            textMeshPro.UnregisterDirtyVerticesCallback(OnTextChanged);
        }
    }
}