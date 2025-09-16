using System;
using UnityEngine;
using UnityEngine.UI;

public class CustomInputField : CustomComponent
{
    public CustomInputField(GameObject gameObject) : base(gameObject) { }

    private InputField inputField;

    private string defaultText;

    private Action<string> onValueChangedAction;

    protected override void OnCreate()
    {
        inputField = gameObject.GetComponent<InputField>();
        defaultText = inputField.text;
    }

    protected override void OnOpen()
    {
        inputField.onValueChanged.AddListener(OnValueChanged);
    }

    protected override void OnClose()
    {
        inputField.onValueChanged.RemoveListener(OnValueChanged);
    }

    protected override void OnDestroy()
    {
        inputField.text = defaultText;
        inputField = null;
        defaultText = null;
    }

    /// <summary>
    /// Sets the text content.
    /// </summary>
    /// <param name="content">The text content to set.</param>
    public void SetText(string content)
    {
        inputField.text = content;
    }

    /// <summary>
    /// Gets the text content.
    /// </summary>
    /// <returns>The text content.</returns>
    public string GetText()
    {
        return inputField.text;
    }

    /// <summary>
    /// Sets the placeholder text.
    /// </summary>
    /// <param name="content">The placeholder text to set.</param>
    public void SetPlaceholder(string content)
    {
        if (inputField.placeholder is Text placeholderText)
        {
            placeholderText.text = content;
        }
    }

    // Callback for value changed event
    private void OnValueChanged(string value)
    {
        onValueChangedAction?.Invoke(value);
    }

    //add/remove/set/clear value changed event listeners
    public void AddOnValueChangedListener(Action<string> action)
    {
        onValueChangedAction += action;
    }

    public void RemoveOnValueChangedListener(Action<string> action)
    {
        onValueChangedAction -= action;
    }

    public void SetOnValueChangedListener(Action<string> action)
    {
        onValueChangedAction = action;
    }

    public void ClearOnValueChangedListeners()
    {
        onValueChangedAction = null;
    }
    
}