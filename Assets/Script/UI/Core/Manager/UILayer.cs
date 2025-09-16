using System;
using System.Collections.Generic;

public class UILayer
{
    private UILayerType layerType;

    private List<Panel> panels;

    public void OnCreate(UILayerType layerType)
    {
        this.layerType = layerType;
        panels = new List<Panel>();
    }

    public void OnDestroy()
    {
        CloseAllPanels();
    }

    /// <summary>
    /// Opens a panel of the specified type.
    /// </summary>
    /// <param name="type">The type of the panel to open.</param>
    /// <param name="intent">The intent to use when opening the panel.</param>
    public void OpenPanel(Type type, Intent intent)
    {
        if (panels.Count > 0)
        {
            var topPanel = panels[panels.Count - 1];
            topPanel.LostFocus();
        }

        var panel = PanelPool.Instance.GetPanel(type, intent);
        if (panel != null)
        {
            panel.Open();
            panel.GetFocus();
            panels.Add(panel);
        }
    }

    /// <summary>
    /// Closes a panel of the specified type.
    /// </summary>
    /// <param name="panel">The panel instance to close.</param>
    public void ClosePanel(Panel panel)
    {
        bool isTop = false;
        for (int i = panels.Count - 1; i >= 0; i--)
        {
            if (panels[i] == panel)
            {
                panel.LostFocus();
                panel.Close();
                panels.RemoveAt(i);
                PanelPool.Instance.ReleasePanel(panel);
                isTop = i == panels.Count - 1;
                break;
            }
        }

        if (panels.Count > 0 && isTop)
        {
            var topPanel = panels[panels.Count - 1];
            topPanel.GetFocus();
        }
    }

    /// <summary>
    /// Closes all panels in the layer.
    /// </summary>
    public void CloseAllPanels()
    {
        for (int i = panels.Count - 1; i >= 0; i--)
        {
            var panel = panels[i];
            panel.LostFocus();
            panel.Close();
            PanelPool.Instance.ReleasePanel(panel);
        }
        panels.Clear();
    }
    
    /// <summary>
    /// Checks if the layer is occupied.
    /// </summary>
    /// <returns>True if the layer is occupied, false otherwise.</returns>
    public bool IsOccupied()
    {
        return panels.Count > 0;
    }
}