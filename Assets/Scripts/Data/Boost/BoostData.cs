using System;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "BoostData", menuName = "Data/Game/Boost/BoostData")]
    public class BoostData : SaveableScriptable
    {
        public int incremenHours = 3;
        public int totalHours = 24;

        [SaveableField][NonSerialized] public DateTime firstActivatedTime;
        [SaveableField][NonSerialized] public DateTime endTime;

        public int totalAddedHours => GetTotatlHoursAdded();

        public bool hasVip => GameIapManager.IsSubscribed();

        public bool boostEnabled => totalAddedHours > 0 || hasVip;

        public int maxAttempts => totalHours / incremenHours;

        public int currentAttemps => GetCurrentAttemps();

        public int GetCurrentAttemps()
        {
            var attemps = maxAttempts - (totalAddedHours / incremenHours);
            return attemps;
        }

        public bool CanAddTime()
        {
            bool canAdd = totalAddedHours <= totalHours - incremenHours;
            return canAdd;
        }

        public int GetTotatlHoursAdded()
        {
            var leftHours = GetHoursLeftInt();

            if (leftHours < 0 || leftHours > totalHours)
            {
                leftHours = 0;
            }

            return leftHours;
        }

        public int GetHoursLeftInt()
        {
            return Mathf.CeilToInt((float)(endTime - GlobalTime.now).TotalHours);
        }

        public double GetHoursLeftDouble()
        {
            return (endTime - GlobalTime.now).TotalHours;
        }

        public void AddTime()
        {
            if (totalAddedHours <= 0)
            {
                firstActivatedTime = GlobalTime.now;
                endTime = firstActivatedTime.AddHours(incremenHours);
            }
            else if (CanAddTime())
            {
                endTime = endTime.AddHours(incremenHours);
            }

            Save();
        }

        public string GetLastTimeString()
        {
            double hoursLeft = GetHoursLeftDouble();

            if (hoursLeft < 0)
            {
                hoursLeft = 0;
            }

            var timeSpan = TimeSpan.FromHours(hoursLeft);
            string h = LocWrapper.GetTranslation("Labels/hoursShort");
            string m = LocWrapper.GetTranslation("Labels/minutesShort");
            return $"{(int)timeSpan.TotalHours:D2}{h}:{timeSpan.Minutes:D2}{m}";
        }

        public bool IsHasTime()
        {
            return GetHoursLeftDouble() > 0;
        }
    }
}
