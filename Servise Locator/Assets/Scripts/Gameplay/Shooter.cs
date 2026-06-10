using UnityEngine;
using Zenject;

public class Shooter : MonoBehaviour
{
    private Bullet.Factory bulletFactory;
    private ISoundPlayer soundPlayer;

    [Inject]
    public void Construct(Bullet.Factory bulletFactory, ISoundPlayer soundPlayer)
    {
        this.bulletFactory = bulletFactory;
        this.soundPlayer = soundPlayer;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        Vector3 shootPosition = transform.position + transform.right * 0.5f;
        var bullet = bulletFactory.Create(shootPosition, transform.rotation);
        soundPlayer?.PlayShootSound();
    }
}