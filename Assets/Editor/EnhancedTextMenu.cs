#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace UITools.Editor
{
    public static class EnhancedTextMenu
    {
        [MenuItem("GameObject/UI/Text - Enhanced", false, 2001)]
        public static void AddEnhancedText(MenuCommand menuCommand)
        {
            GameObject go = new GameObject("Text-Enhanced");
            go.AddComponent<UnityEngine.UI.EnhancedText>();
            GameObjectUtility.SetParentAndAlign(go, menuCommand.context as GameObject);
            Undo.RegisterCreatedObjectUndo(go, "Create EnhancedText");
            Selection.activeGameObject = go;
        }
    }
}
#endif
