#define USE_EDITOR


#if USE_EDITOR
namespace TopCore.InApp
{
	using UnityEngine;
	using UnityEditor;
	
	[CustomEditor(typeof(IAPSettings))]
	public class IAPSettingsEditor : Editor
	{
		private IAPSettings _self;
		private bool _isActivated;
	
	#region Unity Calls
	
		private void OnEnable()
		{
			_self = (IAPSettings) target;
			_isActivated = DefineHelper.IsExists("IAP_WRAPPER");
		}
	
		public override void OnInspectorGUI()
		{
			EditorGUI.BeginChangeCheck();

			EditorGUI.indentLevel++;
			EditorGUILayout.Space();
			
			GUILayout.BeginHorizontal();
			
			GUILayout.Label("IAP Wrapper Settings", EditorStyles.largeLabel);
			
			// if (GUILayout.Button("Help", GUILayout.MaxWidth(60)))
			// {
				// todo:
			// 	Application.OpenURL("https://gitlab.com/game-delta/wikiguidelines/-/wikis/");
			// }
			
			GUILayout.EndHorizontal();
			
			GUILayout.BeginHorizontal();
			GUILayout.Label("Settings for IAPWrapper of Topchan.Games.", EditorStyles.miniLabel);
			GUILayout.EndHorizontal();
			EditorGUI.indentLevel--;

            EditorGUILayout.Space();

            if (!_isActivated)
            {
                EditorGUILayout.HelpBox("IAPWrapper is not active!", MessageType.Warning);
            }
			
            BasicSetting("Enable", ref _isActivated, "IAP_WRAPPER");
            EditorGUILayout.Space(10.0f);
            EditorGUI.indentLevel++;

            EditorGUILayout.PropertyField
            (
                serializedObject.FindProperty(nameof(_self.storeProducts)),
                new GUIContent("Products")
            );
           
			if (EditorGUI.EndChangeCheck())
			{
                EditorUtility.SetDirty(target);
                serializedObject.ApplyModifiedProperties();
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
#endif