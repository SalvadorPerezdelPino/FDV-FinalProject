using UnityEngine;

public class FloorParallax : MonoBehaviour
{
    [SerializeField] private Transform currentFloor;
    [SerializeField] private Transform rightFloor;
    private Transform tempFloor;
    [SerializeField] private GameObject camera;

    [SerializeField] private float _spriteWidth;
    [SerializeField] private float _scrollSpeed = 5.0f;

    private float _initialX;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _initialX = currentFloor.position.x;
        rightFloor.position = new Vector2(_initialX + _spriteWidth, currentFloor.position.y);
    }

    // Update is called once per frame
    void Update()
    {
        float cameraX = camera.transform.position.x;
        if (cameraX > _initialX + _spriteWidth) // Only scroll to the right
        {
            tempFloor = currentFloor;
            currentFloor = rightFloor;
            rightFloor = tempFloor;

            _initialX = currentFloor.position.x;
            rightFloor.position = new Vector2(_initialX + _spriteWidth, currentFloor.position.y);
        }
    }
}
