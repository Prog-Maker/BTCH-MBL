using System.Linq;
using TopCore;
using TopCore.UI;
using UnityEngine;

namespace StandaloneHumster
{
    public class MissionStart : MonoBehaviour
    {
        private MissionMaster _missionMaster;
        private MissionLibrary _missionLibrary;
        private IndustryLibrary _industryLibrary;
        private MineController _mineController;

        private void Awake()
        {
            _missionMaster = GetComponent<MissionMaster>();
            _missionLibrary = Settings.Get<MissionLibrary>();
            _industryLibrary = Settings.Get<IndustryLibrary>();
            _mineController = Menu.Get<MineController>();
        }

        private void OnEnable()
        {
            _missionMaster.EventMissionAdded += MissionAddedHandler;
            _missionMaster.EventDataLoaded += DataLoadedHandler;
            _missionMaster.EventMissionCompleted += TryAddMissions;
            _missionMaster.EventResetMissions += ResetMissionses;
        }

        private void OnDisable()
        {
            _missionMaster.EventMissionAdded -= MissionAddedHandler;
            _missionMaster.EventDataLoaded -= DataLoadedHandler;
            _missionMaster.EventMissionCompleted -= TryAddMissions;
            _missionMaster.EventResetMissions -= ResetMissionses;
        }

        #region Event Handlers

        private void MissionAddedHandler(string missionId)
        {
            var missionData = _missionMaster.model.GetMission(missionId);
            if (missionData.missionType == MissionData.MissionType.OwnResource)
            {
                var generatorData = _industryLibrary.GetGeneratorByCurrency(missionData.ownResource.resource);
                if (generatorData != null && !generatorData.IsLocked())
                {
                    missionData.collectedAmount = GameWallet.GetCurrencyBalance<EBigInteger>(missionData.ownResource.resource);
                }
                else
                {
                    missionData.collectedAmount = 0;
                }
            }
            else
            {
                missionData.collectedAmount = 0;
            }
            _missionMaster.CallEventSaveData();
        }

        private void DataLoadedHandler()
        {
            if (CanTakeMissions())
            {
                TryAddMissions();
            }
        }

        private void TryAddMissions()
        {
            int missionsToAdd = _missionLibrary.activeMissionsCount - _missionMaster.model.activeMissions.Count;
            var missionsId = _missionMaster.model.activeMissions.Select(m => m.id).ToList();
            for (int i = 0; i < missionsToAdd; i++)
            {
                var missionData = _missionLibrary.GetNextMission(missionsId);
                if (missionData == null)
                {
                    Debug.LogWarning("Can't find next mission.");
                    break;
                }

                missionsId.Add(missionData.id);
                _missionMaster.model.AddActiveMission(missionData);
                _missionMaster.CallEventMissionAdded(missionData.id);
            }

            if (missionsToAdd > 0)
            {
                _mineController.UpdateMissions(_missionMaster.model.activeMissions.ToArray());
            }
            Menu.Get<LobbyController>().UpdateNotifications();
        }

        private void ResetMissionses()
        {
            _missionMaster.model.activeMissions.Clear();
            TryAddMissions();
        }

        #endregion Event Handlers

        #region Private Methods

        private bool CanTakeMissions()
        {
            //TODO если вдруг мисси будут выдаваться не с начала
            return true;
        }

        #endregion Private Methods
    }
}