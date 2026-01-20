namespace TopCore
{
	using UnityEngine;
	using UnityEditor;

	[CustomEditor(typeof(StatsWrapper))]
	public class StatsWrapperEditor : Editor
	{
	#region Private Variables

		private StatsWrapper _self;

	#endregion

	#region Unity Calls

		private void OnEnable()
		{
			_self = (StatsWrapper) target;
		}

		public override void OnInspectorGUI()
		{
			// base.OnInspectorGUI();

			EditorGUI.indentLevel++;
			EditorGUILayout.Space();
			
			GUILayout.BeginHorizontal();
			{
				GUILayout.Label("Stats Wrapper", EditorStyles.largeLabel);
				
				// if (GUILayout.Button("Help", GUILayout.MaxWidth(60)))
				// {
				// 	Application.OpenURL("https://app.clickup.com/4587698/v/dc/4c05j-1401/4c05j-1268");
				// }
			}
			GUILayout.EndHorizontal();
			
			GUILayout.Label("Wrapper for various analytics.", EditorStyles.miniLabel);
			GUILayout.Label($"Ver.{StatsWrapper.version}", EditorStyles.miniLabel);
			EditorGUI.indentLevel--;

			EditorGUILayout.Space();

			if (GUILayout.Button("Settings", GUILayout.Height(40.0f)))
			{
				Selection.activeObject = StatsWrapper.settings;
			}
		}

	#endregion
	}
}