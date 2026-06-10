public class UISwitcher
{
    private readonly MainController mainController;
    private readonly PanelController panelController;
    private IUIState currentState;

    public UISwitcher(MainView mainView, PanelView panelView)
    {
        mainController = new MainController(mainView);
        panelController = new PanelController(panelView);

        mainController.SetOpenCallback(SwitchToPanel);
        panelController.SetCloseCallback(SwitchToMain);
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