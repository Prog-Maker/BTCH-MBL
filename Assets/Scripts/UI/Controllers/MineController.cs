
using System;
using Anthill.Inject;
using StandaloneHumster;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class MineController : IController
    {
        public event Action<MissionData> EventClaimMissionReward;
        public event Action EventOnShow;
        public event Action EventOnHide;

        #region Prviate Variables

        private MineView _view;
        private IndustryLibrary _industryLibrary;
        private CalculationsLibrary _calculationsLibrary;
        private IndustryData _industryData;
        private GeneratorPreviewController _generatorPreviewController;

        #endregion Prviate Variables

        #region Getters / Setters

        public bool isInitialized { get; protected set; }

        public bool isVisible => _view.IsVisible || _view.IsShowing;
        [Inject] private Game _game;
        [Inject] private GameManagerMaster _gameManager;
        [Inject] private MineGenerator _mineGenerator;
        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<MineView>("UI/MineView/MineView", _game.canvas.transform);
            _view.HideView(true);
        }

        public void Init()
        {
            _industryLibrary = Settings.Get<IndustryLibrary>();
            _calculationsLibrary = Settings.Get<CalculationsLibrary>();
            _generatorPreviewController = Menu.Get<GeneratorPreviewController>();
            _mineGenerator.EventGenerateCompleted += GenerateCompleteHandler;
            isInitialized = true;
        }

        public void Show()
        {
            if (isVisible)
            {
                return;
            }

            AddListeners();
            Show(false);
            if (!_industryData)
            {
                _view.SelectIndustry(0);
            }
            else
            {
                _view.SelectIndustry(_industryData.id, true);
            }
            _gameManager.CallEventPrepareComplete();

            EventOnShow?.Invoke();
        }

        public void Hide()
        {
            if (!isVisible)
            {
                return;
            }

            RemoveListeners();

            Hide(false);

            EventOnHide?.Invoke();
        }

        public void Show(bool instant)
        {
            //Debug.Log("LockScreenController: Show");
            _view.Show();
        }

        public void Hide(bool instant)
        {
            //Debug.Log("LockScreenController: Hide");
            _view.Hide();
        }

        public void Destroy()
        {
            _mineGenerator.EventGenerateCompleted -= GenerateCompleteHandler;

            Object.Destroy(_view.gameObject);
            _view = null;
        }

        public async void Show(float duration)
        {
            _view.Show();
            await UniTaskEx.Delay(duration);
            _view.Hide();
        }

        public void UpdateMissions(MissionData[] missions)
        {
            _view.UpdateMissions(missions);
        }

        #endregion IController Implementation

        public GeneratorElement[] GetGenerators()
        {
            return _view.GetAllGenerators();
        }

        public void UpdateGeneratorElement(string generatorId)
        {
            var generator = _industryLibrary.GetGenerator(generatorId);
            _view.ShowGeneratorCardUpgradeButton(generator.id, generator.CanUpgradeCard());
        }

        #region Private Methods

        private void UpdateView(IndustryData industryData)
        {
            _industryData = industryData;
            var generators = _industryLibrary.GetGenerators(industryData.id);
            var industryCurrency = _industryLibrary.GetIndustryCurrency(industryData.id);
            _view.PrepareView(generators, industryCurrency);
            foreach (var generator in generators)
            {
                UpdateGeneratorProgressValues(generator);
                _view.ShowGeneratorCardUpgradeButton(generator.id, generator.CanUpgradeCard());
                _view.ShowCollectedNodes(generator.id, generator.collectedNodes);
            }
        }

        private void AddListeners()
        {
            _view.EventBuyClick += BuyHandler;
            _view.EventGenerateClick += GenerateHandler;
            _view.EventInfoClick += InfoHandler;
            //_view.EventGenerateComplete += GenerateCompleteHandler;
            _view.EventCollectNodes += CollectNodesHandler;
            _view.EventSelectIndustry += SelectIndustryHandler;
            _view.EventClaimMissionReward += ClaimMissionRewardHandler;
        }

        private void RemoveListeners()
        {
            _view.EventBuyClick -= BuyHandler;
            _view.EventGenerateClick -= GenerateHandler;
            _view.EventInfoClick -= InfoHandler;
            //_view.EventGenerateComplete -= GenerateCompleteHandler;
            _view.EventCollectNodes -= CollectNodesHandler;
            _view.EventSelectIndustry -= SelectIndustryHandler;
            _view.EventClaimMissionReward -= ClaimMissionRewardHandler;
        }


        #endregion Private Methods

        #region Event Handlers

        private void BuyHandler(GeneratorData generatorData, EBigInteger amount)
        {
            GameWallet.ChangeBalance(generatorData.resourceName, amount);
            var buyCosts = generatorData.GetCostsWithBonus();
            foreach (var buyCost in buyCosts)
            {
                GameWallet.ChangeBalance(buyCost.currency, -buyCost.cost * amount);
            }

            if (TryUpgradeGenerator(generatorData))
            {
                UpdateGeneratorProgressValues(generatorData);
            }
        }

        private bool TryUpgradeGenerator(GeneratorData generatorData)
        {
            if (!_industryData)
            {
                return false;
            }
            EBigInteger value = GameWallet.GetCurrencyBalance<EBigInteger>(generatorData.resourceName).value;
            bool result = false;
            int nodesCount = _calculationsLibrary.researchPointsData.GetResearchPointsPerStep(_industryData.id);
            //Debug.Log($"TryUpgradeGenerator: generatorData {generatorData.id} nodesCount = {nodesCount}");
            while (true)
            {
                var maxValue = _calculationsLibrary.researchPointsData.GetMaxResearchPointsInStep(generatorData.level);
                if (value < maxValue)
                {
                    return result;
                }

                if (generatorData.IsMaxLevel())
                {
                    return true;
                }

                generatorData.Upgrade();
                generatorData.collectedNodes += nodesCount;
                _view.ShowCollectedNodes(generatorData.id, generatorData.collectedNodes);
                result = true;
            }
        }

        private void GenerateHandler(GeneratorData generatorData)
        {
            //Debug.Log($"GenerateHandler: generatorData = {generatorData.id}");
        }

        private void InfoHandler(GeneratorData generatorData)
        {
            _generatorPreviewController.SetGeneratorData(generatorData).Show();
        }

        private void GenerateCompleteHandler(string generatorId)
        {
            //Debug.Log($"GenerateCompleteHandler: generatorId = {generatorId}");
            var generatorData = _industryLibrary.GetGenerator(generatorId);
            if (generatorData == null)
            {
                throw new NullReferenceException($"Generator with id {generatorId} not found in IndustryLibrary");
            }
            UpdateGeneratorProgressValues(generatorData);
            var prevGeneratorData = _industryLibrary.GetGeneratorByCurrency(generatorData.generateResourceName);
            //Debug.Log($"GenerateCompleteHandler: generatorData.generateResourceName = {generatorData.generateResourceName} prevGeneratorData == null{prevGeneratorData == null}");
            if (prevGeneratorData != null)
            {
                //Debug.Log($"GenerateCompleteHandler: TryUpgradeGenerator prevGeneratorData = {prevGeneratorData.id}");
                TryUpgradeGenerator(prevGeneratorData);
            }
        }

        private void CollectNodesHandler(GeneratorData generatorData)
        {
            generatorData.CollectNodes();
        }


        private void SelectIndustryHandler(IndustryData industryData)
        {
            Menu.Get<FlyingLabelController>().HideAllLabels();
            UpdateView(industryData);
        }

        private void ClaimMissionRewardHandler(MissionData missionData)
        {
            EventClaimMissionReward?.Invoke(missionData);
        }

        private void UpdateGeneratorProgressValues(GeneratorData generatorData)
        {
            int level = generatorData.level;
            var min = _calculationsLibrary.researchPointsData.GetMinResearchPointsInStep(level);
            var max = _calculationsLibrary.researchPointsData.GetMaxResearchPointsInStep(level);
            _view.UpdateGeneratorProgressValues(generatorData.id, min, max);
        }

        #endregion Event Handlers


    }
}