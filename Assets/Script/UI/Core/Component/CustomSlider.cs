using System;
using UnityEngine;
using UnityEngine.UI;

public class CustomSlider : CustomComponent
{
    public CustomSlider(GameObject gameObject) : base(gameObject) { }
    // Slider component reference
    private Slider slider;

    // Value changed event action
    private Action<float> onValueChangedAction;

    protected override void OnCreate()
    {
        slider = gameObject.GetComponent<Slider>();
    }

    protected override void OnOpen()
    {
        slider.onValueChanged.AddListener(OnValueChanged);
    }

    protected override void OnClose()
    {
        slider.onValueChanged.RemoveListener(OnValueChanged);
    }

    protected override void OnDestroy()
    {
        slider = null;
    }

    /// <summary>
    /// Sets the normalized value (0 to 1) of the slider.
    /// </summary>
    /// <param name="value">The normalized value to set.</param>
    public void SetNormalizedValue(float value)
    {
        slider.normalizedValue = value;
    }

    /// <summary>
    /// Gets the normalized value (0 to 1) of the slider.
    /// </summary>
    /// <returns>The normalized value.</returns>
    public float GetNormalizedValue()
    {
        return slider.normalizedValue;
    }

    /// <summary>
    /// Sets the value of the slider with the specified min and max range.
    /// </summary>
    /// <param name="value">The value to set.</param>
    /// <param name="minValue">The minimum value of the slider.</param>
    /// <param name="maxValue">The maximum value of the slider.</param>
    public void SetValue(float value, float minValue, float maxValue)
    {
        slider.minValue = minValue;
        slider.maxValue = maxValue;
        slider.value = value;
    }

    // Get current value
    public float GetValue()
    {
        return slider.value;
    }

    //add/remove/set/clear value changed event listeners
    public void AddOnValueChangedListener(Action<float> action)
    {
        onValueChangedAction += action;
    }

    public void RemoveOnValueChangedListener(Action<float> action)
    {
        onValueChangedAction -= action;
    }

    public void SetOnValueChangedListener(Action<float> action)
    {
        onValueChangedAction = action;
    }

    public void ClearOnValueChangedListeners()
    {
        onValueChangedAction = null;
    }

    // Slider value changed event handler
    private void OnValueChanged(float value)
    {
        onValueChangedAction?.Invoke(value);
    }
}