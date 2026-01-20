using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class ButtonEvents : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public event Action EventPressed;
        public event Action EventClick;

        public float startDelay = 1f;

        [Range(0.1f, 10.0f)]
        public float seconds = 0.25f;

        private bool _pressed;
        private bool _pressedFired;
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_button.interactable)
            {
                return;
            }

            _pressedFired = false;
            _pressed = true;
            StartCoroutine(TrackTimePressed());
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_pressed)
            {
                return;
            }

            _pressed = false;
            StopAllCoroutines();
            if (!_pressedFired)
            {
                EventClick?.Invoke();
            }
        }

        public void Stop()
        {
            _pressed = false;
        }

        private IEnumerator TrackTimePressed()
        {
            float time = -startDelay;
            while (_pressed)
            {
                time += Time.deltaTime;
                if (time < seconds)
                {
                    yield return null;
                    continue;
                }

                _pressedFired = true;
                EventPressed?.Invoke();
                time = 0;
            }
        }
    }
}