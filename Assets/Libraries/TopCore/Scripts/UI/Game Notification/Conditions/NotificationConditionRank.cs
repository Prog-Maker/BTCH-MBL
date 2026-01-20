using StandaloneHumster;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(fileName = "NotificationConditionRank",
                     menuName = "Data/GameNotifications/NotificationConditionRank")]
    public class NotificationConditionRank : NotificationCondition
    {
        private MissionLibrary _missionLibrary;
        private PlayerData _playerData;

        public override void Prepare(object param = null) { }

        public override bool IsActive()
        {
            if (!_missionLibrary)
            {
                _missionLibrary = Settings.Get<MissionLibrary>();
                _playerData = Settings.Get<PlayerData>();
            }

            if (_playerData.IsMaxRank())
            {
                return false;
            }
            int missionsComplete = _missionLibrary.GetMissionsCompleteCount();
            int missionsCount = _missionLibrary.GetMaxMissionsInCurrentRank();
            return missionsComplete >= missionsCount;
        }
    }
}