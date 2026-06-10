using System;
using Zenject;

public class PanelController : IUIState
{
    private readonly PanelView view;
    private readonly IFadeService fadeService;
    private readonly ISoundPlayer soundPlayer;
    private readonly Score score;
    private Action onClosePanel;

    public PanelController(PanelView view, IFadeService fadeService, ISoundPlayer soundPlayer, Score score)
    {
        this.view = view;
        this.fadeService = fadeService;
        this.soundPlayer = soundPlayer;
        this.score = score;
    }

    public void SetCloseCallback(Action callback)
    {
        onClosePanel = callback;
    }

    public void Enter()
    {
        view.SubscribeCloseButton(() => onClosePanel?.Invoke());
        view.gameObject.SetActive(true);
        fadeService.FadeIn(view.PanelImage, 0.3f);
        soundPlayer.PlayOpenSound();
    }

    public void Exit()
    {
        view.UnsubscribeCloseButton(() => onClosePanel?.Invoke());
        score.SaveScore();
        fadeService.FadeOut(view.PanelImage, 0.3f);
        soundPlayer.PlayCloseSound();
        view.gameObject.SetActive(false);
    }
}