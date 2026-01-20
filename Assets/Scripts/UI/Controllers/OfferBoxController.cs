using Anthill.Inject;
using System;
using System.Linq;
using TopCore.Store;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class OfferBoxController : IController
    {
        private OfferBoxView _view;

        public bool isVisible => _view.IsVisible;

        #region Private Variables

        public bool isInitialized { get; protected set; }

        [Inject] private Game _game;

        private StoreLibrary _storeLibrary;
        private StoreController _storeController;

        private Action _eventHide;

        #endregion Private Variables

        #region Public Methods

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<OfferBoxView>("UI/OfferBoxView/OfferBoxView", _game.canvas.transform);
            _view.HideView(true);
        }

        public void Init()
        {
            _storeController = Menu.Get<StoreController>();
            _storeLibrary = Settings.Get<StoreLibrary>();
            isInitialized = true;
        }

        public void Show()
        {
            Show(false);
        }

        public void Hide()
        {
            Hide(false);
        }

        public void Show(bool instant)
        {
            if (!_view.IsHidden)
            {
                return;
            }

            _view.Show(instant);
            AddHandlers();
            UpdateOfferBox();
        }

        public void Hide(bool instant)
        {
            if (!_view.IsVisible)
            {
                return;
            }

            _view.Hide(instant);
            _eventHide?.Invoke();
            _eventHide = null;
            RemoveHandlers();
        }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            _view = null;
        }

        public void ShowOfferBox(bool value)
        {
            _view.offerBox.Show(value);
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            _view.EventClick += ClickHandler;
            _storeLibrary.EventOffersStateChanged += UpdateOfferBox;
        }

        private void RemoveHandlers()
        {
            _view.EventClick -= ClickHandler;
            _storeLibrary.EventOffersStateChanged -= UpdateOfferBox;
        }

        public void UpdateOfferBox()
        {
            if (!_storeController.isIapInitialized)
            {
                return;
            }

            try
            {
                var activeOffers = _storeLibrary.GetActiveOffers();
                var offersInfo = activeOffers.Select(activeOffer => activeOffer.ToStoreProductInfo()).ToArray();
                _view.offerBox.UpdateActiveOffers(offersInfo);
            }
            catch (Exception e)
            {
                Debug.LogError($"UpdateOfferBox: e = {e}");
            }
        }

        #endregion Private Methods

        #region Event Handlers

        private void ClickHandler(string storeProductId)
        {
            var productData = Settings.Get<StoreLibrary>().GetProductById(storeProductId);
            Menu.Get<OfferController>().Prepare(productData.ToStoreProductInfo()).Show();
            _storeController.SetPlacementType(TransactionPlacementType.OfferBox);
        }

        #endregion Event Handlers
    }
}