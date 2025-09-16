using UnityEngine;

public class NodeBase
{
    private GameObject gameObject;
    private RectTransform transform;

    protected virtual void OnCreate() { }

    protected virtual void OnOpen() { }

    protected virtual void OnGotFocus() { }

    protected virtual void OnLostFocus() { }

    protected virtual void OnClose() { }

    protected virtual void OnDestroy() { }

    public void Create(GameObject gameObject)
    {
        this.gameObject = gameObject;
        this.transform = gameObject.transform as RectTransform;
        OnCreate();
    }

    public void Open()
    {
        OnOpen();
    }

    public void GetFocus()
    {
        OnGotFocus();
    }

    public void LostFocus()
    {
        OnLostFocus();
    }

    public void Close()
    {
        OnClose();
    }

    public void Destroy()
    {
        OnDestroy();
    }
    
}