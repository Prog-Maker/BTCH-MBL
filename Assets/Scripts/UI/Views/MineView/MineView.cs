using System;
using System.Collections.Generic;
using System.Linq;
using StandaloneHumster;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class MineView : UIView
    {
        public event Action<GeneratorData> EventGenerateClick;
        public event Action<GeneratorData, EBigInteger> EventBuyClick;
        public event Action<GeneratorData> EventInfoClick;
        public event Action<GeneratorData> EventGenerateComplete;
        public event Action<IndustryData> EventSelectIndustry;
        public event Action<MissionData> EventClaimMissionReward;
        public event Action<GeneratorData> EventCollectNodes;

        public ScrollRect generatorsScrollView;
        public RectTransform generatorsContainer;
        public GeneratorElement generatorElementPrefab;
        public MineToggle[] industryToggles;
        public BuyMultiplierButton buyMultiplierButton;

        public RectTransform missionsContainer;
        public RectTransform allMissionsCompleteContainer;
        public MissionElement missionElementPrefab;
        public CollectAllNodesElement collectAllNodesElementPrefab;
        public TradingPanelElement tradingPanelElementPrefab;

        private readonly List<GeneratorElement> _generatorElements = new();
        private readonly List<MissionElement> _missionElements = new();
        private bool _missionsUpdated;
        private CollectAllNodesElement _collectAllNodesElement;
        private TradingPanelElement _traidingPanelElement;
        #region Public Methods

        public void Show()
        {
            ShowView(true);
            AddListeners();
        }

        public void Hide()
        {
            HideView(true);
            RemoveListeners();
        }


        public async void PrepareView(GeneratorData[] generators, CurrencyNameEnum industryCurrency)
        {
            _generatorElements.Clear();
            generatorsContainer.DestroyChildren();
            foreach (var generator in generators)
            {
                SpawnGenerator(generator, industryCurrency);
            }

            SpawnCollectAllNodesElement();
            TraidingPanelElement();
            await UniTaskEx.DelayFrame(1, this);
            generatorsScrollView.verticalNormalizedPosition = 0f;
        }

        public void UpdateMissions(MissionData[] missions)
        {
            missionsContainer.DestroyChildren();
            _missionElements.Clear();
            foreach (var mission in missions)
            {
                var missionElement = Instantiate(missionElementPrefab, missionsContainer);
                missionElement.Init(mission);
                missionElement.EventClaimReward += ClaimMissionRewardHandler;
                _missionElements.Add(missionElement);
            }

            allMissionsCompleteContainer.gameObject.SetActive(missions.Length == 0);
            missionsContainer.gameObject.SetActive(missions.Length > 0);

            _missionsUpdated = true;
        }

        public void SetBuyMultiplier(BuyMultiplierValue buyMultiplier)
        {
            foreach (var generator in _generatorElements)
            {
                generator.SetBuyMultiplier(buyMultiplier);
            }
        }

        public void SelectIndustry(int index)
        {
            if (index >= industryToggles.Length)
            {
                throw new NullReferenceException($"Industy toggle with index {index} not present in IndustryView");
            }

            SelectIndustry(industryToggles[index].industryData.id, true);
        }

        public void SelectIndustry(string industryId, bool sendNotify = false)
        {
            foreach (var industryToggle in industryToggles)
            {
                industryToggle.Select(industryToggle.industryData.id == industryId, sendNotify);
            }
        }

        public void UpdateGeneratorProgressValues(string generatorId, EBigInteger min, EBigInteger max)
        {
            var generator = GetGeneratorElement(generatorId);
            if (!generator)
            {
                return;
            }
            generator.UpdateValues(min, max);
        }

        public void ShowGeneratorCardUpgradeButton(string generatorId, bool value)
        {
            var generator = GetGeneratorElement(generatorId, true);
            generator.ShowCardUpgradeButton(value);
        }

        public void ShowCollectedNodes(string generatorId, EBigInteger nodesAmount)
        {
            //Debug.Log($"ShowCollectedNodes: generatorId = {generatorId}");
            var generator = GetGeneratorElement(generatorId);
            if (!generator && nodesAmount > 0)
            {
                _collectAllNodesElement.UpdateUI();
                return;
            }
            if (nodesAmount > 0)
            {
                generator.collectNodeElement.SetNodeAmount(nodesAmount);
                _collectAllNodesElement.UpdateUI();
            }
            else
            {
                generator.collectNodeElement.Hide();
            }
        }

        public GeneratorElement[] GetAllGenerators()
        {
            return _generatorElements.ToArray();
        }

        #endregion Public Methods

        #region Private Methods

        private void AddListeners()
        {
            buyMultiplierButton.EventMultiplierChanged += MultiplierChangedHandler;
            if (!_missionsUpdated)
            {
                foreach (var missionElement in _missionElements)
                {
                    missionElement.EventClaimReward += ClaimMissionRewardHandler;
                }
            }

            foreach (var industryToggle in industryToggles)
            {
                industryToggle.EventSelect += SelectIndustryHandler;
            }

            _missionsUpdated = false;
        }

        private void RemoveListeners()
        {
            buyMultiplierButton.EventMultiplierChanged -= MultiplierChangedHandler;

            foreach (var generatorElement in _generatorElements)
            {
                generatorElement.EventBuyClick -= BuyHandler;
                generatorElement.EventGenerateClick -= GenerateHandler;
                generatorElement.EventInfoClick -= InfoHandler;
                generatorElement.EventGenerateComplete -= GenerateCompleteHandler;
                generatorElement.EventCollectNodes -= CollectNodesHandler;
            }

            foreach (var missionElement in _missionElements)
            {
                missionElement.EventClaimReward -= ClaimMissionRewardHandler;
            }

            _missionsUpdated = false;

            foreach (var industryToggle in industryToggles)
            {
                industryToggle.EventSelect -= SelectIndustryHandler;
            }
        }

        private void SpawnGenerator(GeneratorData generatorData, CurrencyNameEnum industryCurrency)
        {
            var generatorElement = Instantiate(generatorElementPrefab, generatorsContainer);
            generatorElement.Prepare(generatorData, industryCurrency);
            generatorElement.SetBuyMultiplier(buyMultiplierButton.buyMultiplierValue);
            generatorElement.EventBuyClick += BuyHandler;
            generatorElement.EventGenerateClick += GenerateHandler;
            generatorElement.EventInfoClick += InfoHandler;
            generatorElement.EventGenerateComplete += GenerateCompleteHandler;
            generatorElement.EventCollectNodes += CollectNodesHandler;

            _generatorElements.Add(generatorElement);
        }

        private void SpawnCollectAllNodesElement()
        {
            _collectAllNodesElement = Instantiate(collectAllNodesElementPrefab, generatorsContainer);
            _collectAllNodesElement.Init();
        }

        private void TraidingPanelElement()
        {
            _traidingPanelElement = Instantiate(tradingPanelElementPrefab, generatorsContainer);
            _traidingPanelElement.Init(new[] { CurrencyNameEnum.Btc, CurrencyNameEnum.Ltc, CurrencyNameEnum.Doge });
        }

        private GeneratorElement GetGeneratorElement(string generatorId, bool throwError = false)
        {
            var generator = _generatorElements.FirstOrDefault(g => g.generatorId == generatorId);
            if (!generator && throwError)
            {
                throw new NullReferenceException($"Generator with id {generatorId} not found in spawned generators.");
            }

            return generator;
        }

        #endregion Private Methods

        #region Event Handlers

        private void BuyHandler(GeneratorData generatorData, EBigInteger amount)
        {
            EventBuyClick?.Invoke(generatorData, amount);
            _traidingPanelElement.ForceUpdatePrice();
        }

        private void GenerateHandler(GeneratorData generatorData)
        {
            EventGenerateClick?.Invoke(generatorData);
        }

        private void InfoHandler(GeneratorData generatorData)
        {
            EventInfoClick?.Invoke(generatorData);
        }

        private void ClaimMissionRewardHandler(MissionData missionData)
        {
            EventClaimMissionReward?.Invoke(missionData);
        }

        private void GenerateCompleteHandler(GeneratorData generatorData)
        {
            EventGenerateComplete?.Invoke(generatorData);
        }

        private void CollectNodesHandler(GeneratorData generatorData)
        {
            EventCollectNodes?.Invoke(generatorData);
            _collectAllNodesElement.UpdateUI();
        }

        private void SelectIndustryHandler(IndustryData industryData)
        {
            EventSelectIndustry?.Invoke(industryData);
            SelectIndustry(industryData.id);
        }

        private void MultiplierChangedHandler(BuyMultiplierValue buyMultiplierValue)
        {
            SetBuyMultiplier(buyMultiplierValue);
        }

        #endregion Event Handlers


    }
}