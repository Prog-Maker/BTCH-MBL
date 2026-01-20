using System;
using System.Collections.Generic;
using System.Linq;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "GeneratorData", menuName = "Data/Game/Industry/GeneratorData")]
    public class GeneratorData : SaveableScriptable
    {
        #region Inner Classes

        [Serializable]
        public class UnlockResource
        {
            public CurrencyNameEnum currency;
            public EBigInteger count;
        }

        [Serializable]
        public class GeneratorCost
        {
            public CurrencyNameEnum currency;
            public EBigInteger cost;
        }

        #endregion Inner Classes

        public string id;
        public Sprite icon;
        public int unlockRank;
        public CurrencyNameEnum resourceName;
        public CurrencyNameEnum generateResourceName;
        public GeneratorCost[] buyCosts;
        public int productionCount;
        public int productionTime;
        public CardData card;
        public UnlockResource[] unlockResources;

        public string title => LocWrapper.GetTranslation($"Generators/{id}Title");
        public int level => _level;

        public EBigInteger collectedNodes
        {
            get => _collectedNodes;
            set
            {
                _collectedNodes = value;
                Save();
            }
        }

        [SaveableField("is_unlocked")] [NonSerialized] private bool _isUnLocked;
        [SaveableField("level")] [NonSerialized] private int _level = 1;
        [SaveableField("collected_nodes")] [NonSerialized] private EBigInteger _collectedNodes = 0;

        public bool isAutoGenerate => IsAutoGenerateAvailable();

        public bool IsLocked()
        {
            if (_isUnLocked)
            {
                return false;
            }

            if (Settings.Get<PlayerData>().rank < unlockRank)
            {
                return true;
            }
            bool isLocked = unlockResources.Any(unlockResource => !GameWallet.HasCurrency(unlockResource.currency, unlockResource.count));
            if (!isLocked)
            {
                _isUnLocked = true;
                Save();
            }

            return isLocked;
        }

        public bool Upgrade()
        {
            var researchPointsData = Settings.Get<CalculationsLibrary>().researchPointsData;
            int oldLevel = _level;
            _level++;
            if (_level > researchPointsData.GetMaxStep())
            {
                _level = researchPointsData.GetMaxStep();
            }

            Save();
            return _level != oldLevel;
        }

        public bool IsMaxLevel()
        {
            var researchPointsData = Settings.Get<CalculationsLibrary>().researchPointsData;
            return _level == researchPointsData.researchPointProgressions[^1].step;
        }

        public string GetUnlockPriceText()
        {
            string unlockPriceText = string.Empty;
            for (int i = 0; i < unlockResources.Length; i++)
            {
                unlockPriceText += $"<sprite={GameWallet.GetCurrencyIconIndex(unlockResources[i].currency)}> {unlockResources[i].count.ToRoundedString()} {GameWallet.GetCurrencyTitle(unlockResources[i].currency)}";
                if (i != unlockResources.Length - 1)
                {
                    unlockPriceText += ", ";
                }
            }

            return unlockPriceText;
        }

        public float GetProductionTime()
        {
            float time = productionTime;
            if (card && card.isCollected)
            {
                int speedBonus = card.upgradeData.GetValue<int>(CardBonusType.GenerationSpeed);
                time /= speedBonus;
            }

            return time;
        }

        public EBigInteger GetProductionCount()
        {
            int count = productionCount;
            var cardLibrary = Settings.Get<CardLibrary>();
            int powerValue = GetIntBonus(CardBonusType.Power, cardLibrary);
            int powerX9Value = GetIntBonus(CardBonusType.PowerX9, cardLibrary);
            if (powerValue > 0)
            {
                count *= powerValue;
            }

            if (powerX9Value > 0)
            {
                count *= powerX9Value;
            }

            if (Settings.Get<BoostData>().boostEnabled)
            {
                count *= 2;
            }
            return count;
        }

        public bool CanUpgradeCard()
        {
            if (card && card.isCollected)
            {
                return card.CanUpgrade();
            }

            return false;
        }

        public void CollectNodes()
        {
            GameWallet.ChangeBalance(CurrencyNameEnum.Node, collectedNodes);
            collectedNodes = 0;
        }

        public GeneratorCost[] GetCostsWithBonus()
        {
            string industryId = Settings.Get<IndustryLibrary>().GetGeneratorIndustry(id);
            int discount = Settings.Get<CardLibrary>().GetAllIndustryBonusI(industryId, CardBonusType.Discount);
            if (discount == 0)
            {
                return buyCosts;
                //throw new Exception($"Discount for card {card.name} is 0");
            }

            var costsWithBonus = new List<GeneratorCost>();
            foreach (var buyCost in buyCosts)
            {
                if (buyCost.currency == CurrencyNameEnum.Energy)
                {
                    costsWithBonus.Add(buyCost);
                    continue;
                }

                var cost = new GeneratorCost
                {
                    currency = buyCost.currency,
                    cost = buyCost.cost / discount
                };
                if (cost.cost <= 0)
                {
                    cost.cost = 1;
                }

                costsWithBonus.Add(cost);
            }

            return costsWithBonus.ToArray();
        }

        public void ResetSave()
        {
            _isUnLocked = false;
            _level = 1;
            _collectedNodes = 0;
            Save();
        }

        #region Private Methods

        private bool IsAutoGenerateAvailable()
        {
            if (card && card.isCollected)
            {
                return card.upgradeData.GetValue<bool>(CardBonusType.Auto);
            }

            return false;
        }

        private int GetIntBonus(CardBonusType cardType, CardLibrary cardLibrary)
        {
            int bonusValue = 0;
            if (card.upgradeData.HasValue(cardType))
            {
                bonusValue += card.upgradeData.GetValue<int>(cardType);
            }

            string industryId = Settings.Get<IndustryLibrary>().GetGeneratorIndustry(id);
            bonusValue += cardLibrary.GetAllIndustryBonusI(industryId, cardType);
            bonusValue += cardLibrary.GetResourceBonusI(resourceName, cardType);
            return bonusValue;
        }

        #endregion Private Methods
    }
}