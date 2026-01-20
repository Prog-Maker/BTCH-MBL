using System.Linq;
using Anthill.Inject;
using StandaloneHumster;
using TopCore.Audio;
using UnityEngine;

namespace TopCore.UI
{
    public class CardsCollectionController : IController
    {
        #region Private Variables

        private CardsCollectionView _view;
        private CardLibrary _cardsLibrary;
        private CardPreviewController _cardPreviewController;

        #endregion Private Variables

        #region Getters / Setters

        public bool isVisible => _view.IsVisible || _view.IsShowing;
        [Inject] private Game _game;
        [Inject] private SoundManager _soundManager;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<CardsCollectionView>("UI/CardsCollectionView/CardsCollectionView", _game.canvas.transform);
            _view.HideView(true);
        }

        public void Init()
        {
            _cardsLibrary = Settings.Get<CardLibrary>();
            _cardPreviewController = Menu.Get<CardPreviewController>();
        }

        public void Show()
        {
            if (isVisible)
            {
                return;
            }

            AddHandlers();
            Show(false);
            _soundManager.PlayMusicClip("meta_theme");
        }

        public void Hide()
        {
            if (!isVisible)
            {
                return;
            }

            RemoveHandlers();

            Hide(false);
            _soundManager.PlayMusicClip("main_theme");
        }

        public void Show(bool instant)
        {
            _view.InitView(_cardsLibrary).Show();

            int opened = _cardsLibrary.cards.Count(c => c.isCollected);

            _view.SetTotalCards(opened, _cardsLibrary.cards.Length);
            _view.InstatiateCards();
        }

        public void Hide(bool instant)
        {
            _view.Hide();
        }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            _view = null;
        }

        #endregion IController Implementation

        public void InstatiateCards()
        {
            _view.InstatiateCards();
        }

        #region Private methods

        private void AddHandlers()
        {
            _view.EventCardClick += ShowCardPreviewHandler;
        }

        private void RemoveHandlers()
        {
            _view.EventCardClick -= ShowCardPreviewHandler;
        }

        #endregion Private methods

        #region Event Handlers

        private void ShowCardPreviewHandler(CardData cardData, CardElement cardElement)
        {
            _cardPreviewController.SetCardData(cardData).Show();
        }

        #endregion Event Handlers
    }
}