using System;
using TopCore;
using TopCore.UI;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class MineToggle : MonoBehaviour
    {
        public event Action<IndustryData> EventSelect;
        public IndustryData industryData;
        public Toggle toggle;

        private GameNotificationUi _gameNotificationUi;
        private CurrencyNameEnum _unlockResourceName;
        private bool _wasActive;
        private GeneratorData _notificationGeneratorData;

        private void Awake()
        {
            _gameNotificationUi = GetComponentInChildren<GameNotificationUi>();
            _notificationGeneratorData = GetNotificationGeneratorData();
            if (_notificationGeneratorData != null)
            {
                _unlockResourceName = _notificationGeneratorData.unlockResources[0].currency;
            }
        }

        private void OnEnable()
        {
            toggle.onValueChanged.AddListener(ValueChangedHandler);
            GameWallet.EventCurrencyChanged += CurrencyChangedHandler;
        }

        private void OnDisable()
        {
            toggle.onValueChanged.RemoveListener(ValueChangedHandler);
            GameWallet.EventCurrencyChanged -= CurrencyChangedHandler;
        }

        public void Select(bool value, bool sendNotify)
        {
            toggle.SetIsOnWithoutNotify(value);
            if (sendNotify && value)
            {
                EventSelect?.Invoke(industryData);
            }

            toggle.interactable = !value;
            if (!_gameNotificationUi)
            {
                return;
            }
            _gameNotificationUi.SetActive(!value);

            if (value)
            {
                if (_notificationGeneratorData != null && _notificationGeneratorData.generateResourceName == industryData.industryCurrency)
                {
                    _gameNotificationUi.Hide();
                }
            }
            else
            {
                _gameNotificationUi.UpdateState();
                if (_wasActive && !_gameNotificationUi.notificator.gameObject.activeSelf)
                {
                    Destroy(_gameNotificationUi.gameObject);
                    _gameNotificationUi = null;
                    return;
                }

                if (!_wasActive && _gameNotificationUi.notificator.gameObject.activeSelf)
                {
                    _wasActive = true;
                }
            }

        }

        private void ValueChangedHandler(bool value)
        {
            if (value)
            {
                EventSelect?.Invoke(industryData);
            }
        }

        private void CurrencyChangedHandler(CurrencyNameEnum currencyName)
        {
            if (!_gameNotificationUi || _unlockResourceName != currencyName)
            {
                return;
            }

            if (_gameNotificationUi.notificator.activeSelf)
            {
                return;
            }

            _gameNotificationUi.UpdateState();
        }

        private GeneratorData GetNotificationGeneratorData()
        {
            if (_gameNotificationUi == null)
            {
                return null;
            }

            if (_gameNotificationUi.activateConditions.Length > 0 && _gameNotificationUi.activateConditions[0] is NotificationConditionIndustry)
            {
                return ((NotificationConditionIndustry)_gameNotificationUi.activateConditions[0]).generatorData;
            }

            return null;
        }
    }
}