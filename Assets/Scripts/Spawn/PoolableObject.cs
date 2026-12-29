using UnityEngine;
using UnityEngine.Pool;

public class PoolableObject : MonoBehaviour
{
    private ObjectPool<GameObject> _pool;

    public void SetPool(ObjectPool<GameObject> pool)
    {
        _pool = pool;
    }

    public void ReturnToPool()
    {
        if (!gameObject.activeSelf) return;
        _pool?.Release(gameObject);
    }
}