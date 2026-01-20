using System;
using System.Linq;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    public class MissionChangeData : MonoBehaviour
    {
        public const float UPDATE_INTERVAL = 2.5f;
        private MissionMaster _missionMaster;
        private CardLibrary _cardLibrary;
        private PlayerData _playerData;
        private IndustryLibrary _industryLibrary;
        private float _updateTimer;

        private void Awake()
        {
            _missionMaster = GetComponent<MissionMaster>();
            _cardLibrary = Settings.Get<CardLibrary>();
            _playerData = Settings.Get<PlayerData>();
            _industryLibrary = Settings.Get<IndustryLibrary>();
        }

        private void OnEnable()
        {
            GameWallet.EventCurrencyChangedValue += CurrencyChangedHandler;
            _cardLibrary.EventCardCollected += CardCollectedHandler;
            _cardLibrary.EventCardUpgraded += CardUpgradedHandler;
            _playerData.EventTradeComplete += TradeCompleteHandler;
            _missionMaster.EventGeneratorUnlocked += GeneratorUnlockedHandler;
        }

        private void OnDisable()
        {
            GameWallet.EventCurrencyChangedValue -= CurrencyChangedHandler;
            _cardLibrary.EventCardCollected -= CardCollectedHandler;
            _cardLibrary.EventCardUpgraded -= CardUpgradedHandler;
            _playerData.EventTradeComplete -= TradeCompleteHandler;
            _missionMaster.EventGeneratorUnlocked -= GeneratorUnlockedHandler;
        }

        
        private void Update()
        {
            _updateTimer -= Time.deltaTime;
        }

        #region Event Handlers

        private void CurrencyChangedHandler(CurrencyNameEnum currencyName, EBigInteger value)
        {
            //if (_updateTimer > 0)
            //{
            //    return;
            //}

            //_updateTimer = UPDATE_INTERVAL;
            //Debug.Log($"Update Missions");
            //return;
            foreach (var activeMission in _missionMaster.model.activeMissions)
            {
                if (activeMission.missionType == MissionData.MissionType.CollectResource)
                {
                    if (activeMission.collectResource.resource != currencyName)
                    {
                        continue;
                    }

                    if (value > 0)
                    {
                        activeMission.collectedAmount += value;
                    }
                }

                if (activeMission.missionType == MissionData.MissionType.OwnResource)
                {
                    if (activeMission.ownResource.resource != currencyName)
                    {
                        continue;
                    }

                    var generatorData = _industryLibrary.GetGeneratorByResource(currencyName);
                    if (generatorData && !generatorData.IsLocked())
                    {
                        activeMission.collectedAmount = GameWallet.GetCurrencyBalance<EBigInteger>(currencyName);
                    }
                    else if (!generatorData)
                    {
                        activeMission.collectedAmount = GameWallet.GetCurrencyBalance<EBigInteger>(currencyName);
                    }
                }

                if (activeMission.missionType == MissionData.MissionType.CollectNodes)
                {
                    if (currencyName != CurrencyNameEnum.Node)
                    {
                        continue;
                    }

                    if (value > 0)
                    {
                        activeMission.collectedAmount += value;
                    }
                }

                
                if (activeMission.missionType == MissionData.MissionType.SpendNodes)
                {
                    if (currencyName != CurrencyNameEnum.Node)
                    {
                        continue;
                    }

                    if (value < 0)
                    {
                        activeMission.collectedAmount += 0 - value;
                    }
                }

                if (activeMission.missionType == MissionData.MissionType.Industry)
                {
                    if (activeMission.industry.industry.generators[0].unlockResources.All(u => u.currency != currencyName))
                    {
                        continue;
                    }

                    activeMission.collectedAmount = activeMission.industry.industry.generators[0].IsLocked() ? 0 : 1;
                }

                _missionMaster.CallEventMissionDataChanged(activeMission.id);
            }
        }

        private void CardUpgradedHandler(string _)
        {
            foreach (var activeMission in _missionMaster.model.activeMissions)
            {
                if (activeMission.missionType != MissionData.MissionType.CardUpgrade)
                {
                    continue;
                }

                activeMission.collectedAmount += 1;

                _missionMaster.CallEventMissionDataChanged(activeMission.id);
            }
        }

        private void TradeCompleteHandler(CurrencyNameEnum currencyName, int tradesCount)
        {
            foreach (var activeMission in _missionMaster.model.activeMissions)
            {
                if (activeMission.missionType != MissionData.MissionType.Trade)
                {
                    continue;
                }

                if (activeMission.industryCurrency != currencyName)
                {
                    continue;
                }

                activeMission.collectedAmount += tradesCount;

                _missionMaster.CallEventMissionDataChanged(activeMission.id);
            }
        }

        private void CardCollectedHandler(string _, int count)
        {
            foreach (var activeMission in _missionMaster.model.activeMissions)
            {
                if (activeMission.missionType != MissionData.MissionType.Card)
                {
                    continue;
                }

                activeMission.collectedAmount += count;

                _missionMaster.CallEventMissionDataChanged(activeMission.id);
            }
        }

        private void GeneratorUnlockedHandler(GeneratorData generatorData)
        {
            foreach (var activeMission in _missionMaster.model.activeMissions)
            {
                if (activeMission.missionType != MissionData.MissionType.OwnResource)
                {
                    continue;
                }

                if (activeMission.ownResource.resource != generatorData.resourceName)
                {
                    continue;
                }

                activeMission.collectedAmount = GameWallet.GetCurrencyBalance<EBigInteger>(activeMission.ownResource.resource);
                _missionMaster.CallEventMissionDataChanged(activeMission.id);
            }
        }

        #endregion Event Handlers
    }
}