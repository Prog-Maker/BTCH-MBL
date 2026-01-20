using Anthill.Utils;
using TopCore.UI;
using UnityEngine;

namespace StandaloneHumster
{
    public class ProgressionMetafarm : MonoBehaviour
    {
        #region Private Variables
        private MetafarmData _metafarmData;
        private MetafarmController _metafarmController;
        private NavigationController _navigationController;
        private readonly float _updateRate = 0.99f;
        private float _updateTimer = 0;
        #endregion

        #region Unity Calls
        private void Start()
        {
            ResetTimer();
        }

        private void Update()
        {
            if (_metafarmData == null || _metafarmController == null)
            {
                return;
            }

            if (_metafarmData.isStartedMining && !_metafarmData.isMining)
            {
                _metafarmData.CancelMining();
                _metafarmController.UpdateVisualState();
                _navigationController.UpdateNotifications();
            }

            if (_metafarmData.isStartedMining && _metafarmData.isMining)
            {
                if (_updateTimer >= _updateRate)
                {
                    _metafarmController.UpdateProgressBarTexts();
                    _updateTimer = 0;
                }

                _metafarmController.UpdateProgressBar();

                _updateTimer += Time.deltaTime;
            }
        }

        private void OnDisable()
        {
            _metafarmController.EventStartMining -= ResetTimer;
        }
        #endregion

        #region Public Methods
        public void Init(MetafarmData metafarmData,
                         MetafarmController metafarmController,
                         NavigationController navigationController)
        {
            _metafarmData = metafarmData;
            _metafarmController = metafarmController;
            _navigationController = navigationController;

            _metafarmController.EventStartMining += ResetTimer;
        }
        #endregion

        #region Private Methods
        private void ResetTimer() => _updateTimer = _updateRate;
        #endregion
    }
}