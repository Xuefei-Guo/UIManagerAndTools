using System;
using System.Collections.Generic;
using UnityEngine;

public class PanelPool : IUpdate
{
    public static PanelPool Instance{
        get{
            instance ??= new PanelPool();
            return instance;
        }
    }

    private static PanelPool instance;

    private class PanelInfo
    {
        public Panel panel;
        public float disposeTime;
    }

    private Dictionary<(Type, string), PanelInfo> panelDic;

    public void OnCreate()
    {
        panelDic = new Dictionary<(Type, string), PanelInfo>();
        UpdateManager.Instance.Register(this);
    }

    public void OnDestroy()
    {
        UpdateManager.Instance.Unregister(this);
        foreach (var kvp in panelDic)
        {
            DestroyPanel(kvp.Value.panel);
        }
        panelDic.Clear();
    }

    /// <summary>
    /// Gets a panel from the pool or creates a new one if it doesn't exist.
    /// </summary>
    public Panel GetPanel(Type type, Intent intent)
    {
        PanelInfo info;
        if (panelDic.TryGetValue((type, intent.PrefabName), out info))
        {
            panelDic.Remove((type, intent.PrefabName));
            info.panel.intent = intent;
            return info.panel;
        }
        return CreatePanel(type, intent);
    }

    /// <summary>
    /// Releases a panel back to the pool.
    /// </summary>
    public void ReleasePanel(Panel panel)
    {
        if (panelDic.ContainsKey((panel.GetType(), panel.intent.PrefabName)))
        {
            UnityEngine.Debug.LogError($"PanelPool already contains panel {panel.GetType().Name}");
            DestroyPanel(panel);
            return;
        }

        Intent.Release(panel.intent);
        panel.intent = null;
        PanelInfo info = new PanelInfo
        {
            panel = panel,
            disposeTime = Time.time + 60f // Dispose after 60 seconds
        };
        panelDic[(panel.GetType(), panel.intent.PrefabName)] = info;
    }

    /// <summary>
    /// Creates a new panel instance.
    /// </summary>
    private Panel CreatePanel(Type type, Intent intent)
    {
        var prefab = Resources.Load<GameObject>($"UI/Panels/{intent.PrefabName}");
        if (prefab == null)
        {
            Debug.LogError($"Panel {intent.PrefabName} not found in UI/Panels/");
            return null;
        }

        var config = PanelConfig.Instance.GetPanelConfig(type);
        var go = GameObject.Instantiate(prefab);
        go.transform.SetParent(UIManager.Instance.GetLayerTransform(config.layerType));
        go.transform.localPosition = Vector3.zero;
        var panel = Activator.CreateInstance(type) as Panel;
        var nodeType = config?.NodeType;
        if (nodeType == null)
        {
            Debug.LogError($"Node type for panel {type.Name} not found.");
            GameObject.Destroy(go);
            return null;
        }
        var node = Activator.CreateInstance(nodeType) as NodeBase;
        panel.intent = intent;
        panel.Create(go, node);
        return panel;
    }

    /// <summary>
    /// Destroys a panel instance.
    /// </summary>
    private void DestroyPanel(Panel panel)
    {
        panel.Destroy();
        GameObject.Destroy(panel.gameObject);
    }

    private List<(Type, string)> toRemove = new List<(Type, string)>();

    /// <summary>
    /// Updates the panel pool, removing any panels that have exceeded their lifetime.
    /// </summary>
    public void OnUpdate(float deltaTime)
    {
        float currentTime = Time.time;
        toRemove.Clear();
        foreach (var kvp in panelDic)
        {
            if (currentTime >= kvp.Value.disposeTime)
            {
                DestroyPanel(kvp.Value.panel);
                toRemove.Add(kvp.Key);
            }
        }
        foreach (var key in toRemove)
        {
            panelDic.Remove(key);
        }
    }
}