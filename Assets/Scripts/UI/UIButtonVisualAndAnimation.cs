
using TopCore;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace TopCoreUI
{
	[RequireComponent(typeof(UIButton))]
	 public class UIButtonVisualAndAnimation : MonoBehaviour
    {
		public bool animateOnClick;
		public TweenSettings scaleTweenSetting;

		[Header("Lock visual")]
		public bool changeBackgroundOnLockStateChange;
		public Image targetBackground;
		public Sprite activeBackground;
		public Sprite inactiveBacground;

		private Tween _scaleTween;
		private RectTransform _rectTransfrom;
		private Vector3 _defaultScale;

		private void Awake()
		{
			var btn = GetComponent<UIButton>();
			btn.EventClick += OnClick;
			btn.EventLocked += OnLock;
			btn.EventPressed += OnPress;

			_rectTransfrom = GetComponent<RectTransform>();
			_defaultScale = _rectTransfrom.localScale;
		}

		private void OnPress()
		{
			if (!animateOnClick)
			{
				return;
			}

			_scaleTween?.Kill();
			_rectTransfrom.localScale = _defaultScale;
			_scaleTween = _rectTransfrom.DoScale(scaleTweenSetting.value, scaleTweenSetting);
			_scaleTween.SetUpdate(true);
		}

		private void OnClick()
		{
			if (!animateOnClick)
			{
				return;
			}

			_scaleTween?.Kill();
			_scaleTween = _rectTransfrom.DoScale(_defaultScale, scaleTweenSetting);
			_scaleTween.SetUpdate(true);
			_scaleTween.onComplete = () =>
			{
				_rectTransfrom.localScale = _defaultScale;
			};
		}

		private void OnLock(bool isLocked)
		{
			if (!changeBackgroundOnLockStateChange)
			{
				return;
			}

			targetBackground.sprite = isLocked ? inactiveBacground : activeBackground;
		}
	}
}