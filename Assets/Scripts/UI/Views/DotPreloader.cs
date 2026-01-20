using UnityEngine;
using UnityEngine.UI;

public class DotPreloader : MonoBehaviour 
{
	public GameObject dot;
	public float radius;
	public int count;
	public float animationSpeed = 5f;
	public float fadeSpeed = 8f;
	[Range(0f, 1f)]
	public float minimalAlpha = 0f;

	[HideInInspector] public Image[] images;

	private float _timer;
	private int _dotIndex;
	private bool _isInitialized;

	private void Awake()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (_isInitialized)
		{
			return;
		}

		_isInitialized = true;

		var angleStep = 360f/count;
		images = new Image[count];

		for (int i = 0; i < count; i++)
		{
			var angle = 90 + angleStep * i;

			if (angle > 360f)
			{
				angle -= 360f;
			}
			var dx = Mathf.Cos(angle * Mathf.Deg2Rad) * -radius;
			var dy = Mathf.Sin(angle * Mathf.Deg2Rad) * radius;

			if (i == 0)
			{
				var img = dot.GetComponent<Image>();
				img.rectTransform.localPosition = new Vector3(dx, dy, 0f);
				img.rectTransform.localEulerAngles = new Vector3(0f, 0f, -(angle - 90));
				img.SetAlpha(0f);

				images[i] = img;
			}
			else
			{
				var temp = Instantiate(dot, dot.transform.parent);

				var img = temp.GetComponent<Image>();
				img.rectTransform.localPosition = new Vector3(dx, dy, 0f);
				img.rectTransform.localEulerAngles = new Vector3(0f, 0f, -(angle - 90));
				img.SetAlpha(0f);

				images[i] = img;
			}
		}
	}

	private void Update()
	{
		if (!_isInitialized)
		{
			return;
		}

		_timer += Time.unscaledDeltaTime * animationSpeed;

		for (int i = 0; i < images.Length; i++)
		{
			if (i == _dotIndex)
			{
				images[i].SetAlpha(1f);
				continue;
			}

			images[i].SetAlpha(Mathf.Lerp(images[i].color.a, minimalAlpha, Time.unscaledDeltaTime * fadeSpeed));
		}

		if (_timer < 1f)
		{
			return;
		}

		_timer = 0f;

		_dotIndex++;

		if (_dotIndex >= images.Length)
		{
			_dotIndex = 0;
		}
	}

	public void Show()
	{
		Initialize();

		for (int i = 0; i < images.Length; i++)
		{
			images[i].SetAlpha(0f);
		}

		_timer = 0f;
		_dotIndex = 0;

		gameObject.SetActive(true);
	}

	public void Hide()
	{
		gameObject.SetActive(false);
	}
}