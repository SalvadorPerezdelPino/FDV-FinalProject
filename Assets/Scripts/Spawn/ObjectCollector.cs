using UnityEngine;

public class ObjectCollector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PoolableObject poolable = other.GetComponent<PoolableObject>();

        if (poolable != null)
        {
            poolable.ReturnToPool();
        }
    }
}
