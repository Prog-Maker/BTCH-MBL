using System;
using System.Collections;
using TMPro;
using TopCore.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TopCoreUI
{
	 public class UIButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public event Action EventPressed;
        public event Action EventClick;
        public event Action<bool> EventLocked;

		[Header("Optional")]
		public TMP_Text caption;
		public Image sprRewardIcon;
		public DotPreloader preloader;


        private bool _isLocked;

		public bool IsLoading
		{
			set
			{
				if (preloader != null)
				{
					if (value)
					{
						preloader.Show();
					}
					else
					{
						preloader.Hide();
					}
				}

				if (sprRewardIcon != null)
				{
					sprRewardIcon.gameObject.SetActive(!value);
				}
			}
		}

		public string Caption
		{
			get
			{
				return caption == null ? string.Empty : caption.text;
			}

			set
			{
				if (caption != null)
				{
					caption.text = value;
				}
			}
		}

        public bool IsLocked
        {
            get => _isLocked;

            set
            {
                _isLocked = value;
                EventLocked?.Invoke(_isLocked);
            }
        }

		public bool Active
		{
			get => _active;
			set
			{
				_active = value;
				gameObject.SetActive(value);
			}
		}

        private bool _pressed;
        private bool _pressedFired;
        private Button _button;
		private bool _active = true;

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

            if(!_isLocked)
            {
                EventPressed?.Invoke();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_pressed)
            {
                return;
            }

            _pressed = false;

            if (!_isLocked)
            {
                EventClick?.Invoke();
            }
        }

        public void Stop()
        {
            _pressed = false;
        }
    }
}