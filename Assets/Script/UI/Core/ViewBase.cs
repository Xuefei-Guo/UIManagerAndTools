
using UnityEngine;

public class ViewBase
{
    public GameObject gameObject;
    public RectTransform transform;
    protected NodeBase node;

    protected virtual void OnCreate() { }

    protected virtual void OnOpen() { }

    protected virtual void OnGotFocus() { }

    protected virtual void OnLostFocus() { }

    protected virtual void OnClose() { }

    protected virtual void OnDestroy() { }

    public void Create(GameObject gameObject, NodeBase node)
    {
        this.gameObject = gameObject;
        this.transform = gameObject.transform as RectTransform;
        this.node = node;
        node.Create(gameObject);
        OnCreate();
    }

    public void Open()
    {
        node.Open();
        OnOpen();
    }

    public void GetFocus()
    {
        node.GetFocus();
        OnGotFocus();
    }

    public void LostFocus()
    {
        node.LostFocus();
        OnLostFocus();
    }

    public void Close()
    {
        node.Close();
        OnClose();
    }

    public void Destroy()
    {
        node.Destroy();
        OnDestroy();
    }
}