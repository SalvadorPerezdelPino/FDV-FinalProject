using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField]
    private PlayerController _player;

    [SerializeField]
    private List<SpawnConfiguration> _spawnList;

    [SerializeField]
    private float minHeight = 20.0f;

    [SerializeField]
    private float _spawnRangeX = 5.0f;

    [SerializeField]
    private float _spawnOffsetBelow = 12.0f;

    private Dictionary<ObjectName, ObjectPool<GameObject>> _pools = new();

    private float _lastSpawnHeight = 0.0f;
    
    [SerializeField]
    private float _spawnIntervalDistance = 20.0f;

    private bool _wasFalling = false;

    void Awake()
    {
        foreach (SpawnConfiguration config in _spawnList)
        {
            ObjectPool<GameObject> pool = null;
            pool = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    GameObject obj = Instantiate(config.prefab);
                    PoolableObject poolable = obj.GetComponent<PoolableObject>();
                    if (poolable != null)
                    {
                        poolable.SetPool(pool);
                    }
                    return obj;
                },
                actionOnGet: obj => obj.SetActive(true),
                actionOnRelease: obj => obj.SetActive(false),
                actionOnDestroy: obj => Destroy(obj),
                collectionCheck: true,
                defaultCapacity: 10,
                maxSize: 50
            );
            _pools.Add(config.objectName, pool);
        }
    }

    void Update()
    {
        if (!_player.IsFalling())
        {
            _wasFalling = false;
            return;
        }

        if (!_wasFalling)
        {
            _wasFalling = true;
            _lastSpawnHeight = _player.GetCurrentY();
        }

        if (_player.GetCurrentY() < minHeight) return;

        if (_lastSpawnHeight - _player.GetCurrentY() >= _spawnIntervalDistance)
        {

            SpawnConfiguration config = RandomConfig();
            if (config == null) return;

            int amount = UnityEngine.Random.Range(config.minSpawnPerWave, config.maxSpawnPerWave + 1);

            float spawnX = _player.GetCurrentX() + UnityEngine.Random.Range(-_spawnRangeX, _spawnRangeX);

            Vector3 basePos = new Vector3(spawnX, _player.GetCurrentY() - _spawnOffsetBelow, 0f);

            SpawnWave(config, amount, basePos);

            _lastSpawnHeight = _player.GetCurrentY();
        }


    }

    private SpawnConfiguration RandomConfig()
    {
        if (_spawnList == null || _spawnList.Count == 0) return null;

        float totalWeight = 0f;
        foreach (SpawnConfiguration config in _spawnList)
        {
            totalWeight += config.spawnProbability;
        }

        float randomValue = UnityEngine.Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (SpawnConfiguration config in _spawnList)
        {
            cumulative += config.spawnProbability;
            if (randomValue <= cumulative)
            {
                return config;
            }
        }

        return _spawnList[0];
    }

    private void SpawnWave(SpawnConfiguration config, int amount, Vector3 basePos)
    {
        ObjectPool<GameObject> pool = _pools[config.objectName];

        switch (config.spawnShape)
        {
            case SpawnShape.Single:
                GameObject singleObj = pool.Get();
                singleObj.transform.position = basePos;
                break;

            case SpawnShape.Line:
                for (int i = 0; i < amount; i++)
                {
                    GameObject obj = pool.Get();
                    obj.transform.position = basePos + Vector3.down * (i * config.spacing);
                }
                break;
        }
    }

    public void ReturnToPool(ObjectName type, GameObject obj)
    {
        _pools[type].Release(obj);
    }

}
