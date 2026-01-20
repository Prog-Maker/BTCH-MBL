using System;
using TopCore.UI;
using UnityEngine;

namespace StandaloneHumster
{
    public class MissionClaimReward : MonoBehaviour
    {
        private MissionMaster _missionMaster;
        private MissionLibrary _missionLibrary;
        private ChestController _chestController;
        private MineController _mineController;

        private void Awake()
        {
            _missionMaster = GetComponent<MissionMaster>();
            _missionLibrary = Settings.Get<MissionLibrary>();
            _chestController = Menu.Get<ChestController>();
            _mineController = Menu.Get<MineController>();
        }

        private void OnEnable()
        {
            _mineController.EventClaimMissionReward += ClaimMissionReward;
        }

        private void OnDisable()
        {
            _mineController.EventClaimMissionReward -= ClaimMissionReward;
        }

        #region Event Handlers

        private void ClaimMissionReward(MissionData missionData)
        {
            var chest = Settings.Get<ChestLibrary>().GetChest(missionData.reward.chestType);
            if (chest == null)
            {
                throw new NullReferenceException($"Chest type {missionData.reward.chestType} for mission id = {missionData.id} not found in ChestLibrary.");
            }
            _chestController.SetChest(chest).SetOnClaim(ClaimHandler).Show();

            return;

            void ClaimHandler()
            {
                missionData.SetCompleted();
                _missionMaster.CallEventMissionCompleted(missionData);

            }

        }

        #endregion Event Handlers
    }
}