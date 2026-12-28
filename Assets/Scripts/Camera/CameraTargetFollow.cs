using UnityEngine;

public class CameraTargetFollow : MonoBehaviour
{
    [Header("Player reference")]
    [SerializeField] 
    private PlayerController _player;

    [Header("Camera vertical offset")]
    [SerializeField] 
    private float _offsetY = -5.0f; 
    [SerializeField] 
    private float _bounceOffsetY = 0f;

    [Header("Smoothing")]
    [SerializeField] 
    private float _smoothTimeY = 0.4f;
    [SerializeField] 
    private float _smoothTimeX = 0.4f;

    [Header("Floor limit")]
    [SerializeField] 
    private LayerMask _floorLayer;
    [SerializeField] 
    private float _floorRayDistance = 60f;
    [SerializeField] 
    private float _floorFromBottom = 2f;

    private bool _isFalling;
    private float _fallSpeedX;

    private float _currentOffsetX;
    private float _currentOffsetY;
    private float _velocityX;
    private float _velocityY;

    private void Start()
    {
        _player.OnFalling.AddListener(SetFallingState);
        _player.OnTouchFloor.AddListener(ResetFallingState);

        MoveTo(_player.transform.position.x, _player.transform.position.y);
    }

    private void LateUpdate()
    {
        Vector3 playerPos = _player.transform.position;

        float wantedOffsetY = 0f;
        if (_isFalling)
        {
            wantedOffsetY = _player.GetSpeedY() > 0f ? _bounceOffsetY : _offsetY; // In case we are bouncing
        }
        _currentOffsetY = Mathf.SmoothDamp(_currentOffsetY, wantedOffsetY, ref _velocityY, _smoothTimeY);

        float x;
        if (_isFalling)
        {
            x = transform.position.x + _fallSpeedX * Time.deltaTime;
        }
        else
        {
            _currentOffsetX = Mathf.SmoothDamp(_currentOffsetX, 0f, ref _velocityX, _smoothTimeX);
            x = playerPos.x + _currentOffsetX;
        }

        MoveTo(x, playerPos.y + _currentOffsetY);
    }

    private void MoveTo(float x, float y)
    {
        RaycastHit2D hit = Physics2D.Raycast(_player.transform.position, Vector2.down, _floorRayDistance, _floorLayer);

        if (hit)
        {
            float minY = hit.point.y + Camera.main.orthographicSize - _floorFromBottom;
            y = Mathf.Max(y, minY);
        }

        transform.position = new Vector3(x, y, 0f);
    }

    public float GetFallSpeedX()
    {
        return _fallSpeedX;
    }

    private void SetFallingState()
    {
        _isFalling = true;
        _fallSpeedX = _player.GetSpeedX();
    }

    private void ResetFallingState()
    {
        _isFalling = false;
        _currentOffsetX = transform.position.x - _player.transform.position.x;
        _currentOffsetY = transform.position.y - _player.transform.position.y;
    }

    private void OnDestroy()
    {
        if (_player == null) return;

        _player.OnFalling.RemoveListener(SetFallingState);
        _player.OnTouchFloor.RemoveListener(ResetFallingState);
    }
}