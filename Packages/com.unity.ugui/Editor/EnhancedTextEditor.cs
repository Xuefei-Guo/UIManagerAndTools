using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace UnityEditor.UI
{
    [CustomEditor(typeof(EnhancedText))]
    public class EnhancedTextEditor : UnityEditor.UI.TextEditor
    {
        SerializedProperty autoFontSizeProp;
        SerializedProperty fontSizeOptionsProp;
        SerializedProperty ellipsisEnabledProp;

        protected override void OnEnable()
        {
            base.OnEnable();
            autoFontSizeProp = serializedObject.FindProperty("m_AutoFontSize");
            fontSizeOptionsProp = serializedObject.FindProperty("m_FontSizeOptions");
            ellipsisEnabledProp = serializedObject.FindProperty("m_EllipsisEnabled");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Auto Font Size Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(autoFontSizeProp, new GUIContent("Auto Font Size"));
            EditorGUILayout.PropertyField(fontSizeOptionsProp, new GUIContent("Font Size Options"), true);
            EditorGUILayout.PropertyField(ellipsisEnabledProp, new GUIContent("Ellipsis Enabled"));
            serializedObject.ApplyModifiedProperties();
        }
    }
}
