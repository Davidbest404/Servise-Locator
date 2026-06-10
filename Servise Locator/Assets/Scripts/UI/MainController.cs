using System;
using Zenject;

public class MainController : IUIState
{
    private readonly MainView view;
    private Action onOpenPanel;  // גלוסעמ ןנÿלמדמ גûחמגא UISwitcher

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
        view.SubscribeOpenButton(() => onOpenPanel?.Invoke());
        view.gameObject.SetActive(true);
    }

    public void Exit()
    {
        view.UnsubscribeOpenButton(() => onOpenPanel?.Invoke());
        view.gameObject.SetActive(false);
    }
}