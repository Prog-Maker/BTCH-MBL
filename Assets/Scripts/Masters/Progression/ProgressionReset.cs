using System;
using Anthill.Inject;
using TopCore;
using TopCore.UI;
using UnityEngine;

namespace StandaloneHumster
{
    public class ProgressionReset : MonoBehaviour
    {
        #region Inner Scripts

        [Serializable]
        public class CurrencyReset
        {
            public CurrencyNameEnum currency;
            public int value;
        }
        #endregion Inner Scripts

        public CurrencyReset[] currenciesToReset;

        private ProgressionMaster _progressionMaster;
        private HamsterController _hamsterController;
        [Inject] private MineGenerator _mineGenerator;
        [Inject] private MissionMaster _missionMaster;

        private void Awake()
        {
            this.InjectMono();
            _progressionMaster = GetComponent<ProgressionMaster>();
            _hamsterController = Menu.Get<HamsterController>();
        }

        private void OnEnable()
        {
            _hamsterController.EventRankUp += ResetProgressionHandler;
        }

        private void OnDisable()
        {
            _hamsterController.EventRankUp -= ResetProgressionHandler;
        }

        private void ResetProgressionHandler()
        {
            _mineGenerator.ResetData();
            foreach (var currencyToReset in currenciesToReset)
            {
                GameWallet.SetBalance(currencyToReset.currency, currencyToReset.value);
            }

            Settings.Get<PlayerData>().ResetSave();
            _missionMaster.CallEventResetMissions();
        }
    }
}