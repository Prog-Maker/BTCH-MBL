using UnityEngine.UI;

namespace TopCore.UI
{
	using UnityEngine;
	using DG.Tweening;
	
	public class PreloaderView : UIView
	{
	#region Public Variables

		[Tooltip("Prefab of the dot for spawning.")]
		public GameObject dotPrefab;

		[Tooltip("Radius of the dot's spawning.")]
		public float radius = 100;

		[Tooltip("Count of the dots.")]
		public int count = 8;

		public float fadeTime = 0.25f;
		public float fadeSpeed = 0.25f;

	#endregion

	#region Private Variables

		private struct LoaderItem
		{
			public Image sprite;
			public float time;
		}

		private LoaderItem[] _items;
		private int _nextIndex;
		private float _interval;
		private bool _isInit;

		//private Tween _tweenAlpha;
		
	#endregion

	#region Unity Calls
	
		private void Start()
		{
			Initialize();
		}


        private void OnEnable()
        {
            Initialize();
        }
        private void Update()
		{
			for (int i = 0, n = _items.Length; i < n; i++)
			{
				_items[i].sprite.color = _items[i].sprite.color.GetChangedAlpha(_items[i].time / fadeTime + 0.1f);
				_items[i].time -= fadeSpeed * Time.unscaledDeltaTime;
				if (_items[i].time <= 0.0f)
				{
					_items[i].time = 0.0f;
				}
			}

			_interval -= Time.unscaledDeltaTime;
            if (!(_interval < 0.0f))
            {
                return;
            }

            _interval = fadeTime * 0.5f;
            _nextIndex--;
            _nextIndex = (_nextIndex < 0) ? _items.Length - 1 : _nextIndex;
            _items[_nextIndex].time = fadeTime;
        }
	
	#endregion

	#region Public Methods
		
		public void Show(bool aAnimate = true)
		{
			gameObject.SetActive(true);
            //if (aAnimate)
            //{
            //    _tweenAlpha?.Kill();
            //    _tweenAlpha = Widget.DoAlpha(0.0f, 1.0f, 0.25f)
            //        .SetEase(Ease.OutSine);
            //}
            //else
            //{
            //    Alpha = 1.0f;
            //}
        }
		
		public void Hide(bool aAnimate = true)
		{
			if (aAnimate)
			{
				//_tweenAlpha?.Kill();
				//_tweenAlpha = Widget.DoAlpha(0.0f, 0.25f)
				//	.SetEase(Ease.InSine)
				//	.OnComplete(() => gameObject.SetActive(false));
			}
			else
			{
				gameObject.SetActive(false);
			}
		}

	#endregion

	#region Private Methods
		
		private void Initialize()
		{
			if (_isInit)
            {
                return;
            }

            _isInit = true;

			float step = 360.0f / count;
			float current = 0.0f;
			_nextIndex = 0;
			_interval = fadeTime * 0.5f;

			_items = new LoaderItem[count];
			for (int i = 0; i < count; i++)
			{
				var go = Instantiate(dotPrefab, transform, false);
                go.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, current);
				go.transform.localPosition = new Vector3(
					radius * Mathf.Cos(current * Mathf.Deg2Rad), 
					radius * Mathf.Sin(current * Mathf.Deg2Rad), 
					0.0f
				);

				var sprite = go.GetComponent<Image>();
				sprite.color = sprite.color.GetChangedAlpha(fadeTime / (i + 1));
				_items[i] = new LoaderItem {
					sprite = sprite,
					time = sprite.color.a
				};
				current += step;
			}
		}
		
	#endregion
	}
}