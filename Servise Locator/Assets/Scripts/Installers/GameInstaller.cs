using UnityEngine;
using Zenject;
using UnityEngine.UI;

public class GameInstaller : MonoInstaller
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip hitSound;

    [Header("UI")]
    [SerializeField] private MainView mainView;
    [SerializeField] private PanelView panelView;
    [SerializeField] private UnityEngine.UI.Image panelImage;

    [Header("Score")]
    [SerializeField] private Score scoreSystem;
    [SerializeField] private bool useJsonSaver;

    [Header("Gameplay")]
    [SerializeField] private GameObject shooterPrefab;
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletLifetime = 3f;

    public override void InstallBindings()
    {
        // === Сервисы ===
        Container.Bind<IFadeService>().To<FadeService>().AsSingle();
        Container.Bind<ISoundPlayer>().To<SoundPlayer>().AsSingle()
            .WithArguments(audioSource, openSound, closeSound, shootSound, hitSound);

        // === Saver ===
        if (useJsonSaver)
            Container.Bind<ISaver>().To<JsonSaver>().AsSingle();
        else
            Container.Bind<ISaver>().To<PlayerPrefsSaver>().AsSingle();

        // === UI ===
        Container.Bind<MainView>().FromInstance(mainView).AsSingle();
        Container.Bind<PanelView>().FromInstance(panelView).AsSingle();
        Container.Bind<UnityEngine.UI.Image>().WithId("PanelImage").FromInstance(panelImage).AsSingle();

        Container.Bind<MainController>().AsSingle().NonLazy();
        Container.Bind<PanelController>().AsSingle().NonLazy();
        Container.Bind<UISwitcher>().AsSingle().NonLazy();

        // === Score ===
        Container.Bind<Score>().FromInstance(scoreSystem).AsSingle();

        // === Gameplay ===
        Container.Bind<Shooter>().FromComponentInNewPrefab(shooterPrefab).AsSingle();
        Container.Bind<Target>().FromComponentInNewPrefab(targetPrefab).AsSingle();
        Container.Bind<float>().WithId("BulletLifetime").FromInstance(bulletLifetime);

        // === Bullet Factory с Memory Pool ===
        Container.BindFactory<Vector3, Quaternion, Bullet, Bullet.Factory>()
            .FromMonoPoolableMemoryPool(x => x.WithInitialSize(20).FromComponentInNewPrefab(bulletPrefab).UnderTransformGroup("Bullets"));
    }
}
