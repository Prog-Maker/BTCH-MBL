using System;
using System.Collections;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(GraphicRaycaster))]
public class UIView : UIViewBase<UIView>
{
    public static Action<UIView, UIViewBehaviorType> onUIViewAction = delegate { };
    public event Action EventBack;

    public bool useCustomStartAnchoredPosition;

    [ShowIf("useCustomStartAnchoredPosition")]
    public Vector3 customStartAnchoredPosition;

    public bool disableCanvasWhenHidden;
    public bool disableGameObjectWhenHidden = true;

    [Foldout("Behaviors")]
    public UIViewBehavior showBehavior = new(AnimationType.Show);

    [Foldout("Behaviors")]
    public UIViewBehavior hideBehavior = new(AnimationType.Hide);

    [Foldout("Behaviors")]
    public UIViewBehavior loopBehavior = new(AnimationType.Loop);

    #region Properties

    public Canvas Canvas
    {
        get
        {
            if (_canvas == null)
            {
                _canvas = GetComponent<Canvas>();
            }

            return _canvas;
        }
    }

    public CanvasGroup CanvasGroup
    {
        get
        {
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>();
            }

            return _canvasGroup;
        }
    }

    public Vector3 CurrentStartPosition => useCustomStartAnchoredPosition ? customStartAnchoredPosition : startPosition;

    public bool IsHidden => Visibility == VisibilityState.NotVisible;
    public bool IsHiding => Visibility == VisibilityState.Hiding;
    public bool IsShowing => Visibility == VisibilityState.Showing;
    public bool IsVisible => Visibility == VisibilityState.Visible;

    protected bool isBackEventDisabled;

    public VisibilityState Visibility
    {
        get => _visibility;
        set
        {
            _visibility = value;
            switch (value)
            {
                case VisibilityState.Visible:
                    VisibilityProgress = 1f;
                    break;

                case VisibilityState.NotVisible:
                    VisibilityProgress = 0f;
                    break;
            }
        }
    }

    public float VisibilityProgress { get => _visibilityProgress; set => _visibilityProgress = Mathf.Clamp01(value); }

    #endregion Properties

    #region Private Variables

    private Canvas _canvas;
    private CanvasGroup _canvasGroup;
    private float _visibilityProgress = 1f;
    private VisibilityState _visibility = VisibilityState.Visible;
    private Coroutine _showCoroutine;
    private Coroutine _hideCoroutine;

    private bool _initialized;

    #endregion Private Variables

    #region Unity Calls

    private void Update()
    {
        if (isBackEventDisabled)
        {
            return;
        }
        if (IsVisible && Input.GetKeyDown(KeyCode.Escape))
        {
            EventBack?.Invoke();
        }
    }

    #endregion Unity Calls

    #region Public Methods

    public void SetVisibility(bool visible, bool instantAction)
    {
        if (visible)
        {
            ShowView(instantAction);
        }
        else
        {
            HideView(instantAction);
        }
    }

    public void ShowView(bool instantAction = false)
    {
        if (showBehavior.InstantAnimation)
        {
            instantAction = true;
        }

        gameObject.SetActive(true);

        StopHide();

        if (!showBehavior.Animation.Enabled && !instantAction)
        {
            return;
        }

        if (Visibility == VisibilityState.Showing)
        {
            return;
        }

        _showCoroutine = StartCoroutine(ShowEnumerator(instantAction));
    }

    public void ShowView(float delay)
    {
        StartCoroutine(ShowWithDelayEnumerator(delay));
    }

    public void HideView(bool instantAction = false)
    {
        if (hideBehavior.InstantAnimation)
        {
            instantAction = true;
        }

        StopShow();

        if (!hideBehavior.Animation.Enabled && !instantAction)
        {
            return;
        }

        if (Visibility == VisibilityState.Hiding)
        {
            return;
        }

        if (!gameObject.activeSelf)
        {
            return;
        }

        //Debug.Log($"HideView: name = {gameObject.name}");
        _hideCoroutine = StartCoroutine(HideEnumerator(instantAction));
    }

    public void HideView(float delay)
    {
        StartCoroutine(HideWithDelayEnumerator(delay));
    }

    public void StartLoopAnimation()
    {
        if (!loopBehavior.Animation.Enabled)
        {
            return;
        }

        UIAnimator.MoveLoop(rectTransform, loopBehavior.Animation, CurrentStartPosition);
        UIAnimator.RotateLoop(rectTransform, loopBehavior.Animation, startRotation);
        UIAnimator.ScaleLoop(rectTransform, loopBehavior.Animation);
        UIAnimator.FadeLoop(rectTransform, loopBehavior.Animation);

        NotifySystemOfTriggeredBehavior(UIViewBehaviorType.Loop);
    }

    #endregion Public Methods

    protected void BackHandler()
    {
        EventBack?.Invoke();
    }
    #region Private Methods

    private IEnumerator ShowEnumerator(bool instantAction)
    {
        UIAnimator.StopAnimations(rectTransform, showBehavior.Animation.AnimationType);

        if (loopBehavior.Animation.Enabled)
        {
            UIAnimator.StopAnimations(rectTransform, loopBehavior.Animation.AnimationType);
        }

        Canvas.enabled = true;

        //MOVE
        var moveFrom = UIAnimator.GetAnimationMoveFrom(rectTransform, showBehavior.Animation, CurrentStartPosition);
        var moveTo = UIAnimator.GetAnimationMoveTo(rectTransform, showBehavior.Animation, CurrentStartPosition);
        if (!showBehavior.Animation.Move.Enabled || instantAction)
        {
            ResetPosition();
        }

        UIAnimator.Move(rectTransform, showBehavior.Animation, moveFrom, moveTo, instantAction);

        //ROTATE
        var rotateFrom = UIAnimator.GetAnimationRotateFrom(showBehavior.Animation, startRotation);
        var rotateTo = UIAnimator.GetAnimationRotateTo(showBehavior.Animation, startRotation);
        if (!showBehavior.Animation.Rotate.Enabled || instantAction)
        {
            ResetRotation();
        }

        UIAnimator.Rotate(rectTransform, showBehavior.Animation, rotateFrom, rotateTo, instantAction);

        //SCALE
        var scaleFrom = UIAnimator.GetAnimationScaleFrom(showBehavior.Animation, startScale);
        var scaleTo = UIAnimator.GetAnimationScaleTo(showBehavior.Animation, startScale);
        if (!showBehavior.Animation.Scale.Enabled || instantAction)
        {
            ResetScale();
        }

        UIAnimator.Scale(rectTransform, showBehavior.Animation, scaleFrom, scaleTo, instantAction);

        //FADE
        float fadeFrom = UIAnimator.GetAnimationFadeFrom(showBehavior.Animation, startAlpha);
        float fadeTo = UIAnimator.GetAnimationFadeTo(showBehavior.Animation, startAlpha);
        if (!showBehavior.Animation.Fade.Enabled || instantAction)
        {
            ResetAlpha();
        }

        UIAnimator.Fade(rectTransform, showBehavior.Animation, fadeFrom, fadeTo, instantAction);

        Visibility = VisibilityState.Showing;

        if (instantAction)
        {
            showBehavior.CallOnStartEvent();
        }

        NotifySystemOfTriggeredBehavior(UIViewBehaviorType.Show);

        float startTime = Time.realtimeSinceStartup;
        if (!instantAction)
        {
            float totalDuration = showBehavior.Animation.TotalDuration;
            float elapsedTime = startTime - Time.realtimeSinceStartup;
            float startDelay = showBehavior.Animation.StartDelay;
            bool invokedOnStart = false;
            while (elapsedTime <= totalDuration)
            {
                elapsedTime = Time.realtimeSinceStartup - startTime;

                if (!invokedOnStart && elapsedTime > startDelay)
                {
                    showBehavior.CallOnStartEvent();
                    invokedOnStart = true;
                }

                VisibilityProgress = elapsedTime / totalDuration;
                yield return null;
            }
        }

        showBehavior.CallOnFinishedEvent();

        Visibility = VisibilityState.Visible;

        StartLoopAnimation();
        _showCoroutine = null;
    }

    private IEnumerator HideWithDelayEnumerator(float delay)
    {
        if (delay > 0)
        {
            yield return new WaitForSecondsRealtime(delay);
        }

        HideView();
    }

    private IEnumerator ShowWithDelayEnumerator(float delay)
    {
        if (delay > 0)
        {
            yield return new WaitForSecondsRealtime(delay);
        }

        ShowView();
    }

    private IEnumerator HideEnumerator(bool instantAction)
    {
        UIAnimator.StopAnimations(rectTransform, hideBehavior.Animation.AnimationType);

        if (loopBehavior.Animation.Enabled)
        {
            UIAnimator.StopAnimations(rectTransform, loopBehavior.Animation.AnimationType);
        }

        //MOVE
        var moveFrom = UIAnimator.GetAnimationMoveFrom(rectTransform, hideBehavior.Animation, CurrentStartPosition);
        var moveTo = UIAnimator.GetAnimationMoveTo(rectTransform, hideBehavior.Animation, CurrentStartPosition);
        if (!hideBehavior.Animation.Move.Enabled || instantAction)
        {
            ResetPosition();
        }

        UIAnimator.Move(rectTransform, hideBehavior.Animation, moveFrom, moveTo, instantAction);

        //ROTATE
        var rotateFrom = UIAnimator.GetAnimationRotateFrom(hideBehavior.Animation, startRotation);
        var rotateTo = UIAnimator.GetAnimationRotateTo(hideBehavior.Animation, startRotation);
        if (!hideBehavior.Animation.Rotate.Enabled || instantAction)
        {
            ResetRotation();
        }

        UIAnimator.Rotate(rectTransform, hideBehavior.Animation, rotateFrom, rotateTo, instantAction);

        //SCALE
        var scaleFrom = UIAnimator.GetAnimationScaleFrom(hideBehavior.Animation, startScale);
        var scaleTo = UIAnimator.GetAnimationScaleTo(hideBehavior.Animation, startScale);
        if (!hideBehavior.Animation.Scale.Enabled || instantAction)
        {
            ResetScale();
        }

        UIAnimator.Scale(rectTransform, hideBehavior.Animation, scaleFrom, scaleTo, instantAction);

        //FADE
        float fadeFrom = UIAnimator.GetAnimationFadeFrom(hideBehavior.Animation, startAlpha);
        float fadeTo = UIAnimator.GetAnimationFadeTo(hideBehavior.Animation, startAlpha);
        if (!hideBehavior.Animation.Fade.Enabled || instantAction)
        {
            ResetAlpha();
        }

        UIAnimator.Fade(rectTransform, hideBehavior.Animation, fadeFrom, fadeTo, instantAction);

        Visibility = VisibilityState.Hiding;
        if (_initialized)
        {
            if (instantAction)
            {
                hideBehavior.CallOnStartEvent();
            }

            NotifySystemOfTriggeredBehavior(UIViewBehaviorType.Hide);
        }

        float startTime = Time.realtimeSinceStartup;
        if (!instantAction)
        {
            float totalDuration = hideBehavior.Animation.TotalDuration;
            float elapsedTime = startTime - Time.realtimeSinceStartup;
            float startDelay = hideBehavior.Animation.StartDelay;
            bool invokedOnStart = false;
            while (elapsedTime <= totalDuration)
            {
                elapsedTime = Time.realtimeSinceStartup - startTime;

                if (!invokedOnStart && elapsedTime > startDelay)
                {
                    hideBehavior.CallOnStartEvent();
                    invokedOnStart = true;
                }

                VisibilityProgress = 1 - elapsedTime / totalDuration;
                yield return null;
            }

            yield return new WaitForSecondsRealtime(UISettings.DISABLE_WHEN_HIDDEN_TIME_BUFFER);
        }

        if (_initialized)
        {
            hideBehavior.CallOnFinishedEvent();
        }

        Visibility = VisibilityState.NotVisible;

        Canvas.enabled = !disableCanvasWhenHidden;
        gameObject.SetActive(!disableGameObjectWhenHidden);
        _hideCoroutine = null;
        if (!_initialized)
        {
            _initialized = true;
        }
    }

    private void StopHide()
    {
        if (_hideCoroutine == null)
        {
            return;
        }

        StopCoroutine(_hideCoroutine);
        _hideCoroutine = null;
        Visibility = VisibilityState.NotVisible;
        UIAnimator.StopAnimations(rectTransform, AnimationType.Hide);
    }

    private void StopShow()
    {
        if (_showCoroutine == null)
        {
            return;
        }

        StopCoroutine(_showCoroutine);
        _showCoroutine = null;
        Visibility = VisibilityState.Visible;
        UIAnimator.StopAnimations(rectTransform, AnimationType.Show);
    }

    public void NotifySystemOfTriggeredBehavior(UIViewBehaviorType behaviorType)
    {
        onUIViewAction?.Invoke(this, behaviorType);
    }

    #endregion Private Methods

    #region GUI

    [Button]
    public void LoadPresets()
    {
        showBehavior.LoadPreset();
        hideBehavior.LoadPreset();
        loopBehavior.LoadPreset();
    }

    //[Button("Show")]
    //private void ShowInEditor()
    //{
    //    ShowView();
    //}

    //[Button("Hide")]
    //private void HideInEditor()
    //{
    //    HideView();
    //}

    #endregion GUI
}

public enum VisibilityState
{
    Visible = 0,
    NotVisible = 1,
    Hiding = 2,
    Showing = 3
}