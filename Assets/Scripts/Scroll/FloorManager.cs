using System.Collections.Generic;
using UnityEngine;

public class FloorManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _camera;
    [SerializeField]
    private GameObject _floor;
    private float _initialX;
    private float _floorSizeX;
    private float _cameraWidth;
    private Queue<GameObject> _floors = new Queue<GameObject>();
    
    [SerializeField]
    private int _spawnAmount;

    private float _margin = 3.0f;

    void Start()
    {
        Camera mainCamera = _camera.GetComponent<Camera>();
        _cameraWidth = mainCamera.orthographicSize * mainCamera.aspect * 2f;
        _floorSizeX = _floor.GetComponent<BoxCollider2D>().size.x;

        _spawnAmount = Mathf.CeilToInt((_cameraWidth +  2 * _margin) / _floorSizeX) + 2;
        float startX = -(_cameraWidth / 2f + _margin);

        for (int i = 0; i < _spawnAmount; i++)
        {
            GameObject floor = Instantiate(_floor);
            floor.transform.SetParent(gameObject.transform);
            floor.transform.position = new Vector2(startX + (_floorSizeX * i), floor.transform.position.y);
            _floors.Enqueue(floor);
        }

        _initialX = _camera.transform.position.x;
    }

    void Update()
    {
        if (_camera.transform.position.x >= _initialX + _floorSizeX)
        {
            GameObject floorToMove = _floors.Dequeue();
            floorToMove.transform.position = new Vector2(floorToMove.transform.position.x + _spawnAmount * _floorSizeX, floorToMove.transform.position.y);
            _floors.Enqueue(floorToMove);
            _initialX += _floorSizeX;
        }
    }
}
