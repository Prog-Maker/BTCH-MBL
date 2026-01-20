using System;
using System.Collections.Generic;
using TopCore;
using TopCore.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace StandaloneHumster
{
    public class MissionSave : MonoBehaviour
    {
        #region Inner Scripts

        [Serializable]
        public class MissionSaveData
        {
            public string missionId;
            [FormerlySerializedAs("startAmount")] public EBigInteger collectedAmount;
        }

        [Serializable]
        public class SaveContainer
        {
            public int missionsCount;
            public List<MissionSaveData> datas;
        }

        #endregion Inner Scripts

        public string savePrefix = "missions";

        private MissionMaster _missionMaster;
        private MissionLibrary _missionLibrary;
        private MineController _mineController;
        [SaveableField("data")] private readonly SaveContainer _saveContainer = new();
        protected readonly GameSaver _gameSaver = new(new AttributeSaver());

        private void Awake()
        {
            _missionMaster = GetComponent<MissionMaster>();
            _missionLibrary = Settings.Get<MissionLibrary>();
            _mineController = Menu.Get<MineController>();

            LoadActiveMissions();
        }

        private void OnEnable()
        {
            _missionMaster.EventSaveData += SaveData;
        }

        private void OnDisable()
        {
            _missionMaster.EventSaveData -= SaveData;
        }

        private void Start()
        {
            _missionMaster.CallEventDataLoaded();
            _mineController.UpdateMissions(_missionMaster.model.activeMissions.ToArray());
        }

#if UNITY_EDITOR
        private void OnApplicationQuit()
        {
            SaveData();

        }
#endif

#if !UNITY_EDITOR
        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                SaveData();
            }
        }
#endif

        #region Event Handlers

        private void SaveData()
        {
            if (Menu.Get<SettingsController>().isResetInProgress)
            {
                return;
            }
            _saveContainer.datas.Clear();
            foreach (var activeMission in _missionMaster.model.activeMissions)
            {
                var missionSaveData = new MissionSaveData
                {
                    missionId = activeMission.id,
                    collectedAmount = activeMission.collectedAmount
                };
                _saveContainer.datas.Add(missionSaveData);
            }

            Save();
        }

        #endregion Event Handlers

        #region Private Methods

        private void LoadActiveMissions()
        {
            Load();
            foreach (var saveData in _saveContainer.datas)
            {
                var missionData = _missionLibrary.GetMission(saveData.missionId);
                missionData.collectedAmount = saveData.collectedAmount;
                _missionMaster.model.AddActiveMission(missionData);
            }
        }

        #endregion Private Methods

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
    }
}