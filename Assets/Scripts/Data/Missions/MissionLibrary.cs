using System;
using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "MissionLibrary", menuName = "Data/Game/Missions/MissionLibrary")]
    public class MissionLibrary : ScriptableObject
    {
        #region Inner Classes

        [Serializable]
        public class MissionSetting
        {
            public MissionData.MissionType missionType;
            public LocalizedString objectivesPrefix;
            public Sprite icon;
        }

        [Serializable]
        public class MissionSettings
        {
            [FormerlySerializedAs("translations")] public MissionSetting[] settings;

            public LocalizedString GetTranslation(MissionData.MissionType missionType)
            {
                var setting = settings.FirstOrDefault(t => t.missionType == missionType);
                return setting?.objectivesPrefix ?? throw new NullReferenceException($"Translation for mission type {missionType} not found in MissionLibrary");
            }

            public Sprite GetIcon(MissionData.MissionType missionType)
            {
                var setting = settings.FirstOrDefault(t => t.missionType == missionType);
                return setting == null
                           ? throw new NullReferenceException($"Translation for mission type {missionType} not found in MissionLibrary")
                           : setting.icon;
            }
        }

        [Serializable]
        public class RankMissions
        {
            public int rank;
            public int missionsToNextRank;
            public ChestData rankUpReward;
            [Expandable] [AllowNesting] public MissionData[] missions;
        }

        #endregion Inner Classes

        public int activeMissionsCount = 3;

        public MissionSettings missionSettings;
        public RankMissions[] missions;

        public int GetMaxMissionsInCurrentRank()
        {
            return GetCurrentRankMissions().missionsToNextRank;
        }

        public MissionData GetNextMission(List<string> missionsId)
        {
            return GetCurrentRankMissions().missions.FirstOrDefault(m => !missionsId.Contains(m.id) && !m.isCompleted);
        }

        public MissionData GetNextMission(int index)
        {
            return GetCurrentRankMissions().missions[index];
        }

        public MissionData GetMission(string missionId)
        {
            var missionData = GetAllMissions().FirstOrDefault(m => m.id == missionId);
            return missionData ? missionData : throw new NullReferenceException($"Mission id ={missionId} mot found in MissionLibrary");
        }

        public int GetMissionsCompleteCount()
        {
            return GetCurrentRankMissions().missions.Count(m => m.isCompleted);
        }

        public int GetUnclaimedMissionsCount()
        {
            return GetCurrentRankMissions().missions.Count(m => !m.isCompleted && m.GetProgressValue() >= 1f);
        }

        public ChestData GetRankReward()
        {
            return GetCurrentRankMissions().rankUpReward;
        }

        #region Private Members

        private MissionData[] GetAllMissions()
        {
            return missions.SelectMany(r => r.missions).ToArray();
        }

        private RankMissions GetCurrentRankMissions()
        {
            int rank = Settings.Get<PlayerData>().rank;
            var rankMissions = missions.FirstOrDefault(r => r.rank == rank);
            if (rankMissions == null)
            {
                rankMissions = missions[^1];
            }
            return rankMissions ?? throw new NullReferenceException($"Missions for rank {rank} not found in MissionLibrary");
        }

        #endregion Private Members


    }
}