namespace TopCore.InApp
{
	using UnityEngine;
	using UnityEditor;

	[CustomEditor(typeof(IAPWrapper))]
	public class IAPWrapperEditor : Editor
	{
	#region Private Variables

		private IAPWrapper _self;

	#endregion

	#region Unity Calls

		private void OnEnable()
		{
			_self = (IAPWrapper) target;
		}

		public override void OnInspectorGUI()
		{
			// base.OnInspectorGUI();

			EditorGUI.indentLevel++;
			EditorGUILayout.Space();
			
			GUILayout.BeginHorizontal();
			{
				GUILayout.Label("IAP Wrapper", EditorStyles.largeLabel);
				
				if (GUILayout.Button("Help", GUILayout.MaxWidth(60)))
				{
					Application.OpenURL("https://app.clickup.com/4512710/v/dc/49py6-261/49py6-161");
				}
			}
			GUILayout.EndHorizontal();
			
			GUILayout.BeginVertical();
			{
				GUILayout.Label("Wrapper for Unity IAP.", EditorStyles.miniLabel);
				GUILayout.Label($"Ver.{IAPWrapper.version}", EditorStyles.miniLabel);
			}
			GUILayout.EndVertical();
			EditorGUI.indentLevel--;

			EditorGUILayout.Space();

			if (GUILayout.Button("Settings", GUILayout.Height(40.0f)))
			{
				Selection.activeObject = IAPWrapper.settings;
			}
		}

	#endregion
	}
}
