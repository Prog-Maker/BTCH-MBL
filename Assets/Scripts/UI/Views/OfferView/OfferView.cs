using System;
using System.Collections.Generic;
using Anthill.Inject;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using StoreOffer;
using TMPro;
using TopCore.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class OfferView : UIView
    {
        public event Action EventClose;
        public event Action EventBuy;

        #region Public Variables

        public Button closeButton;
        public Button buyButton;
        public RectTransform itemsContainer;
        public RectTransform container;
        public RectTransform content;
        public StoreProductUi storeProductUi;
        public TMP_Text contentTitleText;
        public StoreContentItemUI contentItemPrefab;
        public float showContentItemDelay = 0.1f;

        [Header("Claim Animation")]
        public RectTransform claimMoveTarget;
        public TweenSettings claimMoveTween;
        public TweenSettings claimScaleTween;
        public TweenSettings itemsPurchasedTextTween;
        public TMP_Text itemsPurchasedText;
        public ParticleSystem itemsPurchasedParticle;
        public string itemsPurchasedAudioClipName;

        #endregion Public Variables

        private bool _isHasHandlers;
        private Sequence _sequence;
        private readonly List<StoreContentItemUI> _contentItems = new();
        [Inject] private SoundManager _soundManager;

        protected override void Awake()
        {
            base.Awake();
            this.InjectMono();
        }

        private void OnDisable()
        {
            _sequence?.Kill();
        }

        #region Public Methods

        public async void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            await UniTask.DelayFrame(1);
            ResizeContainer();
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
        }

        public void HideOnClick()
        {
            OnCloseClick();
        }

        public async void Prepare(StoreProductInfo productInfo)
        {
            contentTitleText.alpha = 1f;
            _contentItems.Clear();
            itemsPurchasedText.gameObject.SetActive(false);
            storeProductUi.PrepareItem(productInfo);
            storeProductUi.Show(true);
            itemsContainer.DestroyChildren();
            buyButton.gameObject.SetActive(true);

            float delay = 0f;
            foreach (var contentItem in productInfo.content)
            {
                var contentItemUI = Instantiate(contentItemPrefab, itemsContainer);
                contentItemUI.Prepare(contentItem.label, contentItem.icon).Show(Easing.Sinusoidal.In(delay));
                _contentItems.Add(contentItemUI);
                delay += showContentItemDelay;
            }

            await UniTask.WaitForEndOfFrame(this);
            ResizeContainer();
        }

        public void ShowClaimAnimation(Action callback)
        {
            void StartAnimation()
            {
                var viewCanvas = itemsContainer.GetComponentInParent<Canvas>();
                _sequence = DOTween.Sequence();
                var targetPosition = claimMoveTarget.transform.position;
                float delay = 0f;
                foreach (var contentItem in _contentItems)
                {
                    var image = contentItem.iconImage;
                    var canvas = image.gameObject.AddComponent<Canvas>();
                    canvas.overrideSorting = true;
                    canvas.sortingOrder = viewCanvas.sortingOrder + 1;
                    canvas.sortingLayerName = viewCanvas.sortingLayerName;

                    _sequence.Insert(0, image.rectTransform
                                             .DOMove(targetPosition, claimMoveTween.duration)
                                             .SetDelay(claimMoveTween.delay + delay)
                                             .SetEase(claimMoveTween.ease));
                    _sequence.Insert(0, image.rectTransform
                                             .DOScale(claimScaleTween.value, claimScaleTween.duration)
                                             .SetDelay(claimScaleTween.delay + delay)
                                             .SetEase(claimScaleTween.ease));

                    contentItem.titleText.DOFade(0f, 0.2f).SetEase(Ease.InSine);
                    delay += 0.1f;
                }

                _sequence.OnComplete(callback.Invoke);
            }

            void HideBannerProperties()
            {
                buyButton.gameObject.SetActive(false);
                storeProductUi.DisablePropertiesInUi();
            }

            _soundManager.PlayAudioClip(itemsPurchasedAudioClipName);
            itemsPurchasedParticle.Play();
            storeProductUi.Hide(false, 0f, HideBannerProperties);
            itemsPurchasedText.gameObject.SetActive(true);
            itemsPurchasedText.alpha = 0f;
            itemsPurchasedText.DOFade(1f, itemsPurchasedTextTween.duration)
                              .SetEase(itemsPurchasedTextTween.ease)
                              .SetDelay(itemsPurchasedTextTween.delay)
                              .OnComplete(StartAnimation);
            contentTitleText.DOFade(0f, itemsPurchasedTextTween.duration)
                            .SetEase(itemsPurchasedTextTween.ease)
                            .SetDelay(itemsPurchasedTextTween.delay);
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            if (_isHasHandlers)
            {
                return;
            }

            _isHasHandlers = true;
            closeButton.onClick.AddListener(OnCloseClick);
            buyButton.onClick.AddListener(OnBuyClick);
        }

        private void RemoveHandlers()
        {
            if (!_isHasHandlers)
            {
                return;
            }

            _isHasHandlers = false;
            closeButton.onClick.RemoveListener(OnCloseClick);
            buyButton.onClick.RemoveListener(OnBuyClick);
        }

        private void ResizeContainer()
        {
            content.ForceUpdateRectTransforms();
            content.RefreshHierarchySize();
            container.sizeDelta = new Vector2(container.sizeDelta.x, content.sizeDelta.y);
        }

        #endregion Private Methods

        #region Event Handlers

        private void OnCloseClick()
        {
            EventClose?.Invoke();
        }

        private void OnBuyClick()
        {
            EventBuy?.Invoke();
        }

        #endregion Event Handlers
    }
}