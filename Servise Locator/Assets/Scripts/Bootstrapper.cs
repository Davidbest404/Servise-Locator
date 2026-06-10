using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Bootstrapper : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;

    [Header("UI References")]
    [SerializeField] private MainView mainView;
    [SerializeField] private PanelView panelView;
    [SerializeField] private UnityEngine.UI.Image panelImage; // полное имя, чтобы избежать конфликта

    [Header("Score")]
    [SerializeField] private Score scoreSystem;
    [SerializeField] private bool useJsonSaver = false;
    [SerializeField] private string jsonSavePath;

    private void Awake()
    {
        InitializeServices();
        InitializeUI();
        LoadScore();
    }

    private void InitializeServices()
    {
        var fadeService = new FadeService();
        var soundPlayer = new SoundPlayer(audioSource, openSound, closeSound);

        ISaver saver;
        if (useJsonSaver)
        {
            saver = new JsonSaver();
        }
        else
        {
            saver = new PlayerPrefsSaver();
        }

        var serviceLocator = new ServiceLocator();
        serviceLocator.RegisterService<IFadeService>(fadeService);
        serviceLocator.RegisterService<ISoundPlayer>(soundPlayer);
        serviceLocator.RegisterService<ISaver>(saver);

        ServiceLocator.Instance = serviceLocator;
    }

    private void InitializeUI()
    {
        var uiSwitcher = new UISwitcher(mainView, panelView);
        uiSwitcher.SwitchToMain();
    }

    private void LoadScore()
    {
        if (scoreSystem != null)
        {
            var saver = ServiceLocator.Instance.GetService<ISaver>();
            string savedScore = saver.LoadScore();
            scoreSystem.LoadScore(savedScore);
        }
    }

    private void OnApplicationQuit()
    {
        if (scoreSystem != null)
            scoreSystem.SaveScore();
    }
}