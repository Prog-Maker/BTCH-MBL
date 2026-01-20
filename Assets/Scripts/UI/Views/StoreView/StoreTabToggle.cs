using System;
using Anthill.Inject;
using TMPro;
using TopCore.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class StoreTabToggle : MonoBehaviour
    {
        public event Action<string> EventClick;

        public Toggle toggle;
        public TMP_Text titleText;
        public Color activeColor = Color.white;
        public Color inactiveColor = Color.white;
        public string soundName = "switch_1";

        private string _tabId;
        [Inject] private SoundManager _soundManager;

        private void Awake()
        {
            this.InjectMono();
        }

        private void OnEnable()
        {
            toggle.onValueChanged.AddListener(ValueChangedHandler);
        }

        private void OnDisable()
        {
            toggle.onValueChanged.RemoveListener(ValueChangedHandler);
        }

        public void Init(string tabId, string title)
        {
            _tabId = tabId;
            titleText.text = title;
        }

        public void SetActive(bool value)
        {
            titleText.color = value ? activeColor : inactiveColor;
            toggle.isOn = value;
        }

        private void ValueChangedHandler(bool value)
        {
            titleText.color = value ? activeColor : inactiveColor;
            if (!value)
            {
                return;
            }

            _soundManager.PlayAudioClip(soundName);
            EventClick?.Invoke(_tabId);
        }
    }
}