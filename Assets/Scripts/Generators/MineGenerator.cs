using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Anthill.Inject;
using TopCore;
using UnityEngine;
using static StandaloneHumster.MineGenerator;
using Random = UnityEngine.Random;

namespace StandaloneHumster
{
    public class MineGenerator : MonoBehaviour
    {
        public event Action<string> EventStartGenerate;
        public event Action<string, float, float> EventGenerateProgress;
        public event Action<string> EventGenerateCompleted;

        #region Inner Scripts

        [Serializable]
        public class GeneratorSave
        {
            public string generatorId;

            public DateTime startTime { set => _startTimeLong = value.ToFileTimeUtc(); get => DateTime.FromFileTimeUtc(_startTimeLong); }
            public DateTime finishTime { set => _finishTimeLong = value.ToFileTimeUtc(); get => DateTime.FromFileTimeUtc(_finishTimeLong); }
            public bool hasStartTime => _startTimeLong > 0;

            [SerializeField] private long _startTimeLong;
            [SerializeField] private long _finishTimeLong;

            public GeneratorSave(string generatorId)
            {
                this.generatorId = generatorId;
            }

            public void ClearDates()
            {
                _startTimeLong = 0;
                _finishTimeLong = 0;
            }
        }

        [Serializable]
        public class SaveContainer
        {
            public List<GeneratorSave> generatorSaves;

            public void UpdateStartTime(string generatorId, DateTime startTime)
            {
                var generatorSave = GetGeneratorSave(generatorId);
                if (generatorSave == null)
                {
                    generatorSave = new GeneratorSave(generatorId);
                    generatorSaves.Add(generatorSave);
                }

                generatorSave.startTime = startTime;
            }

            public void TryAddGenerator(string generatorId)
            {
                var generatorSave = GetGeneratorSave(generatorId);
                if (generatorSave != null)
                {
                    return;
                }

                generatorSave = new GeneratorSave(generatorId);
                generatorSaves.Add(generatorSave);
            }

            public void StartGenerate(string generatorId, DateTime startTime, DateTime finishTime)
            {
                //  Debug.Log($"StartGenerate: generatorId = {generatorId}");
                var generatorSave = GetGeneratorSave(generatorId, true);
                generatorSave.startTime = startTime;
                generatorSave.finishTime = finishTime;
            }

            public void Reset()
            {
                generatorSaves.Clear();
            }



            #region Private Methods

            private GeneratorSave GetGeneratorSave(string generatorId, bool throwError = false)
            {
                var generatorSave = generatorSaves.FirstOrDefault(g => g.generatorId == generatorId);
                if (throwError && generatorSave == null)
                {
                    throw new NullReferenceException($"Generator id ={generatorId} not found in GeneratorsSave [MineGenerator]");
                }
                
                return generatorSave;
            }

            #endregion Private Methods

            public bool IsGeneratorActive(string generatorId)
            {
                var generatorSave = GetGeneratorSave(generatorId);
                return generatorSave != null && generatorSave.hasStartTime;
            }
        }

        #endregion Inner Scripts

        public string savePrefix = "generators_data";
        public bool simpleCalculations;

        [Inject] private GameManagerMaster _gameManager;
        private IndustryLibrary _industryLibrary;
        private CalculationsLibrary _calculationsLibrary;
        private CardLibrary _cardLibrary;
        private PlayerData _playerData;

        protected readonly GameSaver _gameSaver = new(new AttributeSaver());
        private readonly Dictionary<CurrencyNameEnum, BigInteger> _cashedAmount = new();
        [SaveableField("generators_save")] private readonly SaveContainer _saveContainer = new();
        private bool? _isApplicationRestored;
        #region Unity Calls

        private void Awake()
        {
            this.InjectMono();
            _industryLibrary = Settings.Get<IndustryLibrary>();
            _cardLibrary = Settings.Get<CardLibrary>();
            _calculationsLibrary = Settings.Get<CalculationsLibrary>();
            _playerData = Settings.Get<PlayerData>();
            Debug.Log($"TEST_START_TIME: MineGenerator time = {DateTime.Now} START");
            Load();
            UpdateGenerators();
        }

        private void Start()
        {
            CollectResourcesOnStart();
            Debug.Log($"TEST_START_TIME: MineGenerator time = {DateTime.Now} FINISH");
        }

        private void Update()
        {
            if (_playerData.resetInProgress)
            {
                return;
            }
            for (int i = 0; i < _saveContainer.generatorSaves.Count; i++)
            {
                if (!_saveContainer.generatorSaves[i].hasStartTime)
                {
                    continue;
                }

                var timeLeft = _saveContainer.generatorSaves[i].finishTime - GlobalTime.now;
                float progress = 1f - (float)(timeLeft / (_saveContainer.generatorSaves[i].finishTime - _saveContainer.generatorSaves[i].startTime));
                EventGenerateProgress?.Invoke(_saveContainer.generatorSaves[i].generatorId, progress, (float)timeLeft.TotalSeconds);

                if (progress >= 1f)
                {
                    CompleteGeneration(_saveContainer.generatorSaves[i]);
                }
            }
            _isApplicationRestored = false;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus)
            {
                _isApplicationRestored = _isApplicationRestored != null;
            }
        }

        #endregion Unity Calls

        public void StartGenerate(string generatorId)
        {
            var generatorData = _industryLibrary.GetGenerator(generatorId);
            float productionTime = generatorData.GetProductionTime();

            var startTime = GlobalTime.now;
            var finishTime = GlobalTime.now.AddSeconds(productionTime);

            _saveContainer.StartGenerate(generatorId, startTime, finishTime);
            Save();
            EventStartGenerate?.Invoke(generatorId);
        }

        public void ResetData()
        {
            Debug.Log("ResetData:");
            //Take collected nodes
            foreach (var generatorSave in _saveContainer.generatorSaves)
            {
                var generatorData = _industryLibrary.GetGenerator(generatorSave.generatorId);
                GameWallet.ChangeBalance(CurrencyNameEnum.Node, generatorData.collectedNodes);
                generatorData.ResetSave();
            }

            _saveContainer.Reset();
            UpdateGenerators();
        }

        public List<GeneratorSave> GetGeneratorSaves()
        {
            return _saveContainer.generatorSaves;
        }

        public bool IsGeneratorActive(string generatorId)
        {
           return _saveContainer.IsGeneratorActive(generatorId);
        }
        #region Save Data

        private void Save()
        {
            _gameSaver.Save(this, savePrefix);
        }

        private void Load()
        {
            _gameSaver.Load(this, savePrefix);
        }

        #endregion Save Data

        #region Private Methods

        private void CompleteGeneration(GeneratorSave generatorSave)
        {
            //Debug.Log($"CompleteGeneration: id = {generatorSave.generatorId} count = {count} timeLeft.TotalSeconds = {timeLeft.TotalSeconds} prodTime = {prodTime}");
            if (_isApplicationRestored == false)
            {
                CollectResource(generatorSave.generatorId);
            }
            else
            {
                var timeLeft = generatorSave.finishTime - GlobalTime.now;
                double prodTime = (generatorSave.finishTime - generatorSave.startTime).TotalSeconds;
                if (prodTime <= 0)
                {
                    prodTime = 0.0001f;
                }
                int count =  Math.Abs((int)(timeLeft.TotalSeconds / prodTime)) + 1;

                Debug.Log($"CompleteGeneration: _isApplicationRestored = {_isApplicationRestored} timeLeft = {timeLeft} prodTime = {prodTime} count = {count}");
                CollectResourceOnStart(generatorSave.generatorId, count, false);
            }

            EventGenerateCompleted?.Invoke(generatorSave.generatorId);
            generatorSave.ClearDates();
            if (IsAutoGenerator(generatorSave.generatorId))
            {
                StartGenerate(generatorSave.generatorId);
            }
            else
            {
                Save();
            }
        }

        private bool IsAutoGenerator(string generatorId)
        {
            var generatorData = _industryLibrary.GetGenerator(generatorId);
            return generatorData.isAutoGenerate;
        }

        private void UpdateGenerators()
        {
            var generators = _industryLibrary.GetAllGenerators();
            foreach (var generator in generators)
            {
                _saveContainer.TryAddGenerator(generator.id);
            }

            Save();
        }

        private void CollectResourcesOnStart()
        {
            var generatorsArray = _saveContainer.generatorSaves.ToArray();
            var generators = generatorsArray.Reverse();
            _cashedAmount.Clear();
            foreach (var generatorSave in generators)
            {
                if (!generatorSave.hasStartTime)
                {
                    continue;
                }

                var generatorData = _industryLibrary.GetGenerator(generatorSave.generatorId);
                bool autoGenerate = generatorData.isAutoGenerate;
                if (!autoGenerate)
                {
                    continue;
                }

                var timeLeft = generatorSave.finishTime - GlobalTime.now;
                //Debug.Log($"CollectResources: generatorSave = {generatorSave.generatorId} timeLeft = {timeLeft}");
                if (!(timeLeft.TotalSeconds < 0))
                {
                    continue;
                }

                double prodTime = (generatorSave.finishTime - generatorSave.startTime).TotalSeconds;
                if (prodTime <= 0)
                {
                    prodTime = 0.0001f;
                }
                int count = Math.Abs((int)(timeLeft.TotalSeconds / prodTime));
                generatorSave.ClearDates();
                CollectResourceOnStart(generatorSave.generatorId, count, true);
                StartGenerate(generatorSave.generatorId);
                //Debug.Log($"Collect Resources from {generatorData.id} generatorSave.startTime = {generatorSave.startTime} timeLeft = {timeLeft.TotalSeconds } prodTime = {prodTime} count = {count}");
            }

            _cashedAmount.Clear();
            Save();
            _gameManager.CallEventPrepareComplete();
        }

        private void CollectResourceOnStart(string generatorId, int generationsCount, bool useCashedAmount)
        {
            //Debug.Log($"CollectResource: startTime = {GlobalTime.now} generatorId = {generatorId} generationsCount = {generationsCount} ");
            var generatorData = _industryLibrary.GetGenerator(generatorId);

            float critChance = GetFloatBonus(CardBonusType.CritChance, generatorData);
            int critBonusValue = GetIntBonus(CardBonusType.Bonus, generatorData);
            if (critBonusValue == 0)
            {
                critBonusValue = _calculationsLibrary.GetBonusProgressions(CardBonusType.Bonus).defaultBonus;
            }

            var resourceBalance = GetResourceBalance(generatorData);
            var count = resourceBalance * generatorData.GetProductionCount().value;
            var amount = count * generationsCount;
            if (critChance > 0)
            {
                //Debug.Log($"CollectResource: amount before amount = {amount} generationsCount = {generationsCount} count = {count}");

                float critTotal = critChance / 100f * generationsCount;
                amount += count.Multiply(critTotal) * critBonusValue;

                //Debug.Log($"CollectResource: amount after  amount = {amount}  critChance = {critChance} critTotal = {critTotal} critBonusValue = {critBonusValue}");
            }

            if (useCashedAmount)
            {
                var cachedAmount = GameWallet.GetCurrencyBalance<EBigInteger>(generatorData.generateResourceName).value + amount / 2;
                _cashedAmount.Add(generatorData.generateResourceName, cachedAmount);
            }

            GameWallet.ChangeBalance(generatorData.generateResourceName, amount);
            if (generationsCount > 1)
            {
                Debug.Log(
                    $"CollectResource: generatorId = {generatorId} generationsCount = {generationsCount} generateResourceName = {generatorData.generateResourceName} resourceBalance = {resourceBalance} sum = {amount} critChance = {critChance} critBonusValue = {critBonusValue}");
            }
        }

        private BigInteger GetResourceBalance(GeneratorData generatorData)
        {
            if (_cashedAmount.TryGetValue(generatorData.resourceName, out var balance))
            {
                return balance;
            }

            return GameWallet.GetCurrencyBalance<EBigInteger>(generatorData.resourceName);
        }

        private void CollectResource(string generatorId)
        {
            //Debug.Log($"CollectResource: startTime = {GlobalTime.now} generatorId = {generatorId} generationsCount = {generationsCount} ");
            var generatorData = _industryLibrary.GetGenerator(generatorId);
            BigInteger sum = 0;

            float critChance = GetFloatBonus(CardBonusType.CritChance, generatorData);
            int critBonusValue = GetIntBonus(CardBonusType.Bonus, generatorData);
            if (critBonusValue == 0)
            {
                critBonusValue = _calculationsLibrary.GetBonusProgressions(CardBonusType.Bonus).defaultBonus;
            }
            BigInteger count = GameWallet.GetCurrencyBalance<EBigInteger>(generatorData.resourceName) * generatorData.GetProductionCount();
            float randomValue = Random.Range(0, 100f);
            if (critChance > 0 && randomValue <= critChance)
            {
                //Debug.LogWarning($"CRIT critChance = {critChance} randomValue = {randomValue}");
                count *= critBonusValue;
            }

            //Debug.Log($"CollectResource: count = {count} powerValue = {powerValue} powerX9Value = {powerX9Value} critChance = {critChance} critBonusValue = {critBonusValue}");
            sum += count;
            GameWallet.ChangeBalance(generatorData.generateResourceName, sum);
        }

        private int GetIntBonus(CardBonusType cardType, GeneratorData generatorData)
        {
            int bonusValue = 0;
            if (generatorData.card.upgradeData.HasValue(cardType))
            {
                bonusValue += generatorData.card.upgradeData.GetValue<int>(cardType);
            }

            string industryId = Settings.Get<IndustryLibrary>().GetGeneratorIndustry(generatorData.id);
            bonusValue += _cardLibrary.GetAllIndustryBonusI(industryId, cardType);

            return bonusValue;
        }

        private float GetFloatBonus(CardBonusType cardType, GeneratorData generatorData)
        {
            float bonusValue = 0;
            if (generatorData.card.upgradeData.HasValue(cardType))
            {
                bonusValue += generatorData.card.upgradeData.GetValue<float>(cardType);
            }

            string industryId = Settings.Get<IndustryLibrary>().GetGeneratorIndustry(generatorData.id);
            bonusValue += _cardLibrary.GetAllIndustryBonusF(industryId, cardType);

            return bonusValue;
        }

        #endregion Private Methods


    }
}