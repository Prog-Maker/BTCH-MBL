using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
	public class TimeBoostWidget : ButtonBar 
	{
		public GameObject rvGroup;
		public GameObject timeGroup;

		public TMP_Text lblTime;

		[Header("Animation")]
		public Vector3 fromScale;
		public Vector3 toScale;
		public AnimationCurve scaleCurve;
		public float animationSpeed = 2f;

		[Header("Appereance")]
		public Image buttonImage;
		public GameObject activeIcon;
		public GameObject inactiveIcon;
		public Color inactiveButtonBackgroundColor;

		private bool _isActive;
		private float _timer;

		private void Update()
		{
			if (!_isActive)
			{
				return;
			}

			_timer += Time.unscaledDeltaTime * animationSpeed;

			if (_timer > 1f)
			{
				_timer -= 1f;
			}

			timeGroup.transform.localScale = Vector3.Lerp(fromScale, toScale, scaleCurve.Evaluate(_timer));
		}

		public bool IsLoading
		{
			set
			{
				_btn.IsLoading = value;
			}
		}

		public override void Show()
        {
            base.Show();
			timeGroup.transform.localScale = Vector3.one;
        }

        public override void Hide()
        {
            base.Hide();
        }

        public void SetActive(bool isActive)
		{
			_isActive = isActive;
			timeGroup.transform.localScale = Vector3.one;
			
			activeIcon.SetActive(_isActive);
			inactiveIcon.SetActive(!_isActive);
		}

		public void ShowRVGroup(bool isVisible)
		{
			rvGroup.SetActive(isVisible);
			buttonImage.color = isVisible ? inactiveButtonBackgroundColor : Color.white;
			
			activeIcon.SetActive(_isActive);
			inactiveIcon.SetActive(!_isActive);
		}

		public void ShowTimeGroup(bool isVisible)
		{
			timeGroup.SetActive(isVisible);
		}

		public void SetTime(float time)
		{
			var minutes = Mathf.FloorToInt(time / 60f);
			var seconds = Mathf.FloorToInt(time - (minutes * 60f));

			var minutesString = string.Empty;
			var secondsString = string.Empty;

			if (seconds < 10)
			{
				secondsString = $"0{seconds}";
			}
			else
			{
				secondsString = $"{seconds}";
			}

			if (minutes < 10)
			{
				minutesString = $"0{minutes}";
			}
			else
			{
				minutesString = $"{minutes}";
			}

			lblTime.text = $"{minutesString}:{secondsString}";
		}
	}
}