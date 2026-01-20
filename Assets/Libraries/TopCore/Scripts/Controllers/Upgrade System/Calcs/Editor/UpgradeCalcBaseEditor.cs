using UnityEditor;

namespace TopCore
{
    [CustomEditor(typeof(UpgradeCalcBase), true)]
    [CanEditMultipleObjects]
    public class UpgradeCalcBaseEditor : Editor
    {
        private UpgradeCalcBase _self;

        private void OnEnable()
        {
            _self = (UpgradeCalcBase)target;
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.Space(10.0f);
            EditorGUILayout.HelpBox(_self.hintText, MessageType.Info);
            EditorGUILayout.Space(10.0f);
            DrawDefaultInspector();
        }
    }
}