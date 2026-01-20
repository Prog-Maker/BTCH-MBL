using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using TopCore.UI;
using UnityEngine;

namespace StandaloneHumster
{
    public class MissionMaster : MonoBehaviour
    {
        #region Events

        public event Action EventDataLoaded;
        public event Action EventSaveData;
        public event Action<string> EventMissionAdded;
        public event Action<string> EventMissionDataChanged;
        public event Action EventMissionCompleted;
        public event Action EventResetMissions;
        [NotNull] public event Action<GeneratorData> EventGeneratorUnlocked;

        #endregion Events

        #region Inner Classes

        public class MissionModel
        {
            public List<MissionData> activeMissions = new();

            public void AddActiveMission(MissionData missionData)
            {
                activeMissions.Add(missionData);
            }

            public void RemoveActiveMission(MissionData missionData)
            {
                activeMissions.Remove(missionData);
            }

            public MissionData GetMission(string missionId)
            {
                var activeMission = activeMissions.FirstOrDefault(m => m.id == missionId);
                if (activeMission == null)
                {
                    throw new NullReferenceException($"Mission with id {missionId} not found in activeMissions [MissionMaster]");
                }

                return activeMission;
            }
        }

        #endregion Inner Classes

        public MissionModel model = new();

        #region Call Events

        public void CallEventDataLoaded()
        {
            EventDataLoaded?.Invoke();
        }

        public void CallEventSaveData()
        {
            EventSaveData?.Invoke();
        }

        public void CallEventMissionAdded(string missionId)
        {
            EventMissionAdded?.Invoke(missionId);
        }

        public void CallEventMissionDataChanged(string missionId)
        {
            EventMissionDataChanged?.Invoke(missionId);
        }

        public void CallEventMissionCompleted(MissionData missionData)
        {
            model.RemoveActiveMission(missionData);
            EventMissionCompleted?.Invoke();
            Menu.Get<NavigationController>().UpdateNotifications();

        }

        public void CallEventResetMissions()
        {
            EventResetMissions?.Invoke();
        }

        public void CallEventGeneratorUnlocked(GeneratorData generatorData)
        {
            EventGeneratorUnlocked?.Invoke(generatorData);
        }

        #endregion Call Events
    }
}