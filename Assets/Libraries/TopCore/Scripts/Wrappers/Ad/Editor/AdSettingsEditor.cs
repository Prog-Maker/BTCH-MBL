namespace TopCore
{
	using UnityEngine;
	using UnityEditor;
	
	[CustomEditor(typeof(AdSettings))]
	public class AdSettingsEditor : Editor
	{
		private AdSettings _self;
		private bool _isActivated = false;
	
	#region Unity Calls
	
		private void OnEnable()
		{
			_self = (AdSettings) target;
			_isActivated = DefineHelper.IsExists("AD_WRAPPER");
		}
	
		public override void OnInspectorGUI()
		{
			EditorGUI.BeginChangeCheck();

			EditorGUI.indentLevel++;
			EditorGUILayout.Space();
			
			GUILayout.BeginHorizontal();
			
			GUILayout.Label("Ad Wrapper Settings", EditorStyles.largeLabel);
			
			// if (GUILayout.Button("Help", GUILayout.MaxWidth(60)))
			// {
				// todo:
			// 	Application.OpenURL("https://gitlab.com/game-delta/wikiguidelines/-/wikis/");
			// }
			
			GUILayout.EndHorizontal();
			
			GUILayout.BeginHorizontal();
			GUILayout.Label("Settings for AdWrapper", EditorStyles.miniLabel);
			GUILayout.EndHorizontal();
			EditorGUI.indentLevel--;

			EditorGUILayout.Space();

			if (!_isActivated)
			{
				EditorGUILayout.HelpBox("AdWrapper is not active!", MessageType.Warning);
			}
			
			BasicSetting("Enable", ref _isActivated, "AD_WRAPPER");
			EditorGUILayout.Space(10.0f);

			EditorGUI.indentLevel++;
			_self.trackStats = EditorGUILayout.Toggle("Track Stats", _self.trackStats);
			if (_self.trackStats)
			{
				EditorGUILayout.HelpBox("When Track Stats is enabled, AdsWrapper will send default stats to the StatsWrapper.", MessageType.Info);
			}
			EditorGUI.indentLevel--;

			EditorGUILayout.BeginVertical();
			{
				EditorGUILayout.LabelField("iOS Unit ID's", EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				_self.ios.rewarded = EditorGUILayout.TextField("Rewarded", _self.ios.rewarded);
				_self.ios.interstitial = EditorGUILayout.TextField("Interstitial", _self.ios.interstitial);
				_self.ios.banner = EditorGUILayout.TextField("Banner", _self.ios.banner);
				EditorGUI.indentLevel--;
				GUILayout.Space(10.0f);

				EditorGUILayout.LabelField("Android Unit ID's", EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				_self.android.rewarded = EditorGUILayout.TextField("Rewarded", _self.android.rewarded);
				_self.android.interstitial = EditorGUILayout.TextField("Interstitial", _self.android.interstitial);
				_self.android.banner = EditorGUILayout.TextField("Banner", _self.android.banner);
				EditorGUI.indentLevel--;
				GUILayout.Space(10.0f);
			}
			EditorGUILayout.EndVertical();

			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			_self.isUseDelayBetweenInterstitials = EditorGUILayout.BeginToggleGroup(
				"Enable delay between interstitials",
				_self.isUseDelayBetweenInterstitials
			);
			EditorGUILayout.EndToggleGroup();

			if (_self.isUseDelayBetweenInterstitials)
			{
				_self.delayBetweenInterstitials = EditorGUILayout.FloatField(
					"Interval (sec)", 
					_self.delayBetweenInterstitials
				);
			}
			
			EditorGUILayout.EndVertical();

			if (EditorGUI.EndChangeCheck())
			{
				EditorUtility.SetDirty(target);
			}
		}

		private void BasicSetting(string aTitle, ref bool aSetting, string aSymbol)
		{
			var c = GUI.color;

			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			{
				EditorGUILayout.BeginHorizontal();
				EditorGUILayout.LabelField(aTitle, EditorStyles.largeLabel);
				GUI.color = (aSetting) ? new Color(0.7f, 1f, 0.0f, 1f) : Color.white;
				if (GUILayout.Button("ON", EditorStyles.miniButtonLeft, GUILayout.MaxWidth(50.0f)))
				{
					if (!aSetting)
					{
						aSetting = true;
						DefineHelper.SetEnabled(aSymbol, aSetting, true);
					}
				}
				GUI.color = c;

				GUI.color = (!aSetting) ? new Color(1f, 0.7f, 0.0f, 1f) : Color.white;
				if (GUILayout.Button("OFF", EditorStyles.miniButtonRight, GUILayout.MaxWidth(50.0f)))
				{
					if (aSetting)
					{
						aSetting = false;
						DefineHelper.SetEnabled(aSymbol, aSetting, true);
					}
				}
				GUI.color = c;
				EditorGUILayout.EndHorizontal();
			}
			EditorGUILayout.EndVertical();
		}
	
	#endregion
	}
}