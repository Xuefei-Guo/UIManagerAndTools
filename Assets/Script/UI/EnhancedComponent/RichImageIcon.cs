using UnityEngine;
using UnityEngine.UI;

public class RichImageIcon : Image
{
    public string iconName;

    // Whether the referenced icon is dynamic (animated). Static otherwise.
    public bool isDynamic = false;

    public float initTime;

    protected override void Awake()
    {
        base.Awake();
        initTime = Time.time;
    }

    // Initialize the icon's name and dynamic state, and refresh its current sprite.
    public void Setup(string name, bool dynamic)
    {
        iconName = name;
        isDynamic = dynamic;
        initTime = Time.time;
        RefreshSprite();
    }

    public void Update()
    {
        if (isDynamic)
        {
            RefreshSprite();
        }
    }

    private void RefreshSprite()
    {
        if (RichImageText.GlobalProvider == null) return;
        RichImageText.GlobalProvider.TryGetSprite(iconName, initTime, out var sprite, out _);
        this.sprite = sprite;
    }

}
