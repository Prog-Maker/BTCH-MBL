using System;
using DG.Tweening;
using TopCoreUI;
using UnityEngine;

namespace TopCore.UI
{
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(UIButton))]
	public class ButtonBar : MonoBehaviour 
	{
		public event Action EventClick;

		public  TweenSettings tweenSettings;

		protected RectTransform _rectTransform;
		protected UIButton _btn;

		private bool _isInitialize;
		private int _visibleState = -1;
		private bool _hasHanlers;

		private Tween _scaleTween;

		private static int s_Visible = 1;
		private static int s_Hidden = 0;

		

		public bool Active
		{
			set
			{
				Init();
				var state = value ? s_Visible : s_Hidden;

				if (state == _visibleState)
				{
					return;
				}

				_visibleState = state;
				gameObject.SetActive(value);
			}
			get => _visibleState == s_Visible;
		}

		public Vector3 LocalPosition
		{
			set
			{
				Init();
				_rectTransform.anchoredPosition = value;
			}
			get
			{
				Init();
				return _rectTransform.anchoredPosition;
			}
		}

		private void Awake()
		{
			Init();
		}

		public virtual void Show()
		{
			AddHandlers();
			Active = true;

			_scaleTween?.Kill();
			_rectTransform.localScale = Vector3.zero;
			_scaleTween = _rectTransform.DoScale(Vector3.one, tweenSettings);
			_scaleTween.SetUpdate(true); 
		}

		public virtual void Hide()
		{
			RemoveHandlers();

			_scaleTween?.Kill();
			_scaleTween = _rectTransform.DoScale(Vector3.zero, tweenSettings);
			_scaleTween.SetUpdate(true); 
			_scaleTween.onComplete = () => 
			{
				Active = false;
			};
		}

		public virtual void OnInit()
		{

		}

		public virtual void OnClick()
		{

		}

		protected void AddHandlers()
		{
			if (_hasHanlers)
			{
				return;
			}

			Init();

			_btn.EventClick += OnClickHandler;

			_hasHanlers = true;
		}

		protected void RemoveHandlers()
		{
			if(!_hasHanlers)
			{
				return;
			}

			Init();

			_btn.EventClick -= OnClickHandler;

			_hasHanlers = false;
		}

		private void Init()
		{
			if (_isInitialize)
			{
				return;
			}

			_rectTransform = GetComponent<RectTransform>();
			_btn = GetComponent<UIButton>();

			OnInit();

			_isInitialize = true;
		}

		private void OnClickHandler()
		{
			EventClick?.Invoke();
			OnClick();
		}
	}
}