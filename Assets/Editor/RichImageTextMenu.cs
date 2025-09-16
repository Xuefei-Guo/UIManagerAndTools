#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class RichImageTextMenu
{
    [MenuItem("GameObject/UI/Text - RichImage", false, 2002)]
    public static void AddRichImageText(MenuCommand menuCommand)
    {
        GameObject go = new GameObject("Text - RichImage");
        go.AddComponent<RectTransform>();
        go.AddComponent<RichImageText>();
        GameObjectUtility.SetParentAndAlign(go, menuCommand.context as GameObject);
        Undo.RegisterCreatedObjectUndo(go, "Create RichImageText");
        Selection.activeGameObject = go;
    }
}
#endif
