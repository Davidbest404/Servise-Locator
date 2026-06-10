using UnityEngine;
using UnityEngine.UI;
using System;

public class MainView : MonoBehaviour
{
    [SerializeField] private Button openButton;

    private void Awake()
    {
        if (openButton == null)
            openButton = GetComponentInChildren<Button>();
    }

    public void SubscribeOpenButton(Action action)
    {
        if (openButton != null)
            openButton.onClick.AddListener(() => action?.Invoke());
    }

    public void UnsubscribeOpenButton(Action action)
    {
        if (openButton != null)
            openButton.onClick.RemoveListener(() => action?.Invoke());
    }
}