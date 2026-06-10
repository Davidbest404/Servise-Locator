using UnityEngine;

public class DestroyableObstacle : MonoBehaviour
{
    [SerializeField] private GameObject destroyedPrefab;
    [SerializeField] private float debrisLifetime = 2f;

    public void Destroy()
    {
        if (destroyedPrefab != null)
        {
            GameObject debris = Instantiate(destroyedPrefab, transform.position, Quaternion.identity);

            // Игнорируем коллизии осколков с игроком
            var player = FindObjectOfType<PlayerCollider>();
            if (player != null)
            {
                foreach (var col in debris.GetComponentsInChildren<Collider2D>())
                {
                    Physics2D.IgnoreCollision(col, player.GetComponent<Collider2D>(), true);
                }
            }

            Destroy(debris, debrisLifetime);
        }

        Destroy(gameObject);
    }
}