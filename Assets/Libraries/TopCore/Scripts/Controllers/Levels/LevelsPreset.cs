namespace TopCore
{
	using System;
	using UnityEngine;

	[CreateAssetMenu(fileName = "LevelsPreset", menuName = "GameCore/Levels Preset", order = 0)]
	public class LevelsPreset : ScriptableObject
	{
		public LevelItem[] levels = new LevelItem[0];

		[Serializable]
		public struct LevelItem
		{
			public string sceneName;
			public bool isAllowForRandomSelection;
		}
	}
}