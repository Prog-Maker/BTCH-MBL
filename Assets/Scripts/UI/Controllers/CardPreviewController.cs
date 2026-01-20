using Anthill.Inject;
using StandaloneHumster;
using UnityEngine;

namespace TopCore.UI
{
    public class CardPreviewController : IController
    {
        #region Private Variables
        private CardPreviewView _view;
        private CardData _cardData;
        private CardsCollectionController _cardsCollectionController;
        #endregion

        #region Getters / Setters
        public bool isVisible => _view.IsVisible || _view.IsShowing;
        [Inject] private Game _game;
        #endregion

        #region IController Implementation
        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<CardPreviewView>("UI/CardPreviewView/CardPreviewView", _game.canvas.transform);
            _view.HideView(true);
        }

        public void Init()
        {
            _cardsCollectionController = Menu.Get<CardsCollectionController>();
        }

        public void Show(bool instant = false)
        {
            _view.Show(instant);
            _view.InitCard(_cardData);
            AddHandlers();
        }

        public void Hide(bool instant = false)
        {
            _view.Hide(instant);
            RemoveHandlers();
        }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            _view = null;
        }

        public CardPreviewController SetCardData(CardData cardData)
        {
            _cardData = cardData;
            return this;
        }
        #endregion

        #region Private methods
        private void AddHandlers()
        {
            _view.EventClose += CloseHandler;
            _view.EventUpgarde += UpgradeHandler;
        }

        private void RemoveHandlers()
        {
            _view.EventClose -= CloseHandler;
            _view.EventUpgarde -= UpgradeHandler;
        }
        #endregion

        #region Event Handlers
        private void CloseHandler()
        {
            Hide();
        }

        private void UpgradeHandler()
        {
            GameWallet.ChangeBalance(CurrencyNameEnum.Node, -_cardData.nextCostNodes);

            _cardData.Upgrade();
            _view.InitCard(_cardData);
            _cardsCollectionController.InstatiateCards();
        }
        #endregion
    }
}