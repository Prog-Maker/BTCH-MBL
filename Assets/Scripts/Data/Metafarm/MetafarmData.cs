using NaughtyAttributes;
using System;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(menuName = "Data/Game/Metafarm/MetafarmData")]
    public class MetafarmData : SaveableScriptable
    {
        public TimerData timerData;
        public float vipMultiplier = 1.2f;

        [SaveableField][NonSerialized] public DateTime startMiningTime;
        [SaveableField][NonSerialized] public DateTime endMiningTime;
        [SaveableField][NonSerialized] public bool isStartedMining = false;
        [SaveableField][NonSerialized] public bool isMiningDone = false;
        [SaveableField][NonSerialized] public bool isRankReached = false;

        [Expandable] public MetafarmUpgradeData metafarmUpgradeData;

        public bool isMining => GlobalTime.now < endMiningTime;

        public int playerRank => Settings.Get<PlayerData>().rank;

        public EBigInteger currentHksCount => GetCurrentHksValue();

        public int totalSeconds => (int)(endMiningTime - startMiningTime).TotalSeconds;

        public int secondsLeft => (int)(endMiningTime - GlobalTime.now).TotalSeconds;

        public void StartMining()
        {
            startMiningTime = GlobalTime.now;
            endMiningTime = startMiningTime.AddHours(timerData.hours)
                                           .AddMinutes(timerData.minutes)
                                           .AddSeconds(timerData.seconds);
            isStartedMining = true;
            Save();
        }

        public void CancelMining()
        {
            isMiningDone = true;
            isStartedMining = false;
            Save();
        }

        public void ResetMining()
        {
            isMiningDone = false;
            Save();
        }

        public void SetRankRechedState()
        {
            isRankReached = true;
            Save();
        }



        public double GetProgress()
        {
            if (secondsLeft <= 0 || totalSeconds <= 0)
                return 1f;

            float progress = 1 - (secondsLeft / (float) totalSeconds);

            return progress;
        }

        public string GetTimeLeftString()
        {
            return FormatSeconds(secondsLeft);
        }

        public string FormatSeconds(int totalSeconds)
        {
            TimeSpan timeSpan = TimeSpan.FromSeconds(totalSeconds);

            return $"{(int)timeSpan.TotalHours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2} s";
        }



        private EBigInteger GetCurrentHksValue()
        {
            EBigInteger count = metafarmUpgradeData.GetValue<int>(CurrencyNameEnum.Hks);

            return !GameIapManager.IsSubscribed() ? count : count * vipMultiplier;
        }
    }

    [System.Serializable]
    public class TimerData
    {
        public int hours;
        public int minutes;
        public int seconds;
    }
}
