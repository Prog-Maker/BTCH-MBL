using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdaptiveElement : MonoBehaviour
{
    [Serializable]
    public class Layout
    {
        public string name;
        public float aspectRatio;

        public bool changedCanvas;
        public float matchWidthOrHeight;

        public bool changedPosition;
        public Vector2 localPosition;

        public bool changedAnchored;
        public Vector2 anchoredPosition;

        public bool changedSize;
        public Vector2 size;

        public bool changedScale;
        public Vector3 localScale;

        public bool chRectOffsetMax;
        public Vector2 offsetMax;

        public bool changedFont;
        public int fontSize;

        public bool chGridLayoutGroup;
        public Vector2 gridCellSize;
        public Vector2 gridSpacing;

        public bool chVerticalLayoutGroup;
        public int verticalGroupBottom;
        public float verticalGroupSpacing;
    }

    public List<Layout> layouts = new List<Layout>();

    private void Awake()
    {
        AddListener();
        UpdateLayout();
    }

    //
    //private void Start()
    //{
    //    UpdateLayout();
    //}

#if UNITY_EDITOR
    private int prevW, prevH;

    //
    private void CheckScreenChanged()
    {
        if (Screen.width != prevW || Screen.height != prevH)
        {
            prevW = Screen.width;
            prevH = Screen.height;
            UpdateLayout();
        }
    }

#endif

    private void AddListener()
    {
        var uiView = GetComponent<UIView>();
        if (uiView == null)
        {
            return;
        }

        uiView.showBehavior.OnStart += UpdateLayout;
        uiView.showBehavior.OnFinished += UpdateLayout;
    }

    private void UpdateLayout(GameObject obj)
    {
        UpdateLayout();
    }

    private void UpdateLayout()
    {
        if (layouts.Count < 1)
        {
            return;
        }

        float aspectRato = (float)Screen.width / Screen.height;
        float d = float.MaxValue;
        int l = layouts.Count;
        int ri = 0;

        for (int i = 0; i < l; ++i)
        {
            float nd = Mathf.Abs(layouts[i].aspectRatio - aspectRato);
            if (nd < d)
            {
                d = nd;
                ri = i;
            }
        }

        OnChangeAspectRation(layouts[ri]);

#if UNITY_EDITOR
        prevW = Screen.width;
        prevH = Screen.height;
        InvokeRepeating(nameof(CheckScreenChanged), 1f, 0.5f);
#endif
    }

    //
    private void OnChangeAspectRation(Layout layout)
    {
        if (layout.changedCanvas)
        {
            CanvasScaler canvasScaler = GetComponent<CanvasScaler>();
            if (canvasScaler != null) canvasScaler.matchWidthOrHeight = layout.matchWidthOrHeight;
        }
        else
        {
            RectTransform rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                if (layout.changedSize) rectTransform.sizeDelta = layout.size;
                if (layout.changedPosition) rectTransform.localPosition = layout.localPosition;
                if (layout.changedAnchored) rectTransform.anchoredPosition = layout.anchoredPosition;
                if (layout.changedScale) rectTransform.localScale = layout.localScale;
                if (layout.chRectOffsetMax) rectTransform.offsetMax = layout.offsetMax;

                if (layout.changedFont)
                {
                    Text text = GetComponent<Text>();
                    if (text != null) text.fontSize = layout.fontSize;
                }
            }

            if (layout.chGridLayoutGroup)
            {
                GridLayoutGroup gridLayoutGroup = GetComponent<GridLayoutGroup>();
                if (gridLayoutGroup != null)
                {
                    gridLayoutGroup.cellSize = layout.gridCellSize;
                    gridLayoutGroup.spacing = layout.gridSpacing;
                }
            }

            if (layout.chVerticalLayoutGroup)
            {
                VerticalLayoutGroup verticalLayoutGroup = GetComponent<VerticalLayoutGroup>();
                if (verticalLayoutGroup != null)
                {
                    verticalLayoutGroup.padding.bottom = layout.verticalGroupBottom;
                    verticalLayoutGroup.spacing = layout.verticalGroupSpacing;
                }
            }
        }
    }
}