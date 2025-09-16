using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[CustomEditor(typeof(EnhancedText), true)]
public class EnhancedTextEditor : UnityEditor.UI.TextEditor
{
    SerializedProperty autoFontSizeProp;
    SerializedProperty fontSizeOptionsProp;

    protected override void OnEnable()
    {
        base.OnEnable();
        autoFontSizeProp = serializedObject.FindProperty("m_AutoFontSize");
        fontSizeOptionsProp = serializedObject.FindProperty("m_FontSizeOptions");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Auto Font Size Settings", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(autoFontSizeProp, new GUIContent("Auto Font Size"));
        EditorGUILayout.PropertyField(fontSizeOptionsProp, new GUIContent("Font Size Options"), true);
        serializedObject.ApplyModifiedProperties();
    }
}
