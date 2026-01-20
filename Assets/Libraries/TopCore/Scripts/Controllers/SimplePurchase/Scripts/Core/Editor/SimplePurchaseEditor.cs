using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace TopCore.IAP
{

	[CustomEditor(typeof(SimplePurchase))]
	public class SimplePurchaseEditor : Editor 
	{
		private bool _isUnityIAP;
		private bool _isRustoreIAP;
		private bool _isXSollaIAP;


		private void OnEnable()
		{
			_isRustoreIAP = IsExists(StoreDefines.Get(AdapterKind.Rustore));
			_isUnityIAP = IsExists(StoreDefines.Get(AdapterKind.UnityIAP));
			_isXSollaIAP = IsExists(StoreDefines.Get(AdapterKind.XSolla));
		}

		public override void OnInspectorGUI() 
		{
			base.OnInspectorGUI();

			var simplePurchase = target as SimplePurchase;

			GUILayout.Label("");
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			GUILayout.Label("Adapters");
			BasicSetting("Rustore", _isRustoreIAP, out _isRustoreIAP, StoreDefines.Get(AdapterKind.Rustore));
			BasicSetting("UnityIAP", _isUnityIAP, out _isUnityIAP, StoreDefines.Get(AdapterKind.UnityIAP));
			BasicSetting("XSolla", _isXSollaIAP,  out _isXSollaIAP, StoreDefines.Get(AdapterKind.XSolla));
			EditorGUILayout.EndVertical();
		}

		private void BasicSetting(string aTitle, bool isActive, out bool flag,  string aSymbol)
		{
			var c = GUI.color;

			var simplePurchase = target as SimplePurchase;

			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			{
				EditorGUILayout.BeginHorizontal();
				EditorGUILayout.LabelField(aTitle, EditorStyles.largeLabel);
				GUI.color = isActive ? new Color(0.7f, 1f, 0.0f, 1f) : Color.white;
				if (GUILayout.Button("ON", EditorStyles.miniButtonLeft, GUILayout.MaxWidth(50.0f)))
				{
					if (!isActive)
					{
						isActive = true;
						SetEnabled(aSymbol, true);
					}
				}
				GUI.color = c;

				GUI.color = (!isActive) ? new Color(1f, 0.7f, 0.0f, 1f) : Color.white;
				if (GUILayout.Button("OFF", EditorStyles.miniButtonRight, GUILayout.MaxWidth(50.0f)))
				{
					if (isActive)
					{
						isActive = false;
						SetEnabled(string.Empty, true);
					}
				}

				GUI.color = c;
				EditorGUILayout.EndHorizontal();

				flag = isActive;

				// if (isActive)
				// {
				// 	EditorGUILayout.LabelField("Please use standart setup window for this SDK.", EditorStyles.miniLabel);
				// }
			}
			EditorGUILayout.EndVertical();
		}

		public static BuildTargetGroup[] buildTargetGroups = new BuildTargetGroup[]
		{
			BuildTargetGroup.Standalone,
			BuildTargetGroup.Android,
			BuildTargetGroup.iOS
		};

		public static BuildTargetGroup[] mobileBuildTargetGroups = new BuildTargetGroup[]
		{
			BuildTargetGroup.Android,
			BuildTargetGroup.iOS,
			BuildTargetGroup.WSA 
		};

		public static bool IsExists(string aDefine)
		{
			var defines = GetDefinesList(mobileBuildTargetGroups[0]);
			return defines.Contains(aDefine);
		}
		
		public static void SetEnabled(string aDefineName, bool aMobile)
		{
			var storeDefines = StoreDefines.Defines;

			foreach (var group in aMobile ? mobileBuildTargetGroups : buildTargetGroups)
			{
				var defines = GetDefinesList(group);

				for (int i = 0; i < storeDefines.Length; i++)
				{
					var aEnable = storeDefines[i].Equals(aDefineName);

					if (aEnable)
					{
						if (defines.Contains(storeDefines[i]))
						{
							continue;
						}
						defines.Add(storeDefines[i]);
					}
					else
					{
						if (!defines.Contains(storeDefines[i]))
						{
							continue;
						}
						while (defines.Contains(storeDefines[i]))
						{
							defines.Remove(storeDefines[i]);
						}
					}
				}

				string definesString = string.Join(";", defines.ToArray());
				PlayerSettings.SetScriptingDefineSymbolsForGroup(group, definesString);
			}
		}

		public static List<string> GetDefinesList(BuildTargetGroup group)
		{
			return new List<string>(PlayerSettings.GetScriptingDefineSymbolsForGroup(group).Split(';'));
		}
	}
}