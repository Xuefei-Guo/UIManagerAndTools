#if UNITY_EDITOR
using UnityEditor;
using UnityEngine.UI;

[CustomEditor(typeof(Text), true)]
public class TextWarningEditor : Editor
{
    public override void OnInspectorGUI()
    {
        EditorGUILayout.HelpBox("Don't use the legacy Text component! Please use EnhancedText instead.", MessageType.Warning);
        base.OnInspectorGUI();
    }
}
#endif
