namespace TopCore
{
	using UnityEngine;

	public class StatsSettings : ScriptableObject
	{
		// [HideInInspector]
		// public string projectId = string.Empty;

		[HideInInspector]
		public string apiKey = string.Empty;

		[HideInInspector]
		public bool debugMode = false;

		// [HideInInspector]
		// public string secretKey = string.Empty;
	}
}