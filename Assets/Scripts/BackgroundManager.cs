using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ParallaxLayer
{
    public GameObject prefab;
    [Range(0f, 1f)]
    public float parallaxFactor = 0.5f; 

    public Queue<GameObject> pool = new Queue<GameObject>();
    public float spriteWidth;
    public int spawnAmount;
}

public class BackgroundManager : MonoBehaviour
{

    [SerializeField] 
    private Camera _mainCamera;
    [SerializeField] 
    private List<ParallaxLayer> _layers = new List<ParallaxLayer>();

    private float _cameraWidth;
    private float _lastCameraX;

    private void Start()
    {
        if (_mainCamera == null) _mainCamera = Camera.main;

        _cameraWidth = _mainCamera.orthographicSize * _mainCamera.aspect * 2f;
        _lastCameraX = _mainCamera.transform.position.x;

        foreach (ParallaxLayer layer in _layers)
        {
            if (layer.prefab == null) continue;

            SpriteRenderer spriteRenderer = layer.prefab.GetComponent<SpriteRenderer>();
            layer.spriteWidth = spriteRenderer.size.x * layer.prefab.transform.localScale.x;

            layer.spawnAmount = Mathf.CeilToInt(_cameraWidth / layer.spriteWidth) + 1;

            float startX = _mainCamera.transform.position.x - _cameraWidth * 0.5f - layer.spriteWidth;

            for (int i = 0; i < layer.spawnAmount; i++)
            {
                GameObject obj = Instantiate(layer.prefab, transform);
                obj.transform.position = new Vector2(startX + (layer.spriteWidth * i), obj.transform.position.y);
                layer.pool.Enqueue(obj);
            }
        }
    }

    private void LateUpdate()
    {
        float deltaCameraX = _mainCamera.transform.position.x - _lastCameraX;
        float cameraLeftEdge = _mainCamera.transform.position.x - (_cameraWidth / 2f);

        foreach (ParallaxLayer layer in _layers)
        {
            if (layer.pool.Count == 0) continue;

            float moveX = deltaCameraX * layer.parallaxFactor;
            foreach (GameObject segment in layer.pool)
            {
                segment.transform.position += new Vector3(moveX, 0f, 0f);
            }

            GameObject firstSegment = layer.pool.Peek();
            if (firstSegment.transform.position.x + (layer.spriteWidth * 0.5f) < cameraLeftEdge)
            {
                GameObject segmentToMove = layer.pool.Dequeue();
                segmentToMove.transform.position = new Vector2(
                    segmentToMove.transform.position.x + (layer.spawnAmount * layer.spriteWidth),
                    segmentToMove.transform.position.y
                );
                layer.pool.Enqueue(segmentToMove);
            }
        }

        _lastCameraX = _mainCamera.transform.position.x;
    }
}