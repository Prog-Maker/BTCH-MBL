using System.Collections.Generic;
using System.Linq;
using Anthill.Inject;
using StandaloneHumster;
using UnityEngine;

namespace TopCore.UI
{
    public class GeneratorPreviewController : IController
    {
        #region Private Variables

        private GeneratorPreviewView _view;

        #endregion Private Variables

        #region Getters / Setters

        public bool isVisible => _view.IsVisible || _view.IsShowing;
        [Inject] private Game _game;
        private GeneratorData _generatorData;
        private MineController _mineController;
        private CardLibrary _cardLibrary;
        private IndustryLibrary _industryLibrary;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<GeneratorPreviewView>("UI/GeneratorPreviewView/GeneratorPreviewView", _game.canvas.transform);
            _view.HideView(true);
        }

        public void Init()
        {
            _mineController = Menu.Get<MineController>();
            _cardLibrary = Settings.Get<CardLibrary>();
            _industryLibrary = Settings.Get<IndustryLibrary>();
        }

        public void Show(bool instant = false)
        {
            _view.Show(instant);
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

        #endregion IController Implementation

        public GeneratorPreviewController SetGeneratorData(GeneratorData generatorData)
        {
            _generatorData = generatorData;

            _view.PrepareView(_generatorData, GetBonuses());
            return this;
        }

        #region Private methods

        private void AddHandlers()
        {
            _view.EventClose += CloseHandler;
            _view.EventUpgrade += UpgradeHandler;
        }

        private void RemoveHandlers()
        {
            _view.EventClose -= CloseHandler;
            _view.EventUpgrade -= UpgradeHandler;
        }

        private CardData[] GetBonuses()
        {
            var bonuses = new List<CardData>();
            if (_generatorData.card.isCollected)
            {
                bonuses.Add(_generatorData.card);
            }

            string industryId = _industryLibrary.GetGeneratorIndustry(_generatorData.id);
            var allIndustryCards = _cardLibrary.GetAllIndustryCards(industryId);
            allIndustryCards = allIndustryCards.Where(c => c.isCollected && c.cardRarity != CardRarity.Common).ToArray();
            bonuses.AddRange(allIndustryCards);
            return bonuses.ToArray();
        }

        #endregion Private methods

        #region Event Handlers

        private void CloseHandler()
        {
            Hide();
        }

        private void UpgradeHandler()
        {
            GameWallet.ChangeBalance(CurrencyNameEnum.Node, -_generatorData.card.nextCostNodes);
            _generatorData.card.Upgrade();
            _view.UpdateCardData(_generatorData.card, GetBonuses());
            _mineController.UpdateGeneratorElement(_generatorData.id);
        }

        #endregion Event Handlers
    }
}