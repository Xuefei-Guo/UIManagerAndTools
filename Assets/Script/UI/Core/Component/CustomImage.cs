using System;
using UnityEngine;
using UnityEngine.UI;

public class CustomImage : CustomComponent
{
    public CustomImage(GameObject gameObject) : base(gameObject) { }
    
    // Image component
    private Image image;

    // Default sprite
    private Sprite defaultSprite;

    // Currently overridden sprite
    private AtlasSprite overrideSprite;

    protected override void OnCreate()
    { 
        image = gameObject.GetComponent<Image>();
        defaultSprite = image.sprite;
    }

    // When opened, if there's an override sprite, load and set it
    protected override void OnOpen()
    {
        if (overrideSprite != null)
        {
            var sprite = AtlasManager.Instance.GetSprite(overrideSprite.atlasEnum, overrideSprite.spriteName);
            if (sprite != null)
            {
                SetSprite(sprite);
            }
        }
    }

    // When closed, release the override sprite
    protected override void OnClose()
    {
        if (overrideSprite != null)
        {
            AtlasManager.Instance.ReleaseSprite(overrideSprite.atlasEnum, overrideSprite.spriteName);
        }
    }

    // When destroyed, reset to default sprite
    protected override void OnDestroy()
    {
        image.sprite = defaultSprite;
        image = null;
        defaultSprite = null;
        overrideSprite = null;
    }

    /// <summary>
    /// Sets the sprite using an AtlasSprite.
    /// </summary>
    /// <param name="atlasSprite">The AtlasSprite to set.</param>
    public void SetSprite(AtlasSprite atlasSprite)
    {
        if (atlasSprite == null)
        {
            return;
        }
        var sprite = AtlasManager.Instance.GetSprite(atlasSprite.atlasEnum, atlasSprite.spriteName);
        if (sprite != null)
        {
            if (overrideSprite != null)
            {
                AtlasManager.Instance.ReleaseSprite(overrideSprite.atlasEnum, overrideSprite.spriteName);
            }
            overrideSprite = atlasSprite;
            SetSprite(sprite);
        }
    }

    /// <summary>
    /// Sets the color of the image.
    /// </summary>
    /// <param name="color">The color to set.</param>
    public void SetColor(Color color)
    {
        if (image != null)
        {
            image.color = color;
        }
    }

    // Internal method to set the sprite
    private void SetSprite(Sprite sprite)
    {
        if (image != null)
        {
            image.sprite = sprite;
        }
    }
}