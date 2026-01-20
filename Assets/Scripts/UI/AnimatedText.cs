using System.Threading;
using DG.Tweening;
using NaughtyAttributes;
using TMPro;
using TopCore;
using UnityEngine;

public class AnimatedText : MonoBehaviour
{
    public bool autoStart;
    public float startDelay = 1f;

    [Header("Color Animation")]
    public bool colorAnimation = true;

    [ShowIf("colorAnimation")]
    public float colorLoopDelay = 1f;

    [ShowIf("colorAnimation")]
    public Color color = Color.yellow;

    public Color[] colors;

    [ShowIf("colorAnimation")]
    public float colorDuration = 0.5f;

    [ShowIf("colorAnimation")]
    public float colorCharDelay = 0.2f;

    [ShowIf("colorAnimation")]
    public Ease colorEase = Ease.InSine;

    [Header("Scale Animation")]
    public bool scaleAnimation = true;

    [ShowIf("scaleAnimation")]
    public float scaleLoopDelay = 1f;

    [ShowIf("scaleAnimation")]
    public float scaleValue = 1.1f;

    [ShowIf("scaleAnimation")]
    public float scaleDuration = 0.5f;

    [ShowIf("scaleAnimation")]
    public float scaleCharDelay = 0.2f;

    [ShowIf("scaleAnimation")]
    public Ease scaleEase = Ease.InSine;

    [Header("Offset Animation")]
    public bool offsetAnimation = true;

    [ShowIf("offsetAnimation")]
    public float offsetLoopDelay = 1f;

    [ShowIf("offsetAnimation")]
    public float offsetValue = 30f;

    [ShowIf("offsetAnimation")]
    public float offsetDuration = 0.2f;

    [ShowIf("offsetAnimation")]
    public float offsetCharDelay = 0.2f;

    [ShowIf("offsetAnimation")]
    public Ease offsetEase = Ease.InSine;

    private DOTweenTMPAnimator _tmpAnimator;
    private Sequence _colorSequence;
    private Sequence _scaleSequence;
    private Sequence _offsetSequence;
    private CancellationTokenSource _token;
    private CancellationTokenSource _tokenColor;
    private CancellationTokenSource _tokenScale;
    private CancellationTokenSource _tokenOffset;
    private TMP_Text _text;

    private void Start()
    {
        if (_tmpAnimator == null)
        {
            Init();
        }
    }

    private void OnEnable()
    {
        if (autoStart)
        {
            StartAnimate();
        }
    }

    private void OnDisable()
    {
        if (autoStart)
        {
            StopAnimate();
        }
    }

    private void Init()
    {
        _text = GetComponent<TMP_Text>();
        _tmpAnimator = new DOTweenTMPAnimator(_text);
    }

    public void StartAnimate()
    {
        if (_tmpAnimator == null)
        {
            Init();
        }

        StartAnimations();
    }

    public void StopAnimate()
    {
        _token?.Cancel();
        _tokenColor?.Cancel();
        _tokenScale?.Cancel();
        _tokenOffset?.Cancel();

        _colorSequence?.Kill();
        _scaleSequence?.Kill();
        _offsetSequence?.Kill();

        _tmpAnimator?.Reset();
    }

    private async void StartAnimations()
    {
        _token = new CancellationTokenSource();
        bool isCanceled = await UniTaskEx.Delay(startDelay, _token.Token, true).SuppressCancellationThrow();

        if (isCanceled)
        {
            return;
        }

        if (colorAnimation)
        {
            StartColorAnimation();
        }

        if (scaleAnimation)
        {
            StartScaleAnimation();
        }

        if (offsetAnimation)
        {
            StartOffsetAnimation();
        }
    }

    private async void StartColorAnimation(float delay = 0f)
    {
        _tokenColor = new CancellationTokenSource();
        bool isCanceled = await UniTaskEx.Delay(delay, _tokenColor.Token, true).SuppressCancellationThrow();

        if (isCanceled)
        {
            return;
        }

        if (_tmpAnimator == null)
        {
            Debug.LogError($"_tmpAnimator is null on {gameObject.name}");
            return;
        }

        _colorSequence = DOTween.Sequence();
        for (int i = 0; i < _tmpAnimator.textInfo.characterCount; i++)
        {
            var nextColor = colors.Length > 0 ? colors.GetRandom() : color;
            if (i == _tmpAnimator.textInfo.characterCount - 1)
            {
                _colorSequence.Insert(0, _tmpAnimator.DOColorChar(i, nextColor, colorDuration / 2f)
                                                     .SetDelay(i * colorCharDelay)
                                                     .SetLoops(2, LoopType.Yoyo)
                                                     .SetUpdate(true)
                                                     .SetEase(colorEase)
                                                     .OnComplete(() => { StartColorAnimation(colorLoopDelay); }));
            }
            else
            {
                var tween = _tmpAnimator.DOColorChar(i, nextColor, colorDuration / 2f)
                                        .SetDelay(i * colorCharDelay)
                                        .SetLoops(2, LoopType.Yoyo)
                                        .SetUpdate(true)
                                        .SetEase(colorEase);
                if (tween != null)
                {
                    _colorSequence.Insert(0, tween);
                }
            }
        }
    }

    private async void StartScaleAnimation(float delay = 0f)
    {
        _tokenScale = new CancellationTokenSource();
        bool isCanceled = await UniTaskEx.Delay(delay, _tokenScale.Token, true).SuppressCancellationThrow();

        if (isCanceled)
        {
            return;
        }

        _scaleSequence = DOTween.Sequence();
        for (int i = 0; i < _tmpAnimator.textInfo.characterCount; i++)
        {
            if (i == _tmpAnimator.textInfo.characterCount - 1)
            {
                _scaleSequence.Insert(0, _tmpAnimator.DOScaleChar(i, scaleValue, scaleDuration / 2f)
                                                     .SetDelay(i * scaleCharDelay)
                                                     .SetLoops(2, LoopType.Yoyo)
                                                     .SetUpdate(true)
                                                     .SetEase(scaleEase)
                                                     .OnComplete(() => StartScaleAnimation(scaleLoopDelay)));
            }
            else
            {
                var tween = _tmpAnimator.DOScaleChar(i, scaleValue, scaleDuration / 2f)
                                        .SetDelay(i * scaleCharDelay)
                                        .SetLoops(2, LoopType.Yoyo)
                                        .SetUpdate(true)
                                        .SetEase(scaleEase);

                if (tween != null)
                {
                    _scaleSequence.Insert(0, tween);
                }
            }
        }
    }

    private async void StartOffsetAnimation(float delay = 0f)
    {
        _tokenOffset = new CancellationTokenSource();
        bool isCanceled = await UniTaskEx.Delay(delay, _tokenOffset.Token, true).SuppressCancellationThrow();

        if (isCanceled)
        {
            return;
        }

        _offsetSequence = DOTween.Sequence();
        for (int i = 0; i < _tmpAnimator.textInfo.characterCount; i++)
        {
            if (i == _tmpAnimator.textInfo.characterCount - 1)
            {
                _offsetSequence.Insert(0, _tmpAnimator.DOOffsetChar(i, Vector3.up * offsetValue, offsetDuration / 2f)
                                                      .SetDelay(i * offsetCharDelay)
                                                      .SetLoops(2, LoopType.Yoyo)
                                                      .SetUpdate(true)
                                                      .SetEase(offsetEase)
                                                      .OnComplete(() => StartOffsetAnimation(offsetLoopDelay)));
            }
            else
            {
                var tween = _tmpAnimator.DOOffsetChar(i, Vector3.up * offsetValue, offsetDuration / 2f)
                                        .SetDelay(i * offsetCharDelay)
                                        .SetLoops(2, LoopType.Yoyo)
                                        .SetUpdate(true)
                                        .SetEase(offsetEase);
                if (tween != null)
                {
                    _offsetSequence.Insert(0, tween);
                }
            }
        }
    }
}