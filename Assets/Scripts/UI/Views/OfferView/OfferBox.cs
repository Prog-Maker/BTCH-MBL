using System;
using System.Collections;
using System.Linq;
using Anthill.Inject;
using StandaloneHumster;
using Cysharp.Threading.Tasks;
using StoreOffer;
using TopCore.Store;
using UnityEngine;

namespace TopCore.UI
{
    public class OfferBox : MonoBehaviour
    {
        public event Action<string> EventClick;

        public RectTransform container;
        public StoreProductUi offerProductUiPrefab;
        public float changeInterval = 5f;
        public bool isVisible { get; private set; }

        private StoreProductInfo[] _activeOffers;
        private Coroutine _coroutine;
        private int _offerIndex;
        private StoreProductUi _activeOffer;
        private StoreProductUi _prevOffer;
        private StoreLibrary _storeLibrary;
        [Inject] private GameManagerMaster _gameManager;
        [Inject] private OfferManager _offerManager;

        private void Awake()
        {
            this.InjectMono();
            _storeLibrary = Settings.Get<StoreLibrary>();
        }

        private void OnEnable()
        {
            _offerManager.EventOffersStateUpdated += OnOffersStateUpdated;
        }

        private void OnDisable()
        {
            _offerManager.EventOffersStateUpdated -= OnOffersStateUpdated;
        }

        #region Public Methods

        public void Show(bool value)
        {
            if (value)
            {
                Show();
            }
            else
            {
                Hide();
            }
        }

        public OfferBox UpdateActiveOffers(StoreProductInfo[] activeOffers)
        {
            _activeOffers = activeOffers;
            if (!isVisible)
            {
                return this;
            }

            if (_activeOffer != null)
            {
                _activeOffer.rectAnimator.Kill(_activeOffer.rectTransform);
            }

            if (_prevOffer != null)
            {
                _prevOffer.rectAnimator.Kill(_prevOffer.rectTransform);
            }

            _offerIndex = -1;
            container.DestroyChildren();
            StopShowOffers();
            ShowOffers();

            return this;
        }

        #endregion Public Methods

        #region Private Methods

        private void Show()
        {
            _offerIndex = -1;
            container.gameObject.SetActive(true);
            container.DestroyChildren();
            ShowOffers();
        }

        private void Hide()
        {
            container.gameObject.SetActive(false);
            StopShowOffers();
        }

        private async void ShowOffers()
        {
            if (_activeOffers == null || isVisible)
            {
                return;
            }

            StopShowOffers();
            if (_activeOffers.Length == 0)
            {
                return;
            }

            isVisible = true;
            await UniTask.WaitForEndOfFrame(this);
            _coroutine = StartCoroutine(ShowNextOffer(false));
        }

        private void StopShowOffers()
        {
            if (!isVisible || _coroutine == null)
            {
                isVisible = false;
                container.DestroyChildren();
                return;
            }

            isVisible = false;
            StopCoroutine(_coroutine);
            _coroutine = null;
            _activeOffer = null;
            _prevOffer = null;
            container.DestroyChildren();
        }

        private StoreProductInfo GetNextOffer()
        {
            if (_activeOffers.Length == 0)
            {
                return null;
            }

            _offerIndex++;
            if (_offerIndex >= _activeOffers.Length)
            {
                _offerIndex = 0;
            }

            return _activeOffers[_offerIndex];
        }

        private IEnumerator ShowNextOffer(bool delayBeforeShow)
        {
            if (delayBeforeShow)
            {
                yield return new WaitForSeconds(changeInterval);
            }

            var nextOffer = SpawnNextOffer();
            if (nextOffer == null)
            {
                yield break;
            }

            if (TryDeactivate(nextOffer.itemId))
            {
                _coroutine = StartCoroutine(ShowNextOffer(true));
                yield break;
            }

            if (_activeOffer != null)
            {
                _activeOffer.EventClick -= ClickHandler;
                if (_prevOffer != null)
                {
                    _prevOffer.rectAnimator.Kill(_prevOffer.rectTransform);
                }

                _prevOffer = _activeOffer;
                _prevOffer.Hide(false, 0f, () =>
                {
                    Destroy(_prevOffer.gameObject);
                    _prevOffer = null;
                });
            }

            _activeOffer = nextOffer;
            nextOffer.Show(!delayBeforeShow);

            if (_activeOffers.Length > 1)
            {
                yield return new WaitForEndOfFrame();
                _coroutine = StartCoroutine(ShowNextOffer(true));
            }
        }

        private bool TryDeactivate(string itemId)
        {
            var item = _storeLibrary.GetOfferProductById(itemId);
            if (item == null)
            {
                return false;
            }

            item.TryDeactivate(OfferCheckPlaceName.None);
            if (item.IsOfferActive())
            {
                return false;
            }

            var activeOffersList = _activeOffers.ToList();
            activeOffersList.RemoveAll(i => i.storeProductId == itemId);
            _activeOffers = activeOffersList.ToArray();
            return true;
        }

        private StoreProductUi SpawnNextOffer()
        {
            var offerInfo = GetNextOffer();
            if (offerInfo == null)
            {
                return null;
            }

            var offerStoreItem = Instantiate(offerProductUiPrefab, container);
            offerStoreItem.rectTransform.TransformBoundsTo(container);
            offerStoreItem.PrepareItem(offerInfo);
            offerStoreItem.EventClick += ClickHandler;
            offerStoreItem.gameObject.SetActive(false);
            return offerStoreItem;
        }

        private void OnOffersStateUpdated()
        {
            if (_activeOffers.Length != 1) //проверяем только если оффер 1 и не корутина не запущена
            {
                return;
            }

            if (TryDeactivate(_activeOffers[0].storeProductId))
            {
                StopShowOffers();
            }
        }

        #endregion Private Methods

        #region Event Handlers

        private void ClickHandler(string itemId)
        {
            EventClick?.Invoke(itemId);
        }

        #endregion Event Handlers
    }
}