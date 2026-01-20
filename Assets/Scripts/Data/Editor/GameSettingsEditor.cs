using TopCore;
using UnityEditor;
using UnityEngine;

namespace StandaloneHumster
{
    [CustomEditor(typeof(GameSettings))]
    public class GameSettingsEditor : Editor
    {
        private const string LOCALIZATION_DEFINE_NAME = "MERGE_BOX_USE_LOCALIZATION";
        private const string LOCALIZATION_HELP_URL = "https://docs.google.com/document/d/1_xH-hbRSZfwGmuxmaiQDLGrboHNns0zNonA2gMSMvbo/edit#bookmark=id.yms6fozbf5w";

        #region Private Variables

        private GameSettings _self;
        private bool _enableLocalization;

        #endregion Private Variables

        #region Unity Calls

        private void OnEnable()
        {
            _self = (GameSettings)target;
            _enableLocalization = DefineHelper.IsExists(LOCALIZATION_DEFINE_NAME);
        }

        public override void OnInspectorGUI()
        {
            // base.OnInspectorGUI();

            EditorGUI.indentLevel++;
            EditorGUILayout.Space();
            GUILayout.BeginHorizontal();
            GUILayout.Label("Localization Settings", EditorStyles.largeLabel);
            if (GUILayout.Button("Help", GUILayout.MaxWidth(60)))
            {
                Application.OpenURL(LOCALIZATION_HELP_URL);
            }
            GUILayout.EndHorizontal();
            EditorGUILayout.Space();
            EditorGUI.indentLevel--;

            EditorGUI.BeginChangeCheck();

            BasicSetting("Enable localization", ref _enableLocalization, LOCALIZATION_DEFINE_NAME);

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(target);
            }
        }

        #endregion Unity Calls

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
                    //EditorGUILayout.LabelField("Please use standart setup window for this SDK.", EditorStyles.miniLabel);
                }
                base.OnInspectorGUI();
            }
            EditorGUILayout.EndVertical();
        }

        #endregion Private Methods
    }
}