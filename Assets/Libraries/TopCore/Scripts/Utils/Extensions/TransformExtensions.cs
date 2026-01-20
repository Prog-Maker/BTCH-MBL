// ReSharper disable UnusedMember.Global

using System.Linq;
using UnityEngine;

/// <summary>
///     TransformExtensions v.1.0.0 | 01.01.2022
/// </summary>
public static class TransformExtensions
{
    #region Public Methods

    public static void SetX(this Transform aTransform, float aValue)
    {
        var v = aTransform.position;
        v.x = aValue;
        aTransform.position = v;
    }

    public static void SetY(this Transform aTransform, float aValue)
    {
        var v = aTransform.position;
        v.y = aValue;
        aTransform.position = v;
    }

    public static void SetZ(this Transform aTransform, float aValue)
    {
        var v = aTransform.position;
        v.z = aValue;
        aTransform.position = v;
    }

    public static void SetLocalX(this Transform aTransform, float aValue)
    {
        Vector3 v = aTransform.localPosition;
        v.x = aValue;
        aTransform.localPosition = v;
    }

    public static void SetLocalY(this Transform aTransform, float aValue)
    {
        var v = aTransform.localPosition;
        v.y = aValue;
        aTransform.localPosition = v;
    }

    public static void SetLocalZ(this Transform aTransform, float aValue)
    {
        Vector3 v = aTransform.localPosition;
        v.z = aValue;
        aTransform.localPosition = v;
    }

    public static void SetLocalRotationX(this Transform aTransform, float aValue)
    {
        var v = aTransform.localEulerAngles;
        v.x = aValue;
        aTransform.localEulerAngles = v;
    }

    public static void SetLocalRotationY(this Transform aTransform, float aValue)
    {
        var v = aTransform.localEulerAngles;
        v.y = aValue;
        aTransform.localEulerAngles = v;
    }

    public static void SetLocalRotationZ(this Transform aTransform, float aValue)
    {
        var v = aTransform.localEulerAngles;
        v.z = aValue;
        aTransform.localEulerAngles = v;
    }

    public static void SetLocalScale(this Transform aTransform, float aValue)
    {
        aTransform.localScale = new Vector3(aValue, aValue, aValue);
    }

    public static void SetLocalScaleX(this Transform aTransform, float aValue)
    {
        var v = aTransform.localScale;
        v.x = aValue;
        aTransform.localScale = v;
    }

    public static void SetLocalScaleY(this Transform aTransform, float aValue)
    {
        var v = aTransform.localScale;
        v.y = aValue;
        aTransform.localScale = v;
    }

    public static void SetLocalScaleZ(this Transform aTransform, float aValue)
    {
        var v = aTransform.localScale;
        v.z = aValue;
        aTransform.localScale = v;
    }

    public static void DestroyChildrenImmediate(this Transform parent)
    {
        while (parent.childCount > 0)
        {
            Object.DestroyImmediate(parent.GetChild(0).gameObject);
        }
    }

    public static void DestroyChildren(this Transform parent)
    {
        foreach (Transform child in parent)
        {
            Object.Destroy(child.gameObject);
        }
    }

    public static GameObject[] GetAllChildren(this Transform parent)
    {
        var children = (from Transform child in parent select child.gameObject).ToArray();
        return children;
    }

    public static void SetLeft(this RectTransform rt, float left)
    {
        rt.offsetMin = new Vector2(left, rt.offsetMin.y);
    }

    public static void SetRight(this RectTransform rt, float right)
    {
        rt.offsetMax = new Vector2(-right, rt.offsetMax.y);
    }

    public static void SetTop(this RectTransform rt, float top)
    {
        rt.offsetMax = new Vector2(rt.offsetMax.x, -top);
    }

    public static void SetBottom(this RectTransform rt, float bottom)
    {
        rt.offsetMin = new Vector2(rt.offsetMin.x, bottom);
    }

    public static void SetHeight(this RectTransform rt, float height)
    {
        rt.sizeDelta = new Vector2(rt.sizeDelta.x, height);
    }

    public static void SetWidth(this RectTransform rt, float width)
    {
        rt.sizeDelta = new Vector2(width, rt.sizeDelta.y);
    }

    public static void CopySizeAndPositionTo(this RectTransform rt, RectTransform target)
    {
        var originParent = target.parent;
        target.SetParent(rt.parent);
        target.anchorMin = rt.anchorMin;
        target.anchorMax = rt.anchorMax;
        target.anchoredPosition = rt.anchoredPosition;
        target.sizeDelta = rt.sizeDelta;
        target.anchoredPosition = target.anchoredPosition;
        target.SetParent(originParent);
    }

    public static void FitToParent(this RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
    }

    #endregion Public Methods
}