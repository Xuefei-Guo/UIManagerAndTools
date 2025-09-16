using System;
using System.Collections.Generic;

public class PanelConfigInfo
{
    // the type of the panel class
    public Type panelType;

    // the type of the node class
    public Type NodeType;

    // the layer type of the panel
    public UILayerType layerType;

    // the prefab name of the panel
    public string prefabName;

    // the prefab and variants name of the panel
    public HashSet<string> prefabVariants;
}

public class PanelConfig
{
    private static PanelConfig instance;
    public static PanelConfig Instance
    {
        get
        {
            instance ??= new PanelConfig();
            return instance;
        }
    }

    // dictionary to hold panel configurations
    private readonly Dictionary<Type, PanelConfigInfo> panelConfigDic = new();

    private PanelConfig()
    {
        
    }

    // method to register a panel configuration
    private void RegisterPanel<T>(Type nodeType, UILayerType layerType, string prefabName, HashSet<string> prefabVariants) where T : Panel
    {
        if (panelConfigDic.ContainsKey(typeof(T)))
        {
            UnityEngine.Debug.LogError($"Panel {typeof(T).Name} is already registered.");
            return;
        }

        panelConfigDic[typeof(T)] = new PanelConfigInfo
        {
            panelType = typeof(T),
            NodeType = nodeType,
            prefabName = prefabName,
            prefabVariants = prefabVariants,
            layerType = layerType,
        };
    }

    // method to get a panel configuration by panel type
    public PanelConfigInfo GetPanelConfig(Type panelType)
    {
        if (panelConfigDic.TryGetValue(panelType, out var config))
        {
            return config;
        }
        UnityEngine.Debug.LogError($"Panel config for {panelType.Name} not found.");
        return null;
    }
}