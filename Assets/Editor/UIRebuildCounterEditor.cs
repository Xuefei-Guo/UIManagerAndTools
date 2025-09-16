// UIRebuildCounterEditor
// Custom inspector for UIRebuildCounter that visualizes rebuild counts.
// Provides controls to rescan, reset counts, and toggle between raw and de-duplicated views.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(UIRebuildCounter))]
public class UIRebuildCounterEditor : Editor
{
    private SerializedProperty includeInactiveProp;

    private bool showCounts = true;
    private bool sortDesc = true;
    private bool showRaw = false;

    // Auto repaint ticker
    private double _nextRepaintTime;

    // Reduce flicker and editor overhead by ticking at an interval (seconds)
    private const double RepaintInterval = 0.25;

    private void OnEnable()
    {
        includeInactiveProp = serializedObject.FindProperty("includeInactive");
        EditorApplication.update += EditorUpdate;
        _nextRepaintTime = EditorApplication.timeSinceStartup + RepaintInterval;
    }

    private void OnDisable()
    {
        EditorApplication.update -= EditorUpdate;
    }

    private void EditorUpdate()
    {
        if (EditorApplication.timeSinceStartup >= _nextRepaintTime)
        {
            _nextRepaintTime = EditorApplication.timeSinceStartup + RepaintInterval;
            Repaint();
        }
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // Main options
        EditorGUILayout.PropertyField(includeInactiveProp);
        EditorGUILayout.Space();
        DrawControls();

        var counter = (UIRebuildCounter)target;
        if (showRaw)
        {
            EditorGUILayout.LabelField("Total (Raw)", counter.GetTotalRawCountInSubtree().ToString());
        }
        else
        {
            EditorGUILayout.LabelField("Total (Dedup)", counter.GetTotalCountInSubtree().ToString());
        }

        EditorGUILayout.Space();
        DrawCountsList(counter);

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawControls()
    {
        var counter = (UIRebuildCounter)target;
        // Action buttons: rescan subscriptions, clear counts, and toggle raw/dedup view
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Rescan"))
        {
            counter.RescanNow();
        }
        if (GUILayout.Button("Reset Counts"))
        {
            counter.ResetCounts();
        }
        if (GUILayout.Button(showRaw ? "Show Deduped" : "Show Raw"))
        {
            showRaw = !showRaw;
        }
        EditorGUILayout.EndHorizontal();
    }

    private void DrawCountsList(UIRebuildCounter counter)
    {
        // Foldout list: L=Layout, V=Vertices, M=Material, T=Total
        showCounts = EditorGUILayout.Foldout(showCounts, showRaw ? "Counts (L/V/M/T raw)" : "Counts (L/V/M/T)");
        if (!showCounts) return;

        EditorGUI.indentLevel++;
        // Sort by Total/RawTotal, descending by default
        sortDesc = EditorGUILayout.Toggle("Sort Desc", sortDesc);

        var dict = counter.Counts;
        if (dict == null || dict.Count == 0)
        {
            EditorGUILayout.HelpBox("No counts yet.", MessageType.Info);
            EditorGUI.indentLevel--;
            return;
        }

        var list = new List<KeyValuePair<GameObject, UIRebuildCounter.PhaseCounts>>(dict);

        list.Sort((a, b) =>
        {
            int av = showRaw ? a.Value.RawTotal : a.Value.Total;
            int bv = showRaw ? b.Value.RawTotal : b.Value.Total;
            return sortDesc ? bv.CompareTo(av) : av.CompareTo(bv);
        });

        foreach (var kv in list)
        {
            var go = kv.Key;
            if (go == null) continue;
            var pc = kv.Value;

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.ObjectField(go, typeof(GameObject), true);
            GUILayout.FlexibleSpace();
            if (showRaw)
            {
                EditorGUILayout.LabelField($"L:{pc.rawLayout}", GUILayout.Width(70));
                EditorGUILayout.LabelField($"V:{pc.rawVertices}", GUILayout.Width(70));
                EditorGUILayout.LabelField($"M:{pc.rawMaterial}", GUILayout.Width(70));
                EditorGUILayout.LabelField($"T:{pc.rawTotal}", GUILayout.Width(70));
            }
            else
            {
                EditorGUILayout.LabelField($"L:{pc.layout}", GUILayout.Width(60));
                EditorGUILayout.LabelField($"V:{pc.vertices}", GUILayout.Width(60));
                EditorGUILayout.LabelField($"M:{pc.material}", GUILayout.Width(60));
                EditorGUILayout.LabelField($"T:{pc.Total}", GUILayout.Width(60));
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUI.indentLevel--;
    }
}
