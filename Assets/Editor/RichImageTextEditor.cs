#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[CustomEditor(typeof(RichImageText), true)]
public class RichImageTextEditor : UnityEditor.UI.TextEditor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.PropertyField(serializedObject.FindProperty("iconOffset"), new GUIContent("Icon Offset"));
        EditorGUILayout.HelpBox("support <icon=xxx> tag, xxx is the name of the image in the Provider.\nSupports static and dynamic images. Image size follows font size by default, can be customized.", MessageType.Info);
        serializedObject.ApplyModifiedProperties();
        base.OnInspectorGUI();
    }
}
#endif
