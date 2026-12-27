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

    [SerializeField]
    private Transform _cameraTarget;

    [SerializeField]
    private float _spawnMarginX = 1.0f;

    private Dictionary<ObjectName, ObjectPool<GameObject>> _pools = new();

    [SerializeField]
    private float _spawnIntervalDistance = 20.0f;

    private bool _wasFalling = false;

    private Camera _mainCamera;
    private float _lastSpawnCamY;

    [SerializeField] 
    private CameraTargetFollow _cameraTargetFollow;

    private void Awake()
    {
        _mainCamera = Camera.main;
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

    private void Update()
    {
        if (!_player.IsFalling())
        {
            _wasFalling = false;
            return;
        }

        if (!_wasFalling)
        {
            _wasFalling = true;
            _lastSpawnCamY = _mainCamera.transform.position.y;
        }

        if (_lastSpawnCamY - _mainCamera.transform.position.y >= _spawnIntervalDistance)
        {
            _lastSpawnCamY = _mainCamera.transform.position.y;
            float distZ = Mathf.Abs(_mainCamera.transform.position.z);
            Vector3 bottomLeft  = _mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, distZ));
            Vector3 bottomRight = _mainCamera.ViewportToWorldPoint(new Vector3(1f, 0f, distZ));

            float spawnY = bottomLeft.y - _spawnOffsetBelow;

            float fallSpeedY = Mathf.Abs(_player.GetSpeedY()); 
            float camY = _mainCamera.transform.position.y;
            float timeToReach = fallSpeedY > 0.1f ? (camY - spawnY) / fallSpeedY : 0f;

            float currentCamX = (bottomLeft.x + bottomRight.x) * 0.5f;
            float futureCenterX = currentCamX + (_cameraTargetFollow.GetFallSpeedX() * timeToReach);

            float halfWidth = (bottomRight.x - bottomLeft.x) * 0.5f;
            float maxOffset = Mathf.Max(0f, halfWidth - _spawnMarginX);

            SpawnConfiguration config = RandomConfig();
            int amount = UnityEngine.Random.Range(config.minSpawnPerWave, config.maxSpawnPerWave + 1);

            float spawnX;
            if (config.spawnShape == SpawnShape.Line)
            {
                spawnX = futureCenterX;
            }
            else
            {
                spawnX = futureCenterX + UnityEngine.Random.Range(-maxOffset, maxOffset);
            }

            Vector3 basePos = new Vector3(spawnX, spawnY, 0f);
            SpawnWave(config, amount, basePos);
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
                float totalWidth = (amount - 1) * config.spacing;
                float startX = basePos.x - (totalWidth * 0.5f);

                for (int i = 0; i < amount; i++)
                {
                    GameObject obj = pool.Get();
                    obj.transform.position = new Vector3(startX + (i * config.spacing), basePos.y, basePos.z);
                }
                break;
        }
    }
}
