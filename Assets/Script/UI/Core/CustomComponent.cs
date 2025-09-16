using UnityEngine;

public class CustomComponent
{
    protected GameObject gameObject;
    protected RectTransform transform;

    public CustomComponent(GameObject gameObject)
    {
        this.gameObject = gameObject;
        this.transform = gameObject.transform as RectTransform;
    }

    protected virtual void OnCreate() { }

    protected virtual void OnOpen() { }

    protected virtual void OnGotFocus() { }

    protected virtual void OnLostFocus() { }

    protected virtual void OnClose() { }

    protected virtual void OnDestroy() { }

    public void Create()
    {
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