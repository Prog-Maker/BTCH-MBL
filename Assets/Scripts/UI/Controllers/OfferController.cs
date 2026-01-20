using System;
using System.Collections.Generic;
using System.Linq;
using Anthill.Inject;
using Cysharp.Threading.Tasks;
using TopCore.Store;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class OfferController : IController
    {
        #region Getters / Setters

        public OfferView view { get; private set; }
        public bool isVisible => view.IsVisible || view.IsShowing;

        [Inject] private Game _game;

        private StoreController _storeController;
        private StoreLibrary _storeLibrary;

        private string _itemId;
        private Action<string> _onPurchaseComplete;
        private Action _onHide;
        private Action _onHideComplete;
        private List<StoreProductData> _offersToShow;
        private bool _instantHide;

        #endregion Getters / Setters

        #region IController Implementation

        public bool isInitialized { get; protected set; }

        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<OfferView>("UI/OfferView/OfferView", _game.canvas.transform);
            view.HideView(true);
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
            AddHandlers();
            view.Show(instant);
            _storeController.SetPlacementType(TransactionPlacementType.OfferPopUp);
        }

        public void TryShow(OfferCheckPlaceName checkPlace)
        {
            _offersToShow = _storeLibrary.GetOffersToShow(checkPlace).ToList();
            if (_offersToShow.Count == 0)
            {
                return;
            }

            if (isVisible)
            {
                _onHideComplete = ShowOfferPopUps;
                return;
            }

            ShowOfferPopUps();
        }

        public void Hide(bool instant)
        {
            RemoveHandlers();
            view.Hide(instant);
            _onHide?.Invoke();
            _onHide = null;

            void OnHideFinished()
            {
                view.hideBehavior.OnFinished -= OnHideFinished;
                _onHideComplete?.Invoke();
                _onHideComplete = null;
            }

            view.hideBehavior.OnFinished += OnHideFinished;

            //if (VoodooRemote.offer.miserCheckPlace == 1)
            //{
            //    PlayerSpendingLogger.Log(SpentNameEnum.ClosePurchaseView, 1);
            //}
        }

        public void Destroy()
        {
            Object.Destroy(view.gameObject);
            view = null;
        }

        public OfferController Prepare(StoreProductInfo productInfo)
        {
            _itemId = productInfo.storeProductId;
            view.Prepare(productInfo);
            return this;
        }

        public OfferController SetOnPurchaseComplete(Action<string> callback)
        {
            _onPurchaseComplete = callback;
            return this;
        }

        public OfferController SetOnHide(Action callback)
        {
            _onHide = callback;
            return this;
        }

        public OfferController SetInstantHide()
        {
            _instantHide = true;
            return this;
        }

        #endregion IController Implementation

        #region Private Methods

        private void AddHandlers()
        {
            view.EventBack += CloseHandler;
            view.EventClose += CloseHandler;
            view.EventBuy += BuyHandler;
        }

        private void RemoveHandlers()
        {
            view.EventBack -= CloseHandler;
            view.EventClose -= CloseHandler;
            view.EventBuy -= BuyHandler;
        }

        private void OnPurchaseComplete(bool value)
        {
            void HideAndSendCompleteEvent()
            {
                _onPurchaseComplete?.Invoke(_itemId);
                _onPurchaseComplete = null;
                Hide();
            }

            if (value)
            {
                view.ShowClaimAnimation(HideAndSendCompleteEvent);
            }
        }

        private async void ShowOfferPopUps()
        {
            if (_offersToShow.Count == 0)
            {
                return;
            }

            _storeLibrary.SetOfferShown();

            await UniTask.WaitForEndOfFrame(view);
            if (_offersToShow.Count == 0)
            {
                return;
            }

            if (!isVisible)
            {
                Show();
            }

            Prepare(_offersToShow[0].ToStoreProductInfo()).SetOnHide(ShowOfferPopUps);
            _offersToShow.RemoveAt(0);
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            Hide(_instantHide);
            _instantHide = false;
        }

        private void BuyHandler()
        {
            //_storeController.BuyItem(_itemId, OnPurchaseComplete);
        }

        #endregion Event Handlers
    }
}