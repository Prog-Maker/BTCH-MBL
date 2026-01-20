namespace TopCore
{
	using UnityEngine;
	using UnityEditor;

	[CustomEditor(typeof(AdWrapper))]
	public class AdWrapperEditor : Editor
	{
	#region Private Variables

		private AdWrapper _self;

	#endregion

	#region Unity Calls

		private void OnEnable()
		{
			_self = (AdWrapper) target;
		}

		public override void OnInspectorGUI()
		{
			// base.OnInspectorGUI();

			EditorGUI.indentLevel++;
			EditorGUILayout.Space();
			
			GUILayout.BeginHorizontal();
			{
				GUILayout.Label("Ad Wrapper", EditorStyles.largeLabel);
				
				if (GUILayout.Button("Help", GUILayout.MaxWidth(60)))
				{
					Application.OpenURL("https://app.clickup.com/4587698/v/dc/4c05j-1401/4c05j-1268");
				}
			}
			GUILayout.EndHorizontal();
			
			GUILayout.BeginVertical();
			{
				GUILayout.Label("Wrapper for Applovin Max SDK.", EditorStyles.miniLabel);
				GUILayout.Label($"Ver.{AdWrapper.version}", EditorStyles.miniLabel);
			}
			GUILayout.EndVertical();
			EditorGUI.indentLevel--;

			EditorGUILayout.Space();

			if (GUILayout.Button("Settings", GUILayout.Height(40.0f)))
			{
				Selection.activeObject = AdWrapper.settings;
			}
		}

	#endregion
	}
}
