using System;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class ConnectionLostView : MonoBehaviour
    {
        public event Action EventRetry;

        public SlidePanelElement slidePanelElement;
        public Button retryButton;

        private Action _onRetry;

        private void Awake()
        {
            Hide(true);
        }

        private void OnEnable()
        {
            retryButton.onClick.AddListener(RetryHandle);
        }

        private void OnDisable()
        {
            retryButton.onClick.RemoveListener(RetryHandle);
        }

        private void RetryHandle()
        {
            Hide(false);
            EventRetry?.Invoke();
            _onRetry?.Invoke();
            _onRetry = null;
        }

        public ConnectionLostView SetOnRetry(Action callback)
        {
            _onRetry = callback;
            return this;
        }

        public void Show()
        {
            gameObject.SetActive(true);
            slidePanelElement.Show(false);
        }

        public void Hide(bool instant)
        {
            gameObject.SetActive(false);
            slidePanelElement.Hide(instant);
        }
    }
}