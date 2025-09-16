using System;
using UnityEngine;
using UnityEngine.UI;

public class CustomButton : CustomComponent
{
    public CustomButton(GameObject gameObject) : base(gameObject) { }

    // Button component reference
    private Button button;

    // Click event action
    private Action onClickAction;

    protected override void OnCreate()
    {
        button = gameObject.GetComponent<Button>();
    }

    protected override void OnOpen()
    {
        button.onClick.AddListener(OnClick);
    }

    protected override void OnClose()
    {
        button.onClick.RemoveListener(OnClick);
    }

    protected override void OnDestroy()
    {
        button = null;
        onClickAction = null;
    }

    /// <summary>
    /// Sets the interactable state of the button.
    /// </summary>
    /// <param name="interactable">Whether the button should be interactable.</param>
    public void SetInteractable(bool interactable)
    {
        button.interactable = interactable;
    }

    /// <summary>
    /// Adds a click event listener.
    /// </summary>
    /// <param name="action">The action to invoke when the button is clicked.</param>
    public void AddListener(Action action)
    {
        onClickAction += action;
    }

    /// <summary>
    /// Removes a click event listener.
    /// </summary>
    /// <param name="action">The action to remove from the click event.</param>
    public void RemoveListener(Action action)
    {
        onClickAction -= action;
    }

    /// <summary>
    /// Sets a click event listener (clearing previous listeners).
    /// </summary>
    /// <param name="action">The action to set as the click event listener.</param>
    public void SetListener(Action action)
    {
        onClickAction = action;
    }

    /// <summary>
    /// Clears all click event listeners.
    /// </summary>
    public void ClearListeners()
    {
        onClickAction = null;
    }

    // button click event handler
    private void OnClick()
    {
        onClickAction?.Invoke();
    }
}