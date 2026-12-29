using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Player reference")]
    [SerializeField]
    private PlayerController _player;

    [Header("Spawning parameters")]
    [SerializeField]
    private List<SpawnConfiguration> _spawnList;
    [SerializeField]
    private float _spawnOffsetBelow = 12.0f;
    [SerializeField]
    private float _spawnMarginX = 1.0f;
    [SerializeField]
    private LayerMask _floorLayer;
    [SerializeField]
    private float minHeight = 20.0f;
    [SerializeField]
    private float _spawnIntervalDistance = 20.0f;
    
    [Header("Target to follow")]
    [SerializeField] 
    private CameraTargetFollow _cameraTargetFollow;

    private Dictionary<ObjectName, ObjectPool<GameObject>> _pools = new();
    private Camera _mainCamera;
    private float _lastSpawnCameraY;
    private bool _wasFalling = false;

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
        if (_player.GetCurrentState() != PlayerState.Falling) return;

        float cameraY = _mainCamera.transform.position.y;

        if (!_wasFalling)
        {
            _wasFalling = true;
            _lastSpawnCameraY = cameraY;
        }
        
        if (_wasFalling && _player.GetSpeedY() > 0.1f)
        {
            _wasFalling = false;
        }

        if (_lastSpawnCameraY - cameraY >= _spawnIntervalDistance)
        {
            if (Physics2D.Raycast(_player.transform.position, Vector2.down, minHeight, _floorLayer))
            {
                return;
            }

            _lastSpawnCameraY = cameraY;

            float halfHeight = _mainCamera.orthographicSize;
            float halfWidth = halfHeight * _mainCamera.aspect;
            float cameraX = _mainCamera.transform.position.x;

            float spawnY = cameraY - halfHeight - _spawnOffsetBelow;

            float fallSpeedY = Mathf.Abs(_player.GetSpeedY()); 
            float timeToReach = fallSpeedY > 0.1f ? (_player.GetCurrentY() - spawnY) / fallSpeedY : 0f;

            float futureCenterX = cameraX + (_cameraTargetFollow.GetFallSpeedX() * timeToReach);

            float maxOffset = Mathf.Max(0f, halfWidth - _spawnMarginX);

            SpawnConfiguration config = RandomConfig();
            if (config == null) return;
            int amount = Random.Range(config.minSpawnPerWave, config.maxSpawnPerWave + 1);

            bool moves = config.prefab.GetComponent<ScreenMover>() != null;
            float spawnX = moves ? cameraX : futureCenterX;

            if (config.spawnShape != SpawnShape.Scattered)
            {
                float halfSpan = 0f;
                if (config.spawnShape == SpawnShape.HorizontalLine || config.spawnShape == SpawnShape.DiagonalLine)
                {
                    halfSpan = (amount - 1) * config.spacing * 0.5f;
                }
                float room = Mathf.Max(0f, maxOffset - halfSpan);

                spawnX += Random.Range(-room, room) * config.horizontalSpread;;
            }

            Vector3 basePos = new Vector3(spawnX, spawnY, 0f);
            SpawnWave(config, amount, basePos, maxOffset * config.horizontalSpread);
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

        float randomValue = Random.Range(0f, totalWeight);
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

    private void SpawnWave(SpawnConfiguration config, int amount, Vector3 basePos, float maxOffset)
    {
        ObjectPool<GameObject> pool = _pools[config.objectName];

        if (config.spawnShape == SpawnShape.Single)
        {
            amount = 1;
        }

        float startX = basePos.x - (amount - 1) * config.spacing * 0.5f;
        float direction = Random.value < 0.5f ? -1f : 1f;

        for (int i = 0; i < amount; i++)
        {
            Vector3 position = basePos;

            switch (config.spawnShape)
            {
                case SpawnShape.HorizontalLine:
                    position.x = startX + i * config.spacing;
                    break;

                case SpawnShape.VerticalLine:
                    position.y -= i * config.spacing;
                    break;

                case SpawnShape.Scattered:
                    position.x += Random.Range(-maxOffset, maxOffset);
                    position.y -= i * config.spacing;
                    break;

                case SpawnShape.DiagonalLine:
                    position.x = basePos.x + direction * (i * config.spacing - (amount - 1) * config.spacing * 0.5f);
                    position.y -= i * config.spacing;
                    break;
            }

            Place(pool.Get(), position);
        }
    }

    private void Place(GameObject obj, Vector3 position)
    {
        obj.transform.position = position;
        ScreenMover mover = obj.GetComponent<ScreenMover>();
        if (mover != null)
        {
            mover.enabled = true;
            mover.Launch(_cameraTargetFollow.GetFallSpeedX());
        }
    }
}
