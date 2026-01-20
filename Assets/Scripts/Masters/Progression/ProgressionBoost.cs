using TopCore.UI;
using UnityEngine;

namespace StandaloneHumster
{
    public class ProgressionBoost : MonoBehaviour
    {
        private const float UPDATE_RATE = 1f;

        #region Private Variables
        private BoostController _boostController;
        private BoostNotificationController _notificationController;
        private BoostData _boostData;
        private float _updateTimer = 0;
        #endregion

        #region Unity Calls
        private void Start()
        {
            _boostController = Menu.Get<BoostController>();
            _notificationController = Menu.Get<BoostNotificationController>();
            _boostData = Settings.Get<BoostData>();

            _boostController.EventAddTime += ResetTimer;

            _updateTimer = UPDATE_RATE;
        }

        private void Update()
        {
            if (_boostController == null || _notificationController == null || !_boostData.boostEnabled)
            { 
                return;
            }

            if (_boostData.hasVip)
            {
                return;
            }

            if (_updateTimer >= UPDATE_RATE)
            {
                _notificationController.UpdateTimerText();
                _boostController.UpdateProressText();
                _boostController.UpdateProgressBar();

                _updateTimer = 0;
            }

            _updateTimer += Time.deltaTime;
        }

        private void OnDisable()
        {
            _boostController.EventAddTime -= ResetTimer;
        }
        #endregion

        #region Public Methods
       
        #endregion

        #region Private Methods
        private void ResetTimer() => _updateTimer = 0;
        #endregion
    }
}