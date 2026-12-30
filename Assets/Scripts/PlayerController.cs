using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using Unity.Cinemachine;

public enum PlayerState {Running, Jumping, Falling, Landed, Failed}

public class PlayerController : MonoBehaviour
{
    [Header("Player input actions")]
    [SerializeField]
    private InputActionReference _jumpAction;
    [SerializeField]
    private InputActionReference _runAction;
    [SerializeField]
    private InputActionReference _airMoveAction;

    [Header("Physics")]
    [SerializeField]
    private Rigidbody2D _rb;
    [SerializeField]
    private LayerMask _floorLayer;

    [Header("Sprite rendering")]
    [SerializeField]
    private SpriteRenderer _renderer;
    [SerializeField]
    private Animator _animator;

    [Header("Jump related")]
    [SerializeField]
    private Transform _jumpStartPoint;
    [SerializeField]
    private Transform _jumpEndPoint;
    [SerializeField]
    private float _maxJumpForce = 30.0f;
    [SerializeField]
    private float _minJumpForce = 3.0f;
    
    [Header("Air controls")]
    [SerializeField]
    private CinemachineImpulseSource impulseSource;
    [SerializeField] 
    private float maxFallSpeed = -2f;

    [SerializeField] 
    private float _flyMoveSpeed = 8f;
    [SerializeField]
    private float _runAnimationSpeedBase = 8f;
    private float _playerHalfWidth = 0.5f;
    private float maxSpeed = 50f;

    [Header("Player State")]
    [SerializeField]
    private int _lives = 3;
    private int _coins = 0;

    [Header("Player events")]
    public UnityEvent OnJump;
    public UnityEvent OnJumpMissed;
    public UnityEvent OnBounce;
    public UnityEvent OnFalling;
    public UnityEvent OnTouchFloor;
    public UnityEvent OnLifeLose;
    public UnityEvent OnAlllivesLose;

    [Header("Sound effects")]
    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private AudioClip _hitClip;
    [SerializeField]
    private AudioClip _coinClip;
    [SerializeField]
    private AudioClip _jumpClip;
    [SerializeField]
    private AudioClip _landClip;
    [SerializeField]
    private AudioClip _bounceClip;

    private PlayerState _state = PlayerState.Running;
    private bool _jumpRequested = false;
    private bool _isDefeated = false;
    private float _fallVelocityX = 0f;
    void Start()
    {
        _jumpAction.action.Enable();
        _runAction.action.Enable();
        _airMoveAction.action.Enable();
    }

    void Update()
    {
        if (_state == PlayerState.Running && !_jumpRequested && _jumpAction.action.WasPressedThisFrame() && transform.position.x > _jumpStartPoint.position.x)
        {
            _jumpRequested = true;
            OnJump?.Invoke();
        }
    }

    void FixedUpdate()
    {
        switch (_state)
        {
            case PlayerState.Running:
                UpdateRunning();
                break;

            case PlayerState.Jumping:
                UpdateJumping();
                break;

            case PlayerState.Falling:
                UpdateFalling();
                break;

            case PlayerState.Failed:
                UpdateFailed();
                break;
        }

        float multiplier = Mathf.Clamp(_rb.linearVelocityX / _runAnimationSpeedBase, 1f, 5f);
        _animator.SetFloat("RunMultiplier", multiplier);
        _animator.SetFloat("Speed", _rb.linearVelocityX);
    }

    public bool IsFalling()
    {
        return _rb.linearVelocityY < 0f;
    }

    public float GetCurrentY()
    {
        return transform.position.y;
    }

    public float GetCurrentX()
    {
        return transform.position.x;
    }

    public float GetSpeedX()
    {
        return _rb.linearVelocityX;
    }

    public float GetSpeedY()
    {
        return _rb.linearVelocityY;
    }

    private void UpdateRunning()
    {
        if (_jumpRequested)
        {
            Jump();
            _state = PlayerState.Jumping;
        }
        else if (transform.position.x > _jumpEndPoint.position.x)
        {
            OnJumpMissed?.Invoke();
            _animator.SetTrigger("isJumping");
            _state = PlayerState.Failed;
        }
        else if (_rb.linearVelocityX < maxSpeed)
        {
            float run = _runAction.action.ReadValue<float>();
            _rb.AddForce(Vector2.right * run, ForceMode2D.Impulse);
        }
    }

    private void UpdateJumping()
    {
        if (_rb.linearVelocityY < -0.1f)
        {
            _state = PlayerState.Falling;
            _fallVelocityX = _rb.linearVelocityX;
            OnFalling?.Invoke();
        }
    }

    private void UpdateFalling()
    {
        if (IsTouchingFloor())
        {
            Land();
            return;
        }

        if (!_isDefeated && _rb.linearVelocityY < maxFallSpeed)
        {
            _rb.linearVelocityY = maxFallSpeed;
        }

        if (_isDefeated)
        {
            _rb.gravityScale = 3f;
        }

        if (_rb.linearVelocityY < 0f)
        {
            HandleAirMovement(); 
        }
        else
        {
            _rb.linearVelocityX = _fallVelocityX;
        }

        _animator.SetBool("isFalling", _rb.linearVelocityY < -0.1f);
    }

    private void UpdateFailed()
    {
        if (IsTouchingFloor())
        {
            Land();
            return;
        }

        _animator.SetBool("isFalling", _rb.linearVelocityY < -0.1f);
    }

    private void Jump()
    {
        _jumpRequested = false;

        float playerDistance = Vector2.Distance(_jumpStartPoint.position, transform.position);
        float totalDistance = Vector2.Distance(_jumpEndPoint.position, _jumpStartPoint.position);
        float relativeDistance = playerDistance / totalDistance;
        float jumpForce = Mathf.Lerp(_minJumpForce, _maxJumpForce, Mathf.Clamp01(relativeDistance * relativeDistance));

        _rb.gravityScale = relativeDistance + 0.2f;
        _rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        _audioSource.clip = _jumpClip;
        _audioSource.Play();
        _animator.SetTrigger("isJumping");
    }

    public void LoseLife()
    {
        if (_lives > 0)
        {
            impulseSource.GenerateImpulse();
            _audioSource.clip = _hitClip;
            _audioSource.Play();
            _lives--;
            OnLifeLose?.Invoke();

            if (_lives == 0)
            {
                _isDefeated = true;
                OnAlllivesLose?.Invoke();
            }
        }
    }

    private void HandleAirMovement()
    {
        float input = _airMoveAction.action.ReadValue<float>();

        Camera cam = Camera.main;
        float halfWidth = cam.orthographicSize * cam.aspect - _playerHalfWidth;
        float offset = _rb.position.x - cam.transform.position.x;

        if ((offset >= halfWidth && input > 0f) || (offset <= -halfWidth && input < 0f))
        {
            input = 0f;
        }

        _rb.linearVelocityX = _fallVelocityX + input * _flyMoveSpeed;
    }

    private void Land()
    {
        _state = PlayerState.Landed;
        _rb.linearDamping = 10;
        _audioSource.clip = _landClip;
        _audioSource.Play();
        _animator.SetBool("isFalling", false);
        OnTouchFloor?.Invoke();
    }

    private bool IsTouchingFloor()
    {
        if (_rb.linearVelocityY > 0.01f) return false;

        Vector2 origin = new(_renderer.bounds.center.x, _renderer.bounds.min.y);
        return Physics2D.Raycast(origin, Vector2.down, 0.05f, _floorLayer);
    }

    public void Bounce(float bounceForce)
    {
        if (_isDefeated || _state != PlayerState.Falling) return;

        _rb.linearVelocity = new Vector2(_fallVelocityX, 0);
        _rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
        _audioSource.clip = _bounceClip;
        _audioSource.Play();
        _animator.SetBool("isFalling", false);
        _animator.SetTrigger("isJumping");
        OnBounce?.Invoke();
    }

    public int GetLives()
    {
        return _lives;
    }

    public void AddCoin(int value)
    {
        _coins += value;
        _audioSource.clip = _coinClip;
        _audioSource.Play();
    }

    public PlayerState GetCurrentState()
    {
        return _state;
    }

    public int GetCoins()
    {
        return _coins;
    }
}
