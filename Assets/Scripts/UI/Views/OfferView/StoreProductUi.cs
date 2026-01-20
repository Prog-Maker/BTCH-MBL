using System;
using System.Collections.Generic;
using System.Linq;
using Anthill.Inject;
using StandaloneHumster;
using DG.Tweening;
using NaughtyAttributes;
using TMPro;
using TopCore;
using TopCore.Store;
using TopCore.UI;
using UnityEngine;
using UnityEngine.UI;

namespace StoreOffer
{
    public class StoreProductUi : MonoBehaviour
    {
        public event Action EventDataUpdated;
        public event Action<string> EventClick;
        public event Action<string, PropertyNameEnum> EventPropertyClick;
        public event Action<string>  EventTimerComplete;

        #region Inner Classes

        [Serializable]
        public class StoreProductPropertyUi
        {
            public PropertyNameEnum propertyName;
            public GameObject container;
            public TMP_Text text;
            public Button button;

            [ShowIf(nameof(isTimer))] [AllowNesting] public StoreProductTimerUi storeProductTimerUi;
            
            private bool isTimer => propertyName is PropertyNameEnum.Timer or PropertyNameEnum.FakeTimer;
        }

        #endregion Inner Classes

        public Button button;
        public Image backgroundImage;
        public Image iconImage;
        public Image lockImage;
        public bool showContent;
        [ShowIf(nameof(showContent))] public RectTransform contentContainer;
        [ShowIf(nameof(showContent))] public ProductContentElement contentElementPrefab;

        public StoreProductPropertyUi[] storeProductProperties;
        public RectAnimator rectAnimator;
        public string itemId { get; private set; }
        public RectTransform rectTransform => (RectTransform)transform;
        public GameObject[] hideOnTimerObjects;

        [Inject] private OfferManager _offerManager;
        private StoreProductInfo _productInfo;
        private bool _isRectAnimatorPrepared;
        private readonly List<ProductContentElement> _productContentElements = new();

        #region Unity Calls

        private void Awake()
        {
            this.InjectMono();

            PrepareRectAnimator();
            if (lockImage != null)
            {
                lockImage.gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            AddListeners();
        }

        private void OnDisable()
        {
            if (rectAnimator != null)
            {
                rectAnimator.Kill(rectTransform);
            }

            RemoveListeners();
        }

        #endregion Unity Calls

        #region Public Methods

        public void PrepareItem(StoreProductInfo productInfo)
        {
            PrepareRectAnimator();
            _productInfo = productInfo;
            itemId = productInfo.storeProductId;

            transform.localScale = Vector3.one;

            if (backgroundImage != null && productInfo.background != null)
            {
                backgroundImage.sprite = productInfo.background;
            }

            if (iconImage != null)
            {
                iconImage.sprite = productInfo.icon;
            }

            //UpdateProductProperties(productInfo);
            UpdateItem(productInfo);
            UpdateContent(productInfo.content);
        }


        public void UpdateItem(StoreProductInfo storeProductInfo)
        {
            UpdateProductProperties(storeProductInfo);
            var priceProperty = storeProductInfo.properties.FirstOrDefault(p => p.Key == PropertyNameEnum.Price);
            UpdatePriceText(priceProperty.Value);
            
            EventDataUpdated?.Invoke();
        }

        private void UpdateTimerState(StoreProductInfo productInfo)
        {
            var timerProperty = GetPropertyUi(PropertyNameEnum.Timer);
            if (timerProperty == null || timerProperty.storeProductTimerUi == null)
            {
                return;
            }

            if (timerProperty.storeProductTimerUi.IsTimerActive())
            {
                ShowTimer(true);
            }
            timerProperty.storeProductTimerUi.UpdateTimerState(productInfo);
            bool isButtonAlwaysActive = productInfo.showViewOnClick;
            UpdateTimerPanel(timerProperty, isButtonAlwaysActive);
        }

        public void Show(bool instant = false, float delay = 0f, Action callback = null)
        {
            if (rectAnimator == null)
            {
                gameObject.SetActive(true);
                return;
            }

            rectAnimator.SetOnShow(rectTransform, callback).Show(rectTransform, delay, instant);
        }

        public void Hide(bool instant = false, float delay = 0f, Action callback = null)
        {
            if (rectAnimator == null)
            {
                gameObject.SetActive(false);
                return;
            }

            rectAnimator.SetOnHide(rectTransform, callback).Hide(rectTransform, delay, instant);
        }

        public void DisablePropertiesInUi()
        {
            foreach (var element in storeProductProperties)
            {
                if (element.container != null)
                {
                    element.container.SetActive(false);
                }
            }
        }

        public Vector3 GetContentPosition(CurrencyNameEnum currencyType)
        {
            foreach (var productContentElement in _productContentElements)
            {
                switch (currencyType)
                {
                    case CurrencyNameEnum.None:
                        break;
                    case CurrencyNameEnum.Money:
                        //if (productContentElement.contentType == ProductContentTypeEnum.Gold)
                        //{
                        //    return productContentElement.transform.position;
                        //}
                        break;
                    case CurrencyNameEnum.Gems:
                        if (productContentElement.contentType == ProductContentTypeEnum.Currency)
                        {
                            return productContentElement.transform.position;
                        }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(currencyType), currencyType, null);
                }
            }  
            return Vector3.zero;
        }

        #endregion Public Methods

        #region Private Methods
        private void UpdateContent(List<StoreProductInfo.ProductContentItem> content)
        {
            if (!showContent)
            {
                return;
            }

            contentContainer.DestroyChildren();
            foreach (var item in content)
            {
                var contentElement = Instantiate(contentElementPrefab, contentContainer);
                contentElement.Prepare(item.contentType, item.icon, item.label);
                _productContentElements.Add(contentElement);
            }
        }

        private void OnButtonClick()
        {
            EventClick?.Invoke(itemId);
        }

        private void AddListeners()
        {
            button.onClick.AddListener(OnButtonClick);
            var timerProperty = GetPropertyUi(PropertyNameEnum.Timer);
            if (timerProperty == null || timerProperty.storeProductTimerUi == null)
            {
                return;
            }

            timerProperty.storeProductTimerUi.EventStart += TimerStartHandler;
            timerProperty.storeProductTimerUi.EventComplete += TimerCompleteHandler;

            foreach (var property in storeProductProperties)
            {
                if (property.button != null)
                {
                    property.button.onClick.AddListener(()=> EventPropertyClick?.Invoke(itemId, property.propertyName));
                }
            }
        }

        private void RemoveListeners()
        {
            button.onClick.RemoveListener(OnButtonClick);
            var timerProperty = GetPropertyUi(PropertyNameEnum.Timer);
            if (timerProperty == null || timerProperty.storeProductTimerUi == null)
            {
                return;
            }

            timerProperty.storeProductTimerUi.EventStart -= TimerStartHandler;
            timerProperty.storeProductTimerUi.EventComplete -= TimerCompleteHandler;

            
            foreach (var property in storeProductProperties)
            {
                if (property.button != null)
                {
                    property.button.onClick.RemoveAllListeners();
                }
            }
        }

        private void TimerStartHandler()
        {
            ShowTimer(true);
        }

        private void TimerCompleteHandler()
        {
            Debug.Log($"TimerCompleteHandler");
            _offerManager.UpdateOffersState(OfferCheckPlaceName.TimerCompleted);
            EventTimerComplete?.Invoke(itemId);
            ShowTimer(false);
        }

        private void ShowTimer(bool value)
        {
            button.interactable = true;

            if (lockImage != null)
            {
                lockImage.gameObject.SetActive(false);
            }

            bool useTimer = _productInfo.properties.Any(p => p.Key == PropertyNameEnum.Timer);

            var timerProperty = GetPropertyUi(PropertyNameEnum.Timer);
            if (useTimer && timerProperty != null && timerProperty.storeProductTimerUi != null)
            {
                timerProperty.container.SetActive(value);
                button.interactable = !value;
                if (lockImage != null)
                {
                    lockImage.gameObject.SetActive(value);
                }

                if (value)
                {
                    iconImage.transform.DOKill();
                }
                else
                {
                    iconImage.gameObject.SetActive(false);
                    iconImage.gameObject.SetActive(true);
                }
            }


            ToggleOnTimerActiveObjects(!value);
            bool useFakeTimer = _productInfo.properties.Any(p => p.Key == PropertyNameEnum.FakeTimer);
            var fakeTimerProperty = GetPropertyUi(PropertyNameEnum.FakeTimer);
            if (useFakeTimer && fakeTimerProperty != null && fakeTimerProperty.storeProductTimerUi != null)
            {
                fakeTimerProperty.container.SetActive(value);
            }
        }

        private void ToggleOnTimerActiveObjects(bool value)
        {
            //Debug.Log($"ToggleOnTimerActiveObjects-- itemId = {itemId} ------------------------------------------------------");
            foreach (var hideOnTimerObject in hideOnTimerObjects)
            {
                if (value)
                {
                    bool canActivateObject = CanActivateObjectInner(hideOnTimerObject);
                    //Debug.Log($"ToggleOnTimerActiveObjects itemId = {itemId} name = {gameObject.name} canActivateObject = {canActivateObject} hideOnTimerObject = {hideOnTimerObject.gameObject.name}");

                    hideOnTimerObject.SetActive(canActivateObject);
                }
                else
                {
                    hideOnTimerObject.SetActive(false);
                }
            }

            bool CanActivateObjectInner(GameObject obj)
            {
                var propName = storeProductProperties.FirstOrDefault(p => p.container == obj)?.propertyName;
                if (propName == null)
                {
                    return false; 
                }
                //Debug.Log($"CanAvtivateObject: obj = {obj.name} propName = {propName} _productInfo.properties.Any(p => p.Key == propName)  = {_productInfo.properties.Any(p => p.Key == propName) } CanActivateObject((PropertyNameEnum)propName = {CanActivateObject((PropertyNameEnum)propName)}");
                return _productInfo.properties.Any(p => p.Key == propName) && CanActivateObject((PropertyNameEnum)propName);
            }
    
        }

        private bool CanActivateObject(PropertyNameEnum propertyName)
        {
            //Debug.Log($"CanActivateObject  propertyName= {propertyName} GameIapManager.IsSubscribed() = {GameIapManager.IsSubscribed()}");
            if (propertyName == PropertyNameEnum.ButtonAd && GameIapManager.IsSubscribed())
            {
                return false;
            }

            if (propertyName == PropertyNameEnum.ButtonClaim && !GameIapManager.IsSubscribed() && 
                _productInfo.properties.Any(p => p.Key == PropertyNameEnum.ButtonAd))
            {
                return false;
            }

            return true;
        }
        private void UpdateProductProperties(StoreProductInfo productInfo)
        {
            DisablePropertiesInUi();
            //Debug.Log($"UpdateProductProperties: itemId = {itemId}");
            foreach (var property in productInfo.properties)
            {
                var propertyUi = storeProductProperties.FirstOrDefault(e => e.propertyName == property.Key);
                if (propertyUi == null)
                {
                    continue;
                }

                if (propertyUi.container == null)
                {
                    throw new NullReferenceException($"Property's container {property.Key} is null in prefab StoreProductUi");
                }

                if (!CanActivateObject(property.Key))
                {
                    continue;
                }

               // Debug.Log($"Activate itemId = {itemId} name = {gameObject.name} property.Key = {property.Key}");
                //if (property.Key == PropertyNameEnum.ButtonAd ||property.Key == PropertyNameEnum.ButtonClaim)
                //{
                //    propertyUi.container.SetActive(false);
                //    continue;
                //}

                //if (property.Key == PropertyNameEnum.ButtonAd && GameIapManager.IsSubscribed())
                //{
                //    propertyUi.container.SetActive(false);
                //    continue;
                //}

                if (property.Key == PropertyNameEnum.ButtonClaim && !GameIapManager.IsSubscribed() && 
                    productInfo.properties.Any(p => p.Key == PropertyNameEnum.ButtonAd))
                {
                    propertyUi.container.SetActive(false);
                    continue;
                }
                propertyUi.container.SetActive(true);

                //if (propertyUi.storeProductTimerUi != null && propertyUi.storeProductTimerUi.IsTimerActive())
                //{
                //    propertyUi.container.SetActive(false);
                //}

                
                //if (hideOnTimerObjects.Contains(propertyUi.container) && propertyUi.storeProductTimerUi.IsTimerActive())
                //{
                //    propertyUi.container.SetActive(false);
                //}

                if (propertyUi.text != null && !string.IsNullOrEmpty(property.Value))
                {
                    propertyUi.text.text = property.Value;
                }

                if (propertyUi.propertyName is PropertyNameEnum.Timer or PropertyNameEnum.FakeTimer
                    && propertyUi.storeProductTimerUi != null)
                {
                    propertyUi.storeProductTimerUi.UpdateTimerState(productInfo);
                }

                //if (propertyUi.propertyName is PropertyNameEnum.Timer or PropertyNameEnum.FakeTimer
                //    && propertyUi.storeProductTimerUi != null)
                //{
                //    propertyUi.storeProductTimerUi.UpdateTimerState(productInfo);
                //    bool isButtonAlwaysActive = productInfo.showViewOnClick || propertyUi.propertyName == PropertyNameEnum.FakeTimer;
                //    UpdateTimerPanel(propertyUi, isButtonAlwaysActive);
                //}
            }
            UpdateTimerState(productInfo);
        }

        private void UpdateTimerPanel(StoreProductPropertyUi propertyUi, bool buttonAlwaysActive)
        {
            var storeProductData = Settings.Get<StoreLibrary>().GetProductById(itemId);
            if (storeProductData == null)
            {
                throw new NullReferenceException($"Stire product with id {itemId} not found in StoreLibrary");
            }
            bool isTimerActive = propertyUi.storeProductTimerUi.IsTimerActive();
            var productProperty = storeProductData.productProperties.FirstOrDefault(p => p.propertyName == StoreProductPropertyNameEnum.ClaimCount);
            if (productProperty != null)
            {
                isTimerActive = storeProductData.claimCountLeft <= 0;
            }
            //Debug.Log($"UpdateTimerPanel: itemId = {itemId} isTimerActive = {isTimerActive} storeProductData.claimCountLeft = {storeProductData.claimCountLeft}");
            button.interactable = !isTimerActive || buttonAlwaysActive;
            propertyUi.container.SetActive(isTimerActive);
            ToggleOnTimerActiveObjects(!isTimerActive);
        }

        private void UpdatePriceText(string price)
        {
            bool needShowPrice = !string.IsNullOrEmpty(price);
            var priceElementRef = storeProductProperties?.FirstOrDefault(e => e.propertyName == PropertyNameEnum.Price);
            if (priceElementRef == null)
            {
                return;
            }

            priceElementRef.container.SetActive(needShowPrice);
            if (!string.IsNullOrEmpty(price))
            {
                priceElementRef.text.text = price;
            }
        }

        private StoreProductPropertyUi GetPropertyUi(PropertyNameEnum propertyName)
        {
            var property = storeProductProperties.FirstOrDefault(p => p.propertyName == propertyName);
            return property;
        }

        private void PrepareRectAnimator()
        {
            if (rectAnimator == null || _isRectAnimatorPrepared)
            {
                return;
            }

            rectAnimator.Prepare(rectTransform);
            _isRectAnimatorPrepared = true;
        }

        #endregion Private Methods
    }
}