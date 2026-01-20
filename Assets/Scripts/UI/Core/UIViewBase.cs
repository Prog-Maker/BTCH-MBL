using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public abstract class UIViewBase<T> : MonoBehaviour
{
    #region Static Properties

    protected UISettings settings;

    public static readonly List<T> database = new List<T>();

    #endregion Static Properties

    #region Properties

    public RectTransform rectTransform
    {
        get
        {
            if (_rectTransform == null)
            {
                _rectTransform = GetComponent<RectTransform>();
            }

            return _rectTransform;
        }
    }

    #endregion Properties

    #region Private Variables

    protected Vector3 startPosition = UIAnimator.DEFAULT_START_POSITION;
    protected Vector3 startRotation = UIAnimator.DEFAULT_START_ROTATION;
    protected Vector3 startScale = UIAnimator.DEFAULT_START_SCALE;
    protected float startAlpha = UIAnimator.DEFAULT_START_ALPHA;
    private RectTransform _rectTransform;

    #endregion Private Variables

    #region Unity Methods

    protected virtual void Awake()
    {
        database.Add(GetComponent<T>());
        UpdateStartValues();
    }

    protected virtual void OnDestroy()
    {
        database.Remove(GetComponent<T>());
    }

    public virtual bool IsActive()
    {
        return isActiveAndEnabled;
    }

    public bool IsDestroyed()
    {
        return this == null;
    }

    #endregion Unity Methods

    #region Public Methods

    public virtual void ResetToStartValues()
    {
        UIAnimator.ResetCanvasGroup(rectTransform);
        ResetPosition();
        ResetRotation();
        ResetScale();
        ResetAlpha();
    }

    public virtual void ResetPosition()
    {
        rectTransform.anchoredPosition3D = startPosition;
    }

    public virtual void ResetRotation()
    {
        rectTransform.localEulerAngles = startRotation;
    }

    public virtual void ResetScale()
    {
        rectTransform.localScale = new Vector3(startScale.x, startScale.y, 1f);
    }

    public virtual void ResetAlpha()
    {
        if (rectTransform.GetComponent<CanvasGroup>() != null)
        {
            rectTransform.GetComponent<CanvasGroup>().alpha = startAlpha;
        }
    }

    public virtual void UpdateStartValues()
    {
        UpdateStartPosition();
        UpdateStartRotation();
        UpdateStartScale();
        UpdateStartAlpha();
    }

    public virtual void UpdateStartPosition()
    {
        startPosition = rectTransform.anchoredPosition3D;
    }

    public virtual void UpdateStartRotation()
    {
        startRotation = rectTransform.localEulerAngles;
    }

    public virtual void UpdateStartScale()
    {
        var localScale = rectTransform.localScale;
        startScale = new Vector3(localScale.x, localScale.y, 1f);
    }

    public virtual void UpdateStartAlpha()
    {
        startAlpha = rectTransform.GetComponent<CanvasGroup>() == null ? 1 : rectTransform.GetComponent<CanvasGroup>().alpha;
    }

    #endregion Public Methods

    #region Protected Methods

    protected static void RemoveAnyNullReferencesFromTheDatabase()
    {
        for (int i = database.Count - 1; i >= 0; i--)
        {
            if (database[i] == null)
            {
                database.RemoveAt(i);
            }
        }
    }

    #endregion Protected Methods
}