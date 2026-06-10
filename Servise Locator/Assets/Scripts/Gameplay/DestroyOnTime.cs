using UnityEngine;

public class DestroyOnTime : MonoBehaviour
{
    [SerializeField] public float timeToDestroy;
    private float current;

    void Update()
    {
        current += Time.deltaTime;
        if (current > timeToDestroy)
        {
            Destroy(gameObject);
        }
    }
}
