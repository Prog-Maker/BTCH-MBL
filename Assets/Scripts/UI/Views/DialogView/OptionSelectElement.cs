using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace StandaloneHumster
{
    public class OptionSelectElement : MonoBehaviour, IPointerDownHandler
    {
        public event Action<int> EventClick;
        public TMP_Text optionText;
        public GameObject selectIcon;
        public int index { get; private set; }

        private bool _isSelected;

        public void Init(int optionIndex, string text, bool isSelected)
        {
            index = optionIndex;
            optionText.text = text;
            SetSelected(isSelected);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_isSelected)
            {
                return;
            }
            EventClick?.Invoke(index);
        }

        public void SetSelected(bool value)
        {
            _isSelected = value;
            selectIcon.SetActive(value);
        }
    }
}