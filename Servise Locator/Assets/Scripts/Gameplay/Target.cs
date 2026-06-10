using UnityEngine;
using Zenject;
using DG.Tweening;

public class Target : MonoBehaviour
{
    private ISoundPlayer soundPlayer;
    private int hitCount = 0;

    [Inject]
    public void Construct(ISoundPlayer soundPlayer)
    {
        this.soundPlayer = soundPlayer;
    }

    public void OnHit()
    {
        hitCount++;
        soundPlayer?.PlayHitSound();

        // Анимация попадания
        transform.DOPunchScale(Vector3.one * 0.2f, 0.2f);

        if (hitCount >= 10)
        {
            // Мишень уничтожена
            Destroy(gameObject);
        }
    }
}