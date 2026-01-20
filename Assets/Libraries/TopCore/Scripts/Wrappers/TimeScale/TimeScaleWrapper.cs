using UnityEngine;

namespace TopCore
{
	/// <summary>
	/// Time scale
	/// </summary>
	public static class TimeScaleWrapper 
	{
		private static float _defaultScale = 1f;
		public static bool isPaused {get; private set;}
		public static float defaultScale => _defaultScale;

		public static void StopTime()
		{
			Time.timeScale = 0f;
			isPaused = true;
		}

		public static void ResumeTime()
		{
			Time.timeScale = _defaultScale;
			isPaused = false;
		}

		public static void SetDefaultScale(float value, bool apply = false)
		{
			_defaultScale = Mathf.Clamp(value, 0.01f, float.MaxValue);

			if (apply)
			{
                Debug.Log($"SetDefaultScale: value = {_defaultScale}");
				SetTimeScale(_defaultScale);
			}
		}

		public static void SetTimeScale(float value)
		{
			Debug.Log($"SetTimeScale: value = {value}");
			Time.timeScale = Mathf.Clamp(value, 0f, float.MaxValue);
			isPaused = Time.timeScale < 0.01f;
		}

		public static void ResetDefault()
		{
			_defaultScale = 1f;
			Time.timeScale = 1f;
		}
	}
}