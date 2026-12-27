using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ScreenMover : MonoBehaviour
{
    [SerializeField] 
    private float _riseSpeed = 4f;
    [SerializeField] 
    private float _oscillationAmplitude = 0f;
    [SerializeField] 
    private float _oscillationFrequency = 2f;

    [SerializeField]
    private Rigidbody2D _rb;
    private float _cameraSpeedX;
    private float _time;

    private void Awake()
    {
        _rb.bodyType = RigidbodyType2D.Kinematic;
        _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    public void Launch(float cameraSpeedX)
    {
        _cameraSpeedX = cameraSpeedX;
        _time = 0f;
        ApplyVelocity();
    }

    private void FixedUpdate()
    {
        _time += Time.fixedDeltaTime;
        ApplyVelocity();
    }

    private void ApplyVelocity()
    {
        float oscillation = _oscillationAmplitude * _oscillationFrequency * Mathf.Cos(_time * _oscillationFrequency);
        _rb.linearVelocity = new Vector2(_cameraSpeedX + oscillation, _riseSpeed);
    }
}