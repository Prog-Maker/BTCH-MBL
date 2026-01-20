using System.Numerics;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

/// <summary>
/// Small helper class to convert viewport, screen or world positions to canvas space.
/// Only works with screen space canvases.
/// </summary>
/// <example>
/// <code>
/// objectOnCanvasRectTransform.anchoredPosition = specificCanvas.WorldToCanvasPoint(worldspaceTransform.position);
/// </code>
/// </example>

// ReSharper disable UnusedMember.Global

/// <summary>
///     CanvasPositioningExtensions v.1.0.0 | 18.01.2024
/// </summary>
public static class CanvasPositioningExtensions
{
    public static Vector3 WorldToCanvasPosition(this Canvas canvas, Vector3 worldPosition, Camera camera = null)
    {
        if (camera == null)
        {
            camera = Camera.main;
            if (camera == null)
            {
                return Vector3.zero;
            }
        }

        var viewportPosition = camera.WorldToViewportPoint(worldPosition);
        return canvas.ViewportToCanvasPosition(viewportPosition);
    }

    public static Vector3 ScreenToCanvasPosition(this Canvas canvas, Vector3 screenPosition)
    {
        var viewportPosition = new Vector3(screenPosition.x / Screen.width,
                                           screenPosition.y / Screen.height,
                                           0);
        return canvas.ViewportToCanvasPosition(viewportPosition);
    }

    public static Vector3 ViewportToCanvasPosition(this Canvas canvas, Vector3 viewportPosition)
    {
        var centerBasedViewPortPosition = viewportPosition - new Vector3(0.5f, 0.5f, 0);
        var canvasRect = canvas.GetComponent<RectTransform>();
        var scale = canvasRect.sizeDelta;
        return Vector3.Scale(centerBasedViewPortPosition, scale);
    }

    /// <summary>
    /// Convert RectTransform position int ScreenSpaceCamera Render mode canvas to world coorditates
    /// </summary>
    /// <param name="rectTransform"></param>
    /// <param name="mainCamera"></param>
    /// <param name="uiCamera"></param>
    /// <returns></returns>
    public static Vector3 GetWorldPosition(this RectTransform rectTransform, Camera mainCamera, Camera uiCamera)
    {
        var pointInUiCamera = rectTransform.TransformPoint(rectTransform.rect.center);
        var pointInWorldCamera = mainCamera.ViewportToWorldPoint(uiCamera.WorldToViewportPoint(pointInUiCamera));
        return pointInWorldCamera;
    }
}