using System;
using NaughtyAttributes;
using TopCore;
using UnityEngine;
using UnityEngine.Serialization;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "MissionData", menuName = "Data/Game/Missions/MissionData")]
    public class MissionData : SaveableScriptable
    {
        #region Inner Classes

        public enum MissionType
        {
            None = 0,
            Industry = 1,
            Trade = 2,
            CollectResource = 3,
            Card = 4,
            CollectNodes = 5,
            SpendNodes = 6,
            CardUpgrade = 7,
            OwnResource = 8,
        }

        [Serializable]
        public class BaseMission { }

        [Serializable]
        public class IndustryMission : BaseMission
        {
            public IndustryData industry;
        }

        [Serializable]
        public class TradeMission : BaseMission
        {
            public int dealCounts;
        }

        [Serializable]
        public class ResourceMissionItem : BaseMission
        {
            public CurrencyNameEnum resource;
            public EBigInteger amount;
        }

        [Serializable]
        public class ResourceMission : BaseMission
        {
            public ResourceMissionItem[] resources;
        }

        [Serializable]
        public class CardMission : BaseMission
        {
            public int count;
        }

        [Serializable]
        public class CollectResearchPointsMission : BaseMission
        {
            public EBigInteger amount;
        }

        [Serializable]
        public class SpendResearchPointsMission : BaseMission
        {
            public EBigInteger amount;
        }

        [Serializable]
        public class CardUpgradeMission : BaseMission
        {
            public int count;
        }

        [Serializable]
        public class MissionRewardItem
        {
            public CurrencyNameEnum currency;
            public EBigInteger amount;
        }

        [Serializable]
        public class MissionReward
        {
            public ChestType chestType;
            public MissionRewardItem[] currencies;
        }

        #endregion Inner Classes

        public string id;
        public CurrencyNameEnum industryCurrency;
        public MissionType missionType;
        [ShowIf(nameof(missionType), MissionType.Industry)] public IndustryMission industry;
        [ShowIf(nameof(missionType), MissionType.Trade)] public TradeMission trade;
        [FormerlySerializedAs("resource")] [ShowIf(nameof(missionType), MissionType.CollectResource)] public ResourceMissionItem collectResource;
        [ShowIf(nameof(missionType), MissionType.OwnResource)] public ResourceMissionItem ownResource;
        [ShowIf(nameof(missionType), MissionType.Card)] public CardMission card;
        [ShowIf(nameof(missionType), MissionType.CollectNodes)] public CollectResearchPointsMission collectResearchPoints;
        [ShowIf(nameof(missionType), MissionType.SpendNodes)] public SpendResearchPointsMission spendResearchPoints;
        [ShowIf(nameof(missionType), MissionType.CardUpgrade)] public CardUpgradeMission cardUpgrade;
        public MissionReward reward;
        public bool isCompleted => _isCompleted;

        [NonSerialized] public EBigInteger collectedAmount;
        [SaveableField("is_completed")] [NonSerialized] private bool _isCompleted;

        public Sprite GetObjectiveIcon()
        {
            var missionSettings = Settings.Get<MissionLibrary>().missionSettings;
            switch (missionType)
            {
                case MissionType.None:
                    break;

                case MissionType.Industry:
                    return GameWallet.GetCurrencyIcon(industry.industry.industryCurrency);

                case MissionType.Trade:
                    return missionSettings.GetIcon(MissionType.Trade);

                case MissionType.OwnResource:
                    return GameWallet.GetCurrencyIcon(ownResource.resource);

                case MissionType.CollectResource:
                    return GameWallet.GetCurrencyIcon(collectResource.resource);

                case MissionType.Card:
                    return missionSettings.GetIcon(MissionType.Card);

                case MissionType.CollectNodes:
                    return missionSettings.GetIcon(MissionType.CollectNodes);

                case MissionType.SpendNodes:
                    return missionSettings.GetIcon(MissionType.SpendNodes);

                case MissionType.CardUpgrade:
                    return missionSettings.GetIcon(MissionType.CardUpgrade);

                default:
                    throw new ArgumentOutOfRangeException();
            }

            return null;
        }

        public string GetObjectiveText()
        {
            var missionSettings = Settings.Get<MissionLibrary>().missionSettings;
            switch (missionType)
            {
                case MissionType.None:
                    break;

                case MissionType.Industry:
                    return $"{missionSettings.GetTranslation(MissionType.Industry)} {LocWrapper.GetTranslation($"Generators/{industry.industry}")}";

                case MissionType.Trade:
                    return missionSettings.GetTranslation(MissionType.Trade);

                case MissionType.CollectResource:
                    return $"{missionSettings.GetTranslation(MissionType.CollectResource)} {GameWallet.GetCurrencyTitle(collectResource.resource)}";

                case MissionType.OwnResource:
                    return $"{missionSettings.GetTranslation(MissionType.OwnResource)} {GameWallet.GetCurrencyTitle(ownResource.resource)}";

                case MissionType.Card:
                    return missionSettings.GetTranslation(MissionType.Card);

                case MissionType.CollectNodes:
                    return missionSettings.GetTranslation(MissionType.CollectNodes);

                case MissionType.SpendNodes:
                    return missionSettings.GetTranslation(MissionType.SpendNodes);

                case MissionType.CardUpgrade:
                    return missionSettings.GetTranslation(MissionType.CardUpgrade);

                default:
                    throw new ArgumentOutOfRangeException();
            }

            return string.Empty;
        }

        public string GetProgressText()
        {
            return $"{collectedAmount.ToRoundedString()} / {GetTargetAmount().ToRoundedString()}";
        }

        public float GetProgressValue()
        {
            if (collectedAmount == null)
            {
                return 0;
            }
            return collectedAmount.DivideAndToFloat(GetTargetAmount());
        }

        public void SetCompleted()
        {
            _isCompleted = true;
            Save();
        }

        #region Private Methods

        private EBigInteger GetTargetAmount()
        {
            switch (missionType)
            {
                case MissionType.None:
                    break;

                case MissionType.Industry:
                    return 1;

                case MissionType.Trade:
                    return trade.dealCounts;

                case MissionType.CollectResource:
                    return collectResource.amount;

                case MissionType.OwnResource:
                    return ownResource.amount;

                case MissionType.Card:
                    return card.count;

                case MissionType.CollectNodes:
                    return collectResearchPoints.amount;

                case MissionType.SpendNodes:
                    return spendResearchPoints.amount;

                case MissionType.CardUpgrade:
                    return cardUpgrade.count;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            return 0;
        }

        #endregion Private Methods
    }
}