// ReSharper disable UnusedMember.Global
using UnityEngine;

/// <summary>
///     VectorExtensions v.1.0.0 | 18.01.2024
/// </summary>
public static class VectorExtensions
{
    public static float GetRandom(this Vector2 range)
    {
        return Random.Range(range.x, range.y);
    }

    public static int GetRandom(this Vector2Int range)
    {
        return Random.Range(range.x, range.y + 1);
    }

    public static Vector2 WorldToCanvasPosition(this Vector3 worldPosition, Canvas canvas, Camera worldCamera)
    {
        //Vector position (percentage from 0 to 1) considering camera size.
        //For example (0,0) is lower left, middle is (0.5,0.5)
        Vector2 viewportPoint = worldCamera.WorldToViewportPoint(worldPosition);

        var rootCanvasTransform = (canvas.isRootCanvas ? canvas.transform : canvas.rootCanvas.transform) as RectTransform;
        var rootCanvasSize = rootCanvasTransform!.rect.size;
        //Calculate position considering our percentage, using our canvas size
        //So if canvas size is (1100,500), and percentage is (0.5,0.5), current value will be (550,250)
        var rootCoord = (viewportPoint - rootCanvasTransform.pivot) * rootCanvasSize;
        if (canvas.isRootCanvas)
        {
            return rootCoord;
        }

        var rootToWorldPos = rootCanvasTransform.TransformPoint(rootCoord);
        return canvas.transform.InverseTransformPoint(rootToWorldPos);
    }
}