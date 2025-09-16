using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
    private static UIManager instance;
    public static UIManager Instance
    {
        get
        {
            instance ??= new UIManager();
            return instance;
        }
    }

    // Dictionary of UI layers.
    private Dictionary<UILayerType, UILayer> layers = new();

    // Dictionary of UI layer transforms.
    private Dictionary<UILayerType, Transform> layerTransforms = new();

    public void OnCreate()
    {
        foreach (UILayerType layerType in System.Enum.GetValues(typeof(UILayerType)))
        {
            layerTransforms[layerType] = GameObject.Find($"UIRoot/{layerType}")?.transform;
            layers[layerType] = new UILayer();
            layers[layerType].OnCreate(layerType);
        }
        PanelPool.Instance.OnCreate();
    }

    public void OnDestroy()
    {
        PanelPool.Instance.OnDestroy();
        foreach (var layer in layers.Values)
        {
            layer.OnDestroy();
        }
        layers.Clear();
    }

    /// <summary>
    /// Opens a panel of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the panel to open.</typeparam>
    /// <param name="intent">The intent to use when opening the panel.</param>
    public void OpenPanel<T>(Intent intent) where T : Panel, new()
    {
        OpenPanel(typeof(T), intent);
    }

    /// <summary>
    /// Opens a panel of the specified type.
    /// </summary>
    /// <param name="type">The type of the panel to open.</param>
    /// <param name="intent">The intent to use when opening the panel.</param>
    public void OpenPanel(Type type, Intent intent)
    {
        var config = PanelConfig.Instance.GetPanelConfig(type);
        if (config == null)
        {
            UnityEngine.Debug.LogError($"Panel config for {type.Name} not found.");
            return;
        }
        if (layers.TryGetValue(config.layerType, out var layer))
        {
            layer.OpenPanel(type, intent);
        }
        else
        {
            UnityEngine.Debug.LogError($"Layer {config.layerType} not found.");
        }
    }

    /// <summary>
    /// Closes a panel of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the panel to close.</typeparam>
    /// <param name="panel">The panel instance to close.</param>
    public void ClosePanel<T>(T panel) where T : Panel
    {
        ClosePanel((Panel)panel);
    }

    /// <summary>
    /// Closes a panel of the specified type.
    /// </summary>
    /// <param name="panel">The panel instance to close.</param>
    public void ClosePanel(Panel panel)
    {
        var config = PanelConfig.Instance.GetPanelConfig(panel.GetType());
        if (config == null)
        {
            UnityEngine.Debug.LogError($"Panel config for {panel.GetType().Name} not found.");
            return;
        }
        if (layers.TryGetValue(config.layerType, out var layer))
        {
            layer.ClosePanel(panel);
        }
        else
        {
            UnityEngine.Debug.LogError($"Layer {config.layerType} not found.");
        }
    }

    /// <summary>
    /// Closes all panels.
    /// </summary>
    public void CloseAllPanels()
    {
        foreach (var layer in layers.Values)
        {
            layer.CloseAllPanels();
        }
    }

    /// <summary>
    /// Gets the transform of the specified UI layer.
    /// </summary>
    /// <param name="layerType">The type of the layer.</param>
    /// <returns>The transform of the layer, or null if not found.</returns>
    public Transform GetLayerTransform(UILayerType layerType)
    {
        if (layerTransforms.TryGetValue(layerType, out var transform))
        {
            return transform;
        }

        UnityEngine.Debug.LogError($"Layer {layerType} not found.");
        return null;
    }

    /// <summary>
    /// Checks if the specified UI layer is occupied.
    /// </summary>
    /// <param name="layerType">The type of the layer.</param>
    /// <returns>True if the layer is occupied, false otherwise.</returns>
    public bool IsLayerOccupied(UILayerType layerType)
    {
        if (layers.TryGetValue(layerType, out var layer))
        {
            return layer.IsOccupied();
        }

        UnityEngine.Debug.LogError($"Layer {layerType} not found.");
        return false;
    }
}