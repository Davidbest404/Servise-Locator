using UnityEngine;
using UnityEngine.UI;
using System;

public class MainController : IUIState
{
    private readonly MainView view;
    private Action onOpenPanel;

    public MainController(MainView view)
    {
        this.view = view;
    }

    public void SetOpenCallback(Action callback)
    {
        onOpenPanel = callback;
    }

    public void Enter()
    {
        view.SubscribeOpenButton(OnOpenButtonClicked);
        view.gameObject.SetActive(true);
    }

    public void Exit()
    {
        view.UnsubscribeOpenButton(OnOpenButtonClicked);
        view.gameObject.SetActive(false);
    }

    private void OnOpenButtonClicked()
    {
        onOpenPanel?.Invoke();
    }
}