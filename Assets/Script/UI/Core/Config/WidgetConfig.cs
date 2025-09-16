using System;
using System.Collections.Generic;

public class WidgetConfigInfo
{
    // Type of the widget class
    public Type widgetType;

    // Type of the node class
    public Type NodeType;

    // Prefab name of the widget
    public string prefabName;

    // Prefab variants names of the widget
    public HashSet<string> prefabVariants;
}

public class WidgetConfig
{
    private static WidgetConfig instance;
    public static WidgetConfig Instance
    {
        get
        {
            instance ??= new WidgetConfig();
            return instance;
        }
    }


    private readonly Dictionary<Type, WidgetConfigInfo> widgetConfigDic = new();

    private WidgetConfig()
    {

    }

    private void RegisterWidget<T>(Type nodeType, string prefabName, HashSet<string> prefabVariants) where T : Widget
    {
        if (widgetConfigDic.ContainsKey(typeof(T)))
        {
            UnityEngine.Debug.LogError($"Widget {typeof(T).Name} is already registered.");
            return;
        }

        widgetConfigDic[typeof(T)] = new WidgetConfigInfo
        {
            widgetType = typeof(T),
            NodeType = nodeType,
            prefabName = prefabName,
            prefabVariants = prefabVariants,
        };
    }

    public WidgetConfigInfo GetWidgetConfig(Type widgetType)
    {
        if (widgetConfigDic.TryGetValue(widgetType, out var config))
        {
            return config;
        }
        UnityEngine.Debug.LogError($"Widget config for {widgetType.Name} not found.");
        return null;
    }
}