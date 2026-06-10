using Zenject;

public class UISwitcher : IInitializable
{
    private readonly MainController mainController;
    private readonly PanelController panelController;
    private IUIState currentState;

    public UISwitcher(MainController mainController, PanelController panelController)
    {
        this.mainController = mainController;
        this.panelController = panelController;
    }

    public void Initialize()
    {
        // Устанавливаем колбэки, чтобы контроллеры не знали о UISwitcher
        mainController.SetOpenCallback(() => SwitchToPanel());
        panelController.SetCloseCallback(() => SwitchToMain());

        SwitchToMain();
    }

    public void SwitchToMain()
    {
        currentState?.Exit();
        currentState = mainController;
        currentState.Enter();
    }

    public void SwitchToPanel()
    {
        currentState?.Exit();
        currentState = panelController;
        currentState.Enter();
    }
}