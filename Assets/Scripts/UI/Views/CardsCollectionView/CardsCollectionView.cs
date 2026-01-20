using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace StandaloneHumster
{
    public class CardsCollectionView : UIView
    {
        #region Events
        public Action<CardData, CardElement> EventCardClick;
        #endregion

        #region Public Variables
        public TextMeshProUGUI countCardsTextBox;

        public RectTransform cardsContainer;

        public CardsSortButton[] sortButtons;

        public CardElement cardElementPrefab;
        #endregion

        #region Private Variables
        private List<CardElement> _cards = new List<CardElement>();

        private SortCardsType _sortCardsType = SortCardsType.Rarity;

        private CardLibrary _cardLibrary;
        #endregion

        #region Unity Calls
        protected override void Awake()
        {
            base.Awake();

            SortButtonClickHandler(SortCardsType.Rarity);
        }
        #endregion

        #region Public Methods
        public void Show()
        {
            AddHandlers();
            ShowView(true);
        }

        public void Hide()
        {
            RemoveHandlers();
            HideView(true);
        }

        public void SetTotalCards(int opened, int total)
        {
            countCardsTextBox.SetText($"{opened} / {total}");
        }

        public CardsCollectionView InitView(CardLibrary cardLibrary)
        {
            _cardLibrary = cardLibrary;
            return this;
        }

        public void InstatiateCards()
        {
            _cards.Clear();
            cardsContainer.DestroyChildren();

            for (int i = 0; i < _cardLibrary.cards.Length; i++)
            {
                int index = i;
                var cardElement = Instantiate(cardElementPrefab,cardsContainer);
                cardElement.InitCard(_cardLibrary.cards[index], EventCardClick);
                _cards.Add(cardElement);
            }

            SortCards(_sortCardsType);
        }

        #endregion Public Methods

        #region Private Methods
        private void AddHandlers()
        {
            for (int i = 0; i < sortButtons.Length; i++)
            {
                sortButtons[i].EventClick += SortButtonClickHandler;
            }
        }

        private void RemoveHandlers()
        {
            for (int i = 0; i < sortButtons.Length; i++)
            {
                sortButtons[i].EventClick += SortButtonClickHandler;
            }
        }

        private void SortCards(SortCardsType sortCardsType)
        {
            var cardsOrdered = new List<CardElement>();

            switch (sortCardsType)
            {
                case SortCardsType.Rarity:
                    cardsOrdered = SortByRarity();
                    break;
                case SortCardsType.Generator:
                    cardsOrdered = SortByGenerator();
                    break;
                case SortCardsType.Upgrade:
                    cardsOrdered = SortByUpgrade();
                    break;
            }

            for (int i = 0; i < cardsOrdered.Count; i++)
            {
                int originalIndex = _cards.IndexOf(cardsOrdered[i]);

                if (originalIndex != -1)
                {
                    _cards[originalIndex].transform.SetSiblingIndex(i);
                }
            }
        }

        private List<CardElement> SortByRarity()
        {
            var sortedCards = _cards.OrderBy(c => c.cardData.cardRarity)
                                    .ThenBy(c => c.cardData.generator)
                                    .ToList();

            return sortedCards;
        }

        private List<CardElement> SortByGenerator()
        {
            var sortedCards = _cards.OrderBy(c => c.cardData.industry.industryCurrency)
                .ThenBy(c => c.cardData.generator)
                                    .ThenBy(c => c.cardData.cardRarity)
                                    .ToList();
            return sortedCards;
        }

        private List<CardElement> SortByUpgrade()
        {
            var sortedCards = _cards.OrderByDescending(c => c.cardData.CanUpgrade())
                                    .ThenBy(c => c.cardData.nextCostNodes)
                                    .ThenBy(c => c.cardData.generator)
                                    .ThenBy(c => c.cardData.cardRarity)
                                    .ToList();

            return sortedCards;
        }
        #endregion Private Methods

        #region Event Handlers
        private void SortButtonClickHandler(SortCardsType sortCardsType)
        {
            if (_sortCardsType == sortCardsType)
                return;

            _sortCardsType = sortCardsType;

            for (int i = 0; i < sortButtons.Length; i++)
            {
                int index = i;

                var button = sortButtons[index];

                button.SetActiveState(button.sortCardsType == sortCardsType);
            }

            SortCards(sortCardsType);
        }

        #endregion Event Handlers
    }
}
