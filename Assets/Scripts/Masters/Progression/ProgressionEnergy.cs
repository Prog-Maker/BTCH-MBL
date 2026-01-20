using System;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    public class ProgressionEnergy : MonoBehaviour
    {
        private const float UPDATE_ENERGY_INTERVAL = 1f;
        public BigIntegerVariable energyVariable;
        public int baseEnergyInSecond = 1;
        private float _secondsFromLastUpdate;

        private void Start()
        {
            if (energyVariable.GetLastUpdateTime() == DateTime.MinValue)
            {
                Debug.Log($"Reset Time");
                energyVariable.SetLastUpdateTime(GlobalTime.now);
            }
        }

        private void LateUpdate()
        {
            _secondsFromLastUpdate = GetSecondsFromLastUpdate();
            if (_secondsFromLastUpdate >= UPDATE_ENERGY_INTERVAL)
            {
                UpdateEnergy();
            }
        }

        private float GetSecondsFromLastUpdate()
        {
            var delta = GlobalTime.now - energyVariable.GetLastUpdateTime();
            return (float)delta.TotalSeconds;
        }

        private void UpdateEnergy()
        {
            int energyInSeconds = baseEnergyInSecond;//_energyProgressionData.GetRegenInSecond();
            energyInSeconds += Settings.Get<PlayerData>().energyInSecondBonus;
            //Debug.Log($"UpdateEnergy: energyInSeconds = {energyInSeconds} energyInSecondBonus = {Settings.Get<PlayerData>().energyInSecondBonus}");
            int energy = Mathf.RoundToInt(_secondsFromLastUpdate * energyInSeconds);
            if (GameSettings.logEnergyGeneration)
            {
                Debug.Log($"UpdateEnergy: energy = {energy} energyInSeconds = {energyInSeconds} _secondsFromLastUpdate = {_secondsFromLastUpdate} LastUpdateTime = {energyVariable.GetLastUpdateTime()} now = {GlobalTime.now}");
            }

            energyVariable.value += energy;
            //energyVariable.maxValue = _energyProgressionData.GetAmount();
            energyVariable.SetLastUpdateTime(GlobalTime.now);
        }
    }
}