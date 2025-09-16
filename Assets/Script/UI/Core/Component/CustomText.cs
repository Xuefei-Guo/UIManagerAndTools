using UnityEngine;
using UnityEngine.UI;

public class CustomText : CustomComponent
{
    public CustomText(GameObject gameObject) : base(gameObject) { }

    private Text text;

    private string defaultText;

    protected override void OnCreate()
    {
        text = gameObject.GetComponent<Text>();
        defaultText = text.text;
    }

    protected override void OnDestroy()
    {
        text.text = defaultText;
        text = null;
        defaultText = null;
    }

    /// <summary>
    /// Sets the text content.
    /// </summary>
    /// <param name="content">The text content to set.</param>
    public void SetText(string content)
    {
        text.text = content;
    }

    /// <summary>
    /// Gets the text content.
    /// </summary>
    /// <returns>The text content.</returns>
    public string GetText()
    {
        return text.text;
    }

    /// <summary>
    /// Sets the color of the text.
    /// </summary>
    /// <param name="color">The color to set.</param>
    public void SetColor(Color color)
    {
        text.color = color;
    }
}