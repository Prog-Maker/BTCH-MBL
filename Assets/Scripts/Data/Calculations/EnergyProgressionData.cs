using System;
using System.Linq;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "EnergyProgressionData", menuName = "Data/Game/Calculations/EnergyProgressionData")]
    public class EnergyProgressionData : ScriptableObject
    {
        #region Inner Classes

        [Serializable]
        public class EnergyProgression
        {
            public int rank;
            public int amount;
            public float regenTime;
            public int regenInSecond;
        }

        #endregion Inner Classes

        public EnergyProgression[] energyProgressions;

        public int GetRegenInSecond()
        {
            return GetCurrentProgression().regenInSecond;
        }

        public int GetAmount()
        {
            return GetCurrentProgression().amount;
        }

        #region Private Methods

        private EnergyProgression GetCurrentProgression()
        {
            int rank = Settings.Get<PlayerData>().rank;
            var energyProgression = energyProgressions.FirstOrDefault(p => p.rank == rank);
            if (energyProgression == null)
            {
                throw new NullReferenceException($"Energy progression for rank {rank} not found in EnergyProgressionData");
            }

            return energyProgression;
        }

        #endregion Private Methods
    }
}