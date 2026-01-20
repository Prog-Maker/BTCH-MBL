// ReSharper disable UnusedMember.Global

using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

/// <summary>
///     UIExtensions v.1.0.3 | 08.06.2024
/// </summary>
/// Historey
/// v 1.0.2 17.05.2024 - add ToCanvasPosition, WorldToCanvas, ToCameraCanvasPosition methods
/// v.1.0.3 08.06.2024 - add DOScrollToCenter
public static class UIExtensions
{
    private static readonly Vector3[] _corners = new Vector3[4];

    /// <summary>
    ///     Transform the bounds of the current rect transform to the space of another transform.
    /// </summary>
    /// <param name="source">The rect to transform</param>
    /// <param name="target">The target space to transform to</param>
    /// <returns>The transformed bounds</returns>
    public static Bounds TransformBoundsTo(this RectTransform source, Transform target)
    {
        // Based on code in ScrollRect's internal GetBounds and InternalGetBounds methods
        var bounds = new Bounds();
        if (source == null)
        {
            return bounds;
        }

        source.GetWorldCorners(_corners);

        var vMin = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var vMax = new Vector3(float.MinValue, float.MinValue, float.MinValue);

        var matrix = target.worldToLocalMatrix;
        for (int j = 0; j < 4; j++)
        {
            var v = matrix.MultiplyPoint3x4(_corners[j]);
            vMin = Vector3.Min(v, vMin);
            vMax = Vector3.Max(v, vMax);
        }

        bounds = new Bounds(vMin, Vector3.zero);
        bounds.Encapsulate(vMax);

        return bounds;
    }

    /// <summary>
    ///     Normalize a distance to be used in verticalNormalizedPosition or horizontalNormalizedPosition.
    /// </summary>
    /// <param name="axis">Scroll axis, 0 = horizontal, 1 = vertical</param>
    /// <param name="distance">The distance in the scroll rect's view's coordiante space</param>
    /// <returns>The normalized scoll distance</returns>
    public static float NormalizeScrollDistance(this ScrollRect scrollRect, int axis, float distance)
    {
        // Based on code in ScrollRect's internal SetNormalizedPosition method
        var viewport = scrollRect.viewport;
        var viewRect = viewport != null ? viewport : scrollRect.GetComponent<RectTransform>();
        var viewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);

        var content = scrollRect.content;
        var contentBounds = content != null ? content.TransformBoundsTo(viewRect) : new Bounds();

        float hiddenLength = contentBounds.size[axis] - viewBounds.size[axis];
        return distance / hiddenLength;
    }

    /// <summary>
    ///     Scroll the target element to the vertical center of the scroll rect's viewport.
    ///     Assumes the target element is part of the scroll rect's contents.
    /// </summary>
    /// <param name="scrollRect">Scroll rect to scroll</param>
    /// <param name="target">Element of the scroll rect's content to center vertically</param>
    public static void ScrollToCenter(this ScrollRect scrollRect, RectTransform target)
    {
        // The scroll rect's view's space is used to calculate scroll position
        var view = scrollRect.viewport != null ? scrollRect.viewport : scrollRect.GetComponent<RectTransform>();

        // Calcualte the scroll offset in the view's space
        var viewRect = view.rect;
        var elementBounds = target.TransformBoundsTo(view);
        float offset = viewRect.center.y - elementBounds.center.y;

        // Normalize and apply the calculated offset
        float scrollPos = scrollRect.verticalNormalizedPosition - scrollRect.NormalizeScrollDistance(1, offset);
        scrollRect.verticalNormalizedPosition = Mathf.Clamp(scrollPos, 0f, 1f);
    }

    /// <summary>
    ///     Scroll the target element to the vertical center of the scroll rect's viewport.
    ///     Assumes the target element is part of the scroll rect's contents.
    /// </summary>
    /// <param name="scrollRect">Scroll rect to scroll</param>
    /// <param name="target">Element of the scroll rect's content to center vertically</param>
    public static void ScrollToCenterWithTween(this ScrollRect scrollRect, RectTransform target, float duration = 0.5f, Ease ease = Ease.InQuad, Action callback = null)
    {
        // The scroll rect's view's space is used to calculate scroll position
        var view = scrollRect.viewport != null ? scrollRect.viewport : scrollRect.GetComponent<RectTransform>();

        // Calcualte the scroll offset in the view's space
        var viewRect = view.rect;
        var elementBounds = target.TransformBoundsTo(view);
        float offset = viewRect.center.y - elementBounds.center.y;

        // Normalize and apply the calculated offset
        float scrollPos = scrollRect.verticalNormalizedPosition - scrollRect.NormalizeScrollDistance(1, offset);
        scrollRect.DOVerticalNormalizedPos(Mathf.Clamp(scrollPos, 0f, 1f), duration).SetEase(ease).SetUpdate(true).OnComplete(() => { callback?.Invoke(); });
    }

    public static void RefreshCanvas(this RectTransform target)
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(target);
        //Canvas.ForceUpdateCanvases();
    }

    


    public static void RefreshHierarchySize(this Transform transform)
    {
        while (true)
        {
            if (transform.GetComponent<ContentSizeFitter>() != null && transform.GetComponent<RectTransform>() != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(transform.GetComponent<RectTransform>());
            }

            var parent = transform.parent;
            if (parent != null)
            {
                transform = parent;
                continue;
            }

            break;
        }
    }

    public static void SetSprite(this Image image, Sprite sprite)
    {
        if (image.sprite == sprite)
        {
            return;
        }

        image.sprite = null;
        if (sprite != null)
        {
            image.sprite = sprite;
        }
    }

    public static async void SpawnSprite(this Image image, AssetReference reference, Action callback = null)
    {
        image.sprite = null;
        image.SetAlpha(0f);
        image.sprite = await reference.LoadAssetAsyncIfValid<Sprite>();
        image.SetAlpha(1f);
        callback?.Invoke();
    }

    public static async void SpawnSpriteWithFade(this Image image, AssetReference reference, Action callback = null)
    {
        image.sprite = null;
        image.SetAlpha(0f);
        image.sprite = await reference.LoadAssetAsyncIfValid<Sprite>();
        await image.DOFade(1f, 0.1f).SetEase(Ease.InSine).OnComplete(() => callback?.Invoke());
    }

    public static Vector2 WorldToCanvas(this Canvas canvas, Vector3 worldPosition, Camera camera = null)
    {
        if (camera == null)
        {
            camera = Camera.main;
        }
        if (camera == null)
        {
            throw new NullReferenceException("Camera is null.");
        }
        var viewportPosition = camera.WorldToViewportPoint(worldPosition);
        var canvasRect = canvas.GetComponent<RectTransform>();

        return new Vector2((viewportPosition.x * canvasRect.sizeDelta.x) - (canvasRect.sizeDelta.x * 0.5f),
                           (viewportPosition.y * canvasRect.sizeDelta.y) - (canvasRect.sizeDelta.y * 0.5f));
    }


    public static Vector2 ToCanvasPosition(this Vector3 worldPosition, Canvas canvas, Camera camera = null)
    {
        if (camera == null)
        {
            camera = Camera.main;
        }
        if (camera == null)
        {
            throw new NullReferenceException("Camera is null.");
        }
        var viewportPosition = camera.WorldToViewportPoint(worldPosition);
        var canvasRect = canvas.GetComponent<RectTransform>();

        return new Vector2((viewportPosition.x * canvasRect.sizeDelta.x) - (canvasRect.sizeDelta.x * 0.5f),
                           (viewportPosition.y * canvasRect.sizeDelta.y) - (canvasRect.sizeDelta.y * 0.5f));
    }

    public static Vector2 ToCameraCanvasPosition(this Vector3 worldPosition, RectTransform canvas, Camera camera = null)
    {
        if (camera == null)
        {
            camera = Camera.main;
        }
        if (camera == null)
        {
            throw new NullReferenceException("Camera is null.");
        }

        // convert screen coords
        Vector2 adjustedPosition = camera.WorldToScreenPoint(worldPosition);

        adjustedPosition.x *= canvas.rect.width / camera.pixelWidth;
        adjustedPosition.y *= canvas.rect.height / camera.pixelHeight;

        // set it
        return adjustedPosition - canvas.sizeDelta / 2f;
    }

    public static void DOScrollToCenter(this ScrollRect scrollRect, RectTransform target, float speed, Ease ease, RectTransform.Axis axis = RectTransform.Axis.Horizontal)
    {
        Canvas.ForceUpdateCanvases();
        // The scroll rect's view's space is used to calculate scroll position
        var view = scrollRect.viewport ?? scrollRect.GetComponent<RectTransform>();

        // Calcualte the scroll offset in the view's space
        var viewRect = view.rect;
        var elementBounds = target.TransformBoundsTo(view);

        // Normalize and apply the calculated offset
        if (axis == RectTransform.Axis.Vertical)
        {
            float offset = viewRect.center.y - elementBounds.center.y;
            float scrollPos = scrollRect.verticalNormalizedPosition - scrollRect.NormalizeScrollDistance(1, offset);
            float newPos = Mathf.Clamp(scrollPos, 0, 1);
            float duration = Mathf.Abs(newPos - scrollRect.verticalNormalizedPosition) / speed;
            scrollRect.DOVerticalNormalizedPos(newPos, duration).SetEase(ease);
        }
        else
        {
            float offset = viewRect.center.x - elementBounds.center.x;
            float scrollPos = scrollRect.horizontalNormalizedPosition - scrollRect.NormalizeScrollDistance(0, offset);
            float newPos = Mathf.Clamp(scrollPos, 0, 1);
            float duration = Mathf.Abs(newPos - scrollRect.verticalNormalizedPosition) / speed;
            scrollRect.DOHorizontalNormalizedPos(newPos, duration).SetEase(ease);
        }
    }
}