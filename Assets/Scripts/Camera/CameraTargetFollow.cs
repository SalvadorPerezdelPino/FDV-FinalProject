using UnityEngine;

public class CameraTargetFollow : MonoBehaviour
{
    [Header("Player reference")]
    [SerializeField] 
    private PlayerController _player;

    [Header("Camera vertical offset")]
    [SerializeField] 
    private float _offsetY = -15.0f;

    private bool _isFalling = false;
    private float _fallSpeedX;

    private void Start()
    {
        _player.OnFalling.AddListener(SetFallingState);
        _player.OnTouchFloor.AddListener(ResetFallingState);
    }

    private void LateUpdate()
    {
        if (_isFalling)
        {
            float newX = transform.position.x + (_fallSpeedX * Time.deltaTime);
            transform.position = new Vector3(newX, _player.transform.position.y + _offsetY, 0f);
        }
        else
        {
            transform.position = new Vector3(_player.transform.position.x, _player.transform.position.y, 0f);
        }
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
    }

    private void OnDestroy()
    {
        if (_player != null)
        {
            _player.OnFalling.RemoveListener(SetFallingState);
        }
    }
}