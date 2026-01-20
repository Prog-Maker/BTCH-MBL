namespace TopCore
{
	using UnityEngine;
	using UnityEditor;
	
	[CustomEditor(typeof(StatsSettings))]
	public class StatsSettingsEditor : Editor
	{
	#region Private Variables

		private StatsSettings _self;
		private bool _enableFacebook;
		private bool _enableAmplitude;
		private bool _enableFirebase;
		private bool _enableGameAnalytics;
		private bool _enableAppMetrica;
		private bool _enableTinySauce;

	#endregion
	
	#region Unity Calls
	
		private void OnEnable()
		{
			_self = (StatsSettings) target;
			_enableFacebook = DefineHelper.IsExists("FACEBOOK");
			_enableAmplitude = DefineHelper.IsExists("AMPLITUDE");
			_enableFirebase = DefineHelper.IsExists("FIREBASE");
			_enableGameAnalytics = DefineHelper.IsExists("GAMEANALYTICS");
			_enableAppMetrica = DefineHelper.IsExists("APPMETRICA");
			_enableTinySauce = DefineHelper.IsExists("TINYSAUCE");
		}
	
		public override void OnInspectorGUI()
		{
			// base.OnInspectorGUI();

			EditorGUI.indentLevel++;
			EditorGUILayout.Space();
			
			GUILayout.BeginHorizontal();
			
			GUILayout.Label("Stats Wrapper Settings", EditorStyles.largeLabel);
			
			// if (GUILayout.Button("Help", GUILayout.MaxWidth(60)))
			// {
				// todo:
			// 	Application.OpenURL("https://gitlab.com/game-delta/wikiguidelines/-/wikis/");
			// }
			
			GUILayout.EndHorizontal();
			
			GUILayout.BeginHorizontal();
			GUILayout.Label("Settings for Stats Wrapper of Dats.Games.", EditorStyles.miniLabel);
			GUILayout.EndHorizontal();
			EditorGUILayout.Space();
			EditorGUI.indentLevel--;

			EditorGUI.BeginChangeCheck();

			AmplitudeSettings("Amplitude", ref _enableAmplitude, "AMPLITUDE");
			BasicSetting("Game Analytics", ref _enableGameAnalytics, "GAMEANALYTICS");
			BasicSetting("Facebook", ref _enableFacebook, "FACEBOOK");
#if TINYSAUCE && FACEBOOK
			EditorGUILayout.HelpBox("TinySauce SDK is enabled! If you want to use TinySauce, so yo should disable the Facebook, because TinySauce also intializes and use the Facebook SDK.", MessageType.Warning);
#endif
			BasicSetting("Firebase", ref _enableFirebase, "FIREBASE");
			BasicSetting("App Metrica", ref _enableAppMetrica, "APPMETRICA");
			BasicSetting("Tiny Sauce", ref _enableTinySauce, "TINYSAUCE");

			if (EditorGUI.EndChangeCheck())
			{
				EditorUtility.SetDirty(target);
			}
		}
	
	#endregion

	#region Private Methods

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

				if (aSetting)
				{
					EditorGUILayout.LabelField("Please use standart setup window for this SDK.", EditorStyles.miniLabel);
				}
			}
			EditorGUILayout.EndVertical();
		}

		private void AmplitudeSettings(string aTitle, ref bool aSetting, string aSymbol)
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

				if (aSetting)
				{
					EditorGUI.indentLevel++;
					// _self.projectId = EditorGUILayout.TextField("Project ID", _self.projectId);
					_self.apiKey = EditorGUILayout.TextField("Api Key", _self.apiKey);
					_self.debugMode = EditorGUILayout.Toggle("Debug Mode", _self.debugMode);
					// _self.secretKey = EditorGUILayout.TextField("Secret Key", _self.secretKey);
					EditorGUI.indentLevel--;
				}
			}
			EditorGUILayout.EndVertical();
		}

	#endregion
	}
}