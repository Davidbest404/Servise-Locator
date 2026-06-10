using UnityEngine;
using Zenject;

public class Bullet : MonoBehaviour, IPoolable<Vector3, Quaternion, IMemoryPool>
{
    private IMemoryPool pool;
    private float lifetime = 3f;
    private float timer;
    private Target target;
    private bool homingToTarget;
    private ISoundPlayer soundPlayer;

    [Inject]
    public void Construct([Inject(Id = "BulletLifetime")] float lifetime, ISoundPlayer soundPlayer)
    {
        this.lifetime = lifetime;
        this.soundPlayer = soundPlayer;
    }

    public void OnSpawned(Vector3 position, Quaternion rotation, IMemoryPool pool)
    {
        this.pool = pool;
        transform.position = position;
        transform.rotation = rotation;
        timer = lifetime;
        homingToTarget = false;

        // Находим мишень, если ещё не нашли
        if (target == null)
        {
            target = FindObjectOfType<Target>();
        }

        CheckForTarget();
    }

    private void CheckForTarget()
    {
        if (target == null) return;

        // Проверяем, есть ли разрушаемые препятствия рядом
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, 5f);
        bool hasObstacle = false;

        foreach (var col in nearby)
        {
            if (col.GetComponent<DestroyableObstacle>() != null)
            {
                hasObstacle = true;
                break;
            }
        }

        // Если нет препятствий - летим в мишень
        homingToTarget = !hasObstacle;
    }

    private void Update()
    {
        if (homingToTarget && target != null && target.gameObject.activeSelf)
        {
            // Гоминг к мишени
            Vector2 direction = (target.transform.position - transform.position).normalized;
            transform.position += (Vector3)direction * 12f * Time.deltaTime;

            // Поворачиваем пулю в сторону движения
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
        else
        {
            // Летим прямо
            transform.Translate(Vector2.right * 12f * Time.deltaTime);
        }

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            pool.Despawn(this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var obstacle = other.GetComponent<DestroyableObstacle>();
        var targetHit = other.GetComponent<Target>();
        var player = other.GetComponent<PlayerCollider>();

        if (obstacle != null)
        {
            obstacle.Destroy();
            soundPlayer?.PlayHitSound();
            pool.Despawn(this);
        }
        else if (targetHit != null)
        {
            targetHit.OnHit();
            pool.Despawn(this);
        }
        else if (player != null)
        {
            // Не уничтожаем пулю при попадании в игрока, игнорируем
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), other, true);
        }
        else
        {
            // Столкновение с любым другим объектом
            pool.Despawn(this);
        }
    }

    public void OnDespawned()
    {
        timer = 0;
        homingToTarget = false;
        pool = null;
    }

    public class Factory : PlaceholderFactory<Vector3, Quaternion, Bullet> { }
}