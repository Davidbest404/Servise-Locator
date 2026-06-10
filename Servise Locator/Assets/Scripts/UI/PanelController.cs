using System;

public class PanelController : IUIState
{
    private readonly PanelView view;
    private Action onClosePanel;
    private Score scoreSystem;

    public PanelController(PanelView view, Score scoreSystem = null)
    {
        this.view = view;
        this.scoreSystem = scoreSystem;
    }

    public void SetCloseCallback(Action callback)
    {
        onClosePanel = callback;
    }

    public void Enter()
    {
        view.SubscribeCloseButton(OnCloseButtonClicked);
        view.gameObject.SetActive(true);

        var fadeService = ServiceLocator.Instance.GetService<IFadeService>();
        fadeService.FadeIn(view.PanelImage, 0.3f);

        var soundPlayer = ServiceLocator.Instance.GetService<ISoundPlayer>();
        soundPlayer.PlayOpenSound();
    }

    public void Exit()
    {
        view.UnsubscribeCloseButton(OnCloseButtonClicked);

        if (scoreSystem != null)
            scoreSystem.SaveScore();

        var fadeService = ServiceLocator.Instance.GetService<IFadeService>();
        fadeService.FadeOut(view.PanelImage, 0.3f);

        var soundPlayer = ServiceLocator.Instance.GetService<ISoundPlayer>();
        soundPlayer.PlayCloseSound();

        view.gameObject.SetActive(false);
    }

    private void OnCloseButtonClicked()
    {
        onClosePanel?.Invoke();
    }
}